"""X3 USA. Price active actors at the opening Catfish interrupt and the clear post."""
import os
import unittest

from native_x3_catfish_scenes import BEGIN, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, asm, cost


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Catfish opening")
class CatfishActorWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, BEGIN)
        cls.image = asm.load_game("X3")

    def visit(self, n, change=None):
        class Trace(CameraTrace):
            def append(self, pc):
                if change:
                    change(self.cpu, pc)
                super().append(pc)

        p = TaskProbe(self.image, self.scene.sample(n-1))
        start = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        p.run(start, stop=(0x9987,), limit=20000)
        p.trace = trace = Trace(p)
        p.run(0x9987, stop=(0x9C54,), limit=45000)
        clocks = [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc])]
        return p, trace, trace.sweep(clocks), clocks

    def test_the_stationary_deck_checks_progress_before_the_delay(self):
        for returning, count, story, delay, after, expected in (
                (True, 0, 48, 1, 0, 1524), (True, 7, 0, 0, 255, 1524),
                (False, 0, 0, 7, 7, 2458), (False, 1, 0, 7, 7, 2466),
                (False, 2, 0, 7, 6, 2660), (False, 7, 0, 7, 6, 2700),
                (False, 8, 0, 7, 7, 2554), (False, 3, 16, 7, 7, 2578),
                (False, 3, 32, 7, 7, 2578), (False, 3, 64, 7, 6, 2668),
                (False, 2, 0, 0, 0, 4076), (False, 7, 0, 0, 0, 4116)):
            with self.subTest(returning=returning, count=count, story=story, delay=delay):
                def change(p, pc):
                    if pc != 0x07E3DE:
                        return
                    p.put(p.d+0x35, int(not returning))
                    p.put(p.d+0x36, delay)
                    p.put(0x1FD8, story)
                    for i in range(8):
                        p.put(0x1FBC + 2*i, 64 if i < count else 128)

                p, trace, data, clocks = self.visit(537, change)
                self.assertEqual(after, p.byte(0x0D8E))
                self.assertEqual(not returning, 0x07E64E in trace)
                self.assertEqual(returning or after != delay, 0x07E4F5 in trace)
                self.assertEqual(not delay and not returning, 0x04C0BD in trace)
                start, stop = trace.index(0x07E3DE), trace.index(0x07E3E3) + 1
                spans = trace.visibility.calls + trace.collisions.calls + trace.contacts
                nested = sum(sum(clocks[a:b]) for a, b, *_ in spans if start <= a < b <= stop)
                self.assertEqual(expected, sum(clocks[start:stop]) - nested)
                self.assertEqual(6228, data["Catfish"]["Other"])

    def test_gunner_scans_twice_and_only_one_spark_meets_the_player_gate(self):
        for n, front, remaining, slots in ((537, 277240, 6228, [0x1318, 0x1358, 0x0D58, 0x0D98]),
                                            (832, 261124, 16878, [0x0D18, 0x0D98])):
            p, trace, data, clocks = self.visit(n)
            self.assertEqual(front, sum(clocks))
            groups = data["Catfish"]
            self.assertEqual(slots, [row["Page"] for row in groups["Calls"]])
            self.assertEqual(remaining, groups["Other"])
            self.assertEqual(0, groups["Skipped"])
            for row in groups["Calls"]:
                if row["Page"] in (0x0D18, 0x0D98):
                    self.assertEqual(row["Upper"] + 1, row["Base"])
                elif row["Page"] in (0x1318, 0x1358):
                    self.assertEqual(row["Page"] == 0x1358, "Pair" in row)

    def test_camera_regions_and_air_movement_finish_the_first_actor_sweep(self):
        for n, work, locks, action, missing in (
                (537, 4110, 2, 2118, 0), (832, 3130, 2, 1876, 11872),
                (877, 3130, 2, 794, 10368), (880, 3130, 2, 794, 7084),
                (883, 0, 0, 794, 12972), (886, 0, 0, 794, 12148),
                (890, 0, 0, 1876, 16160), (894, 0, 0, 1876, 16212)):
            with self.subTest(sample=n):
                _, _, data, _ = self.visit(n)
                prior = data["Catfish"]["Other"]
                regions = data.get("CameraLocks", dict(Calls=[], Other=prior))
                self.assertEqual((work, locks), (prior - regions["Other"], len(regions["Calls"])))
                self.assertEqual((action, missing), (regions["Other"] - data["Air"]["Other"], data["Air"]["Other"]))

    def test_air_horizontal_control_still_sign_extends_the_extra_displacement(self):
        for n, right in ((537, 2118), (832, 1876)):
            for direction, shift, delta in ((0, 0, -192), (1, 0, 0), (2, 0, -22), (3, 0, -22), (1, -2, 56)):
                def change(p, pc):
                    if pc == 0x048241:
                        p.put(p.d+0x37, (p.byte(p.d+0x37) & 252) | direction)
                        p.put(p.d+0x79, shift & 65535, 2)
                data = self.visit(n, change)[2]
                self.assertEqual(right + delta, data["CameraLocks"]["Other"] - data["Air"]["Other"])

        def clamp(p, pc):
            if pc == 0x048241:
                p.put(p.d+0x1C, p.word(p.d+0x5F), 2)
        falling = self.visit(537, clamp)[2]
        self.assertEqual(2150, falling["CameraLocks"]["Other"] - falling["Air"]["Other"])
        self.assertNotIn("Air", self.visit(832, clamp)[2])

    def test_missiles_placed_health_and_rising_exhaust_account_for_the_shaft(self):
        for n, shots, puffs, hidden in (
                (832, [6680], 5, 0), (877, [1450, 4734], 2, 0), (880, [1450, 1450], 2, 0),
                (883, [7002, 1450], 3, 0), (886, [3656, 3636], 4, 0),
                (890, [7462, 3506], 5, 0), (894, [3656, 3986], 6, 3042)):
            with self.subTest(sample=n):
                p, trace, data, clocks = self.visit(n)
                nested = (trace.visibility.calls + trace.motion.calls + trace.display.calls +
                          trace.collisions.calls + trace.contacts)

                def bodies(entry, end):
                    for start, pc in enumerate(trace):
                        if pc != entry:
                            continue
                        stop = trace.index(end, start) + 1
                        service = sum(sum(clocks[a:b]) for a, b, *_ in nested if start <= a < b <= stop)
                        yield sum(clocks[start:stop]) - service

                self.assertEqual(shots, list(bodies(0x04F62B, 0x04F630)))
                self.assertEqual([1756, 1756], list(bodies(0x01D6BD, 0x01D6C5)))
                self.assertEqual([336] * puffs, list(bodies(0x02F263, 0x02D6B8)))
                self.assertEqual(0 if hidden else 129, p.byte(0x0D98+14))
                if hidden:
                    self.assertEqual(hidden, list(bodies(0x07C43F, 0x07C444))[-1])
                self.assertEqual(data["Air"]["Other"], sum(shots) + 2 * 1756 + puffs * 336 + hidden)

    def test_aim_cost_changes_at_sign_axis_and_ratio_boundaries(self):
        # Vary the target only at the angle service. The receiver and
        # terrain checks belong to separate calls. A nonzero prior speed
        # here selects the branch after the first steering update.
        for dx, dy, vy, expected in (
                (0, 10, 0, 1644), (0, -10, 0, 1806), (-1, 10, 0, 1774), (-2, 10, 0, 2234),
                (2, -10, 0, 2444), (2, 10, 0, 2314), (10, 10, 0, 2942), (10, 0, 1, 2408),
                (10, 0, -1, 2276), (10, 2, -1, 2516), (10, -2, 1, 2646)):
            def change(p, pc):
                if pc == 0x04D308:
                    p.put(0x09DD, p.word(p.d+5)+dx, 2)
                    p.put(0x09E0, p.word(p.d+8)-dy, 2)
                    p.put(p.d+28, vy & 65535, 2)
                    p.put(p.d+55, int(vy != 0))

            _, trace, _, clocks = self.visit(883, change)
            self.assertEqual(expected, sum(clocks[trace.index(0x04F6E5):trace.index(0x04F72C)]),
                             (dx, dy, vy))
