using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using System.Reflection;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Objects;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Tests.DopplerStageRoute;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3DopplerTransferTests
{
    [Theory]
    [InlineData(true, OriginalGame.X3, 26)]
    [InlineData(false, OriginalGame.X3, 26)]
    [InlineData(true, OriginalGame.X3, -26)]
    [InlineData(true, OriginalGame.X2, -26)]
    [InlineData(false, OriginalGame.X1, 26)]
    public void BusterActivatesTheCentralDispenser(bool slots, OriginalGame buster, int offset)
    {
        using var stage = new PackagedStage(slots, nativeCameraBounds: true)
        {
            ProfileOverride = PlayerProfile.X3 with
            {
                Buster = buster switch
                {
                    OriginalGame.X1 => BusterProfile.X1,
                    OriginalGame.X2 => BusterProfile.X2,
                    _ => BusterProfile.X3
                }
            }
        };
        stage.LoadX3(12, 1, levelTest: true);
        var game = stage.Game;
        ReachFloor(stage);
        var player = game.Player;
        if (offset < 0) game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)15, OriginalGame.X3));
        player.Origin = (880 + offset, 1167);
        player.Velocity = Vector.NULL_VECTOR;
        game.Camera.SetOrigin((880, 1152), false);
        for (int i = 0; i < 12; i++) stage.Tick();
        var dispenser = Assert.Single(game.Entities.OfType<WeaponDispenser>(), d => d.Alive && d.Visible);
        Assert.Equal((880, 1151), (dispenser.Origin.X.Floor(), dispenser.Origin.Y.Floor()));
        Assert.DoesNotContain(game.Entities.OfType<XSharp.Engine.Entities.Items.Item>(), item => item.Alive);
        stage.Tick(offset < 0 ? Keys.RIGHT : Keys.LEFT);
        stage.Tick(Keys.SHOT);
        for (int i = 0; i < 12; i++)
        {
            stage.Tick();
            if (game.Entities.OfType<XSharp.Engine.Entities.Items.Item>().FirstOrDefault(item => item.Alive) is { } reward)
            {
                Assert.InRange(reward.Origin.X.Floor(), 872, 888);
                Assert.InRange(reward.Origin.Y.Floor(), 1100, 1120);
                return;
            }
        }
        Assert.Fail($"No reward, player {player.Origin} {player.State} {player.Direction}, dispenser HP {dispenser.Health}, camera {game.Camera.LeftTop}");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StandardHubExitRequiresEveryRematchEvenWithAllStageClears(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        var campaign = Assert.IsType<CampaignGameManager>(engine.GameManager);
        for (int clear = 1; clear <= 8; clear++)
            Assert.True(campaign.RecordMaverickDefeat(OriginalGame.X3, clear));
        ReachFloor(stage);
        Assert.True(engine.DopplerHubLocked);
        var exit = ApproachPanel(stage, 1272);
        Assert.Equal(BossDoorStyle.Standard, exit.Style);
        Assert.False(exit.StartBossBattle);
        int starts = 0;
        exit.StartTriggerEvent += (_, _) => starts++;
        for (int i = 0; i < 60 && !exit.IsTouching(engine.Player); i++) stage.Tick(Keys.RIGHT | Keys.DASH);
        Assert.True(exit.IsTouching(engine.Player));
        for (int mask = 0; mask < 255; mask++)
        {
            engine.DopplerCompletionMask = (byte)mask;
            engine.InitializeDopplerHubDoors();
            // A later mask write cannot release a door while the room remains loaded.
            engine.DopplerCompletionMask = (byte)(255 - mask);
            stage.Tick(Keys.RIGHT);
            Assert.True(exit.IsTouching(engine.Player), $"Lost contact at mask {mask:X2}.");
            Assert.Equal(BossDoorState.READY, exit.State);
            Assert.False(engine.Player.CrossingBossDoor || engine.Player.InputLocked || engine.BossBattle);
            Assert.Equal(0, starts);
        }
        engine.DopplerCompletionMask = 255;
        engine.InitializeDopplerHubDoors();
        engine.DopplerCompletionMask = 0x7F;
        CrossPanel(stage, exit);
        Assert.Equal(1, starts);
        Assert.False(engine.BossBattle);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheHubStaysLockedAfterTheDispenserIsSpentWithTheLastPadOffscreen(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        ReachFloor(stage);
        engine.DopplerCompletionMask = 0xFE;
        Assert.True(engine.TryReloadRoom(1));
        ReachFloor(stage);
        var dispenser = Assert.Single(engine.Entities.OfType<WeaponDispenser>(), w => w.Alive);
        // Start at the last debit and let the dispenser finish its own release sequence.
        typeof(WeaponDispenser).GetField("small", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(dispenser, (byte)0);
        for (int i = 0; i < 60 && dispenser.Alive; i++) stage.Tick();
        Assert.False(dispenser.Alive);
        Assert.True(engine.DopplerHubLocked);
        engine.DopplerCompletionMask = 0xFF;

        var exit = ApproachPanel(stage, 1272);
        for (int i = 0; i < 60; i++) stage.Tick(Keys.RIGHT);
        Assert.DoesNotContain(engine.Entities, e => e is { Alive: true } and IX3RoomDoorLock { BlocksRoomDoor: true });
        Assert.True(exit.IsTouching(engine.Player));
        Assert.Equal(BossDoorState.READY, exit.State);
        Assert.False(engine.Player.CrossingBossDoor || engine.Player.InputLocked);
    }

    [Fact]
    public void TheFirstPanelLetsXEnterBeforeTheHubTakesControl()
    {
        using var stage = new PackagedStage(false, nativeCameraBounds: true);
        stage.LoadX3(12, 0);
        ReachFloor(stage);
        var entrance = ApproachPanel(stage, 504);
        Assert.False(entrance.StartBossBattle);
        CrossPanel(stage, entrance);
        Assert.False(stage.Game.BossBattle);
        Assert.Equal(0, stage.Game.DopplerCompletionMask);
    }

    [Fact]
    public void DopplerPadAndBossCompletionUseShortReloadsAndKeepInventory()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        ReachFloor(stage);
        Assert.Equal(8, engine.Entities.OfType<DopplerPad>().Count());
        engine.TryUnlockWeapon("frost_shield");
        Assert.True(engine.TrySelectWeapon("frost_shield"));
        Assert.True(engine.TrySetWeaponEnergy("frost_shield", 1024));
        var departing = engine.Player;
        departing.Health = 9;
        departing.Lives = 4;
        ushort seed = engine.RNG.Value;
        Assert.True(engine.TryEnterDopplerRoom(8));
        Assert.Equal(seed, engine.RNG.Value);
        Assert.False(engine.ReloadingRoom);
        Assert.Equal(6, engine.CurrentCheckpoint.Point);
        Assert.NotSame(departing, engine.Player);
        Assert.False(engine.TryEnterDopplerRoom(1));
        for (int i = 0; i < 120 && !engine.BossBattle; i++) stage.Tick();
        Assert.True(engine.BossBattle);
        var boss = Assert.IsType<CrushCrawfish>(engine.Boss);
        Assert.Equal(0x0D98, boss.CameraEventSlotAddress);
        Assert.DoesNotContain(engine.Entities.OfType<DopplerRejectedCandidate>(), e => e.Alive);
        Assert.Equal(4, engine.Player.Lives);
        Assert.Equal((FixedSingle)9, engine.Player.Health);
        Assert.Equal(1024, engine.GetWeaponEnergy("frost_shield"));
        Assert.Equal("frost_shield", engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(0, engine.DopplerCompletionMask);

        // Issue the common completion signal. No combat duration or
        // end-of-fight audiovisual state is inferred from this fixture.
        typeof(Boss).GetMethod("NotifyDefeated", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(boss, null);
        Assert.False(engine.BossBattle || engine.Player.StageExitActive);
        Assert.Equal(0x80, engine.DopplerCompletionMask);
        Assert.Equal(6, engine.CurrentCheckpoint.Point);
        stage.Tick();
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Assert.Null(engine.ActiveDopplerRematch);
        Assert.False(engine.TryEnterDopplerRoom(8));
        ReachFloor(stage);
        Assert.Equal(4, engine.Player.Lives);
        Assert.Equal((FixedSingle)9, engine.Player.Health);
        Assert.Equal(1024, engine.GetWeaponEnergy("frost_shield"));
        Assert.Equal(0x80, engine.DopplerCompletionMask);
    }

    [Fact]
    public void RematchDefeatRequestsTheStageTrackBeforeTheHubReload()
    {
        using var stage = new PackagedStage(false, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        ReachFloor(stage);
        var music = new List<(OriginalGame, byte, int, byte)>();
        engine.NativeMusicRequested += (game, command) =>
            music.Add((game, command, engine.CurrentCheckpoint.Point, engine.DopplerCompletionMask));

        Assert.True(engine.TryEnterDopplerRoom(8));
        for (int i = 0; i < 900 && (!engine.BossBattle || engine.BossIntroducing); i++) stage.Tick();
        var boss = Assert.IsType<CrushCrawfish>(engine.Boss);
        Assert.True(engine.BossBattle && !engine.BossIntroducing);
        Assert.Equal([(OriginalGame.X3, (byte)0x27, 6, (byte)0), (OriginalGame.X3, (byte)0x1A, 6, (byte)0)], music);

        music.Clear();
        boss.Break();
        for (int i = 0; i < 900 && engine.CurrentCheckpoint.Point != 1; i++)
            stage.Tick();
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        ReachFloor(stage);
        Assert.Equal((OriginalGame.X3, (byte)0x29, 6, (byte)0), Assert.Single(music));
        Assert.Equal(0x80, engine.DopplerCompletionMask);
        Assert.False(engine.BossBattle || engine.Player.StageExitActive);
    }

    [Theory]
    [InlineData(false, false, 1024)]
    [InlineData(true, false, 1024)]
    [InlineData(true, true, 1024)]
    [InlineData(true, true, 255)]
    public void DopplerReloadQueuesActiveHyperThenClearsTheStocksOnSpawn(bool selected, bool active, int energy)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        ReachFloor(stage);
        engine.PrepareNativeArmorWeapons();
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3, true));
        if (selected)
        {
            Assert.True(engine.TrySelectWeapon(BaseEngine.HyperChargeWeaponId));
            Assert.True(engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, energy));
        }
        engine.Player.RestoreNativeBusterCharge(new(0, 0, 0, 0, 0, 2, 1, 0x80));
        if (active) engine.Player.RestoreHyperCharge(new(4));
        Assert.True(engine.TryEnterDopplerRoom(8));
        var player = engine.Player;
        Assert.True(player.Spawning);
        Assert.Equal(active ? new X3RoomStock(true, 2, 1, 0x80) : default, player.CaptureRoomStock());
        Assert.Equal(active ? 6 : 0, player.HyperChargeState.Phase);
        engine.CompleteGameplaySpawns();
        Assert.Equal(active ? 6 : 0, player.HyperChargeState.Phase);
        Assert.Equal(default, player.NativeBusterChargeState);

        bool resumes = active && energy >= 256;
        for (int wait = 0; wait < 120 && player.State != PlayerState.STAND; wait++)
        {
            stage.Tick();
            Assert.Equal(resumes ? 6 : 0, player.HyperChargeState.Phase);
            Assert.Equal(default, player.NativeBusterChargeState);
        }
        Assert.Equal(PlayerState.STAND, player.State);
        stage.Tick();
        Assert.Equal(resumes ? 4 : 0, player.HyperChargeState.Phase);
        stage.Tick();
        Assert.Equal(resumes ? 2 : 0, player.HyperChargeState.Phase);
        if (selected) Assert.Equal(energy, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
    }

    [Fact]
    public void RetryFromARematchKeepsTheMaskButRestartsFromTheHub()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        ReachFloor(stage);
        engine.DopplerCompletionMask = 0x0F;
        Assert.True(engine.TryEnterDopplerRoom(8));
        Assert.Equal(6, engine.CurrentCheckpoint.Point);
        typeof(BaseEngine).GetField("respawning", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, true);
        engine.LoadLevel();
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Assert.Equal(0x0F, engine.DopplerCompletionMask);
        Assert.Null(engine.ActiveDopplerRematch);
        var final = Assert.IsType<DoctorDoppler>(Assert.Single(engine.Entities.OfType<Boss>()));
        Assert.Same(final, engine.Boss);
        Assert.False(final.Alive || final.Spawning || engine.BossBattle || final.Flash.Active);
        ReachFloor(stage);
        Assert.True(engine.DopplerHubLocked);
        var exit = ApproachPanel(stage, 1272);
        for (int i = 0; i < 60; i++) stage.Tick(Keys.RIGHT);
        Assert.True(exit.IsTouching(engine.Player));
        Assert.False(engine.Player.CrossingBossDoor);
        Assert.Equal(BossDoorState.READY, exit.State);
    }

    [Fact]
    public void AllEightMavericksAdmitFromTheHubAfterTheOrdinaryStageClears()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        var campaign = Assert.IsType<CampaignGameManager>(engine.GameManager);
        for (int clear = 1; clear <= 8; clear++)
            Assert.True(campaign.RecordMaverickDefeat(OriginalGame.X3, clear));

        (Type Type, int Point, int Slot)[] routes = [
            (typeof(BlastHornet), 3, 0x0D18), (typeof(BlizzardBuffalo), 4, 0x0D18),
            (typeof(ToxicSeahorse), 6, 0x0DD8), (typeof(NeonTiger), 6, 0x0D18),
            (typeof(VoltCatfish), 5, 0x0D18), (typeof(GravityBeetle), 6, 0x0D58),
            (typeof(TunnelRhino), 8, 0x0D18), (typeof(CrushCrawfish), 6, 0x0D98)
        ];
        var music = new List<(OriginalGame, byte, int, byte)>();
        engine.NativeMusicRequested += (game, command) =>
            music.Add((game, command, engine.CurrentCheckpoint.Point, engine.DopplerCompletionMask));
        MethodInfo signal = typeof(Boss).GetMethod("NotifyDefeated", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (byte pad = 1; pad <= 8; pad++)
        {
            ReachFloor(stage);
            Assert.Equal(1, engine.CurrentCheckpoint.Point);
            Assert.Equal((1 << (pad - 1)) - 1, engine.DopplerCompletionMask);
            var route = routes[pad - 1];
            Assert.True(engine.TryEnterDopplerRoom(pad));
            Assert.Equal(route.Point, engine.CurrentCheckpoint.Point);
            for (int wait = 0; wait < 120 && !engine.BossBattle; wait++)
                stage.Tick();
            Assert.True(engine.BossBattle, $"No admission on pad {pad}.");
            var boss = engine.Boss;
            Assert.IsType(route.Type, boss);
            Assert.Equal(route.Slot, boss.CameraEventSlotAddress);
            Assert.Equal(pad, boss.RematchPad);
            for (int i = 0; i < 12; i++) stage.Tick();
            Assert.True(boss.Alive && !boss.MarkedToRemove, $"Rejected pad {pad}.");
            Assert.Same(boss, engine.Boss);
            music.Clear();
            signal.Invoke(boss, null);
            Assert.Equal((OriginalGame.X3, (byte)0x29, route.Point, (byte)((1 << (pad - 1)) - 1)), Assert.Single(music));
            Assert.False(engine.BossBattle);
            Assert.Equal((1 << pad) - 1, engine.DopplerCompletionMask);
            stage.Tick();
            Assert.Equal(1, engine.CurrentCheckpoint.Point);
            Assert.Single(music);
            Assert.False(engine.TryEnterDopplerRoom(pad));
            Assert.True(campaign.HasDefeatedAllMavericks(OriginalGame.X3));
        }
        Assert.Equal(255, engine.DopplerCompletionMask);
        Assert.Empty(campaign.Context.CompletedStages);
        ReachFloor(stage);
        Assert.False(engine.DopplerHubLocked);
        CrossPanel(stage, ApproachPanel(stage, 1272));
        Assert.False(engine.BossBattle);
        EnterChamber(stage);
    }

    [Fact]
    public void CompletedPadMarkerRepairsTheThreeVerticalMapColumnsOnlyOnClearedPads()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var e = stage.Game;
        ReachFloor(stage);
        ushort[] replacement = [0x11, 0xDE, 0, 0, 0xEE, 0x17, 0xFE, 0, 0, 0x10E, 0x18, 0xFF, 0, 0, 0x10F];
        var pads = e.Entities.OfType<DopplerPad>().OrderBy(p => p.Pad).Select(p => p.Origin.RoundToFloor()).ToArray();
        Assert.Equal(8, pads.Length);
        Vector At(Vector pad, int i) => pad + (16 * (i / 5 - 1), 16 * (i % 5 - 2)) + Consts.WORLD_OFFSET;
        int Current(Vector pad, int i) => e.World.ForegroundLayout.GetMapFrom(At(pad, i)).ID;
        var before = pads.Select(pad => Enumerable.Range(0, 15).Select(i => Current(pad, i)).ToArray()).ToArray();
        e.DopplerCompletionMask = 0xA5;
        Assert.True(e.TryReloadRoom(1));
        ReachFloor(stage);
        for (int index = 0; index < pads.Length; index++)
        for (int cell = 0; cell < 15; cell++)
        {
            int updated = e.ResolveLevelMap("ForegroundTilemap", replacement[cell]).ID;
            bool complete = (0xA5 & (1 << index)) != 0;
            Assert.Equal(complete ? updated : before[index][cell], Current(pads[index], cell));
        }
    }

    [Fact]
    public void DopplerDashAndJumpActivatesThePhysicalPadWithoutACompulsoryWarp()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        int t = 0;
        for (int pass = 0; pass < 650 && !engine.BossBattle; pass++)
        {
            bool active = engine.Player is { Alive: true };
            var buttons = (t < 142 ? Keys.RIGHT : Keys.NONE) |
                (t is >= 92 and < 142 ? Keys.DASH : Keys.NONE) |
                (t is >= 94 and < 104 ? Keys.JUMP : Keys.NONE);
            stage.Tick(buttons);
            if (active) t++;
        }
        Assert.Equal(6, engine.CurrentCheckpoint.Point);
        Assert.Equal((byte?)8, engine.ActiveDopplerRematch?.Pad);
        var selected = Assert.IsType<CrushCrawfish>(engine.Boss);
        Assert.Equal(0x0D98, selected.CameraEventSlotAddress);
    }
}
