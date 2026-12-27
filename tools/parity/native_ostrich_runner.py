"""Compare the X2 runner pair and primary handoff against three managed update orders."""
import argparse

import annotated_routines as asm
import native_visit_reports as visits
from native_stream_comparison import run_managed
from test_x2_bank08_ostrich_runner import COLUMNS, FINISHED, WAIT, runner_samples


DEST = asm.ROOT / "docs/parity/native-ostrich-runner"
CASES = ("host", "jump-now", "slot-order")
HOST = "XSharp.Bosses.X2/OverdriveOstrich.cs"
SHARED = "XSharpShared/"
SOURCES = (
    "XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs",
    "XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs",
    SHARED + "Serialization/SerializableAttribute.cs", SHARED + "Util/TupleExtensions.cs",
    *(f.relative_to(asm.ROOT).as_posix() for f in sorted((asm.ROOT/SHARED/"Math/Fixed").glob("*.cs"))
      if f.name != "MathUtil.cs"),
    *(f.relative_to(asm.ROOT).as_posix() for f in sorted((asm.ROOT/SHARED/"Math/Fixed/Geometry").glob("*.cs"))),
)
FILES = (*SOURCES, HOST, "tools/parity/native_stream_comparison.py",
         "tools/parity/test_x2_boss_victory.py", "tools/parity/test_x2_bank08_ostrich_runner.py",
         "tools/parity/native_ostrich_runner.py")

PROGRAM = r"""
using System.Text.Json;
using XSharp.Bosses.X2;
using Body = XSharp.Bosses.X2.OverdriveOstrichControl;

static Body.Terrain NoTerrain(XSharp.Math.Fixed.Geometry.Vector p) => throw new Exception("Unexpected terrain");
static byte NoChoice() => throw new Exception("Unexpected draw");

foreach (string key in new [] { "host", "jump-now", "slot-order" })
{
    var control = new Body();
    var runner = new OverdriveRunnerControl();
    control.Initialize((6184, 908));
    var room = new Body.Input(6184, 908, 6048, 792, 0, Grounded: true);
    if (control.Advance(room, NoTerrain, NoChoice).Room != Body.Request.LockPlayer)
        throw new Exception("Missing player lock");
    Body.Handoff? pending = null;
    var rows = new List<int[]>();
    for (int t = 0; t < 190; ++t)
    {
        var input = room with { LogicCounter = t };
        Body.Handoff? message = null;
        if (runner.Active)
            message = key == "host" ? runner.Advance(input) : runner.Advance(input, admitChildImmediately: true);
        input = input with { ApproachResult = key == "slot-order" ? pending : message };
        pending = message;
        var update = control.Advance(input, NoTerrain, NoChoice);
        if (update.Spawn == Body.Emission.OpeningRunner)
        {
            runner.Initialize(update);
            if (key == "slot-order" && runner.Advance(input, admitChildImmediately: true).HasValue)
                throw new Exception("Unexpected initial handoff");
        }
        rows.Add([t, (int)runner.Mode, runner.Origin.X.Floor(), runner.Origin.Y.RawValue >> 8,
                  runner.Horizontal, runner.Upward, runner.Right ? 1 : 0,
                  runner.Group, runner.Frame, runner.Remaining, runner.Flags, runner.Timer, runner.Scale,
                  runner.Visible ? 1 : 0, runner.TrailTicks, runner.TrailVisible ? 1 : 0,
                  runner.Dust ? 1 : 0, runner.Sound, message.HasValue ? 1 : 0,
                  control.Mode == Body.State.Fall ? 1 : 0, control.Origin.X.Floor(),
                  control.Origin.Y.Floor(), control.Upward]);
        if (control.Mode == Body.State.Fall) break;
    }
    Console.WriteLine(JsonSerializer.Serialize(new { key, rows }));
}
"""


