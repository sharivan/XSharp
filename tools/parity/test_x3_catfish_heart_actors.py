"""P04. Heart Tank admission and object order during the Neons and pickup recordings."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scenes import HEART, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from test_x3_drill_live_order import stage_lists

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")
HEART_TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_HEART_TRACE")
CPU = ROOT and os.environ.get("XSHARP_TEST_ROM_X3")


@unittest.skipUnless(CPU, "Requires private X3 captures and US X3")
class HeartStageObject(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, HEART)
        cls.image = asm.load_game("X3")

    def dispatch(self, n, seed=False):
        p = TaskProbe(self.image, self.scene.sample(n - 1))
        pc = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        if seed:
            p.put(0x152A, 8)
            p.put(0x1532, 336, 2)
            p.put(0x1534, 64800, 2)
        if n == 45:
            p.step(pc, None)
        else:
            # Stop before the hold rereads its meter attributes in CX4 RAM.
            p.run(pc, stop=(0x01EA26, 0x9C54), limit=60000)
        return p

    def test_the_camera_keeps_the_queue_and_velocity_until_separate_setup_visits(self):
        for n, mode, queue, speed, request in (
                (45, 0, 8, (336, 64800), False), (46, 2, 0, (336, 64800), True), (47, 2, 8, (0, 0), False)):
            with self.subTest(display=n):
                p = self.dispatch(n, seed=True)
                self.assertEqual((1, mode, 11, 16), tuple(p.byte(0x1518 + i) for i in (0, 1, 10, 11)))
                self.assertEqual(queue, p.byte(0x152A))
                self.assertEqual(speed, (p.word(0x1532), p.word(0x1534)))
                self.assertEqual(request, bool(p.byte(0x1526) & 128))
                self.assertEqual(n == 46, 0x01E857 in p.trace)
                self.assertEqual(n == 47, 0x01E8B1 in p.trace)

    def test_four_images_then_the_last_contact_pose_through_cleanup(self):
        for n, image, ticks, request in (
                (46, 0, 11, True), (47, 0, 11, False), (48, 0, 11, True), (58, 0, 1, True),
                (59, 1, 11, True), (70, 2, 11, True), (81, 3, 11, True), (92, 0, 11, True),
                (113, 1, 1, True), (114, 1, 1, True), (115, 1, 1, False), (203, 1, 1, False)):
            with self.subTest(display=n):
                p = self.dispatch(n)
                self.assertEqual((56, image, ticks, request), (p.byte(0x152E), p.byte(0x152F) & 127,
                                  p.byte(0x152B), bool(p.byte(0x1526) & 128)))
                self.assertEqual(n >= 114, p.byte(0x151A) == 6)

    def test_hold_and_release_keep_the_item_until_the_following_pass(self):
        for n, phase, delay, left, site in (
                (114, 2, 4, 80, 0x01E9AC), (115, 2, 4, 79, 0x01E9B5), (194, 4, 4, 2, 0x01E9BF),
                (201, 4, 1, 1, 0x01E9C9), (202, 6, 4, 0, 0x01E9F6), (203, 6, 4, 0, 0x01EA11)):
            with self.subTest(display=n):
                p = self.dispatch(n)
                self.assertIn(site, p.trace)
                self.assertEqual((phase, delay, left), (p.byte(0x151B), p.byte(0x153E), p.byte(0x153F)))
                self.assertEqual(4 if n == 203 else 2, p.byte(0x1519))
        p = self.dispatch(204)
        self.assertIn(0x02D92A, p.trace)
        self.assertEqual(0, p.word(0x1518))

    def test_pickup_restricts_small_effects_but_still_copies_both_armor_positions(self):
        # Put the earlier ground spark into a free slot. Moving it to
        # the current player also keeps the camera check independent.
        spark = self.scene.sample(36)[0x1878:0x1898]
        self.assertEqual((129, 1, 11, 1), tuple(spark[i] for i in (0, 1, 10, 11)))
        for n in (114, 115, 116, 203):
            for active in (True, False):
                with self.subTest(display=n, active=active):
                    p = TaskProbe(self.image, self.scene.sample(n - 1))
                    pc = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
                    p.put(0xAF0, 0x511, 2)
                    p.put(0xB30, 0x512, 2)
                    p.put(0x182B, 5)
                    for i, value in enumerate(spark):
                        p.put(0x1878 + i, value)
                    for i in (5, 8):
                        p.put(0x1878 + i, p.word(0x9D8 + i), 2)
                    if not active:
                        p.put(0x1818, 1)
                        p.put(0x1878, 1)
                    p.step(pc, None)
                    self.assertIn(0x00DA7F, p.trace)
                    self.assertEqual(2, p.trace.count(0x01839D))
                    self.assertEqual((p.word(0x9E0),) * 2, (p.word(0xAF0), p.word(0xB30)))
                    self.assertEqual(n != 203, 0x00DB34 in p.trace)
                    eligible = active or n == 203
                    self.assertEqual(2 if eligible else 1, p.trace.count(0x04BC0A))
                    self.assertEqual(4 if eligible else 5, p.byte(0x182B))
                    self.assertEqual(0 if eligible else 1, p.byte(0x1878))

    def test_wall_side_and_cell_flip_both_reach_the_charge_and_armor_passes(self):
        # The wall is still on the right at the fall request. Change
        # the wall, the previous duration or the current flip separately.
        for n, seed, expected in (
                (69, None, True), (69, (78, 0), False), (70, None, False),
                (70, (78, 0), True), (70, (19, 2), True), (75, None, False),
                (75, (78, 0), True), (75, (15, 0), True), (76, None, True)):
            with self.subTest(display=n, seed=seed):
                p = TaskProbe(self.image, self.scene.sample(n - 1))
                pc = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
                if seed:
                    offset, value = seed
                    p.put(0x9D8 + offset, value)
                p.step(pc, None)
                self.assertEqual(n != 76, 0x0489BA in p.trace)
                if n == 75:
                    self.assertLess(p.trace.index(0x0489BA), p.trace.index(0x04B900))
                    self.assertLess(p.trace.index(0x04B900), p.trace.index(0x01856E))
                    self.assertEqual((8, 0), (p.byte(0x9DA), p.byte(0x9DB)))
                self.assertLess(p.trace.index(0x01856E), p.trace.index(0x01838C))
                for d in (0x9D8, 0xB48, 0xAE8, 0xB28):
                    self.assertEqual(expected, bool(p.byte(d + 17) & 64), d)

    @unittest.skipUnless(MOVIES and HEART_TRACE, "Requires the unassisted Heart Tank recording")
    def test_heart_occupancy_pose_and_all_active_pairs(self):
        report, initial, live = stage_lists(HEART, HEART_TRACE)
        self.assertEqual([], live.duplicates)
        self.assertEqual(855, live.entries)
        self.assertEqual({"equal": 0, "different": 0, "unavailable": 0}, initial.counts)
        self.assertEqual({"equal": 1174, "different": 0, "unavailable": 0}, live.counts)
        pools = report["actorComparison"]["pools"]
        self.assertEqual(5120, sum(pool["occupied"] for pool in pools.values()))
        for pool in pools.values():
            self.assertEqual(pool["occupied"], pool["matched"])
            self.assertEqual(0, pool["emptyLinked"])
        for pool, field in (("effect", "paletteRemaining"), ("effect", "paletteInstruction"),
                            ("pool0AE8", "position"), ("pool0AE8", "pending"),
                            ("pool0AE8", "attributes")):
            metric = pools[pool]["metrics"][field]
            self.assertEqual((964, 0, 0), (metric["equal"], metric["different"], metric["unavailable"]), field)
        facing = pools["pool0B48"]["metrics"]["facingRight"]
        self.assertEqual((383, 0, 0), (facing["equal"], facing["different"], facing["unavailable"]))
        for name, pool in pools.items():
            for key, metric in pool["metrics"].items():
                self.assertEqual(0, metric["different"], (name, key))
        stage = pools["stage"]
        self.assertEqual(159, stage["occupied"])
        for field, count in dict(position=159, objPriority=68, velocity=158, drawRequested=158,
                                 animationFrame=158, animationRemaining=158, queue=158, collected=158).items():
            metric = stage["metrics"][field]
            self.assertEqual((count, 0, 91 if field == "objPriority" else 0),
                             (metric["equal"], metric["different"], metric["unavailable"]), field)
