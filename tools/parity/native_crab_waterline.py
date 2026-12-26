"""Compare the X2 Bubble Crab waterline over a cycle and on an inherited shared coordinate."""
import sys

import annotated_routines as asm
from native_probe import Probe
import native_visit_reports as visits


DEST = asm.ROOT / "docs/parity/native-crab-waterline"
FILES = ("XSharp.Bosses.X2/Controllers/BubbleCrabWater.cs", "XSharp.Bosses.X2/BubbleCrab.cs",
         "tools/parity/test_x2_water.py", "tools/parity/native_crab_waterline.py")
SHARED = (-1, 0, 1135, 1136, 1137, 1392)
CASES = [f"waterline-{k}" for k in SHARED]
FILTER = "FullyQualifiedName~ResearchWaterlineVisits"
NATIVE = "visit rawY sharedY sequence hold speed phase published".split()
CS_NAME = "WaterlineResearch.cs"
FIXTURE = r"""
using System.Text.Json;
using XSharp.Bosses.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class WaterlineResearch
{
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1135)]
    [InlineData(1136)]
    [InlineData(1137)]
    [InlineData(1392)]
    public void ResearchWaterlineVisits(int shared)
    {
        var water = BubbleCrabWater.Start(1024);
        var output = new List<int[]>();
        int last = shared < 0 ? 4600 : 3;
        for (int t = 0; t <= last; ++t)
        {
            if (t > 0) water.Advance(1024);
            output.Add([t,water.YRaw,water.Waterline,water.Index,water.Wait,water.Upward,water.Retired ? 1 : 0]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"waterline-{shared}.json"), JsonSerializer.Serialize(output));
    }
}
"""


def native():
    image = asm.load_game("X2")
    trials = {}
    for key, value in zip(CASES, SHARED):
        slot = 0x1818
        p = Probe(image, db=6, d=slot)
        p.put(slot, 1)
        p.put(slot+10, 0x041C, 2)
        p.put(0x1E60, 1024, 2)
        p.put(0x1F40, max(value, 0), 2)
        p.run(0x04D924)
        rows = []
        for i in range(4601 if value < 0 else 4):
            if i:
                p.run(0x04D924)
            rows.append([i, p.word(slot+8)*256+p.byte(slot+7), p.word(0x1F40),
                         p.byte(slot+30), p.word(slot+26), p.word(slot+28), p.byte(slot+1),
                         int(0x04DA2D in p.trace)])
        trials[key] = rows
    return trials


def analyze(samples, observations):
    report = {}
    keys = "rawY line step wait speed retired".split()
    for key, value in zip(CASES, SHARED):
        n = 4601 if value < 0 else 4
        cpu = visits.require_visits(samples[key], n, len(NATIVE), first=0)
        managed = visits.require_visits(observations[key], n, 7, first=0)
        if cpu[0][2] != max(value, 0) or cpu[0][1] != 1264*256 or managed[0][1] != 1264*256:
            raise ValueError("Wrong starting waterline")
        first = {}
        counts = dict.fromkeys(keys, 0)
        holds = []
        for actual, other in zip(cpu, managed):
            i, raw, shared, seq, timer, speed, phase, published = actual
            if phase not in (2, 4) or (published and shared != raw//256):
                raise ValueError("Unexpected native publication")
            if phase == 2 and cpu[i-1][6] == 4:
                holds.append([i, seq, timer, shared, raw % 256])
            # Only local Y is present in BubbleCrabWater. Its integer projection
            # is not the shared input before the first store.
            aligned = (raw, raw//256, seq & 15, timer if phase == 2 else 0, (speed ^ 32768)-32768, 0)
            for name, a, b in zip(keys, aligned, other[1:]):
                if a != b:
                    counts[name] += 1
                    first.setdefault(name, dict(visit=i, cpu=a, managed=b))
        report[key] = dict(startingShared=max(value, 0), visits=n-1, different=counts,
                           first=first, firstPublication=next((r[0] for r in cpu if r[-1]), None),
                           holds=holds)
    return report


def documents(samples, observations, hashes=None):
    data = analyze(samples, observations)
    full = data[CASES[0]]
    table = []
    for key in CASES[1:]:
        row, trial = data[key], samples[key][1]
        cs = observations[key][1]
        wait = trial[4] if trial[6] == 2 else 0
        table.append(f"| {row['startingShared']} | {(row['startingShared']-1024) & 255} | "
                     f"{trial[1]//256} / {cs[2]} | {trial[2]} | {wait} / {cs[4]} |")
    md = f"""# X2 Bubble Crab waterline at entry and after a full cycle

[CPU controller](../native-code/x2/x2-pool-f653-1c.md) ·
[Reference implementation](../../../XSharp.Bosses.X2/Controllers/BubbleCrabWater.cs) ·
[Paired traces](comparison.json)

At `$04:D924` give the first small-effect slot type `$1C`, variant 4,
D=`$1818`, DBR=6 and camera Y 1024. The initializer stores 1264 in
the private position and arms the first row. It leaves `$1F40`
unchanged. The first motion visit compares the low byte of the shared
height minus camera Y with the target 112. On equality the signed
speed is already armed but the CPU holds without publishing Y.

| Initial shared Y | Relative low byte | First local Y CPU / C# | First shared Y CPU | Active wait CPU / C# |
| ---: | ---: | --- | ---: | --- |
{chr(10).join(table)}

The two rows with relative byte 112 isolate an input that the managed
`Start` method does not accept. Heights 1135 and 1137 are adjacent
controls. The usual run begins with shared Y zero and measures
{full["visits"]:,} updates. It enters {len(full["holds"])} holds. This
comparison finds {full["different"]["rawY"]} raw position differences
and {full["different"]["wait"]} active wait differences after aligning the
field meanings below. A normal room entrance with either exceptional
starting value remains unconfirmed.

## Comparing the fields

- The [CPU data](native.csv) retain the full row counter and the wait
  value already loaded during motion. For comparison mask the counter
  to four bits, count the wait only in phase 2 and sign-extend the speed.
- The [managed data](managed.csv) are scenario, visit, raw Y, integer
  Y, index, wait, signed upward speed and retirement. Both raw positions
  use 1/256 pixel units. Check integer Y against the private position,
  separately from the shared input. A shared height is published only
  at `$04:DA2D`. The flag in the native CSV records that instruction.
- The long trial is `waterline--1`. The five short trials include
  initialization and three visits each. The first long-run hold starts
  at visit {full["holds"][0][0]}. Fractional values can survive a hold.
  This controller checks movement independently of the raster and the
  stage's BG3 color program.

Run `python -B tools/parity/native_crab_waterline.py` with the pinned
X2 ROM. Add `--compare-managed` to remeasure the implementation and
`--write` with that flag to replace the saved report.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, data, md, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE],
                                      ([key, *row] for key in CASES for row in samples[key]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
