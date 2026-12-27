"""Compare two scheduled X2 Croaker Hopper tosses and the integer return window."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_croaker_toss as cpu


DEST = asm.ROOT / "docs/parity/native-croaker-toss"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/CroakerHopper.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperCompanion.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperPose.cs",
         "XSharp.Enemies.Common/ContentEnemyRegistration.cs", "XSharp.Gameplay.X2/X2WeatherSelection.cs",
         "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/World/Layout.cs", "XSharpShared/Engine/Consts.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X2CroakerHopperReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_croaker_hop.py", "tools/parity/test_x2_croaker_toss.py",
         "tools/parity/native_croaker_toss.py")
TRIALS = {f"croaker-toss-{dx}-{mode}": (dx, mode) for dx in (64, -64) for mode in cpu.MODES}
EDGES = "croaker-toss-64-edges"
TRIALS[EDGES] = 64, "edges"
CASES = tuple(TRIALS)
CS_NAME = "X2CroakerTossResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2CroakerToss"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CroakerTossResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    private const int X = 1416, Y = 900;

    public static IEnumerable<object[]> Scenarios()
    {
        foreach (int dx in new[] { 64, -64 })
            foreach (string mode in new[] { "base", "clear", "carry", "lower" })
                yield return [dx, mode];
        yield return [64, "edges"];
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2CroakerToss(int dx, string mode)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [5, 7], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((X, Y), false);
        var data = (EnemyDefinition)Call("Prepare", typeof(CroakerHopper))!;
        ((Sprite)Call("Target")!).Origin = (X + dx, Y);
        var body = (CroakerHopper)ContentEnemyRegistration.Create(engine, data, 1, new Vector(X, Y));
        body.Spawn();
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(body, null);
        Call("CompleteSpawns");
        void Weather()
        {
            Assert.True(X2WeatherSelection.TrySelect(X + dx, Y, engine.RNG.NextValue, out byte candidate, out byte region));
            Assert.Equal(8, (int)candidate);
            Assert.Equal(9, (int)region);
        }
        engine.RNG.UpdateSeed(0x0D37);
        for (int i = 0; i < 21; i++) engine.RNG.NextValue();
        Assert.Equal(0xEAF9, (int)engine.RNG.Value);
        for (int i = 0; i <= 105; i++) Weather();
        var tick = type.GetMethod("TickCroaker", BindingFlags.Static | BindingFlags.NonPublic)!;
        var control = typeof(CroakerHopper);
        var action = control.GetProperty("Action", Hidden)!;
        var step = control.GetField("step", Hidden)!;
        var pose = control.GetProperty("Pose", Hidden)!.GetValue(body)!;
        int Pose(string key) => Convert.ToInt32(pose.GetType().GetProperty(key, Hidden)!.GetValue(pose));
        int Raw(FixedSingle f) => (int)(f.RawValue >> 8);
        var rows = new List<int[]>();
        tick.Invoke(null, [body, 1]);
        Call("CompleteSpawns");
        var child = engine.Entities.OfType<Sprite>().Single(e => e.GetType().Name == "CroakerHopperCompanion");
        var actor = child.GetType();
        bool Flag(string name) => (bool)actor.GetProperty(name, Hidden)!.GetValue(child)!;
        for (int t = 1; t <= 179; t++)
        {
            if (mode == "lower" && t == 130)
                child.Origin += (0, 1);
            if (t != 1) tick.Invoke(null, [body, 1]);
            if ((mode is "carry" or "lower") && t == 92)
                child.Origin += (0, FixedSingle.FromSubpixels(128));
            Weather();
            if (mode == "edges")
            {
                if (t != 8) continue;
                Assert.Equal(1, Pose("Marker"));
                var setup = actor.GetMethod("PrepareFlight", Hidden)!;
                var follow = actor.GetMethod("Follow", Hidden)!;
                var speed = actor.GetField("flightVelocity", Hidden)!;
                for (int u = -16; u <= 16; u++)
                {
                    int near = 0, returned = 0;
                    for (int h = -1; h <= 24; h++)
                    {
                        setup.Invoke(child, [body, false]);
                        follow.Invoke(child, [body]);
                        speed.SetValue(child, Vector.NULL_VECTOR);
                        child.Origin = (X + u, Y - h - FixedSingle.FromSubpixels(64));
                        follow.Invoke(child, [body]);
                        Assert.Equal(new Vector(X + u, Y - h), child.Origin);
                        if (Flag("Descending")) near |= 1 << (h+1);
                        if (Flag("Returned")) returned |= 1 << (h+1);
                    }
                    rows.Add([u+16, u, near, returned]);
                }
                break;
            }
            Assert.True(child.Alive && !child.MarkedToRemove);
            rows.Add([t, 2 * Convert.ToInt32(action.GetValue(body)), Pose("Frame"), Pose("Marker"),
                Raw(child.Origin.X), Raw(child.Origin.Y), Flag("Returned") ? 1 : 0,
                step.GetValue(body)!.ToString() == "Recover" ? 1 : 0, engine.RNG.Value]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"croaker-toss-{dx}-{mode}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    samples = cpu.toss_samples(asm.load_game("X2"))
    return {key: samples[pair] for key, pair in TRIALS.items()}


def _flight(rows):
    for r in visits.require_visits(rows, 179, len(cpu.FIELDS)):
        if (r[1] not in (2, 6) or r[2] not in range(27) or r[3] not in (0, 1)
                or r[4] != cpu.X*256 or r[5] not in range(1 << 24)
                or r[6] not in (0, 1) or r[7] not in (0, 1) or r[8] not in range(65536)):
            raise ValueError("Invalid vertical return sample")

    def changes(index):
        return [r[0] for i, r in enumerate(rows) if r[index] and (not i or not rows[i-1][index])]

    return dict(returns=changes(6), recoveries=changes(7), ready=[r[0] for r in rows if r[1] == 2],
                childY={str(t): rows[t-1][5] for t in (42, 43, 92, 98, 130, 131, 132)})


def _pairs(rows):
    near, returned = set(), set()
    for index, u, n, r in visits.require_visits(rows, 33, 4, first=0):
        if u != index-16 or n not in range(1 << 26) or r < 0 or r & ~n:
            raise ValueError("Invalid geometry mask")
        near.update((u, h) for h in range(-1, 25) if n & (1 << (h+1)))
        returned.update((u, h) for h in range(-1, 25) if r & (1 << (h+1)))
    return near, returned


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete toss scenarios")
    report = {}
    for key in CASES:
        a, b = samples[key], measured[key]
        if key == EDGES:
            na, ra = _pairs(a)
            nb, rb = _pairs(b)
            report[key] = dict(nearCPU=len(na), nearManaged=len(nb), differentNear=sorted(na ^ nb),
                               returnedCPU=len(ra), returnedManaged=len(rb), cpuOnly=sorted(ra-rb),
                               managedOnly=sorted(rb-ra))
            continue
        first = {}
        info = dict(cpu=_flight(a), managed=_flight(b))
        for row, host in zip(a, b, strict=True):
            for name, x, y in zip(cpu.FIELDS, row, host, strict=True):
                if x != y and name not in first:
                    first[name] = dict(visit=row[0], cpu=x, managed=y)
        report[key] = dict(**info, differentVisits=sum(x != y for x, y in zip(a, b, strict=True)),
                           firstDifference=first)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    geometry = report[EDGES]
    table = []
    for key, (dx, mode) in TRIALS.items():
        if key == EDGES:
            continue
        entry = report[key]
        pair = entry["cpu"], entry["managed"]
        y = " / ".join(f"{r['childY']['130']/256:g}" for r in pair)
        returned = " / ".join(", ".join(map(str, r["returns"][1:])) for r in pair)
        recover = " / ".join(", ".join(map(str, r["recoveries"][1:])) for r in pair)
        table.append(f"| {dx:+} | {mode} | {y} | {returned} | {recover} | {entry['differentVisits']} |")
    marks = "\n".join(table)
    text = f"""# X2 Croaker Hopper and the second toss

