using Pizza.Core.Conversions;

namespace Pizza.Core.Tests.Conversions;

/// <summary>SPECS §10.3: <c>converterId</c> na lista do registro e <c>options</c> validadas pelo esquema.</summary>
public class ConverterCatalogTests
{
    private static ConverterInfo Png => ConverterCatalog.Find("image.png")!;

    private static Dictionary<string, string> Given(params (string Key, string Value)[] options) =>
        options.ToDictionary(o => o.Key, o => o.Value);

    [Fact]
    public void Conversor_fora_do_catalogo_nao_existe()
    {
        Assert.Null(ConverterCatalog.Find("image.bmp"));
    }

    [Theory]
    [InlineData("pdf.merge", new[] { "a.pdf", "b.PDF" }, true)]
    [InlineData("pdf.merge", new[] { "a.pdf" }, false)]
    [InlineData("pdf.merge", new[] { "a.pdf", "b.jpg" }, false)]
    [InlineData("pdf.rotate", new[] { "a.pdf" }, true)]
    [InlineData("pdf.rotate", new[] { "a.pdf", "b.pdf" }, false)]
    [InlineData("image.png", new[] { "a.jpg", "b.jpg" }, false)]
    [InlineData("image.png", new[] { "a.pdf" }, false)]
    [InlineData("document.txt", new[] { "a.DOCX" }, true)]
    [InlineData("document.txt", new[] { "a.doc" }, false)]
    [InlineData("document.csv", new[] { "a.xlsx" }, true)]
    [InlineData("document.csv", new[] { "a.xls" }, false)]
    [InlineData("document.csv", new[] { "a.xlsx", "b.xlsx" }, false)]
    public void Varios_arquivos_so_valem_no_juntar(string id, string[] paths, bool accepted)
    {
        // FR-30 com a emenda da ADR-033.
        Assert.Equal(accepted, ConverterCatalog.Find(id)!.Accepts(paths));
    }

    [Theory]
    [InlineData("pdf.merge", new[] { "a.pdf", "b.pdf" }, null)]
    [InlineData("pdf.merge", new[] { "a.pdf" }, "2 ou mais PDFs")]
    [InlineData("pdf.rotate", new[] { "a.pdf", "b.pdf" }, "um por vez")]
    [InlineData("image.png", new[] { "a.jpg", "b.jpg" }, "um por vez")]
    [InlineData("pdf.merge", new[] { "a.jpg" }, "Vários em 1")]
    [InlineData("pdf.rotate", new[] { "a.jpg" }, "Todas as páginas")]
    [InlineData("document.txt", new[] { "a.pdf", "b.pdf" }, "Só o texto")]
    public void Fatia_apagada_so_fala_da_quantidade_quando_o_tipo_serve(string id, string[] paths, string? caption)
    {
        // FR-30 com a emenda da ADR-033; para outro tipo de arquivo, a descrição não muda até a escolha (ADR-039).
        Assert.Equal(caption, ConverterCatalog.Find(id)!.UnavailableCaption(paths));
    }

    [Fact]
    public void Csv_numera_as_planilhas_so_quando_ha_mais_de_uma()
    {
        // O nome vem do residente, nunca do nome da planilha, que é texto do arquivo não confiável (SEC-30).
        var suffix = ConverterCatalog.Find("document.csv")!.PartSuffix(new Dictionary<string, string>())!;

        Assert.Equal("", suffix(1, 1));
        Assert.Equal(" - planilha 3", suffix(3, 3));
    }

    [Fact]
    public void Imagens_do_pdf_gravam_jpg_ou_png_conforme_o_formato()
    {
        // Adendo da ADR-033: a opção "format" escolhe a extensão; os demais conversores seguem a do catálogo.
        var images = ConverterCatalog.Find("pdf.images")!;

        Assert.Equal("jpg", images.OutputExtension(ConverterCatalog.ResolveOptions(images, Given())!));
        Assert.Equal("png", images.OutputExtension(ConverterCatalog.ResolveOptions(images, Given(("format", "png")))!));
        Assert.Equal("png", Png.OutputExtension(ConverterCatalog.ResolveOptions(Png, Given())!));
        Assert.Null(ConverterCatalog.ResolveOptions(images, Given(("format", "exe"))));
    }

