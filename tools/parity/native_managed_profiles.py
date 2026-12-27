"""Compare a fixed set of managed controls with the 65C816 probes that produced them."""
import argparse
import importlib
import json

import annotated_routines as asm
import native_managed_replay as replay

DEST = asm.ROOT/"docs/parity/native-managed-replay"
REVISIONS = {"historical": "6296622899fcf110fd7c283d3690fdb74bfbf6eb",
             "current": "cd6a24c2a851480eee2a05b22ff80e66a90ff3db"}
STUDIES = ("boss_scatter", "event_gates", "frog_swim", "ice_handoff", "kangaroo_inputs",
           "officer_retreat", "pararoid_surfaces", "searchlight_bounds", "spike_profiles", "surface_jump")


def tally(rows, agrees):
    rows = list(rows)
    if not rows:
        raise ValueError("Empty CPU control")
    return [sum(bool(agrees(row)) for row in rows), len(rows)]


def counts(study, data):
    """Each test counts all stated fields in a row together. Units differ between tests."""
    if study == "boss_scatter":
        return {"smoke and draws by visit": tally(data[0], lambda r: not r["ticks"]
                and r["nativeSmoke"] == r["managedSmoke"] and r["nativeDraws"] == r["managedDraws"])}
    if study == "event_gates":
        return {"rescue state": tally(data["rescue"], lambda r: r["firstStateDiff"] is None),
                "white flash and defeat draws": tally(data["white"]+data["defeat"], lambda r:
                    not r["differences"] and r["nativeDraws"] == r["managedDraws"] and r["seeds"][0] == r["seeds"][1])}
    if study == "frog_swim":
        return {"first dry and fall visits": tally(data[0], lambda r: all(r[k][0] == r[k][1]
                    for k in ("firstDry", "firstFall"))),
                "five paired fields on input edges": tally(data[1], lambda r:
                    len(r) == 11 and all(r[i] == r[i+1] for i in range(1, 10, 2)))}
    if study == "ice_handoff":
        return {"position, velocity, slope and flat": tally(data.values(), lambda r:
                    not any(r["differentVisits"][k] for k in ("x", "bottom", "dx", "dy", "slope", "flat", "vx", "vy"))),
                "material on every visit": tally(data.values(), lambda r: not r["differentVisits"]["material"])}
    if study == "kangaroo_inputs":
        return {"landing action and horizontal motion": tally(data[0], lambda r:
                    r["native"] == r["managed"] and r["nativeDX"] == r["managedDX"]),
                "dash action and motion": tally(data[1], lambda r: r[2] == r[6] and r[4:6] == r[7:9])}
    if study == "officer_retreat":
        rows = [r for setup in data.values() for actor in setup.values() for r in actor]
        return {"slot release vs controller exit": tally(rows, lambda r: r["nativeRelease"] == r["controllerExit"]),
                "Y through shared visits": tally(rows, lambda r: r["firstY"] is None)}
    if study == "pararoid_surfaces":
        return {"phase, origin and vertical velocity or wait": tally(data, lambda r:
                    r["phase"] and r["origin"] and r["verticalOrWait"])}
    if study == "searchlight_bounds":
        return {"sampled boundary fields": tally(data, lambda r: not r["differing"])}
    if study == "spike_profiles":
        return {"HP after contact": tally(data, lambda r: len(r) == 15 and r[6] == r[14])}
    if study == "surface_jump":
        rows = [r for r in data.values() if r["command"] == "hold"]
        return {"both rise or both stay down": tally(rows, lambda r: (r["cpu"]["firstRise"] is None)
                    == (r["managed"]["firstRise"] is None)),
                "first upward visit including no rise": tally(rows, lambda r:
                    r["cpu"]["firstRise"] == r["managed"]["firstRise"])}
    raise ValueError(f"Unlisted CPU study {study}")


def profiles(report, measured):
    results = {}
    for name in STUDIES:
        module = importlib.import_module("native_"+name)
        observations = {key: measured[key] for key in module.CASES}
        if replay.digest(observations) != report["families"][name]["measuredSha256"]:
            raise ValueError(f"Observation digest changed for {name}")
        pairs = module.analyze(module.native(), observations)
        results[name] = dict(sha256=replay.digest(pairs), counts=counts(name, pairs))
    return dict(inputs=report["inputs"], studies=results)


