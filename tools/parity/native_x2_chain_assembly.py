"""B167. Scheduled Strike Chain against a moving Pararoid assembly in X2 USA."""
from dataclasses import dataclass
from unittest.mock import patch

from native_x2_spin_contact import APPLY, LOOKUP, RETURN, SCAN, W
from test_x2_pararoid_receivers import (
    BODY, CENTER, FIRE, LOW, PLAYER, SCANS, START, TOP, Watch, begin, fork, point, visit,
)

RIGHT = 0x100
SLOTS = tuple(SCANS)


@dataclass(frozen=True, slots=True)
class Attack:
    launch: int
    charged: bool
    walk: int = 0


@dataclass(frozen=True, slots=True)
class Part:
    slot: int
    x: int
    y: int
    descriptor: int
    attr: int
    row: int
    health: int
    inhibit: int


@dataclass(frozen=True, slots=True)
class Touch:
    slot: int
    address: int
    response: int
    health: int
    remaining: int
    routine: int
    phase: int
    inhibit: int
    result: int
    flags: int


@dataclass(frozen=True, slots=True)
class Visit:
    tick: int
    player: tuple
    previous: int
    pose: int
    launch_pose: int
    incoming: tuple
    tip: tuple
    before: int
    routine: int
    phase: int
    saved: int
    inhibit: int
    debit: int
    parts: tuple
    eligible: tuple
    hits: tuple


def eligible_alone(p):
    """At a later receiver, remove only the prior response's weapon inhibit."""
    q = fork(p)
    q.trace = []
    q.put(W+48, 0)
    q.run(SCAN, limit=4000)
    return LOOKUP in q.trace


def attack(p, request, slots=SLOTS):
    for tick in range(request.launch-request.walk, request.launch):
        visit(p, tick, RIGHT)
    p.put(PLAYER+51, 12)
    p.put(PLAYER+103, 2)
    p.put(0x1FC4, 0xDC00, 2)
    if request.charged:
        p.put(PLAYER+89, 4)
    for age in range(55):
        tick = request.launch+age
        parts, eligible, projectile, hits, pending = [], [], [], [], []
        energy = p.word(0x1FC4)

        def observe(pc):
            if pc == SCAN and p.d in slots:
                d = p.d
                if not parts:
                    projectile.extend((*point(p,W), p.byte(W+2)))
                parts.append(Part(d, *point(p,d), p.word(d+32), p.byte(d+17), p.byte(d+40),
                                  p.byte(d+39), p.byte(W+48)))
                if 0 < p.byte(W+48) and hits and eligible_alone(p):
                    eligible.append(d)
            elif pc == LOOKUP:
                if (p.d not in slots or p.x != W or (p.m,p.ix,p.db) != (8,16,6) or
                        p.y != p.word(0x06F3A4+2*p.byte(p.d+40)) + p.byte(W+10)):
                    raise AssertionError("Unexpected response owner or column")
                at = 0x06F3A4+p.y
                eligible.append(p.d)
                pending.extend((p.d, at, p.byte(at), p.byte(p.d+39)))
            elif pc == APPLY:
                pending.extend((p.byte(p.d+39), p.byte(W+1), p.byte(W+2), p.byte(W+48)))
            elif pc == RETURN:
                hits.append(Touch(*pending, p.a & 255, p.p & 0xC2))
                pending.clear()

        with patch.object(p, "trace", Watch(observe)):
            visit(p, tick, 0 if request.charged else FIRE|RIGHT)
            if age == 0 and (0x01892B not in p.trace or p.byte(W+10) != (21 if request.charged else 12)):
                raise AssertionError("Expected a Strike Chain player admission")
            if hits and not p.trace.index(LOOKUP) < p.trace.index(APPLY) < p.trace.index(RETURN) < p.trace.index(0x00CEF1):
                raise AssertionError("Wrong order of lookup, response and late scheduler")
        yield Visit(tick, point(p, PLAYER), p.word(PLAYER+34), p.byte(0x1F44), p.byte(W+60),
                    tuple(projectile[:2]), point(p,W), projectile[2] if projectile else -1,
                    p.byte(W+1), p.byte(W+2), p.byte(W+63), p.byte(W+48), energy-p.word(0x1FC4),
                    tuple(parts), tuple(eligible), tuple(hits))
        if not p.byte(W):
            return
    raise AssertionError("Incomplete hook")


def routes(image, requests, *, parent_index=0):
    p = begin(image, 118)
    slots = SLOTS
    if parent_index:
        # As in test_x2_pararoid_return.py, move only the initial marker.
        # The actual allocator chooses the chassis and all seven children.
        parent = BODY + parent_index * 64
        records = tuple(range(BODY, 0x10D8, 64))
        if parent not in records or p.byte(parent):
            raise AssertionError("Expected a vacant parent slot")
        for i in range(64):
            a, b = p.byte(BODY+i), p.byte(parent+i)
            p.put(BODY+i, b)
            p.put(parent+i, a)
        slots = records
    for tick in range(START, max(r.launch-r.walk for r in requests)+1):
        for r in requests:
            if tick == r.launch-r.walk:
                yield r, tuple(attack(fork(p), r, slots))
        visit(p, tick)
