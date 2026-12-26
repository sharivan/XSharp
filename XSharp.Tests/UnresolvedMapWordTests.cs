using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Exporter;
using Xunit;

namespace XSharp.Tests;

public sealed class UnresolvedMapWordTests
{
    private sealed class OriginalStageAttribute : FactAttribute
    {
        public OriginalStageAttribute(int game)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable($"XSHARP_TEST_ROM_X{game}")))
                Skip = $"Set XSHARP_TEST_ROM_X{game} to check the native map words.";
        }
    }

    [OriginalStage(1)]
    public void ForestRetainsAll104LargeWordsWithoutTruncatingToTenBits()
    {
        var words = Extract(1, 2);
        Assert.Equal(104, words.Length);
        Assert.Equal(new[] { 4608, 0, 0x9FB6, 2, 0, 0x968018 }, words[0]);
        // Digest of the independent layout, scene, block and word walk.
        string text = string.Join(",", words.SelectMany(row => row));
        Assert.Equal("39250f14753475d7b511f8e88da332abfc0594110c9a64389b93a3734b6856b7",
            Convert.ToHexStringLower(SHA256.HashData(Encoding.ASCII.GetBytes(text))));
    }

    [OriginalStage(2)]
    public void FirstHunterStageRetainsBothOutOfWindowWords()
    {
        var words = Extract(2, 9);
        Assert.Equal(2, words.Length);
        Assert.Equal(new[] { 1760, 2032, 0x04FE, 26, 254, 0x15C6C4 }, words[0]);
        Assert.Equal(new[] { 1760, 3824, 0x0BFE, 49, 254, 0x15C88C }, words[1]);
    }

    [OriginalStage(3)]
    public void OrdinaryStagesDoNotRequireAnAuxiliaryDirectory() =>
        Assert.Empty(Extract(3, 0));

    private static int[][] Extract(int game, int stage)
    {
        var writer = new LevelWriter();
        writer.Load(Environment.GetEnvironmentVariable($"XSHARP_TEST_ROM_X{game}")!, stage);
        using var stream = new MemoryStream();
        writer.Save(stream, includeResourceStates: false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var entry = archive.GetEntry("layouts/unresolved-map-words.json");
        if (entry == null)
            return [];
        using var reader = entry.Open();
        using var document = JsonDocument.Parse(reader);
        return document.RootElement.EnumerateArray().Select(item =>
        {
            Assert.False(item.GetProperty("background").GetBoolean());
            return new[] { "x", "y", "word", "scene", "cell", "address" }
                .Select(key => item.GetProperty(key).GetInt32()).ToArray();
        }).ToArray();
    }
}
