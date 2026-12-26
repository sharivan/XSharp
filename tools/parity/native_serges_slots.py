"""Compare Serges shot admission and launch arithmetic with the existing .NET slot and vector helpers."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank29_serges import BODY, SLOTS, position, prepare, serges_visits, velocity


DEST = asm.ROOT / "docs/parity/native-serges-slots"
FILES = ("XSharpShared/Engine/Parity/SnesObjectSlotPool.cs", "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
         "XSharpShared/Engine/Parity/X2Cx4Geometry.cs", "XSharpShared/Math/Fixed/FixedSingle.cs",
         "XSharpShared/Math/Fixed/Geometry/Vector.cs", "tools/parity/native_cx4_polar.py",
         "tools/parity/native_cx4_bridge.py", "tools/parity/native_cx4_segments.py",
         "tools/parity/test_x2_bank29_serges.py", "tools/parity/test_x2_bank01_pickups.py",
         "tools/parity/native_serges_slots.py")
CASES = [f"serges-{seed}-{bounded}" for seed in (0, 1) for bounded in (1, 0)]
COLUMNS = "t retire sourceX sourceY angle free admitted slot x y dx dy movedX movedY".split()
CS_NAME = "X2SergesSlotsResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SergesSlots"
FIXTURE = r"""
using System.Text.Json;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class SergesSlotsResearch
{
    private static Vector At(int x, int y, int fx, int fy) =>
        new(FixedSingle.FromPixelsAndSubPixels(x, fx), FixedSingle.FromPixelsAndSubPixels(y, fy));

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    public void ResearchX2SergesSlots(int seed, int bounded)
    {
        // Use CPU-derived positions and retirement events as controlled inputs.
        int[][] releases =
        [
            seed == 0 ? new[] {220, 96, 3804, 735, 0, 16} : new[] {219, 96, 3806, 730, 0, 160},
            [256, 241, 3950, 495, 218, 131],
            [256, 244, 3980, 493, 18, 216],
            [258, 247, 4000, 495, 0, 0],
            [262, 250, 4019, 494, 78, 136],
            [266, 238, 3864, 494, 226, 2],
            [268, 253, 4048, 495, 125, 205],
            [272, 232, 3805, 646, 142, seed == 0 ? 50 : 194],
            [272, 235, 3802, 555, 35, 0]
        ];
        int Raw(FixedSingle value) => value.RawValue >> 8;
        var pool = new ContentObjectSlotPool(0x1318, 64, 8, bounded != 0);
        Assert.True(pool.TryAllocate(96, out _)); // Introductory $27.
        var rows = new List<int[]>();
        for (int t = 219; t <= 280; t++)
        {
            foreach (int[] r in releases)
                if (r[0] == t)
                {
                    rows.Add([t, r[1], r[2] * 256 + r[4], r[3] * 256 + r[5], 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
                    pool.Release(r[1], At(r[2], r[3], r[4], r[5]));
                }
            if (t < 232 || (t - 232) % 3 != 0) continue;
            int n = t - 199;
            int x = 4048 - n, y = 655 * 256 + 64 - n * 1152 + 12 * n * (n + 1);
            int angle = (-32 * (n / 3)) & 511;
            var parent = At(x, y >> 8, 0, y & 255);
            int free = pool.UsesNativeSlots ? pool.FreeCount : -1;
            bool admitted = pool.TryAllocate(t, out var slot);
            var at = admitted ? slot.ApplyFractions(parent) : Vector.NULL_VECTOR;
            // Caller faces left and subtracts stored upward speed in the vertical integrator.
            var delta = admitted ? -X2Cx4Geometry.Velocity((angle - 128) & 511, 1536) : Vector.NULL_VECTOR;
            var moved = at + delta + delta;
            rows.Add([t, 0, Raw(parent.X), Raw(parent.Y), angle, free, admitted ? 1 : 0, slot.Address,
                Raw(at.X), Raw(at.Y), Raw(delta.X), Raw(delta.Y), Raw(moved.X), Raw(moved.Y)]);
        }
        string root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"serges-{seed}-{bounded}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def raw(p, d):
    x, y, fx, fy = position(p, d)
    return x * 256 + fx, y * 256 + fy


def observe(image, seed):
    """Keep the two pool scans in order. A slot can retire and be reused in one visit."""
    p = prepare(image)
    p.put(0x09CC, seed)
    live, last, admissions = {}, {}, {}
    rows = []
    for t, _ in serges_visits(p):
        born = [d for d in SLOTS if p.byte(d) and p.byte(d + 1) == 0]
        for d in SLOTS:
            if d in live and (not p.byte(d) or d in born):
                rows.append([t, live.pop(d), *last[d], *([0] * 10)])
        if 0x29A18E in p.trace:
            if len(born) > 1 or bool(born) != (0x29A19A in p.trace):
                raise ValueError("Ambiguous admission")
            d = born[0] if born else 0
            row = [t, 0, *raw(p, BODY), p.word(BODY + 0x3B), len(SLOTS) - len(live),
                   int(bool(born)), d, *(raw(p, d) if d else (0, 0)), 0, 0, 0, 0]
            if d:
                if (p.byte(d + 10), p.word(d + 0x35), p.byte(d + 0x34)) != (0x26, row[4], 0):
                    raise ValueError("Unexpected projectile identity, input angle or facing")
                admissions[t] = row
            rows.append(row)
        for d in born:
            live[d] = t
        for d, owner in live.items():
            last[d] = raw(p, d)
            if owner in admissions and t == owner + 3:
                vx, up = velocity(p, d)
                admissions[owner][10:] = [vx, -up, *last[d]]
        if t == 280:
            break
    if len(admissions) != 16 or any(not row[12] for row in admissions.values()):
        raise ValueError("Expected sixteen two-step launch samples")
    return rows


def native():
    image = asm.load_game("X2")
    return {seed: observe(image, seed) for seed in (0, 1)}


def analyze(samples, measured):
    if set(samples) != {0, 1} or set(measured) != set(CASES):
        raise ValueError("Unexpected sample set")
    report = {}
    for key in CASES:
        seed, bounded = map(int, key.split("-")[1:])
        left, right = samples[seed], measured[key]
        if len(left) != 26 or len(right) != len(left):
            raise ValueError("Expected nine releases and seventeen attempts")
        changes = {}
        accepted = [[], []]
        positions = []
        for a, b in zip(left, right, strict=True):
            if any(len(row) != len(COLUMNS) or any(type(n) is not int for n in row) for row in (a, b)):
                raise ValueError("Invalid observed fields")
            if a[:5] != b[:5] or (a[1] and a != b):
                raise ValueError("Mismatched time, release, position or angle input")
            if a[1]:
                continue
            for i, row in enumerate((a, b)):
                if row[6] not in (0, 1) or (row[6] == 0 and any(row[7:])):
                    raise ValueError("Invalid admission")
                if row[6]:
                    accepted[i].append(row[0])
            for j, column in enumerate(COLUMNS[5:], 5):
                if j > 6 and not a[6] * b[6]:
                    continue
                if a[j] != b[j]:
                    changes.setdefault(column, []).append(a[0])
            if a[6] and b[6] and any(a[i] // 256 != b[i] // 256 for i in (12, 13)):
                positions.append(a[0])
        report[key] = dict(initialClock=seed, nativeSlots=bool(bounded), acceptedCPU=accepted[0],
                           acceptedManaged=accepted[1], differentVisits=changes, integerDifferences=positions)
    return report

def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    rows = []
    for key in CASES:
        case = report[key]
        diff = case["differentVisits"]
        changes = ", ".join(map(str, case["integerDifferences"])) or "—"
        rows.append(f'| {case["initialClock"]} | {"on" if case["nativeSlots"] else "off"} | '
                    f'{len(case["acceptedCPU"])} / {len(case["acceptedManaged"])} | '
                    f'{len(diff.get("x", []))} / {len(diff.get("y", []))} | '
                    f'{len(diff.get("dx", []))} / {len(diff.get("dy", []))} | {changes} |')
    text = f"""# X2 Serges projectile slots and launch arithmetic

[Actor and projectile order](../native-code/x2/x2-shared-29a0e3.md) ·
[ROM fixture](../../../tools/parity/test_x2_bank29_serges.py) ·
[Comparison](../../../tools/parity/native_serges_slots.py) ·
[Recorded inputs](comparison.json)

The historical [boss module](../../../XSharp.Bosses.X2/Module.cs) has no
roaming Serges registration. This experiment isolates three existing .NET
operations a future controller can use. For both starting values of $09CC,
the eight-slot policy recovers the first free record, both fractions, both
velocity components and both coordinates after two moves on all 16 admitted
shots. Attempt 17 finds the pool full. The ordinary unbounded policy admits
it. Capacity and retained bytes are explicit compatibility options.

| Initial $09CC | Native slots | Admitted CPU / C# | Different launch X / Y | Different step X / Y | Birth visits with a different integer position after two moves |
| ---: | --- | ---: | ---: | ---: | --- |
{chr(10).join(rows)}

The X and Y counts compare raw 1/256 pixel values for admissions shared by
both sides. The rightmost column counts the subset visible in integer
coordinates after two moves. It identifies each projectile by its birth
visit. The comparison holds the release schedule fixed in both modes.

## First launch

- Start after setup at stage 01 event 116. Set $1FD7=$21, RNG $634B,
  camera (3840,512) and stationary target (4004,688). The regular
  projectile pass precedes the body. Introductory shot $27 starts at 96.
  Its camera check is on odd $09CC. Changing the initial clock from zero
  to one moves its release from visit 220 to 219 and changes the retained
  Y fraction from 16 to 160.
- At 232, actor $56 writes the integers (4015,559) into slot $1318 for
  projectile $26. The body has Y fraction 88. Applying the recycled slot
  fractions yields 559 + 16/256 or 559 + 160/256. On 233 the child reads
  angle 160, requests page 02 command $10 at heading 32 and speed 1536,
  then stores horizontal and upward values (−1411,−587). World movement
  begins on 234. The second step on 235 ends at (4003,563) or (4003,564).
- On 256, shots born at 241 and 244 retire before the next request.
  The first vacancy at $13D8 contributes fractions (218,131) immediately.
  At 280 none of the eight records is free.

## Scope of the managed comparison

The fixture passes the observed release visits, owners and last positions
to [ContentObjectSlotPool](../../../XSharpShared/Engine/Parity/ContentObjectSlotPool.cs).
It calls TryAllocate on each request, then
[ApplyFractions](../../../XSharpShared/Engine/Parity/SnesObjectSlotPool.cs)
on the body position for accepted requests. In ordinary mode the returned
slot is the default value, so this explicit use of ApplyFractions selects
zero fractions. Other choices for an unimplemented actor remain possible.

The fixture reconstructs the controlled body inputs from starting
(4048,655 + 64/256), a horizontal step of −1 pixel, initial upward speed
1152 and a decrease of 24 before each step. It checks the supplied
positions and phase against the ROM. It uses
[X2Cx4Geometry.Velocity](../../../XSharpShared/Engine/Parity/X2Cx4Geometry.cs)
and reverses both returned world components for the left-facing shot.
The command-side reference uses the actual wrapper and mathematical sine
input. [The polar study](../native-cx4-polar/README.md) covers other
angles and speeds. This comparison does not run a managed boss, derive
release timing from C# collisions, or execute the page 07 projection.

## Reproduction

[Native visits](native.csv) and [managed visits](managed.csv) use a case
label followed by `{' '.join(COLUMNS)}`. The native label ends in the
initial clock and the managed label adds the slot-mode flag. All positions
and deltas use integer subpixels, positive right and down. With nonzero
retire, the value is the allocation visit of the departing owner and
sourceX/Y give its release origin. Other columns on these rows are zero.
Otherwise sourceX/Y and angle give the body input, free is pre-admission
capacity (−1 for unbounded), and x/y, dx/dy and movedX/Y describe birth,
movement per visit and position after two moves. Rejected requests have
zero output fields.

Run `python -B tools/parity/native_serges_slots.py` with
`XSHARP_TEST_ROM_X2` configured. Add `--compare-managed` to repeat the
.NET 9 fixture and `--write` to refresh the recording.
"""
    docs = visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([f"serges-{seed}", *row] for seed in (0, 1) for row in samples[seed]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
