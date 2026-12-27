using XSharp.Engine.Players;
using Xunit;
using Acquisition = XSharp.Engine.Players.X2ArmorCapsuleAcquisitionControl;
using World = XSharp.Engine.Players.X2ArmorCapsuleWorldControl;

namespace XSharp.Tests;

public sealed class X2CapsuleMovieTests
{
    [Theory]
    [InlineData(1, 1154)]
    [InlineData(6, 1426)]
    [InlineData(7, 4796)]
    [InlineData(8, 658)]
    public void InnerContactArmsAcquisitionBeforeTheNextBodyDispatch(int stage, ushort y)
    {
        // Moth Stage (capsule), samples 79..82. $29:94E0 advances the open
        // animation on contact. $29:9522 takes the pad on the next dispatch.
        var control = new World(stage);
        control.Restore(new(stage, false, World.Phase.Open, y, false, 2, 0, 8, null));
        var before = control.Advance(new(InteractionSuppressed: true, InnerContact: true));
        Assert.Equal(World.Request.None, before.Requests);
        Assert.Equal(World.Phase.Open, control.Snapshot.Phase);
        Assert.Equal(7, control.Snapshot.AnimationRemaining);

        var contact = control.Advance(new(InnerContact: true));
        Assert.Equal(World.Phase.Acquiring, control.Snapshot.Phase);
        Assert.Equal(Acquisition.Phase.Begin, control.Snapshot.Acquisition!.Value.Phase);
        Assert.Equal(World.Request.None, contact.Requests);
        Assert.Null(contact.Acquisition);
        Assert.Equal(6, control.Snapshot.AnimationRemaining);
        Assert.Equal(10, contact.Image);

        var resumed = new World(stage);
        resumed.Restore(control.Snapshot);
        var capture = resumed.Advance(default, () => false, () => 0);
        Assert.Equal(World.Request.CapturePlayer, capture.Requests);
        Assert.Equal(Acquisition.Boundary.BeginAcquisition, capture.Acquisition!.Value.Boundary);
        Assert.Equal(20, resumed.Snapshot.Acquisition!.Value.Remaining);
        Assert.Equal(6, resumed.Snapshot.AnimationRemaining);
        var warmup = resumed.Advance(new(InnerContact: true), () => false, () => 0);
        Assert.Equal(World.Request.None, warmup.Requests);
        Assert.Equal(19, resumed.Snapshot.Acquisition!.Value.Remaining);
        Assert.Equal(6, resumed.Snapshot.AnimationRemaining);
    }
}
