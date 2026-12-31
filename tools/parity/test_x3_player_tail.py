"""Read $04:8059 through the player RTL independently of the ordinary transfer service."""
import os
import unittest

from native_probe import Probe
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class PlayerTailChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def visit(self, *, action=4, inhibit=0, prior=10, pose=0x8A, water=0, bubble=0,
              slope=0, floor=0, force=0, return_pc=0xD98F):
        p = Probe(self.image, d=0x9D8, db=6, s=0x130)
        p.put(0x133, 0x36)
        p.put(0x134, return_pc-1, 2)
        p.put(0x1F40, water, 2)
        p.put(0xCD3, force)
        for j, value in ((2, action), (0x11, 0xF3), (0x17, pose), (0x19, 8), (0x2C, 2), (0x65, 5),
                         (0x69, 8), (0x6E, inhibit), (0x70, bubble), (0x7E, 0xAC), (0xA2, 0x40),
                         (0xA4, prior), (0xB3, 0x45)):
            p.put(p.d+j, value)
        for j, value in ((0x31, 0xCE45), (0x9C, 0x8495), (0x9E, 0x1234), (0xA7, slope), (0xB4, floor)):
            p.put(p.d+j, value, 2)
        p.trace = trace = CameraTrace(p)
        # The isolated stack starts after PHD. Include the trailing RTL in
        # the timing without asking Probe to unwind an unmatched PLD/PLP.
        p.run(0x048059, stop=(0x0480BE,))
        p.executed[p.pc, p.p & 0x30] = asm.decode(p.image, p.pc, p.m, p.ix)
        trace.append(p.pc)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [return_pc])]
        return trace, clocks, trace.services(clocks, [(0, len(trace))], [])

    def test_733_charges_only_the_caller_and_predicts_its_final_fields(self):
        trace, clocks, row = self.visit(prior=9)
        self.assertEqual((5900, 2544), (row["Measured"], row["Display"]["Other"]))
        self.assertEqual(2074, sum(clocks[:trace.index(0x048090)]))
        self.assertEqual(470, sum(clocks[trace.index(0x0480A2):]))
        self.assertEqual(0, row["Tail"]["Other"])
        self.assertEqual(row["Tail"]["After"], dict(Flags11=0x4B, Flags7E=0xA4, SavedPose=10, SavedTable=0x45,
                                                    Copy66=5, Gate19=0, Contact2C=0, Held9C=0, Pressed9E=0))
        self.assertEqual(10, row["Tail"]["Entry"]["Pose"])
        # No request when the low seven bits agree. The caller still masks bit seven.
        _, _, unchanged = self.visit()
        self.assertEqual(2718, unchanged["Measured"])
        self.assertEqual(0x8A, unchanged["Tail"]["Entry"]["Pose"])
        self.assertEqual(row["Tail"]["After"], unchanged["Tail"]["After"])

    def test_inhibit_precedes_all_three_action_exits(self):
        for inhibit in (0, 1):
            for action in range(256):
                _, _, row = self.visit(action=action, inhibit=inhibit)
                prefix = 666 if inhibit else {0x6E: 728, 0x70: 760, 0x72: 792}.get(action, 2074)
                self.assertEqual(prefix+470, row["Display"]["Other"], (action, inhibit))
                self.assertEqual(0, row["Tail"]["Other"], (action, inhibit))

    def test_other_services_and_partial_returns_are_kept_in_the_remainder(self):
        for options in (dict(water=1), dict(bubble=1), dict(slope=10), dict(floor=32),
                        dict(force=64), dict(return_pc=0xD990)):
            with self.subTest(**options):
                self.assertNotIn("Tail", self.visit(**options)[2])
        trace, clocks, _ = self.visit(prior=9)
        for begin, end in ((1, len(trace)), (0, len(trace)-1)):
            self.assertNotIn("Tail", trace.services(clocks, [(begin, end)], []))
