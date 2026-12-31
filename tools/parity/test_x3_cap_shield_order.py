"""B424. Cap Sigma's draw lists, including the shield hidden on its first visit."""

from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

import annotated_routines as asm
from native_obj_order import Submission, project, row_budget
from native_object_pixels import object_page, opaque_points
from native_object_programs import catalogue
import native_x3_object_order as order
from test_x3_cap_attacks import BODY, SHIELD, guarded_opening, with_projectiles

RECEIPT = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b424-cap-shield.json"
LIVE = os.getenv("XSHARP_TEST_KAISER_LIVE")
VISITS = (63, 64, 65, 67, 68, 71, 72, 73, 77, 82, 83, 84, 93, 94, 96,
          315, 316, 323, 324, 325, 389, 390, 413, 414, 415, 477, 478, 485,
          486, 496, 497, 728, 729, 735, 736, 737, 738, 802, 803)


def page(image):
    return object_page("X3", image, catalogue("X3", image), 13, 2, {0xCE})[:2]


def opening(image):
    p = guarded_opening(image)
    # The isolated body opening allocates $1318 on visit 4 and returns at
    # visit 569. Replay the missing projectile passes, including the first
    # invisible one. The owner is held in its final idle pose here.
    for visit in range(5, 570):
        p.d = 0
        for a in (0xA4, 0xE8, 0xEA, 0xEC):
            p.put(a, 0, 2)
        p.run(0x00D9B1, stop=(0x00D9CB,), limit=24000)
        if visit < 14:
            visible = bool(p.byte(SHIELD + 14) & 128)
            if (visible, p.byte(SHIELD + 23) & 127) != (visit > 5, 42 if 9 <= visit <= 12 else 41):
                raise AssertionError("Shield startup or first palette cycle changed")
    return p


def submitted(p):
    # Follow actual low-memory append order, ahead of the CX4 packer.
    for i, selector in enumerate(order.SELECTORS):
        for n in range(p.byte(0xE8 + i)):
            d = p.word(0x700 + 64*i + 2*n)
            if d not in (BODY, SHIELD):
                continue
            if p.byte(d + 18) != selector:
                raise AssertionError("Captured a stale selector")
            yield Submission(d, selector, p.word(d+5), p.word(d+8), p.byte(d+17),
                             p.byte(d+22), p.byte(d+23), p.byte(d+24))


def overlap(points):
    return {xy: hits[0] for xy, hits in points.items() if len({part.owner for part, _ in hits}) > 1}


def capture(t, actors, points):
    body, shield = sorted(actors, key=lambda s: s.owner)
    if (body.queue, body.attr & 63, shield.attr & 63) != (6, 0x29, 0x2B) or shield.queue not in (4, 8):
        raise AssertionError("Unexpected Cap object attributes")
    shared = overlap(points)
    first = shield if shield.queue == 4 else body
    if not shared or {part.owner for part, _ in shared.values()} != {first.owner}:
        raise AssertionError("Unexpected winner at the shield crossing")
    plane = bytearray(256*224)
    for (x, y), hits in points.items():
        plane[256*y+x] = hits[0][1]
    return dict(visit=t, x=body.x, y=body.y, pose=body.pose & 127, right=bool(body.attr & 64),
                dx=shield.x-body.x, dy=shield.y-body.y, shield=shield.pose & 127,
                reverse=bool(shield.attr & 64), queue=shield.queue, shared=len(shared),
                indices=sha256(plane).hexdigest().upper())


def collect():
    image = asm.load_game("X3")
    obj = page(image)
    p = opening(image)
    rows = []
    for t in range(1, VISITS[-1] + 1):
        # After the first turn, choose the other side for the next air attack.
        if t == 660:
            p.put(0x09DD, 1984, 2)
        with_projectiles(p, t)
        if t in (390, 803):
            fire = [0x1398, 0x13D8] if t == 390 else [0x1358, 0x1398, 0x13D8]
            slots = [p.word(0x7C0 + 2*n) for n in range(p.byte(0xEB))]
            if slots != [SHIELD, *fire] or any(p.word(d + 10) != 0x042C for d in fire):
                raise AssertionError("Unexpected air projectile order on shield return")
        if t in VISITS:
            actors = list(submitted(p))
            parts = project("X3", image, actors, (1792, 2560), 0)
            rows.append(capture(t, actors, opaque_points(parts, *obj)))
    return rows


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires supplied X3 USA revision")
class CapShieldOrder(unittest.TestCase):
    def test_ground_air_turn_and_recovery(self):
        samples = collect()
        self.assertEqual(RECEIPT.read_text(), json.dumps(samples, indent=2) + "\n")
        selected = {r["visit"]: r for r in samples}
        for visit, expected in ((64, (4, -20, 0, 32)), (65, (8, -4, -4, 404)),
                                (72, (8, -3, -4, 410)), (323, (8, -7, -17, 438)),
                                (485, (8, 3, -4, 410)), (736, (8, 7, -17, 438))):
            row = selected[visit]
            self.assertEqual(expected, (row["queue"], row["dx"], row["dy"], row["shared"]))

    @unittest.skipUnless(LIVE, "Requires the paired controlled Cap to Kaiser capture")
    def test_ground_shield_against_dma_and_native_display(self):
        from PIL import Image
        import linux_x3_kaiser_display as display

        scene, _, _ = display.evidence(Path(LIVE))
        vram, valid = page(scene.image)
        for display_id in (4088, 4647):
            dumped = scene.vram(display_id)
            self.assertTrue(all(dumped[i] == vram[i] for i in range(len(valid)) if valid[i]))
        samples = {r["visit"]: r for r in json.loads(RECEIPT.read_text())}
        total = 0
        for n in range(4610, 4649):
            command, dma = scene.active(n)
            self.assertEqual((n - 1, n), (command.start, dma))
            _, oam, colors = scene.state(n)
            self.assertTrue(order.match(scene.image, command, oam))
            if n == 4632:
                self.assertEqual([SHIELD, 0x1358], [a.owner for a in command.actors if a.queue == 4])
            actors = [a for a, k in zip(command.actors, command.kinds, strict=True) if k in (0x5E, 0x2C)]
            self.assertEqual(2, len(actors))
            owners = {a.owner for a in actors}
            parts = [part for part in command.project(scene.image) if part.owner in owners]
            points = opaque_points(parts, vram, valid)
            t = n - 4548
            if t in samples:
                self.assertEqual(samples[t], capture(t, actors, points))
            shared = overlap(points)
            physical = display.unpack(oam)
            for y in {y for x, y in shared}:
                objects, tiles = row_budget(physical, y)
                self.assertLessEqual(objects, 32)
                self.assertLessEqual(tiles, 34)
            expected = {xy: (part.entry, color) for xy, (part, color) in shared.items()}
            self.assertEqual(expected, display.oam_points(physical, dumped, set(shared)))
            with Image.open(scene.folder / f"native-{n}.png") as file:
                frame = file.convert("RGB")
            self.assertEqual((256, 224), frame.size)
            for xy, (_, color) in shared.items():
                self.assertEqual(display.palette(colors, color), display.rgb5(frame.getpixel(xy)), (n, xy))
            total += len(shared)
        self.assertEqual(11108, total)


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        RECEIPT.write_text(json.dumps(collect(), indent=2) + "\n")
    else:
        unittest.main()
