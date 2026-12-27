using System;
using System.Buffers.Binary;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>
/// X1 type 0, selector 00 reserves an item slot. The dispatch target is
/// just RTS at $80:F364 (USA) or $80:F34E (Rev 1). No pickup, collision,
/// offscreen release or event rearm follows the common slot update.
/// </summary>
[Entity]
internal sealed class X1StageSlotMarker : Entity, IX1StageObject
{
    public X1StageSlotMarker() { }

    internal ushort EventLink { get; private set; }
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    internal static void PlaceNative(BaseEngine engine, LevelPackage package)
    {
        if (!engine.UseOriginalObjectSlots || package.Game != OriginalGame.X1 || !package.NativeControllersEnabled ||
            !package.Entries.TryGetValue("events/native.json", out var events))
            return;

        static bool Number(JsonElement row, string name, out int value)
        {
            value = 0;
            return row.TryGetProperty(name, out var field) && field.ValueKind == JsonValueKind.Number &&
                field.TryGetInt32(out value);
        }

        // $80:DBA7..DC19 builds five bytes per event, including events of
        // other families. The first byte is its occupancy flag in bank $7E.
        int ordinal = 0;
        foreach (var row in events.EnumerateArray())
        {
            int index = ordinal++;
            int link = 0xFA02 + 5 * index;
            if (link + 4 > ushort.MaxValue)
                break;
            if (!Number(row, "index", out var source) || source != index ||
                !Number(row, "type", out var family) || family != 0 ||
                !Number(row, "id", out var selector) || selector != 0 ||
                !Number(row, "subtype", out var subtype) || subtype != 0 ||
                !Number(row, "match", out var match) || match != 0 ||
                !Number(row, "x", out var x) || x is < 0 or > 0x1FFF ||
                !Number(row, "y", out var y) || y is < 0 or > ushort.MaxValue)
                continue;
            var marker = engine.Entities.Create<X1StageSlotMarker>(new
            {
                CheckTouchingEntities = false,
                Origin = new Vector(x, y),
                SpawnOnCameraColumn = true
            }).Target;
            marker.EventLink = (ushort)link;
            marker.Place(respawnable: false);
        }
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // $80:DD73..DDA7 replaces the pixel words and selector pair, keeping
        // fractional bytes and the previous position until the next visit.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16).Pool;
        pool.WriteRetainedWord(Index, 5, (ushort)Origin.X.Floor());
        pool.WriteRetainedWord(Index, 8, (ushort)Origin.Y.Floor());
        pool.WriteRetainedWord(Index, 10, 0);
        pool.WriteRetainedWord(Index, 12, EventLink);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (FrameCounter != 0)
            return;
        // $80:D344..D358 (Rev 1 $80:D32E..D342). The common prefix is
        // idempotent here because this placement has no movement handler.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16).Pool;
        pool.WriteRetainedWord(Index, 0x22, pool.ReadRetainedWord(Index, 5));
        pool.WriteRetainedWord(Index, 0x24, pool.ReadRetainedWord(Index, 8));
        pool.WriteRetainedByte(Index, 14, (byte)(pool.ReadRetainedByte(Index, 14) & 127));
    }

    internal static void Restore(BaseEngine engine, SnesObjectPoolController slots,
        ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        foreach (var marker in engine.Entities.OfType<X1StageSlotMarker>().ToArray())
        {
            if (!marker.UseX1CameraEventSlot || marker.Alive || marker.Spawning || marker.MarkedToRemove)
                continue;

            ushort address = 0;
            for (int i = 0; i < slots.Capacity; i++)
            {
                ushort candidate = (ushort)(slots.StartAddress + i * slots.SlotSize);
                var record = ram.Slice(candidate, slots.SlotSize);
                if (BinaryPrimitives.ReadUInt32LittleEndian(record) != 1 ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[10..]) != 0 ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[12..]) != marker.EventLink ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[5..]) != marker.ProximitySpawnOrigin.X.Floor() ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[8..]) != marker.ProximitySpawnOrigin.Y.Floor())
                    continue;
                if (address != 0)
                {
                    address = 0; // Two claims on one event cannot both be genuine.
                    break;
                }
                address = candidate;
            }
            if (address == 0)
                continue;
            var saved = ram.Slice(address, slots.SlotSize);
            if (!slots.TryRestoreUntilDeath(marker, address, saved))
                continue;
            var home = marker.ProximitySpawnOrigin;
            marker.Origin = (FixedSingle.FromPixelsAndSubPixels(home.X.Floor(), saved[4]),
                FixedSingle.FromPixelsAndSubPixels(home.Y.Floor(), saved[7]));
            spawn(marker);
        }
    }
}
