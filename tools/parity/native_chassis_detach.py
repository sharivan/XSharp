"""Compare X2 Pararoid S-38 armor destruction, pending release and the first free body update."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_pararoid_release as cpu


DEST = asm.ROOT / "docs/parity/native-chassis-detach"
FILES = (
    "XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs",
    "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs",
    "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs",
    "XSharp.Enemies.X2/Enemies/Functional/PararoidS38JunkMotion.cs",
    "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Free.cs",
    "XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/EntityFactory.cs", "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/RNG.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/Fixtures/Enemies/pararoid-s38-junk.csv", "tests/XSharp.LevelSmoke/PararoidS38Smoke.cs",
    "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank04_pararoid.py",
    "tools/parity/test_x2_pararoid_release.py", "tools/parity/native_chassis_detach.py",
)
CASES = tuple(f"chassis-{action}-{hp}" for action, hp in cpu.SCENARIOS)
CS_NAME = "ChassisDetachResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2ChassisDetach"
NATIVE = ("t seed draw action hp bodyHP bodyAction bodyY armor display chassis age signal chassisY "
          "gate request release fall contact effect step clear shot").split()
MANAGED = "t seed draw action hp remaining detached invincible bodyHP free junkRemoved".split()
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using XSharp.Enemies.X2;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ChassisDetachResearch
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [Theory]
    [InlineData(4, 10)]
    [InlineData(6, 10)]
    [InlineData(14, 10)]
    [InlineData(14, 11)]
    public void ResearchX2ChassisDetach(int phase, int hp)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        void Prepare(string name, params object[] parameters) =>
            typeof(CommonEnemyIntegrationTests).GetMethod(name, Private)!.Invoke(host, parameters);
        Prepare("PrepareEventSpawning");
        Prepare("Prepare", typeof(PararoidS38));
        Prepare("PrepareEnemyExplosion");
        var clock = typeof(BaseEngine).GetProperty("FrameCounter")!;
        clock.SetValue(engine, 190L);
        var body = engine.Entities.Create<PararoidS38>().Target;
        typeof(Entity).GetProperty("Alive")!.SetValue(body, true);
        body.Origin = (3024, 406);
        body.Health = 36;
        typeof(Sprite).GetMethod("CreateResources", Private)!.Invoke(body, null);
        var junkType = typeof(PararoidS38).Assembly.GetType("XSharp.Enemies.X2.PararoidS38Junk", true)!;
        var junk = engine.Entities.Create(junkType, null).Target;
        junkType.GetMethod("Initialize", Private | BindingFlags.DeclaredOnly)!.Invoke(junk, [body, new Vector(3024, 406.5), true]);
        junk.Spawn();
        Prepare("FinishSpawn", junk);
        var motion = junkType.GetProperty("Motion", Private)!.GetValue(junk)!;
        var fight = motion.GetType().GetField("phase", Private)!;
        fight.SetValue(motion, Enum.ToObject(fight.FieldType, 6));
        ushort seed = (ushort)(phase == 4 ? 301 : phase == 6 ? 305 : 308);
        engine.RNG.UpdateSeed(seed);
        void Step(byte tick) => motion.GetType().GetMethod("Advance", Private)!.Invoke(motion,
            [2890, 256, tick, new Func<ushort>(engine.RNG.NextValue),
            new Func<Vector, CollisionData>(_ => throw new InvalidOperationException("Unexpected terrain probe")),
            new Func<bool>(() => throw new InvalidOperationException("Unexpected projectile")), 64]);
        Step(190);
        int selected = (int)motion.GetType().GetProperty("NativeAction", Private)!.GetValue(motion)!;
        Assert.Equal(phase, selected);
        int draw = engine.RNG.Value;
        typeof(PararoidS38).GetMethod("EnableCombat", Private)!.Invoke(body, null);
        var armor = (Sprite)typeof(PararoidS38).GetProperty("Armor", Private)!.GetValue(body)!;
        Prepare("FinishSpawn", armor);
        Assert.True(armor.Alive && body.Invincible);
        Assert.Equal(30, armor.Health.Floor());
        var advance = armor.GetType().GetMethod("Advance", Private)!;
        var detached = armor.GetType().GetProperty("Detached", Private)!;
        var remaining = armor.GetType().GetField("detachmentRemaining", Private)!;
        var free = typeof(PararoidS38).GetProperty("Free", Private)!;
        clock.SetValue(engine, 191L);
        Step(191);
        armor.Health = hp;
        armor.Health -= 10;
        var rows = new List<int[]>();
        for (int t = 0; t <= 285; t++)
        {
            clock.SetValue(engine, (long)(191 + t));
            advance.Invoke(armor, null);
            rows.Add([t, seed, draw, selected, armor.Health.Floor(), (int)remaining.GetValue(armor)!,
                      (bool)detached.GetValue(armor)! ? 1 : 0, body.Invincible ? 1 : 0,
                      body.Health.Floor(), free.GetValue(body) != null ? 1 : 0, junk.MarkedToRemove ? 1 : 0]);
        }
        string root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"chassis-{phase}-{hp}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    image = asm.load_game("X2")
    return {f"chassis-{action}-{hp}": cpu.release_samples(image, action, hp) for action, hp in cpu.SCENARIOS}


def first(rows, key):
    return next((r["t"] for r in rows if r[key]), None)


def analyze(samples, measured):
    if set(samples) != set(CASES) or set(measured) != set(CASES):
        raise ValueError("Expected four chassis comparison cases")
    outcomes = {}
    for key in CASES:
        action, health = map(int, key.split("-")[1:])
        left = samples[key]
        if any(set(r) != set(NATIVE) for r in left):
            raise ValueError("Wrong CPU fields")
        visits.require_visits([list(r[k] for k in NATIVE) for r in left], 286, len(NATIVE), first=0)
        managed = visits.require_visits(measured[key], 286, len(MANAGED), first=0)
        right = [dict(zip(MANAGED, r, strict=True)) for r in managed]
        before = cpu.SEEDS[action]
        after = left[0]["draw"]
        for a, b in zip(left, right, strict=True):
            if any((r["seed"], r["draw"], r["action"]) != (before, after, action) for r in (a, b)):
                raise ValueError("Mismatched decision input, RNG or action")
            if any(b[f] not in (0, 1) for f in ("detached", "invincible", "free", "junkRemoved")):
                raise ValueError("Non-boolean controller state")
            if b["remaining"] < 0 or not 0 <= b["hp"] <= health or b["bodyHP"] < 0:
                raise ValueError("Invalid timer or health")
        # Treat the native service entry as a transition, not a level signal.
        if sum(r["release"] for r in left) > 1:
            raise ValueError("More than one body release in a single hit window")
        release = first(left, "release")
        mismatch = [r["t"] for r in right if r["free"] != int(release is not None and r["t"] >= release)]
        outcomes[key] = dict(
            action=action, initialHP=health, seed=before, draw=after, samples=len(left),
            cpuGate=first(left, "gate"), cpuFall=first(left, "fall"), cpuRequest=first(left, "request"),
            cpuRelease=release, managedRelease=first(right, "free"), managedDetached=first(right, "detached"),
            managedRemoval=first(right, "junkRemoved"),
            managedVulnerable=next((r["t"] for r in right if not r["invincible"]), None),
            differentHandoffVisits=len(mismatch), firstHandoffDifference=mismatch[0] if mismatch else None,
            lastHandoffDifference=mismatch[-1] if mismatch else None,
            differentHealthVisits=sum((a["hp"], a["bodyHP"]) != (b["hp"], b["bodyHP"])
                                      for a, b in zip(left, right, strict=True)),
        )
    return outcomes


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    lines = []
    for r in report.values():
        cells = [r[k] for k in ("action", "initialHP", "seed", "draw", "cpuGate", "cpuRequest",
                                "cpuRelease", "managedRelease", "differentHandoffVisits")]
        lines.append("| " + " | ".join("—" if n is None else str(n) for n in cells) + " |")
    text = f"""# X2 Pararoid S-38 armor release

