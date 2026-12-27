"""Reconcile the historical and later X2 Strike Chain and X3 motor controls."""
import argparse
import json

import annotated_routines as asm
import native_managed_replay as replay
import native_solar_chain as chain
import native_x3_current_motors as motors


DEST = asm.ROOT/"docs/parity/native-contact-revisions"
REPLAY = asm.ROOT/"docs/parity/native-managed-replay"
BASE = "6296622899fcf110fd7c283d3690fdb74bfbf6eb"
LATER = "cd6a24c2a851480eee2a05b22ff80e66a90ff3db"
WINDOWS = "3f93d11eb3f284115c2bde14851f55d47fb7319e"
BUILDS = {
    "solar_chain": (BASE, "4c9a5dc3fb4a422573f9c30a91cd4f0944e83025",
                    "4a5007240cf9eff1be28f2a120369dd711930e29", LATER, WINDOWS),
    "x3_current_motors": (BASE, "a46fdd087b73d83bbba24b4e82271e5bf7a0039d",
                          "02172ea584d5dca37ab5d075a7b2bff6766529e8", LATER, WINDOWS),
}


def read():
    return json.loads((DEST/"measurements.json").read_bytes())


def require(flag, message):
    if not flag:
        raise ValueError(message)


def groups(name):
    return [replay.load(n) for n in (("solar_flight", name) if name == "x3_current_motors" else (name,))]


def verify(data):
    """Validate every measured digest from one copy of each distinct set of rows."""
    require(set(data) == set(BUILDS), "Unrecognized contact study")
    identities = {}
    for name, revisions in BUILDS.items():
        selected = groups(name)
        focus = selected[-1]
        packets = data[name]
        require(set(packets["runs"]) == set(revisions), "Missing revision")
        for i, rev in enumerate(revisions):
            report = packets["runs"][rev]
            stamp = report["inputs"]
            require(stamp == identities.setdefault(rev, stamp) and len(stamp["sha256"]) == 64
                    and stamp["files"] > 3000, "Wrong managed inputs")
            measured = focus.recorded if i < 2 else packets["later"]
            group = selected if rev in (BASE, LATER, WINDOWS) else [focus]
            rows = {k: v for f in group for k, v in f.recorded.items()}
            rows.update(measured)
            expected = dict(inputs=stamp, **replay.compare(group, rows))
            require(replay.digest(expected) == replay.digest(report), "Changed managed result "+rev)
            require(report["changed"] == (0 if i < 2 else len(focus.recorded)), "Changed comparison count")
    return identities


def profiles(series):
    stamps = verify(read())
    for tag, rev in (("historical", BASE), ("current", LATER), ("integration", WINDOWS)):
        require(stamps[rev] == series[tag]["inputs"], "Different revision of "+tag)
    return ["", "## Strike Chain and motor contacts", "",
            "Compare [the parent and child measurements](../native-contact-revisions/README.md) "
            "with [the original chain contacts](../native-solar-chain/README.md) and "
            "[both current motors](../native-x3-current-motors/README.md). "
            "All 14 chain and six motor outcomes changed between the historical and later builds. "
            "The 18 [Sole Solar flight controls](../native-solar-flight/README.md) retained every recorded field."]


def cases(data):
    raw = json.loads((chain.DEST/"comparison.json").read_bytes())["outcomes"]
    source = {k: [[raw[k]["cpu"][field] for field in
                    (chain.cpu.FIELDS if k in chain.TRIALS else chain.cpu.REFLECT)]] for k in chain.CASES}
    sampled = {k: [] for k in motors.CASES}
    for line in (motors.DEST/"native.csv").read_text(encoding="utf-8").splitlines():
        key, *row = line.split(",")
        sampled[key].append(list(map(int, row)))
    controls = {}
    for name, module, inputs in (("solar_chain", chain, source), ("x3_current_motors", motors, sampled)):
        original = module.analyze(inputs, replay.load(name).recorded)
        later = module.analyze(inputs, data[name]["later"])
        controls[name] = (original, later)
    return controls


