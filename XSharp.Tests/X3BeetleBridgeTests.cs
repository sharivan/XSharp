using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BeetleBridgeTests
{
    [Fact]
    public void SixSectionBridgeHasItsOwnEventController()
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        var actor = registry.GetDefaultActorType(OriginalGame.X3, 0x25);
        Assert.NotNull(actor);
        Assert.True(typeof(Enemy).IsAssignableFrom(actor));
    }

    [Fact]
    public void SixSectionBridgeUsesOneFullHeightPose()
    {
        using var stream = typeof(BeetleBridge).Assembly.GetManifestResourceStream("Objects/X3/BeetleBridge.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(32 * 32);
        var pose = Assert.Single(NativeObjectArt.ReadGroup(reader, "Original", 1, tiles, colors, 64, 64).Frames);
        Assert.Equal((32, 64), (pose.Width, pose.Height));
        Assert.Contains(pose.Pixels, color => color != 0);
        Assert.Equal(stream.Length, stream.Position);
    }
}

public partial class CommonEnemyIntegrationTests
{
    private BeetleBridge PlaceBridge(Vector origin)
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(BeetleBridge).AssemblyQualifiedName!] =
            new(typeof(BeetleBridge)) { Called = true };
        PrepareFacingSprite<BeetleBridgeSection>(nameof(BeetleBridge), "Original", 1);
        Get<Dictionary<string, int>>("precachedPalettesByName")[nameof(BeetleBridge)] = 0;
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        Assert.True(registry.TryCreate(OriginalGame.X3, 0x25, engine, 6, origin, out var actor));
        var bridge = Assert.IsType<BeetleBridge>(actor);
        Assert.False(bridge.Respawnable);
        bridge.Spawn();
        bridge.NotifySpawn();
        bridge.PostSpawn();
        return bridge;
    }

    private static void VisitBridge(Sprite actor, int count = 1)
    {
        while (count-- > 0)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(5008, 1472)]
    [InlineData(5264, 1504)]
    public void X3BeetleBridgePatchesTheEndAndMiddleMapsOnlyDuringTheFirstFall(int x, int y)
    {
        EncounterTerrain(PalettePackage("X3", 3), new Box(x-48, y-64, 320, 240));
        engine.Camera.SetOrigin((x+64, y), false);
        var player = Target();
        player.Origin = (x + 0.75, y - 96);
        EnableX3ProjectileSlots();
        var bridge = PlaceBridge((x, y));
        VisitBridge(bridge);
        Assert.False(bridge.Visible);
        for (int i = 0; i < 6; i++)
        {
            CompleteSpawns();
            var section = Assert.Single(engine.Entities.OfType<BeetleBridgeSection>(), s => s.Origin.X.Floor() == x + i * 32);
            Assert.Equal(new Vector(x + i * 32, y - 1), section.Origin);
            Assert.True(section.ControllerPriority < bridge.ControllerPriority);
            Assert.True(section.ExcludeFromShieldScan);
            Assert.Equal((byte)0x10, section.NativeProjectileId);
            VisitBridge(section);
            if (i == 0)
            {
                VisitBridge(section, 2);
                player.Origin += (1, 0);
            }
            else VisitBridge(section, 47);
            Assert.False(section.Visible);
            Assert.Equal(new Vector(x + i * 32, y - 1), section.Origin);
            VisitBridge(section);
            Assert.False(section.Visible);
            Assert.Equal((FixedSingle)0.25, section.Velocity.Y);
            Assert.Equal((FixedSingle)(y - 0.75), section.Origin.Y);
            VisitBridge(bridge);
            VisitBridge(section);
            Assert.True(section.Visible);
            Assert.Equal((byte?)2, section.OriginalObjectPriority);
            Assert.Equal((byte?)6, section.OriginalObjectPalette);
            Assert.Equal(0, section.CurrentAnimation.CurrentFrame);
            Assert.Equal((FixedSingle)(y - 0.25), section.Origin.Y);
            for (int n = 0; n < 8; n++)
            {
                var point = new Vector(x + i*32 - 8 + 16*(n%2), y - 25 + 16*(n/2)) + Consts.WORLD_OFFSET;
                var expected = i is 0 or 5 ? n % 2 == 0 ? 0x1D6 : 0x1D1 : 0x1D2;
                Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", expected), engine.World.ForegroundLayout.GetMapFrom(point));
            }
        }
        Assert.False(bridge.MarkedToRemove);
        VisitBridge(bridge);
        Assert.True(bridge.MarkedToRemove);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void X3BeetleBridgeConsumesAFailedRequestAndPreservesSlotFractions(int available)
    {
        Floor();
        var slots = EnableX3ProjectileSlots(available);
        Target().Origin = (160, 40);
        var bridge = PlaceBridge((144, 128));
        VisitBridge(bridge);
        CompleteSpawns();
        if (available > 0)
        {
            var section = Assert.Single(engine.Entities.OfType<BeetleBridgeSection>());
            Assert.Equal(new Vector(144.25, 127.75), section.Origin);
            VisitBridge(section, 2);
            Assert.Equal(new Vector(144.25, 128), section.Origin);
            VisitBridge(bridge);
        }
        slots.Release(2000, (0, 0));
        VisitBridge(bridge, 60);
        Assert.Equal(available, engine.Entities.OfType<BeetleBridgeSection>().Count());
        Assert.True(slots.HasFree);
        Assert.False(bridge.MarkedToRemove);
    }

    [Fact]
    public void X3BeetleBridgeTestsTheIntegerDropBeforeTheLastMovement()
    {
        Floor();
        Target().Origin = (160, 40);
        var bridge = PlaceBridge((144, 128));
        VisitBridge(bridge);
        CompleteSpawns();
        var section = Assert.Single(engine.Entities.OfType<BeetleBridgeSection>());
        VisitBridge(section);
        for (int age = 1; age <= 26; age++)
        {
            VisitBridge(section);
            Assert.False(section.MarkedToRemove);
            Assert.Equal((FixedSingle)(age * 0.25), section.Velocity.Y);
            Assert.Equal((FixedSingle)(127 + age*(age+1)*0.125), section.Origin.Y);
        }
        VisitBridge(section);
        Assert.True(section.MarkedToRemove);
        Assert.Equal((FixedSingle)214.75, section.Origin.Y);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    public void X3BeetleBridgeChecksHiddenSupportAndCarriesBothPairsInWholePixels(bool vehicle, int gap)
    {
        static void EnableSolidContact(Sprite target)
        {
            var collider = new XSharp.Engine.Collision.SpriteCollider(target, target.Hitbox)
                { CheckCollisionWithSolidSprites = true };
            typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)!.SetValue(target, collider);
        }

        Floor();
        var player = Target();
        EnableSolidContact(player);
        player.Origin = (145.25, vehicle ? 40.75 : 82.75 - gap);
        var armor = FloorVehicle(ChimeraState.Empty, 144, vehicle ? 63 - gap : 30);
        armor.Health = 32;
        armor.Origin = (144.75, vehicle ? 63.25 - gap : 30.25);
        var playerStart = player.Origin;
        var armorStart = armor.Origin;

        var bridge = PlaceBridge((144, 128));
        VisitBridge(bridge);
        CompleteSpawns();
        var section = Assert.Single(engine.Entities.OfType<BeetleBridgeSection>());
        VisitBridge(section, 2);
        Assert.False(section.Visible);
        Assert.Equal(!vehicle && gap == 0 ? Direction.DOWN : Direction.NONE,
            section.GetPlayerSolidContact(player).BlockingSides);
        VisitBridge(section);
        Assert.Equal(playerStart, player.Origin);
        Assert.Equal(armorStart, armor.Origin);
        VisitBridge(section);
        Assert.Equal(playerStart + (0, 1 - gap), player.Origin);
        Assert.Equal(armorStart + (0, 1 - gap), armor.Origin);
    }
}
