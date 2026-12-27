"""Compare marker reads and displacement in the X2 Croaker Hopper hop actions."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_croaker_hop as cpu


DEST = asm.ROOT / "docs/parity/native-croaker-hop"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/CroakerHopper.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperCompanion.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperPose.cs",
         "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/World/Layout.cs",
         "XSharpShared/Engine/Consts.cs", "XSharpShared/Engine/Collision/CollisionData.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X2CroakerHopperReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_croaker_hop.py", "tools/parity/native_croaker_hop.py")
TRIALS = {f"croaker-hop-{x}-{dx}": (x, dx) for x, dx in cpu.CASES}
CASES = tuple(TRIALS)
CS_NAME = "X2CroakerHopResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2CroakerHop"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CroakerHopResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    private static int Material(int x, int y, bool east)
    {
        if (!east) return y == 960 ? 59 : 0;
        if (y is 880 or 896 && x is 1440 or 1456) return 59;
        if (y == 928 && x is >= 1312 and < 1376) return 5 + (x - 1312) / 16;
        if (y == 944) return x is >= 1312 and < 1376 ? 57 : 59;
        if (y == 960) return 59;
        return x >= 1376 && y is 784 or 912 or 928 ? 59 : 0;
    }

    public static IEnumerable<object[]> Scenarios()
    {
        foreach (int x in new[] { 432, 1416 })
            foreach (int dx in new[] { 0, -1, 64, -64 })
                yield return [x, dx];
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2CroakerHop(int x, int dx)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        bool east = x == 1416;
        int y = east ? 900 : 948;
        Call("Floor"); // Install the fixture's scene factory, then replace its world.
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [5, 7], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((x, y), false);
        for (int j = east ? 784 : 848; j <= 960; j += 16)
            for (int i = east ? 1280 : 336; i <= (east ? 1520 : 528); i += 16)
            {
                int material = Material(i, j, east);
                if (material != 0)
                    world.ForegroundLayout.AddMap((i, j), (CollisionData)material);
                int actual = (int)(world.ForegroundLayout.GetMapFrom((i, j))?.CollisionData ?? 0);
                Assert.Equal(material, actual);
            }
        var data = (EnemyDefinition)Call("Prepare", typeof(CroakerHopper))!;
        ((Sprite)Call("Target")!).Origin = (x + dx, y);
        var body = (CroakerHopper)ContentEnemyRegistration.Create(engine, data, 1, new Vector(x, y));
        body.Spawn();
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(body, null);
        Call("CompleteSpawns");
        engine.RNG.UpdateSeed((ushort)(System.Math.Abs(dx) == 64 ? 128 : 1));
        var tick = type.GetMethod("TickCroaker", BindingFlags.Static | BindingFlags.NonPublic)!;
        var control = typeof(CroakerHopper);
        var pose = control.GetProperty("Pose", Hidden)!.GetValue(body)!;
        int Pose(string key) => Convert.ToInt32(pose.GetType().GetProperty(key, Hidden)!.GetValue(pose));
        int Raw(FixedSingle f) => (int)(f.RawValue >> 8);
        var rows = new List<int[]>();
        for (int t = 0; t < 100; t++)
        {
            if (t != 0)
            {
                tick.Invoke(null, [body, 1]);
                Call("CompleteSpawns");
            }
            int action = 2 * Convert.ToInt32(control.GetProperty("Action", Hidden)!.GetValue(body));
            var child = engine.Entities.OfType<Sprite>()
                .SingleOrDefault(e => e.GetType().Name == "CroakerHopperCompanion" && e.Alive && !e.MarkedToRemove);
            rows.Add([t, action, Pose("Frame"), Pose("Marker"),
                Raw(body.Origin.X), Raw(body.Origin.Y), Raw(body.Velocity.X), Raw(body.Velocity.Y),
                child == null ? 0 : 1, child == null ? 0 : Raw(child.Origin.X), child == null ? 0 : Raw(child.Origin.Y)]);
            if (t > 2 && action == 2) break;
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"croaker-hop-{x}-{dx}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    samples = cpu.hop_samples(asm.load_game("X2"))
    return {key: samples[pair][0] for key, pair in TRIALS.items()}


def events(key, rows):
    x, _ = TRIALS[key]
    origin = [x*256, (900 if x == 1416 else 948)*256]
    if not 4 <= len(rows) <= 100:
        raise ValueError(f"Invalid hop duration for {key}")
    for r in visits.require_visits(rows, len(rows), len(cpu.FIELDS), first=0):
        if (r[1] not in (0, 2, 8, 12) or r[2] not in range(27) or r[3] not in (0, 1) or r[8] not in (0, 1)
                or any(v not in range(1 << 24) for v in (*r[4:6], *r[9:]))
                or any(v not in range(-32768, 32768) for v in r[6:8])
                or (not r[8] and any(r[9:]))):
            raise ValueError(f"Invalid hop fields for {key}")
    if (rows[0][4:6] != origin or [r[1] for r in rows[:2]] != [0, 2] or rows[2][1] not in (8, 12)
            or any(r[1] != rows[2][1] for r in rows[2:-1]) or rows[-1][1] != 2):
        raise ValueError(f"Incomplete hop cycle for {key}")
    return dict(
        markers=[i for i, r in enumerate(rows) if r[3] and (not i or not rows[i-1][3])],
        bodyStarts=[i for i, r in enumerate(rows) if i > 1 and r[5] < rows[i-1][5] == rows[i-2][5]],
        landings=[i for i, r in enumerate(rows) if i and r[2:4] == [13, 0] and rows[i-1][2:4] != [13, 0]],
        companionStart=next((r[0] for r in rows if r[8] and r[9:] != origin), None),
        companionLoss=next((r[0] for r in rows[2:] if not r[8]), None),
        nextDecision=rows[-1][0], finalXY=rows[-1][4:6])


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete hop scenarios")
    report = {}
    for key in CASES:
        rom, host = samples[key], measured[key]
        timing = dict(cpu=events(key, rom), managed=events(key, host))
        first = {}
        for a, b in zip(rom, host):
            for field, left, right in zip(cpu.FIELDS, a, b, strict=True):
                if left != right and field not in first:
                    first[field] = dict(visit=a[0], cpu=left, managed=right)
        report[key] = dict(**timing, firstDifference=first)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)

    def pair(info, field):
        def show(value):
            return ", ".join(map(str, value)) if isinstance(value, list) else str(value) if value is not None else "kept"
        return " / ".join(show(info[side][field]) for side in ("cpu", "managed"))

    table = []
    for key, (x, dx) in TRIALS.items():
        timing = report[key]
        row = [pair(timing, field) for field in ("bodyStarts", "landings", "companionStart", "companionLoss", "nextDecision")]
        table.append(f"| {x} | {dx} | " + " | ".join(row) + " |")
    marks = "\n".join(table)
    text = f"""# X2 Croaker Hopper hop timing

