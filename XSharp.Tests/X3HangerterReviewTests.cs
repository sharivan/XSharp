using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void HangerterHangsWithoutFiringAndCyclesEveryTwoTicks()
    {
        Prepare(typeof(Hangerter));
        var actor = (Hangerter) Spawn(typeof(Hangerter));
        Assert.False(actor.UsesGenericController);
        Assert.False(actor.IsLinked);
        Assert.Equal((FixedSingle) 5, actor.Health);
        Assert.Equal((FixedSingle) 1, actor.ContactDamage);
        Assert.Equal((FixedSingle) 48, actor.Hitbox.Width);
        Assert.Equal((FixedSingle) 18, actor.Hitbox.Height);
        Assert.Equal(new Vector(100, 132), actor.ChimeraOrigin);
        int[] frames = [0, 4, 1, 5, 2, 6, 3, 7];
        for (int tick = 0; tick <= 32; tick++)
        {
            if (tick != 0)
                StepHangerter(actor);
            Assert.Equal(tick, actor.ControllerAge);
            Assert.Equal(new Vector(100, 100), actor.Origin);
            Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
            Assert.Equal("Original", actor.CurrentAnimationName);
            Assert.Equal(frames[tick / 2 % frames.Length], actor.CurrentAnimation.CurrentFrame);
            Assert.False(actor.ReleaseRequested);
        }
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Theory]
    [InlineData(0, RideArmorModels.Chimera, true)]
    [InlineData(0, RideArmorModels.Hawk | RideArmorModels.Frog, false)]
    [InlineData(1, RideArmorModels.Chimera, false)]
    [InlineData(255, RideArmorModels.Chimera, false)]
    public void HangerterOnlySuppressesTheOrdinaryPlacementAfterChimeraAcquisition(
        int placement, RideArmorModels owned, bool suppressed)
    {
        var manager = new DemoGameManager("hangerter", new LevelDefinition("stage", () => new MemoryStream()));
        manager.Context.RideArmors = owned;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        var actor = CreateHangerter(placement);
        Assert.Equal(placement != 0, actor.IsLinked);
        Assert.Equal((ushort) 0, actor.Subtype);
        Assert.Equal(suppressed, actor.MarkedToRemove);
        Assert.False(actor.ReleaseRequested);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        Assert.Equal(owned, manager.Context.RideArmors);
        Assert.Equal(placement == 0 && !suppressed ? 1 : 0, engine.Entities.OfType<ChimeraRideArmor>().Count());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void HangerterReleasesOnTheUpdateAfterLethalDamageUnlessItsLinkIsLive(int placement)
    {
        var actor = CreateHangerter(placement);
        var other = (Hangerter) Spawn(typeof(Hangerter));
        actor.LinkedActor = engine.Entities.GetReferenceTo(other);
        actor.Hurt(actor, 4);
        Assert.Equal((FixedSingle) 1, actor.Health);
        Assert.False(actor.PendingDestruction);

        actor.Hurt(actor, 1);
        if (placement != 0)
        {
            Assert.Equal((FixedSingle) 5, actor.Health);
            Assert.False(actor.PendingDestruction);
            Assert.False(actor.MarkedToRemove);
            Assert.False(actor.ReleaseRequested);
            other.Kill();
            actor.Hurt(actor, 6);
        }
        Assert.Equal((FixedSingle) 0, actor.Health);
        Assert.True(actor.PendingDestruction);
        Assert.False(actor.MarkedToRemove);
        Assert.False(actor.ReleaseRequested);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());

        PrepareVictoroidEffects();
        StepHangerter(actor);
        Assert.True(actor.MarkedToRemove);
        Assert.True(actor.ReleaseRequested);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
    }

    [Fact]
    public void HangerterOwnsOneSuspendedVehicleUntilReleased()
    {
        PrepareEventSpawning();
        var actor = CreateHangerter(0);
        var cargo = Assert.Single(engine.Entities.OfType<Sprite>().Where(sprite => sprite is ILiftVehicle));
        Assert.Equal(actor.ChimeraOrigin, cargo.Origin);
        FinishSpawn(cargo);
        StepHangerter(actor);
        actor.Kill();
        Assert.True(cargo.MarkedToRemove);
    }

    [Fact]
    public void HangerterAwardsChimeraOnVehicleDispatchAndPreservesOtherModules()
    {
        PrepareEventSpawning();
        var manager = new DemoGameManager("hangerter", new LevelDefinition("stage", () => new MemoryStream()));
        manager.Context.RideArmors = RideArmorModels.Hawk;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        var actor = CreateHangerter(0);
        var vehicle = Assert.Single(engine.Entities.OfType<ChimeraRideArmor>());
        FinishSpawn(vehicle);
        Assert.Equal(ChimeraState.Suspended, vehicle.Phase);
        Assert.Equal(actor.ChimeraOrigin + (10, 0), vehicle.Hitbox.Center);
        Assert.Equal((FixedSingle)32, vehicle.Health);
        Assert.Equal((FixedSingle)46, vehicle.CollisionBox.Height);
        PrepareVictoroidEffects();
        actor.Hurt(actor, 5);
        StepHangerter(actor);
        Assert.True(actor.ReleaseRequested && actor.MarkedToRemove);
        Assert.False(vehicle.MarkedToRemove);
        Assert.Equal(RideArmorModels.Hawk, manager.Context.RideArmors);
        vehicle.PreThink();
        vehicle.DoFrame();
        vehicle.PostThink();
        Assert.Equal(ChimeraState.Falling, vehicle.Phase);
        Assert.Equal("Chimera", vehicle.CurrentAnimationName);
        Assert.Equal(0x12, vehicle.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle)66, vehicle.CollisionBox.Height);
        Assert.Equal(actor.ChimeraOrigin, vehicle.Origin);
        Assert.Equal(Vector.NULL_VECTOR, vehicle.Velocity);
        Assert.Equal(RideArmorModels.Hawk | RideArmorModels.Chimera, manager.Context.RideArmors);
        Assert.False(actor.CanSpawnFromProximity());
    }

    [Theory]
    [InlineData(-65, 80, false, false)]
    [InlineData(-64, 80, true, false)]
    [InlineData(-32, 80, true, true)]
    [InlineData(287, 80, true, true)]
    [InlineData(288, 80, true, false)]
    [InlineData(319, 80, true, false)]
    [InlineData(320, 80, false, false)]
    [InlineData(100, -65, false, false)]
    [InlineData(100, -64, true, false)]
    [InlineData(100, 255, true, true)]
    [InlineData(100, 256, true, false)]
    [InlineData(100, 287, true, false)]
    [InlineData(100, 288, false, false)]
    public void HangerterSeparatesDrawAndRetirementBounds(int x, int y, bool retained, bool drawn)
    {
        Floor();
        PrepareEventSpawning();
        var body = CreateHangerter(0);
        body.KillOnOffscreen = true;
        var vehicle = Assert.Single(engine.Entities.OfType<ChimeraRideArmor>());
        FinishSpawn(vehicle);
        body.Origin = engine.WorldCameraLeftTop + (x + 0.75, y + 0.5);
        StepHangerter(body);
        Assert.Equal(retained, !body.MarkedToRemove);
        Assert.Equal(retained, !vehicle.MarkedToRemove);
        Assert.Equal(!retained, body.KilledOnOffscreen);
        Assert.False(body.ReleaseRequested);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        if (retained) Assert.Equal(drawn, body.Visible);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void HangerterHiddenOutsideTheDrawAreaCanReturnWithItsAnimationRunning(int placement)
    {
        Floor();
        var body = CreateHangerter(placement);
        body.KillOnOffscreen = placement != 0;
        body.Origin = engine.WorldCameraLeftTop + (360, 60);
        StepHangerter(body);
        StepHangerter(body);
        Assert.False(body.MarkedToRemove);
        Assert.False(body.Visible);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        body.Origin = engine.WorldCameraLeftTop + (256, 60);
        StepHangerter(body);
        Assert.True(body.Visible);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void HangerterUsesReceiver02OnlyForNativeX3Weapons()
    {
        var body = CreateHangerter(0);
        byte[] row = [3, 5, 30, 9, 18, 4, 5, 9, 2, 15, 9, 5, 0, 15, 2, 9, 9, 5, 15,
            30, 9, 0, 15, 6, 5, 5, 9, 5, 5, 9, 15, 18, 9, 9, 30, 9, 6, 127];
        for (byte column = 0; column < row.Length; column++)
        {
            var shot = new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true };
            Assert.Equal(row[column], body.ResolvePersistentWeaponDamage(shot, 42).Floor());
        }
        Assert.Equal(7, body.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X2, 0, true), 7).Floor());
        Assert.Equal(7, body.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X3, 0, false), 7).Floor());
    }

    [Fact]
    public void HangerterTestsWeaponsBeforeSubmissionAndSkipsPlayerDamage()
    {
        Floor();
        var player = CreateX3ContactTarget();
        player.AcceptContact = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var body = CreateHangerter(0);
        player.Origin = body.Origin;
        var shot = ArmNotorProbe(body.Origin, 1);
        StepHangerter(body);
        Assert.Empty(player.Contacts);
        Assert.True(body.OwnsPlayerCollisionPass);
        Assert.Equal(0, shot.Hits);
        Assert.Equal(5, body.Health.Floor());
        StepHangerter(body);
        Assert.Equal(1, shot.Hits);
        Assert.True(body.PendingDestruction);
        Assert.Equal(0, body.Health.Floor());
        Assert.False(body.ReleaseRequested);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(player.Contacts);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(5)]
    public void HangerterAllocatesFourPiecesBeforeTheExplosionWithoutOrientationDraws(int free)
    {
        Floor();
        PrepareEventSpawning();
        var body = CreateHangerter(0);
        var cargo = Assert.Single(engine.Entities.OfType<ChimeraRideArmor>());
        FinishSpawn(cargo);
        PrepareVictoroidEffects();
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - free; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        body.Hurt(body, 5);
        int rolls = 0;
        engine.RNG.Advanced += (_, _) => rolls++;
        StepHangerter(body);
        Assert.True(body.ReleaseRequested);
        Assert.False(cargo.MarkedToRemove);
        Assert.Equal(0, rolls);
        Assert.False(pool.HasFree);
        Assert.Equal(free == 5 ? 1 : 0, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        CompleteSpawns();
        var pieces = engine.Entities.OfType<X3ShatterPiece>().ToArray();
        Assert.Equal(Enumerable.Range(8, System.Math.Min(free, 4)), pieces.Select(f => f.CurrentAnimation.CurrentFrame));
        Assert.All(pieces, f => Assert.Equal(body.Origin, f.Origin));
        Assert.Equal(2 * pieces.Length, rolls);
        Assert.Empty(engine.Entities.OfType<XSharp.Engine.Entities.Items.Item>());
    }

    private void PrepareRideArmor()
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X3/RideArmor.bin");
        Assert.NotNull(stream);
        var art = new RideArmorArt(stream);
        Set("<RideArmorScripts>k__BackingField", art.Scripts);
        var sheet = new MemorySheet();
        foreach (var group in art.Vehicles)
        {
            var sequence = sheet.AddFrameSquence(group.Name);
            foreach (var f in group.Frames)
                sequence.AddFrame(f.X, f.Y, 0, 0, f.Width, f.Height);
        }
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[nameof(ChimeraRideArmor)] = sheets.Count;
        sheets.Add(sheet);
        var type = typeof(ChimeraRideArmor);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
    }

    private Hangerter CreateHangerter(int placement)
    {
        var definition = Prepare(typeof(Hangerter));
        var actor = (Hangerter) ContentEnemyRegistration.Create(engine, definition, (ushort) placement, new Vector(100, 100));
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        return actor;
    }

    private static void StepHangerter(Hangerter actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }
}
