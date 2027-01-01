using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareRabbitSprites()
    {
        if (Get<Dictionary<string, int>>("spriteSheetsByName").ContainsKey(RabbitRideArmorVisuals.SheetName))
            return;
        PrepareFacingSprite<RabbitRideArmor>(RabbitRideArmorVisuals.SheetName,
            RabbitRideArmorVisuals.SequenceName, RabbitRideArmorVisuals.FrameCount);
        Get<Dictionary<string, int>>("precachedPalettesByName")[RabbitRideArmorVisuals.SheetName] = 0;
    }

    [Theory]
    [InlineData(-1, 132, Direction.LEFT)]
    [InlineData(0, 69, Direction.RIGHT)]
    [InlineData(1, 69, Direction.RIGHT)]
    public void X2RabbitPilotClaimsOneSlotAndOnlyTheNextPilotStartsMounted(int difference, int x, Direction facing)
    {
        Prepare(typeof(RideroidG));
        Target().Origin = (100 + difference, 100);
        var first = (RideroidG) Spawn(typeof(RideroidG));
        Assert.Equal(3, first.Health.Floor());
        var rabbit = Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
        Assert.True(rabbit.Spawning);
        var other = (RideroidG) Spawn(typeof(RideroidG));
        Assert.Equal(48, other.Health.Floor());
        Assert.Equal(new Vector(100, 84), other.Origin);
        Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
        rabbit.NotifySpawn();
        rabbit.PostSpawn();
        Assert.Equal(new Vector(x, 84), rabbit.Origin);
        Assert.Equal(facing, rabbit.Direction);
        Assert.Null(rabbit.Rider);
        Assert.Equal(32, rabbit.Health.Floor());
        Assert.True(rabbit.ConsumeForEnemy());
        Assert.True(rabbit.MarkedToRemove);
        Assert.False(rabbit.ConsumeForEnemy());
    }

    [Fact]
    public void X2RabbitPremountedEnemyLeavesTheFreeVehicleSlotAlone()
    {
        Prepare(typeof(RideroidG));
        RideroidG hostile = engine.Entities.Create<RideroidG>(new
        {
            Origin = new Vector(100, 100),
            StartsMounted = true
        });
        hostile.Spawn();
        hostile.NotifySpawn();
        hostile.PostSpawn();
        Assert.Empty(engine.Entities.OfType<RabbitRideArmor>());
        Assert.Equal(48, hostile.Health.Floor());
        Assert.Equal(84, hostile.Origin.Y.Floor());
    }

    [Fact]
    public void X2RabbitPilotUsesLiveArmorPositionAtTakeoffAndConsumesTheVehicleOnLanding()
    {
        Prepare(typeof(RideroidG));
        Floor();
        Target().Origin = (50, 170);
        var pilot = (RideroidG) Spawn(typeof(RideroidG));
        var rabbit = Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
        rabbit.NotifySpawn();
        rabbit.PostSpawn();
        Assert.True(rabbit.Origin.X > pilot.Origin.X);
        // Move the empty body across the pilot before the boarding decision.
        rabbit.Origin = (68, 164);
        pilot.Origin = (100, 174);
        pilot.Health = 2;
        TickPlatformSprite(pilot);
        TickPlatformSprite(pilot);
        Assert.Equal(Direction.LEFT, pilot.Direction);
        Assert.True(pilot.Velocity.X < 0);
        for (int tick = 0; tick < 80 && pilot.Health < 48; tick++)
            TickPlatformSprite(pilot);
        Assert.True(rabbit.MarkedToRemove);
        Assert.Equal(48, pilot.Health.Floor());
    }
}

public sealed partial class LadderGapPhysicsTests
{
    public sealed class RabbitTarget : Enemy
    {
        protected override Box GetHitbox() => new(-3, -3, 6, 6);
        protected override void OnDamaged(Sprite attacker, FixedSingle damage) => Invincible = true;
    }

