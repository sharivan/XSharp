"""Original checkpoint direction, first enemy pass and Bubble Crab drain."""
import os
import unittest

from native_checkpoints import LAYOUTS, load_game, resolve
from native_probe import M, Probe


class NativeCheckpointEntry(unittest.TestCase):
    def check_facing(self, game, stage_address, loader, submit, expected):
        image = load_game(game)
        rows, _ = resolve(image, LAYOUTS[game])
        left = []
        for row in rows:
            p = Probe(image, db=6, d=0x09D8)
            p.put(stage_address, row["stage"])
            p.put(stage_address + 7, row["index"])
            p.put(p.d + 0x69, row["player69"] ^ 0x40)
            p.run(loader)
            self.assertEqual([p.word(0x9DD), p.word(0x9E0)], row["player"])
            self.assertEqual(p.byte(0xA41), row["player69"])
            p.put(p.d + 0x11, 0xC2)
            p.put(p.d + 0xA2, 0x20)
            p.run(submit, stop={submit + 10})
            self.assertEqual(p.byte(0x9E9), 0x22 | row["player69"])
            if not p.byte(0x9E9) & 0x40:
                left.append((row["stage"], row["index"]))
        self.assertEqual(left, expected)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_directions_from_all_63_checkpoint_records(self):
        self.check_facing("X2", 0x1FAD, 0xE65B, 0x0894B9, [(1, 3), (3, 5), (5, 7), (7, 4)])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
    def test_x3_directions_from_all_53_checkpoint_records(self):
        self.check_facing("X3", 0x1FAE, 0xE5CC, 0x0480B2, [(0, 4), (0, 5)])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_stationary_arrivals_run_enemies_after_the_last_ready_pass(self):
        image = load_game("X2")
        for stage, point, x, y, flags in ((1, 3, 4224, 1536, 0x22), (2, 1, 2688, 256, 0x62),
                                         (3, 1, 368, 992, 0x62)):
            p = Probe(image, db=6)
            p.run(0xCE41, limit=1400)
            p.put(0x7F5E, 0)
            p.put(0x6620, 0)
            p.put(0xD0, 0x0402, 2)
            p.put(0xD2, 2)
            p.put(0x09FF, 16)
            p.put(0x1FD1, 16)
            p.put(0x1FAD, stage)
            p.put(0x1FB4, point)
            p.run(0xE5E2)
            # Zero SRAM on this revision, as in test_x2_bank00_checkpoint.
            write = p._write

            def save(address, value, bits):
                if address != 0x700006:
                    write(address, value, bits)

            p._write = save
            p.run(0x9785, limit=4000)
            for visit in range(1, 168):
                p.run(0x9785, limit=25000)
                dispatch = [pc for pc in p.trace if pc in (0x98FF, 0x089428, 0xD15A, 0xD1C1, 0xD008)]
                if visit <= 164:
                    self.assertEqual(dispatch, [0xD008])
                    continue
                self.assertEqual(dispatch, [0x98FF, 0x089428, 0xD15A, 0xD1C1, 0xD008])
                self.assertEqual((p.word(0xD2), p.byte(0x9DA), p.byte(0x9E9)), (4, 0x22, flags))
                self.assertEqual((p.word(0x9DD), p.word(0x9E0)), (x, y + (8 if visit == 167 else 0)))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_crab_second_checkpoint_stays_flooded_until_three_pixels_to_the_right(self):
        p = Probe(load_game("X2"), db=6, d=0x9D8)
        p.put(0x1FAD, 3)
        p.put(0x1FB4, 2)
        p.run(0xE65B)
        p.d = 0
        p.run(0xE5E2)
        self.assertEqual((p.word(0x9DD), p.word(0x9E0), p.word(0x1E5D), p.word(0x1E60)),
                         (3102, 1280, 2976, 1280))
        # Stage 03, family zero selector $10, placement 117 at $29:E16E.
        p.put(0x1018, 1)
        p.put(0x101D, 3104, 2)
        p.put(0x1020, 1384, 2)
        p.put(0x09FF, 16)

        def advance():
            p.d = 0x1018
            p.run(0x2AF533)

        def reference():
            p.d = 0x1818
            p.p &= ~M
            p.run(0x02E413)
            p.p |= M
            return p.word(0x182C)

        for _ in range(256):
            advance()
        for x in range(3102, 3105):
            p.put(0x09DD, x, 2)
            advance()
            self.assertEqual((p.byte(0x101A), p.word(0x1F40), reference()), (0, 0, 706))
        p.put(0x09DD, 3105, 2)
        advance()
        self.assertEqual((p.byte(0x101A), p.word(0x1E70), reference()), (2, 2976, 1280))
        for n in range(1, 225):
            advance()
            self.assertEqual(reference(), 1280 + n)
            self.assertEqual(p.word(0x1E70), 3328 if n == 224 else 2976)
