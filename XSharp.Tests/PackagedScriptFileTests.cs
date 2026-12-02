using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed class PackagedScriptFileTests
{
    private static MemoryStream Package(string? definition, string reference, string path = "scripts/main.lua", byte[]? source = null)
    {
        var fixture = LevelPackageTests.Fixture();
        if (definition != null)
            fixture["scripts/scripts.json"] = JsonNode.Parse(definition)!;
        fixture["entities/entities.json"].AsArray().Add(new JsonObject
        {
            ["ClassName"] = "logic_script",
            ["Properties"] = new JsonObject { ["script"] = reference, ["levelEvents"] = true }
        });
        var stream = LevelPackageTests.Archive(fixture);
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, true))
        using (var output = zip.CreateEntry(path).Open())
            output.Write(source ?? Encoding.UTF8.GetBytes("function OnReady() end"));
        stream.Position = 0;
        return stream;
    }

    [Theory]
    [InlineData(null, "scripts/main.lua")]
    [InlineData("[{\"id\":\"main\",\"file\":\"scripts/main.lua\"}]", "main")]
    public void StandaloneArchiveFilesCanBeReferencedDirectlyOrThroughTheManifest(string? definition, string reference)
    {
        using var source = Package(definition, reference);
        var package = LevelPackage.Read(source);
        package.ValidateForRuntime();
        Assert.Equal("function OnReady() end", package.ScriptSources["scripts/main.lua"]);
        Assert.True(source.CanRead);
    }

    [Theory]
    [InlineData("[{\"id\":\"main\",\"file\":\"scripts/missing.lua\"}]")]
    [InlineData("[{\"id\":\"main\",\"file\":\"scripts/main.lua\",\"source\":\"\"}]")]
    public void MissingFilesAndAmbiguousSourcesAreRejected(string definition)
    {
        using var source = Package(definition, "main");
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(source).ValidateForRuntime());
    }

    [Theory]
    [InlineData("scripts/../outside.lua")]
    [InlineData("scripts/sub//main.lua")]
    [InlineData("scripts/a:b.lua")]
    [InlineData("scripts/sub\\main.lua")]
    public void ScriptArchivePathsCannotEscapeTheirLogicalDirectory(string path)
    {
        using var source = Package(null, path, path);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(source));
    }

    [Fact]
    public void InvalidUtf8AndOversizedSourcesAreRejectedBeforeExecution()
    {
        using var invalid = Package(null, "scripts/main.lua", source: [0xFF, 0xFF]);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(invalid));
        using var large = Package(null, "scripts/main.lua", source: Encoding.UTF8.GetBytes(new string(' ', 262145)));
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(large));
    }

    [Fact]
    public void PenguinAssetCarriesItsScriptFileManifestAndEventListener()
    {
        var package = LevelPackage.Read(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Penguin.xlevel"));
        package.ValidateForRuntime();
        Assert.Contains("function OnBossDoorOpening", package.ScriptSources["scripts/Penguin.lua"]);
        Assert.Equal("scripts/Penguin.lua", package.Entries["scripts/scripts.json"][0].GetProperty("file").GetString());
        Assert.Contains(package.Entries["entities/entities.json"].EnumerateArray(), entry =>
            entry.GetProperty("ClassName").GetString() == "logic_script"
            && entry.GetProperty("Properties").GetProperty("levelEvents").GetBoolean());
    }

    [Fact]
    public void ExplicitManifestLanguageAppliesToItsFilePathAlias()
    {
        using var source = Package("""[{"id":"main","file":"scripts/main.lua","language":"python"}]""", "scripts/main.lua");
        // Preflight is backend independent. The host will register the actual adapter before loading.
        LevelPackage.Read(source).ValidateForRuntime();
    }
}