The companion returns one visit later in XSharp on the second vertical toss. Two decisions
contribute. The game keeps the child's fractional position when remounting. It also accepts
the edge where the child is exactly 12 whole pixels above the actor. The managed controller
copies the entire owner position and requires a smaller separation.

Paired values are CPU / XSharp. Visit zero is activation at (1416,900), stage 02. The player
is at the indicated horizontal offset with the same Y. Each comparison spans visits 1..179.
[Detailed observations](comparison.json) separate the first difference in each field.

| Player ΔX | Control | Child Y on 130 | Second return | Owner recovery | Visits differing |
|---:|---|---|---|---|---:|
{marks}

* **base** runs each implementation unmodified after preparation. Both accept the first
  return on 42. At $07:AC79 on 43 the CPU copies the owner's integer Y and leaves the
  child's fraction at 128. Follow uses Origin = owner.Origin, dropping that half pixel.
* **clear** zeroes only child +$07 after each native mounted copy, starting at 43.
  This control tests what happens if that fraction is discarded on both paths.
* **carry** keeps the native path intact and supplies the missing half pixel to the host
  after setup on 92. Both reach Y=888.125 on 130. The CPU publishes reply 8 then.
  The managed height test still excludes the integer distance 12.
* **lower** repeats carry and moves the child down one pixel on both paths just before 130.
  Both accept 11. The control changes neither the earlier mounted position nor the later
  copy policy, so unrelated fractional differences still appear.

