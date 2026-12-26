using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Native fractional resource1FCA. Ownership/menu flags are separate
/// from this0..1C00 energy value. Only projectile contacts reach the converter.</summary>
[Serializable]
public sealed class X2GigaCrushEnergy
{
    public ushort Energy
    {
        get; private set;
    }
    public bool FullSoundRequested
    {
        get; private set;
    }
    public void Restore(ushort energy)
    {
        if (energy > 0x1C00)
            throw new ArgumentOutOfRangeException(nameof(energy));
        Energy = energy;
        FullSoundRequested = false;
    }
    public void Absorb(byte nativeProjectileId, bool bodyEquipped)
    {
        FullSoundRequested = false;
        if (!bodyEquipped || Energy >= 0x1C00)
            return;
        int next = unchecked((ushort) (Energy + X2GigaCrushData.Charge[nativeProjectileId]));
        FullSoundRequested = next >= 0x1C00;
        Energy = (ushort) System.Math.Min(0x1C00, next);
    }
    public bool TrySpend(bool freeWeaponSlot)
    {
        FullSoundRequested = false;
        if (!freeWeaponSlot || Energy < 0x1C00)
            return false;
        Energy = 0;
        return true;
    }
}

/// <summary>USA X2 Player state58 ($08:9E21..A1B5). One call represents
/// one completed native controller update, independently of SNES/NMI lag.</summary>
[Serializable]
public sealed class X2GigaCrushControl
{
    public readonly record struct State(bool Active, bool Right, byte Phase, byte Radius, byte Inner, byte Timer,
        int X, int Y, short Vx, short Vy, bool WorldFrozen, ushort Script, byte Remaining, ushort? CenterX = null);
    private NativeAnimation animation = new();
    private int x, y;
    private short vx, vy;
    private bool right;
    private ushort? centerX;
    public bool Active { get; private set;
    }
    public bool WorldFrozen { get; private set;
    }
    public byte Phase { get; private set;
    }
    public byte Radius { get; private set;
    }
    public byte Inner { get; private set;
    }
    public byte Timer { get; private set;
    }
    public byte Image => animation.Frame;
    public byte Flags => animation.Flags;
    public byte Remaining => animation.Remaining;
    public ushort Script => animation.Address;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    public byte? SoundRequested
    {
        get; private set;
    }
    public bool BlastRequested
    {
        get; private set;
    }
    /// <summary>Each requested pair allocates before drawing its native RNG value.</summary>
    public bool AmbientPairRequested
    {
        get; private set;
    }
    public State Snapshot => Active ? new(true, right, Phase, Radius, Inner, Timer, x, y, vx, vy, WorldFrozen, Script, Remaining, centerX) : default;

    public void Cancel()
    {
        Active = WorldFrozen = false;
        ClearRequests();
    }
    public void Restore(State value)
    {
        if (!value.Active)
        {
            if (value != default)
                throw new ArgumentException("Inactive Giga Crush state must be empty.");
            Cancel();
            return;
        }
        bool frozen = value.Phase is 2 or 4 or 6 or 8 or 10 or 12 or 14 or 16;
        if (value.Phase is not (0 or 2 or 4 or 6 or 8 or 10 or 12 or 14 or 16 or 18 or 20 or 22 or 24 or 26) ||
            value.WorldFrozen != frozen || value.Timer > 31 || value.Inner > 126 || value.Remaining == 0 ||
            value.X != Wrap(value.X) || value.Y != Wrap(value.Y) || value.Phase != 16 && value.CenterX.HasValue ||
            (value.Phase == 0 ? (value.Vx != 0 || value.Vy != 0) : (value.Vx != (value.Right ? 64 : -64) || value.Vy != 128)))
            throw new ArgumentException("Invalid Giga Crush state.");
        var restored = new NativeAnimation();
        restored.Restore(0, (byte) (value.Phase is >= 12 and <= 22 ? 0x7A : 0x79), value.Script, value.Remaining);
        animation = restored;
        Active = true;
        right = value.Right;
        Phase = value.Phase;
        Radius = value.Radius;
        Inner = value.Inner;
        Timer = value.Timer;
        centerX = value.CenterX;
        x = value.X;
        y = value.Y;
        vx = value.Vx;
        vy = value.Vy;
        WorldFrozen = value.WorldFrozen;
        ClearRequests();
    }

