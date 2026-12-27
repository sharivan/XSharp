using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Objects.X2;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

internal enum RideroidAdmission : byte
{
    Unreserved,
    Pending,
    Duplicate
}

public sealed partial class X2ActorDispatcher : IRabbitRideArmorSlot
{
    // ImportInitialState keeps opaque occupied records reserved for the
    // lifetime of this pool. $08:DE15 checks the entire header, then ID alone.
    [NamedSnapshotOnly] private bool importedRideroid;
    [NamedSnapshotOnly] private bool importedRabbit;
    [NamedSnapshotOnly] private byte retainedRabbitY;

    bool IRabbitRideArmorSlot.HasImportedVehicle => importedRabbit;
    byte IRabbitRideArmorSlot.VerticalFraction
    {
        get => retainedRabbitY;
        set => retainedRabbitY = value;
    }

    bool IRabbitRideArmorSlot.OwnsMarker(RabbitRideArmor marker) =>
        enemySlots != null && enemySlots.TryGetOwnedSlot(marker.Index, out _);

    int IRabbitRideArmorSlot.ReceiverOrder(Enemy enemy) =>
        enemySlots != null && enemySlots.TryGetOwnedSlot(enemy.Index, out var slot)
            ? slot.Address : int.MaxValue;

    private void InitializeRabbitPool(ReadOnlySpan<byte> lowWram = default)
    {
        importedRideroid = !lowWram.IsEmpty && HasImportedRideroid(lowWram);
        // The singleton checks only +0, unlike the two-byte enemy headers.
        importedRabbit = !lowWram.IsEmpty && lowWram[0xCC8] != 0;
        retainedRabbitY = lowWram.IsEmpty ? (byte) 0 : lowWram[0xCC8 + 7];
    }

    private static bool HasImportedRideroid(ReadOnlySpan<byte> lowWram)
    {
        for (int address = 0xD18; address < 0x10D8; address += 64)
            if ((lowWram[address] | lowWram[address + 1]) != 0 && lowWram[address + 10] == 0x2F)
                return true;
        return false;
    }

    internal static bool AdmitRabbitMarker(BaseEngine engine, Entity marker)
    {
        if (marker is not RabbitRideArmor) return true;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.PrepareEarlyPools();
        if (!dispatcher.enemySlots.UsesNativeSlots) return true;
        if (!dispatcher.enemySlots.TryAllocate(marker.Index, out _)) return false;

        // $00:DD51 reserves even when the singleton is busy. Keep the record
        // through the entire camera scan, with a fallback for a cancelled birth.
        marker.SpawnEvent += dispatcher.ReleaseRabbitMarker;
        marker.DeathEvent += dispatcher.ReleaseRabbitMarker;
        return true;
    }

    private void ReleaseRabbitMarker(Entity marker)
    {
        marker.SpawnEvent -= ReleaseRabbitMarker;
        marker.DeathEvent -= ReleaseRabbitMarker;
        if (!enemySlots.TryGetOwnedSlot(marker.Index, out var slot)) return;
        // $03:97BE sets HP before the busy check. $00:DB4B returns the
        // original marker's fractions, independently of the vehicle position.
        if (!marker.MarkedToRemove)
        {
            // Subtype 1 never rejects itself but is visible to earlier pilots.
            CheckOtherPilots(slot, null);
            enemySlots.WriteRetainedByte(marker.Index, 0x27, 3);
        }
        enemySlots.Release(marker.Index, slot.ApplyFractions(marker.Origin));
    }

    internal bool HasRideroidConflict(RideroidG pilot)
    {
        if (!enemySlots.TryGetOwnedSlot(pilot.Index, out var slot)) return false;
        // $03:979B..97AB checks at initialization. A failed reservation or
        // a cancellation before this visit must not suppress another pilot.
        if (CheckOtherPilots(slot, pilot) || importedRideroid || pilot.CameraAdmission == RideroidAdmission.Duplicate)
            return true;

        // An earlier neutral marker always releases on its own visit.
        foreach (var marker in Engine.Entities.OfType<RabbitRideArmor>())
            if (enemySlots.TryGetOwnedSlot(marker.Index, out var occupied) && occupied.Address > slot.Address)
                return true;
        return false;
    }

    private bool CheckOtherPilots(SnesObjectSlot slot, RideroidG? pilot)
    {
        // $08:DE15 sees every matching ID, including higher pending slots.
        // The engine completes births by entity index. If a higher record
        // initializes first, preserve what the lower pilots would have seen
        // before the higher record retires or becomes active.
        bool duplicate = false;
        foreach (var other in Engine.Entities.OfType<RideroidG>())
        {
            if (other == pilot || !enemySlots.TryGetOwnedSlot(other.Index, out var occupied))
                continue;
            if (other.CameraAdmission != RideroidAdmission.Unreserved && occupied.Address < slot.Address)
                other.CameraAdmission = RideroidAdmission.Duplicate;
            else
                duplicate = true;
        }
        return duplicate;
    }
}
