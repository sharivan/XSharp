using System.Buffers.Binary;
using System.Reflection;
using System.Security.Cryptography;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class TurnCannonTests
{
    private sealed class CaptureCannon : TurnCannon
    {
        public List<(Vector Origin, Vector Velocity, Vector Smoke)> Shots { get; } = [];
        protected override EntityReference<TurnCannonShot> Shoot(Vector origin, Vector velocity, Vector smokeOrigin)
        {
            Shots.Add((origin, velocity, smokeOrigin));
            return null!;
        }
    }

    private static void Tick(TurnCannon cannon, bool diagonal, long frame)
    {
        // Exercise the production callback at an absolute entity age, independent of per-state counter resets.
        long phaseStart = diagonal ? TurnCannonCycle.TurningToDiagonalFrames
            : TurnCannonCycle.TurningToDiagonalFrames + TurnCannonCycle.ShootingFrames + TurnCannonCycle.TurningToHorizontalFrames;
        typeof(Entity).GetProperty(nameof(Entity.FrameCounter))!.SetValue(cannon, phaseStart + frame);
        string method = diagonal ? "OnShootingDiagonally" : "OnShootingHorizontally";
        typeof(TurnCannon).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(cannon, [null, frame]);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void ShootingCallbackUsesOriginalBarrelsVelocitiesAndSmokeOffsets(bool diagonal, bool upsideDown)
    {
        var cannon = new CaptureCannon { Origin = (100.25, 80.5), UpsideDown = upsideDown };
        for (int frame = 0; frame < TurnCannon.FRAMES_TO_SHOT; frame++) Tick(cannon, diagonal, frame);
        Assert.Empty(cannon.Shots);
        Tick(cannon, diagonal, TurnCannon.FRAMES_TO_SHOT);
        Assert.Equal(2, cannon.Shots.Count);
        int ySign = upsideDown ? 1 : -1;
        FixedSingle speed = diagonal ? (FixedSingle)(0x170 / 256.0) : (FixedSingle)2;
        int shotX = diagonal ? 9 : 16;
        int shotY = diagonal ? 8 * ySign : 0;
        int smokeX = diagonal ? 12 : 20;
        int smokeY = diagonal ? 11 * ySign : 0;
        for (int barrel = 0; barrel < 2; barrel++)
        {
            int xSign = barrel == 0 ? -1 : 1;
            var actual = cannon.Shots[barrel];
            Assert.Equal(cannon.Origin + (shotX * xSign, shotY), actual.Origin);
            Assert.Equal(new Vector(xSign * speed, diagonal ? ySign * speed : FixedSingle.ZERO), actual.Velocity);
            Assert.Equal(cannon.Origin + (smokeX * xSign, smokeY), actual.Smoke);
            if (diagonal)
            {
                // No square-root approximation: each component remains an exact signed 8.8 value.
                Assert.Equal(xSign * 0x170 * 256, actual.Velocity.X.RawValue);
                Assert.Equal(ySign * 0x170 * 256, actual.Velocity.Y.RawValue);
            }
        }
        for (int frame = TurnCannon.FRAMES_TO_SHOT + 1; frame < TurnCannon.SHOOTING_FRAMES; frame++) Tick(cannon, diagonal, frame);
        Assert.Equal(2, cannon.Shots.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DiagonalTrajectoryKeepsOriginalSubpixelProgression(bool upsideDown)
    {
        var cannon = new CaptureCannon { Origin = (400, 300), UpsideDown = upsideDown };
        Tick(cannon, true, TurnCannon.FRAMES_TO_SHOT);
        foreach (var shot in cannon.Shots)
        {
            Vector current = shot.Origin;
            int direction = shot.Velocity.X.Signal;
            int yDirection = upsideDown ? 1 : -1;
            // 256 ticks checks every 8.8 subpixel phase and accumulates the error of the previous approximation.
            for (int frame = 1; frame <= 256; frame++)
            {
                current += shot.Velocity;
                Assert.Equal(shot.Origin.X.RawValue + direction * frame * 0x170 * 256, current.X.RawValue);
                Assert.Equal(shot.Origin.Y.RawValue + yDirection * frame * 0x170 * 256, current.Y.RawValue);
            }
        }
    }

    [SourceRomFact]
    public void OriginalRomConfirmsShotComponentsAndBothOffsetTables()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", Convert.ToHexString(SHA1.HashData(rom)));
        foreach (int offset in new[] { 0x39AFC, 0x39B01, 0x39B0C, 0x39B17 })
        {
            Assert.Equal(0xA9, rom[offset]); // LDA #signed 8.8 component in 16-bit accumulator mode.
            short component = BinaryPrimitives.ReadInt16LittleEndian(rom.AsSpan(offset + 1));
            Assert.Equal((FixedSingle)(System.Math.Abs(component) / 256.0), TurnCannon.DIAGONAL_SHOT_SPEED);
        }
        Assert.Equal(new byte[] { 0xA9, 0, 0xFE }, rom[0x39AB3..0x39AB6]);
        Assert.Equal(new byte[] { 0xA9, 0, 2 }, rom[0x39AB8..0x39ABB]);
        // USA 86:CA5C projectile offsets and 86:CA7C smoke offsets, indexed left then right.
        short[] projectiles = [-16, 0, 16, 0, -16, 0, 16, 0, -9, -8, 9, -8, -9, 8, 9, 8];
        short[] smoke = [-20, 0, 20, 0, -20, 0, 20, 0, -12, -11, 12, -11, -12, 11, 12, 11];
        for (int index = 0; index < projectiles.Length; index++)
        {
            Assert.Equal(projectiles[index], BinaryPrimitives.ReadInt16LittleEndian(rom.AsSpan(0x34A5C + index * 2)));
            Assert.Equal(smoke[index], BinaryPrimitives.ReadInt16LittleEndian(rom.AsSpan(0x34A7C + index * 2)));
        }
        Assert.Equal((FixedSingle)2, TurnCannon.SHOT_SPEED);
        Assert.Equal((FixedSingle)9, TurnCannon.DIAGONAL_SHOT_ORIGIN_OFFSET_X);
        Assert.Equal((FixedSingle)8, TurnCannon.DIAGONAL_SHOT_ORIGIN_OFFSET_Y);
        Assert.Equal((FixedSingle)12, TurnCannon.DIAGONAL_SMOKE_ORIGIN_OFFSET_X);
        Assert.Equal((FixedSingle)11, TurnCannon.DIAGONAL_SMOKE_ORIGIN_OFFSET_Y);
        Assert.Equal((FixedSingle)16, TurnCannon.HORIZONTAL_SHOT_ORIGIN_OFFSET_X);
        Assert.Equal((FixedSingle)20, TurnCannon.HORIZONTAL_SMOKE_ORIGIN_OFFSET_X);
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to a headerless Mega Man X USA ROM for source checks.";
        }
    }
}
