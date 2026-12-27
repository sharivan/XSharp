using System.Text.Json;
using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

public sealed partial class SnesObjectPoolController
{
    // $80:DBA7..DC19 builds the placement status records in the order
    // of the complete event stream. Other event families count too.
    // $82:8387 may clear the status byte, but leaves the pointer at +0C.
    private void RetainX1Placement(Entity actor, int family, int selector, int? parameter)
    {
        const int first = 0xFA02, stride = 5;
        if (!actor.SpawnOnNear || !actor.SpawnOnCameraColumn ||
            Engine.CurrentLevelPackage is not { Game: OriginalGame.X1, NativeControllersEnabled: true } package ||
            package.Stage != Engine.CurrentStage ||
            !package.Entries.TryGetValue("events/native.json", out var events) ||
            events.ValueKind != JsonValueKind.Array || events.GetArrayLength() > (0x10000 - first) / stride)
            return;

        var origin = actor.ProximitySpawnOrigin;
        if (origin != origin.RoundToFloor()) return;
        int x = origin.X.Floor(), y = origin.Y.Floor();
        if (x is < 0 or > 0x1FFF || y is < 0 or > ushort.MaxValue) return;

        int index = 0, link = 0, subtype = 0;
        foreach (var row in events.EnumerateArray())
        {
            int address = first + stride * index;
            if (row.ValueKind != JsonValueKind.Object || Number(row, "index") != index++)
                return;
            if (Number(row, "type") != family || Number(row, "id") != selector ||
                Number(row, "x") != x || Number(row, "y") != y)
                continue;

            int value = Number(row, "subtype");
            if (value is < 0 or > 255 || Number(row, "match") != 0)
                return;
            if (parameter.HasValue && parameter.Value != value)
                continue;
            // A heart placement carries one saved inventory bit. The
            // same selector in two different stages may use different bits.
            if (!parameter.HasValue && (value == 0 || (value & (value - 1)) != 0))
                return;
            if (link != 0) return;
            link = address;
            subtype = value;
        }

        if (link == 0) return;
        Pool.WriteRetainedWord(actor.Index, 0x0C, (ushort)link);
        if (!parameter.HasValue)
            Pool.WriteRetainedByte(actor.Index, 0x0B, (byte)subtype);

        static int Number(JsonElement row, string field) =>
            row.TryGetProperty(field, out var value) && value.ValueKind == JsonValueKind.Number &&
            value.TryGetInt32(out int result) ? result : -1;
    }
}
