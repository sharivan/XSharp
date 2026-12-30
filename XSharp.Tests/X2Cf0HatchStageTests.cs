using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X2Cf0HatchStageTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ArrivalAtTheFloorDoorKeepsTheBeamAndHandsOffToAPlayableFall(bool charged)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(0, 2);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)15, OriginalGame.X2));
        var held = charged ? Keys.SHOT : Keys.NONE;
        for (int i = 0; i < 480 && game.Player?.CrossingBossDoor != true; i++) stage.Tick(held);
        var x = game.Player;
        Assert.NotNull(x);
        Assert.True(x.CrossingBossDoor);
        Assert.Equal(PlayerState.SPAWN, x.State);
        Assert.Equal(736, x.Origin.Y.Floor());
        byte? count = x.NativeWeaponChargeCounter;
        if (charged) Assert.True(count >= 80);
        for (int i = 0; i < 320 && x.CrossingBossDoor; i++)
        {
            Assert.True(x.PlayerSpawning && x.InputLocked);
            Assert.Equal("Spawn", x.CurrentAnimationName);
            stage.Tick(held);
        }

        Assert.False(x.CrossingBossDoor);
        Assert.Equal(PlayerState.FALL, x.State);
        Assert.False(x.PlayerSpawning);
        Assert.Equal(0, x.Velocity.Y.RawValue);
        Assert.Equal(811 * 256 + 192, x.Origin.Y.RawValue >> 8);
        Assert.True(x.GetGravity() > 0);
        var boss = Assert.Single(game.Entities.OfType<Mechaniloid>(), enemy => enemy.Alive);
        for (int i = 0; i < 600 && boss.Control.State != MechaniloidControl.Phase.Battle; i++)
        {
            Assert.True(x.InputLocked);
            Assert.False(x.Shooting);
            Assert.Equal(count, x.NativeWeaponChargeCounter);
            stage.Tick(held);
        }
        Assert.Equal(MechaniloidControl.Phase.Battle, boss.Control.State);
        Assert.False(x.InputLocked);
        Assert.True(x.Landed && x.Standing);
        Assert.Equal(1183, x.Origin.Y.Floor());
        Assert.Equal(count, x.NativeWeaponChargeCounter);
        if (!charged)
        {
            // Jump into a live part. Leaving the arrival flag set also
            // disables gravity during recoil, carrying X to the ceiling.
            var health = x.Health;
            for (int tick = 0; tick < 75 && x.Health == health; tick++)
                stage.Tick(Keys.RIGHT | (tick is >= 14 and < 43 ? Keys.JUMP : Keys.NONE));
            Assert.True(x.Health < health && x.TakingDamage);
            Assert.True(x.Velocity.Y < 0 && x.GetGravity() > 0);
            bool descending = false;
            for (int i = 0; i < 55 && !x.Landed; i++)
            {
                stage.Tick();
                descending |= x.Velocity.Y > 0;
            }
            Assert.True(descending && x.Landed);
            for (int i = 0; i < 6; i++) stage.Tick();
        }

        var left = x.Origin.X;
        for (int i = 0; i < 10; i++) stage.Tick(Keys.LEFT | held);
        Assert.True(x.Origin.X < left);
        Assert.False(x.Shooting);
        stage.Tick(charged ? Keys.NONE : Keys.SHOT);
        Assert.True(x.Shooting);
    }
}
