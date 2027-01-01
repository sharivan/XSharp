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
        self.assertEqual(0 if phase else 1 if rotor else 4, p.byte(page + 2))
        return clocks, slots

    def test_fragments_precede_the_explosion_even_when_slots_run_out(self):
        for used, rotor_work, body_work in ((0, 5772, 9856), (10, 10992, 18556), (16, 14124, 23776),
                                             (36, 24564, 40646), (37, 25086, 40450), (38, 25078, 40080),
                                             (39, 24534, 39536), (40, 23816, 38818)):
            for rotor, work in ((True, rotor_work), (False, body_work)):
                with self.subTest(used=used, rotor=rotor):
                    pieces = [(0x2B, i) for i in ((8, 9) if rotor else (8, 8, 9, 9))]
                    self.assertEqual((work, (pieces + [(2, 5)])[:40-used]), self.run_break(rotor, used, 20))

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
