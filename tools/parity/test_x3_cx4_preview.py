"""X3 preview paths with the original CPU wrapper and the two HG51B math commands."""
import os
import unittest

import native_cx4_preview as preview
from native_cx4_bridge import SynchronousMath


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "X3 USA image required")
class PreviewFlight(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = preview.asm.load_game("X3")

    def test_all_rows_submit_zero_or_two_math_commands(self):
        for i in range(10):
            p, math = preview.launch(self.image, i, (0xBE, 0xEF))
            self.assertEqual((p.byte(0xD9C), p.byte(0xD9F)), (0xBE, 0xEF))
            if i in (2, 7):
                self.assertEqual(math.calls, [])
                self.assertEqual(p.byte(0xD99), 2)
                continue
            self.assertEqual([c.pc for c in math.calls], [0x15, 0x0D])
            self.assertEqual(p.trace.count(0x7E26A3), 2)
            self.assertEqual([b for a, b in p.writes if a & 65535 == 0x7F4F], [0x15, 0x0D])
            d, v = math.calls
            self.assertEqual(v.args, (d.args[0], -d.args[1] & 65535, d.result[0]*6))
            self.assertEqual((p.byte(0xD99), p.byte(0xDD6)), (4, 6))
            self.assertEqual((p.word(0xDB2), p.word(0xDB4)), (v.result[3] & 65535, v.result[4] & 65535))

    def test_fraction_is_retained_across_two_submissions_and_both_snaps(self):
        a, b = preview.sequence(self.image, [1, 4])
        x, y = preview.sequence(self.image, [0, 4])
        self.assertEqual((a["launch"], a["arrival"], b["launch"], b["arrival"]), (16, 64, 66, 114))
        self.assertEqual((x["arrival"], y["launch"], y["arrival"]), (64, 66, 115))
        self.assertEqual(b["startFraction"], [64, 96])
        self.assertEqual(y["startFraction"], [0, 0])
        self.assertEqual((b["endFraction"], y["endFraction"]), ([64, 32], [0, 32]))
        self.assertEqual(y["previous"][3], 111*256+192)
        self.assertEqual((b["final"][1], b["final"][4:6]), (6, [0x1002, 6]))

    def test_vertical_thresholds_are_asymmetric_and_x_fraction_is_not_cleared(self):
        for row, threshold, times in ((1, 160, (48, 49)), (3, 224, (48, 49)),
                                      (4, 64, (49, 48)), (9, 96, (49, 48))):
            for xf in (0, 255):
                flights = [preview.trajectory(self.image, row, (xf, y)) for y in (threshold-1, threshold)]
                self.assertEqual(tuple(r["visit"] for r in flights), times)
                for r in flights:
                    self.assertEqual(r["retained"][0], (xf+(r["visit"]-6)*r["vx"]) % 256)

    def test_different_map_motion_does_not_manufacture_a_math_request(self):
        p = preview.cpu("X3", self.image, 0x1E58)
        p.put(0x1EC1, 1)
        p.put(0xD99, 4)
        p.put(0xDD6, 3)
        p.put(0xDD7, 2)
        with SynchronousMath(self.image, preview.SquareRoot()).attach(p) as math:
            p.run(0x03822D)
            self.assertEqual(math.calls, [])
            self.assertEqual((p.byte(0xD99), p.byte(0xDD6), p.byte(0xDD7)), (2, 3, 2))
        self.assertNotIn("_write", vars(p))

    def test_unsupported_requests_and_partial_writes_are_rejected(self):
        p = preview.cpu("X3", self.image, preview.D)
        bridge = SynchronousMath(self.image, preview.SquareRoot())
        with self.assertRaisesRegex(ValueError, "page or command"):
            with bridge.attach(p):
                p._write(0x067F4F, 0x15, 8)
        self.assertNotIn("_write", vars(p))
        with bridge.attach(p):
            p._write(0x067F4D, 2, 16)
            p._write(0x067F80, 0x1234, 16)
            with self.assertRaisesRegex(ValueError, "argument"):
                p._write(0x067F4F, 0x15, 8)
        with self.assertRaisesRegex(ValueError, "data ROM"):
            preview.SquareRoot()[0x200]
        with self.assertRaisesRegex(ValueError, "distinct"):
            preview.sequence(self.image, [1, 1])


if __name__ == "__main__":
    unittest.main()
