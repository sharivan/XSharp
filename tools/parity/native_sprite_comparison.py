"""Measure the checked-out EnemyExtractor against independent assembly metadata."""
from hashlib import sha256
from struct import pack

import annotated_routines as asm
import native_sprite_assemblies as assemblies
from native_stream_comparison import run_managed

SOURCES = (
    "EnemyExtractor/GraphicsDecoder.cs", "EnemyExtractor/RomImage.cs",
    "EnemyExtractor/SpriteExtractor.cs", "EnemyExtractor/PngWriter.cs",
)

PROGRAM = r"""
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Tools.Enemies;

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var report in doc.RootElement.EnumerateArray()) {
    string game = report.GetProperty("game").GetString()!;
    var image = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
    if (image.Sha1.ToLowerInvariant() != report.GetProperty("romSha1").GetString())
        throw new InvalidDataException("Different revision");
    using var mem = new MemoryStream();
    using var writer = new BinaryWriter(mem);
    int groups = report.GetProperty("groups").GetInt32();
    int frames = 0, parts = 0;
    for (int i = 0; i < groups; i++) {
        var (table, list) = SpriteExtractor.Frames(image, i);
        writer.Write(table);
        writer.Write(list.Count);
        foreach (var frame in list) {
            writer.Write(frame.Address);
            writer.Write(frame.Parts.Count);
            frames++;
            foreach (var part in frame.Parts) {
                writer.Write((sbyte)part.X);
                writer.Write((sbyte)part.Y);
                writer.Write((byte)part.Tile);
                writer.Write((byte)part.Flags);
                writer.Write((byte)part.Size);
                parts++;
            }
        }
    }
    Console.WriteLine(JsonSerializer.Serialize(new {
        game, groups, frames, parts, digest = Convert.ToHexString(SHA256.HashData(mem.ToArray()))
    }));
}
"""


def measure(game, image, report):
    digest = sha256()
    pieces = 0
    for table in report["frameLists"]:
        addr = asm.address(table["table"].replace(":", ""))
        digest.update(pack("<II", addr, table["frames"]))
        for target in table["pointers"]:
            addr = asm.address(target.replace(":", ""))
            parts = list(assemblies.parts(game, image, addr))
            digest.update(pack("<II", addr, len(parts)))
            for part in parts:
                digest.update(pack("<bbBBB", *part))
            pieces += len(parts)
    return dict(game=game, groups=report["groups"], frames=report["frames"], parts=pieces,
                digest=digest.hexdigest().upper())


def compare(reports, images):
    observed = run_managed(reports, SOURCES, PROGRAM)
    expected = [measure(g, images[g], report) for g, report in reports.items()]
    if observed != expected:
        raise ValueError("EnemyExtractor assembly fields differ from the independent directory walk")
    for row in observed:
        print(f"{row['game']} checked {row['parts']:,} part occurrences against EnemyExtractor.")
