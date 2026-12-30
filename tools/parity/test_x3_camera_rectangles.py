"""B72. X3 type-two slot order, half-open contact and moving-window rearming."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_frost_post import catfish
from test_x3_camera_follow import PLAYER, PREVIOUS, REQUEST, SCROLL, put, words


SLOTS = range(0x1D18, 0x1E18, 16)


def visit(p, mirror=0):
    p.d, p.s = 0, 0x1FF
    p._status(0x30)
    p.run(mirror + 0xDA23, stop=(mirror + 0xDA30,), limit=4000)


def scan(p):
    p.d, p.s = 0, 0x1FF
    p._status(0x30)
    p.run(0x00DE3A, limit=30000)


FIRST, SECOND = SLOTS[:2]
LINKS = (0xFB24, 0xFB29)
START = (256, 1536, 2560, 2560)
CONTACT = (768, 1536, 2560, 2560)


def slot(p, index, selector, status=1, link=0):
    a = SLOTS[index]
    p.put(a, status)
    p.put(a + 11, selector)
    p.put(a + 12, link, 2)
    if link:
        p.put(0x7E0000 + link, 1)


def markers(p):
    return tuple(p.byte(0x7E0000 + link) for link in LINKS)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CameraRectangles(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def fixture(self, scanner=False):
        p = Probe(self.image, db=6)
        if scanner:
            p._ram.update(catfish(self.image))
        p.put(0x1FAE, 5)
        put(p, REQUEST, START)
        put(p, PLAYER, (1537, 2696))
        put(p, SCROLL, (1409, 2560))
        put(p, PREVIOUS, (1405, 2560))
        return p

    def checked_visit(self, p, expected):
        visit(p, 0x800000)
        self.assertEqual(p.trace.count(0x03DD76), expected)
        self.assertEqual(p.trace.count(0x03DDF3), expected)
        self.assertEqual((p.db, p.s, p.d, p.m, p.ix), (6, 0x1FF, 0x1E08, 8, 8))

    def test_moving_column_claims_after_the_pass_and_initializes_next_time(self):
        p = self.fixture(True)
        p.put(SCROLL[0], 1407, 2)
        scan(p)
        self.assertNotIn(0x00DE87, p.trace)
        self.assertEqual(markers(p), (0, 0))
        p.put(SCROLL[0], 1408, 2)
        self.checked_visit(p, 0)
        scan(p)
        self.assertEqual(p.trace.count(0x00DE87), 1)
        self.assertEqual(p.trace.count(0x02D88D), 2)
        self.assertEqual(markers(p), (1, 1))
        self.assertEqual(words(p, REQUEST), START)
        for a, n, link in zip(SLOTS[:2], (3, 2), LINKS, strict=True):
            self.assertEqual((p.word(a), p.word(a + 10), p.word(a + 12)), (1, n << 8, link))
        self.checked_visit(p, 2)
        self.assertEqual(p.trace.count(0x03DD89), 2)
        self.assertEqual(p.trace.count(0x03DDCE), 1)
        self.assertEqual(p.trace.count(0x03DDE9), 2)
        self.assertEqual(words(p, REQUEST), CONTACT)
        self.assertEqual(words(p, (FIRST + 4, SECOND + 4)), (0xE997, 0xE98C))
        # The resident test ignores changes to the directory index and stage.
        p.put(0x1FAE, 1)
        p.put(SECOND + 11, 4)
        put(p, REQUEST, START)
        self.checked_visit(p, 2)
        self.assertNotIn(0x03DD89, p.trace)
        self.assertEqual(p.trace.count(0x03DDAD), 2)
        self.assertEqual(words(p, REQUEST), CONTACT)
        scan(p)
        self.assertNotIn(0x02D88D, p.trace)

    def test_zero_status_with_live_state_blocks_allocation_but_leaves_marker_free(self):
        p = self.fixture(True)
        for a in SLOTS:
            p.put(a + 1, 2)
        self.checked_visit(p, 0)
        for free, wanted, attempts in ((None, (0, 0), 2), (-2, (1, 0), 2), (-1, (1, 1), 1)):
            if free is not None:
                p.put(SLOTS[free] + 1, 0)
            scan(p)
            self.assertEqual(markers(p), wanted)
            self.assertEqual(p.trace.count(0x02D88D), attempts)
        self.assertEqual(words(p, (SLOTS[-2] + 12, SLOTS[-1] + 12)), LINKS)
        self.assertEqual(words(p, SLOTS), (0x200,) * 14 + (1, 1))

    def test_bit_seven_gate_preserves_the_regular_slot_until_unmasked(self):
        p = self.fixture()
        slot(p, 0, 2)
        slot(p, 15, 3, status=0x81)
        p.put(0x1F2A, 1)
        self.checked_visit(p, 1)
        self.assertIn(0x80DB7E, p.trace)
        self.assertEqual(words(p, (FIRST, SLOTS[-1])), (1, 0x281))
        self.assertEqual(words(p, REQUEST), START)
        p.put(0x1F2A, 0)
        self.checked_visit(p, 2)
        self.assertIn(0x80DB5D, p.trace)
        self.assertEqual(words(p, (FIRST, SLOTS[-1])), (0x201, 0x281))
        self.assertEqual(words(p, REQUEST), CONTACT)

    def test_integer_left_and_top_included_right_and_bottom_excluded(self):
        p = self.fixture()
        slot(p, 0, 2)
        for x, y, hits in ((1535, 2560, 0), (1536, 2560, 1), (1694, 2799, 1),
                           (1695, 2560, 0), (1536, 2559, 0), (1536, 2800, 0)):
            put(p, REQUEST, START)
            put(p, PLAYER, (x, y))
            for a in PLAYER:
                p.put(a - 1, 255)
            self.checked_visit(p, 1)
            self.assertEqual(p.trace.count(0x03DDCE), hits, (x, y))
            self.assertEqual(words(p, REQUEST), CONTACT if hits else START)

    def test_command_then_window_release_at_each_signed_boundary(self):
        for axis, limit in enumerate(((1216, 1759), (2240, 2864))):
            low, high = limit
            for v, retire in ((low, True), (low + 1, False), (high, False), (high + 1, True)):
                p = self.fixture()
                slot(p, 0, 2, link=LINKS[1])
                p.put(SCROLL[axis], v, 2)
                self.checked_visit(p, 1)
                self.assertEqual(words(p, REQUEST), CONTACT, (axis, v))
                self.assertEqual(p.word(FIRST), 0 if retire else 0x201, (axis, v))
                self.assertEqual(markers(p)[1], int(not retire))
                self.assertEqual(0x03DE3C in p.trace, retire)
                if retire:
                    self.assertLess(p.trace.index(0x03DDE9), p.trace.index(0x02D917))

    def test_competing_stage_one_records_commit_in_slot_order(self):
        for earlier, later, right in ((4, 6, 2048), (6, 4, 1536)):
            p = self.fixture()
            p.put(0x1FAE, 1)
            put(p, PLAYER, (1600, 576))
            put(p, SCROLL, (1472, 464))
            slot(p, 1, earlier)
            slot(p, 14, later)
            self.checked_visit(p, 2)
            self.assertEqual(p.trace.count(0x03DDE9), 7)
            self.assertEqual(words(p, REQUEST), (1280, right, 256, 512))


if __name__ == "__main__":
    unittest.main()
