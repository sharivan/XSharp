"""Measure the event that precedes Weapon.Hit independently of post-update contact."""
import argparse
from hashlib import sha256
import json

import annotated_routines as asm
import native_croaker_hit as hit
import native_managed_replay as replay
import native_visit_reports as visits


DEST = asm.ROOT/"docs/parity/native-croaker-callbacks"
CS_NAME = "X2CroakerCallbackResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2CroakerCallback"
CASES = tuple(k.replace("croaker-hit-", "croaker-listener-") for k in hit.CASES)


def fixture():
    """Retain every original sample. Attach public event listeners before the first update."""
    source = hit.FIXTURE.replace("CroakerHit", "CroakerCallback").replace("croaker-hit-", "croaker-listener-")
    anchors = {
        "        Weapon? shot = null;": r"""        Weapon? shot = null;
        int[] trace = new int[6];
        void Observe(Entity source, Entity other, int kind)
        {
            if (!ReferenceEquals(source, shot) || (other != body && other != child)) return;
            int i = other == body ? 0 : 3;
            Assert.Equal(0, trace[i]);
            trace[i] = kind;
            trace[i+1] = ((Weapon) source).Damage.Floor();
            trace[i+2] = ((Enemy) other).Health.Floor();
        }""",
        "            clock.SetValue(engine,": """            trace = [0, -1, -1, 0, -1, -1];
            clock.SetValue(engine,""",
        "                shot = ((EntityReference<Weapon>)reference).Target;": r"""                shot = ((EntityReference<Weapon>)reference).Target;
                shot.StartTouchEvent += (s, e) => Observe(s, e, 1);
                shot.TouchingEvent += (s, e) => Observe(s, e, 2);
                shot.EndTouchEvent += (s, e) => Observe(s, e, 3);""",
        "owner.Origin.Y.Floor()]);": "owner.Origin.Y.Floor(), .. trace]);",
    }
    for anchor, replacement in anchors.items():
        if source.count(anchor) != 1:
            raise ValueError(f"Review the monitored charge fixture at {anchor!r}")
        source = source.replace(anchor, replacement)
    return source


FIXTURE = fixture()


def project(rows):
    """Split the full original records from six appended event fields for each update."""
    if set(rows) != set(CASES):
        raise ValueError("Incomplete event observations")
    projection, signals = {}, {}
    for key, candidate in zip(hit.CASES, CASES, strict=True):
        edge = key == hit.EDGES
        runs = visits.require_visits(rows[candidate], 65 if edge else 50, 61 if edge else 21, -32 if edge else 1)
        projection[key], signals[key] = [], []
        for row in runs:
            plain = [row[0]]
            for part in range(3 if edge else 1):
                i = 1 + 20*part
                plain.extend(row[i:i+14])
                for role, pos in enumerate((i+14, i+17)):
                    code, damage, hp = row[pos:pos+3]
                    if code == 0:
                        if (damage, hp) != (-1, -1):
                            raise ValueError("Fields without a callback")
                        continue
                    if code not in (1, 2, 3) or not (0 <= damage <= 255 and 0 <= hp <= (3 if role else 12)):
                        raise ValueError("Invalid callback")
                    signals[key].append([row[0], part+4 if edge else row[0], role, code, damage, hp])
            projection[key].append(plain)
    return projection, signals


def trial():
    """Compare every instrumented record to an independent run of the same input in the same build."""
    baseline, _ = visits.recorded(hit.DEST, hit.CASES)
    family = replay.Family("croaker_hit", hit.CS_NAME, hit.FIXTURE, hit.FILTER, baseline)
    before = replay.input_stamp()
    sources = {CS_NAME: FIXTURE, hit.CS_NAME: hit.FIXTURE}
    selection = "|".join((FILTER, hit.FILTER))
    measured = replay.run_fixture(sources, selection, lambda root: visits.read_cases(root, (*hit.CASES, *CASES)),
                                  enemy_definitions=True)
    if before != replay.input_stamp():
        raise ValueError("Checkout changed during measurement")
    observed = {key: measured[key] for key in hit.CASES}
    projection, events = project({k: measured[k] for k in CASES})
    if projection != observed:
        raise ValueError("Event listeners changed an observed field")
    report = dict(inputs=before, **replay.compare([family], observed))
    return json.loads(json.dumps(report)), observed, events


REVISIONS = (
    "6296622899fcf110fd7c283d3690fdb74bfbf6eb",
    "9f2202ec9ca39d769e520d500b596e77d3335668",
    "37ae8f919509229673ad2fb1a92e15b66ef35a63",
    "cd6a24c2a851480eee2a05b22ff80e66a90ff3db",
    "3f93d11eb3f284115c2bde14851f55d47fb7319e",
)
ORDER = [rev[:8] for rev in REVISIONS]
PARENT, CHANGE = ORDER[1:3]
EVENT_COLUMNS = ["revision", "case", "sample", "visit", "receiver", "event", "damage", "hp"]


