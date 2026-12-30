"""B72. Controlled X3 primary scroll, old limits, trigger timing and horizontal clip."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe


SCROLL = (0x1E5D, 0x1E60)
PREVIOUS = (0x1E7A, 0x1E7C)
EFFECTIVE = (0x1E66, 0x1E68, 0x1E6A, 0x1E6C)
REQUEST = (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)
PARAMETERS = (0x1E62, 0x1E64, 0x1E80, 0x1E82, 0x1E84, 0x1E86)
STANDARD = (2, 8, 96, 128, 128, 128)
PLAYER = (0x09DD, 0x09E0)
HISTORY = (0x09FA, 0x09FC)
PUBLISHED = (0x00B5, 0x00B7)
EDGE_STEPS = (1, 2, 3, 4, 3, 2, 1, 0)


def words(p, addresses):
    return tuple(p.word(a) for a in addresses)


def put(p, addresses, values):
    for a, v in zip(addresses, values, strict=True):
        p.put(a, v, 2)


def fixture(image, camera=(512, 512), limits=(0, 1024, 0, 1024), mode=2):
    p = Probe(image, db=6, d=0x09D8)
    # No strip descriptor or secondary plane in these standalone calls.
    p.put(0x1E58, 0)
    p.put(0x1E59, mode)
    put(p, SCROLL, camera)
    put(p, EFFECTIVE, limits)
    put(p, REQUEST, limits)
    put(p, PARAMETERS, STANDARD)
    put(p, PLAYER, (camera[0] + 128, camera[1] + 112))
    return p


def dispatch(p):
    p.run(0x00DA08, stop=(0x00DA16, 0x00DA10))
    if (p.d, p.s, p.m, p.ix) != (0x09D8, 0x1FF, 8, 8):
        raise AssertionError("Unexpected caller registers")


def approaches(scroll, side, fraction):
    """Subpixel targets past a wall and back, independent of prior clipping."""
    start = (scroll + (9 if side < 0 else 247)) * 256 + fraction
    return start, [start + i * side * 376 for i in EDGE_STEPS]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CameraFollow(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_gate_then_initializer_publish_then_old_bounds(self):
        p = fixture(self.image, mode=0)
        put(p, PARAMETERS[:2], (0, 0))
        put(p, REQUEST, (20, 224, 96, 222))
        p.put(0x1F2B, 1)
        dispatch(p)
        self.assertEqual(p.pc, 0xDA16)
        self.assertEqual(p.byte(0x1E59), 0)
        self.assertEqual(words(p, PUBLISHED), (0, 0))
        p.put(0x1F2B, 0)
        dispatch(p)
        self.assertEqual(p.pc, 0xDA10)
        self.assertEqual(p.byte(0x1E59), 2)
        self.assertEqual(words(p, PARAMETERS), STANDARD)
        self.assertEqual(words(p, REQUEST), (0, 1024, 0, 1024))
        self.assertEqual(words(p, PREVIOUS), (512, 512))
        self.assertEqual(words(p, PUBLISHED), (512, 512))
        # All four edges contract from the visible scroll plus or minus two.
        put(p, REQUEST, (512, 512, 512, 512))
        put(p, PLAYER, (810, 691))
        dispatch(p)
        self.assertEqual(words(p, PUBLISHED), (520, 520))
        self.assertEqual(words(p, EFFECTIVE), (518, 518, 518, 518))
        dispatch(p)
        self.assertEqual(words(p, PREVIOUS), (520, 520))
        self.assertEqual(words(p, PUBLISHED), (518, 518))
        self.assertEqual(words(p, EFFECTIVE), (516, 516, 516, 516))

    def test_focus_boundaries_speed_caps_and_signed_alternation(self):
        for x, y, dx, dy in ((119, 87, -8, -8), (120, 88, -8, -8), (127, 95, -1, -1),
                             (128, 96, 0, 0), (128, 128, 0, 0), (129, 129, 1, 1),
                             (136, 136, 8, 8), (137, 137, 8, 8)):
            p = fixture(self.image)
            put(p, PLAYER, (512 + x, 512 + y))
            dispatch(p)
            self.assertEqual(words(p, PREVIOUS), (512, 512))
            self.assertEqual(words(p, PUBLISHED), (512 + dx, 512 + dy))
            self.assertEqual(words(p, PLAYER), (512 + x, 512 + y))
            put(p, PLAYER, (512 + 128, 512 + (96 if dy > 0 else 128)))
            dispatch(p)
            self.assertEqual(words(p, PUBLISHED), (512, 512))

    def test_lower_and_upper_thresholds_preserve_subtraction_carry(self):
        # Mode 4 leaves scroll at 512 while the four requested edges still advance.
        for axis, target in enumerate((128, 128, 96, 128)):
            sign = -1 if axis % 2 == 0 else 1
            coordinate = axis // 2
            for offset in range(-3, 3):
                for travel in (-4, 0, 4):
                    p = fixture(self.image, limits=(512,) * 4, mode=4)
                    destination = 512 + sign * 128
                    p.put(REQUEST[axis], destination, 2)
                    position = 512 + target + offset
                    p.put(PLAYER[coordinate], position, 2)
                    p.put(HISTORY[coordinate], position - travel, 2)
                    dispatch(p)
                    self.assertNotIn(0xE02B, p.trace)
                    self.assertEqual(words(p, PUBLISHED), (512, 512))
                    step = 2 + max(sign * travel, 0)
                    expected = destination if -2 <= offset <= 0 else 512 + sign * step
                    self.assertEqual(p.word(EFFECTIVE[axis]), expected, (axis, offset, travel))

    def test_offsets_follow_the_clamp_and_leave_the_phase_on_expiry(self):
        p = fixture(self.image, limits=(512,) * 4)
        p.put(0x1E88, 3)
        for i in (0, 1):
            p.put(0x1E89 + i, 4)
            p.put(0x1E8E + i, 1)
            p.put(0x1E90 + i, 1)
            p.put(0x1E92 + i, 5 + i)
            p.put(0x1E94 + i, 128)
        for t, expected in enumerate(((517, 518), (512, 512), (517, 518), (512, 512))):
            old = words(p, SCROLL)
            dispatch(p)
            self.assertEqual(words(p, PUBLISHED), expected)
            self.assertEqual(words(p, PREVIOUS), old)
            self.assertEqual(p.byte(0x1E88), 0 if t == 3 else 3)
        self.assertEqual((p.byte(0x1E94), p.byte(0x1E95)), (0, 0))

    def test_both_horizontal_limits_keep_low_bytes_and_reenter(self):
        for side, x, fraction in ((1, 1536, 22), (-1, 768, 123)):
            p = fixture(self.image, (x, 512), (768, 1536, 0, 1024))
            start, targets = approaches(x, side, fraction)
            bound = x + (8 if side < 0 else 248)
            p.put(0x09F2, side * 376 & 65535, 2)
            for target in targets:
                p.put(0x09DC, target, 3)
                dispatch(p)
                self.assertEqual(words(p, PUBLISHED), (x, 512))
                self.assertEqual(p.byte(0x09DC), target & 255)
                self.assertEqual(p.word(0x09F2), side * 376 & 65535)
                wanted = target >> 8
                self.assertEqual(p.word(0x09DD), max(bound, wanted) if side < 0 else min(bound, wanted))
                self.assertEqual(0xE2C3 in p.trace, side > 0 and wanted >= bound)
                self.assertEqual(0xE2DF in p.trace, side < 0 and wanted < bound)
            self.assertEqual(p.word(0x09DD) * 256 + p.byte(0x09DC), start)


if __name__ == "__main__":
    unittest.main()