def verify(path, report, measured, output=None):
    data = profiles(report, measured)
    if output:
        with output.open("x", encoding="utf-8", newline="\n") as stream:
            stream.write(json.dumps(data, indent=2, allow_nan=False)+"\n")
    if path and replay.digest(data) != replay.digest(json.loads(path.read_text(encoding="utf-8"))):
        raise ValueError("The CPU comparison changed")
    print(f"Checked {len(STUDIES)} paired CPU studies")


def check_receipts(series, paired):
    original, latest = (series[tag]["families"] for tag in REVISIONS)
    if not original or set(original) != set(latest) or set(original) - set(replay.FAMILIES):
        raise ValueError("Incompatible study lists")
    if {k for k, row in latest.items() if row["changed"]} != set(STUDIES):
        raise ValueError("Review the list of paired controls")
    for tag, report in series.items():
        rows = report["families"]
        for key in ("cases", "changed"):
            if report[key] != sum(row[key] for row in rows.values()):
                raise ValueError(f"Incorrect {key} count")
        for name, row in rows.items():
            if row["recordedSha256"] != original[name]["recordedSha256"] or row["cases"] != original[name]["cases"]:
                raise ValueError(f"Unrelated recordings for {name}")
            if not 0 <= row["changed"] == len(row["firstChanges"]) <= row["cases"]:
                raise ValueError(f"Incorrect delta count for {name}")
            if bool(row["changed"]) != (row["recordedSha256"] != row["measuredSha256"]):
                raise ValueError(f"Inconsistent digest for {name}")
        if paired[tag]["inputs"] != report["inputs"] or set(paired[tag]["studies"]) != set(STUDIES):
            raise ValueError(f"CPU pairing mismatch for {tag}")
    if series["historical"]["changed"] or {k for k in original if
            original[k]["fixtureSha256"] != latest[k]["fixtureSha256"]} != {"x1_armor_choice"}:
        raise ValueError("Review changes to fixtures or historical results")


def read(tag, suffix=""):
    return json.loads((DEST/(tag+suffix+".json")).read_text(encoding="utf-8"))


CONTACT = ("arm_kick", "arm_shaft", "frost_rotor", "buffer_turn", "launch_controllers")


SECONDARY = ("zero_admission", "wall_water", "frost_float", "arm_secondary")


SWITCHES = ("charge_switch", "bee_capacity", "serges_slots", "drop_rows")


def changes(module, observed, measured):
    """List only changed fields, preserving each module's case and column order."""
    rows = []
    for key in module.CASES:
        for left, right in zip(observed[key], measured[key], strict=True):
            if left[0] != right[0]:
                raise ValueError("Different control timeline")
            for field, a, b in zip(module.MANAGED, left, right, strict=True):
                if type(a) is not int or type(b) is not int:
                    raise ValueError("Invalid visit observation")
                if a != b:
                    rows.append([key, left[0], field, a, b])
    return rows


def apply_changes(module, observed, delta, *, first):
    """Validate old values and absolute visit numbers before changing an in-memory copy."""
    from copy import deepcopy
    updated = deepcopy(observed)
    for key, tick, field, old, new in delta:
        if (key not in module.CASES or type(tick) is not int or not first <= tick < first+len(updated[key])
                or field not in module.MANAGED[1:] or type(old) is not int or type(new) is not int or old == new):
            raise ValueError("Invalid visit change")
        at = module.MANAGED.index(field)
        row = updated[key][tick-first]
        if row[0] != tick or row[at] != old:
            raise ValueError("Change at the wrong visit")
        row[at] = new
    if delta != changes(module, observed, updated):
        raise ValueError("Reordered or repeated changes")
    return updated


def shot_changes(observed, measured):
    import native_arm_secondary as arm
    return changes(arm, observed, measured)


def changed_shots(observed, delta):
    import native_arm_secondary as arm
    return apply_changes(arm, observed, delta, first=1)


