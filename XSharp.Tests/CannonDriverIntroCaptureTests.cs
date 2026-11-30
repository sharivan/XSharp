using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void IntroductoryBodyMatchesNativeControlsEffectsRngAndLandingFromNewGame()
    {
        // Include the lethal update: intro control still ran before the damage
        // receiver changed the routine. The following death initializer is separate.
        var rows = Read("intro-actors").Where(r => r["mode"] == 2 || r["mode"] == 4 && r["state"] == 0).ToArray();
        var first = rows[0];
        int slot = first["slot"];
        var contexts = Read("intro-contexts").ToDictionary(r => r["frame"]);
        var floors = Read("intro-floors").ToDictionary(r => r["frame"]);
        var floorInputs = Read("intro-floor-inputs").ToDictionary(r => r["frame"]);
        var floorProbes = Read("intro-floor-probes").GroupBy(r => r["frame"])
            .ToDictionary(g => g.Key, g => g.ToArray());
        var events = Read("intro-events").GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        var allocations = Read("intro-allocations").Where(r => r["owner"] == slot).GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        var cleanup = Read("intro-cleanup").Where(r => r["owner"] == slot).GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        var cues = Read("intro-cues").Where(r => r["slot"] == slot && r["id"] == 12 && r["command"] is 0x23 or 0x26 or 0x24)
            .GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.Select(r => (byte) r["command"]).ToArray());
        var damageFlashes = Read("intro-cues").Where(r => r["slot"] == slot && r["command"] == 0x20).Select(r => r["frame"]).ToHashSet();
        var body = new CannonDriverIntroMotion((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])));
        int previous = first["tick"], pieces = 0, ambient = 0, bursts = 0, randoms = 0, shakes = 0, shots = 0, terrainQueries = 0;
        foreach (var row in rows)
        {
            int frame = row["frame"], delta = unchecked((byte) (row["tick"] - previous));
            Assert.InRange(delta, 0, 1);
            var expected = new Queue<Dictionary<string, int>>(events.GetValueOrDefault(frame, []));
            var expectedShots = new Queue<Dictionary<string, int>>(allocations.GetValueOrDefault(frame, []));
            var actualCues = new List<byte>();
            Dictionary<string, int> Take(int kind)
            {
                Assert.NotEmpty(expected);
                var e = expected.Dequeue();
                Assert.Equal(slot, e["slot"]);
                Assert.Equal(kind, e["kind"]);
                return e;
            }
            if (delta != 0)
            {
                foreach (var release in cleanup.GetValueOrDefault(frame, []))
                    body.ReleaseHeavyProjectile();
                var context = contexts[frame];
                Assert.Equal(row["tick"], context["tick"]);
                var probes = new Queue<Dictionary<string, int>>(floorProbes.GetValueOrDefault(frame, []));
                if (floorInputs.TryGetValue(frame, out var input))
                {
                    Assert.Equal(0xC2B0, input["collider"]);
                    Assert.Equal(new[] { 244, 240, 16, 16, 0 }, new[] { input["centerX"], input["centerY"], input["halfWidth"], input["halfHeight"], input["inset"] });
                    Assert.Equal(input["previousX"], body.Origin.X.Floor());
                    Assert.Equal(input["previousY"], body.Origin.Y.Floor());
                }
                body.AdvanceOnTerrain((byte) context["tick"], context["scene"] != 0, p =>
                {
                    var e = Take(10);
                    Assert.Equal(p, e["x"]);
                    pieces++;
                    return e["value"] != 0;
                },
                () => Take(1)["value"] != 0, () =>
                {
                    Assert.NotEmpty(expected);
                    Assert.Contains(expected.Peek()["kind"], new[] { 2, 3, 5, 6, 7 });
                    randoms++;
                    return (ushort) expected.Dequeue()["value"];
                }, p =>
                {
                    var e = Take(4);
                    Assert.Equal(e["x"], p.X.Floor());
                    Assert.Equal(e["y"], p.Y.Floor());
                    ambient++;
                }, p =>
                {
                    var e = Take(8);
                    Assert.Equal(e["x"], p.X.Floor());
                    Assert.Equal(e["y"], p.Y.Floor());
                    Take(9);
                    bursts++;
                }, p =>
                {
                    Assert.NotEmpty(probes);
                    var probe = probes.Dequeue();
                    terrainQueries++;
                    Assert.Equal(probe["x"], p.X.Floor());
                    Assert.Equal(probe["y"], p.Y.Floor());
                    return (byte) probe["terrain"];
                }, s =>
                {
                    Assert.NotEmpty(expectedShots);
                    var e = expectedShots.Dequeue();
                    Assert.Equal(1, s.Id);
                    if (e["success"] != 0)
                        shots++;
                    return e["success"] != 0;
                }, actualCues.Add);
                Assert.Empty(probes);
                if (floors.TryGetValue(frame, out var floor))
                {
                    Assert.Equal(floor["x"], body.Origin.X.RawValue >> 8);
                    Assert.Equal(floor["y"], body.Origin.Y.RawValue >> 8);
                    Assert.Equal((floor["contact"] & 4) != 0, body.RequestsShake);
                }
                if (body.RequestsShake)
                {
                    Assert.Equal(30, Take(11)["value"]);
                    shakes++;
                }
                // D4A restores saved resource flags before every control. Scene
                // release and accepted nonlethal damage clear0E for one update.
                int resourceFlags = first["facing"];
                if (body.ClearsResourceFlags || damageFlashes.Contains(frame))
                    resourceFlags &= ~0x0E;
                Assert.Equal(row["facing"], resourceFlags);
            }
            Assert.Empty(expected);
            Assert.Empty(expectedShots);
            Assert.Equal(cues.GetValueOrDefault(frame, []), actualCues);
            int[] want = [row["x"], row["y"], row["step"], row["vx"], row["upward"], row["gravity"], row["timer"], row["heavyCount"], row["heavyTimer"], row["anim"], row["remaining"], row["pose"] & 127, row["flags"]];
            int[] actual = [body.Origin.X.RawValue>>8,body.Origin.Y.RawValue>>8,body.Step,unchecked((ushort)body.Horizontal),unchecked((ushort)body.Upward),body.Gravity,
                body.Timer,body.HeavyCount,body.HeavyTimer,body.Animation.ScriptAddress,body.Animation.Remaining,body.Animation.Frame,body.Animation.Flags];
            Assert.True(want.SequenceEqual(actual), $"Intro frame {frame}: expected [{string.Join(',', want)}], actual [{string.Join(',', actual)}]");
            previous = row["tick"];
        }
        Assert.Equal(441, rows.Length);
        Assert.Equal(24, floors.Count);
        Assert.Equal(8, pieces);
        Assert.Equal(1, shakes);
        Assert.Equal(3, shots);
        Assert.Equal(108, ambient);
        Assert.Equal(3, bursts);
        Assert.Equal(224, randoms);
        Assert.Equal(142, terrainQueries);
    }
}
