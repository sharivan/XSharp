using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X1;

namespace XSharp.Enemies.X1;

internal sealed partial class RoadCarrierMotion
{
    // $88:9439 dispatches after the page transfers. The fractions survive
    // direction changes and the descent speed at +1C is no longer integrated.
    internal static RoadCarrierMotion FromFlightRecord(ReadOnlySpan<byte> record, int cameraLeft) =>
        new(0, 0)
        {
            x8 = BinaryPrimitives.ReadUInt16LittleEndian(record[5..]) * 8 + (record[4] >> 5),
            y2 = BinaryPrimitives.ReadUInt16LittleEndian(record[8..]) * 2 + (record[7] >> 7),
            bob = BinaryPrimitives.ReadInt16LittleEndian(record[0x37..]),
            EngineTimer = record[0x39],
            Phase = record[2],
            Step = record[3],
            Horizontal = BinaryPrimitives.ReadInt16LittleEndian(record[0x1A..]) >> 5,
            // $88:94F8 counts a word in flight. $88:95DC counts a byte during the hold.
            TurnTimer = record[2] == 10 ? record[0x33] : BinaryPrimitives.ReadUInt16LittleEndian(record[0x33..]),
            DropTimer = BinaryPrimitives.ReadUInt16LittleEndian(record[0x35..]),
            CameraLeft = cameraLeft
        };
}

public sealed partial class RoadAttackerCarrier
{
    private static int Word(ReadOnlySpan<byte> bytes, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(bytes[offset..]);

    // Only resume ordinary flight or the pre-passenger camera lock.
    // Later steps also require an imported encounter actor or an upload clock.
    private static bool TryFindFlight(ReadOnlySpan<byte> ram, out ushort address)
    {
        address = 0;
        if (ram.Length < 0x1E85)
            return false;

        for (ushort slot = 0x0E68; slot < 0x1228; slot += 64)
        {
            var record = ram.Slice(slot, 64);
            if (record[0] == 0 || record[10] != 0x1A)
                continue;
            if (address != 0 || record[1] != 2 || (record[4] & 31) != 0 || (record[7] & 127) != 0 ||
                (record[0x1A] & 31) != 0 || Word(record, 0x37) is not (1 or 0xFFFF))
                return false;
            address = slot;
        }
        if (address == 0)
            return false;

        var ship = ram.Slice(address, 64);
        if (ship[2] == 6 && ship[3] == 0)
            return ship[0x0E] < 2 && Word(ship, 0x33) != 0 && Word(ship, 0x35) != 0 && ram[0xBAA] != 0x1E;

        // $88:95A2 requests the hold. By $88:95DC the two target limits
        // agree, although $80:E1B5 is still narrowing the effective pair.
        return ship[2] == 10 && ship[3] == 4 && ship[0x0E] >= 2 && ship[0x33] is > 0 and <= 60 &&
            ram[0xBA9] == 2 && ram[0xBAA] == 0x1E && ram[0xBAB] == 4 &&
            Word(ram, 0x1E5E) == Word(ram, 0x1E60);
    }

    internal static bool SupportsEncounterHold(ReadOnlySpan<byte> ram) =>
        TryFindFlight(ram, out var address) && ram[address + 2] == 10;

    internal static bool TryImportCarrier(BaseEngine engine, SnesObjectPoolController slots, ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (slots == null || !TryFindFlight(ram, out var address))
            return false;
        var placements = engine.Entities.OfType<RoadAttackerCarrier>().ToArray();
        if (placements.Length != 1 || placements[0] is not { Spawning: false, MarkedToRemove: false } carrier)
            return false;
        // The point 2 camera already covers the carrier placement. Reuse
        // that waiting controller without spawning it a second time.
        if (carrier.Alive && (engine.CurrentStage != 0 || engine.CurrentCheckpoint?.Point != 2 ||
            carrier.activated || carrier.motion != null || carrier.startup >= 0 || carrier.CameraEventSlotAddress != 0))
            return false;

        var record = ram.Slice(address, 64);
        var flight = RoadCarrierMotion.FromFlightRecord(record, record[2] == 10 ? Word(ram, 0x1E5E) : -1);
        var player = engine.Player;
        if (flight.HoldingPlayer && player is not { Alive: true, Dying: false, EncounterHeld: false, NoClip: false,
            IsCaptured: false, MountedVehicle: null, CrossingBossDoor: false })
            return false;

        var shake = new X1HorizontalShakeControl();
        if ((ram[0x1E78] & 1) != 0)
        {
            if (ram[0x1E79] == 0 || ram[0x1E80] == 0 || ram[0x1E80] > ram[0x1E7E])
                return false;
            shake.Restore(ram[0x1E79], ram[0x1E82], ram[0x1E7E], ram[0x1E80], (ram[0x1E84] & 128) != 0);
        }

        if (!slots.TryRestoreUntilDeath(carrier, address, record))
            return false;
        if (!carrier.Alive)
        {
            carrier.Origin = flight.Position;
            spawn(carrier);
        }
        // PostSpawn can reapply the original map placement.
        carrier.Origin = flight.Position;
        carrier.motion = flight;
        carrier.activated = true;
        carrier.startup = 2 * PageLoadTicks + 2;
        carrier.retired = record[0x0E];
        carrier.arrivalShake = shake;
        if (flight.HoldingPlayer)
        {
            carrier.lockedLeft = flight.CameraLeft;
            carrier.publishedLeft = Word(ram, 0x1E56);
            carrier.publishedRight = Word(ram, 0x1E58) + engine.Camera.Width.Floor();
            carrier.closingBounds = carrier.publishedLeft != carrier.lockedLeft || Word(ram, 0x1E58) != carrier.lockedLeft;
            player.BeginEncounterHold(carrier, player.Velocity);
        }
        return true;
    }
}
