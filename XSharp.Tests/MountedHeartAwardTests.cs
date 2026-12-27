using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;
using X1Armor = XSharp.Objects.X1.RideArmor;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void MountedItemAwardsARealPlacedHeartOnceAndRetainsThePilot(OriginalGame game)
    {
        var manager = new LevelTestGameManager(new LevelDefinition("mounted", () => Stream.Null));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        HeartTank heart = game switch
        {
            OriginalGame.X1 => SpawnX1Heart().Item,
            OriginalGame.X2 => PlaceX2Heart(0, 0).Item,
            _ => PlaceX3Heart().Heart
        };
        var player = engine.Player;
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        if (engine.RNG == null)
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());

        Sprite Armor<T>() where T : Sprite, new()
        {
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(T).AssemblyQualifiedName!] =
                new(typeof(T)) { Called = true };
            var armor = engine.Entities.Create<T>().Target;
            armor.Alive = true;
            return armor;
        }

        var vehicle = game switch
        {
            OriginalGame.X1 => Armor<X1Armor>(),
            OriginalGame.X2 => Armor<RabbitRideArmor>(),
            _ => Armor<ChimeraRideArmor>()
        };
        var capacity = engine.HealthCapacity;
        int hp = player.Health.Floor();
        Assert.True(player.MountVehicle(vehicle));
        // The generic mount only connects the pilot. The Chimera controller
        // switches from the empty boarding sensor to its hull on deployment.
        if (vehicle is ChimeraRideArmor chimera)
            typeof(ChimeraRideArmor).GetProperty(nameof(ChimeraRideArmor.Phase))!
                .SetValue(chimera, ChimeraState.Idle);
        player.Origin = vehicle.Origin = heart.Origin + new Vector(96, 0);
        for (int i = 0; i < 6; i++) TickRecoveryActor(heart);
        Assert.False(heart.Collected);
        Assert.Empty(manager.Context.HeartTanks);
        var id = heart.PlacementCollectionId;
        player.Origin = vehicle.Origin = heart.Origin - new Vector(16, 30);
        TickRecoveryActor(heart);
        Assert.True(heart.Collected);
        Assert.Equal(id, Assert.Single(manager.Context.HeartTanks));
        Assert.Equal(id, Assert.Single(manager.Context.CollectedItems));
        Assert.True(engine.Freezing);
        Assert.False(heart.CanSpawnFromProximity());
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int step = 1; step <= 89; step++)
        {
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            int granted = step < 84 ? 0 : step < 88 ? 1 : 2;
            Assert.Equal(capacity + granted, engine.HealthCapacity);
            Assert.Equal(hp + granted, player.Health.Floor());
            Assert.Equal(step < 89, engine.Freezing);
            Assert.Same(vehicle, player.MountedVehicle);
        }
        Assert.False(manager.TryCollect(PersistentItemKind.HeartTank, id));
        Assert.Equal(id, Assert.Single(manager.Context.HeartTanks));
    }
}
