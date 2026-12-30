"""X2 stage 07, B85 and B89. Two writers at rocket transfer.

Run the row 94, 123 and 127 event handlers at controlled crossings.
Compare the two complete CPU writers at the end of the white phase with
the independent checkpoint 3 calls. Keep all colors private. The package
control reports only counts of differences under the engine's row mask.
"""
from io import BytesIO
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_stage_palettes as stage
from test_x2_bank01_rocket import D, load_game, update


SPEC = stage.GAMES["X2"]
BASE = tuple(range(0x300, 0x400))
MASK = 0x42
TWO = tuple(range(0x320, 0x340)) + tuple(range(0x3C0, 0x3E0))


def projected(p):
    return tuple(stage._rgba(p.word(0x300+2*i), i) for i in range(128))


def destinations(p):
    return tuple(a & 65535 for a, _ in p.writes if 0x300 <= a & 65535 < 0x400)


def palettes():
    # The shipped level uses the object 9 variant for its arena alias.
    # Compare the object 12 approach independently of that binding.
    result = {}
    with ZipFile(stage.placements.LEVELS / "X2" / "07.xlevel") as archive:
        level = json.loads(archive.read("level.json"))
        if (level["game"], level["stageId"], level["sourceSha1"].lower()) != (
                "X2", 7, stage.asm.REVISIONS["X2"]):
            raise ValueError("Unexpected stage revision")
        states = json.loads(archive.read("resources/index.json"))
        alias = {s["objectTile"]: s["path"] for s in states
                 if s["backgroundTile"] == 0 and s["palette"] == 2}
        if 0 in alias or not alias[1] == alias[9] == alias[12]:
            raise ValueError("The published arena alias has changed")
        for state in states:
            pair = state["objectTile"], state["backgroundTile"]
            if pair not in ((9, 0), (12, 0)):
                continue
            path = state["path"]
            if path is None:
                colors = stage._bindings(archive, "X2", 7)[0]
            else:
                with ZipFile(BytesIO(archive.read(path))) as package:
                    colors = stage._bindings(package, "X2", 7)[0]
            selector = state["palette"]
            if result.setdefault(selector, colors) != colors:
                raise ValueError("Palette differs between arena bindings")
    return result


def checkpoint(image, point):
    p = stage.Reader(image, SPEC, 7, 0)
    p.put(0x1FB4, point)
    p.run(SPEC.checkpoint, stop=(SPEC.resume,))
    selector = p.byte(SPEC.selector)
    p.run(0x009E66, stop=(0x009E72,), limit=3000)
    if p.pc != 0x009E72 or destinations(p) != BASE:
        raise ValueError("Missing full checkpoint copy")
    p.check(SPEC.call, selector, stage.resolve(image, SPEC, 7, selector, 0), (SPEC.call+3,))
    return p


def crossing(p, event, backward):
    d = SPEC.slot
    p.put(d, 1, 2)
    p.put(d+2, 0, 2)
    p.put(d+10, event.selector)
    p.put(d+11, event.parameter)
    for base in (d, SPEC.player, SPEC.camera):
        p.put(base+5, event.x, 2)
        p.put(base+8, event.y, 2)
    axis = 5 if event.selector == 0x17 else 8
    position = p.word(d+axis)
    p.put(SPEC.player+axis, position-int(not backward), 2)
    p.run(SPEC.events, limit=500)
    if SPEC.loader in p.trace or p.word(d) != 0x201:
        raise ValueError("Unexpected event admission")
    p.put(SPEC.player+axis, position-int(backward), 2)
    selector = event.parameter >> 4 if backward else event.parameter & 15
    p.check(SPEC.events, selector, stage.resolve(p.image, SPEC, 7, selector, 0))


def approach(image, rows, upwards):
    p = checkpoint(image, 2)
    for index in (94, 123):
        crossing(p, rows[index], False)
    if upwards:
        crossing(p, rows[127], True)
    return p


def release(p):
    # Same post-braking actor conditions as rocket_whiten_samples.
    # Carry in the palette, request state and checkpoint from the approach.
    p.d = D
    for address, value in ((D, 1), (D+1, 2), (D+2, 8), (D+10, 0x3E)):
        p.put(address, value)
    for address, value in ((D+5, 7808), (D+8, 2686), (D+28, 0x400), (0x9DD, 7822),
                           (0x1E5D, 7679), (0x1E60, 4864), (0x09D6, 0x1234)):
        p.put(address, value, 2)
    p.put(D+7, 208)
    for visit in range(1, 65):
        update(p, visit)
        if visit < 64 and (0x01CC88 in p.trace or destinations(p)):
            raise ValueError("Unexpected earlier palette writer")


