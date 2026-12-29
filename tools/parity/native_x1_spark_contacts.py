"""B167. X1 Electric Spark body, drill, opposite launch and split deliveries."""
from copy import deepcopy
from dataclasses import dataclass

import annotated_routines as asm
from native_x1_storm_contacts import (
    BODY, LOWER, PLAYER, STOPS, WEAPON, Case, _queue_reset, position, prepare, receiver, select, weapons,
)

POOL = tuple(WEAPON+64*i for i in range(8))


@dataclass(frozen=True, slots=True)
class Spark:
    index: int
    subtype: int
    x: int
    y: int
    phase: int
    routine: int
    visible: int
    flags: int
    fx: int
    fy: int
    inhibit: int
    descriptor: int


@dataclass(frozen=True, slots=True)
class Visit:
    owners: int
    charged: int
    shots: tuple
    borers: tuple


def setup(seed, case):
    p = deepcopy(seed)
    x, y = position(p, BODY)
    for i, dx in enumerate(case.targets):
        d = BODY+64*i
        p.put(d, 1)
        p.put(d+10, 44)
        p.put(d+5, x+dx, 2)
        p.put(d+8, y, 2)
    for a, v in ((PLAYER+5,x+case.dx), (PLAYER+8,y+case.dy), (PLAYER+32,0xA552), (0x1F91,0xDC00)):
        p.put(a, v, 2)
    p.put(PLAYER+17, 64 if case.dx < 0 else 0)
    p.put(PLAYER+51, 12)
    p.put(PLAYER+103, asm.read(p.image, 0x86BABE, 1)[0])
    p.put(PLAYER+89, 4 if case.charged else 0)
    select(p, PLAYER)
    p.a = 0
    p.run(0x8193A8, stop=STOPS, limit=4500)
    check = p.pc, p.byte(WEAPON+10), p.byte(LOWER), p.word(0x1F91), p.byte(PLAYER+53)
    if check != (0x81942A, 21 if case.charged else 12, 0, 0xDA00 if case.charged else 0xDB00, 1):
        raise AssertionError(check)
    return p


def sweep(p, t, case):
    _queue_reset(p, t)
    weapons(p, sweep=True, stop=STOPS)
    if p.pc in STOPS:
        raise AssertionError(f"Unexpected weapon boundary {p.pc:06X}")
    shots = []
    for i, s in enumerate(POOL):
        if not p.byte(s):
            continue
        if p.byte(s+10) != (21 if case.charged else 12):
            raise AssertionError("Unexpected slot ID")
        shots.append(Spark(i,p.byte(s+11),*position(p,s),p.byte(s+2),p.byte(s+1),p.byte(s+14)>>7,
                           p.byte(s+15),p.byte(s+4),p.byte(s+7),p.byte(s+48),p.word(s+32)))
    return tuple(shots)


def run(seed, case, limit=60):
    p = setup(seed, case)
    for t in range(limit):
        shots = sweep(p, t, case)
        borers = tuple(receiver(p, BODY+64*i, slots=POOL) for i in range(len(case.targets)))
        yield Visit(p.byte(PLAYER+53),p.byte(PLAYER+125),shots,borers)
        if not shots:
            return
    raise AssertionError("No terminal visit")
