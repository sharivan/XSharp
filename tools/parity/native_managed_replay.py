"""Measure several managed controls in one clean build and compare with recorded observations.

Run from the research checkout with the three original ROMs configured.
Only the door fixture needs image inputs. Each case owns one result file.
No recordings, project files or tracked sources are overwritten.
"""
import argparse
from dataclasses import dataclass
from hashlib import sha256
import importlib
import json
from pathlib import Path
import re
import subprocess

import annotated_routines as asm
import native_visit_reports as visits
from native_managed_fixture import input_patterns, run_fixture


STANDARD = (
    "boss_scatter", "crab_waterline", "event_gates", "frog_swim", "ice_handoff",
    "kangaroo_inputs", "officer_retreat", "pararoid_surfaces", "rideroid_contact",
    "searchlight_bounds", "spike_profiles", "triad_clock", "wire_handoff",
    "snail_slide", "surface_jump", "crawfish_capture", "wall_admission", "floor_gun",
    "buffer_turn", "launch_controllers", "arm_kick", "arm_shaft", "frost_rotor",
    "zero_admission", "wall_water", "frost_float", "arm_secondary",
    "charge_switch", "bee_capacity", "serges_slots", "drop_rows",
    "victoroid_drop", "bee_admission", "violen_particles", "gravity_reactions", "traffic_reentry", "hologram_window",
    "bomb_seek", "fang_ricochet", "x3_heart_timing",
    "turn_cannon_flight", "chassis_detach",
    "x3_buffalo_grab", "hurt_window", "bomb_salvo", "x3_wall_hyper", "x3_contact_mirror",
    "bomb_slot_order", "x3_sigma_policy", "blade_reuse", "crystal_clock", "road_carrier_bound",
    "x3_drill_release", "sea_attacker_contact", "batton_opening", "contact_edges",
    "gator_wave", "sea_contact_timing",
    "x3_gauntlet", "gator_surf", "sunset_clock",
    "slimer_anchor", "pararoid_choice", "x3_barrier_order",
    "mandrill_dash", "slidame_pressure",
    "mandrill_climb", "slidame_exit",
    "mandrill_ice", "slidame_defeat", "x3_capsule_contact",
    "slidame_kick", "x3_hornet_cleanup", "x3_pause_clock",
    "croaker_weather", "croaker_hop",
    "mammoth_stun", "croaker_toss", "kurageil_cleanup",
    "croaker_volley", "croaker_retreat",
    "croaker_hit",
    "spawn_delay", "solar_light", "hangerter_contact",
    "solar_rider", "solar_slots",
    "solar_flight", "x3_current_motors",
    "solar_chain", "capsule_admission",
)
ADAPTERS = ("x1_armor_choice", "door_geometry", "x1_platform_comparison", "x1_effect_comparison")
FAMILIES = ADAPTERS + STANDARD


@dataclass(frozen=True)
class Family:
    name: str
    source: str
    fixture: str
    selection: str
    recorded: dict
    extra_definitions: tuple = ()


