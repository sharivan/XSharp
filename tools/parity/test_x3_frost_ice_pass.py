"""X3, dry parent lock and late detached ice pass."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scheduler import TaskProbe
from native_x3_catfish_scenes import FROST, load_scene, word
from test_x3_frost_detached_column import ICE, point, release
from test_x3_frost_scan import ARM, arm_ready
from test_x3_frost_shield_defeat import measured
from x3_task_work import CameraTrace


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class IcePass(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.ready = arm_ready(cls.image)

    def test_expiry_locks_the_parent_even_with_no_slot_for_the_child(self):
        for occupied in (0, 1, 3, 8):
            with self.subTest(occupied=occupied):
                p = deepcopy(self.ready)
                p.put(ARM + 58, 1, 2)
                for j in range(occupied):
                    p.put(ICE + 64*j, 1)
                measured(p, ARM, 0x01BAC8)
                self.assertEqual((10, 180, 180), (p.byte(ARM+1), p.byte(ARM+48), p.word(ARM+58)))
                children = [slot for slot in range(ICE, 0x1318, 64)
                            if p.byte(slot) and p.byte(slot+10) == 0x21]
                self.assertEqual([] if occupied == 8 else [ICE + 64*occupied], children)

    def test_wait_and_flight_use_separate_timers_and_services(self):
        base = release(self.ready)
        for vy in (512, 0, -32, -2047, -2048, -2049):
            with self.subTest(vy=vy):
                p = deepcopy(base)
                p.put(ICE + 28, vy & 65535, 2)
                p.put(ICE + 8, p.word(ICE + 8) - 61, 2)
                _, parent = measured(p, ARM, 0x01BAC8)
                self.assertEqual((220, 180, 180), (sum(parent), p.word(ARM+58), p.byte(ICE+58)))
                trace, clocks = measured(p, ICE, 0x01BAC8)
                (move,), (ground,) = trace.motion.calls, trace.contacts
                window = trace.index(0x02D636), trace.index(0x01BCEF)
                services = sum(sum(clocks[a:b]) for a, b, *_ in (move, ground, window))
                self.assertEqual(858 if vy <= -2048 else 826, sum(clocks) - services)
                self.assertEqual((179, (max(vy, -2048)-32) & 65535),
                                 (p.byte(ICE+58), p.word(ICE+28)))
                self.assertEqual((23, 255), (p.byte(ICE+23) & 127, p.byte(ICE+19)))

    @unittest.skipUnless(ROOT, "Requires Frost Shield")
    def test_both_receivers_see_the_old_child_position_before_the_late_move(self):
        scene = load_scene(ROOT, FROST)
        for n in (3169, 3175):
            with self.subTest(sample=n):
                before = scene.sample(n-1)
                p = TaskProbe(self.image, before)
                start = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
                p.run(start, stop=(0x9987,), limit=20000)
                p.trace = trace = CameraTrace(p)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                scans = [row for row in trace.collisions.calls if row[2] == "Scans"]
                self.assertEqual(2, len(scans))
                initial = word(before, ICE+5), word(before, ICE+8)
                for _, end, _, scan in scans:
                    self.assertLess(end, trace.index(0x01BAC8))
                    arm, child = scan["Shots"][:2]
                    self.assertEqual((180, 0), (arm["Disabled"], child["Disabled"]))
                    self.assertEqual([ICE], [pair["Slot"] for pair in scan["Checks"]])
                    self.assertEqual(initial, tuple(child["Collider"][axis] for axis in ("X", "Y")))
                self.assertNotEqual(initial, point(p, ICE))

    def test_dry_ice_waits_independently_for_the_shared_count(self):
        base = release(self.ready)
        for routine, lock in ((2, 10), (6, 1), (8, 8)):
            with self.subTest(routine=routine):
                p = deepcopy(base)
                if routine == 2:
                    p.put(ICE + 58, 1)
                else:
                    p.put(ICE + 1, routine)
                measured(p, ICE, 0x01BAC8)
                self.assertEqual((10, 0, lock), tuple(p.byte(ICE + k) for k in (1, 2, 48)))
                for count in (8, 4, 1, 0):
                    p.put(0x0A82, count)
                    for page in (ARM, ICE):
                        timer = p.word(page + 58)
                        _, clocks = measured(p, page, 0x01BAC8)
                        self.assertEqual(220 if count else 258, sum(clocks))
                        self.assertEqual((10, 0 if count else 1, 180 if page == ARM else lock),
                                         tuple(p.byte(page + k) for k in (1, 2, 48)))
                        self.assertEqual(timer, p.word(page + 58))
                        self.assertEqual(count, p.byte(0x0A82))
