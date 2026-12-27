"""X3 USA. Compare eight ordinary and eight selected Doppler III admissions."""
import json
import sys
from zipfile import ZipFile

import annotated_routines as asm
import native_placements as placements
from native_probe import Probe
import native_visit_reports as visits
from test_x3_boss_defeat import BODY, CASES as ORIGINAL
from test_x3_gauntlet import PADS
from test_x3_gauntlet_rooms import BOSSES, ROOMS, gauntlet_admissions
from test_x3_hornet_tracker import admit


DEST = asm.ROOT / "docs/parity/native-x3-gauntlet"
LEVELS = {i: f"XSharp.LevelSandbox/Assets/Levels/X3/{i:02d}.xlevel" for i in (*range(1, 9), 12)}
NAMES = ("Blast Hornet", "Blizzard Buffalo", "Toxic Seahorse", "Neon Tiger",
         "Volt Catfish", "Gravity Beetle", "Tunnel Rhino", "Crush Crawfish")
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharp/Engine/IO/LevelPackage.cs", "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelEntityLoader.cs", "XSharp/Engine/StageProgress.cs",
    "XSharp/Engine/Entities/NativeCameraBoundsController.cs", "XSharp/Engine/Graphics/PrecacheAction.cs",
    "XSharp/Engine/Entities/EntityFactory.cs", "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/BossHealthHUD.cs",
    "XSharpShared/Engine/Consts.cs", "XSharp.Enemies.X3/Module.cs", "XSharp.Bosses.X3/Module.cs",
    *(f"XSharp.Bosses.X3/{name.replace(' ', '')}.cs" for name in NAMES),
    "XSharp.Tests/LevelPackageTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs", *LEVELS.values(),
    "tools/parity/native_placements.py", "tools/parity/native_probe.py", "tools/parity/test_x3_boss_defeat.py",
    "tools/parity/test_x3_hornet_tracker.py", "tools/parity/test_x3_gauntlet.py",
    "tools/parity/test_x3_gauntlet_rooms.py", "tools/parity/native_x3_gauntlet.py",
)
CASES = tuple(f"pad_{i}" for i in PADS)
CS_NAME = "Gauntlet.cs"
FILTER = "FullyQualifiedName~ResearchX3Gauntlet"
FIXTURE = r"""using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchX3Gauntlet
{
    // Pad, source index, pad X/Y, boss, ordinary stage/index/X/Y, rematch index/X/Y/flags.
    [Theory]
    [InlineData(1, 15, 584, 1186, 0x53, 1, 123, 8096, 2208, 83, 3968, 1152, 4)]
    [InlineData(2, 18, 744, 1138, 0x52, 2, 124, 6048, 880, 75, 3456, 1152, 4)]
    [InlineData(3, 26, 1032, 1138, 0x57, 4, 131, 6304, 1152, 67, 2944, 1152, 4)]
    [InlineData(4, 28, 1192, 1186, 0x56, 8, 107, 7632, 1408, 61, 2944, 1152, 0)]
    [InlineData(5, 17, 664, 1298, 0x58, 5, 150, 3488, 2928, 71, 3200, 1152, 4)]
    [InlineData(6, 20, 808, 1330, 0x59, 3, 128, 6816, 384, 62, 2944, 1152, 0)]
    [InlineData(7, 25, 968, 1330, 0x55, 7, 137, 5920, 384, 76, 3968, 896, 0)]
    [InlineData(8, 27, 1112, 1298, 0x54, 6, 127, 6176, 1664, 63, 2944, 1152, 0)]
    public void Record(int pad, int pi, int px, int py, int actor, int home, int hi, int hx, int hy,
        int ri, int rx, int ry, int rf)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags allStatic = BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public;
        var rows = new List<int[]>();
        foreach (bool rematch in new[] { false, true })
        {
            using var host = new LadderGapPhysicsTests();
            var engine = BaseEngine.Engine;
            int stage = rematch ? 12 : home;
            int marker = rematch ? ri : hi, x = rematch ? rx : hx, y = rematch ? ry : hy;
            int flags = rematch ? rf : 4;
            var fixture = (Dictionary<string, JsonNode>)typeof(LevelPackageTests).GetMethod("Fixture", allStatic)!
                .Invoke(null, [false, false])!;
            fixture["level.json"]!["game"] = "X3";
            fixture["level.json"]!["stageId"] = stage;
            var events = new JsonArray();
            if (rematch)
                events.Add(JsonSerializer.SerializeToNode(new { index = pi, type = 0, id = 13, subtype = pad,
                    x = px, y = py, match = 0, flags = 4 }));
            events.Add(JsonSerializer.SerializeToNode(new { index = marker, type = 3, id = actor, subtype = 0, x, y,
                match = 0, flags }));
            fixture["events/native.json"] = events;
            fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(
                new { ClassName = "original_object", Properties = new {
                    origin = new { x = x.ToString(), y = y.ToString() }, id = actor, subid = 0 } }));
            using var zip = (MemoryStream)typeof(LevelPackageTests).GetMethod("Archive", allStatic)!.Invoke(null, [fixture])!;
            var package = LevelPackage.Read(zip);
            var loaderType = typeof(BaseEngine).Assembly.GetType("XSharp.Engine.IO.JsonLevelLoader", true)!;
            var loader = Activator.CreateInstance(loaderType, hidden | BindingFlags.Public, null, [package, null], null);
            typeof(BaseEngine).GetField("customLevel", hidden)!.SetValue(engine, loader);
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
            Assert.Equal(OriginalGame.X3, engine.CurrentGame);
            Assert.Equal((ushort)stage, engine.CurrentStage);
            Assert.True(Consts.ENABLE_ENEMIES && package.NativeControllersEnabled);
            engine.Content.RegisterModule(new XSharp.Enemies.X3.X3EnemiesModule());
            engine.Content.RegisterModule(new XSharp.Bosses.X3.X3BossesModule());
            var id = (ushort)actor;
            var type = engine.Content.GetDefaultActorType(OriginalGame.X3, id);
            Assert.NotNull(type);
            Assert.True(type.IsSubclassOf(typeof(Boss)));
            Assert.True((bool)typeof(BaseEngine).GetMethod("StageObjectEnabled", hidden)!.Invoke(engine, [id])!);
            var cache = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", hidden)!
                .GetValue(engine)!;
            foreach (var t in new[] { type, typeof(BossHealthHUD), typeof(X3CameraBoundsController) })
            {
                var action = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), hidden, null, [t], null)!;
                typeof(PrecacheAction).GetProperty(nameof(PrecacheAction.Called))!.SetValue(action, true);
                cache[t.AssemblyQualifiedName!] = action;
            }
            var parse = typeof(BaseEngine).Assembly.GetType("XSharp.Engine.IO.LevelEntityLoader", true)!
                .GetMethod("Prepare", allStatic)!;
            var actions = (IReadOnlyList<Action<BaseEngine>>)parse.Invoke(null, [package])!;
            Assert.Null(engine.Boss);
            foreach (var build in actions) build(engine);
            Assert.Single(engine.Entities.OfType<X3CameraBoundsController>());
            bool created = engine.Boss != null;
            Assert.Equal(created ? 1 : 0, engine.Entities.OfType<Boss>().Count());
            if (created)
            {
                Assert.Equal(type, engine.Boss.GetType());
                Assert.Equal((x, y), (engine.Boss.Origin.X.Floor(), engine.Boss.Origin.Y.Floor()));
            }
            else
            {
                // A handled null is distinct from an absent registration.
                Assert.True(engine.Content.TryCreate(OriginalGame.X3, id, engine, 0, (x, y), out var empty));
                Assert.Null(empty);
                Assert.Null(engine.AddObjectEvent(id, 0, (x, y)));
            }
            rows.Add([rows.Count, pad, stage, marker, actor, 0, x, y, flags, created ? 1 : 0]);
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            "pad_" + pad + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""


def ordinary(image, event, stage, pad):
    """A supplied original marker, matching camera and live player. No approach."""
    p = Probe(image, db=6)
    for a, v in ((BODY, 1), (BODY + 5, event.x), (BODY + 8, event.y),
                 (BODY + 10, event.selector), (0x1E5D, event.x - 128), (0x1E60, event.y - 112),
                 (0x09D8, 0x0201), (0x09DD, event.x - 64), (0x09E0, event.y + 64), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    for a, v in ((0x09FF, 16), (0x1FAE, stage), (0x1FD2, 32), (0x1FB2, 1),
                 (0x0A03, 4), (0xD2, 4), (0x09F6, 64)):
        p.put(a, v)
    commands = admit(p, 0)
    if p.word(BODY) != 1 or p.word(0x40) or p.byte(0x0A7B) != 0x9E:
        raise ValueError("Expected the ordinary entrance")
    if commands != [(BODY, BOSSES[pad][3])]:
        raise ValueError("Unexpected entry command")
    return p.word(BODY + 2) == 2


def package_markers(stage, event, pad):
    """Match exported metadata only. No stage image data is read into the engine."""
    with ZipFile(asm.ROOT / LEVELS[stage]) as z:
        level = json.loads(z.read("level.json"))
        native = json.loads(z.read("events/native.json"))
        objects = json.loads(z.read("entities/entities.json"))
    if (level["game"], level["stageId"], level.get("nativeControllers", True)) != ("X3", stage, True):
        raise ValueError("Unexpected stage identifier or controller configuration")
    row = dict(index=event.index, type=3, id=event.selector, subtype=0, x=event.x, y=event.y,
               match=0, flags=event.flags)
    if native.count(row) != 1:
        raise ValueError("Native package marker mismatch")
    if stage == 12:
        i, x, y, _, _ = PADS[pad]
        marker = dict(index=i, type=0, id=13, subtype=pad, x=x, y=y, match=0, flags=4)
        if native.count(marker) != 1:
            raise ValueError("Missing teleporter metadata")
    origin = dict(x=str(event.x), y=str(event.y))
    if objects.count(dict(ClassName="original_object", Properties=dict(origin=origin, id=event.selector, subid=0))) != 1:
        raise ValueError("Original-object constructor data changed")


def native():
    image = asm.load_game("X3")
    streams = placements.decode_directory(image, placements.DIRECTORIES["X3"])
    samples = {}
    for route in gauntlet_admissions(image):
        pad, actor = route["pad"], route["actor"]
        stage = ORIGINAL[actor][0]
        rows = []
        for visit, game_stage in enumerate((stage, 12)):
            e, = [e for e in streams[game_stage][2] if e.kind == 3 and e.selector == actor]
            if e.match or e.parameter:
                raise ValueError("Expected an unqualified subtype-zero placement")
            package_markers(game_stage, e, pad)
            if visit:
                if (e.index, e.x, e.y, route["action"], route["status"], route["job"]) != (
                        route["marker"], route["x"], route["y"], 0x9E, 0x0101, 0xB1FC):
                    raise ValueError("Unexpected rematch route")
                accepted = route["phase"] == 2
            else:
                accepted = ordinary(image, e, stage, pad)
            rows.append([visit, pad, game_stage, e.index, actor, e.parameter, e.x, e.y, e.flags, int(accepted)])
        samples[f"pad_{pad}"] = rows
    return samples


def _check(rows, pad):
    visits.require_visits(rows, 2, 10, 0)
    index, actor = BOSSES[pad][:2]
    home = ORIGINAL[actor][0]
    x, y = ROOMS[PADS[pad][3]]
    for visit, n, stage, marker, target, variant, px, py, flags, result in rows:
        if (n, stage, target, variant) != (pad, 12 if visit else home, actor, 0):
            raise ValueError("Misrouted case or shifted stage")
        if visit and (marker, px, py) != (index, x + 128, y + 128):
            raise ValueError("Wrong room for this marker")
        if (result not in (0, 1) or flags not in (0, 4) or not 0 <= marker < 256
                or not 0 < px < 65536 or not 0 < py < 65536):
            raise ValueError("Invalid placement or result")


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected all eight boss pairs")
    outcomes = {}
    for i, key in enumerate(CASES, 1):
        a, b = samples[key], observations[key]
        for rows in (a, b):
            _check(rows, i)
        if any(x[:-1] != y[:-1] for x, y in zip(a, b)):
            raise ValueError("Different placement inputs")
        outcomes[key] = dict(actor=a[0][4], home=a[0][2], checkpoint=PADS[i][3], selector=PADS[i][4],
                             native=[row[-1] for row in a], managed=[row[-1] for row in b],
                             mismatches=[x[2] for x, y in zip(a, b) if x[-1] != y[-1]])
    return outcomes


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    counts = [sum(i["native"][k] != i["managed"][k] for i in outcomes.values()) for k in (0, 1)]
    lookup = ("No", "Yes")
    table = []
    for i, key in enumerate(CASES, 1):
        data = outcomes[key]
        actor = data["actor"]
        a, b = data["native"], data["managed"]
        table.append(f"| {i} | {NAMES[i-1]} (`${actor:02X}`) | {data['home']} | {data['checkpoint']} | "
                     f"`${data['selector']:02X}` | {lookup[a[0]]} / {lookup[b[0]]} | {lookup[a[1]]} / {lookup[b[1]]} |")

    message = f"""# X3 boss admission at the eight Doppler III pads

