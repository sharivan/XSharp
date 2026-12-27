"""X1 descriptor receipts and independent edge tests with injected pointer controls."""
from collections import Counter
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_x1_contact_boxes as boxes
from audit_research_symbols import evidence_ranges, verify
from native_probe import Probe, C, M, X


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class PointerControl(unittest.TestCase):
    def test_store_then_same_value_overwrite(self):
        p = Probe(asm.load_game("X1"), db=0x86, d=0x1228, m=16)
        # Real ordinary shot producer. The peer and both positions are fixture inputs.
        p.run(0x81A241, stop=(0x81A246,))
        self.assertEqual(p.word(0x1248), 0xBE1D)
        p.p = (p.p | M) & ~X
        p.x = 0x0BA8
        p.put(0x0BC8, 0xA552, 2)
        p.run(0x849C0E)
        self.assertTrue(p.p & C)
        p.put(0x7E1249, 0xBE)
        self.assertEqual(p.word(0x1248), 0xBE1D)
        p.run(0x849C0E)
        self.assertTrue(p.p & C)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class ContactBoxes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.expected = json.loads((boxes.DEST / "x1.json").read_text(encoding="utf-8"))

    def test_recorded_witnesses_rebuild_all_unique_intervals(self):
        data = boxes.recorded(self.image)
        self.assertEqual(data, self.expected)
        asm.verify(boxes.documents(data), boxes.DEST, False)
        self.assertEqual((data["tests"], data["producerCount"], data["descriptorCount"]), (23, 48, 48))
        self.assertEqual(Counter(w["origin"] for w in data["witnesses"]),
                         {"immediate": 56, "sum": 4, "branch": 1, "input": 28, "unresolved": 2})
        self.assertEqual(sum(b["calls"] for b in data["boxes"]), 986)
        self.assertEqual(sum(b["vertical"] for b in data["boxes"]), 280)
        self.assertEqual({b["at"] for b in data["boxes"] if not b["vertical"]},
                         {"86C03A", "86CB24", "86CE79", "86D643", "86D64D"})
        self.assertEqual(set(data["controls"]), {i for i, row in enumerate(data["witnesses"])
                                                if row["origin"] not in boxes.ELIGIBLE})
        evidenced = [i for b in data["boxes"] for i in b["witnesses"]]
        self.assertCountEqual(evidenced + data["controls"], range(len(data["witnesses"])))
        self.assertEqual({int(data["witnesses"][i]["store"], 16) for i in evidenced}, set(boxes.ORIGINS))
        physical = set()
        for b, region in zip(data["boxes"], data["ranges"], strict=True):
            self.assertEqual(region["address"].replace(":", ""), b["at"])
            start = int(region["fileOffset"], 16)
            self.assertEqual((start, region["length"]), (asm.offset(int(b["at"], 16)), 4))
            physical.update(range(start, start + 4))
        self.assertEqual((data["distinctBytes"], len(physical)), (192, 192))

    def test_audit_requires_the_recorded_revision_for_each_contact_span(self):
        data = boxes.recorded(self.image)
        origin = "docs/parity/native-x1-contact-boxes/x1.json"
        self.assertEqual(data["romSha1"], asm.REVISIONS["X1"])
        expected = [("X1", r["address"], r["length"], r["sha256"]) for r in data["ranges"]]
        self.assertEqual(list(evidence_ranges(data, origin)), expected)
        physical = {k for _, at, size, digest in expected for k in verify(self.image, at, size, digest, origin)}
        self.assertEqual(len(physical), data["distinctBytes"])
        # A game name at the root is insufficient for the byte ledger.
        omitted = dict(data)
        del omitted["romSha1"]
        self.assertEqual(list(evidence_ranges(omitted, origin)), [])
        self.assertEqual(list(evidence_ranges(dict(data, romSha1="0"*40), origin)), [])
        with self.assertRaisesRegex(ValueError, "revision"):
            boxes.report(b"unrecognized", data["witnesses"])

    def test_excluded_and_corrupt_receipts_cannot_expand_coverage(self):
        for origin, change in (
            ("input", dict(store="81A244")), ("immediate", dict(slot="1229")),
            ("branch", dict(at="86D89B")), ("sum", dict(origin="immediate")),
            ("immediate", dict(source="81A240")), ("immediate", dict(index="A")),
            ("immediate", dict(reads={})),
        ):
            rows = deepcopy(self.expected["witnesses"])
            row = next(r for r in rows if r["origin"] == origin)
            row.update(change)
            with self.subTest(origin=origin, change=change), self.assertRaises(ValueError):
                boxes.report(self.image, rows)

    def test_same_value_high_byte_write_through_wram_mirror_invalidates_store(self):
        name = f"{__name__}.PointerControl.test_store_then_same_value_overwrite"
        rows = boxes.ContactReceipts(self.image).execute([name])
        self.assertCountEqual([(row["at"], row["origin"], row["source"], row["store"], boxes._counts(row))
                               for row in rows],
                              [("86BE1D", "immediate", "81A241", "81A244", (1, 1)),
                               ("86BE1D", "input", None, None, (1, 1)),
                               ("86A552", "input", None, None, (2, 2))])

    def test_injected_rectangles_against_both_faces_and_edges_of_standing_player(self):
        self.assertEqual(asm.read(self.image, 0x86A552, 4), bytes((0, 255, 6, 14)))
        for b in self.expected["boxes"]:
            w, h = b["halfWidth"] + 6, b["halfHeight"] + 14
            for face in (0, 64):
                p = Probe(self.image, db=0x86, d=0x1628, ix=16, x=0x0BA8)
                p.put(p.d + 5, 256, 2)
                p.put(p.d + 8, 256, 2)
                p.put(p.d + 17, face)
                p.put(p.d + 32, int(b["at"][2:], 16), 2)
                p.put(0x0BC8, 0xA552, 2)
                cx = 256 + (-b["x"] if face else b["x"])
                cy = 256 + b["y"] + 1
                for sign in (-1, 1):
                    for dx, dy in [(sign * w, 0), (sign * (w + 1), 0), (0, sign * h), (0, sign * (h + 1))]:
                        with self.subTest(at=b["at"], face=face, dx=dx, dy=dy):
                            p.put(0x0BAD, cx + dx, 2)
                            p.put(0x0BB0, cy + dy, 2)
                            p.run(0x849C0E)
                            self.assertEqual(bool(p.p & C), abs(dx) <= w and abs(dy) <= h)
                            self.assertEqual(0x849CCE in p.trace, abs(dx) <= w)
                            self.assertEqual((p.d, p.x, p.m, p.ix), (0x1628, 0x0BA8, 8, 16))
                            if p.p & C:
                                self.assertEqual(p.word(0 if dx else 2), sign & 0xFFFF)


if __name__ == "__main__":
    unittest.main()