def documents(data):
    stamps = verify(data)
    rows = cases(data)
    base, current = rows["solar_chain"]
    motors_before, motors_after = rows["x3_current_motors"]
    result = {"measurements.json": json.dumps(data, indent=2)+"\n"}
    lines = [
        "# When the damage decision and its signal separate",
        "",
        "These controls compare the same inputs across isolated .NET 9 builds.",
        "Each parent is the immediate predecessor of the child in its column.",
        "The three shared builds bracket those pairs. A link opens the comparison",
        "report for that build. The rightmost column counts changed managed cases",
        "against the `62966228` recording. ROM agreement is measured separately.",
        "",
        "| Test | Parent | Child | Baseline | Later | Windows | Changed |",
        "| --- | --- | --- | --- | --- | --- | ---: |",
    ]
    for name, revisions in BUILDS.items():
        links = []
        for rev in revisions:
            file = name.replace("_", "-")+"-"+rev[:8]+".json"
            result[file] = json.dumps(data[name]["runs"][rev], indent=2)+"\n"
            links.append(f"[{rev[:8]}]({file})")
        baseline, parent, child, later, integration = links
        lines.append(f"| `{name}` | {parent} | {child} | {baseline} | {later} | {integration} | "
                     f"{data[name]['runs'][WINDOWS]['changed']} |")
    lines += [
        "",
        "For each test the baseline and parent rows agree. The child, later",
        "and Windows rows also agree. All 18 [Sole Solar flight cases](../native-solar-flight/README.md)",
        "were included with the motor controls in the three shared builds.",
        "All 18 are unchanged. The two intermediate motor builds ran six cases each.",
        "",
        "## X2 · Strike Chain against a seeker and its owner",
        "",
        f"The [original controls](../native-solar-chain/README.md) agree in all shared fields in "
        f"{sum(not r['differingFields'] for r in base.values())} of 14 cases before the change",
        f"and {sum(not r['differingFields'] for r in current.values())} after it. "
        "The two reflection cases now agree. The other three agreements",
        "use a supplied damage value of one. In ordinary launches the test",
        "reads a base of four. At age 18 this kills a two-HP seeker where",
        "the SNES leaves it with one HP.",
        "",
        "At age 24, give the seeker one HP, its owner eight and the chain",
        "one point of damage. Both targets are in reach. The original keeps",
        "the tip eligible for the second contact and changes routine 6 to 8.",
        "The later build closes after the first contact and requests a drop.",
        "Both debit 16. Changing only damage cannot reconcile this case.",
        "",
        "| Age | Seeker HP | Body HP | Unit control | Remaining body HP, SNES / later | Last routine, SNES / later | Differing fields |",
        "| ---: | ---: | ---: | ---: | --- | --- | ---: |",
    ]
    for key, (age, hp, body, unit) in chain.TRIALS.items():
        r = current[key]
        n, m = r["cpu"], r["managed"]
        lines.append(f"| {age} | {hp} | {body} | {unit} | {n['bodyLeft']} / {m['bodyLeft']} | "
                     f"{n['lastRoutine']} / {m['lastRoutine']} | {len(r['differingFields'])} |")
    lines += [
        "",
        "## X3 · Frog shots against the two stage 04 motors",
        "",
        "[Both motors](../native-x3-current-motors/README.md) show one changed visit",
        "per launch. At zero HP `Broken` and the removal mark each change",
        "from 1 to 0 on that visit. Both become 1 on the next visit. The new",
        "`LethalHitFrame` check in `Breakable.cs` defers the signal until the",
        "next simulation frame. It leaves the contact visit unchanged.",
        "The pairs below give the visit of zero HP and the first destruction signal.",
        "",
        "| Y | Frog X | Separation | SNES | Parent | Child | Remaining delay |",
        "| ---: | ---: | ---: | --- | --- | --- | ---: |",
    ]
    for k, row in motors_after.items():
        n, old, new = row["native"], motors_before[k]["managed"], row["managed"]
        lines.append(f"| {row['targetY']} | {row['initialX']} | {n['dx']} | {n['damage']} / {n['signal']} | "
                     f"{old['damage']} / {old['signal']} | {new['damage']} / {new['signal']} | "
                     f"{new['signal']-n['signal']} |")
    lines += [
        "",
        "## Replay",
        "",
        "The [recorded rows and identities](measurements.json) store one copy",
        "of each later result and hashes from all runs. Earlier rows are in",
        "the two historical studies. No additional recording is needed to",
        "rebuild this report. Run `python -B tools/parity/native_contact_revisions.py`",
        "and add `--write` to refresh it. For a fresh controller test keep the",
        "research tools and use the engine source tree of the linked revision.",
        "Run `native_managed_replay.py --check REPORT --report FRESH` with one",
        "of the linked JSON reports. Source sets and fixture hashes must match.",
        "The test windows cover contact, response and recovery fields only.",
        "",
    ]
    result["README.md"] = "\n".join(lines)
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    asm.verify(documents(read()), DEST, args.write)
    print("Verified two contact changes across seven XSharp revisions.")
