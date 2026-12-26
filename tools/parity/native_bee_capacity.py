"""X1 Bee Blader wreck and occupied stage-object or camera-event pools."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_bee_capacity as bee


DEST = asm.ROOT / "docs/parity/native-bee-capacity"
EXTRA_DEFINITIONS = ("XSharp.Bosses.X1",)
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/X1SmallEffectSlots.cs", "XSharp/Engine/RNG.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/CameraEventSpawner.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs", "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharp.Bosses.X1/Assets/Enemies/BeeBlader.json", "XSharp.Bosses.X1/Assets/Enemies/BeeBladerDeck.json",
    "XSharp.Bosses.X1/BeeBlader.cs", "XSharp.Bosses.X1/BeeBladerMotion.cs", "XSharp.Bosses.X1/BeeBladerDeck.cs",
    "XSharp.Bosses.X1/BeeBladerRotor.cs", "XSharp.Bosses.X1/BeeBladerShot.cs",
    "XSharp.Bosses.X1/HighwayImpactDebris.cs", "XSharp.Bosses.X1/HighwayImpactDebrisMotion.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/PlayerArmFiringTests.cs", "XSharp.Tests/ArmorAirDashTests.cs",
    "XSharp.Tests/PlayerBusterChargeTests.cs", "XSharp.Tests/IntroBeeBladerTests.cs", bee.CSV,
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/native_layouts.py",
    "tools/parity/native_camera_preload.py", "tools/parity/native_object_programs.py",
    "tools/parity/test_x1_stage_admission.py", "tools/parity/test_x1_bank81_effects.py",
    "tools/parity/test_x1_bank82_successors.py", "tools/parity/test_x1_bank83_riders.py",
    "tools/parity/test_x1_bank83_weapons.py", "tools/parity/test_x1_bee_capacity.py",
    "tools/parity/native_bee_capacity.py",
)
CASES = tuple(f"bee_{clip}_{objects}_{events}" for clip, objects, events in bee.TRIALS)
FILTER = "FullyQualifiedName~ResearchBeeCapacity"
CS_NAME = "BeeCapacityResearch.cs"
MANAGED = bee.COLUMNS + ["freeObjects", "freeEvents"]
FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Bosses.X1;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class BeeCapacityResearch
{
    const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
    const BindingFlags Static = BindingFlags.NonPublic | BindingFlags.Static;
    static readonly Type Deck = typeof(BeeBlader).Assembly.GetType("XSharp.Bosses.X1.BeeBladerDeck")!;
    static readonly Type Host = typeof(LadderGapPhysicsTests);

    static T EngineField<T>(string name) =>
        (T)typeof(BaseEngine).GetField(name, Instance)!.GetValue(BaseEngine.Engine)!;

    static void Prepare(Type type)
    {
        var action = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), Instance, null, [type], null)!;
        typeof(PrecacheAction).GetProperty("Called")!.SetValue(action, true);
        EngineField<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = action;
        if (type == typeof(SnesObjectPoolController)) return;
        var data = (EnemyDefinition)type.GetField("Data", Static)!.GetValue(null)!;
        var sheet = (SpriteSheet)Activator.CreateInstance(Host.GetNestedType("Sheet", BindingFlags.NonPublic)!, true)!;
        EnemyDefinition.AddSequences(sheet, data);
        var sheets = EngineField<List<SpriteSheet>>("spriteSheets");
        EngineField<Dictionary<string, int>>("spriteSheetsByName")[data.Key] = sheets.Count;
        EngineField<Dictionary<string, int>>("precachedPalettesByName")[data.Key] = 0;
        sheets.Add(sheet);
    }

    static void Activate(Sprite actor)
    {
        typeof(Sprite).GetMethod("CreateResources", Instance)!.Invoke(actor, null);
        typeof(Entity).GetMethod("NotifySpawn", Instance)!.Invoke(actor, null);
        typeof(Entity).GetMethod("PostSpawn", Instance)!.Invoke(actor, null);
    }

    static void Think(Sprite actor, long frame)
    {
        typeof(Entity).GetProperty(nameof(Entity.FrameCounter))!.SetValue(actor, frame);
        actor.GetType().GetMethod("OnThink", Instance)!.Invoke(actor, null);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, 15, 0)]
    [InlineData(0, 16, 0)]
    [InlineData(0, 0, 15)]
    [InlineData(0, 0, 16)]
    [InlineData(1, 0, 0)]
    [InlineData(1, 15, 0)]
    [InlineData(1, 16, 0)]
    [InlineData(1, 0, 15)]
    [InlineData(1, 0, 16)]
    public void ResearchBeeCapacity(int clip, int objectUse, int eventUse)
    {
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("cameraConstraints", Instance)!.SetValue(engine, new List<Vector>());
        typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine,
            Activator.CreateInstance(typeof(RNG), Instance, null, [(ushort)1], null));
        var player = (Player)Host.GetMethod("PrepareEquippedX3Arms", Instance)!.Invoke(host, ["x1"])!;
        engine.EquipArmor(ArmorParts.Legs, null);
        engine.EquipArmor(ArmorParts.Arms, null);
        engine.UseOriginalObjectSlots = true;
        Assert.Same(player, engine.Player);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        Assert.True((bool)typeof(BeeBlader).GetProperty("UsesX1Timing", Static)!.GetValue(null)!);
        typeof(BaseEngine).GetField("precachedPalettes", Instance)!.SetValue(engine, new List<Palette> { null! });
        Prepare(typeof(BeeBlader));
        Prepare(Deck);
        Prepare(typeof(SnesObjectPoolController));
        var objects = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16).Pool;
        var get = typeof(SnesObjectPoolController).GetMethods(Static)
            .Single(m => m.Name == "GetOrCreate" && m.GetParameters().Length == 5);
        var events = ((SnesObjectPoolController)get.Invoke(null, [engine, 0x1D08, 16, 16, OriginalGame.X1])!).Pool;
        for (int i = 0; i < objectUse; ++i) Assert.True(objects.TryAllocate(2000+i, out _));
        for (int i = 0; i < eventUse; ++i) Assert.True(events.TryAllocate(3000+i, out _));
        Assert.Equal(16 - objectUse, objects.FreeCount);
        Assert.Equal(16 - eventUse, events.FreeCount);
        var ship = engine.Entities.Create<BeeBlader>().Target;
        ship.DeckCenterX = 2672 + clip * 640;
        ship.DeckSurfaceY = 368 + clip * 32;
        ship.LandingSurfaceY = 592;
        ship.Origin = (2804 + clip * 640, 320);
        ship.Spawn();
        Activate(ship);
        var motion = typeof(BeeBlader).GetProperty("Motion", Instance)!.GetValue(ship)!;
        FieldInfo Field(string k) => motion.GetType().GetField(k, Instance)!;
        void Set(string k, int v) => Field(k).SetValue(motion, v);
        int Get(string k) => Convert.ToInt32(Field(k).GetValue(motion));
        Set("X", clip == 0 ? 697536 : 860608);
        Set("Y", clip == 0 ? 81144 : 90648);
        Set("Upward", 64);
        Set("Health", 0);
        Set("Recoil", clip == 0 ? 16 : 13);
        Set("Step", 0);
        Field("Phase").SetValue(motion, Enum.ToObject(Field("Phase").FieldType, 14));
        int age = 0, birth = -1, slot = -1, removed = -1, landed = -1, settled = -1;
        ship.DeckBreak += _ => removed = age;
        ship.DeckLand += _ => landed = age;
        ship.WreckSettle += (_, _) => settled = age;
        var clock = typeof(Player).GetMethod("AlignX1LogicClock", Instance)!;
        var output = new List<int[]>();
        Sprite? deck = null;
        for (age = 1; age <= 190; ++age)
        {
            int parity = (age + (clip == 0 ? 1 : 0)) & 1;
            clock.Invoke(player, [(byte)(parity == 1 ? 1 : 2)]);
            if (deck is { Alive: true, MarkedToRemove: false })
                Think(deck, age - birth - 1);
            Think(ship, age);
            if (deck == null && engine.Entities.OfType<Sprite>().FirstOrDefault(e => e.GetType() == Deck) is {} found)
            {
                birth = age;
                deck = found;
                slot = objects.TryGetOwnedSlot(deck.Index, out var s) ? s.Address : 0;
                Activate(deck);
            }
            output.Add([age, Get("Phase"), Get("Step"), Get("X"), Get("Y"), Get("Upward"), Get("Recoil"),
                        birth, slot, removed, landed, settled, objects.FreeCount, events.FreeCount]);
            if (ship.MarkedToRemove || Get("Phase") == 0) break;
        }
        var directory = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(directory, $"bee_{clip}_{objectUse}_{eventUse}.json"),
                          JsonSerializer.Serialize(output));
    }
}
"""


