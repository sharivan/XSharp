using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

[Serializable]
public sealed class X3SaberBeamControl
{
    private X3SaberAnimation animation = new();
    private SnesObjectSlot slot;
    private bool right;
    private byte wait, cycles;
    private bool upsideDown;
    public bool Alive { get; private set; }
    public bool Attached { get; private set; }
    public bool CanDamage => Alive && !Attached;
    public bool DamagePulse { get; private set; }
    // $01:8EB6 does not submit a sprite, even on the update that
    // decrements +37 to zero. Drawing resumes in $01:8EC3.
    public bool Visible { get; private set; }
    public bool UpsideDown => upsideDown;
    public bool FacingRight => right;
    public Vector Origin { get; private set; }
    public byte Image => animation.Image;
    public Vector Velocity => Attached ? Vector.NULL_VECTOR : new(FixedSingle.FromSubpixels(right ? 0x800 : -0x800), 0);
    internal const ushort HitboxAddress = 0xB85F;
    public Box Hitbox => X3WeaponHitboxes.At(HitboxAddress, right);

    public void Initialize(Vector sword, bool facingRight) => Initialize(sword, facingRight, default);

    internal void Initialize(Vector sword, bool facingRight, SnesObjectSlot allocation)
    {
        slot = allocation;
        right = facingRight;
        Origin = slot.ApplyFractions(sword) + new Vector(right ? 32 : -32, 0);
        Visible = true;
        Alive = true; Attached = false; wait = cycles = 0; upsideDown = false; animation.Select(true, 14);
    }
    public void Step(bool inArea, Vector target = default, bool targetAlive = true)
    {
        DamagePulse = false;
        Visible = false;
        if (!Alive) return;
        if (Attached)
        {
            // 01:8EB6 returns for fourteen updates without following, drawing or
            // advancing the script. The following update enters its attached phase.
            if (wait != 0) { wait--; return; }
            if (!targetAlive) { Alive = false; return; }
            // $01:8F26 still branches to $02:D636 on the fourth terminal.
            Visible = true;
            // $01:8F07 writes the target's integer position, preserving +04/+07.
            animation.Advance(); Origin = slot.ApplyFractions(target);
            if ((animation.Flags & 128) != 0)
            {
                if (--cycles == 0) { Alive = false; return; }
                DamagePulse = (animation.Flags & 64) != 0;
                // $01:8F28 toggles bit 6 on all three damaging terminals.
                right = !right;
                if (cycles == 2) upsideDown = true;
            }
            return;
        }
        if (!inArea) { Alive = false; return; }
        Visible = true;
        Origin += Velocity; animation.Advance();
    }
    public void Hit(bool targetKilled)
    {
        if (!Alive || Attached || targetKilled) return;
        // 04:CF7B..CF9D handles an ordinary surviving receiver too, not just
        // a boss: weapon04 becomes05 and retains a reference to that receiver.
        Visible = false;
        Attached = true; wait = 14; cycles = 4; animation.Select(true, 16);
    }
}
