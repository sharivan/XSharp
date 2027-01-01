"""P02. Price the opening volleys and late lethal contact in US X3."""
import os
import unittest

from native_probe import Probe
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from native_x3_frost_post import FrostPost
from x3_task_work import CameraTrace, asm, cost


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class CrablasterWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, FROST)
        cls.image = asm.load_game("X3")

    def visit(self, n, edit=None):
        class Fixture(CameraTrace):
            def append(self, pc):
                if edit and pc == 0x07B68F:
                    edit(self.cpu)
                super().append(pc)

        p = TaskProbe(self.image, self.scene.sample(n-1))
        start = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        p.run(start, stop=(0x9987,), limit=20000)
        p.trace = trace = Fixture(p)
        p.run(0x9987, stop=(0x9C54,), limit=45000)
        clocks = [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc])]
        data = trace.sweep(clocks)
        if not data or "Crabs" not in data:
            return None
        before = next(data[k]["Other"] for k in ("Windups", "Taps", "Idle", "Markers", "Sparks", "Dust", "Arcs", "Action")
                      if k in data)
        crab = data["Crabs"]
        self.assertEqual(len(crab["Calls"]), 1)
        return before - crab["Other"], crab["Other"], crab["Calls"][0]

    def test_opening_volley_can_fire_before_frost_queues_death(self):
        for n, expected in ((242, 3632), (243, 1290), (289, 1290), (290, 8666),
                            (691, 3632), (692, 1290), (719, 1290), (720, 4154)):
            with self.subTest(sample=n):
                clocks, other, call = self.visit(n)
                self.assertEqual((clocks, other), (expected, 0))
                self.assertEqual(call["Commands"], [0x38, 0x38] if n == 290 else [])
                if n in (290, 720):
                    hit = call["Weapon"]
                    self.assertEqual((hit["Page"], hit["Routine"], hit["Next"]), (0x10D8, 2, 6))
                    self.assertEqual((hit["X"], hit["Y"]), (1930 if n == 290 else 1931, 1163))
                else:
                    self.assertNotIn("Weapon", call)
        for n in (291, 721):
            self.assertIsNone(self.visit(n))

    def test_first_visible_visit_checks_weapons_after_the_hidden_setup(self):
        for n, expected in ((785, 4154), (3986, 1290)):
            with self.subTest(sample=n):
                clocks, _, setup = self.visit(n)
                self.assertEqual(3632, clocks)
                self.assertTrue({"Window", "Tick", "Scan", "Pair"}.isdisjoint(setup))
                clocks, _, first = self.visit(n + 1)
                self.assertEqual(expected, clocks)
                self.assertEqual(setup["Page"], first["Page"])
                self.assertTrue({"Window", "Tick", "Scan", "Pair"}.issubset(first))
                if n == 785:
                    weapon = first["Weapon"]
                    self.assertEqual((0x1118, 2, 6), (weapon["Page"], weapon["Routine"], weapon["Next"]))
                else:
                    self.assertNotIn("Weapon", first)

    def test_intact_patrol_countdown_keeps_the_window_and_both_comparisons(self):
        for action, pause, volley, following, left, work in (
                (4, 0, 1, 0, 0, 1396), (0, 0, 0, 2, 9, 2714),
                (2, 9, 0, 2, 8, 1268), (2, 2, 0, 2, 1, 1268), (2, 1, 0, 4, 0, 1730)):
            with self.subTest(action=action, pause=pause):
                body = 0x0DD8
                p = Probe(self.image, d=body, db=6)
                for offset, value in ((0, 1), (1, 2), (2, action), (5, 128), (8, 96), (10, 17),
                                      (14, 129), (15, 128), (16, 45), (17, 45), (18, 6), (19, 251),
                                      (20, 243), (21, 144), (22, 32), (23, 128), (24, 128), (39, 12),
                                      (54, pause), (55, volley), (56, volley), (57, 7 if pause == 1 else 1)):
                    p.put(body+offset, value)
                for address, value in ((body+32, 0xBDC3), (0x09DD, 16), (0x09E0, 64), (0x09F8, 0xB404)):
                    p.put(address, value, 2)
                p.trace = trace = CameraTrace(p)
                p.run(0x07B68F, limit=4500)
                clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
                services = (trace.display.calls, trace.visibility.calls, trace.collisions.calls)
                self.assertEqual((1, 1, 2), tuple(map(len, services)))
                nested = sum(sum(clocks[a:b]) for calls in services for a, b, *_ in calls)
                self.assertEqual(work, sum(clocks)-nested)
                self.assertEqual((following, left), (p.byte(body+2), p.byte(body+54)))
                self.assertEqual(action == 0, 0x04B967 in trace)
                self.assertNotIn(0x04BE4F, trace)

    def test_each_success_reserves_a_word_and_emits_one_command(self):
        for bits, final, expected in ((0, 3, 8318), (1, 7, 8666), (2, 7, 8492), (3, 15, 9014),
                                      (0x55, 0x5F, 8840), (0x7E, 255, 9362), (0x7F, 255, 9200), (255, 255, 7820)):
            with self.subTest(occupied=bits):
                def fill(p):
                    for i in range(8):
                        p.put(0x1318 + 64*i, (bits >> i & 1) << 8, 2)
                    p.put(0x09D3, 30)
                clocks, _, call = self.visit(290, fill)
                self.assertEqual((clocks, call["Shots"], call["NextShots"]), (expected, bits, final))
                count = (final ^ bits).bit_count()
                self.assertEqual(call["Commands"], [0x38] * count)
                self.assertEqual(call["NextQueue"], (30 + 2*count) & 30)
                self.assertEqual([s["Selector"] for s in call["Spawns"]], list(range(count)))

    def test_facing_ceiling_and_second_expiry(self):
        for x, work in ((1951, 3632), (1952, 3616), (1953, 3616)):
            self.assertEqual(self.visit(242, lambda p: p.put(0x09DD, x, 2))[0], work)

        def ceiling(p):
            p.put(p.d+11, 128)
            p.put(p.d+16, 173)

        clocks, _, call = self.visit(290, ceiling)
        self.assertEqual(clocks, 8758)
        self.assertEqual([(s["Selector"], s["X"], s["Y"]) for s in call["Spawns"]],
                         [(2, 1936, 1178), (3, 1968, 1178)])
        for n, work in ((243, 1396), (290, 4260)):
            clocks, _, call = self.visit(n, lambda p: p.put(p.d+55, 257, 2))
            self.assertEqual((clocks, call["Spawns"], call["Commands"]), (work, [], []))

    def test_intact_patrol_shifts_only_once_per_marked_cell(self):
        body = 0x0DD8
        for right in (False, True):
            for inverted in (False, True):
                step, movement = (-2, 1798) if right else (2, 1744)
                for pose, ticks, latch, work, after, shifted, dx in (
                        (2, 4, 0, 1386, 2, 0, 0), (4, 1, 0, 1386, 5, 0, 0),
                        (5, 1, 0, movement, 6, 1, step), (6, 5, 1, 1390, 6, 1, 0),
                        (6, 2, 1, 1414, 6, 0, 0), (6, 1, 0, movement, 7, 1, step),
                        (7, 2, 1, 1414, 7, 0, 0), (7, 1, 0, 1386, 8, 0, 0),
                        (9, 1, 0, 2714, 0, 0, 0)):
                    with self.subTest(right=right, inverted=inverted, pose=pose, ticks=ticks):
                        p = Probe(self.image, d=body, db=6)
                        flags = 45 + (64 if right else 0) + (128 if inverted else 0)
                        for offset, value in ((0, 1), (1, 2), (5, 128), (8, 96), (10, 17), (14, 129),
                                              (15, 2 if pose in (6, 7) else 0), (16, flags), (17, flags), (18, 6),
                                              (19, ticks), (22, 32), (23, pose | 128), (24, 128), (39, 12),
                                              (53, latch), (57, 1)):
                            p.put(body+offset, value)
                        for address, value in ((body+20, 0x90FD+3*(pose-2)), (body+32, 0xBDC3),
                                               (0x09DD, 16), (0x09E0, 64), (0x09F8, 0xB404)):
                            p.put(address, value, 2)
                        p.trace = trace = CameraTrace(p)
                        p.run(0x07B68F, limit=4500)
                        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
                        services = trace.display.calls, trace.visibility.calls, trace.collisions.calls
                        self.assertEqual((1, 1, 2), tuple(map(len, services)))
                        nested = sum(sum(clocks[a:b]) for calls in services for a, b, *_ in calls)
                        self.assertEqual(work, sum(clocks)-nested)
                        self.assertEqual((after, shifted, 128 + dx, 9 if after == 0 else 0),
                                         (p.byte(body+23) & 127, p.byte(body+53), p.word(body+5), p.byte(body+54)))

    def test_terrain_stops_a_spark_before_contact_and_releases_it_next_visit(self):
        # Place a spark immediately before the ceiling. Vary the direct
        # page, the old submission and the time left before blinking.
        prior = self.scene.sample(1491)
        for page in (0x1318, 0x13D8, 0x14D8):
            for timer in (1, 17, 28):
                for submitted in (0, 1):
                    with self.subTest(page=page, timer=timer, submitted=submitted):
                        p = FrostPost(self.image, prior)
                        p.calls.clear()  # Standalone actor without the caller of the poll.
                        p.d = page
                        for offset in range(64):
                            p.put(page+offset, prior[0x13D8+offset])
                        p.put(page+14, submitted)
                        p.put(page+60, timer)
                        for live, expected in ((1, 662), (0, 532)):
                            p.trace = trace = CameraTrace(p)
                            p.run(0x04F02E, limit=1200)
                            clocks = [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc])]
                            services = trace.motion.calls, trace.display.calls, trace.visibility.calls, trace.collisions.calls
                            self.assertEqual((live, 0, 0, 0), tuple(map(len, services)))
                            self.assertEqual(live, len(trace.terrain))
                            nested = sum(sum(clocks[a:b]) for a, b, *_ in trace.motion.calls)
                            nested += sum(sum(clocks[a:trace.index(0x04BEBF, a+1)+1]) for a, *_ in trace.terrain)
                            self.assertEqual(expected, sum(clocks)-nested)
                            self.assertEqual((live, 4*live, 4*live, timer),
                                             tuple(p.byte(page+n) for n in (0, 1, 2, 60)))

    def test_live_body_reserves_after_two_slots_and_sparks_wait_until_the_next_visit(self):
        work, _, shot = self.visit(1542)
        self.assertEqual((6150, 3, 15, 14, 18),
                         (work, shot["Shots"], shot["NextShots"], shot["Queue"], shot["NextQueue"]))
        self.assertEqual([(0x1398, 0), (0x13D8, 1)], [(s["Page"], s["Selector"]) for s in shot["Spawns"]])
        prior = self.scene.sample(1542)
        for page in (0x1318, 0x1398):
            for selector in range(4):
                with self.subTest(page=page, selector=selector):
                    p = Probe(self.image, d=page, db=6, s=0x130)
                    for i in range(64):
                        p.put(page+i, prior[0x1398+i])
                    p.put(page+0x38, selector)
                    xy = p.word(page+5), p.word(page+8)
                    p.trace = trace = CameraTrace(p)
                    p.run(0x04F02E, limit=1200)
                    clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
                    self.assertEqual(2468 if selector == 0 else 2462, sum(clocks))
                    self.assertEqual(xy, (p.word(page+5), p.word(page+8)))
                    self.assertEqual((0, 0, 0), (len(trace.motion.calls), len(trace.visibility.calls),
                                                 len(trace.collisions.calls)))
                    self.assertEqual((2, 0, 11, 96), (p.byte(page+1), p.byte(page+14),
                                     p.byte(page+23) & 127, p.byte(page+60)))
                    self.assertEqual(((361 if selector & 1 else -361) & 65535,
                                      (-361 if selector & 2 else 361) & 65535),
                                     (p.word(page+26), p.word(page+28)))
