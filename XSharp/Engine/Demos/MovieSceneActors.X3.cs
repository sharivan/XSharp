using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Demos;

internal static partial class MovieSceneActors
{
    private static object X3(Entity actor) => actor switch
    {
        PaletteAnimation { X3PauseSelector: byte selector } => new { pauseSelector = selector },
        PaletteAnimation p when p.CameraEventSlotAddress is >= 0x1818 and < 0x1D18 =>
            Palette(p, BaseEngine.X3PaletteStarts),
        ChangeDynamicPropertyTrigger trigger => DynamicPropertyState(trigger),
        BackgroundScrollTrigger scroll => new { side = ObservedSide(scroll) },
        X3GravityWellPlatform deck => new
        {
            animationCursor = deck.Light.Cursor, animationRemaining = deck.Light.Remaining,
            animationFrame = deck.Light.Frame
        },
        ChargingEffect { HasX3ParticleSlot: true } particles => new
        {
            dispatch = 1, particleStage = particles.NativeParticleStage,
            particleImage = particles.NativeParticleImage,
            animationScript = Players.X3ChargeParticleState.Cursor(particles.NativeParticleImage),
            animationRemaining = 1, queue = particles.ReleasedQueue, drawFlags = particles.X3Particle.Flags,
            facingRight = particles.Direction == Direction.RIGHT,
            chargeSample = particles.X3Particle.Sample, weapon = particles.X3Particle.Selection
        },
        HeartTank { X3PlacedHeart: true } heart => new { queue = heart.ReleasedQueue, heart.Collected },
        VerticalLift lift => new { lift.Travel, lift.InTransit, lift.Returning, lift.Delay, queue = lift.ReleasedQueue },
        VerticalLiftMotor motor => new { animationFrame = motor.Image, animationRemaining = motor.Remaining, queue = motor.ReleasedQueue },
        ArmorCapsule { ControlState: { } world } capsule => new
        {
            capsulePhase = world.Phase.ToString(), queue = capsule.ReleasedQueue, world.AnimationRemaining,
            animationFrame = world.Animation >= 0
                ? Players.X3CapsuleWorldData.Animations[world.Animation][world.Entry].Image : (byte?)null,
            animationFlags = world.Animation >= 0
                ? Players.X3CapsuleWorldData.Animations[world.Animation][world.Entry].Flags : (byte?)null
        },
        X3ArmorCapsuleHologramEffect { ControlState: { } light } hologram => new
        {
            capsulePhase = light.Phase.ToString(), queue = hologram.ReleasedQueue, light.AnimationRemaining,
            animationFrame = light.Animation >= 0
                ? Players.X3CapsuleHologramData.Animations[light.Animation][light.Entry].Image : (byte?)null,
            animationFlags = light.Animation >= 0
                ? Players.X3CapsuleHologramData.Animations[light.Animation][light.Entry].Flags : (byte?)null
        },
        Entities.HUD.X3CapsuleDialogueHUD { WindowState: { } window, CameraEventSlotAddress: >= 0x1818 and < 0x1D18 }
            => new { dispatch = 0x2A, windowPhase = window.Phase.ToString(), window.HalfWidth, window.HalfHeight },
        X3BusterTrailEffect trail => new { trail.Ordinal },
        X3WeaponImpact impact => new { queue = impact.ReleasedQueue },
        NativeX3Buster shot => new { dispatch = shot.WeaponId, controller = shot.OriginalState, queue = shot.ReleasedQueue },
        X3ArmOrbWeapon orb => new { dispatch = orb.NativeWeaponIndex, controller = orb.OriginalState },
        X3CrossShotWeapon cross => new { dispatch = cross.NativeWeaponIndex, controller = cross.OriginalState },
        X3FrostShieldWeapon shield => FrostShieldState(shield),
        X3TornadoFangWeapon drill => TornadoFangState(drill),
        X3FrostTrail ice => new { queue = ice.ReleasedQueue, animationRemaining = ice.Remaining },
        _ => null
    };

    private static object FrostShieldState(X3FrostShieldWeapon shield)
    {
        var control = shield.TraceController;
        return new
        {
            // $01:BD43 creates $21/$80. The child still uses the charged
            // attack's damage column, which is not its actor selector.
            dispatch = shield.Charged && shield.Detached ? 0x21 : shield.NativeWeaponIndex,
            routine = control?.Routine, phase = control?.Phase, timer = control?.Timer,
            animationFrame = control?.Image, animationRemaining = control?.Remaining
        };
    }

    private static object TornadoFangState(X3TornadoFangWeapon drill)
    {
        if (drill.Charged)
        {
            var state = drill.ChargedState;
            return new
            {
                dispatch = drill.NativeWeaponIndex,
                age = state.Alive ? (int?)state.Age : null,
                contacts = state.Alive ? (int?)state.ContactClock : null,
                graphicsClock = state.Alive ? (int?)state.GraphicsClock : null,
                animationFrame = state.Alive ? (int?)state.Image : null
            };
        }
        var ordinary = drill.OrdinaryState;
        return new
        {
            dispatch = drill.NativeWeaponIndex,
            phase = ordinary.Alive ? (int?)ordinary.Phase : null,
            admission = ordinary.Alive ? (int?)ordinary.Admission : null,
            motionRow = ordinary.Alive ? (int?)ordinary.MotionRow : null,
            motionTimer = ordinary.Alive ? (int?)ordinary.MotionTimer : null,
            timer = ordinary.Alive ? (int?)ordinary.Timer : null,
            contactsRemaining = ordinary.Alive ? (int?)ordinary.Contacts : null,
            disabled = ordinary.Alive ? (int?)ordinary.Disabled : null,
            animationFrame = ordinary.Alive ? (int?)ordinary.Image : null,
            animationRemaining = ordinary.Alive ? (int?)ordinary.Remaining : null,
            animationScript = ordinary.Alive ? (int?)ordinary.Animation : null
        };
    }
}
