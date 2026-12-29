using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;

namespace XSharp.Enemies.X1;

public sealed partial class RoadAttacker
{
    private RoadAttackerMotion importedMotion;

    // A stopped road car still occupies two slots after the camera has moved
    // away. +$0C references the runtime event table, not the original placement.
    // Import an unplaced pair, leaving the level's camera events unchanged.
    internal static bool TryImportPair(BaseEngine engine, SnesObjectPoolController slots,
        ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!slots.Pool.UsesNativeSlots || slots.StartAddress != 0x0E68 || slots.SlotSize != 64 ||
            ram.Length < slots.StartAddress + slots.Capacity * slots.SlotSize)
            return false;

        bool imported = false;
        for (int i = 0; i < slots.Capacity; i++)
        {
            ushort address = (ushort)(slots.StartAddress + i * slots.SlotSize);
            var record = ram.Slice(address, slots.SlotSize);
            if (record[0] == 0 || record[10] != 0x11 || !slots.Pool.IsVacant(i))
                continue;

            ushort link = BinaryPrimitives.ReadUInt16LittleEndian(record[0x33..]);
            int offset = link - slots.StartAddress;
            if (offset < 0 || offset % slots.SlotSize != 0 || offset / slots.SlotSize >= slots.Capacity ||
                !slots.Pool.IsVacant(offset / slots.SlotSize))
                continue;
            var shell = ram.Slice(link, slots.SlotSize);
            if (shell[0] == 0 || shell[10] != 0x12 || BinaryPrimitives.ReadUInt16LittleEndian(shell[0x33..]) != address ||
                RoadAttackerMotion.ImportStopped(record, shell) is not { } control ||
                engine.Entities.Count > Consts.MAX_ENTITIES - 2)
                continue;

            var car = engine.Entities.Create<RoadAttacker>().Target;
            var upper = engine.Entities.Create<RoadAttackerBody>().Target;
            if (!slots.TryRestoreUntilDeath(car, address, record) || !slots.TryRestoreUntilDeath(upper, link, shell) ||
                !slots.Pool.TryGetOwnedSlot(upper.Index, out upper.Slot))
                throw new InvalidDataException("The imported Road Attacker pair could not retain both enemy slots.");

            car.Origin = control.Origin;
            car.SpawnOnNear = car.Respawnable = false;
            car.SpawnOnCameraColumn = true;
            // Preserve both submitted lists. Address and restoration order
            // do not say which vehicle was admitted first.
            car.wheelQueue = record[0x12];
            car.mapPriority = (byte)(record[0x11] >> 4 & 3);
            upper.DisplayQueue = shell[0x12];
            upper.MapPriority = (byte)(shell[0x11] >> 4 & 3);
            car.importedMotion = control;
            car.body = engine.Entities.GetReferenceTo(upper);
            upper.Owner = engine.Entities.GetReferenceTo(car);
            upper.Origin = upper.Slot.ApplyFractions(control.ShellOrigin);
            spawn(car);
            spawn(upper);
            imported = true;
        }
        return imported;
    }
}

internal sealed partial class RoadAttackerMotion
{
    internal static RoadAttackerMotion ImportStopped(ReadOnlySpan<byte> car, ReadOnlySpan<byte> shell)
    {
        static ushort Word(ReadOnlySpan<byte> record, int offset) =>
            BinaryPrimitives.ReadUInt16LittleEndian(record[offset..]);

        // $81:D9A2, $81:DDA8. Only the stationary, grounded, unloaded
        // state has been verified. The timer already includes this update.
        if (car[1] != 6 || car[2] != 2 || shell[1] != 6 || shell[2] != 2 ||
            Word(car, 0x1A) != 0 || Word(car, 0x1C) != 0 || car[0x2F] != 0 ||
            car[0x35] == 0 || car[0x27] is < 1 or > 3 || Word(car, 0x38) != 0xC8E9 ||
            Word(shell, 0x20) != 0xC933 || shell[0x2C] != 0 || Word(shell, 0x35) != 0 ||
            Word(shell, 0x37) != 0 || shell[0x3A] != 0 || Word(car, 5) != Word(shell, 5) ||
            Word(car, 8) != Word(shell, 8) || ((car[0x11] ^ shell[0x11]) & 0x40) != 0)
            return null;

        var control = new RoadAttackerMotion(new(
            FixedSingle.FromPixelsAndSubPixels(Word(car, 5), car[4]),
            FixedSingle.FromPixelsAndSubPixels(Word(car, 8), car[7])))
        {
            Phase = 6, Step = 2, deckPhase = 6, HP = car[0x27], Right = (car[0x11] & 0x40) != 0,
            timer = car[0x35], Cooldown = car[0x36], airborne = car[0x2F], below = car[0x2E],
            side = car[0x2D], springClock = shell[0x39]
        };
        // The wheels keep selector 6 without ticking. The shell loops selector
        // 2 on its own clock. Resolve its cursor from the same ROM-derived table.
        Set(control.Body, 2);
        for (int i = 0; i < 4; i++)
        {
            if (Matches(control.Body, shell) && Matches(control.Wheels, car))
                return control;
            Tick(control.Body);
        }
        return null;

        static bool Matches(Common.Native.NativeSpriteAnimation animation, ReadOnlySpan<byte> record) =>
            record[0x16] == 0x1F && animation.ScriptAddress == Word(record, 0x14) &&
            animation.Remaining == record[0x13] && animation.Flags == record[0x0F] &&
            animation.Frame == (record[0x17] & 0x7F);
    }
}
