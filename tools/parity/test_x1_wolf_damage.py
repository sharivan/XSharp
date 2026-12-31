"""B353. Launch, acceptance, damage, cooldown and defeat at Wolf Sigma."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_wolf_damage as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved X1 image")
class Damage(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X1")
        cls.study = probe.describe(cls.image)

    def test_hand_launches_and_no_hit_controls(self):
        for side, expected in (("right", [12, 12, 13, 14, 14, 15, 15, 16, 17, 17]),
                               ("left", [12, 13, 13, 14])):
            for j in range(probe.PLATFORMS[side][-1]):
                path = self.study.flights[side, j]
                self.assertEqual(path[-1].action, 8)
                self.assertEqual(path[-1].energy, 0xDB00)
                actual = [i for i, r in enumerate(path) if r.claims]
                self.assertEqual(actual, expected[j-3:j-2] if j >= 3 else [])
                self.assertEqual(bool(self.study.delayed[side, j]), j >= 3+len(expected))
        path = self.study.flights["right", 8]
        self.assertEqual([r.gate for r in path[8:16]], [2]*5+[0, 0, 1])
        self.assertEqual(path[15].claims, ((probe.W, 9, (153, 42), 0xD79D, 19),))
        self.assertEqual([(p[-1].slot, p[-1].energy, p[-1].hp) for p in self.study.controls.values()],
                         [((174, 81), 0xDB00, 32), ((), 0xDC00, 32), ((), 0xC000, 32), ((153, 42), 0xC000, 158)])

    def test_window_and_edges(self):
        for u, row in self.study.opening.items():
            self.assertEqual(row, (16, 0, 160, 0, False) if u == 1180 else (16, 4 if u >= 1196 else 0, 158, 59, True))
        for (x, y), row in self.study.boxes.items():
            self.assertEqual(row.claim, abs(x) <= 27 and abs(y) <= 26)
        self.assertEqual([(r.claim, r.hp, r.shot) for r in self.study.gates.values()], [(0, 32, 2)]*3+[(1, 32, 4)])
        for c, r in self.study.columns.items():
            debit = {2: 1, 9: 2, 18: 2}.get(c, 0)
            self.assertEqual((32-(r.hp & 127), r.shot, r.hold), (debit, 8 if debit else 4, 59 if debit else 0))

    def test_all_raw_health_bytes(self):
        for raw, r in self.study.hp.items():
            h = raw & 127
            self.assertEqual(r.claim, int(h > 0))
            self.assertEqual(r.hp, (128 | max(h-2, 0)) if h else 0)
            if 1 <= h <= 2:
                self.assertEqual((r.phase, r.action, r.shot, r.hands, r.locks),
                                 (18, 0, 6, (10, 10), (128, 0, 0, 0, 0, 1, 1)))
            else:
                self.assertEqual((r.phase, r.action, r.hold), (16, 2, 59 if h else 0))

    def test_cooldown_against_continuous_offers(self):
        rows = self.study.retries
        self.assertEqual(len(rows), 901)
        for age, row in enumerate(rows[:-1]):
            period, offset = divmod(age, 60)
            self.assertEqual(row, (30-2*period+(128 if offset == 0 else 0), 59-offset,
                                   0 if offset else 19, 4 if offset else 8, True, offset % 4 == 3))
        self.assertEqual(rows[-1], (128, 0, 19, 6, True, False))

    def test_page(self):
        self.assertEqual(probe.DEST.read_text(encoding="utf-8"), probe.render(self.image, self.study))


class Compiled(unittest.TestCase):
    def test_sources(self):
        self.assertEqual(probe.host.fingerprint(), probe.SOURCE_ID)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_WOLF_DAMAGE_BUILD"), "Set XSHARP_TEST_WOLF_DAMAGE_BUILD")
    def test_replay(self):
        self.assertEqual(probe.host.replay(os.environ["XSHARP_TEST_WOLF_DAMAGE_BUILD"]), probe.host.expected())


if __name__ == "__main__":
    unittest.main()
