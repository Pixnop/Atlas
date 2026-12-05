using System.IO.Compression;
using System.Reflection;
using System.Reflection.Emit;
using Atlas.Internal.Staging;
using Vintagestory.API.Common;

namespace Atlas.Pure.Tests.Staging;

public class StagedModSideTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("atlas-side-");

    public void Dispose()
    {
        _root.Delete(recursive: true);
        GC.SuppressFinalize(this);
    }

    [Theory]
    [InlineData("Server", true)]
    [InlineData("server", true)]
    [InlineData("Universal", true)]
    [InlineData("Client", false)]
    [InlineData("client", false)]
    [InlineData(null, true)]
    [InlineData("nonsense", true)]
    public void IncludesServer_Should_BeFalseOnlyForAClientOnlySide(string? side, bool expected)
        => Assert.Equal(expected, StagedModSide.IncludesServer(side));

    [Fact]
    public void Read_Should_ReturnTheSide_When_TheModIsAFolderWithModinfo()
    {
        string folder = Path.Combine(_root.FullName, "mod");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "modinfo.json"), "{ // lenient\n \"Side\": \"Client\", }");

        Assert.Equal("Client", StagedModSide.Read(folder));
    }

    [Fact]
    public void Read_Should_ReturnTheSide_When_TheModIsAZip()
    {
        string zip = Path.Combine(_root.FullName, "mod.zip");
        using (ZipArchive archive = ZipFile.Open(zip, ZipArchiveMode.Create))
        {
            using var writer = new StreamWriter(archive.CreateEntry("modinfo.json").Open());
            writer.Write("{ \"side\": \"Client\" }");
        }

        Assert.Equal("Client", StagedModSide.Read(zip));
    }

    [Fact]
    public void Read_Should_ReturnNull_When_NoSideIsDeclaredOrTheModinfoIsBroken()
    {
        string folder = Path.Combine(_root.FullName, "mod");
        Directory.CreateDirectory(folder);
        Assert.Null(StagedModSide.Read(folder));

        File.WriteAllText(Path.Combine(folder, "modinfo.json"), "{ \"modid\": \"x\" }");
        Assert.Null(StagedModSide.Read(folder));

        File.WriteAllText(Path.Combine(folder, "modinfo.json"), "not json");
        Assert.Null(StagedModSide.Read(folder));
    }

    [Theory]
    [InlineData("Client")]
    [InlineData("Server")]
    public void Read_Should_ReturnTheSide_When_TheModIsADllWithAModInfoAttribute(string side)
    {
        string dll = Path.Combine(_root.FullName, "Mod.dll");
        var builder = new PersistedAssemblyBuilder(new AssemblyName("SideProbe"), typeof(object).Assembly);
        builder.DefineDynamicModule("SideProbe");
        ConstructorInfo ctor = typeof(ModInfoAttribute).GetConstructor([typeof(string), typeof(string)])!;
        builder.SetCustomAttribute(new CustomAttributeBuilder(
            ctor,
            ["Side probe", "sideprobe"],
            [typeof(ModInfoAttribute).GetProperty(nameof(ModInfoAttribute.Side))!],
            [side]));
        builder.Save(dll);

        Assert.Equal(side, StagedModSide.Read(dll));
    }

    [Fact]
    public void Read_Should_ReturnTheSide_When_AStringArrayAndABoolPrecedeIt()
    {
        string dll = Path.Combine(_root.FullName, "Mod.dll");
        var builder = new PersistedAssemblyBuilder(new AssemblyName("SideProbe2"), typeof(object).Assembly);
        builder.DefineDynamicModule("SideProbe2");
        ConstructorInfo ctor = typeof(ModInfoAttribute).GetConstructor([typeof(string), typeof(string)])!;
        builder.SetCustomAttribute(new CustomAttributeBuilder(
            ctor,
            ["Side probe", "sideprobe"],
            [
                typeof(ModInfoAttribute).GetProperty(nameof(ModInfoAttribute.Authors))!,
                typeof(ModInfoAttribute).GetProperty(nameof(ModInfoAttribute.CoreMod))!,
                typeof(ModInfoAttribute).GetProperty(nameof(ModInfoAttribute.Side))!,
            ],
            [new[] { "me", "you" }, true, "Client"]));
        builder.Save(dll);

        Assert.Equal("Client", StagedModSide.Read(dll));
    }

    [Fact]
    public void VerifyAll_Should_ThrowNamingTheMod_When_AnAbsentStagedModIsClientOnly()
    {
        string staging = Path.Combine(_root.FullName, "TestMods");
        string folder = Path.Combine(staging, "clientmod");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "modinfo.json"), "{ \"side\": \"Client\" }");

        AtlasSetupException ex = Assert.Throws<AtlasSetupException>(() => StagedModVerifier.VerifyAll(
            [], staging, new Dictionary<string, string> { [folder] = "src/ClientMod" }, _ => { }));

        Assert.Contains("'src/ClientMod'", ex.Message, StringComparison.Ordinal);
        Assert.Contains("'Client'", ex.Message, StringComparison.Ordinal);
        Assert.Contains("Universal", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void VerifyAll_Should_NotThrow_When_AnAbsentStagedModIncludesTheServer()
    {
        string staging = Path.Combine(_root.FullName, "TestMods");
        string folder = Path.Combine(staging, "mod");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "modinfo.json"), "{ \"side\": \"Universal\" }");

        StagedModVerifier.VerifyAll([], staging, new Dictionary<string, string> { [folder] = "src/Mod" }, _ => { });
    }
}
