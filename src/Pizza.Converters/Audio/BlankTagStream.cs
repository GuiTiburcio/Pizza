namespace Pizza.Converters.Audio;

/// <summary>
/// Entrega a origem ao Media Foundation com as etiquetas ID3v2 do começo em branco, nas mesmas posições e no mesmo
/// tamanho. O Pizza não usa a etiqueta (PRIV-30), e o leitor de MP3 do Windows desiste do arquivo quando o comentário
/// (COMM) traz uma codificação de texto inválida: o Windows tenta outro leitor, que com o áudio também estragado nunca
/// responde (TST-03). Só leitura; o arquivo original não muda (SEC-31).
/// </summary>
internal sealed class BlankTagStream : Stream
{
    private const int HeaderBytes = 10;
    private const int FooterFlag = 0x10;
    // Arquivo de verdade traz uma ou duas; sem teto, um arquivo feito só de etiquetas prenderia a leitura.
    private const int MaxTags = 16;

    private readonly Stream _inner;
    private readonly byte[] _header;
    private readonly long _end;

    private BlankTagStream(Stream inner, byte[] header, long end)
    {
        _inner = inner;
        _header = header;
        _end = end;
    }

    /// <summary>A própria origem se ela não começa com ID3v2. Null quando há etiquetas demais em sequência.</summary>
    public static Stream? Wrap(Stream source)
    {
        byte[]? first = null;
        long end = 0;
        for (var tags = 0; ; tags++)
        {
            var header = new byte[HeaderBytes];
            source.Position = end;
            var read = source.ReadAtLeast(header, HeaderBytes, throwOnEndOfStream: false);
            if (read < HeaderBytes || !header.AsSpan().StartsWith("ID3"u8))
            {
                source.Position = 0;
                return first is null ? source : new BlankTagStream(source, first, end);
            }

            if (tags == MaxTags)
            {
                return null;
            }

            // O tamanho usa 7 bits por byte. Regravado assim, o Windows e o Pizza concordam sobre onde a etiqueta termina.
            end += HeaderBytes + ((header[5] & FooterFlag) != 0 ? HeaderBytes : 0);
            for (var index = 6; index < HeaderBytes; index++)
            {
                header[index] &= 0x7F;
                end += (long)header[index] << (7 * (HeaderBytes - 1 - index));
            }

            header[5] = 0;
            first ??= header;
        }
    }

    public override bool CanRead => true;
    public override bool CanSeek => true;
    public override bool CanWrite => false;
    public override long Length => _inner.Length;
    public override long Position { get => _inner.Position; set => _inner.Position = value; }
    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));
    public override long Seek(long offset, SeekOrigin origin) => _inner.Seek(offset, origin);
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    public override int Read(Span<byte> buffer)
    {
        var position = _inner.Position;
        var read = _inner.Read(buffer);
        if (position < _end)
        {
            var blank = buffer[..(int)Math.Min(read, _end - position)];
            blank.Clear();
            if (position < HeaderBytes)
            {
                var header = _header.AsSpan((int)position);
                header[..Math.Min(header.Length, blank.Length)].CopyTo(blank);
            }
        }

        return read;
    }
}
