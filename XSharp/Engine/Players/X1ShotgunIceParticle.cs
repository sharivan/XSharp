using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
using static XSharp.Engine.Players.X1ShotgunIceData;

namespace XSharp.Engine.Players;

/// <summary>X1 effect 02. Initialize only after allocating the 32-byte effect record.</summary>
[Serializable]
internal sealed class X1ShotgunIceParticle
{
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public byte Timer { get; private set; }
    public byte Selector { get; private set; }
    public byte Routine { get; private set; }
    public bool Visible { get; private set; }
    public byte Image => Shot[Selector].Entries[entry].Frame;
    private int entry;
    private byte remaining;

    public void BeginTrail(Vector origin, X1ShotgunIceControl.View view, SnesObjectSlot slot = default)
    {
        Routine = 2;
        Timer = 30;
        Velocity = new(0, FixedSingle.FromSubpixels(-160));
        Initialize(origin, 0, view, slot);
    }

    public void BeginDebris(Vector origin, bool right, int index, RNG rng,
        X1ShotgunIceControl.View view, SnesObjectSlot slot = default)
    {
        if ((uint)index >= 6) throw new System.ArgumentOutOfRangeException(nameof(index));
        Routine = 4;
        Timer = 0;
        // $83:A55B counts 6..1. Three RORs place the low bit in the facing flag.
        int sign = right ^ ((index & 1) != 0) ? 1 : -1;
        int dx = DebrisSpeeds[(rng.NextValue() & 14) >> 1];
        int dy = DebrisSpeeds[8 + ((rng.NextValue() & 14) >> 1)];
        Velocity = new(FixedSingle.FromSubpixels(sign * dx), FixedSingle.FromSubpixels(-dy));
        Initialize(origin, index < 4 ? 1 : 2, view, slot);
    }

    private void Initialize(Vector origin, int kind, X1ShotgunIceControl.View view, SnesObjectSlot slot)
    {
        Selector = EffectSelectors[kind];
        entry = 0;
        remaining = Shot[Selector].Entries[0].Duration;
        Origin = slot.ApplyFractions(origin);
        Visible = view.Contains(Origin);
    }

    public void Step(X1ShotgunIceControl.View view)
    {
        if (Routine == 0) return;
        if (Routine == 2)
        {
            var script = Shot[Selector];
            if (--remaining == 0)
            {
                entry = (script.Entries[entry].Flags & 128) != 0 ? script.Loop : entry + 1;
                remaining = script.Entries[entry].Duration;
            }
            if (--Timer == 0) { Routine = 0; Visible = false; return; }
        }
        Velocity += new Vector(0, FixedSingle.FromSubpixels(Routine == 2 ? 16 : 48));
        Origin += Velocity;
        Visible = view.Contains(Origin);
        if (!Visible) Routine = 0;
    }
}
