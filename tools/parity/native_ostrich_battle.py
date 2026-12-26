"""Compare X2 Overdrive Ostrich battle entry at stage seven with the managed controllers and HUD guard."""
import argparse
from textwrap import dedent

import annotated_routines as asm
import native_ostrich_motion as motion
import native_visit_reports as visits
from native_stream_comparison import run_managed
from test_x2_bank08_ostrich_opening import COLUMNS, opening_samples, opening_start


DEST = asm.ROOT / "docs/parity/native-ostrich-battle"
CASES = ("host", "slot-order")
RUNNER = "XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs"
SOURCES = (*motion.SOURCES, RUNNER)
FILES = (*motion.FILES, RUNNER, "tools/parity/test_x2_bank08_ostrich_runner.py",
         "tools/parity/test_x2_bank08_ostrich_opening.py", "tools/parity/native_ostrich_battle.py")

PROGRAM = r"""
using System.Text.Json;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.OverdriveOstrichControl;

var data = JsonDocument.Parse(Console.In.ReadToEnd()).RootElement[0];
var materials = data.GetProperty("materials").Deserialize<int[][]>()!;
CollisionData Tile(int x, int y) => (CollisionData)materials[(y >> 4) - 45][(x >> 4) - 350];
static void PlayCue(int id) { }
static void InitializeHealth(int hp) { }
foreach (string key in new [] { "host", "slot-order" }) {
    var Control = new Body();
    var Runner = new OverdriveRunnerControl();
    var HealthHUD = new Gauge();
    Control.Initialize((6184, 908));
    var room = new Body.Input(6184, 908, 6048, 792, 0, Grounded: true, MusicEnabled: true);
    int draws = 0;
    byte NextRandom() { draws++; return 0; }
    Body.Terrain Terrain(Vector p) =>
        OverdriveTerrain.Resolve(p, Control.Velocity, Control.Shape, Control.Right, Control.HopInFlight, Tile);
    if (Control.Advance(room, Terrain, NextRandom).Room != Body.Request.LockPlayer)
        throw new Exception("Missing initial lock");
    Body.Handoff? pending = null;
    var rows = new List<int[]>();
    for (int t = 0; t < 460; ++t) {
        var input = room with { LogicCounter = t };
        if (key == "host") {
            /*RUNNER*/
        } else {
            input = input with { ApproachResult = pending };
            pending = Runner.Active ? Runner.Advance(input, admitChildImmediately: true) : null;
        }
        draws = 0;
        var result = Control.Advance(input, Terrain, NextRandom);
        if (result.Spawn == Body.Emission.OpeningRunner) {
            Runner.Initialize(result);
            if (key == "slot-order" && Runner.Advance(input, admitChildImmediately: true).HasValue)
                throw new Exception("Unexpected initial handoff");
        }
        /*GAUGE*/
        int step = Control.Mode switch {
            Body.State.Approach => 2, Body.State.Fall => 4, Body.State.Land => 6, Body.State.Turn => 8,
            Body.State.Call => 10, Body.State.Hold => 12, Body.State.Fill => 14, Body.State.Run => 0,
            _ => throw new Exception("Unexpected phase")
        };
        rows.Add([t, step, Control.Timer, Control.Origin.X.Floor(), Control.Origin.Y.RawValue >> 8,
                  Control.Upward, Control.Right ? 1 : 0, Control.Health, Control.Frame, Control.Flags,
                  Control.Remaining, result.Sound, draws, HealthHUD.Visible ? 1 : 0,
                  result.Room == Body.Request.StartBattle ? 1 : 0]);
        if (result.Room == Body.Request.StartBattle) break;
    }
    Console.WriteLine(JsonSerializer.Serialize(new {key, rows}));
}
sealed class Gauge {
    public bool Visible { get; set; }
}
"""


def host_program():
    """Compile the actual host runner update and gauge branch against simple command sinks."""
    host = (asm.ROOT / motion.HOST).read_text(encoding="utf-8-sig")
    markers = (
        "HealthHUD.Visible = false;", "if (Runner.Active)", "var result = Control.Advance(input,",
        "case Body.Emission.OpeningRunner:", "Runner.Initialize(result);",
        "if (Control.Mode is Body.State.Fill or Body.State.Hold", "HealthHUD.Visible = Control.Mode",
    )
    starts = [host.index(key) for key in markers]
    if starts != sorted(starts) or host.count("HealthHUD.Visible") != 2:
        raise ValueError("Review host order and gauge conditions")
    runner = dedent(host[starts[1]:starts[2]]).strip()
    health = dedent(host[starts[5]:host.index("}", starts[6]) + 1]).strip()
    source = (asm.ROOT / motion.ENUM).read_text(encoding="utf-8-sig")
    enum = source[source.index("public enum CollisionData"):]
    return (PROGRAM.replace("/*RUNNER*/", runner).replace("/*GAUGE*/", health)
            + "namespace XSharp.Engine.Collision {\n" + enum[:enum.index("}") + 1] + "\n}")


def managed(image):
    data = run_managed({"X2": dict(materials=motion.materials(image))}, SOURCES, host_program())
    if [r["key"] for r in data] != list(CASES):
        raise ValueError("Unexpected runner cases")
    return {r["key"]: r["rows"] for r in data}


def native(image):
    return [[r[k] for k in COLUMNS] for r in opening_samples(opening_start(image))]


