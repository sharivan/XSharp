using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class RoomObjectSheet : SpriteSheet
    {
        internal int[] Pixels { get; private set; } = [];
        internal HashSet<ITexture> OpaqueFrames { get; } = [];

        public override Frame AddFrame(Box box, Box hitbox)
        {
            // Reproduce the indexed crop, including the source pitch and
            // the renderer's transparent index when a color has no match.
            var source = Assert.IsType<LevelReaderTests.MemoryTexture>(CurrentTexture);
            var colors = new HashSet<int>();
            for (int i = 1; i < (CurrentPalette?.Count ?? 0); i++)
                colors.Add(CurrentPalette.GetColor(i).ToBgra());
            Pixels = new int[(int)box.Width * (int)box.Height];
            int cursor = 0;
            for (int y = (int)box.Top; y < box.Bottom; y++)
            for (int x = (int)box.Left; x < box.Right; x++)
            {
                int color = BitConverter.ToInt32(source.Bytes, y * source.Pitch + x * 4);
                Pixels[cursor++] = CurrentPalette == null || colors.Contains(color) ? color : 0;
            }
            var texture = Mock.Of<ITexture>(t => t.Width == (int)box.Width && t.Height == (int)box.Height);
            if (Pixels.Any(pixel => (pixel >> 24) != 0)) OpaqueFrames.Add(texture);
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, texture, true);
            frames.Add(frame);
            return frame;
        }
    }

    private StageGraphics PrepareRoomGraphics(bool mounted)
    {
        var graphics = new StageGraphics(engine);
        var mock = Mock.Get(engine);
        mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new RoomObjectSheet());
        mock.Setup(e => e.CreateAtlasSource(It.IsAny<int>(), It.IsAny<int>())).CallBase();
        // The independent common effect and debris atlases are outside these room banks.
        Type[] roots = [typeof(RaiderKiller), typeof(RaiderProjectile), typeof(TargetingScanner),
            typeof(MagnaQuartz), typeof(CrystalBlock), typeof(WheelGatorBarrier), typeof(OstrichRamp)];
        foreach (var type in roots.SelectMany(EntityAssetDependencies.For)
            .Concat([typeof(X2ActorDispatcher), typeof(X2EnemyDebris), typeof(SpriteEffect), typeof(Smoke)]).Except(roots))
        {
            Get<HashSet<Type>>("preparedEntityAssets").Add(type);
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        }
        if (mounted) engine.RegisterAssetAssembly(GetType().Assembly);
        return graphics;
    }

    private void AssertRoomDraw(Sprite body, string name, bool indexed = true, string? paletteName = null)
    {
        Assert.True(body.Visible);
        Assert.NotNull(body.CurrentAnimation);
        Assert.Contains(body, engine.GetSprites(body.Layer));
        var sheet = Assert.IsType<RoomObjectSheet>(engine.GetSpriteSheetByName(name));
        var mock = Mock.Get(engine);
        mock.Invocations.Clear();
        body.Render(engine);
        var draw = Assert.Single(mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)));
        Assert.Contains(Assert.IsAssignableFrom<ITexture>(draw.Arguments[0]), sheet.OpaqueFrames);
        if (indexed)
        {
            var palette = engine.GetPaletteByName(paletteName ?? name);
            Assert.NotNull(palette);
            Assert.Same(palette, draw.Arguments[1]);
        }
    }

    [Theory]
    [InlineData("OstrichSand")]
    [InlineData("OstrichPilot")]
    [InlineData("CrashRoaderPalette")]
    [InlineData("CrashRoaderLayout")]
    [InlineData("GatorOil")]
    public void X2OptionalRoomBanksUseTheSameBytesWithoutTheProfile(string name)
    {
        engine.Content.RegisterModule(new X2EnemiesModule());
        string path = $"Objects/X2/{name}.bin";
        Assert.True(engine.AssetExistsForPrecache(path), path);
        using var actual = engine.OpenAssetForPrecache(path);
        using var expected = GetType().Assembly.GetManifestResourceStream(path);
        Assert.Equal(System.Security.Cryptography.SHA256.HashData(expected!),
            System.Security.Cryptography.SHA256.HashData(actual));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RaiderKillerDrawsAndRequestsStageAudioAtMaterializationAndCannonFire(bool mounted)
    {
        using var graphics = PrepareRoomGraphics(mounted);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var actor = RaiderAtGate(0, useBanks: true);
        VisitCentipedeEvent(actor, 2);
        Assert.Equal(RaiderPhase.Fight, actor.Phase);
        AssertRoomDraw(actor, RaiderKiller.SheetName);
        engine.RNG.UpdateSeed(12);
        VisitCentipedeEvent(actor, 35);
        var shot = Assert.Single(engine.Entities.OfType<RaiderProjectile>());
        VisitCentipedeEvent(shot);
        AssertRoomDraw(shot, RaiderKiller.ShotSheet);
        Assert.True(engine.AssetExistsForPrecache("Objects/X2/RaiderWave.bin"));
        Assert.Contains(cues, c => c is { Command: 0x79, Context: "Song-13" });
        Assert.Contains(cues, c => c is { Command: 0x77, Context: "Song-13" });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TargetingScannerDrawsItsReticleAsItAcquiresThePlayer(bool mounted)
    {
        using var graphics = PrepareRoomGraphics(mounted);
        var scan = EnterCentipedeEvent<TargetingScanner>(0x3D, (4240, 1608), (4240, 1608), (4184, 1608), 0,
            useBanks: true);
        for (int i = 0; i < 80 && scan.Phase != ScannerPhase.Sample; i++) VisitCentipedeEvent(scan);
        Assert.Equal(ScannerPhase.Sample, scan.Phase);
        AssertRoomDraw(scan, TargetingScanner.SheetName, indexed: false);
    }

    [Theory]
    [InlineData(false, 0, 1712)]
    [InlineData(false, 1, 3222)]
    [InlineData(true, 1, 3222)]
    [InlineData(false, 2, 4624)]
    [InlineData(false, 3, 4880)]
    public void CrystalBlockDrawsAfterDetachmentAndDuringTravel(bool mounted, ushort route, int gate)
    {
        using var graphics = PrepareRoomGraphics(mounted);
        var block = EnterCrystalBlock(route, gate, useBanks: true);
        StepCrystalRoom(block);
        engine.Player.Origin += (1, 0);
        StepCrystalRoom(block);
        Assert.Equal(CrystalAction.Shake, block.Action);
        AssertRoomDraw(block, CrystalBlock.SheetName);
        StepCrystalRoom(block, 49);
        AssertRoomDraw(block, CrystalBlock.SheetName);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MagnaQuartzDrawsAndTakesDamageAtTheMovingCore(bool mounted)
    {
        using var graphics = PrepareRoomGraphics(mounted);
        var actor = EnterQuartz(useBanks: true);
        StepCrystalRoom(actor, 4);
        Assert.Equal(QuartzPhase.Active, actor.Phase);
        AssertRoomDraw(actor, MagnaQuartz.SheetName);
        var shot = engine.Entities.Create<QuartzProbe>().Target;
        shot.Alive = true;
        shot.Damage = 1;
        shot.NativeWeaponIndex = 3;
        shot.Origin = actor.PixelOrigin + (0, -4);
        shot.Hit(actor);
        Assert.Equal(18, actor.Health.Floor());
    }
}
