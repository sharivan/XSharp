"""Test admissions of adjacent X3 stage-10 actors at the native and managed dispatchers."""
import json
import sys
from zipfile import ZipFile

import annotated_routines as asm
import native_placements as placements
import native_visit_reports as visits
from native_probe import Probe


DEST = asm.ROOT / "docs/parity/native-wall-admission"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs", "XSharp/Engine/IO/LevelEntityLoader.cs", "XSharp/Engine/StageProgress.cs",
    "XSharp.Enemies.X3/Module.cs", "XSharp.Enemies.X3/Roster.cs", "XSharp.Bosses.X3/Module.cs",
    "XSharp.LevelSandbox/SandboxContent.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/LevelPackageTests.cs", "tools/parity/native_placements.py", "tools/parity/native_wall_admission.py",
)
CASES = ("marker31", "marker32")
FILTER = "FullyQualifiedName~ResearchMovingWallAdmission"
MANAGED = "index id subtype x y enabled registered created head direct registry actor".split()
CS_NAME = "MovingWallAdmissionResearch.cs"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Enemies.X3;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class MovingWallAdmissionResearch
{
    [Theory]
    [InlineData(31, 0x18, 128, 2272, 1968)]
    [InlineData(32, 0x38, 0, 2360, 1727)]
    public void ResearchMovingWallAdmission(int index, ushort id, ushort subtype, int x, int y)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags helpers = BindingFlags.NonPublic | BindingFlags.Static;
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        var sandbox = typeof(CommonEnemyIntegrationTests).Assembly.GetType("XSharp.LevelSandbox.SandboxContent")!;
        var modules = (IGameContentModule[])sandbox.GetMethod("CreateModules", helpers)!
            .Invoke(null, [false, false, false])!;
        foreach (var module in modules) engine.Content.RegisterModule(module);
        typeof(CommonEnemyIntegrationTests).GetMethod("Prepare", hidden, [typeof(Type)])!
            .Invoke(host, [typeof(HeadGunnerCustomer)]);

        // Only the scalar entity row is replayed. The existing in-memory
        // fixture supplies an independent test level and a device-free host.
        var factory = typeof(LevelPackageTests);
        var root = (Dictionary<string, JsonNode>)factory.GetMethod("Fixture", helpers)!
            .Invoke(null, [false, false])!;
        root["level.json"]["game"] = "X3";
        root["level.json"]["stageId"] = 10;
        root["entities/entities.json"] = new JsonArray(new JsonObject
        {
            ["ClassName"] = "original_object",
            ["Properties"] = new JsonObject
            {
                ["id"] = id, ["subid"] = subtype,
                ["origin"] = new JsonObject { ["x"] = x.ToString(), ["y"] = y.ToString() }
            }
        });
        using var stream = (MemoryStream)factory.GetMethod("Archive", helpers)!.Invoke(null, [root])!;
        var package = LevelPackage.Read(stream);
        var loaderType = typeof(BaseEngine).Assembly.GetType("XSharp.Engine.IO.JsonLevelLoader")!;
        var loader = Activator.CreateInstance(loaderType, hidden, null, [package, null], null)!;
        typeof(BaseEngine).GetField("customLevel", hidden)!.SetValue(engine, loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)10);
        Assert.Equal(OriginalGame.X3, engine.CurrentGame);
        Assert.Equal(10, engine.CurrentStage);
        bool enabled = (bool)typeof(BaseEngine).GetMethod("StageObjectEnabled", hidden)!.Invoke(engine, [id])!;
        bool registered = engine.Content.RegisteredObjects.Any(r =>
            r.Game == OriginalGame.X3 && r.EventId == id && (r.Subtype == null || r.Subtype == subtype));
        int before = engine.Entities.Count;
        loaderType.GetMethod("ApplyEntities", hidden)!.Invoke(loader, [engine]);
        int created = engine.Entities.Count - before;
        int head = engine.Entities.OfType<HeadGunnerCustomer>().Count();
        var direct = engine.AddObjectEvent(id, subtype, (x, y));
        bool registry = engine.Content.TryCreate(OriginalGame.X3, id, engine, subtype, (x, y), out var actor);
        static int Bit(bool value) => value ? 1 : 0;
        int[][] rows = [[index, id, subtype, x, y, Bit(enabled), Bit(registered), created, head,
                         Bit(direct != null), Bit(registry), Bit(actor != null)]];
        var directory = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(directory, $"marker{index}.json"), JsonSerializer.Serialize(rows));
    }
}
"""

LEVEL = placements.LEVELS / "X3" / "10.xlevel"
NATIVE = "index id subtype x y handler status mode afterX afterY hp receiver".split()


def markers(image):
    records = placements.decode_directory(image, placements.DIRECTORIES["X3"])[10][2]
    with ZipFile(LEVEL) as level:
        events = json.loads(level.read("events/native.json"))
        entities = [r["Properties"] for r in json.loads(level.read("entities/entities.json"))
                    if r["ClassName"] == "original_object"]
    selected = []
    for index in (31, 32):
        m, = [e for e in records if e.index == index]
        if m.kind != 3:
            raise ValueError(f"Marker {index} is outside actor family 3")
        row = dict(index=index, type=m.kind, id=m.selector, subtype=m.parameter,
                   x=m.x, y=m.y, match=m.match, flags=m.flags)
        if [r for r in events if r["index"] == index] != [row]:
            raise ValueError(f"Stage 10 event {index} differs from the cartridge")
        expected = dict(id=m.selector, subid=m.parameter, origin=dict(x=str(m.x), y=str(m.y)))
        if entities.count(expected) != 1:
            raise ValueError(f"Missing or repeated original_object for marker {index}")
        selected.append(m)
    return selected


def native():
    image = asm.load_game("X3")
    records = markers(image)
    result = {}
    for m, handler in zip(records, (0x07C43F, 0x05BBE6)):
        p = Probe(image, db=6)
        for a, value in ((0x0D18, 1), (0x0D1D, m.x), (0x0D20, m.y),
                         (0x0D22, m.selector | (m.parameter << 8)), (0x1FAE, 10),
                         (0x1E5D, m.x - 128), (0x1E60, m.y - 112)):
            p.put(a, value, 2)
        p.run(0x00DCC0, limit=3000)
        if p.trace.count(handler) != 1 or p.trace.count(0x02E15C) != 1:
            raise ValueError(f"Unexpected native dispatcher for event {m.index}")
        result[f"marker{m.index}"] = [[m.index, m.selector, m.parameter, m.x, m.y, handler,
                                       p.byte(0x0D18), p.byte(0x0D19), p.word(0x0D1D), p.word(0x0D20),
                                       p.byte(0x0D3F), p.byte(0x0D40)]]
    return result


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected marker inventory")
    output = {}
    for index, key in enumerate(CASES, start=31):
        a = visits.require_visits(samples[key], 1, len(NATIVE), first=index)[0]
        b = visits.require_visits(observations[key], 1, len(MANAGED), first=index)[0]
        if a[:5] != b[:5]:
            raise ValueError(f"Marker mismatch for {key}")
        native_row = dict(zip(NATIVE, a))
        managed_row = dict(zip(MANAGED, b))
        if any(managed_row[k] not in (0, 1) for k in ("enabled", "registered", "direct", "registry", "actor")):
            raise ValueError("Unexpected presence flag")
        if not 0 <= managed_row["head"] <= managed_row["created"]:
            raise ValueError("Invalid entity count")
        output[key] = dict(cpu=native_row, managed=managed_row)
    return output


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    rows = []
    for key in CASES:
        a, b = report[key]["cpu"], report[key]["managed"]
        rows.append(f'| {a["index"]} | `${a["id"]:02X}/${a["subtype"]:02X}` | ({a["x"]},{a["y"]}) | '
                    f'`${asm.label(a["handler"])}` | {a["mode"]} | {b["enabled"]} | {b["registered"]} | '
                    f'{b["created"]} | {b["direct"]} | {b["registry"]} | {b["actor"]} |')
    wall, control = (report[k]["managed"] for k in ("marker32", "marker31"))
    message = f"""# X3 stage $0A moving wall admission

