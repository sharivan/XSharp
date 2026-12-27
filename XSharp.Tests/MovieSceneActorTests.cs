using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Triggers;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static JsonElement X2MovieActor(Entity actor, params IMovieActorSource[] sources) =>
        JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X2, actor, sources),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

    [Fact]
    public void MovieSceneActorTraceLeavesMissingPoolsUninitializedAndFiltersOtherAddressSpaces()
    {
        PrepareX2PaletteStage(true);
        var absent = new SnesObjectPoolController();
        Assert.Null(MovieSceneActors.InitializedPool(absent));
        var shared = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        var foreign = SnesObjectPoolController.GetOrCreate(engine, 0x0D18, 64, 15, OriginalGame.X3);
        var actor = new Scriver { Index = 83, Alive = true };
        Assert.True(shared.Pool.TryAllocate(actor.Index, out var first));
        Assert.True(foreign.Pool.TryAllocate(actor.Index, out _));
        var frame = new MovieSceneActors.Frame(engine);
        Assert.Equal(first.Address, Assert.Single(frame.OwnedSlots(actor)));
        Assert.True(shared.Pool.TryGetOwnedSlot(actor.Index, out var same));
        Assert.Equal(first, same);
        Assert.Equal(39, shared.Pool.FreeCount);
        Assert.Equal(14, foreign.Pool.FreeCount);
        Assert.Equal(0, actor.CameraEventSlotAddress);
        Assert.Null(MovieSceneActors.InitializedPool(absent));
    }

    [Fact]
    public void MovieSceneActorTraceUsesPrivateRegularAndProjectileOwnersWithoutReservingOnRead()
    {
        engine.UseOriginalObjectSlots = true;
        var dispatcher = new X2ActorDispatcher();
        var enemy = new Scriver { Index = 23 };
        var shot = new AclandaProjectile { Index = 24 };
        Assert.Equal(JsonValueKind.Null, X2MovieActor(enemy, dispatcher).GetProperty("ownedSlots").ValueKind);
        Assert.True(dispatcher.AllocateLinkedEnemy(enemy, out var regular));
        Assert.True(((IX2ProjectileSlotSource)dispatcher).ReserveProjectile(shot, out var projectile));
        Assert.Equal(0xD18, regular.Address);
        Assert.Equal(0x1318, projectile.Address);
        for (int pass = 0; pass < 2; ++pass)
        {
            var state = X2MovieActor(enemy, dispatcher);
            Assert.Equal(regular.Address, state.GetProperty("ownedSlots")[0].GetInt32());
            Assert.Equal(enemy.OriginalState.Mode, state.GetProperty("controller").GetProperty("mode").GetByte());
            Assert.Equal(projectile.Address, X2MovieActor(shot, dispatcher).GetProperty("ownedSlots")[0].GetInt32());
        }
        dispatcher.ReleaseEnemySlot(enemy);
        Assert.Equal(JsonValueKind.Null, X2MovieActor(enemy, dispatcher).GetProperty("ownedSlots").ValueKind);
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 25 }, out var reused));
        Assert.Equal(regular.Address, reused.Address);
    }

    [Fact]
    public void MovieSceneActorTraceRetainsNativePaletteAndCrossingUnits()
    {
        PrepareX2PaletteStage(true);
        var actor = X2TestPalette(0x20, 128, 896, 120, 12, 4, 6);
        actor.RestoreClock(1, 8, false);
        var palette = X2MovieActor(actor);
        Assert.Equal(0x20, palette.GetProperty("program").GetInt32());
        Assert.Equal(BaseEngine.X2PaletteStarts[0x20] + 3, palette.GetProperty("instruction").GetInt32());
        Assert.Equal(8, palette.GetProperty("remaining").GetInt32());
        var sunset = PlaceCameraPalette("evening", delay: 4800, holdLast: true);
        sunset.CameraEventSlotAddress = 0x1D18;
        sunset.Reset();
        Assert.Equal(4800, X2MovieActor(sunset).GetProperty("timer").GetInt32());
        var crossing = new ChangeDynamicPropertyTrigger
        {
            Property = DynamicProperty.PALETTE, Orientation = SplitterTriggerOrientation.HORIZONTAL,
            Forward = 3, Backward = 10
        };
        var state = X2MovieActor(crossing);
        Assert.Equal(0x1A, state.GetProperty("dispatch").GetInt32());
        Assert.Equal(3, state.GetProperty("forward").GetInt32());
        Assert.Equal(10, state.GetProperty("backward").GetInt32());
        Assert.Equal(JsonValueKind.Null, state.GetProperty("side").ValueKind);
    }

    [Fact]
    public void MovieSceneActorTraceReadsDiskBoyAndItsShieldWithoutAdvancingEitherController()
    {
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(DiskBoy08));
        Target().Origin = (-200, 100);
        var body = (DiskBoy08)Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var shield = Assert.Single(engine.Entities.OfType<DiskBoyShield>());
        var original = body.OriginalState;
        var actor = X2MovieActor(body, dispatcher);
        var child = X2MovieActor(shield, dispatcher);
        Assert.Equal(0xD18, actor.GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(0xD58, child.GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(0xD18, child.GetProperty("controller").GetProperty("owner").GetInt32());
        Assert.Equal(original.ShieldCondition, actor.GetProperty("controller").GetProperty("shieldCondition").GetByte());
        Assert.Equal(original, body.OriginalState);
    }

    [Theory]
    [InlineData(8, 0x2B)]
    [InlineData(22, 0x37)]
    [InlineData(28, 0x37)]
    [InlineData(0x64, 0x2B)]
    [InlineData(0x65, 0x2B)]
    [InlineData(0x66, 0x2B)]
    [InlineData(0x94, 0x2B)]
    [InlineData(0x99, 0x2B)]
    public void MovieSceneActorTraceSelectsTheFragmentDispatcherByFamily(int subtype, int selector)
    {
        var fragment = new X2EnemyDebris { FragmentSubtype = (byte)subtype };
        var observed = X2MovieActor(fragment, new X2ActorDispatcher());
        Assert.Equal(selector, observed.GetProperty("dispatch").GetInt32());
    }

    [Fact]
    public void MovieSceneActorTraceSerializesWeaponAndImpactControllerFields()
    {
        var source = new PlayerWeaponController();
        var shot = new NativeBuster();
        var state = X2MovieActor(shot, source);
        Assert.Equal(shot.OriginalState.Id, state.GetProperty("dispatch").GetByte());
        Assert.Equal(shot.OriginalState.Routine, state.GetProperty("controller").GetProperty("routine").GetByte());
        var spark = new NativeImpactSpark { WeaponSlotAddress = 0x1218 };
        var effect = X2MovieActor(spark, source);
        Assert.Equal(0x1218, effect.GetProperty("producer").GetInt32());
        Assert.Equal(spark.OriginalState.AnimationScript,
            effect.GetProperty("controller").GetProperty("animationScript").GetUInt16());
    }
}
