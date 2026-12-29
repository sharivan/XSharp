using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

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
        WaitForFloor(stage);
        Assert.True(engine.TryEnterDopplerRoom(8));
        for (int i = 0; i < 120 && !engine.BossBattle; i++) stage.Tick();
        var refight = Assert.IsType<CrushCrawfish>(engine.Boss);
        doctor = Assert.Single(engine.Entities.OfType<DoctorDoppler>());
        Assert.False(doctor.Spawning || doctor.Alive);
        Assert.False(doctor.Flash.Active);
        Assert.True(refight.Alive);
    }

    private static void WaitForFloor(PackagedStage stage)
    {
        for (int i = 0; i < 360 && stage.Game.Player is not
            { Alive: true, PlayerSpawning: false, State: PlayerState.STAND }; i++) stage.Tick();
        Assert.Equal(PlayerState.STAND, stage.Game.Player.State);
    }

    [Fact]
    public void TheDoorRunsTheDoctorSceneAndOnlyTheReplyEndsTheBattle()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 2);
        var engine = stage.Game;
        var doctor = Assert.IsType<DoctorDoppler>(engine.Boss);
        WaitForFloor(stage);
        // Supply the door handoff. Let the camera column admit the helper
        // before the locked camera and second door start the encounter.
        engine.Camera.FocusOn = null;
        // Actor $48/01 is at x=2512. Scan its entering 32-pixel column
        // before entering the room. A camera jump past it skips the marker.
        engine.Player.Origin = (2336, 1207);
        engine.Camera.SetOrigin(2336, 1152, false);
        stage.Tick();
        engine.Player.Origin = (2368, 1207);
        engine.Camera.SetOrigin(2368, 1152, false);
        for (int i = 0; i < 10 && !doctor.Flash.Active; i++) stage.Tick();
        Assert.Equal(new StagePaletteFlashStep(0, StagePaletteDirection.FromBlack), doctor.Flash);
        engine.Player.Origin = (2624, 1207);
        engine.Camera.SetOrigin(2688, 1152, false);
        engine.StartBossBattle();
        Assert.True(engine.BossBattle);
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
    }
}
