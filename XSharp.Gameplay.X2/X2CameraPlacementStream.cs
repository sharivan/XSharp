using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.IO;

namespace XSharp.Gameplay.X2;

/// <summary>Native event rows in the order consumed by $DB8B and $DD18.
/// Index order determines each five-byte placement link in bank $7E.</summary>
internal sealed class X2CameraPlacementStream
{
    private readonly byte[] groups;
    internal int Stage { get; }
    internal ReadOnlySpan<byte> Groups => groups;

    private X2CameraPlacementStream(int stage, byte[] groups)
    {
        Stage = stage;
        this.groups = groups;
    }

    internal static X2CameraPlacementStream? Read(LevelPackage? package)
    {
        if (package is not { Game: OriginalGame.X2, NativeControllersEnabled: true } ||
            !package.Entries.TryGetValue("level.json", out var level) ||
            !level.TryGetProperty("sourceSha1", out var revision) || revision.ValueKind != JsonValueKind.String ||
            revision.GetString() != "637079014421563283CDED6AEAA0604597B2E33C" ||
            !package.Entries.TryGetValue("events/native.json", out var rows))
            return null;
        return Read(package.Stage, rows);
    }

    internal static X2CameraPlacementStream? Read(int stage, JsonElement rows)
    {
        if ((uint)stage >= 16 || rows.ValueKind != JsonValueKind.Array ||
            rows.GetArrayLength() is 0 or > (0x10000 - 0xFA02) / 5)
            return null;

        static int Field(JsonElement row, string key, int maximum) =>
            row.TryGetProperty(key, out var field) && field.ValueKind == JsonValueKind.Number &&
            field.TryGetInt32(out int value) && (uint)value <= maximum ? value : -1;

        int index = 0, column = -1, pos = 0;
        bool newColumn = true;
        var stream = new byte[8 * rows.GetArrayLength() + 1];
        foreach (var row in rows.EnumerateArray())
        {
            if (row.ValueKind != JsonValueKind.Object || Field(row, "index", index) != index)
                return null;
            ++index;
            int type = Field(row, "type", 15), match = Field(row, "match", 15);
            int x = Field(row, "x", 0x1FFF), y = Field(row, "y", 0xFFFF);
            int id = Field(row, "id", 255), subtype = Field(row, "subtype", 255), flags = Field(row, "flags", 7);
            if ((type | match | x | y | id | subtype | flags) < 0)
                return null;

            int next = x >> 5;
            if (newColumn)
            {
                // $FF in the first group is the empty-stream sentinel.
                if (next <= column || column < 0 && next == 255)
                    return null;
                column = next;
                stream[pos++] = (byte)column;
            }
            else if (next != column) return null;

            stream[pos] = (byte)(type | match << 4);
            BinaryPrimitives.WriteUInt16LittleEndian(stream.AsSpan(pos + 1), (ushort)y);
            stream[pos + 3] = (byte)id;
            stream[pos + 4] = (byte)subtype;
            BinaryPrimitives.WriteUInt16LittleEndian(stream.AsSpan(pos + 5), (ushort)(x | flags << 13));
            pos += 7;
            newColumn = (flags & 4) != 0;
        }
        if (!newColumn) return null;
        stream[pos++] = (byte)column;
        Array.Resize(ref stream, pos);
        return new(stage, stream);
    }
}