Each cell gives CPU / XSharp with visit zero at [body activation](../native-code/x2/x2-actor-croaker-hopper.md).
The companion appears on 1, the first decision runs on 2 and the selected hop starts on 3.
The first body movement of the double hop agrees at 14, even though its marker, velocity
and companion motion already differ. The single hop has a separate marker delay.

| Body X | Player ΔX | First rise of each arc | Landing poses | Companion moves | Companion leaves | Decision ready |
|---:|---:|---|---|---|---|---|
{marks}

## Two clocks behind a matching first displacement

* **Single hop.** With a target 64 pixels away and seed $0080, $07:A7B2 reads action 8.
  The CPU sets horizontal magnitude 384 and upward speed 768 on visit 3, then holds
  the position. The marker appears at the end of visit 8. The gate at $07:AAF4 accepts
  it on 9. The first gravity step on 10 moves the body up by 704/256 pixels. The host
  enters Airborne directly on 3 and integrates on 4. Both show the first marker on 8.
* **Double hop.** The CPU seeds a four-visit count on 3, decrements through 7, then
  selects pose 6 with velocity (±672, -512) in screen units of 1/256 pixel per visit.
  The marker appears at the end of 12. The companion runs later in that scan,
  sees the marker and moves on 13. The owner reads it on 13 and moves on 14.
  The managed pose 4 marker appears on 8, accelerating the companion to a first move on 9.
  The owner's four-update delay follows that marker. It launches on 13 and still moves on 14.
* **Second arc.** The first landing starts on 27 in the CPU and 28 in XSharp.
  At $07:AAC2 the CPU returns to the pose gate on 38. The new marker appears on 43.
  The gate advances on 44 and movement resumes on 45. The host goes straight from
  its landing sequence to Airborne and moves on 40.

Compare the position and vertical speed on visit 27 separately from the markers. At the flat
placement the CPU snaps Y to 948 and keeps a quarter pixel of fraction. The controller still
has Y=946.25. At the next decision the CPU's horizontal displacement is 70.875 pixels and
XSharp's is 78.75. Both signs reproduce the difference. This fixture exercises the collision
services of each runtime. It leaves the specific cause of the earlier CPU landing open.

## A change in the companion's fate

With the target at (1416,900), the wall at X=1440 stops horizontal motion in the first arc.
The second rise stays vertical. With the target one pixel to the left the child returns
on the CPU path, publishing reply 8 on visit 63. The owner reaches (1313.625,932.5) on the
lower floor. The managed child leaves on 65. The managed owner finishes at (1308.375,932.75).
The fixture retains contact, pose and motion differences together. A separate collision test
is needed to isolate a particular threshold.

## Controls and rerun

The direct cases use stage 02 events (432,948) and (1416,900), parameter 1, the original
foreground, fixed target Y equal to owner Y, seed 1 for near targets and 128 for far ones.
The comparison supplies an active scene in both runtimes. CPU tests also admit the eastern
body on tick 105 of the [stage weather run](../native-croaker-weather/README.md). The small-object
pass publishes 3 on 106. Both near-target paths then reproduce every measured actor field
through the next decision. The local controls omit other actors, damage and moving cameras.

The fixture uses TickCroaker with the original controller. It installs the tested terrain
classes in the two local windows. The CPU test checks every cell of those windows against the
expanded stage. Frame 13 without a marker identifies landing entry. Companion loss here means
exit from native phase 2 or a managed removal request. The actor slot can remain occupied
during cleanup. The [field comparison](comparison.json) includes the first differing visit per
field over the common interval and the final position for each separate endpoint.

The [managed rows](managed.csv) give the case ID followed by
{", ".join(cpu.FIELDS)}. Positions and velocities use 256 units per pixel with positive Y
downward. Inactive companion coordinates use zero. Use `python -B tools/parity/native_croaker_hop.py`
with X2 USA, adding `--compare-managed` for a fresh assembly run.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
