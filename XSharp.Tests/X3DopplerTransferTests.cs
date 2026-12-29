using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using System.Reflection;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3DopplerTransferTests
{
    private static void ReachFloor(PackagedStage stage)
    {
        for (int i = 0; i < 360 && stage.Game.Player is not
            { Alive: true, PlayerSpawning: false, State: PlayerState.STAND }; i++) stage.Tick();
        var player = stage.Game.Player;
        Assert.NotNull(player);
        Assert.True(player.Alive);
        Assert.False(player.PlayerSpawning);
        Assert.Equal(PlayerState.STAND, player.State);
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
            signal.Invoke(boss, null);
            Assert.False(engine.BossBattle);
            Assert.Equal((1 << pad) - 1, engine.DopplerCompletionMask);
            stage.Tick();
            Assert.Equal(1, engine.CurrentCheckpoint.Point);
            Assert.False(engine.TryEnterDopplerRoom(pad));
            Assert.True(campaign.HasDefeatedAllMavericks(OriginalGame.X3));
        }
        Assert.Equal(255, engine.DopplerCompletionMask);
        Assert.Empty(campaign.Context.CompletedStages);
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
