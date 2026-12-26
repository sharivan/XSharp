"""Compare the actual C# palette reader and clock in an isolated in-memory fixture."""
from native_stream_comparison import run_managed


SOURCES = (
    "XSharpShared/Serialization/SerializableAttribute.cs",
    "XSharpShared/Engine/Levels/PaletteAnimationData.cs",
    "ROMExporter/NativePalettePrograms.cs",
)


PROGRAM = r"""
using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Levels;
using XSharp.Exporter;

static int Number(JsonElement obj, string key) => obj.GetProperty(key).GetInt32();

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var report in doc.RootElement.EnumerateArray()) {
    string game = report.GetProperty("game").GetString()!;
    int gameIndex = game switch { "X1" => 0, "X2" => 1, "X3" => 2, _ => throw new InvalidDataException() };
    var raw = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
    int header = raw.Length % 32768 == 512 ? 512 : 0;
    string digest = Convert.ToHexString(SHA1.HashData(raw.AsSpan(header))).ToLowerInvariant();
    if (digest != report.GetProperty("romSha1").GetString())
        throw new InvalidDataException("Image revision changed");
    int read = 0, frames = 0, eligible = 0, definitions = 0;
    var rejected = new List<string>();
    var shipped = new HashSet<string>();
    foreach (var package in report.GetProperty("packages").EnumerateArray())
        foreach (var category in new[] { "selectors", "otherOwners" })
            foreach (var id in package.GetProperty(category).EnumerateArray()) shipped.Add(id.GetString()!);
    foreach (var pair in report.GetProperty("programs").EnumerateObject()) {
        int id = Convert.ToInt32(pair.Name, 16);
        var item = pair.Value;
        var bounds = NativePalettePrograms.Bounds(raw, gameIndex, id);
        var expectedBounds = item.GetProperty("bounds").EnumerateArray().Select(x => x.GetInt32());
        if (!new[] { bounds.Left, bounds.Right, bounds.Top, bounds.Bottom }.SequenceEqual(expectedBounds))
            throw new InvalidDataException($"Bounds differ for {game}/{pair.Name}");
        PaletteAnimationData data;
        try {
            data = NativePalettePrograms.Read(raw, gameIndex, id);
        } catch (InvalidDataException e) when (e.Message == "Palette loop does not target an earlier frame.") {
            if (shipped.Contains(pair.Name))
                throw new InvalidDataException($"A packaged program failed to parse in {game}/{pair.Name}");
            rejected.Add(pair.Name);
            continue;
        }
        read++;
        if (shipped.Contains(pair.Name)) definitions++;
        var samples = item.GetProperty("frames");
        if (Number(item, "firstColor") != data.FirstColor || Number(item, "loopFrame") != data.LoopFrame
            || samples.GetArrayLength() != data.Frames.Length)
            throw new InvalidDataException($"Program header differs for {game}/{pair.Name}");
        var clock = new PaletteSequenceControl();
        if (!clock.Advance(data, true)) throw new InvalidDataException("Missing first write");
        for (int i = 0; i < samples.GetArrayLength(); i++) {
            var expected = samples[i];
            var frame = data.Frames[i];
            int bus = Convert.ToInt32(expected.GetProperty("source").GetString()!.Replace(":", ""), 16);
            int source = header + ((bus >> 16 & 127) * 32768) + (bus & 32767);
            int duration = Number(expected, "duration");
            if (frame.Duration != duration || frame.Colors.Length != Number(item, "count"))
                throw new InvalidDataException($"Wrong frame length for {game}/{pair.Name}");
            for (int j = 0; j < frame.Colors.Length; j++)
                if (frame.Colors[j] != BinaryPrimitives.ReadUInt16LittleEndian(raw.AsSpan(source + 2 * j, 2)))
                    throw new InvalidDataException($"Color source differs for {game}/{pair.Name}");
            if (clock.Advance(data, false)) throw new InvalidDataException("Paused clock wrote a frame");
            for (int ticks = duration; ticks > 0; ticks--) {
                if (clock.Frame != i || clock.Remaining != ticks || clock.Advance(data, true) != (ticks == 1))
                    throw new InvalidDataException($"Clock differs for {game}/{pair.Name} at frame {i}");
                eligible++;
            }
            frames++;
        }
        if (clock.Frame != data.LoopFrame || clock.Remaining != data.Frames[data.LoopFrame].Duration)
            throw new InvalidDataException($"Loop transfer differs for {game}/{pair.Name}");
    }
    Console.WriteLine(JsonSerializer.Serialize(new {game, read, definitions, frames, eligible, rejected}));
}
"""


def compare(reports):
    expected = []
    for game, data in reports.items():
        programs = data["programs"]
        rejected = [code for code, program in programs.items()
                    if "boundary" in program or (game, code) == ("X2", "4A")]
        accepted = [program for code, program in programs.items() if code not in rejected]
        shipped = {code for package in data["packages"]
                   for code in package["selectors"] + package["otherOwners"]}
        expected.append(dict(game=game, read=len(accepted), definitions=len(shipped),
                             frames=sum(len(p["frames"]) for p in accepted),
                             eligible=sum(p["firstRepeat"] for p in accepted), rejected=rejected))
    if run_managed(reports, SOURCES, PROGRAM) != expected:
        raise ValueError("Managed palette reader or clock comparison changed")
    return expected