def check_order(text):
    boundaries = ("if (Runner.Active)", "ApproachResult = Runner.Advance(input)",
                  "var result = Control.Advance(input, Terrain, NextRandom, ResolveContacts)",
                  "case Body.Emission.OpeningRunner:", "Runner.Initialize(result)")
    start = 0
    for boundary in boundaries:
        index = text.find(boundary, start)
        if index < start:
            raise ValueError("Review managed runner order before recording")
        start = index + len(boundary)


def managed():
    check_order((asm.ROOT / HOST).read_text(encoding="utf-8-sig"))
    output = run_managed({}, SOURCES, PROGRAM)
    if [row["key"] for row in output] != list(CASES):
        raise ValueError("Missing managed runner scenario")
    return {row["key"]: row["rows"] for row in output}


def native():
    rows = runner_samples(asm.load_game("X2"))
    return [[r[k] for k in COLUMNS] for r in rows]


def summarize(rows):
    data = [dict(zip(COLUMNS, row)) for row in visits.require_visits(rows, len(rows), len(COLUMNS), first=0)]
    if len(rows) < 2 or len(rows) > 190 or data[0]["bodyX"] != 5920 or data[0]["bodyY"] != 920:
        raise ValueError("Unexpected opening origin or visit count")
    signals = [row["visit"] for row in data if row["signal"]]
    falls = [row["visit"] for row in data if row["fall"]]
    if len(signals) != 1 or falls != [len(rows)-1] or signals[0] > falls[0]:
        raise ValueError("Invalid publication or consumption")
    if data[-1]["mode"] != FINISHED or data[-1]["bodyUp"] != -768:
        raise ValueError("Missing runner retirement or body velocity")
    if any(r["mode"] < 1 or r["mode"] > FINISHED for r in data):
        raise ValueError("Unknown runner phase")
    wait = [r["visit"] for r in data if r["mode"] == WAIT]
    if not wait or wait != list(range(signals[0] - 30, signals[0])):
        raise ValueError("Unexpected wait")
    marks = [[r["visit"], r["mode"]] for t, r in enumerate(data)
             if not t or r["mode"] != data[t-1]["mode"]]
    return dict(visits=len(rows), phases=marks, command=[r["visit"] for r in data if r["command"]],
                firstWait=wait[0], signal=signals[0], fall=falls[0],
                body=[data[-1]["bodyX"], data[-1]["bodyY"], data[-1]["bodyUp"]])


