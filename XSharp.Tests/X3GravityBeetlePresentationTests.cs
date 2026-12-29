using System.Reflection;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X3GravityBeetleResolvesTheCrossingOrbsInNativeSlotOrder()
    {
        // At the crossing both shots are on OBJ 2 and share queue zero.
        // The larger orb in $1318 masks $1358 even if that slot was allocated first.
        var body = new GravityBeetle();
        var second = new GravityBeetleProjectile();
        var first = new GravityBeetleProjectile();
        first.CameraEventSlotAddress = 0x1318;
        second.CameraEventSlotAddress = 0x1358;
        Assert.Equal(0, second.GetSpawnPriority([first]));
        Assert.Equal(-1, first.GetSpawnPriority([second]));
        Assert.Equal<byte?>(0, first.ReleasedQueue);
        Assert.Equal<byte?>(2, first.OriginalObjectPriority);
        Assert.Equal<byte?>(5, first.OriginalObjectPalette);
        Assert.Equal<byte?>(6, body.ReleasedQueue);
        Assert.Equal<byte?>(2, body.OriginalObjectPriority);
        Assert.Equal(0, body.GetSpawnPriority([first]));
        Assert.Equal(-1, second.GetSpawnPriority([body]));
        Assert.Equal(ObjectsBackToFront(first, second, body), ObjectsBackToFront(body, second, first));
        Assert.Equal([body, second, first], ObjectsBackToFront(second, body, first));
    }

    [Fact]
    public void X3GravityBeetleFieldMatchesTheControllerOnlyOpening()
    {
        // Stage 03, 143 pixels into the boss room. The publication record
        // starts at (143,44) after the rising object is clipped at the ceiling.
        var window = new GravityBeetleFieldWindow();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> rows = stackalloc byte[89 * 2];
        for (int i = 0; i <= 80; i++)
        {
            if (i > 0) Assert.False(window.Advance(6799, false));
            for (int row = 0; row < 89; row++)
                (rows[2*row], rows[2*row+1]) = window.Edges(6799, 300, row);
            hash.AppendData(rows);
        }
        Assert.Equal("5D394CA5D10619F77386C1BF41900435D6A59A635BAB3E5D318C4CED2740E2EC",
            Convert.ToHexString(hash.GetHashAndReset()));
        Assert.False(window.Advance(6799, false));
        Assert.Equal(((byte)67, (byte)219), window.Edges(6799, 300, 44));
    }

    [Fact]
    public void X3GravityBeetleHoldsTheClosingFieldDuringTheDefeatWorker()
    {
        // Keep the body registered so the after-camera effect sees its real owner.
        Floor();
        Target();
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<GravityBeetle>("X3.GravityBeetle", "Body", 1);
        Get<Dictionary<string, int>>("precachedPalettesByName")["X3.GravityBeetle"] = 0;
        Set("precachedSoundsByName", new Dictionary<string, int>());
        var body = engine.Entities.Create<GravityBeetle>().Target;
        body.Alive = true;
        typeof(GravityBeetleFieldEffect).GetMethod("TryStart", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, [body, new XSharp.Math.Fixed.Geometry.Vector(6799, 300)]);
        var field = Assert.Single(engine.Entities.OfType<GravityBeetleFieldEffect>());
        field.NotifySpawn();
        field.PostSpawn();
        void Step()
        {
            field.PreThink();
            field.DoFrame();
            field.PostThink();
        }
        for (int i = 0; i < 80; i++) Step();
        Assert.Equal(0, field.Window.Expansion);

        typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(body, true);
        var tick = typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> edges = stackalloc byte[178];
        for (int i = 0; i <= 136; i++)
        {
            tick.SetValue(body, i);
            Step();
            if (i == 136) break;
            Assert.False(field.MarkedToRemove);
            if (i is >= 71 and <= 130)
            {
                Assert.Equal(6, field.Window.Closing);
                Assert.Equal(((byte)137, (byte)149), field.BackgroundWindow(44));
                continue;
            }
            for (int row = 0; row < 89; row++)
                (edges[2*row], edges[2*row+1]) = field.BackgroundWindow(row);
            hash.AppendData(edges);
        }
        Assert.True(field.MarkedToRemove);
        Assert.Equal("38AE80458889ACE344A1419E598EE6C521738761D8EB8FB1BA34A380DC6728AA",
            Convert.ToHexString(hash.GetHashAndReset()));
    }

    [Fact]
    public void X3GravityBeetleShotsKeepTheSecondRowWhileTheBodyCycles()
    {
        using var graphics = new StageGraphics(engine);
        var mock = Mock.Get(engine);
        mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new MemorySheet());
        var sizes = new Queue<(int Width, int Height)>([(688, 438), (320, 102)]);
        mock.Setup(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true)).Returns((Stream source, bool _) =>
        {
            var (width, height) = sizes.Dequeue();
            var texture = new LevelReaderTests.MemoryTexture(width, height, Format.A8R8G8B8);
            var rgba = RgbSheetReader.ReadRgba(source, width, height);
            for (int y = 0; y < height; y++)
                Buffer.BlockCopy(rgba, 4 * y * width, texture.Bytes, y * texture.Pitch, width * 4);
            return texture;
        });
        Assert.True(GravityBeetleAtlas.Available);
        typeof(GravityBeetleAtlas).GetMethod("Precache", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, [engine]);
        Assert.Empty(sizes);
        using var sheet = engine.GetSpriteSheetByName("X3.GravityBeetle");
        Assert.Equal(12, sheet.GetFrameSequence("Orb").Count);
        Assert.Equal(17, sheet.GetFrameSequence("Field").Count);
        var actor = engine.Entities.Create<GravityBeetleProjectile>().Target;
        var body = engine.GetPaletteByName("X3.GravityBeetle");
        var shot = engine.GetPaletteByName(actor.PaletteName);
        Assert.NotSame(body, shot);
        int[] row = [0x2042, 0x5D63, 0x65E5, 0x6F64, 0x7FE4, 0x0DDD, 0x12DE, 0x1BDF,
            0x1C9C, 0x40CC, 0x3D69, 0x522F, 0x66D5, 0x7BDE, 0x18A5];
        var colors = new GravityBeetlePalette();
        for (int pass = 0; pass <= 15; pass++)
        {
            Assert.Equal(0, shot.GetColor(0).A);
            for (int i = 1; i < 16; i++)
            {
                var c = shot.GetColor(i);
                Assert.Equal(row[i - 1], (c.R >> 3) | (c.G >> 3) << 5 | (c.B >> 3) << 10);
            }
            colors.Tick(GravityBeetleControl.Phase.Dashing);
            colors.Apply(body);
        }
    }

    // test_x3_gravity_window.py executes the original $01:D175 programs.
    // All 89 pairs count, even rows where the left and right edges cross.
    [Theory]
    [InlineData(171, 157, "DB6B4E74703FEFA3987DEC432BC08F112D64455D96C579617A527E06C7C6F87F")]
    [InlineData(38, 119, "7B7DA1668643269CD434BE1820AD24630213509C2CABC3446FF6DE6270622421")]
    [InlineData(232, 157, "C88050AF21D669B1F7879CA802038EE164DA9F07F27A52B7124A3FFE534BE21D")]
    [InlineData(128, 157, "19B9B0BD828D8B8CEDD76DA24AE8B7FC223E6F56B683577B9750BE53FE696DBC")]
    public void X3GravityBeetleEmitsBackgroundWindowRows(int x, int visits, string expected)
    {
        var effect = engine.Entities.Create<GravityBeetleFieldEffect>().Target;
        effect.Origin = (6656 + x, 300);
        var source = Assert.IsAssignableFrom<IBackgroundWindowSource>(effect);
        var window = effect.Window;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> rows = stackalloc byte[89 * 2];
        int n = 0;
        do
        {
            for (int i = 0; i < 89; i++)
                (rows[2 * i], rows[2 * i + 1]) = source.BackgroundWindow(i);
            hash.AppendData(rows);
            Assert.Equal(((byte)255, (byte)0), source.BackgroundWindow(89));
            Assert.True(++n <= visits);
        }
        while (!window.Advance(6656 + x, true));
        Assert.Equal(visits, n);
        Assert.Equal(expected, Convert.ToHexString(hash.GetHashAndReset()));
    }

    [Theory]
    [InlineData(256, 224, 1)]
    [InlineData(256, 224, 4)]
    [InlineData(320, 240, 2)]
    public void X3GravityBeetleWindowClipsOnlyTheNativeMapPixels(int width, int height, int scale)
    {
        var effect = engine.Entities.Create<GravityBeetleFieldEffect>().Target;
        effect.Origin = (6827, 300);
        var bands = new PowerPlantBand[450];
        int Project() => BaseEngine.ProjectBackgroundWindow(effect, bands, width, height, width * scale, height * scale);
        Assert.Equal(0, Project());
        for (int i = 1; i <= 80; i++)
        {
            Assert.False(effect.Window.Advance(6827, false));
            int count = Project();
            if (i < 4) { Assert.Equal(0, count); continue; }
            var visible = bands.Take(count).ToArray();
            int dx = (width - 256) / 2, dy = (height - 224) / 2;
            bool Shown(int x, int y) => visible.Any(r => r.Left <= (x + dx) * scale && r.Right > (x + dx) * scale &&
                r.Top <= (y + dy) * scale && r.Bottom > (y + dy) * scale);
            Assert.False(Shown(171, 44));
            Assert.True(Shown(171, 17));
            Assert.True(Shown(171, 71));
            if (i == 51) // BSNES CP2 sample 275
            {
                Assert.True(Shown(167, 20));
                Assert.False(Shown(168, 20));
                Assert.False(Shown(174, 20));
                Assert.True(Shown(175, 20));
            }
            if (i == 80)
            {
                Assert.False(Shown(95, 44));
                Assert.False(Shown(247, 44));
                Assert.True(Shown(94, 44));
                Assert.True(Shown(248, 44));
            }
        }
    }
}