def check_additional(prefix, names, series, delta=None, *, apply=changed_shots, extra=0):
    groups = [replay.load(k) for k in names]
    original = {k: rows for family in groups for k, rows in family.recorded.items()}
    for tag in REVISIONS:
        observed = apply(original, delta) if delta is not None and tag == "current" else original
        expected = replay.compare(groups, observed)
        actual = read(prefix+"-"+tag)
        inputs = actual.pop("inputs")
        base = series[tag]["inputs"]
        if (inputs["files"] != base["files"]+extra or (not extra and inputs != base)
                or (extra and inputs["sha256"] == base["sha256"])):
            raise ValueError(f"Wrong managed engine inputs for {prefix}/{tag}")
        if set(actual["families"]) != set(names):
            raise ValueError(f"Wrong control families for {prefix}/{tag}")
        for name in names:
            # A fresh live --check also examines the current fixture source hash.
            actual["families"][name].pop("fixtureSha256")
            expected["families"][name].pop("fixtureSha256")
        if replay.digest(actual) != replay.digest(expected):
            raise ValueError(f"Review changed control observations for {prefix}/{tag}")
    return expected


def unchanged_controls(series, key, heading, names, cases):
    """Compare both engine input identities, the full fixtures and all measured outputs."""
    groups = [replay.load(name) for name in names]
    actual = replay.compare(groups, {k: rows for family in groups for k, rows in family.recorded.items()})
    if actual["cases"] != cases or actual["changed"]:
        raise ValueError(f"Review the {key} studies")
    for tag in REVISIONS:
        record = read(key+"-"+tag)
        if record != dict(inputs=series[tag]["inputs"], **actual):
            raise ValueError(f"Changed fixture or managed output for {key}/{tag}")
    lines = ["", "## "+heading, "",
             f"The .NET tests produced {cases} outputs on each of the [historical]({key}-historical.json) "
             f"and [later]({key}-current.json) builds. The last column compares the builds. "
             "Each linked study compares the individual visits with the CPU tests.", "",
             "| Study | Outputs | Changed |", "| --- | ---: | ---: |"]
    for name, title in names.items():
        row = actual["families"][name]
        folder = "native-"+name.replace("_", "-")
        lines.append(f"| [{title}](../{folder}/README.md) | {row['cases']} | {row['changed']} |")
    return lines


def equipment_controls(series):
    names = {
        "bomb_seek": "Parasitic Bomb search and return",
        "fang_ricochet": "Tornado Fang attachment and release",
        "x3_heart_timing": "Heart Tank capacity and release",
    }
    return unchanged_controls(series, "equipment", "X3 weapon contacts and Heart Tank timing", names, 22)


def motion_controls(series):
    names = {
        "turn_cannon_flight": "X1 Turn Cannon projectile lifetime",
        "chassis_detach": "X2 Pararoid S-38 armor release",
    }
    return unchanged_controls(series, "motion", "X1 projectile removal and X2 armor release", names, 10)


def drift_controls(series):
    names = {
        "x3_buffalo_grab": "X3 Buffalo grab, escape and contact damage",
        "hurt_window": "X2 recovery after a hit at the wall",
        "bomb_salvo": "X1 Bomb Been projectile reuse",
        "x3_wall_hyper": "X3 Hyper Charge on the wall",
        "x3_contact_mirror": "X3 rotating arcs and vertical offsets",
    }
    return unchanged_controls(series, "drift", "Projectile slots, player damage and contact geometry", names, 41)


def glide_controls(series):
    names = {
        "bomb_slot_order": "X1 Bomb Been admission order",
        "x3_sigma_policy": "X3 Sigma vulnerable intervals",
        "blade_reuse": "X2 Overdrive Ostrich blade reuse",
        "crystal_clock": "X2 Crystal Hunter slowdown and last scanline",
        "road_carrier_bound": "X1 Road Attacker delivery position",
    }
    return unchanged_controls(series, "glide", "Roadway delivery, blade reuse, slowdown and Sigma contacts", names, 40)


def shore_controls(series):
    names = {
        "x3_drill_release": "X3 Drill Waying release order",
        "sea_attacker_contact": "X1 Sea Attacker contact at the descriptor change",
        "batton_opening": "X1 Batton admission and transformation",
        "contact_edges": "Contact at rectangle edges and corners in X1, X2 and X3",
    }
    return unchanged_controls(series, "shore", "Contact at rectangle boundaries, enemy admission and drill release", names, 22)


