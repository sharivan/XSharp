"""B167. Speed Burner and a carried hitbox against ordinary X2 USA receivers."""

from linux_movie_audit import require
from native_x2_jelly_chain import prepare
from native_x2_spin_contact import W, player, step
from test_x2_solar_descent import BODY, PLAYER, counterfire, enter, fork, point, solar, table

SOURCE = 0x10
AIR, GROUND = 0x5E, 0x5C
SHOT, CARRIED, WET = 0x0E, 0x17, 0x23
ENERGY = 0x1FB8+SOURCE


def stage(image, moving):
    """Use a real placement and its original receiver. No changes to the image."""
    if moving:
        return prepare(image)[:2]
    return table(image), solar(image)[0]


def approach(case, dx, dy=0):
    base, event = case
    p = enter(base, event, dy)
    player(p, event.x+dx, event.y+dy)
    p.put(0x09D6, 1, 2)
    for i in range(4):
        require(not step(p, i).hits, "Unexpected contact before firing")
    require((event.index, p.word(BODY+39), p.byte(BODY+10)) in
            ((10, 0x0308, 0x1A), (49, 0x0304, 0x32)), "Different receiver or entry pose")
    return p


def fire(before, charged, *, right=False):
    """Offer a single normal or charged request at the on-foot release handler."""
    p = fork(before)
    counterfire(p, p.image, SOURCE, 4 if charged else 0)
    p.d = PLAYER
    for offset, value in ((17, 64 if right else 0), (105, 64 if right else 0),
                          (59, 0 if charged else 64), (2, 8), (3, 1)):
        p.put(PLAYER+offset, value)
    p.run(0x0898CD, stop={0x0898DC}, limit=5500)
    require(0x08B737 in p.trace and (p.word(W), p.word(W+10), p.word(ENERGY)) ==
            (1, CARRIED if charged else SHOT, 0xD900 if charged else 0xDB00), "Wrong weapon or cost")
    return p


def advance(p, age, *, run_player=True):
    """The launch replaces the first player call only. Keep live weapon and actor passes."""
    path = ()
    if age and run_player:
        p.trace = []
        p.run(0x00CEA4, stop={0x00CEAB}, limit=100000)
        path = tuple(p.trace)
        p.trace = []
    return path, step(p, 4+age)
