"""B166. X2 USA checkpoint starts, streamed locks and standard forward doors.

Each numbered visit is a dispatch of $00:9785 from the first $D2=4 visit.
The shared stage harness drains the presentation queues between visits.
"""
from dataclasses import dataclass
from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_layouts as layouts
from native_x2_snail_cliff import Cliff, EFFECTIVE, REQUEST, words
from test_x2_bank01_pickups import foreground
from test_x2_crab_rematch import play, run, start, world

WRITE = 0x02EB8F
LOCK, NEXT = 0x1D28, 0x1D48
CLAMP = (0xE095, 0xE0B9)
DOOR = (0x01E0C3, 0x01E0C6)
CAMERA = 0x1E58
SITES = frozenset((0x01FC87, 0x01FCA0, 0x01E0EC, 0x01E0FE, *DOOR, 0xDDDE, 0xE08F, *CLAMP, 0xE0B0, 0xE0CC,
                   0xE166, 0xE1A4, 0xE1E4, 0xCF3C, 0x02EB57, WRITE, 0xDC50))
ENTRY = ((0x1E70, 4608), (0x1E78, 1792), (0x1E6E, 4864))
NORMAL = ((0x1E70, 4608), (0x1E6E, 4096))
EXIT = ((0x1E6E, 5120),)


class Corridor(Cliff):
    def _write(self, address, value, bits):
        if self.trace[-1] == WRITE:
            if (self.db, self.m, self.ix, bits) != (2, 16, 16, 16):
                raise ValueError("Unexpected lock write mode")
            self.commands_seen.append((self.d, self.word(self.d+4), self.y//4+1, self.x, value))
        super()._write(address, value, bits)


def checkpoint(image, index):
    """Use the stage 01 foreground and let the checkpoint loader admit its own slots."""
    p = Corridor(image, db=6)
    p._ram = foreground(image, 1)._ram
    p.commands, p.stores, p.commands_seen = [], [], []
    p.run(0x801A, stop={0x8047}, limit=4000)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[1]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    p.put(0x1FAD, 1)
    p.put(0xD0, 2)
    p.keys, p.requests = [], []
    run(p, 0x972A, limit=50000)
    p.put(0x1FB4, index)
    start(p)
    p.put(0x213F, 0)
    return p


@dataclass(frozen=True)
class Visit:
    world: tuple
    effective: tuple
    request: tuple
    checkpoint: int
    hold: int
    sites: tuple
    stores: tuple
    locks: tuple
    doors: tuple


def advance(p, pad):
    if p.byte(0xD2) != 4:
        raise ValueError("Unexpected stage transition")
    p.stores.clear()
    p.commands_seen.clear()
    play(p, pad)
    if p.byte(0x40) or p.byte(0x50):
        raise ValueError("Unexpected asynchronous task")
    return Visit(world(p), words(p, EFFECTIVE), words(p, REQUEST), p.byte(0x1FB4),
                 p.byte(0x1F28), tuple(pc for pc in p.trace if pc in SITES), tuple(p.stores),
                 tuple(p.commands_seen), tuple((a, p.byte(a+1), p.byte(a+11)) for a in
                                              range(0x1518, 0x1818, 48) if p.byte(a) and p.byte(a+10) == 7))


def isolated(image, event, slot, player, camera):
    """Run one event handler in its own slot with the supplied camera and player."""
    p = Corridor(image, db=6, d=slot)
    p.commands, p.stores, p.commands_seen = [], [], []
    p.put(0x1FAD, 1)
    p.put(slot, 1)
    p.put(slot+5, event.x, 2)
    p.put(slot+8, event.y, 2)
    p.put(slot+10, event.selector)
    p.put(slot+11, event.parameter)
    p.put(0x09DC, 255)
    p.put(0x09DF, 255)
    for a, v in zip((0x09DD, 0x09E0, 0x1E5D, 0x1E60), player+camera, strict=True):
        p.put(a, v, 2)
    p.run(0x02EB1C)
    return p


def horizontal(image, player, candidate, right):
    """Fork after follow, immediately before the two native clamp tests."""
    p = Corridor(image, db=6, d=CAMERA, m=16)
    p.commands, p.stores, p.commands_seen = [], [], []
    p.put(0x1E66, 4864, 2)
    p.put(0x1E68, right, 2)
    p.put(0x1E5D, candidate, 2)
    p.put(0x09DC, 177)
    p.put(0x09DD, player, 2)
    p.run(0xE08F, stop={0xE0CF})
    return p


def approach(image):
    """Place the checkpoint 3 player outside the first door and refill from the event stream."""
    p = checkpoint(image, 3)
    if world(p) != (4224, 1536, 4096, 1536):
        raise ValueError("Expected stage 01 checkpoint 3")
    for _ in range(45):
        advance(p, 0)
    if world(p) != (4224, 1695, 4096, 1536):
        raise ValueError("Different landing before placement")
    for a in range(0x0D18, 0x1E18):
        p.put(a, 0)
    p.run(0xDB74, limit=4000)
    p.run(0xDB8B, limit=30000)
    for a, v in zip(EFFECTIVE+REQUEST, (4096, 4608, 1792, 1792)*2, strict=True):
        p.put(a, v, 2)
    keys = (0x09DD, 0x09E0, 0x09FA, 0x09FC, 0x1E5D, 0x1E60, 0x1E7A, 0x1E7C, 0xB5, 0xB7)
    for a, v in zip(keys, (4830, 1967)*2+(4608, 1792)*3, strict=True):
        p.put(a, v, 2)
    p.put(0x09DC, 0)
    p.put(0x09DF, 0)
    phase = p.word(0xD2)
    p.run(0x97EB)
    for _ in range(8):
        p.run(0x9803, limit=3000)
    p.put(0xD2, phase, 2)
    return p
