"""Check real X1 stage 09 encounter admission independently of the capsule CPU timeline."""
from copy import deepcopy
import json
import sys
from zipfile import ZipFile

import annotated_routines as asm
import native_placements as placements
import native_visit_reports as visits
import test_x1_capsule_release as capsule
from test_x1_bank83_riders import ACTOR, SMALL, visit


DEST = asm.ROOT / "docs/parity/native-capsule-admission"
LEVEL = placements.LEVELS / "X1" / "09.xlevel"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs", "XSharp/Engine/IO/LevelEntityLoader.cs",
    "XSharp/Engine/StageProgress.cs", "XSharp/Engine/Graphics/PrecacheAction.cs", "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs", "XSharp/Engine/Entities/CameraEventSpawner.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp/Engine/Levels/CameraEventScanner.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Vile/Vile.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Vile/RideArmorVile.cs",
    "XSharp/Engine/Entities/Objects/PrisionCapsule.cs",
    "XSharp.Enemies.X1/Enemies/Functional/BallDeVoux.cs", "XSharp.Enemies.X1/Roster.cs",
    "XSharp.Enemies.X1/Module.cs", "XSharp.Bosses.X1/Module.cs", "XSharp.Objects.X1/Module.cs",
    "XSharp.LevelSandbox/SandboxContent.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/LevelPackageTests.cs",
    "tools/parity/native_capsule_admission.py", "tools/parity/native_placements.py",
    "tools/parity/native_camera_preload.py", "tools/parity/native_object_programs.py",
    "tools/parity/test_x1_capsule_release.py", "tools/parity/test_x1_stage_admission.py",
    "tools/parity/test_x1_anglerge.py", "tools/parity/test_x1_bank83_riders.py",
    "tools/parity/test_x1_bank81_effects.py", "tools/parity/test_x1_armor_handoff.py",
    "tools/parity/test_x1_boss_victory.py", "tools/parity/native_probe.py",
)
# Address, type-3 selector, parameter, X, Y, controller entry.
MARKERS = {
    32: (0x859DE1, 0x27, 0x80, 2130, 1728, 0x82D1DE),
    45: (0x859E43, 0x66, 6, 2432, 1424, 0x88D1B1),
    48: (0x859E5B, 0x67, 0, 2864, 1422, 0x83E7E1),
    49: (0x859E63, 0x64, 0, 2911, 1419, 0x87ED8D),
    54: (0x859E89, 0x64, 0, 3215, 1419, 0x87ED8D),
}
ORDER = (45, 48, 49, 54)
BUSY = (0, 14, 15)
INDIVIDUAL = {f"capsule09_{i}_{busy}": (i, busy) for i in MARKERS for busy in BUSY}
COMBINED = {"capsule09_-1_-1": ORDER, "capsule09_-2_-1": ORDER[::-1]}
CASES = (*INDIVIDUAL, *COMBINED)
FILTER = "FullyQualifiedName~ResearchCapsuleAdmission"
CS_NAME = "CapsuleAdmissionResearch.cs"
NATIVE = "index id subtype x y source checkpoint handler active phase action actorX actorY descriptor child childSlot busy slot left top".split()
MANAGED = ("index id subtype x y enabled registered created recognized matches type alive near column respawn "
           "boss selected direct registry actor busy eligible observers spawning address free left top").split()