    [Fact]
    public void Imagens_do_pdf_numeram_as_paginas_so_quando_ha_mais_de_uma()
    {
        // Prancha 6B-1: "escritura - pág 01.jpg"; com uma página, "escritura.jpg".
        var images = ConverterCatalog.Find("pdf.images")!;
        var suffix = images.PartSuffix(ConverterCatalog.ResolveOptions(images, Given())!)!;

        Assert.Equal("", suffix(1, 1));
        Assert.Equal(" - pág 02", suffix(2, 12));
        Assert.Null(ConverterCatalog.Find("pdf.text")!.PartSuffix(Given()));
    }

    [Fact]
    public void Aba_pdf_segue_a_ordem_da_prancha_6b1()
    {
        // Brotinho: Juntar, Dividir, Imagens, Texto e Girar (Comprimir entra numa etapa própria).
        Assert.Equal(
            ["pdf.merge", "pdf.split", "pdf.images", "pdf.text", "pdf.rotate"],
            ConverterCatalog.All.Where(c => c.Tab == ConverterCatalog.PdfTab).Select(c => c.Id));

        var images = ConverterCatalog.Find("pdf.images")!;
        Assert.Equal(["resolution", "format", "quality"], images.Options.Select(o => o.Key));
        Assert.Equal("150", images.Options[0].Default);
        Assert.Empty(ConverterCatalog.Find("pdf.text")!.Options);
    }

    [Fact]
    public void Juntar_tem_limite_de_arquivos()
    {
        // SEC-46.
        var merge = ConverterCatalog.Find("pdf.merge")!;
        Assert.True(merge.Accepts(Enumerable.Range(0, 500).Select(i => $"{i}.pdf").ToArray()));
        Assert.False(merge.Accepts(Enumerable.Range(0, 501).Select(i => $"{i}.pdf").ToArray()));
    }

    [Fact]
    public void Ids_nao_se_repetem()
    {
        Assert.Equal(ConverterCatalog.All.Count, ConverterCatalog.All.Select(c => c.Id).Distinct().Count());
    }

    [Fact]
    public void Padrao_de_cada_opcao_esta_entre_as_escolhas()
    {
        foreach (var option in ConverterCatalog.All.SelectMany(c => c.Options))
        {
            Assert.Contains(option.Choices, choice => choice.Value == option.Default);
        }
    }

    [Fact]
    public void Sem_opcoes_usa_o_padrao()
    {
        var resolved = ConverterCatalog.ResolveOptions(Png, Given());

        Assert.Equal("original", resolved!["resolution"]);
        Assert.Equal("balanced", resolved["compression"]);
    }

    [Fact]
    public void Opcao_valida_e_mantida_e_as_demais_ficam_no_padrao()
    {
        var resolved = ConverterCatalog.ResolveOptions(Png, Given(("compression", "fast")));

        Assert.Equal("fast", resolved!["compression"]);
        Assert.Equal("original", resolved["resolution"]);
    }

    [Theory]
    [InlineData("20")]
    [InlineData("67")]
    [InlineData("99")]
    public void Regua_aceita_qualquer_porcentagem_inteira_de_20_a_99(string value)
    {
        // ADR-030: o 100% é "original"; o Worker valida o intervalo com o mesmo catálogo (SEC-13).
        Assert.Equal(value, ConverterCatalog.ResolveOptions(Png, Given(("resolution", value)))!["resolution"]);
    }

    [Theory]
    [InlineData("compression", "ultra")]
    [InlineData("resolution", "200")]
    [InlineData("resolution", "100")]
    [InlineData("resolution", "19")]
    [InlineData("resolution", "067")]
    [InlineData("resolution", "+67")]
    [InlineData("resolution", " 67")]
    [InlineData("resolution", "6.7")]
    [InlineData("resolution", "")]
    [InlineData("caminho", "C:\\a.png")]
    public void Opcao_fora_do_esquema_e_recusada(string key, string value)
    {
        Assert.Null(ConverterCatalog.ResolveOptions(Png, Given((key, value))));
    }
}
