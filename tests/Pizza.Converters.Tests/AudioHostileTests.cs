using Pizza.Converters.Audio;

namespace Pizza.Converters.Tests;

/// <summary>
/// TST-03: regressões da rodada semanal (16, 23 e 30/11/2026). O Media Foundation ficava esperando para sempre, sem
/// usar CPU, e o arquivo corrompido só saía pelo prazo da SEC-43.
/// </summary>
public class AudioHostileTests
{
    // Só para o teste não travar junto; nenhum prazo do produto depende disto.
    private static readonly TimeSpan Hang = TimeSpan.FromSeconds(20);

    [MediaFact]
    public async Task Mp3_com_comentario_ID3_invalido_e_audio_cortado_nao_trava()
    {
        var mp3 = Mp3();
        var tag = TagLength(mp3);
        var comment = mp3.AsSpan(0, tag).IndexOf("COMM"u8);
        Assert.True(comment > 0, "O MP3 de teste precisa da etiqueta que o Windows grava.");
        // O cabeçalho do quadro tem 10 bytes; o seguinte é a codificação do texto, que só vale de 0 a 3.
        mp3[comment + 10] = 0x40;

        var (error, output) = await Run("audio.wav", mp3[..(tag + ((mp3.Length - tag) / 2))]);

        Assert.Null(error);
        Assert.NotEmpty(output);
    }

    [MediaTheory]
    [InlineData(1, null)] // o leitor do Windows também lê a segunda etiqueta
    [InlineData(40, "UNSUPPORTED")]
    public async Task Etiquetas_ID3_em_sequencia_nao_travam(int extra, string? expected)
    {
        var mp3 = Mp3();
        var tag = TagLength(mp3);
        mp3[mp3.AsSpan(0, tag).IndexOf("COMM"u8) + 10] = 0x40;
        byte[] empty = [.. "ID3"u8, 3, 0, 0, 0, 0, 0, 0];

        var (error, _) = await Run("audio.wav", [.. Enumerable.Repeat(empty, extra).SelectMany(bytes => bytes), .. mp3[..(tag + ((mp3.Length - tag) / 2))]]);

        Assert.Equal(expected, error);
    }

    [MediaFact]
    public async Task Etiqueta_ID3_nao_muda_o_audio_decodificado()
    {
        var mp3 = Mp3();

        var (error, withTag) = await Run("audio.wav", mp3);
        var (bareError, bare) = await Run("audio.wav", mp3[TagLength(mp3)..]);

        Assert.Null(error);
        Assert.Null(bareError);
        Assert.Equal(bare, withTag);
    }

    [MediaTheory]
    [InlineData(65537, 1)] // acima de 65.535 Hz o quadro FLAC só guarda múltiplos de 10
    [InlineData(251426, 1)]
    [InlineData(16733951, 1)] // acima de 655.350 Hz
    [InlineData(22050, 9)] // acima de 8 canais
    [InlineData(22050, 255)]
    public async Task Formato_que_o_FLAC_nao_guarda_e_recusado_na_hora(int rate, int channels)
    {
        var (error, output) = await Run("audio.flac", Wav(rate, channels));

        Assert.Equal("UNSUPPORTED", error);
        Assert.Empty(output);
    }

    [MediaTheory]
    [InlineData(12345, 1)]
    [InlineData(65540, 1)]
    [InlineData(192000, 2)]
    [InlineData(48000, 8)]
    public async Task Formato_que_o_FLAC_guarda_continua_convertendo(int rate, int channels)
    {
        var (error, output) = await Run("audio.flac", Wav(rate, channels));

        Assert.Null(error);
        Assert.NotEmpty(output);
    }

    [MediaFact]
    public async Task Medida_do_tamanho_previsto_nao_trava_com_taxa_que_o_FLAC_nao_guarda()
    {
        var info = await Task.Run(() => AudioConverter.Probe(new MemoryStream(Wav(96001, 1)))).WaitAsync(Hang);

        Assert.Equal(0, info!.LosslessPercent);
    }

    [MediaTheory]
    [InlineData("audio.mp3", 2)] // 4 KB que se diziam de 2 Hz viravam 49 MB de MP3 em 48 s
    [InlineData("audio.mp3", 999)]
    [InlineData("audio.m4a", 999)]
    [InlineData("audio.flac", 999)]
    [InlineData("audio.wav", 999)]
    public async Task Taxa_abaixo_de_1000_Hz_e_recusada(string id, int rate)
    {
        var (error, output) = await Run(id, Wav(rate, 2));

        Assert.Equal("UNSUPPORTED", error);
        Assert.Empty(output);
        Assert.Null(AudioConverter.Probe(new MemoryStream(Wav(rate, 2))));
    }

    [MediaFact]
    public async Task Taxa_de_1000_Hz_continua_convertendo()
    {
        var (error, output) = await Run("audio.mp3", Wav(1000, 2));

        Assert.Null(error);
        Assert.NotEmpty(output);
    }

    private static byte[] Mp3()
    {
        using var output = new MemoryStream();
        Assert.Null(Convert("audio.mp3", TestAudio.Sine(seconds: 1), output));
        return output.ToArray();
    }

    private static int TagLength(byte[] mp3)
    {
        Assert.True(mp3.AsSpan().StartsWith("ID3"u8));
        return 10 + ((mp3[6] << 21) | (mp3[7] << 14) | (mp3[8] << 7) | mp3[9]);
    }

    private static async Task<(string? Error, byte[] Output)> Run(string id, byte[] source)
    {
        var output = new MemoryStream();
        var error = await Task.Run(() => Convert(id, source, output)).WaitAsync(Hang);
        return (error, output.ToArray());
    }

    private static string? Convert(string id, byte[] source, Stream output)
    {
        var options = Core.Conversions.ConverterCatalog.ResolveOptions(Core.Conversions.ConverterCatalog.Find(id)!, new Dictionary<string, string>())!;
        return ConverterRegistry.Find(id)!.Convert(new MemoryStream(source), output, options);
    }

    /// <summary>Um décimo de segundo a 44,1 kHz, com a taxa e os canais declarados no cabeçalho.</summary>
    private static byte[] Wav(int rate, int channels)
    {
        const int frames = 4410;
        using var memory = new MemoryStream();
        using var writer = new BinaryWriter(memory);
        writer.Write("RIFF"u8);
        writer.Write(36 + (frames * channels * 2));
        writer.Write("WAVEfmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)channels);
        writer.Write(rate);
        writer.Write(rate * channels * 2);
        writer.Write((short)(channels * 2));
        writer.Write((short)16);
        writer.Write("data"u8);
        writer.Write(frames * channels * 2);
        for (var i = 0; i < frames * channels; i++)
        {
            writer.Write((short)(Math.Sin(i / 9.0) * 9000));
        }

        writer.Flush();
        return memory.ToArray();
    }
}
