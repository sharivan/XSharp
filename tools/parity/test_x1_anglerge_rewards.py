"""A12. Anglerge's three item requests under pressure in the object pool.

Independent entry at the last-count call from $82:B393. The camera, map
and combat setup are covered separately. Keep the selector, generator,
allocation and caller stack intact through the RTS.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


BODY = 0x0E68
POOL = tuple(range(0x1628, 0x1928, 48))
CASES = (
    (0, (0, 0, 0), ((0x202, 46, 575),)),
    (0x34B0, (0x9E4E, 0xDA28, 0x8EB6), ((0x202, 46, 575), (0x202, 66, 575))),
    (0x4000, (0xC0C0, 0x4202, 0xC6C8), ((2, 14, 593), (0x202, 46, 575), (2, 66, 575))),
)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class AnglergeRewards(unittest.TestCase):
    def test_three_draws_at_both_placements(self):
        image = load_game("X1")
        for origin in (3022, 4382):
            for seed, expected, prizes in CASES:
                for free in (POOL, (), POOL[-1:], POOL[-2:], POOL[-3:], POOL[1::5]):
                    with self.subTest(origin=origin, seed=seed, free=free):
                        p = Probe(image, db=0x86, d=BODY)
                        p.put(0x0BA6, seed, 2)
                        p.put(BODY+5, origin, 2)
                        p.put(BODY+8, 633, 2)
                        for n, slot in enumerate(POOL):
                            # An occupied high byte alone blocks this word search.
                            if slot not in free:
                                p.put(slot, 0x100 if n % 2 == 0 else 1, 2)
                            p.put(slot+4, 0x5A)
                            p.put(slot+7, 0xC0+n)
                            p.put(slot+12, 0xDE00+n, 2)
                        p.run(0x82B800, limit=2000)
                        self.assertEqual((p.pc, p.m, p.ix, p.s), (0x82B82E, 8, 8, 0x1FF))
                        self.assertEqual((p.word(BODY+5), p.word(BODY+8)), (origin+66, 575))
                        self.assertEqual(p.trace.count(0x84A37F), 3)
                        self.assertEqual([v for a, v in p.writes if a & 65535 in (0x0BA7, 0x0BA6)],
                                         [v for word in expected for v in (word >> 8, word & 255)])
                        self.assertEqual(p.word(0x0BA6), expected[-1])
                        self.assertEqual(p.trace.count(0x84A3D2), len(prizes))
                        allocated = dict(zip(free, prizes))
                        self.assertEqual(p.trace.count(0x84A3D8), len(allocated))
                        self.assertEqual(p.trace.count(0x8282BE),
                                         sum(1+POOL.index(s) for s in allocated)
                                         + len(POOL)*(len(prizes)-len(allocated)))
                        writes = {a & 65535 for a, v in p.writes}
                        for n, slot in enumerate(POOL):
                            self.assertEqual((p.byte(slot+4), p.byte(slot+7), p.word(slot+12)),
                                             (0x5A, 0xC0+n, 0xDE00+n))
                            actual = {a-slot for a in writes if slot <= a < slot+48}
                            if slot not in allocated:
                                self.assertEqual(actual, set())
                                continue
                            self.assertEqual(actual, {0, 5, 6, 8, 9, 10, 11})
                            kind, dx, y = allocated[slot]
                            self.assertEqual((p.word(slot), p.word(slot+10), p.word(slot+5), p.word(slot+8)),
                                             (1, kind, origin+dx, y))


if __name__ == "__main__":
    unittest.main()
