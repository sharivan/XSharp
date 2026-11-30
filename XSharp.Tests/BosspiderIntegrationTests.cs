using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class BosspiderIntegrationTests : IDisposable
{
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    private readonly BaseEngine previousEngine;

    public BosspiderIntegrationTests()
    {
        previousEngine = BaseEngine.Engine;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(2, 2));
        typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(1));
        engine.Content.RegisterModule(new XSharp.Bosses.X1.X1BossesModule());
        SetField("precachedPalettesByName", new Dictionary<string, int>());
        var sheet = new TestSpriteSheet();
        foreach (string name in new[] { "Closed", "Open", "Eye", "PetitpiderFlying", "PetitpiderLanding", "PetitpiderWalking", "PetitpiderClimbing" })
        {
            var sequence = sheet.AddFrameSquence(name);
            sequence.AddFrame(new Box(0, 0, 65, 74), Bosspider.HITBOX, name == "Eye" ? 4 : 1, true);
        }
        var hp = new TestSpriteSheet();
        foreach (string name in new[] { "HPTop", "HPBottom", "HPMiddle", "HPMiddleEmpty", "RideArmor", "Zero", "X1Boss", "Boss", "Doppler", "W", "DopplerPrototype", "X" })
            hp.AddFrameSquence(name).AddFrame(new Box(0, 0, 14, 4), new Box(0, 0, 14, 4), 1, true);
        SetField("spriteSheetsByName", new Dictionary<string, int> { ["Bosspider"] = 0, ["HP"] = 1 });
        SetField("spriteSheets", new List<SpriteSheet> { sheet, hp });
        SetField("spawnedEntities", new EntitySet<Entity>());
        SetField("removedEntities", new EntitySet<Entity>());
        SetField("partition", new Partition<Entity>(new Box(0, 0, 512, 512), 2, 2));
        SetField("precacheActions", new[] { typeof(Bosspider), typeof(BossHealthHUD), typeof(Petitpider), typeof(Camera) }
            .ToDictionary(type => type.AssemblyQualifiedName!, type => new PrecacheAction(type) { Called = true }));
        Camera camera = engine.Entities.Create<Camera>(new
        {
            Width = (XSharp.Math.Fixed.FixedSingle) 256,
            Height = (XSharp.Math.Fixed.FixedSingle) 224
        });
        SetField("camera", engine.Entities.GetReferenceTo(camera));
    }

    private void SetField(string name, object value)
    {
        typeof(BaseEngine)
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
    }

    private Bosspider Spawn()
    {
        Bosspider boss = engine.AddBosspider(0, (128, 224));
        boss.Spawn();
        boss.NotifySpawn();
        boss.PostSpawn();
        return boss;
    }

    private static void Tick(Entity entity)
    {
        entity.PreThink();
        entity.DoFrame();
        entity.PostThink();
    }

    [Fact]
    public void OriginalEventCreatesBossAndItsHealthHud()
    {
        var rom = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(rom, (byte) 0);
        SetField("mmx", rom);
        var boss = Assert.IsType<Bosspider>(engine.AddObjectEvent(0x63, 0, (128, 224)));
        Assert.Same(boss, engine.Boss);
        Assert.NotNull(boss.HealthHUD);
        Assert.Same(boss, boss.HealthHUD.Boss);
    }

    [Fact]
    public void SpawnStartsProtectedAndDisablesWorldCollisions()
    {
        var boss = Spawn();
        Assert.True(boss.Alive);
        Assert.False(boss.CheckCollisionWithWorld);
        Assert.False(boss.CheckCollisionWithSolidSprites);
        Assert.False(boss.KillOnOffscreen);
        Assert.Equal(0, boss.Health);
        Assert.Equal(32, boss.MaxHealth);
        Assert.Equal(8, boss.ContactDamage);
        Assert.Equal(HitResponse.REFLECT, boss.HitResponse);
        Assert.Equal(BosspiderState.INTRODUCING, boss.State);
        Assert.Equal(3, boss.Animations.Count);
    }

    [Fact]
    public void OriginalRoomEventAnchorsRoutesToTheArenaInsteadOfItsOffCenterSpawn()
    {
        // Sigma I's actual event is X=$16C8; its four route lanes are $1638..$16C8.
        Bosspider boss = engine.AddBosspider(0, (0x16C8, 224));
        boss.Spawn();
        boss.NotifySpawn();
        boss.PostSpawn();
        var offset = (Vector) typeof(Bosspider).GetField("arenaOffset", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(boss)!;
        Assert.Equal(new Vector(0x1600, 0), offset);
    }

    [Fact]
    public void RealEntityFramesCompleteDescentVulnerabilityAndRetreat()
    {
        var boss = Spawn();
        boss.Health = 32;
        boss.State = BosspiderState.WAITING;
        bool vulnerable = false;
        bool retreating = false;
        int frame;
        for (frame = 0; frame < 600; frame++)
        {
            Tick(boss);
            vulnerable |= boss.State == BosspiderState.VULNERABLE;
            retreating |= boss.State == BosspiderState.RETREATING;
            if (retreating && boss.State == BosspiderState.WAITING)
                break;
        }
        Assert.True(frame < 600);
        Assert.True(vulnerable);
        Assert.True(retreating);
        Assert.Equal(Vector.NULL_VECTOR, boss.Velocity);
        Assert.Equal((XSharp.Math.Fixed.FixedSingle) 224, boss.Origin.Y);
    }

    [Fact]
    public void MovementSoundCountsOnlyTravelUpdatesAndKeepsItsPhaseAcrossPausesAndTurns()
    {
        var boss = Spawn();
        boss.Health = 32;
        boss.Origin = (80, 260);
        typeof(Bosspider).GetField("nextRow", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(boss, 8);
        typeof(Bosspider).GetField("travelSpeed", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(boss, (FixedSingle) 4);
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        boss.State = BosspiderState.DESCENDING;
        for (int i = 0; i < 4; i++)
            Tick(boss);
        Assert.Empty(requests);
        Tick(boss);
        Assert.Single(requests);
        Tick(boss);
        boss.Velocity = Vector.NULL_VECTOR;
        boss.State = BosspiderState.VULNERABLE;
        for (int i = 0; i < 10; i++)
            Tick(boss);
        Assert.Single(requests);
        typeof(Bosspider).GetField("targetX", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(boss, (FixedSingle) 400);
        boss.Velocity = (4, 0);
        boss.State = BosspiderState.TRAVERSING;
        for (int i = 0; i < 2; i++)
            Tick(boss);
        Assert.Single(requests);
        Tick(boss);
        Assert.Equal(2, requests.Count);
        for (int i = 0; i < 4; i++)
            Tick(boss);
        Assert.Equal(3, requests.Count);
        Assert.All(requests, request => { Assert.Equal(0x43, request.Command); Assert.Equal("Bosspider movement", request.Action); });
    }

    [Fact]
    public void EntityFactoryStateRestoresTheNextMovementCueOnTheSameUpdate()
    {
        // Keep the factory snapshot independent of the dynamic Moq host's defeat callback.
        Bosspider boss = engine.Entities.Create<Bosspider>(new
        {
            Origin = new Vector(128, 224)
        });
        boss.Spawn();
        boss.NotifySpawn();
        boss.PostSpawn();
        boss.Health = 32;
        boss.Origin = (80, 260);
        typeof(Bosspider).GetField("nextRow", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(boss, 8);
        typeof(Bosspider).GetField("travelSpeed", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(boss, (FixedSingle) 4);
        boss.State = BosspiderState.DESCENDING;
        for (int i = 0; i < 6; i++)
            Tick(boss);
        int index = boss.Index;
        using var saved = new MemoryStream();
        using (var writer = new EngineBinarySerializer(saved))
            engine.Entities.Serialize(writer);
        var expectedOrigins = new List<Vector>();
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int i = 0; i < 3; i++)
        {
            Tick(boss);
            expectedOrigins.Add(boss.Origin);
        }
        Assert.Single(requests);
        using (var restoredBytes = new MemoryStream(saved.ToArray()))
        using (var reader = new EngineBinarySerializer(restoredBytes))
        {
            engine.Entities.Deserialize(reader);
            reader.Resolve();
        }
        var restored = Assert.IsType<Bosspider>(engine.Entities[index]);
        requests.Clear();
        for (int i = 0; i < 3; i++)
        {
            Tick(restored);
            Assert.Equal(expectedOrigins[i], restored.Origin);
            Assert.Equal(i == 2 ? 1 : 0, requests.Count);
        }
        Assert.Equal(0x43, Assert.Single(requests).Command);
    }

    [Fact]
    public void SpawnPauseCreatesFourChildrenWithFactoryParametersAndParentLifetime()
    {
        var boss = Spawn();
        boss.State = BosspiderState.SPAWNING;
        for (int frame = 0; frame <= Bosspider.SPAWN_FRAME; frame++)
            Tick(boss);
        var children = engine.Entities.Items.OfType<Petitpider>().ToArray();
        Assert.Equal(4, children.Length);
        for (int index = 0; index < children.Length; index++)
        {
            var child = children[index];
            child.NotifySpawn();
            child.PostSpawn();
            Assert.True(child.Alive);
            Assert.Same(boss, child.Shooter);
            Assert.Equal(Petitpider.GetSpawnVariant(index), child.Variant);
            Assert.Equal(Petitpider.GetSpawnVelocity(index), child.Velocity);
            Assert.Equal(2, child.Health);
            Assert.Equal(4, child.ContactDamage);
            Assert.True(child.CheckCollisionWithWorld);
        }
        boss.Kill();
        foreach (var child in children)
        {
            Tick(child);
            Assert.True(child.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(false, 0, 0)]
    [InlineData(true, 0, 0)]
    [InlineData(false, 1, 0)]
    [InlineData(true, 1, 0)]
    [InlineData(false, 0, 64)]
    [InlineData(true, 0, 64)]
    [InlineData(false, 1, 223)]
    [InlineData(true, 1, 223)]
    public void PetitpiderTurnsUpTheWallWhenItsCollisionSweepStopsBeforeTheTileProbe(bool left, int variant, int fraction)
    {
        var boss = Spawn();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        for (int x = 32; x <= 192; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 192), CollisionData.SOLID);
        for (int y = 128; y < 192; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 64 : 160, y), CollisionData.SOLID);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(new Vector(128, 192), false);
        Petitpider child = engine.Entities.Create<Petitpider>(new
        {
            Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(left ? 96 : 144, fraction), 185),
            Shooter = boss,
            Variant = variant,
            InitialVelocity = Vector.NULL_VECTOR
        });
        child.Spawn();
        child.NotifySpawn();
        child.PostSpawn();
        child.Direction = left ? Direction.LEFT : Direction.RIGHT;
        child.State = PetitpiderState.WALKING;
        child.Velocity = (Petitpider.GetWalkingSpeed(variant) * child.Direction.GetHorizontalSignal(), 0);
        bool contacted = false;
        for (int frame = 0; frame < 32 && child.State != PetitpiderState.CLIMBING; frame++)
        {
            Tick(child);
            contacted |= left ? child.BlockedLeft : child.BlockedRight;
        }
        Assert.True(contacted, "The real world sweep must reach the wall before the climb transition.");
        Assert.Equal(PetitpiderState.CLIMBING, child.State);
        Assert.False(child.CheckCollisionWithWorld);
        Assert.Equal(Vector.UP_VECTOR * Petitpider.GetWalkingSpeed(variant), child.Velocity);
        var origin = child.Origin;
        for (int frame = 0; frame < 8; frame++)
            Tick(child);
        Assert.Equal(origin.X, child.Origin.X);
        Assert.Equal(origin.Y - 8 * Petitpider.GetWalkingSpeed(variant), child.Origin.Y);
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previousEngine);
    }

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