The two sides disagree on **{counts[1]} of 8 selected rematches** and
**{counts[0]} of 8 ordinary placements**. Each pair of results reads
SNES / XSharp. On SNES, Yes means the surviving candidate entered setup.
In XSharp, Yes means the loader constructed the expected boss at that origin
and assigned it to the engine. Neither value means combat has started.

| Pad | Boss | Original stage | Restart | Selector | Original | Stage 12 |
|---:|---|---:|---:|---|---|---|
{chr(10).join(table)}

## Native decision

The ordinary controls supply the real placement, ownership clear, camera
centered on the marker and a living player. One enemy pass must request
player action `$9E` without starting the rematch load. The rematch controls
use the [eight pad decisions](../native-code/x3/x3-additional-checkpoints-12.md)
and initial room scans. The player has actions `$22`, `$1E` and then
`$00` on three supplied visits. The matching actor remains in place, then
advances to phase 2 and requests the `$00:B1FC` job. Command calls are
captured without playback. Controller input and video time are outside
these controls.

At checkpoint 6, four placements share (2944,1152). Only one remains
after the first busy scan. The [dispatch study](../native-code/x3/x3-shared-00fca6.md)
also follows the full short reload in a separate CPU test. Selector `$09`
takes record `$0D98`, ID `$54`, and leaves 64 bytes of earlier staging
history in the final transfer window.

