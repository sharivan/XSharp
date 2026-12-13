using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 effect 10/00. $02:F36F follows the integer coordinates
/// of the detached projectile before checking the last animation marker.</summary>
[Serializable]
internal sealed class X3FrostTrailControl
{
    private X3WeaponAnimation animation = new();
    private SnesObjectSlot slot;
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public Vector Origin { get; private set; }
    public byte Image => animation.Frame;
    public byte Remaining => animation.Remaining;

    public void Begin(SnesObjectSlot allocation, Vector emitter)
    {
        slot = allocation;
        Origin = slot.ApplyFractions(emitter);
        animation.Set(0x10, 16);
        Alive = true;
        Visible = false;
    }

    public void Step(Vector emitter)
    {
        if (!Alive) return;
        Origin = slot.ApplyFractions(emitter);
        if (animation.Marker)
        {
            Alive = Visible = false;
            return;
        }
        Visible = true;
        animation.Advance();
    }
}
