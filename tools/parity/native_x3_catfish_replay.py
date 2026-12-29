"""P02/P04. Optional long CPU comparisons for all six private X3 Catfish routes."""
import argparse
from collections import Counter
from dataclasses import dataclass
import os

import annotated_routines as asm
from native_x3_catfish_opening import after_external, markers, opening
from native_x3_catfish_routes import Census
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene
from native_x3_catfish_scheduler import TaskProbe, Vector, replay_tasks
from native_x3_catfish_tasks import INTERRUPTS, replay
from native_x3_catfish_workers import WORKERS
from native_x3_frost_schedule import FROST_VECTORS, from_pause


@dataclass(frozen=True)
class Interval:
    name: str
    first: int
    last: int
    pools: tuple
    # (task + logic, task only, neither) over adjacent observations.
    clocks: tuple

    def verify(self, census):
        expected = Counter(dict(zip(((1, 1), (1, 0), (0, 0)), self.clocks, strict=True)))
        if census.advances != expected or census.totals() != self.pools:
            raise AssertionError(f"{self.name} {self.first}–{self.last} "
                                 f"got {census.totals()} and {dict(census.advances)}")


ROUTES = {
    "opening": Interval(BEGIN, 1, 37, (0, 0, 0, 0, 0, 0, 0, 10, 0), (0, 36, 1)),
    "begin": Interval(BEGIN, 75, 1354, (2230, 22, 0, 2121, 420, 660, 362, 6595, 1582), (1108, 165, 7)),
    "climb": Interval(CLIMB, 1, 1363, (2726, 282, 0, 2367, 789, 423, 0, 5854, 2999), (1355, 0, 8)),
    "heart": Interval(HEART, 1, 481, (962, 382, 0, 0, 18, 0, 159, 1393, 2197), (481, 0, 0)),
    "neons": Interval(NEONS, 1, 701, (1402, 244, 0, 302, 371, 102, 12, 2711, 3085), (701, 0, 0)),
    "frost": Interval(FROST, 1, 5515, (11030, 1627, 0, 11159, 5163, 7981, 817, 26927, 3171), (5482, 12, 21)),
    "tornado": Interval(TORNADO, 1, 2035, (4070, 249, 0, 3092, 1636, 1470, 0, 7803, 2446), (2035, 0, 0)),
}


def vectors(name):
    positions = {t: Vector(v.pc, v.stack, v.a, v.x, v.y, 6, v.status)
                 for t, v in INTERRUPTS.get(name, {}).items()}
    positions.update(WORKERS.get(name, {}))
    if name == BEGIN:
        # Sample 832 precedes the last scheduler gate clear.
        positions[833] = Vector(0x008131, 0x134, 0x0160, 0x0060, 0, 6, 0x37, 0x00812E)
    if name == FROST:
        positions.update(FROST_VECTORS)
    return positions


def run(image, root, route):
    span = ROUTES[route]
    scene = load_scene(root, span.name)
    if route == "opening":
        visits = opening(image, scene)
        # Kept separate from the CPU totals.
        print(f"{len(dict(markers(scene)))} Begin scheduler marker sets including endpoints", flush=True)
    elif route == "tornado":
        visits = replay(image, scene, span.first, span.last)
    else:
        prepare = {BEGIN: after_external, FROST: from_pause}.get(span.name, TaskProbe)
        visits = replay_tasks(image, scene, span.first, span.last, vectors(span.name), prepare=prepare)
    c = Census(scene.sample(span.first - 1))
    for expected, (t, p) in zip(range(span.first, span.last + 1), visits, strict=True):
        if t != expected:
            raise AssertionError(f"Expected observation {expected}, got {t}")
        c.visit(t, p)
        if t % 500 == 0:
            print(f"{route} at {t}/{span.last}", flush=True)
    span.verify(c)
    print(f"{route} {span.first}–{span.last}, {sum(c.totals())} occupied rows, "
          f"{len(c.launches)} weapon slot entries", flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("route", choices=(*ROUTES, "all"))
    selection = parser.parse_args().route
    rom = asm.load_game("X3")
    for route in ROUTES if selection == "all" else (selection,):
        run(rom, os.environ["XSHARP_TEST_X3_CAPTURES"], route)
