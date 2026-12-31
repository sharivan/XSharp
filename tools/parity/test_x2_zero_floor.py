"""B409. Check the floor marker, both region emitters, scan order and every child update."""
import os
import unittest

import native_x2_zero_floor as floor


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the private X2 USA image")
class Floor(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = floor.asm.load_game("X2")
        cls.routes = floor.collect(cls.image)

    def test_map_calls_tremor_and_clocks(self):
        for (parts, prior), r in self.routes.items():
            h = floor.HIT[parts]
            self.assertEqual(r.maps, ([] if prior else [(h, 9)]) + [(h, 11), (h+61, 13)])
            self.assertEqual(r.tremor, [(h, 60, 6, 1)])
            self.assertEqual(r.clocks, {h+k: ((60-k) & 255, None if prior or k >= 59 else 59-k)
                                        for k in range(62)})

    def test_visits_and_simultaneous_order(self):
        for (parts, prior), r in self.routes.items():
            h = floor.HIT[parts]
            times = [(h+k, d) for k in range(62) for d in (floor.FIRST, floor.RUBBLE)
                     if (k > 0 if d == floor.FIRST else not prior and k < 59)]
            self.assertEqual([(t, d) for t, d, _, _ in r.calls], times)
            self.assertEqual([(b.tick, b.source) for b in r.bursts],
                             [(t, d) for t, d in times if t % (8 if d == floor.FIRST else 16) == 0])
            self.assertEqual((len(r.bursts), sum(r.steps.values())), (8, 20) if prior else (12, 32))

    def test_first_pair_different_slots_and_bands(self):
        for parts, expected in (
                (0, [(1648, 0x1898, 3722, 483, 0x7666), (1648, 0x18D8, 3736, 453, 0x8377)]),
                (7, [(1824, 0x1838, 3690, 500, 0xB136), (1824, 0x1858, 3688, 437, 0xAC2E)])):
            a, b = self.routes[parts, False].bursts[:2]
            self.assertEqual([(q.tick, q.slot, q.x, q.y, q.end) for q in (a, b)], expected)
            self.assertEqual(a.end, b.start)
        self.assertEqual(self.routes[7, True].bursts[1].y, 480)
        self.assertEqual(self.routes[7, False].bursts[2].y, 500)

    def test_last_attempt_and_inherited_fractions(self):
        a = self.routes[7, False].bursts[-1]
        self.assertEqual((a.tick, a.slot, a.x, a.y, a.fractions), (1880, 0x1878, 3722, 484, (128, 96)))
        a = self.routes[0, False].bursts[-1]
        self.assertEqual((a.tick, a.slot, a.x, a.y, a.fractions), (1704, 0x1818, 3722, 495, (128, 88)))

    def test_all_poses_and_actual_cx4_slots(self):
        for (parts, prior), r in self.routes.items():
            self.assertEqual(len(r.poses), len(r.bursts)*22)
            if not prior:
                self.assertEqual(r.poses.keys(), r.geometry.keys())
                self.assertEqual((sum(n for n, _ in r.geometry.values()), sum(n for _, n in r.geometry.values())),
                                 (1092, 1092))

    def test_every_clock_nibble_and_exhaustion(self):
        for d in (floor.FIRST, floor.RUBBLE):
            for clock in range(16):
                empty = floor.controls(self.image, d, clock)
                full = floor.controls(self.image, d, clock, full=True)
                admitted = clock == 0 or d == floor.FIRST and clock == 8
                count = 3 if clock == 0 else 2 if admitted else 0
                seed = [0x9E1B, None, 0x9085, 0xB136][count]
                self.assertEqual(empty, (count, int(admitted),
                                         (0x1818 if d == floor.FIRST else 0x1838) if admitted else None, seed, 8, 8))
                self.assertEqual(full, (count, int(admitted), None, seed, 8, 8))

    def test_report(self):
        self.assertEqual(floor.render(self.image, self.routes), floor.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
