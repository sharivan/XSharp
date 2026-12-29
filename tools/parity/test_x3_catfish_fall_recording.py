"""P04. Observe the recovery flag, pose and next Frost Shield socket on the same visit."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import TaskProbe, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from test_x3_catfish_managed_air import ROOT, SHIELD


D = 0x09D8
# Fall initialization, landing, held mode, initial firing timer, shield clock after the first fall.
WINDOWS = ((4117, 4130, 6, 33, 125), (5385, 5399, 2, 21, 312))


class SelectionProbe(TaskProbe):
    def __init__(self, image, prior, variant):
        super().__init__(image, prior)
        self.picks = []
        self.sockets = []
        self.rewrites = 0
        p = self

        class Trace(list):
            def append(self, pc):
                if p.d == D:
                    if pc == 0x0484EC and variant == "clear":
                        p.put(D + 0x87, p.byte(D + 0x87) & ~4)
                        p.rewrites += 1
                    if pc == 0x04B8F4:
                        if p.a & 255 == 0x57 and variant == "replace":
                            p.a = (p.a & 0xFF00) | 7
                            p.rewrites += 1
                        p.picks.append(p.a & 255)
                if p.d == SHIELD and pc == 0x01BBF7:
                    p.sockets.append((p.byte(D + 23) & 127, p.p & 1))
                super().append(pc)

        self.trace = Trace()


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Frost Shield")
class RecordedRows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)

    def run_window(self, start, landing, mode, timer, shield_clock, variant):
        p = SelectionProbe(self.image, self.scene.sample(start - 2), variant)
        visits = range(start - 1, landing + 2)
        self.assertTrue(set(visits).isdisjoint(vectors(FROST)))
        for t in visits:
            row = self.scene.sample(t)
            pc = p.admit(self.scene.pad(t), word(row, 0x02FD))
            p.step(pc, None)
            if variant == "normal":
                self.scene.check(p, t)
            if t == start - 1:
                self.assertEqual((p.word(D + 2), p.byte(D + 0x87), p.byte(D + 80)), (8, 4, timer))
                self.assertEqual(p.sockets, [(57, 0)])
                self.assertIn(0x048BB7, p.trace)
            else:
                self.assertEqual(p.byte(D + 0x87) & 4, 0)
                if t == start:
                    self.assertEqual(p.picks, [{"normal": 0x57, "replace": 7, "clear": 5}[variant]])
                    self.assertEqual(0x0484F7 in p.trace, variant != "clear")
                    self.assertEqual(0x048505 in p.trace, variant == "clear")
                    self.assertLess(p.trace.index(0x04B8F4), p.trace.index(0x018C24))
                    self.assertLess(p.trace.index(0x01BBF1), p.trace.index(0x018C24))
                    self.assertEqual(0x01BBFD in p.trace, variant == "normal")
                if variant == "normal":
                    self.assertEqual(p.sockets, [(27, 1)] if t == start else [])
                    self.assertEqual((p.byte(SHIELD + 1), p.word(SHIELD + 58)), (10, shield_clock))
                    if t < landing:
                        self.assertEqual((p.byte(D + 0xAD), p.word(D + 20), p.byte(D + 23) & 127),
                                         (0x57, 0xCF2A, 27))
                else:
                    self.assertEqual(p.sockets, [(p.byte(D + 23) & 127, 0)])
                    self.assertEqual((p.word(SHIELD + 1), p.word(SHIELD + 58)),
                                     (0x0400 | mode, shield_clock - (t - start)))
                    self.assertEqual(p.byte(D + 80), timer)
                    if variant == "replace":
                        for offset in (2, 4, 5, 7, 8, 26, 28):
                            self.assertEqual(p.word(D + offset), word(row, D + offset), (t, offset))
                        self.assertEqual(p.byte(D + 19), row[D + 19], t)
                        if t < landing:
                            self.assertEqual((p.byte(D + 0xAD), p.word(D + 20), p.byte(D + 23) & 127),
                                             (7, 0xCFF2, 36))
                        else:
                            self.assertEqual(p.byte(D + 23) & 127, row[D + 23] & 127)
                    elif t == start:
                        self.assertEqual((p.word(D + 20), p.byte(D + 23) & 127, p.word(D + 28)),
                                         (0xCFEC, 34, 0xFFC0))
                    elif t == landing:
                        self.assertEqual((p.word(D + 2), p.word(D + 8)),
                                         (0x020A, 1167) if start == 4117 else (0x0208, 1150))
            p.picks.clear()
            p.sockets.clear()
        self.assertEqual(p.rewrites, int(variant != "normal"))

    def test_only_replace_the_row_or_clear_the_marker(self):
        for window in WINDOWS:
            for variant in ("normal", "replace", "clear"):
                with self.subTest(first=window[0], variant=variant):
                    self.run_window(*window, variant)


if __name__ == "__main__":
    unittest.main()
