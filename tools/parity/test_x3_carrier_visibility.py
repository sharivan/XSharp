"""B355. Distinguish submission, projection, tile fetch, opacity and display."""
import os
import unittest

import native_x3_carrier_visibility as show
from native_obj_order import Entry


def obj(slot, x=16, y=0, side=16, priority=2):
    return Entry(slot, x, y, 0, priority << 4, side)


class Synthetic(unittest.TestCase):
    def test_back_to_front_fetch_within_the_admitted_objects(self):
        row = [obj(k) for k in range(18)]
        self.assertEqual(show.cutoffs(row, 0), (18, 36, {0: 16}))
        row[-1] = obj(17, side=8)
        self.assertEqual(show.cutoffs(row, 0), (18, 35, {0: 24}))
        row[-2] = obj(16, side=8)
        self.assertEqual(show.cutoffs(row, 0), (18, 34, {}))

    def test_bounds_and_wrapping(self):
        row = [obj(0, -256, 255), obj(1, -8, 255), obj(2, -9, 255, 8), obj(3, 248, 255)]
        self.assertEqual(show.cutoffs(row, 0), (3, 4, {}))
        self.assertEqual(show.cutoffs(row, 15), (0, 0, {}))
        with self.assertRaises(ValueError):
            show.cutoffs([obj(k) for k in range(33)], 0)

    def test_main_background_priority_and_page_selection(self):
        data = bytearray(65536)
        data[0xA800:0xA802] = (0xEC01).to_bytes(2, "little")
        data[0x2000+32+2*6] = 1
        self.assertEqual(show.cell(data, 1, 0, 1), (False, 0))
        self.assertEqual(show.cell(data, 1, 256, 1), (True, 49))
        data[0xA000:0xA002] = data[0xA800:0xA802]
        self.assertEqual(show.foreground(data, 2359, 0, 0, obj(0), 194), ("BG1H", 49))
        self.assertEqual(show.foreground(data, 2359, 0, 0, obj(0, priority=3), 194), ("OBJ3", 194))

    def test_message_plane_enabled_one_display_after_the_mode_write(self):
        data = bytearray(65536)
        data[0x1000:0x1002] = (0x2001).to_bytes(2, "little")
        data[16+2] = 128
        self.assertEqual(show.foreground(data, 2417, 0, 0, obj(0), 194), ("OBJ2", 194))
        self.assertEqual(show.foreground(data, 2418, 0, 0, obj(0), 194), ("BG3H", 1))


@unittest.skipUnless(all(os.getenv(key) for key in ("XSHARP_TEST_X3_CARRIER_MAP",
                     "XSHARP_TEST_X3_AIRCRAFT", "XSHARP_TEST_ROM_X3")), "Requires private X3 cold starts")
class Original(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.proof = show.collect(os.environ["XSHARP_TEST_X3_AIRCRAFT"], os.environ["XSHARP_TEST_X3_CARRIER_MAP"],
                                 show.crash.asm.load_game("X3"))

    def test_opaque_inputs(self):
        total = self.proof.totals()
        self.assertEqual((total["submitted"], total["parts"], total["opaque"]), (468, 1905, 200278))
        self.assertEqual(sum(total[k] for k in ("self", "other", "older", "covered", "visible")), 200278)

    def test_no_debris_fetch_loss(self):
        self.assertEqual([row[:4] for row in self.proof.dropped],
                         [(2360, 150, 21, 36), (2360, 151, 21, 35), (2360, 152, 21, 35)])
        self.assertEqual([row[4][0][0] for row in self.proof.dropped], [22, 17, 17])

    def test_pairwise_visibility_and_real_backgrounds(self):
        self.assertEqual(self.proof.totals(), dict(submitted=468, parts=1905, clipped=25, opaque=200278,
                         visible=175782, other=13461, older=7778, covered=1866, self=1391,
                         masked=9, blank=5))
        self.assertEqual(self.proof.sources, dict(OBJ2=197245, BG1H=1866, OBJ3=1167))
        self.assertEqual(self.proof.examples["covered"], (2396, 240, 184, 48, 0x19B8, 48, 193, "BG1H", 119))
        self.assertEqual((self.proof.high, sum(map(len, self.proof.displayed.values()))), (91, 429))
        self.assertEqual((max(self.proof.displayed[0x18F8]), max(self.proof.displayed[0x1978])), (2428, 2428))

    def test_dropped_tiles_reveal_debris(self):
        self.assertEqual(self.proof.uncovered, [
            (2360, x, y, 22 if y == 150 else 17, 62 if y == 150 else 63, 0x1978)
            for y, xs in ((150, range(137, 141)), (151, (143,)), (152, (142, 143))) for x in xs])

    def test_ordered_fingerprint_and_report(self):
        self.assertEqual(self.proof.digest, "4df6b7d6d75b5871eacae7e803891f6e53ff9caef5176aaf644cef6924e63795")
        self.assertEqual(show.DOC.read_text(encoding="utf-8"), show.render(self.proof))


if __name__ == "__main__":
    unittest.main()
