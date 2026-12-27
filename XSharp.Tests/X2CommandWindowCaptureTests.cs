using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

// Isolates the direction parser. Its inputs are the captured player edges
// and the dispatch clock. The callback reports the original admission result.
// Full player admission and both arm launches run in X2MothCommandNeonTests.
public sealed class X2CommandWindowCaptureTests
{
    private const string Captures = "XSHARP_TEST_X2_CAPTURES";
    private const string Basic = "XSHARP_TEST_X2_BASIC_SCENE";
    private const string Chop = "XSHARP_TEST_X2_CHOP_SCENE";
    private const string Gap = "XSHARP_TEST_X2_GAP_SCENE";
    private const string Gator = "XSHARP_TEST_X2_GATOR_SCENE";
    private const string Sea = "XSHARP_TEST_X2_SEA_SCENE";
    private const string Stag = "XSHARP_TEST_X2_STAG_SCENE";

    [BizHawkCaptureTheory(Captures)]
    [InlineData("Moth Stage (begin with burner)", 797, 609, 2)]
    [InlineData("Moth Stage (begin with neons)", 917, 729, 4)]
    [InlineData("Moth Stage (capsule)", 1468, 1468, 9)]
    [InlineData("Moth Stage (reaching the capsule)", 967, 967, 4)]
    [InlineData("Moth Stage (slope jumps)", 568, 568, 7)]
    public void MothDirectionsIncludingBothCommandNeons(string folder, int inputs, int samples, int windows)
    {
        string path = Path.Combine(Environment.GetEnvironmentVariable(Captures)!, folder);
        (int Frame, int Remaining, bool Accepted)[] requests = folder == "Moth Stage (begin with neons)"
            ? [(420, 2, true), (461, 2, true)] : [];
        Verify(path, inputs, samples, windows, requests);
    }

    [BizHawkCaptureTheory(Basic)]
    [InlineData(6842, 6700, 56)]
    public void BasicDirectionsIncludeTheHeartTankHold(int inputs, int samples, int windows) =>
        Verify(Environment.GetEnvironmentVariable(Basic)!, inputs, samples, windows);

    [BizHawkCaptureTheory(Chop)]
    [InlineData(7600, 4776, 25)]
    public void RepeatedGameplayCountersDoNotRetapHeldChopDirections(int inputs, int samples, int windows) =>
        Verify(Environment.GetEnvironmentVariable(Chop)!, inputs, samples, windows);

    [BizHawkCaptureTheory(Gap)]
    [InlineData(4186, 4186, 52)]
    public void GapDirections(int inputs, int samples, int windows) =>
        Verify(Environment.GetEnvironmentVariable(Gap)!, inputs, samples, windows);

    [BizHawkCaptureTheory(Gator)]
    [InlineData(7395, 7253, 167)]
    public void GatorWallKickRejectsTheSecondEdge(int inputs, int samples, int windows) =>
        Verify(Environment.GetEnvironmentVariable(Gator)!, inputs, samples, windows, (5275, 2, false));

    [BizHawkCaptureTheory(Sea)]
    [InlineData(6086, 6086, 79)]
    public void SeaCountsPlayerUpdatesInsteadOfVideoFrames(int inputs, int samples, int windows) =>
        Verify(Environment.GetEnvironmentVariable(Sea)!, inputs, samples, windows, (3709, 4, false), (4914, 1, true));

    [BizHawkCaptureTheory(Stag)]
    [InlineData(3487, 3487, 59)]
    public void StagDirections(int inputs, int samples, int windows) =>
        Verify(Environment.GetEnvironmentVariable(Stag)!, inputs, samples, windows);

    private static void Verify(string path, int inputs, int samples, int windows,
        params (int Frame, int Remaining, bool Accepted)[] requests) =>
        CommandWindowCapture.Verify(OriginalGame.X2, path, inputs, samples, windows, requests);
}

internal static class CommandWindowCapture
{
    internal static void Verify(OriginalGame game, string path, int inputs, int samples, int windows,
        params (int Frame, int Remaining, bool Accepted)[] requests)
    {
        const int player = 0x09D8, size = 8192;
        bool allowUp = game == OriginalGame.X3;
        string profile = allowUp ? "x3" : "x2";
        Keys Directions(int bits) => ((bits & 1) != 0 ? Keys.RIGHT : Keys.NONE)
            | ((bits & 2) != 0 ? Keys.LEFT : Keys.NONE) | (allowUp && (bits & 8) != 0 ? Keys.UP : Keys.NONE);

        using var scene = File.OpenRead(Directory.Exists(path) ? Path.Combine(path, "scene-memory.bin") : path);
        Assert.Equal((inputs + 1L) * size, scene.Length);
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "movie-wram-receipts.json")));
        string hash = Convert.ToHexStringLower(SHA256.HashData(scene));
        var entry = Assert.Single(manifest.RootElement.GetProperty("movies").EnumerateArray(), row =>
            row.GetProperty("game").GetString() == profile && row.GetProperty("sceneSha256").GetString() == hash);
        Assert.Equal(inputs, entry.GetProperty("inputs").GetInt32());
        scene.Position = 0;

        var previous = new byte[size];
        var current = new byte[size];
        scene.ReadExactly(previous);
        var control = new CommandDashControl();
        var matches = new List<(int Frame, int Remaining, bool Accepted)>();
        int observed = 0, armed = 0;
        for (int frame = 1; frame <= inputs; frame++)
        {
            scene.ReadExactly(current);
            if (current[player + 1] == 2)
            {
                observed++;
                // X2 $08:BAE7 and X3 $04:A8C8 test $1F36. A charge lock at
                // +6E alone leaves the X2 parser running during a Heart Tank pickup.
                bool enabled = previous[player + 1] == 2 && current[0x9CC] != previous[0x9CC] && current[0x1F36] == 0;
                var before = control.Snapshot;
                var pressed = Directions(current[player + 0x3B]);
                if (allowUp && enabled)
                {
                    // JOY1 can change while the player task repeats. Compare
                    // against the last player sample, not the previous video input.
                    var held = Directions(current[0xA9]);
                    var last = Directions(previous[player + 0x37]);
                    Assert.True(Directions(current[player + 0x37]) == held && Directions(current[player + 0x39]) == last
                        && pressed == (held & ~last), $"Sample {frame} direction history");
                }
                control.Advance(pressed, enabled, allowUp, request =>
                {
                    Assert.Equal(before.Direction, request);
                    // These captures identify admission by a new dash state
                    // with the button origin bit clear on the edge itself.
                    bool accepted = previous[player + 2] != current[player + 2] &&
                        (current[player + 2] is 0x14 or 0x54 || allowUp && current[player + 2] == 0x68) &&
                        (current[player + 0x7E] & 0x40) == 0;
                    matches.Add((frame, before.Remaining, accepted));
                    return accepted;
                });
                var after = control.Snapshot;
                if (before.Remaining == 0 && after.Remaining != 0)
                    armed++;
                byte wait = current[player + 0x54], timer = current[player + 0x51];
                var direction = wait == 2 ? Directions(current[player + 0x53]) : Keys.NONE;
                Assert.True(after.Remaining == timer && after.Direction == direction &&
                    wait == (after.Remaining == 0 ? 0 : 2),
                    $"Sample {frame}: got {after}, expected {direction}/{timer} with parser state {wait}.");
            }
            else
                control.Restore(default);
            (previous, current) = (current, previous);
        }
        Assert.Equal(samples, observed);
        Assert.Equal(windows, armed);
        Assert.Equal(requests, matches);
    }
}
