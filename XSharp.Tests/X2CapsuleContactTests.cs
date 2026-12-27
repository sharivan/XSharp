using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2CapsuleImportedBodyWaitsForTheLastAirStepAndInitializesItsSceneOnce()
    {
        var capsule = PrepareMothCapsule(true);
        engine.RestoreOpenX2Capsule(OpenMothCapsule(remaining: 8));
        // The headless player supplies the free-flight motion at the start of
        // the actor pass. The body computes contact, queues the scene and owns
        // its acquisition. No controller input or future actor data is imported.
        engine.UpdatePlayerPhysicsBeforeActors = false;
        engine.UpdatePlayerWeaponsAfterPlayer = false;
        var player = engine.Player;
        player.Origin = new(FixedSingle.FromSubpixels(406148), FixedSingle.FromSubpixels(297167));

        void Advance(int downwardSpeed)
        {
            player.Velocity = new(FixedSingle.FromSubpixels(885), FixedSingle.FromSubpixels(downwardSpeed));
            player.Origin += player.Velocity;
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            capsule.PreThink();
            engine.AdvanceEntityControllers(false);
            capsule.PostThink();
        }

        Advance(128);
        Assert.Equal(X2ArmorCapsuleWorldControl.Phase.Open, capsule.X2ControlState!.Value.Phase);
        Advance(192);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(407918), FixedSingle.FromSubpixels(297487)), player.Origin);
        Assert.Equal(X2ArmorCapsuleAcquisitionControl.Phase.Begin, capsule.X2ControlState!.Value.Acquisition!.Value.Phase);
        Assert.False(capsule.Acquiring || player.InputLocked);
        Assert.Empty(engine.Entities.OfType<X2CapsulePlayerScene>());

        Advance(256);
        var scene = Assert.Single(engine.Entities.OfType<X2CapsulePlayerScene>());
        Assert.True(scene.Alive && capsule.Acquiring && player.InputLocked);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(409827), FixedSingle.FromSubpixels(297743)), player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(885), 1), player.Velocity);
        Assert.Equal(20, capsule.X2ControlState!.Value.Acquisition!.Value.Remaining);
        Assert.Equal(X2PlayerWaitControl.Phase.Pending, scene.WaitState!.Value.Phase);
        Assert.Equal((ushort)0x100, scene.PaletteState!.Value.PlayerResource);
        Assert.Null(scene.AcquisitionState);
    }
}
