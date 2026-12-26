"""Check pointer wrapping, descriptor endings and shared pose data accounting."""
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import audit_research_symbols as audit
import native_lookup
import native_pose_programs as pose


class Structure(unittest.TestCase):
    def test_backward_sum_uses_the_same_bank_and_no_sign_extension(self):
        data = bytes(8)+pack("<HHH", 6, 0xFFFA, 6)+bytes(1)
        targets, start = pose.directory(data, 0x808008)
        self.assertEqual((targets, start), ([0x80800E, 0x808002, 0x80800E], 0x80800E))

    def test_empty_self_odd_unmapped_and_overextended_tables_are_rejected(self):
        for table in (b"", bytes(2), pack("<HH", 3, 4), pack("<H", 0x8000),
                      pack("<H", 258)*129, pack("<HH", 4, 2)):
            with self.subTest(data=len(table)), self.assertRaises(ValueError):
                pose.directory(table, 0x008000)

    def test_empty_and_nonempty_paths_have_different_terminators(self):
        self.assertEqual(pose.descriptors(bytes(1), 0x808000, 5), ([], 0x808001))
        for stride in (5, 6):
            first = bytes([2, 0, 0, 127]) + (b"" if stride == 5 else b"\x05") + b"\x60"
            last = first[:-1] + b"\xE1"
            rows, end = pose.descriptors(first+last, 0x808000, stride)
            self.assertEqual(end, 0x808000+2*stride)
            self.assertEqual([row["role"] for row in rows], ["staging"]*2)
            self.assertEqual([row["size"] for row in rows], [32, 32])
            self.assertEqual(rows[1]["destinationWord"], "6100" if stride == 5 else "6105")
            for data in (first, first+bytes(stride), first*32, last[:-1]):
                with self.assertRaises(ValueError):
                    pose.descriptors(data, 0x808000, stride)

    def test_unknown_low_half_and_crossing_rom_requests_never_claim_payload(self):
        low = bytes([2, 0, 0, 47, 0, 0xE0])
        rows, _ = pose.descriptors(low, 0x008000, 6)
        self.assertEqual(rows[0]["role"], "low half")
        with self.assertRaises(ValueError):
            pose.descriptors(bytes([2, 255, 255, 0, 0, 0xE0])+bytes(65536), 0x008000, 6)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in pose.PROFILES),
                     "Requires all three USA images")
class Inventory(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: pose.asm.load_game(g) for g in pose.PROFILES}
        cls.reports = {g: pose.catalogue(g, image) for g, image in cls.images.items()}

    def test_reproducibility_and_disjoint_receipts(self):
        pose.asm.verify(pose.documents(self.reports), pose.DEST)
        for g, expected in {"X1": (36, 20, 719, 232, 420, 1, 3563, 75840),
                            "X2": (47, 27, 762, 285, 499, 1, 4552, 148512),
                            "X3": (42, 27, 1314, 461, 937, 8, 8286, 297568)}.items():
            d = self.reports[g]
            self.assertEqual((len(d["tables"]), d["initialized"], d["slots"], len(d["lists"]),
                              d["descriptors"], len(d["wrapped"]), d["controlBytes"], d["opaqueBytes"]),
                             expected)
            offsets = set()
            for game, label, length, digest in audit.evidence_ranges(d, g):
                self.assertEqual(game, g)
                addr = pose.snes(label) if isinstance(label, str) else label
                audit.verify(self.images[g], addr, length, digest, g)
                pos = pose.asm.offset(addr)
                offsets.update(range(pos, pos+length))
            self.assertEqual(len(offsets), d["controlBytes"]+d["opaqueBytes"])

    def test_physical_lookup_shared_targets_and_source_context(self):
        d, image = self.reports["X3"], self.images["X3"]
        paths = [pose.DEST/"x3.json"]

        def find(bus):
            item, = native_lookup.matching_spans("X3", image, pose.asm.offset(bus), paths)
            return item["context"]

        pointer = find(0x05D382)
        self.assertEqual(pointer, dict(role="relative pointer", table="05:D334", pose="27",
                                       byte=0, target="05:CF0E"))
        shared, = find(0x05CF0E)["lists"]
        self.assertEqual({t["table"] for t in shared["users"]}, {"05:D334", "05:CE45"})
        payload = pose.snes(d["lists"]["05:CF0E"][0]["source"])
        self.assertIn("05:CF0E", {m["start"] for m in find(payload)["lists"]})
        for addr in (0x05D5ED, 0x05E739, 0x05F127, 0x05F2E0, 0x05F64E):
            self.assertFalse(native_lookup.matching_spans("X3", image, pose.asm.offset(addr), paths))

    def test_sea_canthller_source_documents_the_actual_weight_row(self):
        path = pose.asm.ROOT/"docs/enemies/native/sea-canthller-source.json"
        report = pose.asm.read_note(path)
        fields = {r["address"]: r for r in report["spans"]}
        self.assertEqual(fields["06B0BE"]["length"], 5)
        audit.verify(self.images["X2"], 0x06B0BE, 5, fields["06B0BE"]["sha256"], str(path))
        self.assertEqual(sum(pose.asm.read(self.images["X2"], 0x06B0BE, 5)), 256)
        self.assertIn("weapon-energy", fields["07DC0B"]["purpose"])


if __name__ == "__main__":
    unittest.main()
