using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 USA $01:BAC8. Player pose, clock, terrain and child allocation belong to the host.</summary>
[Serializable]
public sealed class X3ChargedFrostShieldControl
{
    public readonly record struct Input(Vector Player, byte Image, bool Right, int GlobalFrame,
        int CameraX, int CameraY, int? WaterY = null, bool HoldRemoval = false, int Width = 256, int Height = 224)
    {
        internal bool ReleaseArm { get; init; }
    }

    public readonly record struct ProjectileSlot(Box? Bounds, byte Response, bool Excluded = false);

    private X3WeaponAnimation animation = new();
    private int x, y;
    private short vx, vy;
    private bool wet, child;
    private static byte Data(int offset) => X3FrostShieldData.Charged[offset];

    public bool Alive { get; private set; }
    public bool Right { get; private set; }
    public bool Visible { get; private set; }
    // The rising and floating bubble keeps the lock set at $01:BAE3.
    // The dry parent reaches phase four before $01:BC27 clears it.
    internal byte ReceiverLock { get; private set; }
    public bool CanDamage => Alive && Routine is 2 or 6 && Phase is 4 or 12 && ReceiverLock == 0;
    public byte Routine { get; private set; }
    public byte Phase { get; private set; }
    public int Timer { get; private set; }
    public byte Image => animation.Frame;
    public byte Remaining => animation.Remaining;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    public bool HoldArmRequested { get; private set; }
    public bool InterceptionRequested { get; private set; }
    public int InterceptedSlot { get; private set; } = -1;
    public bool ChildRequested { get; private set; }
    public bool TrailRequested { get; private set; }
    public bool ReflectionRequested { get; private set; }
    public Vector ReflectionOrigin { get; private set; }
    public byte? FragmentImage { get; private set; }
    public byte? SoundRequested => FragmentImage.HasValue ? (byte)0x2C : null;

    private ushort HitboxAddress => child ? (ushort)0xBAD8 : wet ? (ushort)0xBACE : (ushort)0xBACA;
    // $01:BB11 starts the timer. Only $01:BBA1/$BBCB install the held box.
    internal ushort? SlotHitbox => Phase >= 2 ? HitboxAddress : null;
    public Box Hitbox => X3WeaponHitboxes.At(HitboxAddress, Right);

    public static int? WaterSurface(int stage, int cameraX, bool enabled) => X3Water.Surface(stage, cameraX, enabled);

    internal void TranslateAttachment(Vector delta)
    {
        x += delta.X.RawValue >> 8;
        y += delta.Y.RawValue >> 8;
    }

    public void Begin(Vector gun, bool right, bool detached = false) =>
        Begin(gun, right, detached, Vector.NULL_VECTOR);

    internal void Begin(Vector gun, bool right, bool detached, Vector retainedVelocity) =>
        Begin(gun, right, detached, retainedVelocity, 0);

    internal void Begin(Vector gun, bool right, bool detached, Vector retainedVelocity, byte retainedLock)
    {
        if (Alive) throw new InvalidOperationException("Charged Frost Shield is already active.");
        ClearRequests();
        Alive = Visible = true;
        Right = right;
        wet = false;
        child = detached;
        // INC +$30 wraps. The detached branch at $01:BB43 writes zero.
        ReceiverLock = child ? (byte)0 : unchecked((byte)(retainedLock + 1));
        ReflectionOrigin = default;
        Place(gun);
        Routine = 2;
        Phase = child ? (byte)12 : (byte)0;
        Timer = child ? 180 : 360;
        // The muzzle writes coordinates only. The child initializes both
        // speed words, while a new parent keeps the slot's previous values.
        vx = child ? Face(256) : (short)(retainedVelocity.X.RawValue >> 8);
        vy = child ? (short)768 : (short)(-retainedVelocity.Y.RawValue >> 8);
        animation.Set(0x10, child ? (byte)15 : (byte)10);
    }

    public void Contact() => Contact(true, Origin.RoundToFloor());

    internal void Contact(bool receiverDestroyed, Vector point)
    {
        if (!CanDamage) return;
        ReflectionOrigin = point;
        // $04:CF4E inhibits further hits when the receiver survives.
        // $04:CF60 leaves either dry form available to the next receiver.
        if (!receiverDestroyed)
        {
            Routine = 8;
            Phase = 0;
            ReceiverLock = 1;
        }
        else Routine = 6;
    }

    public void Reflect(Vector hit)
    {
        if (!CanDamage) return;
        ReflectionOrigin = hit;
        Routine = 8;
    }

    private void Place(Vector position)
    {
        x = position.X.RawValue >> 8;
        y = position.Y.RawValue >> 8;
    }

    private short Face(int speed) => (short)(Right ? speed : -speed);

    private void ClearRequests()
    {
        HoldArmRequested = InterceptionRequested = ChildRequested = TrailRequested = ReflectionRequested = false;
        InterceptedSlot = -1;
        FragmentImage = null;
    }

    private void Remove(bool breakIce)
    {
        Visible = false;
        if (breakIce) FragmentImage = Data(wet ? 25 : 24);
        Phase = 0;
        Routine = 10;
    }

