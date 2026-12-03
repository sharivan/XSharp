using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 USA83:8DAF..8E9C. Motion and animation have no dependency on
/// rendering, audio or entity allocation. One Step is one admitted weapon update.</summary>
[Serializable]
public sealed class X1HadoukenProjectileControl
{
    public enum Phase { Allocated, Flight, ImpactBegin, Impact, Remove, Dead }
    private Phase phase = Phase.Dead;
    private bool right;
    private Vector origin;
    private int entry;
    private byte remaining;
    private bool finalImpactDraw;
    public bool Alive => phase != Phase.Dead;
    public bool Visible => phase is Phase.Flight or Phase.Impact || phase == Phase.Remove && finalImpactDraw;
    public bool CanDamage => phase == Phase.Flight;
    public Vector Origin => origin;
    public Vector Velocity => phase == Phase.Flight ? new(FixedSingle.FromSubpixels(right ? X1HadoukenData.Speed : -X1HadoukenData.Speed), 0) : default;
    private X1HadoukenData.Entry[] Script => phase == Phase.Impact || finalImpactDraw ? X1HadoukenData.Impact : X1HadoukenData.Flight;
    public byte Image => Visible ? Script[entry].Image : (byte)0;
    public Box Hitbox => new(Vector.NULL_VECTOR, (-10, -13), (10, 11));

    public void Initialize(Vector player, bool facingRight, Vector retainedSlot = default)
    {
        right = facingRight;
        // The original writes only integer coordinates; recycled slot fractions
        // survive. A normal host allocation supplies zero fractions.
        origin = new(FixedSingle.FromSubpixels(((player.X.Floor() + (right ? 25 : -25)) << 8) |
            ((retainedSlot.X.RawValue >> 8) & 255)),
            FixedSingle.FromSubpixels(((player.Y.Floor() - 3) << 8) | ((retainedSlot.Y.RawValue >> 8) & 255)));
        phase = Phase.Allocated; entry = remaining = 0; finalImpactDraw = false;
    }

    public void Step(bool drawnInLiveArea = true)
    {
        switch (phase)
        {
            case Phase.Allocated:
                phase = Phase.Flight; entry = 0; remaining = Script[0].Duration;
                break; // Initial speed/script selection does not move.
            case Phase.Flight:
                origin += Velocity;
                AdvanceAnimation(0);
                break;
            case Phase.ImpactBegin:
                phase = Phase.Impact; entry = 0; remaining = Script[0].Duration;
                break;
            case Phase.Impact:
                bool terminal = (Script[entry].Flags & 128) != 0;
                AdvanceAnimation(X1HadoukenData.ImpactLoop);
                if (terminal) { phase = Phase.Remove; finalImpactDraw = true; }
                break;
            case Phase.Remove: phase = Phase.Dead; break;
            case Phase.Dead: return;
            default: throw new InvalidOperationException("Invalid Hadouken projectile phase.");
        }
        if (phase == Phase.Flight && !drawnInLiveArea) phase = Phase.Remove;
    }

    /// <summary>Native routine6 resumes flight after a lethal contact. A
    /// surviving target enters the independent impact script at contact XY.</summary>
    public void Hit(bool targetKilled, Vector contact)
    {
        if (!CanDamage || targetKilled) return;
        origin = contact.RoundToFloor(); phase = Phase.ImpactBegin;
    }
    public void Reflect(Vector contact)
    {
        if (!CanDamage) return;
        origin = contact.RoundToFloor(); phase = Phase.ImpactBegin;
    }
    private void AdvanceAnimation(int loop)
    {
        if (--remaining != 0) return;
        entry = (Script[entry].Flags & 128) != 0 ? loop : entry + 1;
        remaining = Script[entry].Duration;
    }
}
