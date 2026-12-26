"""X2 Sea Canthller camera gate at both boundaries of the wide sweep."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank03_sea_canthller import acquisition_samples, OFFSETS


DEST = asm.ROOT / "docs/parity/native-searchlight-bounds"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs",
         "tools/parity/test_x2_bank03_sea_canthller.py", "tools/parity/native_searchlight_bounds.py")
CASES = ["search-0", "search-1"]
FILTER = "FullyQualifiedName~ResearchSearchVisits"
COLUMNS = "case visit screenX screenY phase command cue aim heading turn".split()
CS_NAME = "SearchResearch.cs"
FIXTURE = r"""
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class SearchResearch
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResearchSearchVisits(bool left)
    {
        var output = new List<int[]>();
        foreach (var (sx, sy) in new (int, int)[] {
            (0,100),(1,100),(256,100),(257,100),(100,0),(100,1),(100,224),(100,225),(1,1),(256,224) })
        {
            var beam = new SeaCanthllerSearchlightControl();
            int draws = 0;
            SeaCanthllerSearchlightControl.Update Step(Vector player, Vector camera, byte t) =>
                beam.Advance((400,400), player, camera, (0,0), t, false, true, false,
                             () => { draws++; return 0; });
            Step(left ? (323,379) : (523,463), (300,300), 0);
            if (left)
                for (int i = 1; i < 192; ++i)
                    Step((323,379), (300,300), (byte)i);
            Assert.Equal(2, beam.Phase);
            Assert.Equal(left ? 33 : 224, beam.Heading);
            var action = Step(left ? (323,463) : (523,463), (400-sx,400-sy), 0);
            output.Add([output.Count + 1, sx, sy, beam.Phase, action.Command is byte c ? c : -1,
                        action.Sound, beam.Heading, beam.Turn, beam.DrawHeading,
                        beam.Visible ? 1 : 0, beam.Narrow ? 1 : 0, action.Hit ? 1 : 0, draws]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"search-{(left ? 1 : 0)}.json"), JsonSerializer.Serialize(output));
    }
}
"""


def native():
    image = asm.load_game("X2")
    return {key: acquisition_samples(image, left=bool(i)) for i, key in enumerate(CASES)}


def analyze(samples, observations):
    output = []
    for key in CASES:
        rows = visits.require_visits(observations[key], len(OFFSETS), 13)
        if list(samples[key]) != list(OFFSETS):
            raise ValueError("Native boundary set changed")
        for row, pos in zip(rows, OFFSETS):
            visit, x, y, phase, command, cue, heading, turn, draw, visible, narrow, hit, draws = row
            if (x, y) != pos:
                raise ValueError("Different camera coordinate in managed trial")
            native_phase, native_cmd, native_cue, aim, native_heading, native_turn = samples[key][pos]
            reference = (native_phase, native_cmd, native_cue, native_heading, native_turn)
            current = (phase, command, cue, heading, turn)
            fields = ("phase", "command", "cue", "heading", "turn")
            output.append(dict(case=key, visit=visit, screen=list(pos), aim=aim,
                               cpu=list(reference), managed=list(current),
                               differing=[k for k, a, b in zip(fields, reference, current) if a != b]))
    return output


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    count = sum(bool(r["differing"]) for r in report)
    table = []
    for r in report:
        left = r["case"] == "search-1"
        cpu, cs = r["cpu"], r["managed"]
        pair = lambda i: f"{cpu[i]} / {cs[i]}"
        table.append(f"| {'Left' if left else 'Right'} | {r['screen'][0]} | {r['screen'][1]} | "
                     f"{int(r['aim'])} | {pair(0)} | {pair(1)} | {pair(2)} | {pair(3)} | {pair(4)} |")
    md = f"""# X2 Sea Canthller searchlight at the viewport edges

[CPU sweep and gate](../native-code/x2/x2-shared-03924f.md) ·
[Managed control](../../../XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs) ·
[Probe](../../../tools/parity/native_searchlight_bounds.py)

The command and phase differ in **{count} of {len(report)}** tests.
The center must satisfy `1 ≤ screenX ≤ 256` and `1 ≤ screenY ≤ 224`
before the CPU samples the player. A center directly on the left or top
camera coordinate is outside. Both positive far boundaries are inside.
Each trial starts from its own copy of the prepared sweep.

| Player | X | Y | CPU aim | Phase CPU / C# | Command CPU / C# | Cue CPU / C# | Heading CPU / C# | Turn CPU / C# |
| --- | ---: | ---: | ---: | --- | --- | --- | --- | --- |
{chr(10).join(table)}

At `$03:924F` the wide pass has already prepared the beam. A failed
`$03:94E6` test takes `BNE` at `$03:9252`. The CPU skips the cue and
the `$03:9596` aim calculation together. On tick zero the reference
controller suppresses the cue outside the rectangle but still requests
`$40` and switches to phase 4. Assert the body command as well as the
cue. A command of −1 in this report means no write or no request.

## Repeat

Set the beam center to (400,400) and subtract the offsets in the table
to obtain the camera origin. For the target at (523,463), sample the
first sweep update after initialization. For (323,463), prepare the
other side by advancing visits 1–191 with the target at (323,379).
Both acquisition trials set the logic clock to zero. These are prepared
controller states. The probes do not place this actor at every coordinate
in a normal stage traversal or test the resulting HDMA image.

Use `python -B tools/parity/native_searchlight_bounds.py` with the pinned
X2 ROM. Add `--compare-managed` for a fresh .NET run. Add `--write` to
that invocation to refresh the [comparison](comparison.json).
The [managed rows](managed.csv) contain scenario, visit, X, Y, phase,
command, cue, heading, turn, draw heading, visible, narrow, hit and
random draw count. The [CPU rows](native.csv) include entry to the
aim routine as an additional control. The visual and collision fields
from C# are context only.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, report, md, hashes)
    docs["native.csv"] = visits.table(COLUMNS, (
        [r["case"], r["visit"], *r["screen"], *r["cpu"][:3], int(r["aim"]), *r["cpu"][3:]]
        for r in report))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
