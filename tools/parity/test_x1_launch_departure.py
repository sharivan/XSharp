"""X1 Launch Octopus, two live controllers and both tile queues across the ship."""

from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X, Probe
import native_x1_stage01_columns as columns
import test_x1_pool_transfers as transfers
import test_x1_stage_admission as stage


OWNER, HULL = 0x1628, 0x0E68


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the supported X1 USA image")
class LaunchDeparture(unittest.TestCase):
    def test_deck_edges_and_vertical_correction(self):
        image = asm.load_game("X1")
        # $CD7A sits at (5472,392) + (0,32). X uses standing box $A552.
        for x, y, corrected, sides in ((5440, 390, 390, 0), (5440, 391, 391, 4),
                                       (5440, 393, 391, 4), (5440, 397, 395, 4),
                                       (5440, 398, 398, 1), (5357, 391, 391, 0),
                                       (5358, 391, 391, 4), (5586, 391, 391, 4),
                                       (5587, 391, 391, 0)):
            with self.subTest(x=x, y=y):
                p = Probe(image, d=HULL, db=0x86)
                for address, value in ((HULL + 5, 5472), (HULL + 8, 392), (HULL + 32, 0xCD7A),
                                       (0xBAD, x), (0xBB0, y), (0xBCA, x), (0xBC8, 0xA552)):
                    p.put(address, value, 2)
                p.put(0xBCF, 32)
                p.run(0x82D7D0)
                self.assertEqual((p.word(0xBB0), p.byte(0xBD4)), (corrected, sides))
                self.assertEqual(p.byte(HULL + 44), int(sides == 4))

    def prepare(self, image, screen):
        # #35 and the actual stage map. Let the water reach its active
        # phase before the ship releases the second plane.
        p = columns._setup(image)
        p.p |= X
        p.x &= 255
        p.y &= 255
        p.put(0x1F81, 1)
        p.run(0x80E60D, limit=6000)
        self.assertEqual((p.byte(0x1E89), p.word(0x1E92), p.word(0x1E94)), (14, 0, 304))
        self.assertEqual((p.word(0x1E4D), p.word(0x1E50), p.word(0xB8), p.word(0xBA)),
                         (4032, 287, 2016, 591))
        for address, value in ((0x1E48, 1), (0x1E88, 1), (0xC0, 0x17), (0xC1, 2)):
            p.put(address, value)
        for address, value in ((0x1E4D, 4990), (0x1E50, 511), (0x1E8D, 2495), (0x1E90, 815)):
            p.put(address, value, 2)
        for routine in (0x80B584, 0x80B58D):
            p.run(routine, hooks={0x808100: screen.wait}, limit=170000)
            screen.drain(p)
        for tick in range(113):
            p.put(0x0B9C, tick)
            p.put(0xA1, 0)
            p.run(columns.SCAN, limit=40000)
            screen.drain(p)

        # Copy #38 using the original event reader. No other enemies,
        # checkpoint triggers, user inputs or cinematic events are supplied.
        marker = columns.placements.decode_directory(image, columns.placements.DIRECTORIES["X1"])[1][2][38]
        self.assertEqual((marker.kind, marker.selector, marker.parameter, marker.x, marker.y), (0, 12, 0, 4912, 464))
        p.d = 0
        p.p = (p.p | M) & ~X
        p.db, p.x = marker.address >> 16, OWNER
        p.put(0x14, 0xFA02 + 5 * marker.index, 2)
        p.put(0x18, marker.address & 65535, 2)
        p.run(0x80DD6E, stop=(0x80DDAA,))
        p.db = 0x86
        p.p |= M | X
        p.x &= 255
        p.y &= 255
        self.assertEqual((p.word(OWNER), p.word(OWNER + 10)), (1, 12))
        return p

    def visit(self, p, screen, t, x, left):
        stage._clear_lists(p)
        p.d = 0
        p.put(0xA1, 0)
        p.put(0x1E6A, p.word(0x1E4D), 2)
        p.put(0x1E6C, p.word(0x1E50), 2)
        for address, value in ((0x0BAD, x), (0x0BB0, 654), (0x0BCA, x - 1), (0x1E4D, left), (0x1E50, 511)):
            p.put(address, value, 2)
        p.put(0x0B9C, t & 255)
        p.run(0x80D25A, stop=(0x80D274, *transfers.STOP), limit=65000)
        self.assertEqual(p.pc, 0x80D274)
        publication = p.word(0x1F2E)

        # Supply the camera, retaining its actual map-transfer and register
        # tail. Then consume the actor's pending anchor and update BG2.
        p.p &= ~M
        p.d = 0x1E48
        p.run(0x80DE15, stop=(0x80DE26, *transfers.STOP), limit=14000)
        self.assertEqual(p.pc, 0x80DE26)
        self.assertIn(0x80B5E6, p.trace)
        p.p |= M
        p.d = 0
        p.run(0x80D28D, stop=(0x80D2AD, *transfers.STOP), limit=65000)
        self.assertEqual((p.pc, p.s, p.word(0x1F2E)), (0x80D2AD, 0x1FF, 0))
        self.assertLess(p.trace.index(0x80D55D), p.trace.index(0x80DEF1))
        self.assertLess(p.trace.index(0x80DEF1), p.trace.index(columns.ENTRY))
        screen.drain(p)
        return publication

    def test_masks_page_waits_release_and_water(self):
        screen = transfers.Screen()
        p = self.prepare(asm.load_game("X1"), screen)
        forks = []
        samples = {2: (2445, 152), 3: (2445, 408), 19: (2445, 152), 20: (2701, 408),
                   36: (2701, 152), 37: (2445, 152), 38: (2589, 158), 39: (2593, 158),
                   197: (3225, 159), 198: (3144, 559), 199: (3128, 575), 214: (2920, 815),
                   215: (2922, 815), 216: (2924, 815), 232: (2956, 815)}
        for t, x in enumerate([5118, 5119, *range(5120, 6041, 4)]):
            publication = self.visit(p, screen, t, x, x - 128)
            self.assertEqual(publication, HULL if t == 2 or 38 <= t < 198 else 0, t)
            self.assertEqual(bool(p.byte(0xC0) & 2), t < 2 or 39 <= t < 198 or t >= 216, t)
            self.assertEqual(p.byte(0x1F27), 6 if 3 <= t < 19 or 20 <= t < 36 else 0, t)
            if t in samples:
                self.assertEqual((p.word(0xB8), p.word(0xBA)), samples[t], t)
            if t in (6, 23):
                forks.append(deepcopy(p))

        self.assertEqual((p.byte(columns.D + 2), p.word(0xB4), p.word(0xB6)), (4, 5912, 511))

        def visible(x, y, back):
            return Counter(screen.read(u, v, back)[0] for u in range(x & ~7, x + 256, 8)
                           for v in range(y & ~7, y + 224, 8))

        foreground = visible(5912, 511, False)
        background = visible(2956, 815, True)
        self.assertEqual((sum(foreground.values()), foreground[0x1C04]), (928, 415))
        self.assertEqual((sum(background.values()), sum(c for k, c in background.items() if k & 1023 == 0)),
                         (957, 903))

        for branch, x in zip(forks, (5119, 5904)):
            target = transfers.Screen()
            for t in range(19):
                self.assertEqual(self.visit(branch, target, t, x, 4992), 0)
                self.assertEqual(branch.byte(0x1E89), 14)
                self.assertEqual(bool(branch.byte(0xC0) & 2), t == 18)
            self.assertEqual((branch.word(0xB8), branch.word(0xBA)), (2496, 815))
            self.assertEqual(self.visit(branch, target, 19, 5120, 4992), HULL)
            self.assertFalse(branch.byte(0xC0) & 2)
            self.assertEqual(self.visit(branch, target, 20, 5120, 4992), 0)
            self.assertEqual((branch.byte(0x1E89), branch.byte(0x1F27)), (6, 6))


if __name__ == "__main__":
    unittest.main()