def tide_controls(series):
    names = {
        "gator_wave": "X2 Wheel Gator arena and wave clock",
        "sea_contact_timing": "X1 Sea Attacker first damage request",
    }
    return unchanged_controls(series, "tide", "Arena timing and the first Sea Attacker damage request", names, 17)


def dawn_controls(series):
    names = {
        "x3_gauntlet": "X3 rematch boss admission",
        "gator_surf": "X2 Wheel Gator projectile surface and lure",
        "sunset_clock": "X2 delayed sunset frame selection",
    }
    return unchanged_controls(series, "dawn", "Rematch admission, projectile movement and sunset timing", names, 18)


def brook_controls(series):
    names = {
        "pararoid_choice": "X2 Pararoid random choices",
        "x3_barrier_order": "X3 barrier and weapon scan order",
    }
    return unchanged_controls(series, "brook", "Pararoid choices and barrier order", names, 16)


def anchor_controls(series):
    """Only compare builds with the vertical background transition contract."""
    study = replay.load("slimer_anchor")
    comparison = replay.compare([study], study.recorded)
    if comparison["changed"] or comparison["cases"] != 2:
        raise ValueError("Review the Slimer control outputs")
    integration = dict(files=3525, sha256="542ac3befab1d4d475a4b30b1e444d3f1a87f7a68f831bcbe1ac6ff503ca2806")
    for tag, inputs in (("current", series["current"]["inputs"]), ("integration", integration)):
        if read("anchor-"+tag) != dict(inputs=inputs, **comparison):
            raise ValueError(f"Changed Slimer evidence for {tag}")
    return ["", "## Thunder Slimer and the vertical background transition", "",
            "The [two X1 controls](../native-slimer-anchor/README.md) require "
            "`BackgroundTransition.BandMode` and `MinimumY`. The historical revision "
            "`62966228` lacks both members and `X1BackgroundTransitionTests.cs`. "
            "The fixture cannot compile there, so that build contributes no sample. "
            "Use the matching report with `--check` when selecting a subset for an older build.", "",
            "The [cd6a24c2](anchor-current.json) and [3f93d11e](anchor-integration.json) "
            "reports have distinct source fingerprints. They reproduce both measurements with "
            "the same fixture. These two controls are separate from the historical pairs."]


def vale_controls(series):
    names = {
        "mandrill_dash": "X1 Mandrill terrain fields and wall impact",
        "slidame_pressure": "X2 Slidame field count after trail exhaustion",
    }
    return unchanged_controls(series, "vale", "Mandrill wall impact and Slidame field admission", names, 12)


def glen_controls(series):
    names = {
        "mandrill_climb": "X1 Mandrill ceiling stride, release and landing",
        "slidame_exit": "X2 Slidame closure and restoration order",
    }
    return unchanged_controls(series, "glen", "Mandrill ceiling checks and Slidame terrain restoration", names, 23)


def fern_controls(series):
    names = {
        "mandrill_ice": "X1 Mandrill leap, frozen descent and the ice hit",
        "slidame_defeat": "X2 Slidame item and fragment draws",
        "x3_capsule_contact": "X3 capsule admission and delayed contact",
    }
    return unchanged_controls(series, "fern", "Freeze, defeat and capsule contact", names, 36)


def grove_controls(series):
    names = {
        "slidame_kick": "X2 field contact and wall kick",
        "x3_hornet_cleanup": "X3 Hornet effect and retirement",
        "x3_pause_clock": "X3 equipment opening and one-step Start pulses",
    }
    return unchanged_controls(series, "grove", "Wall contact, projectile cleanup and equipment timing", names, 36)


def birch_controls(series):
    names = {
        "croaker_weather": "X2 weather queue and Croaker Hopper spawn",
        "croaker_hop": "X2 Croaker Hopper jump timing",
    }
    return unchanged_controls(series, "birch", "Weather admission and Croaker Hopper jump timing", names, 29)


