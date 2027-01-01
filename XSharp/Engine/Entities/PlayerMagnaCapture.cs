using System.Linq;

using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities;

/// <summary>Encounter-owned cumulative restrictions, restored with the boss.</summary>
public interface IMagneticDrainSource
{
    int MagneticDrain { get; }
}

public partial class Player
{
    // Encounter-local state. Never edit the equipped armor, shared physics or
    // buster profiles to implement an effect that ends at boss defeat.
    public int MagneticDrain => Engine?.Boss is IMagneticDrainSource source ? source.MagneticDrain : 0;

    // $0A34 (+$5C) stores the control magnitude. Pre-walk and slopes
    // adjust only the ground velocity. A jump can then carry that speed.
    public int MagneticResistance
    {
        get
        {
            var speed = baseHSpeed;
            if (Physics is MegaManX2PhysicsProfile && Walking &&
                (speed == Physics.PreWalkingSpeed || speed == Physics.SlopeWalkingSpeed1 || speed == Physics.SlopeWalkingSpeed2))
                speed = Physics.WalkingSpeed;
            return speed.Abs.RawValue / (FixedSingle.RAW_ONE / 256);
        }
    }

    public void CancelMagneticCharge() => CancelBusterCharge();

    public void ShowMagneticCapture(Entity owner) => ShowCapturedHurtPose(owner);

    public void ShowCapturedHurtPose(Entity owner)
    {
        if (owner == null || CaptureOwner != owner) return;
        // Use the hurt image without applying damage or starting recoil.
        CurrentAnimation = GetAnimation(PlayerState.TAKING_DAMAGE, false);
        CurrentAnimation?.Start(0);
        Animating = false;
    }

    // $08:B6EC and $08:B79F compare outstanding shots to $0A3F.
    private bool MagneticShotBlocked => MagneticDrain >= 2 &&
        (shots > 0 || Engine.ActivePlayerWeapons(this).Any(weapon => weapon.BlocksWeaponSwitch));

    // $04:B6D1 writes both side contacts at once. $08:9436 consumes
    // them on the next player tick, including the asymmetric -3 boundary.
    internal void ApplyMagneticContacts(int drain)
    {
        if (drain >= 3 && (Velocity.X < -3 || Velocity.X >= 3))
            solidContactSides |= Direction.BOTH_HORIZONTAL;
    }

    internal void ApplyMagneticJumpLimit(int drain)
    {
        if (drain >= 4 && Velocity.Y <= -5 && !NoClip)
            Velocity = (Velocity.X, FixedSingle.FromSubpixels(-0x380));
    }
}