def validate(rows):
    values = visits.require_visits(rows, len(rows), len(COLUMNS), first=0)
    data = [dict(zip(COLUMNS, row)) for row in values]
    if not data or len(rows) > 460 or sum(r["battle"] for r in data) != 1 or not data[-1]["battle"]:
        raise ValueError("Missing or early release")
    if any(r["step"] == 0 or r["battle"] for r in data[:-1]) or data[-1]["step"] != 0:
        raise ValueError("Unexpected entry to Run")
    if any(r[k] not in (0, 1) for k in ("battle", "hud", "right") for r in data):
        raise ValueError("Invalid flags")
    if data[0]["hud"] or not data[-1]["hud"] or any(a["hud"] > b["hud"] for a, b in zip(data, data[1:])):
        raise ValueError("Missing or intermittent gauge")
    if data[0]["hp"] or data[-1]["hp"] != 32 or any(b["hp"] - a["hp"] not in (0, 1)
                                                   for a, b in zip(data, data[1:])):
        raise ValueError("Incomplete HP fill")
    return data


def milestones(rows):
    return dict(
        steps=[[r["visit"], r["step"]] for i, r in enumerate(rows) if not i or r["step"] != rows[i-1]["step"]],
        firstGauge=next(r["visit"] for r in rows if r["hud"]),
        gains=[b["visit"] for a, b in zip(rows, rows[1:]) if b["hp"] != a["hp"]],
        release=rows[-1]["visit"], draws=[[r["visit"], r["draws"]] for r in rows if r["draws"]],
        commands=[[r["visit"], r["command"]] for r in rows if r["command"]])


def analyze(samples, observations):
    if set(observations) != set(CASES):
        raise ValueError("Expected both update orders")
    cpu = validate(samples)
    result = {"cpu": milestones(cpu)}
    for key in CASES:
        actual = validate(observations[key])
        first, counts = {}, {}
        for left, right in zip(cpu, actual):
            for column in COLUMNS[1:]:
                if left[column] != right[column]:
                    first.setdefault(column, dict(t=left["visit"], cpu=left[column], managed=right[column]))
                    counts[column] = counts.get(column, 0) + 1
        result[key] = dict(compared=min(len(cpu), len(actual)), first=first, differences=counts,
                           **milestones(actual))
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    lines = []
    for key in ("cpu", *CASES):
        entry = result[key]
        stage = {step: t for t, step in entry["steps"]}
        lines.append(f'| {key} | {stage[4]} | {stage[6]} | {stage[8]} | {stage[10]} | {stage[12]} | '
                     f'{stage[14]} | {entry["gains"][0]} | {entry["gains"][-1]} | {entry["release"]} | '
                     f'{entry["firstGauge"]} |')
    text = f"""# X2 Overdrive Ostrich battle entry

[Runner handoff](../native-ostrich-runner/README.md) ·
[Landing](../native-code/x2/x2-shared-08e887.md) ·
[Fill and release](../native-code/x2/x2-shared-08e8fe.md) ·
[Comparison](comparison.json) · [Probe](../../../tools/parity/native_ostrich_battle.py)

The stage-seven actor hands off one visit later in host order. That delay
survives the landing, two animation changes, a 60-visit hold and all 32 HP
increments. Processing the two later slots in their allocation visits and
deferring the body read one scan aligns every paired controller field
except the gauge test.

| Order | Fall | Land | Turn | Call | Hold | Fill | HP 1 | HP 32 | Run requested | Gauge |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(lines)}

## Two different gauge conditions

The ROM stores D at `$1F1F` on the first Fall visit. The same pass enters
`$00:D708`, writes the empty gauge and reserves 24 slots in the CPU-side
list, up from 16. With the same slot order, the managed visibility rule
waits until Fill. That leaves {result["slot-order"]["differences"].get("hud", 0)}
visits when the CPU submits the empty gauge and the managed property is
false. On the first HP gain at t380 the low byte of `+$27` becomes
`$81` and the HUD pass clears it to 1. On t442 it changes from `$A0`
to 32. Two visits later the equality test orders Run.

The gauge column compares a CPU submission with a visibility assignment.
The probe has no video output. Inspect both scenes before drawing
conclusions about pixels, palette or presentation latency.

## Reproduction

Stage 7 event 99 starts at (6184,908). Hold the grounded player at that
position and the camera at (6048,792). Use the prior player lock, no
pending graphics work and the first free later slots. Take visit zero as
the first room-ready body update. The [CPU test](../../../tools/parity/test_x2_bank08_ostrich_opening.py)
runs the real type-three scan at `$00:CEE4` and the HUD at `$00:D25A`.
The CPU clock starts at zero and the random word at `$0D37`. The control
counts calls using a callback that returns zero. Both draw once at visits
200, 208, 216, 224 and 232. Particle positions are outside the comparison.

The .NET 9 assembly uses the real body and runner controllers and the
stage material lookup of the [motion test](../native-ostrich-motion/README.md).
It compiles the runner update and gauge branch from
[OverdriveOstrich.OnThink](../../../XSharp.Bosses.X2/OverdriveOstrich.cs).
A boolean replaces the gauge object. Cue playback and the host HP copy
are inert. Room requests are observed at the controller, without running
the player, contact pass or scene manager. The slot-order case changes
only runner scheduling. The separate [pad-eight route](../../../tools/parity/test_x2_ostrich_rematch.py)
continues through the first Run and native camera clamp in stage twelve.

The [native table](native.csv) names the columns of the [managed
table](managed.csv), which starts each row with the case key. Y and
upward velocity use 1/256 pixels. X is in pixels. Step is the even
dispatch offset, zero on release. Command is the primary body's queue
ID after handoff, zero for no request. The battle column records the
release call. Counts compare visits present on both sides and list each
release independently.

Run `python -B tools/parity/native_ostrich_battle.py` with
`XSHARP_TEST_ROM_X2` set. Add `--compare-managed` for a fresh .NET
run and `--write` with that option to replace the recording.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, result, text, hashes)
    docs["native.csv"] = visits.table(COLUMNS, samples)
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
    print(f"Checked {len(CASES)} X2 opening orders")


if __name__ == "__main__":
    main()