def native():
    image = asm.load_game("X1")
    try:
        return {key: bee.bee_capacity(image, *trial)[0] for key, trial in zip(CASES, bee.TRIALS)}
    finally:
        bee._opening.cache_clear()


def _first(a, b, columns):
    for native_row, managed_row in zip(a, b):
        different = [key for i, key in enumerate(columns) if native_row[i] != managed_row[i]]
        if different:
            i = columns.index(different[0])
            return dict(age=native_row[0], fields=different, native=native_row[i], managed=managed_row[i])
    if len(a) != len(b):
        return dict(age=min(len(a), len(b)) + 1, fields=["visits"], native=len(a), managed=len(b))
    return None


def _summary(rows):
    bounce = next((r for r in rows if r[2] == 6), None)
    return dict(zip(bee.COLUMNS[7:], rows[-1][7:12])) | dict(
        bounce=bounce[0] if bounce else None, bounceY=bounce[4] >> 8 if bounce else None,
        retired=rows[-1][0] if rows[-1][1] == 0 else None, visits=len(rows))


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected Bee Blader scenarios")
    result = {}
    for key, (clip, objects, events) in zip(CASES, bee.TRIALS):
        a, b = samples[key], observations[key]
        for rows, columns in ((a, bee.COLUMNS), (b, MANAGED)):
            visits.require_visits(rows, len(rows), len(columns))
            if not rows or len(rows) > 190 or any(r[1] not in (0, 14) or r[2] not in (0, 2, 4, 6)
                                                 or r[6] < 0 or r[6] > 16 for r in rows):
                raise ValueError(f"Invalid Bee Blader control in {key}")
            if any(not r[1] for r in rows[:-1]):
                raise ValueError(f"Unexpected visit after release in {key}")
            for i in (7, 9, 10, 11):
                if any(r[i] != -1 and not 1 <= r[i] <= r[0] for r in rows):
                    raise ValueError(f"Impossible event time in {key}")
        if b[0][-2:] != [16 - objects, 16 - events] or any(not 0 <= x <= 16 for r in b for x in r[-2:]):
            raise ValueError(f"Unexpected pool sizes for {key}")
        if not a[-1][1] == 0 or a[-1][8] != (bee.ITEM + 48 * objects if objects < 16 else 0):
            raise ValueError(f"Incorrect native reservation for {key}")
        result[key] = dict(clip=clip, occupiedObjects=objects, occupiedEvents=events, native=_summary(a),
                           managed=_summary(b), firstDifference=_first(a, b, bee.COLUMNS),
                           firstBodyDifference=_first(a, b, bee.COLUMNS[:7]))
    return result