    private (Probe Player, RabbitRideArmor Armor) RabbitArena(int approach = 0, bool marker = true, Vector? placement = null, SpriteSheet? graphics = null)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T) typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        var sheet = graphics ?? new Sheet();
        var sequence = sheet.AddFrameSquence(RabbitRideArmorVisuals.SequenceName);
        for (int i = 0; i < RabbitRideArmorVisuals.FrameCount; i++)
            sequence.AddFrame(new Box(0, 0, 64, 64), Box.EMPTY_BOX, 1, i == 0);
        Field<Dictionary<string, int>>("spriteSheetsByName")[RabbitRideArmorVisuals.SheetName] = sheets.Count;
        sheets.Add(sheet);
        Field<Dictionary<string, int>>("precachedPalettesByName")[RabbitRideArmorVisuals.SheetName] = 0;
        Set("precachedPalettes", new List<Palette> { null! });
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(RabbitRideArmor), typeof(RabbitTarget), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        if (!placement.HasValue)
            for (int x = 0; x < 512; x += 16)
                engine.World.ForegroundLayout.AddMap((x, 320), CollisionData.SOLID);
        var origin = placement ?? new Vector(160, marker ? 296 : 292);
        Probe player = engine.Entities.Create<Probe>(new { Origin = origin + (approach, -16) });
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Visible = true;
        player.EnableVehicleCollisions();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        RabbitRideArmor armor = engine.Entities.Create<RabbitRideArmor>(new
        {
            Origin = origin,
            OffsetFromApproach = marker
        });
        armor.Spawn();
        Assert.Equal(RabbitRideArmorVisuals.IdleImage, armor.Animations[RabbitRideArmorVisuals.SequenceName].CurrentFrame);
        armor.NotifySpawn();
        armor.PostSpawn();
        return (player, armor);
    }

    private static void AdvanceRabbit(RabbitRideArmor armor)
    {
        armor.PreThink();
        armor.DoFrame();
        armor.PostThink();
    }

    private (Probe Player, RabbitRideArmor Armor) BoardRabbit(SpriteSheet? graphics = null)
    {
        var (player, armor) = RabbitArena(graphics: graphics);
        player.Origin = (armor.Origin.X + 0.5, 292.25);
        for (int tick = 0; tick < 100 && armor.Phase != RabbitRideArmorState.Standing; tick++)
            AdvanceRabbit(armor);
        Assert.Equal(RabbitRideArmorState.Standing, armor.Phase);
        Assert.Same(player, armor.Rider);
        Assert.Same(armor, player.MountedVehicle);
        return (player, armor);
    }

    // Source table in tools/parity/test_x2_bank03_rabbit.py, tested against
    // the package terrain independently of actor admission or rendering.
    [Theory]
    [InlineData(6, 1088, 872, -1, 1120, 868, 13, 192, 640, true)]
    [InlineData(6, 1088, 872, 0, 1057, 868, 13, 192, 640, true)]
    [InlineData(8, 800, 1696, -1, 832, 1684, 9, 64, 384, true)]
    [InlineData(8, 800, 1696, 0, 769, 1700, 16, 192, 832, false)]
    public void X2RabbitSettlesOnBothNativeMapApproaches(int stage, int eventX, int eventY,
        int approach, int x, int floor, int landing, int impactFraction, int impactSpeed, bool boards)
    {
        var level = LevelPackage.Read(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", $"{stage:00}.xlevel"));
        Assert.Equal(OriginalGame.X2, level.Game);
        Assert.Equal(stage, level.Stage);
        new JsonLevelLoader(level).ApplyGeometry(engine);
        Set("partition", new Partition<Entity>(new Box(0, 0, 2048, 2048), 8, 8));
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (eventX - 128, eventY - 128);
        var (player, armor) = RabbitArena(approach, placement: new Vector(eventX, eventY));
        Assert.Equal(new Vector(x, eventY - 16), armor.Origin);
        player.Origin = armor.Origin;
        for (int tick = 1; tick <= landing + 49; tick++)
        {
            AdvanceRabbit(armor);
            if (tick == landing)
                Assert.Equal(RabbitRideArmorState.Dismounting, armor.Phase);
            // The singleton's +7 fraction survives the floor correction.
            // +1C retains impact speed for the contact and transition visits.
            // The next 17 settling updates each add a quarter pixel.
            int steps = System.Math.Max(tick - 2, 0);
            int settle = System.Math.Clamp(tick - landing, 0, 17);
            int y = tick < landing - 1
                ? (eventY - 16) * 256 + 32 * steps * (steps + 1)
                : floor * 256 + ((impactFraction + 64 * settle) & 255);
            int vy = tick < landing - 1 ? 64 * steps : tick <= landing ? impactSpeed : 64;
            Assert.Equal(new Vector(x, FixedSingle.FromSubpixels(y)), armor.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(vy)), armor.Velocity);
            Assert.Equal(boards && tick >= landing + 19, player.MountedVehicle == armor);
        }
        Assert.Equal(boards ? RabbitRideArmorState.Standing : RabbitRideArmorState.Idle, armor.Phase);
    }

    [Fact]
    public void X2RabbitSettlesBeforeAcceptingThePilotAndCompletesTheBoardingScript()
    {
        var (player, armor) = RabbitArena();
        player.Origin = armor.Origin;
        for (int tick = 1; tick <= 63; tick++)
        {
            AdvanceRabbit(armor);
            Assert.Equal(tick >= 32, player.MountedVehicle == armor);
            if (tick == 2) Assert.Equal(RabbitRideArmorState.Falling, armor.Phase);
            if (tick == 13)
            {
                Assert.Equal(292, armor.Origin.Y.Floor());
                Assert.Equal(RabbitRideArmorState.Dismounting, armor.Phase);
                Assert.True(armor.CameraShakeActive);
            }
            if (tick == 14) Assert.Equal(24, armor.CurrentAnimation.CurrentFrame);
            if (tick == 29) Assert.Equal(26, armor.CurrentAnimation.CurrentFrame);
            if (tick is 30 or 31) Assert.Equal(RabbitRideArmorState.Idle, armor.Phase);
            if (tick is 32 or 61) Assert.Equal(RabbitRideArmorState.Mounting, armor.Phase);
            if (tick is 62 or 63) Assert.Equal(RabbitRideArmorState.Standing, armor.Phase);
        }
    }

    // tools/parity/test_x2_bank03_rabbit.py. Translate the stage-six floor
    // by whole tiles, leaving the authored marker 24 pixels above it.
    [Theory]
    [InlineData(-1, 192, -13, 0, false)]
    [InlineData(-1, 192, -12, 0, true)]
    [InlineData(-1, 192, 32, 0, true)]
    [InlineData(-1, 192, 33, 0, false)]
    [InlineData(0, 129, -33, 0, false)]
    [InlineData(0, 129, -32, 0, true)]
    [InlineData(0, 129, 12, 0, true)]
    [InlineData(0, 129, 13, 0, false)]
    [InlineData(0, 129, 0, -20, false)]
    [InlineData(0, 129, 0, -19, true)]
    [InlineData(0, 129, 0, 21, true)]
    [InlineData(0, 129, 0, 22, false)]
    public void X2RabbitBoardingUsesTheMirroredOpenSensorAndInclusiveIntegerEdges(
        int approach, int x, int dx, int dy, bool boards)
    {
        var (player, armor) = RabbitArena(approach);
        Assert.Equal(new Vector(x, 280), armor.Origin);
        Assert.Equal(approach < 0 ? Direction.LEFT : Direction.RIGHT, armor.Direction);
        Assert.Equal(34, armor.CollisionBox.Width.Floor());
        Assert.Equal(46, armor.CollisionBox.Height.Floor());
        player.Origin = (x + dx + 0.75, 292 + dy + 0.75);
        for (int i = 0; i < 70; i++)
            AdvanceRabbit(armor);
        Assert.Equal(292, armor.Origin.Y.Floor());
        Assert.Equal(boards, player.MountedVehicle == armor);
        Assert.Equal(boards, armor.Rider == player);
        Assert.Equal(boards, player.InputLocked);
        Assert.Equal(!boards, player.Visible);
        Assert.Equal(!boards, player.CheckCollisionWithWorld);
        Assert.Equal(!boards, player.CheckCollisionWithSolidSprites);
        Assert.Equal(!boards, player.CheckTouchingEntities);
        Assert.Equal(boards ? 30 : 34, armor.CollisionBox.Width.Floor());
        Assert.Equal(boards ? 66 : 46, armor.CollisionBox.Height.Floor());
        Assert.Equal(boards ? 34 : 12, player.Hitbox.Width.Floor());
        Assert.Equal(boards ? 64 : 28, player.Hitbox.Height.Floor());
        if (boards)
        {
            Assert.False(armor.ConsumeForEnemy());
            Assert.Equal(new Vector(x + 0.75, 292.75), player.Origin);
        }
    }

    [Fact]
    public void X2RabbitKeepsCustomCoordinatesAndDeclinesDuplicateNativePlacements()
    {
        var (_, armor) = RabbitArena(marker: false);
        Assert.Equal(new Vector(160, 292), armor.Origin);
        RabbitRideArmor duplicate = engine.Entities.Create<RabbitRideArmor>(new
        {
            Origin = new Vector(208, 296),
            OffsetFromApproach = true
        });
        duplicate.Spawn();
        duplicate.NotifySpawn();
        duplicate.PostSpawn();
        Assert.True(duplicate.MarkedToRemove);
        Assert.True(armor.Alive);
        Assert.False(armor.MarkedToRemove);
    }

    [Fact]
    public void X2RabbitConsumesActualPlayerInputAndRestoresThePilotAfterAirborneExit()
    {
        var (player, armor) = BoardRabbit();
        void Step(Keys keys)
        {
            player.Tick(keys);
            AdvanceRabbit(armor);
        }
        var start = armor.Origin;
        for (int i = 0; i < 5; i++)
            Step(Keys.RIGHT);
        Assert.True(armor.Origin.X > start.X);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(armor.Origin.RoundToFloor() + new Vector(0.5, 0.25), player.Origin);
        for (int i = 0; i < 4; i++)
            Step(Keys.RIGHT | Keys.JUMP);
        Assert.True(armor.Origin.Y < start.Y);
        Step(Keys.UP);
        Step(Keys.UP | Keys.JUMP);
        Assert.Same(player, armor.Rider);
        Step(Keys.UP | Keys.JUMP);
        Assert.Null(player.MountedVehicle);
        Assert.Null(armor.Rider);
        Assert.False(player.InputLocked);
        Assert.True(player.Invincible);
        Assert.Equal(64, player.RemainingInvincibilityFrames);
        Assert.True(player.Visible);
        Assert.True(player.CheckCollisionWithWorld && player.CheckCollisionWithSolidSprites && player.CheckTouchingEntities);
        Assert.Equal(12, player.Hitbox.Width.Floor());
        Assert.Equal(FixedSingle.FromSubpixels(-0x553), player.Velocity.Y);
        Assert.Equal(0, player.Velocity.X.Floor());
        Assert.Equal(FixedSingle.FromSubpixels(0x178), player.AirSpeed);
        Assert.True(armor.Velocity.Y >= 0);
        // $03:87B4 detaches the pilot, but the open sensor is written by
        // $03:8128 only after the empty vehicle lands and settles.
        Assert.Equal(30, armor.CollisionBox.Width.Floor());
        Assert.Equal(66, armor.Hitbox.Height.Floor());
        var height = player.Origin.Y;
        Step(Keys.JUMP);
        Assert.True(player.Origin.Y < height);
        player.Origin = (400, 180);
        for (int i = 0; i < 90 && armor.Phase != RabbitRideArmorState.Idle; i++)
            AdvanceRabbit(armor);
        Assert.Equal(RabbitRideArmorState.Idle, armor.Phase);
        Assert.Equal(30, armor.CollisionBox.Width.Floor());
        AdvanceRabbit(armor);
        Assert.Equal(34, armor.CollisionBox.Width.Floor());
        Assert.Equal(12, armor.Hitbox.Height.Floor());
    }

    [Fact]
    public void X2RabbitArmorReceivesDamageAndCooldownWithoutDebitingPilotHealth()
    {
        var (player, armor) = BoardRabbit();
        var source = engine.Entities.Create<RabbitTarget>().Target;
        source.Alive = true;
        source.Origin = armor.Origin + (1, -8);
        source.ContactDamage = 2;
        var hp = player.Health;
        AdvanceRabbit(armor);
        Assert.Equal(30, armor.Health.Floor());
        Assert.Equal(armor.Health.Floor(), armor.Control.Health);
        Assert.Equal(121, armor.Control.DamageCooldown);
        source.Hurt(armor, 2);
        Assert.Equal(30, armor.Health.Floor());
        Assert.Equal(hp, player.Health);
        Assert.Same(armor, player.MountedVehicle);
        source.Origin = (450, 220);
        var initial = armor.Origin.X.Floor();
        for (int i = 0; i < 9; i++)
            AdvanceRabbit(armor);
        Assert.Equal(initial - 7, armor.Origin.X.Floor());
        Assert.Equal(initial - 7, player.Origin.X.Floor());
        armor.Kill();
        Assert.Null(player.MountedVehicle);
        Assert.True(player.Visible);
        Assert.False(player.InputLocked);
    }

    [Fact]
    public void X2RabbitLethalHitKeepsTheSlotThroughWarningAndEjectsBeforeRetirement()
    {
        var (player, armor) = BoardRabbit();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T) typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        var explosion = new Sheet();
        var sequence = explosion.AddFrameSquence("Explosion");
        for (int i = 0; i < 22; i++)
            sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
        Field<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(explosion);
        Field<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(ExplosionEffect).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(ExplosionEffect)) { Called = true };
        var source = engine.Entities.Create<RabbitTarget>().Target;
        source.Alive = true;
        source.Origin = (460, 160);
        source.Hurt(armor, 32);
        Assert.True(armor.Control.Overheating);
        for (int i = 1; i < 494; i++)
        {
            AdvanceRabbit(armor);
            Assert.Same(armor, player.MountedVehicle);
            Assert.False(armor.MarkedToRemove);
        }
        AdvanceRabbit(armor);
        Assert.Null(player.MountedVehicle);
        Assert.True(player.Visible);
        Assert.Equal(FixedSingle.FromSubpixels(-0x553), player.Velocity.Y);
        Assert.Equal(RabbitRideArmorState.Exploding, armor.Phase);
        Assert.True(armor.InvisibleOnNextFrame);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        for (int i = 0; i < 30; i++)
            AdvanceRabbit(armor);
        Assert.True(RabbitRideArmor.SlotOccupied(engine));
        AdvanceRabbit(armor);
        Assert.True(armor.MarkedToRemove);
        Assert.False(RabbitRideArmor.SlotOccupied(engine));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RabbitFistRequiresAFreeWeaponSlotAndReleasesTheReservation(bool full)
    {
        var (player, armor) = BoardRabbit();
        engine.UseOriginalObjectSlots = true;
        var slots = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
        if (full)
            for (int i = 0; i < 9; i++)
                Assert.True(slots.TryAllocate(100 + i, out _));
        var target = engine.Entities.Create<RabbitTarget>().Target;
        target.Alive = true;
        target.Health = 64;
        target.ContactDamage = 0;
        target.Origin = armor.Origin + (34, 4);
        bool sawPunch = false;
        for (int i = 0; i < 28; i++)
        {
            player.Tick(i == 0 ? Keys.SHOT : Keys.NONE);
            AdvanceRabbit(armor);
            if (!armor.Control.PunchActive)
                continue;
            sawPunch = true;
            Assert.Equal(!full, armor.PunchActive);
            Assert.Equal(!full, slots.TryGetOwnedSlot(armor.Index, out _));
            if (!full)
                Assert.Equal(0xBA3D + 4 * armor.Control.PunchStage, slots.ReadRetainedWord(armor.Index, 0x20));
            Assert.Equal(0x19, armor.NativeWeaponIndex);
            Assert.Equal(OriginalGame.X2, armor.WeaponGame);
        }
        Assert.True(sawPunch);
        Assert.Equal(full ? 64 : 48, target.Health.Floor());
        Assert.Equal(full ? 0 : 9, slots.FreeCount);
    }
}