def load(name):
    if name not in FAMILIES:
        raise ValueError(f"Unknown managed study {name}")
    module = importlib.import_module("native_"+name)
    if name in STANDARD:
        rows, _ = visits.recorded(module.DEST, module.CASES)
        if len(rows) != len(module.CASES):
            raise ValueError(f"Duplicate output in {name}")
        return Family(name, module.CS_NAME, module.FIXTURE, module.FILTER, rows,
                      getattr(module, "EXTRA_DEFINITIONS", ()))
    data = json.loads((module.DEST/"comparison.json").read_text(encoding="utf-8"))
    measured = data["observed"]
    if name == "x1_armor_choice":
        return Family(name, "ArmorWindowTests.cs", module.fixture(),
                      "FullyQualifiedName~ResearchX1ArmorChoice", {"armor": measured})
    if name == "door_geometry":
        queries, _ = module.traces({g: asm.load_game(g) for g in module.maps.GAMES})
        return Family(name, "NativeDoorGeometryTests.cs", module.source(queries),
                      "FullyQualifiedName~ResearchDoorGeometry", {"doors": measured})
    if name == "x1_effect_comparison":
        # Its individual recorder omits the initial sample. Validate the shared
        # input state at tick zero as well as every subsequent measurement.
        initial = [0, 1, 0, 128*256, 100*256, 0, 0, 0]
        rows = {key: [initial, *measured[key]] for key in module.RECOIL}
        rows["controls"] = {key: value for key, value in measured.items() if key not in rows}
        return Family(name, module.CS_NAME, module.source(), module.SELECTION, rows)
    return Family(name, "NativePlatformComparisonTests.cs", module.source(),
                  "FullyQualifiedName~ResearchNativePlatforms", {"platforms": module._unpacked(measured)})


def new_filter(term, prior):
    """VSTest uses case-insensitive substring matching for fully qualified names."""
    pattern = "FullyQualifiedName~"
    if not re.fullmatch(pattern + r"[a-zA-Z0-9_.]+", term):
        return False
    value = term[len(pattern):].lower()
    for old in prior:
        other = old[len(pattern):].lower()
        if value in other or other in value:
            return False
    return True


def plan(families):
    """Catch overlapping test filters or output paths before starting a build."""
    sources, cases, filters = {}, {}, []
    names = set()
    for family in families:
        if family.name in names:
            raise ValueError(f"Duplicate managed family {family.name}")
        names.add(family.name)
        source = family.source
        if (not re.fullmatch(r"[a-zA-Z][a-zA-Z0-9_]*\.cs", source)
                or source.lower() in {s.lower() for s in sources} or not family.fixture.strip()):
            raise ValueError(f"Unsafe, empty or duplicate test source {source}")
        if not family.recorded:
            raise ValueError(f"No cases for {family.name}")
        sources[source] = family.fixture
        for term in family.selection.split("|"):
            if not new_filter(term, filters):
                raise ValueError(f"Unsafe or overlapping managed filter {term}")
            filters.append(term)
        for key, samples in family.recorded.items():
            if (not re.fullmatch(r"[a-zA-Z0-9_-]+", key) or key.lower() in cases
                    or not isinstance(samples, (dict, list)) or not samples):
                raise ValueError(f"Unsafe, empty or duplicate output {key!r} in {family.name}")
            cases[key.lower()] = key
    if not cases:
        raise ValueError("No managed families")
    return sources, "|".join(filters), tuple(cases.values())


def digest(data):
    """Hash JSON values with exact types and stable object ordering."""
    return sha256(json.dumps(data, sort_keys=True, separators=(",", ":"), allow_nan=False).encode()).hexdigest()


def first_change(left, right, path=()):
    """Depth-first relative to the report structure. A list index is zero-based."""
    if type(left) is not type(right):
        return dict(path=path, recordedType=type(left).__name__, measuredType=type(right).__name__)
    if isinstance(left, (list, dict)):
        if isinstance(left, dict):
            if set(left) != set(right):
                return dict(path=path, missing=sorted(set(left)-set(right)), extra=sorted(set(right)-set(left)))
            keys = sorted(left)
        else:
            keys = range(min(len(left), len(right)))
        for key in keys:
            if change := first_change(left[key], right[key], (*path, key)):
                return change
        if len(left) != len(right):
            return dict(path=path, recordedLength=len(left), measuredLength=len(right))
    elif left != right:
        return dict(path=path, recorded=left, measured=right)
    return None


