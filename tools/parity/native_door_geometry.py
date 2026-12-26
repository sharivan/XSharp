"""Compare all standard vertical-door world edits with the managed BossDoor callbacks."""
import argparse
from hashlib import sha1, sha256
from pathlib import Path
import re
import json

import native_door_maps as maps
from native_door_maps import asm
from native_managed_fixture import run_fixture

DEST = asm.ROOT / "docs/parity/native-door-geometry"
FILES = (
    "XSharp/Engine/Entities/Objects/BossDoor.cs",
    "XSharp/Engine/World/Layout.cs",
    "XSharp/Engine/World/LayoutMapChanges.cs",
    "XSharp/Engine/World/LayoutWorldGeometry.cs",
    "XSharp/Engine/World/Scene.cs",
    "XSharp/Engine/World/Block.cs",
    "XSharp.Tests/LocalMapChangesTests.cs",
    "MegaEDXCore/MegaEDX/BossDoorMaps.cs",
    "tools/parity/native_managed_fixture.py",
    "tools/parity/native_door_maps.py",
    "tools/parity/native_door_geometry.py",
)

FIXTURE = r'''
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeDoorGeometryTests
{
    private sealed record Query(string Key, int Rows, int Cols, int X, int Y,
        int[][] Cells, int[] Open, int[] Close);

    [Fact]
    public void ResearchDoorGeometry()
    {
        var inputs = JsonSerializer.Deserialize<Query[]>("""__ROWS__""")!;
        var previous = BaseEngine.Engine;
        var singleton = typeof(BaseEngine).GetProperty("Engine")!;
        var engine = new Mock<BaseEngine>();
        engine.Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        try
        {
            singleton.SetValue(null, engine.Object);
            var all = new List<object>();
            foreach (var input in inputs)
            {
                var world = new World(input.Rows, input.Cols);
                typeof(BaseEngine).GetProperty("World")!.SetValue(engine.Object, world);
                var fg = world.ForegroundLayout;
                var max = input.Open.Concat(input.Close).Concat(input.Cells.Select(cell => cell[3])).Max();
                var maps = Enumerable.Range(0, max + 1).Select(_ => fg.AddMap()).ToArray();
                var scenes = new Dictionary<int, Scene>();
                foreach (var cell in input.Cells)
                {
                    var (x, y, owner, id) = (cell[0], cell[1], cell[2], cell[3]);
                    if (!scenes.TryGetValue(owner, out var scene))
                    {
                        scene = fg.AddScene();
                        scenes.Add(owner, scene);
                    }
                    fg.SetScene((x & ~255, y & ~255), scene);
                    int row = y >> 5 & 7, col = x >> 5 & 7;
                    scene[row, col] ??= fg.AddBlock();
                    var block = scene[row, col];
                    block[y >> 4 & 1, x >> 4 & 1] = maps[id];
                }
                var door = new BossDoor { Origin = (input.X, input.Y) };
                var properties = JsonSerializer.SerializeToElement(new
                {
                    OpeningMaps = input.Open, ClosingMaps = input.Close
                });
                door.ApplyLevelProperties(EntitySchema.ReadProperties(
                    EntitySchema.Describe("boss_door", typeof(BossDoor)), properties));
                Assert.False(door.SinglePanel);
                int[] Read() => input.Cells.Select(c => (int)fg.GetMapFrom((c[0], c[1])).ID).ToArray();
                var before = Read();
                Assert.Equal(input.Cells.Select(c => c[3]).ToArray(), before);
                door.OnStartClosed(completedClosing: false);
                var ready = Read();
                door.OnStartOpening();
                var opened = Read();
                door.OnStartClosed(completedClosing: true);
                var restored = Read();
                all.Add(new { key = input.Key, ready, opened, restored });
            }
            var dir = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
            File.WriteAllText(Path.Combine(dir, "doors.json"), JsonSerializer.Serialize(all));
        }
        finally
        {
            singleton.SetValue(null, previous);
        }
    }
}
'''


