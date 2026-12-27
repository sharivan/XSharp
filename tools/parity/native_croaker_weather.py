"""Compare X2 Croaker Hopper entry and first choice across stage 02 weather changes."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_croaker_weather as cpu


DEST = asm.ROOT / "docs/parity/native-croaker-weather"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/CroakerHopper.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperCompanion.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperPose.cs",
         "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharp.Gameplay.X2/WeatherSelectionController.cs",
         "XSharp.Gameplay.X2/X2WeatherSelection.cs", "XSharp.Gameplay.X2/Module.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X2CroakerHopperReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/native_croaker_weather.py")
TRIALS = {f"croaker-weather-{name}-{start}-{mode}": (name, start, mode)
          for mode in (0, 1) for name, starts in cpu.CASES.items() for start in starts}
TRIALS["croaker-weather-crystal-222-2"] = "crystal", 222, 2
CASES = tuple(TRIALS)
FIELDS = "visit candidate region live action companion".split()
NAMES = {-1: "removed", 0: "allocate", 2: "decide", 10: "volley", 12: "double hop", 14: "retreat"}
CS_NAME = "X2CroakerWeatherResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2CroakerWeather"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CroakerWeatherResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public static IEnumerable<object[]> Scenarios()
    {
        foreach (int mode in new[] { 0, 1 })
        {
            yield return ["entry", 0, 432, 948, 432, 948, 0, 1, mode];
            yield return ["buster", 19, 656, 884, 695, 854, 1, 1, mode];
            yield return ["buster", 20, 656, 884, 695, 854, 1, 0, mode];
            yield return ["buster", 223, 656, 884, 695, 854, 0, 0, mode];
            yield return ["east", 104, 1416, 900, 1416, 900, 1, 1, mode];
            yield return ["east", 105, 1416, 900, 1416, 900, 1, 3, mode];
            yield return ["crystal", 220, 656, 884, 695, 854, 1, 1, mode];
            yield return ["crystal", 221, 656, 884, 695, 854, 1, 2, mode];
            yield return ["crystal", 222, 656, 884, 695, 854, 1, 2, mode];
            yield return ["crystal", 223, 656, 884, 695, 854, 2, 2, mode];
        }
        yield return ["crystal", 222, 656, 884, 695, 854, 2, 2, 2];
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2CroakerWeather(string key, int start, int x, int y, int tx, int ty,
        int admission, int decision, int mode)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [5, 7], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        engine.Camera.LeftTop = (x - 128, y - 112);
        var data = (EnemyDefinition)Call("Prepare", typeof(CroakerHopper))!;
        var player = (Sprite)Call("Target")!;
        player.Origin = (tx, ty);
        Type weatherType = typeof(WeatherSelectionController);
        var prepared = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", Hidden)!.GetValue(engine)!;
        var ready = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), Hidden, null, [weatherType], null)!;
        typeof(PrecacheAction).GetProperty(nameof(PrecacheAction.Called))!.SetValue(ready, true);
        prepared[weatherType.AssemblyQualifiedName!] = ready;
        var selector = engine.Entities.Create<WeatherSelectionController>().Target;
        selector.Spawn();
        typeof(Entity).GetMethod("NotifySpawn", Hidden)!.Invoke(selector, null);
        typeof(Entity).GetMethod("PostSpawn", Hidden)!.Invoke(selector, null);
        var update = weatherType.GetMethod("OnThink", Hidden)!;
        var tick = type.GetMethod("TickCroaker", BindingFlags.Static | BindingFlags.NonPublic)!;
        var action = typeof(CroakerHopper).GetProperty("Action", Hidden)!;
        CroakerHopperCondition Resolve(int v) => v switch
        {
            0 => CroakerHopperCondition.Retreat,
            1 => CroakerHopperCondition.FireOnly,
            2 => CroakerHopperCondition.Suppressed,
            _ => CroakerHopperCondition.Active
        };
        var rows = new List<int[]>();
        for (int t = 0; t < start; t++)
            update.Invoke(selector, null);
        var body = (CroakerHopper)ContentEnemyRegistration.Create(engine, data, 1, new Vector(x, y));
        if (mode == 1)
            body.Condition = Resolve(admission);
        body.Spawn();
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(body, null);
        Call("CompleteSpawns");
        Assert.True(body.Mobile);
        for (int i = 0; i < 3; i++)
        {
            if (i > 0 && body.Alive && !body.MarkedToRemove)
            {
                if (mode == 2 && i == 1)
                    body.Condition = Resolve(admission);
                if (mode != 0 && i == 2)
                    body.Condition = Resolve(decision);
                tick.Invoke(null, [body, 1]);
                Call("CompleteSpawns");
            }
            update.Invoke(selector, null);
            Assert.True(selector.CandidateDefined);
            bool live = body.Alive && !body.MarkedToRemove;
            int children = engine.Entities.Count(e => e.GetType().Name == "CroakerHopperCompanion" && e.Alive && !e.MarkedToRemove);
            rows.Add([start + i, selector.Candidate, selector.Region, live ? 1 : 0,
                live ? 2 * Convert.ToInt32(action.GetValue(body)) : -1, children]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"croaker-weather-{key}-{start}-{mode}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    rows, weather, _, _ = cpu.weather_samples(asm.load_game("X2"))
    return {key: (rows[name, start], weather[name, start]) for key, (name, start, _) in TRIALS.items()}


def _check(rows, start):
    for _, candidate, region, live, action, child in visits.require_visits(rows, 3, len(FIELDS), first=start):
        if (candidate not in (0, 2, 8) or region not in (3, 6, 9) or live not in (0, 1) or child not in (0, 1)
                or action not in NAMES or live != int(action != -1)):
            raise ValueError("Invalid Croaker Hopper weather sample")


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete weather scenarios")
    report = {}
    for key, (name, start, mode) in TRIALS.items():
        rows, weather = samples[key]
        host = measured[key]
        _check(rows, start)
        _check(host, start)
        if len(weather) != 3 or any(len(w) != 2 or any(type(v) is not int or v not in range(4) for v in w)
                                    for w in weather) or weather[0][1] != weather[1][0] or weather[1][1] != weather[2][0]:
            raise ValueError("Broken applied-weather sequence")
        delta = []
        for row, other in zip(rows, host, strict=True):
            fields = [k for k, a, b in zip(FIELDS, row, other, strict=True) if a != b]
            if fields:
                delta.append(dict(visit=row[0], fields=fields))
        report[key] = dict(path=name, entry=start, mode=mode, appliedBeforeAfter=weather, cpu=rows, managed=host,
                           differences=delta)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    counts = [sum(bool(r["differences"]) for r in report.values() if r["mode"] == mode) for mode in (0, 1)]
    table = []
    for key, r in report.items():
        if r["mode"]:
            continue
        replay = report[key[:-1]+"1"]
        label = r["path"].capitalize()
        values = " / ".join(str(a) for a, _ in r["appliedBeforeAfter"])
        actions = [NAMES[rows[-1][4]] for rows in (r["cpu"], r["managed"], replay["managed"])]
        table.append(f"| {label} | {r['entry']} | {r['cpu'][0][1]} | {values} | " + " | ".join(actions) + " |")
    marks = "\n".join(table)
    text = f"""# X2 Croaker Hopper and the applied weather

