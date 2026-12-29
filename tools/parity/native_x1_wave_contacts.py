"""B167. Fire Wave with the stage 03 Mole Borer. Follow all eight weapon records."""
from copy import deepcopy
from dataclasses import dataclass

from native_x1_storm_contacts import (
    BODY, PLAYER, STOPS, WEAPON, Borer, Trace, _queue_reset, asm, patch, position,
    prepare, receiver, select, weapons,
)


POOL = tuple(WEAPON+64*i for i in range(8))


@dataclass(frozen=True, slots=True)
class Attack:
    dx: int
    hold: int = 0
    wet: bool = False

    @property
    def charged(self):
        return self.hold == 0


@dataclass(frozen=True, slots=True)
class Flame:
    index: int
    subtype: int
    x: int
    y: int
    fx: int
    fy: int
    phase: int
    shape: int
    inhibit: int
    shown: int


@dataclass(frozen=True, slots=True)
class Visit:
    pulse: int
    admitted: int
    repeat: int
    owners: int
    charged: int
    debit: int
    seeds: tuple
    shots: tuple
    borer: Borer


def setup(seed, case):
    p = deepcopy(seed)
    select(p, PLAYER)
    p.run(0x81819E, stop=(0x8181BB,))
    if p.byte(0xC20) != 4:
        raise AssertionError("Missing repeat seed")
    x, y = position(p, BODY)
    for a, v in ((PLAYER+5,x+case.dx), (PLAYER+8,y), (PLAYER+32,0xA552), (0x1F8D,0xDC00)):
        p.put(a, v, 2)
    p.put(PLAYER+17, 64 if case.dx < 0 else 0)
    p.put(PLAYER+51, 8)
    p.put(PLAYER+103, asm.read(p.image, 0x86BABC, 1)[0])
    p.put(PLAYER+89, 4 if case.charged else 0)
    p.put(0xC18, int(case.wet))
    return p


def request(p, case, t):
    select(p, 0)
    p.run(0x80D21C, stop=(0x80D21F,))
    select(p, PLAYER)
    pulse = 0
    fire = t == 0
    if not case.charged:
        # Supply held and rising words, allowing the CPU to merge automatic repeats.
        p.put(0xBDE, 0x4000 if t < case.hold else 0, 2)
        p.put(0xBE2, 0x4000 if fire else 0, 2)
        p.run(0x818151, stop=(0x818154,))
        pulse = int(0x819FF7 in p.trace)
        p.run(0x8197C8, stop=STOPS, limit=2500)
        fire = bool(p.word(0xBE2)&0x4000)
    if fire:
        select(p, PLAYER)
        p.a = 0
        p.run(0x8193A8, stop=STOPS, limit=4500)
    if p.pc in STOPS:
        raise AssertionError("Unexpected player boundary")
    return pulse, p.byte(0x1F0D)


def step(p, case, t):
    _queue_reset(p,t)
    energy = p.word(0x1F8D)
    pulse, admitted = request(p,case,t)
    seeds = []

    def observe(pc):
        if pc == 0x839F41:
            seeds.append((POOL.index(p.x), *position(p,p.d)))

    with patch.object(p, "trace", Trace(observe)):
        weapons(p, sweep=True, stop=STOPS)
        if p.pc in STOPS:
            raise AssertionError(f"Unexpected weapon boundary {p.pc:06X}")
    shots = []
    for i,s in enumerate(POOL):
        if p.byte(s):
            if p.byte(s+10) != (19 if case.charged else 10):
                raise AssertionError("Unexpected projectile")
            shots.append(Flame(i,p.byte(s+11),*position(p,s),p.byte(s+4),p.byte(s+7),
                               p.byte(s+2),p.word(s+32),p.byte(s+48),p.byte(s+14)))
    borer = receiver(p, BODY, slots=POOL)
    return Visit(pulse, admitted, p.byte(0xC20), p.byte(PLAYER+53), p.byte(PLAYER+125),
                 energy-p.word(0x1F8D), tuple(seeds), tuple(shots), borer)


def run(seed, case, count):
    p = setup(seed,case)
    for t in range(count):
        yield step(p,case,t)
