"""Compare X2 Pararoid S-38 corner contacts with its managed opening controller."""
import csv
import sys

import annotated_routines as asm
import native_visit_reports as visits


DEST = asm.ROOT / "docs/parity/native-pararoid-surfaces"
OPENING = "XSharp.Tests/Fixtures/Enemies/pararoid-s38-opening.csv"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/PararoidS38Opening.cs", OPENING,
         "XSharp.Tests/PararoidS38OpeningTests.cs", "tools/parity/test_x2_bank01_handoffs.py",
         "tools/parity/native_pararoid_surfaces.py")
SCENARIOS = [(frame, mask) for frame in (2417, 2475) for mask in range(4)]
CASES = [f"opening-{frame}-{mask}" for frame, mask in SCENARIOS]
FILTER = "FullyQualifiedName~ResearchOpeningVisits"
FIRST = 2198
CS_NAME = "OpeningResearch.cs"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class OpeningResearch
{
    [Theory]
    [InlineData(2417,0)]
    [InlineData(2417,1)]
    [InlineData(2417,2)]
    [InlineData(2417,3)]
    [InlineData(2475,0)]
    [InlineData(2475,1)]
    [InlineData(2475,2)]
    [InlineData(2475,3)]
    public void ResearchOpeningVisits(int end, int mask)
    {
        var robot = new PararoidS38Opening((2976,352));
        var wait = typeof(PararoidS38Opening).GetField("settlingUpdates", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var rows = new List<int[]>();
        for (int frame = 2198; frame <= end; frame++)
        {
            int calls = 0, px = -1, py = -1;
            CollisionData At(Vector point)
            {
                calls++;
                px = point.X.Floor();
                py = point.Y.Floor();
                if (frame != end) return py >= 448 ? CollisionData.SOLID : CollisionData.NONE;
                int x0 = end == 2417 ? 2928 : 3008;
                int y0 = end == 2417 ? 336 : 448;
                return py >= y0 && py < y0 + 16 && px >= x0 && px < x0 + 32 &&
                       (mask & (1 << ((px - x0) >> 4))) != 0 ? CollisionData.SOLID : CollisionData.NONE;
            }
            robot.Advance(2890, 2816, At);
            rows.Add([frame, (int)robot.Phase*2, robot.Origin.X.RawValue >> 8, robot.Origin.Y.RawValue >> 8,
                      calls, px, py, (int)wait.GetValue(robot)!, robot.Velocity.X.RawValue >> 8,
                      robot.Velocity.Y.RawValue >> 8]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"opening-{end}-{mask}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    from test_x2_bank01_handoffs import pararoid_ceiling_samples, pararoid_landing_samples

    image = asm.load_game("X2")
    return {2417: pararoid_ceiling_samples(image), 2475: pararoid_landing_samples(image)}


def analyze(samples, observations):
    if set(samples) != {2417, 2475} or any(set(v) != set(range(4)) for v in samples.values()):
        raise ValueError("Expected ceiling and landing scenarios")
    if set(observations) != set(CASES):
        raise ValueError("Expected two frames and four two-cell masks")
    with (asm.ROOT / OPENING).open(encoding="utf-8") as stream:
        reference = list(csv.DictReader(stream))
    results = []
    for key, (frame, mask) in zip(CASES, SCENARIOS, strict=True):
        block = visits.require_visits(observations[key], frame-FIRST+1, 10, FIRST)
        if block[:-1] != observations[f"opening-{frame}-0"][:-1]:
            raise ValueError("Managed paths differ before the material change")
        for i, r in enumerate(block[:-1]):
            expected = [int(reference[i][k]) for k in ("frame", "substate", "x", "y", "vx", "vy")]
            if [*r[:4], r[8], (-r[9]) & 65535] != expected:
                raise ValueError(f"Expected the measured opening before contact at {key}, frame {r[0]}")
        m = block[-1]
        cpu = samples[frame][mask]
        if len(cpu) != 6 or any(type(x) is not int for x in cpu) or m[4] < 0 or not 0 <= m[7] <= 255:
            raise ValueError(f"Invalid contact at {key}")
        landing = frame == 2475
        up = ((-m[9]) & 65535) if not landing else None
        results.append(dict(frame=frame, mask=mask, native=list(cpu), managed=m[1:],
                            phase=cpu[0] == m[1], origin=list(cpu[1:3]) == m[2:4],
                            verticalOrWait=cpu[5] == m[7] if landing else cpu[4] == up))
    return results


def documents(samples, observations, hashes=None):
    rows = analyze(samples, observations)
    counts = {k: sum(not r[k] for r in rows) for k in ("phase", "origin", "verticalOrWait")}
    report = dict(cases=rows, differences=counts)
    md = f"""# X2 Pararoid S-38 surface probes

[CPU instructions](../native-code/x2/x2-shared-01c8b7.md) ·
[Managed source](../../../XSharp.Enemies.X2/Enemies/Functional/PararoidS38Opening.cs) ·
[Regeneration](../../../tools/parity/native_pararoid_surfaces.py)

On the [opening fixture](../../../XSharp.Tests/Fixtures/Enemies/pararoid-s38-opening.csv),
the 65816 probe already reproduces all 338 visits. These eight trials
change only two material cells during one visit. Before each substitution
the managed phase, origin and velocities agree with the existing fixture.
Across the eight substitutions, **{counts['phase']} phase**, **{counts['origin']} origin**
and **{counts['verticalOrWait']} speed or wait** comparisons differ.

| Frame | Mask | Phase CPU / C# | X × 256 CPU / C# | Y × 256 CPU / C# | Upward speed or wait CPU / C# | Last C# probe | Calls |
| ---: | ---: | --- | --- | --- | --- | --- | ---: |
"""
    for row in rows:
        cpu, m = row["native"], row["managed"]
        a, b = (cpu[4], -m[8]) if row["frame"] == 2417 else (cpu[5], m[6])
        md += (f"| {row['frame']} | {row['mask']} | {cpu[0]} / {m[0]} | {cpu[1]} / {m[1]} | "
               f"{cpu[2]} / {m[2]} | {a} / {b} | {m[4]}, {m[5]} | {m[3]} |\n")
    md += """
## Reproduction and limits

- Use the stage-one opening, player X 2890 and camera X 2816. The CPU
  performs the preparatory pass on 2197. The managed run begins on
  2198 with a flat support predicate Y ≥ 448. The managed enum is
  multiplied by two and the vertical sign is inverted for comparison.
- On 2417 bit 0 selects a solid at X 2928–2943, bit 1 at X 2944–2959,
  both Y 336–351. The native left and right contacts have different
  consequences. Bit 0 ends ascent. Bit 1 also displaces the body to
  the left, so phase agreement alone can miss a position error.
- On 2475 use X 3008–3023 and 3024–3039, both Y 448–463.
  `$08:CD5E` leaves the last offset pair (+13,+5) at `+$29..2A` on the
  apex visit 2438. The floor lookup via `$01:C8F5` and `$08:CB5C`
  uses (3030,448), thirteen pixels to the right of the centered probe.
  Only the right tile admits phase 8 and arms the 60-visit wait.
- Reuse the unmodified terrain as a control. The artificial cells
  isolate which contact decides each transition. They do not establish
  that the different outcomes occur in normal play or in X1/X3.

[Case data](comparison.json) stores the native phase and origin, then
flags, upward velocity and the offset pair packed as a word for 2417,
or query X, query Y and wait for 2475. The [managed rows](managed.csv)
contain case, frame, phase, X, Y, call count, last sampled X and Y, wait,
VX and downward VY. Origins and velocities use 1/256 pixel units.
The case data omits the frame from the managed array.

Run `python -B tools/parity/native_pararoid_surfaces.py` with X2 configured.
Use `--compare-managed` to rebuild the measured C# side in a temporary
project. Add `--write` only when accepting an updated comparison.
"""
    return visits.pack(["X2"], FILES, CASES, observations, report, md, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
