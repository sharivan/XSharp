"""Compare Slidame's field release after symmetric and staggered trail allocation failures."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_slidame_pressure as cpu


DEST = asm.ROOT / "docs/parity/native-slidame-pressure"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/Slidame.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameSideDevice.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameTerrain.cs",
         "XSharp/Engine/Entities/SnesObjectPoolController.cs",
         "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/SlidameControlTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_pressure.py", "tools/parity/native_slidame_pressure.py")
CASES = tuple(f"slidame2-{free}" for free in cpu.FREE)
SCHEDULE = dict(zip(CASES, (146, 150, 178, 179, 179, 179), strict=True))
FIELDS = ("visit bodyX bodyY trails leftState leftX leftY leftGeneration leftTimer leftStop "
          "rightState rightX rightY rightGeneration rightTimer rightStop fields").split()
CS_NAME = "X2SlidamePressureResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SlidamePressure"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SlidamePressureResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(16)]
    [InlineData(17)]
    [InlineData(18)]
    [InlineData(38)]
    public void ResearchX2SlidamePressure(int free)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        engine.UseOriginalObjectSlots = true;
        Call("Floor");
        Call("SetSlidamePackage", 0, 5);
        var body = (Slidame)Call("SpawnSlidame", (ushort)0, new Vector(256, 688))!;
        var player = (Sprite)Call("Target")!;
        player.Origin = (192, 656);
        engine.Camera.LeftTop = (128, 560);
        engine.World.ForegroundLayout.AddMap((160, 400), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((336, 400), CollisionData.SOLID);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 0x20, 40).Pool;
        for (int i = 0; i < 40; i++)
            if (i < 2 || i >= free + 2)
                Assert.True(pool.TryAllocateAt(10000 + i, i, out _));
        Assert.Equal(free, pool.FreeCount);
        var rows = new List<int[]>();
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int[] Side(Sprite side)
        {
            var t = side.GetType();
            int Value(string key) => Convert.ToInt32(t.GetProperty(key, Hidden)!.GetValue(side));
            int Field(string key) => Convert.ToInt32(t.GetField(key, Hidden)!.GetValue(side));
            Assert.Equal(0, Value("FieldStopped"));
            return [2 * (Field("phase") + 1), side.Origin.X.Floor() + 6272, side.Origin.Y.Floor(),
                    Value("Generation"), Field("timer"), Field("allocationStopped")];
        }
        for (int tick = 0; tick <= 180; tick++)
        {
            clock.SetValue(engine, (long)tick + 51);
            Call("AdvanceSlidameEncounter", body);
            var sides = engine.Entities.OfType<Sprite>().Where(e => e.GetType().Name == "SlidameSideDevice")
                .OrderBy(s => s.Origin.X.Floor()).ToArray();
            if (sides.Length == 0) continue;
            Assert.Equal(2, sides.Length);
            int fields = engine.Entities.Count(e => e.GetType().Name == "SlidameField");
            rows.Add([tick, body.Origin.X.Floor() + 6272, body.Origin.Y.Floor(), free - pool.FreeCount,
                      .. Side(sides[0]), .. Side(sides[1]), fields]);
            if (sides.All(s => Side(s)[0] == 6)) break;
        }
        Assert.NotEmpty(rows);
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"slidame2-{free}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return {f"slidame2-{key}": rows for key, rows in cpu.pressure_visits(asm.load_game("X2")).items()}


def _checked(case, rows):
    visits.require_visits(rows, SCHEDULE[case] - 104, len(FIELDS), first=105)
    budget = int(case.split("-")[-1])
    for row in rows:
        if (any(row[k] not in range(65536) for k in (1, 2, 5, 6, 11, 12))
                or row[3] not in range(budget + 1) or row[7] + row[13] != row[3]
                or any(row[k] not in (0, 2, 4, 6) for k in (4, 10))
                or any(row[k] not in range(10) for k in (7, 13))
                or any(row[k] not in range(41) for k in (8, 14))
                or any(row[k] not in (0, 1) for k in (9, 15))
                or row[16] not in range(17)):
            raise ValueError(f"Invalid {case} observation on {row[0]}")
    return rows


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete Slidame cases")
    report = {}
    for case in CASES:
        pairs = list(zip(_checked(case, samples[case]), _checked(case, measured[case]), strict=True))
        gaps = {name: sum(a[i] != b[i] for a, b in pairs) for i, name in enumerate(FIELDS)}
        first = next((a[0] for a, b in pairs if a[9] != b[9] or a[15] != b[15]), None)
        launch = next((a[0] for a, b in pairs if a[-1] != b[-1]), None)
        final, host = pairs[-1]
        report[case] = dict(count=len(pairs), changedRows=sum(a != b for a, b in pairs), firstStop=first,
                            firstFieldCount=launch, different=gaps, releaseVisit=final[0], trails=final[3],
                            cpuFields=final[-1], managedFields=host[-1])
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for case, result in report.items():
        left, right = result['firstStop'], result['firstFieldCount']
        a, b = samples[case][-1], measured[case][-1]
        table.append(f"| {case.split('-')[-1]} | {result['count']} | {a[7]} / {a[13]} | {a[0]} | "
                     f"{left or 'none'} | {right or 'none'} | {a[-1]} / {b[-1]} |")
    marks = "\n".join(table)
    text = f"""# X2 Slidame trail pressure and field release

