"""X1 extra life. Test the six placed records independently of drop allocation."""
from collections import defaultdict
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_placements import decode_directory, DIRECTORIES
from native_probe import Probe
from test_x1_bank81_effects import foreground, setup, state, step, PLAYER, ITEM
from test_x1_platform_contacts import idle_box


def placed_lives(image):
    """Replay the original foreground with no player contact until the support branch is taken."""
    observations = []
    reached = defaultdict(set)
    for stage, (_, _, events) in enumerate(decode_directory(image, DIRECTORIES["X1"])):
        template = None
        for index, event in enumerate(events):
            if event.kind != 0 or event.selector != 4:
                continue
            if template is None:
                template = foreground(image, stage)
            p = setup(deepcopy(template), 4, event.parameter, event.x, event.y)
            idle_box(p)
            byte = p.byte

            def observe(address):
                if p.trace and 0x86D8B3 <= address < 0x86D8BD:
                    reached[p.trace[-1]].add(address)
                return byte(address)

            with patch.object(p, "byte", observe):
                for visit in range(1, 65):
                    step(p)
                    if 0x81E44C in p.trace:
                        break
                else:
                    raise ValueError(f"Missing original floor at {stage}/{index}")
                if state(p) != (2, 4, 1) or p.byte(ITEM + 11) != 128 or not p.byte(ITEM + 43) & 4:
                    raise ValueError("Unexpected placement mode or floor result")
                if p.word(ITEM + 5) != event.x:
                    raise ValueError("A stationary life moved horizontally")
                observations.append((stage, index, event.x, event.y, visit, p.word(ITEM + 8), p.byte(ITEM + 7)))
                p.put(PLAYER + 0x27, 16)
                p.put(0x1F80, 8)
                for offset in (5, 8):
                    p.put(PLAYER + offset, p.word(ITEM + offset), 2)
                step(p)
                if (p.byte(0x1F80), p.byte(ITEM + 1), 0x81E47B in p.trace) != (9, 4, True):
                    raise ValueError("The next supported visit did not collect the life")
                step(p)
                if p.word(ITEM) or 0x828398 not in p.trace:
                    raise ValueError("Missing deferred life retirement")
    return observations, reached


