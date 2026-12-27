using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(4, 2, 4, 0)]
    [InlineData(180, 8, 6, 1)]
    public void X2CapsuleCaptureKeepsSubpixelsAndReturnsToTheBuster(
        byte counter, byte chargePhase, byte paletteIndex, byte stock)
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => Assert.Fail("Capture fired the selected weapon."));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        player.RestoreNativeBusterCharge(new(counter, chargePhase, stock, 0, paletteIndex, stock, stock));
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X2CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X2CapsulePlayerScene)) { Called = true };
        actions[typeof(WeaponPolicyProbeShot).AssemblyQualifiedName!] = new(typeof(WeaponPolicyProbeShot)) { Called = true };
        var shot = PolicyProjectile(player, "charge-a");
        var scene = engine.Entities.Create<X2CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        scene.Spawn();
        player.ClearFloorContact();

        // Moth Stage (capsule), samples 80 and 81. Complete the ordinary player
        // movement first. Only the integer X word is replaced by $29:952A.
        player.Origin = new(FixedSingle.FromSubpixels(407918), FixedSingle.FromSubpixels(297487));
        player.Velocity = new(FixedSingle.FromSubpixels(885), 1);
        player.Origin += player.Velocity;
        var velocity = player.Velocity;
        scene.RequestCaptureAt(1600);
        scene.ApplyPaletteResource(0x100);
        Assert.True(scene.InitializeInCurrentUpdate);
        Assert.False(shot.MarkedToRemove);
        scene.NotifySpawn();
        scene.PostSpawn();

        Assert.False(scene.InitializeInCurrentUpdate);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(409827), FixedSingle.FromSubpixels(297743)), player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.True(player.InputLocked && player.Invincible);
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.True(shot.MarkedToRemove && !shot.Visible);
        Assert.Equal(new SnesBusterChargeControl.State(counter, 0, 0, 0, paletteIndex), player.NativeBusterChargeState);
        Assert.Equal(X2CapsulePlayerScene.ScenePhase.AcquisitionWait, scene.Phase);
        Assert.Equal((ushort)0x100, scene.PaletteState?.PlayerResource);
        Assert.Null(scene.AcquisitionState);
        var firstWait = scene.AdvancePlayerControl(player);
        Assert.Equal(Vector.NULL_VECTOR, firstWait.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, firstWait.Motion);
    }
}