def _family():
    original, _ = visits.recorded(hit.DEST, hit.CASES)
    return replay.Family("croaker_hit", hit.CS_NAME, hit.FIXTURE, hit.FILTER, original)


def trial_rows(receivers, tag):
    """Recover the instrumented rows, including an explicit absence on each silent visit."""
    signals = receivers["events"][tag]
    plain = receivers["visits"][tag]
    records = {}
    for k, n in zip(hit.CASES, CASES, strict=True):
        extra = {}
        for sample, t, role, event, damage, hp in signals[k]:
            if role not in (0, 1) or (sample, t, role) in extra or not event:
                raise ValueError("Duplicate or invalid receiver event")
            extra[sample, t, role] = [event, damage, hp]
        records[n] = []
        for item in plain[k]:
            row = [item[0]]
            for i in range(3 if k == hit.EDGES else 1):
                row.extend(item[1+14*i:15+14*i])
                t = 4+i if k == hit.EDGES else item[0]
                for role in (0, 1):
                    row.extend(extra.pop((item[0], t, role), [0, -1, -1]))
            records[n].append(row)
        if extra:
            raise ValueError("Event outside the observation")
    return records


def read():
    """Read raw measurements separately from the derived tables and event checks."""
    import csv
    later = {k: [] for k in hit.CASES}
    for row in csv.reader((DEST/"later.csv").read_text().splitlines()):
        key, *values = row
        later[key].append(list(map(int, values)))
    events = {tag: {k: [] for k in hit.CASES} for tag in (PARENT, CHANGE)}
    rows = csv.reader((DEST/"events.csv").read_text().splitlines())
    if next(rows) != EVENT_COLUMNS:
        raise ValueError("Changed callback fields")
    for tag, key, *values in rows:
        events[tag][key].append(list(map(int, values)))
    reports = {tag: json.loads((DEST/(tag+".json")).read_bytes()) for tag in ORDER}
    original = _family().recorded
    measurements = {tag: original if tag in ORDER[:2] else later for tag in ORDER}
    return dict(reports=reports, visits=measurements, events=events)


def verify(data):
    f = _family()
    reports, measures, events = (data[k] for k in ("reports", "visits", "events"))
    if set(reports) != set(ORDER) or set(measures) != set(ORDER) or set(events) != {PARENT, CHANGE}:
        raise ValueError("Incomplete build comparison")
    inputs = {}
    for tag in ORDER:
        row = reports[tag]
        source = inputs[tag] = row["inputs"]
        observations = measures[tag]
        expected = json.loads(json.dumps(replay.compare([f], observations)))
        if row != dict(inputs=source, **expected):
            raise ValueError(f"Different replay at {tag}")
        if expected["changed"] != (0 if tag in ORDER[:2] else 8):
            raise ValueError(f"Unexpected group of changed cases at {tag}")
        if observations != measures[PARENT if tag in ORDER[:2] else CHANGE]:
            raise ValueError("Changed visits beyond the measured switch")
        for k in hit.TRIALS:
            hit._trial(observations[k], True)
        hit._sweep(observations[hit.EDGES], True)
        if tag in events:
            if project(trial_rows(data, tag)) != (observations, events[tag]):
                raise ValueError("Callback projection changed the controls")
    if len({s["sha256"] for s in inputs.values()}) != len(ORDER):
        raise ValueError("Repeated source stamp")
    return inputs


def profiles(series):
    """Anchor three labels to the existing catalog of managed source fingerprints."""
    data = read()
    inputs = verify(data)
    for tag, label in ((ORDER[0], "historical"), (ORDER[3], "current"), (ORDER[4], "integration")):
        if inputs[tag] != series[label]["inputs"]:
            raise ValueError(f"Changed {tag} source set")
    return ["", "## Croaker Hopper and automatic weapon contacts", "",
            "The [historical visits](../native-croaker-hit/README.md) retain the eight outputs of "
            "`62966228`. The [callback measurements](../native-croaker-callbacks/README.md) "
            "compare the parent `9f2202ec` with `37ae8f91`. Both `cd6a24c2` and `3f93d11e` "
            "repeat the later outputs. Use the receipt matching the source checkout."]


def samples(data):
    """Compact machine-readable observations without copying the historical rows."""
    verify(data)
    files = {tag+".json": json.dumps(data["reports"][tag], indent=2)+"\n" for tag in ORDER}
    files["events.csv"] = visits.table(EVENT_COLUMNS, (
        [tag, k, *row] for tag in (PARENT, CHANGE) for k in hit.CASES for row in data["events"][tag][k]))
    files["later.csv"] = "".join(",".join([k, *map(str, row)])+"\n"
                                 for k in hit.CASES for row in data["visits"][CHANGE][k])
    return files


