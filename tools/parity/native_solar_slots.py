"""Compare two X2 Sole Solar plants competing for effect and projectile slots."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_solar_slots as cpu


DEST = asm.ROOT / "docs/parity/native-solar-slots"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SoleSolarSeeker.cs",
         "XSharp.Enemies.Common/ContentEnemy.cs", "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp.Enemies.X2/X2ActorDispatcher.cs",
         "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs", "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
         "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/BaseEngine.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X2CameraEnemyPoolTests.cs",
         "XSharp.Tests/X2SoleSolarReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_solar_light.py", "tools/parity/test_x2_solar_slots.py",
         "tools/parity/native_solar_slots.py")
TRIALS = {f"solar-slots-{e}-{s}-{r}": (e, s, r) for e, s, r in cpu.TRIALS}
CASES = tuple(TRIALS)
CS_NAME = "X2SolarSlotsResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SolarSlots"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SolarSlotsResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public static IEnumerable<object[]> Scenarios()
    {
        yield return [39, 7, 0];
        foreach (int n in new[] { 0, 1, 2, 3 })
            yield return [n, 7, 0];
        yield return [3, 7, 1];
        for (int n = 0; n <= 4; n++)
            yield return [4, n, 0];
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2SolarSlots(int effects, int shots, int reverse)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        Call("PrepareX2CameraPool", true);
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [8, 8], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((968, 884), false);
        var data = (EnemyDefinition)Call("Prepare", typeof(SoleSolar))!;
        ((Sprite)Call("Target")!).Origin = (968, 824);
        var dispatcher = (X2ActorDispatcher)typeof(X2EnemyFactories)
            .GetMethod("EnsureDispatcher", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [engine])!;
        typeof(Entity).GetMethod("NotifySpawn", Hidden)!.Invoke(dispatcher, null);
        typeof(Entity).GetMethod("PostSpawn", Hidden)!.Invoke(dispatcher, null);
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        ram[0x1818] = ram[0x1318] = 1;
        ram[0x1819] = 2;
        ram[0x1822] = ram[0x1322] = 25;
        for (int i = 1; i < 40-effects; i++) ram[0x1819+32*i] = 2;
        for (int i = 1; i < 8-shots; i++) ram[0x1319+64*i] = 2;
        small.ImportInitialState(ram);
        dispatcher.ImportInitialEnemyPool(ram);
        var bullets = (ContentObjectSlotPool)typeof(X2ActorDispatcher).GetField("projectileSlots", Hidden)!
            .GetValue(dispatcher)!;
        Assert.Equal(effects, small.FreeCount);
        Assert.Equal(shots, bullets.FreeCount);
        SoleSolar Plant(bool homing)
        {
            var body = (SoleSolar)ContentEnemyRegistration.Create(engine, data, (ushort)(homing ? 2 : 0),
                homing ? new Vector(904, 952) : new Vector(1032, 904));
            body.Spawn();
            typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(body, null);
            Call("FinishSpawn", body);
            return body;
        }
        var first = Plant(reverse == 0);
        var second = Plant(reverse != 0);
        var tick = type.GetMethod("StepSoleSolar", BindingFlags.Static | BindingFlags.NonPublic)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var commands = new List<int>();
        engine.NativeSoundRequested += r => commands.Add(r.Command);
        int Step(SoleSolar body, int t)
        {
            commands.Clear();
            body.Light = t <= 21 ? SoleSolarLight.Partial : SoleSolarLight.Bright;
            tick.Invoke(null, [body, 1]);
            Assert.Equal(t, body.ControllerAge);
            return commands.SingleOrDefault();
        }
        var rows = new List<int[]>();
        int end = effects < 2 ? 3 : effects == 2 ? 145 : 256;
        for (int t = 1; t <= end; t++)
        {
            clock.SetValue(engine, (long)t);
            int a = Step(first, t), b = Step(second, t);
            rows.Add([t, (int)first.Phase, (int)second.Phase, first.CurrentAnimation.CurrentFrame,
                second.CurrentAnimation.CurrentFrame, a, b, small.FreeCount, bullets.FreeCount,
                engine.Entities.Count(e => e.GetType().Name == "SoleSolarSeeker"),
                engine.Entities.OfType<EnemyShot>().Count()]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"solar-slots-{effects}-{shots}-{reverse}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    samples = cpu.solar_slots_samples(asm.load_game("X2"))
    return {key: samples[trial] for key, trial in TRIALS.items()}


def _timeline(rows, trial):
    effects, shots, reverse = trial
    primary = 5 if reverse else 6
    for r in visits.require_visits(rows, cpu.window(effects), len(cpu.FIELDS)):
        if (r[1] not in range(16) or r[2] not in range(16) or r[3] not in range(17)
                or r[4] not in range(17) or r[primary] not in (0, 94) or r[11-primary] not in (0, 19)
                or r[7] not in range(effects+1) or r[8] not in range(shots+1)
                or r[9] not in range(4) or r[10] not in (0, 1)):
            raise ValueError(f"Invalid phase, frame, command or pool at visit {r[0]}")
    return dict(beams=[r[0] for r in rows if r[primary]], seekers=[r[0] for r in rows if r[11-primary]],
                charge=[next((r[0] for r in rows if r[i] == 5), None) for i in (1, 2)],
                minimumFree=[min(r[i] for r in rows) for i in (7, 8)])


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete slot trials")
    report = {}
    for key, trial in TRIALS.items():
        a, b = samples[key], measured[key]
        left, right = _timeline(a, trial), _timeline(b, trial)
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

    def launches(row):
        requests = [(t, "B") for t in row["beams"]] + [(t, "S") for t in row["seekers"]]
        return ", ".join(f"{kind}{t}" for t, kind in sorted(requests)) or "—"

    table = []
    for key, (e, s, reverse) in TRIALS.items():
        item = report[key]
        first = item["firstDifference"]
        diff = min((first[k]["visit"] for k in ("first", "second") if k in first), default="—")
        order = "B, S" if reverse else "S, B"
        table.append(f"| {e} | {s} | {order} | {cpu.window(e)} | {diff} | "
                     f"{launches(item['cpu'])} | {launches(item['managed'])} |")
    text = f"""# X2 Sole Solar sharing two object pools

