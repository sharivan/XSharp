"""X2 stage-six ice slopes and first contact on a flat landing."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank08_ice import ice_runs


DEST = asm.ROOT / "docs/parity/native-snail-slide"
FILES = ("XSharp/Engine/Entities/PlayerTerrainMotion.cs", "XSharp/Engine/Entities/Player.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharpShared/Engine/Collision/SnesSlopeSurface.cs",
         "XSharpShared/Engine/Collision/CollisionData.cs", "tools/parity/test_x2_bank01_pickups.py",
         "tools/parity/test_x2_bank08_spikes.py", "tools/parity/test_x2_bank08_ice.py",
         "tools/parity/native_snail_slide.py")
SCENARIOS = [(direction, armed) for direction in (1, -1) for armed in (False, True)]
CASES = [f"snail-{direction}-{int(armed)}" for direction, armed in SCENARIOS]
FILTER = "FullyQualifiedName~ResearchSnailSlide"
NATIVE = "visit x y bottom dx dy slope vx vy action step flags material base".split()
MANAGED = "visit x bottom dx dy slope flat vx vy material standing".split()
CS_NAME = "SnailSlideResearch.cs"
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
    public void ResearchSnailSlide(int dir, int armed)
    {
        bool right = dir == 1;
        int x0 = right ? 648 : 1880, y0 = right ? 644 : 1268;
        int tx = right ? 512 : 1744, ty = right ? 384 : 1008;
        var layout = engine.World.ForegroundLayout;
        void Tile(int x, int y, int id) => layout.AddMap((x-tx,y-ty), (CollisionData)id);
        if (right)
        {
            for (int n = 0; n < 4; ++n)
            {
                int x = 640 + n * 32, y = 640 + n * 16;
                Tile(x, y, 0x84);
                Tile(x + 16, y, 0x83);
                Tile(x, y + 16, 0xBA);
                Tile(x + 16, y + 16, 0xBA);
            }
        }
        else
        {
            Tile(1856, 1264, 0x81);
            Tile(1872, 1264, 0x82);
            Tile(1856, 1280, 0xB9);
            Tile(1872, 1280, 0xB9);
            for (int x = 1808; x < 1856; x += 16)
                Tile(x, 1280, 0x3B);
        }

        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.FromName("x2"));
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
        File.WriteAllText(Path.Combine(root, $"snail-{dir}-{armed}.json"), JsonSerializer.Serialize(output));
    }
}
"""


def native():
    return ice_runs(asm.load_game("X2"))


def validate(data):
    for before, after in zip(data, data[1:]):
        if (after["x"] - before["x"], after["bottom"] - before["bottom"]) != (after["dx"], after["dy"]):
            raise ValueError("Inconsistent displacement")
    if data[0]["dx"] or data[0]["dy"]:
        raise ValueError("Unexpected initial movement")


def timeline(data):
    return dict(firstMove=next((r["visit"] for r in data if r["dx"]), None),
                dx=[r["dx"] for r in data], material=[r["material"] for r in data],
                slope=[r["slope"] for r in data], x13=data[-1]["x"], bottom13=data[-1]["bottom"])


def analyze(samples, observations):
    if set(samples) != set(SCENARIOS) or set(observations) != set(CASES):
        raise ValueError("Expected both directions and starting states")
    report = {}
    for key, params in zip(CASES, SCENARIOS):
        cpu = samples[params]
        visits.require_visits([[r[k] for k in NATIVE] for r in cpu], 14, len(NATIVE), first=0)
        actual = [dict(zip(MANAGED, row))
                  for row in visits.require_visits(observations[key], 14, len(MANAGED), first=0)]
        if any(cpu[0][k] != actual[0][k] for k in ("x", "bottom", "slope", "vx", "vy")) or actual[0]["flat"]:
            raise ValueError("Mismatched initial position, drift or velocity")
        if any(r["standing"] != 1 for r in actual) or any(r["flags"] & 4 == 0 for r in cpu):
            raise ValueError("Expected both actors to keep floor contact")
        validate(cpu)
        validate(actual)
        differing = {k: [a["visit"] for a, b in zip(cpu, actual) if a[k] != b[k]]
                     for k in MANAGED if k in NATIVE and k != "visit"}
        report[key] = dict(direction=params[0], preSampled=params[1], differentVisits=differing,
                           cpu=dict(**timeline(cpu), bases=[r["visit"] for r in cpu if r["base"]]),
                           managed=dict(**timeline(actual), flat=[r["flat"] for r in actual]))
    return report


