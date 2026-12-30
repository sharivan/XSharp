"""B180. The retained +$20 word at the first semi-charge dispatch against Neon Tiger."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x23_buster_contact import D, M, P, W, X, empty_queues, impact, launch, load_game, x3


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])
PRIOR = {-1: None, 0: 0, 1: 2, 3: 8}
EXIT = {-1: (-1, -1), 0: (22, 29), 1: (31, 39), 3: (21, 27)}
BOX = {-1: 0, 0: 0xB7FB, 1: 0xB80F, 3: 0xB867}
# Body center relative to the muzzle, positive in the direction of fire.
WINDOW = {0: (1, 0), 0xB7FB: (-24, 24), 0xB80F: (-21, 51),
          0xB867: (-45, 35), 0xB7FF: (-29, 29)}
EDGES = ((-46, -45, -25, -24, -22, -21, 0, 24, 25, 35, 36, 51, 52),
         (-30, -29, -24, 0, 24, 29, 30))


def sweep(p):
    empty_queues(p)
    p.d = 0
    p.p |= M | X
    p.run(0x00DB9F, limit=12000)


def prepare(image, sign):
    p = x3.prepare(image, 0x56, hp=24)
    for a in range(W, W+64):
        p.put(a, 0)
    p.p |= M | X
    p.put(P+5, p.word(D+5)-14*sign, 2)
    p.put(P+8, p.word(D+8)+4, 2)
    p.put(0x1E5D, p.word(P+5)-150, 2)
    p.put(0x1E60, p.word(P+8)-100, 2)
    facing = 64 if sign == 1 else 0
    for off, value in ((17, facing), (105, facing), (103, 3), (53, 0), (125, 0)):
        p.put(P+off, value)
    return p


def release_previous(p, prior):
    if prior == -1:
        return -1
    launch(p, "X3", PRIOR[prior], 0)
    for t in range(72):
        sweep(p)
        if not p.byte(W):
            return t
    raise AssertionError("Prior shot did not leave the camera")


def probes():
    for sign in (1, -1):
        for prior in PRIOR:
            for age in (0, 1):
                for dx in EDGES[age]:
                    yield prior, dx, age, sign


def overlaps(box, dx):
    low, high = WINDOW[box]
    return low <= dx <= high


@unittest.skipUnless(REPLAY, "Set XSHARP_TEST_ROM_X3 and use --replay or --managed")
class FirstBox(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_launcher_reuses_each_real_predecessor_and_flips_its_offset(self):
        for sign in (1, -1):
            seed = prepare(self.image, sign)
            self.assertEqual(seed.word(D+32), 0xECA1)
            for prior in PRIOR:
                p = deepcopy(seed)
                t = release_previous(p, prior)
                self.assertEqual(t, EXIT[prior][int(sign < 0)])
                self.assertEqual((p.word(W), p.word(W+32), p.byte(W+48), p.byte(P+53), p.byte(P+125)),
                                 (0, BOX[prior], 4 if prior in (1, 3) else 0, 0, 0))
                empty_queues(p)
                launch(p, "X3", 2, 0)
                self.assertEqual((p.byte(W+10), p.word(W+32)), (1, BOX[prior]))
                for age in (0, 1):
                    sweep(p)
                    shape = BOX[prior] if age == 0 else 0xB7FF
                    self.assertEqual((p.word(W+32), p.byte(W+48)), (shape, 0))
                    self.assertEqual((p.word(W+5)-p.word(0x1E5D), p.word(W+8)-p.word(0x1E60)),
                                     (150+14*sign, 96))
                    self.assertEqual(0x018A49 in p.trace, age == 1)
                    self.assertEqual(0x0189AC in p.trace, age == 0)
                    self.assertEqual([v for a, v in p.writes if a & 65535 in (W+32, W+33)],
                                     [] if age == 0 else [255, 183])
                    for dx in EDGES[age]:
                        with self.subTest(prior=prior, age=age, dx=dx, sign=sign):
                            q = deepcopy(p)
                            q.d = D
                            q.p |= M | X
                            q.put(D+5, q.word(W+5)+sign*dx, 2)
                            cells = impact(q, 0x13DE4D, 0x04CF0E, 0x06E4A5)
                            hit = overlaps(shape, dx)
                            self.assertEqual(cells, [(25, 0x06E856, 1)] if hit else [])
                            self.assertEqual(q.trace.count(0x04CC69), int(shape == 0))
                            self.assertEqual(tuple(q.byte(a) for a in (D+39, D+55, W+1, W+48)),
                                             (151, 60, 8, 1) if hit else (24, 0, 2, 0))

    @unittest.skipUnless(MANAGED, "Set XSHARP_TEST_CLOCK_BUILD and use --managed")
    def test_managed_scanner_uses_local_shape_even_when_pool_has_the_correct_word(self):
        from managed_x3_buster_first_box import commands
        rows = commands(os.environ["XSHARP_TEST_CLOCK_BUILD"], probes())
        differences = []
        self.assertEqual(len(rows), 160)
        for row, key in zip(rows, probes(), strict=True):
            prior, dx, age, sign = key
            with self.subTest(case=key):
                self.assertEqual(row[0:4], key)
                shape = BOX[prior] if age == 0 else 0xB7FF
                local = 0xB7FB if age == 0 else 0xB7FF
                hit = int(overlaps(local, dx))
                self.assertEqual(row[4:], (EXIT[prior][int(sign < 0)], shape, local, 0, hit, hit,
                                          24-hit, 60*hit, 5-5*hit, 150+14*sign, 96))
                if hit != overlaps(shape, dx):
                    differences.append(key)
        self.assertTrue(all(age == 0 for _, _, age, _ in differences))
        self.assertEqual([sum(case[0] == k for case in differences) for k in PRIOR], [10, 0, 12, 8])


if __name__ == "__main__":
    if REPLAY:
        sys.argv[1:] = []
    unittest.main()
