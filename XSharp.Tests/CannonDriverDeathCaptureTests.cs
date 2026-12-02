using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void DestructionMatchesEveryNativeTimerFadeRngEffectSoundAndDrawRequest()
    {
        var rows = Read("death");
        var first = rows[0];
        int slot = first["slot"];
        var events = Read("death-events").GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        var cues = Read("cues").Where(r => r["slot"] == slot && r["id"] == 12 && r["command"] is 0x23 or 0x26)
            .GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.Select(r => (byte) r["command"]).ToArray());
        var death = new CannonDriverDeathMotion((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])),
            (byte) first["timer"], (byte) first["fade"], (byte) first["step"]);
        int draws = 0, effects = 0, randoms = 0, sounds = 0, drops = 0;
        void Advance(int frame, byte tick)
        {
            var expected = new Queue<Dictionary<string, int>>(events.GetValueOrDefault(frame, []));
            var actualCues = new List<byte>();
            int nextRandom = (tick & 15) == 0 ? 1 : 2;
            Dictionary<string, int> Take(int kind)
            {
                Assert.NotEmpty(expected);
                var e = expected.Dequeue();
                Assert.Equal(slot, e["slot"]);
                Assert.Equal(kind, e["kind"]);
                return e;
            }
            death.Advance(tick, () => { randoms++; return (ushort) Take(nextRandom++)["value"]; }, p =>
            {
                var e = Take(4);
                Assert.Equal(e["x"], p.X.Floor());
                Assert.Equal(e["y"], p.Y.Floor());
                // The allocator result follows the request. It does not feed back
                // into this death controller or suppress already consumed RNG.
                Assert.InRange(Take(7)["value"], 0, 1);
                effects++;
            }, cue => { actualCues.Add(cue); sounds++; });
            if (death.RequestsDraw)
            {
                Take(5);
                draws++;
            }
            if (death.RequestsDrop)
            {
                Take(6);
                drops++;
            }
            Assert.Empty(expected);
            Assert.Equal(cues.GetValueOrDefault(frame, []), actualCues);
        }
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            if (i > 0)
            {
                Assert.Equal(1, unchecked((byte) (row["tick"] - rows[i - 1]["tick"])));
                Advance(row["frame"], (byte) row["tick"]);
            }
            int[] want = [row["state"], row["x"], row["y"], row["timer"], row["fade"], row["step"]];
            int[] actual = [death.State, death.Origin.X.RawValue >> 8, death.Origin.Y.RawValue >> 8, death.Timer, death.Fade, death.FadeStep];
            Assert.True(want.SequenceEqual(actual), $"Death frame {row["frame"]}: expected [{string.Join(',', want)}], actual [{string.Join(',', actual)}]");
            Assert.False(death.Finished);
        }
        Advance(rows[^1]["frame"] + 1, unchecked((byte) (rows[^1]["tick"] + 1)));
        Assert.True(death.Finished);
        Assert.Equal(176, rows.Length);
        Assert.Equal(55, randoms);
        Assert.Equal(22, effects);
        Assert.Equal(11, sounds);
        Assert.Equal(126, draws);
        Assert.Equal(1, drops);
    }
}
