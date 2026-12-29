using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

public sealed partial class X2AirborneBusterTask
{
    [XSharp.Serialization.NamedSnapshotOnly] private X2BusterControl? firstShot;

    /// <summary>$08:DB28. A receiver that reached zero leaves the box
    /// available for later slots in this sweep. The next $F968 visit
    /// still enters routine six once, regardless of the number of hits.</summary>
    public bool ConfirmPrimaryDepletion(Box receiver)
    {
        if (firstShot is not { CanDamage: true } shot) return false;
        var weapon = shot.Origin + shot.Hitbox;
        if (!X2BusterControl.Intersects(weapon, receiver)) return false;
        shot.Hit(true, X2BusterControl.ContactPoint(receiver, weapon, shot.Origin));
        return shot.ConfirmDepletion();
    }

    // $00:F968 calls $01:8AC7 for weapon $03. The player has already
    // incremented +35. The weapon owns +7D, including the visit after the
    // camera rejects its submission. Other occupied slots belong to the host.
    private X2ArmFlightWork VisitFirst(X2PlayerDispatchWork dispatch, ushort cameraX, ushort cameraY,
        X2GraphicsTransferQueue queue, ReadOnlySpan<byte> bank05, ushort resourceBase)
    {
        var player = dispatch.Player;
        if (partCount != 0 || player.Arm.Charged7D != (firstShot == null ? 0 : 1) ||
            dispatch.ArmRequest is { First: false } || player.Shot.Active35 == 0)
            throw new NotSupportedException("Expected one X2 full-charge owner without overlapping arm parts.");
        var position = new Vector(FixedSingle.FromRawValue(unchecked(player.Motion.XRaw << 8)),
            FixedSingle.FromRawValue(unchecked(player.Motion.YRaw << 8)));
        int clocks;
        if (dispatch.ArmRequest is X2ArmDispatchRequest request)
        {
            if (firstShot != null || (uint)request.Slot >= 9 ||
                (WeaponMask & ((2 << request.Slot) - 1)) != (1 << request.Slot) - 1)
                throw new InvalidOperationException("The first arm request must name the first free weapon slot.");

            // Allocation writes integer coordinates, leaving both fractions
            // and the two speed words from the vacant record untouched.
            var vacant = weapons.VacantRecord(request.Slot);
            var velocity = new Vector(FixedSingle.FromRawValue(BinaryPrimitives.ReadInt16LittleEndian(vacant[26..]) << 8),
                FixedSingle.FromRawValue(-BinaryPrimitives.ReadInt16LittleEndian(vacant[28..]) << 8));
            if (!weapons.TryAllocate(0, out slots[0]) || slots[0].Address != request.Address)
                throw new InvalidOperationException("The first arm slot changed during allocation.");
            flags = (byte)((player.Flags11 & 0x70) | 6);
            bool right = (flags & 64) != 0;
            var origin = X2BusterControl.GunOrigin(position, request.Command3C, right);
            firstShot = new();
            firstShot.Initialize(request.Actor, request.Command3C, right, slots[0].ApplyFractions(origin), velocity);
            player = player with { Arm = player.Arm with { Charged7D = 1 } };
            clocks = right ? 1452 : 1484;
        }
        else
        {
            var shot = firstShot ?? throw new InvalidOperationException("Missing first arm projectile.");
            var before = shot.OriginalState;
            shot.Step(position, cameraX, cameraY);
            if (!shot.Alive)
            {
                // $01:8BB4 uses the normal slot retirement after a camera miss.
                weapons.Release(0, shot.Origin);
                player = player with
                {
                    Shot = player.Shot with { Active35 = (byte)(player.Shot.Active35 - 1) },
                    Arm = player.Arm with { Charged7D = 0 }
                };
                clocks = 752;
            }
            else
            {
                queue.AppendChargedBusterFlight(before, shot.OriginalState, bank05, loadedResourceBase: resourceBase);
                // $01:8AFE clears the lethal notification and rejoins
                // $01:8B04 without consuming an extra animation visit.
                clocks = FirstShotClocks(before, (flags & 64) != 0) + (before.Routine == 6 ? 76 : 0);
                // $08:C9B8 uploads even on the last flight visit. The
                // following $00:D859 exits at X before testing Y.
                if (!shot.DrawRequested)
                    clocks -= unchecked((ushort)(shot.Origin.X.Floor() - cameraX + 32)) >= 320 ? 432 : 268;
            }
        }

        var state = firstShot.OriginalState;
        var actor = new X2ArmFlightActor(slots[0].Address, 0, 0,
            (firstShot.Origin.X.RawValue >> 8) & 0xFFFFFF, (firstShot.Origin.Y.RawValue >> 8) & 0xFFFFFF,
            (short)(firstShot.Velocity.X.RawValue >> 8), (short)(-firstShot.Velocity.Y.RawValue >> 8),
            0, state.AnimationRemaining, state.AnimationFrame, flags, clocks, firstShot.DrawRequested)
        {
            Group = 0x9E,
            PrimaryHitbox = firstShot.CanDamage ? firstShot.Origin + firstShot.Hitbox : null
        };
        if (!firstShot.Alive) firstShot = null;
        return new(player, [actor], 1) { Display = dispatch.ArmDisplay, Launch = dispatch.ArmRequest };
    }

    private static int FirstShotClocks(X2BusterState before, bool right)
    {
        // $01:8B26 follows the muzzle. The first entry and reloads
        // have separate upload costs, including repeated images.
        if (before.State == 0)
        {
            int prepare = before.Substate == 0 ? 6892 :
                before.AnimationRemaining == 1 ? 5082 :
                (before.AnimationFlags & 128) != 0 ? 2824 : 2754;
            return prepare + (right ? 0 : 32);
        }
        // $01:8B45 selects velocity and script before any translation.
        if (before.Substate == 0) return right ? 6178 : 6196;
        int flight = before.AnimationRemaining == 1 ?
            5992 + ((before.AnimationFlags & 128) != 0 ? 108 : 0) : 2604;
        return flight + (right ? 0 : 6);
    }
}
