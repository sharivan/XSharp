using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1CapsulePlayerTests
{
    [Fact]
    public void GroundBlinkUsesEveryRetainedFrameDurationBeforeLooping()
    {
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x1-capsule-player-source.json")));
        var script = source.RootElement.GetProperty("animations").EnumerateArray().Single(a => a.GetProperty("name").GetString() == "Ground");
        var frames = script.GetProperty("entries").EnumerateArray().SelectMany(e => Enumerable.Repeat(e.GetProperty("image").GetByte(), e.GetProperty("duration").GetInt32())).ToArray();
        var wait = new X1PlayerWaitControl();
        for (int tick = 0; tick < frames.Length * 3; tick++)
            Assert.Equal(frames[tick % frames.Length], wait.Advance(new(true, 0, 0)).Image);
    }

    [Fact]
    public void AirWaitKeepsItsPoseAndDoesNotApplyX3TerminalClamping()
    {
        var wait = new X1PlayerWaitControl(); wait.Advance(new(false, 123, -800));
        for (int i = 0; i < 80; i++)
        {
            var step = wait.Advance(new(false, 123, 1472, 7));
            Assert.Equal(((short)116, (short)1536), (step.MotionX, step.MotionY));
            Assert.Equal(step.MotionY, step.VelocityY); Assert.Equal((byte)27, step.Image);
            Assert.Equal((byte)4, wait.Snapshot.Remaining);
        }
        var ground = wait.Advance(new(true, 500, 320));
        Assert.Equal(((short)500, (short)320, (short)0), (ground.VelocityX, ground.VelocityY, ground.MotionY));
        Assert.True(ground.GroundPose);
        var lost = wait.Advance(new(false, 500, 320));
        Assert.True(lost.GroundPose); Assert.Equal(X1PlayerWaitControl.Phase.Reinitialize, wait.Snapshot.Phase);
        Assert.Equal((byte)79, wait.Snapshot.Remaining);
        var reset = wait.Advance(new(false, 500, 320));
        Assert.False(reset.GroundPose); Assert.Equal(((short)0, (short)0), (reset.VelocityX, reset.VelocityY));
    }

    [Fact]
    public void WaitSnapshotsKeepAllGroundBlinkAndSupportTransitions()
    {
        var wait = new X1PlayerWaitControl(); short vx = 500, vy = -300;
        for (int tick = 0; tick < 700; tick++)
        {
            if (tick == 650) wait.Cancel();
            var json = new X1PlayerWaitControl(); json.Restore(JsonSerializer.Deserialize<X1PlayerWaitControl.State>(JsonSerializer.Serialize(wait.Snapshot)));
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(wait); bytes.Position = 0;
            var restored = Assert.IsType<X1PlayerWaitControl>(binary.ReadObject()); binary.Resolve();
            var input = new X1PlayerWaitControl.Input(tick is >= 40 and < 450 or >= 480, vx, vy);
            var step = wait.Advance(input);
            Assert.Equal(step, restored.Advance(input)); Assert.Equal(step, json.Advance(input));
            Assert.Equal(wait.Snapshot, restored.Snapshot); Assert.Equal(wait.Snapshot, json.Snapshot);
            vx = step.VelocityX; vy = step.VelocityY;
        }
        Assert.False(wait.Active); var before = wait.Snapshot;
        Assert.Throws<ArgumentException>(() => wait.Restore(before with { Phase = (X1PlayerWaitControl.Phase)99 }));
        Assert.Equal(before, wait.Snapshot);
    }

    [Theory]
    [InlineData(false, 59, 10)] [InlineData(true, 10, 0)]
    public void CelebrationAndCrystalUseOldNativeMarkersAndPreserveBinaryContinuation(bool crystal, int endTick, int markerTick)
    {
        var animation = new X1CapsulePlayerAnimation(crystal); int markers = 0;
        for (int tick = 1; tick <= endTick; tick++)
        {
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(animation); bytes.Position = 0;
            var restored = Assert.IsType<X1CapsulePlayerAnimation>(binary.ReadObject()); binary.Resolve();
            var json = new X1CapsulePlayerAnimation(crystal); json.Restore(animation.Snapshot);
            var step = animation.Advance();
            Assert.Equal(step, restored.Advance()); Assert.Equal(step, json.Advance());
            if (step.CrystalAndSound) markers++;
            Assert.Equal(tick == markerTick, step.CrystalAndSound);
            Assert.Equal(tick == endTick, step.Finished);
        }
        Assert.Equal(crystal ? 0 : 1, markers); Assert.Equal(default, animation.Advance());
    }
}
