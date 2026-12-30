"""B162. X2 USA actor, effect and homing projectile controls in Morph Moth's stage."""

from dataclasses import dataclass

from linux_movie_audit import require
from native_probe import M, X
from native_x2_spin_contact import BODY, PLAYER, W, admit, clear, fork, late, launch, player, point
from test_x2_bank04_pararoid import stage
from test_x2_slidame_contact import Watch


FIRST, SECOND = 0x1318, 0x1358
DEBIT = 0x08D9E9
CONTACT = 0x08D752
ACTOR = 0x07A467
LINK = 0x07E5C4
EFFECT = 0x01F068
SITES = {ACTOR, LINK, EFFECT, CONTACT, DEBIT, 0x08D963, 0x08D9FF, 0x08DA0D, 0x08D7A3,
         0x08D7AC, 0x08D7AF, 0x07A474, 0x07A47B, 0x07E5C2, 0x07E514}


@dataclass(frozen=True)
class Sample:
    pc: int
    owner: int
    m: int
    ix: int
    a: int
    x: int
    hp: int
    pos: tuple[int, int]
    status: int


def observe(p):
    events = []

    def before(pc):
        if pc in SITES:
            events.append(Sample(pc, p.d, p.m, p.ix, p.a, p.x, p.byte(PLAYER+39),
                                 point(p, p.d), p.word(p.d+14)))

    p.trace = Watch(before)
    return events


def actor_turn(p, t):
    """Keep X and the camera fixed. The projectile pass precedes the enemy pass."""
    clear(p, t)
    p.run(0x00CEAB, stop={0x00CF10}, limit=50000)
    require(p.pc == 0x00CF10, "Incomplete weapon and actor pass")
    markers = tuple(pc for pc in p.trace if pc in (0x07A47B, 0x07A4C3, 0x07E514, 0x07A54C))
    late(p)
    require(p.pc == 0x00D02C, "Incomplete effect pass")
    return markers


def breaks(image):
    """One real marker and one ordinary Spin Wheel. Capture both nonterminal breaks."""
    terrain, progress = stage(image)
    p = fork(terrain)
    p.run(0x00CE41, limit=1500)
    p.put(0x7F5E, 0)
    p.put(0x09D6, 7638, 2)
    event = progress[112]
    require((event.address, event.kind, event.selector, event.x, event.y) ==
            (0x29D96A, 3, 22, 3856, 1680), "Wrong Garakuta marker")
    admit(p, event, 3936, 1695)
    saved, hits = {}, []
    for t in range(93):
        if t == 14:
            p = launch(p, False)
        if t in (0, 1, 13, 81, 82, 92):
            saved[t] = fork(p)
        if 0x07A47B in actor_turn(p, t):
            hits.append(t)
    require(hits == [81, 92] and p.byte(PLAYER+39) == 16, "Changed layer breaks or player HP")
    saved[93] = p
    return saved


def repair(source, start, last, keep):
    """Remove the one wheel and its outstanding request after a selected break."""
    p = fork(source)
    p.put(W, 0)
    p.put(0x1F1E, 0)
    player(p, 3780, 1668)
    saved, markers = {}, []
    for t in range(start, last+1):
        if t in keep:
            saved[t] = fork(p)
        markers.extend((t, pc) for pc in actor_turn(p, t))
        require(p.byte(PLAYER+39) == 16, f"Unexpected contact during preparation at {t}")
    saved[last+1] = p
    return saved, markers


def trial(source, t, target, *, setup=(), device=None, piece=None):
    """Move the current and saved player anchors. An isolated piece stops before presentation."""
    p = fork(source)
    player(p, *target)
    for a, value in setup:
        p.put(a, value)
    if device is not None:
        # Two opposite word controls. No data is assumed for a live bus read.
        p.put(0x0630A5, device, 2)
    events = observe(p)
    if piece is None:
        actor_turn(p, t)
    else:
        require(piece in (FIRST, SECOND) and p.byte(piece+10) == 4, "Wrong returning piece")
        clear(p, t)
        p.d = piece
        p.p |= M | X
        p.run(0x07E509, stop={0x07E5C8}, limit=4400)
        require((p.pc, p.d) == (0x07E5C8, piece), "Unfinished linked-piece contact")
    p.trace = list(p.trace)
    return p, events


def pose(p, slot):
    return p.byte(slot+10), p.byte(slot+22), p.byte(slot+23) & 127


def source(events):
    return [(e.owner, e.pos, e.hp, e.a & 255) for e in events if e.pc == DEBIT]