def cedar_controls(series):
    names = {
        "mammoth_stun": "X1 landing stun and delayed admission",
        "croaker_toss": "X2 companion throw and inclusive return edge",
        "kurageil_cleanup": "X3 port opening, closure and defeat",
    }
    return unchanged_controls(series, "cedar", "Landing stun, toss returns and port cleanup", names, 33)


def maple_controls(series):
    names = {
        "croaker_volley": "X2 Croaker Hopper projectile reuse",
        "croaker_retreat": "X2 Croaker Hopper retreat and child contact",
    }
    return unchanged_controls(series, "maple", "Croaker Hopper volley and retreat", names, 15)


def croaker_controls(series):
    from native_croaker_callbacks import profiles
    return profiles(dict(series, integration=read("anchor-integration")))


def elm_controls(series):
    names = {
        "spawn_delay": "X1 support at the checkpoint delay boundary",
        "solar_light": "X2 Sole Solar and the previous light level",
        "hangerter_contact": "X3 Hangerter and ordinary Buster contact",
    }
    return unchanged_controls(series, "elm", "Checkpoint delay, light changes and hanger release", names, 83)


def fir_controls(series):
    names = {
        "solar_rider": "X2 Sole Solar and rider transport",
        "solar_slots": "X2 Sole Solar and competing effect slots",
    }
    return unchanged_controls(series, "fir", "Rider contacts and effect allocation", names, 16)


def contact_revision_controls(series):
    from native_contact_revisions import profiles
    return profiles(dict(series, integration=read("anchor-integration")))


def scene_controls(series):
    names = {
        "bee_admission": ("X1", "Bee Blader admission and first rotor request"),
        "traffic_reentry": ("X1", "Traffic at a second crossing"),
        "violen_particles": ("X2", "Violen impact fragments"),
        "hologram_window": ("X2", "Hologram transfer and dialogue"),
        "victoroid_drop": ("X3", "Last attacking weapon before a drop"),
        "gravity_reactions": ("X3", "Gravity Well reactions and release"),
    }
    report = check_additional("scene", tuple(names), series, extra=2)
    counts = []
    for tag in REVISIONS:
        actual = read("scene-"+tag)
        if actual["inputs"] != read("switch-"+tag)["inputs"]:
            raise ValueError(f"Unexpected compilation inputs for scene controls on {tag}")
        counts.append(actual["cases"])
    if counts != [78, 78]:
        raise ValueError("Review the six control studies")
    lines = ["", "## Actor reservations, delayed outcomes and dialogue", "",
             "The [historical](scene-historical.json) and [later](scene-current.json) builds "
             "each ran 68 .NET tests for 78 outputs. Each group includes two extra Bosses.X1 "
             "inputs for the Bee Blader test. The final column counts changes between the "
             "two managed builds. Follow the individual studies for the comparison with the SNES. "
             "A single output can contain several scenarios.", "",
             "| Game | Study | Outputs | Changed |", "| --- | --- | ---: | ---: |"]
    for k, (game, title) in names.items():
        result = report["families"][k]
        target = "../native-"+k.replace("_", "-")+"/README.md"
        lines.append(f"| {game} | [{title}]({target}) | {result['cases']} | {result['changed']} |")
    lines.extend(["", "For the X2 capsule, the [private replay measurements]"
                  "(../native-hologram-window/movie.md) locate the first busy check on frame 493. "
                  "The immediate and delayed .NET trials isolate one resource input. "
                  "They do not reproduce the whole managed scene."])
    return lines


