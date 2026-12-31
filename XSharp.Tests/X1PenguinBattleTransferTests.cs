using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Keep the real final HP tick, actor pass, music call and release. The
    // two inert states avoid room props, action scripts and graphics assets.
    private sealed class PenguinBattleProbe : ChillPenguin
    {
        protected override void OnCreate()
        {
            typeof(Sprite).GetProperty(nameof(Animations))!.SetValue(this, new AnimationFactory(this));
            SetupStateArray<ChillPenguinState>();
            RegisterState(ChillPenguinState.INTRODUCING, -1);
            RegisterState(ChillPenguinState.IDLE, -1);
            MaxHealth = BOSS_HP;
        }
    }

    private (PenguinBattleProbe Boss, PenguinBattleProbe Later, Action Dispatch) PreparePenguinBattle(
        bool timed = true, bool strict = true, bool early = true, ushort stage = 8)
    {
        engine.UseX1TransferTiming = timed;
        engine.PlayerPhysics = strict ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.MegaManX;
        engine.UpdatePlayerPhysicsBeforeActors = early;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        var player = StandingPlayer(engine.PlayerPhysics);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("aliveEntities", new EntitySet<Entity>());
        player.InputLocked = true;
        PrepareVictorySound();
        // All four channels share a single mock. Its revision records each
        // fill or battle playback, including accidental duplicate starts.
        Set("precachedSounds", new List<PrecachedSound> { new("X Life Gain", "fill"), new("Boss Battle", "battle") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Life Gain"] = 0, ["Boss Battle"] = 1 });
        var type = typeof(PenguinBattleProbe);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        PenguinBattleProbe Actor()
        {
            var actor = engine.Entities.Create<PenguinBattleProbe>().Target;
            actor.Origin = (160, 300);
            actor.Alive = actor.NoClip = true;
            actor.CheckTouchingEntities = false;
            actor.State = ChillPenguinState.INTRODUCING;
            return actor;
        }
        var boss = Actor();
        var later = Actor();
        Assert.True(engine.TryBeginPlacedBoss(boss, false));
        boss.Health = 31;
        typeof(Boss).GetProperty(nameof(Boss.HealthFilling))!.SetValue(boss, true);
        typeof(Boss).GetProperty(nameof(Boss.HealthFillingFrameCounter))!.SetValue(boss, 62);

        var dispatch = typeof(BaseEngine).GetMethod("DispatchRemainingActors", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action<IEnumerable<Entity>, bool, bool, bool>>(engine);
        void Visit()
        {
            boss.PreThink();
            later.PreThink();
            dispatch([boss, later], false, false, false);
        }
        return (boss, later, Visit);
    }

    [Fact]
    public void PenguinBattleTransferSuspendsTheLastHpVisitUntilTheRecordedReturn()
    {
        using var source = new GZipStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= 539; i++)
            source.ReadExactly(ram);
        const int slot = 0x0E68;
        Assert.Equal(31, ram[slot + 0x27]);
        var (boss, later, dispatch) = PreparePenguinBattle();
        var advance = typeof(BaseEngine).GetMethod("AdvanceX1Transfer", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Func<bool>>(engine);
        var calls = new List<byte>();
        engine.NativeMusicRequested += (game, cue) =>
        {
            Assert.Equal(OriginalGame.X1, game);
            calls.Add(cue);
        };
        var audio = engine.GetSoundChannelByIndex(3);
        // $80:87AC, saved direct page $0E68, P, return $81:B61C.
        byte[] signature = [0xAC, 0x87, 0x68, 0x0E, 0x31, 0x1C, 0xB6, 0x81];
        string firstCall = string.Empty;
        for (int i = 540; i <= 546; i++)
        {
            source.ReadExactly(ram);
            bool blocked = ram.AsSpan(0x100, 64).IndexOf(signature) >= 0;
            Assert.Equal(i < 546, blocked);
            Assert.Equal(0x39, ram[0x0B9C]);
            Assert.Equal(2, ram[slot + 1]);
            Assert.Equal(8, ram[slot + 2]);
            if (i == 540)
            {
                dispatch();
                Assert.Equal(0x1E, ram[0x125]);
                Assert.Equal(ram[0x125], Assert.Single(calls));
            }
            else
                Assert.Equal(!blocked, advance());

            Assert.Equal(new byte[] { 0x1E }, calls);
            Assert.Equal(blocked ? (byte?)0x1E : null, engine.PendingX1MusicCommand);
            Assert.Equal((ram[slot + 0x27] & 0x80) != 0, engine.AwaitingMusicReturn(boss));
            Assert.Equal(ram[slot + 0x27] & 0x7F, (int)boss.Health);
            Assert.Equal((ram[slot + 0x0E] & 0x80) != 0, boss.FrameCounter == 1);
            Assert.Equal(blocked ? 0L : 1L, boss.FrameCounter);
            Assert.Equal(boss.FrameCounter, later.FrameCounter);
            Assert.Equal(ChillPenguinState.INTRODUCING, boss.State);
            Assert.True(engine.Player.InputLocked && engine.BossIntroducing);
            Assert.Equal(blocked ? 1L : 2L, audio.PlaybackRevision);
            if (!blocked)
                continue;

            var saved = engine.CaptureX1Transfers();
            if (i == 540)
            {
                firstCall = saved;
                var invalid = System.Text.Json.Nodes.JsonNode.Parse(saved)!;
                invalid["Call"]!["Remaining"] = 7;
                Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(invalid.ToJsonString()));
                Assert.Equal(saved, engine.CaptureX1Transfers());
            }
            engine.RestoreX1Transfers(null);
            engine.RestoreX1Transfers(saved);
            Assert.Equal(saved, engine.CaptureX1Transfers());
        }

        // A completed return cannot be replayed even before input is released.
        Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(firstCall));
        source.ReadExactly(ram);
        Assert.Equal(0x3A, ram[0x0B9C]);
        Assert.Equal(4, ram[slot + 1]);
        Assert.Equal(0, ram[0x0BAA]);
        dispatch();
        Assert.False(engine.BossIntroducing || engine.Player.InputLocked);
        Assert.Equal(2L, boss.FrameCounter);
        Assert.Equal(boss.FrameCounter, later.FrameCounter);
        Assert.Equal(2L, audio.PlaybackRevision);
        Assert.Single(calls);
        Assert.Null(engine.CaptureX1Transfers());
    }

    [Theory]
    [InlineData(false, true, true, 8)]
    [InlineData(true, false, true, 8)]
    [InlineData(true, true, false, 8)]
    [InlineData(true, true, true, 12)]
    public void PenguinBattleTransferRequiresStrictTimedStageEight(bool timed, bool strict, bool early, ushort stage)
    {
        var (boss, later, dispatch) = PreparePenguinBattle(timed, strict, early, stage);
        Assert.Equal(default, X1TransferBudget.ForIntroMusic(0x1E));
        dispatch();
        Assert.Null(engine.PendingX1MusicCommand);
        Assert.Equal(1L, boss.FrameCounter);
        Assert.Equal(boss.FrameCounter, later.FrameCounter);
        Assert.True(engine.Player.InputLocked);
        dispatch();
        Assert.False(engine.Player.InputLocked);
        Assert.Equal(2L, engine.GetSoundChannelByIndex(3).PlaybackRevision);
    }
}
