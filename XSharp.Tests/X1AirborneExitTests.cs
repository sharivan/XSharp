using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class DefeatRoomBoss : Boss
    {
        public override OriginalGame SoundGame => OriginalGame.X1;
        protected internal override bool UseX1DefeatSequence => Engine.Player.Physics is StrictMegaManXPhysicsProfile;
        protected override void OnCreate() { }
        protected override void PlayExplosionLoop() { }
        public void Award() => FinishExplosion();
    }

    private DefeatRoomBoss DefeatRoom(Probe player)
    {
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("aliveEntities", new EntitySet<Entity>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        PrepareVictorySound();
        var type = typeof(DefeatRoomBoss);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var boss = engine.Entities.Create<DefeatRoomBoss>().Target;
        boss.Alive = true;
        var manager = new LevelTestGameManager(new("stage", () => Stream.Null));
        boss.BossDefeatedEvent += (_, killer) => manager.OnBossDefeated(engine, killer);
        return boss;
    }

    [Theory]
    [InlineData("x1", -4)]
    [InlineData("x1", 3)]
    [InlineData("x1", 0)]
    [InlineData("x1-strict", -4)]
    [InlineData("x1-strict", 3)]
    [InlineData("x1-strict", 0)]
    [InlineData("x2", -4)]
    [InlineData("x3", -4)]
    public void AirborneExitLandsAndReleasesTheAirImageBeforeDeparture(string profile, int speed)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName(profile);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)1);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(engine.PlayerPhysics);
        PutCommandPlayerOnFloor(player);
        var floor = player.Origin.Y;
        if (speed != 0)
        {
            player.Origin -= new Vector(0, 40);
            player.ClearFloorContact();
            if (speed < 0) player.AscendingJump(6);
            else player.Fall();
            player.Velocity = (1, speed);
            Assert.False(player.Landed);
        }
        else Assert.True(player.Landed);
        var boss = DefeatRoom(player);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(engine);
        boss.Die();
        bool strict = boss.UseX1DefeatSequence;
        var held = player.State;
        Assert.Equal(!strict, boss.Exploding);
        for (int i = 0; i < 60; i++)
        {
            effects();
            Assert.True(engine.FreezingSprites);
            if (strict)
            {
                Assert.Equal(PlayerState.BOSS_HOLD, player.State);
                Assert.Equal(held, player.X1SavedController);
                Assert.False(boss.Exploding);
            }
        }
        effects();
        Assert.False(engine.FreezingSprites);
        Assert.True(boss.Exploding);
        Assert.Null(player.X1SavedController);
        Assert.True(player.InputLocked);
        for (int i = 0; i < 100; i++)
            player.Tick(Keys.NONE, true);
        Assert.True(player.Landed);
        Assert.Equal(floor.Floor(), player.Origin.Y.Floor());
        Assert.Equal(PlayerState.STAND, player.State);
        Assert.Null(player.AirPresentation);
        Assert.Null(player.MovementRequestPresentation);
        Assert.Equal("Stand", player.CurrentAnimationName);
        boss.Award();
        Assert.True(player.StageExitActive);
        if (player.X1VictoryActive)
        {
            for (int i = 0; i < 520 && !player.VictoryPosing; i++) player.Tick(Keys.NONE, true);
        }
        else
            engine.DelayedAction();
        Assert.True(player.VictoryPosing);
        Assert.Equal("Victory", player.CurrentAnimationName);
        Assert.Null(player.AirPresentation);
        Assert.Equal(floor.Floor(), player.Origin.Y.Floor());
        for (int i = 0; i < 80 && !player.Teleporting; i++) player.Tick(Keys.NONE, true);
        Assert.True(player.Teleporting);
        player.Tick(Keys.NONE, true);
        Assert.True(player.Origin.Y < floor);
    }
}
