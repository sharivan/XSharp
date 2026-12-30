"""Private P02 profiles with camera and firing observations in the X3 enemy control."""
from dataclasses import dataclass
from functools import cache
import os
from pathlib import Path

import annotated_routines as asm
from native_x3_catfish_enemy_control import BIN, PROGRAM
from native_x3_catfish_replay import replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_frost_detached_damage import LAST
from native_x3_frost_schedule import INITIAL, from_pause
from test_x3_catfish_managed_arm import ROOT
from test_x3_catfish_managed_frost_charged import BEGIN, BOTH, variants
from test_x3_catfish_managed_frost_stride import parse


AVAILABLE = bool(ROOT and BIN and os.environ.get(INITIAL) and os.environ.get("XSHARP_TEST_ROM_X3"))
OLD, MOTION, FROZEN = "fragment-old", "fragment-motion", "fragment-held"


@dataclass(frozen=True)
class Pose:
    shooting: int
    counter: int
    source: int
    frozen: int


@dataclass(frozen=True)
class Visit:
    main: tuple
    fragments: tuple
    held: int
    before: Pose
    player: Pose
    late: Pose


def decode_camera(output):
    rows = iter(output)
    visits = {}
    for t in range(BEGIN, LAST + 1):
        prefix, pieces, states = next(rows).rsplit(";", 2)
        data = parse(iter([prefix]), t)
        fragments = tuple(tuple(map(int, row.split())) for row in pieces.split("|") if row)
        held, *values = map(int, states.split())
        if len(values) != 12 or any(len(piece) != 9 for piece in fragments):
            raise ValueError(f"Unexpected camera control fields at {t}")
        visits[t] = Visit(data, fragments, held, *(Pose(*values[k:k + 4]) for k in (0, 4, 8)))
    if next(rows, None) is not None:
        raise ValueError("Unexpected trailing camera response")
    return visits


@cache
def camera_run(profile):
    """Keep identical inputs. Isolate the camera or dispatch the pieces during recovery."""
    from managed_clock_control import run_control

    if profile not in (OLD, MOTION, FROZEN):
        raise ValueError("Unknown camera test")
    image = asm.load_game("X3")
    scene = load_scene(ROOT, FROST)
    for _, p in replay_tasks(image, scene, 1, BEGIN - 1, vectors(FROST), prepare=from_pause):
        prior = p.low()
    packet, = (line for label, limit, line in variants(image, scene, prior) if label == BOTH and limit == LAST)
    directory = Path(BIN).resolve(strict=True)
    records = [str(directory), profile + " " + packet.partition(" ")[2]]
    return decode_camera(run_control(directory, PROGRAM, records, x3_enemies=True))
