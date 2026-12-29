"""P02. Compare the restricted spark visit with the owner's action test."""
from dataclasses import dataclass
from functools import cache
from pathlib import Path

import annotated_routines as asm
from native_x3_catfish_enemy_control import BIN, PROGRAM
from native_x3_catfish_replay import replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_frost_detached_damage import LAST
from native_x3_frost_effect_dispatch import SLOTS
from native_x3_frost_schedule import from_pause
from test_x3_catfish_managed_arm import ROOT
from test_x3_catfish_managed_frost_charged import BEGIN, BOTH, variants


CONTROL, VISIT, OWNER, COMBINED = "spark-control", "spark-visit", "spark-owner", "spark-both"
LIMIT, REUSE = 870, 2133


@dataclass(frozen=True)
class DashVisit:
    main: str
    pieces: dict
    held: bool
    frozen: bool
    dashing: bool
    slots: dict


def decode(line, t):
    main, ice, pose, dashing, slots = line.rsplit(";", 4)
    if int(main.partition(" ")[0]) != t or dashing not in ("0", "1"):
        raise ValueError(f"Unexpected spark record at {t}")
    positions, occupied = {}, {}
    for record in ice.split("|"):
        if record:
            m, _, _, _, _, _, remains, x, y = map(int, record.split())
            if remains:
                if m not in SLOTS or m in positions:
                    raise ValueError(f"Duplicate or invalid ice slot at {t}")
                positions[m] = [x, y]
    for record in slots.split("|"):
        if record:
            m, kind, age = map(int, record.split())
            if m not in SLOTS or m in positions or m in occupied or kind not in (11, 49):
                raise ValueError(f"Unexpected dash slot at {t}")
            occupied[m] = kind, age
    held, *_, frozen = map(int, pose.split())
    return DashVisit(main, positions, bool(held), bool(frozen), dashing == "1", occupied)


@cache
def dash_profiles():
    from managed_clock_control import run_control

    image = asm.load_game("X3")
    scene = load_scene(ROOT, FROST)
    for _, p in replay_tasks(image, scene, 1, BEGIN - 1, vectors(FROST), prepare=from_pause):
        prior = p.low()
    packet, = (line for label, limit, line in variants(image, scene, prior) if label == BOTH and limit == LAST)
    full = packet.partition(" ")[2].split()
    directory = Path(BIN).resolve(strict=True)
    results = {}
    for group in (((CONTROL, REUSE), (VISIT, LIMIT), (OWNER, LIMIT)), ((COMBINED, LAST),)):
        records = [str(directory)]
        for name, last in group:
            controls = " ".join(full[:len(full) - (LAST - last)])
            records.append(name + " " + controls)
        output = iter(run_control(directory, PROGRAM, records, x3_enemies=True))
        for name, last in group:
            results[name] = {t: decode(next(output), t) for t in range(BEGIN, last + 1)}
        if next(output, None) is not None:
            raise ValueError("Trailing spark observations")
    return results
