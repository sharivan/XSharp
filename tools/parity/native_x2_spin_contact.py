"""ENG-20261229-08, B167. Compare scheduled X2 USA Spin Wheel contacts and redispatch."""

from dataclasses import dataclass

from linux_movie_audit import require
from test_x2_solar_descent import (
    BODY, PLAYER, WEAPON, Watch, charged, clear, counterfire, enter, fork, late, point, solar, table,
)
from test_x2_strike_receivers import admit, foreground, placements

W = WEAPON
NEXT = BODY+64
SLOTS = range(W, 0x1318, 64)
LEFT = W+128
TICK = 16
SCAN, MISS, LOOKUP, APPLY, RETURN = 0x08D79A, 0x08D7D4, 0x08DAD4, 0x08DB38, 0x08DB78


@dataclass(frozen=True)
class Contact:
    receiver: int
    weapon: int
    hp: int
    row: int
    address: int
    response: int
    part: int
    previous: int
    visible: int
    remaining: int
    routine: int
    phase: int
    inhibit: int
    result: int
    flags: int


@dataclass(frozen=True)
class Visit:
    scans: tuple
    hits: tuple[Contact, ...]
    trace: tuple[int, ...]


def launch(source, full):
    """Let the player allocation helper choose the ID and gun position."""
    p = fork(source)
    counterfire(p, p.image, 8, 4 if full else 0)
    p.d = PLAYER
    p.run(0x08B711, limit=5000)
    require(0x08B737 in p.trace and (p.byte(W+10), p.byte(W+11)) == (19 if full else 10, 0),
            "Unexpected Spin Wheel request")
    return p


def step(p, t):
    """Run the pass containing the early and late weapon branches, then service the effect pools."""
    scans, hits = [], []
    pending = []
    clear(p, t)

    def observe(pc):
        if pc == SCAN:
            scans.append((p.d, p.byte(p.d+39), p.byte(p.d+48), p.byte(p.d+14)))
        elif pc == LOOKUP:
            require(not pending and (p.m, p.ix, p.db) == (8, 16, 6) and p.x in SLOTS,
                    "Unexpected damage lookup")
            row = p.byte(p.d+40)
            at = 0x06F3A4+p.y
            require(p.y == p.word(0x06F3A4+2*row) + p.byte(p.x+10), "Changed damage row or column")
            pending.extend((p.d, p.x, p.byte(p.d+39), row, at, p.byte(at), p.byte(p.x+11),
                            p.byte(p.x+1), p.byte(p.x+14)))
        elif pc == APPLY:
            require(len(pending) == 9 and pending[:2] == [p.d, p.x], "Changed contact owner")
            pending.extend((p.byte(p.d+39), p.byte(p.x+1), p.byte(p.x+2), p.byte(p.x+48)))
        elif pc == RETURN:
            require(len(pending) == 13 and p.m == p.ix == 8 and pending[0] == p.d, "Unexpected scanner exit")
            hits.append(Contact(*pending, p.a & 255, p.p & 0xC2))
            pending.clear()

    p.trace = Watch(observe)
    p.run(0x00CEAB, stop=(0x00CF10,), limit=52000)
    require(p.pc == 0x00CF10 and not pending, "Incomplete actor pass")
    path = tuple(p.trace)
    p.trace = []
    late(p)
    return Visit(tuple(scans), tuple(hits), path)


def player(p, x, y):
    """Set current and saved integer coordinates before making the controlled request."""
    for off, value in ((5, x), (8, y), (34, x), (36, y)):
        p.put(PLAYER+off, value, 2)


def tiranos(image):
    terrain = foreground(image, 8)
    terrain.run(0x00CE41, limit=1400)
    terrain.put(0x7F5E, 0)
    event = placements.decode_directory(image, placements.DIRECTORIES["X2"])[8][2][8]
    require((event.address, event.kind, event.selector, event.x, event.y) == (0x29F0EF, 3, 63, 496, 1880),
            "Different Tiranos marker")
    admit(terrain, event, event.x-96, event.y+23)
    for n in range(TICK):
        clear(terrain, n)
        terrain.run(0x00CEAB, stop=(0x00CF10,), limit=38000)
    require((terrain.word(BODY+10), point(terrain, BODY), terrain.word(BODY+39), terrain.word(BODY+32)) ==
            (63, (493, 1892), 0x010A, 0xD4F9), "Different Tiranos activation")
    player(terrain, 501, 1892)
    return terrain


def solar_charging(image):
    event = solar(image)[0]
    p = charged(enter(table(image), event))
    require((event.index, p.word(BODY+2), p.word(BODY+39), point(p, BODY), point(p, PLAYER)) ==
            (10, 0x204, 0x308, (904, 888), (968, 888)), "Different Sole Solar charge")
    return p


def receiver_pair(source, hp):
    """Duplicate one active receiver into the next free slot. Keep its coordinates and pose."""
    p = fork(source)
    require(not p.word(NEXT) and len(hp) == 2, "Expected a free second slot")
    for i in range(64):
        p.put(NEXT+i, p.byte(BODY+i))
    for d, value in zip((BODY, NEXT), hp, strict=True):
        p.put(d+39, value)
    return p
