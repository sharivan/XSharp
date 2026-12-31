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
