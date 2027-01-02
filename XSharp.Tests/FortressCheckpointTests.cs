using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine.World;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 0)]
    [InlineData(true, 1)]
    [InlineData(false, 1)]
    public void FortressCheckpointWaitsForClearThenOpensThreeRows(bool legacy, int current)
    {
        PrepareEventSpawning();
        PrepareEnemyExplosion();
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var type = EntitySchema.Classes().Single(c => c.ClassName == "logic_clear_gate").Type;
        foreach (var t in new[] { typeof(Checkpoint), typeof(X1SmallExplosionEffect), type })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[t.AssemblyQualifiedName!] = new(t) { Called = true };
        for (ushort i = 0; i < 2; i++)
        {
            Checkpoint checkpoint = engine.AddCheckpoint(i, new(0, 0, 512, 256), default, default, default, default, 0);
            FinishSpawn(checkpoint);
        }
        engine.CurrentCheckpoint = engine.Checkpoints[current];
        var fixture = LevelPackageTests.Fixture();
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(new[] { new { type = 2, id = 2, x = 104, y = 104, subtype = 0 } })!;
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = legacy ? "trigger_checkpoint" : "logic_clear_gate",
            Properties = legacy ? (object)new { id = 0, origin = new { x = 104, y = 104 } }
                : new { origin = new { x = 104, y = 104 }, TopMap = 2, MiddleMap = 2, BottomMap = 2, CameraRight = 3584, RespawnPoint = current == 1 ? -1 : 1 }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var gate = Assert.Single(engine.Entities, e => e.GetType() == type);
        var layout = engine.World.ForegroundLayout;
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        for (int i = 0; i < 3; i++) layout.AddMap(CollisionData.NONE);
        for (int i = 0; i < 3; i++) layout.AddMap((104, 104 + i * 16), CollisionData.SOLID);
        var replacement = layout.GetMapByID(2);
        Assert.NotNull(replacement);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(gate.Spawning);
        FinishSpawn(gate);
        void Tick() { gate.PreThink(); gate.DoFrame(); }
        engine.UseOriginalObjectSlots = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15);
        Assert.True(slots.Pool.TryAllocate(999, out _));
        if (legacy && current == 1)
        {
            Tick();
            Assert.Equal(112, engine.CameraConstraintsBox.Left);
            Assert.Equal(512, engine.CameraConstraintsBox.Right);
            return;
        }
        for (int i = 0; i < 81; i++) Tick();
        Assert.NotSame(replacement, layout.GetMapFrom((104, 104)));
        Assert.Equal(current, engine.CurrentCheckpoint.Point);
        slots.Pool.Release(999, default);
        // Count the first unoccupied visit. Rows change at 60/70/80,
        // then their effects become visible one visit later.
        for (int i = 1; i <= 81; i++)
        {
            Tick();
            Assert.Equal(i >= 60, layout.GetMapFrom((104, 104)) == replacement);
            Assert.Equal(i >= 70, layout.GetMapFrom((104, 120)) == replacement);
            Assert.Equal(i >= 80 ? 1 : current, engine.CurrentCheckpoint.Point);
            Assert.Equal(i >= 80, layout.GetMapFrom((104, 136)) == replacement);
            Assert.Equal(i >= 81 ? 3584 : 512, engine.CameraConstraintsBox.Right);
            Assert.Equal(i < 61 ? 0 : i < 71 ? 1 : i < 81 ? 2 : 3, engine.Entities.OfType<ExplosionEffect>().Count());
        }
        Assert.Same(replacement, layout.GetMapFrom((104, 136)));
        var effects = engine.Entities.OfType<ExplosionEffect>().OrderBy(e => (int)e.Origin.Y).ToArray();
        Assert.Equal(3, effects.Length);
        for (int i = 0; i < effects.Length; i++)
        {
            Assert.Equal(104, effects[i].Origin.X);
            Assert.Equal(104 + i * 16, effects[i].Origin.Y);
            Assert.Equal(ExplosionEffectSound.ENEMY_DIE_1, effects[i].EffectSound);
        }
    }
}
