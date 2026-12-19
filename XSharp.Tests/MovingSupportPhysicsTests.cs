using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class MovingSupportProbe : Sprite
    {
        protected override Box GetHitbox()
        {
            return ((0, 0), (-48, 0), (48, 12));
        }

        public override FixedSingle GetGravity()
        {
            return 0;
        }

        internal void MoveSupport(Vector delta)
        {
            Velocity = delta;
            DoPhysics();
        }
        internal void Observe(Sprite rider)
        {
            CheckTouching(rider);
        }
    }

    [Theory]
    [InlineData("x1", 0)]
    [InlineData("x1-strict", -1)]
    public void IntroEncounterHoldStopsPlayerMotionAndPreservesOtherInputLocks(string profile, int storedX)
    {
        var (player, owner) = PrepareMovingSupport(profile);
        player.Origin += (FixedSingle.FromSubpixels(26), 0);
        var start = player.Origin;
        player.Velocity = (-1, 0);
        player.BeginEncounterHold(owner);
        Assert.True(player.InputLocked);
        for (int i = 0; i < 12; i++)
        {
            player.Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
            Assert.Equal(start, player.Origin);
            Assert.Equal(new Vector(storedX, 0), player.ControllerVelocity);
        }
        player.EndEncounterHold(player);
        Assert.True(player.InputLocked);
        player.InputLocked = true;
        player.EndEncounterHold(owner);
        Assert.Equal(new Vector(storedX, 0), player.ControllerVelocity);
        Assert.True(player.InputLocked);
        player.InputLocked = false;
        Assert.False(player.InputLocked);
        player.BeginEncounterHold(owner);
        Assert.True(player.InputLocked);
        owner.Kill();
        Assert.False(player.InputLocked);
    }

    private static void SetSupportCollision(Sprite sprite, bool solidSprites)
    {
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(sprite, false);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithSolidSprites))!.SetValue(sprite, solidSprites);
        typeof(Sprite).GetProperty(nameof(Sprite.CanGoOutOfMapBounds))!.SetValue(sprite, true);
    }

    private (Probe Player, MovingSupportProbe Support) PrepareMovingSupport(string profile)
    {
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        actions[typeof(MovingSupportProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(MovingSupportProbe)) { Called = true };
        MovingSupportProbe support = engine.Entities.Create<MovingSupportProbe>(new
        {
            Origin = new Vector(256, 384)
        });
        support.Spawn();
        support.CreateResources();
        support.NotifySpawn();
        support.PostSpawn();
        support.CollisionData = CollisionData.SOLID;
        SetSupportCollision(support, false);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        player.Origin = (256, 384);
        player.Origin += (0, 384 - player.Hitbox.Bottom);
        SetSupportCollision(player, true);
        support.UpdatePartition(true);
        player.UpdatePartition(true);
        support.Observe(player);
        return (player, support);
    }

    [Theory]
    [InlineData("legacy", 0, -1)]
    [InlineData("x1", 0, -2)]
    [InlineData("x2", 0, -1)]
    [InlineData("x3", 0, -2)]
    [InlineData("legacy", 3, 0)]
    [InlineData("x1", -3, 0)]
    [InlineData("x2", 3, 0)]
    [InlineData("x3", -3, 0)]
    public void MovingSupportDoesNotPullAnAcceptedJumpBackOntoItsSurface(string profile, int dx, int dy)
    {
        var (player, support) = PrepareMovingSupport(profile);
        Assert.True(player.Landed, $"player={player.Hitbox}, support={support.Hitbox}, floor={player.SpriteCollider.DownCollider}, flags={player.SpriteCollider.DownMaskFlags}, solid={player.CheckCollisionWithSolidSprites}");
        player.Tick(Keys.JUMP);
        if (player.Velocity.Y >= 0)
            player.Tick(Keys.JUMP);
        Assert.True(player.Velocity.Y < 0);
        Vector afterJump = player.Origin, speed = player.Velocity;
        support.MoveSupport((dx, dy));
        Assert.Equal(afterJump, player.Origin);
        Assert.Equal(speed, player.Velocity);
        player.Tick(Keys.JUMP);
        Assert.True(player.Origin.Y < afterJump.Y);
    }

    [Theory]
    [InlineData(0, -256)]
    [InlineData(0, 256)]
    [InlineData(768, 0)]
    [InlineData(-768, 0)]
    [InlineData(96, -128)]
    [InlineData(-96, 128)]
    public void SupportedRiderReceivesOnlyActualPlatformDisplacement(int rawX, int rawY)
    {
        var (player, support) = PrepareMovingSupport("legacy");
        Vector before = player.Origin;
        var delta = new Vector(FixedSingle.FromSubpixels(rawX), FixedSingle.FromSubpixels(rawY));
        support.MoveSupport(delta);
        Assert.Equal(before + delta, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Theory]
    [InlineData("legacy")]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void ElevatorCanMoveBeforeInputAndTheRiderStillLaunchesWithoutInheritedSpeed(string profile)
    {
        var (player, support) = PrepareMovingSupport(profile);
        support.MoveSupport((0, -2));
        Assert.True(player.Landed);
        player.Tick(Keys.JUMP);
        if (player.Velocity.Y >= 0)
            player.Tick(Keys.JUMP);
        Assert.True(player.Velocity.Y < 0);
        Vector before = player.Origin, speed = player.Velocity;
        support.Observe(player);
        support.MoveSupport((0, -2));
        Assert.Equal(before, player.Origin);
        Assert.Equal(speed, player.Velocity);
        player.Tick(Keys.NONE);
        Assert.True(player.Velocity.Y >= 0);
    }

    [Theory]
    [InlineData("dead")]
    [InlineData("noclip")]
    [InlineData("static")]
    [InlineData("disabled")]
    [InlineData("collision-disabled")]
    public void CarryRespectsRiderEligibilityChangesAfterContact(string change)
    {
        var (player, support) = PrepareMovingSupport("legacy");
        if (change == "dead")
            player.Alive = false;
        if (change == "noclip")
            player.NoClip = true;
        if (change == "static")
            player.Static = true;
        if (change == "disabled")
            player.CanBeCarriedWhenLanded = false;
        if (change == "collision-disabled")
            SetSupportCollision(player, false);
        Vector before = player.Origin;
        support.MoveSupport((3, -2));
        Assert.Equal(before, player.Origin);
    }

    [Fact]
    public void StaleTopContactDoesNotCaptureARiderThatWalkedOffTheEdge()
    {
        var (player, support) = PrepareMovingSupport("legacy");
        player.Origin += (80, 0);
        Vector before = player.Origin;
        support.MoveSupport((3, -1));
        Assert.Equal(before, player.Origin);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RiderKeepsItsOffsetOnAnOscillatingFractionalSupport(bool platformFirst)
    {
        var (player, support) = PrepareMovingSupport("x2");
        player.Origin -= (0, 4);
        int firstContact = -1;
        for (int tick = 0; tick < 256; tick++)
        {
            int direction = tick < 128 ? -1 : 1;
            int speed = System.Math.Min(256, (tick % 128 + 1) * 4);
            Vector delta = (0, FixedSingle.FromSubpixels(direction * speed));
            if (!platformFirst)
                player.Tick(Keys.NONE);
            support.PreThink();
            support.Observe(player);
            support.MoveSupport(delta);
            if (platformFirst)
                player.Tick(Keys.NONE);
            if (firstContact < 0 && player.Landed && player.Hitbox.Bottom == support.Hitbox.Top)
                firstContact = tick;
            if (firstContact >= 0)
                Assert.True(player.Landed && player.Hitbox.Bottom == support.Hitbox.Top,
                    $"Update {tick}, platform-first {platformFirst}, feet {(double) player.Hitbox.Bottom}, surface {(double) support.Hitbox.Top}.");
        }
        Assert.InRange(firstContact, 0, 7);
    }
}
