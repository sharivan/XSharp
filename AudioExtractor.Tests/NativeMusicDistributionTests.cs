using System.Text.Json.Nodes;
using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class NativeMusicDistributionTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-mp3-overlay-" + Guid.NewGuid().ToString("N"));
    private string Source => Path.Combine(root, "source");
    private string Output => Path.Combine(root, "cache");
    private static readonly System.Text.Json.JsonSerializerOptions Json = new(System.Text.Json.JsonSerializerDefaults.Web);
    private sealed class EncoderFactAttribute : FactAttribute
    {
        public EncoderFactAttribute() { try { NativeMusicDistribution.FindEncoder(); } catch (FileNotFoundException) { Skip = "FFmpeg encoder is unavailable."; } }
    }
    private void Fixture(bool duplicateTail = false)
    {
        Directory.CreateDirectory(Source);
        short[] pcm = Enumerable.Range(0, 6408).Select(i => (short)((i / 2 % 32 < 16 ? 1 : -1) * 1000)).ToArray();
        foreach (var (path, id, music) in new[] { ("X2/Music", 17, true), ("X2/Sfx/Common", 0x5B, true), ("X2/Sfx/Other", 1, false) })
        {
            string directory = Path.Combine(Source, path);
            var loop = music ? new AudioLoop(512, duplicateTail ? 2400 : 3204, 1, 8, 512) : null;
            var audio = AudioExport.Write(directory, "song", pcm, 32040, "wav", null, 2, loop);
            var entry = System.Text.Json.JsonSerializer.SerializeToNode(audio, Json)!.AsObject();
            entry["id"] = id; entry["sourceAudioFrames"] = 3204; entry["end"] = loop == null ? "silence" : "native-sequence-loop";
            entry["sequence"] = music ? new JsonObject { ["periodTicks"] = 8 } : null;
            File.WriteAllText(Path.Combine(directory, "manifest.json"), new JsonObject
            { ["schema"] = 3, ["game"] = "x2", ["format"] = "wav", ["coreSampleRate"] = 32040, ["entries"] = new JsonArray(entry) }.ToJsonString());
            if (id == 0x5B) File.WriteAllText(Path.Combine(directory, "song.clip.json"), System.Text.Json.JsonSerializer.Serialize(audio, Json));
        }
    }
    [EncoderFact]
    public void ReplacingTheX3BattleCaptureRefreshesTheMp3AndItsSourceReferences()
    {
        // A short diagnostic pulse stands in for the two local captures.
        var song = new AudioSong(0x22, 0x22, [0x4E, 0x4F, 0x50, 0x52]);
        string source = Path.Combine(Source, "X3", "Music");
        string target = Path.Combine(Output, "X3", "Music");
        string path = Path.Combine(source, "manifest.json");
        Directory.CreateDirectory(source);
        JsonNode Read() => JsonNode.Parse(File.ReadAllText(Path.Combine(target, "manifest.json")))!;

        void Capture(bool refreshed)
        {
            short[] pcm = new short[6408];
            pcm[320] = 12000;
            if (refreshed) pcm[321] = -12000;
            // The resume importer stages a replacement in a fresh directory.
            string work = Path.Combine(root, refreshed ? "refresh" : "first");
            var audio = AudioExport.Write(work, "battle", pcm, 32040, "wav", null, 2,
                new AudioLoop(512, 3204, 1, 8, 512));
            File.Move(Path.Combine(work, audio.File), Path.Combine(source, audio.File), overwrite: true);
            var entry = System.Text.Json.JsonSerializer.SerializeToNode(audio, Json)!.AsObject();
            entry["id"] = song.Id;
            entry["sourceAudioFrames"] = 3204;
            entry["end"] = "native-sequence-loop";
            entry["sequence"] = new JsonObject { ["periodTicks"] = 8 };
            if (refreshed)
                entry["captureBanks"] = new JsonArray(song.CaptureBanks("x3").Select(b => (JsonNode)(int)b).ToArray());
            var manifest = new JsonObject
            {
                ["schema"] = 3, ["game"] = "x3", ["format"] = "wav", ["coreSampleRate"] = 32040,
                ["captureProfile"] = "canonical-music-v1", ["entries"] = new JsonArray(entry)
            };
            File.WriteAllText(path, manifest.ToJsonString());
        }

        Capture(false);
        Assert.Equal(1, NativeMusicDistribution.Prepare(Source, Output, ["X3"], true).EncodedFiles);
        var old = Read()["entries"]![0]!;
        Assert.Null(old["captureBanks"]);
        Assert.True(NativeMusicDistribution.Prepare(Source, Output, ["X3"], true).Reused);

        Capture(true);
        Assert.Equal(1, NativeMusicDistribution.Prepare(Source, Output, ["X3"], true).EncodedFiles);
        var published = Read();
        var track = published["entries"]![0]!;
        var original = JsonNode.Parse(File.ReadAllText(path))!["entries"]![0]!;
        Assert.Equal(0x22, track["id"]!.GetValue<int>());
        Assert.Equal(new[] { 81, 78, 79, 80, 82 }, track["captureBanks"]!.AsArray().Select(v => v!.GetValue<int>()));
        Assert.Equal(AudioExport.Hash(path), published["sourceManifestSha256"]!.GetValue<string>());
        Assert.Equal(original["pcmSha256"]!.GetValue<string>(), track["sourcePcmSha256"]!.GetValue<string>());
        Assert.NotEqual(old["sourcePcmSha256"]!.GetValue<string>(), track["sourcePcmSha256"]!.GetValue<string>());
        Assert.NotEqual(old["sha256"]!.GetValue<string>(), track["sha256"]!.GetValue<string>());
        Assert.Equal(AudioExport.Hash(Path.Combine(target, "battle.mp3")), track["sha256"]!.GetValue<string>());
        Assert.True(NativeMusicDistribution.Prepare(Source, Output, ["X3"], true).Reused);
        Assert.True(JsonNode.DeepEquals(published, Read()));
    }

    [EncoderFact]
    public void Mp3TagsAndManifestKeepTheLastPartialResamplerIntervalOnlyAtEof()
    {
        string ffmpeg = NativeMusicDistribution.FindEncoder();
        foreach (int length in new[] { 30720, 32040 })
        {
            var pcm = Enumerable.Range(0, length * 2).Select(i => (short)(1000 * Math.Sin(i / 20.0))).ToArray();
            var audio = AudioExport.Write(Output, $"loop-{length}", pcm, 32040, "mp3", ffmpeg, 2,
                new AudioLoop(1024, 30720, 2, 58, 512));
            long end = length == 30720 ? 42284 : 42283;
            Assert.Equal(1409, audio.Loop!.StartFrame);
            Assert.Equal(end, audio.Loop.EndFrameExclusive);
            Assert.Equal(length == 30720 ? end : 44100, audio.AudioFrames);
            using var file = File.OpenRead(Path.Combine(Output, audio.File));
            byte[] header = new byte[512];
            file.ReadExactly(header);
            string tags = System.Text.Encoding.ASCII.GetString(header);
            Assert.Contains("LOOPSTART\0" + "1409\0", tags);
            Assert.Contains($"LOOPEND\0{end}\0", tags);
        }
    }

    [EncoderFact]
    public void SharedAudioCannotAdvertiseTwoDifferentEmbeddedLoopStarts()
    {
        Fixture();
        string path = Path.Combine(Source, "X2/Music/manifest.json");
        var manifest = JsonNode.Parse(File.ReadAllText(path))!;
        var entries = manifest["entries"]!.AsArray();
        var alias = entries[0]!.DeepClone();
        alias["id"] = 18;
        alias["loop"]!["startFrame"] = 768;
        entries.Add(alias);
        File.WriteAllText(path, manifest.ToJsonString());
        Assert.Throws<InvalidDataException>(() => NativeMusicDistribution.Prepare(Source, Output, ["X2"], true));
        Assert.False(Directory.Exists(Output));
    }

    [EncoderFact]
    public void DistributionConvertsOnlyMusicRescalesLoopsAndPreservesCanonicalBytes()
    {
        Fixture();
        var original = Directory.EnumerateFiles(Source, "*", SearchOption.AllDirectories).ToDictionary(p => p, AudioExport.Hash);
        var result = NativeMusicDistribution.Prepare(Source, Output, ["X2"], true);
        Assert.Equal(2, result.ConvertedFiles); Assert.False(result.Reused);
        Assert.False(File.Exists(Path.Combine(Output, "X2/Sfx/Other/song.mp3")));
        foreach (string relative in new[] { "X2/Music", "X2/Sfx/Common" })
        {
            var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(Output, relative, "manifest.json")))!;
            var entry = manifest["entries"]![0]!;
            Assert.Equal("song.mp3", entry["file"]!.GetValue<string>());
            Assert.False(entry["lossless"]!.GetValue<bool>());
            Assert.Equal(44100, entry["sampleRate"]!.GetValue<int>());
            Assert.Equal(705, entry["loop"]!["startFrame"]!.GetValue<long>());
            var decoded = AudioExport.Decode(NativeMusicDistribution.FindEncoder(), Path.Combine(Output, relative, "song.mp3"));
            Assert.Equal(decoded.Frames, entry["audioFrames"]!.GetValue<long>());
            Assert.Equal(decoded.Frames, entry["loop"]!["endFrameExclusive"]!.GetValue<long>());
        }
        Assert.True(File.Exists(Path.Combine(Output, "X2/Sfx/Common/song.clip.json")));
        Assert.All(original, p => Assert.Equal(p.Value, AudioExport.Hash(p.Key)));
        Assert.True(NativeMusicDistribution.Prepare(Source, Output, ["X2"], true).Reused);
    }
    [EncoderFact]
    public void WarmCacheRejectsModifiedLosslessAudioEvenIfManifestIsUnchanged()
    {
        Fixture();
        NativeMusicDistribution.Prepare(Source, Output, ["X2"], true);
        string path = Path.Combine(Source, "X2/Music/song.wav");
        var original = File.ReadAllBytes(path);
        var modified = original.ToArray();
        modified[^1] ^= 1;
        File.WriteAllBytes(path, modified);
        Assert.Throws<InvalidDataException>(() => NativeMusicDistribution.Prepare(Source, Output, ["X2"], true));
        File.WriteAllBytes(path, original);
        Assert.True(NativeMusicDistribution.Prepare(Source, Output, ["X2"], true).Reused);
    }

    [EncoderFact]
    public void DistributionReusesVerifiedTracksWhenMetadataOrOneLoopChanges()
    {
        Fixture();
        var first = NativeMusicDistribution.Prepare(Source, Output, ["X2"], true);
        Assert.Equal(2, first.EncodedFiles);
        string path = Path.Combine(Source, "X2/Music/manifest.json");
        var manifest = JsonNode.Parse(File.ReadAllText(path))!;
        manifest["title"] = "Changed";
        File.WriteAllText(path, manifest.ToJsonString());
        var renamed = NativeMusicDistribution.Prepare(Source, Output, ["X2"], true);
        Assert.False(renamed.Reused);
        Assert.Equal(0, renamed.EncodedFiles);
        string published = Path.Combine(Output, "X2/Music/manifest.json");
        Assert.Equal("Changed", JsonNode.Parse(File.ReadAllText(published))!["title"]!.GetValue<string>());

        manifest["entries"]![0]!["loop"]!["endFrameExclusive"] = 2400;
        File.WriteAllText(path, manifest.ToJsonString());
        var shortened = NativeMusicDistribution.Prepare(Source, Output, ["X2"], true);
        Assert.Equal(1, shortened.EncodedFiles);
        Assert.Equal(2400, JsonNode.Parse(File.ReadAllText(published))!["entries"]![0]!["sourceAudioFrames"]!.GetValue<int>());
        Assert.Equal(0, NativeMusicDistribution.Prepare(Source, Output, ["X2"], true).EncodedFiles);
        Assert.Equal(2, NativeMusicDistribution.Prepare(Source, Output, ["X2"], true, quality: 3).EncodedFiles);
        File.WriteAllBytes(Path.Combine(Output, "X2/Music/song.mp3"), [0]);
        Assert.Equal(1, NativeMusicDistribution.Prepare(Source, Output, ["X2"], true, quality: 3).EncodedFiles);
    }

    [EncoderFact]
    public void AddingOrRemovingClipMetadataDoesNotReencodeMusic()
    {
        Fixture();
        string source = Path.Combine(Source, "X2/Music/song.clip.json");
        string published = Path.Combine(Output, "X2/Music/song.clip.json");
        NativeMusicDistribution.Prepare(Source, Output, ["X2"], true);
        Assert.False(File.Exists(published));
        File.WriteAllText(source, "{}");
        Assert.Equal(0, NativeMusicDistribution.Prepare(Source, Output, ["X2"], true).EncodedFiles);
        Assert.True(File.Exists(published));
        File.Delete(source);
        Assert.Equal(0, NativeMusicDistribution.Prepare(Source, Output, ["X2"], true).EncodedFiles);
        Assert.False(File.Exists(published));
    }

    [EncoderFact]
    public void TamperedCacheIsRebuiltAndEffectsOnlyStillConvertsItsCapsuleTheme()
    {
        Fixture();
        NativeMusicDistribution.Prepare(Source, Output, ["X2"], false);
        string file = Path.Combine(Output, "X2/Sfx/Common/song.mp3"); string expected = AudioExport.Hash(file);
        Assert.False(Directory.Exists(Path.Combine(Output, "X2/Music")));
        File.WriteAllBytes(file, [0, 1, 2]);
        var result = NativeMusicDistribution.Prepare(Source, Output, ["X2"], false);
        Assert.False(result.Reused); Assert.Equal(expected, AudioExport.Hash(file));
    }
    [EncoderFact]
    public void UnusedAudioBeyondDeclaredLoopEndIsOmittedWithoutModifyingItsLosslessSource()
    {
        Fixture(true);
        NativeMusicDistribution.Prepare(Source, Output, ["X2"], true);
        var entry = JsonNode.Parse(File.ReadAllText(Path.Combine(Output, "X2/Music/manifest.json")))!["entries"]![0]!;
        Assert.Equal(804, entry["distributionTrimmedSourceFrames"]!.GetValue<long>());
        Assert.Equal(2400, entry["sourceAudioFrames"]!.GetValue<long>());
        Assert.Equal(entry["audioFrames"]!.GetValue<long>(), entry["loop"]!["endFrameExclusive"]!.GetValue<long>());
        Assert.Equal(3204, AudioExport.Decode(NativeMusicDistribution.FindEncoder(), Path.Combine(Source, "X2/Music/song.wav")).Frames);
    }
    [Fact]
    public void UnownedDirectoriesAndEscapingGameSelectionsAreNotDeleted()
    {
        Directory.CreateDirectory(Source); Directory.CreateDirectory(Output);
        File.WriteAllText(Path.Combine(Output, "keep.txt"), "user");
        Assert.Throws<IOException>(() => NativeMusicDistribution.Prepare(Source, Output, ["X1"], true));
        Assert.Equal("user", File.ReadAllText(Path.Combine(Output, "keep.txt")));
        Assert.Throws<ArgumentException>(() => NativeMusicDistribution.Prepare(Source, Output, ["../X1"], true));
        Assert.Throws<ArgumentException>(() => NativeMusicDistribution.Prepare(Source, Source, ["X1"], true));
    }
    [EncoderFact]
    public void ForgedCacheOverrideCannotEscapeSelectedSourceGames()
    {
        Fixture();
        NativeMusicDistribution.Prepare(Source, Output, ["X2"], true);
        string markerPath = Path.Combine(Output, ".native-music-cache.json");
        string overrides = Path.Combine(Output, ".source-overrides.txt");
        File.WriteAllText(overrides, "../keep.txt\n");
        var marker = JsonNode.Parse(File.ReadAllText(markerPath))!;
        marker["outputs"]![".source-overrides.txt"] = AudioExport.Hash(overrides);
        File.WriteAllText(markerPath, marker.ToJsonString());
        Assert.Throws<InvalidDataException>(() => NativeMusicDistribution.Prepare(Source, Output, ["X2"], true));
        Assert.True(File.Exists(Path.Combine(Source, "X2/Music/song.wav")));
    }
    public void Dispose()
    {
        if (!Path.GetFullPath(root).StartsWith(Path.GetFullPath(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}
