using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Probe = XSharp.Tests.LadderGapPhysicsTests.Probe;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Probe PrepareX2Captive()
    {
        PrepareFacingSprite<Probe>("X", "TakingDamage", 27);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (var name in new[] { "Stand", "Walking", "Falling", "GoingUp", "Landing" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4, true);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.EnableDamage();
        player.Origin = (100, 186);
        player.Walk(Direction.RIGHT);
        Set("player", engine.Entities.GetReferenceTo((Player)player));
        return player;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MechaArmRequestsTheTwoCellCaptureScriptAndDropsIntoFreeFall(bool left)
    {
        Prepare(typeof(MechaArm));
        var player = PrepareX2Captive();
        var arm = (MechaArm) Spawn(typeof(MechaArm));
        arm.KillOnOffscreen = false;
        arm.CarriesLeft = left;
        AdvanceMechaArm(arm, 4);
        Assert.Same(arm, player.CaptureOwner);
        Assert.Equal("Walking", player.CurrentAnimationName);
        for (int tick = 1; tick <= 40; tick++)
        {
            player.Tick(Keys.RIGHT | Keys.JUMP, true);
            AdvanceMechaArm(arm);
            Assert.Equal("TakingDamage", player.CurrentAnimationName);
            Assert.Equal(tick <= 8 ? 0 : 4, player.CurrentAnimation.CurrentFrame);
            Assert.False(player.TakingDamage);
            Assert.Equal(16, player.Health.Floor());
        }
        for (int tick = 0; tick < 100 && player.IsCaptured; tick++)
        {
            player.Tick(Keys.NONE, true);
            AdvanceMechaArm(arm);
        }
        Assert.False(player.IsCaptured);
        Assert.True(player.Falling);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Theory]
    [InlineData(16)]
    [InlineData(1)]
    public void GatorBiteRequestsTheHurtCommandOnlyForSurvivingHits(int life)
    {
        var player = PrepareX2Captive();
        player.Health = life;
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (Type type in new[] { typeof(WheelGator), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var boss = engine.Entities.Create<WheelGator>().Target;
        boss.Alive = true;
        var handle = typeof(WheelGator).GetMethod("HandleCapture", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action<Player, WheelGatorControl.Result>>(boss);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var input = new WheelGatorControl.Input(0, 0, 128, 120, RoomReady: true);
        for (int i = 0; i < 800 && boss.Control.Current != WheelGatorControl.Phase.Ambush; i++)
            boss.Control.Advance(input, () => 0);
        Assert.Equal(WheelGatorControl.Phase.Ambush, boss.Control.Current);
        // The CP3 approach misses twice. Capture occurs on the third rising step.
        for (int i = 0; i < 2; i++)
            Assert.False(boss.Control.Advance(input, () => 0).Signals.HasFlag(WheelGatorControl.Signal.Capture));
        handle(player, boss.Control.Advance(input with { CaptureContact = true }, () => 0));
        Assert.Same(boss, player.CaptureOwner);
        Assert.Equal(0x70, Assert.Single(requests).Command);
        var damageTicks = new List<int>();
        for (int t = 1; t <= 400 && player.IsCaptured; t++)
        {
            int health = player.Health.Floor();
            player.Tick(Keys.NONE, true);
            if (t is 1 or 8 or 9 or 171 or 175 or 197)
            {
                var pose = Assert.IsType<Player.X1AirPose>(player.X2CapturePresentation);
                Assert.Equal(t is 9 or 175 ? 0x34 : 0x33, pose.Image);
            }
            handle(player, boss.Control.Advance(input with { Buttons = (ushort)(damageTicks.Count == 3 ? 0x8000 : 0) }, () => 0));
            if (health != player.Health.Floor())
            {
                damageTicks.Add(t);
                Assert.Equal(health - 1, player.Health.Floor());
                if (player.Health == 0) break;
            }
        }
        if (life == 1)
        {
            Assert.Equal(0, player.Health.Floor());
            Assert.Equal(new[] { 170 }, damageTicks);
            Assert.DoesNotContain(requests, request => request.Command == 0x0D);
            return;
        }
        Assert.Equal(new[] { 170, 234, 298 }, damageTicks);
        Assert.Equal(new byte[] { 0x70, 0x0D, 0x0D, 0x0D }, requests.Select(r => r.Command));
        Assert.False(player.IsCaptured);
        Assert.True(player.Falling);
    }
}