[Armor receiver](../native-code/x2/x2-shared-0489e9.md) ·
[Chassis fall](../native-code/x2/x2-shared-048994.md) ·
[Body handoff](../native-code/x2/x2-shared-01c918.md) ·
[CPU fixture](../../../tools/parity/test_x2_pararoid_release.py) ·
[Comparison fixture](../../../tools/parity/native_chassis_detach.py)

In the historical engine the armor starts one countdown at the lethal hit.
In the X2 USA CPU path the hit posts a request to the linked chassis.
Its current action controls when it accepts that request. The table counts
enemy passes from the hit at **t0**. The handoff is the first $01:C918
body visit in the CPU run and the first available free controller in C#.

| Action | Armor HP | Seed | Draw | CPU accepts | CPU posts $0E | CPU handoff | C# handoff | Visits in different modes |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(lines)}

Actions 4, 6 and 14 are the short jump, long jump and wait respectively.
The values are decimal. A dash means that the event did not occur in the
286 visits measured. The one-HP survivor after the same debit is a control.
Health agreement alone cannot establish that the free controller starts
at the correct time.

## Conditions and order

- Start at the first arena's first fighting position in
  [the chassis fixture](../../../XSharp.Tests/Fixtures/Enemies/pararoid-s38-junk.csv),
  row 2799. Hold camera (2816,256), player (2890,432), integer body
  (3024,406) and initial chassis (3024,406 + 128/256). The CPU fixture
  uses the original stage terrain, initializes nine children through the
  two chassis calls and stages the selected body fields. It changes the
  seed immediately before the decision on logic tick 190. Both runs use
  the real decision functions and verify the resulting draw and action.