The owner processes replies in the next enemy scan. A normal descent first publishes 6
on 38 and 127. The owner starts pose 5 on 39 and 128. Rejoining does not immediately
clear that pose. Both implementations return to the decision state on 90 and 179.

## Independent overlap test

The test starts from the marker on 8, prepares zero speed and positions the companion
a quarter pixel above each desired center. The real gravity step then reaches that center.
The sweep covers 33 signed horizontal differences from -16 to 16 and 26 heights from -1
to 24. Both detect {geometry['nearCPU']} points in the descent band. The CPU accepts
{geometry['returnedCPU']} returns and XSharp accepts {geometry['returnedManaged']}.
The {len(geometry['cpuOnly'])} CPU-only points are the two sides at |dx|=15 and the
remaining top edge at height 12. The vertical run above reaches that height naturally
from the prepared inputs. The horizontal edges remain controlled geometry cases.

## Reproduction

The [stage weather setup](../native-croaker-weather/README.md) uses the reset store
at $00:809F..80A4 and a chosen prefix of 21 calls to $08:CB42, reaching seed $EAF9.
The CPU starts weather marker $19 in the small pool at tick zero. Body admission is
on 105 and weather 3 takes effect after the enemy scan on 106. The controlled prefix
does not establish an uninterrupted cold-start playthrough.

The actor draws on visits 2 and 91 before each weather selection. Draws 108 and 198 after
the prefix take $1A07 to $4E55 and $469C to $D36F. The two resulting selection nibbles,
5 and 6, both request toss. The managed fixture runs the same draw prefix and
X2WeatherSelection.TrySelect on every weather update. It uses the active body condition
and an empty flight lane. The CPU uses the original foreground and runs the actual
[body and companion](../native-code/x2/x2-actor-croaker-hopper.md). This comparison omits
moving players, automatic placement and presentation. A separate test exercises a real
Buster hit during the flight and the subsequent no-child redraws.

[Managed records](managed.csv) have a case ID followed by {", ".join(cpu.FIELDS)}.
Positions are in units of 1/256 pixel. For the edges case the four columns instead give
the index, signed horizontal difference, descent mask and return mask. Bit h+1 represents
height h. Run `python -B tools/parity/native_croaker_toss.py` with the pinned X2 USA image.
Add `--compare-managed` to run a fresh assembly comparison.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
