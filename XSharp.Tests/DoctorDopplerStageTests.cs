using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Tests.DopplerStageRoute;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DoctorDopplerStageTests
{
    [Fact]
    public void TheTwoPlacementsAreSeparateAndRefightsKeepTheDoctorDormant()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        var doctor = Assert.IsType<DoctorDoppler>(engine.Boss);
        Assert.Single(engine.Entities.OfType<DoctorDopplerStaging>());
        Assert.False(doctor.Spawning || doctor.Alive);
        Assert.False(doctor.Flash.Active);
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x48, engine, 2, doctor.Origin, out var unsupported));
        Assert.Null(unsupported);
        ReachFloor(stage);
        Assert.True(engine.TryEnterDopplerRoom(8));
        for (int i = 0; i < 120 && !engine.BossBattle; i++) stage.Tick();
        var refight = Assert.IsType<CrushCrawfish>(engine.Boss);
        doctor = Assert.Single(engine.Entities.OfType<DoctorDoppler>());
        Assert.False(doctor.Spawning || doctor.Alive);
        Assert.False(doctor.Flash.Active);
        Assert.True(refight.Alive);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void TheDoorRunsTheDoctorSceneAndOnlyTheReplyEndsTheBattle(bool originalSlots, bool levelTest)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX3(12, 2, levelTest);
        var engine = stage.Game;
        if (levelTest)
        {
            var manager = Assert.IsType<LevelTestGameManager>(engine.GameManager);
            Assert.Equal((ushort)2, manager.InitialCheckpoint);
        }
        else Assert.IsType<CampaignGameManager>(engine.GameManager);
        var doctor = Assert.IsType<DoctorDoppler>(engine.Boss);
        ReachFloor(stage);
        EnterChamber(stage);
        int ticks = 0;
        var music = new List<(OriginalGame, byte)>();
        engine.NativeSoundRequested += cue => { if (cue.Command == 0x15) ticks++; };
        engine.NativeMusicRequested += (game, cue) => music.Add((game, cue));
        var seen = new HashSet<DopplerScene>();
        bool lens = false;
        int openings = 0, replies = 0;
        for (int visit = 0; visit < 1700 && doctor.Scene.Phase != DopplerScene.Combat; visit++)
        {
            stage.Tick(doctor.Scene.Phase == DopplerScene.Speech ? Keys.SHOT : Keys.NONE);
            seen.Add(doctor.Scene.Phase);
            lens |= engine.Entities.OfType<DoctorDopplerEffect>().Any(a => a.Control.Kind == DopplerEffect.Lens && a.Alive);
            if (engine.Entities.OfType<X3CapsuleDialogueHUD>().Any(a => a.Alive && a.InitialMessageId == 0x1D))
                openings++;
        }
        Assert.True(openings > 0);
        Assert.True(lens);
        Assert.Contains(DopplerScene.Fill, seen);
        Assert.Equal(32, ticks);
        Assert.Equal((OriginalGame.X3, (byte)0x22), Assert.Single(music));
        Assert.Equal(DopplerScene.Combat, doctor.Scene.Phase);
        Assert.Equal((FixedSingle)32, doctor.Health);
        Assert.Equal(new Vector(2768, 1192), doctor.Origin);
        Assert.False(engine.Player.InputLocked || engine.BossIntroducing || doctor.Flash.Active);
        for (int i = 0; i < 155 && !engine.Entities.OfType<DoctorDopplerShot>().Any(s => s.Alive); i++)
            stage.Tick();
        var shot = Assert.Single(engine.Entities.OfType<DoctorDopplerShot>().Where(s => s.Alive));
        Assert.False(shot.Control.Linked);
        doctor.Break();
        Assert.True(doctor.Defeated);
        Assert.True(engine.Player.InputLocked);
        bool smoke = false, white = false;
        for (int visit = 0; visit < 1850 && doctor.Scene.Phase != DopplerScene.Complete; visit++)
        {
            Assert.False(engine.Player.StageExitActive);
            stage.Tick(doctor.Scene.Phase == DopplerScene.Reply ? Keys.SHOT : Keys.NONE);
            seen.Add(doctor.Scene.Phase);
            smoke |= engine.Entities.OfType<DoctorDopplerTrail>().Any(a => a.Alive && a.Visible);
            white |= doctor.Flash.Active && doctor.Flash.Direction == StagePaletteDirection.ToWhite;
            if (engine.Entities.OfType<X3CapsuleDialogueHUD>().Any(a => a.Alive && a.InitialMessageId == 0x1E))
                replies++;
        }
        Assert.True(smoke && white);
        Assert.True(replies > 0);
        Assert.Contains(DopplerScene.Replace, seen);
        Assert.Contains(DopplerScene.FadeBack, seen);
        Assert.Equal(DopplerScene.Complete, doctor.Scene.Phase);
        Assert.False(doctor.Exploding || doctor.Flash.Active);
        Assert.True(engine.Player.StageExitActive);
        for (int i = 0; i < 150 && !engine.Player.Teleporting; i++)
        {
            stage.Tick();
            Assert.False(engine.Player.VictoryPosing);
            Assert.True(doctor.Alive && doctor.Visible && !doctor.MarkedToRemove);
        }
        Assert.True(engine.Player.Teleporting);
        Assert.DoesNotContain((OriginalGame.X3, (byte)0x24), music);
    }
}