## Managed boundary

Both actor modules are registered in a fresh .NET 9 test engine for each
trial. The synthetic package contains one `original_object` and the
matching native placement. Each stage 12 trial includes the corresponding
type 0 pad record. The native script checks these fields against exported
package metadata. It does not load the full levels. The fixture assigns
both the loader and `CurrentStage`, enables enemies, marks resource setup
complete for the three relevant classes and runs the original
`LevelEntityLoader.Prepare` actions. It requires an X3 camera controller
and a positive `StageObjectEnabled` check.

For a missing boss, the test checks that the registry handled the ID
(`TryCreate` returns true) but supplied null. `AddObjectEvent` must also
return null. The stage 12 exclusion is explicit in `X3BossesModule`.
The current-boss field in `CreateBoss` is singular, so loading every
co-located candidate together would not reproduce selection. These
trials do not test an independent scripted entrance after construction,
asset loading, the fight controller or the timing of a complete stage.

The original comparison used the research fixture linked to existing
test and engine assemblies. Both CSV files are headerless. Columns are
case, trial (0 ordinary or 1 rematch), pad, stage, marker index, actor ID,
subtype, X, Y, flags and the boolean result as 0 or 1. Each stage trial
starts independently.
"""
    output = visits.pack(("X3",), FILES, CASES, observations, outcomes, message, hashes)
    output["native.csv"] = "".join(
        ",".join(map(str, (key, *row))) + "\n" for key in CASES for row in samples[key])
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
