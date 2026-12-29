using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class RexControlTests
{
    private sealed class ProgramFact : FactAttribute
    {
        public ProgramFact()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the private X3 USA program.";
        }
    }

    private static Func<int, bool, int> Program()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int header = image.Length & 32767;
        return (address, single) =>
        {
            int offset = header + (address >> 16 & 127) * 32768 + (address & 32767);
            return single ? image[offset] : image[offset] | image[offset + 1] << 8;
        };
    }

    [ProgramFact]
    public void TheBodySamplesEachPublicationOneEnemyVisitLater()
    {
        // test_x3_rex_events.py --complete admits stage $0A record 45,
        // then supplies camera motion and a stationary player. The fixed
        // cutscene actor does not run in this particular enemy-only probe.
        var read = Program();
        var body = new RexControl();
        body.Start((2432, 512), default, read);
        var timers = new RexTimerControl[3];
        for (int i = 0; i < timers.Length; i++)
        {
            timers[i] = new();
            timers[i].Start(i + 1);
        }
        using var output = new MemoryStream();
        using var writer = new BinaryWriter(output);
        int published = 9;
        var requests = new List<int>();
        var commands = new List<(int, int)>();
        for (int t = 0; t <= 2222; t++)
        {
            int camera = System.Math.Min(2656, 2432 + t);
            if (t != 0 && body.BeginPass(camera, 2576, published, false, false, read))
                body.FinishPass(published, false, false, read);
            if (body.Shot != RexShotKind.None && t <= 664) requests.Add(t);
            if (t <= 107 && body.MovementCommand != 0) commands.Add((t, body.MovementCommand));
            if (t == 108) Assert.True(body.SendPartner);
            if (t == 109) Assert.False(body.SendPartner);
            if (t is >= 1800 and <= 2100)
            {
                Assert.Equal(2794, body.Origin.X.Floor());
                Assert.Equal(0x25, body.Flags);
                Assert.Equal(4, body.Remaining);
                Assert.Equal(RexPhase.Combat, body.Phase);
            }
            if (t == 2101) Assert.Equal(RexPhase.Defeat, body.Phase);
            if (t >= 2102 && t < 2222) Assert.Equal(2222 - t, body.Counter);
            if (t == 2222) break;
            writer.Write((byte)body.Phase);
            writer.Write((byte)body.Action);
            writer.Write((byte)body.Step);
            writer.Write((byte)(body.Origin.X.RawValue >> 8));
            writer.Write((ushort)body.Origin.X.Floor());
            writer.Write((ushort)body.Origin.Y.Floor());
            writer.Write((byte)body.Flags);
            writer.Write((byte)body.Remaining);
            writer.Write((ushort)body.Script);
            writer.Write((byte)body.Image);
            writer.Write((short)(body.Velocity.RawValue >> 8));
            writer.Write(body.PreviousMarker);
            writer.Write((byte)body.Flash);
            writer.Write((byte)body.Counter);
            writer.Write((byte)body.DirectionOrExit);
            writer.Write(body.Attempted);
            writer.Write(body.Shot != RexShotKind.None);
            foreach (var timer in timers)
            {
                if (t != 0 && timer.Advance(true, out _)) published = timer.Remaining;
                writer.Write((ushort)timer.Origin.X.Floor());
                writer.Write((ushort)timer.Origin.Y.Floor());
                writer.Write((ushort)timer.Ticks);
                writer.Write((byte)timer.Remaining);
            }
            writer.Write((byte)published);
            if (t == 1200)
                Assert.Equal("B962A6AAE30FBB1CA202D95A0174D11850A64019849EEF9FB70B2352E1EE11A7",
                    Convert.ToHexString(SHA256.HashData(output.ToArray())));
        }
        Assert.Equal(RexPhase.Released, body.Phase);
        Assert.Equal(new[] { (41, 0x32), (65, 0x33), (105, 0x32) }, commands);
        Assert.Equal(new[] { 480, 516, 532, 548, 564, 580, 596, 612, 660 }, requests);
        Assert.Equal("E56A1A2CD02CDDFA45FD4390D07BA1694F66C53879E25D7364C49FF97515BA0C",
            Convert.ToHexString(SHA256.HashData(output.ToArray())));
    }

    [ProgramFact]
    public void OnlyTheResolvedPlayerWordChoosesFourSteeringAttempts()
    {
        var read = Program();
        foreach (int x in new[] { 2841, 2842, 2847, 2848, 2849, 2855, 2952 })
        {
            var body = new RexControl();
            body.Start((2432, 512), default, read);
            var shots = new List<int>();
            for (int t = 1; t <= 548; t++)
            {
                int playerX = t == 484 ? x : 2576;
                if (body.BeginPass(System.Math.Min(2656, 2432 + t), playerX, 9, false, false, read))
                    body.FinishPass(9, false, false, read);
                if (t == 484) Assert.Equal(x < 2848 ? 120 : 4, body.Counter);
                if (t > 484 && body.Shot != RexShotKind.None) shots.Add(t);
            }
            if (x < 2848) Assert.Equal(new[] { 516, 532, 548 }, shots);
            else
            {
                Assert.Equal(new[] { 496, 512, 528, 544 }, shots);
                Assert.Equal(0, body.Action);
                Assert.Equal(0, body.Step);
            }
        }
    }

    [Fact]
    public void TimerWritersAreIndependentAndTheNinthPatchPublishesNothing()
    {
        var first = new RexTimerControl();
        var last = new RexTimerControl();
        first.Start(1);
        last.Start(3);
        for (int tick = 1; tick <= 2700; tick++)
        {
            bool write = first.Advance(true, out var patch);
            Assert.Equal(tick % 300 == 0, write);
            if (write) Assert.Equal(new Vector(2584, 520 + 16 * (tick / 300 - 1)), patch);
        }
        Assert.True(first.Retiring);
        Assert.Equal(new Vector(2656, 680), first.Origin);
        Assert.Equal(9, last.Remaining);
        Assert.False(last.Advance(false, out _));
        Assert.True(last.Retiring);
        Assert.Equal(300, last.Ticks);
        Assert.Throws<ArgumentOutOfRangeException>(() => last.Start(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => last.Start(4));
    }
}
