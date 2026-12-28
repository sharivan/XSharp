using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Event = XSharp.Bosses.X2.MorphMothControl.Event;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private MorphMoth SpawnMothInRoom()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var player = Target();
        player.Origin = (40, 176);
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        foreach (var type in new[] { typeof(MorphMoth), typeof(MorphMothLink) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Mock.Get(engine).Setup(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), It.IsAny<bool>()))
            .Returns((Stream stream, bool _) =>
            {
                var pixels = RgbSheetReader.Read(stream, 315, 701);
                var texture = (LevelReaderTests.MemoryTexture)engine.CreateEmptyTexture(315, 701, Format.A8R8G8B8);
                for (int i = 0; i < pixels.Length; i++)
                    pixels[i] |= unchecked((int)0xFF000000);
                for (int y = 0; y < 701; y++)
                    Buffer.BlockCopy(pixels, y * 315 * 4, texture.Bytes, y * texture.Pitch, 315 * 4);
                return texture;
            });
        engine.PrecachePalette("flashingPalette", Enemy.FLASHING_PALETTE);
        typeof(MorphMothAtlas).GetMethod("Precache", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, [engine]);
        var body = engine.Entities.Create<MorphMoth>(new { Origin = new Vector(128, 96) }).Target;
        body.Spawn();
        engine.CompleteGameplaySpawns();
        body.Control.Advance(new());
        body.Control.Advance(new());
        return body;
    }

    private void PresentMoth(MorphMoth body, int heading, int frame, byte recovery)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)frame);
        typeof(MorphMothControl).GetProperty("Angle")!.SetValue(body.Control, (ushort)(heading << 8));
        typeof(MorphMothControl).GetProperty("Recovery")!.SetValue(body.Control, recovery);
        typeof(MorphMoth).GetMethod("OnThink", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(body, null);
        engine.CompleteGameplaySpawns();
    }

    [Theory]
    [InlineData(64)]
    [InlineData(128)]
    [InlineData(192)]
    public void X2MorphMothCocoonRotatesWithTheSuspensionAxis(int heading)
    {
        using var graphics = PrepareRoomGraphics(false);
        var boss = SpawnMothInRoom();
        PresentMoth(boss, heading, 0, 0);
        // Matrix.RotationZ maps the downward unit vector to (-sin, cos).
        double turn = (heading / 64 - 2) * System.Math.PI / 4;
        Assert.Equal((FixedSingle)turn, boss.Animations[0].Rotation);
        var (dx, dy) = MorphMothThread.Project(heading, 0x800);
        Assert.Equal(System.Math.Sign(dx), -System.Math.Sign(turn));
        Assert.True(dy > 0);
    }

    [Fact]
    public void X2MorphMothDrawsAllTwelveSuspensionLinksBehindTheCocoon()
    {
        using var graphics = PrepareRoomGraphics(false);
        var boss = SpawnMothInRoom();
        for (int i = 0; i < 96; i++)
            PresentMoth(boss, 128, i, 0);
        var links = engine.Entities.OfType<MorphMothLink>().ToArray();
        Assert.Equal(12, links.Length);
        Assert.All(links, link =>
        {
            Assert.True(link.Visible);
            Assert.Equal(boss.Layer, link.Layer);
            Assert.True(link.Priority < boss.Priority);
        });
    }

    [Fact]
    public void X2MorphMothHitRowsCoverEveryOpaqueAtlasIndexAndLeaveTheThreadAlone()
    {
        using var graphics = PrepareRoomGraphics(false);
        var boss = SpawnMothInRoom();
        for (int i = 0; i < 8; i++)
            PresentMoth(boss, 128, i, 0);
        var original = boss.Palette;
        PresentMoth(boss, 128, 10, 60);
        Assert.NotSame(original, boss.Palette);
        Assert.Same(original, Assert.Single(engine.Entities.OfType<MorphMothLink>()).Palette);
        Assert.Equal(original.Count, boss.Palette.Count);
        int[] indices = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 1, 2, 3, 4, 5, 6, 15, 10];
        for (int i = 1; i < original.Count; i++)
            Assert.Equal(Enemy.FLASHING_PALETTE[indices[i]], boss.Palette.GetColor(i));
        PresentMoth(boss, 128, 12, 0);
        Assert.Same(original, boss.Palette);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2MorphMothRoofBlastsFollowBothLowerMapEdits(bool rematch)
    {
        using var graphics = PrepareRoomGraphics(false);
        var boss = SpawnMothInRoom();
        PrepareFacingSprite<ExplosionEffect>("Explosion", "Explosion", 22);
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        var stage = (ushort)(rematch ? 12 : 1);
        var loader = new JsonLevelLoader(PalettePackage("X2", stage));
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        boss.Control.Initialize(128, 96, rematch, false);
        var emit = typeof(MorphMoth).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int x = rematch ? 0x480 : 0x1480;
        int y = rematch ? 0x518 : 0x718;
        for (int step = 0; step < 8; step++)
        {
            int dx = 8 + step * 16;
            emit.Invoke(boss, [new MorphMothControl.Signal(Event.RoofPair, step)]);
            var explosions = engine.Entities.OfType<ExplosionEffect>().ToArray();
            Assert.Equal(2 * (step + 1), explosions.Length);
            Assert.Equal(new Vector(x - dx, y), explosions[^2].Origin);
            Assert.Equal(new Vector(x + dx, y), explosions[^1].Origin);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void X2MorphMothRoofUsesAvailableNativeSmallSlotsAndOneSoundPerPair(int available)
    {
        using var graphics = PrepareRoomGraphics(false);
        engine.Content.RegisterModule(new X2EnemiesModule());
        engine.Content.RegisterModule(new X2BossesModule());
        var boss = SpawnMothInRoom();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        PrepareFacingSprite<ExplosionEffect>("Explosion", "Explosion", 22);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        var pool = new XSharp.Engine.Parity.ContentObjectSlotPool(0x1818, 32, 40, true);
        typeof(SnesObjectPoolController).GetProperty(nameof(slots.Pool))!.SetValue(slots, pool);
        for (int i = 0; i < 40 - available; i++)
            Assert.True(pool.TryAllocate(10000 + i, out _));
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        var loader = new JsonLevelLoader(PalettePackage("X2", 1));
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        var sounds = new List<byte>();
        engine.NativeSoundRequested += cue => sounds.Add((byte)cue.Command);
        var emit = typeof(MorphMoth).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic)!;
        emit.Invoke(boss, [new MorphMothControl.Signal(Event.RoofPair, 0)]);
        emit.Invoke(boss, [new MorphMothControl.Signal(Event.Sound, 0x23)]);
        engine.CompleteGameplaySpawns();
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        var blasts = engine.Entities.OfType<X2EnemyExplosion>().ToArray();
        Assert.Equal(available, blasts.Length);
        for (int i = 0; i < available; i++)
        {
            Assert.Equal(0x1818 + (40 - available + i) * 32, blasts[i].NativeSlotAddress);
            Assert.Equal(new Vector(0x1478 + i * 16, 0x718), blasts[i].Origin);
        }
        Assert.Equal([0x23], sounds);
    }
}
