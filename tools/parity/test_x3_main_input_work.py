"""X3 USA $9987 up to the first instruction of the actor dispatcher."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm


def decode(p):
    p.trace = PlayerTrace(p)
    p.run(0x9987, stop=(0xD957,), limit=384)
    clocks = sum(cost(*op, after) for op, after in zip(p.trace.operations, p.trace[1:] + [p.pc]))
    return (p.word(0x0A0E), p.word(0x0A10), p.word(0x0A12), p.word(0x09D6), clocks)


def sample(image, pad, previous, seed, bindings, *, gate=0):
    p = Probe(image, d=0, s=0x13D, db=6, p=0x34)
    for address, value in ((0x30, 3), (0xA8, pad), (0x09CE, 255), (0x09D6, seed),
                           (0x0A0E, previous), (0x0A10, 0x5A5A), (0x0A12, 0xA5A5)):
        p.put(address, value, 2)
    p.put(0xD0, 0x040402, 3)
    p.put(0x1F24, gate)
    for i, mask in enumerate(bindings):
        p.put(0x7EFFC0+i, mask)
    return decode(p)


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3MainInputWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_controls_and_seed_at_the_actor_entry(self):
        normal = [0x40, 0x80, 0x20, 8, 4, 1]
        self.assertEqual((0x9180, 0x0100, 0x9080, 0x3D86, 2910),
                         sample(self.image, 0x9180, 0x0100, 0xBF49, normal))
        self.assertEqual((0x0180, 0x0100, 0x0080, 0xB76B, 2740),
                         sample(self.image, 0x4180, 0x0100, 0xE7B4, [0, 0, 0x60, 0, 0, 0]))
        self.assertEqual((0x0100, 0x0100, 0, 0x0001, 2740),
                         sample(self.image, 0x0180, 0x0100, 1, [0, 0, 0x60, 0, 0, 0]))
        self.assertEqual((0x0100, 0x5A5A, 0xA5A5, 0x3D86, 866),
                         sample(self.image, 0x9180, 0x0100, 0xBF49, normal, gate=1))

    def test_every_combination_of_enabled_actions(self):
        for enabled in range(64):
            masks = [0x40, 0x80, 0x20, 8, 4, 1]
            actions = [0x4000, 0x8000, 0x80, 0x20, 0x10, 0x1000]
            bindings = [value if enabled >> i & 1 else 0 for i, value in enumerate(masks)]
            held = 0x0F00 | sum(value for value, mask in zip(actions, bindings) if mask)
            clocks = 2910 - 34 * (6-enabled.bit_count())
            self.assertEqual((held, 0x4010, held & ~0x4010, 0xFFFE, clocks),
                             sample(self.image, 0xFFF0, 0x4010, 0xFFFF, bindings))


if __name__ == "__main__":
    unittest.main()
