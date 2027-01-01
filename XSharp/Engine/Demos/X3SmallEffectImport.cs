using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Demos;
using XSharp.Math.Fixed;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $00:9C09 dispatches the small effects during READY, before the
    // first player update. Leave gameplay controllers and input suspended.
    private void PrepareX3OpeningPalettes()
    {
        foreach (var actor in Entities.OfType<PaletteAnimation>().Where(p =>
            (p.Alive || p.Spawning) && !p.MarkedToRemove && !IsInterfaceEntity(p)).ToArray())
        {
            // Import starts from a standing host. Return its camera
            // placements to the scanner before the new map has been filled.
            if (UseOriginalObjectSlots && actor.SpawnOnCameraColumn && actor.SpawnOnNear && actor.Respawnable)
            {
                actor.RetireForProximity();
                spawnedEntities.Remove(actor);
                if (removedEntities.Remove(actor)) RemoveEntity(actor);
                continue;
            }
            EnsureImportedSpawn(actor);
            actor.RestoreClock(0, 0, pending: true);
        }
    }

    internal void ScanX3OpeningPalettes(int step = 0)
    {
        if (!UseOriginalObjectSlots) return;
        foreach (var spawner in Entities.OfType<CameraEventSpawner>().ToArray())
            spawner.ScanX3OpeningPalettes(step);
        // $00:DF3B -> $02:D859 reserves the small slot. The script waits
        // for $00:9C09, one visit after READY itself is allocated.
        foreach (var actor in Entities.OfType<PaletteAnimation>().Where(p =>
            p.Spawning && !p.MarkedToRemove && !IsInterfaceEntity(p)).ToArray())
        {
            EnsureImportedSpawn(actor);
            actor.RestoreClock(0, 0, pending: true);
        }
    }

    internal void AdvanceX1OpeningPalettes(int remaining)
    {
        // $80:9A53 dispatches $82:FA44 starting one visit after allocation.
        if (remaining < StageReadySequence.Allocated)
            AdvanceOpeningPalettes(includeControllers: false);
    }

    private void AdvanceOpeningPalettes(bool includeControllers = true)
    {
        foreach (var actor in Entities.OfType<PaletteAnimation>())
            if (actor.Alive && !actor.MarkedToRemove && !IsInterfaceEntity(actor) &&
                (includeControllers || !actor.UseControllerSlot))
                actor.AdvanceSequence();
    }

    internal void AdvanceX3OpeningEffects()
    {
        AdvanceOpeningPalettes();
        foreach (var burst in Entities.OfType<X3SmallExplosionEffect>())
            if (burst.Alive && !burst.MarkedToRemove && !IsInterfaceEntity(burst))
                burst.AdvanceBurst();
        foreach (var splash in Entities.OfType<X3WaterSplash>())
            if (splash.Alive && !splash.MarkedToRemove && !IsInterfaceEntity(splash))
                splash.AdvanceSplash();
        // READY dispatches $00:DB07 before the camera at $00:9C09.
        foreach (var source in Entities)
        {
            if (!source.Alive || source.MarkedToRemove || IsInterfaceEntity(source)) continue;
            if (source is X3MovieShake transient) transient.AdvancePulse();
            if (source is ScreenShake { TargetName: "terrain_shake", Enabled: true } terrain) terrain.AdvancePulse();
        }
        RefreshEntityCameraShake();
    }

    internal void HoldX3PauseRecords(BizHawkStart start)
    {
        // $00:C679 saves seven records. The menu refreshes the first six,
        // leaving the gameplay ID at +$0A and overwriting the selector,
        // coordinates and script only in slots with a warm +$01 latch.
        var saved = start.InitialX3PauseEffects.Span;
        if (!UseOriginalObjectSlots || saved.Length != 7 * 32) return;
        foreach (var palette in Entities.OfType<PaletteAnimation>())
        {
            int address = palette.CameraEventSlotAddress;
            int offset = address - 0x1818;
            if (!palette.Alive || palette.MarkedToRemove || IsInterfaceEntity(palette) ||
                offset is < 0 or >= 6 * 32 || offset % 32 != 0) continue;
            var menu = start.LowRam.Span.Slice(address, 32);
            var owner = saved.Slice(offset, 32);
            if (menu[0] == 0 || menu[1] != 1 || menu[10] != 0x33 ||
                owner[0] != menu[0] || owner[10] != menu[10] ||
                palette.Program != $"animations/palette-{owner[11]:X2}.json") continue;
            palette.HoldX3PauseRecord(menu[11], (Coordinate(menu[4..]), Coordinate(menu[7..])));
        }
    }

    internal void ReleaseX3PauseRecords()
    {
        foreach (var palette in Entities.OfType<PaletteAnimation>())
            palette.ReleaseX3PauseRecord();
    }

    internal void RestoreX3PauseEffects(BizHawkStart start)
    {
        ReleaseX3PauseRecords();
        // The stage has not dispatched since import. Reconstruct the WRAM
        // seen by the slot allocator without changing the original movie.
        byte[] ram = start.LowRam.ToArray();
        var saved = start.InitialX3PauseEffects.Span;
        saved.CopyTo(ram.AsSpan(0x1818));
        RestoreX3SmallEffects(ram, saved.Length / 32);
    }

    internal void RestoreX3SmallEffects(ReadOnlySpan<byte> ram) => RestoreX3SmallEffects(ram, 40);

    private void RestoreX3SmallEffects(ReadOnlySpan<byte> ram, int recordCount)
    {
        bool hasCurrent = Entities.OfType<CurrentParticles>().Any(e => !IsInterfaceEntity(e));
        var palettes = Entities.OfType<PaletteAnimation>().Where(p => !p.MarkedToRemove && !IsInterfaceEntity(p) &&
            (recordCount == 40 || p.CameraEventSlotAddress == 0 ||
                p.CameraEventSlotAddress >= 0x1818 && p.CameraEventSlotAddress < 0x1818 + 32 * recordCount)).ToArray();
        var lifts = Entities.OfType<VerticalLift>().Where(l => !IsInterfaceEntity(l)).ToArray();
        // Only the initial import replaces the checkpoint effects. The
        // pause overlay must leave the other 33 records and owners alive.
        if (recordCount == 40)
        {
            foreach (var old in Entities.Where(e => (e is CurrentParticle or VerticalLiftMotor or X3SmallExplosionEffect or X3WaterSplash) && !IsInterfaceEntity(e)).ToArray())
            {
                old.Kill();
                if (old.MarkedToRemove && removedEntities.Remove(old)) RemoveEntity(old, force: true);
            }
        }

        var slots = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40) : null;
        slots?.Pool.RestoreVacantRecords(ram, recordCount);
        // Palette programs can still run far beyond the camera column that
        // created them. Bind them before the fresh scan of the restored view.
        if (palettes.Length > 0)
            RestoreMoviePalettes(ram, palettes, slots, X3PaletteStarts, restoreColors: false, recordCount: recordCount);
        if (lifts.Length > 0) RestoreX3LiftMotors(ram, lifts, slots, recordCount);
        for (ushort source = 0x1818; source < 0x1818 + 32 * recordCount; source += 32)
        {
            var row = ram.Slice(source, 32);
            bool burst = X3SmallExplosionEffect.TryRead(row, out int age);
            bool splash = X3WaterSplash.TryRead(row, out int splashAge);
            if (!burst && !splash && (!hasCurrent || !IsCurrentSpray(row))) continue;
            ushort address = slots == null ? source : ImportAddress(slots, source, ram, recordCount);
            if (address == 0) continue;
            if (splash)
            {
                if (!Entities.TryCreate<X3WaterSplash>(out var water)) continue;
                var effect = water.Target;
                if (slots != null && !slots.TryRestoreUntilDeath(effect, address, row))
                    throw new InvalidOperationException("Water splash slot allocation changed during import.");
                effect.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
                SpawnImportedActor(effect);
                effect.RestoreMotion(splashAge, row[14]);
                continue;
            }
            if (burst)
            {
                if (!Entities.TryCreate<X3SmallExplosionEffect>(out var explosion)) continue;
                var effect = explosion.Target;
                if (slots != null && !slots.TryRestoreUntilDeath(effect, address, row))
                    throw new InvalidOperationException("Explosion slot allocation changed during import.");
                if (slots != null) effect.CameraEventSlotAddress = address;
                effect.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
                SpawnImportedActor(effect);
                effect.RestoreMotion(age, row[14], row[17], (ram[0x1F5D] & 1) != 0);
                continue;
            }
            if (!Entities.TryCreate<CurrentParticle>(out var reference)) continue;
            var particle = reference.Target;
            if (slots != null && !slots.TryRestoreUntilDeath(particle, address, row))
                throw new InvalidOperationException("Current particle slot allocation changed during import.");
            particle.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
            particle.Drift = FixedSingle.FromSubpixels(BinaryPrimitives.ReadInt16LittleEndian(row[26..]));
            SpawnImportedActor(particle);
            if (row[1] == 1) particle.RestoreMotion(255 - row[3], (row[14] & 0x80) != 0);
        }
    }

    private void RestoreX3LiftMotors(ReadOnlySpan<byte> ram, VerticalLift[] lifts, SnesObjectPoolController slots,
        int recordCount)
    {
        // Actor slots can be remapped around live checkpoint owners. Bind
        // through the recorded placement, not the host's current slot number.
        var owners = new System.Collections.Generic.Dictionary<int, VerticalLift>();
        foreach (var lift in lifts)
        {
            if (!lift.Alive || lift.MarkedToRemove || !lift.MotorActive) continue;
            var home = lift.ProximitySpawnOrigin;
            var state = X3LiftStart.Read(ram, home.X.Floor(), home.Y.Floor(), lift.Travel);
            if (state.Address != 0) owners[state.Address] = lift;
        }

        for (ushort source = 0x1818; source < 0x1818 + 32 * recordCount; source += 32)
        {
            var row = ram.Slice(source, 32);
            if (row[0] == 0 || row[10] != 0x1E || row[22] != 0x41 || row[1] is not (2 or 4) ||
                row[2] != 0 || row[19] is < 1 or > 3) continue;
            int image = row[23] & 127;
            int script = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]);
            if (image is < 4 or > 8 || script != (image < 7 ? 0x9844 + (image - 4) * 3 : 0x984F + (image - 7) * 3)) continue;
            int parent = BinaryPrimitives.ReadUInt16LittleEndian(row[27..]);
            if (parent < 0x0D18 || parent >= 0x10D8 || (parent - 0x0D18) % 64 != 0 ||
                BinaryPrimitives.ReadUInt16LittleEndian(row[30..]) != parent) continue;
            bool ending = row[1] == 4;
            owners.TryGetValue(parent, out var owner);
            if (!ending && (owner == null || BinaryPrimitives.ReadUInt16LittleEndian(ram[(parent + 62)..]) != source))
                continue;
            ushort address = slots == null ? source : ImportAddress(slots, source, ram, recordCount);
            if (address == 0 || !Entities.TryCreate<VerticalLiftMotor>(out var reference)) continue;
            var motor = reference.Target;
            if (slots != null && !slots.TryRestoreUntilDeath(motor, address, row))
                throw new InvalidOperationException("Lift motor slot allocation changed during import.");
            motor.Bind(owner, (Coordinate(row[4..]), Coordinate(row[7..])), image, row[19],
                (row[14] & 0x80) != 0, ending);
            SpawnImportedActor(motor);
        }
    }

    private static FixedSingle Coordinate(ReadOnlySpan<byte> value) =>
        FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadInt16LittleEndian(value[1..]), value[0]);

    // $39:BC14 allocates a generic moving effect. $02:F263 consumes
    // its selector at initialization, replacing it with an animation pointer.
    private static bool IsCurrentSpray(ReadOnlySpan<byte> row)
    {
        if (row[0] == 0 || row[2] != 8 || row[10] != 0x10 ||
            BinaryPrimitives.ReadInt16LittleEndian(row[26..]) is not (-64 or -128 or -256 or -512 or -1024 or -2048) ||
            BinaryPrimitives.ReadUInt32LittleEndian(row[28..]) != 0) return false;
        if (row[1] == 0) return row[11] == 0x10 && row[3] == 255;
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - 0xAB50;
        return row[1] == 1 && row[11] == 0 && row[22] == 0x1A &&
            offset is >= 0 and < 24 && offset % 3 == 0;
    }
}
