using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void AdvanceBeetron(Beetron beetron)
    {
        beetron.PreThink();
        beetron.DoFrame();
        beetron.PostThink();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void BeetronReviewAlignmentAcceleratesUntilTheIntegerHeightGateOpens(int sign)
    {
        Prepare(typeof(Beetron));
        Floor();
        var player = Target();
        var beetron = (Beetron) Spawn(typeof(Beetron));
        Vector start = beetron.Origin;
        player.Origin = start + (40, sign * 16);
        for (int tick = 1; tick <= 3; tick++)
        {
            AdvanceBeetron(beetron);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(sign * tick * 8)), beetron.Velocity);
            Assert.Equal(start + (0, FixedSingle.FromSubpixels(sign * tick * (tick + 1) * 4)), beetron.Origin);
            Assert.Equal("Move", beetron.CurrentAnimationName);
        }

        // A target exactly eight integer rows away keeps tracking, even when
        // the two subpixel fractions make the actual distance less than eight.
        beetron.Origin = (100.75, 100.75);
        player.Origin = (140, 108);
        AdvanceBeetron(beetron);
        Assert.Equal("Move", beetron.CurrentAnimationName);
        Assert.Equal(FixedSingle.FromSubpixels(sign * 24 + 8), beetron.Velocity.Y);

        Vector before = beetron.Origin;
        player.Origin = (100, 107);
        AdvanceBeetron(beetron);
        Assert.Equal("Attack", beetron.CurrentAnimationName);
        Assert.Equal(Vector.NULL_VECTOR, beetron.Velocity);
        Assert.Equal(before, beetron.Origin);
    }

    [Fact]
    public void BeetronReviewLeftTargetKeepsTrackingAndVerticalContactStopsIt()
    {
        Prepare(typeof(Beetron));
        Floor();
        var player = Target();
        var beetron = (Beetron) Spawn(typeof(Beetron));
        player.Origin = beetron.Origin + (-1, 1);
        AdvanceBeetron(beetron);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(8)), beetron.Velocity);
        Assert.Equal("Move", beetron.CurrentAnimationName);

        player.Origin = (99, 220);
        for (int tick = 0; tick < 100 && !beetron.Landed; tick++)
            AdvanceBeetron(beetron);
        Assert.True(beetron.Landed);
        Assert.Equal(Vector.NULL_VECTOR, beetron.Velocity);
        Vector contact = beetron.Origin;
        AdvanceBeetron(beetron);
        Assert.Equal(contact, beetron.Origin);
        Assert.Equal(Vector.NULL_VECTOR, beetron.Velocity);
    }

    [Fact]
    public void BeetronReviewTrackingCapsVerticalSpeedAfterMotion()
    {
        Prepare(typeof(Beetron));
        Floor();
        Target().Origin = (140, 0);
        var beetron = (Beetron) Spawn(typeof(Beetron));
        beetron.Origin = (100, 164);
        beetron.KillOnOffscreen = false;
        for (int tick = 0; tick < 96; tick++)
            AdvanceBeetron(beetron);
        Assert.Equal(new Vector(0, -3), beetron.Velocity);
        Vector before = beetron.Origin;
        AdvanceBeetron(beetron);
        Assert.Equal(before + (0, FixedSingle.FromSubpixels(-0x308)), beetron.Origin);
        Assert.Equal(new Vector(0, -3), beetron.Velocity);
        Assert.Equal("Move", beetron.CurrentAnimationName);
    }

    [Fact]
    public void BeetronReviewChargeMovesBeforeTheSpeedCapAndTimeoutSkipsMotion()
    {
        var beetron = BeginBeetronCharge();
        Vector expected = beetron.Origin;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        for (int tick = 1; tick < 120; tick++)
        {
            // Tick 43 moves by $408. Each later sweep starts at $400 and adds $18.
            int speed = tick <= 43 ? tick * 0x18 : 0x418;
            expected += (FixedSingle.FromSubpixels(speed), 0);
            AdvanceBeetron(beetron);
            Assert.Equal(expected, beetron.Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(tick <= 42 ? speed : 0x400), 0), beetron.Velocity);
            Assert.Equal("Attack", beetron.CurrentAnimationName);
        }

        AdvanceBeetron(beetron);
        Assert.Equal(expected, beetron.Origin);
        Assert.Equal(Vector.NULL_VECTOR, beetron.Velocity);
        Assert.Equal("Idle", beetron.CurrentAnimationName);
        Assert.Empty(cues);
    }

    [Theory]
    [InlineData(128)]
    [InlineData(240)]
    public void BeetronReviewOrdinaryImpactReversesTheEntireSweepSpeed(int wallX)
    {
        var beetron = BeginBeetronCharge();
        for (int y = 64; y <= 128; y += 16)
            engine.World.ForegroundLayout.AddMap((wallX, y), CollisionData.SOLID);

        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        int tick = 0;
        while (cues.Count == 0 && tick < 80)
        {
            AdvanceBeetron(beetron);
            tick++;
        }

        Assert.Equal(0x22, Assert.Single(cues).Command);
        Assert.Equal(wallX == 240, tick > 43);
        int speed = -(tick <= 43 ? tick * 0x18 : 0x418);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(speed), 0), beetron.Velocity);
        while (speed < 0)
        {
            Vector before = beetron.Origin;
            speed += 0x18;
            AdvanceBeetron(beetron);
            Vector step = new(FixedSingle.FromSubpixels(speed), 0);
            Assert.Equal(step, beetron.Velocity);
            Assert.Equal(before + step, beetron.Origin);
        }

        AdvanceBeetron(beetron);
        Assert.Equal(Vector.NULL_VECTOR, beetron.Velocity);
        Assert.Single(cues);
    }

    private Beetron BeginBeetronCharge()
    {
        Prepare(typeof(Beetron));
        Floor();
        Target().Origin = (123, 100);
        var beetron = (Beetron) Spawn(typeof(Beetron));
        beetron.KillOnOffscreen = false;
        // Keep the extended right edge clear of the near wall at 128.
        beetron.Origin = (68, 100);
        Vector start = beetron.Origin;
        for (int tick = 0; tick <= 23; tick++)
        {
            AdvanceBeetron(beetron);
            Assert.Equal(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X2 ? "Original" : "Attack",
                beetron.CurrentAnimationName);
            Assert.Equal(tick == 0 ? 0 : tick <= 22 ? 3 : 5, beetron.BodyProgram);
            Assert.Equal(Vector.NULL_VECTOR, beetron.Velocity);
            Assert.Equal(start, beetron.Origin);
        }
        return beetron;
    }
}
