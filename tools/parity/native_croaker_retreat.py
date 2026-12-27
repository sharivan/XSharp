"""Compare the Croaker Hopper retreat, weather RNG, small-pool budget and companion release."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_croaker_retreat as cpu


DEST = asm.ROOT / "docs/parity/native-croaker-retreat"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/CroakerHopper.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperCompanion.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperPose.cs",
         "XSharp.Enemies.X2/X2ActorCulling.cs", "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs", "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
         "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp/Engine/Entities/Entity.cs",
         "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/World/Layout.cs", "XSharp.Gameplay.X2/X2WeatherSelection.cs",
         "XSharp.Tests/X2CameraEnemyPoolTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X2CroakerHopperReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_croaker_hop.py", "tools/parity/test_x2_croaker_toss.py",
         "tools/parity/test_x2_croaker_retreat.py", "tools/parity/native_croaker_retreat.py")
TRIALS = {f"croaker-retreat-{n}": n for n in cpu.BUDGETS}
CASES = tuple(TRIALS)
CS_NAME = "X2CroakerRetreatResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2CroakerRetreat"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CroakerRetreatResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    [Theory]
    [InlineData(39)]
    [InlineData(1)]
    [InlineData(0)]
    public void ResearchX2CroakerRetreat(int budget)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        Call("PrepareX2CameraPool", true);
        Call("Floor");
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [5, 7], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((656, 884), false);
        for (int x = 640; x <= 656; x += 16)
            for (int y = 896; y <= 928; y += 16)
                world.ForegroundLayout.AddMap((x, y), (CollisionData)59);
        var data = (EnemyDefinition)Call("Prepare", typeof(CroakerHopper))!;
        var effectPool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var records = new byte[8192];
        records[0x1818] = 1;
        records[0x1822] = 25;
        for (int i = 1; i < 40 - budget; i++) records[0x1819+32*i] = 2;
        effectPool.ImportInitialState(records);
        Assert.Equal(budget, effectPool.FreeCount);
        var body = (CroakerHopper)ContentEnemyRegistration.Create(engine, data, 1, new Vector(656, 884));
        body.Condition = CroakerHopperCondition.Retreat;
        body.Spawn();
        void Finish(Sprite actor)
        {
            typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(actor, null);
            Call("FinishSpawn", actor);
        }
        Finish(body);
        Sprite? child = null;
        int draws = 0, commands = 0;
        engine.RNG.UpdateSeed(0x0D37);
        engine.RNG.Advanced += (_, _) => draws++;
        engine.NativeSoundRequested += r => { if (r.Command == 0x23) commands++; };
        int Weather()
        {
            Assert.True(X2WeatherSelection.TrySelect(695, 854, engine.RNG.NextValue, out byte c, out byte region));
            Assert.Equal(6, (int)region);
            return c;
        }
        for (int i = 0; i < 20; i++) Weather();
        Assert.Equal(0x4E0F, (int)engine.RNG.Value);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var remaining = typeof(CroakerHopper).GetField("remaining", Hidden)!;
        var advance = typeof(BaseEngine).GetMethod("AdvanceEntityControllers", Hidden)!;
        var before = typeof(Entity).GetMethod("PreThink", Hidden)!;
        var after = typeof(Entity).GetMethod("PostThink", Hidden)!;
        static int Raw(FixedSingle f) => (int)(f.RawValue >> 8);
        static bool Live(Sprite? actor) => actor is { Alive: true, MarkedToRemove: false };
        var rows = new List<int[]>();
        for (int t = 20; t <= 216; t++)
        {
            clock.SetValue(engine, (long)t);
            draws = commands = 0;
            if (t > 20)
            {
                if (Live(body)) before.Invoke(body, null);
                if (Live(child)) before.Invoke(child, null);
                advance.Invoke(engine, [false]);
                if (Live(body)) after.Invoke(body, null);
                if (Live(child)) after.Invoke(child, null);
                if (t == 21)
                {
                    child = engine.Entities.OfType<Sprite>().Single(s => s.GetType().Name == "CroakerHopperCompanion");
                    Finish(child);
                    var alive = (IEnumerable<Entity>)typeof(BaseEngine).GetField("aliveEntities", Hidden)!
                        .GetValue(engine)!;
                    Assert.Equal(new Entity[] { body, child },
                        alive.Where(e => e == body || e == child).OrderBy(e => e.ControllerPriority).ToArray());
                }
                if (t is >= 22 and <= 202)
                {
                    Assert.Equal(t-20, body.FrameCounter);
                    Assert.Equal(t-21, child!.FrameCounter);
                }
            }
            int candidate = Weather();
            bool linked = Live(child);
            bool orphan = linked && (bool)child!.GetType().GetProperty("Orphaned", Hidden)!.GetValue(child)!;
            rows.Add([t, Live(body) ? 1 : 0, (int)remaining.GetValue(body)!, linked ? 1 : 0,
                linked && child!.CheckTouchingEntities ? 1 : 0, orphan ? 1 : 0,
                linked ? Raw(child!.Origin.X) : -1, linked ? Raw(child!.Origin.Y) : -1,
                linked ? Raw(child!.Velocity.Y) : -1, engine.RNG.Value, draws, candidate,
                effectPool.FreeCount, commands]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"croaker-retreat-{budget}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    samples, _ = cpu.retreat_samples(asm.load_game("X2"))
    return {key: samples[budget] for key, budget in TRIALS.items()}


def _measure(rows):
    for r in visits.require_visits(rows, 197, len(cpu.FIELDS), first=20):
        if (r[2] not in range(181) or any(r[i] not in (0, 1) for i in (1, 3, 4, 5))
                or r[9] not in range(65536) or r[10] < 0 or r[11] not in range(256)
                or r[12] not in range(41) or r[13] < 0):
            raise ValueError(f"Invalid status on {r[0]}")
        if r[3]:
            if min(r[6:8]) < 0 or max(r[6:8]) >= 1 << 24 or r[8] not in range(-32768, 32768):
                raise ValueError(f"Invalid child coordinates on {r[0]}")
        elif r[4:9] != [0, 0, -1, -1, -1]:
            raise ValueError(f"Inactive child has live fields on {r[0]}")
    return dict(firstContact=next((r[0] for r in rows if r[4]), None),
                firstOrphan=next((r[0] for r in rows if r[5]), None),
                lastChild=next((r[0] for r in reversed(rows) if r[3]), None),
                departureRolls=sum(r[10]-1 for r in rows), finalSeed=rows[-1][9],
                requests=[r[0] for r in rows if r[13]], minFree=min(r[12] for r in rows))


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete retreat budgets")
    report = {}
    for key in CASES:
        a, b = samples[key], measured[key]
        left, right = _measure(a), _measure(b)
        first, totals = {}, {}
        for row, host in zip(a, b, strict=True):
            for name, x, y in zip(cpu.FIELDS, row, host, strict=True):
                if x != y:
                    first.setdefault(name, dict(tick=row[0], cpu=x, managed=y))
                    totals[name] = totals.get(name, 0) + 1
        report[key] = dict(cpu=left, managed=right, differingFields=totals, firstDifference=first)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for key, capacity in TRIALS.items():
        a, b = report[key]["cpu"], report[key]["managed"]
        table.append(f"| {capacity} | {a['departureRolls']} / {b['departureRolls']} | "
                     f"`{a['finalSeed']:04X}` / `{b['finalSeed']:04X}` | "
                     f"{a['minFree']} / {b['minFree']} | {a['firstContact']} / {b['firstContact']} | "
                     f"{a['firstOrphan']} / {b['firstOrphan']} | {a['lastChild']} / {b['lastChild']} |")
    text = f"""# X2 Croaker Hopper retreat

