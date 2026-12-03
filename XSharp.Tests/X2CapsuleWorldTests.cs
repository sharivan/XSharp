using System.Text.Json;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X2ArmorCapsuleWorldControl;

namespace XSharp.Tests;

public sealed class X2CapsuleWorldTests
{
    [Theory]
    [InlineData(1, ArmorParts.Body, 1600, 1154, 1408, 1024, 655)]
    [InlineData(6, ArmorParts.Helmet, 3744, 1426, 3680, 1280, 578)]
    [InlineData(7, ArmorParts.Legs, 7112, 4802, 6912, 4640, 653)]
    [InlineData(8, ArmorParts.Arms, 1480, 658, 1280, 512, 815)]
    public void OrdinaryBodyRoutesRetainSourcePlacementAndNestedBinaryContinuation(int stage, ArmorParts part,
        int x, int y, int cx, int cy, int acquisitionTicks)
    {
        var control = new Control(stage);
        Assert.Equal((x, y, cx, cy, part), (control.OriginX, control.OriginY, control.CameraTargetX, control.CameraTargetY, control.Part));
        Assert.Equal(stage == 7 ? 0x1640 : (int?)null, control.InitialCameraMinimumX);
        int rising = 0, acquisitions = 0, lights = 0, captures = 0, completed = 0;
        for (int tick = 0; tick < 1000 && control.Snapshot.Phase != Control.Phase.WaitForDespawn; tick++)
        {
            if (control.Snapshot.Phase == Control.Phase.Rising) rising++;
            if (control.Snapshot.Phase == Control.Phase.Acquiring) acquisitions++;
            var input = new Control.Input(OuterContact: true, InnerContact: true, CameraSettled: tick > 7,
                MaterialAtRiseProbe: rising < 3 ? (byte)0x33 : (byte)0x32);
            var copy = new Control(stage); copy.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            var step = control.Advance(input, () => true, () => 31);
            Assert.Equal(JsonSerializer.Serialize(step), JsonSerializer.Serialize(copy.Advance(input, () => true, () => 31)));
            if (step.Requests.HasFlag(Control.Request.CreateHologram)) lights++;
            if (step.Requests.HasFlag(Control.Request.CapturePlayer)) captures++;
            if (step.Requests.HasFlag(Control.Request.CompleteAcquisition)) completed++;
            if (tick % 71 == 0)
            {
                using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
                binary.WriteObject(control); bytes.Position = 0;
                var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
                Assert.Equal(control.Snapshot, restored.Snapshot); control = restored;
            }
        }
        Assert.Equal(Control.Phase.WaitForDespawn, control.Snapshot.Phase);
        Assert.Equal(acquisitionTicks, acquisitions); Assert.Equal((1, 1, 1), (lights, captures, completed));
        Assert.Equal(stage == 7 ? y - 6 : y, control.OriginY);
        Assert.True(control.Advance(new(Despawn: true)).Remove); Assert.False(control.Active);
    }
    [Fact]
    public void RisingTestsMaterial33BeforeMovingAndRequestsShakeOnlyOnce()
    {
        var control = new Control(7); Assert.False(control.Advance().Draw);
        var first = control.Advance(new(MaterialAtRiseProbe: 0x33));
        Assert.Equal((byte)0x40, first.ShakeAmplitude); Assert.Equal(-2, first.MotionY);
        Assert.Equal(Control.Phase.Rising, control.Snapshot.Phase);
        Assert.Null(control.Advance(new(MaterialAtRiseProbe: 0x33)).ShakeAmplitude);
        var last = control.Advance(new(MaterialAtRiseProbe: 0x32));
        Assert.Equal(-2, last.MotionY); Assert.Equal(Control.Phase.Idle, control.Snapshot.Phase);
        Assert.Equal(4796, control.OriginY);
    }
    [Fact]
    public void OwnedRewardsSuppressedContactsAndCameraWaitDoNotEnterAcquisition()
    {
        var owned = new Control(8, true); Assert.True(owned.Advance().Remove);
        Assert.Equal(default, owned.Advance());
        var control = new Control(8); control.Advance();
        for (int i = 0; i < 50; i++) control.Advance(new(InteractionSuppressed: true, OuterContact: true, InnerContact: true));
        Assert.Equal(Control.Phase.Idle, control.Snapshot.Phase);
        Assert.True(control.Advance(new(OuterContact: true)).Requests.HasFlag(Control.Request.EnterScene));
        var before = control.Snapshot;
        for (int i = 0; i < 50; i++) control.Advance(new(InnerContact: true));
        Assert.Equal(before, control.Snapshot);
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(11));
        Assert.Throws<ArgumentException>(() => control.Restore(before with { Animation = 8 }));
        Assert.Equal(before, control.Snapshot);
    }
}