def compare(families, observed):
    _, _, cases = plan(families)
    if set(cases) != set(observed):
        raise ValueError("Incomplete or unexpected managed receipts")
    rows = {}
    for family in families:
        recorded = family.recorded
        results = {k: observed[k] for k in recorded}
        if any(not isinstance(v, (dict, list)) or not v for v in results.values()):
            raise ValueError(f"Empty managed data for {family.name}")
        differences = {k: first_change(v, results[k]) for k, v in recorded.items() if digest(v) != digest(results[k])}
        rows[family.name] = dict(cases=len(recorded), fixtureSha256=sha256(family.fixture.encode()).hexdigest(),
                                 recordedSha256=digest(recorded), measuredSha256=digest(results),
                                 changed=len(differences), firstChanges=differences)
    return dict(cases=len(cases), changed=sum(r["changed"] for r in rows.values()), families=rows)


def input_stamp(*, extra_definitions=()):
    """Hash tracked input paths and bytes using the same inclusion rules as the temporary build."""
    patterns = input_patterns(enemy_definitions=True, extra_definitions=extra_definitions)
    names = subprocess.check_output(
        ["git", "ls-files", "-z", "--", *patterns], cwd=asm.ROOT).decode().split("\0")
    files = {}
    for name in names:
        if name and Path(name).parts[0] not in ("tools", "docs"):
            path = asm.ROOT/name
            if not path.is_file():
                raise ValueError(f"Missing tracked input {name}")
            files[name] = asm.source_sha256(path)
    if not files:
        raise ValueError("No tracked sources")
    return dict(files=len(files), sha256=digest(files))


def measure(families, *, inspect=None):
    sources, selection, names = plan(families)
    projects = tuple(sorted({project for family in families for project in family.extra_definitions}))
    before = input_stamp(extra_definitions=projects)
    result = run_fixture(sources, selection, lambda root: visits.read_cases(root, names), enemy_definitions=True,
                         extra_definitions=projects)
    if input_stamp(extra_definitions=projects) != before:
        raise ValueError("Managed inputs changed during the measurement")
    report = dict(inputs=before, **compare(families, result))
    if inspect is not None:
        inspect(report, result)
    return report


def select(requested, prior):
    if requested:
        return requested
    if prior is None:
        return FAMILIES
    names = list(prior["families"])
    if not names or set(names) - set(FAMILIES):
        raise ValueError("Unknown or empty family list in the reference report")
    return names


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--family", action="append", choices=FAMILIES, help="Repeat to select a subset")
    parser.add_argument("--report", type=Path, help="Save the comparison to a new JSON file")
    parser.add_argument("--check", type=Path, help="Require the same inputs and deltas as this prior run")
    parser.add_argument("--check-cpu", type=Path,
                        help="Also repeat the paired CPU comparisons in this reference file")
    parser.add_argument("--cpu-report", type=Path, help="Save paired CPU counts to a new file")
    args = parser.parse_args()
    paths = [p.resolve() for p in (args.report, args.cpu_report) if p]
    if len(paths) != len(set(paths)) or any(p.exists() for p in paths):
        parser.error("Choose distinct new report paths")
    prior = json.loads(args.check.read_text(encoding="utf-8")) if args.check else None
    inspect = None
    selected = select(args.family, prior)
    if args.check_cpu or args.cpu_report:
        from native_managed_profiles import STUDIES, verify
        if not set(STUDIES) <= set(selected):
            parser.error("Include all paired studies for CPU comparison")

        def inspect(report, measured):
            verify(args.check_cpu, report, measured, args.cpu_report)
    report = measure([load(name) for name in selected], inspect=inspect)
    encoded = json.dumps(report, indent=2, allow_nan=False)+"\n"
    if args.report:
        with args.report.open("x", encoding="utf-8", newline="\n") as stream:
            stream.write(encoded)
    print(f'{report["cases"]} cases, {report["changed"]} different from the historical observations')
    if args.check:
        if digest(prior) != digest(report):
            raise SystemExit("Managed comparison changed")
    elif report["changed"]:
        raise SystemExit("Review the changed observations before recording any new baseline")


if __name__ == "__main__":
    main()
