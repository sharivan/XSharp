"""B39/B45. Distinguish grip, hold, local phase six and actual release into fall."""
from copy import deepcopy
import json
import os
import re
import unittest

import native_x2_mecha_phase as arm


class Transfer(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads(arm.DATA.read_bytes())

    def test_four_tracking_offsets_and_two_neutral_captures(self):
        self.assertEqual([r["transitions"] for r in self.data["rows"]],
                         [[4, 91], [4, 97], [19, 91], [19, 127], [27, 133], [27, 99], [], [], [], []])
        self.assertEqual([r["controls"][0]["transitions"] for r in self.data["rows"]],
                         [[4, 92], [4, 98], [20, 92], [20, 128], [28, 134], [28, 100], [], [], [], []])
        self.assertEqual(arm.counts(self.data, 1), [0] * len(arm.NAMES))
        self.assertEqual([arm.counts(self.data, n)[0] for n in range(3)], [550, 0, 511])

    def test_report_and_delayed_fall(self):
        self.assertEqual(arm.PAGE.read_text(encoding="utf-8"), arm.render(self.data))
        data = deepcopy(self.data)
        data["rows"][0]["events"][3][1] -= 1
        with self.assertRaisesRegex(ValueError, "release"):
            arm.verify(data)

    def test_changed_measured_pose_or_absent_counter(self):
        data = deepcopy(self.data)
        data["rows"][0]["controls"][1]["digest"] = "f" * 64
        with self.assertRaisesRegex(ValueError, "diagnostic"):
            arm.verify(data)
        data = deepcopy(self.data)
        data["rows"][0]["controls"][0]["mismatches"].pop()
        with self.assertRaisesRegex(ValueError, "Column"):
            arm.verify(data)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Approved X2 image required")
class Original(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = arm.asm.load_game("X2")
        cls.data = json.loads(arm.DATA.read_bytes())
        cls.cases = arm.native_cases(cls.image)

    def test_clock_and_ownership(self):
        arm.verify(self.data, self.cases)
        rows, events = self.cases[38, 1]
        at = lambda age: rows[age - 2]
        self.assertEqual(events, [["latch", 19], ["hold", 20], ["clear", 126], ["fall", 127]])
        self.assertEqual(at(2).timers, (3, 4, 5, 6, 7))
        self.assertEqual(at(6).angles, (32, 31, 32, 32, 32))
        self.assertEqual((at(8).angle, at(8).tip), (28, (7, 85)))
        self.assertEqual(at(19).tip, (30, 78))
        self.assertEqual([at(i).hold for i in range(20, 71)], list(range(50, -1, -1)))
        self.assertTrue(at(126).owner)
        self.assertFalse(at(127).owner)

    def test_register_widths_and_decoded_sites(self):
        entries = re.findall(r"^\| `(\w\w):(\w{4})` \| `(\w{6})` \| (\d+)/(\d+) \| `([^`]+)`",
                             arm.PAGE.read_text(encoding="utf-8"), re.MULTILINE)
        self.assertEqual(len(entries), 10)
        for bank, addr, file, m, x, expected in entries:
            pc = int(bank + addr, 16)
            self.assertEqual(arm.asm.offset(pc), int(file, 16))
            op = arm.asm.decode(self.image, pc, int(m), int(x))
            self.assertEqual(op.mnemonic + " " + op.operand, expected)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_MECHA_ASSEMBLIES"), "Needs pinned .NET build")
    def test_three_compiled_clocks(self):
        arm.same_source()
        controls = arm.compiled(os.environ["XSHARP_TEST_MECHA_ASSEMBLIES"])
        base = controls[38, 1, 0]
        self.assertEqual((base[4].angles, base[6].tip, base[17].tip),
                         ((31, 32, 32, 32, 32), (6, 86), (29, 78)))
        self.assertEqual(arm.receipt(self.cases, controls), self.data)
