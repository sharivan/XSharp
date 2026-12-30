"""ENG-20261229-09, B168. X2 USA Magna Quartz. Shared receiver and live satellite order."""
from contextlib import nullcontext

from linux_movie_audit import require
from native_cx4_bridge import SynchronousMath
from native_x2_spin_contact import (
    BODY, NEXT, PLAYER, W, admit, clear, counterfire, foreground, fork, placements, player, point, step,
)
from test_x2_bank29_serges import Sine

CX, CY = 2992, 908
FIRST = 3
SELECT, WIDE, CORE, DRONE = 0x2AD018, 0x2ACE6E, 0x2ACEAA, 0x29900C
LIST = (7, 9, 10, 12, 13, 14, 18, 21, 23, 24, 25, 26, 27, 28, 30, 31, 32, 33, 34)


def advance(p, tick):
    """Use the cartridge page-two vector command with the existing sine math input."""
    # The second request can allocate a fresh satellite in this pass.
    needs_math = p.byte(NEXT) or tick <= 2 or p.word(BODY+55) == 1
    bridge = SynchronousMath(p.image, Sine()).attach(p) if needs_math else nullcontext()
    with bridge:
        return step(p, tick)


def opening(image):
    p = foreground(image, 6)
    p.run(0x00CE41, limit=1400)
    p.put(0x7F5E, 0)
    marker = placements.decode_directory(image, placements.DIRECTORIES["X2"])[6][2][80]
    require((marker.address, marker.kind, marker.selector, marker.parameter, marker.x, marker.y) ==
            (0x29EB73, 3, 0x53, 0, CX, CY), "Unexpected X2/06 placement")
    admit(p, marker, 2864, 908)
    p.put(0x40, 0)
    p.put(0x1E5D, 2816, 2)
    p.put(0x1E60, 784, 2)
    for age, (mode, action) in enumerate(((0, 4), (2, 0), (2, 2))):
        result = advance(p, age)
        require((point(p, BODY), p.byte(BODY+1), p.byte(BODY+2), p.byte(BODY+39)) ==
                ((CX, CY), mode, action, 20), "Changed camera gate or actor position")
        require((DRONE in result.trace) == (age == 2), "Changed opening admission")
    require((p.word(NEXT+10), point(p, NEXT), p.word(NEXT+39), p.word(BODY+55)) ==
            (0x4C, (2994, 910), 127, 1279), "Unexpected first flight")
    return p


def request(source, column, right, x, y, *, rising=False):
    """Request through the player helper with pose 6 or 4. Hold the player still afterwards."""
    p = fork(source)
    player(p, x, y)
    counterfire(p, p.image, 8 if column == 10 else 0, 4 if column == 3 else 0)
    p.d = PLAYER
    if rising:
        p.put(PLAYER+15, 2)  # $08:B781 reads the low flags before $08:B78A stores pose 4.
    p.put(PLAYER+17, 64 if right else 0)
    p.run(0x08B711, limit=5000)
    require(0x08B737 in p.trace and (p.byte(W), p.byte(W+10), p.byte(W+60)) == (1, column, 4 if rising else 6),
            "Different shot request")
    return p


def weapon(source, column, right=True, *, flight=False):
    """Produce an eligible weapon in isolation, retaining its pose and direction."""
    p = request(source, column, right, 2864 if right else 3070, 908)
    for i in range(7 if flight else 2):
        clear(p, FIRST+i)
        p.run(0x00D0A0, limit=38000)
    require((p.byte(W+1), p.byte(W+48), p.byte(W+17) & 64) == (2, 0, 64 if right else 0),
            "Unexpected weapon phase")
    return p


def swap(p):
    """Counterfactual order, exchanging only the two 64-byte receiver records."""
    for i in range(64):
        value = p.byte(BODY+i)
        p.put(BODY+i, p.byte(NEXT+i))
        p.put(NEXT+i, value)


def install(p, source, dx=0, dy=0, slot=W):
    """Present a snapshot at an integer displacement from the outer origin."""
    for i in range(64):
        p.put(slot+i, source.byte(W+i))
    p.put(slot+5, CX+dx, 2)
    p.put(slot+8, CY+dy, 2)


def controlled(source, dx=0, dy=0, *, drone=False, reverse=False):
    """Suppress movement of status-one weapons with the restricted pass. Actors still advance."""
    p = fork(source)
    install(p, source, dx, dy)
    p.put(0x1F25, 1)
    if reverse:
        require(drone, "Reversal needs both actors")
        swap(p)
    elif not drone:
        p.put(NEXT, 0, 2)
    return p


def single_response(p, column, protected):
    """Predict a single-shot row using the native shape selector and the damage directory."""
    row = 5 if protected else 24 if column in LIST else 8
    addr = 0x06F3A4 + p.word(0x06F3A4+2*row) + column
    return row, addr, p.byte(addr)