The stage contains the moving wall and a nearby Head Gunner Customer
in both metadata streams. With the recorded sandbox modules the moving
wall added {wall["created"]} entities. The control added {control["created"]},
including {control["head"]} Head Gunner Customer. The wall's object gate
was {wall["enabled"]} and its registration flag was {wall["registered"]}.

| Event | ID and subtype | Origin | CPU handler | Mode | Enabled | Registered | Added | Direct | Registry | Actor |
|---:|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(rows)}

Enabled is StageObjectEnabled. Registered counts a matching event or
event-plus-subtype registration as one. Added is the total change in
EntityFactory.Count for the one-row ApplyEntities call, including any
auxiliary entities. Direct means AddObjectEvent returned a non-null
object. Registry means Content.TryCreate reported a matching factory.
Actor means that factory returned a non-null sprite. The last two
checks run after measuring the first count.

## Inputs and boundaries

- For each event, the USA cartridge, `events/native.json` and
  `entities/entities.json` in X3/10.xlevel must agree on the scalar row.
  No game media enter the fixture. The original entity rows have no
  explicit game override, so LevelEntityLoader calls AddObjectEvent
  after its stage gate.
- The CPU trial supplies one active slot at $0D18 and starts the
  ordinary actor walker $00:DCC0. It observes one handler visit and the
  shared header reader $02:E15C. Player and completion flags are clear.
  The object camera is centered separately on each placement.
- Each managed scenario uses a fresh device-free engine test host with
  SandboxContent.CreateModules defaults, X3 selected and stage 10 set.
  A synthetic in-memory level provides the loader context, with the
  matching original_object row as its only entity. Head Gunner Customer
  has placeholder resources. There is no room traversal or renderer.
  The historical run compiled only the small .NET 9 fixture against
  prebuilt matching research assemblies, including XSharp.Tests.
- Check X3EnemyRoster.Register and the BaseEngine.AddObjectEvent fallback
  when implementing $38. Exercise the [wall contact and chain](../native-code/x3/x3-shared-04dd88.md)
  and [placement](../native-code/x3/x3-actor-38.md) tests separately from
  admission. A registered factory alone does not establish motion parity.

Use `python -B tools/parity/native_wall_admission.py` with
`XSHARP_TEST_ROM_X3` to verify historical rows. Add `--compare-managed`
for a new execution in the shared .NET fixture. Add `--write` with that
option to record the result. The common managed CSV has no header and
uses `case {" ".join(MANAGED)}` in order.
"""
    files = visits.pack(("X3",), FILES, CASES, observations, report, message, hashes)
    files["native.csv"] = visits.table(["case", *NATIVE],
                                      ([key, *row] for key in CASES for row in samples[key]))
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
