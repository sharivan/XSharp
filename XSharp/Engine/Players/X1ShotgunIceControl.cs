using System;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
using static XSharp.Engine.Players.X1ShotgunIceData;

namespace XSharp.Engine.Players;

/// <summary>X1 USA actors 0E and 17. Coordinates use positive-down engine Y.</summary>
[Serializable]
internal sealed class X1ShotgunIceControl
{
    internal readonly record struct Terrain(Vector Origin, byte Flags);
    internal readonly record struct View(int X, int Y, int Width = 256, int Height = 224)
    {
        public bool Contains(Vector origin)
        {
            int dx = origin.X.Floor() - X, dy = origin.Y.Floor() - Y;
            return dx >= -32 && dx < Width + 32 && dy >= -16 && dy < Height + 16;
        }
    }
    private int entry;
    private byte remaining;
    private bool right;
    [XSharp.Serialization.NamedSnapshotOnly] private bool sledCoasting;
    public bool Charged { get; private set; }
    public bool Fragment { get; private set; }
    public bool Visible { get; private set; }
    public byte Routine { get; private set; }
    public byte Phase { get; private set; }
    public byte Selector { get; private set; }
    public byte Timer { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool TrailRequested { get; private set; }
    public int FragmentsRequested { get; private set; }
    public byte? Sound { get; private set; }
    public bool SupportsRider { get; private set; }
    public bool CanDamage => Routine == 2;
    private X3BusterAnimationScript Script => (Charged ? Ride : Shot)[Selector];
    public byte Image => Script.Entries[entry].Frame;

    public Box Hitbox
    {
        get
        {
            var data = Charged ? Sled : Contact;
            int i = Fragment ? 10 : 0;
            return new(((sbyte)data[i], (sbyte)data[i + 1]), (-data[i + 2], -data[i + 3]), (data[i + 2], data[i + 3]));
        }
    }

    public static Vector Muzzle(Vector player, int pose, bool facingRight)
    {
        if ((uint)pose >= Gun.Length / 2) throw new ArgumentOutOfRangeException(nameof(pose));
        return player.RoundToFloor() + (Gun[pose * 2] * (facingRight ? 1 : -1), (sbyte)Gun[pose * 2 + 1]);
    }

    private void Select(byte selector)
    {
        Selector = selector;
        entry = 0;
        remaining = Script.Entries[0].Duration;
    }

    private void Advance()
    {
        if (--remaining != 0) return;
        entry = (Script.Entries[entry].Flags & 128) != 0 ? Script.Loop : entry + 1;
        remaining = Script.Entries[entry].Duration;
    }

    private void ResetRequests()
    {
        TrailRequested = SupportsRider = false;
        FragmentsRequested = 0;
        Sound = null;
    }

    public void Begin(Vector origin, bool facingRight, bool charged, View view, SnesObjectSlot slot = default)
    {
        ResetRequests();
        right = facingRight;
        sledCoasting = false;
        Charged = charged;
        Fragment = false;
        Origin = slot.ApplyFractions(origin);
        Routine = 2;
        Phase = 0;
        Timer = 1;
        Velocity = new(charged ? 0 : right ? 8 : -8, 0);
        Select(0);
        Draw(view);
    }

    public void BeginFragment(Vector origin, bool parentRight, int index, View view, SnesObjectSlot slot = default)
    {
        if ((uint)index >= 5) throw new ArgumentOutOfRangeException(nameof(index));
        Begin(origin, !parentRight, false, view, slot);
        Fragment = true;
        Phase = 1;
        // $83:9924 walks the selected half backwards. The fan reflects off the target.
        int i = Fan[(parentRight ? 4 : 9) - index] * 2;
        Velocity = new(FixedSingle.FromSubpixels(4 * Vectors[i]), FixedSingle.FromSubpixels(-4 * Vectors[i + 1]));
        Select(3);
    }

    private void Draw(View view) => Visible = view.Contains(Origin);

    public void ContactTarget()
    {
        if (Routine == 2) Routine = 4;
    }

    private void Retire()
    {
        Routine = 0;
        Visible = false;
    }

    public void Step(View view, Func<Vector, Box, Terrain> resolve, bool forceBreak = false)
    {
        ResetRequests();
        if (Routine == 0) return;
        if (Charged && forceBreak) Routine = 4;
        if (Routine == 4)
        {
            if (!Fragment)
            {
                FragmentsRequested = Charged ? 6 : 5;
                Sound = Charged ? (byte)0x4C : (byte)0x78;
            }
            Retire();
            return;
        }
        if (!Charged)
        {
            Origin += Velocity;
            if (!Fragment)
            {
                if (--Timer == 0) { TrailRequested = true; Timer = 4; }
                var hit = resolve(Origin, Hitbox);
                Origin = hit.Origin;
                if (hit.Flags != 0)
                {
                    FragmentsRequested = 5;
                    Retire();
                    return;
                }
            }
            Draw(view);
            if (!Visible) Retire();
            return;
        }
        StepSled(resolve);
        int x = Origin.X.Floor() - view.X, y = Origin.Y.Floor() - view.Y;
        if (x < -64 || x >= view.Width + 64 || y < -64 || y >= view.Height + 64) Retire();
        else Draw(view);
    }

    private void StepSled(Func<Vector, Box, Terrain> resolve)
    {
        if (Phase == 0)
        {
            Advance();
            if ((Script.Entries[entry].Flags & 128) != 0) { Phase = 2; Select(2); }
            return;
        }
        if (Phase == 4)
        {
            if (--Timer == 0) { Phase = 6; Select(1); }
            SupportsRider = true;
            return;
        }
        // $83:A508 moves first. The negative branch keeps acceleration at
        // exactly -$400, while the positive branch clears it at +$400.
        var vx = Velocity.X;
        if (Phase == 6 && !sledCoasting)
        {
            vx += FixedSingle.FromSubpixels(right ? 16 : -16);
            sledCoasting = right ? vx >= 4 : vx < -4;
        }
        var vy = Velocity.Y + FixedSingle.FromSubpixels(Phase == 6 ? 0 : 64);
        var hit = resolve(Origin + new Vector(vx, vy), Hitbox);
        Origin = hit.Origin;
        Velocity = new(FixedSingle.Max(-4, FixedSingle.Min(4, vx)), FixedSingle.Min(6, vy));
        bool floor = (hit.Flags & 4) != 0;
        if (Phase == 2)
        {
            if (floor) { Phase = 4; Timer = 30; Velocity = Vector.NULL_VECTOR; }
            return;
        }
        SupportsRider = true;
        if ((hit.Flags & 3) != 0) Routine = 4;
        if (Phase == 6)
        {
            Advance();
            if (!floor) { Phase = 8; Select(2); }
        }
        else if (floor)
        {
            Phase = 6;
            sledCoasting = false; // $83:A4E6 writes $10 again on landing.
            Select(1);
            Velocity = new(Velocity.X, 0);
        }
    }
}
