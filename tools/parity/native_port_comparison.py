"""Compare header traversal in AudioRom.ReadBank on zero-filled control fixtures."""
from native_stream_comparison import run_managed


PROGRAM = r"""
using System.Text.Json;
using XSharp.Tools.Audio;

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var fixture in doc.RootElement.EnumerateArray()) {
    var game = fixture.GetProperty("game").GetString()!;
    byte[] image = new byte[fixture.GetProperty("size").GetInt32()];
    foreach (var part in fixture.GetProperty("control").EnumerateArray()) {
        var offset = part.GetProperty("offset").GetInt32();
        Convert.FromHexString(part.GetProperty("hex").GetString()!).CopyTo(image, offset);
    }
    var reader = new AudioRom(game.ToLowerInvariant(), "", image, 0, 0, 0, 0);
    foreach (var id in fixture.GetProperty("ids").EnumerateArray()) {
        var index = id.GetByte();
        var blocks = reader.ReadBank(index);
        var headers = blocks.Select(b => new[] { b.FileOffset - 4, b.Data.Length, b.Target }).ToArray();
        if (blocks.Any(b => b.Data.Any(v => v != 0)))
            throw new InvalidDataException("Unexpected nonzero transfer data");
        Console.WriteLine(JsonSerializer.Serialize(new { game, index, headers }));
    }
}

// Type dependency of an unrelated public method. Any use would invalidate this check.
namespace XSharp.Tools.Audio {
    public sealed class SnesCore {
        public byte ReadRam(int address) => throw new NotSupportedException();
        public void WriteRam(int address, byte value) => throw new NotSupportedException();
    }
}
"""


def compare(reports, fixtures):
    from native_port_transfers import PROFILES, asm
    expected, inputs = [], {}
    for game, report in reports.items():
        p = PROFILES[game]
        image = fixtures[game]
        parts, ids = [], []

        def control(offset, size):
            parts.append(dict(offset=offset, hex=image[offset:offset+size].hex()))

        control(asm.offset(p.entry), 17)
        control(asm.offset(p.directory), report["directoryBytes"])
        for i, slot in enumerate(report["entries"]):
            if "aliasOf" in slot:
                slot = report["entries"][int(slot["aliasOf"], 16)]
            if "blocks" not in slot:
                continue
            ids.append(i)
            headers = []
            for b in slot["blocks"]:
                pos = int(b["fileOffset"], 16)
                control(pos, 4)
                if b["count"]:
                    headers.append([pos, b["count"], int(b["target"], 16)])
            expected.append(dict(game=game, index=i, headers=headers))
        inputs[game] = dict(game=game, size=len(image), ids=ids, control=parts)
    actual = run_managed(inputs, ("AudioExtractor/AudioRom.cs",), PROGRAM)
    if actual != expected:
        raise ValueError("C# reader differs on transfer metadata")
