"""P02. Vary only the restricted test of a ground spark and its read of action $18."""
from dataclasses import dataclass, replace
from functools import cache, partial

import annotated_routines as asm
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import WAIT
from native_x3_frost_effect_dispatch import FULL, RESTRICTED, SLOTS
from test_x3_frost_receiver_recording import ChangedPath


SPARK, DUST, PIECE = 11, 49, 55
WINDOWS = ((349, 359), (763, 788), (3962, 3971))
HOLD_PC, ACTION, REQUIRED = 0x038F19, 0x01F613, 0x01F616


def dash_slots(r):
    return {m: r[m + 10] for m in SLOTS if r[m] and word(r, m + 10) in (0x010B, 0x0031)}


@dataclass(frozen=True)
class SparkState:
    ram: bytes
    visits: tuple
    owners: tuple
    cursor: int | None


class SparkPass(TaskProbe):
    def __init__(self, image, prior, *, visit, owner):
        self.visit = visit
        self.owner = owner
        self.visits = []
        self.owners = []
        super().__init__(image, prior)

    def byte(self, addr):
        value = super().byte(addr)
        offset = addr & 65535
        if value and self.d == offset and offset in SLOTS and self.trace and self.trace[-1] in (FULL, RESTRICTED):
            if super().byte(offset + 10) == SPARK:
                pc = self.trace[-1]
                if (value, super().byte(offset + 11), self.m, self.ix) != (0x81, 1, 8, 8):
                    raise ValueError("Unexpected X3 dash spark")
                self.visits.append((pc, offset))
                if not self.visit and pc == RESTRICTED:
                    return 0
        if offset == 0x09DA and self.trace and self.trace[-1] == ACTION:
            if (self.x, self.m, self.ix, self.db) != (1, 8, 8, 6):
                raise ValueError("Unexpected spark owner read")
            provided = 0x14 if not self.owner and value == 0x18 else value
            self.owners.append((self.d, value, provided))
            return provided
        if addr == 0x06D8CB and self.trace and self.trace[-1] == REQUIRED:
            if not self.owners or self.owners[-1][0] != self.d or value != 0x14:
                raise ValueError("Unexpected X3 spark action comparison")
            self.owners[-1] += (value,)
        return value

    def step(self, pc, vector):
        if vector is None or vector.pc != HOLD_PC:
            return super().step(pc, vector)
        p = self

        class Marker:
            def __contains__(self, where):
                if where == WAIT and not p.byte(0x09CE):
                    return True
                return where == vector.pc and p.a == vector.a and p.x == vector.x and p.s - 4 == vector.stack

        self.run(pc, stop=Marker(), limit=100000)

    def continue_at(self, pad, vector, t):
        if t == 778 and not self.visit and not self.owner:
            # Interrupt at the analogous actor. The extra $0780 entry has
            # already advanced the live Y register by $10. Never write Y.
            if self.y != 0xD0:
                raise ValueError("Unexpected altered cursor")
            vector = replace(vector, y=self.y)
        return super().continue_at(pad, vector, t)


@cache
def spark_run(root, *, visit, owner):
    image = asm.load_game("X3")
    scene = load_scene(root, FROST)
    path = scene if visit and owner else ChangedPath(scene)
    factory = partial(SparkPass, visit=visit, owner=owner)
    results = {}
    for first, last in WINDOWS:
        for t, p in replay_tasks(image, path, first, last, vectors(FROST), prepare=factory):
            if any(len(entry) != 4 for entry in p.owners):
                raise ValueError(f"Missing subtype comparison at {t}")
            results[t] = SparkState(p.low(), tuple(p.visits), tuple(p.owners), p.y if t == 777 else None)
            p.visits.clear()
            p.owners.clear()
    return results