def analyze(samples, observations):
    result = {"cpu": summarize(samples)}
    if set(observations) != set(CASES):
        raise ValueError("Unexpected comparison cases")
    for key in CASES:
        other = observations[key]
        entry = summarize(other)
        first = {}
        different = dict.fromkeys(COLUMNS[1:], 0)
        for left, right in zip(samples, other):
            for column, a, b in zip(COLUMNS[1:], left[1:], right[1:]):
                if a != b:
                    first.setdefault(column, dict(t=left[0], cpu=a, managed=b))
                    different[column] += 1
        result[key] = dict(**entry, compared=min(len(samples), len(other)), first=first, different=different)
    return result


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    table = []
    for key, name in (("cpu", "ROM"), ("host", "Host order"), ("jump-now", "Admit jump on transfer"),
                      ("slot-order", "Follow the three slots")):
        record = outcomes[key]
        phases = {phase: t for t, phase in record["phases"]}
        timing = [phases.get(i, "—") for i in (3, 5, 6, 7)]
        timing.extend([record["signal"], record["fall"]])
        table.append("| " + name + " | " + " | ".join(map(str, timing)) + " |")
    host = outcomes["host"]
    control = outcomes["slot-order"]
    visible = host["different"]["visible"]
    deltas = [k for k, value in control["different"].items() if value]
    if deltas != ["marker"] or control["first"]["marker"]["t"] != outcomes["cpu"]["signal"]:
        raise ValueError("Review the slot-order control before publishing")
    if host["fall"] != outcomes["cpu"]["fall"] + 1 or host["signal"] != outcomes["cpu"]["signal"] + 2:
        raise ValueError("Review the new handoff order before publishing")
    md = f"""# X2 Overdrive Ostrich opening order

[Body request](../native-code/x2/x2-shared-08e78b.md) ·
[Running actor](../native-code/x2/x2-shared-08f152.md) ·
[Jumping actor](../native-code/x2/x2-shared-08f2c9.md) ·
[Comparison](comparison.json) · [Probe](../../../tools/parity/native_ostrich_runner.py)

The managed controllers deliver the falling body **one actor visit later**
than the ROM with the body in the first slot and two free slots after it.
Both reach (6226,775) with upward rate -768. The difference first appears
on the creation visit. The ordinary ROM scan reaches the new runner immediately.

| Order | Run | Anticipation | Jump | Wait | Signal | Fall |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(table)}

## Reproducing the comparison

Use the X2 USA stage-seven placement 99 at (6184,908) and hold the
camera at (6048,792) with the grounded player at (6184,908). The room
and resource gates are ready. Visit zero begins when the primary
requests the runner, after the player lock. The global low clock is
the visit modulo 256. The comparison ends at the handoff, before the
body's first ordinary fall movement.

- The [CPU test](../../../tools/parity/test_x2_bank08_ostrich_runner.py)
  runs `$00:CEE4` through the return of the ordinary type-three scan
  before `$00:CEF1`. It drains queues, intercepts the two room command
  calls and uses the actual relocated Cx4 helper with ready status and
  zero result buffers. Other pools do not advance. There is no pixel,
  audio or hardware timing comparison.
- The [host](../../../XSharp.Bosses.X2/OverdriveOstrich.cs) advances an
  active runner before advancing the body, uses the default child
  admission argument and initializes the runner from the body output.
  The .NET 9 probe checks these call sites and runs the actual
  [runner](../../../XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs)
  and [body](../../../XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs)
  in this order, omitting unrelated scene callbacks. It does not launch
  the full engine.
- The middle control changes only the admission of the jump actor on
  transfer. The body now starts falling on the ROM visit, although the
  jump cue and publication still arrive one visit later.
- The final control also runs setup immediately on creation and retains
  the signal for the next body read. This reproduces the primary at
  `$0D18`, the runner at `$0D58` and the child at `$0D98`. When the
  child precedes the primary, the primary may read a new signal in the
  same scan. The CPU tests cover both orders.

## Reading the evidence

The host order differs on {host["different"]["x"]} runner X samples,
{host["different"]["y256"]} raw Y samples and {visible} visibility flags
over the {host["compared"]} shared visits. Counts are by field. The
additional host visit ends at the same handoff coordinates. The
slot-order control agrees through retirement except for the inactive
marker. `$00:DB5C` clears the adjacent display and marker bytes while
the managed runner retains flag 128. The host switches away from the
runner once it is inactive.

[Native rows](native.csv) carry the column names. [Managed rows](managed.csv)
prefix the same columns with the case name. Modes 1 through 8 mean setup,
delay, run, transfer, anticipation, jump, wait and finished. Positions use
integer pixels except `y256` in 1/256 pixels. The rates are signed 8.8,
positive upward for `up` and `bodyUp`. The transfer preserves the
departing runner's three-visit trail. Visibility denotes the submitted
role's in-window flag. The marker is byte `+$0F`. The scale is the raw
word, and `command` is the numeric jump request. `signal` and `fall`
are one-visit events. The final dormant coordinates are retained for
inspection.

Run `python -B tools/parity/native_ostrich_runner.py` with
`XSHARP_TEST_ROM_X2` set for the recorded comparison. Add
`--compare-managed` to compile the listed source files using .NET 9.
Use that flag with `--write` to replace the report.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, outcomes, md, hashes)
    docs["native.csv"] = visits.table(COLUMNS, samples)
    return docs


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Recording requires --compare-managed")
    rows, hashes = (managed(), None) if args.compare_managed else visits.recorded(DEST, CASES)
    asm.verify(documents(native(), rows, hashes), DEST, args.write)
    print("Checked opening cadence for the X2 runner pair and body")


if __name__ == "__main__":
    main()