def documents(samples, observations, hashes=None):
    results = analyze(samples, observations)
    rows = []
    for case, record in results.items():
        cpu, cs = record["cpu"], record["managed"]
        rows.append(f'| {case} | {cpu["firstMove"]} / {cs["firstMove"]} | '
                    f'{cpu["dx"][7]} / {cs["dx"][7]} | {len(record["differentVisits"]["x"])} | '
                    f'{cpu["x13"] - cs["x13"]:+d} | {cpu["bottom13"] - cs["bottom13"]:+d} |')
    text = f"""# Crystal Snail ice in X2

[Drift consumer](../native-code/x2/x2-shared-089481.md) ·
[Base handling](../native-code/x2/x2-shared-08d432.md) ·
[Player](../../../XSharp/Engine/Entities/PlayerTerrainMotion.cs) ·
[Comparison](comparison.json)

A player already on the slope can reach the base with the same
coordinates in the ROM and in XSharp. On the leftward descent the next
step differs by 16 subpixels. The ROM still applies slope drift. XSharp
has switched to level ice.

| Direction and prior sample | First motion CPU / C# | ΔX on visit 7 CPU / C# | Different X visits | Final X gap | Final bottom gap |
| --- | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(rows)}

Final gaps are CPU minus C# in 1/256 pixels at visit 13. The number after
the direction is 1 for a prior sample, 0 for zero initial drift.

## Reproduction

Use the X2 USA stage-six foreground. Start standing at X 648.25, bottom
644.5 for positive motion or X 1880.25, bottom 1268.5 for negative motion.
The bottom is the first point below the nominal collision box. Both walking
velocities are zero and all inputs are neutral. The
[CPU test](../../../tools/parity/test_x2_bank08_ice.py) checks the actual
cells used in the two small translated neighborhoods of the .NET 9
fixture. The latter runs the production player with the X2 profile.

- **Without a prior sample** the CPU first consumes zero slope drift in
  `$08:C624` and `$08:C640`. The later `$00:CF10` pass prepares the
  magnitude 1,024, so movement starts on visit 2. The engine samples
  the foot and moves on visit 1.
- **With a prior sample** the CPU runs that terrain pass on visit 0. The
  engine receives the same starting drift before the first tick. Motion
  agrees on all thirteen rightward steps. The stored velocities still
  differ because the CPU reloads 1,024 after each movement while the
  engine ends with 1,016.
- **At the left base** the final vertical step on visit 6 puts the bottom
  at 1280.5. The center probe re-enters the floor handler for `$81`
  above `$B9`. Its next drift is −1,016. The engine reads `$B9` as
  level ice and transfers the existing −1,016 to the flat speed, losing
  16 before moving. Both stop on dry `$3B`. The CPU ends at
  1852 + 120/256 and the engine at 1852 + 136/256.

The same 54-byte pair runs at `$04:B876` in X3. Its
[stage-two probe](../native-ice-handoff/README.md) also follows the
separate level-ice velocity after slope drift. No `$BB` cell appears in
the supported X2 static foregrounds. These tests do not cover runtime
map replacement or establish the normal player path to each cell.

The [native table](native.csv) includes the final sampled material and
a flag for base recursion. The [managed table](managed.csv) has case key
then `{' '.join(MANAGED)}`. The material there is FootMaterial after the
tick. The velocity and stored drift fields are distinct. The managed
flat field is retained as an observation with no paired X2 column.

Run `python -B tools/parity/native_snail_slide.py` with
`XSHARP_TEST_ROM_X2` set. Use `--compare-managed` to compile a fresh
fixture. Add `--write` to that option to update the comparison.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, results, text, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE], (
        [case, *(r[k] for k in NATIVE)] for case, params in zip(CASES, SCENARIOS) for r in samples[params]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
