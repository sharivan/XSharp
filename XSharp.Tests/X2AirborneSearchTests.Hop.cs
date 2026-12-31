using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    [Theory]
    [InlineData(400, 574, 640)]
    [InlineData(400, 580, 640)]
    [InlineData(401, 580, 0)]
    [InlineData(784, 931, 0)]
    [InlineData(785, 931, 640)]
    [InlineData(686, 579, 788)]
    [InlineData(686, 580, 0)]
    [InlineData(686, 931, 0)]
    [InlineData(686, 932, 788)]
    public void DiskBoyTestsThePreviousOriginBeforeReleasingTheShield(ushort cx, ushort cy, int expected)
    {
        var visit = X2DiskBoyHopWork.BeginRetirement(720, 867, cx, cy);
        if (expected == 0)
            Assert.Null(visit);
        else
            Assert.Equal(new X2DiskBoyHopWork(expected, 676, null), visit);
    }

    [Theory]
    [InlineData(true, 666)]
    [InlineData(false, 518)]
    public void DiskBoyAloneClearsThePlacementLink(bool linked, int expected) =>
        Assert.Equal(new X2DiskBoyHopWork(expected, 414, null), X2DiskBoyHopWork.Retire(linked));

    private static HangedReploidMotion ReadyToHop(int playerX)
    {
        var body = new HangedReploidMotion(new(644, FixedSingle.FromSubpixels(237440)));
        body.Release();
        for (int i = 0; i < 80 && body.Step != 10; i++)
            body.Advance(playerX, v => v.Y >= 944 ? (CollisionData)0x3B : CollisionData.NONE);
        Assert.Equal(10, body.Step);
        Assert.Equal(237440, body.Origin.Y.RawValue >> 8);
        return body;
    }

    [Theory]
    [InlineData(812, 645, 650)]
    [InlineData(575, 642, 637)]
    public void ReploidChecksInsetSidesAndCeilingAfterMoving(int playerX, int x, int edge)
    {
        var body = ReadyToHop(playerX);
        var probes = new List<(int, int)>();
        body.Advance(playerX, v =>
        {
            probes.Add((v.X.Floor(), v.Y.Floor()));
            return CollisionData.NONE;
        });
        Assert.Equal(new[] { (edge, 925), (edge, 913), (edge, 937), (x, 909), (x - 5, 909), (x + 5, 909) }, probes);
        Assert.Equal((x, 236992), (body.Origin.X.Floor(), body.Origin.Y.RawValue >> 8));
        Assert.Equal(10, body.Step);
    }

    private static X2ReploidWork CheckJump(HangedReploidMotion body, bool visible, ushort cameraX, ushort cameraY,
        X2PlayerAnimationState pose, ReadOnlySpan<byte> bank, X2PlayerDispatchState player,
        ReadOnlySpan<X2ArmFlightActor> shots, Func<ushort, ushort, byte> readTile)
    {
        Assert.Equal(10, body.Step);
        var work = X2ReploidWork.Jump(body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8,
            (short)(body.Velocity.X.RawValue >> 8), (short)-(body.Velocity.Y.RawValue >> 8),
            body.Facing == Direction.RIGHT, visible, cameraX, cameraY, pose, bank, player, readTile, out var next, shots);
        Assert.Equal(next.Landed ? 9 : 0, body.Advance(player.Motion.XRaw >> 8,
            v => (CollisionData)readTile((ushort)v.X.Floor(), (ushort)v.Y.Floor())));
        Assert.Equal(next, new X2ReploidJump(body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8,
            (short)(body.Velocity.X.RawValue >> 8), (short)-(body.Velocity.Y.RawValue >> 8), body.Step == 12));
        Assert.Equal(work.Animation, Pose(body));
        return work;
    }

    private static X2PlayerAnimationState Pose(HangedReploidMotion body) =>
        new(body.Animation.Remaining, body.Animation.Flags, (byte)(body.Animation.Frame | 128),
            (ushort)body.Animation.ScriptAddress);

    private static X2ReploidWork CheckFall(HangedReploidMotion body, X2ReploidWork previous,
        X2NormalGameplayClock game, X2ArmFlightWork flight, ReadOnlySpan<byte> bank)
    {
        var work = X2ReploidWork.Fall((ushort)body.Origin.X.Floor(), body.Origin.Y.RawValue >> 8,
            (short)-(body.Velocity.Y.RawValue >> 8), game.CameraX, game.CameraY, previous.Sprite.HasValue,
            previous.Animation, bank, flight.Player, Tile, out var y, out var vy, out var landed, flight.Weapons);
        Assert.Equal(0, body.Advance(flight.Player.Motion.XRaw >> 8, Approach.Material));
        Assert.Equal((y, (int)vy, landed), (body.Origin.Y.RawValue >> 8, -(body.Velocity.Y.RawValue >> 8), body.Step == 4));
        Assert.Equal(work.Animation, Pose(body));
        return work;
    }

    [CartridgeFact]
    public void ReploidKeepsTheFallingSpeedUntilTheNextFloorProbe()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var initial = X2AirborneBusterWorkTests.Load(X2AirborneBusterWorkTests.Initial()).Player;
        var player = initial with { Motion = initial.Motion with { XRaw = 818 << 8, YRaw = 790 << 8 } };
        // $01:BF8C probes before $00:D98D changes the retained speed.
        foreach (short speed in new short[] { 1408, 1472, 1536, 1600, 1664, 2048, 4096 })
        {
            var fall = X2ReploidWork.Fall(929, (923 << 8) + 128, (short)-speed, 690, 665, false,
                new(4, 0, 129, 0xADA9), bank, player, Tile, out int y, out short vy, out bool down);
            Assert.Equal((17186, (923 << 8) + 128 + speed + 64, -speed - 64, false),
                (fall.HandlerMasterCycles, y, (int)vy, down));
            var landing = X2ReploidWork.Fall(929, y, vy, 690, 665, false, fall.Animation, bank, player,
                Tile, out int snapped, out vy, out down);
            Assert.Equal((10578, (927 << 8) | (y & 255), 0, true),
                (landing.HandlerMasterCycles, snapped, (int)vy, down));
            Assert.Equal(0xADBA, landing.Animation.ScriptAddress);
        }
    }

    [CartridgeFact]
    public void ReploidKeepsItsPlacementUntilTheVisitAfterLeavingEitherAxis()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var initial = X2AirborneBusterWorkTests.Load(X2AirborneBusterWorkTests.Initial()).Player;
        var player = initial with { Motion = initial.Motion with { XRaw = 812 << 8, YRaw = 788 << 8 } };
        var body = ReadyToHop(812);
        for (int i = 0; i < 13; i++)
            CheckJump(body, false, 700, 682, Pose(body), bank, player, [], Tile);

        foreach (var (cx, cy, cost, outside) in new[]
        {
            (680, 640, 3222, false), (680, 639, 3078, true), (680, 636, 3078, true),
            (727, 639, 3078, true), (728, 639, 2930, true),
            (680, 991, 3222, false), (680, 992, 3078, true)
        })
        {
            var settle = X2ReploidWork.PrepareHop(12, 663, 927, true, false, (ushort)cx, (ushort)cy,
                Pose(body), bank, player, [], out _, out _);
            Assert.Null(settle.Sprite);
            Assert.Equal(cost, settle.HandlerMasterCycles);
            Assert.Equal(outside, settle.Retiring);
        }
        Assert.Equal(742, X2ReploidWork.Retire(linked: true));
    }

    [CartridgeFact]
    public void ReploidSelectsTheNextHopOnlyAfterTheLandingMarkerAndWait()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var initial = X2AirborneBusterWorkTests.Load(X2AirborneBusterWorkTests.Initial()).Player;
        var player = initial with { Motion = initial.Motion with { XRaw = 812 << 8, YRaw = 788 << 8 } };
        var body = ReadyToHop(812);
        for (int i = 0; i < 13; i++)
            CheckJump(body, false, 700, 682, Pose(body), bank, player, [], Tile);
        Assert.Equal(12, body.Step);
        var arrival = body.Origin;
        for (int i = 0; i < 14; i++)
        {
            var settle = X2ReploidWork.PrepareHop(body.Step, 663, 927, true, false, 700, 682, Pose(body),
                bank, player, [], out var next, out var right);
            Assert.Equal(i % 7 == 6 ? 3632 : 3058, settle.HandlerMasterCycles);
            Assert.Equal(12, next);
            Assert.True(right);
            Assert.Equal(0, body.Advance(812, Approach.Material));
            Assert.Equal(settle.Animation, Pose(body));
            Assert.Equal(arrival, body.Origin);
        }
        Assert.Equal(128, Pose(body).Flags);
        foreach (byte hop in new byte[] { 0, 5, 10 })
        foreach (byte wait in new byte[] { 0, 1, 120 })
        foreach (bool right in new[] { false, true })
        {
            var prepare = X2ReploidWork.PrepareHop(12, 663, 927, right, false, 700, 682, Pose(body),
                bank, player, [], out var next, out var facing, hop: hop, wait: wait);
            Assert.Equal(wait != 0 ? 3836 : hop == 10 ? 3912 : right ? 4986 : 4878, prepare.HandlerMasterCycles);
            Assert.Equal(wait != 0 ? 12 : hop == 10 ? 6 : 8, next);
            Assert.Equal(right, facing);
            Assert.Equal(next == 8 ? 0xADC8 : 0xADDC, prepare.Animation.ScriptAddress);
        }
    }

    [CartridgeFact]
    public void ReploidMeasuresBothHeadingsThroughTheApexAndLanding()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var initial = X2AirborneBusterWorkTests.Load(X2AirborneBusterWorkTests.Initial()).Player;
        foreach (var px in new[] { 575, 812 })
        {
            var body = ReadyToHop(px);
            var player = initial with { Motion = initial.Motion with { XRaw = px << 8, YRaw = 788 << 8 } };
            int[] expected = px == 812
                ? [25656, 25656, 25656, 25656, 26338, 25656, 25722, 27316, 27334, 27258, 27940, 27258, 22444]
                : [25710, 25710, 25710, 25710, 26392, 25710, 25776, 27370, 27388, 27312, 27994, 27312, 27312];
            foreach (int clocks in expected)
            {
                var call = CheckJump(body, false, (ushort)(px == 812 ? 700 : 685), 682, Pose(body), bank, player, [], Tile);
                Assert.Equal(clocks, call.HandlerMasterCycles);
                Assert.Null(call.Sprite);
            }
            Assert.Equal(px == 812 ? 12 : 10, body.Step);
        }
    }

    [CartridgeFact]
    public void ReploidKeepsItsFractionsOnEitherSideAndCeiling()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var initial = X2AirborneBusterWorkTests.Load(X2AirborneBusterWorkTests.Initial()).Player;
        foreach (var (px, edge, row, clocks, x, y) in new[]
        {
            (812, 650, 925, 19274, 634, 925), (812, 650, 937, 26036, 634, 925),
            (575, 637, 925, 19286, 645, 925), (575, 637, 937, 26132, 645, 925),
            (812, 645, 909, 19264, 645, 928), (575, 645, 909, 19366, 642, 928)
        })
        {
            var body = ReadyToHop(px);
            var player = initial with { Motion = initial.Motion with { XRaw = px << 8, YRaw = 788 << 8 } };
            byte Obstacle(ushort sx, ushort sy) =>
                sx >> 4 == edge >> 4 && sy >> 4 == row >> 4 ? (byte)0x3B : Tile(sx, sy);
            var work = CheckJump(body, false, (ushort)(px == 812 ? 700 : 685), 682, Pose(body), bank, player, [], Obstacle);
            Assert.Equal(clocks, work.HandlerMasterCycles);
            Assert.Equal(((x << 8) | 128, (y << 8) | 192), (body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8));
            Assert.Equal((0, -448), (body.Velocity.X.RawValue >> 8, body.Velocity.Y.RawValue >> 8));
        }
    }
}
