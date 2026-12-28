using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class SolidContactProbe : Entity, IPlayerSolidContactSource
    {
        internal PlayerSolidContact Contact;
        internal Action? AfterRead;
        internal int Reads;
        internal Sprite? ResolvedSolid;
        public PlayerSolidContact GetPlayerSolidContact(Player player)
        {
            Reads++;
            var result = Contact;
            AfterRead?.Invoke();
            return result;
        }
        public void AddResolvedSolids(Player player, EntitySet<Sprite> solids)
        {
            if (ResolvedSolid != null)
                solids.Add(ResolvedSolid);
        }
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    private SolidContactProbe SolidSource(PlayerSolidContact contact)
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(SolidContactProbe).AssemblyQualifiedName!] = new(typeof(SolidContactProbe)) { Called = true };
        var source = engine.Entities.Create<SolidContactProbe>().Target;
        source.Contact = contact;
        source.Spawn(); source.NotifySpawn(); source.PostSpawn();
        return source;
    }

    private Probe SolidPlayer(string profile = "x3")
    {
        var player = engine.Entities.Create<Probe>(new { Origin = new Vector(256, 256) }).Target;
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        player.Origin = (256, 256);
        player.Fall(); player.ClearFloorContact();
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        player.Velocity = (0, 1);
        return player;
    }

    [Theory]
    [InlineData(64)]
    [InlineData(192)]
    [InlineData(1408)]
    public void X2ObjectLandingKeepsTheIncomingFallRegisterWithoutDrift(int speed)
    {
        SolidSource(new(Direction.DOWN));
        var player = SolidPlayer("x2");
        var initial = player.Origin;
        var fall = XSharp.Math.Fixed.FixedSingle.FromSubpixels(speed);
        player.Velocity = (0, fall);
        for (int i = 0; i < 5; i++)
        {
            player.Tick(Keys.NONE);
            Assert.Equal(initial, player.Origin);
            Assert.Equal(i < 4 ? fall : 0, player.Velocity.Y);
            Assert.Equal(i < 3, player.Landing);
        }
    }

    [Theory]
    [InlineData(Keys.LEFT, -1)]
    [InlineData(Keys.RIGHT, 1)]
    public void X2WalkingOnActorSupportDoesNotRequestAnotherLanding(Keys direction, int step)
    {
        SolidSource(new(Direction.DOWN));
        var player = SolidPlayer("x2");
        var initial = player.Origin;
        for (int i = 0; i < 8; i++) player.Tick(Keys.NONE);
        Assert.True(player.Standing);
        for (int i = 0; i < 3; i++)
        {
            player.Tick(direction);
            Assert.Equal(PlayerState.PRE_WALK, player.State);
            Assert.Equal(initial + new Vector(step * i, 0), player.Origin);
        }
        player.Tick(Keys.NONE);
        Assert.True(player.Standing);
        Assert.Equal(initial + new Vector(step * 2, 0), player.Origin);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2LateObjectContactWaitsForJumpReleaseDuringAscent(bool held)
    {
        SolidSource(new(Direction.DOWN));
        var player = SolidPlayer("x2");
        player.AscendingJump(18);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Velocity = (player.Physics.DashSpeed, XSharp.Math.Fixed.FixedSingle.FromSubpixels(-147));
        player.PushKeys(Keys.JUMP | Keys.RIGHT);
        player.Tick(held ? Keys.JUMP | Keys.RIGHT : Keys.RIGHT);
        Assert.Equal(!held, player.WalkingOnly);
        Assert.Equal(held ? player.Physics.DashSpeed : player.Physics.WalkingSpeed, player.Velocity.X);
        Assert.Equal(held ? XSharp.Math.Fixed.FixedSingle.FromSubpixels(-83) : 0, player.Velocity.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2DashEdgeTestsJumpBeforeLosingCrystalSupport(bool jump)
    {
        // Moth burner 444..445. The last dash update left the crystal's right edge.
        var player = SolidPlayer("x2");
        player.Dash(Direction.RIGHT, 9);
        player.Velocity = (player.Physics.DashSpeed, 0);
        var origin = player.Origin;
        Assert.False(player.Landed);
        var held = Keys.RIGHT | Keys.DASH;
        player.PushKeys(held);
        player.PushKeys(held);
        player.Tick(jump ? held | Keys.JUMP : held);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(jump, player.Jumping);
        Assert.Equal(!jump, player.Falling);
        if (jump)
            Assert.Equal(new Vector(0, XSharp.Math.Fixed.FixedSingle.FromSubpixels(-1363)), player.Velocity);
    }

    [Fact]
    public void OnlyControllerOwnedGeometryIsExcludedFromThePlayerSweep()
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(CapsuleSolid).AssemblyQualifiedName!] = new(typeof(CapsuleSolid)) { Called = true };
        var floor = engine.Entities.Create<CapsuleSolid>(new
        {
            Origin = new Vector(256, 270),
            Bounds = new Box(-16, 0, 32, 16)
        }).Target;
        floor.Spawn();
        floor.NotifySpawn();
        floor.PostSpawn();

        var source = SolidSource(default);
        source.ResolvedSolid = floor;
        var controlledPlayer = SolidPlayer("x1-strict");
        controlledPlayer.Tick(Keys.NONE);
        Assert.Equal(controlledPlayer.RequestedPhysicsOrigin, controlledPlayer.Origin);
        Assert.True(controlledPlayer.Velocity.Y > 0);

        source.Kill();
        var ordinaryPlayer = SolidPlayer("x1-strict");
        ordinaryPlayer.Tick(Keys.NONE);
        Assert.True(ordinaryPlayer.Origin.Y < ordinaryPlayer.RequestedPhysicsOrigin.Y);
        Assert.Equal(floor.Hitbox.Top, ordinaryPlayer.Hitbox.Bottom);
    }

    [Theory]
    [InlineData("legacy", false)] [InlineData("legacy", true)]
    [InlineData("x1", false)] [InlineData("x1", true)]
    [InlineData("x2", false)] [InlineData("x2", true)]
    [InlineData("x3", false)] [InlineData("x3", true)]
    public void ObjectWallContactCanLaunchARealWallJumpWithoutMapGeometry(string profile, bool left)
    {
        var side = left ? Direction.LEFT : Direction.RIGHT;
        SolidSource(new(Direction.NONE, side));
        var player = SolidPlayer(profile);
        player.Tick(Keys.NONE);
        Assert.Equal(side, player.GetWallJumpDir());
        Assert.True(player.CanWallJump);
        Assert.False(player.BlockedLeft); Assert.False(player.BlockedRight);
        player.Tick(Keys.JUMP);
        Assert.True(player.WallJumping);
        for (int frame = 0; frame < 8; frame++) player.Tick(Keys.JUMP);
        Assert.True(player.Velocity.Y < 0);
        Assert.True(left ? player.Velocity.X > 0 : player.Velocity.X < 0);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void LowSideContactsBlockMovementWithoutInventingClimbableWalls(bool left)
    {
        SolidSource(new(left ? Direction.LEFT : Direction.RIGHT));
        var player = SolidPlayer(); player.Tick(Keys.NONE);
        Assert.Equal(left, player.BlockedLeft);
        Assert.Equal(!left, player.BlockedRight);
        Assert.False(player.CanWallJump);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void ReviewedObjectContactTakesPriorityOverTheOrdinaryMapClearanceProbe(bool left)
    {
        engine.World.ForegroundLayout.AddMap((left ? 208 : 240, 352), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((left ? 192 : 256, 384), CollisionData.SOLID);
        var player = SolidPlayer("x2");
        player.Origin = (left ? 214 : 250, 387); player.Velocity = (0, 0);
        Assert.False(player.WorldCollider.BlockedUp);
        Assert.NotEqual(Direction.NONE, player.GetWallJumpDir());
        Assert.False(player.CanWallJump);
        var source = SolidSource(new(Direction.NONE, left ? Direction.LEFT : Direction.RIGHT));
        player.Tick(Keys.NONE);
        Assert.True(player.CanWallJump);
        source.Contact = default;
        player.Tick(Keys.NONE);
        Assert.False(player.CanWallJump);
    }

    [Fact]
    public void ContactsAreSampledOnceAndDoNotChangeDuringTheSamePlayerUpdate()
    {
        var source = SolidSource(new(Direction.DOWN | Direction.LEFT, Direction.RIGHT));
        source.AfterRead = () => source.Contact = default;
        var player = SolidPlayer(); player.Tick(Keys.NONE);
        Assert.True(player.Landed); Assert.True(player.BlockedLeft);
        Assert.Equal(Direction.RIGHT, player.GetWallJumpDir());
        Assert.Equal(1, source.Reads);
        player.Tick(Keys.NONE);
        Assert.False(player.Landed); Assert.False(player.BlockedLeft);
        Assert.Equal(Direction.NONE, player.GetWallJumpDir());
        Assert.Equal(2, source.Reads);
    }

    [Fact]
    public void X3ControllerFloorSupportsWalkingAndADashJumpWithoutMapGeometry()
    {
        var source = SolidSource(new(Direction.DOWN));
        var player = SolidPlayer();
        player.Tick(Keys.RIGHT);
        Assert.Equal(PlayerState.WALK, player.State);
        player.Tick(Keys.RIGHT | Keys.DASH);
        Assert.Equal(PlayerState.PRE_DASH, player.State);
        player.Tick(Keys.RIGHT | Keys.DASH | Keys.JUMP);
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
        source.Contact = default;
        player.Tick(Keys.RIGHT | Keys.DASH | Keys.JUMP);
        Assert.False(player.Landed);
        Assert.Equal(player.Physics.DashSpeed, player.Velocity.X);
        Assert.True(player.Velocity.Y < 0);
    }

    [Fact]
    public void PreviousFloorContactCannotCancelThePlayersUpwardImpulse()
    {
        SolidSource(new(Direction.DOWN));
        var player = SolidPlayer();
        player.Velocity = (0, -4);
        var y = player.Origin.Y;
        player.Tick(Keys.NONE);
        Assert.False(player.Landed);
        Assert.True(player.Velocity.Y < 0);
        Assert.True(player.Origin.Y < y);
    }

    [Fact]
    public void LiveSourcesUnionPhysicalSidesAndTheLastWallJumpSourceWins()
    {
        SolidSource(new(Direction.LEFT | Direction.DOWN, Direction.RIGHT));
        var last = SolidSource(new(Direction.RIGHT | Direction.UP, Direction.LEFT));
        var player = SolidPlayer(); player.Tick(Keys.NONE);
        Assert.True(player.Landed && player.BlockedLeft && player.BlockedRight && player.BlockedUp);
        Assert.Equal(Direction.LEFT, player.GetWallJumpDir());
        last.Kill(); player.Tick(Keys.NONE);
        Assert.True(player.Landed && player.BlockedLeft);
        Assert.False(player.BlockedRight || player.BlockedUp);
        Assert.Equal(Direction.RIGHT, player.GetWallJumpDir());
    }

    [Fact]
    public void RemovedSourcesAndNoClipNeverRetainSolidContactEffects()
    {
        var source = SolidSource(new(Direction.LEFT | Direction.DOWN | Direction.UP, Direction.RIGHT));
        var player = SolidPlayer(); player.Tick(Keys.NONE);
        Assert.True(player.Landed && player.BlockedLeft && player.BlockedUp && player.CanWallJump);
        player.NoClip = true;
        Assert.False(player.Landed || player.BlockedLeft || player.BlockedUp || player.CanWallJump);
        player.NoClip = false;
        source.Kill(); player.Tick(Keys.NONE);
        Assert.False(player.Landed || player.BlockedLeft || player.BlockedUp || player.CanWallJump);
    }
}
