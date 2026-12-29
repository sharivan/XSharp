using System;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

public enum SkyClawCaptureDirection { Left, Right }

public interface IX1SkyClawServices
{
    Vector PlayerOrigin { get; }
    Box PlayerHitbox { get; }
    bool CanCapturePlayer { get; }
    bool OwnsPlayer { get; }
    bool PlayerAlive { get; }
    bool PlayerFacesRight { get; }
    bool NewPlayerInput { get; }
    bool PlayerSideBlocked { get; }
    bool CapturePlayer();
    void PlaceCapturedPlayer(Vector origin, int frame);
    void ReleasePlayer();
    void SpawnBlast();
    void Destroy(bool ordinaryExplosion);
}

/// <summary>X1 USA87:C387..C709. Source-owned patrol, dive, carry, escape and destruction.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1SkyClawControl
{
    private int x, y;
    private ushort anchor;
    private bool emerges, carryRight, holding;
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte Wait { get; private set; }
    public byte StruggleRemaining { get; private set; }
    public byte FlashWait { get; private set; }
    public byte FlashPeriod { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public byte ContactDamage { get; private set; }
    public bool Alive { get; private set; }
    public bool DeathPending { get; private set; }
    public bool OrdinaryExplosion { get; private set; }
    public bool Flash { get; private set; }
    public bool Capturing => holding;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    public Box Hitbox => new(-10, -21, 20, 32);
    public Box ContactBox => Origin + new Box(-7, -19, 14, 12);
    public NativeSpriteAnimation Animation { get; } = new();

    public void Initialize(Vector origin, bool emergesFromBelow, bool captureTravelRight)
    {
        x = Wrap(origin.X.RawValue >> 8); y = Wrap(origin.Y.RawValue >> 8); anchor = (ushort)(x >> 8);
        emerges = emergesFromBelow; carryRight = captureTravelRight;
        Phase = emerges ? (byte)6 : (byte)0; Subphase = Wait = StruggleRemaining = FlashWait = FlashPeriod = 0;
        Horizontal = Upward = 0; ContactDamage = 2;
        Alive = true; holding = DeathPending = OrdinaryExplosion = Flash = false; Select(0);
    }

    public void Advance(IX1SkyClawServices host)
    {
        if (!Alive) return;
        Flash = false;
        if (holding && !host.OwnsPlayer) AbortCapture(host);
        if (DeathPending)
        {
            Release(host); Alive = false; host.Destroy(OrdinaryExplosion); return;
        }
        switch (Phase)
        {
            case 0: Patrol(host); break;
            case 2: Dive(host); break;
            case 4: Carry(host); break;
            case 6:
                if (Subphase == 0) { Subphase = 1; Upward = 384; Wait = 32; Select(0); }
                if (--Wait == 0) Transition(0);
                MoveY(); Animate(); break;
        }
    }

    private void Patrol(IX1SkyClawServices host)
    {
        if (Subphase == 0)
        {
            Subphase = 2; Horizontal = (short)(host.PlayerOrigin.X.Floor() >= (ushort)(x >> 8) ? 384 : -384);
            Select(0); return;
        }
        if (Subphase == 2)
        {
            if ((ushort)(host.PlayerOrigin.X.Floor() - (ushort)(x >> 8) + 4) < 8) Transition(2);
            MoveX(); Animate(); BoundX(); return;
        }
        // Retained source subphase4: turn hold, externally supplied in native scratch contexts.
        if (--Wait == 0) { Subphase = 2; Horizontal = unchecked((short)-Horizontal); return; }
        MoveX(); Animate();
    }

    private void Dive(IX1SkyClawServices host)
    {
        switch (Subphase)
        {
            case 0: Subphase = 2; Upward = -512; Wait = 21; Select(1); break;
            case 2:
                if (--Wait == 0) { Subphase = 4; Wait = 30; Select(2); break; }
                MoveY(); Animate(); TryCapture(host); break;
            case 4:
                if (--Wait == 0) { Subphase = 6; Wait = 21; Upward = 512; break; }
                Animate(); TryCapture(host); break;
            case 6:
                if (--Wait == 0) Transition(0);
                MoveY(); Animate(); break;
        }
    }

    private void Carry(IX1SkyClawServices host)
    {
        switch (Subphase)
        {
            case 0:
                Subphase = 2; Wait = emerges ? (byte)8 : (byte)1; Upward = 512; ContactDamage = 0;
                Select(2); Place(host); break;
            case 2:
                if (--Wait == 0)
                {
                    Subphase = 4; Horizontal = (short)(carryRight ? 384 : -384);
                    Wait = 60; StruggleRemaining = 15; FlashWait = FlashPeriod = 8;
                }
                MoveY(); Animate(); Place(host); break;
            case 4:
                if (--FlashWait == 0)
                {
                    Flash = true; FlashWait = FlashPeriod;
                    if (--FlashPeriod == 1) FlashPeriod++;
                }
                if (--Wait == 0) { BeginSelfDestruct(host); break; }
                if (host.NewPlayerInput && --StruggleRemaining == 0)
                { Subphase = 8; Wait = 30; ContactDamage = 2; Select(1); }
                if (host.PlayerSideBlocked) { BeginSelfDestruct(host); break; }
                MoveX(); Animate(); BoundX(); Place(host); break;
            case 6:
                if (--Wait == 0) { DeathPending = true; OrdinaryExplosion = false; }
                Place(host);
                if (DeathPending) Release(host);
                break;
            case 8:
                if (--Wait == 0) { Release(host); Transition(0); }
                Animate(); break;
        }
    }

    private void TryCapture(IX1SkyClawServices host)
    {
        if ((ushort)((y >> 8) + 16) >= (ushort)host.PlayerOrigin.Y.Floor() || !host.CanCapturePlayer) return;
        Box mouth = Origin + new Box(-7, -5, 14, 18);
        if (!mouth.RoundOriginToFloor().IsOverlaping(host.PlayerHitbox.RoundOriginToFloor()) || !host.CapturePlayer()) return;
        holding = true; anchor |= 1; Transition(4);
    }
    private void Place(IX1SkyClawServices host)
    {
        if (!holding || !host.PlayerAlive) return;
        // $87:C6C5 tests bit six of X's attributes, independently of the carrier.
        int offset = host.PlayerFacesRight ? -6 : 6;
        var p = host.PlayerOrigin;
        host.PlaceCapturedPlayer(new Vector(
            FixedSingle.FromPixelsAndSubPixels(unchecked((ushort)((x >> 8) + offset)), (byte)(p.X.RawValue >> 8)),
            FixedSingle.FromPixelsAndSubPixels(unchecked((ushort)((y >> 8) + 16)), (byte)(p.Y.RawValue >> 8))), Animation.Flags & 1);
    }
    private void BeginSelfDestruct(IX1SkyClawServices host)
    { Subphase = 6; Wait = 4; host.SpawnBlast(); }
    public void WeaponDeath() { if (Alive && !DeathPending) { DeathPending = OrdinaryExplosion = true; } }
    public void AbortCapture(IX1SkyClawServices host)
    { Release(host); Transition(0); ContactDamage = 2; }
    public void Retire(IX1SkyClawServices host) { Release(host); Alive = false; }
    private void Release(IX1SkyClawServices host)
    {
        if (!holding) return;
        host.ReleasePlayer(); holding = false; anchor &= 0xFFFE;
    }
    public bool OutsideCamera(int left, int top, int width = 256, int height = 224)
        => (ushort)((x >> 8) - left + 64) >= width + 128 || (ushort)((y >> 8) - top + 64) >= height + 128;
    public bool VisibleInCamera(int left, int top, int width = 256, int height = 224)
        => (ushort)((x >> 8) - left + 32) < width + 64 && (ushort)((y >> 8) - top + 16) < height + 32;
    private void BoundX()
    {
        int dx = unchecked((short)((x >> 8) - anchor));
        if (System.Math.Abs(dx) < 64) return;
        Horizontal = unchecked((short)-Horizontal); MoveX();
    }
    private void Transition(byte phase) { Phase = phase; Subphase = 0; }
    private void MoveX() => x = Wrap(x + Horizontal);
    private void MoveY() => y = Wrap(y - Upward);
    private static int Wrap(int v) => v & 0xFFFFFF;
    private void Select(int selector) => Animation.Set(X1SkyClawData.BodyAnimationTable, selector, X1SkyClawData.Read);
    private void Animate() => Animation.Advance(0xAF0000, X1SkyClawData.Read);
}

public enum SkyClawFragmentKind { AmberChip, GrayChip, ClawHalf }

/// <summary>Source small2B variants39/3A/3B. The caller reserves a slot before any RNG draw.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1SkyClawFragmentControl
{
    private int x, y;
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public bool Initialized { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public byte Tick { get; private set; }
    private byte parity;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    public NativeSpriteAnimation Animation { get; } = new();
    public void Initialize(Vector origin, SkyClawFragmentKind kind, int slot)
    {
        x = Wrap(origin.X.RawValue >> 8); y = Wrap(origin.Y.RawValue >> 8); parity = (byte)(slot & 1);
        Horizontal = Upward = 0; Alive = true; Initialized = Visible = false; Tick = 0;
        Animation.Set(X1SkyClawData.BodyAnimationTable, 3 + (int)kind, X1SkyClawData.Read);
    }
    public void Advance(Func<ushort> random, int left, int top, int width = 256, int height = 224)
    {
        if (!Alive) return;
        if (!Initialized)
        {
            Horizontal = unchecked((short)X1SkyClawData.Read(0x86E1D5 + (random() & 14), false));
            Upward = unchecked((short)X1SkyClawData.Read(0x86E1E5 + (random() & 14), false));
            Initialized = true; return;
        }
        Tick++;
        if ((ushort)((x >> 8) - left + 64) >= width + 128 || (ushort)((y >> 8) - top + 64) >= height + 128)
        { Alive = Visible = false; return; }
        Upward = unchecked((short)(Upward - 0x30)); x = Wrap(x + Horizontal); y = Wrap(y - Upward);
        Animation.Advance(0xAF0000, X1SkyClawData.Read);
        Visible = (Tick & 1) != parity && (ushort)((x >> 8) - left + 32) < width + 64 && (ushort)((y >> 8) - top + 16) < height + 32;
    }
    private static int Wrap(int v) => v & 0xFFFFFF;
}

[XSharp.Serialization.Serializable]
public sealed class X1SkyClawBlastControl
{
    public bool Alive { get; private set; }
    public bool Damaging => Alive && (Animation.Flags & 1) != 0;
    public NativeSpriteAnimation Animation { get; } = new();
    // $84:A445 (Rev 1 $84:A44A) writes only selector and integer X/Y.
    // +0B and the placement link can still belong to an unrelated actor.
    public static bool TryReadActive(ReadOnlySpan<byte> record, out X1SkyClawBlastControl control)
    {
        control = null;
        if (record.Length != 64 || record[0] != 1 || record[1] != 2 || record[2] != 0 || record[3] != 0 ||
            record[10] != 0x4A || record[22] != 0x25 || record[38] != 3 || record[39] != 3 ||
            System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(record[32..]) != 0xD2F5 ||
            System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(record[26..]) != 0)
            return false;

        // $87:C747 retires on the visit after the $80 marker, even though
        // the last two cells draw image 9. Check every reachable clock.
        var candidate = new X1SkyClawBlastControl();
        candidate.Initialize();
        int cursor = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(record[20..]);
        while (candidate.Alive)
        {
            var clock = candidate.Animation;
            if (clock.ScriptAddress == cursor && clock.Frame == (record[23] & 127) &&
                clock.Remaining == record[19] && clock.Flags == record[15])
            {
                control = candidate;
                return true;
            }
            candidate.Advance();
        }
        return false;
    }

    public void Initialize() { Alive = true; Animation.Set(X1SkyClawData.BlastAnimationTable, 0, X1SkyClawData.Read); }
    public void Advance()
    {
        if (!Alive) return;
        if ((Animation.Flags & 128) != 0) { Alive = false; return; }
        Animation.Advance(0xAF0000, X1SkyClawData.Read);
    }
}
