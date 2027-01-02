using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class PressDisposerStageTests
{
    private static PressDisposer Enter(PackagedStage stage)
    {
        stage.LoadX3(10, 3, levelTest: true, variant: StageVariant.BitAndByteDestroyed);
        var game = stage.Game;
        var boss = Assert.Single(game.Entities.OfType<PressDisposer>());
        var p = game.Player;
        for (int i = 0; i < 500 && !(p.Alive && p.Landed && !p.InputLocked && !p.PlayerSpawning); i++) stage.Tick();
        for (int i = 0; i < 800 && !boss.Control.ConveyorActive; i++)
            stage.Tick(!boss.Alive && !p.CrossingBossDoor ? Keys.RIGHT : Keys.NONE);
        Assert.True(boss.Control.ConveyorActive);
        game.PlayerGodMode = true;
        return boss;
    }

    [Fact]
    public void PressDisposerBlockCarriesRidersAndAllowsWallJumpsWithoutDamage()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        var game = stage.Game;
        var p = game.Player;
        PressDisposerShot? block = null;
        for (int i = 0; i < 160 && block == null; i++)
        {
            game.RNG.UpdateSeed(1);
            stage.Tick();
            block = game.Entities.OfType<PressDisposerShot>().FirstOrDefault(s => s.Alive && s.IsBlock &&
                s.Origin.Y == boss.Room.Y + 176);
        }
        Assert.NotNull(block);
        Assert.Equal(0, block.ContactDamage);
        game.PlayerGodMode = false;
        var hp = p.Health;
        p.Origin = block.Origin - (0, 33);
        p.Velocity = Vector.NULL_VECTOR;
        for (int i = 0; i < 12 && block.GetPlayerSolidContact(p).BlockingSides != Direction.DOWN; i++) stage.Tick();
        Assert.Equal(Direction.DOWN, block.GetPlayerSolidContact(p).BlockingSides);
        var before = p.Origin;
        for (int t = 0; t < 10; t++) stage.Tick();
        Assert.True(p.Landed, $"Player {p.Origin} {p.State}, load {block.Origin}");
        Assert.Equal(before.X + 5, p.Origin.X);
        Assert.Equal(before.Y.Floor(), p.Origin.Y.Floor());
        p.Origin = block.Origin - (23, 9);
        p.Velocity = Vector.NULL_VECTOR;
        for (int t = 0; t < 6; t++) stage.Tick(Keys.RIGHT);
        Assert.Equal(Direction.RIGHT, block.GetPlayerSolidContact(p).WallJumpSide);
        for (int t = 0; t < 6; t++) stage.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.True(p.Velocity.Y < 0);
        Assert.Equal(hp, p.Health);
    }

    [Fact]
    public void PressDisposerFallsOnThePlayerBelowTheRaisedPress()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        var p = stage.Game.Player;
        stage.Game.PlayerGodMode = false;
        p.Invincible = false;
        var hp = p.Health;
        for (int t = 0; t < 80 && hp == p.Health; t++)
        {
            p.Origin = boss.Room + (211, 175);
            stage.Tick();
            if (t == 0) Assert.Equal(PressPhase.Warning, boss.Control.Phase);
        }
        Assert.True(p.Health < hp);
        Assert.True(boss.Control.Phase is PressPhase.Descending or PressPhase.Down);
    }

    [Fact]
    public void PressDisposerFloodUsesAcidPaletteAndAllowsNewDeliveries()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        var game = stage.Game;
        boss.Control.DamageNozzle(32);
        bool sawStream = false, dropped = false;
        for (int t = 0; t < 780 && !dropped; t++)
        {
            game.Player.Origin = boss.Room + (64, 175);
            stage.Tick();
            foreach (var shot in game.Entities.OfType<PressDisposerShot>().Where(s => s.Alive && !s.MarkedToRemove))
            {
                if (boss.Control.Phase == PressPhase.Flooding && shot.Origin == boss.Room + (181, 148) && shot.Visible)
                {
                    Assert.Equal("X3.PressDisposer.Shot", shot.SpriteSheetName);
                    sawStream = true;
                }
                if (boss.Control.Flooded && shot.IsCargo && shot.Origin.Y < boss.Room.Y + 48) dropped = true;
            }
        }
        Assert.True(sawStream);
        Assert.True(boss.Control.Flooded && dropped);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PressDisposerCarriesResidueKeepsCargoBehindTheDispenserAndCrushesIt(bool slots)
    {
        using var stage = new PackagedStage(slots, nativeCameraBounds: true);
        var boss = Enter(stage);
        var game = stage.Game;
        var p = game.Player;
        PressDisposerShot? acid = null, cargo = null;
        bool carried = false, warning = false;
        for (int i = 0; i < 650 && boss.Control.Phase != PressPhase.Down; i++)
        {
            p.Origin = boss.Room + (64, 175);
            stage.Tick();
            var shots = game.Entities.OfType<PressDisposerShot>().Where(s => s.Alive && !s.MarkedToRemove);
            acid ??= shots.FirstOrDefault(s => !s.IsCargo);
            if (acid is { Alive: true } && !carried && acid.Origin.Y == boss.Room.Y + 187)
            {
                var start = acid.Origin;
                stage.Tick();
                stage.Tick();
                Assert.Equal(start + (1, 0), acid.Origin);
                carried = true;
            }
            if (cargo == null && shots.FirstOrDefault(s => s.IsCargo) is { } load)
            {
                cargo = load;
                var dispenser = Assert.Single(game.Entities.OfType<PressDisposerPart>(), s => s.Alive && s.ReleasedQueue == 2);
                Assert.Equal(dispenser.Layer, load.Layer);
                Assert.True(load.Priority < dispenser.Priority, $"Load {load.Priority} dispenser {dispenser.Priority}");
            }
            if (boss.Control.Phase == PressPhase.Warning) warning = true;
        }
        Assert.True(carried && warning);
        Assert.NotNull(cargo);
        Assert.False(cargo.Alive && !cargo.MarkedToRemove);
        Assert.Equal(PressPhase.Down, boss.Control.Phase);
    }
}
