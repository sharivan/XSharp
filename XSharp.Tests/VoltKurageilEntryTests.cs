using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // $04:A239, $04:A1DA and $04:A151. Start just after the late
    // floor pass. The fall action is separate from ordinary ledge loss.
    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 1)]
    [InlineData(true, -1)]
    [InlineData(false, -1)]
    public void X3ScriptedWalkDropsVerticallyAndResumesAfterSupport(bool locked, int sign)
    {
        var player = CapturePlayer();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        engine.PlayerProfile = PlayerProfile.X3;
        engine.PlayerBuster = BusterProfile.X3;
        var direction = sign > 0 ? Direction.RIGHT : Direction.LEFT;
        var keys = sign > 0 ? Keys.RIGHT : Keys.LEFT;
        player.Origin = new Vector(FixedSingle.FromSubpixels(1128016) - 4288, 111);
        player.Walk(direction, false);
        player.InputLocked = player.Invincible = locked;
        int done = 0;
        player.WalkTo((sign > 0 ? 313 : 32, 111), () => done++);
        player.ClearFloorContact();
        player.PushKeys(keys);
        player.PushKeys(keys);
        var start = player.Origin;
        for (int i = 0; i < 384; i += 16)
            engine.World.ForegroundLayout.AddMap((i, 480), CollisionData.SOLID);

        player.Tick(keys, true);
        Assert.Equal(PlayerState.WALK, player.State);
        Assert.Equal(start, player.Origin);
        Assert.Equal(sign * 376, player.Velocity.X.RawValue >> 8);
        player.Tick(keys, true);
        Assert.Equal(PlayerState.FALL, player.State);
        Assert.Equal(start, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        for (int step = 1; step <= 52; step++)
        {
            player.Tick(keys, true);
            Assert.Equal(PlayerState.FALL, player.State);
            Assert.Equal(start + (0, FixedSingle.FromSubpixels(32 * step * (step + 1))), player.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64 * step)), player.Velocity);
            Assert.True(player.ScriptedWalking);
        }
        for (int i = 0; i < 4 && !player.Landed; i++) player.Tick(keys, true);
        Assert.True(player.Landed);
        Assert.Equal(PlayerState.FALL, player.State);
        var landed = player.Origin;
        Assert.Equal(463, landed.Y.Floor());
        player.Tick(keys, true);
        Assert.Equal(landed, player.Origin);
        Assert.Equal(PlayerState.FALL, player.State);
        player.Tick(keys, true);
        Assert.Equal(landed, player.Origin);
        Assert.Equal(PlayerState.WALK, player.State);
        Assert.Equal(sign * 376, player.Velocity.X.RawValue >> 8);
        Assert.Equal(0, done);
        player.Tick(keys, true);
        Assert.Equal(sign * 376, (player.Origin.X - landed.X).RawValue >> 8);
        for (int i = 0; i < 144 && player.ScriptedWalking; i++) player.Tick(keys, true);
        Assert.False(player.ScriptedWalking);
        Assert.Equal(1, done);
        Assert.Equal(locked, player.InputLocked);
    }
}
