"""Exercise the checkout's animation metadata extractor and live countdown class."""
from native_stream_comparison import run_managed

SOURCES = (
    "XSharpShared/Serialization/SerializableAttribute.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
    "EnemyExtractor/RomImage.cs",
    "EnemyExtractor/NativeAnimationExtractor.cs",
)

PROGRAM = r"""
using System.Text.Json;
using XSharp.Enemies.Common.Native;
using XSharp.Tools.Enemies;

static int Bus(string label) => Convert.ToInt32(label.Replace(":", ""), 16);
static int Hex(string value) => Convert.ToInt32(value, 16);

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var d in doc.RootElement.EnumerateArray()) {
    string game = d.GetProperty("game").GetString()!;
    RomImage rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
    if (!string.Equals(rom.Sha1, d.GetProperty("romSha1").GetString(), StringComparison.OrdinalIgnoreCase))
        throw new InvalidDataException("Image revision changed");
    var frames = d.GetProperty("frames").EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
    var starts = d.GetProperty("paths").EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
    var visited = new HashSet<string>();
    int Read(int bus, bool single) => rom.Number(bus, single ? 1 : 2);
    int pairCount = 0, rejected = 0, extracted = 0, open = 0;
    foreach (var table in d.GetProperty("directories").EnumerateArray()) {
        int address = Bus(table.GetProperty("table").GetString()!);
        int bank = address & 0xFF0000;
        var targets = table.GetProperty("entries").EnumerateArray().Select(v => v.GetString()!).ToArray();
        foreach (var group in table.GetProperty("groups").EnumerateArray()) {
            int id = Hex(group.GetString()!);
            if (targets.Length > 128) {
                try {
                    NativeAnimationExtractor.Extract(rom, id, targets.Length);
                    throw new InvalidDataException("Revisit extractor selector limit");
                } catch (ArgumentOutOfRangeException) { rejected++; }
            } else if (targets.Any(s => starts[s].TryGetProperty("stop", out _))) {
                open++;
            } else {
                var result = NativeAnimationExtractor.Extract(rom, id, targets.Length);
                if (result.Table != address || !result.Entries.SequenceEqual(targets.Select(Bus)))
                    throw new InvalidDataException("Extractor entry mismatch");
                extracted++;
            }
            for (int selector = 0; selector < targets.Length; selector++) {
                var cpu = new NativeSpriteAnimation();
                cpu.Set(address, selector, Read);
                pairCount++;
                var seen = new HashSet<string>();
                string label = targets[selector];
                while (seen.Add(label)) {
                    visited.Add(label);
                    var row = frames[label];
                    int duration = row.GetProperty("duration").GetInt32();
                    int flags = Hex(row.GetProperty("flags").GetString()!);
                    int pose = Hex(row.GetProperty("pose").GetString()!);
                    int ticks = duration == 0 ? 256 : duration;
                    for (int i = 0; i < ticks; i++) {
                        if (cpu.ScriptAddress != (Bus(label) & 65535) || cpu.Remaining != ((duration-i) & 255) ||
                            cpu.Flags != flags || cpu.Frame != pose)
                            throw new InvalidDataException($"Clock mismatch for {game} {id:X2}/{selector:X2}");
                        if (i+1 != ticks)
                            cpu.Advance(bank, Read);
                    }
                    if (row.TryGetProperty("stop", out _)) break;
                    cpu.Advance(bank, Read);
                    label = row.GetProperty("target").GetString()!;
                    if (cpu.ScriptAddress != (Bus(label) & 65535))
                        throw new InvalidDataException("Wrong successor");
                }
            }
        }
    }
    Console.WriteLine(JsonSerializer.Serialize(new {game, pairCount, frames=visited.Count, rejected, open, extracted}));
}
"""


def compare(reports):
    expected = []
    for game, data in reports.items():
        rejected = open_groups = extracted = 0
        for t in data["directories"]:
            count = len(t["groups"])
            if len(t["entries"]) > 128:
                rejected += count
            elif any("stop" in data["paths"][pc] for pc in t["entries"]):
                open_groups += count
            else:
                extracted += count
        expected.append(dict(game=game, pairCount=data["pairs"], frames=len(data["frames"]),
                             rejected=rejected, open=open_groups, extracted=extracted))
    if run_managed(reports, SOURCES, PROGRAM) != expected:
        raise ValueError("Managed animation coverage changed")
    return expected
