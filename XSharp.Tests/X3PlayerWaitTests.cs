using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3PlayerWaitTests
{
    [Fact]
    public void OrdinaryCapsuleMessagesNeverRequestThePlayerSpeakingIdle()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "Capsules", "ArmorCapsuleDialogueX3.json")));
        int messages = 0;
        foreach (var message in manifest.RootElement.GetProperty("Messages").EnumerateArray())
        {
            var text = new X3CapsuleDialogueTextControl(Convert.FromHexString(message.GetProperty("Program").GetString()!));
            byte highest = 0;
            for (int tick = 0; text.Active && tick < 20000; tick++)
            {
                text.Advance(new(StartHeld: true, Frame: unchecked((byte)tick)));
                highest = System.Math.Max(highest, text.Snapshot.Visible);
                Assert.InRange(text.Snapshot.Visible, (byte)0, (byte)1);
            }
            Assert.False(text.Active); Assert.Equal((byte)1, highest); messages++;
        }
        Assert.Equal(11, messages);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void WaitInitializationHasNoMotionAndOnlyAirInitializationClearsSpeed(bool floor)
    {
        var control = new X3PlayerWaitControl();
        Assert.False(control.Waiting);
        var step = control.Advance(new(floor, 640, 192, 1472));
        Assert.True(control.Waiting); Assert.True(step.ResetMovement);
        Assert.Equal((short)0, step.MotionX); Assert.Equal((short)0, step.MotionY);
        Assert.Equal(floor ? (short)640 : (short)0, step.VelocityX);
        Assert.Equal(floor ? (short)192 : (short)0, step.VelocityY);
        Assert.Equal(floor ? (byte)0 : (byte)27, step.Image);
    }

    [Fact]
    public void AirWaitMovesWithGravityBeforeClampingStoredTerminalSpeed()
    {
        var control = new X3PlayerWaitControl(); control.Advance(new(false, 0, 0, 1472));
        var step = control.Advance(new(false, 123, 1440, 1472, 4));
        Assert.Equal((short)119, step.MotionX); Assert.Equal((short)119, step.VelocityX);
        Assert.Equal((short)1504, step.MotionY); Assert.Equal((short)1472, step.VelocityY);
        Assert.False(step.GroundPose);
    }

    [Fact]
    public void FloorContactAndSupportLossEachKeepTheirOwnTransitionUpdate()
    {
        var control = new X3PlayerWaitControl(); control.Advance(new(false, 0, 0, 1472));
        var landed = control.Advance(new(true, 55, 320, 1472));
        Assert.True(landed.GroundPose); Assert.Equal((short)320, landed.VelocityY);
        Assert.Equal((short)0, landed.MotionY);
        var lost = control.Advance(new(false, 55, 320, 1472));
        Assert.True(lost.GroundPose); Assert.Equal((short)0, lost.MotionY);
        Assert.Equal(X3PlayerWaitControl.Phase.Reinitialize, control.Snapshot.Phase);
        var initializeAir = control.Advance(new(false, 55, 320, 1472));
        Assert.False(initializeAir.GroundPose); Assert.Equal((short)0, initializeAir.MotionY);
        Assert.Equal((short)0, initializeAir.VelocityY);
        Assert.Equal((short)64, control.Advance(new(false, 0, 0, 1472)).MotionY);
    }

    [Fact]
    public void IdleBlinkAndAlternateIdleUseTheExtractedDurations()
    {
        var control = new X3PlayerWaitControl(); control.Advance(new(true, 0, 0, 1472));
        for (int tick = 0; tick < 79; tick++) Assert.Equal((byte)0, control.Advance(new(true, 0, 0, 1472)).Image);
        Assert.Equal((byte)1, control.Advance(new(true, 0, 0, 1472)).Image);
        Assert.Equal((byte)0, control.Advance(new(true, 0, 0, 1472, AlternateIdle: true)).Image);
        Assert.Equal((byte)7, control.Snapshot.Remaining); //Select then advance on the same grounded update.
        for (int tick = 0; tick < 6; tick++) control.Advance(new(true, 0, 0, 1472, AlternateIdle: true));
        Assert.Equal((byte)99, control.Advance(new(true, 0, 0, 1472, AlternateIdle: true)).Image);
    }

    [Fact]
    public void ReleaseIsASeparateOwnedNeutralUpdate()
    {
        var control = new X3PlayerWaitControl(); control.Advance(new(true, 100, 200, 1472));
        control.RequestRelease(); Assert.True(control.Active && control.Waiting);
        var released = control.Advance(new(true, 100, 200, 1472));
        Assert.True(released.Released && released.ResetMovement);
        Assert.Equal((short)0, released.VelocityX); Assert.Equal((short)0, released.VelocityY);
        Assert.Equal((short)0, released.MotionX); Assert.Equal((short)0, released.MotionY);
        Assert.False(control.Active || control.Waiting);
    }

    [Fact]
    public void EveryPhaseAndAnimationBoundaryContinuesThroughBinaryAndJsonSnapshots()
    {
        var control = new X3PlayerWaitControl(); short vx = 500, vy = 300;
        for (int tick = 0; tick < 700; tick++)
        {
            if (tick == 650) control.RequestRelease();
            var restored = new X3PlayerWaitControl();
            restored.Restore(JsonSerializer.Deserialize<X3PlayerWaitControl.State>(JsonSerializer.Serialize(control.Snapshot)));
            using var stream = new MemoryStream(); using var binary = new BinarySerializer(stream);
            binary.WriteObject(control); stream.Position = 0;
            var copied = Assert.IsType<X3PlayerWaitControl>(binary.ReadObject()); binary.Resolve();
            var input = new X3PlayerWaitControl.Input(tick is >= 40 and < 450 or >= 480, vx, vy, 1472, AlternateIdle: tick >= 200);
            var expected = control.Advance(input);
            Assert.Equal(expected, restored.Advance(input)); Assert.Equal(expected, copied.Advance(input));
            Assert.Equal(control.Snapshot, restored.Snapshot); Assert.Equal(control.Snapshot, copied.Snapshot);
            vx = expected.VelocityX; vy = expected.VelocityY;
        }
        var before = control.Snapshot;
        Assert.Throws<ArgumentException>(() => control.Restore(before with { Phase = (X3PlayerWaitControl.Phase)99 }));
        Assert.Equal(before, control.Snapshot);
    }
}
