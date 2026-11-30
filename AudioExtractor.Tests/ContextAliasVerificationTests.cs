using System.Text.Json;
using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class ContextAliasVerificationTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("{\"schema\":1,\"aliases\":{}}")]
    [InlineData("{\"schema\":1,\"aliases\":{\"Song-10\":\"Other\"}}")]
    public void AssetVerificationRejectsLostOrChangedAliasesBeforeDecodingAnyAudio(string? aliases)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-alias-catalog-" + Guid.NewGuid().ToString("N"));
        try
        {
            string game = Path.Combine(root, "X2");
            Directory.CreateDirectory(Path.Combine(game, "Sfx"));
            var catalog = new NativeAudioCatalog("x2", "fixture", 0, 1, [],
                [new("Common", [], []) { Aliases = ["Song-10"] }], "alias-only fixture");
            File.WriteAllText(Path.Combine(game, "source-catalog.json"), JsonSerializer.Serialize(catalog));
            if (aliases != null)
                File.WriteAllText(Path.Combine(game, "Sfx", "context-aliases.json"), aliases);
            Assert.Throws<InvalidDataException>(() => AssetVerification.Verify(root, null, "X2"));
        }
        finally { Directory.Delete(root, true); }
    }
}
