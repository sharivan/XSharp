"""Feed native terrain contacts and decisions to the X1 Armored Armadillo controller."""
import argparse
from hashlib import sha256
import json
import re

import annotated_routines as asm
from native_stream_comparison import run_managed


DEST = asm.ROOT / "docs/parity/native-armadillo-visits"
ENTITY = "XSharp.Bosses.X1/Armadillo.cs"
CONTROLLER = "XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs"
FILES = [CONTROLLER, "XSharpShared/Serialization/SerializableAttribute.cs"]
SCENARIOS = [(stage, seed) for stage in (3, 11) for seed in (0, 9)]
PROGRAM = r"""
using System.Text.Json;
using XSharp.Bosses.X1;
using Phase = XSharp.Bosses.X1.ArmoredArmadilloState;

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var scenario in doc.RootElement[0].EnumerateArray()) {
    int stage = scenario.GetProperty("stage").GetInt32();
    int seed = scenario.GetProperty("seed").GetInt32();
    var control = new ArmoredArmadilloControl();
    var service = new Services(control);
    var rows = new List<object>();
    foreach (var v in scenario.GetProperty("inputs").EnumerateArray()) {
        var before = control.State;
        int visit = v[0].GetInt32();
        service.Reset(v[4].GetInt32(), v[5].GetByte());
        var input = new ArmoredArmadilloInput(v[1].GetInt32(), v[2].GetInt32(), v[3].GetInt32(),
            OddGameplayTick:(visit&1)!=0, Refight:stage==11,
            FreeShotSlots:before is Phase.Volley or Phase.Counter ? 8 : 0) { Frame=service };
        var result = control.Step(input);
        service.Entry(before);
        var both = service.Triggers;
        rows.Add(new {visit, state=control.State.ToString(), vx=control.VelocityX, vy=control.VelocityY,
            moveX=result.MoveX, moveY=result.MoveY, probeTerrain=result.ProbeTerrain ? 1:0,
            health=control.Health, shotsLeft=control.ShotsLeft, fired=result.Fired ? 1:0,
            impact=service.Impacts, impactX=service.Dx, impactY=service.Dy,
            shakeX=both.Item1, shakeY=both.Item2, order=service.Order});
    }
    Console.WriteLine(JsonSerializer.Serialize(new {stage,seed,rows}));
}

class Trigger {
    public int Ticks;
    public void Begin(int duration, int amplitude, int rate) { Ticks=duration; }
}

class Services(ArmoredArmadilloControl Control) : IArmadilloFrame {
    readonly Trigger horizontal=new(), vertical=new();
    public (int,int) Triggers => (horizontal.Ticks,vertical.Ticks);
    ArmoredArmadilloContacts contact;
    byte decision;
    public int Dx,Dy,Impacts;
    public string Order="";
    public void Reset(int c, byte roll) {
        horizontal.Ticks=vertical.Ticks=Dx=Dy=Impacts=0;
        Order=""; contact=(ArmoredArmadilloContacts)c; decision=roll;
    }
    public void Entry(Phase before) {
        // @ENTRY
    }
    public byte Draw() { Order+="D"; return decision; }
    public ArmoredArmadilloContacts Move(in ArmoredArmadilloResult step) => contact;
    public ArmoredArmadilloInput CheckWeapons(in ArmoredArmadilloInput input, in ArmoredArmadilloResult step) => input;
    public void Impact(int dx,int dy) {
        Order+="I"; ++Impacts; Dx=dx; Dy=dy;
        // @IMPACT
    }
}
"""


def impact_gate(text):
    """Use the body from immediately after debris creation through the end of Impact."""
    matches = re.findall(r"void IArmadilloFrame\.Impact\(int dx, int dy\)\s*\{([^{}]*)\}", text)
    if len(matches) != 1 or matches[0].count("ArmadilloFragment.BreakRock(") != 1:
        raise ValueError("Review the impact method")
    boundary = matches[0].index("ArmadilloFragment.BreakRock(")
    body = matches[0][matches[0].index(";", boundary)+1:].strip()
    if not body or "Engine." in body:
        raise ValueError("Unexpected impact dependencies")
    return body


def entry_triggers(text):
    """Retain the vertical requests in OnThink that are outside IArmadilloFrame.Impact."""
    first = re.findall(r"if \(before == Phase\.Admission\)\s*\{[^{}]*?(vertical\.Begin\([0-9, ]+\);)[^{}]*?\}", text)
    second = re.findall(r"if \(before == Phase\.Rebound && Control\.State == Phase\.Settle\) vertical\.Begin\([0-9, ]+\);", text)
    if len(first) != 1 or len(second) != 1:
        raise ValueError("Review the admission and rebound requests")
    return "if (before == Phase.Admission) " + first[0] + "\n        " + second[0]


