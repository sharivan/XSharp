"""X3, dry parent lock and late detached ice pass."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scheduler import TaskProbe
from native_x3_catfish_scenes import FROST, load_scene, word
from test_x3_frost_detached_column import ICE, point, release
from test_x3_frost_receiver_order import BODY, receiver
from test_x3_frost_scan import ARM, arm_ready, charged, tick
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

    def test_flying_commander_breaks_the_child_before_its_next_motion(self):
        base = release(self.ready)
        for dx, dy, work in ((9, -9, 3794), (8, -9, 3256), (9, -8, 3354), (8, -8, 2816),
                             (-9, -9, 3722), (-9, -8, 3282), (9, 9, 3866), (9, 8, 3354)):
            with self.subTest(dx=dx, dy=dy):
                p = deepcopy(base)
                receiver(p, BODY, 5, 3)
                x, y = point(p, ICE)
                p.put(BODY + 5, x + dx, 2)
                p.put(BODY + 8, y + dy, 2)
                for k, value in ((2, 2), (10, 6), (17, 107)):
                    p.put(BODY + k, value)
                p.put(BODY + 32, 0xBCD3, 2)
                p.put(ICE + 17, 38)
                p.put(ICE + 26, 0xFF00, 2)
                trace, clocks = measured(p, BODY, 0x04CB74)
                begin = trace.index(0x04CEDC)
                pair = trace.index(0x04CC5C, begin)
                end = trace.index(0x04D788, pair)
                self.assertEqual(2, trace.count(0x04CC5C))
                self.assertEqual(work, sum(clocks[begin:pair]) + sum(clocks[end:]))
                self.assertEqual((128, 6, 0), (p.byte(BODY + 39), p.byte(ICE + 1), p.byte(ICE + 48)))
                trace, _ = measured(p, ICE, 0x01BAC8)
                self.assertNotIn(0x01BC9B, trace)
                self.assertEqual((x, y), point(p, ICE))
                self.assertEqual((10, 1, 180), (p.byte(ICE + 1), p.byte(ICE + 48), p.byte(ICE + 58)))

    def test_impact_restarts_the_effect_search_even_when_exhausted(self):
        base = release(self.ready)
        for mask, count, work in ((0, 8, 8114), (0x15F, 8, 12464), (0x3EBF, 8, 14552),
                                  (0x7FFFFFFFFF, 5, 31856), (0xFFFFFFFFFF, 4, 31070)):
            for page in (ICE, 0x1200):
                with self.subTest(mask=mask, page=page):
                    p = deepcopy(base)
                    for i in range(64):
                        p.put(page + i, p.byte(ICE + i))
                    p.put(page + 1, 6)
                    for i in range(40):
                        p.put(0x1818 + 32*i, mask >> i & 1)
                    trace, clocks = measured(p, page, 0x01BAC8)
                    self.assertEqual(4, trace.count(0x02D9A8))
                    self.assertEqual(count, p.byte(0x0A82))
                    self.assertEqual(work if page == ICE else work - 42 - 30*(count - 4), sum(clocks))

    def test_dry_formation_changes_uploads_before_the_first_projectile_scan(self):
        # Begin with the live allocation, then call the weapon directly.
        # $01:BB81 tests the new timer. $01:BBDB tests the old marker.
        base = charged(self.image)
        tick(base, 0)
        for side in (0, 64):
            p = deepcopy(base)
            p.put(0x09E9, 0x22 | side)
            p.put(0x09EF, 36)
            for visit in range(1, 44):
                with self.subTest(side=side, visit=visit):
                    p.put(0xA4, 0)
                    trace, clocks = measured(p, ARM, 0x01BAC8)
                    self.assertEqual((2, 0 if visit < 10 else 2 if visit < 43 else 4, 360),
                                     (p.byte(ARM+1), p.byte(ARM+2), p.word(ARM+58)))
                    self.assertNotIn(0x04CC0E, trace)
                    self.assertEqual(1, trace.count(0x018C24))
                    self.assertEqual(int(visit < 43), trace.count(0x04B94A))
                    self.assertEqual(int(visit < 43) + int(visit == 10), trace.count(0x04BCA2))
                    packets = {5: 4, 10: 1, 14: 2, 18: 2, 22: 2, 38: 2, 42: 2}
                    self.assertEqual(8 * packets.get(visit, 0), p.byte(0xA4))
                    expected = {2: 3186, 5: 7568, 8: 3248, 9: 1962, 10: 5946, 43: 1394}
                    steady = 1900 if visit < 10 else 5378 if visit in packets else 1910
                    self.assertEqual(expected.get(visit, steady) + (32 if side else 0),
                                     sum(clocks[:trace.index(0x02D636)]))

    def test_dry_parent_reenters_feedback_only_after_a_hit(self):
        for routine in (2, 6):
            for side in (0, 64):
                with self.subTest(routine=routine, side=side):
                    p = deepcopy(self.ready)
                    p.put(ARM + 1, routine)
                    p.put(0x09E9, 0x22 | side)
                    for image, remaining in ((36, 358), (57, 357)):
                        p.put(0x09EF, image)
                        trace, clocks = measured(p, ARM, 0x01BAC8)
                        draw = trace.index(0x02D636)
                        self.assertEqual((routine, 4, remaining),
                                         (p.byte(ARM+1), p.byte(ARM+2), p.word(ARM+58)))
                        self.assertEqual((int(routine == 6), 1, 1), tuple(trace.count(pc)
                                         for pc in (0x01BCFE, 0x04CC0E, 0x018C24)))
                        self.assertEqual(3324 + (32 if side else 0) + (254 if routine == 6 else 0),
                                         sum(clocks[:draw]))

    def test_first_dry_receiver_reads_the_incremented_slot_before_the_late_clear(self):
        base = charged(self.image)
        for retained in (0, 8, 180, 255):
            with self.subTest(retained=retained):
                p = deepcopy(base)
                p.put(ARM + 48, retained)
                for t in range(45):
                    tick(p, t)
                    if t < 43:
                        continue
                    lock = (retained + 1) & 255 if t == 43 else 0
                    self.assertEqual((2, 4, lock, 360 if t == 43 else 359),
                                     (p.byte(ARM+1), p.byte(ARM+2), p.byte(ARM+48), p.word(ARM+58)))
                    q = deepcopy(p)
                    receiver(q, BODY, 12)
                    trace, _ = measured(q, BODY, 0x04CB74)
                    self.assertEqual((12, 0, 0) if lock else (128, 2, 1),
                                     (q.byte(BODY+39), trace.count(0x04CC5C), trace.count(0x04CEDC)))

    def test_lost_muzzle_bursts_from_the_previous_location_after_interception(self):
        for used, after_scan, aligned in ((0, 8476, 8320), (2, 9868, 9712),
                                         (39, 32218, 32152), (40, 31432, 31396)):
            for page in (ARM, 0x1200):
                for routine in (2, 6):
                    with self.subTest(used=used, page=page, routine=routine):
                        p = deepcopy(self.ready)
                        for i in range(64):
                            p.put(page + i, p.byte(ARM + i))
                        p.put(page + 1, routine)
                        p.put(0x09EF, 27)
                        for i in range(40):
                            p.put(0x1818 + 32*i, int(i < used))
                        before = p.word(page+5), p.word(page+8)
                        trace, clocks = measured(p, page, 0x01BAC8)
                        start = trace.index(0x01BC2D)
                        self.assertEqual((10, 0, 358), (p.byte(page+1), p.byte(page+2), p.word(page+58)))
                        self.assertEqual(before, (p.word(page+5), p.word(page+8)))
                        self.assertEqual((1, 4, 0), tuple(trace.count(pc) for pc in (0x04CC0E, 0x02D9A8, 0x02D636)))
                        self.assertEqual(min(4, 40-used), p.byte(0x0A82))
                        self.assertEqual(after_scan if page == ARM else aligned, sum(clocks[start:]))

    def test_the_first_interception_and_the_socket_loss_after_formation(self):
        from test_x3_frost_scan import SHOT, _slot

        p = charged(self.image)
        for t in range(45):
            tick(p, t)
            if t not in (0, 42, 43, 44):
                continue
            with self.subTest(age=t):
                phase = {0: 0, 42: 2, 43: 4, 44: 4}[t]
                self.assertEqual((2, phase, int(t < 44), 360 if t < 44 else 359),
                                 (p.byte(ARM+1), p.byte(ARM+2), p.byte(ARM+48), p.word(ARM+58)))
                q = deepcopy(p)
                _slot(q, SHOT, q.word(ARM+5), q.word(ARM+8), 0xD1F9)
                tick(q, t + 1, walker_only=True)
                self.assertEqual(int(t < 43), q.byte(SHOT))
                self.assertEqual(int(t >= 43), q.trace.count(0x01BC27))
                self.assertEqual(int(t >= 43), q.trace.count(0x04CC0E))
                if t >= 43:
                    self.assertLess(q.trace.index(0x01BC27), q.trace.index(0x04CC0E))

                q = deepcopy(p)
                q.put(0x09EF, 23)  # This pose has no muzzle.
                tick(q, t + 1, walker_only=True)
                self.assertEqual((10, 0 if t == 0 else 4), (q.word(ARM+1), q.byte(0x0A82)))
                self.assertEqual(int(t >= 43), q.trace.count(0x04CC0E))
