using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Bosses.X2.AgileFlyerPhase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void AgileFlyerSwitchesBetweenOrdinaryFlashAndReflectingWeaponRows()
    {
        var boss = SelectAgileAction(0);
        for (int i = 0; i < 38; i++)
        {
            Assert.Equal(128, AgileFlyer.Response(0, i));
            Assert.Equal(i switch { 4 => 8, 7 => 128, 29 => 1, _ => 0 }, AgileFlyer.Response(5, i));
            Assert.Equal(i switch
            {
                0 or 1 or 2 or 4 or 6 or 15 or 29 => 1,
                3 or 13 or 22 => 2,
                _ => 128
            }, AgileFlyer.Response(30, i));
        }
        Assert.Equal(0, AgileFlyer.Response(30, 38));
        new AgileAttack(5) { Alive = true }.Hurt(boss, 8);
        Assert.Equal(32, boss.Health.Floor());
        var lemon = new AgileAttack(0) { Alive = true };
        lemon.Hurt(boss, 99);
        TickAgile(boss);
        Assert.Equal((31, 59, 5), (boss.Health.Floor(), boss.Control.Flash, boss.Control.Receiver));
        lemon.Hurt(boss, 99);
        Assert.Equal(31, boss.Health.Floor());
        new AgileAttack(4) { Alive = true }.Hurt(boss, 1);
        TickAgile(boss);
        Assert.Equal((23, 59), (boss.Health.Floor(), boss.Control.Flash));
        TickAgile(boss, 58);
        Assert.Equal((1, 5), (boss.Control.Flash, boss.Control.Receiver));
        TickAgile(boss);
        Assert.Equal((0, 30), (boss.Control.Flash, boss.Control.Receiver));
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void AgileFlyerWaitsForDialogueAndOneArmReplyBeforeTheCommonVictory(bool shown, bool text)
    {
        var boss = SelectAgileAction(shown ? (byte)0 : (byte)0xAA, text);
        if (shown) TickAgile(boss, 22);
        var left = boss.LeftArm!;
        var right = boss.RightArm!;
        Assert.Equal(shown, left.Visible && right.Visible);
        boss.Health = 1;
        new AgileAttack(0) { Alive = true }.Hurt(boss, 1);
        TickAgile(boss);
        Assert.Equal((0, Phase.Defeat), (boss.Health.Floor(), boss.Control.Phase));
        Assert.True(engine.Player.InputLocked && engine.Player.Invincible);
        TickAgile(boss, 30);
        Assert.Equal((Phase.Defeat, 1), (boss.Control.Phase, boss.Control.Timer));
        TickAgile(boss);
        Assert.Equal(Phase.Dialogue, boss.Control.Phase);
        if (text)
        {
            var hud = Assert.Single(engine.Entities.OfType<X2CapsuleDialogueHUD>());
            Assert.Equal(0x38, hud.InitialMessageId);
            hud.InputOverride = Keys.START;
            TickAgile(boss, 2);
            Assert.Equal(Phase.Dialogue, boss.Control.Phase);
            Assert.False(boss.Exploding);
            AssertFortressFade(boss, started: false);
            for (int i = 0; i < 300 && hud.DialogueSignals.Printing; i++) StepCrystalRoom(hud);
            Assert.False(hud.DialogueSignals.Printing);
        }
        TickAgile(boss);
        Assert.Equal(Phase.Retiring, boss.Control.Phase);
        Assert.False(boss.Control.Retired);
        TickAgile(boss);
        Assert.Equal(shown ? (2, 3) : (0, 0), (left.RetirementBursts, right.RetirementBursts));
        if (shown) TickAgile(boss, 30);
        Assert.False(boss.Control.Retired);
        TickAgile(boss);
        Assert.True(boss.Control.Retired);
        Assert.True(left.MarkedToRemove || !left.Alive);
        Assert.True(right.MarkedToRemove || !right.Alive);
        TickAgile(boss);
        Assert.Equal(Phase.Victory, boss.Control.Phase);
        TickAgile(boss, 61);
        Assert.False(boss.Exploding);
        TickAgile(boss);
        Assert.True(boss.Exploding);
        AssertFortressFade(boss, started: true);
        Assert.Equal(0, boss.ExplodingFrameCounter);
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 4).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Boss Defeated", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Boss Defeated"] = 0 });
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        TickAgile(boss, 581);
        Assert.Equal(0, defeats);
        TickAgile(boss);
        Assert.Equal(1, defeats);
    }

    [Fact]
    public void AgileFlyerWaitsForTheLastArmSlotThenRestoresThePendingCameraOnAbandonment()
    {
        var boss = EnterAgileRoom();
        engine.Camera.NoConstraints = engine.NoCameraConstraints = false;
        engine.Camera.FocusOn = engine.Player;
        var type = typeof(CentipedeCamera);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var controller = engine.Entities.Create<CentipedeCamera>().Target;
        controller.Spawn();
        engine.CompleteGameplaySpawns();
        controller.PreThink();
        controller.DoFrame();
        var previous = new Box(2816, 2880, 512, 416);
        controller.OnCameraConstraintsRequested(previous);
        Assert.Equal(previous, controller.RequestedSceneBounds);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0xD18, 64, 15).Pool;
        for (int i = 0; i < 13; i++) Assert.True(pool.TryAllocate(8800 + i, out _));
        TickAgile(boss, 5);
        Assert.Equal(Phase.Linking, boss.Control.Phase);
        Assert.Equal(new Box(3072, 3072, 256, 224), controller.RequestedSceneBounds);
        Assert.Equal(0, pool.FreeCount);
        pool.Release(8800, new Vector(0.25, 0.5));
        TickAgile(boss);
        Assert.Equal(Phase.Descending, boss.Control.Phase);
        Assert.Equal(0xD18, boss.RightArm!.NativeSlot);
        Assert.Equal(2, engine.Entities.OfType<AgileFlyerArm>().Count());
        boss.Kill();
        Assert.Equal(3, pool.FreeCount);
        Assert.Equal(previous, controller.RequestedSceneBounds);
        Assert.False(boss.ControlsBackground);
        Assert.False(engine.Player.InputLocked || engine.Player.Invincible || engine.BossIntroducing);
    }
}
