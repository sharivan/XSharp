"""X3 completion delay and a nearby setup with no confirmed predecessor.

The isolated task at $009E48 and the $009987 completion dispatch are
independent experiments. Do not infer a natural transition between them.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, Z
from test_x3_gauntlet_history import Staging


class Delay(Staging):
    """Reuse the grant, output and port assumptions of the object-task tests."""

    def __init__(self, image, entry, count):
        super().__init__(image)
        self.checkpoint = 0
        self.stop_at = 0x008640 if entry == 0x009E48 else 0x00885C
        self.returns = []
        self.ticks = []
        self.events = []
        self.queue = []
        self.ramps = []
        for a, v in ((0xD0, 2), (0xD1, 4), (0xD2, 10), (0xD3, 0 if entry == 0x009E48 else 10),
                     (0x1FAF, 5), (0x1FB3, 1), (0xB4, 15), (0x30, 1), (0xD6, count), (0xD7, 0xB6)):
            self.put(a, v)
        self.put(0x32, entry, 2)

    def __contains__(self, pc):
        if pc == self.stop_at:
            return True
        if pc == 0x00998C:
            self.returns.append((self.grants, self.byte(0xD6)))
        elif pc == 0x009E61:
            self.ticks.append((self.grants, self.byte(0xD6)))
        elif pc in (0x009E48, 0x009E59, 0x00861F, 0x009E65, 0x008641, 0x009E68):
            self.events.append((self.grants, pc, self.d, self.db, self.m, self.ix,
                                self.byte(0xD6), self.byte(0xB4)))
        elif pc in (0x008691, 0x009E5E):
            self.queue.append((self.grants, pc, self.a & 255, self.byte(0xA5), self.word(0x10)))
        elif pc in (0x008638, 0x00865A, 0x008664):
            self.ramps.append((self.grants, self.a & 255))
        return super().__contains__(pc)

    def follow(self):
        self._grants(100000)
        return self


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3CompletionDelayTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_synthetic_setup_queues_two_records_and_tail_enters_brightness(self):
        p = Delay(self.image, 0x009E48, 0).follow()
        self.assertEqual((p.pc, p.grants, p.d, p.db, p.m, p.ix, p.p & (C | Z)),
                         (0x008640, 34, 0, 6, 8, 8, C | Z))
        self.assertFalse(any(p.calls.frames.values()))
        self.assertEqual(p.events, [(1, 0x009E48, 0, 6, 8, 8, 0, 15),
                                    (4, 0x009E59, 0, 6, 8, 8, 180, 0),
                                    (4, 0x00861F, 0, 6, 8, 8, 180, 0)])
        self.assertEqual((p.byte(0x1FAF), p.byte(0x1FB3), p.byte(0xD3), p.word(0xD6)),
                         (0, 0, 10, 0xB6B4))
        self.assertEqual((p.queue[0][:4], p.queue[1]),
                         ((4, 0x008691, 3, 0), (4, 0x009E5E, 0, 52, 0x8EBA)))
        self.assertEqual(p.word(0x068DA0), 0x8EBA)
        y = 0
        for _ in range(2):
            count = p.byte(0x068EBA + y)
            self.assertGreater(count, 0)
            y += 4 + count
        self.assertEqual((y, p.byte(0x068EBA + y)), (30, 0))
        self.assertEqual(p.ramps, [(2 * i + 2, i) for i in range(1, 16)])
        self.assertEqual(p.ticks, [])

    def test_countdown_slot_is_selected_separately_and_zero_wraps(self):
        for seed in (1, 180, 0):
            with self.subTest(seed=seed):
                n = seed or 256
                p = Delay(self.image, 0x009987, seed).follow()
                self.assertEqual((p.word(0x009D88), p.pc, p.grants, p.word(0xD6)),
                                 (0x9E61, 0x00885C, n + 31, 0xB600))
                self.assertEqual([f for f in p.calls.frames.values() if f], [[(("RTS", 0x013D), 0x00998C)]])
                self.assertEqual(p.ticks, [(i, (n - i + 1) & 255) for i in range(1, n + 1)])
                self.assertEqual(p.returns, [(i, n - i) for i in range(1, n)])
                self.assertEqual(p.events, [(n, 0x009E65, 0, 6, 8, 8, 0, 15),
                                            (n, 0x008641, 0, 6, 8, 8, 0, 15),
                                            (n + 31, 0x009E68, 0, 6, 8, 8, 0, 128)])
                self.assertEqual(p.ramps, [(n + 2 * i, 14 - i) for i in range(15)] + [(n + 30, 128)])
                self.assertEqual((p.byte(0x1FAF), p.byte(0x1FB3), p.queue), (5, 1, []))

    def test_dispatch_word_is_present_only_for_the_countdown(self):
        # Headerless X3 USA. This is a negative literal check in one bank.
        # It cannot rule out computed destinations or cross-bank return tricks.
        bank = asm.read(self.image, 0x008000, 0x8000)
        for target in (0x9E48, 0x9E59):
            self.assertEqual(bank.find(target.to_bytes(2, "little")), -1)
            # Detect candidate encodings only. These scans do not assign any
            # actual instruction boundaries in the region around the RTS.
            for i in range(target - 0x8000 - 129, target - 0x8000 + 127):
                if bank[i] in (0x10, 0x30, 0x50, 0x70, 0x80, 0x90, 0xB0, 0xD0, 0xF0):
                    self.assertNotEqual(bank[i + 1], (target - i - 2) & 255)
            for i, op in enumerate(bank[:-2]):
                if op == 0x82:
                    self.assertNotEqual((i + 0x8003 + int.from_bytes(bank[i + 1:i + 3], "little")) & 65535, target)
        self.assertEqual(asm.read(self.image, 0x009E47, 1)[0], 0x60)
        self.assertEqual(bank.find((0x9E61).to_bytes(2, "little")), 0x1D88)


if __name__ == "__main__":
    unittest.main()