def describe(data):
    inputs = verify(data)
    report = dict(fixtureSha256=sha256(FIXTURE.encode()).hexdigest(), builds={}, observations={})
    for tag, revision in zip(ORDER, REVISIONS, strict=True):
        family = data["reports"][tag]["families"]["croaker_hit"]
        key = PARENT if tag in ORDER[:2] else CHANGE
        report["builds"][tag] = dict(commit=revision, inputs=inputs[tag], visits=key,
                                     measuredSha256=family["measuredSha256"], listeners=tag in data["events"])
    for tag, events in data["events"].items():
        measured = data["visits"][tag]
        sweep = hit._sweep(measured[hit.EDGES], True)
        for t, result in sweep.items():
            for code, kind in ((1, "start"), (2, "continuing"), (3, "end")):
                result[kind] = [[x, damage, hp] for x, visit, role, event, damage, hp in events[hit.EDGES]
                                if visit == int(t) and role == 0 and event == code]
        central = "croaker-hit-1--16-0-0"
        timeline = []
        for sample, t, role, kind, damage, hp in events[central]:
            if role == 0 and t in (4, 5, 6):
                row = measured[central][sample-1]
                timeline.append([t, ("start", "continuing", "end")[kind-1], damage, hp, row[9], row[10], row[1]])
        report["observations"][tag] = dict(
            eventSha256=replay.digest(events), eventCounts={k: len(events[k]) for k in hit.CASES},
            timeline=timeline, sweep=sweep, trials={k: hit._trial(measured[k], True) for k in hit.TRIALS})
    return report


