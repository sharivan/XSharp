"""X1 stage 01. Separate direct $82:C648 inputs from two ordinary $14 actor scans.

The approach uses the existing controlled camera and object set. At the
comparison visit only the player coordinates and contact word are supplied.
No player action, complete route or managed simulation runs here.
"""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import test_x1_terminal_segment as room
from native_probe import C, M, N, V, X, Z, Probe


FIRST = room.HEAD + 64
PACKAGE = "XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel"


def _flat(image, dx, foot, extra, *, y=500, previous=0xA581):
    p = Probe(image, db=0x86, d=FIRST, m=16, ix=16, x=0xABCD, y=0x1234, p=C | V | N)
    for address, value in (
        (FIRST + 5, 500), (FIRST + 8, y), (FIRST + 44, 0x5A80), (0xBAD, 500 + dx),
        (0xBB0, (y + foot - 16 - extra) & 0xFFFF), (0xBD4, previous),
        (0, 0xDEAD), (10, 0xBEEF), (14, extra),
    ):
        p.put(address, value, 2)
    return p.run(0x82C648, limit=32)


def _carry(seed, dx):
    p = deepcopy(seed)
    x, y = p.word(FIRST + 5) + dx, p.word(FIRST + 8) - 16
    for address, value in ((0xBAD, x), (0xBCA, x), (0xBB0, y), (0xBCC, y), (0xBD4, 0x5A00)):
        p.put(address, value, 2)
    stores = []
    write = p._write

    def observe(address, value, bits):
        pc = p.trace[-1]
        if pc in (0x82C63A, 0x82C71A, 0x82C726):
            if (p.db, p.m, bits, address) != (0x86, 16, 16, 0x860BAD if pc == 0x82C71A else 0x860BB0):
                raise ValueError("Unexpected player store")
            stores.append((p.d, pc, value & 0xFFFF))
        write(address, value, bits)

    p._write = observe
    try:
        room._enemies(p, 116)
    finally:
        del p._write
    return p, stores


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SegmentSupport(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.addClassCleanup(room.scene.water.cache_clear)

    def test_flat_bounds_first_rejection_and_previous_contact(self):
        for extra in (0, 4):
            for dx in (-23, -22, 0, 23, 24):
                for foot in (-1, 0, 1, 16, 17):
                    with self.subTest(extra=extra, dx=dx, foot=foot):
                        p = _flat(self.image, dx, foot, extra)
                        near = -22 <= dx <= 23
                        hit = near and 1 <= foot <= 16
                        self.assertEqual((p.pc, p.s, p.d, p.db, p.m, p.ix, p.x, p.y),
                                         (0x82C647, 0x1FF, FIRST, 0x86, 8, 8, 0xCD, 0x34))
                        self.assertEqual((p.word(0), p.word(10), p.word(14)),
                                         (500 + foot if near else 0xDEAD, 0xBEEF, extra))
                        self.assertEqual((p.word(0xBAD), p.word(0xBB0), p.word(0xBD4), p.word(FIRST + 44)),
                                         (500 + dx, 485 if hit else 484 + foot - extra,
                                          0xA585 if hit else 0xA581, 0x5A80))
                        self.assertEqual((0x82C657 in p.trace, 0x82C670 in p.trace, 0x82C677 in p.trace),
                                         (near, near and foot <= 16, hit))
                        if hit:
                            self.assertEqual((p.a, p.p), (4, M | X | C | Z))
        p = _flat(self.image, 0, 1, 4, previous=0xA585)
        self.assertEqual((p.word(0xBD4), p.word(0xBB0), p.a, p.p), (0xA585, 485, 4, M | X | C))
        self.assertIn(0x82C680, p.trace)

    def test_direct_word_wrap_and_short_pointer_control(self):
        # The two comparisons are unsigned. The subtraction is ADC
        # entered with carry clear. Its carry survives TSB and SEP.
        low = _flat(self.image, 0, 8, 0, y=7)
        self.assertEqual((low.word(0), low.word(0xBB0), low.a, low.p), (15, 0xFFF8, 4, M | X | Z))
        high = _flat(self.image, 0, 8, 0, y=0xFFF8)
        self.assertEqual((high.word(0), high.word(0xBB0), high.a, high.p & C), (0, 0xFFF0, 0xFFF8, C))
        self.assertIn(0x82C675, high.trace)
        self.assertNotIn(0x82C677, high.trace)
        # No literal word $C648 anywhere in this program bank. This
        # leaves computed dispatch and other banks open.
        self.assertNotIn((0xC648).to_bytes(2, "little"), asm.read(self.image, 0x828000, 32768))
        self.assertEqual(asm.decode(self.image, 0x82C647, 8, 8).mnemonic, "RTS")

    def test_ordered_transports_and_the_next_horizontal_pixel(self):
        # Each row gives the centered test offsets and the actual
        # sequence (follower number, snapped Y, carried X, carried Y).
        expected = {
            46: {
                0: (1, [(1, 1143, 6034, 1142)], (6034, 1142, 4)),
                14: (2, [(1, 1152, 6048, 1151), (2, 1151, 6047, 1151)], (6047, 1151, 4)),
                15: (2, [(2, 1149, 6050, 1149)], (6050, 1149, 4)),
            },
            52: {
                0: (2, [(1, 741, 6400, 739), (6, 729, 6400, 730)], (6400, 730, 4)),
                14: (6, [(i, 750, 6414, 748) for i in range(1, 6)] + [(6, 738, 6414, 739)],
                     (6414, 739, 4)),
                15: (6, [], (6416, 756, 2)),
            },
        }
        for marker, cases in expected.items():
            seed = room._first(self.image, marker)
            for t in range(1, 116):
                room._room_visit(seed, t, marker)
                self.assertNotIn(0x82C648, seed.trace)
            self.assertEqual((seed.word(FIRST + 5), seed.word(FIRST + 8), seed.word(0xBC8)),
                             (6036, 1174, 0xA552) if marker == 46 else (6400, 772, 0xA552))
            for dx, (overlaps, contacts, final) in cases.items():
                with self.subTest(marker=marker, dx=dx):
                    p, stores = _carry(seed, dx)
                    self.assertEqual(p.pc, 0x80D274)
                    self.assertNotIn(0x82C648, p.trace)
                    self.assertEqual([p.trace.count(i) for i in (0x82C533, 0x82C609, 0x82C643, 0x82C70E)],
                                     [overlaps, len(contacts), len(contacts), len(contacts)])
                    self.assertEqual(stores, [(room.HEAD + 64*i, pc, v) for i, snap, x, y in contacts
                                              for pc, v in ((0x82C63A, snap), (0x82C71A, x), (0x82C726, y))])
                    self.assertEqual([p.byte(room.HEAD + 64*i + 44) for i in range(1, 7)],
                                     [4 if i in {r[0] for r in contacts} else 0 for i in range(1, 7)])
                    x, y, mask = final
                    self.assertEqual((p.word(0xBAD), p.word(0xBB0), p.word(0xBD4)), (x, y, 0x5A00 | mask))

    def test_package_type_two_markers_and_exported_splitter_controls(self):
        _, events, _ = room.scene.water(self.image)
        with ZipFile(asm.ROOT / PACKAGE) as archive:
            rows = json.loads(archive.read("events/native.json"))
            entities = json.loads(archive.read("entities/entities.json"))
        self.assertEqual([r["index"] for r in rows if (r["type"], r["id"]) == (2, 0x14)], [46, 52])
        origins = {}
        for entity in entities:
            origin = entity["Properties"].get("origin")
            if origin:
                origins.setdefault((int(origin["x"]), int(origin["y"])), []).append(entity["ClassName"])
        for index in (44, 46, 47, 48, 52, 53):
            e = events[index]
            row = rows[index]
            self.assertEqual(tuple(row[k] for k in ("index", "type", "id", "subtype", "x", "y")),
                             (index, e.kind, e.selector, e.parameter, e.x, e.y))
            self.assertEqual(origins.get((e.x, e.y), []),
                             [] if index in (46, 52) else ["trigger_change_dynamic_property"])


if __name__ == "__main__":
    unittest.main()
