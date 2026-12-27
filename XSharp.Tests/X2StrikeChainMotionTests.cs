using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StrikeChainFollowsTheDashJumpAndPullsAcrossTwoFallPoses(bool left)
    {
        // X2 Moth Stage, slope jumps. Translate the air path by whole cells.
        // Only the initial flight is seeded. Mirror about the two center pixels.
        var player = PrepareX2Launch(BaseEngine.StrikeChainWeaponId);
        int wall = left ? 48 : 192;
        engine.World.ForegroundLayout.AddMap((wall, 64), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((wall, 80), CollisionData.SOLID);
        var slots = engine.X2WeaponPool().Pool;
        Assert.True(slots.TryAllocate(1000, out _));
        slots.Release(1000, new Vector(0.25, 0));
        FixedSingle X(int value) => FixedSingle.FromSubpixels(left ? 65535 - value : value);
        player.AscendingJump(11);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Origin = new Vector(X(23765), FixedSingle.FromSubpixels(24825));
        player.Velocity = new Vector(FixedSingle.FromSubpixels(left ? -885 : 885), FixedSingle.FromSubpixels(-595));
        var direction = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(direction | Keys.DASH | Keys.JUMP);

        // $10D8 dispatches after player motion, including the creation update.
        // Contacts are consumed on the next visit. The hook keeps its fraction.
        int[] hookX = [125, 128, 132, 139, 147, 154, 162, 169, 176, 184, 187];
        int[] hookY = [86, 85, 83, 82, 81, 80, 79];
        int[] playerY = [24294, 23827, 23424, 23085, 22810, 22599, 22452, 22369, 22350, 22395,
            22459, 22587, 22523, 22523, 22075, 22203, 22651, 22715];
        X2StrikeChainWeapon? hook = null;
        for (int tick = 0; tick < playerY.Length; tick++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            hook?.BeforePlayerUpdate(player);
            player.Tick(direction | Keys.SHOT | (tick < 12 ? Keys.DASH : Keys.NONE) |
                (tick < 14 ? Keys.JUMP : Keys.NONE), true);
            if (hook == null)
            {
                hook = Assert.Single(engine.Entities.OfType<X2StrikeChainWeapon>());
                hook.NotifySpawn();
                hook.PostSpawn();
            }
            else hook.AfterPlayerMotion(player);
            hook.PreThink();
            hook.DoFrame();
            hook.PostThink();

            int pulls = System.Math.Clamp(tick - 11, 0, 4);
            Assert.Equal(X(23765 + 885 * (tick + 1) + 1024 * pulls), player.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(playerY[tick]), player.Origin.Y);
            if (tick == 17)
            {
                Assert.True(hook.MarkedToRemove);
                Assert.Equal(9, slots.FreeCount);
                continue;
            }

            int x = hookX[System.Math.Min(tick, hookX.Length - 1)];
            Assert.Equal(new Vector((left ? 255 - x : x) + 0.25, hookY[System.Math.Min(tick, hookY.Length - 1)]), hook.Origin);
            var state = hook.Control.Snapshot;
            Assert.Equal(tick < 2 ? 0 : tick < 11 ? 2 : 6, state.Phase);
            Assert.Equal(tick < 10 ? 0 : left ? 2 : 1, state.Contact);
            if (tick == 0)
            {
                Assert.Equal(0xEF0D, state.Script);
                Assert.Equal(1, state.Remaining);
                Assert.Equal(left ? 134 : 121, state.ReferenceX);
            }
            if (tick == 10)
            {
                Assert.Equal(0x3B, state.Material);
                Assert.Equal(left ? 71 : 184, state.ReferenceX);
            }
            if (tick == 16)
            {
                Assert.Equal(10, state.Routine);
                Assert.Equal(FixedSingle.ZERO, player.Velocity.Y);
            }
        }
    }
    [Fact]
    public void X2ChargedStrikeChainKeepsTheReservedHorizontalMuzzleWhenJumpingFromADash()
    {
        var player = PrepareX2Launch(BaseEngine.StrikeChainWeaponId);
        engine.World.ForegroundLayout.AddMap((256, 16), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((256, 32), CollisionData.SOLID);
        player.Origin = (35, 79);
        player.Dash(Direction.RIGHT, 9);
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var hook = Assert.Single(engine.Entities.OfType<X2StrikeChainWeapon>());
        // Exercise the charged startup marker across the dash-to-jump change.
        // Player positions and hook tips are relative to the same map origin.
        int[] playerX = [38, 41, 45, 48, 52, 55, 59, 62, 62, 66, 69, 73, 76, 80, 83, 86, 90, 93, 97, 100, 104, 107, 107, 111, 114, 118, 121];
        int[] playerY = [79, 79, 79, 79, 79, 79, 79, 79, 79, 74, 69, 65, 60, 56, 52, 49, 46, 42, 40, 37, 35, 34, 34, 34, 34, 35, 36];
        int[] hookX = [77, 80, 85, 87, 92, 94, 99, 101, 98, 106, 108, 113, 122, 132, 141, 150, 160, 169, 179, 188, 198, 207, 213, 223, 232, 242, 246];
        int[] hookY = [80, 80, 80, 80, 80, 80, 80, 80, 80, 68, 63, 59, 54, 48, 44, 41, 38, 34, 32, 29, 27, 25, 26, 26, 26, 27, 28];
        typeof(Player).GetField("armMotionIntegrated", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.SetValue(player, true);
        var requested = typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!;
        for (int i = 0; i < playerX.Length; i++)
        {
            if (i == 9) player.SetFiringPose(PlayerState.JUMP, Direction.RIGHT, 0);
            if (i == 13) player.SetFiringPose(PlayerState.GOING_UP, Direction.RIGHT, 0);
            if (i == 23) player.SetFiringPose(PlayerState.FALL, Direction.RIGHT, 0);
            if (i > 0) hook.BeforePlayerUpdate(player);
            player.Origin = (playerX[i], playerY[i]);
            // The head intersects the ceiling for one pixel on the last
            // rising step. The chain samples the integrated Y before correction.
            requested.SetValue(player, new Vector(playerX[i], playerY[i] - (i == 21 ? 1 : 0)));
            if (i == 0)
            {
                hook.NotifySpawn();
                hook.PostSpawn();
                hook.PreThink();
                hook.DoFrame();
                hook.PostThink();
            }
            else AdvanceSpecialSlot(hook);
            Assert.Equal(new Vector(hookX[i], hookY[i]), hook.Origin);
            Assert.Equal(i >= 11 ? 2 : 0, hook.Control.Snapshot.Phase);
            Assert.Equal(i == 26 ? 1 : 0, hook.Control.Snapshot.Contact);
            Assert.Equal(playerX[i] + (i < 9 ? 36 : 25), hook.Control.Snapshot.RopeGunX);
        }
    }
}

public sealed class X2StrikeChainTerrainTests
{
    [Theory]
    [InlineData(false, true, 185, 184)]
    [InlineData(false, false, 70, 71)]
    [InlineData(true, true, 180, 179)]
    [InlineData(true, false, 75, 76)]
    public void BothChainDescriptorsSnapAtTheLeadingPixel(bool charged, bool right, int x, int expected)
    {
        // Only the upper sample sees solid terrain. The lower one is mud.
        int leading = right ? 192 : 63;
        CollisionData At(int px, int py) => px != leading ? CollisionData.NONE :
            py == 75 ? CollisionData.SOLID : py == 85 ? CollisionData.MUD : CollisionData.NONE;
        int previous = x - (right ? 1 : -1) * (charged ? 6 : 4);
        var hit = X2StrikeChainTerrain.Probe(new Vector(x + 0.25, 80.75), previous, 80, charged, right, At);
        Assert.Equal(new Vector(expected + 0.25, 80.75), hit.Origin);
        Assert.Equal(right ? 1 : 2, hit.Flags);
        Assert.Equal(0x3B, hit.Material);
        Assert.Equal(previous, hit.ReferenceX);
        Assert.Equal(80, hit.ReferenceY);
    }

    [Fact]
    public void ChainSkipsSidesUntilMovingAndMudStopsTheSideSearchWithoutAnchoring()
    {
        CollisionData At(int x, int y) => x != 192 ? CollisionData.NONE :
            y == 80 ? CollisionData.MUD : y == 75 ? CollisionData.SOLID : CollisionData.NONE;
        var tip = new Vector(185.25, 80.75);
        var launch = X2StrikeChainTerrain.Probe(tip, 185, 80, false, true, At);
        Assert.Equal(tip, launch.Origin);
        Assert.Equal(0, launch.Flags);
        var moved = X2StrikeChainTerrain.Probe(tip, 181, 80, false, true, At);
        Assert.Equal(new Vector(183.25, 80.75), moved.Origin);
        Assert.Equal(0, moved.Flags);
        Assert.Equal(0x11, moved.Material);
    }

    [Fact]
    public void OnlyTheCenterFloorProbeAcceptsASlopeWithFourPixelsOfLookahead()
    {
        CollisionData At(int x, int y) => x == 103 && y >= 80 ? CollisionData.SLOPE_0_8 : CollisionData.NONE;
        var first = X2StrikeChainTerrain.Probe(new Vector(103.25, 71.75), 103, 71, false, true, At);
        var touching = X2StrikeChainTerrain.Probe(new Vector(103.25, 72.75), 103, 72, false, true, At);
        var corner = X2StrikeChainTerrain.Probe(new Vector(96.25, 72.75), 96, 72, false, true, At);
        Assert.Equal(0, first.Flags);
        Assert.Equal(4, touching.Flags);
        Assert.Equal(new Vector(103.25, 75.75), touching.Origin);
        Assert.Equal(0, corner.Flags);
    }
}
