using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void ActiveBodyMatchesEveryAcceptedNativeFrameWithRecordedAllocationAndCleanupContexts()
    {
        CompareBodyCapture("", 0);
    }

    [Fact]
    public void HeavyAndLightBodyControlsMatchTheNativeSelectorProbeWithoutMixingTheirLiveCounts()
    {
        CompareBodyCapture("light-", 32);
    }

    private static void CompareBodyCapture(string prefix, int expectedLightShots)
    {
        var actors = Read(prefix + "actors");
        var rows = actors.Where(r => r["id"] == 12 && r["mode"] == 2).ToArray();
        var first = rows[0];
        int slot = first["slot"];
        var allocations = Read(prefix + "allocations").Where(r => r["owner"] == slot).GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        var cleanup = Read(prefix + "cleanup").Where(r => r["owner"] == slot).GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        Dictionary<int, Dictionary<string, int>> probes = prefix.Length == 0 ? [] : Read(prefix + "probe").ToDictionary(r => r["frame"] + 1);
        int applied = 0;
        // Hit/death cues are retained in the capture but belong to the receiver/effect adapter,
        // not this body's active firing controller.
        var nativeCues = Read(prefix + "cues").Where(r => r["slot"] == slot && r["id"] == 12 && r["command"] is 0x24 or 1).GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.Select(r => (byte) r["command"]).ToArray());
        var model = new CannonDriverBodyMotion((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])),
            (first["facing"] & 64) != 0 ? Direction.RIGHT : Direction.LEFT, CannonDriver.DecodeDeployment((ushort) first["subtype"]));
        int previous = first["tick"], shots = 0, lightShots = 0;
        foreach (var row in rows)
        {
            int frame = row["frame"], delta = unchecked((byte) (row["tick"] - previous));
            Assert.InRange(delta, 0, 1);
            if (probes.TryGetValue(frame, out var probe))
            {
                Assert.Equal(slot, probe["slot"]);
                Assert.Equal(0x35, probe["offset"]);
                Assert.Equal(probe["before"], model.LightSelector);
                model.LightSelector = (byte) probe["after"];
                applied++;
            }
            var expected = new Queue<Dictionary<string, int>>(allocations.GetValueOrDefault(frame, []));
            var cues = new List<byte>();
            if (delta != 0)
            {
                foreach (var released in cleanup.GetValueOrDefault(frame, []))
                    model.ReleaseProjectile((byte) released["id"]);
                model.Advance(shot =>
                {
                    Assert.NotEmpty(expected);
                    var allocation = expected.Dequeue();
                    Assert.Equal(allocation["id"], shot.Id);
                    if (allocation["success"] != 0)
                    {
                        if (shot.Id == 1)
                            shots++;
                        else
                            lightShots++;
                    }
                    return allocation["success"] != 0;
                }, cues.Add);
            }
            Assert.Empty(expected);
            Assert.Equal(nativeCues.GetValueOrDefault(frame, []), cues);
            int[] want = [row["x"], row["y"], row["f3d"], row["f3b"], row["f3c"], row["f37"], row["f38"], row["f35"], row["anim"], row["timer"], row["flags"], row["pose"] & 127];
            int[] actual = [model.Origin.X.RawValue>>8,model.Origin.Y.RawValue>>8,model.HeavyStep,model.HeavyCount,model.HeavyTimer,
                model.LightCount,model.LightTimer,model.LightSelector,model.Animation.ScriptAddress,model.Animation.Remaining,model.Animation.Flags,model.Animation.Frame];
            Assert.True(want.SequenceEqual(actual), $"Native frame {frame}: expected [{string.Join(',', want)}], actual [{string.Join(',', actual)}]");
            previous = row["tick"];
        }
        Assert.Equal(917, rows.Length);
        Assert.Equal(23, shots);
        Assert.Equal(expectedLightShots, lightShots);
        Assert.Equal(probes.Count, applied);
    }

    [Fact]
    public void HeavyProjectilesMatchTheNativeHelperTraceThroughFlightImpactAndCleanup()
    {
        var lives = new List<List<Dictionary<string, int>>>();
        foreach (var row in Read("actors").Where(r => r["id"] == 1))
        {
            if (row["mode"] == 0)
                lives.Add([]);
            Assert.NotEmpty(lives);
            lives[^1].Add(row);
        }
        var services = Read("heavy-services").GroupBy(r => (r["frame"], r["slot"]))
            .ToDictionary(g => g.Key, g => g.ToDictionary(r => r["service"], r => r["value"]));
        var explosions = Read("cues").Where(r => r["id"] == 1 && r["command"] == 0x23)
            .Select(r => (r["frame"], r["slot"])).ToHashSet();
        var cleanup = Read("cleanup").Where(r => r["id"] == 1).Select(r => (r["frame"], r["slot"])).ToHashSet();
        int records = 0, effects = 0;
        foreach (var life in lives)
        {
            var rows = life.Where(r => r["mode"] != 0).ToArray();
            var first = rows[0];
            var shot = new CannonDriverHeavyMotion((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])),
                unchecked((short) first["vx"]), (byte) first["f39"]);
            int previous = first["tick"];
            foreach (var row in rows)
            {
                int frame = row["frame"], slot = row["slot"], delta = unchecked((byte) (row["tick"] - previous));
                Assert.InRange(delta, 0, 1);
                if (delta != 0)
                {
                    var input = services.GetValueOrDefault((frame, slot), []);
                    bool allocated = false;
                    shot.Advance(() =>
                    {
                        Assert.True(input.ContainsKey(1), $"Unrecorded trail allocation at native frame {frame}.");
                        allocated = true;
                        return input[1] != 0;
                    }, (byte) input.GetValueOrDefault(2), input.GetValueOrDefault(3) != 0, input.GetValueOrDefault(4) != 0, input.GetValueOrDefault(5) != 0);
                    Assert.Equal(input.ContainsKey(1), allocated);
                }
                Assert.Equal(explosions.Contains((frame, slot)), shot.RequestsExplosion);
                if (shot.RequestsExplosion)
                    effects++;
                int[] want = [row["x"], row["y"], row["vx"], row["mode"], row["state"], row["step"], row["f39"], row["anim"], row["timer"], row["flags"], row["pose"] & 127];
                int[] actual = [shot.Origin.X.RawValue>>8,shot.Origin.Y.RawValue>>8,unchecked((ushort)shot.Horizontal),shot.Routine,shot.State,shot.Step,
                    shot.Timer,shot.Animation.ScriptAddress,shot.Animation.Remaining,shot.Animation.Flags,shot.Animation.Frame];
                Assert.True(want.SequenceEqual(actual), $"Projectile slot {slot}, native frame {frame}: expected [{string.Join(',', want)}], actual [{string.Join(',', actual)}]");
                previous = row["tick"];
                records++;
            }
            Assert.Contains((rows[^1]["frame"] + 1, rows[^1]["slot"]), cleanup);
            shot.Advance(() => throw new InvalidOperationException("Cleanup allocated another trail."));
            Assert.True(shot.Finished);
        }
        Assert.Equal(23, lives.Count);
        Assert.Equal(620, records);
        Assert.Equal(23, effects);
    }

    private static Dictionary<string, int>[] Read(string name)
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies", "cannon-driver-" + name + ".csv"));
        var fields = lines[0].Split(',');
        return lines.Skip(1).Select(line => line.Split(',').Select((value, i) => (value, i)).Where(p => fields[p.i] != "pool")
            .ToDictionary(p => fields[p.i], p => int.Parse(p.value))).ToArray();
    }
}
