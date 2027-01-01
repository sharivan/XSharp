using System;
using XSharp.Gameplay;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Source-derived X3 USA ordinary actor0D. The host supplies native material,
/// collision resolution and the accepted update clock. No ROM or device is used.</summary>
[Serializable]
public sealed class X3FrostShieldControl
{
    private X3WeaponAnimation animation = new();
    private int x, y;
    private short vx, vy, limit;
    private sbyte ax;
    private byte ay, routine, phase, variant, timer, disabled, fragments, previousFlags;
    private int shape;
    private sbyte upload;
    private bool right;

    public readonly record struct Terrain(Vector Origin, byte Flags);
    public readonly record struct Input(int CameraX, int CameraY, byte Material = 0, byte Dpad = 0,
        int GlobalFrame = 0, int Width = 256, int Height = 224);
    public readonly record struct State(bool Alive, bool Right, byte Routine, byte Phase, byte Variant,
        int X, int Y, short Vx, short NativeVy, short Limit, sbyte Ax, byte Ay, byte Timer,
        byte Disabled, byte Fragments, byte PreviousFlags, sbyte Upload, int Shape,
        byte Selector, ushort Animation, byte Remaining);

    public State Snapshot => new(Alive, right, routine, phase, variant, x, y, vx, vy, limit,
        ax, ay, timer, disabled, fragments, previousFlags, upload, shape,
        animation.Selector, animation.Address, animation.Remaining);
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    // $04:CF5C does not set +30 on a kill. Other receivers in the same
    // pass may still see this shot before the next weapon update.
    public bool CanDamage => Alive && (routine is 2 or 6) && disabled == 0;
    public Vector ReflectionOrigin { get; private set; }
    public bool ReflectionRequested { get; private set; }
    public bool DebrisRequested { get; private set; }
    public bool BubbleRequested { get; private set; }
    public byte? SoundRequested { get; private set; }
    // The growth handler reads this cell before it can rebind the strip.
    [field: XSharp.Serialization.NotSerializable]
    internal byte AnimationCueFlags { get; private set; }
    public byte? GraphicsRequested { get; private set; }
    public byte Image => animation.Frame;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    public byte HitboxFlags => Data(shape + 4);
    internal ushort HitboxAddress => (ushort)(0xB9EA + shape);
    internal byte? SlotCounter => phase is 2 or 10 or 12 ? timer : null;
    public Box Hitbox => X3WeaponHitboxes.At(HitboxAddress, right);

    // $04:C0F7 reads the second half of each ten-byte descriptor.
    // The grounded ice grows a damage box but retains a 5x5 half-extent.
    internal Box TerrainBox
    {
        get
        {
            int dx = (sbyte)Data(shape + 5), dy = (sbyte)Data(shape + 6);
            int halfX = Data(shape + 7), halfY = Data(shape + 8);
            return new Box((right ? -dx : dx, dy), (-halfX, -halfY), (halfX, halfY));
        }
    }
    internal int TerrainInset => Data(shape + 9);

    private static byte Data(int offset) => X3FrostShieldData.CollisionAndMotion[offset];
    private static short Word(int offset) => (short)(Data(offset) | Data(offset + 1) << 8);
    private short Face(short value) => unchecked((short)(right ? -value : value));
    private void ClearRequests()
    {
        ReflectionRequested = DebrisRequested = BubbleRequested = false;
        SoundRequested = GraphicsRequested = null;
        AnimationCueFlags = 0;
    }
    private void SetAnimation(int selector) => animation.Set(0x10, (byte)selector);

    public void Begin(Vector gun, bool facingRight, byte material, bool residentGraphics) =>
        Begin(gun, facingRight, material, residentGraphics, 0);

    internal void Begin(Vector gun, bool facingRight, byte material, bool residentGraphics, byte retainedTimer)
    {
        ClearRequests();
        ReflectionOrigin = default;
        right = facingRight;
        x = gun.X.RawValue >> 8; y = gun.Y.RawValue >> 8;
        routine = 2; phase = fragments = previousFlags = 0;
        // $01:A683 preserves +3A until flight ($01:A756) or recoil ($01:A796).
        timer = retainedTimer;
        variant = (byte)(material is 0x0D or 0x0E ? 1 : 0);
        vx = Face(-16); vy = 0; ax = (sbyte)Face(-16); ay = 0; limit = 0;
        shape = 0; disabled = 4; upload = residentGraphics ? (sbyte)-1 : (sbyte)1;
        SetAnimation(variant * 2);
        Alive = Visible = true;
        if (!residentGraphics) GraphicsRequested = 0x66;
    }

    /// <summary>Queue the ordinary rebound after a destroying hit.</summary>
    public void Contact() => Contact(true, Origin.RoundToFloor());

    internal void Contact(bool receiverDestroyed, Vector contact)
    {
        if (!CanDamage) return;
        // $04:CF4C clears the secondary state and inhibits a second hit
        // on a survivor. $04:CF60 leaves both untouched on a kill.
        ReflectionOrigin = contact;
        routine = receiverDestroyed ? (byte)6 : (byte)8;
        if (!receiverDestroyed)
        {
            phase = 0;
            disabled = 1;
        }
    }

    /// <summary>Latch the receiver contact coordinates for the next actor update.</summary>
    public void Reflect(Vector contact)
    {
        if (!CanDamage) return;
        ReflectionOrigin = contact;
        routine = 8;
    }

