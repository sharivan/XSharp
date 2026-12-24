using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.MegaEDX;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1-strict", true)]
    [InlineData("x1-strict", false)]
    [InlineData("x2", true)]
    [InlineData("x3", false)]
    public void GroundedDoorHandoffStandsAsClosingStartsAndNeverSlides(string profile, bool dash)
    {
        var player = SolidPlayer(profile);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.World.ForegroundLayout.AddMap((128, 144), CollisionData.SOLID);
        if (dash) player.Dash(Direction.RIGHT);
        else player.Walk(Direction.RIGHT);
        player.Origin = (136, 127);
        player.Velocity = (3, 0);
        Assert.True(player.HasFloorContact);
        var origin = player.Origin;
        player.InputLocked = true;
        player.StartBossDoorCrossing();
        player.BeginDoorLanding();
        player.Tick(Keys.NONE);
        Assert.True(player.Standing);
        player.StopBossDoorCrossing();
        player.RestoreDoorControllerSpeed((3, 0));
        player.InputLocked = false;
        for (int i = 0; i < 3; i++)
        {
            player.Tick(Keys.NONE);
            Assert.True(player.Standing);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        }
    }

    [Theory]
    [InlineData(OriginalGame.X1, CollisionData.RIGHT_CONVEYOR, 128)]
    [InlineData(OriginalGame.X1, CollisionData.LEFT_CONVEYOR, -128)]
    [InlineData(OriginalGame.X1, CollisionData.SOLID, 0)]
    [InlineData(OriginalGame.X2, CollisionData.RIGHT_CONVEYOR, 0)]
    public void ClosingDoorAllowsX1FloorContactWithoutIntegratingStoredSpeed(
        OriginalGame game, CollisionData material, int push)
    {
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte)game);
        Set("mmx", core);
        var player = SolidPlayer("x1-strict");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.World.ForegroundLayout.AddMap((128, 144), material);
        player.Origin = (136, 127);
        player.Velocity = (3, 0);
        player.InputLocked = true;
        player.StartBossDoorCrossing();
        player.BeginDoorLanding();
        for (int i = 1; i <= 3; i++)
        {
            player.Tick(Keys.LEFT | Keys.JUMP);
            Assert.True(player.Standing);
            Assert.Equal(new Vector(136 + FixedSingle.FromSubpixels(push * i), 127), player.Origin);
            Assert.Equal(new Vector(3, 0), player.Velocity);
        }
    }

    [Theory]
    [InlineData(CollisionData.RIGHT_CONVEYOR, true)]
    [InlineData(CollisionData.LEFT_CONVEYOR, false)]
    [InlineData(CollisionData.SOLID, false)]
    public void OnlyTheOwnerMayCarryAWaitingPlayerOnAnApproachBelt(CollisionData floor, bool moves)
    {
        var owner = SolidPlayer();
        var player = SolidPlayer("x1-strict");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.World.ForegroundLayout.AddMap((128, 144), floor);
        player.Origin = (136, 127);
        player.Velocity = (1, 0);
        player.BeginEncounterHold(owner);
        Assert.True(player.IsEncounterHeldBy(owner));
        Assert.False(player.TryAdvanceEncounterConveyor(player, Direction.RIGHT));
        Assert.Equal(new Vector(136, 127), player.Origin);
        Assert.Equal(moves, player.TryAdvanceEncounterConveyor(owner, Direction.RIGHT));
        Assert.Equal(new Vector(136 + FixedSingle.FromSubpixels(moves ? 128 : 0), 127), player.Origin);
        Assert.Equal(new Vector(1, 0), player.Velocity);
        player.EndEncounterHold(owner);
        Assert.False(player.InputLocked);
        Assert.False(player.TryAdvanceEncounterConveyor(owner, Direction.RIGHT));
    }

    private BossDoor PrepareRoomCrossing(OriginalGame game, Probe player, Vector entry, int hold = 0)
    {
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte) game);
        Set("mmx", core);
        Set("cameraConstraints", new List<Vector>());
        Set("aliveEntities", new EntitySet<Entity>());
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.CameraConstraintsBox = new Box(0, 0, 768, 768);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(BossDoor), typeof(BossDoorSprite) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var door = engine.Entities.Create<BossDoor>(new
        {
            AwaysVisible = false,
            Origin = new Vector(384, 384),
            Orientation = game == OriginalGame.X2 ? BossDoorOrientation.HORIZONTAL : BossDoorOrientation.VERTICAL,
            Style = game == OriginalGame.X2 ? BossDoorStyle.Standard : BossDoorStyle.Room,
            PostCloseHoldFrames = hold
        }).Target;
        typeof(BossDoor).GetField("crossing", flags)!.SetValue(door, true);
        typeof(BossDoor).GetField("entryVelocity", flags)!.SetValue(door, entry);
        player.StartBossDoorCrossing(true);
        player.InputLocked = true;
        player.Velocity = entry;
        return door;
    }

    [Theory]
    [InlineData(OriginalGame.X2, "x2", true)]
    [InlineData(OriginalGame.X2, "x3", false)]
    [InlineData(OriginalGame.X3, "x3", false)]
    [InlineData(OriginalGame.X3, "x2", true)]
    public void RoomDoorIntegratesOnlyItsOwnAxisOncePerUpdate(OriginalGame game, string profile, bool earlyPhysics)
    {
        var player = SolidPlayer(profile);
        bool floor = game == OriginalGame.X2;
        var entry = new Vector(FixedSingle.FromSubpixels(-290), FixedSingle.FromSubpixels(960));
        var door = PrepareRoomCrossing(game, player, entry);
        var origin = player.Origin = new Vector(264.875, 284.625);
        var speed = FixedSingle.FromSubpixels(floor ? 192 : 116);
        var motion = floor ? new Vector(0, speed) : new Vector(speed, 0);
        door.OnStartPlayerCrossing();
        Assert.Equal(origin, player.Origin);
        Assert.Equal(floor ? new Vector(entry.X, speed) : new Vector(speed, entry.Y), player.Velocity);
        for (int tick = 0; tick < 12; tick++)
        {
            if (earlyPhysics) player.Tick(Keys.NONE);
            door.OnPlayerCrossing(tick);
            if (!earlyPhysics) player.Tick(Keys.NONE);
            origin += motion;
            Assert.Equal(origin, player.Origin);
            Assert.Equal(origin, player.RequestedPhysicsOrigin);
        }
    }

    private sealed class RoomLock : CameraLockTrigger
    {
        public void Touch(Player player) => OnTrigger(player);
    }

    [Theory]
    [InlineData(Keys.NONE)]
    [InlineData(Keys.LEFT)]
    public void ToxicSeahorseExitRestoresCameraEventsAndSpeedBeforeReleasingInput(Keys held)
    {
        var player = SolidPlayer();
        var entry = new Vector(FixedSingle.FromSubpixels(376), 0);
        player.Direction = Direction.RIGHT;
        var door = PrepareRoomCrossing(OriginalGame.X3, player, entry, 255);
        var region = engine.Entities.Create<RoomLock>().Target;
        region.MinimumX = 32;
        int applied = 0;
        region.ApplyLimitsEvent += (_, _) => applied++;
        player.BeginDoorLanding();
        engine.World.ForegroundLayout.AddMap((128, 144), CollisionData.SOLID);
        var origin = player.Origin = new Vector(136, 127);
        player.Tick(Keys.NONE);
        region.Touch(player);
        Assert.Equal(0, applied);

        door.OnEndClosing();
        region.Touch(player);
        Assert.Equal(1, applied);
        Assert.Equal(32, engine.CameraConstraintsBox.Left.Floor());
        for (int i = 0; i < 255; i++)
        {
            Assert.True(player.CrossingBossDoor && player.InputLocked);
            Assert.Equal(entry, player.Velocity);
            player.Tick(held);
            Assert.Equal(origin, player.Origin);
            door.AdvanceHold();
        }
        Assert.False(player.CrossingBossDoor || player.InputLocked);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(entry, player.Velocity);
        player.PostThink();
        Assert.Equal(origin, player.Origin);
        // A held direction can pass through the movement input buffer. Use
        // the opposite of the saved speed to distinguish it from a slide.
        player.Tick(held);
        if (held == Keys.LEFT)
        {
            Assert.Equal(Direction.LEFT, player.Direction);
            Assert.Equal(origin, player.Origin);
            player.Tick(held);
            Assert.True(player.Velocity.X < 0);
            Assert.True(player.Origin.X < origin.X);
        }
        else
        {
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            Assert.Equal(origin, player.Origin);
        }
    }

    [Fact]
    public void RemovingAHeldRoomDoorDoesNotRunALateHandoffOrCancelAnotherFreeze()
    {
        var player = SolidPlayer("x3");
        var door = PrepareRoomCrossing(OriginalGame.X3, player, new Vector(2, 0), 255);
        Assert.Same(door, engine.Entities[door.Index]);
        door.Alive = true;
        door.OnEndClosing();
        Assert.True(player.CrossingBossDoor && player.InputLocked);
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        bool completed = false;
        engine.FreezeSprites(60, () => completed = true, player);

        door.Kill();

        Assert.True(engine.FreezingSprites);
        Assert.False(completed);
        Assert.False(player.InputLocked || player.CrossingBossDoor || player.DoorHoldsCameraTriggers);
        Assert.True(player.CheckCollisionWithWorld && player.CheckCollisionWithSolidSprites);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Same(player, engine.Camera.FocusOn);
        Assert.False(engine.Camera.NoConstraints);
        player.InputLocked = true;
        for (int i = 0; i < 255; i++) door.AdvanceHold();
        Assert.True(player.InputLocked);
        Assert.False(completed);
    }

    [Fact]
    public void FinalDoorWithoutARegisteredEncounterReturnsControl()
    {
        var player = SolidPlayer("x1-strict");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("aliveEntities", new EntitySet<Entity>());
        var door = new BossDoor { StartBossBattle = true };
        typeof(BossDoor).GetField("crossing", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(door, true);
        player.StartBossDoorCrossing();
        player.InputLocked = true;
        player.Invincible = true;
        player.BeginDoorLanding();

        door.OnEndClosing();

        Assert.False(engine.BossBattle);
        Assert.False(engine.BossIntroducing);
        Assert.False(player.CrossingBossDoor);
        Assert.False(player.InputLocked);
        Assert.False(player.Invincible);
        Assert.Same(player, engine.Camera.FocusOn);
    }

    [Theory]
    [InlineData("legacy", true)]
    [InlineData("x1-strict", false)]
    [InlineData("x2", false)]
    [InlineData("x3", true)]
    public void ClosingDoorDropsTheEntryPoseAndDoesNotCarryHorizontalMotion(string profile, bool dash)
    {
        var player = SolidPlayer(profile);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        if (dash) player.Dash(Direction.RIGHT);
        else player.Walk(Direction.RIGHT);
        typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(player, true);
        var door = new BossDoor();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(BossDoor).GetField("crossing", flags)!.SetValue(door, true);
        typeof(BossDoor).GetField("entryVelocity", flags)!.SetValue(door, new Vector(3, -2));
        player.StartBossDoorCrossing();
        player.InputLocked = true;
        player.Velocity = (1, -2);
        player.BeginDoorLanding();
        player.Tick(Keys.NONE);
        Assert.False(player.Shooting);
        Assert.True(player.Falling);
        door.OnEndClosing();
        Assert.True(player.Falling);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, player.DoorMotion);
    }
}
