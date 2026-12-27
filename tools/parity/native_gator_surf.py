"""Compare Wheel Gator submerged wheel motion and the first lure dispatch."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_gator_surf as cpu


DEST = asm.ROOT / "docs/parity/native-gator-surf"
FILES = ("XSharp.Bosses.X2/Controllers/WheelGatorControl.cs",
         "XSharp.Bosses.X2/Controllers/WheelGatorProjectile.cs",
         "XSharp.Bosses.X2/Controllers/X2FlatTerrain.cs",
         "XSharp.Bosses.X2/WheelGator.cs", "XSharp.Bosses.X2/WheelGatorShot.cs",
         "XSharp.Tests/X2WheelGatorProjectileTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank07_snail_entry.py",
         "tools/parity/test_x2_crab_rematch.py", "tools/parity/test_x2_gator_wave.py",
         "tools/parity/test_x2_gator_surf.py", "tools/parity/test_x2_gator_capture.py",
         "tools/parity/native_gator_surf.py")
SCHEDULE = {**{key: (787, 194) for key in cpu.ROUTES}, **{key: (1134, 3) for key in cpu.LURES}}
CASES = tuple(f"gator2-surf-{key}" for key in SCHEDULE)
FIELDS = "t phase x256 y256 horizontal upward timer delay holds".split()
CS_NAME = "X2GatorSurfResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2GatorSurf"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using Xunit;
using Phase = XSharp.Bosses.X2.WheelGatorProjectile.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2GatorSurfResearch
{
    private static CollisionData Room(int x, int y)
    {
        Assert.InRange(x, 3840, 4095);
        Assert.InRange(y, 1280, 1503);
        if (x < 3856 && y >= 1360 && y < 1408) return (CollisionData)0x3D;
        return (CollisionData)(x < 3856 || x >= 4080 || y < 1296 ? 0x3B : 0);
    }

    private static void Write(string route, List<int[]> rows)
    {
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"gator2-surf-{route}.json"), JsonSerializer.Serialize(rows));
    }

    [Theory]
    [InlineData("lure")]
    [InlineData("blocked")]
    [InlineData("cursor")]
    public void ResearchX2GatorSurfLure(string route)
    {
        var shot = new WheelGatorProjectile(new(WheelGatorControl.ChildKind.Lure, 4024, 1745, false));
        const BindingFlags hidden = BindingFlags.NonPublic;
        var origin = typeof(WheelGator).GetMethod("FromQ8", hidden | BindingFlags.Static)!
            .Invoke(null, [64, 128]);
        typeof(WheelGatorProjectile).GetMethod("RetainFractions", hidden | BindingFlags.Instance)!
            .Invoke(shot, [origin]);
        var rows = new List<int[]>();
        for (int t = 1134; t <= 1136; t++)
        {
            if (route == "cursor")
                shot.Advance(3840, 1280, 3862, _ => 0, Room, loading: t == 1134);
            else
                shot.Advance(3840, 1280, 3862, _ => 0, Room);
            int phase = shot.State switch
            {
                Phase.Rise => 6, Phase.Load => 2, Phase.Removed => 0,
                _ => throw new InvalidOperationException()
            };
            rows.Add([t, phase, shot.X256, shot.Y256, shot.Active ? shot.Horizontal : 0,
                shot.Active ? shot.Upward : 0, shot.Active ? shot.Timer : 0,
                shot.Active ? shot.Pause & 255 : 0, shot.HoldsDrill ? 1 : 0]);
        }
        Write(route, rows);
    }

    [Theory]
    [InlineData("before")]
    [InlineData("after")]
    [InlineData("retain")]
    public void ResearchX2GatorSurf(string route)
    {
        var shot = new WheelGatorProjectile(new(WheelGatorControl.ChildKind.Submerged, 4024, 1745, false));
        var wave = new WheelGatorControl.Arena();
        for (int t = 203; t < 787; t++) wave.Advance(t == 541);
        var rows = new List<int[]>();
        for (int t = 787; t <= 980; t++)
        {
            if (route == "after") wave.Advance();
            int speed = shot.Upward;
            shot.Advance(3840, 1280, 3867, wave.Sample, Room);
            if (route == "retain" && shot.State == Phase.Surf && shot.Upward == 0)
                typeof(WheelGatorProjectile).GetProperty("Upward")!.SetValue(shot, t == 787 ? 832 : speed);
            if (route != "after") wave.Advance();
            int phase = shot.State switch
            {
                Phase.Surf => 4, Phase.Rise => 6, Phase.CeilingWait => 8, Phase.Cross => 10,
                Phase.Fall => 12, Phase.Removed => 0, _ => throw new InvalidOperationException()
            };
            rows.Add([t, phase, shot.X256, shot.Y256, shot.Horizontal, shot.Upward,
                shot.Timer, shot.Pause & 255, shot.HoldsDrill ? 1 : 0]);
        }
        Write(route, rows);
    }
}
"""


