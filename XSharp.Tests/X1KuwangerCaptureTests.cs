using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1KuwangerCaptureTests
{
    [Theory]
    [InlineData(7, 1792, 0, -1)]
    [InlineData(7, 1792, 0, 1)]
    [InlineData(9, 4096, 256, -1)]
    [InlineData(9, 4096, 256, 1)]
    public void PinAndLiftReachThePackagedCeilingBeforeOneImpact(int stage, int left, int top, int sign)
    {
        var sample = X1KuwangerContactTests.RoomTiles(stage);
        var (body, player) = Grab(left, top, sign);
        var origin = new Vector(FixedSingle.FromIntAndRawFracPart(player.PlayerX, 31),
            FixedSingle.FromIntAndRawFracPart(player.PlayerY, 231));
        var pinned = KuwangerCaptureMotion.Pin(origin, body.PinX);
        Assert.Equal(body.X + sign * 32, pinned.X.Floor());
        Assert.Equal(origin.X.RawFracPart, pinned.X.RawFracPart);
        Assert.Equal(origin.Y, pinned.Y);

        for (int tick = 1; tick <= 33; tick++)
            Assert.Equal(KuwangerEvent.PinPlayer, body.Advance(player, () => 0));
        for (int tick = 1; tick <= 18; tick++)
        {
            var step = body.Advance(player, () => 0);
            Assert.Equal(tick == 1 ? KuwangerEvent.PinPlayer | KuwangerEvent.LiftPlayer : KuwangerEvent.LiftPlayer, step);
            var (next, ceiling) = KuwangerCaptureMotion.Lift(pinned, sample);
            Assert.Equal(tick == 18, ceiling);
            Assert.Equal(tick == 18 ? top + 34 : top + 175 - tick * 8, next.Y.Floor());
            Assert.Equal(origin.Y.RawFracPart, next.Y.RawFracPart);
            Assert.Equal(pinned.X, next.X);
            pinned = next;
            player = player with { PlayerY = next.Y.Floor(), AtCeiling = ceiling };
        }
        Assert.Equal(KuwangerEvent.CeilingHit, body.Advance(player, () => 0));
        Assert.Equal(KuwangerEvent.None, body.Advance(player, () => 0));
    }

    [Theory]
    [InlineData(7, 1792, 0)]
    [InlineData(9, 4096, 256)]
    public void PinAgainstTheRightWallObstructsTheFirstLift(int stage, int left, int top)
    {
        var sample = X1KuwangerContactTests.RoomTiles(stage);
        var (body, player) = Grab(left, top, 1, atWall: true);
        Assert.Equal(left + 240, body.PinX);
        var position = KuwangerCaptureMotion.Pin(new Vector(player.PlayerX, player.PlayerY), body.PinX);
        var (next, ceiling) = KuwangerCaptureMotion.Lift(position, sample);
        Assert.True(ceiling);
        Assert.Equal(new Vector(left + 240, top + 178), next);
    }

    [Fact]
    public void TheHitSweepCancelsAWaitingGrabButNotTheFirstLift()
    {
        var (body, player) = Grab(1792, 0, 1);
        var delayed = body.Snapshot();
        var hit = player with { Damage = 1 };
        Assert.Equal(KuwangerEvent.PinPlayer | KuwangerEvent.Hit | KuwangerEvent.CancelGrab,
            body.Advance(hit, () => 0));
        for (int i = 0; i < 33; i++)
            delayed.Advance(player, () => 0);
        Assert.Equal(KuwangerEvent.PinPlayer | KuwangerEvent.Hit | KuwangerEvent.LiftPlayer,
            delayed.Advance(hit, () => 0));
        Assert.Equal(KuwangerEvent.CeilingHit, delayed.Advance(player with { AtCeiling = true }, () => 0));
    }

    [Fact]
    public void CancellingAHoldOrLiftPreventsLateCeilingDamage()
    {
        var (body, player) = Grab(1792, 0, -1);
        var interrupted = body.Snapshot();
        interrupted.CancelCapture();
        Assert.Equal(KuwangerPhase.Toss, interrupted.Phase);
        for (int tick = 0; tick < 35; tick++)
            Assert.Equal(KuwangerEvent.None, interrupted.Advance(player, () => 0));

        for (int tick = 0; tick < 34; tick++)
            body.Advance(player, () => 0);
        Assert.Equal(KuwangerEvent.LiftPlayer, body.Advance(player, () => 0));
        body.CancelCapture();
        Assert.Equal(KuwangerEvent.None, body.Advance(player with { AtCeiling = true }, () => 0));
    }

    [Theory]
    [InlineData(-7, true)]
    [InlineData(0, true)]
    [InlineData(7, true)]
    [InlineData(8, false)]
    public void HeadProbesUseTheNormalPlayerWidth(int dx, bool contact)
    {
        var (position, ceiling) = KuwangerCaptureMotion.Lift(new Vector(128, 41),
            (x, y) => x == 128 + dx && y == 15 ? CollisionData.SOLID : CollisionData.NONE);
        Assert.Equal(contact, ceiling);
        Assert.Equal(contact ? 34 : 33, position.Y.Floor());
    }

    [X1RomFact]
    public void CaptiveTerrainAndImpactMatchTheSuppliedRevision()
    {
        var rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", Convert.ToHexString(SHA1.HashData(rom)));
        byte Read(int address) => rom[((address >> 16) & 127) * 32768 + (address & 32767)];
        var box = KuwangerCaptureMotion.Collider;
        Assert.Equal(box.X, unchecked((sbyte)Read(0x86A557)));
        Assert.Equal(box.Y, unchecked((sbyte)Read(0x86A558)));
        Assert.Equal(box.HalfWidth, Read(0x86A559));
        Assert.Equal(box.HalfHeight, Read(0x86A55A));
        Assert.Equal(box.Inset, Read(0x86A55B));
        Assert.Equal(BoomerKuwangerControl.LiftPixels, (int)Read(0x87919F));
        Assert.Equal(BoomerKuwangerControl.CeilingDamage, (int)Read(0x87917E));
        Assert.Equal(32, (int)Read(0x879192));
    }

    private static (BoomerKuwangerControl Body, KuwangerInput Player) Grab(int left, int top, int sign, bool atWall = false)
    {
        var body = new BoomerKuwangerControl(left + 128, top + 40);
        var input = new KuwangerInput(left + 16, top + 175, left, OddFrame: true, Grounded: true, Fortress: top != 0);
        for (int tick = 0; tick < 300 && body.Phase != KuwangerPhase.StartDash; tick++)
            body.Advance(input, () => 0);
        Assert.Equal(KuwangerPhase.StartDash, body.Phase);
        // At entry the boss is already 32 pixels away from the right wall.
        // Finish one short left dash before testing a clear lift facing right.
        bool turn = sign > 0 && !atWall;
        if (turn)
        {
            for (int tick = 0; tick < 15; tick++)
                body.Advance(input, () => 0);
            Assert.Equal((KuwangerPhase.Rest, left + 176), (body.Phase, body.X));
        }
        input = input with { PlayerX = body.X + sign * 30 };
        for (int tick = 0; tick < (turn ? 7 : 8); tick++)
            body.Advance(input, () => 0);
        Assert.Equal(KuwangerPhase.Hold, body.Phase);
        return (body, input);
    }
}
