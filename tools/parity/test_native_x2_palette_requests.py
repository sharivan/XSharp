"""X2 stage 08 sunset and late scene palette publication in the relocated NMI service."""
from collections import Counter
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from audit_research_symbols import evidence_ranges, verify
import native_x2_palette_requests as palette


def recorded():
    return json.loads((palette.DEST / "x2.json").read_text(encoding="utf-8"))


class PaletteRecords(unittest.TestCase):
    def test_named_sources_and_combined_uploads(self):
        data = recorded()
        palette.asm.verify(palette.documents(data), palette.DEST, False)
        self.assertEqual((data["distinctBytes"], len(data["ranges"])), (1728, 47))
        self.assertEqual(Counter(row["length"] for row in data["ranges"]), {64: 11, 32: 28, 16: 8})
        self.assertEqual([row["firstFrame"] for row in data["sunsetMarkers"]], [0, 0, 0, 0, 4])
        self.assertEqual([row["visit"] for row in data["sunset"]], [4801+1201*i for i in range(11)])
        self.assertEqual(data["late"], [4801+1201*i for i in range(7)])
        self.assertEqual(data["paused"], [4805+1201*i for i in range(11)])
        self.assertEqual(data["terminal"], {"early": [18012, 18013], "late": [13208, 13209],
                                           "paused": [18016, 18017]})
        self.assertEqual(data["combinedUploads"], [2+79*i for i in range(8)])
        self.assertEqual(len(data["singleUploads"]), 27)
        for t in data["combinedUploads"]:
            self.assertEqual([(r["role"], r["dest"], r["before"], r["after"])
                              for r in data["scene"] if r["visit"] == t],
                             [(8, "00:0380", 0, 1), (10, "00:0342", 1, 1)])
        self.assertEqual([r["frame"] for r in data["scene"] if r["group"] == 3 and r["role"] == 8],
                         [0, 1, 2, 3, 2, 1, 0, 0, 1, 2, 3])

    def test_only_the_distinct_sources_can_give_coverage(self):
        doc = recorded()
        origin = "docs/parity/native-x2-palette-requests/x2.json"
        expected = [("X2", row["address"], row["length"], row["sha256"]) for row in doc["ranges"]]
        self.assertEqual(list(evidence_ranges(doc, origin)), expected)
        self.assertEqual(list(evidence_ranges(dict(doc, ranges=[]), origin)), [])
        self.assertEqual(list(evidence_ranges(dict(doc, romSha1="0"*40), origin)), [])


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 cartridge")
class PaletteCPU(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = palette.asm.load_game("X2")

    def test_five_markers_two_first_frames_and_two_late_writers(self):
        actual = palette.collect(self.image)
        self.assertEqual(recorded(), actual)
        physical = set()
        for row in actual["ranges"]:
            interval = verify(self.image, row["address"], row["length"], row["sha256"], self.id())
            self.assertEqual(interval.start, int(row["fileOffset"], 16))
            physical.update(interval)
        self.assertEqual(physical, set(range(0x2EC18, 0x2EED8)) | set(range(0x2F7E2, 0x2FA62))
                         | set(range(0x2FDB8, 0x2FF38)))

    def test_request_wrap_and_priority_at_the_real_consumer(self):
        p = palette.Observer(self.image)
        palette.start(p, palette.markers(self.image)[0][1])
        p.put(palette.SUN+4, 0, 2)
        for first, second, expected in [(0, 1, [(34, 0x300, 512, 0)]),
                                         (255, 1, [(34, 0x420, 96, 144)]), (255, 0, [])]:
            q = deepcopy(p)
            q.put(0xA1, first)
            q.put(0xA2, second)
            q.visit(palette.SUN, 0x80F8D0, 0x04DE08)
            self.assertIn(0x04DE1A, q.trace)
            self.assertEqual(q.byte(0xA1), (first+1) & 255)
            q.receipt(0x05EC18, 0x3A0, 64)
            self.assertEqual(q.upload(), (((first+1) & 255, second), expected))

    def test_wrong_order_or_modified_staging_is_rejected(self):
        p = palette.Observer(self.image)
        palette.start(p, palette.markers(self.image)[-1][1])
        p.put(palette.SUN+4, 0, 2)
        p.visit(palette.SUN, 0x80F8D0, 0x04DE08)
        with self.assertRaisesRegex(ValueError, "order"):
            p.receipt(0x05ED18, 0x3A0, 64, True)
        p.put(0x3DF, p.byte(0x3DF) ^ 1)
        with self.assertRaisesRegex(ValueError, "Staged bytes"):
            p.receipt(0x05ED18, 0x3A0, 64)
        with self.assertRaisesRegex(ValueError, "approved"):
            palette.Observer(self.image[:-1])


if __name__ == "__main__":
    unittest.main()
