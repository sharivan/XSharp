"""Exercise Sole Solar against the previous weather publication at two stage 02 markers."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_solar_light as cpu


DEST = asm.ROOT / "docs/parity/native-solar-light"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SoleSolarSeeker.cs",
         "XSharp.Enemies.Common/ContentEnemy.cs", "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharp.Gameplay.X2/WeatherSelectionController.cs", "XSharp.Gameplay.X2/X2WeatherSelection.cs",
         "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/BaseEngine.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
         "XSharp.Tests/X2SoleSolarReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_solar_light.py", "tools/parity/native_solar_light.py")
MODES = ("Default", "Previous", "Early", "Constant 1")
TRIALS = {f"solar-light-{x}-{mode}": (x, mode) for x in (904, 1032) for mode in range(4)}
CASES = tuple(TRIALS)
CS_NAME = "X2SolarLightResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SolarLight"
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
public sealed class X2SolarLightResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public static IEnumerable<object[]> Scenarios()
    {
        foreach (int x in new[] { 904, 1032 })
            foreach (int mode in new[] { 0, 1, 2, 3 })
                yield return [x, mode];
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2SolarLight(int x, int mode)
    {
        int y = x == 904 ? 952 : 904;
        int tx = x + 48, ty = y - 64;
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [5, 7], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((x, y), false);
        var data = (EnemyDefinition)Call("Prepare", typeof(SoleSolar))!;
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
        var tick = type.GetMethod("StepSoleSolar", BindingFlags.Static | BindingFlags.NonPublic)!;
        var ct = typeof(SoleSolar);
        bool homing = x == 904;
        var body = (SoleSolar)ContentEnemyRegistration.Create(engine, data, (ushort)(homing ? 2 : 0), new Vector(x, y));
        int Value(string key) => Convert.ToInt32(ct.GetField(key, Hidden)!.GetValue(body));
        body.Spawn();
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(body, null);
        Call("CompleteSpawns");
        Assert.Equal(homing, body.HomingBurst);
        var commands = new List<int>();
        engine.NativeSoundRequested += r => commands.Add(r.Command);
        var rows = new List<int[]>();
        static int Applied(int visit) => visit <= 1 ? 1 : visit <= 118 ? 0 : visit <= 202 ? 1 : 2;
        for (int t = 1; t <= 340; t++)
        {
            commands.Clear();
            if (mode != 0)
                body.Light = (SoleSolarLight)(mode == 3 ? 1 : Applied(t + (mode == 2 ? 1 : 0)));
            tick.Invoke(null, [body, 1]);
            Assert.Equal(t, body.ControllerAge);
            update.Invoke(selector, null);
            Assert.True(selector.CandidateDefined);
            int marker = (bool)ct.GetProperty("Marker", Hidden)!.GetValue(body)! ? 1 : 0;
            rows.Add([t, selector.Candidate, selector.Region, (int)body.Light,
                (int)body.Phase, body.Origin.Y.Floor(), body.CurrentAnimation.CurrentFrame, marker,
                Value("charge") & 255, Value("strength"), commands.SingleOrDefault()]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"solar-light-{x}-{mode}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    samples = cpu.solar_light_samples(asm.load_game("X2"))
    return {key: samples[x][0] for key, (x, _) in TRIALS.items()}


def _timeline(rows, x):
    for r in visits.require_visits(rows, 340, len(cpu.FIELDS)):
        if (r[1] not in (0, 2, 8) or r[2] not in range(0, 25, 3) or r[3] not in range(4)
                or r[4] not in range(16) or r[5] not in range(65536) or r[6] not in range(17)
                or r[7] not in (0, 1) or r[8] not in range(256) or r[9] not in range(4)
                or r[10] not in (0, 19 if x == 904 else 94)):
            raise ValueError(f"Invalid light, animation, charge or command at visit {r[0]}")
    return dict(light=[[r[0], r[3]] for i, r in enumerate(rows) if i == 0 or rows[i-1][3] != r[3]],
                phases=[[r[0], r[4]] for i, r in enumerate(rows) if i == 0 or rows[i-1][4] != r[4]],
                launches=[r[0] for r in rows if r[10]],
                markers=[r[0] for r in rows if r[7]])


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete light schedules")
    report = {}
    for key, (x, _) in TRIALS.items():
        a, b = samples[key], measured[key]
        left, right = _timeline(a, x), _timeline(b, x)
        first, totals = {}, {}
        for row, host in zip(a, b, strict=True):
            for name, value, observed in zip(cpu.FIELDS, row, host, strict=True):
                if value != observed:
                    first.setdefault(name, dict(visit=row[0], cpu=value, managed=observed))
                    totals[name] = totals.get(name, 0) + 1
        report[key] = dict(cpu=left, managed=right, differingFields=totals, firstDifference=first)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for key, (x, mode) in TRIALS.items():
        first = report[key]["firstDifference"]
        launches = ", ".join(str(t) for t in report[key]["managed"]["launches"]) or "none"
        diff = [first.get(name, {}).get("visit", "—") for name in ("charge", "phase", "frame")]
        table.append(f"| {x} | {MODES[mode]} | {diff[0]} | {diff[1]} | {diff[2]} | {launches} |")
    text = f"""# X2 Sole Solar and the stage 02 weather switch

