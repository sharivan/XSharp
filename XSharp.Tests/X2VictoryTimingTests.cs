using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, CampaignContext Context, SoundChannel Cue) SignalX2Victory(
        ushort stage, byte variant = 0, bool repeat = false, bool airborne = false, byte[]? ram = null)
    {
        // A short host animation must not shorten the native hold.
        foreach (string name in new[] { "Victory", "PreTeleporting" })
            engine.GetSpriteSheetByName("X").AddFrameSquence(name)
                .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4);
        var (player, boss) = PrepareX2VictoryRoom(stage);
        var manager = new CampaignGameManager("victory", [new LevelDefinition("stage", () => new MemoryStream())], "stage")
            { SourceGame = OriginalGame.X2 };
        manager.Context.NativeStageVariant = variant;
        if (repeat) manager.RecordMaverickDefeat(OriginalGame.X2, stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        var channels = (List<SoundChannel>)typeof(BaseEngine)
            .GetField("soundChannels", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        if (ram != null)
        {
            var start = DemoMovieTests.SavedMovie((byte)stage, "|..|............|", ram, cx4Game: OriginalGame.X2).BizHawk!;
            typeof(DemoController).GetProperty(nameof(DemoController.ImportedStart),
                BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine.Demo, start);
        }
        player.Visible = true;
        player.Origin = (engine.Camera.Left.Floor() + 127, player.Origin.Y);
        if (airborne)
        {
            player.Origin -= new Vector(0, 24);
            player.Fall();
            player.Static = true;
        }
        engine.Camera.Top = player.Origin.Y.Floor() - 140;
        boss.Visit();
        if (stage is >= 1 and <= 8) Assert.Contains((int)stage, manager.Context.DefeatedMavericks[OriginalGame.X2]);
        return (player, manager.Context, channels[3]);
    }

    [Theory]
    [InlineData(0, 0, 0, 0, false, 36, 36, 44)]
    [InlineData(8, 0, 0, 0, false, 300, 358, 366)]
    [InlineData(8, 0, 0, 0, true, 36, 36, 44)]
    [InlineData(7, 5, 5, 5, false, 36, 36, 44)]
    [InlineData(6, 5, 0, 0, false, 36, 94, 102)]
    [InlineData(5, 0, 5, 0, false, 300, 358, 366)]
    [InlineData(4, 0, 0, 5, false, 300, 300, 308)]
    [InlineData(9, 0, 0, 0, false, 300, 358, 366)]
    [InlineData(10, 0, 0, 0, false, 300, 358, 366)]
    [InlineData(11, 5, 5, 5, false, 36, 36, 44)]
    public void X2VictoryChecksSetupCueAndPoseOnTheirOwnVisits(ushort stage, byte seed, byte command, byte expiry,
        bool repeat, int endWait, int depart, int rise)
    {
        var (player, context, cue) = SignalX2Victory(stage, seed, repeat);
        var sounds = new List<(int Visit, byte Command)>();
        int visit = 0;
        engine.NativeSoundRequested += request =>
        {
            if (request.Game == OriginalGame.X2 && request.Command is 0x1D or 0x11)
                sounds.Add((visit, (byte)request.Command));
        };
        Assert.Null(engine.DelayedAction);
        Assert.Equal(0L, cue.PlaybackRevision);
        var start = player.Origin;
        for (int t = 1; t <= rise + 20; t++)
        {
            visit = t;
            if (t == 4) context.NativeStageVariant = command;
            if (t == endWait) context.NativeStageVariant = expiry;
            player.Tick(Keys.JUMP | Keys.RIGHT, animate: true);
            Assert.Equal(t >= 4 && stage != 0 && command != 5 && !repeat ? 1L : 0L, cue.PlaybackRevision);
            Assert.Equal(480 - t, player.VictoryTimer);
            Assert.True(player.StageExitActive && player.InputLocked && player.Invincible);
            Assert.Equal(t >= endWait && t < depart, player.VictoryPosing);
            Assert.Equal(t >= depart && t < rise, player.State == PlayerState.PRE_TELEPORTING);
            Assert.Equal(t >= rise, player.Teleporting);
            Assert.Equal(start - new Vector(0, FixedSingle.FromSubpixels(2726 * System.Math.Max(0, t - rise))),
                player.Origin);
            Assert.Equal(t < 2 ? Vector.NULL_VECTOR : t < rise
                ? new Vector(FixedSingle.FromSubpixels(376), 0)
                : new Vector(0, FixedSingle.FromSubpixels(-2726)), player.ControllerVelocity);
            Assert.Equal(t < rise + 20, player.Visible);
            Assert.False(engine.FadingControl.Fading);
        }
        Assert.Equal(depart > endWait
            ? new[] { (endWait + 9, (byte)0x1D), (rise, (byte)0x11) }
            : new[] { (rise, (byte)0x11) }, sounds);
        var outside = player.Origin;
        player.Tick(Keys.NONE);
        Assert.True(engine.FadingControl.Fading);
        player.Tick(Keys.NONE);
        Assert.Equal(outside, player.Origin);
    }

    [Theory]
    [InlineData(0, 1, 0, 0, true)] // Imported states retain the actual gate, even when altered.
    [InlineData(0, 1, 0, 1, false)]
    [InlineData(8, 0, 0, 0, false)]
    [InlineData(8, 1, 0, 0, true)]
    [InlineData(8, 1, 0, 1, false)]
    [InlineData(8, 1, 5, 0, false)]
    [InlineData(9, 1, 0, 1, true)]
    [InlineData(11, 0, 0, 0, false)]
    public void X2VictoryUsesTheImportedStageFlags(ushort stage, byte admitted, byte variant, byte bypass, bool pose)
    {
        var ram = new byte[8192];
        ram[0x1F39] = admitted;
        ram[0x1FAE] = variant;
        ram[0x1FD4] = bypass;
        var (player, _, cue) = SignalX2Victory(stage, ram: ram);
        for (int t = 0; t < 44; t++) player.Tick(Keys.NONE);
        Assert.Equal(!pose, player.Teleporting);
        Assert.Equal(pose ? 1L : 0L, cue.PlaybackRevision);
    }

    [Theory]
    [InlineData(-65, 0, false)]
    [InlineData(-64, 0, true)]
    [InlineData(319, 0, true)]
    [InlineData(320, 0, false)]
    [InlineData(0, -65, false)]
    [InlineData(0, -64, true)]
    [InlineData(0, 287, true)]
    [InlineData(0, 288, false)]
    public void X2VictoryComparesTheViewportAfterMoving(int x, int y, bool visible)
    {
        var (player, _, _) = SignalX2Victory(8, 5);
        for (int t = 0; t < 44; t++) player.Tick(Keys.NONE);
        var end = new Vector(engine.Camera.Left.Floor() + x + FixedSingle.FromSubpixels(255),
            engine.Camera.Top.Floor() + y + FixedSingle.FromSubpixels(255));
        player.Origin = end + (0, FixedSingle.FromSubpixels(2726));
        player.Tick(Keys.NONE);
        Assert.Equal(end, player.Origin);
        Assert.Equal(visible, player.Visible);
        player.Tick(Keys.NONE);
        Assert.Equal(!visible, engine.FadingControl.Fading);
    }

    [Fact]
    public void X2VictoryBodyStaysOnTheFirstStandCellAndRebindsAtTheOldMarkers()
    {
        var (player, _, _) = SignalX2Victory(8);
        engine.PlayerProfile = PlayerProfile.X2;
        for (int t = 1; t <= 370; t++)
        {
            player.Tick(Keys.NONE, animate: true);
            if (t < 3) continue;
            Player.X2SceneImage pose = t switch
            {
                < 300 => new(0, 80),
                < 308 => new(80, (byte)(308 - t)),
                308 => new(80, 1, true),
                < 357 => new(80, (byte)(357 - t), t == 309),
                357 => new(80, 32, true),
                < 363 => new((byte)(62 + t - 358), 1),
                < 365 => new(61, (byte)(365 - t)),
                365 => new(61, 255, true),
                _ => new(60, 254)
            };
            Assert.Equal(pose, player.X2ScenePresentation);
            Assert.Equal(pose.Image, player.X2TransferImage);
        }
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(17, true)]
    [InlineData(39, true)]
    [InlineData(40, true)]
    [InlineData(0, false)]
    public void X2VictoryCrystalUsesFirstFreeSmallSlotWithoutSuppressingSound(int busy, bool atlas)
    {
        var (player, _, _) = SignalX2Victory(8);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UseOriginalObjectSlots = true;
        if (busy == 17) player.Origin += new Vector(2, 0);
        T Field<T>(string name) => (T)typeof(BaseEngine)
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(SnesObjectPoolController), typeof(X2CapsuleCrystalEffect) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        if (atlas)
        {
            var sheets = Field<List<SpriteSheet>>("spriteSheets");
            Field<Dictionary<string, int>>("spriteSheetsByName")[X2CapsulePresentation.CrystalKey] = sheets.Count;
            var sheet = new Sheet();
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < 4; ++i)
                sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX);
            sheets.Add(sheet);
        }
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        for (int i = 0; i < 40; ++i)
        {
            int address = 0x1818 + i * 32;
            if (i < busy) ram[address] = 1;
            ram[address + 4] = 154;
            ram[address + 7] = 131;
        }
        pool.ImportInitialState(ram);
        int cues = 0;
        engine.NativeSoundRequested += request => { if (request.Command == 0x1D) ++cues; };
        for (int t = 1; t <= 308; ++t) player.Tick(Keys.NONE, animate: true);
        Assert.Empty(engine.Entities.OfType<X2CapsuleCrystalEffect>());
        Assert.Equal(0, cues);
        player.Origin = player.Origin.RoundToFloor() + (FixedSingle.FromSubpixels(186), FixedSingle.FromSubpixels(11));
        player.Tick(Keys.NONE, animate: true);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(1, cues);
        if (busy == 40 || !atlas)
        {
            Assert.Empty(engine.Entities.OfType<X2CapsuleCrystalEffect>());
            Assert.Equal(40 - busy, pool.FreeCount);
            return;
        }
        var crystal = Assert.Single(engine.Entities.OfType<X2CapsuleCrystalEffect>());
        Assert.True(pool.TryGetOwnedSlot(crystal.Index, out var slot));
        Assert.Equal(0x1818 + busy * 32, slot.Address);
        crystal.CreateResources();
        crystal.NotifySpawn();
        crystal.PostSpawn();
        Assert.Equal(player.Origin.RoundToFloor() + (FixedSingle.FromSubpixels(154), FixedSingle.FromSubpixels(131)),
            crystal.Origin);
        Assert.Equal(busy == 17 ? Direction.LEFT : Direction.RIGHT, player.Direction);
        Assert.Equal(player.Direction, crystal.Direction);
        Assert.Equal(player.Layer, crystal.Layer);
        Assert.Equal(39 - busy, pool.FreeCount);
        Assert.False(crystal.Visible);
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int age = 1; age <= 9; ++age)
        {
            frame.SetValue(engine, engine.FrameCounter + 1);
            crystal.PreThink();
            crystal.DoFrame();
            crystal.PostThink();
            Assert.Equal(age < 9, crystal.Visible);
            Assert.Equal(age == 9, crystal.MarkedToRemove);
            Assert.Equal(age == 9 ? 40 - busy : 39 - busy, pool.FreeCount);
        }
        Assert.Equal(154, pool.VacantRecord(busy)[4]);
        Assert.Equal(131, pool.VacantRecord(busy)[7]);
    }

    [Fact]
    public void X2VictoryDoesNotAwardTheStageIfThePlayerDiedBeforeTheRoomSignal()
    {
        var (player, boss) = PrepareX2VictoryRoom(8);
        var manager = new CampaignGameManager("victory", [new LevelDefinition("stage", () => new MemoryStream())], "stage")
            { SourceGame = OriginalGame.X2 };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        player.Die();
        Assert.Equal(0, player.Health);
        boss.Visit();
        Assert.False(player.StageExitActive);
        Assert.Equal(0, player.VictoryTimer);
        Assert.Null(engine.DelayedAction);
        Assert.False(manager.Context.DefeatedMavericks.TryGetValue(OriginalGame.X2, out var cleared) && cleared.Contains(8));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(308)]
    [InlineData(365)]
    [InlineData(367)]
    public void X2VictoryPauseDoesNotConsumeATimerMarkerOrDisplacement(int stop)
    {
        var (player, _, cue) = SignalX2Victory(8);
        for (int t = 0; t < stop; ++t) player.Tick(Keys.NONE, animate: true);
        var original = (player.VictoryTimer, player.Origin, player.X2ScenePresentation, cue.PlaybackRevision);
        var sounds = new List<byte>();
        engine.NativeSoundRequested += request => sounds.Add(request.Command);
        Set("paused", true);
        for (int t = 0; t < 6; ++t) player.Tick(Keys.NONE, animate: true);
        Assert.Equal(original, (player.VictoryTimer, player.Origin, player.X2ScenePresentation, cue.PlaybackRevision));
        Assert.Empty(sounds);
        Set("paused", false);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(original.VictoryTimer - 1, player.VictoryTimer);
        if (stop == 3) Assert.Equal(1L, cue.PlaybackRevision);
        if (stop == 308) Assert.Equal(0x1D, Assert.Single(sounds));
        if (stop == 365) Assert.Equal(0x11, Assert.Single(sounds));
        if (stop == 367) Assert.Equal(original.Origin.Y - FixedSingle.FromSubpixels(2726), player.Origin.Y);
    }

    [Fact]
    public void X2VictoryDeadlineCanExpireWithoutLanding()
    {
        var (player, _, cue) = SignalX2Victory(8, airborne: true);
        var start = player.Origin;
        for (int t = 0; t < 479; t++) player.Tick(Keys.NONE);
        Assert.Equal(1, player.VictoryTimer);
        player.Static = false;
        player.Tick(Keys.NONE);
        Assert.Equal(0, player.VictoryTimer);
        Assert.Equal(start, player.Origin);
        Assert.False(engine.FadingControl.Fading || player.TeleportSequenceActive);
        player.Tick(Keys.NONE);
        Assert.True(engine.FadingControl.Fading);
        Assert.Equal(0L, cue.PlaybackRevision);
    }
}