NAMES = {0: "None", 0x27: "BallDeVoux", 0x64: "PrisionCapsule", 0x66: "Vile", 0x67: "RideArmorVile", -1: "Other"}
FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Vile;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class CapsuleAdmissionResearch
{
    [Theory]
    [InlineData(32, 0)]
    [InlineData(32, 14)]
    [InlineData(32, 15)]
    [InlineData(45, 0)]
    [InlineData(45, 14)]
    [InlineData(45, 15)]
    [InlineData(48, 0)]
    [InlineData(48, 14)]
    [InlineData(48, 15)]
    [InlineData(49, 0)]
    [InlineData(49, 14)]
    [InlineData(49, 15)]
    [InlineData(54, 0)]
    [InlineData(54, 14)]
    [InlineData(54, 15)]
    [InlineData(-1, -1)]
    [InlineData(-2, -1)]
    public void ResearchCapsuleAdmission(int selector, int busy)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags helpers = BindingFlags.NonPublic | BindingFlags.Static;
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("cameraConstraints", hidden)!.SetValue(engine, new List<Vector>());
        typeof(CommonEnemyIntegrationTests).GetMethod("PrepareEventSpawning", hidden)!.Invoke(host, null);
        engine.UseOriginalObjectSlots = true;
        var sandbox = typeof(CommonEnemyIntegrationTests).Assembly.GetType("XSharp.LevelSandbox.SandboxContent")!;
        var modules = (IGameContentModule[])sandbox.GetMethod("CreateModules", helpers)!
            .Invoke(null, [false, false, false])!;
        foreach (var module in modules) engine.Content.RegisterModule(module);
        typeof(CommonEnemyIntegrationTests).GetMethod("Prepare", hidden, [typeof(Type)])!
            .Invoke(host, [typeof(BallDeVoux)]);

        // The test host has no audio or graphics devices. Mark resource
        // preparation complete for these three types, leaving registration,
        // construction and all metadata assignments to the original code.
        var cache = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", hidden)!
            .GetValue(engine)!;
        foreach (var type in new[] { typeof(Vile), typeof(RideArmorVile), typeof(BossHealthHUD) })
        {
            var action = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), hidden, null, [type], null)!;
            typeof(PrecacheAction).GetProperty(nameof(PrecacheAction.Called))!.SetValue(action, true);
            cache[type.AssemblyQualifiedName!] = action;
        }
        // The selector is a test key, never a field of the level.
        (int index, ushort id, ushort subtype, int x, int y)[] source =
            [(32, 0x27, 128, 2130, 1728), (45, 0x66, 6, 2432, 1424), (48, 0x67, 0, 2864, 1422),
             (49, 0x64, 0, 2911, 1419), (54, 0x64, 0, 3215, 1419)];
        var inputs = source.Where(r => selector < 0 ? r.index != 32 : r.index == selector).ToArray();
        if (selector == -2) Array.Reverse(inputs);
        var entities = new JsonArray();
        foreach (var r in inputs)
            entities.Add(new JsonObject
            {
                ["ClassName"] = "original_object",
                ["Properties"] = new JsonObject
                {
                    ["id"] = r.id, ["subid"] = r.subtype,
                    ["origin"] = new JsonObject { ["x"] = r.x.ToString(), ["y"] = r.y.ToString() }
                }
            });
        var factory = typeof(LevelPackageTests);
        var root = (Dictionary<string, JsonNode>)factory.GetMethod("Fixture", helpers)!
            .Invoke(null, [false, false])!;
        root["level.json"]["game"] = "X1";
        root["level.json"]["stageId"] = 9;
        root["entities/entities.json"] = entities;
        using var stream = (MemoryStream)factory.GetMethod("Archive", helpers)!.Invoke(null, [root])!;
        var package = LevelPackage.Read(stream);
        var loaderType = typeof(BaseEngine).Assembly.GetType("XSharp.Engine.IO.JsonLevelLoader")!;
        var loader = Activator.CreateInstance(loaderType, hidden, null, [package, null], null)!;
        typeof(BaseEngine).GetField("customLevel", hidden)!.SetValue(engine, loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)9);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        Assert.Equal(9, engine.CurrentStage);
        Assert.Null(engine.Boss);
        static int Bit(bool value) => value ? 1 : 0;
        static int Kind(Entity? e) => e switch
        {
            BallDeVoux => 0x27, PrisionCapsule => 0x64, Vile => 0x66, RideArmorVile => 0x67,
            null => 0, _ => -1
        };
        var prop = typeof(Entity).GetProperty("ProximitySpawnOrigin", hidden)!;
        Vector Origin(Entity e) => (Vector)prop.GetValue(e)!;
        int before = engine.Entities.Count;
        loaderType.GetMethod("ApplyEntities", hidden)!.Invoke(loader, [engine]);
        int created = engine.Entities.Count - before;
        var loaded = engine.Entities.OfType<Entity>().Where(e => Kind(e) > 0).ToArray();
        var assigned = engine.Boss;
        var rows = new List<int[]>();
        var nativeSlots = typeof(Entity).GetProperty("UseX1CameraEventSlot", hidden)!;
        var nativeAddress = typeof(Entity).GetProperty("CameraEventSlotAddress", hidden)!;
        foreach (var (index, id, subtype, x, y) in inputs)
        {
            bool enabled = (bool)typeof(BaseEngine).GetMethod("StageObjectEnabled", hidden)!.Invoke(engine, [id])!;
            bool registered = engine.Content.RegisteredObjects.Any(r =>
                r.Game == OriginalGame.X1 && r.EventId == id && (r.Subtype == null || r.Subtype == subtype));
            var matches = loaded.Where(e => Origin(e).X.Floor() == x && Origin(e).Y.Floor() == y).ToArray();
            var target = matches.FirstOrDefault();
            int[] snapshot = [index, id, subtype, x, y, Bit(enabled), Bit(registered), created, loaded.Length,
                              matches.Length, Kind(target), Bit(target?.Alive == true), Bit(target?.SpawnOnNear == true),
                              Bit(target?.SpawnOnCameraColumn == true), Bit(target?.Respawnable == true),
                              Kind(assigned), Bit(target != null && ReferenceEquals(target, assigned))];

            int eligible = -1, observerCount = -1, spawning = -1, address = -1, left = -1, top = -1, free = -1;
            if (selector >= 0)
            {
                eligible = Bit(target != null && (bool)nativeSlots.GetValue(target)!);
                var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
                for (int i = 0; i < busy; ++i)
                    Assert.True(pool.TryAllocate(2000 + i, out _));
                left = (x / 32 - 8) * 32;
                top = index == 32 ? 1590 : 1280;
                engine.Camera.SetOrigin(left + 128, top + 128, false);
                Assert.Equal(left, engine.Camera.Left.Floor());
                Assert.Equal(top, engine.Camera.Top.Floor());
                var observers = engine.Entities.OfType<CameraEventSpawner>().ToArray();
                observerCount = observers.Length;
                foreach (var observer in observers)
                {
                    var scanner = (CameraEventScanner)typeof(CameraEventSpawner).GetField("scanner", hidden)!
                        .GetValue(observer)!;
                    scanner.Reset((ushort)(left - 1), (ushort)top);
                    observer.OnCameraUpdated();
                }
                spawning = Bit(target?.Spawning == true);
                address = target == null ? 0 : (ushort)nativeAddress.GetValue(target)!;
                free = pool.FreeCount;
            }
            // Never mix direct factory side effects into the package result.
            int direct = -1, registry = -1, actor = -1;
            if (selector >= 0)
            {
                direct = Kind(engine.AddObjectEvent(id, subtype, (x, y)));
                registry = Bit(engine.Content.TryCreate(OriginalGame.X1, id, engine, subtype, (x, y), out var entity));
                actor = Kind(entity);
            }
            rows.Add([.. snapshot, direct, registry, actor, busy, eligible, observerCount, spawning, address, free, left, top]);
        }
        var directory = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(directory, $"capsule09_{selector}_{busy}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def markers(image):
    """Compare decoded cartridge placements with both package views and retain their load order."""
    records = placements.decode_directory(image, placements.DIRECTORIES["X1"])[9][2]
    with ZipFile(LEVEL) as archive:
        events = json.loads(archive.read("events/native.json"))
        objects = [r["Properties"] for r in json.loads(archive.read("entities/entities.json"))
                   if r["ClassName"] == "original_object"]
    order = []
    for index, (at, ident, subtype, x, y, handler) in MARKERS.items():
        r = records[index]
        if (r.address, r.index, r.kind, r.selector, r.parameter, r.x, r.y) != (at, index, 3, ident, subtype, x, y):
            raise ValueError(f"Unexpected stage 09 record {index}")
        expected = dict(index=index, type=3, id=ident, subtype=subtype, x=x, y=y, match=r.match, flags=r.flags)
        if [e for e in events if e["index"] == index] != [expected]:
            raise ValueError(f"Unexpected stage 09 native export {index}")
        entity = dict(id=ident, subid=subtype, origin=dict(x=str(x), y=str(y)))
        if objects.count(entity) != 1:
            raise ValueError(f"Missing or repeated original_object at {index}")
        if index in ORDER:
            order.append(objects.index(entity))
    if order != sorted(order):
        raise ValueError("Unexpected stage 09 package order")


def _admission(image, index, busy):
    """Check the real marker search then execute only the newly allocated actor."""
    at, ident, subtype, x, y, handler = MARKERS[index]
    cp = int(index >= 48)
    seed, events = capsule._map(image)
    p = deepcopy(seed)
    p.put(0x1F7D, cp)
    occupied = range(ACTOR, ACTOR + busy * 64, 64)
    for slot in occupied:
        p.put(slot, 0x0101, 2)
    left = (events[index].column - 8) * 32
    top = 1590 if index == 32 else 1280
    claims = capsule.entry._right(p, events, left, top, x - 88)
    slot = ACTOR + 64 * busy if busy < 15 else 0
    wanted = [(44, capsule.entry.EVENT)] if index == 45 else []
    if slot:
        wanted.append((index, slot))
    if claims != wanted:
        raise ValueError(f"Unexpected stage 09 admission for event {index}, busy {busy}")
    first = [index, ident, subtype, x, y, at, cp]
    last = [busy, slot, left, top]
    if not slot:
        if 0x82833A not in p.trace:
            raise ValueError(f"Missing regular pool failure at {index}")
        return first + [0] * 9 + last
    if (p.word(slot + 5), p.word(slot + 8), p.word(slot + 10)) != (x, y, ident + 256 * subtype):
        raise ValueError(f"Unexpected actor payload at {index}")
    visit(p, 0, slot)
    if handler not in p.trace or p.s != 0x1FF or p.pc in capsule.STOP:
        raise ValueError(f"Unexpected controller entry for event {index}")
    if any(p.word(other) != 0x0101 for other in occupied):
        raise ValueError(f"Synthetic occupant changed on event {index}")
    child = 0
    if index == 48:
        if (0x82833A in p.trace) != (busy == 14):
            raise ValueError("Unexpected dynamic companion capacity")
        if not busy:
            child = ACTOR + 64
    elif index in (49, 54):
        child = SMALL
    pair = p.word(child + 10) if child else 0
    if child and (p.word(child) != 1 or pair != (0x0866 if index == 48 else 0x2E10)):
        raise ValueError(f"Missing linked slot for {index}")
    return first + [handler, p.byte(slot), p.byte(slot + 1), p.byte(slot + 2), p.word(slot + 5),
                    p.word(slot + 8), p.word(slot + 32), pair, child] + last


def native():
    image = asm.load_game("X1")
    markers(image)
    return {key: _admission(image, *test) for key, test in INDIVIDUAL.items()}


def analyze(samples, observations):
    if set(samples) != set(INDIVIDUAL) or set(observations) != set(CASES):
        raise ValueError("Unexpected set of stage 09 scenarios")
    results = {}
    for key, (index, busy) in INDIVIDUAL.items():
        a = visits.require_visits([samples[key]], 1, len(NATIVE), index)[0]
        b = visits.require_visits(observations[key], 1, len(MANAGED), index)[0]
        native_row, managed_row = dict(zip(NATIVE, a)), dict(zip(MANAGED, b))
        if (a[:5] != b[:5] or a[1:5] != list(MARKERS[index][1:5]) or native_row["busy"] != busy or
                managed_row["busy"] != busy or a[-2:] != b[-2:]):
            raise ValueError(f"Mismatched inputs for {key}")
        slot = ACTOR + 64*busy if busy < 15 else 0
        if native_row["slot"] != slot or native_row["active"] != int(slot != 0):
            raise ValueError(f"Unexpected native slot for {key}")
        if managed_row["spawning"] not in (0, 1) or managed_row["eligible"] not in (0, 1):
            raise ValueError(f"Invalid camera response for {key}")
        if index == 32 and (managed_row["address"] != slot or managed_row["spawning"] != native_row["active"]
                            or managed_row["free"] != max(0, 14 - busy) or managed_row["type"] != 39
                            or managed_row["registered"] != 1 or managed_row["registry"] != 1):
            raise ValueError("Ball de Voux control failed")
        results[key] = dict(native=native_row, managed=managed_row,
                            sameAdmission=native_row["active"] == managed_row["spawning"],
                            sameAddress=slot == managed_row["address"])
    for key, order in COMBINED.items():
        if len(observations[key]) != len(order):
            raise ValueError(f"Missing package row for {key}")
        ordered = []
        for row, index in zip(observations[key], order):
            visits.require_visits([row], 1, len(MANAGED), index)
            if row[1:5] != list(MARKERS[index][1:5]) or row[17:] != [-1] * 11:
                raise ValueError(f"Unexpected combined inputs for {key}")
            ordered.append(dict(zip(MANAGED, row)))
        if len({r["boss"] for r in ordered}) != 1:
            raise ValueError(f"Inconsistent final Boss for {key}")
        results[key] = dict(ordered=ordered)
    return results


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    rows, markers_read = [], []
    for key, (index, busy) in INDIVIDUAL.items():
        n, m = report[key]["native"], report[key]["managed"]
        if busy == 0:
            markers_read.append(
                f'| {index} | `${asm.label(n["source"])}` | `${asm.offset(n["source"]):06X}` | '
                f'`${n["id"]:02X}/${n["subtype"]:02X}` | ({n["x"]},{n["y"]}) | '
                f'`${asm.label(n["handler"])}` | {m["enabled"]} | {m["registered"]} | '
                f'{NAMES[m["type"]]} | {m["near"]}/{m["column"]} | {NAMES[m["direct"]]} | {m["registry"]} |')
        rows.append(f'| {index} | {busy} | ({n["left"]},{n["top"]}) | {n["active"]} | '
                    f'`${n["slot"]:04X}` | `${n["childSlot"]:04X}` | {m["eligible"]} | {m["observers"]} | '
                    f'{m["spawning"]} | `${m["address"]:04X}` | {m["free"]} |')
    order = [NAMES[report[k]["ordered"][0]["boss"]] for k in COMBINED]
    mismatches = sum(not report[k]["sameAdmission"] for k in INDIVIDUAL)
    address = sum(not report[k]["sameAddress"] for k in INDIVIDUAL)
    text = f"""# X1 stage 09 capsule and encounter admission

The request decision differs in {mismatches} of 15 controlled crossings.
The regular slot address differs in {address} of 15. The two counts overlap.
An empty address can mean either rejection or a managed request without
a regular slot. Check both columns before counting agreement.

## Loader

Each single-row case uses the actual `original_object` properties from the
stage 09 package after validating the native directory and both export views.
`JsonLevelLoader.ApplyEntities` runs in an in-memory stage 09 fixture with
the normal sandbox modules. The table shows the empty-pool run before the
camera scan. Direct and registry calls run separately after that scan.

| Event | SNES | File | ID/subtype | Origin | CPU entry | Gate | Registered | Loaded type | Near/column | Direct type | TryCreate |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | --- | --- | --- | ---: |
{chr(10).join(markers_read)}

The combined test retains only rows 45, 48, 49 and 54 in package order.
The final `BaseEngine.Boss` reference is **{order[0]}**. Reversing those
four rows gives **{order[1]}**. This checks assignment after applying the
package subset. It does not say which encounter starts in gameplay.
Managed type names describe the loader. They do not identify the native
character. The dynamically requested $66/08 has no additional package row.

## One horizontal crossing

| Event | Occupied | Camera | CPU admitted | CPU slot | CPU child | Eligible | Scanners | Spawning | Managed slot | Free |
| ---: | ---: | --- | ---: | --- | --- | ---: | ---: | ---: | --- | ---: |
{chr(10).join(rows)}

The probes fill 0, 14 or 15 regular slots artificially, then move the left
edge one pixel to the listed value at fixed Y. The CPU enters $80:DC4C with
M8/X8, DBR $86 and D=0. The fixture supplies the original foreground,
object set 4 metadata and $1F7D=0 for rows 32 and 45 or 1 for the others.
It visits only the newly allocated regular record via $80:D546. The event
pool also admits marker 44 alongside 45. No synthetic occupant executes.
Row 48 can request $66/08 in a second regular slot when space remains.
Rows 49 and 54 each request $10/2E at $1928 in a separate small pool.
See [the capsule controller](../native-code/x1/x1-actor-64.md) for the
subsequent signal, delay, effect cleanup and map writes.

The managed probe enables `UseOriginalObjectSlots`, checks
`Entity.UseX1CameraEventSlot` and runs the resulting camera observers once.
Spawning records the pending request before completion. Free refers to the
15 regular slots after the scan. Inspect `BaseEngine.AddObjectEvent`,
the $64, $66 and $67 fallback methods, and the eligibility condition in
`Entity` independently. A placed Sprite can request a spawn on a camera
column without using a regular slot. The $27 Ball de Voux control must use
the first and last free slots and refuse the full pool.

The in-memory host marks resource preparation complete for Vile,
RideArmorVile and BossHealthHUD. No graphics or audio device is needed.
The tests do not cover subsequent boss triggers, the full package, active
simulation, live pool occupancy or parity after the first request.

## Reproduction

Run `python -B tools/parity/native_capsule_admission.py` with the pinned X1
image for the CPU checks and recorded .NET rows. Use `--compare-managed`
for a fresh .NET 9 run and add `--write` to replace the report.
[comparison.json](comparison.json) records the source hashes and outcomes.
[native.csv](native.csv) contains single-row probes. [managed.csv](managed.csv)
has columns `case {" ".join(MANAGED)}`. Combined cases use −1 in the
unmeasured scan and direct-call fields. Type codes follow the table IDs,
with 0 for none and −1 for an unclassified type.
"""
    files = visits.pack(("X1",), FILES, CASES, observations, report, text, hashes)
    files["native.csv"] = visits.table(["case", *NATIVE], ([k, *samples[k]] for k in INDIVIDUAL))
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