def render(report):
    lines = [
        "# X2 charged buster contact before the damage update",
        "",
        "**An early overlap can survive the first visit with positive damage without a hit.**",
        "The [CPU and historical XSharp controls](../native-croaker-hit/README.md) cover",
        "two scenes, seven trials of 50 visits and a 65-position Retreat sweep.",
        "This comparison keeps the same inputs and separates damage at the moment",
        "of contact from `CanHit` at the end of the update.",
        "",
        "## Measured source revisions",
        "",
        "| Commit | Source files | Cases changed from 62966228 | With and without listeners |",
        "| --- | ---: | ---: | --- |",
    ]
    for tag, build in report["builds"].items():
        measured = build["visits"]
        events = report["observations"][measured]
        count = sum(events["eventCounts"].values())
        label = f"same visit data, {count} events" if build["listeners"] else "ordinary fixture only"
        lines.append(f"| [{tag}]({tag}.json) | {build['inputs']['files']:,} | {0 if measured == PARENT else 8} | {label} |")
    lines.extend([
        "",
        "`9f2202ec` is the direct parent of `37ae8f91`. For each of these two builds",
        "we also ran a second copy of each test with public listeners on the weapon.",
        "Removing the six extra fields reproduces every ordinary row in the same build.",
        "The last two revisions reproduce the later ordinary rows. Their callback",
        "sequences were not measured. [Source identities and totals](summary.json)",
        "identify the code and the fixture independently of the branch names.",
        "",
        "## Retreat at X=640",
        "",
        "With the body at (656,884), the CPU takes eight HP on visit 5.",
        "The parent takes eight on 4, when Start reports 8 against 12 HP.",
        "At `37ae8f91` the first callback sees zero damage. The following",
        "two visits retain this pair even as the stored buster becomes active.",
        "",
        "| Visit | Body event | Damage in event | HP in event | Damage after | CanHit after | HP after |",
        "| ---: | --- | ---: | ---: | ---: | ---: | ---: |",
    ])
    for row in report["observations"][CHANGE]["timeline"]:
        lines.append("| " + " | ".join(map(str, row)) + " |")
    lines.extend([
        "",
        "Ending contact on 17 leaves the body at 12 HP. The next request starts",
        "with damage 5 on 35. The body keeps 7 HP and the child stays active",
        "through 50. Disabling the body's touch check through 4 delays the first",
        "zero-damage contact to 5. Through 5, the new contact on 6 takes eight.",
        "That artificial gate changes when the pair first overlaps in the host.",
        "It does not reproduce the cartridge timing.",
        "",
        "### Changing only the muzzle position",
        "",
        "An offset is muzzle X minus body X. These are the actual inclusive",
        "intervals in the sweep. Positive indicates damage above zero in the",
        "listener. CanHit and HP are sampled after the update.",
        "",
        "| Build | Visit | Start at zero | Positive start | Positive continuation | CanHit | Lost HP by now |",
        "| --- | ---: | --- | --- | --- | --- | --- |",
    ])
    for tag in (PARENT, CHANGE):
        for t, result in report["observations"][tag]["sweep"].items():
            ranges = [hit._ranges([x for x, damage, _ in result[kind] if bool(damage) == positive])
                      for kind, positive in (("start", False), ("start", True), ("continuing", True))]
            ranges.extend(hit._ranges(result[k]) for k in ("canHit", "damaged"))
            lines.append("| " + " | ".join([tag, t, *ranges]) + " |")
    lines.extend([
        "",
        "The CPU damages 45 of 65 positions by visit 5 (−24..20). The parent",
        "damages 43 by 4. After the change 18 have lost HP by 6. The two",
        "outer offsets −24 and 20 satisfy CanHit after 5 but have no start",
        "through 6. The 25 central offsets have a continuing touch on 6.",
        "",
        "At player X=624 (offset −16) a new positive start takes eight on 6.",
        "The next shot defeats the body on 35. Its child gets a zero-damage",
        "start on 36, an end on 37 and a fresh start with damage 5 on 38.",
        "The CPU takes the child's three HP on 37 in this placement.",
        "",
        "## Code path at 37ae8f91",
        "",
        "- `BaseEngine.cs` lines 5114 and 5142 choose `ShootX2BasicCharge`.",
        "- `Entity.OnFrame` raises Start or Touching before `OnThink`",
        "  (`Entity.cs` lines 1079, 1089, 1113 and 1125).",
        "- `Weapon.OnStartTouch` first invokes the base handler that raises the",
        "  event. It then calls `Hit`, which requires positive damage",
        "  (`Weapon.cs` lines 283–295). A continuous touch does not repeat",
        "  this call.",
        "- `X2StoredBuster.OnThink` steps the control after the initialization",
        "  frame. `Sync` assigns damage from `CanDamage`. `OnHit` can also",
        "  clear damage (`X2StoredBuster.cs` lines 87–128).",
        "",
        "Observe the first eligible receiver pass and the second receiver",
        "separately. Enabling arbitrary repeated hits during overlap has not",
        "been tested. These controls cannot establish whole-room parity.",
        "",
        "## Repeating the comparison",
        "",
        "Run `python tools/parity/native_croaker_callbacks.py` to check the",
        "archived measurements. Add `--write` to regenerate derived files.",
        "Use `--compare-managed` with the .NET dependencies to run eight",
        "ordinary and eight instrumented cases against this checkout.",
        "An optional `--record FILE` saves the live result to a new file.",
        "An unrecognized source set is reported separately.",
        "",
        "[events.csv](events.csv) uses receiver 0 for the body and 1 for the",
        "child. Events 1, 2 and 3 mean Start, Touching and End. Sample is",
        "the visit except in the sweep, where it is the offset. Absence means",
        "no event from the observed weapon for that receiver. [later.csv](later.csv)",
        "uses the [ordinary observation fields](../native-croaker-hit/README.md)",
        "with the case name first. The sweep stores the fields for visits 4–6",
        "in order. Both data sets are measurements of the managed fixture.",
        "",
    ])
    return "\n".join(lines)


def documents(data):
    files = samples(data)
    report = describe(data)
    files["summary.json"] = json.dumps(report, indent=2)+"\n"
    files["README.md"] = render(report)
    return files


def check_trial(data, live):
    """Check the source identity before assigning recorded expectations."""
    report, measured, events = live
    for tag, recorded in data["reports"].items():
        if recorded["inputs"] == report["inputs"]:
            if report != recorded or measured != data["visits"][tag]:
                raise ValueError(f"Changed ordinary records at {tag}")
            if tag in data["events"] and events != data["events"][tag]:
                raise ValueError(f"Changed observed events at {tag}")
            return tag
    raise ValueError(f"Unrecognized source set {report['inputs']}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--record", metavar="FILE", help="save new measurements without replacing an existing file")
    args = parser.parse_args()
    if args.record and not args.compare_managed:
        parser.error("--record requires --compare-managed")
    data = read()
    files = documents(data)
    derived = {name: files.pop(name) for name in ("summary.json", "README.md")}
    asm.verify(files, DEST)
    asm.verify(derived, DEST, args.write)
    print("Verified eight cases in five builds with paired listeners in two adjacent revisions.")
    if args.compare_managed:
        live = trial()
        if args.record:
            with open(args.record, "x", encoding="utf-8", newline="\n") as out:
                json.dump(dict(zip(("report", "observed", "events"), live, strict=True)), out, indent=2)
                out.write("\n")
        tag = check_trial(data, live)
        print("Matched ordinary observations for", tag)
        if tag in data["events"]:
            print("Matched archived events for", tag)
        else:
            print("Listener projection matched the live controls. No archived events for this build.")


if __name__ == "__main__":
    main()
