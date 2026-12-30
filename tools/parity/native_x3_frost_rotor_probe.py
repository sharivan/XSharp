"""Separate the X3 rotor's early receiver from a single late shield response."""
from dataclasses import dataclass
from functools import cache, partial

import annotated_routines as asm
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_frost_receivers import RECEIVE, ROTOR, SHIELD, ContactControl
from test_x3_frost_receiver_recording import ChangedPath


LOW, HIGH = 0x1418, 0x1458
CHECK, RETURN, RESPONSE, CLEAR = 0x04CC24, 0x04CC28, 0x04CC2A, 0x04CC35
HORIZONTAL, VERTICAL = 0x04CCF9, 0x04CD50


@dataclass(frozen=True)
class Scan:
    slot: int
    descriptor: int
    horizontal: tuple
    vertical: tuple
    carry: int


@dataclass(frozen=True)
class Result:
    ram: bytes
    scans: tuple
    responses: tuple
    clears: tuple
    draws: int


class RotorPass(TaskProbe):
    def __init__(self, image, prior, *, hit, response):
        self.responses, self.scans, self.clears = [], [], []
        self.draws = 0
        self.response = response
        super().__init__(image, prior)
        self.control = ContactControl(block_rotor=not hit)
        self.current = None
        probe = self

        class History(list):
            def append(self, pc):
                if pc == 0x04BE35:
                    probe.draws += 1
                if pc == RECEIVE:
                    probe.control.before(probe, pc)
                elif pc in (CHECK, RETURN, HORIZONTAL, VERTICAL, CLEAR):
                    probe.watch(pc)
                super().append(pc)

        self.trace = History()

    def watch(self, pc):
        if pc == CHECK and self.d == SHIELD and self.x in (ROTOR, LOW, HIGH):
            self.current = (self.x, self.word(self.x + 32))
            self.horizontal = self.vertical = ()
        elif pc == CLEAR and self.d == SHIELD:
            self.clears.append(self.x)
        elif self.current:
            if pc in (HORIZONTAL, VERTICAL) and (self.m, self.ix, self.d) != (16, 16, 0):
                raise ValueError("Unexpected overlap width or direct page")
            if pc == HORIZONTAL:
                self.horizontal = self.a, self.word(4)
            elif pc == VERTICAL:
                self.vertical = self.a, self.word(6)
            elif pc == RETURN:
                self.scans.append(Scan(*self.current, self.horizontal, self.vertical, self.p & 1))
                self.current = None

    def byte(self, addr):
        value = super().byte(addr)
        if addr & 65535 == ROTOR + 40 and self.trace and self.trace[-1] == RESPONSE and self.d == SHIELD:
            if (self.x, self.m, self.ix, value) != (ROTOR, 8, 16, 3):
                raise ValueError("Unexpected late rotor response")
            # Do not overwrite +$28. Early damage must still see the actual row.
            result = value if self.response else 0
            self.responses.append((value, result))
            return result
        return value


@cache
def rotor_run(root, *, hit, response):
    scene = load_scene(root, FROST)
    if not (hit and response):
        scene = ChangedPath(scene)
    factory = partial(RotorPass, hit=hit, response=response)
    end = 3045 if hit and not response else 2978
    rows = {}
    for t, p in replay_tasks(asm.load_game("X3"), scene, 2972, end, vectors(FROST), prepare=factory):
        rows[t] = Result(p.low(), tuple(p.scans), tuple(p.responses), tuple(p.clears), p.draws)
        p.draws = 0
        p.responses.clear()
        p.scans.clear()
        p.clears.clear()
        if p.control.encounters != 1 or p.current is not None:
            raise ValueError("Expected one rotor encounter and complete scans")
    return rows