    private bool Attach(Input input)
    {
        Right = input.Right;
        if (!X3BusterControl.TryGunOrigin(input.Player, input.Image, Right, out var gun))
        {
            Remove(Phase != 0);
            return false;
        }
        // $01:8C24 only overwrites integer words.
        x = (gun.X.Floor() << 8) | (x & 255);
        y = (gun.Y.Floor() << 8) | (y & 255);
        HoldArmRequested = true;
        return true;
    }

    // $04:CC0E scans $1318..$1517 in slot order. $04:CC5C uses
    // integer coordinates and includes contact on a shared edge.
    private int ScanProjectiles(ReadOnlySpan<ProjectileSlot> slots)
    {
        var box = Hitbox;
        int left = (Origin.X + box.Left).Floor(), right = (Origin.X + box.Right).Floor();
        int top = (Origin.Y + box.Top).Floor(), bottom = (Origin.Y + box.Bottom).Floor();
        for (int i = 0; i < System.Math.Min(8, slots.Length); i++)
        {
            var slot = slots[i];
            if (slot.Excluded || slot.Bounds is not Box other || slot.Response == 13)
                continue;
            if (other.Left.Floor() > right || other.Right.Floor() < left ||
                other.Top.Floor() > bottom || other.Bottom.Floor() < top)
                continue;
            return slot.Response == 0 ? -1 : i;
        }
        return -1;
    }

    public void Step(Input input, Func<Vector, Box, X3FrostShieldControl.Terrain> terrain,
        ReadOnlySpan<ProjectileSlot> projectiles = default)
    {
        ClearRequests();
        if (!Alive) return;
        if (Routine == 10)
        {
            if (Phase != 0) Alive = Visible = false;
            else if (!input.HoldRemoval) Phase = 1;
            return;
        }
        if (Routine == 8)
        {
            ReflectionRequested = true;
            Remove(false);
            return;
        }
        if (Routine == 6)
        {
            if (child) { Remove(true); return; }
            Phase = Data(wet ? 27 : 26);
            // $01:BCFE..BD11 returns the dry parent to phase four without
            // changing +$01. The next visit still enters through mode six.
            if (wet) Routine = 2;
        }

        // Stop the held shield before it can intercept a shot or release a
        // child on its last tick. The bubble and detached ice move on their own.
        if (input.ReleaseArm && Phase < 8)
        {
            Remove(Phase != 0);
            return;
        }

        switch (Phase)
        {
            case 0:
                if (!Attach(input)) return;
                animation.Advance();
                if (animation.Marker && Remaining == 1)
                {
                    wet = (y >> 8) >= input.WaterY;
                    if (wet) vx = vy = 0;
                    Phase = wet ? (byte)6 : (byte)2;
                    animation.Set(0x10, wet ? (byte)13 : (byte)12);
                }
                break;
            case 2:
            case 6:
                if (animation.Marker) Phase += 2;
                else animation.Advance();
                if (!Attach(input)) return;
                break;
            case 4:
                if (--Timer == 0)
                {
                    Timer = ReceiverLock = 180; // $01:BC0F writes B4 before allocating the child.
                    ChildRequested = true;
                    Remove(true);
                    return;
                }
                ReceiverLock = 0;
                InterceptionRequested = Visible;
                if (InterceptionRequested)
                    InterceptedSlot = ScanProjectiles(projectiles);
                if (!Attach(input)) return;
                break;
            case 8:
                if (input.WaterY is not int surface || (y >> 8) < surface) { Remove(true); return; }
                if ((y >> 8) - 16 < surface)
                {
                    Phase = 10;
                    Timer = 240;
                    break;
                }
                // $01:BC45 clamps before the signed acceleration step.
                vy = (short)(System.Math.Min(256, (int)vy) + 16);
                MoveWater(terrain);
                break;
            case 10:
                if (--Timer == 0) { Remove(true); return; }
                int index = 28 + ((input.GlobalFrame >> 5) & 3) * 2;
                vy = (short)(Data(index) | Data(index + 1) << 8);
                MoveWater(terrain);
                break;
            case 12:
                if (--Timer == 0) { Remove(true); return; }
                vy = (short)(System.Math.Max(-2048, (int)vy) - 32);
                x = (x + vx) & 0xFFFFFF;
                y = (y - vy) & 0xFFFFFF;
                var collision = terrain(Origin, Hitbox);
                Place(collision.Origin);
                if ((collision.Flags & 3) != 0) { Remove(true); return; }
                if ((collision.Flags & 4) != 0)
                {
                    vy = 0;
                    if ((input.GlobalFrame & 7) == 0)
                    {
                        TrailRequested = true;
                        vx = Face(768);
                    }
                }
                break;
            default: throw new InvalidOperationException("Invalid charged Frost Shield phase.");
        }
        int dx = (x >> 8) - input.CameraX, dy = (y >> 8) - input.CameraY;
        Visible = dx >= -32 && dx < input.Width + 32 && dy >= -32 && dy < input.Height + 32;
        if (!Visible && Phase >= 8) Remove(false);
    }

    private void MoveWater(Func<Vector, Box, X3FrostShieldControl.Terrain> terrain)
    {
        y = (y - vy) & 0xFFFFFF;
        Place(terrain(Origin, Hitbox).Origin);
    }
}
