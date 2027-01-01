"""X3 USA, separate Earth Commander breakup and slot release dispatches."""
import os
import unittest

from native_probe import Probe
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class CommanderBreak(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def run_break(self, rotor, used, dx, phase=0, linked=False):
        page = 0x1358 if rotor else 0x0D58
        p = Probe(self.image, d=page, db=6)
        for k, value in ((0, 1), (1, 4), (2, phase), (10, 3 if rotor else 6), (14, 1),
                         (17, 107), (22, 9), (39, 128)):
            p.put(page + k, value)
        p.put(page + 5, 1000 + dx, 2)
        p.put(page + 8, 100, 2)
        p.put(0x09DD, 1000, 2)
        if linked:
            p.put(page + 12, 0x01CD, 2)
        for i in range(used):
            p.put(0x1818 + i*32, 1)
        p.trace = trace = CameraTrace(p)
        p.run(0x04EB26 if rotor else 0x07995D, limit=5000)
        clocks = sum(cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc]))
        slots = [(p.byte(a + 10), p.byte(a + 11))
                 for a in range(0x1818 + 32*used, 0x1D18, 32) if p.byte(a)]
        self.assertEqual(0 if phase and (rotor or phase != 2) else 1 if rotor else 4, p.byte(page + 2))
        return clocks, slots

    def test_fragments_precede_the_explosion_even_when_slots_run_out(self):
        for used, rotor_work, body_work in ((0, 5772, 9856), (10, 10992, 18556), (16, 14124, 23776),
                                             (36, 24564, 40646), (37, 25086, 40450), (38, 25078, 40080),
                                             (39, 24534, 39536), (40, 23816, 38818)):
            for rotor, work in ((True, rotor_work), (False, body_work)):
                with self.subTest(used=used, rotor=rotor):
                    pieces = [(0x2B, i) for i in ((8, 9) if rotor else (8, 8, 9, 9))]
                    self.assertEqual((work, (pieces + [(2, 5)])[:40-used]), self.run_break(rotor, used, 20))

    def test_running_timeout_only_allocates_the_explosion(self):
        for used, work in ((0, 2394), (2, 2742), (40, 8824)):
            with self.subTest(used=used):
                self.assertEqual((work, [(2, 5)] if used < 40 else []), self.run_break(False, used, 20, 2))

    def test_position_is_sampled_even_when_no_effect_fits(self):
        for rotor, full in ((True, 23816), (False, 38818)):
            for dx, extra in ((-255, 58), (-254, 18), (-1, 18), (0, 0), (253, 0), (254, 18)):
                with self.subTest(rotor=rotor, dx=dx):
                    self.assertEqual((full + extra, []), self.run_break(rotor, 40, dx))

    def test_the_next_dispatch_only_releases_the_record(self):
        self.assertEqual((554, []), self.run_break(True, 0, 20, 1))
        self.assertEqual((554, []), self.run_break(True, 0, 20, 4))
        self.assertEqual((636, []), self.run_break(False, 0, 20, 4))
        self.assertEqual((784, []), self.run_break(False, 0, 20, 4, linked=True))

    def test_weapon_impact_ticks_before_checking_the_last_marker(self):
        # Selector 09/01 at $01:F4DE. The final dispatch frees the
        # slot with one remaining tick and never calls the draw window.
        for image, ticks, next_image, left, body in (
                (0, 3, 0, 2, 244), (0, 1, 1, 2, 244), (1, 2, 1, 1, 244),
                (1, 1, 2, 2, 322), (2, 2, 2, 1, 508)):
            with self.subTest(image=image, ticks=ticks):
                page = 0x18D8
                p = Probe(self.image, d=page, db=6)
                for offset, value in ((0, 1), (1, 1), (5, 90), (8, 90), (10, 9), (11, 1),
                                      (15, 128 if image == 2 else 0), (17, 36), (18, 255),
                                      (19, ticks), (22, 23), (23, image | 128)):
                    p.put(page + offset, value)
                p.put(page + 20, 0xA9A5 + 3 * image, 2)
                p.trace = trace = CameraTrace(p)
                p.run(0x01F4DE)
                self.assertEqual((int(image != 2), left, next_image | 128),
                                 (p.byte(page), p.byte(page + 19), p.byte(page + 23)))
                clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
                begin, end, *_ = trace.display.calls[0]
                self.assertEqual(806 if ticks == 1 else 232, sum(clocks[begin:end]))
                self.assertEqual(image != 2, 0x02D636 in trace)
                stop = trace.index(0x02D636) if image != 2 else len(trace)
                self.assertEqual(body, sum(clocks[:begin]) + sum(clocks[end:stop]))

    def test_rotor_contact_reloads_its_facing_and_omits_the_draw_window(self):
        page, shot, owner = 0x1358, 0x10D8, 0x0D98
        for dx, dy, facing, vx, work in (
                (17, 4, 43, 160, 4418), (15, 3, 107, -160, 4506), (13, 7, 107, 0, 4532),
                (12, 7, 107, -160, 3968), (13, 8, 107, -160, 4082), (12, 8, 107, -160, 3544),
                (13, 17, 107, -160, 4578), (-13, 7, 107, -160, 4434), (-13, 16, 107, -160, 4010)):
            with self.subTest(dx=dx, dy=dy, facing=facing, vx=vx):
                p = Probe(self.image, d=page, db=6)
                for slot, family in ((page, 3), (shot, 13), (owner, 6)):
                    p.put(slot, 1)
                    p.put(slot + 1, 2)
                    p.put(slot + 10, family)
                p.put(page + 62, owner, 2)
                for slot, x, y, hp, shape in ((page, 96 + dx, 96 + dy, 12, 0xD14D), (shot, 96, 96, 255, 0xB9EA)):
                    p.put(slot + 5, x, 2)
                    p.put(slot + 8, y, 2)
                    p.put(slot + 14, 0x81)
                    p.put(slot + 19, 2)
                    p.put(slot + 32, shape, 2)
                    p.put(slot + 39, hp)
                    p.put(slot + 40, 3)
                p.put(page + 16, facing)
                p.put(page + 17, facing ^ 64)
                p.put(shot + 2, 4)
                p.put(shot + 17, 38)
                p.put(shot + 26, vx & 65535, 2)
                p.put(shot + 59, 2)
                p.trace = trace = CameraTrace(p)
                p.run(0x04EB26, limit=3000)
                clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
                services = sum(sum(clocks[a:b]) for service in (trace.collisions, trace.display, trace.visibility)
                               for a, b, *_ in service.calls)
                self.assertEqual(work, sum(clocks) - services)
                self.assertEqual((4, 0, facing, 128, 6), (p.byte(page + 1), p.byte(page + 2),
                                                         p.byte(page + 17), p.byte(page + 39), p.byte(shot + 1)))
                self.assertEqual(2, trace.count(0x04CC5C))
                self.assertIn(0x02D58A, trace)
                self.assertNotIn(0x02D636, trace)
                self.assertNotIn(0x02D9C0, trace)
