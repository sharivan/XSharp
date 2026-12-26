"""Compare the native directory interpretation to the checked-out X2 and extractor code."""
from hashlib import sha256
from struct import pack

from native_object_programs import PROFILES, batches, snes
from native_sprite_comparison import SOURCES
from native_stream_comparison import run_managed

FILES = SOURCES + (
    "XSharpShared/Serialization/SerializableAttribute.cs",
    "XSharp.Gameplay.X2/X2SpriteGraphicsControl.cs",
    "XSharp.Gameplay.X2/X2ObjectGraphicsMetadata.cs",
    "XSharp.Gameplay.X2/X2ObjectGraphicsTransferTask.cs",
)

PROGRAM = r"""
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Tools.Enemies;

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var report in doc.RootElement.EnumerateArray()) {
    string game = report.GetProperty("game").GetString()!;
    var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
    if (rom.Sha1.ToLowerInvariant() != report.GetProperty("romSha1").GetString())
        throw new InvalidDataException("Different revision");
    var extents = SpriteExtractor.ResourceTableExtents(rom).Select(v => new { v.Address, v.Count }).ToArray();
    string? digest = null;
    if (game == "X2") {
        var objects = rom.Read(0x2A8000, 0x8000);
        var resources = rom.Read(0x068000, 0x8000);
        using var memory = new MemoryStream();
        using var writer = new BinaryWriter(memory);
        int count = X2ObjectGraphicsMetadata.GetStageCount(objects);
        writer.Write(count);
        for (int stage = 0; stage < count; stage++) {
            int sets = X2ObjectGraphicsMetadata.GetLoadSetCount(objects, stage);
            writer.Write(sets);
            for (int index = 0; index < sets; index++) {
                var selected = X2ObjectGraphicsMetadata.ReadLoadSet(objects, stage, index);
                writer.Write(selected.Length);
                ushort cursor = 0;
                foreach (var entry in selected) {
                    writer.Write(entry.Resource);
                    writer.Write(entry.DestinationWord);
                    writer.Write(entry.PaletteOffset);
                    writer.Write(entry.PalettePage);
                    var size = X2ObjectGraphicsMetadata.ReadResource(resources, entry.Resource).OutputSize;
                    writer.Write(size);
                    var script = X2ObjectGraphicsMetadata.ReadTransferScript(objects, entry.Resource);
                    var task = new X2ObjectGraphicsTransferTask(script, cursor, entry.DestinationWord);
                    int pending = 0;
                    while (!task.Completed) {
                        if (++pending > 512) throw new InvalidDataException("Hung queue");
                        var batch = task.Resume(0);
                        writer.Write(batch.UsedUnits);
                        writer.Write((byte)batch.Transfers.Count);
                        foreach (var item in batch.Transfers) {
                            writer.Write(item.VramIncrement);
                            writer.Write(item.DestinationWord);
                            writer.Write(item.ByteCount);
                            writer.Write((ushort)item.SourceAddress);
                            writer.Write((byte)(item.SourceAddress >> 16));
                        }
                    }
                    writer.Write(task.ConsumedBytes);
                    cursor += size;
                }
            }
        }
        digest = Convert.ToHexString(SHA256.HashData(memory.ToArray()));
    }
    Console.WriteLine(JsonSerializer.Serialize(new { game, extents, digest }));
}
"""


def x2_plan(data):
    sets = {item["address"]: item["records"] for item in data["loadSets"]}
    digest = sha256()
    digest.update(pack("<I", len(data["stages"])))
    for stage in data["stages"]:
        digest.update(pack("<I", len(stage["selectors"])))
        for target in stage["selectors"]:
            records = sets[target]
            digest.update(pack("<I", len(records)))
            for row in records:
                key = int(row["resource"], 16)
                script = data["scatter"][key]
                digest.update(pack("<BHHBH", key, int(row["destinationWord"], 16),
                                   int(row["paletteOffset"], 16), row["adjustment"], row["outputBytes"]))
                if not row["bypass"] and script["rows"]:
                    for budget, descriptors in batches("X2", row, script):
                        digest.update(bytes([budget, len(descriptors)]))
                        for value in descriptors:
                            digest.update(value)
                digest.update(pack("<H", row["requestedBytes"]))
    return digest.hexdigest().upper()


def extents(data):
    """Bound the last profiled slot again using only the extractor's stage prefix."""
    profile = PROFILES[data["game"]]
    stages = data["stages"][:profile.lists]
    addresses = [snes(row["table"]) for row in stages]
    stop = min(snes(row["address"]) for row in data["loadSets"])
    limits = sorted(set(addresses+[stop]))
    counts = {a: (b-a)//2 for a, b in zip(limits, limits[1:])}
    return [dict(Address=addr | 0x800000, Count=counts[addr]) for addr in addresses]


def compare(reports):
    result = run_managed(reports, FILES, PROGRAM)
    if [row["game"] for row in result] != list(reports):
        raise ValueError("Missing managed object readers")
    for row in result:
        game = row["game"]
        data = reports[game]
        if row["extents"] != extents(data):
            raise ValueError(f"{game} extractor prefix bounds have changed")
        if game == "X2" and row["digest"] != x2_plan(data):
            raise ValueError("X2 object loading or transfer plans differ")
        print(f"{game} checked EnemyExtractor prefix and last table width {row['extents'][-1]['Count']}.")
