"""B167. Storm Tornado deliveries to both parts of an X1 Mole Borer."""
from copy import deepcopy
from dataclasses import dataclass
from unittest.mock import patch

import annotated_routines as asm
import native_placements as placements
from test_x1_mole_borer import BODY, WEAPON, fixture, select
from test_x1_bank83_weapons import PLAYER, visit as weapons
from test_x1_boss_victory import _queue_reset


SECOND, LOWER = BODY+64, WEAPON+64
STOPS = (0x818526, 0x81816B, 0x849FBF, 0x84A46D, 0x84A66D, 0x849D07, 0x80CF02)
LOOKUP, RESULT = 0x849E40, 0x849EA4


class Trace(list):
    def __init__(self, observe):
        self.observe = observe

    def append(self, pc):
        self.observe(pc)
        super().append(pc)


@dataclass(frozen=True, slots=True)
class Case:
    dx: int
    dy: int
    charged: bool
    targets: tuple = (0,)


@dataclass(frozen=True, slots=True)
class Weapon:
    address: int
    column: int
    subtype: int
    x: int
    y: int
    phase: int
    descriptor: int
    inhibit: int


@dataclass(frozen=True, slots=True)
class Contact:
    weapon: int
    row: int
    address: int
    response: int
    hp: int
    tentative: int
    routine: int
    inhibit: int


@dataclass(frozen=True, slots=True)
class Borer:
    x: int
    y: int
    pose: int
    hp: int
    recovery: int
    probes: tuple
    hits: tuple
    accepted: bool
    restored: bool


@dataclass(frozen=True, slots=True)
class Visit:
    weapons: tuple
    drawings: int
    borers: tuple


def position(p, d):
    return p.word(d+5), p.word(d+8)


def prepare(image):
    event = placements.decode_directory(image, placements.DIRECTORIES["X1"])[3][2][5]
    if (event.index, event.kind, event.selector, event.parameter, event.x, event.y) != (5,3,44,0,416,2476):
        raise AssertionError("Different stage 03 Mole Borer placement")
    return fixture(image, event)


def setup(seed, case):
    p = deepcopy(seed)
    x, y = position(p, BODY)
    for i, dx in enumerate(case.targets):
        d = BODY+64*i
        p.put(d, 1)
        p.put(d+10, 44)
        p.put(d+5, x+dx, 2)
        p.put(d+8, y, 2)
    for a, v in ((PLAYER+5,x+case.dx), (PLAYER+8,y+case.dy), (PLAYER+32,0xA552), (0x1F8F,0xDC00)):
        p.put(a, v, 2)
    p.put(PLAYER+17, 64 if case.dx < 0 else 0)
    p.put(PLAYER+51, 10)
    p.put(PLAYER+103, asm.read(p.image, 0x86BABD, 1)[0])
    p.put(PLAYER+89, 4 if case.charged else 0)
    select(p, PLAYER)
    p.a = 0
    p.run(0x8193A8, stop=STOPS, limit=4500)
    check = p.pc, p.byte(WEAPON+10), p.byte(LOWER), p.word(0x1F8F), p.byte(PLAYER+53)
    if check != (0x81942A, 20 if case.charged else 11, 0, 0xDA00 if case.charged else 0xDB00, 1):
        raise AssertionError(check)
    return p


def receiver(p, d, *, slots=(WEAPON, LOWER)):
    select(p, d)
    p.put(0x1FA3, p.word(0x1E4D), 2)
    p.put(0x1FA5, p.word(0x1E50), 2)
    probes, pending, hits = [], [], []

    def observe(pc):
        if pc == 0x849B43:
            probes.append((p.byte(d+40), p.word(d+32), p.byte(d+39),
                           *(p.byte(s+48) for s in slots)))
        elif pc == LOOKUP:
            row = p.byte(d+40)
            if ((p.d,p.m,p.ix,p.db) != (d,8,16,0x86) or p.x not in slots
                    or p.y != p.word(0x86EF37+2*row)+p.byte(p.x+10)):
                raise AssertionError("Changed scanner entry")
            address = 0x86EF37+p.y
            pending.extend((p.x, row, address, p.byte(address), p.byte(d+39)))
        elif pc == RESULT:
            if pending[0] != p.x:
                raise AssertionError("Changed weapon slot")
            hits.append(Contact(*pending, p.byte(d+39), p.byte(p.x+1), p.byte(p.x+48)))
            pending.clear()

    with patch.object(p, "trace", Trace(observe)):
        p.run(0x80D546, stop=STOPS, limit=45000)
        if p.pc != 0x80FAA7 or pending:
            raise AssertionError(f"Unexpected end at {p.pc:06X}")
        return Borer(*position(p,d), p.byte(d+15)&127, p.byte(d+39), p.byte(d+44), tuple(probes),
                     tuple(hits), 0x83BF6F in p.trace, 0x83BF6B in p.trace)


def sweep(p, tick):
    _queue_reset(p, tick)
    weapons(p, sweep=True, stop=STOPS)
    if p.pc in STOPS:
        raise AssertionError(f"Stopped at {p.pc:06X}")
    slots = tuple(Weapon(s,p.byte(s+10),p.byte(s+11),*position(p,s),p.byte(s+2),p.word(s+32),p.byte(s+48))
                  for s in (WEAPON,LOWER) if p.byte(s))
    drawn = p.trace.count(0x82808F)
    return slots, drawn


def step(p, tick, count):
    slots, drawn = sweep(p, tick)
    return Visit(slots, drawn, tuple(receiver(p, BODY+64*i) for i in range(count)))


def play(seed, case, *, limit=135):
    p = setup(seed, case)
    for age in range(limit):
        row = step(p, age, len(case.targets))
        yield row
        if not row.weapons:
            return
    if limit == 135:
        raise AssertionError("Storm Tornado still active")


def before_receivers(seed, case, age):
    p = setup(seed, case)
    for t in range(age):
        step(p, t, len(case.targets))
    sweep(p, age)
    return p


def scan_start(prefix):
    """Capture the actual first scanner boundary and preserve its inputs."""
    p = deepcopy(prefix)
    select(p, BODY)
    p.run(0x80D546, stop=(*STOPS,0x849B43), limit=45000)
    if (p.pc,p.d,p.m,p.ix,p.db) != (0x849B43,BODY,8,8,0x86):
        raise AssertionError("Expected body scan")
    return p


def isolated(scan, address=None, value=0):
    """Run one body scan, optionally changing one byte at the boundary."""
    q = deepcopy(scan)
    if address is not None:
        q.put(address, value)
    q.run(0x849B43, stop=STOPS, limit=7000)
    return (q.pc, q.trace.count(LOOKUP), q.byte(BODY+39), q.byte(WEAPON+1),
            q.byte(WEAPON+48), q.a&255, q.p&0xC2)