def traces(images):
    """Isolate each placement. No engine stage boot, doors or alias state leak between inputs."""
    inputs, native = [], []
    for game in maps.GAMES:
        image = images[game]
        if asm.REVISIONS[game] != sha1(image).hexdigest():
            raise ValueError("Unexpected ROM")
        stages = maps.decode_directory(image, maps.DIRECTORIES[game])
        for stage, (_, _, placements) in enumerate(stages):
            events = [e for e in placements if e.kind == 0 and e.selector == 7]
            if not events:
                continue
            cpu = maps.DoorProbe(image, game, stage)
            entities = maps.packaged_doors(maps.layouts.LEVELS, game, stage)
            for e in events:
                result = maps.trace_door(cpu, e, entities)
                if result.package != "matched":
                    raise ValueError("Missing geometry properties")
                props = result.properties
                key = f"{game}/{stage:02d}#{e.index}"
                cells = [[x, y, owner, value] for (x, y), (owner, _), (value, _) in
                         zip(result.points, result.references, result.cells["before"], strict=True)]
                inputs.append(dict(Key=key, Rows=cpu.info.height, Cols=cpu.info.width, X=e.x, Y=e.y, Cells=cells,
                                   Open=props["OpeningMaps"], Close=props["ClosingMaps"]))
                native.append(dict(key=key, parameter=e.parameter, cells=result.cells))
    return inputs, native


def source(inputs):
    return FIXTURE.replace("__ROWS__", json.dumps(inputs, separators=(",", ":")))


def managed(inputs):
    def collect(root):
        return json.loads((root / "doors.json").read_text(encoding="utf-8"))
    return run_fixture({"NativeDoorGeometryTests.cs": source(inputs)}, "FullyQualifiedName~ResearchDoorGeometry", collect)


STEPS = {"before": "ready", "initial": "opened", "repeat": "opened", "restore": "restored"}


def differences(inputs, native, observed):
    """Compare map identity only, isolating local panels from all other scene owners."""
    counts = {g: {k: dict(local=0, remote=0) for k in STEPS} for g in maps.GAMES}
    rows = []
    for query, left, right in zip(inputs, native, observed, strict=True):
        label = query["Key"]
        if label != left["key"] or label != right["key"]:
            raise ValueError("Door placement keys differ")
        game = label.split("/")[0]
        points = query["Cells"]
        if len(points) < 6:
            raise ValueError("Missing local door reference")
        for step, callback in STEPS.items():
            values = zip(points, left["cells"][step], right[callback], strict=True)
            for i, ((x, y, owner, _), (number, material), actual) in enumerate(values):
                if type(actual) is not int or not 0 <= actual < maps.layouts.MAP_COUNT:
                    raise ValueError("Invalid managed map number")
                if number == actual:
                    continue
                counts[game][step]["remote" if i >= 6 else "local"] += 1
                rows.append([label, step, i, x, y, owner, number, material, actual])
    return counts, rows


def _hashes():
    files = {name: asm.ROOT / name for name in FILES}
    files["tools/parity/native_door_geometry.py"] = Path(__file__)
    files["tools/parity/native_door_maps.py"] = Path(maps.__file__)
    return {name: sha256(file.read_bytes()).hexdigest() for name, file in files.items()}


def report(inputs, native, observed):
    counts, changes = differences(inputs, native, observed)
    summary = []
    for game in maps.GAMES:
        cases = [c for c in inputs if c["Key"].startswith(game + "/")]
        summary.append(dict(game=game, romSha1=asm.REVISIONS[game], placements=len(cases),
                            local=len(cases) * 6, remote=sum(len(c["Cells"]) - 6 for c in cases),
                            differences=counts[game]))
    return dict(schemaVersion=1, hashes=_hashes(), fixtureSha256=sha256(source(inputs).encode()).hexdigest(),
                summary=summary, steps=STEPS,
                columns=["case", "step", "index", "worldX", "worldY", "scene", "nativeMap", "nativeMaterial", "managedMap"],
                changes=changes, observed=observed)


def recorded(images):
    data = json.loads((DEST / "comparison.json").read_text(encoding="utf-8"))
    inputs, native = traces(images)
    current = report(inputs, native, data["observed"])
    if data["hashes"] != current["hashes"] or data["fixtureSha256"] != current["fixtureSha256"]:
        raise ValueError("Door geometry inputs changed. Rerun the managed fixture and review the measurements.")
    return current


