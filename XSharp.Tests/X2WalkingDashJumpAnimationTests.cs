using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void StagWalkingDashJumpSelectsTheDashImageBeforeJumpControlMoves()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures", "X2", "stag-platform-contact.json")));
        var source = fixture.RootElement;
        foreach (var cell in source.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = source.GetProperty("dash_jump_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        // Native 207 position in the fixture's local geometry. Start walking so the
        // first tested input runs the walk initializer and its graphics request.
        player.Origin = (FixedSingle.FromSubpixels(702009 - 256 * source.GetProperty("x_offset").GetInt32()),
            FixedSingle.FromSubpixels(315374 - 256 * source.GetProperty("y_offset").GetInt32()));
        player.Walk(Direction.LEFT);
        var animation = new PlayerAnimationController();

        // Native sprite-00 fields +13, +0F, +17, +14 at 208..215. The source
        // scene hash is pinned in stag-platform-contact.json. See the executed
        // $08:9C88..9C90 selection in stag-control-priority-instructions.csv.
        X2PlayerAnimationState[] expected =
        [
            new(1, 0, 3, 0xA4F7), new(2, 1, 4, 0xA4FA), new(1, 1, 4, 0xA4FA),
            new(2, 0, 54, 0xA614),
            new(3, 0, 23, 0xA517), new(2, 0, 23, 0xA517), new(1, 0, 23, 0xA517),
            new(4, 1, 24, 0xA51A)
        ];
        Assert.Equal(expected.Length, trace.GetArrayLength());
        for (int i = 0; i < expected.Length; i++)
        {
            var row = trace[i];
            animation.BeforePlayerUpdate(player);
            player.Tick(Input(row));
            animation.AfterPlayerMotion(player);
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()), player.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()), player.Origin.Y);
            Assert.Equal(expected[i], animation.OriginalState);
            Assert.Equal(expected[i].FrameFlags, animation.CachedFrame);
            if (i == 3)
            {
                Assert.False(animation.LastInput.Moved);
                Assert.Equal(PlayerState.JUMP, player.State);
                Assert.Equal(new X2SpriteTileTransfer[]
                {
                    new(128, 0x6000, 0x2E9FA0, 512),
                    new(128, 0x6100, 0x2EA1A0, 512),
                    new(128, 0x6200, 0x2EA3A0, 160)
                }, animation.LastTransfers.ToArray());
            }
            if (i == 4)
            {
                Assert.True(animation.LastInput.Moved);
                Assert.Equal(new X2SpriteTileTransfer[]
                {
                    new(128, 0x6000, 0x2DCE80, 512),
                    new(128, 0x6100, 0x2DD080, 512)
                }, animation.LastTransfers.ToArray());
            }
        }
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void WalkingJumpShowsDashPreparationOnlyOnANewPress(bool left, bool alreadyHeld)
    {
        Keys direction = left ? Keys.LEFT : Keys.RIGHT;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, direction | (alreadyHeld ? Keys.DASH : Keys.NONE));
        player.Walk(left ? Direction.LEFT : Direction.RIGHT);
        var animation = new PlayerAnimationController();
        animation.BeforePlayerUpdate(player);
        player.Tick(direction | Keys.JUMP | Keys.DASH);
        animation.AfterPlayerMotion(player);
        Assert.Equal(alreadyHeld, animation.LastInput.Moved);
        Assert.Equal(alreadyHeld ? new X2PlayerAnimationState(3, 0, 23, 0xA517)
            : new X2PlayerAnimationState(2, 0, 54, 0xA614), animation.OriginalState);
    }
}