    public void Begin(Vector origin, bool facingRight)
    {
        if (Active)
            throw new InvalidOperationException("Giga Crush is already active.");
        x = Wrap(origin.X.RawValue >> 8);
        y = Wrap(origin.Y.RawValue >> 8);
        right = facingRight;
        vx = vy = 0;
        Phase = Radius = Inner = Timer = 0;
        centerX = null;
        WorldFrozen = false;
        Active = true;
        animation.Set(0, 0x79);
        ClearRequests();
    }
    private void ClearRequests()
    {
        SoundRequested = null;
        BlastRequested = AmbientPairRequested = false;
    }
    public void Step(int cameraX)
    {
        ClearRequests();
        if (!Active)
            return;
        switch (Phase)
        {
            case 0:
                Phase = 24;
                vx = (short) (right ? 0x40 : -0x40);
                vy = 0x80;
                Timer = 30;
                animation.Set(0, 0x79);
                return;
            case 24:
                if (--Timer == 0)
                    Phase = 26;
                x = Wrap(x + vx);
                y = Wrap(y - vy);
                return;
            case 26:
                Phase = 2;
                Radius = 0x7E;
                Timer = 8;
                WorldFrozen = true;
                SoundRequested = 0x56;
                BlastRequested = true;
                return;
            case 2:
                Timer = (byte) System.Math.Min(31, Timer + 2);
                Radius = unchecked((byte) (Radius - 16));
                if (Radius < 0x30)
                    Phase = 4;
                break;
            case 4:
                Timer = (byte) System.Math.Min(31, Timer + 1);
                if (Radius == 0)
                {
                    Phase = 6;
                    Radius = 10;
                }
                else
                    Radius--;
                break;
            case 6:
                if (--Radius == 0)
                {
                    Phase = 8;
                    Radius = 16;
                }
                break;
            case 8:
                int expanded = Radius + 16;
                if (expanded > 255)
                {
                    Phase = 10;
                    Radius = 8;
                }
                else
                    Radius = (byte) expanded;
                break;
            case 10:
                if (--Radius == 0)
                {
                    Phase = 12;
                    Radius = 32;
                    Inner = 16;
                    animation.Set(0, 0x7A);
                }
                break;
            case 12:
                Radius = (byte) System.Math.Min(127, Radius + 22);
                Inner = (byte) System.Math.Min(126, Inner + 24);
                if (Inner == 126)
                    Phase = 14;
                AmbientPairRequested = true;
                break;
            case 14:
                // $08:A0E8 stores +$91 once. Phase $10 uses its low byte even if the camera moves.
                centerX = unchecked((ushort) ((x >> 8) - cameraX));
                Phase = 16;
                Radius = 0;
                Inner = 1;
                SoundRequested = 0x57;
                return;
            case 16:
                // Legacy standalone snapshots without a corresponding window have no +$91.
                centerX ??= unchecked((ushort) ((x >> 8) - cameraX));
                if (ExpansionComplete(centerX.Value, Radius))
                {
                    centerX = null;
                    Phase = 18;
                    Radius = 60;
                    WorldFrozen = false;
                    return;
                }
                Radius = (byte) System.Math.Min(255, Radius + Inner);
                Inner = (byte) System.Math.Min(16, Inner + 2);
                AmbientPairRequested = true;
                break;
            case 18:
                if (--Radius == 0)
                    Phase = 20;
                break;
            case 20:
                if (--Timer == 0)
                {
                    Phase = 22;
                    return;
                }
                break;
            case 22:
                Active = false;
                return;
            default:
                throw new InvalidOperationException("Invalid Giga Crush phase.");
        }
        animation.Advance();
    }
    internal static bool ExpansionComplete(ushort centerX, byte radius)
    {
        // $08:A115..A13D counts both carry and borrow. Exact contact is insufficient.
        int center = centerX & 255;
        return radius > center && center + radius > 255;
    }

    private static int Wrap(int value)
    {
        return (value << 8) >> 8;
    }
}

/// <summary>USA X2 weapon0F ($01:9C7A..9CCE). It begins updating after
/// the owning attack restores the weapon dispatcher, not at allocation time.</summary>
[Serializable]
public sealed class X2GigaCrushBlastControl
{
    public static byte CommonDamage => X2GigaCrushData.CommonDamage;

    public bool Alive
    {
        get; private set;
    }
    public bool Initialized { get; private set;
    }
    public byte Remaining { get; private set;
    }
    public byte DamageFlags { get; private set;
    }
    public bool CanDamage => Alive && Initialized && (DamageFlags & 1) != 0;
    public Vector Origin { get; private set;
    }
    public Box Hitbox => new(Origin, (-127, -127), (127, 127));
    public void Allocate(Vector retainedSlotOrigin = default)
    {
        Alive = true;
        Initialized = false;
        Remaining = DamageFlags = 0;
        Origin = retainedSlotOrigin;
    }
    public void Step(int cameraX, int cameraY, bool playerLiving)
    {
        if (!Alive)
            return;
        if (!Initialized)
        {
            Initialized = true;
            Remaining = 120;
            DamageFlags = 0;
            Origin = new Vector(cameraX + 128 + FixedSingle.FromSubpixels((Origin.X.RawValue >> 8) & 255),
                cameraY + 112 + FixedSingle.FromSubpixels((Origin.Y.RawValue >> 8) & 255));
            return;
        }
        if (!playerLiving || Remaining == 0)
        {
            Alive = false;
            DamageFlags = 0;
            return;
        }
        DamageFlags ^= 1;
        if (--Remaining == 0)
            DamageFlags = 10; // Native routine0A retirement request remains visible until cleanup.
    }
}
