using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void IntroHeavyProjectilesMatchNativeTerrainReceiverDrawAndExplosionPhases()
    {
        var contexts = Read("heavy-receivers").GroupBy(r => (r["frame"], r["slot"]))
            .ToDictionary(g => g.Key, g => g.ToDictionary(r => r["site"]));
        int records = 0, effects = 0, allocations = 0;
        foreach (var life in Read("heavy-receiver-actors").GroupBy(r => r["life"]))
        {
            var rows = life.ToArray();
            var first = rows[0];
            var model = new CannonDriverHeavyMotion((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])),
                unchecked((short) first["vx"]), (byte) first["timer"]);
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                var ctx = contexts.GetValueOrDefault((row["frame"], row["slot"]), []);
                var queried = new HashSet<int>();
                byte Query(int site)
                {
                    Assert.True(ctx.TryGetValue(site, out var input), $"Native frame {row["frame"]} did not call {site:X6}.");
                    Assert.True(queried.Add(site));
                    return (byte) input["result"];
                }
                if (i > 0)
                {
                    Assert.Equal(rows[i - 1]["frame"] + 1, row["frame"]);
                    model.Advance(() => { allocations++; return Query(0x02D6B0) != 0; }, p =>
                    {
                        var input = ctx[0x02D6F0];
                        Assert.Equal(input["x"], p.X.RawValue >> 8);
                        Assert.Equal(input["y"], p.Y.RawValue >> 8);
                        Assert.Equal(0, input["offsetX"]);
                        Assert.Equal(0, input["offsetY"]);
                        return Query(0x02D6F0);
                    }, () => Query(0x02D682) != 0, () => Query(0x02D688) != 0, () => Query(0x02D68E) != 0);
                }
                foreach (int site in new[] { 0x02D6B0, 0x02D6F0, 0x02D682, 0x02D688, 0x02D68E })
                    Assert.Equal(ctx.ContainsKey(site), queried.Contains(site));
                int[] expected = [row["mode"], row["state"], row["step"], row["x"], row["y"], row["timer"], row["remaining"], row["flags"], row["pose"] & 127, row["anim"], row["damage"]];
                int[] actual = [model.Routine,model.State,model.Step,model.Origin.X.RawValue>>8,model.Origin.Y.RawValue>>8,
                    model.Timer,model.Animation.Remaining,model.Animation.Flags,model.Animation.Frame,model.Animation.ScriptAddress,model.ContactDamage];
                Assert.True(expected.SequenceEqual(actual), $"Heavy life {life.Key}, frame {row["frame"]}: [{string.Join(',', expected)}] != [{string.Join(',', actual)}]");
                Assert.Equal(row["collider"] == 0xDDF6, model.ExplosionInitialized);
                Assert.Equal(ctx.ContainsKey(0x02D692), model.RequestsDraw);
                Assert.Equal(ctx.ContainsKey(0x02D739), model.RequestsExplosion);
                if (model.RequestsExplosion)
                    effects++;
                records++;
            }
            model.Advance(() => throw new InvalidOperationException("Allocation during removal."));
            Assert.True(model.Finished);
        }
        Assert.Equal(125, records);
        Assert.Equal(3, effects);
        Assert.Equal(3, allocations);
    }
}
