using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Fact]
    public void NativeStateRestoresRenamedClipByStableCommandAliasesAndKeepsExactNextPcm()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-renamed-state-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            string context = Path.Combine(root, "Native", "X2", "Sfx", "Common");
            Directory.CreateDirectory(context);
            foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                File.Copy(Path.Combine(fixtures, file), Path.Combine(context, file));
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            engine.PrecacheNativeSoundContext(OriginalGame.X2);
            engine.PlayNativeSound(OriginalGame.X2, 1, "state fixture", "test");
            var active = channels[4];
            active.Stream.Read(new byte[12000], 0, 12000);
            string savedPath = active.Stream.Source.RelativePath;
            string[] savedNames = active.Stream.Source.Names.ToArray();
            using var state = new MemoryStream();
            using var serializer = new BinarySerializer(state);
            active.Serialize(serializer);
            byte[] expected = new byte[256];
            active.Stream.Read(expected, 0, expected.Length);
            foreach (var current in channels)
                current.Stop();
            var sounds = (List<PrecachedSound>) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
            foreach (var sound in sounds)
                sound.Dispose();
            Set("precachedSounds", new List<PrecachedSound>());
            Set("precachedSoundsByName", new Dictionary<string, int>());
            Set("precachedSoundsByFileName", new Dictionary<string, int>());
            Set("nativeSoundPlayback", null!);
            File.Move(Path.Combine(context, "tone.flac"), Path.Combine(context, "renamed-tone.flac"));
            string manifest = Path.Combine(context, "manifest.json");
            var json = JsonNode.Parse(File.ReadAllText(manifest))!;
            json["entries"]![1]!["file"] = "renamed-tone.flac";
            File.WriteAllText(manifest, json.ToJsonString());
            engine.PrecacheNativeSoundContext(OriginalGame.X2);
            using ((IDisposable) Invoke("BeginSoundStateRestore")!)
            {
                var ambiguous = Assert.Throws<TargetInvocationException>(() => Invoke("ResolveSavedSoundPath",
                    "Native/X2/Sfx/Clips/ambiguous.flac", new[] { "Native/X2/Common/00", "Native/X2/Common/01" }));
                Assert.IsType<InvalidDataException>(ambiguous.InnerException);
                string resolved = (string) Invoke("ResolveSavedSoundPath", savedPath, savedNames)!;
                Assert.EndsWith("renamed-tone.flac", resolved);
                state.Position = 0;
                active.Deserialize(serializer);
                Assert.Equal(12000, active.Stream.Position);
                Assert.Equal(8000, active.Stream.LoopPoint);
                Assert.Equal(resolved, active.Stream.Source.RelativePath);
                byte[] actual = new byte[256];
                active.Stream.Read(actual, 0, actual.Length);
                Assert.Equal(expected, actual);
            }
            Assert.Null(typeof(BaseEngine).GetField("soundStatePathAliases", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine));
            Assert.False(File.Exists(Path.Combine(root, savedPath)));
        }
        finally
        {
            foreach (var current in channels)
                current.Dispose();
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Fact]
    public void SavedLegacyOrDifferentGamePathsAreNotRedirectedByNativeAliases()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        // No bank is prepared and late asset IO would fail the guard. These references must
        // retain their original identity instead of probing/loading the alias's native bank.
        foreach (string path in new[] { "legacy.wav", "Native/X1/Sfx/Clips/old.flac" })
            Assert.Equal(path, Invoke("ResolveSavedSoundPath", path, new[] { "Native/X2/Common/01" }));
    }

    private object? Invoke(string name, params object[] arguments)
    {
        return typeof(BaseEngine)
        .GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, arguments);
    }
}
