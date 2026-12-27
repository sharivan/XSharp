"""X3 stage 01 contact, terrain, child observations and four physical intervals."""
from collections import Counter
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import audit_research_symbols as audit
import native_column_contacts as c


def recorded():
    return json.loads((c.DEST/"observed.json").read_bytes())


class ColumnEvidence(unittest.TestCase):
    def test_only_four_disjoint_intervals_have_receipts(self):
        result = recorded()
        self.assertEqual([(g, a, n) for g, a, n, _ in audit.evidence_ranges(result, "columns")],
                         [("X3", addr, 4) for addr in ("06:CC78", "06:CC7D", "06:CC82", "06:CC8C")])
        self.assertEqual([row["fileOffset"] for row in result["ranges"]],
                         ["034C78", "034C7D", "034C82", "034C8C"])
        c.asm.verify(c.documents(result), c.DEST)

    def test_refuse_a_shifted_boundary_or_an_earlier_retirement(self):
        for key in ("hangerter", "fall", "reset", "requests"):
            data = recorded()
            if key == "hangerter":
                data[key]["center"][2][3] = 4
            elif key == "fall":
                data["edges"][key][-1][2] = 5
            elif key == "reset":
                data["columns"]["108"]["reset"][1][2] = 0
            else:
                data["columns"]["110"][key].pop()
            with self.subTest(field=key), self.assertRaises(ValueError):
                c.validate(data)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class ColumnContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = c.asm.load_game("X3")
        cls.inputs = c.prepare(cls.image)
        cls.expected = recorded()

    def test_ordinary_hangerter_uses_previous_submission_and_deferred_release(self):
        seen = Counter()
        key, cases = c.hanger(self.inputs, None, seen)
        self.assertEqual(key, 0)
        self.assertEqual(cases, self.expected["hangerter"])
        self.assertEqual([k for k, rows in cases.items() if rows[-1][3]],
                         ["center", "right", "left", "top", "bottom", "corner"])
        self.assertEqual(seen[0x04CF3D, 0x06E55D], 12)
        for prior, saved in zip((0, 2, 5, 11), (41, 45, 43, 43)):
            self.assertEqual(c.hanger(self.inputs, prior, seen, ("center",)), (saved, {"center": cases["center"]}))
        self.assertEqual(seen[0x04CF3D, 0x06E55D], 20)

    def test_mask_reentry_and_changed_pellet_edges(self):
        seen = Counter()
        self.assertEqual(c.markers(self.inputs, seen), self.expected["markers"])
        edges = c.edge_probes(self.inputs, seen)
        self.assertEqual(edges, self.expected["edges"])
        self.assertEqual(seen[0x04CF3D, 0x06E511], 18)
        for role in edges:
            self.assertEqual(Counter(row[2] for row in edges[role]), {5: 9, 8: 12})

    def test_five_placements_and_reader_completeness(self):
        result = c.collect(self.image)
        self.assertEqual(result, self.expected)
        self.assertEqual(result["columns"]["110"]["shake"], [[81, 2215, 0, 4], [187, 2215, 0, 4]])
        self.assertEqual(result["columns"]["112"]["reset"], [[88, 2020, 0, 60], [194, 2020, 0, 60]])
        self.assertEqual(result["columns"]["108"]["shake"], [])
        self.assertEqual(result["columns"]["108"]["reset"], [[89, 2020, 64, 60], [196, 2020, 128, 60]])
        reads = Counter({(int(pc.replace(":", ""), 16), int(a.replace(":", ""), 16)): n
                         for pc, a, n in result["accessCounts"]})
        for missing in ((0x04CCCE, 0x06CC79), (0x04C1C3, 0x06CC7F)):
            short = deepcopy(reads)
            del short[missing]
            with self.subTest(missing=missing), self.assertRaises(ValueError):
                c.ranges(self.image, short)


if __name__ == "__main__":
    unittest.main()
