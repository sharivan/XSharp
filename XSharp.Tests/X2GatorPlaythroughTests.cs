using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2GatorPlaythroughTests
{
    private const ArmorParts FullArmor = ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Body | ArmorParts.Legs;

    private static Keys[] LoadPad(bool fullArmor = false)
    {
        var pad = new Keys[fullArmor ? 9369 : 8267];
        var lines = Input("x2-gator-input.csv");
        if (fullArmor) lines = lines.Concat(Input("x2-gator-full-armor-input.csv"));
        foreach (string line in lines)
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

        static IEnumerable<string> Input(string file) =>
            File.ReadLines(Path.Combine(NativeLevelAnimationTests.Root, "docs/parity", file)).Skip(1);
    }

    private static void CheckArmor(int t, Player player, WheelGator boss)
    {
        if (t is 6071 or 6072 or 6073 or 6084 or 6085 or 6099 or 6100)
        {
            var expected = t switch
            {
                6071 => (1005776, 378751, 0, 0),
                6072 => (1005776, 378751, 138, -256),
                6073 => (1005658, 378815, 138, -192),
                6084 => (1005640, 378879, 138, 512),
                6085 => (1005640, 378623, 138, 512),
                6099 => (1005640, 375039, 138, 512),
                _ => (1005264, 375103, -376, 64)
            };
            Assert.Equal((t, expected), (t, (player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8,
                player.ControllerVelocity.X.RawValue >> 8, player.ControllerVelocity.Y.RawValue >> 8)));
        }
        if (t is 1744 or 1745 or 1765 or 1766 or 1767 or 1775 or 1776 or 1788 or 1869 or 1870 or 2215 or 2254
            or 2545 or 2546 or 2553 or 2555 or 2635 or 2664 or 2685 or 2788)
        {
            var charge = player.NativeBusterChargeState;
            var expected = t switch
            {
                1744 => (14, 26, 57, 4, false),
                1745 => (14, 26, 58, 4, true),
                1765 => (14, 26, 78, 4, true),
                1766 => (14, 26, 79, 4, false),
                1767 => (14, 26, 80, 6, false),
                1775 => (14, 26, 88, 6, false),
                1776 => (14, 26, 88, 0, false),
                1788 => (14, 24, 88, 0, false),
                1869 => (13, 24, 71, 4, false),
                1870 => (13, 24, 72, 4, true),
                2215 => (12, 24, 53, 4, false),
                2254 => (12, 24, 32, 4, false),
                2545 => (12, 24, 50, 4, false),
                2546 => (12, 24, 51, 4, false),
                2553 => (12, 24, 57, 0, false),
                2555 => (12, 24, 0, 2, false),
                2635 => (12, 24, 80, 6, false),
                2664 => (12, 24, 108, 0, false),
                2685 => (12, 24, 19, 2, false),
                _ => (12, 22, 108, 0, false)
            };
            Assert.Equal((t, expected), (t, (player.Health.Floor(), (int)boss.Control.Health,
                (int)charge.Counter, (int)charge.Phase, player.TakingDamage)));
        }
        if (t is >= 6549 and <= 6556)
            Assert.Equal((byte)(t < 6555 ? 49 : 50), player.X2TransferImage);
        if (t is >= 6678 and <= 6681)
            Assert.Equal(t < 6681 ? WheelGatorControl.Phase.Drill : WheelGatorControl.Phase.DrillRise, boss.Control.Current);
        if (t is >= 6746 and <= 6768 or >= 7359 and <= 7381)
        {
            int age = t - (t < 7359 ? 6746 : 7359);
            byte image = age switch
            {
                < 4 or 20 or 21 => 77,
                6 or 7 or 10 or 11 or 14 or 15 => 79,
                22 => 0,
                _ => 78
            };
            Assert.Equal((t, (byte?)image), (t, player.X2TransferImage));
        }
    }

    [Theory]
    [InlineData(Keys.NONE, -138, 0, 80)]
    [InlineData(Keys.RIGHT, 138, 376, 192)]
    [InlineData(Keys.LEFT, 138, -376, 0)]
    public void ShortRecoilEntersFallBeforeTheJawsCloseAgain(Keys key, int recoil, int steering, int fraction)
    {
        using var stage = new PackagedStage(true);
        var (player, boss, _) = X2GatorCombatRouteTests.Enter(stage, FullArmor);
        var pad = LoadPad();
        for (int t = 3; t < 1304; t++)
            stage.Tick(t < 1129 ? pad[t] : pad[t] & ~(Keys.LEFT | Keys.RIGHT));
        for (int t = 1304; t <= 1332; t++)
        {
            stage.Tick(key);
            Assert.True(boss.Control.Captured);
            Assert.Equal(t < 1305 ? 15 : 14, player.Health.Floor());
            if (t == 1306)
                Assert.Equal((recoil, -256), (player.ControllerVelocity.X.RawValue >> 8, player.ControllerVelocity.Y.RawValue >> 8));
            if (t >= 1326)
            {
                byte image = t switch { 1326 => 77, < 1331 => 25, 1331 => 26, _ => 51 };
                Assert.Equal((t, (byte?)image), (t, player.X2TransferImage));
            }
            if (t >= 1331)
            {
                Assert.Equal((fraction, 128), ((player.Origin.X.RawValue >> 8) & 255, (player.Origin.Y.RawValue >> 8) & 255));
                Assert.Equal((steering, 1280), (player.ControllerVelocity.X.RawValue >> 8, player.ControllerVelocity.Y.RawValue >> 8));
            }
        }
    }

    [Theory]
    [InlineData(1270, 140)]
    [InlineData(1275, 145)]
    [InlineData(1276, 146)]
    public void ReleasingTheStoredShotInTheBiteConsumesOnlyItsFirstStock(int release, int counter)
    {
        using var stage = new PackagedStage(true);
        var (player, boss, _) = X2GatorCombatRouteTests.Enter(stage, FullArmor);
        var pad = LoadPad();
        for (int t = 3; t <= release; t++)
            stage.Tick(pad[t] | (t >= 1129 && t < release ? Keys.SHOT : Keys.NONE));
        var charge = player.NativeBusterChargeState;
        Assert.Equal(release < 1276, boss.Control.Captured);
        Assert.Equal(counter, charge.Counter);
        Assert.Equal(0, charge.Phase);
        Assert.Equal(0, charge.FirstStored);
        Assert.Equal(1, charge.SecondStored);
        Assert.False(player.NativeArmFiringState.Active);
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
        => RunRoom(originalSlots, fullArmor: false);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FullArmorClearsTheRoomFromCheckpointThroughDeparture(bool originalSlots)
        => RunRoom(originalSlots, fullArmor: true);

    private static void RunRoom(bool originalSlots, bool fullArmor)
    {
        using var stage = new PackagedStage(originalSlots);
        var (player, boss, scroll) = X2GatorCombatRouteTests.Enter(stage, fullArmor ? FullArmor : ArmorParts.None);
        var pad = LoadPad(fullArmor);
        int defeat = fullArmor ? 8337 : 7235;
        int clear = defeat + 644;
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
            if (fullArmor)
            {
                CheckArmor(t, player, boss);
                if (t >= 7747) Assert.Equal(4, player.Health.Floor());
            }
            else
            {
                Assert.Equal(t < 831 ? 16 : t < 3002 ? 14 : t < 6686 ? 12 : 10, player.Health.Floor());
                // Two independent transfers hold the first drill image. The
                // second drill stays in windup for two extra visits.
                if (t is >= 5257 and <= 5259) Assert.Equal(41, boss.CurrentAnimation.CurrentFrame);
                if (t is >= 6347 and <= 6349) Assert.Equal(WheelGatorControl.Phase.DrillWindup, boss.Control.Current);
                if (t == 6350) Assert.Equal(WheelGatorControl.Phase.Charge, boss.Control.Current);
            }
            if (t <= defeat)
            {
                Assert.Equal(t == defeat, boss.Control.Health == 0);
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
                if (t <= clear)
                {
                    int remaining = t <= defeat + 61 ? defeat + 61 - t
                        : t >= clear - 61 && t < clear ? clear - 1 - t : 0;
                    Assert.Equal(remaining, boss.Control.Timer);
                }
                if (t <= defeat + 61)
                    Assert.Equal(fullArmor ? 1686 : 584, scroll.BackgroundCameraPosition.X.Floor());
                if (t >= clear) Assert.Equal(fullArmor ? 25586 : 46610, stage.Game.RNG.Value);
                Assert.Equal(fullArmor ? 80 : 108, player.NativeBusterChargeState.Counter);
                Assert.Equal(0, player.NativeBusterChargeState.Phase);
            }
            Assert.Equal(t < clear ? 0 : 1, clears);
            if (t >= clear)
                Assert.Equal(480 - (t - clear), player.VictoryTimer);
        }
        if (fullArmor)
        {
            Assert.Equal("872f04ec1f81feb3d0a793fe8d7061c277c8e241c0a0b1eede2d6cc8522c974b",
                Convert.ToHexStringLower(SHA256.HashData(motion.ToArray())));
            Assert.Equal("052b9e28fb67980a647c0e56a10adec31f09eae1da82352f18b306906100400c",
                Convert.ToHexStringLower(SHA256.HashData(charge.ToArray())));
            Assert.Equal("d8eee102e4c6ac93100e7fc0a58d0045de9f56ce965aeb986b1c8a7d938541e7",
                Convert.ToHexStringLower(SHA256.HashData(exit.ToArray())));
            Assert.Equal("02ddf0b0fa095882d3be5e4508c977f66f5e3ff03369fe2bfcfbb2082805fc5d",
                Convert.ToHexStringLower(SHA256.HashData(clocks.ToArray())));
            return;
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