A one-update change in admission can switch [actor $17](../native-code/x2/x2-actor-croaker-hopper.md)
from a volley to retreat or a double hop. The same candidate can also lead to removal.
XSharp's stage selector agrees at these coordinates. The host leaves Condition at Active
unless an external caller sets it. The first three actor visits differ in {counts[0]} of ten
trials with that default. Replaying the applied values at entry and choice reduces this
to {counts[1]} trial. The table gives the final state on visit three. Earlier differences are
in the [individual measurements](comparison.json).

| Path | Entry tick | Candidate | Applied at entry / allocation / choice | CPU | Default | Replayed |
|---|---:|---:|---|---|---|---|
{marks}

## What the actor reads

Tick zero starts the first type 1 event $19 of stage 02 in $1818. The body takes $0D18
on the indicated tick and requests a companion in $0D58 on the next. The read at $07:A65E
rejects exactly 2. After successful allocation, $07:A74B reads the scene afresh. All twelve
mobile stage placements can choose retreat for 0, volley for 1 or a distance check for 2 and 3.
The player is within 64 by 48 pixels on both axes in these trials.

The weapon and enemy passes run through $00:CEAB up to $00:CF10. The following $00:D008
pass computes a candidate at $07:FF37 and runs the [weather queue](../native-code/x2/x2-pool-f653-19.md).
A write to $1F53 here can first affect a body in the next enemy pass. At (432,948)
the initial scene is zero and becomes 1 that same tick. At (1416,900) candidate 8 queues
4 and 8, reaching scene 3 on tick 106. An actor admitted on 104 chooses volley on 106.
Admission on 105 reaches double hop on 107.

## A weapon changes the result at the same coordinates

The second body marker is (656,884). The player is held at (695,854). The [type 3 device
$20](../native-code/x2/x2-actor-20.md) at (720,848) starts in $0D98 on tick zero.
On tick 2 the pose-4 caller at $08:98CD takes a fresh Shot edge with the player facing right.
Use selection 0 and request 2 for Buster, selection 2 and request 0 for Crystal Hunter.
The game allocates the weapon, selects ID 1 or 7 and checks overlap at (720,846).
Both reduce HP from 64. Buster leaves 59 and Crystal Hunter leaves 63. Only the latter
requests mode 10 here. After that hit the queue reads 0, 2, 4, 10 and the indication
timer reads 60. The global clock is already down to 599 after the small-object pass.

Both paths reach scene 0 on tick 21. Crystal Hunter also reaches 1 on 138 and 2 on 222.
A body admitted on tick 222 survives and chooses double hop. Entry one tick later immediately
releases it through $00:DB4B. At 223 the Buster control admits the body and leads to retreat.

## Managed control and handoff

The fixture runs WeatherSelectionController.OnThink after each actor visit, imports parameter 1
through ContentEnemyRegistration and uses the existing TickCroaker helper. OnSpawn is aligned
to native initialization. The next update attempts allocation. Mode 0 leaves Condition alone.
Mode 1 supplies Retreat, FireOnly, Suppressed or Active for applied bytes 0, 1, 2 or 3.
It preserves the entry value until allocation and refreshes it before the choice. Suppressed
takes effect only during allocation, so even this control retains the body for one extra update
at entry 223. Mode 2 deliberately resamples at allocation on the 222 path. It removes a body
that survives in the CPU. Check admission at placement and keep that decision independent
of later scene changes. A live body seeing 2 during a choice can still take the distance path.

The CPU uses the original stage foreground, seed 1, fixed camera centered on the marker,
a prepared player position and request, and controlled admissions. Branches share the full
state before the body is introduced. This covers the response to those timings. A continuous
player approach, placement streaming, camera motion, other late pools and graphics remain open.
The managed trial measures selector and actor interfaces. It skips weapon and device simulation
and supplies the two applied inputs explicitly for the controls. Columns in managed.csv after
the case ID are visit, candidate, region, live, doubled action index (-1 when removed), companion.

Use `python -B tools/parity/native_croaker_weather.py` with the pinned X2 USA image.
Add `--compare-managed` to run the temporary assembly. The owner and companion slot-order tests
are in `tools/parity/test_x2_croaker_weather.py`.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