def _name(value):
    if value is None or value == -1:
        return "—"
    return str(value)


def _format(row):
    result = row["firstDifference"]
    if result is None:
        return "All checks agree"
    return f'{result["age"]} · {result["fields"][0]} ({result["native"]} / {result["managed"]})'


def _bounce(row):
    if row["bounce"] is None:
        return "—"
    return f'{row["bounce"]} at Y={row["bounceY"]}'


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    matched = [k for k in CASES if report[k]["firstDifference"] is None]
    total = sum(len(samples[k]) for k in matched)
    lines = []
    for k in CASES:
        r = report[k]
        a, b = r["native"], r["managed"]
        first_body = r["firstBodyDifference"]
        lines.append(f'| {r["clip"]} | {r["occupiedObjects"]} | {r["occupiedEvents"]} | {_format(r)} | '
                     f'{_name(first_body["age"] if first_body else None)} | {_bounce(a)} | {_bounce(b)} | '
                     f'{_name(a["retired"])} / {_name(b["retired"])} |')
    message = f"""# X1 highway wreck under pool pressure

{len(matched)} of {len(CASES)} complete trials agree across all {total} compared post-hit visits in those trials.
The first differing field and the release columns list native / managed values.
Ages count CPU updates from the lethal hit at age zero. A dash means no such event before the end of the trial.

| Clip | Occupied objects | Occupied events | First difference | First body difference | Native bounce | Managed bounce | Release |
| --- | --- | --- | --- | --- | --- | --- | --- |
{chr(10).join(lines)}

## Which decision changes the landing surface

In the [USA 1.0 routine](../native-code/x1/x1-event-1b.md), the body asks
for a 48-byte object at `$82:BB0A` after hitting the highway. With an empty
object pool or its first 15 records occupied the deck uses `$1628` or
`$18F8`. With all 16 records occupied, the next object sweep has no deck
to run. The opening at `$82:E623` never happens. The wreck bounces on the
old floor with center Y=352 or 384.

With all 16 camera events occupied, the deck still removes the road.
The queue call at `$82:E6AE` fails. Neither of the two visits which would
place the new surface at Y=592 can run. The wreck continues to Y=896.
The final request from `$82:BB6F` also fails. The empty and 15-occupied
controls run both edits, each twice on consecutive eligible passes.
The first writes are on the same visit that produced the requests.

Compare `BeeBlader.OnThink` setting its two-visit delay, the placement
of `TryReserveUntilDeath` in `BeeBladerDeck.Launch`, delivery of
`DeckLand` and `WreckSettle`, and `BeeBladerMotion.Fall` choosing the
configured landing surface. A failed slot request and a queued edit
can affect movement on different visits. The measurements cover the
two actor callbacks and the emitted signals. They do not follow the
managed level-output bindings into map rendering.

## Controls and ordering

- [test_x1_bee_capacity.py](../../../tools/parity/test_x1_bee_capacity.py) admits
  stage 00 rows 40 and 48 with the native strip scanner, applies the
  object metadata from selector four, and runs the descent in the original
  foreground. It then sets the body phase, step, position, vertical speed,
  remaining recoil and timer from the pre-hit
  [USA Rev 1 samples](../x1-intro/bee-blader.csv), frames 2297 and 579.
  A centered normal buster hits the one-HP actor through `$84:9B43`.
  The source records are controls from a different revision. All
  instruction fetches here use USA 1.0.
- For the unpressured CPU cases, 108 and 99 distinct logic-clock
  observations agree with the source in phase, step, position, speed,
  HP, recoil and both horizontal limits, including age zero. The two
  pre-hit rows and held frames are excluded from those counts.
- After contact both harnesses use alternating clocks 1 and 2 with
  the recorded parity. This isolates recoil and impact physics from
  optional wreck explosions. With an ascending clock starting on the
  first available hit, the independent control stops at the device
  boundary `$84:A46D`. No device response is supplied. The comparison
  excludes random draws, presentation, player damage and a movie replay.
- The CPU runs the object, actor, small-effect and event sweeps in that
  order, with the camera fixed at (2564 or 3204, 256). Player Y is
  controlled. Player X follows the source until it ends, then holds.
  Temporary busy records affect allocation only and never dispatch as
  actors. The [nine deck](../native-code/x1/x1-pool-f3cf-24.md) and
  [thirteen wreck](../native-code/x1/x1-pool-f3cf-25.md) fragments have
  separate first-motion and capacity tests.
- The .NET 9 host enables original slots and X1 timing, allocates the
  specified number of owners in the actual pools, and starts from
  the two verified post-hit states. It calls the real deck callback
  first, then the body callback with explicit ages. The deck begins
  work on the next visit. The launcher uses a device-free test host,
  placeholder sprite resources and the two original JSON definitions.
  The ten cases use fresh hosts. No assumption is made that the full
  pools occur on the recorded route.

## Reproduction

Run `python -B tools/parity/native_bee_capacity.py` with the pinned
X1 image configured. Add `--compare-managed` to rebuild the managed
trial in isolation. Add `--write` to that command only when updating
[comparison.json](comparison.json) and both tables together.

[native.csv](native.csv) uses a header. The headerless [managed.csv](managed.csv)
uses `case {" ".join(MANAGED)}`. Integer positions and upward speed
are measured in 1/256 pixel units. `birth` is the first deck allocation
or managed creation. `slot` is its address, zero for an attempted but
unowned record and -1 before that decision. `removed`, `landed` and
`settled` record the first native edit or the corresponding managed
signal. A timestamp of -1 means no event yet. Free counts are managed
diagnostics after the callbacks. The body comparison ends at recoil,
excluding the cumulative event fields.
"""
    files = visits.pack(("X1",), FILES, CASES, observations, report, message, hashes)
    files["native.csv"] = visits.table(["case", *bee.COLUMNS],
                                        ([key, *row] for key in CASES for row in samples[key]))
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