An occupied trail slot can stop one device early. The next body visit
clears a one-sided failure in the original game. The managed device
keeps a separate allocation flag through its return. The result changes
the number of fields launched with one or 17 trail slots available.

| Free trail slots | Visits | Trails left / right | Return | First stop mismatch | First field mismatch | Fields CPU / managed |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{marks}

## Comparison clock

The [body and device note](../native-code/x2/x2-actor-slidame.md) covers
the type 3 pair and its two small attachments. Visit zero accepts the
Intro placement (6528,688). The body reaches (6528,410) on visit 105.
The CPU runs the field and enemy scans before the small-object scan.
The small ID $05 creates both sides after their first possible enemy
visit. Their native phase and timer are still zero at the end of 105.
The managed constructor has set both to phase two with timer three.
All six cases agree on both positions and the two initial trail requests
on 106, including their success or failure.

The [controlled capture](../../enemies/native/slidame-encounter-source.json)
records this ordinary sequence at frames 1877, 1982 and 1983. Waiting
and retraction start on frames 2016 and 2056. This study uses visits
139 and 179 for those landmarks when 18 or more slots are available.
The pressure cases are separate experiments with prepared occupancy.

## Why one lost request matters

* $01:B252 increments bit zero of the device stop byte +$37 after an
  unsuccessful $00:DA97 request. A terrain stop on $3B goes directly to
  the shared wait without setting the bit.
* $01:AFAC reads the first device and ANDs the second flag. If bit zero
  is clear, $01:AFBF and $01:AFC9 clear both low bits before the devices
  advance. The full byte at $01:B3BF gates the record loop at $01:B3C3.
* With one free trail slot the right side fails on 106 and the left on
  110. The body erases the right flag on 107 and the left flag on 111.
  Both sides count down together from 40. The CPU launches three fields
  per side on 150 and the managed fixture launches none.
* With 17 free slots the last left request succeeds on 138 and the right
  fails. The left contacts terrain on 139 after the body has erased the
  right flag. On 179 both sides retract with timers 5 and 21. Only the
  managed right device suppresses its three fields.
* With zero or 16 slots both requests fail together, preserving both
  flags. All six tests agree on X, Y, trail counts, generation ordinals
  and the launch visit. `SlidameSideDevice.SlideOutward` sets
  `allocationStopped` on failure. `ClearFieldStop` changes
  `FieldStopped` only. The fixture checks that `FieldStopped` remains
  false through launch. `AdvanceActive` tests `allocationStopped`
  before `ReleaseFields`.

## Reproduction and limits

`test_x2_slidame_pressure.py` loads the X2 USA Intro foreground and one
real event. The probe holds the player at (6464,656), keeps the camera
at (6400,560) and drains per-visit presentation cursors. The six trials
copy the entire visit-105 state. The low two small slots already hold
attachments. The test temporarily reserves a suffix of the remaining
38 slots only while the enemy allocator can see them. Every actual
trail still gets its own small-object pass.

The .NET fixture calls the real test host's `AdvanceSlidameEncounter`.
It enables original slot limits, reserves two pool entries for the
native attachments and reserves the same suffix. It uses a translated
room with X reduced by 6272, the player's offset (-64,-32), camera
offset (-128,-128), solid stops at (160,400) and (336,400) and host
frame 51 on acceptance. Reported positions restore the X offset.
It supplies no original graphics or sound. Phase values use the
corresponding native codes. No trial models other actors competing
for slots, proves natural exhaustion, or measures post-launch damage.

The CPU tests also check all five placements, including 45 field
constructors and all ten directory words. They check exhausted side and
field pools separately and stop before the next affected dispatch.
Neither of those two shortages is required for this comparison.

Run `python -B tools/parity/native_slidame_pressure.py` against the
saved observations or add `--compare-managed` for a new measurement.
[managed.csv](managed.csv) contains the trial key followed by
{', '.join(FIELDS)}. Coordinates are integer pixels and timers count
visits. Stop compares the native +$37 field gate with the managed
allocation flag. [comparison.json](comparison.json) records the
revision, input hashes and per-field differences."""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
