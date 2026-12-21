using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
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

        PrepareHangerExplosion();
        StepHangerter(actor);
        Assert.True(actor.MarkedToRemove);
        Assert.True(actor.ReleaseRequested);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
    }

    private void PrepareHangerExplosion()
    {
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(sheet);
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
        PrepareHangerExplosion();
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
