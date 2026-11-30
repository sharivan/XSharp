using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void LightProjectilesMatchNativeSteeringLifetimeEffectAndCleanupUnderTheExplicitSelectorProbe()
    {
        var lives = new List<List<Dictionary<string, int>>>();
        var active = new Dictionary<int, List<Dictionary<string, int>>>();
        foreach (var row in Read("light-actors").Where(r => r["id"] == 2))
        {
            int slot = row["slot"];
            if (row["mode"] == 0)
            {
                active[slot] = [];
                lives.Add(active[slot]);
            }
            Assert.True(active.ContainsKey(slot));
            active[slot].Add(row);
        }
        var services = Read("light-services").GroupBy(r => (r["frame"], r["slot"]))
            .ToDictionary(g => g.Key, g => g.ToDictionary(r => r["service"]));
        var effects = Read("light-cues").Where(r => r["id"] == 2 && r["command"] == 0x23).Select(r => (r["frame"], r["slot"])).ToHashSet();
        var cleanup = Read("light-cleanup").Where(r => r["id"] == 2).Select(r => (r["frame"], r["slot"])).ToHashSet();
        var data = CannonDriver.Data.Art.OriginalAnimation;
        int records = 0, explosions = 0, aims = 0;
        foreach (var life in lives)
        {
            var rows = life.Where(r => r["mode"] != 0).ToArray();
            var first = rows[0];
            var shot = new CannonDriverLightMotion((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])),
                unchecked((short) first["vx"]), unchecked((short) first["vy"]));
            int previous = first["tick"];
            foreach (var row in rows)
            {
                int frame = row["frame"], slot = row["slot"], delta = unchecked((byte) (row["tick"] - previous));
                Assert.InRange(delta, 0, 1);
                if (delta != 0)
                {
                    var input = services.GetValueOrDefault((frame, slot), []);
                    Vector player = Vector.NULL_VECTOR;
                    if (input.TryGetValue(6, out var aim))
                    {
                        player = (aim["px"], aim["py"]);
                        Assert.Equal(aim["value"], NativeAim32.Select((ushort) shot.Origin.X.Floor(), (ushort) shot.Origin.Y.Floor(),
                            (ushort) player.X.Floor(), (ushort) player.Y.Floor(), i => (byte) data.Read(0x06B04F + i, true)));
                        aims++;
                    }
                    bool Flag(int service) => input.TryGetValue(service, out var result) && result["value"] != 0;
                    var queried = new HashSet<int>();
                    byte Query(int service)
                    {
                        Assert.True(input.ContainsKey(service));
                        Assert.True(queried.Add(service));
                        return (byte) input[service]["value"];
                    }
                    shot.Advance(() => { queried.Add(6); return player; }, () => Query(9) != 0, _ => Query(7), () => Query(8) != 0);
                    foreach (int service in new[] { 6, 7, 8, 9 })
                        Assert.Equal(input.ContainsKey(service), queried.Contains(service));
                    Assert.Equal(input.ContainsKey(8) && !Flag(8) && shot.Lifetime != 0, shot.RequestsDraw);
                }
                Assert.Equal(effects.Contains((frame, slot)), shot.RequestsEffect);
                if (shot.RequestsEffect)
                    explosions++;
                int timer = shot.Routine == 4 && shot.Step == 2 ? shot.EffectTimer : shot.Lifetime;
                int[] want = [row["x"], row["y"], row["vx"], row["vy"], row["mode"], row["state"], row["f39"] + (row["f3a"] << 8), row["f3d"]];
                int[] actual = [shot.Origin.X.RawValue>>8,shot.Origin.Y.RawValue>>8,unchecked((ushort)(shot.Velocity.X.RawValue>>8)),
                    unchecked((ushort)-(shot.Velocity.Y.RawValue>>8)),shot.Routine,shot.Step,shot.Heading,timer];
                Assert.True(want.SequenceEqual(actual), $"Light slot {slot}, frame {frame}: expected [{string.Join(',', want)}], actual [{string.Join(',', actual)}]");
                Assert.Equal(17, row["pose"] & 127);
                Assert.Equal(3, row["timer"]);
                Assert.Equal(128, row["flags"]);
                previous = row["tick"];
                records++;
            }
            Assert.Contains((rows[^1]["frame"] + 1, rows[^1]["slot"]), cleanup);
            shot.Advance(Vector.NULL_VECTOR);
            Assert.True(shot.Finished);
        }
        Assert.Equal(32, lives.Count);
        Assert.Equal(2555, records);
        Assert.Equal(1883, aims);
        Assert.Equal(32, explosions);
    }
}
