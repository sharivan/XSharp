"""Measure X2 Overdrive Ostrich motion and command ordering in eight stage-seven cases."""
import argparse

import annotated_routines as asm
import native_layouts as layouts
import native_visit_reports as visits
from native_stream_comparison import run_managed
from test_x2_bank08_ostrich_movement import CASES, COLUMNS, movement_samples


DEST = asm.ROOT / "docs/parity/native-ostrich-motion"
HOST = "XSharp.Bosses.X2/OverdriveOstrich.cs"
ENUM = "XSharpShared/Engine/Collision/CollisionData.cs"
SHARED = "XSharpShared/"
SOURCES = (
    "XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs",
    "XSharp.Bosses.X2/OverdriveTerrain.cs",
    SHARED + "Engine/Collision/SnesSlopeSurface.cs",
    SHARED + "Serialization/SerializableAttribute.cs", SHARED + "Util/TupleExtensions.cs",
    *(f.relative_to(asm.ROOT).as_posix() for f in sorted((asm.ROOT/SHARED/"Math/Fixed").glob("*.cs"))
      if f.name != "MathUtil.cs"),
    *(f.relative_to(asm.ROOT).as_posix() for f in sorted((asm.ROOT/SHARED/"Math/Fixed/Geometry").glob("*.cs"))),
)
FILES = (*SOURCES, HOST, ENUM, "tools/parity/native_stream_comparison.py", "tools/parity/native_layouts.py",
         "tools/parity/test_x2_boss_victory.py", "tools/parity/test_x2_bank01_pickups.py",
         "tools/parity/test_x2_bank07_08_crab_ostrich.py", "tools/parity/test_x2_bank08_ostrich_movement.py",
         "tools/parity/native_ostrich_motion.py")

PROGRAM = r"""
using System.Text.Json;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.OverdriveOstrichControl;

var input = JsonDocument.Parse(Console.In.ReadToEnd()).RootElement[0];
var materials = input.GetProperty("materials").Deserialize<int[][]>()!;
CollisionData Tile(int x, int y) => (CollisionData)materials[(y >> 4) - 45][(x >> 4) - 350];
static byte NoChoice() => throw new Exception("Unexpected decision draw");
foreach (var item in input.GetProperty("cases").EnumerateObject()) {
    int action = item.Value[0].GetInt32(), distance = item.Value[2].GetInt32();
    bool right = item.Value[1].GetBoolean();
    var body = new Body();
    body.Initialize((6184, 908));
    // Match an action selected before t0, without prescribing any later contacts or terrain.
    typeof(Body).GetProperty("Mode")!.SetValue(body, action == 4 ? Body.State.Run : Body.State.Hop);
    typeof(Body).GetProperty("Health")!.SetValue(body, 24);
    typeof(Body).GetProperty("Right")!.SetValue(body, right);
    var room = new Body.Input(6184 + (right ? distance : -distance), 768, 6056, 812, 0, Grounded: true);
    bool grounded = false;
    Body.Terrain Terrain(Vector p) {
        var result = OverdriveTerrain.Resolve(p, body.Velocity, body.Shape, body.Right, body.HopInFlight, Tile);
        grounded = result.Grounded;
        return result;
    }
    var rows = new List<int[]>();
    for (int t = 0; t < 211; t++) {
        var output = body.Advance(room with { LogicCounter = t }, Terrain, NoChoice);
        int mode = body.Mode switch {
            Body.State.Run => 4, Body.State.Hop => 6, Body.State.Decide => 0,
            _ => throw new Exception("Unexpected mode")
        };
        int shape = body.Shape switch {
            Body.Posture.Standing => 0xCF06, Body.Posture.Running => 0xCF10,
            Body.Posture.Airborne => 0xCF1A, _ => throw new Exception("Unexpected posture")
        };
        rows.Add([t, mode, body.Step, body.Timer, body.Horizontal, body.Upward,
                  body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8,
                  body.Frame, body.Flags, body.Remaining, shape, grounded ? 1 : 0,
                  output.Sound == 0 ? 0 : 1, output.Sound, 0]);
        if (mode == 0) break;
    }
    Console.WriteLine(JsonSerializer.Serialize(new { key = item.Name, rows }));
}
"""


