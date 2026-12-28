using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void AdvanceMechaArm(MechaArm arm, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            arm.PreThink();
            arm.DoFrame();
            arm.PostThink();
        }
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(0x40, true)]
    [InlineData(0x100, false)]
    public void MechaArmImportsTheLowByteAsCarryDirection(int source, bool left)
    {
        var args = MechaArm.Data.PlacementParameters((ushort) source, (100, 100));
        Assert.Equal(left, args.GetType().GetProperty(nameof(MechaArm.CarriesLeft))!.GetValue(args));
        Assert.Null(args.GetType().GetProperty("Subtype"));
    }

    [Theory]
    [InlineData(47, 0, true)]
    [InlineData(-48, 0, false)]
    [InlineData(0, -47, true)]
    [InlineData(0, 48, false)]
    public void MechaArmArmsAfterThreeUpdatesAndScansTheClawInsteadOfTheBase(int dx, int dy, bool tracks)
    {
        Prepare(typeof(MechaArm));
        var player = Target();
        player.Origin = (100 + dx, 190 + dy);
        var arm = (MechaArm) Spawn(typeof(MechaArm));
        arm.KillOnOffscreen = false;
        Assert.False(arm.UsesGenericController);
        Assert.False(arm.Definition.Profile.Grab);
        Assert.Equal(new Vector(100, 100), arm.Origin);
        Assert.Equal(new Vector(100, 190), arm.CurrentAnimation.DrawOrigin);
        for (int i = 1; i <= 5; i++)
        {
            Assert.Equal(new Vector(100, 100 + 14 * i), arm.GetAnimation(i).DrawOrigin);
            Assert.Equal(13, arm.GetAnimation(i).CurrentFrame);
        }
        AdvanceMechaArm(arm, 3);
        Assert.Equal(0, arm.CurrentAnimation.CurrentFrame);
        AdvanceMechaArm(arm);
        Assert.Equal(tracks ? 1 : 0, arm.CurrentAnimation.CurrentFrame);
        Assert.False(player.IsCaptured);
        player.Origin = (100, 100);
        AdvanceMechaArm(arm);
        Assert.Equal(0, arm.CurrentAnimation.CurrentFrame);
        Assert.Equal(Vector.NULL_VECTOR, arm.Velocity);
    }

    [Theory]
    [InlineData(false, 0, "Song-19")]
    [InlineData(true, 0, "Song-19")]
    [InlineData(false, 9, "Song-29")]
    [InlineData(true, 9, "Song-29")]
    public void MechaArmFreezesTheLinksThenCarriesAndReleasesOnTheSelectedSide(bool left, ushort stage, string context)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        Prepare(typeof(MechaArm));
        var player = Target();
        player.Origin = (100, 186);
        var arm = (MechaArm) Spawn(typeof(MechaArm));
        arm.KillOnOffscreen = false;
        arm.CarriesLeft = left;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;

        AdvanceMechaArm(arm, 3);
        Assert.False(player.IsCaptured);
        AdvanceMechaArm(arm);
        Assert.Same(arm, player.CaptureOwner);
        Assert.Empty(requests);
        AdvanceMechaArm(arm);
        Assert.Equal(50, arm.HoldRemaining);
        var grip = Assert.Single(requests);
        Assert.Equal((OriginalGame.X2, 0x73, context), (grip.Game, (int)grip.Command, grip.Context));
        Assert.Equal(1, arm.CurrentAnimation.CurrentFrame);
        AdvanceMechaArm(arm, 3);
        Assert.Equal(4, arm.CurrentAnimation.CurrentFrame);
        AdvanceMechaArm(arm, 4);
        Assert.Equal(1, arm.CurrentAnimation.CurrentFrame);
        AdvanceMechaArm(arm, 42);
        Assert.Equal(1, arm.HoldRemaining);
        Assert.Equal(new Vector(100, 198), player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        AdvanceMechaArm(arm);
        Assert.Equal(0, arm.HoldRemaining);
        Assert.Equal(new Vector(100, 190), arm.CurrentAnimation.DrawOrigin);

        int sign = left ? -1 : 1;
        for (int i = 0; i < 80 && player.IsCaptured; i++)
            AdvanceMechaArm(arm);
        Assert.False(player.IsCaptured);
        Assert.False(player.InputLocked);
        Assert.InRange((player.Origin.X.Floor() - 100) * sign, 57, 64);
        Assert.Equal(32, player.Health.Floor());
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Single(requests, r => r.Command == 0x73);
        player.Origin = (100, 100);
        AdvanceMechaArm(arm, 80);
        Assert.Equal(new Vector(100, 190), arm.CurrentAnimation.DrawOrigin);
        Assert.Equal(0, arm.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void MechaArmRejectsLockedInputAndReleasesOnlyItsOwnCaptureOnRemoval()
    {
        Prepare(typeof(MechaArm));
        var player = Target();
        player.Origin = (100, 186);
        player.InputLocked = true;
        var arm = (MechaArm) Spawn(typeof(MechaArm));
        arm.KillOnOffscreen = false;
        AdvanceMechaArm(arm, 5);
        Assert.False(player.IsCaptured);
        Assert.True(player.InputLocked);
        player.InputLocked = false;
        AdvanceMechaArm(arm, 2);
        Assert.Same(arm, player.CaptureOwner);
        var other = (MechaArm) Spawn(typeof(MechaArm));
        other.Kill();
        Assert.Same(arm, player.CaptureOwner);
        arm.Kill();
        Assert.False(player.IsCaptured);
        Assert.False(player.InputLocked);
    }
}
