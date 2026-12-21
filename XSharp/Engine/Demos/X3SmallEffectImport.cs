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
            EnsureImportedSpawn(actor);
            actor.RestoreClock(0, 0, pending: true);
        }
    }

    internal void AdvanceX3OpeningEffects()
    {
        foreach (var actor in Entities.OfType<PaletteAnimation>())
            if (actor.Alive && !actor.MarkedToRemove && !IsInterfaceEntity(actor))
                actor.AdvanceSequence();
        foreach (var burst in Entities.OfType<X3SmallExplosionEffect>())
            if (burst.Alive && !burst.MarkedToRemove && !IsInterfaceEntity(burst))
                burst.AdvanceBurst();
        // READY dispatches $00:DB07 before the camera at $00:9C09.
        foreach (var source in Entities)
        {
            if (!source.Alive || source.MarkedToRemove || IsInterfaceEntity(source)) continue;
            if (source is X3MovieShake transient) transient.AdvancePulse();
            if (source is ScreenShake { TargetName: "terrain_shake", Enabled: true } terrain) terrain.AdvancePulse();
        }
        RefreshEntityCameraShake();
    }

    internal void RestoreX3SmallEffects(ReadOnlySpan<byte> ram)
    {
        bool hasCurrent = Entities.OfType<CurrentParticles>().Any(e => !IsInterfaceEntity(e));
        var palettes = Entities.OfType<PaletteAnimation>().Where(p => !p.MarkedToRemove && !IsInterfaceEntity(p)).ToArray();
        var lifts = Entities.OfType<VerticalLift>().Where(l => !IsInterfaceEntity(l)).ToArray();
        foreach (var old in Entities.Where(e => (e is CurrentParticle or VerticalLiftMotor or X3SmallExplosionEffect) && !IsInterfaceEntity(e)).ToArray())
        {
            old.Kill();
            if (old.MarkedToRemove && removedEntities.Remove(old)) RemoveEntity(old, force: true);
        }

        var slots = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40) : null;
        slots?.Pool.RestoreVacantRecords(ram);
        // Palette programs can still run far beyond the camera column that
        // created them. Bind them before the fresh scan of the restored view.
        if (palettes.Length > 0) RestoreX3Palettes(ram, palettes, slots);
        if (lifts.Length > 0) RestoreX3LiftMotors(ram, lifts, slots);
        for (ushort source = 0x1818; source < 0x1D18; source += 32)
        {
            var row = ram.Slice(source, 32);
            bool burst = X3SmallExplosionEffect.TryRead(row, out int age);
            if (!burst && (!hasCurrent || !IsCurrentSpray(row))) continue;
            ushort address = slots == null ? source : X3ImportAddress(slots, source, ram);
            if (address == 0) continue;
            if (burst)
            {
                if (!Entities.TryCreate<X3SmallExplosionEffect>(out var explosion)) continue;
                var effect = explosion.Target;
                if (slots != null && !slots.TryRestoreUntilDeath(effect, address, row))
                    throw new InvalidOperationException("Explosion slot allocation changed during import.");
                effect.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
                SpawnImportedActor(effect);
                effect.RestoreMotion(age, row[14]);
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

    private void RestoreX3LiftMotors(ReadOnlySpan<byte> ram, VerticalLift[] lifts, SnesObjectPoolController slots)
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

        for (ushort source = 0x1818; source < 0x1D18; source += 32)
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
            ushort address = slots == null ? source : X3ImportAddress(slots, source, ram);
            if (address == 0 || !Entities.TryCreate<VerticalLiftMotor>(out var reference)) continue;
            var motor = reference.Target;
            if (slots != null && !slots.TryRestoreUntilDeath(motor, address, row))
                throw new InvalidOperationException("Lift motor slot allocation changed during import.");
            motor.Bind(owner, (Coordinate(row[4..]), Coordinate(row[7..])), image, row[19],
                (row[14] & 0x80) != 0, ending);
            SpawnImportedActor(motor);
        }
    }

    // $04:BC2D reads the program directory at $05:8000. These are the
    // first instruction offsets (after both header bytes) for X3 US.
    internal static ReadOnlySpan<ushort> X3PaletteStarts =>
    [
        0x8373, 0x8390, 0x83AD, 0x8190, 0x81A1, 0x81BE, 0x81F1, 0x81CF,
        0x81CF, 0x81E0, 0x81A1, 0x8202, 0x8269, 0x824A, 0x827A, 0x8269,
        0x824A, 0x8373, 0x83CD, 0x83CD, 0x83EA, 0x8407, 0x8449, 0x8418,
        0x8407, 0x8390, 0x8213, 0x823C, 0x824A, 0x825B, 0x823C, 0x824A,
        0x82AB, 0x82EB, 0x8438, 0x8308, 0x82C8, 0x8339, 0x832B, 0x80D2,
        0x80F5, 0x8118, 0x813B, 0x816D, 0x84BC, 0x84CD, 0x84DE, 0x84EF,
        0x8500, 0x8511, 0x8522, 0x8533, 0x8544, 0x8466, 0x8497, 0x8474,
        0x84A8, 0x8497, 0x8594, 0x85B7, 0x85B7, 0x85C5, 0x8555, 0x8572,
        0x8577, 0x857C, 0x8650, 0x865E, 0x866C, 0x8602, 0x8613, 0x8618,
        0x861D, 0x862E, 0x863F, 0x8719, 0x8727, 0x873E, 0x8755, 0x86CF,
        0x86E0, 0x80F5, 0x813B, 0x816D, 0x828B, 0x828B, 0x85F1, 0x84A8,
        0x8339, 0x8213, 0x8581, 0x8581, 0x8581, 0x8586, 0x83EA, 0x86F1,
        0x86F1, 0x86FC, 0x8356, 0x8586, 0x867D, 0x86A6, 0x867D, 0x86A6,
    ];

    private void RestoreX3Palettes(ReadOnlySpan<byte> ram, PaletteAnimation[] palettes, SnesObjectPoolController slots)
    {
        var matches = new System.Collections.Generic.Dictionary<PaletteAnimation, (ushort Source, int Frame)>();
        for (ushort source = 0x1818; source < 0x1D18; source += 32)
        {
            var row = ram.Slice(source, 32);
            int id = row[11];
            if (row[0] == 0 || row[10] != 0x33 || row[1] is not (0 or 2 or 4) || id >= X3PaletteStarts.Length)
                continue;
            int x = BinaryPrimitives.ReadUInt16LittleEndian(row[5..]);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(row[8..]);
            string program = $"animations/palette-{id:X2}.json";
            var actor = palettes.FirstOrDefault(p => p.Program == program &&
                p.ProximitySpawnOrigin.X.Floor() == x && p.ProximitySpawnOrigin.Y.Floor() == y);
            if (actor == null || matches.ContainsKey(actor)) continue;
            int frame = 0;
            if (row[1] == 4)
            {
                int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - X3PaletteStarts[id];
                if (offset < 0 || offset % 3 != 0) continue;
                frame = offset / 3;
                if (!actor.MatchesClock(frame, row[19], row[15], row[24])) continue;
            }
            matches.Add(actor, (source, frame));
            if (slots != null && actor.CameraEventSlotAddress != 0) slots.ReleaseSlot(actor, actor.Origin);
        }

        foreach (var (actor, state) in matches)
        {
            var row = ram.Slice(state.Source, 32);
            if (slots != null)
            {
                ushort address = X3ImportAddress(slots, state.Source, ram);
                if (address == 0 || !slots.TryRestoreUntilDeath(actor, address, row)) continue;
            }
            actor.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
            EnsureImportedSpawn(actor);
            if (!actor.MarkedToRemove) actor.RestoreClock(state.Frame, row[1] == 4 ? row[19] : 0, row[1] == 0);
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
