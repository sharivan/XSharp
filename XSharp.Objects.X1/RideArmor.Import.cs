using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X1;

public sealed partial class RideArmorControl
{
    // $83:8188 tests entry to the stationary state. Its body animation holds
    // the first cell while the pilot clock advances independently.
    internal static RideArmorControl ReadMountedIdle(ReadOnlySpan<byte> slot)
    {
        if (slot[0] != 1 || slot[1] != 2 || slot[2] != (byte)RideArmorState.Idle || slot[3] != 1 ||
            slot[0x0A] != 0x40 || slot[0x16] != 0x4A || (slot[0x2B] & 4) == 0 ||
            BinaryPrimitives.ReadUInt16LittleEndian(slot[0x20..]) != 0xBB42 ||
            BinaryPrimitives.ReadUInt32LittleEndian(slot[0x1A..]) != 0 ||
            BinaryPrimitives.ReadUInt16LittleEndian(slot[0x34..]) != WalkSpeed ||
            slot[0x26] != 0 || slot[0x27] is 0 or > 16 || slot[0x3E] != 0)
            return null;

        var control = new RideArmorControl
        {
            State = RideArmorState.Idle,
            Mounted = true,
            enter = false,
            Facing = (slot[0x11] & 0x40) == 0 ? -1 : 1,
            Health = slot[0x27],
            airSpeed = WalkSpeed
        };
        control.Animation.Set(0, RideArmor.AnimationData);
        return MatchesCell(control.Animation, slot) ? control : null;
    }

    internal static bool MatchesCell(OriginalObjectAnimation clock, ReadOnlySpan<byte> record) =>
        clock.Pointer == BinaryPrimitives.ReadUInt16LittleEndian(record[0x14..]) &&
        clock.Frame == (record[0x17] & 127) && clock.Flags == record[0x0F] && clock.Remaining == record[0x13];
}

internal sealed partial class RideArmorRider
{
    internal static OriginalObjectAnimation ReadIdleClock(ReadOnlySpan<byte> slot)
    {
        if (slot[1] != 2 || slot[2] != 0x2C || slot[3] != 1 || slot[0x16] != 0x6A ||
            BinaryPrimitives.ReadUInt16LittleEndian(slot[0x20..]) != 0xBB56 || slot[0x13] == 0)
            return null;

        // $81:8E75 advances even the repeating idle pose. Resolve the
        // remaining time within this cell only, never another selector.
        var animation = new OriginalObjectAnimation();
        animation.Set(0, animations);
        while (animation.Remaining > slot[0x13])
            animation.Advance(animations);
        return RideArmorControl.MatchesCell(animation, slot) ? animation : null;
    }

    internal void RestoreIdleClock(OriginalObjectAnimation saved)
    {
        selector = 0;
        clock = saved;
        SetCurrentAnimationByName("Original", clock.Frame);
        Animating = false;
    }
}

public sealed partial class RideArmor
{
    // $83:8747 copies the pixel words and facing. Fractions and stored
    // velocities belong to each slot independently. The event marker is
    // displaced on admission and is not a key for the moving fixed slot.
    private static bool ReadMountedStart(BaseEngine engine, ReadOnlySpan<byte> ram, out RideArmor body,
        out RideArmorControl control, out OriginalObjectAnimation pilot)
    {
        body = null;
        control = null;
        pilot = null;
        if (ram.Length != 8192 || ram[0xBAA] != 0x2C || ram[0x1E7A] != 0 ||
            engine.Player is not { Alive: true, MountedVehicle: null, InputLocked: false,
                IsCaptured: false, Dying: false, NoClip: false, Physics: StrictMegaManXPhysicsProfile })
            return false;

        var player = ram.Slice(0xBA8, 0x80);
        var vehicle = ram.Slice(0xE18, 0x50);
        if (!vehicle.Slice(5, 2).SequenceEqual(player.Slice(5, 2)) ||
            !vehicle.Slice(8, 2).SequenceEqual(player.Slice(8, 2)) ||
            ((vehicle[0x11] ^ player[0x11]) & 0x40) != 0)
            return false;
        control = RideArmorControl.ReadMountedIdle(vehicle);
        pilot = RideArmorRider.ReadIdleClock(player);
        if (control == null || pilot == null)
            return false;

        // Do not create a second neutral placement or guess which marker
        // is spent on a map containing several potential vehicle owners.
        foreach (var candidate in engine.Entities.OfType<RideArmor>())
        {
            if (!candidate.NativeEventPlacement || body != null || candidate.Spawning ||
                candidate.MarkedToRemove || candidate.Rider != null || candidate.Control.Mounted ||
                candidate.Alive && (candidate.Control.State != RideArmorState.Empty ||
                    candidate.Control.Overheating || candidate.Control.Destroyed))
                return false;
            body = candidate;
        }
        return body != null;
    }

    internal static bool SupportsMountedStart(BaseEngine engine, ReadOnlySpan<byte> ram) =>
        ReadMountedStart(engine, ram, out _, out _, out _);

    internal static bool TryImport(BaseEngine engine, SnesObjectPoolController slots, ReadOnlySpan<byte> ram,
        Action<Entity> spawn)
    {
        if (!ReadMountedStart(engine, ram, out var body, out var control, out var pilot))
            return false;
        var vehicle = ram.Slice(0xE18, 0x50);
        static FixedSingle Coordinate(ReadOnlySpan<byte> field) =>
            FixedSingle.FromSubpixels((BinaryPrimitives.ReadUInt16LittleEndian(field[1..]) << 8) | field[0]);
        Vector origin = new(Coordinate(vehicle[4..]), Coordinate(vehicle[7..]));
        body.Origin = origin;
        if (!body.Alive)
            spawn(body);
        // Normal placement applies the approach offset. The saved fixed
        // slot already includes that displacement and all later movement.
        body.Origin = origin;
        body.Control = control;
        body.previousState = control.State;
        body.lift = null;
        body.landingShake = new();
        body.struck.Clear();
        body.pressed = Keys.NONE;
        body.Direction = control.Facing < 0 ? Direction.LEFT : Direction.RIGHT;
        body.Velocity = Vector.NULL_VECTOR;
        body.Health = control.Health;
        body.Invincible = false;
        body.InvisibleOnNextFrame = false;
        body.SetCurrentAnimationByName("Original", control.Animation.Frame);
        body.Animating = false;
        body.held = engine.Player.Keys;
        var head = body.AttachRider(engine.Player) ??
            throw new InvalidDataException("The restored X1 vehicle could not take control of its rider.");
        spawn(head);
        head.RestoreIdleClock(pilot);
        body.SynchronizeRider();
        return true;
    }
}
