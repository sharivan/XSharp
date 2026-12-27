using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal void RestoreX2WaterEffects(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X2 ||
            Player is not { Physics: MegaManX2PhysicsProfile } player ||
            ram.Length != 8192 || ram[0x1FAD] != CurrentStage || ram[0x09D9] != 2) return;

        player.RestoreX2Breath(ram[0x09D8 + 0x71]);
        foreach (var old in Entities.Where(e =>
            (e is X3WaterSplash { Selector: 3 } or X2WaterBand) && !IsInterfaceEntity(e)).ToArray())
        {
            if (old is X2WaterBand)
            {
                player.X2WaterActive = player.X2WaterFirstFixedVisit = false;
                player.WaterReference = 0;
                player.SubmittedWaterScroll = player.DisplayedWaterScroll = null;
            }
            old.Kill();
            if (old.MarkedToRemove && removedEntities.Remove(old)) RemoveEntity(old, force: true);
        }

        // A submerged player can request the next bubble even if the
        // previous ones have expired. Leave unrelated dry starts untouched.
        var slots = ram[0x09D8 + 0x70] != 0 ? RestoreX2WaterPool(ram) : null;
        bool band = false;
        for (ushort source = 0x1818; source < 0x1D18; source += 32)
        {
            var row = ram.Slice(source, 32);
            bool marker = !band && IsX2WaterBand(row, ram[0x60]);
            if (!X3WaterSplash.TryReadX2Breath(row, out int phase) && !marker) continue;
            slots ??= RestoreX2WaterPool(ram);
            ushort address = ImportAddress(slots, source, ram);
            if (address == 0) continue;
            Entity actor;
            if (marker)
            {
                if (!Entities.TryCreate<X2WaterBand>(out var water)) continue;
                actor = water.Target;
                player.X2WaterActive = true;
                player.X2WaterFirstFixedVisit = false;
                player.WaterReference = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]);
                band = true;
            }
            else
            {
                if (!Entities.TryCreate<X3WaterSplash>(out var spawned)) continue;
                var effect = spawned.Target;
                effect.PrepareX2Breath(phase);
                effect.Layer = player.Layer;
                actor = effect;
            }
            if (!slots.TryRestoreUntilDeath(actor, address, row))
                throw new InvalidOperationException("Water effect slot allocation changed during import.");
            actor.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
            SpawnImportedActor(actor);
        }
    }

    private SnesObjectPoolController RestoreX2WaterPool(ReadOnlySpan<byte> ram)
    {
        var slots = SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40);
        slots.Pool.RestoreVacantRecords(ram);
        return slots;
    }

    // $02:E394 suppresses duplicate markers. The surviving $20 can be
    // far from the camera, so compare its origin with the level events.
    private bool IsX2WaterBand(ReadOnlySpan<byte> row, byte blocked)
    {
        if (row[0] != 1 || row[10] != 0x20 || row[11] != 0 ||
            customLevel?.HasWaterDisplay != true || !X2WaterRoom) return false;
        int reference = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]);
        if (CurrentStage == 10 ? row[1] != 4 || blocked != 0 || reference != 0x2E2 :
            row[1] != 2 || reference == 0) return false;
        int x = BinaryPrimitives.ReadUInt16LittleEndian(row[5..]);
        int y = BinaryPrimitives.ReadUInt16LittleEndian(row[8..]);
        return customLevel.X2WaterMarkers.Any(marker => marker.X == x && marker.Y == y);
    }
}

// The existing AdvanceX2WaterGate updates BG3. Keep its native allocation
// for as long as the imported controller remains active in this room.
internal sealed class X2WaterBand : Entity
{
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool UpdateAfterCamera => true;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.CurrentGame != OriginalGame.X2 || Engine.Player?.X2WaterActive != true)
            Kill();
    }
}
