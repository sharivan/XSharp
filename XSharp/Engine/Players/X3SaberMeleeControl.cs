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
    private bool right, air;
    public bool Alive { get; private set; }
    public bool EmitBeam { get; private set; }
    public bool FacingRight => right;
    public bool CanDamage => Alive && (animation.Flags & 16) == 0;
    public byte Image => animation.Image;
    public Vector Origin { get; private set; }
    public Box Hitbox
    {
        get
        {
            if (!CanDamage) return Box.EMPTY_BOX;
            int index = (animation.Flags & 15) * 4; var boxes = air ? X3SaberData.AirHitboxes : X3SaberData.GroundHitboxes;
            if (index + 3 >= boxes.Length) return Box.EMPTY_BOX;
            int dx = (sbyte)boxes[index], dy = (sbyte)boxes[index + 1];
            return new((right ? -dx : dx, dy), (-boxes[index + 2], -boxes[index + 3]), (boxes[index + 2], boxes[index + 3]));
        }
    }
    public void Initialize(Vector player, bool facingRight, bool airborne)
    {
        right = facingRight; air = airborne; Alive = true; previousFlags = 0;
        animation.Select(true, (byte)(air ? 7 : 0));
        Step(player, air, false, true);
    }
    public void Step(Vector player, bool airborne, bool arms, bool ownerValid, bool? facingRight = null)
    {
        EmitBeam = false; if (!Alive) return;
        if (!ownerValid || (animation.Flags & 128) != 0 && animation.Snapshot.Remaining == 1) { Alive = false; return; }
        if (airborne && facingRight.HasValue) right = facingRight.Value;
        byte old = animation.Flags;
        EmitBeam = arms && old != previousFlags && (old & 64) != 0;
        previousFlags = old;
        if (airborne != air)
        {
            air = airborne; animation.Select(true, (byte)((air ? 7 : 0) + (old & 15)));
        }
        animation.Advance(); Origin = player.RoundToFloor();
    }
}