    public void Retire() { Alive = Visible = false; }

    public void Step(Input input, Func<Vector, Box, Terrain> terrain)
    {
        ArgumentNullException.ThrowIfNull(terrain);
        ClearRequests();
        if (!Alive) return;
        if (routine == 10) { Retire(); return; }
        if (routine == 8)
        {
            // $01:A869 calls $04:D757 for child 09/01 at the saved impact point.
            ReflectionRequested = true;
            disabled = 8;
            routine = 10;
            return;
        }
        if (routine is 4 or 6)
        {
            // Both entries in $01:A677 point to $01:A80E. A second
            // impact exits at $01:A877 without drawing or sampling flags.
            disabled = 8;
            Impact();
            if (routine == 10) Visible = false;
            else Finish(input);
            return;
        }
        if (upload >= 0)
        {
            GraphicsRequested = (byte)(0x62 + upload * 2);
            if (--upload < 0) disabled = 0;
        }
        if (disabled != 0) disabled--;
        switch (phase)
        {
            case 0:
                if (input.Material >= 0x33) { Recoil(); break; }
                Move(false);
                if ((Scan(terrain) & 3) != 0) { Recoil(); break; }
                animation.Advance();
                AnimationSound();
                if (animation.Marker)
                {
                    phase = 2; timer = 0;
                    ax = (sbyte)Face((sbyte)Data(0x32 + variant));
                    SetAnimation(Data(0x3A + variant));
                    limit = Face(Word(0x3C + variant * 2));
                    shape = 10 + variant * 10;
                }
                break;
            case 2:
                if (variant != 0 && (input.GlobalFrame & 7) == 0) BubbleRequested = true;
                X3FrostSteering.Advance(ref timer, ref vy, input.Dpad);
                animation.Advance();
                Move(true);
                if (right ? vx > limit : vx < limit) vx = limit;
                if ((Scan(terrain) & 3) != 0) Impact();
                break;
            case 4:
                // D6F8 uses unsigned byte accelerations; the horizontal byte is zero here.
                (x, y, vx, vy) = new X3ActorMotion(x, y, vx, vy).Advance(-unchecked((byte)ax), -ay);
                if (limit >= vy) vy = limit;
                if ((Scan(terrain) & 4) != 0) phase = 6;
                break;
            case 6:
                if ((Scan(terrain) & 4) == 0) { BreakIce(); return; }
                animation.Advance(); AnimationSound();
                if (animation.Marker)
                {
                    phase = 8;
                    SetAnimation(6 + variant * 2);
                }
                break;
            case 8:
                if ((Scan(terrain) & 4) == 0) { BreakIce(); return; }
                animation.Advance(); AnimationSound();
                if (animation.Marker)
                {
                    phase = 10; timer = 0xF0;
                    shape = 30 + variant * 10;
                }
                break;
            case 10:
                if (timer == 0) { BreakIce(); return; }
                timer--;
                if ((Scan(terrain) & 4) == 0) { BreakIce(); return; }
                break;
            case 12:
                if (--timer == 0) { routine = 10; return; }
                vx = unchecked((short)-vx);
                Move(false);
                animation.Advance();
                break;
            default: throw new InvalidOperationException("Invalid Frost Shield phase.");
        }
        Finish(input);
    }

    private byte Scan(Func<Vector, Box, Terrain> terrain)
    {
        var result = terrain(Origin, TerrainBox);
        x = result.Origin.X.RawValue >> 8;
        y = result.Origin.Y.RawValue >> 8;
        return result.Flags;
    }
    private void RequestFragments()
    {
        DebrisRequested = true;
        SoundRequested = Data(0x47);
    }

    private void BreakIce()
    {
        // The break bypasses the display pass. The slot survives until
        // the following dispatch, but the grounded image is no longer sent.
        Visible = false;
        routine = 10;
        RequestFragments();
    }

    private void Impact()
    {
        ax = 0; ay = Data(0x34 + variant);
        if (fragments != 0) { routine = 10; return; }
        RequestFragments();
        fragments = 2; routine = 2; phase = 4;
        SetAnimation(5);
        vx = (short)(unchecked((short)-vx) >> 2);
        vy = Word(0x36 + variant * 2);
        limit = Word(0x40 + variant * 2);
        shape = 0;
    }
    private void Recoil()
    {
        phase = 12; timer = 0x78;
        SetAnimation(0x12 + variant);
        vx = Face(-512); vy = 0;
    }
    private void Move(bool accelerate)
    {
        var before = new X3ActorMotion(x, y, vx, vy);
        (x, y, vx, vy) = accelerate
            ? before.Advance(-ax, -unchecked((sbyte)ay))
            : before.Advance(vertical: false);
    }
    private void AnimationSound()
    {
        byte flags = AnimationCueFlags = animation.Flags;
        int cue = (flags & 127) - 1;
        if ((flags & 127) != 0 && flags != previousFlags && cue < 3 && (sbyte)Data(0x44 + cue) >= 0)
            SoundRequested = Data(0x44 + cue);
    }
    private void Finish(Input input)
    {
        // $01:A9CD calls $02:D636 even on recoil, which skips the terrain probe.
        Visible = X3ActorWindow.Contains(x >> 8, input.CameraX, input.Width, 32) &&
            X3ActorWindow.Contains(y >> 8, input.CameraY, input.Height, 32);
        if (!Visible) routine = 10;
        previousFlags = animation.Flags;
    }
}
