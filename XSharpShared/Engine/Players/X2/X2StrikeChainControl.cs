using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Integer collision references are supplied by the host's terrain
/// protocol, separately from the chain's retained fractional coordinates.</summary>
public readonly record struct X2StrikeChainContact(Vector Origin, byte Flags, byte Material, int ReferenceX, int ReferenceY);

public readonly record struct X2StrikeChainPlayer(Vector Origin, int PreviousX, Vector GunOffset,
    bool FacingRight, bool ShotHeld, bool Inhibited = false, bool BlockedLeft = false, bool BlockedRight = false);

/// <summary>Terrain, collectible attachment and player displacement adapters.
/// No rendering, audio, entity factory or ROM is required by the controller.</summary>
public interface IX2StrikeChainWorld
{
    X2StrikeChainPlayer Player { get; }
    int? ChargedLaunchGunX => null;
    X2StrikeChainContact Probe(Vector origin, Vector velocity);
    bool TryGrab(Vector origin);
    void Carry(Vector origin);
    void Release();
    void PullPlayer(Vector integerOrigin);
    void StopPlayerFall();
    void DropItem(Vector origin) { }
}

/// <summary>X2 USA ordinary actor0C ($01:9816) and charged actor15
/// ($01:A6A4). Contact dispatch, range timers, gun following, wall pulling,
/// pickup return and resource requests follow their own native routines.</summary>
[Serializable]
public sealed class X2StrikeChainControl
{
    public readonly record struct State(bool Alive, bool Charged, bool Right, byte Routine, byte Phase,
        byte SavedPhase, byte Timer, int X, int Y, short Vx, byte Contact, byte Material,
        int ReferenceX, int ReferenceY, bool Carrying, bool RopeActive, int RopeGunX, int RopeY,
        byte Selector, ushort Script, byte Remaining, bool Visible);
    private NativeAnimation animation = new();
    private int x, y, referenceX, referenceY, ropeGunX, ropeY;
    private short vx;
    private byte routine, phase, savedPhase, timer, contact, material, selector;
    private bool right, charged, carrying;
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool RopeActive { get; private set; }
    // $08:DB28..34 selects the lethal return without inhibiting the tip.
    // Another receiver may still overwrite that response before the hook runs.
    public bool CanDamage => Alive && routine is 2 or 6;
    public Vector Origin => new(FixedSingle.FromRawValue(unchecked(x << 8)), FixedSingle.FromRawValue(unchecked(y << 8)));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), 0);
    public byte Image => animation.Frame;
    internal byte AnimationFlags => animation.Flags;
    public int EnergyDebit { get; private set; }
    public byte? SoundRequested { get; private set; }
    public bool CreateRopeRequested { get; private set; }
    public State Snapshot => new(Alive, charged, right, routine, phase, savedPhase, timer, x, y, vx,
        contact, material, referenceX, referenceY, carrying, RopeActive, ropeGunX, ropeY,
        selector, animation.Address, animation.Remaining, Visible);

    public void Begin(Vector gunOrigin, bool facingRight, bool chargedShot, byte retainedX = 0, byte retainedY = 0)
    {
        if (Alive) throw new InvalidOperationException("Strike Chain is already active.");
        x = Wrap((gunOrigin.X.Floor() << 8) | retainedX);
        y = Wrap((gunOrigin.Y.Floor() << 8) | retainedY);
        right = facingRight; charged = chargedShot;
        vx = (short)((right ? 1 : -1) * (charged ? 1536 : 1024));
        referenceX = x >> 8; referenceY = y >> 8;
        routine = 2; phase = savedPhase = timer = contact = material = 0;
        Alive = Visible = true; carrying = RopeActive = false;
        ClearRequests(); SoundRequested = charged ? null : (byte?)0x46; SetAnimation(charged ? (byte)6 : (byte)0);
        // C9B8 initializes graphics DMA; unlike C673 it does not advance the script.
    }

    public void Hit(bool reflected = false)
    {
        if (!CanDamage) return;
        // $08:DB7D (reflect) and $08:DB11 (nonlethal) clear the nested state.
        routine = reflected ? (byte)4 : (byte)8;
        phase = 0;
    }
    public void HitLethal()
    {
        // $08:DB2F writes only the outer selector. ID 0C needs its phase.
        if (CanDamage) routine = 6;
    }
    public void Cancel(IX2StrikeChainWorld world)
    {
        if (!Alive) return;
        world.Release(); carrying = false; RopeActive = Visible = Alive = false; routine = 10;
    }
    private void ClearRequests() { EnergyDebit = 0; SoundRequested = null; CreateRopeRequested = false; }
    private void SetAnimation(byte id) { selector = id; animation.Set(0x47, id); }

    public void Step(IX2StrikeChainWorld world)
    {
        ArgumentNullException.ThrowIfNull(world);
        ClearRequests(); Visible = false;
        if (!Alive) return;
        // The outer weapon dispatcher $00:D0F0 snapshots XY to22/24 on
        // every update, including return/carry updates without a terrain probe.
        referenceX = x >> 8; referenceY = y >> 8;
        if (routine == 10) { Cancel(world); return; }
        var player = world.Player;
        if (routine is 4 or 6 or 8)
        {
            // $01:A866 passes row seven to the item service before $A86C.
            if (charged && routine == 6) world.DropItem(Origin);
            EnergyDebit = charged ? 16 : 128;
            if (charged)
            {
                routine = 2; phase = savedPhase;
            }
            else
            {
                routine = routine == 6 ? (byte)2 : (byte)10;
                if (Invalid(player)) routine = 10;
                return;
            }
        }
        if (Invalid(player)) { routine = 10; return; }
        switch (phase)
        {
            case 0: Launch(world, player); break;
            case 2: Extend(world, player); break;
            case 4: Return(world, player); break;
            case 6: Pull(world, player); break;
            case 8: world.Carry(Origin); Move(); if (CrossedGun(player, returning: true)) routine = 10; break;
        }
        // $01:A746 snapshots the result of this visit, including a launch
        // or turn on the last tick before a receiver intercepts the tip.
        if (charged) savedPhase = phase;
        if (phase != 6)
        {
            //9A4D follows the player's integer displacement, limited to twelve
            // pixels from the collision protocol's reference, preserving fractions.
            int next = unchecked((ushort)((x >> 8) + player.Origin.X.Floor() - player.PreviousX));
            short distance = unchecked((short)(next - referenceX));
            if (System.Math.Abs((int)distance) >= 12) next = referenceX + (distance < 0 ? -12 : 12);
            SetX(next); SetY(player.Origin.Y.Floor() + player.GunOffset.Y.Floor());
        }
        //9ABF rereads player XY after the pull routine writes them.
        ropeGunX = GunX(world.Player); ropeY = y >> 8;
        Visible = true;
    }
    private bool Invalid(X2StrikeChainPlayer player) => player.Inhibited || player.FacingRight != right;
    private void Launch(IX2StrikeChainWorld world, X2StrikeChainPlayer player)
    {
        if (animation.Marker)
        {
            Probe(world);
            if (contact != 0) { routine = 10; SetX(referenceX); SetY(referenceY); return; }
            phase = 2; timer = charged ? (byte)18 : (byte)16;
            SetX(GunX(player)); SetY(player.Origin.Y.Floor() + player.GunOffset.Y.Floor());
            RopeActive = CreateRopeRequested = true;
            SetAnimation(charged ? (byte)7 : (byte)3);
        }
        animation.Advance();
        // $01:A799 replays $01:892B with the reserved +3C. The common
        // follow pass still updates Y and the rope from the live $1F44.
        if (charged) SetX(world.ChargedLaunchGunX ?? GunX(player));
    }
    private void Extend(IX2StrikeChainWorld world, X2StrikeChainPlayer player)
    {
        // Only the ordinary outgoing chain searches for items; the charged
        // chain first searches on its return ($01:A7E5).
        if (!charged && world.TryGrab(Origin))
        { carrying = true; phase = 8; vx = unchecked((short)-vx); return; }
        if ((contact & 3) != 0 && material is not (0x39 or 0x3A))
        { phase = 6; SetAnimation(charged ? (byte)9 : (byte)2); return; }
        if ((contact & 12) != 0 || --timer == 0 || !charged && !player.ShotHeld)
        { phase = 4; vx = unchecked((short)-vx); return; }
        Move(); animation.Advance(); Probe(world);
    }
    private void Return(IX2StrikeChainWorld world, X2StrikeChainPlayer player)
    {
        if (world.TryGrab(Origin)) { carrying = true; phase = 8; return; }
        Move(); if (CrossedGun(player, returning: true)) routine = 10;
    }
    private void Pull(IX2StrikeChainWorld world, X2StrikeChainPlayer player)
    {
        int distance = System.Math.Abs((int)unchecked((short)(player.Origin.X.Floor() - (x >> 8))));
        if (CrossedGun(player, returning: false) || distance < 12 || distance >= (charged ? 128 : 64) ||
            (vx < 0 ? player.BlockedLeft : player.BlockedRight))
        { routine = 10; world.StopPlayerFall(); return; }
        world.PullPlayer(new Vector(unchecked((ushort)(player.Origin.X.Floor() + (vx >> 8))),
            unchecked((ushort)((y >> 8) - player.GunOffset.Y.Floor()))));
    }
    private int GunX(X2StrikeChainPlayer player) => unchecked((ushort)(player.Origin.X.Floor() + player.GunOffset.X.Floor()));
    private bool CrossedGun(X2StrikeChainPlayer player, bool returning)
    {
        short delta = unchecked((short)(GunX(player) - (x >> 8)));
        bool crossed = returning ? vx < 0 ? delta >= 0 : delta < 0 : vx < 0 ? delta < 0 : delta >= 0;
        if (crossed) RopeActive = false;
        return crossed;
    }
    private void Probe(IX2StrikeChainWorld world)
    {
        var result = world.Probe(Origin, Velocity);
        x = Wrap(result.Origin.X.RawValue >> 8); y = Wrap(result.Origin.Y.RawValue >> 8);
        contact = result.Flags; material = result.Material;
        referenceX = result.ReferenceX; referenceY = result.ReferenceY;
    }
    private void Move() => x = Wrap(x + vx);
    private static int Wrap(int value) => value & 0xFFFFFF;
    private void SetX(int integer) => x = Wrap((integer << 8) | (x & 255));
    private void SetY(int integer) => y = Wrap((integer << 8) | (y & 255));

    /// <summary>9ABF uses wrapped unsigned 16-bit midpoint subdivision, rather
    /// than rounded linear interpolation. Slots0..8 run from gun to hook.</summary>
    public Vector SegmentOrigin(int index)
    {
        if ((uint)index > 8) throw new ArgumentOutOfRangeException(nameof(index));
        static int Mid(int a, int b) => unchecked((ushort)(a + b)) >> 1;
        int tip = x >> 8, p4 = Mid(ropeGunX, tip), p6 = Mid(p4, tip), p2 = Mid(p4, ropeGunX);
        int value = index switch { 0 => ropeGunX, 1 => Mid(p2, ropeGunX), 2 => p2, 3 => Mid(p4, p2),
            4 => p4, 5 => Mid(p4, p6), 6 => p6, 7 => Mid(p6, tip), _ => tip };
        return new(value, ropeY);
    }
}
