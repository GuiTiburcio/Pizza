using System.Xml.Linq;

namespace Pizza.Core.Tests;

/// <summary>
/// ADR-043: os três executáveis do Pizza publicam em NativeAOT, então a estação não precisa do .NET instalado.
/// O passo "Conferir Worker sem runtime" do CI confere o resultado publicado; este teste pega a regressão no projeto.
/// </summary>
public class NativeAotProjectsTests
{
    [Theory]
    [InlineData("src/Pizza.App/Pizza.App.csproj")]
    [InlineData("src/Pizza.Worker/Pizza.Worker.csproj")]
    [InlineData("src/Pizza.Docs/Pizza.Docs.csproj")]
    public void Executavel_publica_em_NativeAOT(string projeto)
    {
        Assert.Equal("true", Propriedade(projeto, "PublishAot"));
    }

    [Theory]
    [InlineData("src/Pizza.Core/Pizza.Core.csproj")]
    [InlineData("src/Pizza.Converters/Pizza.Converters.csproj")]
    public void Biblioteca_do_Worker_liga_os_analisadores_de_AOT(string projeto)
    {
        // Com TreatWarningsAsErrors, reflexão incompatível com AOT quebra o build comum, não só a publicação.
        Assert.Equal("true", Propriedade(projeto, "IsAotCompatible"));
    }

    private static string? Propriedade(string projeto, string nome)
    {
        var caminho = Path.Combine(AcharRaiz(), projeto);
        return XDocument.Load(caminho).Descendants(nome).Select(e => e.Value.Trim()).FirstOrDefault();
    }

    private static string AcharRaiz()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Pizza.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Pizza.slnx não encontrado acima de " + AppContext.BaseDirectory);
    }
}
