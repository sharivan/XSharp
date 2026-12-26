"""X3 slope sampling order and velocity transfer to level ice in stage 02."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_slope_motion import ice_slope_runs


DEST = asm.ROOT / "docs/parity/native-ice-handoff"
FILES = ("XSharp/Engine/Entities/PlayerTerrainMotion.cs", "XSharp/Engine/Entities/Player.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "tools/parity/test_x3_slope_motion.py",
         "tools/parity/native_ice_handoff.py")
SCENARIOS = [(direction, armed) for direction in (1, -1) for armed in (False, True)]
CASES = [f"ice-{direction}-{int(armed)}" for direction, armed in SCENARIOS]
FILTER = "FullyQualifiedName~ResearchIceVisits"
NATIVE = "visit x y bottom dx dy slope flat vx vy action step flags material base".split()
MANAGED = "visit x bottom dx dy slope flat vx vy material standing".split()
CS_NAME = "IceResearch.cs"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(1,0)]
    [InlineData(1,1)]
    [InlineData(-1,0)]
    [InlineData(-1,1)]
    public void ResearchIceVisits(int dir, int armed)
    {
        bool right = dir == 1;
        int x0 = right ? 872 : 3288, y0 = right ? 682 : 1530;
        int tx = right ? 640 : 3072, ty = right ? 416 : 1264;
        var layout = engine.World.ForegroundLayout;
        void Tile(int x, int y, int id) => layout.AddMap((x-tx,y-ty), (CollisionData)id);
        for (int j = 0; j < 4; j++)
        {
            int x = (right ? 832 : 3264) + 16*j;
            Tile(x,ty+256,right ? 0x8C-j : 0x85+j);
            Tile(x,ty+272,right ? 0xBA : 0xB9);
        }
        for (int x = right ? 896 : 3184; x < (right ? 960 : 3264); x += 16)
            Tile(x,ty+272,0xBB);

        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.FromName("x3"));
        player.Origin = (x0 - tx + 0.25, y0 - ty - 17);
        var top = Functions.GetMapBoundingBoxFromPos((x0-tx,256)).Top;
        player.Origin += (0,top + (y0-ty-256) + FixedSingle.HALF - player.CollisionBox.Bottom);
        player.ConfirmFloorContact();
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var slope = typeof(Player).GetField("iceSlopeSpeed",flags)!;
        var flat = typeof(Player).GetField("iceFloorSpeed",flags)!;
        var material = typeof(Player).GetMethod("FootMaterial",flags)!;
        if (armed != 0) slope.SetValue(player, dir*1024);
        int Sub(FixedSingle value) => value.RawValue >> 8;
        int X() => Sub(player.Origin.X)+tx*256;
        int Bottom() => Sub(player.CollisionBox.Bottom-top)+(ty+256)*256;
        Assert.Equal(x0*256+64,X());
        Assert.Equal(y0*256+128,Bottom());
        var output = new List<int[]>();
        for (int t = 0; t < 14; t++)
        {
            int x = X(), bottom = Bottom();
            if (t != 0) player.Tick(Keys.NONE);
            output.Add([t,X(),Bottom(),X()-x,Bottom()-bottom,(int)slope.GetValue(player)!,
                        (int)flat.GetValue(player)!,Sub(player.Velocity.X),Sub(player.Velocity.Y),
                        (int)(CollisionData)material.Invoke(player,null)!,player.Standing ? 1 : 0]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"ice-{dir}-{armed}.json"), JsonSerializer.Serialize(output));
    }
}
"""


def native():
    return ice_slope_runs(asm.load_game("X3"))


