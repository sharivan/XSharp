"""Compiled and native boundaries for the first horizontal Sigma attack."""
from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_jedi_slash as probe

BUILD = os.environ.get("XSHARP_TEST_JEDI_BUILD")


class Host(unittest.TestCase):
    def test_digest_and_horizontal_ties(self):
        points = probe.host()
        self.assertEqual((len(points), sum(points.values())), (614, 339))
        self.assertFalse(points[-1, 0, 0])
        self.assertTrue(points[1, 0, 0])
        self.assertTrue(points[-1, -43, -49])
        self.assertFalse(points[-1, -43, -50])
        self.assertFalse(points[1, 44, 0])

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_JEDI_BUILD to rerun the compiled callbacks")
    def test_compiled_callbacks(self):
        self.assertEqual(probe.host(BUILD), probe.host())


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved image")
class Slash(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X1")
        cls.result = probe.describe(cls.image)
        cls.matches, cls.runs, cls.restrictions = cls.result

    def test_trigger_profiles_and_aggregate(self):
        for desc, both, host_only in ((probe.STAND, 246, 93), (probe.DASH, 214, 125)):
            counts = Counter(value for (d, _), value in self.matches.items() if d == desc)
            self.assertEqual(counts, {(True, True): both, (False, False): 275, (False, True): host_only})
            self.assertEqual(self.matches[desc, (1, 24, 29)], (desc == probe.STAND, True))

    def test_boundaries_in_the_moving_parent(self):
        for run in self.runs:
            bottom = 40 if run.desc == probe.STAND else 28
            for forward, dy in ((4, 0), (5, 0), (43, 0), (44, 0), (24, -37), (24, -36),
                                (24, bottom), (24, bottom + 1)):
                p = probe.fork(run.saves[17])
                after = 128 - 76*run.face
                p.put(probe.P + 5, after + run.face*forward, 2)
                p.put(probe.P + 8, 175 + dy, 2)
                probe.sigma._step(p, 1303)
                self.assertEqual((p.word(probe.ROOT + 5), p.word(probe.ROOT + 8)), (after, 175))
                self.assertEqual(p.byte(probe.ROOT + 2) == 6, 5 <= forward <= 43 and -36 <= dy <= bottom)

    def test_charge_displacement_and_marker(self):
        for run in self.runs:
            rows = run.action
            self.assertEqual([i+1 for i, r in enumerate(rows) if r[5]], list(range(18, 28)))
            self.assertEqual([i+1 for i, r in enumerate(rows) if r[6]], [33])
            self.assertEqual([(i+1, r[0]) for i, r in enumerate(rows) if not i or r[0] != rows[i-1][0]],
                             [(1, 512), (17, 1024), (27, 6), (28, 262), (70, 8)])
            self.assertEqual([r[4] for r in rows[:28]], [0xD787]*16 + [0xD78B]*11 + [0xD78F])
            self.assertEqual([r[1] for r in rows[17:27]], [128 - (80-4*i)*run.face for i in range(1, 11)])
            self.assertEqual([r[3] for r in rows[17:27]], list(range(31, 21, -1)))

    def test_contact_passes_and_display_do_not_coincide(self):
        for run in self.runs:
            self.assertEqual(run.work, [(u, 53-u, 4, u % 2 == 0, u >= 35) for u in range(34, 53)]
                             + [(53, 0, 0, False, False)])

    def test_capacity_owner_and_restricted_scan(self):
        slots, owners, restricted = self.restrictions
        self.assertEqual(slots, [(), (0x15E8,), (0x1428,)])
        self.assertEqual(owners, [(u, hp, hp & 1, 4 * (hp & 1)) for u in (33, 34, 35)
                                  for hp in (0, 1, 128, 129)])
        self.assertEqual(restricted, [(33, 0, False, 19), (34, 19, True, 18), (35, 18, False, 17)])

    def test_regeneration(self):
        self.assertEqual(probe.DEST.read_text(encoding="utf-8"), probe.render(self.image, self.result))


if __name__ == "__main__":
    unittest.main()
