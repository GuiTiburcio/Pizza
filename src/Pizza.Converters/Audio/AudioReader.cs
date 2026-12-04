namespace Pizza.Converters.Audio;

/// <summary>
/// O leitor do Media Foundation sobre o handle da origem, já conferido: formato reconhecido pelo conteúdo, só áudio
/// (nenhum fluxo de vídeo) e codec da lista aceita (ADR-035). O MF precisa estar iniciado.
/// </summary>
internal sealed class AudioReader : IDisposable
{
    // Adendo de 04/12/2026 ao ADR-035: abaixo disto, poucos KB declaram horas de áudio e viram dezenas de MB na saída.
    private const int MinSampleRate = 1000;

    private readonly nint _stream;
    private readonly nint _byteStream;
    private AlacChannelLayout? _decodedLayout;
    private int _decodedBits;
    private MediaFoundation.PcmTransform? _transform;

    private AudioReader(nint stream, nint byteStream, nint reader, AudioInfo info)
    {
        _stream = stream;
        _byteStream = byteStream;
        Handle = reader;
        Info = info;
    }

    public nint Handle { get; }

    public AudioInfo Info { get; }

    /// <summary>Null quando o conteúdo não é um áudio aceito; o chamador responde UNSUPPORTED.</summary>
    public static AudioReader? Open(Stream source)
    {
        Span<byte> head = stackalloc byte[12];
        var start = source.Position;
        var read = source.ReadAtLeast(head, head.Length, throwOnEndOfStream: false);
        source.Position = start;
        if (AudioFile.Sniff(head[..read]) == AudioSource.Unknown)
        {
            return null;
        }

        if (BlankTagStream.Wrap(source) is not { } clean)
        {
            return null;
        }

        var stream = HandleStream.Create(clean);
        nint byteStream = 0, reader = 0;
        try
        {
            byteStream = MediaFoundation.ByteStream(stream);
            reader = MediaFoundation.SourceReader(byteStream);
            if (Describe(reader) is not { } info)
            {
                Free(stream, byteStream, reader);
                return null;
            }

            MediaFoundation.SelectStream(reader, MediaFoundation.AllStreams, false);
            MediaFoundation.SelectStream(reader, MediaFoundation.FirstAudioStream, true);
            return new AudioReader(stream, byteStream, reader, info);
        }
        catch (MediaFoundationException exception) when (exception.Code is MediaFoundation.UnsupportedByteStream or MediaFoundation.InvalidMediaType)
        {
            Free(stream, byteStream, reader);
            return null;
        }
        catch
        {
            Free(stream, byteStream, reader);
            throw;
        }
    }

    internal bool ProcessesAlacChannels => _decodedLayout is not null;

    internal void ProcessAlacChannels(AlacChannelLayout layout, int bits, nint sourcePcm, nint targetPcm, bool sameFormat)
    {
        _decodedLayout = layout;
        _decodedBits = bits;
        if (!sameFormat) _transform = new MediaFoundation.PcmTransform(sourcePcm, targetPcm);
    }

    internal void Process(nint sample, Action<nint> consume)
    {
        if (_decodedLayout is not null)
        {
            var buffer = MediaFoundation.ContiguousBuffer(sample);
            try
            {
                var bytes = MediaFoundation.Lock(buffer);
                try { _decodedLayout.ToWave(bytes, _decodedBits); }
                finally { MediaFoundation.Unlock(buffer); }
            }
            finally { MediaFoundation.Release(buffer); }
        }
        if (_transform is null) consume(sample);
        else _transform.Push(sample, consume);
    }

    internal void Drain(Action<nint> consume) => _transform?.Drain(consume);

    internal void Rewind()
    {
        MediaFoundation.Rewind(Handle);
        _transform?.Reset();
    }

    public void Dispose()
    {
        _transform?.Dispose();
        Free(_stream, _byteStream, Handle);
    }

    /// <summary>Confere todos os fluxos: nenhum pode ser vídeo, e o primeiro áudio precisa ser de um codec aceito.</summary>
    private static AudioInfo? Describe(nint reader)
    {
        AudioInfo? info = null;
        for (uint index = 0; ; index++)
        {
            var hr = MediaFoundation.NativeMediaType(reader, index, 0, out var type);
            if (hr == MediaFoundation.InvalidStreamNumber)
            {
                return info;
            }

            MediaFoundation.Check(hr);
            try
            {
                if (MediaFoundation.GetGuid(type, MediaFoundation.MajorType) != MediaFoundation.Audio)
                {
                    return null;
                }

                if (info is null)
                {
                    if (!AudioFile.Accepts(MediaFoundation.GetGuid(type, MediaFoundation.SubType)))
                    {
                        return null;
                    }

                    var subtype = MediaFoundation.GetGuid(type, MediaFoundation.SubType);
                    var isAlac = subtype == MediaFoundation.Alac || subtype == MediaFoundation.Mpeg4Alac;
                    var duration = MediaFoundation.DurationOf(reader);
                    info = new AudioInfo(duration / 10_000, (int)UInt(type, MediaFoundation.SampleRate), (int)UInt(type, MediaFoundation.Channels), (int)UInt(type, MediaFoundation.BitsPerSample), UInt(type, MediaFoundation.ChannelMask), isAlac, isAlac ? MediaFoundation.AlacLayoutTag(type) : 0);
                    if (info.Value.SampleRate < MinSampleRate) return null;
                    if (isAlac && info.Value.Channels > 2 && AlacChannelLayout.FromTag(info.Value.Channels, info.Value.AlacLayoutTag) is null) return null;
                }
            }
            finally
            {
                MediaFoundation.Release(type);
            }
        }
    }

    private static uint UInt(nint type, Guid key) => MediaFoundation.GetUInt32(type, key, out var value) < 0 ? 0 : value;

    private static void Free(nint stream, nint byteStream, nint reader)
    {
        MediaFoundation.Release(reader);
        MediaFoundation.Release(byteStream);
        MediaFoundation.Release(stream);
    }
}
