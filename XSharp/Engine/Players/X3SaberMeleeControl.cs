using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 weapon02's flags select the active rectangle independently of
/// the player pose. The beam marker is tested before this update's animation tick.</summary>
[Serializable]
public sealed class X3SaberMeleeControl
{
    private X3SaberAnimation animation = new();
    private byte previousFlags;
    private SnesObjectSlot slot;
    internal byte BeamAttempts { get; private set; }
    private bool right, air;
    public bool Alive { get; private set; }
    public bool EmitBeam { get; private set; }
    public bool FacingRight => right;
    public bool CanDamage => Alive && (animation.Flags & 16) == 0;
    public byte Image => animation.Image;
    public Vector Origin { get; private set; }
    // $01:8DC2 skips the +20 write when contact is disabled.
    internal ushort? HitboxAddress => CanDamage
        ? (ushort)((animation.Snapshot.Zero ? air ? 0xB84B : 0xB837 : air ? 0xB827 : 0xB817)
            + (animation.Flags & 15) * 4) : null;
    public Box Hitbox => HitboxAddress is ushort address ? X3WeaponHitboxes.At(address, right) : Box.EMPTY_BOX;

    public void Initialize(Vector player, bool facingRight, bool airborne) =>
        Initialize(player, facingRight, airborne, default);

    internal void Initialize(Vector player, bool facingRight, bool airborne, SnesObjectSlot allocation, bool zero = false)
    {
        slot = allocation;
        BeamAttempts = 0;
        right = facingRight; air = airborne; Alive = true; previousFlags = 0;
        animation.Select(true, (byte)(air ? 7 : 0), zero);
        Step(player, air, false, true);
    }
    public void Step(Vector player, bool airborne, bool arms, bool ownerValid, bool? facingRight = null)
    {
        EmitBeam = false; if (!Alive) return;
        if (!ownerValid || (animation.Flags & 128) != 0 && animation.Snapshot.Remaining == 1) { Alive = false; return; }
        if (airborne && facingRight.HasValue) right = facingRight.Value;
        byte old = animation.Flags;
        EmitBeam = arms && old != previousFlags && (old & 64) != 0;
        // $01:8D6A increments +3A even when $01:8E07 finds no free slot.
        if (EmitBeam) BeamAttempts++;
        previousFlags = old;
        if (airborne != air)
        {
            air = airborne;
            animation.Select(true, (byte)((air ? 7 : 0) + (old & 15)), animation.Snapshot.Zero);
        }
        animation.Advance(); Origin = slot.ApplyFractions(player);
    }
}
