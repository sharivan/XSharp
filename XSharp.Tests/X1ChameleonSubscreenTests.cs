using System.Buffers.Binary;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;
using Phase = XSharp.Bosses.X1.StingChameleonControl.Phase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Resolve pixels from the local atlas and the real alpha cut. This
    // exercises the package page and the mask without a graphics device.
    private void CheckChameleonMask(LevelPackage package, Chameleon boss)
    {
        var atlas = new LevelAtlas(package, ["BackgroundTilemap"]);
        var palette = package.Entries["palettes/BackgroundPalette.json"].GetProperty("colors")
            .EnumerateArray().Select(c => Convert.ToInt32(c.GetString()![1..], 16)).ToArray();
        var room = new int[256 * 224];
        for (int y = 0; y < 224; y += 16)
            for (int x = 0; x < 256; x += 16)
            {
                int id = engine.World.BackgroundLayout.GetMapFrom(
                    boss.BackgroundCameraPosition + (x, y) + Consts.WORLD_OFFSET).ID;
                for (int r = 0; r < 16; r++)
                    for (int c = 0; c < 16; c++)
                        room[(y + r) * 256 + x + c] = palette[atlas.Pixels[
                            (id / 32 * 16 + r) * LevelAtlas.Width + id % 32 * 16 + c]];
            }

        using var stream = typeof(Chameleon).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets.Chameleon.png");
        Assert.NotNull(stream);
        var art = CommonEnemyArtTests.ReadPng(stream);
        var cut = ChameleonArt.Frames[boss.Pose];
        var origin = boss.PixelOrigin - engine.Camera.LeftTop;
        var body = new int[room.Length];
        for (int y = 0; y < cut.Height; y++)
            for (int x = 0; x < cut.Width; x++)
                if (art.Pixels[((y + cut.Y) * art.Width + x + cut.X) * 4 + 3] != 0)
                    body[(origin.Y.Floor() - cut.HotspotY + y) * 256 + origin.X.Floor() - cut.HotspotX + x] =
                        unchecked((int)0xFF000000);
        int opaque = body.Count(pixel => pixel != 0);
        X1ChameleonSubscreen.Composite(body, room, 256, 224, 256, 224, boss.DistortionPhase);
        Assert.Equal(opaque, body.Count(pixel => pixel != 0));
        int changed = 0;
        for (int at = 0; at < body.Length; at++)
        {
            if (body[at] == 0) continue;
            int sample = room[at + X1ChameleonSubscreen.Offset(at / 256, boss.DistortionPhase)];
            if ((uint)sample >> 24 == 0) continue;
            Assert.Equal(sample & 0xF8F8F8, body[at] & 0xF8F8F8);
            if (sample != room[at]) changed++;
        }
        Assert.True(changed > 0);
    }

    [Theory]
    [InlineData(2, 74, 7936, 512, 46)]
    [InlineData(11, 23, 768, 256, 51)]
    public void X1ChameleonSubscreenRetainsItsSpriteAndHoldsItsAuthoredRoom(int stage, int index, int left, int page, int count)
    {
        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", $"{stage:D2}.xlevel"));
        var record = package.Entries["events/native.json"][index];
        Assert.Equal(0x0A, record.GetProperty("id").GetInt32());
        var origin = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        PrepareEventSpawning();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        var loader = new JsonLevelLoader(package);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        var layout = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(layout.BoundingBox, layout.SceneRowCount, layout.SceneColCount));
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = layout.BoundingBox;
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (left, 256);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Chameleon), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = new MemorySheet();
        var poses = sheet.AddFrameSquence("Body");
        for (int i = 0; i < 50; i++) poses.AddFrame(new Box(16 * i, 0, 16, 16), Box.EMPTY_BOX);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[ChameleonAtlas.Sheet] = sheets.Count;
        sheets.Add(sheet);
        for (int i = 0; i <= 31; i++)
            Get<Dictionary<string, int>>("precachedPalettesByName")[ChameleonAtlas.Shade(i)] = 0;
        var player = Target();
        player.Origin = (left + 56, 399);
        var boss = engine.Entities.Create<Chameleon>(new { Origin = origin, Fortress = stage == 11 }).Target;
        boss.Spawn();
        engine.spawnedEntities.Remove(boss);
        FinishSpawn(boss);
        Assert.True(engine.TryBeginPlacedBoss(boss, stage == 11));
        Assert.False(boss.ControlsBackground);
        var pageMaps = new HashSet<int>();
        for (int y = 0; y < 256; y += 16)
            for (int x = 0; x < 256; x += 16)
                pageMaps.Add(engine.World.BackgroundLayout.GetMapFrom(new Vector(x, y + page) + Consts.WORLD_OFFSET).ID);
        Assert.Equal(count, pageMaps.Count);
        for (int visit = 1; visit <= 531; visit++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)visit);
            TickRecoveryActor(boss);
            Assert.Equal(visit >= 60, boss.Visible);
            Assert.True(boss.ControlsBackground);
            Assert.Same(boss, BackgroundLayout.FindScroll());
            Assert.False(boss.BackgroundVisible);
            Assert.Equal(new Vector(0, page), boss.BackgroundCameraPosition);
            Assert.Equal(visit is >= 60 and < 240, boss.UsesSubscreen);
            Assert.Equal(visit < 151, boss.BlackPalette);
            Assert.Equal(visit < 60 ? 0 : (visit - 59) & 31, boss.DistortionPhase);
            if (visit == 60)
            {
                Assert.Equal(ChameleonAtlas.Shade(0), boss.PaletteName);
                Assert.Equal((byte?)5, boss.OriginalObjectPalette);
                CheckChameleonMask(package, boss);
            }
            if (visit == 263)
                Assert.Equal((Phase.EntryLand, 414), (boss.Control.State, boss.Origin.Y.Floor()));
        }
        Assert.False(player.InputLocked);
        Assert.Equal(24, boss.DistortionPhase);
        Assert.Equal(Phase.Choose, boss.Control.State);
        TickRecoveryActor(boss);
        Assert.Equal(24, boss.DistortionPhase);
    }
}

