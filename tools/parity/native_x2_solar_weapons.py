"""G03. Six controlled X2 weapon paths through a naturally charging Sole Solar."""

from functools import lru_cache
from typing import NamedTuple

from linux_movie_audit import require
from native_probe import M, X
from test_x2_croaker_hop import coordinate, signed
from test_x2_solar_descent import (
    BODY, PLAYER, WEAPON, Watch, charged, counterfire, early, enter, fork, late, point, solar, table,
)

SLOTS = range(WEAPON, 0x1318, 64)
ORB = 0x1318
INNER = 0x1198
AGE = 143
SELECTIONS = (10, 6, 14)


class Slot(NamedTuple):
    address: int
    weapon: int
    routine: int
    phase: int
    x256: int
    y256: int
    vx256: int
    vy256: int
    inhibit: int
    box: int


class Impact(NamedTuple):
    age: int
    target: int
    owner: int
    hp: int
    row: int
    cell: int
    damage: int
    before: Slot
    raw: int
    after: Slot


class Frame(NamedTuple):
    age: int
    active: int
    energy: int
    slots: tuple[Slot, ...]
    impacts: tuple[Impact, ...]
    # age, inhibit before $01:A658, inhibit after EOR, substate at $01:A65E
    toggle: tuple[int, ...]
    # Controller reset and the receiver's scan are distinct events.
    checks: tuple[int, ...]
    terminal: tuple[tuple[int, int], ...]


@lru_cache(maxsize=1)
def command(image):
    event = solar(image)[0]
    p = charged(enter(table(image), event))
    require((event.index, p.word(BODY+2), p.word(BODY+39), *point(p, BODY), *point(p, PLAYER),
             p.word(0x1E5D), p.word(0x1E60)) == (10, 0x0204, 0x0308, 904, 888, 968, 888, 776, 840),
            "Changed Sole Solar charging fixture")
    return p


def launch(image, selector, full):
    p = fork(command(image))
    counterfire(p, image, selector, 4 if full else 0)
    p.d = PLAYER
    p.run(0x08B711, limit=5000)
    require(0x08B737 in p.trace, "No launch reservation")
    return p


def state(p, d):
    return Slot(d, p.byte(d+10), p.byte(d+1), p.byte(d+2),
                coordinate(p, d, 5), coordinate(p, d, 8), signed(p.word(d+26)), -signed(p.word(d+28)),
                p.byte(d+48), p.word(d+32))


def terminal_contact(p, slot):
    """Isolate one still occupied routine-10 slot with a synthetic overlapping row-3 body."""
    q = fork(p)
    q.trace = []
    for d in SLOTS:
        if d != slot:
            q.put(d, 0)
    q.d = BODY
    q.p |= M | X
    q.x = q.y = 0
    for off, value in ((5, q.word(slot+5)), (8, q.word(slot+8)), (32, 0xC525)):
        q.put(BODY+off, value, 2)
    for off, value in ((0, 1), (10, 26), (14, 1), (17, 64), (39, 8), (40, 3), (48, 0)):
        q.put(BODY+off, value)
    q.run(0x08D79A, limit=1500)
    require(0x08D7BB in q.trace and 0x08DAD4 in q.trace, "Expected a numeric terminal overlap")
    return slot, q.byte(BODY+39)


def visit(p, age, selector, *, test_terminal=False):
    impacts, pending, toggle, checks = [], [], [], []

    def watch(pc):
        if pc == 0x08DAD4:
            require((p.db, p.m, p.ix) == (6, 8, 16) and not pending, "Unexpected response widths")
            cell = 0x06F3A4+p.y
            pending.extend((age, p.d, p.byte(p.d+10), p.byte(p.d+39), p.byte(p.d+40),
                            cell, p.byte(cell), state(p, p.x)))
        elif pc == 0x08DB38:
            require(pending and (pending[1], pending[7].address) == (p.d, p.x), "Changed receiver")
            impacts.append(Impact(*pending, p.byte(p.d+39), state(p, p.x)))
            pending.clear()
        elif pc == 0x08D7BB and p.x == INNER:
            checks.append(p.d)
        elif p.d == INNER and pc == 0x01A658:
            toggle.extend((age, p.byte(INNER+48)))
        elif p.d == INNER and pc == 0x01A65E:
            toggle.extend((p.byte(INNER+48), p.byte(INNER+55)))

    p.trace = Watch(watch)
    early(p, AGE+age)
    require(p.pc == 0x00CF10 and not pending, "Incomplete weapon and receiver pass")
    # Sample just before each response. A surviving target rewrites the slot on the same pass.
    before = {hit.before.address: hit.before for hit in impacts}
    slots = tuple(before[d] if d in before else state(p, d) for d in SLOTS if p.byte(d))
    terminal = tuple(terminal_contact(p, s.address) for s in slots
                     if test_terminal and s.routine == 10 and s.inhibit == 0)
    row = Frame(age, p.byte(0x0A0D), p.word(0x1FB8+selector) & 0x3FFF,
                slots, tuple(impacts), tuple(toggle), tuple(checks), terminal)
    p.trace = []
    late(p)
    require(p.pc == 0x00D02C, "Incomplete effect pass")
    return row


@lru_cache(maxsize=6)
def series(image, selector, full):
    p = launch(image, selector, full)
    result = []
    for age in range(512):
        row = visit(p, age, selector, test_terminal=True)
        result.append(row)
        if not row.slots and age > 5:
            return tuple(result)
    raise AssertionError("The weapon did not expire during the test window")
