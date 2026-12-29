using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using Xunit;
using static XSharp.Tests.X1PortReplay;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1PortMovieTests
{
    private const string Movies = "XSHARP_TEST_X1_PORT_MOVIES";

    // Authenticate each source independently, including the start of each
    // continuation. Only the first save is ever passed to the engine.
    [BizHawkCaptureTheory(Movies)]
    [InlineData("opening", "penguin-stage-begin", "penguin-stage-cave")]
    [InlineData("capsule", "penguin-stage-capsule")]
    [InlineData("ride", "penguin-stage-post-capsule", "penguin-stage-ride-armor",
        "penguin-stage-ending", "penguin-fight")]
    [InlineData("iceless", "iceless")]
    [InlineData("walls", "x1-collision-regression")]
    public void RecordedInputsFromTheFirstSave(string route, params string[] folders)
    {
        var clips = new List<DemoMovie>();
        var digests = new List<string>();
        foreach (string folder in folders)
        {
            using var receipt = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(NativeLevelAnimationTests.Root,
                "docs", "parity", folder, route == "walls" ? "native-metadata.json" : "native/metadata.json")));
            var row = receipt.RootElement;
            string name = Path.GetFileName(row.GetProperty("movie").GetString()!);
            using var stream = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable(Movies)!, name));
            Assert.Equal(row.GetProperty("movie_sha256").GetString(), Convert.ToHexString(SHA256.HashData(stream)),
                ignoreCase: true);
            stream.Position = 0;
            var clip = Bk2MovieFile.Read(stream);
            Assert.Equal(row.GetProperty("frames").GetInt32(), clip.FrameCount);
            clips.Add(clip);
            digests.Add(row.GetProperty("scene_sha256").GetString()!);
        }

        var raw = Join(folders.Zip(clips, (folder, clip) => (folder, clip.FrameCount)).ToArray());
        int inputs = 0;
        for (int i = 0; i < clips.Count; i++)
        {
            var clip = clips[i];
            var scene = raw.AsSpan(inputs * Size, (clip.FrameCount + 1) * Size);
            Assert.Equal(digests[i], Convert.ToHexString(SHA256.HashData(scene)), ignoreCase: true);
            Assert.True(clip.BizHawk!.LowRam.Span.SequenceEqual(scene[..Size]), folders[i]);
            inputs += clip.FrameCount;
        }
        var joined = DemoMovie.JoinBizHawkInputs(clips);
        if (route == "ride")
        {
            // Stop before the cleared-stage reset. The 15 inputs after
            // the fade belong to the separate weapon demonstration.
            inputs -= 15;
            Assert.Equal(0, raw[(inputs + 1) * Size + 0x1F26]);
            Array.Resize(ref raw, (inputs + 1) * Size);
        }
        var movie = joined.TakeBizHawkInputs(inputs);
        var reconstructed = Inputs(raw, route == "capsule");
        var mismatches = Enumerable.Range(0, inputs).Where(i => movie[i] != reconstructed[i]).ToArray();
        if (route == "capsule")
        {
            // $1F48 replaces the port on first contact and through walkout.
            // Check the lost commands, then feed the actual movie unmodified.
            Assert.Equal(Enumerable.Range(946, 18), mismatches);
            // The BK2 also holds Y for the ten middle inputs.
            Assert.All(mismatches, i => Assert.Equal(
                i is >= 949 and <= 958 ? Keys.RIGHT | Keys.SHOT : Keys.RIGHT, movie[i]));
        }
        else
            Assert.Empty(mismatches);

        using var stage = new PackagedStage(originalSlots: true);
        var engine = Begin(stage, movie, raw[0x1F81], levelTest: true);
        for (int t = 0; t <= inputs; t++)
        {
            if (t > 0)
                stage.Tick();
            MotionRecord(t, raw.AsSpan(t * Size, Size), engine);
        }
    }
}
