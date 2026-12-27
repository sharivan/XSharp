using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void SnowShooterWithoutNativeSlotsKeepsImmediateInitialization()
    {
        engine.UseOriginalObjectSlots = false;
        var body = PrepareSnowShooter();
        for (int tick = 0; tick < 68; tick++)
            TickSnowShooter(body);
        var shot = Assert.Single(engine.Entities.OfType<SnowShooterShot>());
        Assert.True(shot.InitializeInCurrentUpdate);
        Assert.Equal((ushort)0, shot.CameraEventSlotAddress);
    }

    // $87:DFCD (USA 1.0) allocates $23. $87:8968 is a separate visit.
    // Penguin Stage ending, Rev 1: 302 pending, 303 initialized, first move 304.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PenguinEndingShotWaitsForItsOwnPassBeforeSoundAndMovement(bool right)
    {
        var body = PrepareSnowShooter();
        engine.UseOriginalObjectSlots = true;
        engine.Player.Origin = (right ? 200 : 0, 100);
        body.OriginalControl.Initialize(body.Origin, engine.Player.Origin);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        for (int tick = 0; tick < 68; tick++)
            TickSnowShooter(body);

        var shot = Assert.Single(engine.Entities.OfType<SnowShooterShot>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        var origin = new Vector(100, 116);
        var speed = new Vector(right ? 4 : -4, 0);
        Assert.False(shot.InitializeInCurrentUpdate);
        Assert.Equal((ushort)0x1428, shot.CameraEventSlotAddress);
        Assert.False(pool.IsVacant(0));
        Assert.True(shot.Spawning);
        Assert.False(shot.Alive || shot.Visible);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, shot.Direction);
        Assert.Equal(origin, shot.Origin);
        Assert.Equal(speed, shot.Velocity);
        Assert.DoesNotContain(cues, c => c.Command == 0x34);

        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        StepScenery(shot);
        shot.PostThink();
        Assert.True(shot.Alive && shot.Visible);
        Assert.Equal(origin, shot.Origin);
        Assert.Equal(64, shot.OriginalControl.Remaining);
        Assert.Single(cues, c => c.Command == 0x34);
        for (int step = 1; step <= 22; step++)
        {
            TickSnowShooter(shot);
            Assert.Equal(origin + new Vector(step * (right ? 4 : -4), 0), shot.Origin);
            Assert.Equal(speed, shot.Velocity);
            Assert.Equal(64 - step, shot.OriginalControl.Remaining);
            Assert.True(shot.Visible && !shot.MarkedToRemove);
        }
        Assert.Single(cues, c => c.Command == 0x34);
        if (right)
            return;

        // Relative X is -31 before the final move. $82:80B4 rejects -35.
        engine.Camera.SetOrigin(128 + 43, 128, false);
        TickSnowShooter(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(new Vector(8, 116), shot.Origin);
        Assert.True(pool.IsVacant(0));
        Assert.Equal((ushort)0, shot.CameraEventSlotAddress);
    }
}
