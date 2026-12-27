using System.Reflection;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class RollingDrawSheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var texture = Mock.Of<ITexture>(t => t.Width == (int)box.Width && t.Height == (int)box.Height);
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, texture, true);
            frames.Add(frame);
            return frame;
        }
    }

    [Fact]
    public void RollingShieldCropsAndFivePalettesMatchTheTwoNativeAssemblies()
    {
        var mock = Mock.Get(engine);
        var textures = new List<LevelReaderTests.MemoryTexture>();
        Set("precachedPalettes", new List<Palette>());
        LevelReaderTests.PrepareMemoryGraphics(mock, textures);
        mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new Sheet());
        byte[] pixels = [];
        mock.Setup(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true)).Returns((Stream input, bool _) =>
        {
            pixels = RgbSheetReader.ReadRgba(input, 1024, 2048);
            return Mock.Of<ITexture>(t => t.Width == 1024 && t.Height == 2048);
        });
        engine.RegisterAssetAssembly(typeof(LadderGapPhysicsTests).Assembly);
        try
        {
            engine.PrecacheRollingShieldArt();
            engine.PrecacheRollingShieldArt();
            mock.Verify(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true), Times.Once);
            using var sheet = engine.GetSpriteSheetByName(BaseEngine.RollingShieldSheet);
            Assert.Null(sheet.CurrentTexture);
            Assert.Equal(16, sheet.GetFrameSequence("Original").Count);
            var pieces = sheet.GetFrameSequence(X1RollingShieldPresentation.Pieces);
            var rows = BaseEngine.RollingShieldPalettes.Select(name =>
                Enumerable.Range(0, 16).Select(engine.GetPaletteByName(name).GetColor).ToArray()).ToArray();
            Assert.NotNull(engine.GetPaletteByName("X1 Rolling Shield Player"));

            // X1 USA $85:AF87 / $85:AFB9 transfers composed in native OBJ
            // priority order against transparent black, left then right.
            // Hash decoded RGBA so compressor and PNG filter choices are immaterial.
            string Digest(int start, int count, bool pulse = false)
            {
                using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                for (int i = 0; i < count; i++)
                    foreach (bool right in new[] { false, true })
                    {
                        byte[] rgba = new byte[64 * 64 * 4];
                        int image = pulse ? start : start + i;
                        foreach (var part in X1RollingShieldPresentation.Frame(image, right))
                        {
                            var box = pieces[part.Crop].SourceBox;
                            int w = (int)box.Width, h = (int)box.Height;
                            for (int dy = 0; dy < h; dy++)
                                for (int dx = 0; dx < w; dx++)
                                {
                                    int x = (int)box.Left + (part.Mirror ? w - 1 - dx : dx);
                                    int y = (int)box.Top + (part.Flip ? h - 1 - dy : dy);
                                    int src = 4 * (y * 1024 + x);
                                    if (pixels[src + 3] == 0) continue;
                                    var color = new Color(pixels[src], pixels[src + 1], pixels[src + 2], pixels[src + 3]);
                                    var mapped = rows[pulse ? i : 0][Array.IndexOf(rows[0], color)];
                                    int dst = 4 * ((32 + part.CenterY - h / 2 + dy) * 64 + 32 + part.CenterX - w / 2 + dx);
                                    rgba[dst] = mapped.R;
                                    rgba[dst + 1] = mapped.G;
                                    rgba[dst + 2] = mapped.B;
                                    rgba[dst + 3] = mapped.A;
                                }
                        }
                        hash.AppendData(rgba);
                    }
                return Convert.ToHexString(hash.GetHashAndReset());
            }
            Assert.Equal("14834608876FD8F1C61D758B73068ADA4A00074EC2FE0AB9911DB37F17491BAE", Digest(0, 5));
            Assert.Equal("9B968421B83D7CBA6671B9F529CC4D41D2A6C21E7405B431241D9E6CBC8B54ED", Digest(5, 10));
            Assert.Equal("7030263ED52290F7B2DDC81F86038833CAF2AB2E2753EA78BAEBF37FF5C6E239", Digest(15, 5, pulse: true));
        }
        finally
        {
            foreach (var texture in textures) texture.Dispose();
        }
    }

    private (Probe Owner, X1RollingShieldWeapon Shot, Action<byte> Visit) StartRollingShield(
        bool charged, bool right = false, SpriteSheet? sheet = null)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var owner = CapturePlayer();
        owner.Origin = (176, 256);
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        Set("player", engine.Entities.GetReferenceTo<Player>(owner));
        if (sheet == null)
        {
            sheet = new Sheet();
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < 16; i++) sequence.AddFrame(0, 0, 48, 48);
        }
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        names[BaseEngine.RollingShieldSheet] = sheets.Count;
        sheets.Add(sheet);
        Set("precachedPalettes", BaseEngine.RollingShieldPalettes.Select(_ => Mock.Of<Palette>()).ToList());
        Set("precachedPalettesByName", BaseEngine.RollingShieldPalettes.Select((name, i) => (name, i))
            .ToDictionary(pair => pair.name, pair => pair.i));
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        actions[typeof(X1RollingShieldWeapon).AssemblyQualifiedName!] = new(typeof(X1RollingShieldWeapon)) { Called = true };
        actions[typeof(X1SmallExplosionEffect).AssemblyQualifiedName!] = new(typeof(X1SmallExplosionEffect)) { Called = true };
        var explosion = new Sheet();
        explosion.AddFrameSquence("Explosion").AddFrame(0, 0, 38, 48, 22);
        names["Explosion"] = sheets.Count;
        sheets.Add(explosion);
        var shot = engine.Entities.Create<X1RollingShieldWeapon>(new
        {
            PlayerOwner = owner, Origin = owner.Origin, InitialDirection = owner.Direction, Charged = charged,
            NativeSlot = new SnesObjectSlot(0x1228, 64, 128)
        }).Target;
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var think = typeof(X1RollingShieldWeapon).GetMethod("OnThink", flags)!.CreateDelegate<Action>(shot);
        think(); // The creation pass can invoke OnThink on the same engine frame.
        void Visit(byte counter)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            owner.AlignX1LogicClock(counter);
            think();
        }
        return (owner, shot, Visit);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RollingShieldInitializesWithoutSubmittingTheSlot(bool charged)
    {
        var (_, shot, visit) = StartRollingShield(charged);
        Assert.False(shot.Visible);
        Assert.True(shot.Damage == 0);
        visit(1);
        Assert.True(shot.Visible);
        Assert.Equal(charged ? 5 : 0, shot.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RollingShieldCompletesItsMuzzleBeforeActivatingAndRotating(bool right)
    {
        var (_, shot, visit) = StartRollingShield(false, right);
        var origin = shot.Origin;
        foreach (int image in new[] { 0, 0, 0, 0, 1, 2, 4, 3, 1 })
        {
            visit(7);
            Assert.Equal(image, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(image != 0, shot.Damage > 0);
            if (image == 0) Assert.Equal(origin, shot.Origin);
        }
        Assert.Equal(origin + new Vector(right ? 16 : -16, 2.5), shot.Origin);
    }

    [Fact]
    public void RollingShieldBlinkUsesTheLogicClockAndRetractionRestoresTheBaseRow()
    {
        var (owner, shot, visit) = StartRollingShield(true);
        for (int i = 0; i < 37; i++)
        {
            visit(3);
            Assert.True(shot.Visible);
            Assert.True(shot.Damage == 0);
        }
        Assert.Equal(14, shot.CurrentAnimation.CurrentFrame);
        int tick = 0;
        foreach (int phase in new[] { 0, 1, 1, 2, 2, 3, 3, 4, 4, 0, 0, 1 })
        {
            byte counter = (byte)(tick++ % 3 == 0 ? 3 : 2);
            visit(counter);
            Assert.True(shot.Damage > 0);
            Assert.Equal(15, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(counter == 2, shot.Visible);
            Assert.Equal(BaseEngine.RollingShieldPalettes[phase], shot.PaletteName);
        }
        owner.NoClip = true;
        visit(3);
        Assert.False(shot.Visible);
        Assert.True(shot.Damage == 0);
        Assert.Equal(15, shot.CurrentAnimation.CurrentFrame);
        foreach (int image in new[] { 14, 14, 13, 13, 12, 12, 7, 7, 8, 8, 8 })
        {
            visit(3);
            Assert.False(shot.MarkedToRemove);
            Assert.True(shot.Visible);
            Assert.Equal(image, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(BaseEngine.RollingShieldPalettes[0], shot.PaletteName);
        }
        visit(3);
        Assert.True(shot.MarkedToRemove);
    }

    [Fact]
    public void RollingShieldUsesTheOldCenterForSubmissionAndKeepsTheSlotsFractions()
    {
        var (owner, shot, visit) = StartRollingShield(true);
        owner.Origin = (-80.75, 192.875);
        visit(3);
        Assert.True(shot.Visible);
        Assert.Equal(new Vector(-80.75, 192.5), shot.Origin);
        owner.Origin = (110.5, 261.875);
        visit(3);
        Assert.False(shot.Visible);
        Assert.Equal(new Vector(110.25, 261.5), shot.Origin);
        visit(3);
        Assert.True(shot.Visible);
    }

    [Theory]
    [InlineData(false, false, 1)]
    [InlineData(true, false, 1)]
    [InlineData(false, true, 4)]
    [InlineData(true, true, 20)]
    public void RollingShieldDrawsThePreparedPiecesOrACompleteFallbackFrame(bool charged, bool pieces, int count)
    {
        using var sheet = new RollingDrawSheet();
        if (pieces) X1RollingShieldPresentation.Bind(sheet);
        else sheet.AddFrameSquence("Original").AddFrame(0, 0, 48, 48, 16, true);
        var (_, shot, visit) = StartRollingShield(charged, true, sheet);
        for (int i = 0; i < (charged ? 38 : 5); i++) visit(2);
        var calls = Mock.Get(engine).Invocations;
        calls.Clear();
        int frame = shot.CurrentAnimation.CurrentFrame;
        shot.Render(null!);
        shot.Render(null!);
        Assert.Equal(2 * count, calls.Count(c => c.Method.Name == nameof(BaseEngine.RenderSprite)));
        Assert.Equal(frame, shot.CurrentAnimation.CurrentFrame);
        Assert.False(shot.CurrentAnimation.Flipped);
        if (!charged) return;
        visit(3);
        calls.Clear();
        shot.Render(null!);
        Assert.DoesNotContain(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RollingShieldSecondWallEmitsACenteredBurstButLeavingTheViewDoesNot(bool secondWall)
    {
        var (_, shot, visit) = StartRollingShield(false);
        for (int i = 0; i < 5; i++) visit(7);
        var center = shot.Origin.RoundToFloor();
        if (secondWall)
        {
            var control = (X1RollingShieldControl)typeof(X1RollingShieldWeapon).GetField("control",
                BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(shot)!;
            Assert.True(control.Visit(true, false));
            Assert.False(control.Visit(true, false));
            Assert.Empty(engine.Entities.OfType<X1SmallExplosionEffect>());
        }
        else shot.Origin = (-80, 300);
        visit(7);
        Assert.True(shot.MarkedToRemove);
        var bursts = engine.Entities.OfType<X1SmallExplosionEffect>();
        if (secondWall) Assert.Equal(center, Assert.Single(bursts).Origin);
        else Assert.Empty(bursts);
    }
}