def documents(result):
    lines = [
        "# Standard vertical door geometry in XSharp", "",
        "The [native door study](../native-door-maps/README.md) measures the call sites and the "
        "collision and transfer effects. This comparison isolates all 89 placed type 0 ID `07` "
        "doors on their base stage layouts, including the secondary X3 stage 14 event stream. "
        "Each fixture starts with a separate sparse foreground containing the six edited cells "
        "and every additional owner of their native scene bytes. The initial map IDs, world "
        "positions and scene sharing come from the pinned images. Opening and closing lists come "
        "from the matching `boss_door` entity in the level package.", "",
        "## Method", "",
        "The .NET 9 fixture uses the managed `World`, `BossDoor`, `EntitySchema` and foreground "
        "geometry methods. A mock engine creates device-free scenes, following "
        "`XSharp.Tests/LocalMapChangesTests.cs`. It verifies every initial map ID, then invokes "
        "`OnStartClosed(false)`, `OnStartOpening()` and `OnStartClosed(true)`. The initial and "
        "repeat native edits are compared to the same opening sample. XSharp has one opening "
        "callback here. The six main samples use the nominal two vertical strips. Additional "
        "samples query the same in-scene coordinates at other grid positions.", "",
        "This isolates map identity. It supplies no stage script, earlier map patch, player, "
        "actor cleanup, animation clock, second simultaneous door or encounter state. It does "
        "not exercise collision in C#, scroll, application of a game profile or rendering. "
        "The native material in each difference row is the measured result at the named "
        "native step. Managed maps are constructed with matching IDs and no art.", "",
        "## Map ID differences", "",
        "| Title | Doors | Points per sample, local / remote | Before vs ready | Initial vs open | Repeat vs open | Restore vs closed |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game in result["summary"]:
        counts = [f"{v['local']} / {v['remote']}" for v in game["differences"].values()]
        lines.append(f"| {game['game']} | {game['placements']} | {game['local']} / {game['remote']} | "
                     + " | ".join(counts) + " |")
    lines.extend([
        "", "The pairs count local differences first, followed by differences at other world "
        "positions. A point reached by two independent door scenarios contributes once per "
        "scenario. All 534 local cells agree at repeated opening.", "",
        "- **Other scene owners.** In X1 stage 1, events 60 and 64 share scene `14` with a row "
        "above the doors. At (7176,423) event 60 changes the native map from 337 to 595, while "
        "the managed query remains 337. In X3 stage 10, events 105, 107, 122 and 124 have "
        "two other owners of scene `1B`. These six doors account for all 30 remote differences "
        "at both opening samples. The ROM changes the single scene definition in WRAM. "
        "`LayoutMapChanges.WriteLocalMap` copies the edited scene, and "
        "`LayoutWorldGeometry.PlaceGeometry` indexes covers by world cell.",
        "- **X3 stage 9, event 32.** Parameter `11` takes the close bypass at `01:E21D`. "
        "The six native maps stay open with material `00`. The managed callback places "
        "13,14,15 on each strip. A follow-up playback should check whether the controller "
        "actually calls this callback and whether the actor is subsequently removed.",
        "- **X3 stage 10, event 43.** Parameter `43` skips the initial call at `01:E13D`. "
        "The bottom left remains 424 while the managed opening already shows 308. Both "
        "have native material `00`. The call at `01:E18A` then writes 308.",
        "- **Readiness.** Closing the managed door on initialization differs at three door "
        "positions compared with the raw foreground. X1 stage 10 event 75 changes its right "
        "strip, X3 stage 10 event 43 changes both strips, and X3 stage 10 event 105 changes "
        "its left strip. Check preceding room patches before drawing conclusions about an "
        "actual level entry. All numbers in the event keys use decimal.", "",
        "## Reproduction", "",
        "Run `python tools/parity/native_door_geometry.py` with all three configured ROMs. "
        "The default reruns the native samples, checks source hashes and the generated fixture "
        "digest, then compares with the [recorded managed observations](comparison.json). "
        "Use `--compare-managed` to run a fresh .NET 9 measurement in a temporary tracked-source "
        "build. Add `--write` only after reviewing changed inputs and expected behavior.", "",
        "In the JSON, indices 0–5 are the local strip order. Later indices follow the alias "
        "list of the corresponding base case in the native door study. Per-case arrays in "
        "`observed` contain only map IDs. The first measurement used a reduced xUnit project "
        "with assemblies from the tracked-source build. The standard command compiles the same "
        "fixture in the temporary XSharp.Tests project.",
    ])
    text = json.dumps(result, indent=2, ensure_ascii=False)
    text = re.sub(r"\[\s*\d+(?:,\s*\d+)*\s*\]", lambda m: json.dumps(json.loads(m.group())), text)
    text = re.sub(r'\[\s*"X\d/\d+#\d+",\s*"\w+"(?:,\s*\d+)+\s*\]',
                  lambda m: json.dumps(json.loads(m.group())), text)
    return {"README.md": "\n".join(lines) + "\n", "comparison.json": text + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh managed comparison")
    images = {game: asm.load_game(game) for game in maps.GAMES}
    if args.compare_managed:
        inputs, native = traces(images)
        result = report(inputs, native, managed(inputs))
    else:
        result = recorded(images)
    asm.verify(documents(result), DEST, args.write)
    print("Verified standard-door map IDs at local and shared scene coordinates.")


if __name__ == "__main__":
    main()