def switch_table(series):
    import csv
    import native_charge_switch as charge

    def modify(original, delta):
        return apply_changes(charge, original, delta, first=0)

    delta = read("switch-changes")
    report = check_additional("switch", SWITCHES, series, delta, apply=modify, extra=2)
    original = replay.load("charge_switch").recorded
    updated = modify(original, delta)
    native = {case: [] for case in charge.SCENARIOS}
    cases = dict(zip(charge.CASES, charge.SCENARIOS, strict=True))
    with (charge.DEST/"native.csv").open(encoding="utf-8", newline="") as handle:
        for row in csv.DictReader(handle):
            native[cases[row["case"]]].append({name: int(row[name]) for name in charge.NATIVE})
    left, right = (charge.analyze(native, data) for data in (original, updated))
    if left != json.loads((charge.DEST/"comparison.json").read_text(encoding="utf-8"))["outcomes"]:
        raise ValueError("Historical charge comparison changed")
    matched = [sum(not row["differentVisits"] for row in group.values()) for group in (left, right)]
    lines = ["", "## Held charge, slot reuse and rewards", "",
             f'The [historical](switch-historical.json) and [current](switch-current.json) receipts cover '
             f'{report["cases"]} outputs. This set includes two additional tracked definitions for '
             'Bee Blader and its deck in `XSharp.Bosses.X1`. The other reports keep their original source sets. '
             f'All {report["changed"]} changed outputs belong to [weapon selection](../native-charge-switch/README.md). '
             f'Agreement across all recorded fields and visits in that study rose from {matched[0]}/{len(left)} '
             f'to {matched[1]}/{len(right)}. The [change list](switch-changes.json) records {len(delta)} '
             'individual values from visit zero onward.', "",
             "Start with the buster (0), hold the first special (2), or switch back from the second special (4). "
             "Keep Shot down. Compare the two stored charge levels after visit one. "
             "For a switch from the buster, the later build matches when crossing the threshold on this visit. "
             "It still clears both stored levels when the input already reached the threshold before the edge.", "",
             "| Source | Initial count | Original | Historical | Current | Current differing fields |",
             "| ---: | ---: | --- | --- | --- | --- |"]
    for key in charge.CASES:
        a, b = left[key], right[key]
        if a["count"] < 139:
            continue
        pairs = [" / ".join(map(str, side["stock"])) for side in (a["cpu"], a["managed"], b["managed"])]
        fields = ", ".join(b["differentVisits"]) or "—"
        lines.append(f'| {a["source"]} | {a["count"]} | {" | ".join(pairs)} | {fields} |')
    lines.extend(["", "The release classification still agrees in every tested case. "
                  "Seven other cases differ in the blink state, including switches from the buster at 20 and 49. "
                  "The unchanged [Bee Blader](../native-bee-capacity/README.md) results still show two distinct "
                  "capacity limits. The [Serges study](../native-serges-slots/README.md) tests the pool and velocity "
                  "helpers in isolation. For [X3 rewards](../native-drop-rows/README.md), distinguish rows selected "
                  "by the measured callers from the synthetic row."])
    return lines


def shot_table(series):
    changes = read("secondary-changes")
    latest = check_additional("secondary", SECONDARY, series, changes)
    from native_arm_secondary import DEST as shot_folder, MANAGED
    data = json.loads((shot_folder/"comparison.json").read_text(encoding="utf-8"))["outcomes"]
    original = replay.load("arm_secondary").recorded
    current = changed_shots(original, changes)
    lines = ["", "## Zero, the water gates and the second airborne shot", "",
             f'The [historical](secondary-historical.json) and [current](secondary-current.json) builds '
             f'differed in {latest["changed"]} of {latest["cases"]} outputs. '
             "The same inputs reproduced the [Zero registration](../native-zero-admission/README.md), "
             "[wall-slide dust](../native-wall-water/README.md) and [floating Frost Shield](../native-frost-float/README.md) "
             "observations. For the [second airborne shot](../native-arm-secondary/README.md) the "
             "tunnel reservation retains Y=1428. After the spawn callbacks the launch Y agrees with the original. "
             "The tunnel and open launches each remain one visit early. "
             "The harness observes the stored origin after the callbacks without advancing the projectile independently.", "",
             "| Case | CPU visit / Y | Initial reservation Y | Historical visit / Y | Current visit / Y |",
             "| --- | ---: | ---: | ---: | ---: |"]
    for key, observation in data.items():
        cpu = observation["cpuLaunch"]
        previous = observation["managedLaunch"]
        launch, = (dict(zip(MANAGED, r, strict=True)) for r in current[key] if r[MANAGED.index("emitted")])
        lines.append(f'| {key} | {cpu["t"]} / {cpu["y"]} | {launch["reservedY"]} | '
                     f'{previous["t"]} / {previous["y"]} | {launch["t"]} / {launch["shotY"]} |')
    lines.extend(["", f'The [change list](secondary-changes.json) contains {len(changes)} field observations. '
                  "Each row gives case, local visit, field, historical value and current value. "
                  "Reapplying the changes to the historical traces recovers the full measured digest. "
                  "A stored coordinate can be sampled on several visits after one launch."])
    return lines