The body starts its 180-update countdown on tick 23 and finishes on 203 in both runs.
**The companion falls one tick earlier in the managed controller.** At 203 it has
already moved down 1/4 pixel. In the ROM the owner still holds the link until 204.
The particle requests also change the RNG sequence before weather selection.

The table uses CPU / managed order. Slots are free small effects out of 40.
The final seed is measured after weather selection on tick 216. Extra calls exclude
the shared one per tick. The contact column records eligibility, independently of
whether a collision or damage actually follows.

| Free at entry | Extra RNG calls | Final seed | Minimum free | First contact gate | First fall | Last active child |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(table)}

## Release and collision

- The [weather route](../native-croaker-weather/README.md) starts the stage 02 weather
  marker and switch at tick zero. The CPU uses the reset store at $00:809F..80A4,
  target (695,854), a Buster request on tick 2 and the second mobile marker at (656,884)
  on 20. Weather changes to 0 after child allocation on 21. Decision 22 clears +$3C on the
  child, allowing its own $07:AC3D collision call. The owner selects the combined box on 23.
- The fixture supplies Retreat and runs the actual AdvanceEntityControllers pass in body,
  child order. It mirrors the local stage floor at Y=896 and calls X2WeatherSelection
  once after every pass. The companion starts hidden and CheckTouchingEntities stays
  false through 202. Detach enables it on 203. The CPU shows a separate contact gate
  through 213. These observations leave real collision outcomes open.
- The ROM queues owner phase 4 on 203, still checks collisions and sends command 4
  when freeing the body on 204. The falling companion reaches Y=897.75 after ten steps.
  The next terrain sample selects retirement. The CPU requests command $23 again
  on 215, then clears the record on 216. With the same floor the host reaches
  Y=897.75 on 212 and marks the child for removal on 213.

## Small-pool pressure

The [owner](../native-code/x2/x2-actor-croaker-hopper.md) attempts a particle every eight
logic counts from 24 through 200. Slot $1818 already belongs to weather. The constrained
cases reserve inactive slots with nonzero high header bytes. With one free record only
$1CF8 is available. The first particle initializes on tick 24, moves up one pixel per pass
on 25 through 48 and retires on 49. With room for four concurrent particles the allocator
can satisfy all 23 requests. One free record permits ticks 24, 56, 88, 120, 152 and 184.
The [effect branch](../native-code/x2/x2-shared-03909e.md) shares its reader with other
actors. The launch speed here is $0100.

On tick 24 the initial RNG word is $C8C3. Success produces $5A1D then $0E2B for the
particle at (661,879) before weather reaches $2A55. Failure leaves the first draw to
weather, yielding $5A1D. Candidate 2 agrees throughout this region despite the different
seeds. With a full pool the RNG words agree on all 197 measured ticks.
The managed run uses the actual bounded small-object pool. No particle allocation
or extra RNG draw appears in the measured controller path.

## Reproduction

Each [managed record](managed.csv) has a case ID and {", ".join(cpu.FIELDS)}.
The child coordinates and vertical velocity use 1/256 pixel, positive down.
Inactive child values are −1. The commands column counts requests for $23.
Run `python -B tools/parity/native_croaker_retreat.py` with the pinned X2 USA image.
Add `--compare-managed` for fresh managed results. This controlled comparison excludes
the full player route, host switch queue, visual composition and audio output.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
