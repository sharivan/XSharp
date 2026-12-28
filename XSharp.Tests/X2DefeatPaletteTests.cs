using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class PaletteBoss : Boss
    {
        public override OriginalGame SoundGame => OriginalGame.X2;
        protected override void OnCreate() { }
    }

    private sealed class PaletteBank(byte bank) : Sprite
    {
        public override byte? OriginalObjectPalette => bank;
    }

    [Fact]
    public void X2DefeatPaletteMatchesEveryWaitIncludingTheTwoFlashGroupsAndRestoration()
    {
        static int Limit(int n) => System.Math.Clamp(n, 0, 31);
        static Color Rgb(int r, int g, int b) => new(Limit(r) << 3, Limit(g) << 3, Limit(b) << 3, 223);
        static Color Step(Color c, int r, int g, int b) =>
            Rgb((c.R >> 3) + r, (c.G >> 3) + g, (c.B >> 3) + b);

        var white = Rgb(31, 31, 31);
        var starts = Enumerable.Range(0, 32).Select(i => Rgb(i, 31 - i, i * 17 % 32)).ToArray();
        var tiles = starts.ToArray();
        var actors = starts.ToArray();
        int flashes = 0;
        byte status = 0;
        for (int count = 0; count <= 520; count++)
        {
            if (count is 62 or 154 or 246 or 368 or 488) status++;
            if (count == 520) status = 0xFF;
            Assert.Equal(status, X2DefeatPalette.Status(count));
            bool flash = count is >= 70 and < 92 && count % 10 < 2 ||
                count is >= 162 and < 184 && (count - 162) % 10 < 2;
            if (flash) flashes++;
            var (tile, actor) = X2DefeatPalette.At(count);
            var scene = starts.ToArray();
            var objects = starts.ToArray();
            tile.Apply(scene);
            actor.Apply(objects);
            for (int i = 0; i < starts.Length; i++)
            {
                if (count >= 489)
                {
                    int amount = 520 - count;
                    tiles[i] = actors[i] = Step(starts[i], amount, amount, amount);
                }
                else if (count % 2 == 0)
                {
                    if (count is >= 2 and <= 62)
                        tiles[i] = actors[i] = Step(tiles[i], 0, 0, 1);
                    if (count is >= 94 and <= 154)
                        tiles[i] = Step(tiles[i], 0, 1, 0);
                    if (count is >= 186 and <= 246)
                    {
                        tiles[i] = Step(tiles[i], 1, 0, 0);
                        actors[i] = Step(actors[i], -1, -1, -1);
                    }
                    if (count is >= 308 and <= 368)
                        actors[i] = Step(actors[i], 1, 1, 1);
                }
                Assert.Equal(flash ? white : tiles[i], scene[i]);
                Assert.Equal(flash ? white : actors[i], objects[i]);
            }
        }
        Assert.Equal(12, flashes);
    }

    [Theory]
    [InlineData((byte)0x01)]
    [InlineData((byte)0x80)]
    [InlineData((byte)0xFF)]
    public void X2DefeatPaletteRetiresAtFourWithANonzeroControl(byte control)
    {
        // $00:945D writes 3, then $00:948C writes 4 without another wait.
        // No later task visit writes 5 or FF on this route.
        for (int count = 0; count <= 521; count++)
        {
            byte expected = count switch { < 62 => 0, < 154 => 1, < 246 => 2, _ => 4 };
            Assert.Equal(expected, X2DefeatPalette.Status(count, control));
        }
    }

    [Theory]
    [InlineData((byte)0x01)]
    [InlineData((byte)0x80)]
    [InlineData((byte)0xFF)]
    public void X2DefeatPaletteFlashesBothRangesButOnlyRampsTilesWithANonzeroControl(byte control)
    {
        int[] pulses = [70, 80, 90, 162, 172, 182];
        var white = new X2DefeatPalette(31, 31, 31);
        for (int count = 0; count <= 521; count++)
        {
            var (tiles, actors) = X2DefeatPalette.At(count, control);
            bool flash = pulses.Any(start => count - start is 0 or 1);
            // The ordinary test checks each channel of the shared tile ramp.
            Assert.Equal(count < 246 ? X2DefeatPalette.At(count).Tiles : white, tiles);
            Assert.Equal(flash ? white : default, actors);
        }
    }

    [Fact]
    public void X2DefeatPaletteReusesItsSnapshotUntilTheNextDefeat()
    {
        using var source = new AnimationPalette("changing");
        using var target = new AnimationPalette("private");
        var copy = new BaseEngine.HighwayPalette(target);
        source.Pixels[1] = new Color(80, 24, 64, 255);
        Assert.Same(source, copy.ApplyDefeat(source, X2DefeatPalette.At(0).Tiles, 128));
        source.Pixels[1] = new Color(64, 16, 8, 255);
        Assert.Equal(new Color(248, 248, 248, 255), copy.ApplyDefeat(source, X2DefeatPalette.At(70).Tiles, 128).GetColor(1));
        Assert.Equal(new Color(88, 32, 72, 255), copy.ApplyDefeat(source, X2DefeatPalette.At(519).Tiles, 128).GetColor(1));
        copy.ResetSnapshot();
        Assert.Equal(new Color(72, 24, 16, 255), copy.ApplyDefeat(source, X2DefeatPalette.At(519).Tiles, 128).GetColor(1));
    }

    [Theory]
    [InlineData(2, 2, 6, 10, 2, 6, 10)]
    [InlineData(70, 31, 31, 31, 31, 31, 31)]
    [InlineData(72, 2, 6, 31, 2, 6, 31)]
    [InlineData(94, 2, 7, 31, 2, 6, 31)]
    [InlineData(184, 2, 31, 31, 2, 6, 31)]
    [InlineData(192, 6, 31, 31, 0, 2, 27)]
    [InlineData(246, 31, 31, 31, 0, 0, 0)]
    [InlineData(308, 31, 31, 31, 1, 1, 1)]
    [InlineData(488, 31, 31, 31, 31, 31, 31)]
    [InlineData(519, 3, 7, 10, 3, 7, 10)]
    [InlineData(520, 2, 6, 9, 2, 6, 9)]
    public void X2DefeatPaletteKeepsTileAndActorRangesIndependent(int count,
        int tileR, int tileG, int tileB, int objR, int objG, int objB)
    {
        var type = typeof(PaletteBoss);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var boss = engine.Entities.Create<PaletteBoss>().Target;
        Set("boss", engine.Entities.GetReferenceTo<Boss>(boss.Index));
        typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(boss, true);
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, count + 1);
        using var front = new AnimationPalette("scene");
        using var actor = new AnimationPalette("actor");
        engine.ForegroundPalette = engine.BackgroundPalette = front;
        boss.Palette = actor;
        static Color Rgb(int r, int g, int b) => new(r << 3, g << 3, b << 3, 127);
        var start = Rgb(2, 6, 9);
        Array.Fill(front.Pixels, start);
        Array.Fill(actor.Pixels, start);
        front.Pixels[7] = actor.Pixels[7] = new Color(23, 56, 9, 0);
        Mock.Get(engine).Protected().Setup<Palette>("CreatePalette", ItExpr.IsAny<ITexture>(), -1,
            ItExpr.IsAny<string>(), 256).Returns((ITexture _, int _, string key, int _) => new AnimationPalette(key));
        void Lighting(string name) => typeof(BaseEngine).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, null);
        Lighting("PrepareHighwayLighting");
        try
        {
            Lighting("BeginHighwayLighting");
            var scene = engine.RenderForegroundPalette ?? front;
            var other = engine.RenderBackgroundPalette ?? front;
            var body = engine.WorldSpritePalette(boss);
            Assert.Equal(Rgb(tileR, tileG, tileB), scene.GetColor(0));
            Assert.Equal(scene.GetColor(0), other.GetColor(127));
            Assert.Equal(front.Pixels[7], scene.GetColor(7));
            Assert.Equal(start, scene.GetColor(128));
            Assert.Equal(Rgb(objR, objG, objB), body.GetColor(4));
            Assert.Equal(actor.Pixels[7], body.GetColor(7));
            for (byte bank = 0; bank < 8; bank++)
            {
                var palette = engine.WorldSpritePalette(new PaletteBank(bank) { Palette = actor });
                if (bank == 2)
                {
                    // The worker installs $C8 in OBJ2 even when the channel
                    // ramp is neutral. Its final color is $0C63.
                    Assert.NotSame(actor, palette);
                    Assert.Equal(new Color(24, 24, 24, 255), palette.GetColor(15));
                    continue;
                }
                Assert.Equal(bank < 4 ? start : Rgb(objR, objG, objB), palette.GetColor(15));
                if (bank < 4 || count == 520) Assert.Same(actor, palette);
            }
            Assert.Equal(start, front.GetColor(0));
            Assert.Equal(start, actor.GetColor(4));
            if (count == 72)
            {
                // A tile program ran after the defeat started. Save both the
                // current frame and the earlier restoration colors.
                front.Pixels[0] = Rgb(26, 10, 0);
                var saved = LevelPaletteSnapshot.Read(LevelPaletteSnapshot.Capture(engine)!.Serialize());
                Assert.Throws<InvalidDataException>(() => (saved with { X2DefeatTiles = [42] }).Apply(engine));
                Lighting("PrepareHighwayLighting");
                saved.Apply(engine);
                engine.RestoreX2DefeatTiles(saved);
                typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, 520);
                Lighting("BeginHighwayLighting");
                Assert.Equal(Rgb(3, 7, 10), engine.RenderForegroundPalette.GetColor(0));
                Assert.Equal(Rgb(3, 7, 10), engine.RenderBackgroundPalette.GetColor(0));
                typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, 521);
                Lighting("BeginHighwayLighting");
                Assert.Equal(start, engine.RenderForegroundPalette.GetColor(0));
                Assert.Equal(Rgb(26, 10, 0), front.GetColor(0));
            }
        }
        finally
        {
            Lighting("DisposeHighwayLighting");
        }
    }
}
