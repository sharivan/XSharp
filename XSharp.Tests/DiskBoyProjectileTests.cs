using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class DiskBoyProjectileTests
{
    [Fact]
    public void DiskMatchesAllNativePassBrakePauseAndAimedFlightRecords()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "disk-boy-actors.csv"))
            .Skip(1).Select(s => s.Split(',').Where((_, i) => i != 1).Select(int.Parse).ToArray())
            .Where(r => r[2] == 32 && r[3] == 2).ToArray();
        int compared = 0, shots = 0;
        foreach (var group in rows.GroupBy(r => r[1]))
        {
            DiskBoyProjectileMotion? model = null;
            int previous = 0;
            foreach (var r in group)
            {
                if (model == null || r[0] - previous > 1)
                {
                    // Each native allocation initializes from the captured owner's integer position.
                    var facing = (r[16] & 64) != 0 ? Direction.RIGHT : Direction.LEFT;
                    model = new((FixedSingle.FromSubpixels(r[6]) - 36 * facing.GetHorizontalSignal(), FixedSingle.FromSubpixels(r[7]) + 10), facing);
                    previous = r[0];
                    shots++;
                }
                if (r[0] != previous)
                    model.Advance((r[26], r[27]));
                int[] expected = [r[6], r[7], r[4], r[8], r[9], r[10], r[12], r[13], r[14] & 127, r[15]];
                int[] actual = [Raw(model.Origin.X), Raw(model.Origin.Y), model.State, unchecked((ushort)Raw(model.Velocity.X)),
                    unchecked((ushort)-Raw(model.Velocity.Y)), model.Gravity, model.Animation.ScriptAddress,
                    model.Animation.Remaining, model.Animation.Frame, model.Animation.Flags];
                Assert.True(expected.SequenceEqual(actual), $"Disk frame {r[0]} expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
                previous = r[0];
                compared++;
            }
        }
        Assert.Equal(300, compared);
        Assert.Equal(3, shots);
    }
    private static int Raw(FixedSingle value)
    {
        return value.RawValue >> 8;
    }
}
