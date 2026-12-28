using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2GatorPlaythroughTests
{
    private static Keys[] LoadPad()
    {
        string file = Path.Combine(NativeLevelAnimationTests.Root, "docs/parity/x2-gator-input.csv");
        var pad = new Keys[8267];
        foreach (string line in File.ReadLines(file).Skip(1))
        {
            string[] fields = line.Split(',');
            var key = Enum.Parse<Keys>(fields[0], true);
            int start = int.Parse(fields[1]), end = int.Parse(fields[2]);
            int period = int.Parse(fields[3]), hold = int.Parse(fields[4]);
            Assert.InRange(start, 0, pad.Length - 1);
            Assert.InRange(end, start, pad.Length - 1);
            Assert.InRange(hold, 1, period);
            for (int t = start; t <= end; t++)
                if ((t - start) % period < hold) pad[t] |= key;
        }
        return pad;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ChargeContinuesInTheBiteAndTheDrillDefersBothRecoilRequests(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots);
        var (player, boss, _) = X2GatorCombatRouteTests.Enter(stage);
        var pad = LoadPad();
        var checks = new List<(int Tick, int Player, int Gator, int Charge, int Phase, bool Recoil)>();
        for (int t = 3; t <= 5369; t++)
        {
            // Stay on the ground instead of jumping over the drill.
            stage.Tick(t >= 5254 ? pad[t] & Keys.SHOT : pad[t]);
            if (t is 4905 or 4906 or 4994 or 4995 or 4997 or 5031 or 5105 or 5128 or 5276 or 5277 or 5307 or 5367 or 5368 or 5369)
            {
                var charge = player.NativeBusterChargeState;
                checks.Add((t, player.Health.Floor(), boss.Control.Health, charge.Counter, charge.Phase, player.TakingDamage));
            }
        }
        Assert.Equal(new[]
        {
            (4905, 12, 10, 66, 0, false),
            (4906, 12, 10, 0, 2, false),
            (4994, 12, 10, 88, 6, false),
            (4995, 12, 10, 88, 0, false),
            (4997, 12, 10, 0, 2, false),
            (5031, 12, 10, 34, 4, false),
            (5105, 12, 10, 108, 6, false),
            (5128, 12, 8, 108, 0, false),
            (5276, 9, 8, 15, 2, false),
            (5277, 9, 8, 16, 2, true),
            (5307, 9, 8, 46, 4, false),
            (5367, 9, 7, 27, 4, false),
            (5368, 6, 7, 28, 4, false),
            (5369, 6, 7, 29, 4, true)
        }, checks);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StartingBusterClearsTheRoomFromCheckpointThroughDeparture(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots);
        var (player, boss, scroll) = X2GatorCombatRouteTests.Enter(stage);
        var pad = LoadPad();
        using var motion = new MemoryStream();
        using var output = new BinaryWriter(motion);
        using var charge = new MemoryStream();
        using var exit = new MemoryStream();
        using var departure = new BinaryWriter(exit);
        using var clocks = new MemoryStream();
        using var clock = new BinaryWriter(clocks);
        int clears = 0;
        boss.BossDefeatedEvent += (_, _) => clears++;
        for (int t = 3; t < pad.Length; t++)
        {
            stage.Tick(pad[t]);
            if (t < 539) continue;
            Assert.Same(player, stage.Game.Player);
            Assert.Equal(t < 831 ? 16 : t < 3002 ? 14 : t < 6686 ? 12 : 10, player.Health.Floor());
            if (t <= 7235)
            {
                // Two independent transfers hold the first drill image. The
                // second drill stays in windup for two extra visits.
                if (t is >= 5257 and <= 5259) Assert.Equal(41, boss.CurrentAnimation.CurrentFrame);
                if (t is >= 6347 and <= 6349) Assert.Equal(WheelGatorControl.Phase.DrillWindup, boss.Control.Current);
                if (t == 6350) Assert.Equal(WheelGatorControl.Phase.Charge, boss.Control.Current);
                Assert.Equal(t == 7235, boss.Control.Health == 0);
                X2GatorCombatRouteTests.WriteMotion(output, stage.Game, boss, scroll);
                output.Write((ushort)(player.ControllerVelocity.X.RawValue >> 8));
                output.Write((ushort)(-player.ControllerVelocity.Y.RawValue >> 8));
                charge.WriteByte(player.NativeBusterChargeState.Counter);
                charge.WriteByte(player.NativeBusterChargeState.Phase);
            }
            else
            {
                departure.Write((uint)(player.Origin.X.RawValue >> 8));
                departure.Write((uint)(player.Origin.Y.RawValue >> 8));
                departure.Write((ushort)player.Health.Floor());
                departure.Write((ushort)(player.ControllerVelocity.X.RawValue >> 8));
                departure.Write((ushort)(-player.ControllerVelocity.Y.RawValue >> 8));
                clock.Write((ushort)(byte)ILogicClockSource.GetTick(scroll));
                clock.Write(stage.Game.RNG.Value);
                clock.Write((ushort)scroll.BackgroundCameraPosition.X.Floor());
                if (t <= 7879)
                {
                    int remaining = t <= 7296 ? 7296 - t : t is >= 7818 and <= 7878 ? 7878 - t : 0;
                    Assert.Equal(remaining, boss.Control.Timer);
                }
                if (t is >= 7236 and <= 7296) Assert.Equal(584, scroll.BackgroundCameraPosition.X.Floor());
                if (t >= 7879) Assert.Equal(46610, stage.Game.RNG.Value);
                Assert.Equal(108, player.NativeBusterChargeState.Counter);
                Assert.Equal(0, player.NativeBusterChargeState.Phase);
            }
            Assert.Equal(t < 7879 ? 0 : 1, clears);
            if (t >= 7879)
                Assert.Equal(480 - (t - 7879), player.VictoryTimer);
        }
        Assert.Equal("5ebea83981ea7e4d1bc9daae62203de9613a30d6257e0de933e4dd3d89a6d1d1",
            Convert.ToHexStringLower(SHA256.HashData(motion.ToArray())));
        Assert.Equal("6636950a0bcca0247a1d95dddedf7c90a7b44d6e982294d82fe8720144487a77",
            Convert.ToHexStringLower(SHA256.HashData(charge.ToArray())));
        Assert.Equal("f7c2eb2d9a6a89584ada733d7e47c7197b672966acccf3087759f3dcfa3d697c",
            Convert.ToHexStringLower(SHA256.HashData(exit.ToArray())));
        Assert.Equal("5347bd9ec2c3d302beca575fbdcd37703802cbeca988bbf272f9b0a9d5c7242f",
            Convert.ToHexStringLower(SHA256.HashData(clocks.ToArray())));
    }
}