def native():
    return {f"gator2-surf-{key}": rows for key, rows in cpu.samples(asm.load_game("X2")).items()}


def _checked(case, rows):
    key = case.removeprefix("gator2-surf-")
    first, count = SCHEDULE[key]
    visits.require_visits(rows, count, len(FIELDS), first=first)
    for t, phase, x, y, vx, up, timer, delay, holds in rows:
        if (phase not in range(0, 13, 2) or not 0 <= x < 1 << 24 or not 0 <= y < 1 << 24
                or not -32768 <= vx <= 32767 or not -32768 <= up <= 32767 or timer not in range(256)
                or delay not in range(256) or holds != int(phase != 0)):
            raise ValueError(f"Inconsistent {case} sample at {t}")
    return rows


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Missing or unexpected Wheel Gator scenarios")
    report = {}
    for case in CASES:
        pairs = list(zip(_checked(case, samples[case]), _checked(case, measured[case]), strict=True))
        different = {name: sum(a[i] != b[i] for a, b in pairs) for i, name in enumerate(FIELDS)}
        pixels = sum((a[2] >> 8, a[3] >> 8) != (b[2] >> 8, b[3] >> 8)
                     for a, b in pairs if a[1] and b[1])
        first = next((a[0] for a, b in pairs if a != b), None)
        report[case] = dict(count=len(pairs), changedRows=sum(a != b for a, b in pairs), first=first,
                            changedLiveCenters=pixels, different=different)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for case, result in report.items():
        first = result["first"]
        diff = result["different"]
        table.append(f"| {case.removeprefix('gator2-surf-')} | {result['count']} | {result['changedRows']} | "
                     f"{first if first is not None else 'none'} | {diff['phase']} | {result['changedLiveCenters']} | "
                     f"{diff['holds']} |")
    changes = "\n".join(table)
    points = []
    for key, t in (("before", 787), ("after", 787), ("before", 788), ("before", 837),
                   ("before", 889), ("before", 900), ("before", 933), ("before", 979),
                   ("lure", 1134), ("blocked", 1134), ("cursor", 1134), ("cursor", 1135)):
        case = f"gator2-surf-{key}"
        i = t - SCHEDULE[key][0]
        a, b = samples[case][i], measured[case][i]
        pair = lambda n: f"{a[n]} / {b[n]}"
        points.append(f"| {key} | {t} | {pair(1)} | {pair(2)} | {pair(3)} | {pair(5)} | {pair(6)} |")
    landmarks = "\n".join(points)
    text = f"""# X2 Wheel Gator launch and retained motion

These two [projectile paths](../native-code/x2/x2-pool-fa37-1f.md) share
the same slot and the same rising code, starting at different times.
The first wheel overwrites only the **integer low byte** of Y while it
follows the surface. The lure can leave the pool before rising at all.

## Evidence from checkpoint 3

The X2 USA CPU test `test_x2_gator_capture.py` starts from the [stage 08
checkpoint setup](../native-gator-wave/README.md). Gameplay pass 0 is the
first normal pass after READY. Hold Right for 20 through 97, otherwise neutral
through 1099. The arena first runs on 203, gets the request on 541 and updates
**after** the projectile pool. Wheel Gator requests $1F/0C on 786 at (4024,1745).
The arena camera stays at (3840,1280). On 787 the player is at X=3867.
The reduced replay fixes this one discriminating horizontal target. It uses
the expanded foreground and the native arena routine with the same request.
The test checks every reduced wheel row against the longer pad route.

* On 787 $03:E6D0 moves the slot up 832 units of 1/256 pixel. $03:E725
  reads the ring at the moved X. Carry set selects horizontal travel at
  $03:E6FC, with the player to the left. $03:E716 copies the sampled surface
  into +$08. Neither +$07 nor +$1C is cleared. On 788 the fraction falls
  again from 192 to 128. The later player hit on 831 takes HP from 16 to 14.
* The left wall on 837 takes precedence over resampling and preserves the
  already moved Y. The first ceiling test is on 854. The ceiling hit on 889
  sets the pause to 10. Underflow on 900 and the shared timer reaching zero
  on 933 lead to a fall. Release on 979 leaves fractions 64 and 128 in WRAM.
* For the lure hold Left on 1100 through 1132 and add Jump on 1110 through
  1132. The body sees the last wave update, Y=1410 and the left wall bit
  together on 1132. It issues $1F/02 from the submerged body on 1133.
  Releasing both buttons before 1133 leads to a rise on 1134. Keeping only
  Left for one extra pass instead leads to three earlier writes to $1F38
  on 1134, ending at 34. Both runs are neutral on 1134.
* The busy branch at $03:E363 leaves Y at 1745. That is outside the original
  half-open vertical window [1216,1568). $03:E341 cancels the counter increase
  and releases the slot on the very same dispatch. The alternate free branch
  snaps X to 3864, sets Y to 1472, preserves both fractions, then moves up.

## Managed probes

| Trial | Passes | Different rows | First | Phase differences | Different live centers | Counter differences |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{changes}

**before** calls `WheelGatorProjectile.Advance` before
`WheelGatorControl.Arena.Advance`. **after** reverses only those calls.
**retain** keeps the first order and restores only the upward speed of 832
after the first surface acquisition, using reflection in the test fixture.
All use the fixed room materials checked by the CPU test. The first managed
order gives the same integer surface at acquisition. Clearing the speed
diverges immediately and delays the ceiling contact by one pass. That costs
one horizontal step before the unchanged deadline on 933. The engine test
`SubmergedChildTracksTheMovingSurfaceUntilAHorizontalWall` explicitly expects
the cleared speed. A revision should also check fractional Y, wall entry,
the first ceiling contact, the crossing distance and the next slot user.

**lure** and **blocked** use the default `loading` argument passed by
`WheelGatorShot.OnThink`. The two native comparisons respectively have an
empty or occupied cursor on the first pass. **cursor** explicitly supplies
the busy flag once. Returning early in the loading state preserves the
managed request and defers movement to 1135. This tests load and retention
on the real controller in isolation. The fixture supplies the observed
slot fractions through `RetainFractions` and does not drive host scheduling,
player damage, graphics transfers or rendering.

Each pair reads CPU / managed. Positions are unsigned 24-bit fixed-point
integers in 1/256 pixels. The speed sign is positive upward.

| Trial | Pass | Phase | X | Y | Upward | Timer |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{landmarks}

[managed.csv](managed.csv) stores the trial ID and {', '.join(FIELDS)}.
Phase numbers map retired, loading, surfing, rising, waiting, crossing and
falling to 0, 2, 4, 6, 8, 10 and 12 respectively. Delay uses the low byte.
Holds compares the sole live contribution to $1F55 with `HoldsDrill`.
The center count only compares integer positions when both sides are active.
The final two submerged rows retain physical fields after retirement for
reuse checks. Inactive lure rows normalize the unused rates and timers to
zero and retain request coordinates.

Run `python -B tools/parity/native_gator_surf.py` for the recorded comparison,
or add `--compare-managed` to remeasure. [comparison.json](comparison.json)
records the input hashes and revision. The CPU model shares the video queue
drain, NTSC status, camera scheduling and idle device assumptions of the
checkpoint study. The measured clock counts gameplay calls, without any
claim about scanlines, display lag or end-to-end frame parity."""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
