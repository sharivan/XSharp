using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
using static XSharp.Engine.Players.X3TriadThunderData;

namespace XSharp.Engine.Players;

// $3F:D2B9 entries are duration, flags, image. $04:A305 checks the end
// flag before the next animation update, so only the first end tick is shown.
internal readonly record struct X3TriadCastPose(byte Image, byte Flags)
{
    internal static ReadOnlySpan<byte> Script =>
    [
        3, 0, 39, 3, 0, 41, 3, 0, 29, 3, 0, 30, 8, 0, 31, 2, 0, 32, 2, 0, 33,
        60, 0x20, 34, 120, 0x40, 34, 3, 0, 29, 3, 0, 41, 3, 0x80, 39
    ];

    public static X3TriadCastPose? At(int tick)
    {
        var script = Script;
        for (int i = 0; i < script.Length; i += 3)
        {
            byte flags = script[i + 1];
            if (tick < script[i])
                return (flags & 0x80) != 0 && tick > 0 ? null : new(script[i + 2], flags);
            tick -= script[i];
        }
        return null;
    }
}

/// <summary>X3 $01:B167 actor 12. The parent follows the camera, not the two ground arcs.</summary>
[Serializable]
internal sealed class X3TriadField
{
    private byte clock;
    public byte Routine { get; private set; }
    public bool Released { get; private set; }
    public bool CanDamage { get; private set; }
    public bool ShakeRequested { get; private set; }
    public byte? Sound { get; private set; }
    public Vector Origin { get; private set; }
    public Box Hitbox => new((0, 0), (-ChargedBoxes[2], -ChargedBoxes[3]), (ChargedBoxes[2], ChargedBoxes[3]));

    public void Begin()
    {
        Routine = 2;
        clock = 0;
        Sound = 0x48;
        Released = CanDamage = ShakeRequested = false;
        Origin = Vector.NULL_VECTOR;
    }

    // $04:CF4E clears action, not the field clock. A later $20 marker
    // must select action two before another $01:B1EC can open the gate.
    public void Interrupt() => Released = CanDamage = false;

    public void Step(bool casting, bool marker, Vector cameraCenter)
    {
        Sound = null;
        ShakeRequested = false;
        if (Routine == 0) return;
        if (Routine == 10)
        {
            Sound = 0x4A;
            Routine = 0;
            return;
        }
        if (Released) Origin = cameraCenter.RoundToFloor();
        if (!casting)
        {
            Routine = 10;
            CanDamage = false;
            return;
        }
        if (!Released) { Released = marker; return; }
        CanDamage = true;
        ShakeRequested = (clock & 7) == 0;
        clock = unchecked((byte)(clock + 1));
    }
}

/// <summary>X3 $01:B230 actor 0F. Each side has its own terrain probes and lifetime.</summary>
[Serializable]
internal sealed class X3TriadGround
{
    internal readonly record struct Terrain(Vector Origin, byte Flags);
    internal readonly record struct Input(Vector Player, bool Casting, bool Marker,
        int CameraX = 0, int CameraY = 0, int Width = 256, int Height = 224);

    private X3WeaponAnimation animation = new();
    private FixedSingle initialX;
    public byte Routine { get; private set; }
    public byte Phase { get; private set; }
    public bool Visible { get; private set; }
    public bool CanDamage => Phase >= 4 && Routine == 2;
    public byte Image => animation.Frame;
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public Box Hitbox => new((0, 0), (-ChargedBoxes[6], -ChargedBoxes[7]), (ChargedBoxes[6], ChargedBoxes[7]));
    private static int Width => ChargedBoxes[11];
    private static int Height => ChargedBoxes[12];
    private static Box Probe => new((0, 0), (-Width, -Height), (Width, Height));

    public void Begin(bool right)
    {
        Routine = 2;
        Phase = 0;
        Visible = false;
        Origin = Vector.NULL_VECTOR;
        initialX = FixedSingle.FromSubpixels(right ? GroundSpeed : -GroundSpeed);
        Velocity = new(initialX, FixedSingle.FromSubpixels(GroundSpeed));
        animation.Set(11, 10);
    }

    public void End()
    {
        Routine = 10;
        Phase = 0;
    }

    public void Step(Input input, Func<Vector, Box, Terrain> resolve, Func<Vector, byte> material)
    {
        if (Routine == 0) return;
        if (Routine == 10) { Routine = 0; Visible = false; return; }
        if (Phase == 0)
        {
            if (!input.Casting) { End(); return; }
            Phase = 2;
            return;
        }

        if (Phase == 2)
        {
            Origin = input.Player.RoundToFloor() + (0, 16);
            if (!input.Casting) { End(); return; }
            if (!input.Marker) return;
            Phase = 4;
            Origin = resolve(Origin, Probe).Origin;
        }
        else
        {
            if (!Visible) { End(); return; }
            Vector delta = Phase == 4 ? new(Velocity.X, 0) : new(0, Velocity.Y);
            var surface = resolve(Origin + delta, Probe);
            Origin = surface.Origin;
            if ((surface.Flags & 8) != 0) { End(); return; }
            if (Phase == 4) Horizontal(surface.Flags);
            else Vertical(surface.Flags, material);
            if (Routine == 10) return;
            animation.Advance();
        }
        int x = Origin.X.Floor() - input.CameraX, y = Origin.Y.Floor() - input.CameraY;
        Visible = x >= -32 && x < input.Width + 32 && y >= -32 && y < input.Height + 32;
    }

    private void Horizontal(byte flags)
    {
        if ((flags & 3) != 0)
        {
            var speed = FixedSingle.FromSubpixels(GroundSpeed);
            Velocity = new(-Velocity.X, (flags & 4) != 0 ? -speed : speed);
            Origin += ((flags & 2) != 0 ? 1 : -1, 0);
        }
        else
        {
            if ((flags & 4) != 0) return;
            int x = Origin.X.Floor();
            int snapped = Velocity.X < 0 ? ((x + 16) & ~15) - Width - 1 : (x & ~15) + Width + 1;
            Origin += (snapped - x, 0);
        }
        Phase = 6;
    }

    private void Vertical(byte flags, Func<Vector, byte> material)
    {
        if ((flags & 4) == 0)
        {
            int dx = -2 * Velocity.X.Floor();
            if (material(Origin + (dx, Height)) >= 0x33 || material(Origin + (dx, -Height)) >= 0x33) return;
            if (Velocity.Y > 0) { End(); return; }
            int y = Origin.Y.Floor();
            Origin += (0, ((y + 16) & ~15) - Height - y);
        }
        Velocity = new(initialX, -Velocity.Y);
        Phase = 4;
    }
}
