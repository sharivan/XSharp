"""Exercise the existing capsule subset on complete, bounded text programs."""
from native_stream_comparison import run_managed

FILES = [
    "XSharpShared/Serialization/SerializableAttribute.cs",
    "XSharp/Engine/Players/X1CapsuleDialogueTextControl.cs",
    "XSharp/Engine/Players/X3CapsuleDialogueTextControl.cs",
]


PROGRAM = r"""
using System.Text.Json;
using System.Security.Cryptography;
using XSharp.Engine.Players;

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var d in doc.RootElement.EnumerateArray()) {
    var game = d.GetProperty("game").GetString()!;
    var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_"+game)!);
    if (Convert.ToHexString(SHA1.HashData(image)).ToLowerInvariant() != d.GetProperty("romSha1").GetString())
        throw new InvalidDataException("Unknown revision");
    foreach (var entry in d.GetProperty("programs").EnumerateObject()) {
        var program = image.AsSpan(Convert.ToInt32(entry.Value.GetProperty("fileOffset").GetString(), 16),
                                   entry.Value.GetProperty("length").GetInt32());
        var measures = new List<int>();
        bool accepted = true;
        foreach (string mode in new[] {"page", "advance", "start"}) {
            /* controller */
        }
        Console.WriteLine(JsonSerializer.Serialize(new { game, address=entry.Name, accepted, measures }));
    }
}
"""

RUN = r"""
if (game == "X1") {
    X1CapsuleDialogueTextControl c;
    try { c = new X1CapsuleDialogueTextControl(program); }
    catch (InvalidDataException) { accepted = false; break; }
    int visits = 0;
    while(c.Active) {
        if (++visits > 100000) throw new InvalidDataException("No text task retirement");
        c.Advance(new(AdvanceRequested: mode == "advance" ||
                      mode == "page" && c.Snapshot.Phase == X1CapsuleDialogueTextControl.Phase.PageWait,
                      StartHeld: mode == "start"));
    }
    if (c.Snapshot.Position != program.Length || c.Snapshot.Visible != 0 || c.Snapshot.Mouth != 1)
        throw new InvalidDataException("Unexpected final state");
    measures.Add(visits-1);
}
"""


def compare(reports):
    program = PROGRAM.replace("/* controller */", RUN+" else "+RUN[RUN.index("{"):].replace("X1", "X3"))
    rows = run_managed(reports, FILES, program)
    expected = []
    for g, report in reports.items():
        accepted = 0
        for label, d in report["programs"].items():
            support = d["capsuleSubset"]
            accepted += support
            waits = [d["timing"][m]["wait"] for m in ("page", "advance", "start")] if support else []
            expected.append(dict(game=g, address=label, accepted=support, measures=waits))
        print(f"{g} {accepted} of {len(report['programs'])} physical programs in the capsule subset.")
    if rows != expected:
        example = next(((a, b) for a, b in zip(rows, expected) if a != b), (len(rows), len(expected)))
        raise ValueError(f"Review capsule acceptance or waits {example}")
    print("Checked controller acceptance, wait totals and retirement on all accepted programs.")
