"""B353. Regress head and hand contention, rates, lifetime and standing-player admission."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_wolf_volleys as probe


def group(run, kind):
    return [shot for shot in run.shots if shot.kind == kind]


class Comparator(unittest.TestCase):
    def test_wolf_override_at_field_revision(self):
        probe.check_host()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved X1 image")
class Wolf(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X1")
        cls.runs = probe.describe(cls.image)
        cls.fan = cls.runs[0x31, 8]
        cls.sweep = cls.runs[0x32, 8]

    def test_counts_retirement_and_new_body_wait(self):
        rows = []
        for (kind, cap), run in self.runs.items():
            rows.append((kind, cap, run.peak, len(run.shots), len(run.attempts),
                         run.end, run.delay, max(s.end for s in run.shots)))
            self.assertEqual(run.end, group(run, kind)[-1].birth)
        self.assertEqual(rows, [
            (0x31, 8, 4, 11, 11, 1354, 50, 1396),
            (0x31, 3, 3, 11, 13, 1386, 75, 1428),
            (0x31, 2, 2, 9, 15, 1418, 73, 1460),
            (0x32, 8, 7, 66, 66, 1445, 25, 1461),
            (0x32, 6, 6, 66, 67, 1448, 35, 1464),
            (0x32, 5, 5, 66, 80, 1487, 22, 1503),
        ])
        all_shots = [s for run in self.runs.values() for s in run.shots]
        self.assertEqual(sum(len(s.phase) for s in all_shots), 4270)
        self.assertEqual(sum(len(b) for s in all_shots for b in s.boxes), 3618)

    def test_only_a_success_spends_an_index(self):
        for (kind, capacity), run in self.runs.items():
            first, stride, top = (1226, 16, 8) if kind == 0x31 else (1256, 3, 63)
            attempts = [a for a in run.attempts if a.kind == kind]
            self.assertEqual([a.u for a in attempts], list(range(first, run.end+1, stride)))
            remaining = top
            for a in attempts:
                self.assertEqual(a.counter, remaining)
                if a.slot:
                    remaining -= 1
                else:
                    self.assertEqual(len(a.occupants), capacity)
                self.assertEqual(a.timer, stride if remaining >= 0 else run.delay)
            self.assertEqual(remaining, -1)
            self.assertEqual([s.parameter for s in group(run, kind)],
                             [i if kind == 0x31 else i // 2 for i in range(top, -1, -1)])

    def test_fan_hand_retains_the_third_slot(self):
        three = self.runs[0x31, 3]
        self.assertEqual([(a.u, a.counter, a.freed) for a in three.attempts if not a.slot],
                         [(1258, 6, 0x14A8), (1354, 1, 0x14A8)])
        two = self.runs[0x31, 2]
        self.assertEqual([a.u for a in two.attempts if a.kind == 0x30], [1248, 1351])
        self.assertFalse(group(two, 0x30))
        self.assertEqual([a.u for a in two.attempts if not a.slot and a.kind == 0x31],
                         [1258, 1306, 1354, 1402])

    def test_sweep_releases_and_refills_the_same_slot_on_one_scan(self):
        for cap in 8, 6, 5:
            run = self.runs[0x32, cap]
            prior = next(s for s in run.shots if s.birth == 1337)
            hand = next(s for s in run.shots if s.birth == 1353)
            self.assertEqual((prior.kind, prior.end, prior.slot, hand.kind, hand.slot),
                             (0x32, 1353, 0x1528, 0x30, 0x1528))
            self.assertEqual(hand.fractions, tuple(n & 255 for n in prior.terminal[3]))
        six = self.runs[0x32, 6]
        self.assertEqual([(a.u, a.counter, a.freed) for a in six.attempts if not a.slot],
                         [(1355, 30, 0x1528)])
        after = next(s for s in six.shots if s.birth == 1358)
        self.assertEqual((after.parameter, after.slot), (15, 0x1568))
        five = self.runs[0x32, 5]
        self.assertEqual([a.u for a in five.attempts if a.freed], [1268, 1355, 1358])

    def test_fan_marker_arms_then_visibility_retires(self):
        head = group(self.fan, 0x31)
        self.assertEqual([s.speed for s in head], [
            (-1444, -1444), (-1228, -1636), (-912, -1828), (-496, -1984), (0, -2048),
            (496, -1984), (912, -1828), (1228, -1636), (1444, -1444)])
        self.assertEqual([s.end-s.birth for s in head], [42, 39, 36, 34, 34, 34, 36, 39, 42])
        self.assertEqual({s.terminal[1] for s in head}, {0, 128})
        for shot in head:
            self.assertEqual((shot.origin, shot.direction), ((128, 78), 64))
            self.assertEqual(shot.phase, [2]*12 + [4]*(len(shot.phase)-13) + [0])
            self.assertEqual(shot.boxes, [()]*13 + [(0xD7B5,)]*(len(shot.phase)-14) + [()])
            self.assertEqual((shot.terminal[0], shot.terminal[2]), (0x88D137, 0))

    def test_sweep_pairs_terminal_marker_wins_before_visibility(self):
        head = group(self.sweep, 0x32)
        self.assertEqual([s.speed for s in head], [(vx, -2048) for vx in range(-960, 1025, 64) for _ in (1, 2)])
        for shot in head:
            self.assertEqual((shot.origin, shot.direction), ((128, 86), 0))
            self.assertEqual(shot.phase, [2]*15 + [0])
            self.assertEqual(shot.boxes, [()] + [(0xD7B9,)]*14 + [()])
            self.assertEqual(shot.terminal[:3], (0x88D1AD, 128, 1))
            self.assertEqual(shot.terminal[3][1] // 256, 206)

    def test_zero_fractions_and_mirror_branches(self):
        for run, kept, changed in ((self.fan, 6, 2), (self.sweep, 48, 22)):
            head = group(run, run.kind)
            self.assertEqual(run.mirrors, [(-s.speed[0], s.speed[1]) for s in head])
            self.assertEqual(sum(any(s.fractions) for s in head), kept)
            self.assertEqual(sum(s.first != s.reset for s in head), changed)
        self.assertEqual([(s.birth, s.first, s.reset) for s in self.fan.shots if s.first != s.reset],
                         [(1274, (126, 86), (126, 85)), (1338, (133, 84), (132, 84))])
        first = next(s for s in self.sweep.shots if s.birth == 1271)
        self.assertEqual((first.first, first.reset), ((125, 94), (124, 94)))

    def test_hand_single_and_paired_tests(self):
        pairs = [(a, a+4) for a in range(0xD873, 0xD894, 8) for _ in range(4 if a == 0xD893 else 2)]
        for run, requests in ((self.fan, [(1248, 57), (1351, 26)]), (self.sweep, [(1250, 58), (1353, 27)])):
            hand = group(run, 0x30)
            self.assertEqual([(s.birth, s.origin[0]) for s in hand], requests)
            for shot in hand:
                self.assertEqual(shot.origin[1], 112)
                self.assertEqual(shot.phase, [2]*5 + [4]*13 + [0])
                self.assertEqual(shot.boxes, [(0xD86B,)]*3 + [(0xD86F,)]*3 + pairs + [()])
                self.assertEqual(shot.terminal[:2], (0x88E90D, 0x84))

    def test_first_contact_at_center_and_under_the_second_hand_shot(self):
        self.assertEqual(self.fan.contacts, [
            (1313+i, 0x1468, 0x31, 128, y, 0xD7B5, 10) for i, y in enumerate(range(158, 191, 8))])
        self.assertEqual(self.sweep.contacts[0], (1314, 0x1568, 0x32, 113, 158, 0xD7B9, 14))
        self.assertEqual(self.sweep.contacts[-1], (1401, 0x1528, 0x32, 143, 158, 0xD7B9, 14))
        self.assertEqual(len(self.sweep.contacts), 76)
        self.assertEqual(probe.intervals(c.u for c in self.sweep.contacts),
                         "1314, 1320–1321, 1323–1324, 1326–1393, 1395–1396, 1401")
        for run, start in ((self.fan, 1355), (self.sweep, 1357)):
            self.assertEqual([c.u for c in run.near], list(range(start, start+11)))
            self.assertEqual({(c.kind, c.damage) for c in run.near}, {(0x30, 12)})
            self.assertEqual((run.near[0].descriptor, run.near[-1].descriptor), (0xD86F, 0xD88F))

    def test_page_rebuild(self):
        self.assertEqual(probe.render(self.image, self.runs), probe.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
