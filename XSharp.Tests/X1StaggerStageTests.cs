using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1StaggerStageTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MammothLandingLaunchesBeforeStartingTheGroundWait(bool strict)
    {
        using var stage = new PackagedStage(strict) { ProfileOverride = strict ? PlayerProfile.X1Strict : PlayerProfile.X1 };
        stage.LoadX1(4, 2, levelTest: true);
        var game = stage.Game;
        var boss = Assert.IsType<Mammoth>(game.Boss);
        var p = game.Player;
        for (int i = 0; i < 1500 && p.X1StaggerRemaining == 0; i++)
        {
            p.Invincible = true;
            stage.Tick(i >= 330 && !boss.Alive ? Keys.RIGHT : Keys.NONE);
        }
        Assert.True(p.IsEncounterHeldBy(boss) && p.X1StaggerRemaining == 30,
            $"Boss {boss.Alive} {boss.Origin}, X {p.Origin} {p.State} {p.InputLocked}, count {p.X1StaggerRemaining}");
        var hp = p.Health;
        var y = p.Origin.Y;
        for (int t = 1; t <= 62; t++)
        {
            p.Invincible = true;
            stage.Tick(Keys.JUMP);
            Assert.NotEqual("TakingDamage", p.CurrentAnimation.FrameSequenceName);
            int? pose = t switch { < 3 => 0, < 6 => 1, < 32 => 2, < 62 => 2 + ((t - 31) >> 1 & 1), _ => null };
            Assert.Equal(pose, p.StaggerPoseIndex);
            int count = System.Math.Min(30, 62 - t);
            Assert.True(p.X1StaggerRemaining == count, $"t{t}, {p.Origin} {p.Velocity} step {p.X1StaggerStep} count {p.X1StaggerRemaining}");
            if (t < 6) Assert.Equal(8, p.X1StaggerStep);
            if (t == 6) Assert.Equal(-864, (int)(p.Velocity.Y * 256));
            if (t == 7) Assert.Equal(-800, (int)(p.Velocity.Y * 256));
            if (t == 19) Assert.Equal(21 * 256 + 32, (int)((y - p.Origin.Y) * 256));
            if (t == 32) Assert.Equal(6, p.X1StaggerStep);
        }
        Assert.False(p.InputLocked);
        Assert.Equal(hp, p.Health);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void StaggerAllowsRealDamageWithoutFlashingOrGrantingProtection(int profile)
    {
        using var stage = new PackagedStage(true, keepFrames: true)
        {
            ProfileOverride = profile switch
            {
                0 => PlayerProfile.X1Strict, 1 => PlayerProfile.X1, 2 => PlayerProfile.X2, _ => PlayerProfile.X3
            }
        };
        var raster = X2StageRaster.Attach(stage.Game);
        stage.LoadX1(4, 2, levelTest: true);
        var boss = Assert.IsType<Mammoth>(stage.Game.Boss);
        var p = stage.Game.Player;
        // Avoid body damage before the stomp. Drop protection before the
        // first $36 visit and stay clear of the boss on the moving belt.
        for (int i = 0; i < 1500 && p.X1StaggerRemaining == 0; i++)
        {
            p.Invincible = true;
            stage.Tick(i >= 330 && !boss.Alive ? Keys.RIGHT : Keys.NONE);
        }
        Assert.True(p.IsEncounterHeldBy(boss));
        p.Invincible = false;
        p.Origin = (7971, p.Origin.Y);
        p.UpdatePartition(true);
        var row = p.CurrentAnimation.SpriteSheet.GetFrameSequence("Stagger");
        Assert.Equal(4, row.Count);
        stage.Game.StageSize = (256, 224);
        stage.Game.DrawScale = 1;
        using var pass = new SnesPassCapture(stage.Game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        var hp = p.Health;
        for (int t = 1; t <= 35; t++)
        {
            stage.Tick();
            Assert.False(p.IsDamageImmune || p.Blinking || p.TakingDamage,
                $"t{t} invincible {p.Invincible}, blinking {p.Blinking}, hurt {p.TakingDamage}, HP {hp}->{p.Health}, X {p.Origin}, boss {boss.Origin}");
            Assert.Equal(hp, p.Health);
            int expected = t <= 2 ? 0 : t < 6 || profile >= 2 ? 1 : t is 33 or 34 ? 3 : 2;
            Assert.Equal(expected, p.StaggerPoseIndex);
            raster.StartActorPlane();
            p.Render(null!);
            var actual = raster.Scanout().ToArray();
            Assert.True(actual.Any(pixel => pixel != 0));
            raster.StartActorPlane();
            if (!stage.Game.RenderPlayerArmor(p.CurrentAnimation, null!, row[expected]))
                p.CurrentAnimation.Render(null!, row[expected]);
            Assert.True(actual.AsSpan().SequenceEqual(raster.Scanout()), $"Wrong stun pixels at t{t}");
        }
        boss.Hurt(p, 2);
        Assert.True(p.Health < hp);
        Assert.Null(p.StaggerPoseIndex);
        stage.Tick();
        Assert.False(p.IsEncounterHeldBy(boss));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DRexLastRecoveryVisitRequiresAnAirborneWallContact(bool air)
    {
        using var stage = new PackagedStage(true);
        var room = X1DRexStageTests.Enter(stage);
        var p = stage.Game.Player;
        for (int t = 1; t < 246; t++) stage.Tick();
        p.Invincible = true;
        p.Origin = (4382, 671);
        p.Velocity = Vector.NULL_VECTOR;
        for (int t = 0; t < 18; t++) stage.Tick(Keys.LEFT);
        if (air)
        {
            for (int t = 0; t < 18; t++) stage.Tick(Keys.LEFT | Keys.JUMP);
            for (int t = 0; t < 30 && !p.WallSliding; t++) stage.Tick(Keys.LEFT);
            Assert.True(p.WallSliding);
        }
        else Assert.True(p.Landed && p.BlockedLeft);
        var lower = room.Platform;
        typeof(DRexLower).GetProperty("Action", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(lower, LowerAction.Traverse);
        typeof(DRexLower).GetProperty("Step", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(lower, 4);
        typeof(DRexLower).GetProperty("Ticks", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(lower, 1);
        stage.Tick(Keys.LEFT);
        Assert.Equal(0, lower.Step);
        Assert.Equal(air ? 30 : 0, p.X1StaggerRemaining);
    }
}
