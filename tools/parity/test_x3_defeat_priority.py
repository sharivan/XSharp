"""B52. X3 defeat effects, from the two flag writers to the CPU submission queue."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe, X
from test_x3_boss_defeat import BODY, advance
from test_x3_final_intervention import actor_pass, staged_body
from test_x3_sigma_defeat import KAISER, contact, prepare_sigma


SMOKE, BURST = 0x8009, 0x0502


def submit(p):
    """Read the first three live lists. Pin the CX4 count read to zero for each record."""
    p.d = 0
    p.p &= ~X
    p.put(0x6620, 0)
    pointers = [(i, p.word(0x700 + 64 * i + 2 * j)) for i in range(3) for j in range(p.byte(0xE8 + i))]
    p.run(0x038EB3, limit=12000)
    p.p |= X
    low = [v for a, v in p.writes if a == 0x066224]
    high = [v for a, v in p.writes if a == 0x066226]
    result = []
    for (bucket, s), attr, flips in zip(pointers, low, high, strict=True):
        if not 0x1818 <= s < 0x1D18 or p.word(s + 10) not in (SMOKE, BURST):
            continue
        if (attr | flips) != p.byte(s + 17) or flips & 63 or attr & 192:
            raise AssertionError("Packed attributes disagree with the live slot")
        result.append((p.word(s + 10), p.byte(s + 18), bucket, attr))
    return result


def pair(image, stage):
    """First eligible joint request. Change the two inputs only after allocation."""
    p = Probe(image, d=BODY, db=6)
    for addr, value in ((0x1FAE, stage), (0x1F72, 1), (BODY + 54, 1), (0x09E9, 0x30)):
        p.put(addr, value)
    for addr, value in ((BODY + 5, 512), (BODY + 8, 768), (0x1E5D, 384), (0x1E60, 656), (0x09D6, 0x8A95)):
        p.put(addr, value, 2)
    p.run(0x3FE22A, limit=1800)
    if (p.word(0x1822), p.word(0x1842), p.byte(0x1819), p.byte(0x1839)) != (SMOKE, BURST, 0, 0):
        raise AssertionError("Expected smoke followed by the uninitialized periodic burst")
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the private X3 USA image")
class DefeatPriority(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_bit_zero_overrides_only_the_burst_on_its_first_visit(self):
        for stage in (4, 13):
            for flags in (0x28, 0x29):
                for plane in (0, 16, 32, 48):
                    with self.subTest(stage=stage, flags=flags, plane=plane):
                        p = pair(self.image, stage)
                        p.put(0x1F5D, flags)
                        p.put(0x09E9, plane | 0xCF)
                        expected = [(SMOKE, 255, 0, plane | 4),
                                    (BURST, 0, 1, 0x34 if flags & 1 else plane | 4)]
                        for age in range(2):
                            if age:
                                p.put(0x1F5D, flags ^ 1)
                                p.put(0x09E9, plane ^ 0x30)
                                p.put(0xE8, 0, 2)
                            p.d = 0
                            p.run(0x00DA16, stop=(0x00DA23,), limit=5000)
                            self.assertEqual(0x01F4E6 in p.trace, age == 0)
                            self.assertEqual(0x01F329 in p.trace, age == 0 and bool(flags & 1))
                            self.assertEqual(0x01F32D in p.trace, age == 0 and not (flags & 1))
                            self.assertEqual(submit(p), expected)

    def test_kaiser_sets_and_clears_only_bit_zero(self):
        p = prepare_sigma(self.image, KAISER)
        p.put(0x1F5D, 8)
        contact(p, 1)
        for t, flags in ((1, 8), (2, 9)):
            p.put(0x1F38, 0)
            advance(p, t)
            self.assertEqual((0x059DEB in p.trace, p.byte(0x1F5D)), (t == 2, flags))
        # Isolate the last two visits after hide. The extended survey also
        # follows the intervening body, worker and small-effect passes.
        p.d = BODY
        p.put(BODY + 58, 6)
        p.put(BODY + 57, 2)
        for expected in (9, 8):
            p.run(0x059E10)
            self.assertEqual((0x059E16 in p.trace, p.byte(0x1F5D)), (expected == 8, expected))
        self.assertEqual((p.word(0x1EA2), p.word(0x1EA4)), (0x8000, 0x8000))

    def test_fixed_mode_twelve_sets_the_same_latch_before_each_branch(self):
        for alternate in (False, True):
            p = staged_body(self.image, alternate)
            for t in range(63):
                actor_pass(p, t)
                if t < 61:
                    self.assertFalse(p.byte(0x1F5D) & 1)
                    continue
                self.assertTrue(p.byte(0x1F5D) & 1)
                self.assertEqual(p.trace.count(0x03B5A1), int(t == 61))
                if t == 61:
                    self.assertLess(p.trace.index(0x03B5A1), p.trace.index(0x03B5D3))
                self.assertEqual(p.trace.count(0x01F329), 16)
                self.assertNotIn(0x01F32D, p.trace)
                for slot in range(0x1818, 0x1D18, 32):
                    if p.byte(slot) and p.word(slot + 10) == BURST:
                        self.assertEqual((p.byte(slot + 17), p.byte(slot + 18)), (0x34, 0))


if __name__ == "__main__":
    unittest.main()
