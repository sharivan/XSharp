"""B438. X1 ordinary capsule emergence and first-object masking, before BG composition."""

from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

import annotated_routines as asm
from native_object_programs import catalogue, probe_set
from native_object_pixels import opaque_points
from native_obj_order import Submission, mode1_winner, project
import native_resource_streams as streams
import native_x1_oam_order as oam
from test_x1_bank81_effects import foreground
from test_x1_boss_victory import _queue_reset

BODY, MASK = 0xE68, 0x1928
SELECTORS = {2: 1, 4: 1, 5: 8, 8: 2}
RECEIPT = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b438-capsule-rise.json"


def require(condition, why):
    if not condition:
        raise AssertionError(why)


def page(image):
    # Resource $25 uses the resident tiles $40..$5F. Its stage job sets
    # the attributes but requests no additional VRAM transfer.
    p, _ = streams.probe("X1", image, 0x25)
    vram, valid = bytearray(65536), bytearray(65536)
    for address, value in p.writes:
        if 0x7F0000 <= address < 0x7F0400:
            offset = 0xC800 + address - 0x7F0000
            vram[offset] = value
            valid[offset] = 1
    return vram, valid


def scene(image, stage, full=False):
    p = foreground(image, stage)
    q, _ = probe_set("X1", image, catalogue("X1", image), stage, SELECTORS[stage])
    for address, value in q.writes:
        if 0x7F8200 <= address < 0x7F8400:
            p.put(address, value)
    require((p.byte(0x7F8225), p.byte(0x7F8325)) == (0, 0x28), "Missing stage binding")
    p.put(BODY, 1)
    p.put(BODY + 10, 0x4D)
    if full:
        for d in range(MASK, 0x1D08, 32):
            p.put(d, 0x100, 2)
    for tick in range(50):
        _queue_reset(p, tick)
        p.d = BODY
        p.run(0x87CA7B, limit=6000)
        if tick == 0:
            x, y = p.word(BODY + 5), p.word(BODY + 8)
            # Isolate stage admission. Keep the player away and the camera
            # still. Eagle's top edge is 165 and its center column is 218.
            px, py = {2: (216, 240), 5: (218, 215)}.get(stage, (128, 128))
            p.put(0x1E4D, x - px, 2)
            p.put(0x1E50, y - py, 2)
        if p.byte(MASK):
            p.d = MASK
            p.run(0x80F4A7)
        packed = oam.pack(p)
        oam.cross_check(p, packed)
        rising = stage in (2, 5)
        masked = rising and not full and tick < 49
        require(p.word(BODY + 8) == y - (min(tick, 48)*2 if rising else 0), "Unexpected rise")
        require(p.byte(BODY + 2) == (0 if rising and tick < 48 else 2), "Material probe")
        require(packed.consumed == (() if tick == 0 else (MASK, BODY) if masked else (BODY,)), "Wrong OAM owners")
        if masked:
            require((p.word(MASK + 10), p.word(MASK + 5), p.word(MASK + 8), p.byte(MASK + 23)) ==
                    (0x1D10, x, y, 0x8D), "Unexpected mask placement")
        if rising and not full:
            require((p.word(MASK), p.byte(MASK + 19), p.word(MASK + 20), p.byte(MASK + 15)) ==
                    (0 if tick == 49 else 0x101, 255 if tick >= 48 else 48 - tick,
                     0xB720 if tick >= 48 else 0xB71D, 128 if tick == 48 else 0), "Child marker")
        for d in packed.consumed:
            wanted = (0, 8) if d == MASK else (2, 0x28)
            require((p.byte(d + 18), p.byte(d + 17)) == wanted, "Wrong OBJ selector")
        yield tick, p, packed, (x-px, y-py)


def actor(p, d):
    return Submission(d, p.byte(d+18), p.word(d+5), p.word(d+8), p.byte(d+17),
                      p.byte(d+22), p.byte(d+23), p.byte(d+24), p.byte(d+25))


def check_mask(image, obj):
    shape = Submission(MASK, 0, 24, 50, 8, 0x26, 13, 0)
    dots = opaque_points(project("X1", image, [shape], (0, 0), 0), *obj)
    heights = (2, 0, 1, 1, 0, 2)
    require(len(dots) == 4560 and all(y >= heights[x//8] for x, y in dots), "Irregular top edge")


def samples(image, stage, obj, full):
    output = sha256()
    hidden = []
    for tick, p, packed, camera in scene(image, stage, full):
        actors = [actor(p, d) for d in packed.consumed]
        parts = project("X1", image, actors, camera, packed.prefix)
        dots = opaque_points(parts, *obj)
        winner = bytearray(256*224)
        covered = 0
        for (x, y), hits in dots.items():
            first, color = hits[0]
            if first.owner == MASK and any(part.owner == BODY for part, _ in hits):
                covered += 1
                require(first.entry.priority == 0 and hits[-1][0].entry.priority == 2, "Priority")
                require(mode1_winner(9, first.entry, {1: False}) == "BG1L", "Lower BG1 should win")
            winner[256*y+x] = (16 if first.owner == BODY else 0) + (color & 15)
        output.update(winner)
        hidden.append(covered)
    return dict(stage=stage, full=full, hidden=hidden, indices=output.hexdigest().upper())


def collect():
    image = asm.load_game("X1")
    obj = page(image)
    check_mask(image, obj)
    return [samples(image, stage, obj, full)
            for stage, full in ((2, False), (5, False), (4, False), (8, False), (5, True))]


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X1"), "Requires the supplied X1 USA revision")
class CapsuleRise(unittest.TestCase):
    def test_emergence_and_visible_owner(self):
        self.assertEqual(RECEIPT.read_text(), json.dumps(collect(), indent=2) + "\n")


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        RECEIPT.write_text(json.dumps(collect(), indent=2) + "\n")
    else:
        unittest.main()
