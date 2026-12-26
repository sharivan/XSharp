"""Compare Violen's impact subtype and a Hanged Reploid control with the shared X2 fragment helper."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank29_weapon import SMALL, effect_pass, velocity


DEST = asm.ROOT / "docs/parity/native-violen-particles"
FILES = ("XSharp/Engine/RNG.cs", "XSharp.Enemies.X2/X2DebrisMotion.cs", "XSharp.Enemies.X2/X2EnemyDebris.cs",
         "XSharp.Enemies.X2/Enemies/X2AnimationCursor.cs",
         "XSharp.Enemies.X2/Enemies/Functional/HangedReploid.cs",
         "XSharpShared/Math/Fixed/FixedSingle.cs", "XSharpShared/Math/Fixed/Geometry/Vector.cs",
         "tools/parity/native_probe.py", "tools/parity/test_x2_bank29_weapon.py",
         "tools/parity/native_violen_particles.py")
VACANT = {5: (0, 2, 5, 23, 24, 28), 2: (2, 38)}
CASES = [f"violen-{subtype}-{count}" for subtype in (0x9D, 0x96) for count in VACANT]
COLUMNS = "slot subtype x y before accepted draws after vx up nextX nextY nextUp request".split()
CS_NAME = "X2ImpactParticlesResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2ImpactParticles"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ImpactParticlesResearch
{
    [Theory]
    [InlineData(0x9D, 5)]
    [InlineData(0x9D, 2)]
    [InlineData(0x96, 5)]
    [InlineData(0x96, 2)]
    public void ResearchX2ImpactParticles(int subtype, int count)
    {
        var rng = (RNG) Activator.CreateInstance(typeof(RNG), BindingFlags.NonPublic | BindingFlags.Instance,
            null, [(ushort) 0x7666], null);
        int draws = 0;
        rng.Advanced += (_, _) => draws++;
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var type = typeof(X2EnemyDebris).Assembly.GetType("XSharp.Enemies.X2.X2DebrisMotion", true);
        var rows = new List<int[]>();
        int[] indices = count == 5 ? [0, 2, 5, 23, 24] : [2, 38];
        foreach (int i in indices)
        {
            var motion = Activator.CreateInstance(type, true);
            var start = new Vector(FixedSingle.FromPixelsAndSubPixels(2623, 1 + i),
                FixedSingle.FromPixelsAndSubPixels(78, 255 - i));
            int Raw(FixedSingle value) => value.RawValue >> 8;
            T Get<T>(string name) => (T) type.GetProperty(name, flags).GetValue(motion);
            int admitted = 1, before = rng.Value, n = draws;
            int vx = 0, up = 0, toX = 0, toY = 0, toUp = 0, request = 0;
            ushort slot = (ushort)(0x1818 + 32 * i);
            try
            {
                type.GetMethod("Initialize", flags).Invoke(motion, [start, (byte) subtype, new Func<ushort>(rng.NextValue)]);
            }
            catch (TargetInvocationException error) when (error.InnerException is ArgumentOutOfRangeException { ParamName: "subtype" })
            {
                admitted = 0;
            }
            if (admitted != 0)
            {
                vx = Get<short>("VelocityX");
                up = Get<short>("VelocityY");
                Assert.True((bool)type.GetMethod("Step", flags).Invoke(motion, [2560, 0, 48]));
                toX = Raw(Get<Vector>("Origin").X);
                toY = Raw(Get<Vector>("Origin").Y);
                toUp = Get<short>("VelocityY");
                request = (bool)type.GetMethod("RequestsDraw", flags).Invoke(motion, [slot, 2560, 0]) ? 1 : 0;
            }
            rows.Add([slot, subtype, Raw(start.X), Raw(start.Y), before, admitted, draws - n, rng.Value,
                vx, up, toX, toY, toUp, request]);
        }
        string path = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS"),
            $"violen-{subtype}-{count}.json");
        File.WriteAllText(path, JsonSerializer.Serialize(rows));
    }
}
"""