- At tick 191, t0, supply a single ID $02 weapon at (2996,406) in $10D8
  with descriptor $06:B5EA and remove it before t1. The enemy scan
  visits body $0D18, chassis $0D58 and armor $0E58 in that order, with
  other parts interleaved. The CPU uses its actual receiver. It removes
  ten HP and sets bit 0 in the chassis only on lethal contact. The
  subsequent controller needs bit 1 on the same pass to accept it.
- From the accepting pass G, locomotion gives way to the staged part
  requests at G+1, G+60 and G+90. A half-pixel fall starts at G+91.
  The chassis posts $0E to the body at G+130 after its earlier turn.
  The next enemy pass reaches $01:C918 at G+131. The chassis slot
  persists until G+258, the armor until G+259. The longer CPU regression
  checks those trailing events separately where they exceed t285.
- The managed fixture uses the in-memory test host, calls EnableCombat,
  selects the same action in PararoidS38JunkMotion and checks its first
  step. It applies the measured ten-point debit through Sprite.Health,
  so zero invokes the real OnBreak. It advances the armor alone through
  t285. It observes Detached, body invincibility, linked chassis removal
  and creation of PararoidS38Free. It does not simulate managed projectile
  collision, terrain, the rest of the jump or the full engine frame.

## Handoff to engine work

[PararoidS38Armor](../../../XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs)
sets 225 once and suppresses decrement on the destruction frame.
[The level smoke check](../../../tests/XSharp.LevelSmoke/PararoidS38Smoke.cs)
expects this count in its own scenario. Keep its input conditions separate.
For a general controller, preserve the destruction latch until the chassis
accepts it. Keep the body handoff, chassis retirement and center-slot
retirement as distinct events. Validate the action history before changing
any single expected count. These controlled tests do not establish a full
room replay, pixel visibility or equivalence across X1 and X3.

## Reproduction

Run `python -B tools/parity/native_chassis_detach.py` with the pinned X2 USA
image selected by `XSHARP_TEST_ROM_X2`. This replays the CPU against the
recorded .NET observations. Add `--compare-managed` to execute a new .NET
fixture in an isolated build. The [receipt](comparison.json) stores hashes
of the inputs to the historical recording. [Native samples](native.csv)
include the header words, chassis Y in 1/256 pixels and the one-visit
event flags. The [managed samples](managed.csv) have no header and use
`case {" ".join(MANAGED)}` in that order.
"""
    docs = visits.pack(["X2"], FILES, CASES, measured, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE],
                                      ([key, *(r[k] for k in NATIVE)] for key in CASES for r in samples[key]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
