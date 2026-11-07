using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Fixed;
using XSharp.MegaEDX;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public class SineFallerIntegrationTests : IDisposable
{
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;

    public SineFallerIntegrationTests()
    {
        engine.Content.RegisterModule(new XSharp.Enemies.X1.X1EnemiesModule());
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(2, 2));
        SetField("precachedPalettesByName", new Dictionary<string, int>());
        var sheet = new TestSpriteSheet();
        foreach (string name in new[] { "Flying", "Escaping" })
        {
            var sequence = sheet.AddFrameSquence(name);
            sequence.AddFrame(new Box(0, 0, 24, 28), SineFaller.HITBOX, 1, true);
        }
        SetField("spriteSheetsByName", new Dictionary<string, int> { ["SineFaller"] = 0 });
        SetField("spriteSheets", new List<SpriteSheet> { sheet });
        SetField("spawnedEntities", new EntitySet<Entity>());
        SetField("removedEntities", new EntitySet<Entity>());
        SetField("partition", new Partition<Entity>(new Box(0, 0, 512, 512), 2, 2));
        // These tests exercise factory/lifecycle/physics without loading a GPU or sound device.
        SetField("precacheActions", new Dictionary<string, PrecacheAction>
        {
            [typeof(SineFaller).AssemblyQualifiedName!] = new PrecacheAction(typeof(SineFaller)) { Called = true },
            [typeof(Camera).AssemblyQualifiedName!] = new PrecacheAction(typeof(Camera)) { Called = true }
        });
        Camera camera = engine.Entities.Create<Camera>(new { Width = (XSharp.Math.Fixed.FixedSingle)256, Height = (XSharp.Math.Fixed.FixedSingle)224 });
        SetField("camera", engine.Entities.GetReferenceTo(camera));
    }

    private void SetField(string name, object value) => typeof(BaseEngine)
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);

    private SineFaller Spawn(Vector origin)
    {
        SineFaller enemy = engine.AddSineFaller(origin);
        enemy.Spawn();
        enemy.NotifySpawn();
        enemy.PostSpawn();
        return enemy;
    }

    [Fact]
    public void SpriteSequencesUseEmbeddedSheetAndKeepEachFrameInsideIt()
    {
        Assert.Contains(typeof(SineFaller).Assembly.GetManifestResourceNames(), name => name.EndsWith("Sprites.Enemies.X1.Sine Faller.png", StringComparison.Ordinal));
        var sheet = new TestSpriteSheet();
        var create = typeof(SineFaller).GetMethod("AddSequence", BindingFlags.Static | BindingFlags.NonPublic)!;
        create.Invoke(null, [sheet, "Flying", 2]);
        var sequence = sheet.GetFrameSequence("Flying");
        Assert.Equal(10, sequence.Count);
        Assert.Equal(0, sequence.LoopFromFrame);
        foreach (var frame in Enumerable.Range(0, sequence.Count).Select(index => sequence[index]))
        {
            Assert.Equal(SineFaller.HITBOX, frame.Hitbox);
            Assert.InRange((int)frame.BoundingBox.Left, 0, 232);
            Assert.InRange((int)frame.BoundingBox.Top, 0, 4);
            Assert.Equal(24, (int)frame.BoundingBox.Width);
            Assert.Equal(28, (int)frame.BoundingBox.Height);
        }
    }

    [Fact]
    public void OriginalObjectEventDispatchesAirborneVariant()
    {
        var romLoader = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(romLoader, (byte)0);
        SetField("mmx", romLoader);
        var result = engine.AddObjectEvent(0x10, 0, (40, 33));
        Assert.IsType<SineFaller>(result);
        Assert.Equal(new Vector(40, 33), result.Origin);
        Assert.True(result.SpawnOnNear);
    }

    [Fact]
    public void UnsupportedSubtypeDoesNotFallThroughToAnUnrelatedLegacyEnemy()
    {
        var romLoader = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(romLoader, (byte)0);
        SetField("mmx", romLoader);
        Assert.Null(engine.AddObjectEvent(0x10, 1, (40, 33)));
    }

    [Fact]
    public void LegacyTypeNamesResolveOnlyThroughTheSelectedContentModule()
    {
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        string legacy = $"{typeof(SineFaller).FullName}, {typeof(BaseEngine).Assembly.FullName}";
        Assert.Equal(typeof(SineFaller), serializer.ResolveTypeName(legacy));
        string generic = $"XSharp.Engine.Entities.EntityReference`1[[{legacy}]], {typeof(BaseEngine).Assembly.FullName}";
        Assert.Equal(typeof(EntityReference<SineFaller>), serializer.ResolveTypeName(generic));
        string motion = $"{typeof(SineFallerMotion).FullName}, {typeof(BaseEngine).Assembly.FullName}";
        Assert.Equal(typeof(SineFallerMotion), serializer.ResolveTypeName(motion));
        var empty = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, empty);
        Assert.Throws<TypeLoadException>(() => serializer.ResolveTypeName(legacy));
    }

    [Fact]
    public void FactoryPlacesEnemyAndSpawnKeepsAirborneCollisionPolicy()
    {
        var enemy = Spawn((40, 33));
        Assert.True(enemy.Alive);
        Assert.True(enemy.SpawnOnNear);
        Assert.True(enemy.Respawnable);
        Assert.False(enemy.CheckCollisionWithWorld);
        Assert.False(enemy.CheckCollisionWithSolidSprites);
        Assert.Equal(1, enemy.Health);
        Assert.Equal(2, enemy.ContactDamage);
        Assert.Equal(new Vector(0, 2), enemy.Velocity);
        Assert.Equal(SineFallerState.FALLING, enemy.State);
    }

    [Fact]
    public void NormalFrameLifecycleFallsThenBeginsSubpixelChase()
    {
        var enemy = Spawn((40, 33));
        for (int frame = 0; frame < 3; frame++)
        {
            enemy.PreThink();
            enemy.DoFrame();
            enemy.PostThink();
        }
        Assert.Equal(SineFallerState.CHASING, enemy.State);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(40 * 256 - 64), FixedSingle.FromSubpixels(35 * 256 + 64)), enemy.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-64), FixedSingle.FromSubpixels(64)), enemy.Velocity);
    }

    [Fact]
    public void ThirdActiveInstanceIsSuppressedAndDeathReleasesSlot()
    {
        var first = Spawn((40, 33));
        var second = Spawn((60, 33));
        var third = Spawn((80, 33));
        Assert.False(first.MarkedToRemove);
        Assert.False(second.MarkedToRemove);
        Assert.True(third.MarkedToRemove);
        first.Kill();
        var replacement = Spawn((100, 33));
        Assert.False(replacement.MarkedToRemove);
    }

    [Fact]
    public void PhysicsMovesUsingDisplacementAndRestoresClampedVelocity()
    {
        var enemy = Spawn((40, 33));
        var motion = new SineFallerMotion();
        Vector origin = (40, 33);
        motion.Reset(origin);
        for (int frame = 0; frame < 20; frame++)
        {
            motion.Step(origin, (255, 33), 0);
            if (motion.MoveThisFrame)
                origin += motion.Displacement;
        }
        typeof(SineFaller).GetField("motion", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(enemy, motion);
        enemy.Velocity = motion.Displacement;
        var before = enemy.Origin;
        typeof(SineFaller).GetMethod("DoPhysics", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(enemy, null);
        Assert.Equal(before + motion.Displacement, enemy.Origin);
        Assert.Equal(motion.Velocity, enemy.Velocity);
    }

    public void Dispose() => typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);

    private sealed class TestSpriteSheet : SpriteSheet
    {
        public override Frame AddFrame(Box boundingBox, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, boundingBox, hitbox, null!, true);
            frames.Add(frame);
            return frame;
        }
    }
}
