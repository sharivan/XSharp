"""X2 USA stage 06. Controlled entry at the last Crystal Block, through door 07/0A.

No movie, level edit, clock or frame correspondence is implied. One visit
is one dispatch from $00:9785. Supply no player, camera or actor corrections
once the native scan has filled the slots.
"""
from dataclasses import dataclass
from hashlib import sha256
from pathlib import Path
import json
import sys

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
from native_cx4_polar import component
from native_probe import Probe
from test_x2_bank01_pickups import foreground
from test_x2_crab_rematch import drain, play, run, world

EFFECTIVE = (0x1E66, 0x1E68, 0x1E6A, 0x1E6C)
REQUEST = (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)
LIMITS = (4624, 4864, 512, 1280)
START = (4960, 671, 4832, 575)
WATCH = frozenset((*EFFECTIVE, *REQUEST, 0x1E5D, 0x1E60, 0x1E89))


def words(p, keys):
    return tuple(p.word(k) for k in keys)


def directory(p):
    return bytes(p.byte(0x7EF800 + n) for n in range(514))


class Cliff(Probe):
    """Track limit writes and supply command $10 using the checked CX4 scalar model."""

    def _write(self, address, value, bits):
        super()._write(address, value, bits)
        key = address & 65535
        if key in WATCH:
            self.stores.append((self.trace[-1], key, value & ((1 << bits) - 1)))
        if 0x7F80 <= key <= 0x7F85:
            self.put(address, value, bits // 8)
        if key == 0x7F4F and value & 255 == 16:
            angle, speed = self.word(0x7F80), self.word(0x7F83)
            self.commands.append((angle, speed))
            self.put(0x7F86, component(angle + 128, speed), 3)
            self.put(0x7F89, component(angle, speed), 3)


def settled(image):
    """As in stage_five, with presentation consumption between READY calls too."""
    p = foreground(image, 6)
    p.run(0x801A, stop={0x8047}, limit=4000)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[6]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    p.put(0x1FAD, 6)
    p.put(0x1FB4, 2)
    p.put(0xD0, 2)
    p.keys, p.requests = [], []
    run(p, 0x972A, limit=50000)
    p.put(0x1FB4, 2)
    run(p, stop={0x97E3})
    run(p, 0x9D67, stop={0x815F}, limit=80000)
    cursor = directory(p)
    run(p, 0x97E6)
    for _ in range(180):
        drain(p)
        run(p, stop={0x8465})
        p.put(0xB4, 15)
        if p.byte(0xD2) == 4:
            break
    else:
        raise ValueError("Expected end of READY")
    for _ in range(55):
        play(p)
    if directory(p) != cursor or world(p) != (3184, 879, 3056, 768) or p.word(0x9DA) != 0x0200:
        raise ValueError("Review checkpoint 2 or the presentation cursor")
    return p


def position(p, start=START):
    """Synthetic starting window. Rebuild the scene from native rows, keeping the CP2 player."""
    x, y, left, top = start
    p.put(0x213F, 0)  # NTSC
    for a in range(0xD18, 0x1E18):
        p.put(a, 0)
    p.run(0xDB74, limit=4000)
    p.run(0xDB8B, limit=30000)
    for a, v in zip(EFFECTIVE + REQUEST, LIMITS * 2):
        p.put(a, v, 2)
    positions = (0x9DD, 0x9E0, 0x9FA, 0x9FC, 0x1E5D, 0x1E60, 0x1E7A, 0x1E7C, 0xB5, 0xB7)
    for a, v in zip(positions, (x, y) * 2 + (left, top) * 3):
        p.put(a, v, 2)
    phase = p.word(0xD2)
    p.run(0x97EB)
    for _ in range(8):
        p.run(0x9803, limit=3000)
    p.put(0xD2, phase, 2)
    c = Cliff(p.image, db=6)
    c.__dict__.update(vars(p))
    c.commands, c.stores = [], []
    return c


@dataclass(frozen=True)
class Visit:
    number: int
    world: tuple
    fractions: tuple
    effective: tuple
    requested: tuple
    player: tuple
    door: tuple
    pulse: tuple
    block: tuple
    events: tuple
    stores: tuple


SITES = (0xDDDE, 0xDE41, 0xE08F, 0xE104, 0xE12B, 0xE166, 0xE26A, 0xDC50, 0xCF3C,
         0x02EB71, 0x02EB8F, 0x0593CB, 0x08DF87, 0x059396, 0x01E066, 0x01E0C3, 0x01E0C6)


def approach(p, count=180, buttons=lambda i: 0x100 if i >= 10 else 0, *,
             first=1, block=0xD58, observe=None):
    """Advance consecutive visits. A separate observer can check the stage slots."""
    result = []
    cursor = directory(p)
    for i in range(first, first + count):
        if p.byte(0xD2) != 4 or any(p.byte(a) == 1 for a in (0x40, 0x50)):
            raise ValueError(("Unexpected transition or task", i))
        p.stores.clear()
        play(p, buttons(i))
        if directory(p) != cursor:
            raise ValueError(("Event directory changed", i))
        events = tuple(pc for pc in p.trace if pc in SITES)
        result.append(Visit(i, world(p), (p.byte(0x9DC), p.byte(0x9DF)),
                            words(p, EFFECTIVE), words(p, REQUEST),
                            (p.word(0x9DA), p.byte(0x9FF)), (p.byte(0x1518), p.byte(0x1519)),
                            (p.byte(0x1E88), p.byte(0x1E89), p.byte(0x1E94)),
                            (p.byte(block), p.byte(block+2), p.word(block+5), p.word(block+8)),
                            events, tuple(p.stores)))
        if observe is not None:
            observe(p, result[-1])
    return result


REPORT = asm.ROOT / "docs/parity/cloud-reviews/b72-snail-cliff.json"


def receipt(rows, commands):
    def visits(pc):
        return [r.number for r in rows if pc in r.events]

    positions = [START] + [r.world for r in rows]
    selected = (1, 2, 3, 33, 34, 49, 50, 55, 56, 99, 103, 104, 126, 128, 155, 156, 180)
    return dict(schema=1, game="X2", stage=6, sha1=asm.REVISIONS["X2"], case="B72",
                source="controlled right ledge with native placements", visits=len(rows),
                requestVisits=len(visits(0x02EB8F)), advancesY=len(visits(0xE26A)),
                startsX=visits(0x08DF87), pulseX=visits(0xE12B),
                doorRequest=visits(0x01E0C3), projections=len(commands),
                maxAbsCameraStep=[max(abs(b[i]-a[i]) for a, b in zip(positions, positions[1:])) for i in (2, 3)],
                samples=[dict(visit=r.number, playerAndScroll=r.world, effective=r.effective,
                              requested=r.requested, timerX=r.pulse[1], doorPhase=r.door[1])
                         for r in rows if r.number in selected],
                visitsSha256=sha256(json.dumps([vars(r) for r in rows], sort_keys=True,
                                               separators=(",", ":")).encode()).hexdigest())


def render(rows, commands):
    return json.dumps(receipt(rows, commands), indent=2) + "\n"


if __name__ == "__main__":
    scene = position(settled(asm.load_game("X2")))
    print(render(approach(scene), scene.commands), end="")