def guide():
    series = {tag: read(tag) for tag in REVISIONS}
    paired = {tag: read(tag, "-cpu") for tag in REVISIONS}
    check_receipts(series, paired)
    contact = check_additional("contact", CONTACT, series)["cases"]
    latest = series["current"]
    lines = [
        "# Replaying the managed controls against two engine revisions", "",
        f'The same {latest["cases"]} outputs were collected twice per revision with .NET 9.0.321 on Linux. '
        f'Each pair repeated exactly. Of the {len(latest["families"])} studies, {len(STUDIES)} changed on the '
        f'second revision, affecting {latest["changed"]} outputs. One output can contain many visits or several '
        "experiments. The revision labels are fixed to this comparison.", "",
        "| Label | XSharp engine commit | Tracked inputs | Paired CPU counts |",
        "| --- | --- | ---: | --- |"]
    for tag, revision in REVISIONS.items():
        lines.append(f'| [{tag}]({tag}.json) | [`{revision[:8]}`](https://github.com/sharivan/XSharp/commit/{revision}) '
                     f'| {series[tag]["inputs"]["files"]} | [{tag}-cpu.json]({tag}-cpu.json) |')
    lines.extend(["", "## Additional launch and contact controls", "",
                  f"All {contact} outputs of {len(CONTACT)} further studies agreed across the two builds. "
                  "The [historical](contact-historical.json) and [current](contact-current.json) "
                  "reports cover stored shots, the wall kick, the shaft, launch angles and the rotor. "
                  "Both builds can reproduce the same [differences from the SNES](../cloud-reviews/engine-replies.md). "
                  "The table below counts only the first group of studies."])
    lines.extend(shot_table(series))
    lines.extend(switch_table(series))
    lines.extend(scene_controls(series))
    lines.extend(equipment_controls(series))
    lines.extend(motion_controls(series))
    lines.extend(drift_controls(series))
    lines.extend(glide_controls(series))
    lines.extend(shore_controls(series))
    lines.extend(tide_controls(series))
    lines.extend(dawn_controls(series))
    lines.extend(brook_controls(series))
    lines.extend(vale_controls(series))
    lines.extend(glen_controls(series))
    lines.extend(fern_controls(series))
    lines.extend(grove_controls(series))
    lines.extend(birch_controls(series))
    lines.extend(cedar_controls(series))
    lines.extend(maple_controls(series))
    lines.extend(croaker_controls(series))
    lines.extend(elm_controls(series))
    lines.extend(fir_controls(series))
    lines.extend(contact_revision_controls(series))
    lines.extend(anchor_controls(series))
    lines.extend(["", "## Changes since the historical observations", "",
                  "The historical build reproduced every recorded output. The armor fixture adapts the "
                  "visibility argument of `Touches` to the two signatures. Its results stayed equal. "
                  "For Pararoid defeat both builds prepare a device-free drop sheet. "
                  "The recorded observations and the [original engine handoff](../cloud-reviews/engine-findings.md) "
                  "are preserved.", "",
                  "| Original controls | Outputs | Changed |",
                  "| --- | ---: | ---: |"])
    for name, row in latest["families"].items():
        dest = importlib.import_module("native_"+name).DEST
        target = dest/"README.md"
        if not target.is_file():
            raise ValueError(f"Missing study {target}")
        lines.append(f'| [{name.replace("_", " ")}](../{dest.name}/README.md) | {row["cases"]} | {row["changed"]} |')
    lines.extend(["", "An output is changed if any measured value or type differs. `firstChanges` gives "
                  "one path per changed output, in depth-first order with sorted object keys and zero-based "
                  "array indices. Use each study's schema to identify the visit. An unchanged result "
                  "can reproduce an earlier discrepancy.", "",
                  "## Agreement with the 65C816 controls", "",
                  "Each fraction counts matches for the fields listed. The paired files also hash all fields "
                  "from the study's original `analyze` function. Rows overlap and use different denominators. "
                  "These are isolated CPU controls, with no claim about full scenes.", "",
                  "| Study | Fields or event | Historical | Current |",
                  "| --- | --- | ---: | ---: |"])
    for name in STUDIES:
        before, after = (paired[tag]["studies"][name]["counts"] for tag in REVISIONS)
        if before.keys() != after.keys():
            raise ValueError("Different CPU controls")
        for label, (count, total) in before.items():
            now, n = after[label]
            if not (n == total and 0 <= count <= n and 0 <= now <= n and n > 0):
                raise ValueError("Invalid comparison denominator")
            lines.append(f'| {name.replace("_", " ")} | {label} | {count}/{total} | {now}/{total} |')
    lines.extend([
        "", "### Remaining differences on the later commit", "",
        "- The occupied rescue pool still diverges at visit 246. On ice the initial material differs "
        "on visit zero in the two cases without a previous terrain sample.",
        "- Bit and Byte share the native clock. The controller's Exit is an observable state, "
        "while the native release is a slot flag. Compare the clocks and Y trajectories separately.",
        "- In X3 stage 04 at X=2664, holding Jump produces a rise at Y=944–975 on the CPU and "
        "944–992 on the later build. Mask 16 no longer admits the nine tested starts beyond 992. "
        "Mask 48 still admits 976–992. Where both rise, check the first upward visit as well.",
        "", "## Reproduction", "",
        "Use the research tools and reports from this change with the three configured USA images "
        "and the .NET 9 SDK. In a separate, clean worktree of the engine revision, overlay only "
        "`tools/parity` and `docs/parity` from the research checkout. Preserve source bytes and the "
        "engine Git index. The recorded hashes include the exact tracked C# files, projects, "
        "`global.json` and enemy definition JSON outside `tools` and `docs`. Line ending conversion "
        "changes this identifier. The temporary build excludes graphics, sound assets and extraction targets.",
        "", "Run from that worktree, selecting the matching label.", "", "```sh",
        "d=docs/parity/native-managed-replay",
        "python -B tools/parity/native_managed_replay.py --check $d/historical.json --check-cpu $d/historical-cpu.json",
        "python -B tools/parity/native_managed_replay.py --check $d/contact-historical.json",
        "python -B tools/parity/native_managed_replay.py --check $d/secondary-historical.json",
        "python -B tools/parity/native_managed_replay.py --check $d/switch-historical.json",
        "python -B tools/parity/native_managed_replay.py --check $d/scene-historical.json",
        "python -B tools/parity/native_managed_replay.py --check $d/equipment-historical.json",
        "python -B tools/parity/native_managed_replay.py --check $d/motion-historical.json",
        "# In the second worktree",
        "python -B tools/parity/native_managed_replay.py --check $d/current.json --check-cpu $d/current-cpu.json",
        "python -B tools/parity/native_managed_replay.py --check $d/contact-current.json",
        "python -B tools/parity/native_managed_replay.py --check $d/secondary-current.json",
        "python -B tools/parity/native_managed_replay.py --check $d/switch-current.json",
        "python -B tools/parity/native_managed_replay.py --check $d/scene-current.json",
        "python -B tools/parity/native_managed_replay.py --check $d/equipment-current.json",
        "python -B tools/parity/native_managed_replay.py --check $d/motion-current.json",
        "```", "",
        "The stored reference selects the original set of families even if new ones have been added. "
        "To evaluate a new version, use `--report` and optionally `--cpu-report` with new file names "
        "instead of the checks. Review any change before adopting it. Without `--check` a difference "
        "from the historical observations returns a nonzero exit code after saving the files. "
        "For a small experiment use `--family surface_jump` without the CPU report. "
        "Run `python -B tools/parity/native_managed_profiles.py` to validate the tables or add "
        "`--write` to regenerate the guide from the receipts.", ""])
    return "\n".join(lines)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    path = DEST/"README.md"
    content = guide()
    if parser.parse_args().write:
        path.write_text(content, encoding="utf-8", newline="\n")
    elif content != path.read_text(encoding="utf-8"):
        raise SystemExit("Rebuild the managed replay guide")
