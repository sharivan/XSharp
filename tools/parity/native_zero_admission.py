"""Compare X1 stage 09 Zero admission with a placed Ball de Voux control."""
import json
import sys
from zipfile import ZipFile

import annotated_routines as asm
import native_placements as placements
import native_visit_reports as visits
from test_x1_bank83_riders import actor, level
import test_x1_zero_stage09 as zero


DEST = asm.ROOT / "docs/parity/native-zero-admission"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs", "XSharp/Engine/IO/LevelEntityLoader.cs", "XSharp/Engine/StageProgress.cs",
    "XSharp.Enemies.X1/Module.cs", "XSharp.Enemies.X1/Roster.cs", "XSharp.Enemies.X1/NPCs/Zero.cs",
    "XSharp.Enemies.X1/Enemies/Functional/BallDeVoux.cs",
    "XSharp.LevelSandbox/SandboxContent.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/LevelPackageTests.cs",
    "tools/parity/native_placements.py", "tools/parity/test_x1_zero_stage09.py", "tools/parity/native_zero_admission.py",
    "tools/parity/native_camera_preload.py", "tools/parity/test_x1_bank83_riders.py",
    "tools/parity/test_x1_bank81_effects.py", "tools/parity/native_probe.py",
)
LEVEL = placements.LEVELS / "X1" / "09.xlevel"
MARKERS = {2: (0x859CF8, 0x33, 0, 3), 3: (0x859CFF, 0x33, 0, 0), 32: (0x859DE1, 0x27, 128, -1)}
CASES = tuple(f"zero09_{index}" for index in MARKERS)
FILTER = "FullyQualifiedName~ResearchZeroAdmission"
NATIVE = "index id subtype x y source checkpoint handler active mode action descriptor hp".split()
MANAGED = "index id subtype x y enabled registered created zero ball direct registry actor zeroNamed".split()
CS_NAME = "ZeroAdmissionResearch.cs"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Enemies.X1;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ZeroAdmissionResearch
{
    [Theory]
    [InlineData(2, 0x33, 0, 160, 1296)]
    [InlineData(3, 0x33, 0, 160, 2320)]
    [InlineData(32, 0x27, 128, 2130, 1728)]
    public void ResearchZeroAdmission(int index, ushort id, ushort subtype, int x, int y)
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
            .Invoke(host, [typeof(BallDeVoux)]);

        // Only the scalar entity row is replayed. The existing in-memory
        // fixture supplies an independent test level and a device-free host.
        var factory = typeof(LevelPackageTests);
        var root = (Dictionary<string, JsonNode>)factory.GetMethod("Fixture", helpers)!
            .Invoke(null, [false, false])!;
        root["level.json"]["game"] = "X1";
        root["level.json"]["stageId"] = 9;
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
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)9);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        Assert.Equal(9, engine.CurrentStage);
        bool enabled = (bool)typeof(BaseEngine).GetMethod("StageObjectEnabled", hidden)!.Invoke(engine, [id])!;
        bool registered = engine.Content.RegisteredObjects.Any(r =>
            r.Game == OriginalGame.X1 && r.EventId == id && (r.Subtype == null || r.Subtype == subtype));
        var named = (System.Collections.IDictionary)typeof(EnemyContentRegistry)
            .GetField("namedEntities", hidden)!.GetValue(engine.Content)!;
        bool zeroNamed = named.Contains("npc_zero_x1");
        int before = engine.Entities.Count;
        loaderType.GetMethod("ApplyEntities", hidden)!.Invoke(loader, [engine]);
        int created = engine.Entities.Count - before;
        int zero = engine.Entities.OfType<XSharp.NPCs.X1.Zero>().Count();
        int ball = engine.Entities.OfType<BallDeVoux>().Count();
        var direct = engine.AddObjectEvent(id, subtype, (x, y));
        bool registry = engine.Content.TryCreate(OriginalGame.X1, id, engine, subtype, (x, y), out var actor);
        static int Bit(bool value) => value ? 1 : 0;
        int[][] rows = [[index, id, subtype, x, y, Bit(enabled), Bit(registered), created, zero, ball,
                         Bit(direct != null), Bit(registry), Bit(actor != null), Bit(zeroNamed)]];
        var directory = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(directory, $"zero09_{index}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def markers(image):
    """Validate the numeric event and the serialized original_object for each trial."""
    records = placements.decode_directory(image, placements.DIRECTORIES["X1"])[9][2]
    with ZipFile(LEVEL) as archive:
        events = json.loads(archive.read("events/native.json"))
        objects = [row["Properties"] for row in json.loads(archive.read("entities/entities.json"))
                   if row["ClassName"] == "original_object"]
    result = []
    for index, (at, ident, subtype, _) in MARKERS.items():
        m, = (entry for entry in records if entry.index == index)
        if (m.address, m.kind, m.selector, m.parameter) != (at, 3, ident, subtype):
            raise ValueError(f"Unexpected stage 09 actor at event {index}")
        fields = dict(index=index, type=3, id=ident, subtype=subtype, x=m.x, y=m.y, match=m.match, flags=m.flags)
        if [row for row in events if row["index"] == index] != [fields]:
            raise ValueError(f"Exported native event {index} differs from the X1 placement")
        entity = dict(id=ident, subid=subtype, origin=dict(x=str(m.x), y=str(m.y)))
        if objects.count(entity) != 1:
            raise ValueError(f"Missing or repeated original_object for event {index}")
        result.append(m)
    return result


def native():
    image = asm.load_game("X1")
    rows = {}
    slot = zero.ALLY
    for key, m in zip(CASES, markers(image), strict=True):
        point = MARKERS[m.index][3]
        if point >= 0:
            p = zero.setup(image, point)
            handler = 0x88A382
        else:
            # The control lies outside both Zero preload windows. Admit only
            # its own slot on the real foreground with a centered camera.
            p = level(image, 9)
            p.put(0x1E4D, m.x - 128, 2)
            p.put(0x1E50, m.y - 112, 2)
            actor(p, slot, m.selector, m.x * 256, m.y * 256)
            p.put(slot + 11, m.parameter)
            handler = 0x82D1DE
        if (p.word(slot + 5), p.word(slot + 8), p.byte(slot + 10), p.byte(slot + 11)) != (
                m.x, m.y, m.selector, m.parameter):
            raise ValueError(f"Unexpected slot payload for {key}")
        zero._advance(p, 0)
        if handler not in p.trace:
            raise ValueError(f"Missing actor dispatcher at {asm.label(handler)}")
        rows[key] = [[m.index, m.selector, m.parameter, m.x, m.y, m.address, point, handler,
                      p.byte(slot), p.byte(slot + 1), p.byte(slot + 2), p.word(slot + 32), p.byte(slot + 39)]]
    return rows


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Missing or unexpected stage 09 case")
    result = {}
    for key, index in zip(CASES, MARKERS, strict=True):
        a = visits.require_visits(samples[key], 1, len(NATIVE), first=index)[0]
        b = visits.require_visits(observations[key], 1, len(MANAGED), first=index)[0]
        if a[:5] != b[:5] or (a[5], a[1], a[2], a[6]) != MARKERS[index]:
            raise ValueError(f"Different actor or route in {key}")
        cpu, managed = dict(zip(NATIVE, a)), dict(zip(MANAGED, b))
        flags = ("enabled", "registered", "direct", "registry", "actor", "zeroNamed")
        if any(managed[field] not in (0, 1) for field in flags):
            raise ValueError("Invalid managed flag")
        if (min(managed["zero"], managed["ball"]) < 0
                or managed["zero"] + managed["ball"] > managed["created"]
                or managed["actor"] > managed["registry"]):
            raise ValueError("Inconsistent managed entity or factory result")
        result[key] = dict(cpu=cpu, managed=managed)
    return result


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    rows = []
    for key in CASES:
        a, b = report[key]["cpu"], report[key]["managed"]
        point = f'CP{a["checkpoint"]}' if a["checkpoint"] >= 0 else "control"
        rows.append(
            f'| {a["index"]} | `${asm.label(a["source"])}` | `${asm.offset(a["source"]):06X}` | {point} | '
            f'`${a["id"]:02X}/${a["subtype"]:02X}` | ({a["x"]}, {a["y"]}) | `${asm.label(a["handler"])}` | '
            f'{b["enabled"]} | {b["registered"]} | {b["created"]} | {b["zero"]} | {b["ball"]} | {b["direct"]} | '
            f'{b["registry"]} | {b["actor"]} | {b["zeroNamed"]} |')
    zeros = [report[key]["managed"] for key in CASES[:2]]
    control = report[CASES[2]]["managed"]
    gates = sum(row["enabled"] for row in zeros)
    registrations = sum(row["registered"] for row in zeros)
    count = sum(row["zero"] for row in zeros)
    if (gates, registrations, count, control["ball"], control["created"]) == (2, 0, 0, 1, 2):
        summary = ("Both Zero events pass the stage gate. Neither has a matching numeric factory, "
                   "and the loader creates no Zero instance. The control adds two entities, including one Ball de Voux.")
    else:
        summary = (f"Of the two Zero events, {gates} pass the stage gate and {registrations} match a numeric factory. "
                   f"The loader creates {count} Zero instances. The control adds {control['created']} entities, "
                   f"including {control['ball']} of type Ball de Voux.")
    message = f"""# X1 stage 09 Zero admission

{summary}

| Event | Bus | File | Entry | ID / argument | Position | CPU entry | Gate | Registered | Added | Zero | Ball | Direct | Registry | Actor | Name |
|---:|---|---|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(rows)}

## Reading the evidence

Both Zero placements are present as type 3 events in the cartridge and as
`original_object` entities in the same X1/09 level package. The checked
coordinates, IDs and arguments agree between those records and the exported
native event stream. Event indices are zero-based. File offsets omit any
copier header. The two CPU trials claim the actor on camera scan one, then
execute its first dispatch at slot `$0E68`. They use the camera preload of
checkpoint 3 on the victory route and checkpoint 0 on ordinary stage entry.
The [actor study](../native-code/x1/x1-shared-88a40b.md) follows the later
dialogue and departure visits.

Event 32 is a separate control from the same stage. Its position is outside
both initial camera windows. Its CPU trial explicitly seeds one slot with the
verified event fields and centers the camera there. The dispatch selects
[Ball de Voux](../native-code/x1/x1-actor-27.md) in rolling mode. The
`checkpoint` column in [native.csv](native.csv) records -1 for this control.

Each managed trial starts a fresh test host with the sandbox modules, X1
selected and stage 9 set. The test applies one original object through
`JsonLevelLoader.ApplyEntities` in an in-memory fixture. Only the scalar
properties of that event are supplied. The test host prepares placeholder
resources for the control. This measures registration and creation before
gameplay. It does not run the stage camera, physics, dialogue or renderer.

- Gate is `StageObjectEnabled`. Registered checks the applicable numeric ID
  and subtype in `RegisteredObjects`.
- Added counts all entities added by the loader. Zero and Ball count the
  two specific types before either direct creation call.
- Direct records a non-null `BaseEngine.AddObjectEvent` result. Registry is
  the boolean result of numeric `Content.TryCreate`. Actor checks its output.
- Name checks that the separate `namedEntities` dictionary contains
  `npc_zero_x1`. This lookup does not instantiate the named factory.
  The two stage records use numeric ID `$33`.

For engine work, check the numeric X1 registration and the
`BaseEngine.AddObjectEvent` fallback first. The named factory in
`X1EnemiesModule.Register` places an NPC. The NPC leaves scene progression
to its caller. Recheck both placements and the separate stage latch even
after numeric admission succeeds.

## Reproduction

Run `python -B tools/parity/native_zero_admission.py` with the pinned X1
image to verify the packet and historical managed rows. Use
`--compare-managed` for a new .NET 9 measurement. Add `--write` to that
option to replace the report. The historical run used a small fixture
against matching prebuilt research assemblies. The command for a fresh
measurement uses the shared source build. [comparison.json](comparison.json)
records the inputs and outputs. The headerless [managed.csv](managed.csv)
uses `case {" ".join(MANAGED)}` in that order.
"""
    files = visits.pack(("X1",), FILES, CASES, observations, report, message, hashes)
    files["native.csv"] = visits.table(["case", *NATIVE], ([key, *row] for key in CASES for row in samples[key]))
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
