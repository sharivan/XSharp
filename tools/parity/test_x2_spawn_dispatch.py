"""CPU controls for the first X2 USA player call with empty queues.

The controller reads a prior mapped button word. No film, reference
timestamps, input archive or recorded callback is loaded by these tests.
"""

import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class SpawnDispatch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def dispatch(self, button, inventory=0x552, previous=0, cooldown=0, stock=0):
        p = Probe(self.image, db=6)
        for i, mask in enumerate([64, 128, 32, 8, 4, 1]):
            p.put(0x7EFFC0 + i, mask)
        p.put(0xA8, button, 2)
        p.put(0xA0E, previous, 2)
        p.put(0x1FAD, 1)
        p.put(0x1FD0, 0x6B)
        p.put(0x1FD1, 26)
        p.put(0x9FF, 26)
        p.put(0x1F23, 4)
        p.put(0xA83, cooldown)
        p.put(0xA66, stock)
        for i in range(1, 11):
            if inventory >> i & 1:
                p.put(0x1FB9 + 2 * i, 0xDC)
        p.run(0xE52E, limit=700)
        p.trace = PlayerTrace(p)
        p.run(0x089428, limit=16000)
        ops = p.trace
        i, j = ops.index(0x08946D), ops.index(0x089470)
        work = [cost(*op, after) for op, after in zip(ops.operations, ops[1:] + [0])]
        self.assertEqual(4744, 62 + sum(work[:i]))  # includes JSL
        self.assertEqual(0x3C, p.byte(0x9EF))
        return (p.byte(0xA0B), sum(work[i:j]), sum(work[j:]),
                p.byte(0xA4) // 8, p.byte(0x1F38), p.byte(0xA2))

    def test_held_button_is_not_necessarily_a_mapped_edge(self):
        normal = (0, 740, 11164, 2, 9, 0)
        switched = (20, 20782, 11164, 4, 41, 2)
        self.assertEqual(normal, self.dispatch(0x4000))
        self.assertEqual(switched, self.dispatch(0x4120))
        self.assertEqual(switched, self.dispatch(0x4020))
        self.assertEqual(normal, self.dispatch(0x4120, previous=0x20))
        self.assertEqual((0, 11404, 11164, 2, 9, 1), self.dispatch(0x4130))
        self.assertEqual((0, 178, 11164, 2, 9, 0), self.dispatch(0x4120, cooldown=1))
        self.assertEqual((20, 14734, 11164, 4, 41, 1), self.dispatch(0x4120, stock=2))

    def test_each_available_weapon_in_both_directions(self):
        forward = [13906, 23100, 21078, 21312, 21546, 21780, 22014, 24552, 23610, 24972, 22950]
        backward = [14158, 25432, 22910, 22644, 22378, 22112, 21846, 23884, 22442, 23304, 20782]
        counts = [0, 4, 2, 2, 2, 2, 2, 4, 3, 4, 2]
        for button, costs in ((0x4110, forward), (0x4120, backward)):
            for i, work in enumerate(costs):
                with self.subTest(button=button, index=i):
                    tail = {2: 11394, 3: 11210, 6: 11210}.get(i, 11164)
                    expected = (2 * i, work, tail, counts[i] + 2, 41 if i else 9, 2 if i else 1)
                    self.assertEqual(expected, self.dispatch(button, inventory=1 << i))


if __name__ == "__main__":
    unittest.main()
