"""X2 USA. A retained layer and an actor-owned layer take different paths."""

import os
import unittest

from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_airborne_buster_work import PlayerTrace, cost


def measure(image, foreground, current, previous, owner=None, offset=(0, 0), locked=False):
    p = Probe(image, db=6)
    slot = 0xD18
    p.put(0x1E98, 0x0A01, 2)
    p.put(0x1EAA, 10)
    p.p |= M | X
    for address, pair in ((0x1E5D, foreground), (0x1E9D, current), (slot + 5, owner or (0, 0))):
        p.put(address, pair[0], 2)
        p.put(address + 3, pair[1], 2)
    for address, pair in ((0x1EBA, previous), (slot + 18, offset)):
        p.put(address, pair[0], 2)
        p.put(address + 2, pair[1], 2)
    if owner is not None:
        p.put(0x1F3A, int(locked))
        p.d = slot
        p.run(0xE26D)
        p.d = 0
    p.trace = PlayerTrace(p)
    p.run(0xCF29, stop={0xCF2F}, limit=50000)
    if p.pc != 0xCF2F or p.word(0x1F42) != 0:
        raise AssertionError("The adjustment did not release its owner")
    cycles = [cost(*op, nxt) for op, nxt in zip(p.trace.operations, p.trace[1:] + [p.pc])]
    background = p.trace.index(0xCF2C)
    return (sum(cycles[:background]), sum(cycles[background:]), p.word(0x1E9D), p.word(0x1EA0),
            p.word(0x1EBA), p.word(0x1EBC), p.byte(0xA6))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class DirectBackground(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_the_actor_snapshots_the_layer_before_the_foreground_moves(self):
        for y, old_y, target_y in ((888, 438, 1824), (896, 442, 1832)):
            with self.subTest(y=y):
                result = measure(self.image, (7176, y), (1156, old_y), (1152, old_y - 3), (7424, 688), (1648, 1880))
                self.assertEqual((614, 65844, 1172, target_y, 1156, old_y, 40), result)

    def test_a_missing_or_suppressed_owner_leaves_the_comparison_position_unchanged(self):
        for owner in (None, (7424, 688)):
            for y, old_y, clocks, posted in ((883, 438, 2658, 0), (890, 442, 36512, 160)):
                with self.subTest(owner=owner, y=y):
                    result = measure(self.image, (7176, y), (1156, old_y), (1156, old_y - 3),
                                     owner, (1648, 1880), locked=True)
                    self.assertEqual((194, clocks, 1156, old_y, 1156, old_y - 3, posted), result)

    def test_the_same_signed_approach_limits_both_axes(self):
        for shift, distance, clocks in ((0, 0, 2658), (15, 15, 65498), (16, 16, 65828), (17, 16, 65828),
                                        (263, 16, 65828), (264, 8, 65838), (265, 9, 65838)):
            for direction in (-1, 1):
                with self.subTest(shift=shift, direction=direction):
                    delta = shift * direction
                    result = measure(self.image, (1200, 1400), (600, 800), (0, 0), (600 - delta, 600 + delta))
                    self.assertEqual((614, clocks, 600 + distance * direction, 800 - distance * direction,
                                      600, 800, 40 if shift else 0), result)


if __name__ == "__main__":
    unittest.main()
