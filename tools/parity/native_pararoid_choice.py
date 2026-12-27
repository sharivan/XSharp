"""Measure the two inputs to detached Pararoid S-38 script selection."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_pararoid_free as cpu


DEST = asm.ROOT / "docs/parity/native-pararoid-choice"
FILES = ("XSharp/Engine/RNG.cs", "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Free.cs",
         "XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs",
         "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs",
         "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs",
         "XSharp.Tests/PararoidS38FreeMotionTests.cs",
         "docs/enemies/native/captures/pararoid-s38-components.csv",
         "docs/enemies/native/captures/pararoid-s38-free-body.csv",
         "docs/enemies/native/captures/pararoid-s38-free-body-rng.csv",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank04_pararoid.py",
         "tools/parity/test_x2_pararoid_free.py", "tools/parity/native_pararoid_choice.py")
SCHEDULE = {**{key: (19041, 148) for key in cpu.ROUTES}, **{key: (19342, 11) for key in cpu.LATER}}
CASES = tuple(f"s38-choice-{key}" for key in SCHEDULE)
FIELDS = "frame tick seed draw action step gate script cursor right x256 y256 horizontal upward".split()
CS_NAME = "X2PararoidChoiceResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2PararoidChoice"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PararoidChoiceResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    private static CollisionData Room(Vector point)
    {
        int x = point.X.Floor(), y = point.Y.Floor();
        Assert.InRange(x, 3840, 3983);
        Assert.InRange(y, 1856, 2015);
        bool solid = y >= 1984 || x < 3856 && (y < 1872 || y >= 1920);
        return (CollisionData)(solid ? 0x3B : 0);
    }

    [Theory]
    [InlineData("stored", false, false, false)]
    [InlineData("accumulator", true, false, false)]
    [InlineData("emissions", false, true, false)]
    [InlineData("combined", true, true, false)]
    [InlineData("second-stored", false, false, true)]
    [InlineData("second-accumulator", true, false, true)]
    public void ResearchX2PararoidChoice(string route, bool accumulator, bool emissions, bool second)
    {
        var type = typeof(PararoidS38).Assembly.GetType("XSharp.Enemies.X2.PararoidS38FreeMotion", true)!;
        int x = second ? 1005696 : 1004416, y = second ? 506512 : 502096;
        var origin = new Vector(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
        var motion = Activator.CreateInstance(type, Hidden, null, [origin, Direction.LEFT, second ? 0 : 7], null)!;
        if (second)
        {
            type.GetProperty("Action", Hidden)!.SetValue(motion, 0);
            type.GetProperty("Cursor", Hidden)!.SetValue(motion, 3);
            type.GetField("horizontal", Hidden)!.SetValue(motion, 320);
            type.GetField("upward", Hidden)!.SetValue(motion, -1248);
        }
        var advance = type.GetMethod("Advance", Hidden)!;
        T Get<T>(string name) => (T)type.GetProperty(name, Hidden)!.GetValue(motion)!;
        int Raw(FixedSingle v) => (int)(v.RawValue >> 8);
        var rng = (RNG)Activator.CreateInstance(typeof(RNG), Hidden, null,
            [(ushort)(second ? 1948 : 54069)], null)!;
        int frame = second ? 19341 : 19040, tick = second ? 40 : 251;
        var rows = new List<int[]>();
        var terrain = new Func<Vector, CollisionData>(Room);
        while (frame < (second ? 19352 : 19188))
        {
            frame++;
            tick = (tick + 1) & 255;
            rng.NextValue();
            int draw = -1;
            ushort Next()
            {
                Assert.Equal(-1, draw);
                ushort value = accumulator ? rng.NextAccumulatorValue() : rng.NextValue();
                draw = value;
                return value;
            }
            int playerX = frame switch { 19123 => 3885, 19124 => 3886, _ => 3873 };
            advance.Invoke(motion, [playerX, new Vector(3840, 1792), new Func<ushort>(Next), terrain, null]);
            if (emissions && (tick & 1) == 0 && frame <= 19167) rng.NextValue();
            var position = Get<Vector>("Origin");
            var velocity = Get<Vector>("Velocity");
            rows.Add([frame, tick, rng.Value, draw, Get<int>("Action"), Get<int>("Step"),
                Get<int>("Gate"), Get<int>("Script"), Get<int>("Cursor"),
                Get<Direction>("Facing") == Direction.RIGHT ? 64 : 0,
                Raw(position.X), Raw(position.Y), Raw(velocity.X), -Raw(velocity.Y)]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"s38-choice-{route}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return {f"s38-choice-{key}": rows for key, rows in cpu.samples(asm.load_game("X2")).items()}


def _checked(case, rows):
    first, count = SCHEDULE[case.removeprefix("s38-choice-")]
    visits.require_visits(rows, count, len(FIELDS), first=first)
    for frame, tick, seed, draw, action, step, gate, script, cursor, right, x, y, vx, up in rows:
        expected_tick = ((252 if first == 19041 else 41) + frame - first) & 255
        if (tick != expected_tick or seed not in range(65536)
                or draw not in range(-1, 65536) or action not in range(0, 15, 2) or step not in range(0, 7, 2)
                or gate not in (0, 2, 4) or script not in (0, 4, 6, 7, 9) or cursor not in range(4)
                or right not in (0, 64) or not 0 <= x < 1 << 24 or not 0 <= y < 1 << 24
                or not -32768 <= vx <= 32767 or not -32768 <= up <= 32767):
            raise ValueError(f"Invalid {case} observation on {frame}")
    return rows


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete Pararoid cases")
    report = {}
    for case in CASES:
        pairs = list(zip(_checked(case, samples[case]), _checked(case, measured[case]), strict=True))
        diff = {name: sum(a[i] != b[i] for a, b in pairs) for i, name in enumerate(FIELDS)}
        first = next((a[0] for a, b in pairs if a != b), None)
        action = next((a[0] for a, b in pairs if a[4] != b[4]), None)
        report[case] = dict(count=len(pairs), changedRows=sum(a != b for a, b in pairs), first=first,
                            firstAction=action, different=diff)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    points = []
    for case, result in report.items():
        key = case.removeprefix("s38-choice-")
        first = result["first"]
        diff = result["different"]
        table.append(f"| {key} | {result['count']} | {result['changedRows']} | "
                     f"{first if first is not None else 'none'} | {diff['seed']} | {diff['draw']} | "
                     f"{diff['action']} | {diff['y256']} |")
        i = 0 if key in cpu.LATER else 83
        a, b = samples[case][i], measured[case][i]
        points.append(f"| {key} | {a[0]} | {a[2]} / {b[2]} | {a[3]} / {b[3]} | "
                      f"{a[7]} / {b[7]} | {a[4]} / {b[4]} | {samples[case][i+1][13]} / {measured[case][i+1][13]} |")
    changes = "\n".join(table)
    landmarks = "\n".join(points)
    text = f"""# X2 Pararoid S-38 detached jump selection

