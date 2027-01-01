using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Stages;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void PaletteControllerKeepsTheExistingPositionalSnapshotFieldContract()
    {
        var fields = typeof(PaletteAnimation).GetFields(System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly)
            .Where(f => !f.IsDefined(typeof(XSharp.Serialization.NotSerializableAttribute), true))
            .ToLookup(f => f.IsDefined(typeof(XSharp.Serialization.NamedSnapshotOnlyAttribute), true), f => f.Name);
        // BinarySerializer.SkipPositionalField excludes menu bookkeeping.
        Assert.Equal(new[] { "x3PauseSelector", "x3StageOrigin" }, fields[true]);
        Assert.Equal(new[] { "data", "clock", "<Program>k__BackingField", "<ActivationBounds>k__BackingField", "<GateByCamera>k__BackingField",
            "<InitializeImmediately>k__BackingField", "<RetireBeforeLeftBoundary>k__BackingField", "<AffectForeground>k__BackingField",
            "<AffectBackground>k__BackingField", "<StartEnabled>k__BackingField" }, fields[false]);
    }

    private sealed class AnimationPalette : Palette
    {
        internal AnimationPalette(string key = null)
        {
            if (key == null) return;
            name = key;
            Texture = new LevelReaderTests.MemoryTexture(256, 1, XSharp.Graphics.Format.A8R8G8B8);
            Count = 128;
        }

        public XSharp.Graphics.Color[] Pixels { get; } = new XSharp.Graphics.Color[256];
        public override void SetColors(int first, ReadOnlySpan<XSharp.Graphics.Color> colors)
            => colors.CopyTo(Pixels.AsSpan(first));
        public override XSharp.Graphics.Color GetColor(int index) => Pixels[index];
        public override void SetColor(XSharp.Graphics.ITexture palette, int index, XSharp.Graphics.Color color) => Pixels[index] = color;
        public override int LookupColor(XSharp.Graphics.Color color, int start, int count) => throw new NotSupportedException();
        protected override void SerializeContent(XSharp.Serialization.ISerializer serializer) => throw new NotSupportedException();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StoredLevelPalettesRestoreUnusedBanksAndAlphaWithOrWithoutSharing(bool shared)
    {
        using var front = new AnimationPalette("front");
        using var back = new AnimationPalette("back");
        engine.ForegroundPalette = front;
        engine.BackgroundPalette = shared ? front : back;
        front.Pixels[250] = new(42, 8, 230, 0);
        back.Pixels[19] = new(171, 30, 21, 255);
        var snapshot = LevelPaletteSnapshot.Read(LevelPaletteSnapshot.Capture(engine).Serialize());
        Assert.Equal(shared, snapshot.Background == null);
        Array.Clear(front.Pixels);
        Array.Clear(back.Pixels);
        snapshot.Apply(engine);
        Assert.Equal(new XSharp.Graphics.Color(42, 8, 230, 0), front.Pixels[250]);
        Assert.Equal(128, front.Count);
        Assert.Equal(1, front.LevelColorRevision);
        if (!shared)
            Assert.Equal(new XSharp.Graphics.Color(171, 30, 21, 255), back.Pixels[19]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LevelPaletteRestoreKeepsLastWriterUntilItsDeadlineUnlessRebindingWasPending(bool rebind)
    {
        Target().Origin = (2432, 4992);
        using var palette = new AnimationPalette("shared");
        engine.ForegroundPalette = engine.BackgroundPalette = palette;
        var held = StagePalette();
        TickPalette(held);
        var original = palette.Pixels[1];
        if (rebind)
            palette.RestoreLevelColors(new XSharp.Graphics.Color[256], 128);

        // Another program wrote a shared entry later in this update.
        var later = new XSharp.Graphics.Color(8, 96, 200, 255);
        palette.Pixels[1] = later;
        var saved = LevelPaletteSnapshot.Read(LevelPaletteSnapshot.Capture(engine).Serialize());
        Array.Clear(palette.Pixels);
        saved.Apply(engine);
        Assert.Equal(later, palette.Pixels[1]);
        TickPalette(held);
        Assert.Equal(rebind ? original : later, palette.Pixels[1]);
        Assert.Equal(5, held.Remaining);
    }

    [Fact]
    public void PrivateMenuPaletteRestoresStoppedAnimationBeforeTheFirstTickWithoutChangingGameplayColors()
    {
        PrepareEventSpawning();
        Target().Origin = (3000, 200);
        using var front = new AnimationPalette("front");
        using var back = new AnimationPalette("back");
        engine.ForegroundPalette = front;
        engine.BackgroundPalette = back;
        var frontColor = new XSharp.Graphics.Color(19, 93, 57, 255);
        var backColor = new XSharp.Graphics.Color(81, 43, 219, 255);
        front.Pixels[1] = frontColor;
        back.Pixels[1] = backColor;

        var menu = engine.Stage.CreateLayout("settings");
        menu.Active = true;
        using var original = new AnimationPalette("settings-private");
        Assert.IsType<InterfaceTileLayout>(menu.Tiles).PreparedPalette = original;
        var controller = StagePalette();
        menu.Attach(controller);
        TickPalette(controller);
        controller.Disable();
        var held = original.GetColor(1);
        var remaining = controller.Remaining;
        Assert.NotEqual(default, held);
        Assert.Equal(frontColor, front.GetColor(1));
        Assert.Equal(backColor, back.GetColor(1));
        var layouts = JsonSerializer.Serialize(engine.Stage.Capture());
        var palettes = LevelPaletteSnapshot.Read(LevelPaletteSnapshot.Capture(engine).Serialize());

        // A loading callback recreates the static grid and its base palette.
        // The stopped controller cannot supply the previous colors on a later tick.
        engine.Stage.Clear();
        var restoredMenu = engine.Stage.CreateLayout("settings");
        using var restored = new AnimationPalette("settings-private");
        Assert.IsType<InterfaceTileLayout>(restoredMenu.Tiles).PreparedPalette = restored;
        engine.Stage.Restore(JsonSerializer.Deserialize<Stage.Snapshot>(layouts)!);
        palettes.Apply(engine);

        Assert.Same(controller, Assert.Single(restoredMenu.Entities));
        Assert.False(controller.Enabled);
        Assert.Equal(remaining, controller.Remaining);
        Assert.Same(front, engine.ForegroundPalette);
        Assert.Same(back, engine.BackgroundPalette);
        Assert.Equal(frontColor, front.GetColor(1));
        Assert.Equal(backColor, back.GetColor(1));
        Assert.Equal(held, restored.GetColor(1));
    }

    [Fact]
    public void MenuOnlySnapshotKeepsSharedPrivateColorsAndDoesNotReplayAHeldWriter()
    {
        PrepareEventSpawning();
        Target().Origin = (3000, 200);
        engine.ForegroundPalette = engine.BackgroundPalette = null;
        var first = engine.Stage.CreateLayout("settings");
        var second = engine.Stage.CreateLayout("preview");
        first.Active = second.Active = true;
        using var shared = new AnimationPalette("shared");
        Assert.IsType<InterfaceTileLayout>(first.Tiles).PreparedPalette = shared;
        Assert.IsType<InterfaceTileLayout>(second.Tiles).PreparedPalette = shared;
        var held = StagePalette();
        held.AffectForeground = false;
        first.Attach(held);
        TickPalette(held);
        var later = new XSharp.Graphics.Color(9, 64, 193, 255);
        shared.Pixels[1] = later;
        var saved = LevelPaletteSnapshot.Capture(engine);
        Assert.NotNull(saved);
        Array.Clear(shared.Pixels);
        int revision = shared.LevelColorRevision;
        LevelPaletteSnapshot.Read(saved.Serialize()).Apply(engine);
        Assert.Equal(revision + 1, shared.LevelColorRevision);
        Assert.Equal(later, shared.GetColor(1));
        TickPalette(held);
        Assert.Equal(later, shared.GetColor(1));
    }

    [Fact]
    public void PrivateMenuPaletteCannotRestoreOverABorrowedGameplayBank()
    {
        using var front = new AnimationPalette("common");
        using var local = new AnimationPalette("common");
        engine.ForegroundPalette = front;
        var grid = Assert.IsType<InterfaceTileLayout>(engine.Stage.CreateLayout("options").Tiles);
        grid.PreparedPalette = local;
        var saved = LevelPaletteSnapshot.Capture(engine);
        var untouched = new XSharp.Graphics.Color(34, 17, 91, 255);
        front.Pixels[1] = untouched;
        grid.ResourceSource = InterfaceTileResources.GameplayForeground;
        Assert.Throws<InvalidDataException>(() => saved.Apply(engine));
        Assert.Equal(untouched, front.GetColor(1));
        Assert.Equal(0, front.LevelColorRevision);
    }

    [Fact]
    public void InvalidBackgroundInSnapshotLeavesTheForegroundUntouched()
    {
        using var front = new AnimationPalette("front");
        using var back = new AnimationPalette("back");
        engine.ForegroundPalette = front;
        engine.BackgroundPalette = back;
        var state = LevelPaletteSnapshot.Capture(engine);
        front.Pixels[0] = new(36, 42, 9, 255);
        foreach (var invalid in new[] { state.Background with { Colors = [0] },
            state.Background with { Name = "different" }, state.Background with { Count = -1 },
            state.Background with { Count = 257 } })
        {
            Assert.Throws<InvalidDataException>(() => (state with { Background = invalid }).Apply(engine));
            Assert.Equal(new XSharp.Graphics.Color(36, 42, 9, 255), front.Pixels[0]);
            Assert.Equal(0, front.LevelColorRevision);
        }
        Assert.Throws<InvalidDataException>(() => LevelPaletteSnapshot.Read("{}"));
        Assert.Throws<InvalidDataException>(() => LevelPaletteSnapshot.Read("["));
    }

    [Fact]
    public void RebindingTheSamePaletteReappliesTheHeldFrameWithoutAdvancingItsClock()
    {
        var player = Target();
        player.Origin = (2432, 4992);
        var palette = new AnimationPalette();
        engine.ForegroundPalette = palette;
        engine.BackgroundPalette = palette;
        var actor = StagePalette();
        TickPalette(actor);
        var animated = palette.GetColor(1);
        Assert.NotEqual(default, animated);
        palette.RestoreLevelColors(new XSharp.Graphics.Color[256], 128);
        Assert.NotEqual(animated, palette.GetColor(1));
        TickPalette(actor);
        Assert.Equal(animated, palette.GetColor(1));
        Assert.Equal(0, actor.AnimationFrame);
        Assert.Equal(5, actor.Remaining);
    }

    private PaletteAnimation StagePalette(bool livingPlayerRequired = false)
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new {
            ActivationBounds = new Box(0xA00, 0, 0x14C0 - 0xA00, 32767),
            PresenceBounds = new Box(0x5C0, 0, 0x1CE0 - 0x5C0, 32767),
            InitializeImmediately = true, AdvanceOnInitialization = true, RequireLivingPlayer = livingPlayerRequired,
            RetireBeforeLeftBoundary = true, Respawnable = false,
            Program = "stage-palette"
        }).Target;
        actor.Prepare(new PaletteAnimationData { Frames = [
            new() { Duration = 5, Colors = [1, 2, 3] }, new() { Duration = 5, Colors = [4, 5, 6] },
            new() { Duration = 5, Colors = [7, 8, 9] } ] });
        actor.Spawn(); actor.NotifySpawn(); actor.PostSpawn();
        return actor;
    }
    private void TickPalette(PaletteAnimation actor)
    {
        typeof(XSharp.Engine.BaseEngine).GetProperty(nameof(XSharp.Engine.BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        actor.PreThink(); actor.DoFrame(); actor.PostThink();
    }

    private PaletteAnimation HorizontalStepPalette(AnimationPalette palette)
    {
        engine.ForegroundPalette = engine.BackgroundPalette = palette;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new
        {
            Program = "horizontal-step", Origin = new Vector(2048, 1408),
            HorizontalOnly = true, HorizontalStep = 128, StartFrame = 0, Respawnable = false
        }).Target;
        actor.Prepare(new PaletteAnimationData
        {
            FirstColor = 1, LoopFrame = -1,
            Frames = [
                new() { Duration = 1, Colors = [0x001F] },
                new() { Duration = 1, Colors = [0x03E0] },
                new() { Duration = 1, Colors = [0x7C00] }
            ]
        });
        actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();
        return actor;
    }

    [Theory]
    [InlineData(2047.75)]
    [InlineData(2048.0)]
    [InlineData(2048.75)]
    public void HorizontalStepPaletteUsesWholePixelThresholdsAndNeverRewinds(double initialX)
    {
        var player = Target();
        player.Origin = (initialX, 1408);
        using var palette = new AnimationPalette("step");
        var actor = HorizontalStepPalette(palette);
        var initial = new XSharp.Graphics.Color(33, 55, 77, 255);
        var red = new XSharp.Graphics.Color(248, 0, 0, 255);
        var green = new XSharp.Graphics.Color(0, 248, 0, 255);
        palette.Pixels[1] = initial;

        void Advance(double x, XSharp.Graphics.Color expected, bool retired = false)
        {
            player.Origin = (x, 1408);
            actor.AdvanceSequence();
            Assert.Equal(expected, palette.GetColor(1));
            Assert.Equal(retired, actor.MarkedToRemove);
        }

        Advance(initialX, initial);
        Advance(2175.75, initial);
        Advance(2176, red);
        Advance(2176, red);
        Advance(2047, red);
        Advance(2303.75, red);
        actor.Disable();
        Advance(2304, red);
        actor.Enable();
        Advance(2304, green);
        Advance(2176, green);
        Advance(2431.75, green);
        Advance(2432, new XSharp.Graphics.Color(0, 0, 248, 255), retired: true);
    }

    [Theory]
    [InlineData(2049)]
    [InlineData(2432)]
    public void HorizontalStepPaletteRetiresWithoutWritingWhenAdmittedPastTheOrigin(int x)
    {
        Target().Origin = (x, 1408);
        using var palette = new AnimationPalette("step");
        var actor = HorizontalStepPalette(palette);
        var initial = new XSharp.Graphics.Color(33, 55, 77, 255);
        palette.Pixels[1] = initial;
        actor.AdvanceSequence();
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(initial, palette.GetColor(1));
    }

    [Fact]
    public void HorizontalStepPaletteWaitsWhileDisabledAndCatchesUpOneWritePerUpdate()
    {
        var player = Target();
        player.Origin = (2048, 1408);
        using var palette = new AnimationPalette("step");
        var actor = HorizontalStepPalette(palette);
        actor.AdvanceSequence();
        Assert.Equal(default, palette.GetColor(1));
        Assert.False(actor.MarkedToRemove);

        actor.Disable();
        player.Origin = (2560, 1408);
        for (int i = 0; i < 3; i++) actor.AdvanceSequence();
        Assert.Equal(default, palette.GetColor(1));
        Assert.False(actor.MarkedToRemove);
        actor.Enable();
        actor.AdvanceSequence();
        Assert.Equal(new XSharp.Graphics.Color(248, 0, 0, 255), palette.GetColor(1));
        Assert.False(actor.MarkedToRemove);
        actor.AdvanceSequence();
        Assert.Equal(new XSharp.Graphics.Color(0, 248, 0, 255), palette.GetColor(1));
        Assert.False(actor.MarkedToRemove);
        actor.AdvanceSequence();
        Assert.Equal(new XSharp.Graphics.Color(0, 0, 248, 255), palette.GetColor(1));
        Assert.True(actor.MarkedToRemove);
    }

    [Fact]
    public void DelayedPaletteStartsAtConfiguredPhaseAfterLivingPlayerUpdatesAndResets()
    {
        var player = Target();
        player.Origin = (128, 656);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new {
            Program = "sunset", InitialDelay = 2, StartFrame = 1
        }).Target;
        actor.Prepare(new PaletteAnimationData { LoopFrame = -1, Frames = [
            new() { Duration = 3, Colors = [1] }, new() { Duration = 1201, Colors = [2] }] });
        actor.Spawn(); actor.NotifySpawn(); actor.PostSpawn();
        TickPalette(actor);
        Assert.Equal(-1, actor.Remaining);
        player.Health = 0;
        TickPalette(actor);
        Assert.Equal(-1, actor.Remaining);
        player.Health = 8;
        TickPalette(actor);
        Assert.Equal(0, actor.Remaining);
        TickPalette(actor);
        Assert.Equal(1, actor.AnimationFrame);
        Assert.Equal(1201, actor.Remaining);
        actor.Reset();
        Assert.Equal(-2, actor.Remaining);
    }

    [Theory]
    [InlineData(false, true, false, false)]
    [InlineData(true, true, false, true)]
    [InlineData(false, false, true, true)]
    [InlineData(true, false, true, false)]
    [InlineData(false, false, false, true)]
    [InlineData(true, false, false, true)]
    public void X3Stage02PaletteRejectsIneligiblePlacementBeforeFirstWrite(bool owns, bool requires,
        bool excludes, bool accepted)
    {
        var stage = new LevelDefinition("stage", () => new MemoryStream());
        var manager = new CampaignGameManager("palette", [stage], stage.Id);
        typeof(XSharp.Engine.BaseEngine).GetProperty("GameManager")!.SetValue(engine, manager);
        if (owns) manager.Context.WeaponEnergy["triad_thunder"] = 0;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new
        {
            Program = "stage02", Respawnable = true, InitializeImmediately = true,
            RequiredWeapon = requires ? "triad_thunder" : "",
            ExcludedWeapon = excludes ? "triad_thunder" : ""
        }).Target;
        actor.Prepare(new PaletteAnimationData { Frames = [new() { Duration = 7, Colors = [1] }] });
        actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();
        Assert.Equal(!accepted, actor.MarkedToRemove);
        Assert.Equal(accepted, actor.Respawnable);
        Assert.False(actor.KilledOnOffscreen);
        if (accepted)
            TickPalette(actor);
        Assert.Equal(accepted ? 7 : 0, actor.Remaining);
    }

    [Theory]
    [InlineData(0x40, false, StageVariant.Automatic, true)]
    [InlineData(0x80, true, StageVariant.Automatic, false)]
    [InlineData(0x00, false, StageVariant.CatfishDefeated, true)]
    [InlineData(0x40, true, StageVariant.Original, false)]
    public void X3MoviePaletteUsesAcquisitionFlagsWithoutAPlayableController(
        byte flags, bool hostOwned, StageVariant variant, bool powered)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["level.json"]["stageId"] = 2;
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        var level = LevelDefinition.FromFile("02.xlevel", variant);
        var manager = new LevelTestGameManager(level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        if (hostOwned) manager.Context.WeaponEnergy[BaseEngine.TriadThunderWeaponId] = 0;
        manager.Context.WeaponEnergy["hyper_charge"] = 0;
        var ram = new byte[8192];
        ram[0x1FC0] = flags;
        var movie = DemoMovieTests.SavedMovie(2, "|..|............|", ram);
        engine.Demo.StartInputPlayback(movie);
        bool initial = engine.HasStageWeapon(BaseEngine.TriadThunderWeaponId);
        if (variant == StageVariant.Automatic) Assert.Equal(hostOwned, initial);
        // Install the same start as partial playback, with no registered weapon.
        var start = Assert.IsType<XSharp.Engine.Demos.BizHawkStart>(movie.BizHawk);
        typeof(XSharp.Engine.Demos.DemoController).GetProperty("ImportedStart",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(engine.Demo, start);
        engine.RestoreX3WeaponInventory(start.LowRam.Span, false);
        Assert.Empty(engine.UnlockedSpecialWeapons);
        Assert.True(engine.HasStageWeapon("hyper_charge"));
        Assert.Equal(powered, engine.HasStageWeapon(BaseEngine.TriadThunderWeaponId));
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        foreach (bool requires in new[] { false, true })
        {
            var actor = engine.Entities.Create<PaletteAnimation>(new
            {
                Program = requires ? "powered" : "unpowered", Respawnable = true,
                RequiredWeapon = requires ? BaseEngine.TriadThunderWeaponId : "",
                ExcludedWeapon = requires ? "" : BaseEngine.TriadThunderWeaponId
            }).Target;
            actor.Prepare(new PaletteAnimationData { Frames = [new() { Duration = 7, Colors = [1] }] });
            actor.Spawn();
            actor.NotifySpawn();
            actor.PostSpawn();
            Assert.Equal(requires != powered, actor.MarkedToRemove);
            Assert.Equal(requires == powered, actor.Respawnable);
        }
        engine.Demo.StopPlayback();
        Assert.Equal(initial, engine.HasStageWeapon(BaseEngine.TriadThunderWeaponId));
    }

    [Fact]
    public void PaletteOverlayBindsPackagedImageAtLoad()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(ScrollingOverlay).AssemblyQualifiedName!] =
            new(typeof(ScrollingOverlay)) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "env_scrolling_overlay",
            Properties = new { Image = "animations/scenery.json", StartDelay = 8, ScrollStep = -3 }
        }));
        fixture["animations/scenery.json"] = JsonSerializer.SerializeToNode(new
            { width = 2, height = 2, indices = new byte[] { 0, 1, 2, 3 } })!;
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var overlay = Assert.Single(engine.Entities.OfType<ScrollingOverlay>());
        Assert.Equal("animations/scenery.json", overlay.Image);
        Assert.Equal(8, overlay.StartDelay);
        Assert.Equal(-3, overlay.ScrollStep);
    }

    [Theory]
    [InlineData("shotgun_ice", false)]
    [InlineData("shotgun_ice", true)]
    [InlineData("storm_tornado", false)]
    [InlineData("storm_tornado", true)]
    public void X1PaletteChoosesPreparedVariantAtSpawnEvenWithNoRemainingEnergy(string id, bool owns)
    {
        var stage = new LevelDefinition("stage", () => new MemoryStream());
        var manager = new CampaignGameManager("palette", [stage], stage.Id);
        typeof(XSharp.Engine.BaseEngine).GetProperty("GameManager")!.SetValue(engine, manager);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "env_palette_animation",
            Properties = new { Program = "animations/base.json", AlternateProgram = "animations/alt.json",
                AlternateWeapon = id, InitializeImmediately = true, origin = new { x = 100, y = 100 } }
        }));
        foreach (var (path, duration) in new[] { ("base", 5), ("alt", 9) })
            fixture[$"animations/{path}.json"] = JsonSerializer.SerializeToNode(new PaletteAnimationData
            {
                Frames = [new() { Duration = duration, Colors = [1] }]
            })!;
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var actor = Assert.Single(engine.Entities.OfType<PaletteAnimation>());
        if (owns) manager.Context.WeaponEnergy[id] = 0;
        actor.NotifySpawn();
        actor.PostSpawn();
        TickPalette(actor);
        Assert.Equal(owns ? 9 : 5, actor.Remaining);
        Assert.Equal("animations/base.json", actor.Program);
        manager.Context.WeaponEnergy.Clear();
        TickPalette(actor);
        Assert.Equal(owns ? 9 : 5, actor.Remaining);
    }

    [Fact]
    public void X1PaletteUsesPlayerXWithoutCameraOrHeightAndChecksLifeBeforeRearming()
    {
        var player = Target();
        var actor = StagePalette(true);
        actor.PresenceBounds = Box.EMPTY_BOX;
        actor.HorizontalOnly = true;
        actor.AdvanceOnInitialization = false;
        actor.ActivationBounds = new Box(3952, 0, 1104, 32767);
        engine.Camera.SetOrigin(3900, 128, false);
        player.Origin = (3952, -1);
        TickPalette(actor);
        Assert.Equal(5, actor.Remaining);
        TickPalette(actor);
        Assert.Equal(4, actor.Remaining);
        Assert.False(actor.MarkedToRemove);
        engine.Camera.SetOrigin(4600, 128, false);
        player.Origin = (5056, 128);
        TickPalette(actor);
        Assert.Equal(4, actor.Remaining);
        player.Origin = (5055, 128);
        TickPalette(actor);
        Assert.Equal(3, actor.Remaining);
        player.Health = 0;
        player.Origin = (3951, 128);
        TickPalette(actor);
        Assert.False(actor.MarkedToRemove);
        player.Health = 1;
        TickPalette(actor);
        Assert.True(actor.KilledOnOffscreen);
    }

    [Fact]
    public void StagePaletteInitializesOutsideTheActiveBandAndPreservesItsCountdownUntilEntry()
    {
        var player = Target(); player.Origin = (2432, 4992);
        var actor = StagePalette(); TickPalette(actor);
        Assert.Equal(5, actor.Remaining);
        for (int i = 0; i < 9; i++) TickPalette(actor);
        Assert.Equal(5, actor.Remaining); Assert.Equal(0, actor.AnimationFrame);
        player.Origin = (0xA00, 4992); TickPalette(actor);
        Assert.Equal(4, actor.Remaining);
        for (int i = 0; i < 4; i++) TickPalette(actor);
        Assert.Equal(1, actor.AnimationFrame); Assert.Equal(5, actor.Remaining);
        player.Origin = (0x14C0, 4992); TickPalette(actor);
        Assert.Equal(5, actor.Remaining); Assert.False(actor.MarkedToRemove);
    }

    [Theory]
    [InlineData(false, 3)] [InlineData(true, 5)]
    public void StagePaletteCanAdvanceOnItsInitializationUpdateWithoutTheSmall33HealthGate(bool requireHealth, int remaining)
    {
        var player = Target(); player.Origin = (3000, 4992); player.Health = 0;
        var actor = StagePalette(requireHealth); TickPalette(actor); TickPalette(actor);
        Assert.Equal(remaining, actor.Remaining);
        Assert.Equal(0, actor.AnimationFrame);
    }

    [Theory]
    [InlineData(1471, true, true)] [InlineData(1472, false, false)] [InlineData(7391, false, false)] [InlineData(7392, true, false)]
    public void StagePaletteRetiresAtItsSeparateHalfOpenPresenceBounds(int x, bool retired, bool rearmed)
    {
        var player = Target(); player.Origin = (2432, 4992);
        var actor = StagePalette(); TickPalette(actor);
        player.Origin = (x, 4992); TickPalette(actor);
        Assert.Equal(retired, actor.MarkedToRemove);
        Assert.Equal(rearmed, actor.KilledOnOffscreen);
        Assert.False(actor.Respawnable);
    }
}