def raw(p, slot):
    return [256 * p.word(slot + dl) + p.byte(slot + dl - 1) for dl in (5, 8)]


def observe(image, subtype, count):
    """Stop at each active-slot dispatch to record its own RNG pair."""
    p = effect_pass(image, VACANT[count])
    addresses = [slot for slot in SMALL if p.byte(slot)]
    if addresses != [SMALL[i] for i in VACANT[count][:5]] or p.word(0x09D6) != 0x7666:
        raise ValueError("Unexpected effect admission or starting seed")
    rows = []
    for slot in addresses:
        if p.word(slot + 10) != 0x9D37:
            raise ValueError("Unexpected weapon effect")
        if subtype == 0x96:
            # Change the family-local ID and subtype together before first dispatch.
            p.put(slot + 10, 0x962B, 2)
        elif subtype != 0x9D:
            raise ValueError("Use the Violen argument or the paired control")
        before = p.word(0x09D6)
        p.d = slot
        p.run(0xD00E, stop={0xD01F}, limit=2500)
        if (p.byte(slot + 0x16), p.trace.count(0x01F068), p.trace.count(0x08CB42)) != (
                0x72 if subtype == 0x9D else 0x0D, 1, 2):
            raise ValueError("Unexpected initialization route")
        rows.append([slot, subtype, *raw(p, slot), before, p.byte(slot + 1), p.trace.count(0x08CB42),
                     p.word(0x09D6), *velocity(p, slot)])
    for row in rows:
        slot = p.d = row[0]
        p.run(0xD00E, stop={0xD01F}, limit=2500)
        if 0x01F11F not in p.trace or 0x08CB42 in p.trace:
            raise ValueError("Expected first motion with no further draw")
        row.extend([*raw(p, slot), velocity(p, slot)[1], p.trace.count(0x00D859)])
    return rows


def native():
    image = asm.load_game("X2")
    return {key: observe(image, *map(int, key.split("-")[1:])) for key in CASES}


def validate_rows(key, rows):
    subtype, count = map(int, key.split("-")[1:])
    if len(rows) != count:
        raise ValueError(f"Unexpected row count in {key}")
    seed = 0x7666
    for i, row in zip(VACANT[count], rows):
        if len(row) != len(COLUMNS) or any(type(v) is not int for v in row):
            raise ValueError(f"Invalid observation in {key}")
        if row[:5] != [SMALL[i], subtype, 2623 * 256 + 1 + i, 78 * 256 + 255 - i, seed]:
            raise ValueError("Unexpected source, slot or RNG continuity")
        if row[5] not in (0, 1) or row[-1] not in (0, 1) or not (0 <= row[7] <= 65535):
            raise ValueError("Invalid acceptance, request or seed")
        if row[5]:
            if not (0 <= row[6] <= 65535):
                raise ValueError("Invalid number of RNG calls")
        elif row[6:] != [0, seed, 0, 0, 0, 0, 0, 0]:
            raise ValueError("A rejected helper call must leave the RNG intact")
        seed = row[7]