def inputs(stage, seed, trace):
    x, y = (5328, 2568) if stage == 3 else (464, 520)
    player = x - 56
    rows = []
    for row in trace:
        rows.append([row["visit"], x, y, player, row["contacts"], row["decisionRoll"]])
        x, y = row["x"] >> 8, row["y"] >> 8
    return dict(stage=stage, seed=seed, inputs=rows)


def managed(traces):
    # Console input contains only visit, coordinates, contacts and decision nibble.
    cases = {f"{s}-{seed}": inputs(s, seed, t) for (s, seed), t in traces.items()}
    text = (asm.ROOT/ENTITY).read_text(encoding="utf-8-sig")
    program = PROGRAM.replace("// @IMPACT", impact_gate(text)).replace("// @ENTRY", entry_triggers(text))
    result = run_managed({"X1": list(cases.values())}, FILES, program)
    return {(r["stage"], r["seed"]): r["rows"] for r in result}


COLUMNS = ("visit", "state", "vx", "vy", "moveX", "moveY", "probeTerrain", "health", "shotsLeft",
           "fired", "impact", "impactX", "impactY", "shakeX", "shakeY")
WATCH = [*FILES, ENTITY, "tools/parity/test_x1_armadillo.py", "tools/parity/native_armadillo_visits.py"]


def native(image):
    from test_x1_armadillo import armadillo_trace
    return {k: armadillo_trace(image, *k) for k in SCENARIOS}


def validate(samples, *, controller):
    if set(samples) != set(SCENARIOS):
        raise ValueError("Expected both room placements with both decision paths")
    for rows in samples.values():
        if len(rows) != 480:
            raise ValueError("Expected 480 visits")
        for i, r in enumerate(rows, 1):
            if r.get("visit") != i or not re.fullmatch("[A-Za-z]+", r.get("state", "")):
                raise ValueError("Invalid state or visit order")
            if any(type(r.get(key)) is not int for key in COLUMNS if key != "state"):
                raise ValueError("Expected integer observations")
            if controller and not re.fullmatch("[ID]*", r.get("order", "?")):
                raise ValueError("Unknown controller service call")


def comparison(traces, observations, hashes=None):
    validate(traces, controller=False)
    validate(observations, controller=True)
    if hashes is None:
        hashes = {f: sha256((asm.ROOT/f).read_bytes()).hexdigest() for f in WATCH}
    sessions = []
    for key in SCENARIOS:
        src, dst = traces[key], observations[key]
        def digest(rows):
            encoded = json.dumps(rows, sort_keys=True, separators=(",", ":")).encode()
            return sha256(encoded).hexdigest()
        changes, impacts, states = [], [], []
        for r, managed_row in zip(src, dst, strict=True):
            i = r["visit"]
            if not states or states[-1]["state"] != r["state"]:
                states.append(dict(visit=i, state=r["state"]))
            for k in COLUMNS:
                if r[k] != managed_row[k]:
                    changes.append(dict(visit=i, field=k, native=r[k], managed=managed_row[k]))
            if r["impact"] or managed_row["impact"]:
                impacts.append(dict(visit=i, state=r["state"], offset=[r["impactX"], r["impactY"]],
                                    nativeDraws=r["draws"], decision=r["decisionRoll"],
                                    order=managed_row["order"], request=[r["shakeX"], r["shakeY"]],
                                    managed=[managed_row["shakeX"], managed_row["shakeY"]]))
        sessions.append(dict(stage=key[0], seed=key[1], nativeDigest=digest(src),
                             inputDigest=digest(inputs(*key, src)), managedDigest=digest(dst),
                             visits=len(src), states=states, impacts=impacts, changes=changes))
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], inputs=hashes, scenarios=sessions)


def encode(rows):
    import csv
    import io
    result = io.StringIO(newline="")
    writer = csv.writer(result, lineterminator="\n")
    writer.writerow(("stage", "seed", *COLUMNS, "order"))
    for stage, seed in SCENARIOS:
        for r in rows[stage, seed]:
            writer.writerow([stage, seed, *(r[k] for k in COLUMNS), r["order"]])
    return result.getvalue()


def decode(text):
    import csv
    import io
    reader = csv.DictReader(io.StringIO(text))
    if reader.fieldnames != ["stage", "seed", *COLUMNS, "order"]:
        raise ValueError("Unexpected controller table")
    result = {k: [] for k in SCENARIOS}
    for r in reader:
        key = (int(r.pop("stage")), int(r.pop("seed")))
        if key not in result or None in r or None in r.values():
            raise ValueError("Bad controller row")
        result[key].append({k: v if k in ("state", "order") else int(v) for k, v in r.items()})
    validate(result, controller=True)
    return result