public sealed class X1ChameleonSubscreenTests
{
    private static byte NoDraw() => throw new InvalidOperationException("Unexpected RNG draw.");

    [Fact]
    public void ThePublishedSixtyThreeWordsAndEveryPhaseMatchTheIndirectRequests()
    {
        // docs/parity/native-x1-chameleon-tables/x1.json, hdmaRanges.
        Span<byte> words = stackalloc byte[126];
        for (int row = 0; row < 63; row++)
            BinaryPrimitives.WriteInt16LittleEndian(words[(row * 2)..], (short)X1ChameleonSubscreen.Offset(row, 0));
        Assert.Equal("8dc5910435aae9228bd6a68abf2b1a0afb86d49bda9b42c9704fe814620a7e6c",
            Convert.ToHexStringLower(SHA256.HashData(words)));
        for (int phase = 0; phase < 32; phase++)
            for (int y = 0; y < 224; y++)
                Assert.Equal(BinaryPrimitives.ReadInt16LittleEndian(words[(2 * (phase + y % 32))..]),
                    X1ChameleonSubscreen.Offset(y, phase));
    }

    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(2, 1, 1)]
    [InlineData(5, 2, 1)]
    [InlineData(18, -1, 1)]
    [InlineData(21, -2, 1)]
    [InlineData(5, 2, 2)]
    [InlineData(21, -2, 3)]
    public void OnlyOpaquePosePixelsAddTheDisplacedRoom(int phase, int offset, int scale)
    {
        const int black = unchecked((int)0xFF000000);
        int width = 256 * scale, height = 224 * scale;
        var body = new int[width * height];
        var room = new int[body.Length];
        int shift = offset * scale;
        for (int row = 0; row < height; row += 32 * scale)
        {
            int at = row * width + 125 * scale;
            body[at] = black;
            body[at + 1] = black | 0xF80828;
            body[at + 3] = black | 0x3080E0;
            room[at + shift] = black | 0x103828;
            room[at + shift + 1] = black | 0x20F848;
            room[at + shift + 2] = black | 0xF8F8F8;
            room[at + shift + 3] = 0x00F8F8F8;
        }
        X1ChameleonSubscreen.Composite(body, room, width, height, 256, 224, phase);
        for (int row = 0; row < height; row += 32 * scale)
        {
            int at = row * width + 125 * scale;
            Assert.Equal(black | 0x103929, body[at]);
            Assert.Equal(black | 0xFFFF73, body[at + 1]);
            Assert.Equal(0, body[at + 2]);
            Assert.Equal(black | 0x3080E0, body[at + 3]);
        }
        Assert.Equal(21, body.Count(p => p != 0));
    }

    [Fact]
    public void PaletteZeroRetainsTheAlphaOfAllNonZeroIndices()
    {
        foreach (bool fadingOut in new[] { false, true })
        {
            var black = ChameleonAtlas.Palette(0, fadingOut);
            Assert.Equal(0, black[0].A);
            Assert.All(black.Skip(1), pixel => Assert.Equal(XSharp.Graphics.Color.Black, pixel));
        }
    }

    [Theory]
    [InlineData(0, 64, (int)Phase.StartVolley)]
    [InlineData(1, 32, (int)Phase.StartTongue)]
    [InlineData(2, 33, (int)Phase.Choose)]
    public void TravelRetainsThePhaseAndRevealAcceptsDamageOnTheExit(int route, int visits, int exit)
    {
        var boss = new StingChameleonControl(128, 64);
        var input = new StingChameleonControl.Input(128, 192);
        void Advance(int count, bool odd = false)
        {
            for (int i = 0; i < count; i++) boss.Step(input with { OddFrame = odd }, NoDraw);
        }
        Advance(240);
        boss.Step(input with { Grounded = true, ResolvedY = 192 << 8 }, NoDraw);
        Advance(16 + 172 + 63 + 16 + 1);
        Assert.Equal(Phase.Choose, boss.State);
        byte afterRelease = boss.DistortionPhase;
        boss.Step(input, () => 3);
        Advance(30 + 12 + 1 + 24 + 31);
        var draws = new Queue<byte>([12, 3]);
        boss.Step(input, draws.Dequeue);
        Assert.Equal(Phase.StartCloak, boss.State);
        Assert.Equal(afterRelease, boss.DistortionPhase);
        Assert.False(boss.UsesSubscreen);
        Advance(1 + 32);
        Assert.Equal(Phase.Fade, boss.State);
        Assert.True(boss.UsesSubscreen);
        byte beforeEven = boss.DistortionPhase;
        Advance(1);
        Assert.Equal(32, boss.Timer);
        Assert.Equal((beforeEven + 1) & 31, boss.DistortionPhase);
        Advance(32, true);
        Advance(60);
        Assert.Equal(Phase.ChooseRoute, boss.State);
        byte retained = boss.DistortionPhase;
        boss = BossSnapshot.Restore(boss);
        Assert.Equal(retained, boss.DistortionPhase);
        Assert.True(boss.UsesSubscreen);
        boss.Step(input, () => (byte)(route == 0 ? 5 : 6));
        if (route == 0)
            boss.Step(input with { Blocked = true }, NoDraw);
        else if (route == 1)
        {
            Advance(32);
            boss.Step(new(boss.X - 32, boss.Y + 24, Hurtbox: new StingChameleonControl.PlayerBox()), NoDraw);
        }
        else Advance(3 * 64);
        Assert.Equal(retained, boss.DistortionPhase);
        Assert.True(boss.UsesSubscreen);
        for (int visit = 1; visit <= visits; visit++)
        {
            var result = boss.Step(input with { WeaponDamage = 1 }, NoDraw);
            Assert.Equal((retained + (route == 2 && visit == 33 ? 32 : visit)) & 31, boss.DistortionPhase);
            Assert.Equal(visit != visits, boss.UsesSubscreen);
            Assert.Equal(visit != visits, boss.Hidden);
            Assert.Equal(visit == visits ? 31 : 32, boss.Health);
            Assert.False(result.BodyContact);
        }
        Assert.Equal((Phase)exit, boss.State);
        Assert.Equal(59, boss.HitTimer);
    }
}
