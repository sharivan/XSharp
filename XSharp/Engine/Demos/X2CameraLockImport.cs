using System;
using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Triggers;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $00:DD92 leaves a five-byte admission-row link at +$0C for
    // both family-one controllers and family-two camera triggers.
    private bool TryMatchX2Placement(ReadOnlySpan<byte> record, byte family, out int x, out int y)
    {
        x = y = 0;
        if (CurrentLevelPackage is not { Game: OriginalGame.X2, NativeControllersEnabled: true } package ||
            package.Stage != CurrentStage || !package.Entries.TryGetValue("level.json", out var level) ||
            !level.TryGetProperty("sourceSha1", out var revision) || revision.ValueKind != JsonValueKind.String ||
            revision.GetString() != "637079014421563283CDED6AEAA0604597B2E33C" ||
            !package.Entries.TryGetValue("events/native.json", out var stream) ||
            stream.ValueKind != JsonValueKind.Array)
            return false;

        int offset = BinaryPrimitives.ReadUInt16LittleEndian(record[12..]) - 0xFA02;
        if (offset < 0 || offset % 5 != 0 || offset / 5 >= stream.GetArrayLength())
            return false;
        int index = offset / 5;
        var row = stream[index];
        static int Field(JsonElement entry, string name) =>
            entry.TryGetProperty(name, out var field) && field.ValueKind == JsonValueKind.Number &&
            field.TryGetInt32(out int value) ? value : -1;

        if (row.ValueKind != JsonValueKind.Object || Field(row, "index") != index ||
            Field(row, "type") != family || Field(row, "id") != record[10] || Field(row, "subtype") != record[11])
            return false;
        x = Field(row, "x");
        y = Field(row, "y");
        return x >= 0 && y >= 0;
    }

    // $02:EB51 reuses the lock marker as a pointer. The linked placement
    // still distinguishes repeated selectors at different coordinates.
    private CameraLockTrigger MatchX2CameraLock(CameraLockTrigger[] regions, ReadOnlySpan<byte> record)
    {
        if (record[10] != 0 || !TryMatchX2Placement(record, 2, out int x, out int y))
            return null;
        if (record[1] == 0)
        {
            if (BinaryPrimitives.ReadUInt16LittleEndian(record[5..]) != x ||
                BinaryPrimitives.ReadUInt16LittleEndian(record[8..]) != y)
                return null;
        }
        else
        {
            // $02:EBC5..EBDD retains the vertical limits of the last
            // successful retirement test at a stationary camera.
            int top = Camera.EventScroll.Y.Floor();
            if (BinaryPrimitives.ReadUInt16LittleEndian(record[4..]) is < 0xEE6F or >= 0xFAE4 ||
                BinaryPrimitives.ReadUInt16LittleEndian(record[6..]) != unchecked((ushort)(top + 320)) ||
                BinaryPrimitives.ReadUInt16LittleEndian(record[8..]) != unchecked((ushort)(top - 64)))
                return null;
        }

        CameraLockTrigger match = null;
        foreach (var region in regions)
        {
            var marker = region.ProximitySpawnOrigin;
            if (marker.X != x || marker.Y != y)
                continue;
            if (match != null) return null;
            match = region;
        }
        return match;
    }
}
