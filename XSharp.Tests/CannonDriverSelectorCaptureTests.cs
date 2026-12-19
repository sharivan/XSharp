using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void ExplicitHeavyAndMovementSelectorsMatchNativeBodyAndFiringOrder()
    {
        var rows = Read("selectors-actors").Where(r => r["mode"] == 2).ToArray();
        var first = rows[0];
        int slot = first["slot"];
        var probes = Read("selectors-probe").GroupBy(r => r["frame"] + 1).ToDictionary(g => g.Key, g => g.ToArray());
        var contexts = Read("selectors-services").ToDictionary(r => r["frame"]);
        var allocations = Read("selectors-allocations").Where(r => r["owner"] == slot).GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        var cleanup = Read("selectors-cleanup").Where(r => r["owner"] == slot).GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        var cues = Read("selectors-cues").Where(r => r["slot"] == slot && r["id"] == 12 && r["command"] == 0x24)
            .GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.Select(r => (byte) r["command"]).ToArray());
        var body = new CannonDriverBodyMotion((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])),
            (first["facing"] & 64) != 0 ? Direction.RIGHT : Direction.LEFT, CannonDriver.DecodeDeployment((ushort) first["subtype"]));
        int previous = first["tick"], applied = 0, shots = 0;
        foreach (var row in rows)
        {
            int frame = row["frame"], delta = unchecked((byte) (row["tick"] - previous));
            Assert.InRange(delta, 0, 1);
            foreach (var probe in probes.GetValueOrDefault(frame, []))
            {
                Assert.Equal(slot, probe["slot"]);
                if (probe["offset"] == 0x34)
                {
                    Assert.Equal(probe["before"], body.HeavySelector);
                    body.HeavySelector = (byte) probe["after"];
                }
                else
                {
                    Assert.Equal(0x36, probe["offset"]);
                    Assert.Equal(probe["before"], body.MovementSelector);
                    body.MovementSelector = (byte) probe["after"];
                }
                applied++;
            }
            var expected = new Queue<Dictionary<string, int>>(allocations.GetValueOrDefault(frame, []));
            var actualCues = new List<byte>();
            if (delta != 0)
            {
                foreach (var release in cleanup.GetValueOrDefault(frame, []))
                    body.ReleaseProjectile((byte) release["id"]);
                var context = contexts.GetValueOrDefault(frame);
                Assert.Equal(body.MovementSelector == 2, context is not null);
                if (context is not null)
                    Assert.Equal(row["tick"], context["value"]);
                body.Advance(launch =>
                {
                    Assert.NotEmpty(expected);
                    var allocation = expected.Dequeue();
                    Assert.Equal(allocation["id"], launch.Id);
                    if (allocation["success"] != 0)
                        shots++;
                    return allocation["success"] != 0;
                }, actualCues.Add, (byte) row["tick"], context is null ? default : (context["px"], context["py"]));
            }
            Assert.Empty(expected);
            Assert.Equal(cues.GetValueOrDefault(frame, []), actualCues);
            int[] want = [row["x"], row["y"], row["vx"], row["gravity"], row["facing"] & 64, row["f34"], row["f36"], row["f3d"], row["f3b"], row["f3c"], row["anim"], row["timer"], row["flags"], row["pose"] & 127];
            int[] actual = [body.Origin.X.RawValue>>8,body.Origin.Y.RawValue>>8,unchecked((ushort)body.Horizontal),body.DirectionByte,
                body.Facing==Direction.RIGHT?64:0,body.HeavySelector,body.MovementSelector,body.HeavyStep,body.HeavyCount,body.HeavyTimer,
                body.Animation.ScriptAddress,body.Animation.Remaining,body.Animation.Flags,body.Animation.Frame];
            Assert.True(want.SequenceEqual(actual), $"Selector frame {frame}: expected [{string.Join(',', want)}], actual [{string.Join(',', actual)}]");
            // Native damage reception follows these controls and may change HP
            // (including its pending-hit bit) before the end-of-frame sample.
            previous = row["tick"];
        }
        Assert.Equal(4, applied);
        Assert.Equal(13, shots);
        Assert.Equal(901, rows.Length);
    }
}
