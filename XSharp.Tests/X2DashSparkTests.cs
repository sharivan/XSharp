using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private PlayerWeaponController X2DashObserver()
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(SnesObjectPoolController), typeof(PlayerWeaponController),
            typeof(NativeWallSlideDust), typeof(NativeDashSpark), typeof(NativeDashDust) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        var effects = engine.GetSpriteSheetByName("X Effects");
        effects.AddFrameSquence("WallSlideEffect").AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, 4, true);
        var row = effects.GetFrameSequence("DashSparkEffect");
        for (int i = 1; i < 7; i++) row.AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, 2);
        var observer = engine.Entities.Create<PlayerWeaponController>(new { EnableNativeDust = true }).Target;
        observer.AlignLogicClock(0);
        return observer;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2DashSparkUsesTheFourthAirMovementAndChecksTheOwnersActionOnTheNextVisit(bool burner, bool left)
    {
        Probe player;
        X2SpeedBurnerWeapon? shot = null;
        if (burner)
        {
            (player, shot) = LaunchBurnerInAir(left);
            Assert.False(shot.DispatchingAirBurner);
        }
        else
        {
            PrepareX2Boots();
            player = CapturePlayer();
            player.ApplyConsolePhysics(engine.PlayerPhysics);
            player.Origin = (128, 160);
            player.ClearFloorContact();
            player.Fall();
            player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        }
        var observer = X2DashObserver();
        void Move(Keys keys)
        {
            observer.BeforePlayerUpdate(player);
            player.Tick(keys, burner);
            observer.AfterPlayerMotion(player);
            if (shot != null) AdvanceSpecialSlot(shot);
        }
        for (int age = 1; age <= 4; age++)
        {
            Move(burner ? Keys.NONE : Keys.DASH);
            Assert.True(burner ? shot!.Burning : player.AirDashing);
            if (burner) Assert.True(shot!.DispatchingAirBurner);
            Assert.Empty(engine.Entities.OfType<NativeDashDust>());
            if (age < 4) Assert.Empty(engine.Entities.OfType<NativeDashSpark>());
        }

        var spark = Assert.Single(engine.Entities.OfType<NativeDashSpark>());
        var anchor = player.PixelOrigin;
        Assert.Equal(anchor, spark.Origin);
        Assert.Equal(!left, spark.FacingRight);
        spark.NotifySpawn();
        spark.PostSpawn();
        Assert.False(spark.Visible);
        var visit = typeof(NativeDashSpark).GetMethod("OnThink", BindingFlags.NonPublic | BindingFlags.Instance)!;
        Move(burner ? Keys.NONE : Keys.DASH);
        visit.Invoke(spark, null);
        Assert.Equal(burner, spark.MarkedToRemove);
        if (burner) return;
        Assert.Equal(anchor, spark.Origin);
        Assert.NotEqual(anchor, player.PixelOrigin);
        Move(Keys.NONE);
        Assert.False(player.AirDashing);
        visit.Invoke(spark, null);
        Assert.True(spark.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void X2DashSparkOppositeIdleDashStillAttemptsSmokeBeforeTheExit(byte phase, bool emitted)
    {
        PrepareX2Boots();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        player.ConfirmFloorContact();
        var observer = X2DashObserver();
        observer.AlignLogicClock(phase);
        var origin = player.Origin;
        observer.BeforePlayerUpdate(player);
        player.Tick(Keys.LEFT | Keys.DASH);
        observer.AfterPlayerMotion(player);
        Assert.True(player.PostDashing);
        Assert.True(player.HorizontalDashPresentation is { Sequence: "PreDashing", Image: 54, Ticks: 2 });
        Assert.Equal(origin, player.Origin);
        Assert.Empty(engine.Entities.OfType<NativeDashSpark>());
        var dust = engine.Entities.OfType<NativeDashDust>().SingleOrDefault();
        Assert.Equal(emitted, dust != null);
        if (emitted) Assert.Equal(origin + (0, 15), dust!.Origin);
    }
}