def documents(traces, observations, hashes=None):
    report = comparison(traces, observations, hashes)
    lines = [
        "# Armored Armadillo from admission to the opening attack", "",
        "The [observations](managed.csv) are visits to the XSharp controller. The [comparison](comparison.json) "
        "lists all differences against the X1 USA v1.0 probes, with hashes of the inputs, complete "
        "native traces and managed output. This is a controller test with native terrain results supplied.", "",
        "| Stage | Initial RNG word | Visits | Native impact calls | Motion or state differences | Shake differences |",
        "| --- | --- | ---: | ---: | ---: | ---: |"]
    for scenario in report["scenarios"]:
        deltas = scenario["changes"]
        shake = sum(d["field"].startswith("shake") for d in deltas)
        native_impacts = sum(r["impact"] for r in traces[scenario["stage"], scenario["seed"]])
        lines.append(f"| {scenario['stage']:02X} | {scenario['seed']} | {scenario['visits']} | "
                     f"{native_impacts} | {len(deltas)-shake} | {shake} |")
    lines += [
        "", "## Controlled inputs", "",
        "Load the two original foreground layouts and event 14 hex placements. Start at (5328,2568) "
        "or (464,520) respectively, keep player X at spawn X minus 56 and use an odd first tick. "
        "There are no player attacks. The native fixture holds the camera, bypasses body contact "
        "and leaves allocated debris slots occupied. It enters the original actor dispatcher each visit. "
        "See the [entry](../native-code/x1/x1-shared-83b2a4.md), [roll decision](../native-code/x1/x1-shared-83b4cd.md) "
        "and [volley](../native-code/x1/x1-shared-83b6d2.md).", "",
        "The managed fixture compiles `ArmoredArmadilloControl.Step` with the reviewed source. It "
        "gives the controller the previous native integer center, current contact bits and decision "
        "nibble. Stage 0B selects the rematch. Eight shot slots are available for the attack check. "
        "The CPU determines terrain and RNG independently. No engine collision resolver, debris "
        "simulation, real camera movement or RNG stream is being compared. `vx`, `vy` and attempted "
        "`moveX` and `moveY` are signed subpixels with Y positive up. The caller's floor latch "
        "survives the rebound even on a visit without a new terrain probe.", "",
        "## Impact order", "",
        "The service records I for an impact and D for a decision draw. It compiles the condition "
        "following debris creation in `IArmadilloFrame.Impact` and the two entry shake requests "
        "from `Armadillo.cs`. The impact callback observes the controller state at call time. "
        "The table shows the final state for the visit. The draw column counts all native draws, "
        "including debris. Shake columns give the requested duration in X and Y order.", "",
        "| Stage | Seed | Visit | Final state | Offset | Native draws | C# order | Native shake | C# shake |",
        "| --- | ---: | ---: | --- | --- | ---: | --- | --- | --- |"]
    for scenario in report["scenarios"]:
        for r in scenario["impacts"]:
            lines.append(f"| {scenario['stage']:02X} | {scenario['seed']} | {r['visit']} | {r['state']} | "
                         f"{r['offset']} | {r['nativeDraws']} | {r['order']} | {r['request']} | {r['managed']} |")
    lines.extend([
        "", "The discriminating case is visit 360 with the zero seed. The wall impact precedes the "
        "decision at `$83:B4CD`. The native opening path omits `$84:A311`. With seed 9 the same "
        "impact leads to Ricochet. On the floor at visit 422 the decision is made before impact. "
        "Preserve the ordering of debris draws if changing the shake decision. A changed effect "
        "pool can affect subsequent draws.", "",
        "## Verification", "",
        "Run `python -B tools/parity/native_armadillo_visits.py` with the pinned X1 image to compare "
        "the current native traces with the recorded C# visits. Use `--compare-managed` to repeat "
        "the .NET 9 measurement and `--compare-managed --write` to publish a reviewed update.", ""])
    return {"README.md": "\n".join(lines), "comparison.json": json.dumps(report, indent=2)+"\n",
            "managed.csv": encode(observations)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Recording requires .NET")
    traces = native(asm.load_game("X1"))
    if args.compare_managed:
        observations, hashes = managed(traces), None
    else:
        observations = decode((DEST/"managed.csv").read_text(encoding="utf-8"))
        hashes = json.loads((DEST/"comparison.json").read_text(encoding="utf-8"))["inputs"]
    docs = documents(traces, observations, hashes)
    for case in json.loads(docs["comparison.json"])["scenarios"]:
        print(case["stage"], case["seed"], case["changes"][:4])
    asm.verify(docs, DEST, args.write)


if __name__ == "__main__":
    main()