def difference(left, right):
    return tuple(sum(left[i] != right[i] for i in range(r*16+1, r*16+16)) for r in range(8))


def masked(current, target, mask=MASK):
    return tuple(target[i] if mask & (1 << (i//16)) else current[i] for i in range(128))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class OstrichTransfer(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.rows = stage.placements.decode_directory(cls.image, stage.placements.DIRECTORIES["X2"])[7][2]
        cls.bindings = palettes()

    def test_checkpoint_and_controlled_silo_crossings(self):
        p = checkpoint(self.image, 2)
        self.assertEqual(tuple(p.byte(0x1F18+i) for i in range(3)), (9, 0, 4))
        self.assertTrue(projected(p) == self.bindings[4])
        self.assertEqual(difference(masked(projected(p), self.bindings[2]), self.bindings[2]),
                         (0, 0, 15, 13, 12, 0, 0, 0))
        for index, addr, expected in ((94, 0x29EFAB, 5), (123, 0x29F08A, 6), (127, 0x29F0A8, 7)):
            row = self.rows[index]
            self.assertEqual(row.address, addr)
            crossing(p, row, index == 127)
            self.assertEqual(p.byte(SPEC.selector), expected)
            self.assertTrue(projected(p) == self.bindings[expected])
            if expected == 5:
                self.assertEqual(difference(masked(projected(p), self.bindings[2]), self.bindings[2]),
                                 (0, 0, 15, 13, 12, 0, 0, 0))
        self.assertEqual(p.byte(0x1FB4), 2)

    def test_whitening_then_two_palette_calls(self):
        q = checkpoint(self.image, 3)
        self.assertEqual(tuple(q.byte(0x1F18+i) for i in range(3)), (0, 0, 2))
        self.assertEqual(destinations(q), TWO)
        fresh = projected(q)
        self.assertTrue(fresh == self.bindings[2])
        reads = stage._ordered_reads(stage.resolve(self.image, SPEC, 7, 2, 0))
        for upwards, errors in (
            (False, (0, 0, 15, 13, 12, 15, 0, 15)),
            (True, (10, 0, 15, 13, 12, 15, 0, 15)),
        ):
            with self.subTest(upwards=upwards):
                p = approach(self.image, self.rows, upwards)
                incoming = projected(p)
                p.reads.clear()
                release(p)
                self.assertEqual((p.d, p.m, p.ix, p.db, p.s), (D, 8, 8, 6, 0x1FF))
                order = (0x01CC83, 0x01CC88, 0x018011, 0x018069, 0x01CC8E, 0x01CC91,
                         0x00B1A8, 0x00B1B2, 0x00B236, 0x01CCA2)
                pcs = list(map(p.trace.index, order))
                self.assertEqual(pcs, sorted(pcs))
                self.assertEqual((p.trace.count(0x01805A), p.trace.count(0x00B224)), (128, 32))
                self.assertEqual(destinations(p), BASE+TWO)
                self.assertEqual(p.reads, reads)
                self.assertEqual((p.byte(0x1FB4), p.byte(SPEC.selector), p.word(0xA1)), (1, 2, 2))
                self.assertEqual(tuple(p.word(k) for k in (0x9DD, 0x9E0, 0x1E5D, 0x1E60)),
                                 (6127, 96, 5984, 0))
                self.assertEqual(tuple(p.word(k) for k in (0x1E66, 0x1E68, 0x1E6E, 0x1E70)),
                                 (0, 7680, 6048, 7680))
                self.assertTrue(projected(p) == fresh)
                # Independent projections of the two actor outcomes. No
                # assumption about animated overlays or display timing.
                self.assertEqual(difference(masked(incoming, self.bindings[2]), fresh), errors)
                self.assertTrue(masked(incoming, self.bindings[2], 255) == fresh)

    def test_checkpoint_three_camera(self):
        p = checkpoint(self.image, 3)
        p.run(0x009E82, stop=(0x009E85,), limit=1900)
        self.assertEqual(p.pc, 0x009E85)
        self.assertIn(0x01820B, p.trace)
        self.assertEqual(tuple(p.word(a) for a in (0x1E5D, 0x1E60, 0x1E9D, 0x1EA0)),
                         (6056, 792, 0, 256))
        self.assertEqual(tuple(p.word(a) for a in (0x1E66, 0x1E68, 0x1E6A, 0x1E6C)),
                         (6056, 7680, 792, 792))
        self.assertEqual((p.byte(0x1E99), p.byte(0x1FB4)), (0x0C, 3))


if __name__ == "__main__":
    unittest.main()
