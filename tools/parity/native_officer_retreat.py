"""X3 Bit and Byte retreat, separating global motion phase from slot lifetime."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_officer_defeat import BIT, BYTE, officer_retreats


DEST = asm.ROOT / "docs/parity/native-officer-retreat"
FILES = ("XSharp.Bosses.X3/Controllers/BitControl.cs",
         "XSharp.Bosses.X3/Controllers/ByteControl.cs",
         "tools/parity/test_x3_officer_defeat.py", "tools/parity/native_officer_retreat.py")
CASES = ["officer-175", "officer-176"]
FILTER = "FullyQualifiedName~ResearchOfficerVisits"
CS_NAME = "OfficerResearch.cs"
FIXTURE = r"""
using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using System.Text.Json;

namespace XSharp.Tests;

public sealed class OfficerResearch
{
    [Theory]
    [InlineData(175)]
    [InlineData(176)]
    public void ResearchOfficerVisits(int ground)
    {
        var rom = File.ReadAllBytes(System.Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int skip = rom.Length & 0x7FFF;
        Assert.Equal(0x200000, rom.Length - skip);
        int Read(int addr, bool single)
        {
            Assert.Equal(0x3f, addr >> 16);
            int i = skip + 0x1f8000 + (addr & 0x7fff);
            return single ? rom[i] : rom[i] | (rom[i + 1] << 8);
        }
        var target = new Vector(64,159);
        var rows = new List<int[]>();
        var bit = new BitControl();
        bit.Enter(ground, true);
        for (int i = 0; i < 400 && !bit.Fighting; i++)
            bit.Advance(target, 32, () => 0, Read, false);
        Assert.True(bit.Fighting);
        bit.Finish(false);
        for (int i = 0; i < 400 && bit.Phase != BitPhase.Retreat; i++)
            bit.Advance(target, 0, () => 0, Read, false);
        Assert.Equal(BitPhase.Retreat, bit.Phase);
        for (int i = 0; i <= 100; i++)
        {
            rows.Add([70, i, bit.Y.RawValue >> 16, bit.Timer, bit.Phase == BitPhase.Exit ? 1 : 0]);
            if (bit.Phase == BitPhase.Exit) break;
            bit.Advance(target, 0, () => 0, Read, false);
        }
        Assert.Equal(BitPhase.Exit, bit.Phase);
        var rival = new ByteControl();
        rival.Enter(ground, true);
        for (int i = 0; i < 400 && !rival.Fighting; i++)
            rival.Advance(target, 32, false, false, Read);
        Assert.True(rival.Fighting);
        rival.Finish(false);
        for (int i = 0; i < 400 && rival.Phase != BytePhase.Retreat; i++)
            rival.Advance(target, 0, false, false, Read);
        Assert.Equal(BytePhase.Retreat, rival.Phase);
        for (int i = 0; i <= 100; i++)
        {
            rows.Add([71, i, rival.Y, rival.Timer, rival.Phase == BytePhase.Exit ? 1 : 0]);
            if (rival.Phase == BytePhase.Exit) break;
            rival.Advance(target, 0, false, false, Read);
        }
        Assert.Equal(BytePhase.Exit, rival.Phase);
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"officer-{ground}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return officer_retreats(asm.load_game("X3"))


def controllers(samples):
    if len(samples) < 4 or any(len(v) != 5 or any(type(n) is not int for n in v) for v in samples):
        raise ValueError("Invalid controller trace")
    if any(row[0] not in (BIT, BYTE) for row in samples):
        raise ValueError("Unknown officer")
    by_id = {}
    for actor in (BIT, BYTE):
        part = [r[1:] for r in samples if r[0] == actor]
        if len(part) < 2 or not part[-1][-1] == 1 or any(v[-1] != 0 for v in part[:-1]):
            raise ValueError("Missing or premature controller exit")
        by_id[actor] = visits.require_visits(part, len(part), 4, first=0)
    if [v[0] for v in samples] != [k for k, rows in by_id.items() for _ in rows]:
        raise ValueError("Unexpected officer order")
    return by_id


def compare(rows, other):
    # Mark the threshold, the end of the controller trace and actual release separately.
    turn = next((i for i, r in enumerate(rows) if r[3] == 10), None)
    if (not turn or rows[-1][4] != 0 or any(v[4] != 1 for v in rows[:-1])
            or any(v[3] != (8 if i < turn else 10) for i, v in enumerate(rows))):
        raise ValueError("Expected the selector switch and a final inactive slot")
    def first(pairs):
        return next(([i, a, b] for i, (a, b) in enumerate(pairs) if a != b), None)

    shared = [(r[0], c[1]) for r, c in zip(rows, other)]
    offset = shared[0][0] - shared[0][1]
    return dict(nativeUpper=turn, nativeRelease=len(rows)-1, nativeY=rows[turn][0],
                controllerExit=other[-1][0], controllerY=other[-1][1], firstY=first(shared),
                firstMotion=first((a, b+offset) for a, b in shared), sharedVisits=len(shared),
                controllerAtUpper=other[turn][1] if turn < len(other) else None)


def analyze(samples, observations):
    if set(samples) != {(k, p) for k in (BIT, BYTE) for p in range(8)}:
        raise ValueError("Incomplete clock sweep")
    comparisons = {}
    for name in CASES:
        traces = controllers(observations[name])
        comparisons[name] = {label: [compare(samples[k, p], traces[k]) for p in range(8)]
                             for k, label in ((BIT, "Bit"), (BYTE, "Byte"))}
    return comparisons


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    data = report[CASES[0]]
    lines = [
        "# X3 Bit and Byte retreat timing", "",
        "The native routine uses the shared clock to move the officers. In both measured "
        "controllers the timer starts at zero on retreat. There is also a separate "
        "32-visit period between leaving the upper boundary and releasing the native slot.", "",
        "See [the listing and full defeat traces](../native-code/x3/x3-shared-05a9cb.md), "
        "[BitControl](../../../XSharp.Bosses.X3/Controllers/BitControl.cs) and "
        "[ByteControl](../../../XSharp.Bosses.X3/Controllers/ByteControl.cs).", "",
        "## Aligned controls", "",
        "Visit 0 includes `$05:A9B2`, after the retreat decision. Start the X3 USA "
        "stage 01 probes at `$07:92FF` or `$3C:C86E` with the room at (5888,1280), "
        "relative Y=151 for Bit or 135 for Byte. Vary the low three bits of `$09CC` "
        "at the decision, advancing once per visit. The managed fixture enters with "
        "ground 175, completes the arrival and calls `Finish(false)`. Sample at the "
        "start of the Retreat phase, then after each advance until Exit. Ground 176 "
        "is a separate one-pixel sensitivity check.", "",
        "| Officer | Clock | First Y difference | Upper / Y | Release | Managed Exit / Y |",
        "| --- | ---: | --- | ---: | ---: | ---: |",
    ]
    for actor, results in data.items():
        for phase, row in enumerate(results):
            y = row["firstY"]
            first = f"{y[0]} ({y[1]} vs {y[2]})" if y else "None in overlap"
            lines.append(f"| {actor} | {phase} | {first} | {row['nativeUpper']} / {row['nativeY']} "
                         f"| {row['nativeRelease']} | {row['controllerExit']} / {row['controllerY']} |")
    lines += [
        "", "## Full-path clock examples", "",
        "The controlled text path reaches the Bit result on visit 352, clock phase 0. "
        "The Y samples agree through index 46. At that index BitControl enters Exit "
        "and the CPU changes the selector to 10, retaining the slot to index 78. "
        "For Byte the result is on visit 331, phase 3. At index 1 the CPU moves up "
        "and the controller moves down. Compare the first two rows before testing "
        "the boundary. In the phase 0 control Byte reaches Y=−54 at index 44. "
        "The CPU tests against −48. ByteControl tests against −64. At 45 the native "
        "Y stays at −54 while the controller moves down to 356.", "",
        "The measured Exit is a controller state. Check entity removal and any outer "
        "room timer separately. Clock shifts during speaking, hitstop or loading can "
        "change which row applies. Neither comparison tests rendered output.", "",
        "The [native rows](retreat.csv) give actor ID in decimal, clock phase, visit, "
        "relative Y, step or countdown, amplitude, selector and slot flag. The "
        "[managed rows](managed.csv) give the ground case, ID, visit, Y, timer and Exit "
        "flag. [Outcomes](comparison.json) record the first raw Y difference and the "
        "first difference after aligning the two starting heights.", "",
        "Recheck with `python -B tools/parity/native_officer_retreat.py`. Add "
        "`--compare-managed` to measure the current sources and `--write` together "
        "with that option to replace the recorded comparison.",
    ]
    docs = visits.pack(("X3",), FILES, CASES, observations, report, "\n".join(lines), hashes)
    docs["retreat.csv"] = visits.table("id phase i y step amplitude selector active".split(),
        ([actor, phase, i, *v] for (actor, phase), rows in sorted(samples.items()) for i, v in enumerate(rows)))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