def supported(image):
    p = setup(Probe(image, db=0x86), 4, 0)
    idle_box(p)
    step(p)
    p.d = ITEM
    p.put(ITEM + 2, 4)
    p.put(PLAYER + 0x27, 16)
    p.put(PLAYER + 5, 128, 2)
    p.put(PLAYER + 8, 112, 2)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class ExtraLife(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_all_placed_lives_find_their_native_floor_and_retire_after_collection(self):
        rows, read = placed_lives(self.image)
        self.assertEqual(rows, [
            (2, 42, 4336, 421, 11, 424, 59),
            (4, 25, 3180, 567, 9, 568, 112),
            (5, 33, 960, 1141, 11, 1144, 59),
            (5, 61, 3543, 959, 6, 952, 220),
            (5, 63, 3663, 195, 6, 184, 220),
            (11, 68, 3163, 572, 6, 570, 220),
        ])
        for pc, offsets in [(0x849C80, (0, 1)), (0x849CCE, (1, 2)), (0x849C4E, (2,)), (0x849C59, (3,)),
                            (0x849266, (5,)), (0x84925D, (6,)), (0x84928A, (7,)), (0x849261, (8,))]:
            self.assertEqual(read[pc], {0x86D8B3 + i for i in offsets})
        self.assertEqual(set().union(*read.values()), {0x86D8B3 + i for i in (0, 1, 2, 3, 5, 6, 7, 8)})

    def test_collection_at_both_inclusive_edges_and_the_zero_hp_exception(self):
        for dx, dy, inside in [(-12, 0, False), (-11, 0, True), (13, 0, True), (14, 0, False),
                               (0, -25, False), (0, -24, True), (0, 22, True), (0, 23, False)]:
            p = supported(self.image)
            p.put(PLAYER + 5, 128 + dx, 2)
            p.put(PLAYER + 8, 112 + dy, 2)
            p.put(PLAYER + 4, 255)
            p.run(0x81E46F)
            self.assertEqual((p.byte(0x1F80), p.byte(ITEM + 1)), (int(inside), 4 if inside else 2))
        for hp in (0, 128):
            p = supported(self.image)
            p.put(PLAYER + 0x27, hp)
            p.run(0x81E46F)
            self.assertNotIn(0x849C0E, p.trace)
            self.assertEqual(p.byte(ITEM + 1), 2)

    def test_expiry_precedes_overlap_and_collection_saturates_at_nine(self):
        for timer in (1, 2):
            for lives in (8, 9, 10):
                p = supported(self.image)
                p.put(ITEM + 0x26, timer)
                p.put(0x1F80, lives)
                p.run(0x81E44C)
                self.assertEqual(p.byte(ITEM + 1), 4)
                self.assertEqual((0x849C0E in p.trace, 0x81E49F in p.trace), (timer == 2, timer == 2 and lives == 8))
                self.assertEqual(p.byte(0x1F80), lives if timer == 1 else 9)

    def test_loss_of_support_and_landing_with_timer_bit_seven(self):
        for old in (0x7F, 0x80):
            p = supported(self.image)
            p.put(ITEM + 0x28, 1)  # Ignore the terrain probe and supply the two contact values.
            p.put(ITEM + 0x26, old)
            p.put(ITEM + 0x27, 0x71)
            p.put(PLAYER + 0x27, 0)
            p.run(0x81E439)
            self.assertEqual((p.byte(ITEM + 2), p.word(ITEM + 0x1C)), (2, 0))
            p.put(ITEM + 0x2B, 4)
            p.put(ITEM + 0x1E, 55)
            p.run(0x81E3DF)
            self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 0x26), p.byte(ITEM + 0x27)),
                             (4, 0xF0 if old & 128 else old, 0))
            self.assertEqual(p.byte(ITEM + 7), 55)
            # Simulate an incoming ceiling bit on an ascending item. It skips this movement.
            p.put(ITEM + 2, 0)
            p.put(ITEM + 3, 1)
            p.put(ITEM + 0x2B, 8)
            p.put(ITEM + 0x1C, 757, 2)
            p.run(0x81E3A4)
            self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 7), p.word(ITEM + 0x1C)), (2, 55, 0))
            self.assertNotIn(0x828174, p.trace)

    def test_row_one_last_two_results_select_life_and_copy_only_integer_positions(self):
        owner = 0x0E68
        for occupied in (False, True):
            for seed in (252, 253):
                p = Probe(self.image, db=0x86, d=owner, a=1)
                p.put(0x0BA6, seed, 2)
                p.put(owner + 5, 240, 2)
                p.put(owner + 8, 150, 2)
                for offset, value in ((4, 61), (7, 230), (11, 0x80), (0x2B, 8)):
                    p.put(ITEM + offset, value)
                if occupied:
                    for slot in range(ITEM, 0x1928, 48):
                        p.put(slot, 1)
                # Finish the allocation writes only. The next block reaches the device boundary.
                p.run(0x84A37F, stop=(0x84A413,))
                self.assertIn(0x84A3B9, p.trace)
                self.assertEqual(p.byte(0x0BA6), seed + 2)
                self.assertEqual(p.pc, 0x84A422 if occupied else 0x84A413)
                self.assertEqual(p.byte(ITEM + 10), 0 if occupied else 4)
                self.assertEqual((p.word(ITEM + 5), p.word(ITEM + 8)), (0, 0) if occupied else (240, 150))
                self.assertEqual([p.byte(ITEM + i) for i in (4, 7, 11, 0x2B)], [61, 230, 128, 8])


if __name__ == "__main__":
    unittest.main()