def materials(image):
    """Pass only the relevant static collision materials to the in-memory comparison."""
    spec = layouts.GAMES["X2"]
    row = layouts.pointer_rows(image, spec)[7]
    layer = layouts.read_layer(layouts.Footprint(image), spec, row, False)
    scene_words = {k: layer.map_words(k) for k in range(layer.layout.count)}

    def at(x, y):
        index = (y // 16) * layer.layout.width + (x // 16)
        word = scene_words[layer.layout.grid[index]][(y % 16) * 16 + x % 16]
        return layer.materials[word]

    return [[at(x, y) for x in range(350, 419)] for y in range(45, 68)]


def managed(image):
    host = (asm.ROOT / HOST).read_text(encoding="utf-8-sig")
    if host.count("PlayCue(result.Sound)") != 1 or "OverdriveTerrain.Resolve(proposed," not in host:
        raise ValueError("Review the managed host before recording")
    source = (asm.ROOT / ENUM).read_text(encoding="utf-8-sig")
    enum = source[source.index("public enum CollisionData"):]
    # Only the enum declaration is needed. Other extensions depend on a complete engine host.
    program = PROGRAM + "namespace XSharp.Engine.Collision {\n" + enum[:enum.index("}")+1] + "\n}"
    data = run_managed({"X2": dict(cases=CASES, materials=materials(image))}, SOURCES, program)
    if [record["key"] for record in data] != list(CASES):
        raise ValueError("Changed managed scenarios")
    return {record["key"]: record["rows"] for record in data}


def native(image):
    return {case: [[r[key] for key in COLUMNS] for r in movement_samples(image, *args)]
            for case, args in CASES.items()}


def validate(case, rows):
    values = visits.require_visits(rows, len(rows), len(COLUMNS), first=0)
    data = [dict(zip(COLUMNS, row)) for row in values]
    if not data or len(rows) > 211 or data[-1]["action"] != 0:
        raise ValueError("Missing return to the decision")
    if any(r["action"] != CASES[case][0] for r in data[:-1]):
        raise ValueError("Unexpected action during charge")
    if (data[0]["x256"], data[0]["y256"]) != (6184 * 256, 908 * 256):
        raise ValueError("Unexpected placement")
    for row in data:
        ids = (row["firstCommand"], row["secondCommand"])
        if row["commandCount"] != sum(v != 0 for v in ids) or (ids[1] and not ids[0]):
            raise ValueError("Invalid command row")
    return data


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected all eight cases")
    result = {}
    for case, (action, right, distance) in CASES.items():
        cpu = validate(case, samples[case])
        managed_rows = validate(case, observations[case])
        first, counts = {}, {}
        for left, right_row in zip(cpu, managed_rows):
            for key in COLUMNS[1:]:
                if left[key] != right_row[key]:
                    first.setdefault(key, dict(t=left["t"], cpu=left[key], managed=right_row[key]))
                    counts[key] = counts.get(key, 0) + 1
        record = dict(action=action, playerX=6184 + (distance if right else -distance),
                      compared=min(len(cpu), len(managed_rows)), first=first, differences=counts)
        for name, group in (("cpu", cpu), ("managed", managed_rows)):
            record[name] = dict(
                transitions=[[r["t"], r["step"]] for i, r in enumerate(group)
                             if not i or r["step"] != group[i-1]["step"]],
                commands=[[r["t"], *[v for v in (r["firstCommand"], r["secondCommand"]) if v]]
                          for r in group if r["commandCount"]], visits=len(group))
        result[case] = record
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    lines = []
    for key, entry in result.items():
        step = {phase: t for t, phase in entry["cpu"]["transitions"]}
        counts = entry["differences"]
        lines.append(f'| {key} | {entry["playerX"]} | {step[16]} | {step[18]} | {step[0]} | '
                     f'{counts.get("shape", 0)} | {counts.get("commandCount", 0)} |')
    total = sum(v["compared"] for v in result.values())
    text = f"""# X2 Overdrive Ostrich on the stage-seven floor

[Speed changes](../native-code/x2/x2-shared-08eb87.md) ·
[Run and brake](../native-code/x2/x2-shared-08ebfd.md) ·
[Hop](../native-code/x2/x2-shared-08ecd7.md) ·
[Comparison](comparison.json) · [Probe](../../../tools/parity/native_ostrich_motion.py)

The isolated .NET 9 controller and the CPU agree on position, rates, ground
contact, action, step, timer and animation across {total:,} paired visits.
The running collision descriptor changes earlier in the ROM. Four visits
also expose a command ordering difference.

| Case | Player X | Brake | Sign change | Decide | Shape differences | Command count differences |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(lines)}

## What changes

- On each Run, the ROM installs the running descriptor at t1. The
  [controller](../../../XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs)
  keeps the standing posture through t42 and changes on t43. These are
  42 differences in each of six runs, all before the first movement.
- On Hop, the child step reads the preceding ground flag at t86 on the
  right and t90 on the left. The landing request at `$08:EDC4` precedes
  movement. The pass of 32 or more pixels then permits braking at
  `$08:ED2D`. Both calls reach the CPU queue in order, `$70` then `$72`.
  The controller returns only `$72` in its single Sound field.
- The marker cases put the post-movement body exactly 32 pixels past the
  player at t61. The running marker at `$08:F4A7` and the brake at
  `$08:EC53` give the same ordered pair. In the two controls one pixel
  farther ahead, the requests occur on t61 and t62 respectively and agree.
  These observations concern numeric CPU commands only.

## Reproduction and limits

Stage 7 event 99 supplies (6184,908). Visit zero starts Run or Hop at
step zero, HP 24, with the actor already facing the player. The camera is
(6056,812). Hold player Y at 768 to isolate the motion. The real CPU body
and terrain run from `$00:D211` with the stage foreground expanded in
memory. The .NET fixture initializes the selected action, health and
direction before the first visit. It calls the real controller and
[terrain resolver](../../../XSharp.Bosses.X2/OverdriveTerrain.cs) with
the same static material cells. The material lookup replaces the scene
host. Only the enum declaration is needed from CollisionData.cs.

The probe excludes player motion, combat response, other actors, rendering
and device output. The command comparison ends at the ring and at the
controller return. Queue consumption and playback are outside this test.

The [CPU table](native.csv) names the columns shared by the [controller
table](managed.csv). Both start with a case key. The CPU table includes
the header. Positions and rates are in 1/256 pixels, positive right and
up for rates. The shape column uses the decimal bank-relative pointer
for both sides. Grounded is the last terrain result. Commands use zero
for an empty field.

Run `python -B tools/parity/native_ostrich_motion.py` with
`XSHARP_TEST_ROM_X2` set. Use `--compare-managed` to rebuild the fixture.
Adding `--write` to that command replaces the recorded comparison.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, result, text, hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([key, *row] for key in CASES for row in samples[key]))
    return docs


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Recording requires --compare-managed and a fresh .NET run")
    image = asm.load_game("X2")
    rows, hashes = (managed(image), None) if args.compare_managed else visits.recorded(DEST, CASES)
    asm.verify(documents(native(image), rows, hashes), DEST, args.write)
    print(f"Checked {len(CASES)} X2 charge scenarios")


if __name__ == "__main__":
    main()
