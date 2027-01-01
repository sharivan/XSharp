using System.Buffers.Binary;
using System.Security.Cryptography;

using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X2Cf0HatchStageTests
{
    [Theory]
    [InlineData(0, 2, true, true)]
    [InlineData(0, 2, true, false)]
    [InlineData(0, 2, false, true)]
    [InlineData(1, 0, true, true)]
    [InlineData(5, 0, false, true)]
    public void OnlyHeldFireCarriesOverFromTheStationaryPlayerVisit(
        int number, ushort point, bool stationary, bool moving)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(number, point);
        var game = stage.Game;
        game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)0, OriginalGame.X2));
        for (int i = 0; i < 480 && game.Player?.Spawning != true; ++i)
            stage.Tick(stationary ? Keys.SHOT : Keys.NONE);
        var x = game.Player;
        Assert.True(x.Spawning && !x.Alive);
        for (int visit = 0; visit < 2; visit++)
        {
            stage.Tick(moving ? Keys.SHOT : Keys.NONE);
            Assert.True(x.Alive && x.PlayerSpawning && !x.Shooting);
            Assert.Equal(moving && !stationary && visit == 0, x.PressedShot);
            Assert.Equal((byte)(moving ? visit + (stationary ? 1 : 0) : 0), x.NativeWeaponChargeCounter);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ArrivalAtTheFloorDoorKeepsTheBeamAndHandsOffToAPlayableFall(bool charged) =>
        CheckHandoff(charged, null);

    [BizHawkCaptureTheory("XSHARP_TEST_X2_CF0")]
    [InlineData("normal", 6865, "63B2198FB76559FE4035B5D8CF7F66C9165C2D4AA793B20B9E76FC2250F76A22")]
    public void TheChargedRetryMatchesTheFirstFallThroughAssembly(string route, int first, string digest)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CF0")!, route);
        var observations = Enumerable.Range(first, 83)
            .Select(n => File.ReadAllBytes(Path.Combine(root, $"{n}-WRAM.bin"))).ToArray();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (byte[] ram in observations)
        {
            Assert.Equal(8192, ram.Length);
            hash.AppendData(ram);
        }
        Assert.Equal(digest, Convert.ToHexString(hash.GetHashAndReset()));
        CheckHandoff(true, observations);
    }

    private static void CheckHandoff(bool charged, byte[][]? observations)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(0, 2);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)15, OriginalGame.X2));
        var held = charged ? Keys.SHOT : Keys.NONE;
        for (int i = 0; i < 480 && game.Player?.CrossingBossDoor != true; i++)
        {
            stage.Tick(held);
            if (game.Player is { PlayerSpawning: true } beam)
            {
                int step = beam.Origin.Y.Floor() / 8;
                Assert.Equal((byte)(charged ? step : 0), beam.NativeWeaponChargeCounter);
                Assert.Equal((byte)(!charged || step < 20 ? 0 : step < 80 ? 4 : 2), beam.NativeBusterChargePaletteLevel);
            }
        }
        var x = game.Player;
        Assert.NotNull(x);
        Assert.True(x.CrossingBossDoor);
        Assert.Equal(PlayerState.SPAWN, x.State);
        Assert.Equal(736, x.Origin.Y.Floor());
        byte? count = x.NativeWeaponChargeCounter;
        Assert.Equal((byte)(charged ? 92 : 0), count);
        for (int i = 0; i < 320 && x.CrossingBossDoor; i++)
        {
            Assert.True(x.PlayerSpawning && x.InputLocked);
            Assert.Equal("Spawn", x.CurrentAnimationName);
            stage.Tick(held);
        }

        Assert.False(x.CrossingBossDoor);
        Assert.Equal(PlayerState.FALL, x.State);
        Assert.False(x.PlayerSpawning);
        Assert.Equal(0, x.Velocity.Y.RawValue);
        Assert.Equal(811 * 256 + 192, x.Origin.Y.RawValue >> 8);
        Assert.True(x.GetGravity() > 0);
        // The floor hold ended after the trigger visit. The command
        // reaches the destination before the limit and then the viewport.
        var bounds = Assert.Single(game.Entities.OfType<NativeCameraBoundsController>(), c => c.Alive);
        Assert.Equal(767, game.Camera.Top.Floor());
        Assert.Equal(767, bounds.EffectiveBounds.MinY);
        Assert.Equal(768, bounds.RequestedBounds.MinY);
        var boss = Assert.Single(game.Entities.OfType<Mechaniloid>(), enemy => enemy.Alive);
        int height = 811 * 256 + 192;
        for (int i = 0; i < 600 && boss.Control.State != MechaniloidControl.Phase.Battle; i++)
        {
            Assert.True(x.InputLocked);
            Assert.False(x.Shooting);
            Assert.Equal(count, x.NativeWeaponChargeCounter);
            stage.Tick(held);
            if (i < 83)
            {
                // Index zero is the first $1E update. $07:937B polls
                // the graphics owner before this visit's slot-one service.
                int admitted = charged ? 47 : 46;
                int age = i - admitted;
                var phase = age switch
                {
                    < 0 => MechaniloidControl.Phase.Loading,
                    < 33 => MechaniloidControl.Phase.Wait,
                    < 35 => MechaniloidControl.Phase.Assemble,
                    _ => MechaniloidControl.Phase.Intro
                };
                Assert.Equal(phase, boss.Control.State);
                if (phase == MechaniloidControl.Phase.Wait)
                    Assert.Equal(33 - age, boss.Control.Timer);
                if (phase == MechaniloidControl.Phase.Assemble)
                    Assert.Equal(age - 33, boss.Control.Step);
                Assert.Equal(age >= 35, boss.BackgroundVisible);
                if (observations != null)
                {
                    var ram = observations[i];
                    int Word(int a) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(a));
                    Assert.Equal((209 + i) & 255, ram[0x9CC]);
                    Assert.Equal((Word(0x9DD) << 8) | ram[0x9DC], x.Origin.X.RawValue >> 8);
                    Assert.Equal((Word(0x9E0) << 8) | ram[0x9DF], x.Origin.Y.RawValue >> 8);
                    Assert.Equal(-(short)Word(0x9F4), x.Velocity.Y.RawValue >> 8);
                    Assert.Equal(Word(0x1E60), game.Camera.Top.Floor());
                    Assert.Equal(ram[0xA2F], x.NativeWeaponChargeCounter);
                    Assert.Equal(ram[0xA33], x.NativeBusterChargePaletteLevel);
                    Assert.Equal(ram[0x9DB] == 4, x.Standing);
                    Assert.Equal(ram[0xD19], boss.Control.State switch
                    {
                        MechaniloidControl.Phase.Loading => 2,
                        MechaniloidControl.Phase.Wait => 4,
                        MechaniloidControl.Phase.Assemble => 6 + 2 * boss.Control.Step,
                        MechaniloidControl.Phase.Intro => 10,
                        _ => throw new InvalidOperationException()
                    });
                    if (boss.Control.State == MechaniloidControl.Phase.Wait)
                        Assert.Equal(ram[0xD4B], boss.Control.Timer);
                }

                // $1E sets up the fall on its first visit. The displacement
                // uses the unclamped speed and the floor snaps to half a pixel.
                int step = System.Math.Min(i * 64, 1472);
                height = System.Math.Min(height + step, 1183 * 256 + 128);
                Assert.Equal(height, x.Origin.Y.RawValue >> 8);
                Assert.Equal(System.Math.Min(step, 1408), x.Velocity.Y.RawValue >> 8);
                Assert.Equal(i < 77 ? PlayerState.FALL : PlayerState.STAND, x.State);
                Assert.Equal(i < 77 ? "Falling" : "Stand", x.CurrentAnimationName);
                Assert.Equal(768, bounds.EffectiveBounds.MinY);
                Assert.Equal(System.Math.Max(i == 0 ? 767 : 768, (height >> 8) - 128), game.Camera.Top.Floor());
            }
        }
        Assert.Equal(MechaniloidControl.Phase.Battle, boss.Control.State);
        Assert.False(x.InputLocked);
        Assert.True(x.Landed && x.Standing);
        Assert.Equal(1183, x.Origin.Y.Floor());
        Assert.Equal(count, x.NativeWeaponChargeCounter);
        if (!charged)
        {
            // Jump into a live part. Leaving the arrival flag set also
            // disables gravity during recoil, carrying X to the ceiling.
            var health = x.Health;
            for (int tick = 0; tick < 75 && x.Health == health; tick++)
                stage.Tick(Keys.RIGHT | (tick is >= 14 and < 43 ? Keys.JUMP : Keys.NONE));
            Assert.True(x.Health < health && x.TakingDamage);
            Assert.True(x.Velocity.Y < 0 && x.GetGravity() > 0);
            bool descending = false;
            for (int i = 0; i < 55 && !x.Landed; i++)
            {
                stage.Tick();
                descending |= x.Velocity.Y > 0;
            }
            Assert.True(descending && x.Landed);
            for (int i = 0; i < 6; i++) stage.Tick();
        }

        var left = x.Origin.X;
        for (int i = 0; i < 10; i++)
        {
            stage.Tick(Keys.LEFT | held);
            if (charged) Assert.Equal((byte)(93 + i), x.NativeWeaponChargeCounter);
        }
        Assert.True(x.Origin.X < left);
        Assert.False(x.Shooting);
        stage.Tick(charged ? Keys.NONE : Keys.SHOT);
        Assert.True(x.Shooting);
    }
}