def analyze(samples, observations):
    report = {}
    for case, params in zip(CASES, SCENARIOS):
        actual = samples[params]
        visits.require_visits([[row[k] for k in NATIVE] for row in actual], 14, len(NATIVE), first=0)
        managed = [dict(zip(MANAGED, row))
                   for row in visits.require_visits(observations[case], 14, len(MANAGED), first=0)]
        if any(actual[0][k] != managed[0][k] for k in ("x", "bottom", "slope", "flat", "vx", "vy")):
            raise ValueError("Mismatched initial position, drift or velocity")
        if any(not row["standing"] for row in managed):
            raise ValueError("Managed trial left the floor")
        for previous, current in zip(managed, managed[1:]):
            if any(current[k] - previous[k] != current[d] for k, d in (("x", "dx"), ("bottom", "dy"))):
                raise ValueError("Inconsistent managed displacement")
        differences = {k: [a["visit"] for a, b in zip(actual, managed) if a[k] != b[k]]
                       for k in MANAGED[1:-1]}
        def timeline(rows):
            return dict(firstMove=next((r["visit"] for r in rows if r["dx"]), None),
                        firstFlat=next((r["visit"] for r in rows if r["flat"]), None),
                        dx=[r["dx"] for r in rows], x13=rows[-1]["x"])
        report[case] = dict(direction=params[0], preSampled=params[1],
                            cpu=timeline(actual), managed=timeline(managed), differentVisits=differences)
    return report


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    table = []
    for key, data in report.items():
        a, b = data["cpu"], data["managed"]
        def pair(field, visit=None):
            if visit is None:
                return f"{a[field]} / {b[field]}"
            return f"{a[field][visit]} / {b[field][visit]}"
        count = len(data["differentVisits"]["x"])
        table.append(f"| {key} | {pair('firstMove')} | {pair('firstFlat')} | {pair('dx', 7)} | "
                     f"{pair('dx', 8)} | {count} | {a['x13'] - b['x13']:+d} |")
    md = f"""# X3 stage 02 ice on both sides of the slope

[Native integration](../native-code/x3/x3-terrain-motion.md) ·
[Shape sampling](../native-code/x3/x3-shared-04c719.md) ·
[Managed physics](../../../XSharp/Engine/Entities/PlayerTerrainMotion.cs) ·
[Comparison](comparison.json)

Start standing, with no input and both walking speeds zero. Positive
direction uses X 872.25 and foot 682.5. Negative direction uses X
3288.25 and foot 1530.5. The foot coordinate is the first point
below the nominal collision box. All positions and shifts in the
recordings are in 1/256 pixel units. Scenario names give the sign and
then whether `$00:D9F7` ran before visit 1. The managed pre-sampled
cases initialize the signed drift to ±1,024. Visit 0 is the starting
sample. Each controller then runs for 13 visits.

| Trial | First motion CPU / C# | First nonzero flat field CPU / C# | ΔX at 7 CPU / C# | ΔX at 8 CPU / C# | Different X visits | X at 13, CPU minus C# |
| --- | --- | --- | --- | --- | ---: | ---: |
{chr(10).join(table)}

## Three independent checks

1. **Initial contact.** With zero starting drift the CPU stays put for
   one visit. `$04:B876` and `$04:B8AC` run before the late material
   pass. That pass arms the slope drift for visit 2. The managed
   controller moves 1,016 units on visit 1 in both directions.
2. **Transition.** With a prior sample, positive motion agrees on every
   position. The two implementations still expose different stored
   drift values. Use displacement and the post-update fields separately.
   Going left, after six downward steps of one pixel, the CPU has one
   more movement of −1,016 on visit 7 with no vertical displacement.
   The managed run has already slowed to −1,000.
3. **Level ice.** On these neutral visits, positive flat drift loses
   15 units per visit. Negative drift loses 17 on the CPU and 16 in
   the reference implementation. For a negative starting value the
   distinction first appears after separating the earlier transfer
   discrepancy. Compare the change from visit 7 to 8 in the two
   pre-sampled leftward runs. No walker velocity is needed.

The [native rows](native.csv) come from the original foreground.
The [managed rows](managed.csv) use the corresponding material cells
in a local test layout. Their columns are scenario followed by
`{' '.join(MANAGED)}`. Material and drift fields can be sampled at
different points in the update. The managed standing flag is a guard.
The CPU action, step and flags are preserved independently. These
local comparisons do not establish stage traversal parity.

Run `python -B tools/parity/native_ice_handoff.py` with the pinned X3 ROM.
Add `--compare-managed` to measure a new .NET checkout. Add `--write`
to that command to update the saved measurements. The [test](../../../tools/parity/test_native_ice_handoff.py)
uses the recorded hashes and requires both control directions.
"""
    docs = visits.pack(("X3",), FILES, CASES, observations, report, md, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE], (
        [case, *(row[k] for k in NATIVE)] for case, params in zip(CASES, SCENARIOS)
        for row in samples[params]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