**Three free effect slots delay the second plant by 43 visits.** Each plant
needs a stem, leaving just one charging effect. The first plant frees it on
visit 185. The second claims it immediately. Reversing the actor order moves
the delay from the beam to the first seeker.

## Which launches survive

B denotes a beam and S a seeker. The number after each letter is the visit
that requests the launch. A dash means no launch or no phase difference during
the indicated window. Counts are free slots **before** either stem is claimed.

| Effects | Shots | Order | Visits | First phase difference | CPU | XSharp |
| ---: | ---: | --- | ---: | ---: | --- | --- |
{chr(10).join(table)}

The unpressured case agrees on both phase and frame sequences and every
request. With zero effects the native pair retries initialization. With one
only the first stem fits. With two both reach Open, then retry charging on
each visit from 142. With three the second retries through 184. Its saved
light and facing are refreshed before each attempt. The extra CPU control
changes light to 1 and player X to 1100 on visit 185. The first charge reaches
255 instead of wrapping, and the second can only start on 186, facing right.

The projectile check happens at the launch marker. No free slot for the
beam still advances the body to Recovering. A failed seeker reservation forces
the budget to one and the next end marker closes the burst. The separate
five-child guard precedes the marker check. A CPU control holds shots after
252, retires one beam explicitly after 377 and still takes the guard on 378
with one free slot. This establishes priority under held occupancy. Whether
five seekers from one plant coexist during regular play remains open.

## Scope of the measurement

The [actor study](../native-code/x2/x2-actor-sole-solar.md) identifies two
stage 02 placements at (904,952) and (1032,904). Visit 0 admits the pair
together, the weather owner and its companion. The stationary player is
(968,824), with camera center (968,884). Simultaneous admission and additional
busy headers are test inputs. A nonzero high byte occupies the allocator's
word while leaving the low activity byte clear.

The CPU advances player weapons, projectiles, actors and small objects for
the unpressured case and the three-effect S, B case. Other trials advance
the actors alone with the same light 1 through visit 21 and 0 thereafter.
StepSoleSolar visits the bodies in the indicated order under that light
and imports the same busy headers into the two X2 pools. The host leaves
these pools unchanged. SoleSolar.HasSpace uses the global entity count,
so both bodies can reach Charging on 142 even with two free effects and
can request all four launches with zero free projectile slots.

The [recording](managed.csv) contains the case name followed by
{", ".join(cpu.FIELDS)}. A and B in column names denote the first and
second actors. Commands are decimal 94 for beam and 19 for seeker, or zero.
The fixture counts created shots without stepping them. A seeker retires
on visit 255 in the three-effect S, B CPU trial. Do not use the later count
difference as a host lifetime measurement.

Run `python -B tools/parity/native_solar_slots.py` with the pinned X2 USA
image. Use `--compare-managed` on matching sources to rerun the fixture.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