**The body reads the previous small-object pass.** A Crystal Hunter hit on
the switch changes both the amount added to the charge and whether a given
placement can finish charging. The seeker plant requests two launches on
visits 305 and 325. The beam plant retracts without firing.

## Measured order

The [switch setup](../native-croaker-weather/README.md) admits weather and
the switch at logic count 0, then requests the weapon at (695,854) on count 2.
The CPU continues the actual queue after the hit. At count 20 each fork places
one [Sole Solar](../native-code/x2/x2-actor-sole-solar.md). This is visit 0.
The first marker at (904,952) has parameter 2 and the next at (1032,904) has 0.
Player position changes to (bodyX + 48, bodyY − 64) and the camera centers
on this marker. Admission time and this position change are controlled inputs.
The experiment leaves the approach on foot and concurrent room traffic open.

1. On visits 1, 118 and 202 the later small-object pass publishes light 0, 1 and 2.
   The body sees 1 on visit 1, 0 from 2 through 118, 1 through 202 and 2 thereafter.
   The tentative selector stays 2 in region 6 across both runs.
2. Visit 142 latches strength 1 in +$1F. The accumulator +$3C takes 60 additions
   of three on 143 through 202, reaching 180. The new light on 203 passes the
   alternate placement threshold and fails the primary threshold.
3. The alternate completion takes 76 more additions of one. Carry on 278 skips
   tracking and frees the charge slot. The saved strength gives a two-shot budget
   on 279. Frame 16 has a launch marker on 304 and 324. The requests follow
   one visit later.
4. The primary plant selects retraction on 203, clears the effect on 204 and
   moves downward on 275 through 338. Visit 339 restores dormancy. The stem
   remains linked throughout.

## Engine comparison

The last four columns give the first differing visit for each field and all
managed launch requests. A dash means agreement in that field over 340 visits.

| Body X | Light supply | Charge | Phase | Frame | Launches |
| ---: | --- | ---: | ---: | ---: | --- |
{chr(10).join(table)}

The fixture calls StepSoleSolar once, then WeatherSelectionController.OnThink.
**Default** leaves the Light property alone. **Previous** supplies the measured
light before the body. **Early** supplies the value that is only published at
the end of that visit. **Constant 1** retains the admission value. Only the
Previous case agrees on all sampled fields for both placements.
The controlled light feed isolates the queue boundary. It does not verify
automatic host wiring, rendering or projectile flight.

## Reproduction

The 11 [recorded columns](managed.csv) after each case name are
{", ".join(cpu.FIELDS)}. Visits start at 1. Y is integer pixels, frame is the
low seven bits of +$17, marker the low bit of +$0F, and charge the low byte.
Phase follows SoleSolarPhase. Both alignment groups map to Aligning. The command
field records the launch request (decimal 19 for seeker or 94 for beam), zero
otherwise. Run `python -B tools/parity/native_solar_light.py` with the pinned X2 USA
image. Add `--compare-managed` to rerun the historical controls on matching sources.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
