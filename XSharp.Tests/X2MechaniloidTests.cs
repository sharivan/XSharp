using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Gameplay.X2;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Sound;
using XSharp.Util;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using Phase = XSharp.Bosses.X2.MechaniloidControl.Phase;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2MechaniloidRegistersOnlyTheStageZeroCameraEvent()
    {
        var level = PalettePackage("X2", 0);
        var spawn = Assert.Single(level.Entries["events/native.json"].EnumerateArray(),
            e => e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x0E);
        Assert.Equal((7296, 864, 0), (spawn.GetProperty("x").GetInt32(), spawn.GetProperty("y").GetInt32(),
            spawn.GetProperty("subtype").GetInt32()));
        engine.Content.RegisterModule(new X2BossesModule());
        var target = engine.Content.GetDefaultActorType(OriginalGame.X2, 0x0E);
        Assert.NotNull(target);
        Assert.True(typeof(Boss).IsAssignableFrom(target));
        Set("<CurrentStage>k__BackingField", (ushort)1);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x0E, engine, 0, (7296, 864), out var other));
        Assert.Null(other);
        Set("<CurrentStage>k__BackingField", (ushort)0);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x0E, engine, 2, (7296, 864), out var child));
        Assert.Null(child);
    }

    private sealed class MechaniloidProbe(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex => column;
    }

    private Mechaniloid PrepareMechaniloid(bool limited)
    {
        PrepareFortressArt(false);
        Mock.Get(engine).Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new RoomObjectSheet());
        PrepareX2EncounterPlayer();
        PrepareEventSpawning();
        PrepareEnemyExplosion();
        Set("cameraConstraints", new List<Vector>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareFacingSprite<BossDefeatExplosion>("Explosion", "Explosion", 22);
        foreach (var type in EntityAssetDependencies.For(typeof(MechaniloidPart)).Append(typeof(Smoke)))
        {
            if (type == typeof(MechaniloidPart)) continue;
            Get<HashSet<Type>>("preparedEntityAssets").Add(type);
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        }
        engine.CallPrecacheAction<Mechaniloid>();
        engine.UseOriginalObjectSlots = limited;
        var room = new Box(6688, 768, 960, 752);
        var level = X2EncounterTerrain("00", room);
        var door = Assert.Single(level.Entries["entities/entities.json"].EnumerateArray(),
            e => e.GetProperty("ClassName").GetString() == "boss_door").GetProperty("Properties");
        Assert.False(door.GetProperty("secondDoor").GetBoolean());
        Assert.True(door.GetProperty("FinalSound").GetBoolean());
        engine.CameraConstraintsBox = room;
        engine.Camera.LeftTop = (7168, 1000);
        var player = NewX2EncounterPlayer();
        player.Origin = (7220, 1200);
        player.NoClip = true;
        player.InputLocked = player.Invincible = false;
        engine.Content.RegisterModule(new X2BossesModule());
        var marker = level.Entries["events/native.json"][72];
        var location = new Vector(marker.GetProperty("x").GetInt32(), marker.GetProperty("y").GetInt32());
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, marker.GetProperty("id").GetUInt16(),
            engine, marker.GetProperty("subtype").GetUInt16(), location, out var actor));
        var boss = Assert.IsType<Mechaniloid>(actor);
        Assert.True(boss.SpawnOnNear && boss.SpawnOnCameraColumn);
        Assert.False(boss.Alive);
        engine.CompleteGameplaySpawns();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (7168, 0);
        scanner.OnCameraUpdated();
        Assert.False(boss.Alive || boss.Spawning);
        engine.Camera.LeftTop = (7168, 592);
        scanner.OnCameraUpdated();
        Assert.False(boss.Alive || boss.Spawning);
        engine.Camera.LeftTop = (7168, 593);
        scanner.OnCameraUpdated();
        engine.Camera.LeftTop = (7168, 1000);
        engine.CompleteGameplaySpawns();
        Assert.True(boss.Alive);
        return boss;
    }

    [Fact]
    public void X2MechaniloidAdmitsPartsOnceAfterTemporaryActorPressure()
    {
        using var graphics = new StageGraphics(engine);
        var boss = PrepareMechaniloid(true);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0D18, 64, 15).Pool;
        for (int i = 0; i < 5; i++) Assert.True(pool.TryAllocate(9000 + i, out _));
        VisitMechaniloid(boss, 46 + 40);
        Assert.False(boss.BackgroundVisible);
        pool.Release(9000, Vector.NULL_VECTOR);
        VisitMechaniloid(boss, 350);
        Assert.Equal(Phase.Battle, boss.Control.State);
        Assert.False(engine.Player.InputLocked);
        var parts = engine.Entities.OfType<MechaniloidPart>().Where(x => x.Alive && !x.MarkedToRemove).ToArray();
        Assert.Equal(26, parts.Length);
        Assert.Equal(26, parts.Select(x => x.NativeSlot).Distinct().Count());
        boss.Kill();
        Assert.DoesNotContain(parts, x => x.Alive && !x.MarkedToRemove);
    }

    [Fact]
    public void X2MechaniloidLoadsTheShellRowAndOnlyAddsLightInsideTheDefeatWindow()
    {
        using var graphics = new StageGraphics(engine);
        var boss = PrepareMechaniloid(false);
        LoadStageGraphics(engine.CurrentLevelPackage, new LevelResourceState(2, 2, 4));
        var expected = new Color[256];
        engine.BackgroundPalette.CopyColors(expected);
        VisitMechaniloid(boss, 46 + 344);
        Assert.Equal(Phase.Battle, boss.Control.State);
        var actual = new Color[256];
        engine.BackgroundPalette.CopyColors(actual);
        Assert.Equal(new Color(72, 40, 56, 255), actual[81]);
        Assert.Equal(expected[..80], actual[..80]);
        Assert.Equal(expected[96..], actual[96..]);
        Assert.False(engine.ConfigureX2WorldColor());
        new MechaniloidProbe(4) { Alive = true }.Hurt(boss, 9);
        Assert.True(boss.Control.Defeated);
        VisitMechaniloid(boss, 352);
        Assert.True(engine.ConfigureX2WorldColor());
        var frame = Get<SnesWindowColorFrame>("snesColor");
        int black = unchecked((int)0xFF000000);
        Assert.Equal((2, 2, 2), ((int)frame.Red, (int)frame.Green, (int)frame.Blue));
        foreach (var layer in new[] { SnesColorLayer.Bg1, SnesColorLayer.Bg2, SnesColorLayer.ObjectHigh,
            SnesColorLayer.ObjectLow, SnesColorLayer.Backdrop })
        {
            int[] pixels = Enumerable.Repeat(black, 256 * 224).ToArray();
            frame.Apply(pixels, 256, 224, layer);
            foreach (int y in new[] { 0, 112, 223 })
                for (int x = 0; x < 256; x++)
                    Assert.Equal(layer != SnesColorLayer.ObjectLow && x == boss.Control.WindowCenter
                        ? black | 0x101010 : black, pixels[y * 256 + x]);
        }
        VisitMechaniloid(boss, 36);
        Assert.False(boss.BackgroundVisible);
        Assert.True(engine.ConfigureX2WorldColor());
        Assert.Equal(Phase.Scatter, boss.Control.State);
        Assert.Equal(10, boss.Control.Pose);
        Assert.True(boss.Origin.Y < engine.Camera.Top);
        VisitMechaniloid(boss, 145);
        Assert.False(engine.ConfigureX2WorldColor());
        Assert.InRange(boss.Origin.Y.Floor(), engine.Camera.Top.Floor() - 32, 1456);
        for (int i = 0; i < 260 && !engine.Player.StageExitActive; i++) VisitMechaniloid(boss);
        Assert.True(engine.Player.X2VictoryActive);
        Assert.Equal(480, engine.Player.VictoryTimer);
        Assert.True(engine.Player.X2VictoryBypass);

        var scroll = engine.Camera.EventScroll.Y;
        var advance = typeof(Player).GetMethod("AdvanceX2Victory",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        advance.Invoke(engine.Player, null);
        advance.Invoke(engine.Player, null);
        Assert.Equal(scroll, engine.CameraConstraintsBox.Top);
        Assert.Equal(engine.Camera.Height, engine.CameraConstraintsBox.Height);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void X2MechaniloidLetsTheHatchFallFinishBeforeTheFirstPieces(bool limited, bool attached)
    {
        using var graphics = new StageGraphics(engine);
        var boss = PrepareMechaniloid(limited);
        if (attached) engine.X2ObjectGraphicsTask = new X2ObjectGraphicsLoader();
        var player = Assert.IsType<LadderGapPhysicsTests.Probe>(engine.Player);
        FallAtX2Encounter(player, (7304, FixedSingle.FromSubpixels(811 * 256 + 192)), Direction.RIGHT);
        engine.Camera.LeftTop = (7168, 767);
        VisitMechaniloid(boss);
        Assert.True(player.InputLocked);
        int landing = -1, assembled = -1;
        for (int t = 1; t <= 82; t++)
        {
            player.Tick(Keys.NONE);
            engine.Camera.LeftTop = (7176, System.Math.Max(768, player.Origin.Y.Floor() - 128));
            VisitMechaniloid(boss);
            if (t == 45) Assert.Equal((Phase.Loading, 1), (boss.Control.State, boss.Control.Timer));
            if (t == 46) Assert.Equal((Phase.Wait, 33, 7424), (boss.Control.State, boss.Control.Timer, boss.Control.X));
            if (landing < 0 && player.Landed) landing = t;
            if (assembled < 0 && boss.BackgroundVisible) assembled = t;
            if (t <= 80)
            {
                Assert.False(boss.Visible, $"Boss visible on fall visit {t} while X is at {player.Origin}.");
                Assert.False(boss.HealthHUD.Visible);
            }
        }
        // The first $1E visit initializes, so the 811.75 entry reaches
        // the floor on visit 77 ($08:C61A). Preloaded art is unchanged.
        Assert.Equal((77, 81), (landing, assembled));
        Assert.Equal((7304, 1183), (player.Origin.X.Floor(), player.Origin.Y.Floor()));
        Assert.True(player.Landed && player.InputLocked && boss.Visible);
    }

    [Theory]
    [InlineData(2, 6)]
    [InlineData(41, 45)]
    [InlineData(42, 46)]
    [InlineData(43, 47)]
    [InlineData(44, 48)]
    public void X2MechaniloidPollsSlotOneBeforeItsVisitAndSamplesXAfterRelease(int groups, int admission)
    {
        using var graphics = new StageGraphics(engine);
        var boss = PrepareMechaniloid(true);
        var loader = new X2ObjectGraphicsLoader();
        engine.X2ObjectGraphicsTask = loader;
        List<(int Stage, int Set, bool Palette)> requests = [];
        engine.X2ObjectGraphicsRequested += (stage, set) => requests.Add((stage, set, false));
        engine.X2StagePaletteRequested += (stage, set) => requests.Add((stage, set, true));
        var player = engine.Player;
        loader.Request(0, 1); // An older stage request must be replaced on admission.
        player.InputLocked = true;
        VisitMechaniloid(boss);
        Assert.Empty(requests);
        player.InputLocked = false;
        VisitMechaniloid(boss);

        // Synthetic literal groups with a display post at each $8186 poll.
        // After $F5 clears, slot one still owns the $FF marker, a short
        // upload and the final yield. The owner runs before both tasks.
        var job = new X2ObjectGraphicsJob(new(5, 0x1000, 0, 0x48), new(0x018000, (ushort)(groups * 8)),
            new byte[groups * 9], new byte[] { 255, 1, 128 }, default);
        for (int visit = 1; visit <= admission; visit++)
        {
            Assert.True(engine.X2ObjectGraphicsBusy);
            if (!loader.DisplaySignalPending) loader.PostDisplaySignal();
            loader.VisitPrepared([job], 0);
            loader.DispatchDecoder();
            while (loader.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            {
                if (loader.DecoderBoundary == X2GraphicsDispatchBoundary.ReadSignal) loader.PostDisplaySignal();
                loader.AdvanceDecoder();
            }
            Assert.Equal(visit <= groups, loader.DecoderBusy);
            Assert.Equal(visit < admission, engine.X2ObjectGraphicsBusy);
            Assert.Equal(Phase.Loading, boss.Control.State);
            player.Origin += (1, 0);
            VisitMechaniloid(boss);
            if (visit < admission)
            {
                Assert.True(player.InputLocked && player.Invincible);
                Assert.False(boss.Visible || boss.HealthHUD.Visible);
            }
        }
        Assert.Equal((Phase.Wait, 33, player.Origin.X.Floor() + 120, 688),
            (boss.Control.State, boss.Control.Timer, boss.Control.X, boss.Control.Y));

        Assert.Equal([(0, 0x0A, false), (0, 5, true)], requests);
        Assert.Equal((0, 0x0A), (loader.Stage, loader.LoadSet));

        // A later request cannot stop the 33-visit counter in mode four.
        loader.Request(0, 1);
        VisitMechaniloid(boss, 32);
        Assert.Equal((Phase.Wait, 1), (boss.Control.State, boss.Control.Timer));
        VisitMechaniloid(boss);
        Assert.Equal(Phase.Assemble, boss.Control.State);
    }

    [Fact]
    public void X2MechaniloidKeepsTheFarArmAboveTheOpaqueLowTerrain()
    {
        using var graphics = new StageGraphics(engine);
        var boss = PrepareMechaniloid(false);
        for (int t = 0; t < 480 && boss.Control.State != Phase.Battle; t++) VisitMechaniloid(boss);
        var parts = engine.Entities.OfType<MechaniloidPart>().Where(p => p.Ordinal < 20)
            .OrderBy(p => p.Ordinal).ToArray();
        Assert.Equal(20, parts.Length);
        Assert.All(parts[13..18], p => Assert.Equal(0, p.ObjectPlane));
        VisitMechaniloid(boss);
        Assert.All(parts[13..18], p =>
        {
            Assert.True(p.Visible && p.Origin.X < boss.Origin.X);
            Assert.Equal(-1, p.ObjectPlane);
            Assert.False(p.BehindLowTiles);
        });
        Assert.All(parts[8..13], p => Assert.Equal(0, p.ObjectPlane));
        Assert.Equal(new[] { BaseEngine.LowerPass.Bg2Low, BaseEngine.LowerPass.Obj0, BaseEngine.LowerPass.Bg1Low,
                BaseEngine.LowerPass.Obj1, BaseEngine.LowerPass.Bg2High },
            BaseEngine.LowerPasses(boss.UpperBackgroundOverTerrain).ToArray());
        Assert.Equal(new[] { BaseEngine.LowerPass.Obj0, BaseEngine.LowerPass.Obj1, BaseEngine.LowerPass.Maps },
            BaseEngine.LowerPasses(false).ToArray());
        var mock = Mock.Get(engine);
        mock.Invocations.Clear();
        engine.DrawWorldActors(-1);
        var far = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        Assert.Equal(parts.Count(p => p.ObjectPlane == -1), far.Length);
        Assert.Equal(5, parts[13..18].Count(p => p.ObjectPlane == -1));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2MechaniloidOrdersTheHandPinsAndLinksByLiveQueueAndSlot(bool limited)
    {
        using var graphics = new StageGraphics(engine);
        var boss = PrepareMechaniloid(limited);
        VisitMechaniloid(boss, 46 + 37);
        var parts = engine.Entities.OfType<MechaniloidPart>().Where(p => p.Ordinal <= 20)
            .OrderBy(p => p.Ordinal).ToArray();
        Assert.Equal(21, parts.Length);

        // Reverse the renderer list to read the frontmost sprite first. The first OAM submission wins
        // a tie. The managed boss is the head target, represented here by -1.
        int[] FrontToBack(int layer) => engine.GetSprites(layer).Reverse()
            .Where(s => s == boss || s is MechaniloidPart { Ordinal: <= 20, Alive: true, MarkedToRemove: false })
            .Select(s => s is MechaniloidPart p ? p.Ordinal : -1).ToArray();

        Assert.Equal<byte?>(6, boss.ReleasedQueue);
        Assert.Equal<byte?>(4, parts[20].ReleasedQueue);
        Assert.Equal<byte?>(2, parts[20].OriginalObjectPriority);
        Assert.Equal(new[] { 13, 8, 0, 14, 15, 16, 17, 9, 10, 11, 12, 1, 2, 3,
            4, 18, 19, 20, 5, 6, 7, -1 }, FrontToBack(0));

        for (int t = 0; t < 350 && boss.Control.EyePose != 0; t++) VisitMechaniloid(boss);
        Assert.Equal(0, boss.Control.EyePose);
        Assert.Equal<byte?>(4, boss.ReleasedQueue);
        Assert.Equal<byte?>(0, parts[13].ReleasedQueue);
        Assert.Equal(new[] { 13, 8, 0, 14, 15, 16, 17, 9, 10, 11, 12, 1, 2, 3,
            -1, 4, 18, 19, 5, 6, 7 }, FrontToBack(0));

        for (int t = 0; t < 120 && boss.Control.State != Phase.Battle; t++) VisitMechaniloid(boss);
        Assert.Equal(Phase.Battle, boss.Control.State);
        Assert.Equal<byte?>(0, parts[13].ReleasedQueue);
        VisitMechaniloid(boss);
        Assert.All(parts[13..18], p => Assert.Equal<byte?>(4, p.ReleasedQueue));
        Assert.Equal(new[] { 8, 0, 9, 10, 11, 12, 1, 2, 3, -1, 13, 4, 18, 19,
            14, 15, 16, 17, 5, 6, 7 }, FrontToBack(0));
        VisitMechaniloid(boss, 36);
        Assert.Equal(new[] { 13, 19, 14, 15, 16, 17 }, FrontToBack(0)
            .Where(i => (i is >= 13 and <= 17 or 19) && parts[i].ObjectPlane == -1));

        new MechaniloidProbe(4) { Alive = true }.Hurt(boss, 9);
        for (int t = 0; t < 500 && !boss.Control.Detached; t++) VisitMechaniloid(boss);
        Assert.True(boss.Control.Detached);
        Assert.Equal(new[] { 8, 0, 13, 4 }, FrontToBack(1));
        Assert.Equal<byte?>(2, boss.OriginalObjectPriority);
        Assert.True(boss.UpsideDown);
        foreach (int i in new[] { 0, 4, 8, 13 })
        {
            Assert.Equal(i is 8 or 13, parts[i].UpsideDown);
            Assert.Equal<byte?>((byte)((boss.Control.Pieces[i].Attribute >> 1) & 7), parts[i].OriginalObjectPalette);
        }
        foreach (var p in parts[..20])
            Assert.Equal<byte?>(p.Ordinal is 0 or 4 or 8 or 13 ? (byte)3 : (byte)2, p.OriginalObjectPriority);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2MechaniloidDebrisUsesEachFlightAndKeepsMovingAfterTheClearSignal(bool limited)
    {
        using var graphics = new StageGraphics(engine);
        var boss = PrepareMechaniloid(limited);
        VisitMechaniloid(boss, 46 + 344);
        Assert.Equal(Phase.Battle, boss.Control.State);
        var links = engine.Entities.OfType<MechaniloidPart>().Where(p => p.Ordinal < 20 && p.Alive)
            .OrderBy(p => p.Ordinal).ToArray();
        Assert.Equal(20, links.Length);

        new MechaniloidProbe(4) { Alive = true }.Hurt(boss, 9);
        for (int i = 0; i < 500 && boss.Control.State != Phase.Window; i++) VisitMechaniloid(boss);
        Assert.Equal(Phase.Window, boss.Control.State);
        // The $07:98B8 owner freezes the actors, but never submits $F6.
        boss.AdvanceAudioFrame();
        AssertFortressFade(boss, started: false);
        // The controller-only replay enters the linked scan with $39BB, after the stage draw.
        engine.Camera.LeftTop = (7140, 1055);
        engine.RNG.UpdateSeed(0x39BB);
        var previous = links.Select(p => p.Origin).ToArray();
        for (int i = 0; i < 60 && !boss.Control.Detached; i++) VisitMechaniloid(boss);
        Assert.True(boss.Control.Detached);
        Assert.Equal(0x2881, engine.RNG.Value);
        int[] ordinals = [13, 8, 4, 0, 18, 19, 14, 10, 1];
        int[] offsets = [137, 187, 140, 238, 110, 33, 43, 169, 223];
        for (int j = 0; j < ordinals.Length; j++)
        {
            int k = ordinals[j];
            var expected = new Vector(7140 + offsets[j], j < 4 ? 1007 : 1023);
            Assert.Equal(expected + (previous[k] - previous[k].RoundToFloor()), links[k].Origin);
        }
        Vector hand = links[13].Origin, foot = links[4].Origin, pin = links[18].Origin;
        VisitMechaniloid(boss, 120 + boss.Control.Brightness - 1);
        Assert.Equal(foot, links[4].Origin);
        Assert.Equal(1, boss.Control.Brightness);
        VisitMechaniloid(boss);
        Assert.Equal(Phase.Delay, boss.Control.State);
        Assert.Equal(foot + new Vector(FixedSingle.FromSubpixels(128), FixedSingle.FromSubpixels(-1920)), links[4].Origin);
        Assert.Equal(hand + new Vector(FixedSingle.FromSubpixels(64), FixedSingle.FromSubpixels(-1712)), links[13].Origin);
        Assert.Equal(pin + new Vector(0, FixedSingle.FromSubpixels(-2752)), links[18].Origin);

        engine.Camera.LeftTop = (7140, 1087);
        VisitMechaniloid(boss, 85);
        Assert.Equal(1456, links[4].Origin.Y.Floor());
        Assert.False(links[4].MarkedToRemove);
        VisitMechaniloid(boss);
        Assert.True(links[4].MarkedToRemove || !links[4].Alive);
        VisitMechaniloid(boss, 255 - 86);
        Assert.Equal(Phase.Victory, boss.Control.State);
        Assert.True(engine.Player.X2VictoryActive);
        boss.AdvanceAudioFrame();
        AssertFortressFade(boss, started: false);
        Assert.True(links[10].Alive && !links[10].MarkedToRemove);
        int y = links[10].Origin.Y.Floor();
        VisitMechaniloid(boss, 6);
        Assert.True(links[10].Alive && !links[10].MarkedToRemove);
        Assert.True(links[10].Origin.Y.Floor() > y);
        for (int i = 0; i < 80 && boss.Alive && !boss.MarkedToRemove; i++) VisitMechaniloid(boss);
        Assert.DoesNotContain(links, p => p.Alive && !p.MarkedToRemove);
    }

    private void VisitMechaniloid(Mechaniloid boss, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            VisitViolenSprite(boss);
            engine.CompleteGameplaySpawns();
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2MechaniloidCameraEventClaimsTheHatchRoomAndPublishesItsMovingLayers(bool limited)
    {
        using var graphics = new StageGraphics(engine);
        var boss = PrepareMechaniloid(limited);
        var player = engine.Player;
        List<byte> music = [];
        List<NativeSoundRequest> effects = [];
        engine.NativeMusicRequested += (_, command) => music.Add(command);
        engine.NativeSoundRequested += effects.Add;
        player.InputLocked = true;
        VisitMechaniloid(boss);
        Assert.False(engine.BossBattle);
        player.InputLocked = false;
        player.Origin = (7220, 496);
        VisitMechaniloid(boss);
        Assert.False(engine.BossBattle);
        player.Origin = (7220, 1200);
        VisitMechaniloid(boss);
        Assert.True(engine.BossBattle && engine.BossIntroducing && player.InputLocked);
        Assert.Same(boss, engine.Boss);
        Assert.Equal(SpriteLayerMode.AboveHighTiles, player.SceneLayer);
        Assert.Equal(1, player.Layer);
        Assert.False(boss.BackgroundVisible);
        Assert.Equal(11, boss.SpriteSheet.GetFrameSequence("Original").Count);
        Assert.Equal(22, engine.GetSpriteSheetByName("X2.Mechaniloid.Joint").GetFrameSequence("Original").Count);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        VisitMechaniloid(boss, 46 + 36);
        Assert.True(boss.Visible && boss.BackgroundVisible);
        Assert.Equal(new Vector(7340, 585), boss.Origin);
        Assert.Equal(new Vector(0x670 + 7168 - 7340, 0x758 + 1000 - 688), boss.BackgroundCameraPosition);
        var parts = engine.Entities.OfType<MechaniloidPart>().Where(p => p.Alive).ToArray();
        Assert.Equal(27, parts.Length);
        Assert.Equal(21, parts.Count(p => p.Visible));
        if (limited)
        {
            Assert.Equal(10, parts.Count(p => p.NativeSlot is >= 0xD58 and < 0x10D8));
            Assert.Equal(17, parts.Count(p => p.NativeSlot is >= 0x1818 and < 0x1D18));
        }
        VisitMechaniloid(boss, 140);
        AssertRoomDraw(boss, "X2.Mechaniloid.Head");
        AssertRoomDraw(parts.Single(p => p.Ordinal == 20), "X2.Mechaniloid.Head");
        VisitMechaniloid(boss, 166);
        Assert.True(engine.BossIntroducing);
        Assert.Equal(32, boss.Health.Floor());
        Assert.Contains(effects, e => e.Command == 0x74 && e.Context == "Overlay-57");
        Assert.Equal(32, effects.Count(e => e.Command == 0x15));
        VisitMechaniloid(boss);
        Assert.False(player.InputLocked || engine.BossIntroducing);
        Assert.Equal(new byte[] { 0x26, 0x1B }, music);
        Assert.Equal(Phase.Battle, boss.Control.State);
        Assert.True(boss.IntersectsHitbox(new Box(7339, 1107, 2, 2)));
        Assert.False(boss.IntersectsHitbox(new Box(7339, 1200, 2, 2)));
        new MechaniloidProbe(0) { Alive = true }.Hurt(boss, 9);
        Assert.Equal(29, boss.Health.Floor());
        new MechaniloidProbe(0) { Alive = true }.Hurt(boss, 9);
        Assert.Equal(29, boss.Health.Floor());
        VisitMechaniloid(boss, 63);
        string[] banks = ["X2.Mechaniloid.Metal", "X2.Mechaniloid.Joint", "X2.Mechaniloid.FarMetal", "X2.Mechaniloid.FarJoint"];
        var queues = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        engine.ObserveMovieDrawQueues(queues);
        foreach (var part in parts.Where(p => p.Ordinal < 20))
        {
            int original = boss.Control.Pieces[part.Ordinal].Attribute;
            Assert.Equal((original >> 4) & 3, queues[part].Layer + 2);
            Assert.Equal((byte)((original >> 1) & 7), part.OriginalObjectPalette);
            AssertRoomDraw(part, banks[0], paletteName: banks[(original >> 1) & 3]);
        }
        boss.Kill();
        Assert.Equal(SpriteLayerMode.Automatic, player.SceneLayer);
        Assert.DoesNotContain(parts, p => p.Alive && !p.MarkedToRemove);
    }
}
