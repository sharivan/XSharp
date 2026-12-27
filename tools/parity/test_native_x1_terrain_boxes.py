"""Check terrain operand receipts, pointer lifetime and the coverage boundaries."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_x1_terrain_boxes as terrain
from audit_research_symbols import evidence_ranges, verify
from native_probe import M, X, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class TerrainLifetime(unittest.TestCase):
    def test_aliases_and_fresh_stores_on_the_same_value(self):
        p = Probe(asm.load_game("X1"), db=0x86)

        def install():
            p.d = 0x1428
            p.p &= ~M
            p.run(0x828EA7, stop=(0x828EAC,))
            self.assertEqual(p.word(0x1448), 0xC141)

        def read():
            p.d = 0
            p.p = (p.p | M) & ~X
            p.x = 0x1428
            p.run(0x84925B, stop=(0x849272,))
            self.assertEqual(p.y, 0xC141)

        install()
        read()
        p.put(0x7E1448, 0x41)
        read()
        install()
        p.put(0x801449, 0xC1)
        read()
        install()
        p.put(0x7E144A, 0)
        read()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class TerrainReceipts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.expected = json.loads((terrain.DEST / "x1.json").read_text(encoding="utf-8"))

    def test_distinct_ranges_require_measured_reads_and_the_approved_revision(self):
        data = terrain.recorded(self.image)
        self.assertEqual(data, self.expected)
        asm.verify(terrain.documents(data), terrain.DEST, False)
        self.assertEqual((data["tests"], data["descriptorCount"], data["distinctBytes"]), (6, 9, 42))
        self.assertEqual(len(data["controls"]), 1)
        self.assertEqual(data["witnesses"][data["controls"][0]]["at"], "86A552")
        origin = "docs/parity/native-x1-terrain-boxes/x1.json"
        expected = [("X1", r["address"], r["length"], r["sha256"]) for r in data["ranges"]]
        self.assertEqual(list(evidence_ranges(data, origin)), expected)
        self.assertEqual(list(evidence_ranges(dict(data, romSha1="0"*40), origin)), [])
        physical = {k for _, a, n, digest in expected for k in verify(self.image, a, n, digest, origin)}
        self.assertEqual(len(physical), 42)
        for item in data["boxes"]:
            base = asm.offset(int(item["base"], 16))
            self.assertNotIn(base+4, physical)
            self.assertEqual([k for k in range(10) if base+k in physical], item["fields"])
        partial = {b["base"] for b in data["boxes"] if 9 not in b["fields"]}
        self.assertEqual(partial, {"86CC18", "86CFB8", "86DA27"})
        self.assertEqual([b["side"] for b in data["boxes"] if b["base"] == "86CFD1"], [[37, 36, 36]])

    def test_identical_low_or_high_replacement_discards_the_witness(self):
        case = __name__ + ".TerrainLifetime.test_aliases_and_fresh_stores_on_the_same_value"
        rows = terrain.TerrainReads(self.image).execute([case])
        self.assertEqual([r["origin"] for r in rows], ["immediate", "input"])
        for row in rows:
            self.assertEqual(row["reads"], {"84925D": 2, "849261": 2, "849266": 2})
        self.assertEqual((rows[0]["source"], rows[0]["store"]), ("828EA7", "828EAA"))
        self.assertIsNone(rows[1]["store"])
        # Only center probes ran, so even the eligible record skips +7 and +9.
        spans = terrain._spans(self.image, 0xC141, rows[0], terrain._instructions(self.image))
        self.assertEqual([(s["address"], s["length"]) for s in spans], [("86:C146", 2), ("86:C149", 1)])

    def test_reject_corrupt_sources_and_partial_probes(self):
        data = self.expected["witnesses"]
        with self.assertRaisesRegex(ValueError, "revision"):
            terrain.report(b"other", data)
        for bad in (dict(at="86CC19"), dict(store="82B92E"), dict(source="82B929"),
                    dict(origin="input"), dict(slot="0E69"), dict(reads={"84925D": 1}),
                    dict(reads={"84925D": True}), dict(reads={"8492BB": 1, "8492D5": 1}),
                    dict(reads={"849215": 1, "849220": 1})):
            rows = deepcopy(data)
            rows[0].update(bad)
            with self.subTest(change=bad), self.assertRaises(ValueError):
                terrain.report(self.image, rows)
        with self.assertRaisesRegex(ValueError, "Duplicate"):
            terrain.report(self.image, data + data[:1])


if __name__ == "__main__":
    unittest.main()
