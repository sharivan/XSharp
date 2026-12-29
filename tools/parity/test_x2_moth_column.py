"""B94. Natural marker admission, camera and occupancy controls in X2 USA."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
import native_x2_moth_approach as route
from test_x2_bank04_pararoid import BODY, JUNK
from test_x2_pararoid_tube import fork, point

PAIRS = [(2848*256+x, 2816*256+y) for x in (-1, 0, 255, 256, 512) for y in (-1, 0, 255, 256)]
FLAG = 0x7E0000+route.LINK
SLOTS = tuple(range(BODY, route.slope.ENDS, 64))


def scan(p, old=2719, new=2720, y=256):
    for offset, value in ((0x1E7A, old), (0x1E5D, new), (0x1E7C, y), (0x1E60, y)):
        p.put(offset, value, 2)
    p.run(0xDC50, limit=700)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class RoomColumn(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def setUp(self):
        p = Probe(self.image, db=6)
        p.put(0x1FAD, 1)
        p.run(0xDB74, limit=4000)
        p.run(0xDB8B, limit=35000)
        self.template = p

    def test_directory_and_crossing_select_the_marker_before_actor_dispatch(self):
        p = fork(self.template)
        self.assertEqual((p.word(0x7EF8BA), p.word(0x7EF8BC), p.byte(FLAG), p.word(FLAG+1), p.word(FLAG+3)),
                         (route.LINK, route.LINK+5, 0, 352, 0xD7FB))
        for old, new, hit in ((2718, 2719, False), (2719, 2720, True), (2719, 2721, True),
                              (2720, 2721, False), (3008, 3007, True), (3007, 3006, False)):
            with self.subTest(old=old, new=new):
                q = fork(p)
                scan(q, old, new)
                self.assertEqual((q.pc, q.s, q.db, q.d, q.m, q.ix), (0xDCE8, 0x1FF, 6, 0, 8, 8))
                self.assertEqual((q.byte(FLAG), q.byte(BODY)), (hit, hit))
                self.assertEqual([a for a in q.trace if a in route.MARKER], sorted(route.MARKER) if hit else [])
                self.assertNotIn(0x01C36E, q.trace)
                if hit:
                    self.assertEqual((q.word(BODY+10), q.word(BODY+12), point(q, BODY), q.word(BODY+2)),
                                     (0x12, route.LINK, (2976, 352), 0))
                    self.assertEqual(q.word(JUNK), 0)
                    self.assertEqual([a for a in q.trace if a in (0xDAEA, 0xDAFF, 0xDD60)], [0xDAEA, 0xDAFF, 0xDD60])

    def test_half_open_vertical_band_and_occupied_record(self):
        for y, hit in ((96, False), (97, True), (384, True), (385, False)):
            with self.subTest(y=y):
                p = fork(self.template)
                scan(p, y=y)
                self.assertIn(0xDD15, p.trace)
                self.assertEqual((0xDD34 in p.trace, p.byte(FLAG), p.byte(BODY)), (hit, hit, hit))
                if hit:
                    scan(p, y=y)
                    self.assertIn(0xDD34, p.trace)
                    self.assertNotIn(0xDD51, p.trace)
                    self.assertEqual((p.byte(FLAG), p.byte(BODY), p.byte(JUNK)), (1, 1, 0))

    def test_no_claim_when_all_fifteen_slot_words_are_busy(self):
        p = fork(self.template)
        for slot in SLOTS:
            p.put(slot+1, 1)
        scan(p)
        self.assertEqual(p.trace.count(0xDAEA), 15)
        self.assertIn(0xDAFA, p.trace)
        self.assertNotIn(0xDD60, p.trace)
        self.assertEqual(p.byte(FLAG), 0)
        p.put(SLOTS[-1]+1, 0)
        scan(p, 2720, 2721)
        self.assertNotIn(0xDD15, p.trace)
        self.assertEqual(p.byte(FLAG), 0)
        scan(p)
        self.assertEqual(p.trace.count(0xDAEA), 15)
        self.assertEqual((p.byte(FLAG), p.word(SLOTS[-1]), p.word(SLOTS[-1]+12)), (1, 1, route.LINK))
        self.assertTrue(all(p.word(slot) == 256 for slot in SLOTS[:-1]))


    def test_the_actor_increments_the_lock_even_when_the_player_request_is_deferred(self):
        for hp in (0, 0x80, 28, 0x9C):
            for guard in (0x80, 0x90):
                with self.subTest(hp=hp, guard=guard):
                    p = fork(self.template)
                    scan(p)
                    p.d = BODY
                    p.put(0x09FF, hp)
                    p.put(0x09DD, 2849, 2)
                    p.put(0x0A7B, 0x88)
                    p.put(0x0A7D, guard)
                    p.put(0x0A08, 3)
                    p.run(0x01C395, limit=80)
                    self.assertEqual((p.pc, p.byte(BODY+2), p.byte(0x09FF)), (0x01C3DE, 4, hp))
                    self.assertIn(0x01C3D9, p.trace)
                    actual = tuple(p.byte(a) for a in (0x0A7B, 0x0A7D, 0x0A46, 0x0A08))
                    if not hp & 127:
                        self.assertEqual(actual, (0x88, guard, 0, 4))
                    elif guard & 16:
                        self.assertEqual(actual, (0x88, guard | 32, 0, 4))
                    else:
                        self.assertEqual(actual, (0x9E, 0, 128, 1))

    def test_allocation_against_the_different_player_and_camera_comparisons(self):
        p = fork(self.template)
        scan(p)
        p.d = BODY
        p.put(0x09FF, 28)
        p.put(0x1E70, 3200, 2)
        p.put(0x1E78, 128, 2)
        p.put(0x1E7E, 640, 2)
        p.put(BODY+2, 2)
        p.put(0x09DD, 2848, 2)
        p.run(0x01C395, limit=50)
        self.assertEqual((p.pc, p.byte(BODY+2), p.byte(0x0A08)), (0x01C3DE, 2, 0))
        p.put(0x09DD, 2849, 2)
        p.run(0x01C395, limit=80)
        self.assertEqual((p.pc, p.byte(BODY+2), p.byte(0x0A08)), (0x01C3DE, 4, 1))
        self.assertEqual([p.word(0x7FCDB1+i) for i in (0, 2, 4)], [3200, 128, 640])
        self.assertEqual([p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)], [2816, 2816, 256, 256])
        self.assertIn(0x08DCDD, p.trace)
        # Once requested, the lock compares the camera even if X retreats.
        p.put(0x09DD, 2847, 2)
        for camera in (2815, 2817, 2816):
            p.put(0x1E5D, camera, 2)
            p.run(0x01C3DF, stop=(0x01C3EE,), limit=15)
            self.assertEqual(p.pc, 0x01C3EE if camera == 2816 else 0x01C3DE)
            self.assertNotIn(0x01C39D, p.trace)
            self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, BODY))


def native(image, x, camera):
    p = Probe(image, d=0xD18, db=6)
    p.put(0xD1D, 2976, 2)
    for addr, value in ((0x09DD, x), (0x1E5D, camera)):
        p.put(addr-1, value, 3)
    p.run(0x01C395, stop=(0x01C3A2, 0x01C3DC), limit=12)
    crossed = int(p.pc == 0x01C3A2)
    p._status(0x34)
    p.run(0x01C3DF, stop=(0x01C3EE, 0x01C3DC), limit=12)
    return f"{crossed} {int(p.pc == 0x01C3EE)}"


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class RoomGate(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.pairs = PAIRS

    def test_strict_integer_crossing_and_camera_equality(self):
        for x, camera in self.pairs:
            with self.subTest(player=x, camera=camera):
                self.assertEqual(native(self.image, x, camera), f"{int(x//256 > 2848)} {int(camera//256 == 2816)}")


if __name__ == "__main__":
    unittest.main()