def analyze(samples, measured):
    if set(samples) != set(CASES) or set(measured) != set(CASES):
        raise ValueError("Incomplete or unexpected comparison cases")
    summary = {}
    for key in CASES:
        left, right = samples[key], measured[key]
        validate_rows(key, left)
        validate_rows(key, right)
        changed = {}
        for a, b in zip(left, right):
            for column, first, second in zip(COLUMNS, a, b):
                if first != second:
                    changed.setdefault(column, []).append(a[0])
        def result(rows):
            return dict(accepted=sum(r[5] for r in rows), draws=sum(r[6] for r in rows),
                        seed=rows[-1][7], requests=sum(r[-1] for r in rows))
        summary[key] = dict(cpu=result(left), managed=result(right), differentSlots=changed)
    return summary


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    rows = []
    for case in CASES:
        subtype, count = map(int, case.split("-")[1:])
        label = "$37" if subtype == 0x9D else "$2B"
        a, b = report[case]["cpu"], report[case]["managed"]
        rows.append(f'| {label} / ${subtype:02X} | {count} | {a["accepted"]} / {b["accepted"]} | '
                    f'{a["draws"]} / {b["draws"]} | ${a["seed"]:04X} / ${b["seed"]:04X} | '
                    f'{a["requests"]} / {b["requests"]} |')
    first = report[CASES[0]]["differentSlots"]
    mismatches = ", ".join(first) or "none"
    body = "\n".join(rows)
    text = f"""# X2 · Violen impact particles

The first wall in the stage 09 test reaches the impact writer on visit
316. [The 65C816 study](../native-code/x2/x2-shared-29ad11.md) covers the
preceding actor scan. This comparison starts at the writer with weapon
coordinates (2655,78), side flag two and RNG seed $7666. The integer
origin is (2623,78). The two trials supply free slot indices 0, 2, 5, 23,
24, 28 or just 2 and 38 in the forty-slot pool. The loop stops after five
successful requests or the first failure. The unselected sixth slot
remains available.

## Admission and first motion

Each pair gives the CPU result followed by the .NET helper result. Count
is the number of already allocated particles offered to the initializer.
Requests are draw submissions on the next visit. Rendering is outside
the comparison.

| Small ID / argument | Count | Accepted | RNG steps | Last seed | Requests |
| --- | ---: | ---: | ---: | ---: | ---: |
{body}

Differing columns in the five-particle Violen case are {mismatches}.
The first decision belongs to the subtype guard in
[X2DebrisMotion.Initialize](../../../XSharp.Enemies.X2/X2DebrisMotion.cs).
A rejected argument produces an ArgumentOutOfRangeException before the
first random draw. The harness records each rejection and offers the
next particle independently. These calls isolate a helper contract.
There is no managed Violen actor in this revision and the comparison
does not establish that a playable stage throws an exception.

The positive control changes both bytes to $2B / $96 before dispatch
for the [Hanged Reploid](../native-code/x2/x2-actor-hanged-reploid.md)
table. It keeps the supplied position and slots. Both routes reach
$01:F068 on the CPU. The weapon's $37 selects $06:ED34 and group $72.
The control uses $06:EB38 and group $0D. They share the first two RNG
calls per admitted particle, the initial velocity calculation, and the
first gravity step. A future weapon implementation needs the separate
table selection as well as the argument. The comparison leaves script
graphics and later animation duration unmeasured.

## Inputs and reproduction

[Native rows](native.csv) and [managed rows](managed.csv) use case name
followed by `{' '.join(COLUMNS)}`. Cases end in decimal subtype and count.
Positions are subpixels with positive Y down. Vertical speed is positive
up. Before and after are 16-bit RNG states for that particle's initialization.
The producer leaves both fraction bytes intact. For slot index i the test
supplies 1+i and 255−i. The first motion uses gravity 48 and camera
(2560,0). Its request flag is 0 or 1. Unavailable speed and motion
fields are zero on rejection.

The [ROM test](../../../tools/parity/test_x2_bank29_weapon.py) includes
the full pool scan and the original room sequence. This comparison
isolates each active slot at $00:D00E through the instruction before
$00:D01F, then repeats that loop for the first movement. The .NET 9
fixture calls the existing RNG, Initialize, Step and RequestsDraw with
the CPU-derived slot order and controlled coordinates. No managed
allocation, animation imagery or stage scheduler is inferred.

Run `python -B tools/parity/native_violen_particles.py` with
`XSHARP_TEST_ROM_X2` configured to check the recording. Add
`--compare-managed` to remeasure, and `--write` to refresh the files.
"""
    docs = visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([key, *row] for key in CASES for row in samples[key]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
