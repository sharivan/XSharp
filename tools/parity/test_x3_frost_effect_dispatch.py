"""P02. Suppress just the four X3 fragment occupancies at the restricted dispatcher."""
import os
import unittest

from native_x3_catfish_scenes import word
from native_x3_frost_effect_dispatch import FULL, PIECES, RESTRICTED, dispatch


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
HOLDS = ((349, 357, 1811, 1814), (763, 767, 1808, 1812), (4363, 4367, 1829, 1827))


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and Frost Shield")
class FrostEffectDispatch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.real, cls.registers = dispatch(ROOT, suppress=False)
        cls.omit, cls.altered = dispatch(ROOT, suppress=True)

    def test_negative_headers_remain_eligible_with_the_previous_camera(self):
        periods = {t for first, last, _, _ in HOLDS for t in range(first, last + 1)}
        for path, n in ((self.real, 70), (self.omit, 76)):
            calls = [(t, m) for t, r in path.items() for pc, m, _ in r.reads if pc == RESTRICTED]
            self.assertEqual(({t for t, _ in calls}, len(calls)), (periods, n))
            for first, last, camera, player in HOLDS:
                for t in range(first, last + 1):
                    r = path[t].ram
                    self.assertEqual((word(r, 0x1E5D), word(r, 0x09DD) - 128), (camera, player), t)
                    selected = [m for m in PIECES if path is self.omit or not (352 <= t <= 357 and m == 0x1878)]
                    self.assertEqual(path[t].reads, tuple((RESTRICTED, m, 0x88) for m in selected), t)
                self.assertEqual(path[last + 1].reads[0][0], FULL)
        self.assertEqual((self.real[351].ram[0x1878], self.omit[351].ram[0x1878]), (0, 0x88))

    def test_three_reused_subpixels_survive_the_first_interruption(self):
        changed = []
        for t in range(349, 777):
            a, b = self.real[t].ram, self.omit[t].ram
            # Include the RNG, player, items, enemies and weapons.
            self.assertEqual(a[0x09D6:0x0A82], b[0x09D6:0x0A82], t)
            self.assertEqual(a[0x0A83:0x1818], b[0x0A83:0x1818], t)
            if a[0x0A82] != b[0x0A82]:
                changed.append(t)
        self.assertEqual(changed, list(range(351, 379)))
        for t, first, second in ((721, (72, 160, 160, 112), (72, 96, 96, 176)),
                                 (733, (232, 64, 64, 16), (232, 0, 0, 80)),
                                 (734, (232, 64, 64, 16), (232, 0, 0, 80))):
            for path, expected in ((self.real, first), (self.omit, second)):
                self.assertEqual(tuple(path[t].ram[m + 7] for m in PIECES), expected, t)
        for t in (733, 734):
            a, b = self.real[t].ram, self.omit[t].ram
            offsets = [i for i, (x, y) in enumerate(zip(a, b, strict=True)) if x != y]
            self.assertEqual(offsets[:3], [0x187F, 0x189F, 0x18BF])
            self.assertEqual((len(offsets), a[0x1978], b[0x1978]), (20, 0, 0))
            self.assertTrue(all(0x1978 <= i < 0x1998 for i in offsets[3:]))

    def test_two_additional_directory_entries_shift_the_cursor_before_vector_778(self):
        for path, regs, extra, cursor in ((self.real, self.registers, (), 0xC0),
                                          (self.omit, self.altered, (0x1878, 0x18B8), 0xE0)):
            self.assertEqual(regs, (0x038F19, 0x012F, 1, 0x1318, cursor, 6, 0xA4, 0))
            r = path[777].ram
            self.assertEqual(tuple(word(r, 0x0740 + 2 * i) for i in range(r[0xE9])),
                             (0x10D8, 0x1118, *extra, 0x1958, 0x1978, 0x1998, 0x19B8))
            self.assertEqual(tuple(word(r, 0x0800 + 2 * i) for i in range(r[0xEC])),
                             (0x1318, 0x1358, 0x18F8, 0x1938))
