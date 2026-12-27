using System.IO.Compression;
using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private PenguinBattleProbe PreparePenguinEntry(bool timed = true, bool strict = true, bool early = true, ushort stage = 8)
    {
        engine.UseX1TransferTiming = timed;
        engine.PlayerPhysics = strict ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.MegaManX;
        engine.UpdatePlayerPhysicsBeforeActors = early;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        var player = StandingPlayer(engine.PlayerPhysics);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("aliveEntities", new EntitySet<Entity>());
        Set("spawnedEntities", new EntitySet<Entity>());
        player.InputLocked = true;
        PrepareVictorySound();
        Set("precachedSounds", new List<PrecachedSound> { new("Boss Intro", "entrance") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Boss Intro"] = 0 });
        var type = typeof(PenguinBattleProbe);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var boss = engine.Entities.Create<PenguinBattleProbe>().Target;
        Set("boss", engine.Entities.GetReferenceTo<Boss>(boss.Index));
        return boss;
    }

    // Rev 1 $81:B542. The boss has a slot but has not entered its
    // introduction yet. The first decrement at $81:B546 follows the return.
    [Fact]
    public void PenguinEntryTransferDefersTheCountdownUntilTheCallerReturns()
    {
        var boss = PreparePenguinEntry();
        var advance = typeof(BaseEngine).GetMethod("AdvanceX1Transfer", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Func<bool>>(engine);
        var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(engine);
        var calls = new List<byte>();
        engine.NativeMusicRequested += (game, cue) =>
        {
            Assert.Equal(OriginalGame.X1, game);
            calls.Add(cue);
        };
        var audio = engine.GetSoundChannelByIndex(3);
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i < 338; i++)
            source.ReadExactly(ram);
        byte[] signature = [0xAC, 0x87, 0x68, 0x0E, 0x30, 0x45, 0xB5, 0x81];
        string firstCall = string.Empty;
        for (int i = 338; i <= 342; i++)
        {
            source.ReadExactly(ram);
            bool blocked = ram.AsSpan(0x100, 64).IndexOf(signature) >= 0;
            Assert.Equal(i < 342, blocked);
            Assert.Equal(0x74, ram[0x0B9C]);
            Assert.Equal(1, ram[0x1F26]);
            Assert.Equal(1, ram[0x0E68 + 2]);
            Assert.Equal(blocked ? 60 : 59, ram[0x0E68 + 0x34]);
            if (i == 338)
            {
                engine.StartBossBattle();
                engine.StartBossBattle();
                Assert.Equal(0x2E, ram[0x127]);
                Assert.Equal(ram[0x127], Assert.Single(calls));
            }
            else
            {
                // The door completed in PostThink. None of these interrupts
                // may reopen that update or queue an extra actor pass.
                Assert.False(advance());
            }
            Assert.Equal(blocked ? (byte?)0x2E : null, engine.PendingX1MusicCommand);
            Assert.Equal(blocked, engine.AwaitingMusicReturn(boss));
            Assert.True(engine.BossBattle && engine.BossIntroducing && engine.Player.InputLocked);
            Assert.False(boss.Alive || boss.Spawning);
            Assert.Equal(0L, boss.FrameCounter);
            Assert.Equal(blocked ? 0L : 1L, audio.PlaybackRevision);
            if (!blocked)
                continue;
            Assert.Null(engine.DelayedAction);
            string saved = engine.CaptureX1Transfers();
            if (i == 338)
            {
                firstCall = saved;
                var invalid = JsonNode.Parse(saved)!;
                invalid["Call"]!["Remaining"] = 5;
                Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(invalid.ToJsonString()));
                invalid = JsonNode.Parse(saved)!;
                invalid["Call"]!["Later"]!.AsArray().Add(engine.Player.Index);
                Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(invalid.ToJsonString()));
                Assert.Equal(saved, engine.CaptureX1Transfers());
            }
            engine.RestoreX1Transfers(null);
            engine.RestoreX1Transfers(saved);
            Assert.Equal(saved, engine.CaptureX1Transfers());
        }
        Assert.Equal((Action)boss.Spawn, engine.DelayedAction);
        Assert.Equal(ram[0x0E68 + 0x34], engine.DelayedActionFrames);
        Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(firstCall));
        Assert.Null(engine.CaptureX1Transfers());

        // Count admitted updates only. A separate graphics task may occupy
        // video intervals during this countdown.
        for (int step = 1; step <= 60; step++)
        {
            effects();
            Assert.Equal(step == 60, boss.Spawning);
        }
        Assert.Null(engine.DelayedAction);
        Assert.Single(calls);
        Assert.Equal(1L, audio.PlaybackRevision);
    }

    [Theory]
    [InlineData(false, true, true, 8)]
    [InlineData(true, false, true, 8)]
    [InlineData(true, true, false, 8)]
    [InlineData(true, true, true, 12)]
    public void PenguinEntryTransferRequiresStrictTimedStageEight(bool timed, bool strict, bool early, ushort stage)
    {
        var boss = PreparePenguinEntry(timed, strict, early, stage);
        Assert.Equal(default, X1TransferBudget.ForIntroMusic(0x2E));
        engine.StartBossBattle();
        Assert.Null(engine.PendingX1MusicCommand);
        Assert.Equal((Action)boss.Spawn, engine.DelayedAction);
        Assert.Equal(59, engine.DelayedActionFrames);
        Assert.Equal(1L, engine.GetSoundChannelByIndex(3).PlaybackRevision);
    }
}