The first decision can match while the shared random state has already
diverged. Two separate inputs matter. A surviving component consumes draws
after the detached body update, and the body reads a different high byte
from the one stored at $09D7. The second recorded decision distinguishes
the two return values even with synchronized seeds.

## Comparison

The .NET fixture runs `PararoidS38FreeMotion.Advance` with the real
`RNG` class. Each first-window case begins at the recorded end of frame
19040 with seed 54069, logic counter 251 and script 7. The camera stays
at (3840,1792). The fixture uses the verified collision cells, the recorded
player X at the two facing decisions on 19123 and 19124, and a fixed X
of 3873 elsewhere.

* **stored** passes `NextValue` as in `PararoidS38Free.Advance`.
* **accumulator** changes only the body callback to `NextAccumulatorValue`.
* **emissions** adds the terminal $15/0A draw after the body on the 64
  indicated passes, still returning the stored word.
* **combined** uses that schedule and the accumulator callback.
* The two **second** trials start separately with the observed end state of
  19341, including seed 1948, logic counter 40, script 0 and cursor 3. They
  test the body callback with no surviving emitter.

| Trial | Visits | Different rows | First | Seed | Draw | Action | Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{changes}

The pairs are CPU / managed. All values are decimal. The last column is
the signed upward launch speed on the **next** visit in 1/256 pixels.

| Trial | Frame | End seed | Draw | Script | Action | Launch speed |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{landmarks}

At $01:C4A4 the body calls $08:CB42. XBA in the RNG leaves the low byte
of three times the prior seed in B. The body swaps it into A low at
$01:C4A8 and selects one of sixteen values with AND #$0F. At 19124,
$31BE and $03BE map to the same program. Omitting the 64-draw schedule
also gives a short jump with the stored callback, but produces a different
seed and can change the action when only the callback is corrected. At
19342, $16F6 picks action six while $44F6 picks action two.

## Native evidence and limits

The X2 USA [detachment capture](../../enemies/native/pararoid-s38-source.json)
uses checkpoint 3 in stage 01 and a controlled destruction signal.
`test_x2_pararoid_free.py` starts with the observed position, the pending
$0E dispatch and three surviving components. It runs the normal $00:98FB
draw, counter increment, ascending type 3 scan and subsequent small-object
scan. The fixture supplies player coordinates, original foreground and
initially empty small slots. Presentation queues drain between visits.
It reproduces all 16 checked body fields over 551 calls through 19591,
and the ten recorded body RNG sites and results using the ROM routine.

* The [emitter](../native-code/x2/x2-pool-f653-16.md) in $0F98 passes
  $04:908D on even $09CC. The first 148 end seeds agree without reseeding.
  The last request occurs on 19167, after the chassis clears in the same
  enemy scan. Peak occupancy is 12. Disabling the small-object scan fills
  all 40 slots, rejects the last 24 requests and selects script 4 at 19124.
  Disabling only the emitter selects script 6. The original path selects 0.
* On 19189 the reduced schedule ends at 40950 while the archive has 53436.
  Starting there, the test records **26** different end seeds and uses the
  last archived seed on the following visit at each such boundary. Their
  remaining producers are unresolved. Both compared windows have no such
  boundary inside them.
* The [body choice](../native-code/x2/x2-shared-01c48f.md),
  [ascent and landing](../native-code/x2/x2-shared-01c745.md) and
  [exit](../native-code/x2/x2-shared-01c55b.md) share the animation advance.
  The existing managed trace test supplies the captured return words. That
  proves a useful motion control while leaving the caller's RNG convention
  open. The managed probes above supply schedules and terrain directly.
  They do not measure host frame order, enemy pool occupancy or damage.

Run `python -B tools/parity/native_pararoid_choice.py` against the saved
results or add `--compare-managed` to remeasure. [managed.csv](managed.csv)
records the case followed by {', '.join(FIELDS)}. Draw is -1 outside
the selection call, right is the facing bit and the last four fields use
1/256 pixel units. [comparison.json](comparison.json) records the revision
and source hashes."""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
