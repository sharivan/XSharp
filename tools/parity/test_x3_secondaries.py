"""X3 USA stage 04. Current admission, displacement and the moving spray.

The event loader crosses one real column. Transfer the player and camera to
specific gate inputs after that crossing. The paired passes exclude other
gameplay controllers, picture output and the motor destruction route.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_placements as placements
from native_probe import Probe


EVENT = 0x1D18
SPRAY = 0x1818
BANDS = (
    (3008, 0, None), (3200, -64, 127), (3328, -128, 63), (3456, -128, 63),
    (3584, -256, 31), (3712, -512, 31), (3840, -1024, 15), (3968, -2048, 7),
    (4026, 0, None),
)


def cross(p, x, top):
    """Enter one marker column from the left. No vertical crossing."""
    for a, value in ((0x1E5D, x - 256), (0x1E7A, x - 257), (0x1E60, top), (0x1E7C, top)):
        p.put(a, value, 2)
    p.d = 0
    p.run(0x00DE3A, limit=5500)


def sample(p, x=3432, y=1140, camera=3200, mask=0, action=2, vx=256, vy=0, hp=16, seed=0x08E6):
    """Supply pre-event state. The free small slot retains two nonzero fractions."""
    for a, v in ((0x09DD, x), (0x09E0, y), (0x1E5D, camera), (0x1E60, 1024),
                 (0x09D6, seed), (0x09F2, vx), (0x09F4, vy)):
        p.put(a, v & 0xFFFF, 2)
    for a, v in ((0x09FF, hp), (0x1FE0, mask), (0x09DA, action), (0x09DC, 17),
                 (SPRAY + 4, 128), (SPRAY + 7, 64)):
        p.put(a, v)


def paired(p):
    """Regular effect pass then event pass. Stop before the next pool."""
    p.d = 0
    p.run(0x00DA16, stop=(0x00DA30,), limit=11000)
    if (p.pc, p.m, p.ix, p.db) != (0x00DA30, 8, 8, 6):
        raise AssertionError("Unexpected pool boundary")


def move(p):
    p.put(0xE9, 0)
    p.run(0x00DB07, limit=3500)


def player_x(p):
    return p.word(0x09DD) * 256 + p.byte(0x09DC)


def spray_xy(p):
    return (p.word(SPRAY + 5) * 256 + p.byte(SPRAY + 4), p.word(SPRAY + 8) * 256 + p.byte(SPRAY + 7))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CurrentAndSpray(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")
        p = Probe(cls.image, db=6)
        p.put(0x1FAE, 4)
        p.run(0x00DD75, limit=55000)
        cls.base = p
        p = deepcopy(p)
        cross(p, 3328, 1040)
        paired(p)
        cls.active = p

    def test_all_eight_markers_enter_the_same_inert_admission_and_keep_their_links(self):
        markers = placements.decode_directory(self.image, placements.DIRECTORIES["X3"])[4][2]
        observed = []
        for index, event in enumerate(markers):
            if (event.kind, event.selector) != (2, 14):
                continue
            p = deepcopy(self.base)
            cross(p, event.x, event.y - 112)
            link = 0xFA02 + 5 * index
            self.assertEqual((p.word(EVENT), p.word(EVENT + 5), p.word(EVENT + 8), p.word(EVENT + 10),
                              p.word(EVENT + 12), p.byte(0x7E0000 + link), p.word(EVENT + 16)),
                             (1, event.x, event.y, 14, link, 1, 0))
            sample(p)
            paired(p)
            self.assertEqual(p.trace.count(0x04D3E8), 1)
            self.assertNotIn(0x39BB7E, p.trace)
            self.assertEqual((p.word(EVENT), player_x(p), p.word(0x09D6)), (0x0201, 3432 * 256 + 17, 0x08E6))
            paired(p)
            self.assertLess(p.trace.index(0x00DB07), p.trace.index(0x00DB5D))
            self.assertLess(p.trace.index(0x04DB6F), p.trace.index(0x39BBF2))
            self.assertEqual((player_x(p), p.word(SPRAY)), (3432 * 256 + 17 - 128, 1))
            observed.append((index, event.address, event.x, event.y))
        expected = [(index + i, address + 7 * i, x, 640 + 256 * i)
                    for index, address, x in ((70, 0x3CDE98, 3328), (84, 0x3CDF03, 4032)) for i in range(4)]
        self.assertEqual(observed, expected)

    def test_high_bank_alias_of_the_two_sweeps_keeps_the_same_long_destinations(self):
        regular, high = deepcopy(self.active), deepcopy(self.active)
        sample(regular)
        sample(high)
        for visit in range(3):
            paired(regular)
            high.d = 0
            high.run(0x80DA16, stop=(0x80DA30,), limit=11000)
            self.assertIn(0x80DB69, high.trace)
            self.assertIn(0x80F752, high.trace)
            self.assertIn(0x39BB61, high.trace)
            self.assertEqual(0x02F2FE in high.trace, visit == 2)
            self.assertEqual(regular.trace, [pc & 0x7FFFFF for pc in high.trace])
            for a in (*range(0x09DC, 0x09DF), *range(SPRAY, SPRAY + 32), 0x09D6, 0x09D7):
                self.assertEqual(regular.byte(a), high.byte(a))

    def test_simultaneous_contenders_release_the_earlier_link(self):
        for top, links in ((1152, (0xFB6A,)), (1153, (0xFB6A, 0xFB6F)),
                           (1184, (0xFB6A, 0xFB6F)), (1185, (0xFB6F,))):
            p = deepcopy(self.base)
            cross(p, 3328, top)
            self.assertEqual([p.word(EVENT + 16 * i + 12) for i in range(len(links))], list(links))
            self.assertEqual(p.word(EVENT + 16 * len(links)), 0)
            paired(p)
            self.assertEqual((p.trace.count(0x04D3E8), p.trace.count(0x02D917)), (len(links), len(links) - 1))
            self.assertEqual([p.byte(0x7E0000 + link) for link in links], [0] * (len(links) - 1) + [1])
            self.assertEqual(p.word(EVENT + 16 * (len(links) - 1)), 0x0201)
            if len(links) == 2:
                self.assertEqual(p.word(EVENT), 0)
                # Repeat the supplied crossing without resetting the surviving marker.
                cross(p, 3328, top)
                sample(p)
                paired(p)
                self.assertEqual((p.word(EVENT), p.word(EVENT + 16), p.byte(0x7EFB6A), p.byte(0x7EFB6F)),
                                 (0, 0x0201, 0, 1))
                self.assertEqual((p.trace.count(0x04D3E8), p.trace.count(0x39BBF2)), (1, 1))

    def test_player_and_camera_use_separate_rows_at_each_threshold(self):
        for i, (start, drift, rate) in enumerate(BANDS):
            end = BANDS[i + 1][0] if i + 1 < len(BANDS) else 4352
            for x in (start, end - 1):
                p = deepcopy(self.active)
                sample(p, x=x, camera=x - 128)
                paired(p)
                self.assertEqual((p.word(EVENT), player_x(p)), (0x0201, x * 256 + 17 + drift))
                self.assertEqual((p.word(0x09F2), p.word(0x09F4)), (256, 0))
                self.assertEqual((p.trace.count(0x04BE35), p.word(SPRAY)), (2, 1) if drift else (0, 0))
                if drift:
                    self.assertEqual((p.byte(4), p.word(SPRAY + 26)), (rate, drift & 65535))
                    self.assertEqual(spray_xy(p), (min(x + 144, 4026) * 256 + 128, 1166 * 256 + 64))
                else:
                    self.assertNotIn(0x39BC05, p.trace)
            if drift:
                for seed in (8, 16, 32, 64):
                    p = deepcopy(self.active)
                    sample(p, x=3008, camera=start - 128, seed=seed)
                    paired(p)
                    ok = int(not (seed & rate))
                    self.assertEqual((p.trace.count(0x04BE35), p.word(SPRAY)), (1 + ok, ok))
                    self.assertEqual(player_x(p), 3008 * 256 + 17)
        p = deepcopy(self.active)
        sample(p, x=3968, camera=3072)
        paired(p)
        self.assertEqual((player_x(p), p.word(SPRAY + 26)), (3960 * 256 + 17, 0xFFC0))

    def test_half_open_height_and_motor_filters_do_not_merge_player_and_emission(self):
        for mask, low, high, expected_y in ((0, 1088, 1216, 1166), (1, 1152, 1216, 1166), (2, 1088, 1152, 1102)):
            for y in (low - 1, low, high - 1, high):
                p = deepcopy(self.active)
                sample(p, y=y, mask=mask | 0x80)
                paired(p)
                self.assertEqual(player_x(p), 3432 * 256 + 17 - 128 * int(low <= y < high))
                self.assertEqual((p.word(SPRAY + 8), p.word(0x09D6)), (expected_y, 0x4E4E))
        for x, mask in ((3007, 0), (4352, 0), (3432, 3)):
            p = deepcopy(self.active)
            sample(p, x=x, mask=mask)
            paired(p)
            self.assertEqual((p.word(EVENT), p.byte(0x7EFB6A), p.word(0x09D6)), (0, 0, 0x08E6))
            self.assertIn(0x39BB78, p.trace)
            self.assertNotIn(0x39BB9F, p.trace)

    def test_move_filter_uses_any_velocity_and_low_health_bits(self):
        for action in (0, 0x10, 0x12, 0x2C, 0x4A, 0x4C):
            for hp, vx, vy in ((0x81, 0, -1), (0x80, 1, 0), (16, 0, 0), (16, 1, 0)):
                p = deepcopy(self.active)
                sample(p, action=action, vx=vx, vy=vy, hp=hp)
                paired(p)
                enabled = not action and bool(hp & 127) and bool(vx or vy)
                self.assertEqual(0x04DB8D in p.trace, enabled)
                self.assertEqual(player_x(p), 3432 * 256 + 17 - 128 * int(enabled))
                self.assertEqual((p.word(0x09D6), p.word(SPRAY)), (0x4E4E, 1))

    def test_full_pool_consumes_one_roll_and_a_release_in_the_same_scan_restores_the_second(self):
        p = deepcopy(self.active)
        sample(p)
        # Artificial occupied words with zero low byte suppress unrelated effect work.
        for a in range(SPRAY, EVENT, 32):
            p.put(a + 1, 1)
        paired(p)
        self.assertEqual(p.trace.count(0x02D85E), 40)
        self.assertEqual((p.word(0x09D6), p.trace.count(0x04BE35)), (0x1A00, 1))
        p.put(SPRAY + 1, 0)
        p.put(0x09D6, 0x08E6, 2)
        paired(p)
        self.assertEqual((p.word(0x09D6), p.trace.count(0x04BE35)), (0x4E4E, 2))
        self.assertEqual(spray_xy(p), (3472 * 256 + 128, 1166 * 256 + 64))
        self.assertNotIn(0x02F263, p.trace)
        move(p)
        # Force only the last countdown read. Let release and reacquisition run normally.
        p.put(SPRAY + 3, 0)
        p.put(0x09D6, 0x08E6, 2)
        paired(p)
        self.assertLess(p.trace.index(0x02D928), p.trace.index(0x39BC1A))
        self.assertEqual((p.word(SPRAY), p.word(SPRAY + 2), p.word(0x09D6)), (1, 0xFF08, 0x4E4E))
        self.assertEqual(spray_xy(p), (3472 * 256 + 128, 1166 * 256 + 64))

    def test_descriptor_lookup_respects_preexisting_low_attribute_bits(self):
        for attr in (0x30, 0x3E):
            p = deepcopy(self.active)
            sample(p)
            paired(p)
            # Synthetic resource indices. Preserve the real $30 for the
            # first branch and vary just bits 1..3 for the bypass control.
            p.put(0x7F8218, 55)
            p.put(0x7F8318, 35)
            p.put(SPRAY + 17, attr)
            move(p)
            self.assertEqual(0x02F28E in p.trace, attr == 0x30)
            self.assertEqual((p.byte(0x7F82FE), p.byte(SPRAY + 24), p.byte(SPRAY + 17)),
                             (2, 55, 0x33 if attr == 0x30 else 0x3E))

    def test_first_effect_dispatch_is_setup_and_255_moves_precede_removal(self):
        p = deepcopy(self.active)
        sample(p)
        paired(p)
        self.assertEqual((p.word(SPRAY + 10), p.byte(SPRAY + 17)), (0x1010, 0x30))
        move(p)
        self.assertIn(0x02F270, p.trace)
        self.assertNotIn(0x02F2FE, p.trace)
        self.assertEqual((p.word(SPRAY), p.word(SPRAY + 2), p.word(SPRAY + 10)), (0x0101, 0xFF08, 0x0010))
        self.assertEqual((p.byte(SPRAY + 18), p.byte(SPRAY + 22), p.byte(SPRAY + 14)), (0, 26, 0))
        x, y = spray_xy(p)
        for age in range(1, 256):
            move(p)
            self.assertEqual((p.byte(SPRAY + 3), spray_xy(p)), (255 - age, (x - 128 * age, y)))
            self.assertEqual((p.byte(SPRAY + 14), p.byte(0xE9), p.word(0x0740)), (0x81, 1, SPRAY))
            self.assertEqual(p.byte(SPRAY + 19), 5 - age % 5)
        move(p)
        self.assertIn(0x02F308, p.trace)
        self.assertNotIn(0x02D7C2, p.trace)
        self.assertEqual((p.word(SPRAY), p.word(SPRAY + 2), p.word(SPRAY + 14)), (0, 0, 0))
        self.assertEqual(spray_xy(p), (x - 128 * 255, y))

    def test_lifetime_precedes_motion_but_presentation_uses_the_new_integer_position(self):
        base = deepcopy(self.active)
        sample(base)
        paired(base)
        move(base)
        for axis, edge in ((0, 256), (1, 224)):
            for delta in (-65, -64, -33, -32, -31, edge + 31, edge + 32, edge + 63, edge + 64):
                p = deepcopy(base)
                # Supply positions just inside and outside each comparison.
                p.put(SPRAY + 5 + axis * 3, (3200, 1024)[axis] + delta, 2)
                p.put(SPRAY + 4, 0)
                move(p)
                active = -64 <= delta < edge + 64
                visible = active and -32 <= delta - int(axis == 0) < edge + 32
                self.assertEqual((p.word(SPRAY), p.byte(SPRAY + 14), p.byte(0xE9)),
                                 (0x0101 if active else 0, 0x81 if visible else 0, int(visible)))
                self.assertEqual(0x02D7C2 in p.trace, active)
                if active and axis == 0 and delta == -64:
                    self.assertEqual(p.word(SPRAY + 5), 3200 - 65)
                    move(p)
                    self.assertEqual(p.word(SPRAY), 0)


if __name__ == "__main__":
    unittest.main()
