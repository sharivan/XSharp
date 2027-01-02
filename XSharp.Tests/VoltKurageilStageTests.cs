using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class VoltKurageilStageTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SecondDoorLeadsToAFallThenThePortsMeterAndBattle(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX3(11, 2, levelTest: true);
        var engine = stage.Game;
        var boss = Assert.IsType<VoltKurageil>(engine.Boss);
        var door = Assert.Single(engine.Entities.OfType<BossDoor>(), d => d.Origin.X == 4344);
        int openings = 0, closings = 0;
        door.OpeningEvent += _ => openings++;
        door.Closed += _ => closings++;
        for (int i = 0; i < 360 && engine.Player is not
             { Alive: true, PlayerSpawning: false, State: PlayerState.STAND }; i++) stage.Tick();
        Assert.Equal(PlayerState.STAND, engine.Player.State);

        var music = new List<(OriginalGame, byte)>();
        engine.NativeMusicRequested += (game, cue) => music.Add((game, cue));
        bool entered = false, dropped = false, resumed = false;
        int? transitionRemaining = null;
        int fills = 0, transition = 0;
        for (int i = 0; i < 900 && !boss.Control.Fighting; i++)
        {
            var prior = engine.Player.Origin;
            int fill = boss.Control.Fill;
            stage.Tick(Keys.RIGHT);
            var player = engine.Player;
            if (player.ScriptedWalking && player.Origin.Y > prior.Y)
            {
                Assert.Equal(PlayerState.FALL, player.State);
                Assert.Equal(prior.X, player.Origin.X);
                Assert.True(player.InputLocked);
                dropped = true;
            }
            if (dropped && player.ScriptedWalking && player.Walking && player.Landed)
                resumed = true;
            if (!boss.Alive) continue;
            if (boss.Control.Phase is KurageilPhase.Entrance or KurageilPhase.Approach or KurageilPhase.Transition)
            {
                Assert.Equal(StagePaletteDirection.ToBlack, boss.Flash.Direction);
                Assert.True(boss.Flash.Background);
                Assert.False(boss.Flash.IncludesObject(4));
                if (player.ScriptedWalking) Assert.Equal(31, boss.Flash.Steps);
                if (boss.Control.Phase == KurageilPhase.Entrance)
                    Assert.Equal(System.Math.Min(31, 32 - boss.Control.Timer), boss.Flash.Steps);
            }
            else Assert.False(boss.Flash.Active);
            if (!boss.Control.Fighting)
                Assert.Equal((OriginalGame.X3, (byte)0x27), Assert.Single(music));
            if (!entered)
            {
                if (player.ScriptedWalking)
                {
                    Assert.Equal(0, transitionRemaining);
                    entered = true;
                }
                else
                {
                    Assert.True(player.InputLocked);
                    Assert.False(boss.Visible || boss.HealthHUD.Visible);
                    if (transitionRemaining is int ticks) Assert.Equal(ticks - 1, boss.Control.Timer);
                    else Assert.InRange(boss.Control.Timer, 31, 32);
                    transitionRemaining = boss.Control.Timer;
                }
            }
            if (boss.Control.Phase == KurageilPhase.Transition)
            {
                Assert.Equal(0, boss.Control.Fill);
                Assert.False(boss.HealthHUD.Visible);
                transition++;
            }
            if (boss.Control.Fill != fill)
            {
                Assert.True(boss.HealthHUD.Visible);
                Assert.Equal(++fills, boss.Control.Fill);
                Assert.True(player.InputLocked);
            }
        }
        Assert.Equal(1, openings);
        Assert.Equal(1, closings);
        Assert.True(entered && dropped && resumed);
        Assert.Equal(33, transition);
        Assert.Equal(32, fills);
        Assert.True(boss.Control.Fighting);
        Assert.False(engine.Player.InputLocked);
        Assert.Equal(5, engine.Entities.OfType<KurageilAttachment>().Count(p => p.Alive));
        Assert.Equal([(OriginalGame.X3, (byte)0x27), (OriginalGame.X3, (byte)0x1A)], music);
    }
}
