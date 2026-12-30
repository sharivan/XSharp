using System;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Bank $01:9565 and $01:A540. Motion and submission use separate
/// visits. The two $0B48 followers read the history after the weapon pass.</summary>
[Serializable]
internal struct X2SonicSlicerControl
{
    private static readonly X2TerrainSweep Terrain = new(0, 0, 9, 8, 4);
    private NativeWeaponAnimation animation;
    private bool charged, secondary;
    private int vx, vy, gravity;
    private byte contacts, bounceCount, remaining;
    private Vector[] history;
    private int cursor;

    public Vector Origin { get; private set; }
    public Vector Velocity => (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
    public bool Right { get; private set; }
    public byte Routine { get; private set; }
    public byte Phase { get; private set; }
    public byte ScanBlock { get; private set; }
    public bool Alive => Routine != 0;
    public bool Visible { get; private set; }
    public bool CanDamage => Alive && ScanBlock == 0;
    public byte Image => animation.Image;
    public byte Remaining => animation.Remaining;
    public byte Flags => animation.Flags;
    public int Cursor => 4 * cursor;
    public byte Split { get; private set; }
    public bool WallSpark { get; private set; }
    public bool VerticalBounce { get; private set; }
    public byte Cue { get; private set; }
    // The end selector persists through subsequent receiver responses.
    // Reuse its saved value instead of adding a second snapshot latch.
    private bool Expanded => animation.Selector == 3;
    public Box Hitbox => !charged ? new((0, 0), (-12, -8), (12, 8))
        : Expanded ? new((0, -5), (-14, -32), (14, 32)) : new((0, -2), (-10, -11), (10, 11));

    public void Begin(NativeSpecialWeaponArt art, Vector origin, bool right, bool isCharged,
        byte member, int cameraX, int cameraY)
    {
        if (member > (isCharged ? 4 : 1)) throw new ArgumentOutOfRangeException(nameof(member));
        this = new()
        {
            Origin = origin, Right = right, charged = isCharged, secondary = member != 0,
            Routine = 2, Phase = (byte)(member == 0 ? 0 : 2),
            Visible = X2TerrainSweep.InView(origin, cameraX, cameraY)
        };
        if (charged)
        {
            // $06:B9F9..BA16. Horizontal spread does not mirror with X.
            (vx, vy, gravity) = member switch
            {
                0 => (0, -2304, 80),
                1 => (400, -2269, 78),
                2 => (-400, -2269, 78),
                3 => (787, -2165, 75),
                _ => (-787, -2165, 75)
            };
        }
        else
        {
            vx = (secondary ? 896 : 768) * (right ? 1 : -1);
            vy = 128;
            gravity = secondary ? -8 : -4;
            history = new Vector[32];
            Array.Fill(history, new Vector(0x7F00, 0x7F00));
        }
        animation.Set(art, (byte)(charged ? 0x87 : 0x41), (byte)(secondary ? 1 : 0));
    }

    public bool Follow(bool far, out Vector point)
    {
        point = history[(cursor - (far ? 8 : 4)) & 31];
        return point.X.Floor() != -1;
    }

    public void Contact() => Contact(X2WeaponResponse.Lethal);

    internal void Contact(X2WeaponResponse response)
    {
        if (!response.AppliesTo(Routine, CanDamage)) return;
        Routine = response.Routine;
        if (response.ClearsPhase) Phase = 0;
        if (response.Inhibit) ScanBlock = 1;
    }

    public void Step(NativeSpecialWeaponArt art, int cameraX, int cameraY, Func<int, int, CollisionData> sample)
    {
        Split = Cue = 0;
        WallSpark = VerticalBounce = false;
        if (!Alive) return;
        if (Routine == 10)
        {
            Visible = false;
            if (charged) Routine = 0;
            else if (Phase == 0)
            {
                Phase = 1;
                remaining = 30;
                MarkEnd();
            }
            else
            {
                AdvanceCursor();
                if (--remaining == 0) Routine = 0;
            }
            return;
        }

        if (Routine is 4 or 6 or 8)
            EndStep(art);
        else if (!charged && !Visible)
        {
            Routine = 10;
            Phase = 0;
            return;
        }
        else if (Phase == 0)
        {
            if ((Flags & 0x80) != 0)
            {
                Phase = 2;
                animation.Set(art, animation.Sheet, 1);
                Split = (byte)(charged ? 4 : 1);
            }
            animation.Advance(art);
        }
        else if (charged)
            ChargedStep(art, cameraY);
        else
            OrdinaryStep(art, sample);
        Visible = X2TerrainSweep.InView(Origin, cameraX, cameraY);
    }

    private void EndStep(NativeSpecialWeaponArt art)
    {
        // $01:96F3 writes 8 to the ordinary inhibit for entries 4/6 only.
        if (!charged && Routine != 8)
        {
            Phase = 0;
            ScanBlock = 8;
        }
        Routine = 8;
        if (charged) ScanBlock ^= 1;

        // $01:A658..A66F uses a separate end latch. A fresh hit can
        // clear Phase but must not restart this animation or its cue.
        if (charged ? !Expanded : Phase == 0)
        {
            Cue = (byte)(charged ? 0x3E : 0x3D);
            animation.Set(art, animation.Sheet, (byte)(charged ? 3 : 4));
            if (charged) ScanBlock = 0;
            else
            {
                Phase = 2;
                MarkEnd();
            }
            return;
        }

        if (!charged) AdvanceCursor();
        if ((Flags & 0x80) != 0)
        {
            Routine = 10;
            if (charged) ScanBlock = 10;
            else Phase = 0;
        }
        animation.Advance(art);
    }

    private void ChargedStep(NativeSpecialWeaponArt art, int cameraY)
    {
        if (Phase == 2)
        {
            animation.Advance(art);
            vy += gravity;
            Origin += Velocity;
            if (vy > 0)
            {
                Phase = 4;
                gravity = 96;
                vx = 0;
                animation.Set(art, 0x87, 2);
            }
            return;
        }
        if (cameraY < Origin.Y.Floor() && !Visible)
        {
            Routine = 10;
            return;
        }
        vy += gravity;
        Origin += Velocity;
        // $01:A64B caps the high byte of the upward-positive velocity
        // after integration. Preserve the (negated) low byte.
        if (vy > 2048) vy = 2048 - (-vy & 255);
    }

    private void OrdinaryStep(NativeSpecialWeaponArt art, Func<int, int, CollisionData> sample)
    {
        if ((contacts & 3) != 0)
        {
            WallSpark = true;
            Right = !Right;
            vx = -vx;
        }
        if ((contacts & 12) != 0)
        {
            VerticalBounce = true;
            if (++bounceCount == 3)
            {
                Routine = 10;
                Phase = 0;
                return;
            }
            vy = -(vy >> 1);
        }
        animation.Advance(art);
        vy += gravity;
        Vector requested = Origin + Velocity;
        if (vy <= -1024) vy = -768 - (-vy & 255);
        Origin = Terrain.Resolve(Origin, requested, vy, sample, out contacts);
        history[cursor] = Origin.RoundToFloor();
        AdvanceCursor();
    }

    private void AdvanceCursor() => cursor = (cursor + 1) & 31;
    private void MarkEnd() => history[cursor] = new(-1, history[cursor].Y);
}
