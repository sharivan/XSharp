"""B167. Two freely moving Jelly Seekers and a single Strike Chain."""
from dataclasses import dataclass

from native_x2_jelly_chain import prepare
from native_x2_spin_contact import (
    APPLY, BODY, LOOKUP, NEXT, PLAYER, RETURN, SCAN, W, fork, player, point, step,
)
from test_x2_solar_descent import center, cross
from test_x2_strike_receivers import _fire, placements

SLOTS = BODY, NEXT
FOREGROUND = 3
WAIT = 106
MOVE = 15
READY = WAIT+MOVE


@dataclass(frozen=True, slots=True)
class Phase:
    tip: tuple
    routine: int
    phase: int
    inhibit: int
    saved: int
    actors: tuple
    hp: tuple
    debit: int
    drops: int
    scans: tuple
    hits: tuple
    release: tuple
    order: tuple
    link: int
    items: tuple


def centers(p):
    return tuple(point(p, d) for d in SLOTS)


def visit(p, tick):
    """Include weapon dispatch, both enemy visits, the late pass and effects."""
    energy = p.word(0x1FC4)
    r = step(p, tick)
    if any(h.weapon != W for h in r.hits):
        raise AssertionError("Unexpected additional projectile")
    probes = (0x2AC588, SCAN, LOOKUP, APPLY, RETURN, 0x00CEF1, 0x019C51,
              0x01A84E, 0x01A853, 0x01A858, 0x01A866, 0x01A872)
    order = tuple(pc for pc in r.trace if pc in probes)
    items = tuple((d, p.byte(d+10), p.byte(d+40), point(p, d)) for d in (0x1518, 0x1548) if p.byte(d))
    return Phase(point(p, W), p.byte(W+1), p.byte(W+2), p.byte(W+48), p.byte(W+63), centers(p),
                 tuple(p.byte(d+39) for d in SLOTS), energy-p.word(0x1FC4),
                 r.trace.count(0x1A866), r.scans, r.hits, tuple(not p.byte(d) for d in SLOTS),
                 order, p.word(W+61), items)


def fire(prefix, charged, right):
    p = fork(prefix)
    _fire(p, p.image, charged, right)
    return p


def trial(prefix, charged, right, tick=READY):
    p = fire(prefix, charged, right)
    for age in range(64):
        yield visit(p, tick+age)
        if not p.byte(W):
            return
    raise AssertionError("Hook still active after 64 dispatches")


class Swimmers:
    def __init__(self, image):
        terrain, _, _ = prepare(image)
        events = placements.decode_directory(image, placements.DIRECTORIES["X2"])[FOREGROUND][2]
        self.pair = events[62], events[65]
        if [(e.index, e.address, e.kind, e.selector, e.parameter, e.x, e.y) for e in self.pair] != [
                (62, 0x29DFD2, 3, 0x32, 0, 1188, 1818),
                (65, 0x29DFE9, 3, 0x32, 0, 1342, 1824)]:
            raise AssertionError("Unexpected stage 03 entries")
        self.prefixes = {}
        for reverse in (False, True):
            p = fork(terrain)
            ordered = self.pair[::-1] if reverse else self.pair
            for e in ordered:
                cross(p, e)
            for d, e in zip(SLOTS, ordered, strict=True):
                flag = 0x7EFA02+5*e.index
                if (point(p, d), p.word(d+10), p.word(d+12), p.byte(flag)) != (
                        (e.x, e.y), 0x32, flag & 65535, 1):
                    raise AssertionError("Marker reservation differs")
            center(p, self.pair[0], 6)
            p.put(0x1E5D, 1136, 2)
            p.put(0x09D6, 1, 2)
            self.prefixes[reverse] = p

    @staticmethod
    def warm(p, tick, x):
        # Explicit current and saved player coordinates. The swimmers
        # select directions, advance and establish their own hitboxes.
        player(p, x, 1828)
        step(p, tick)
        if tick == 0:
            for d, link in zip(SLOTS, (0x1818, 0x1838), strict=True):
                if p.word(d+56) != link or p.byte(link+10) != 0x23:
                    raise AssertionError("Unexpected companion")
        if p.word(0x09D6) != 1 or any(p.word(d+39) != 0x304 for d in SLOTS):
            raise AssertionError("Changed starting seed, receiver row or HP")

    def approaches(self, reverse):
        p = fork(self.prefixes[reverse])
        start = []
        for t in range(WAIT):
            self.warm(p, t, 1265)
            start.append(centers(p))
        for right in (True, False):
            q = fork(p)
            path = start[:]
            for t in range(WAIT, READY):
                self.warm(q, t, 1265 + (-2 if right else 2)*(t+1-WAIT))
                path.append(centers(q))
            yield right, q, tuple(path)

    def separated(self, reverse, right, distance):
        p = fork(self.prefixes[reverse])
        for t in range(4):
            self.warm(p, t, 1188-distance if right else 1342+distance)
        return p
