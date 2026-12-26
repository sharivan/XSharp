"""Check the HG51B address space, private data ROM contract and device call trace."""
from copy import deepcopy
import json
import os
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

import native_cx4_geometry as geom
import native_cx4_programs as code
import native_cx4_segments as seg
import native_lookup as lookup


class InstructionFormat(unittest.TestCase):
    def test_word_pcs_do_not_count_bytes_or_wrap_at_page_boundaries(self):
        self.assertEqual([code.snes(i) for i in (0, 255, 256, 0x083B, 0x0AC4, 4095)],
                         [0x028000, 0x0281FE, 0x028200, 0x029076, 0x029588, 0x029FFE])
        for i in (-1, 4096):
            with self.assertRaises(ValueError):
                code.snes(i)
        self.assertEqual(code.location(0x0AC4), "0A:C4")

    def test_register_aliases_constants_and_branches(self):
        self.assertEqual(code.register(0x7C), code.register(0x6C))
        self.assertEqual(code.decode(0x5055).display(), "CMP A, K$FFFF00")
        self.assertEqual(code.decode(0x2601).display(), "SKIP Z=1")
        self.assertEqual(code.decode(0x2ACD).display(), "JSR P:$CD")
        self.assertFalse(code.decode(0x2851).far)
        self.assertEqual(code.decode(0x6751).args, "P, #$51")
        for invalid in (-1, 65536, 0x6007, 0x6B00):
            with self.assertRaises(ValueError):
                code.decode(invalid)

    def test_index_mirror_and_signed_fixed_point(self):
        self.assertEqual([seg.address(k) for k in (0, 3071, 3072, 4095, 4096)], [0, 3071, 2048, 3071, 0])
        self.assertEqual([seg.signed(x) for x in (0, 0x7FFFFF, 0x800000, 0xFFFFFF)], [0, 8388607, -8388608, -1])
        self.assertEqual(geom.rotation([], 32), (65535, 0))
        self.assertEqual(geom.rotation([], 96), (-65535, 0))
        self.assertEqual(geom.rotation([], 160), (65535, 0))
        self.assertEqual(geom.wrap(0x1000001), 1)

    def test_walk_is_inclusive_and_updates_two_planes_across_tile_edges(self):
        self.assertEqual(list(geom.path([], (7, 7), (8, 7), 0x8080)), [(0x30E, 0x0101), (0x31E, 0x8080)])
        self.assertEqual(list(geom.path([], (0, 8), (0, 7), 0x80)), [(0x3C0, 0x80), (0x30E, 0x80)])
        self.assertEqual(list(geom.path([], (95, 95), (95, 95), 0x8000)), [(0xBFE, 0x0100)])
        with self.assertRaisesRegex(ValueError, "left the internal"):
            list(geom.path([], (95, 95), (96, 95), 0))

    def test_private_rom_requires_exact_size_and_identity(self):
        with TemporaryDirectory() as root:
            path = Path(root)/"invalid"
            for n in (0, 3071, 3072, 3073):
                path.write_bytes(bytes(n))
                with self.assertRaisesRegex(ValueError, "pinned"):
                    seg.data_rom(path)

    def test_synthetic_stream_checks_order_and_big_endian_words(self):
        image = bytearray(32768)
        image[:10] = bytes.fromhex("800A 8010 01 FFFF 800A 02")
        image[10:16] = bytes.fromhex("0080 FF01 7FFF")
        bus, points, flags = seg.expected_reads(image, 0x008000, 2)
        self.assertEqual(flags, [0x80, 0x8000])
        self.assertEqual([x - 0x8000 for x in bus], [0, 1, *range(10, 16), 2, 3, *range(16, 22),
                                                   4, 5, 6, 7, 8, *range(10, 16), 9])
        self.assertEqual(points[0], (0x8002, (0x008000, 0xFF0100, 0x7FFF00)))
        self.assertEqual([v[0] for v in points], [0x8002, 0x8004, 0x8009])
        for off in (2, 0):
            image[off:off+2] = bytes((255, 255))
            with self.assertRaisesRegex(ValueError, "continuation"):
                seg.expected_reads(image, 0x008000, 2)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in seg.SETUP), "X2 and X3 USA required")
class CartridgePrograms(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: code.asm.load_game(g) for g in seg.SETUP}
        cls.receipts = json.loads((code.DEST/"commands.json").read_text(encoding="utf-8"))

    def test_listing_spans_and_revision_specific_banks(self):
        code.asm.verify(code.documents(self.images), code.DEST)
        self.assertEqual(code.differences(self.images), {0x083B: (0xBC28, 0xBC08), 0x0AC4: (0x6428, 0x6408)})
        for g, image in self.images.items():
            report = code.catalogue(g, image)
            self.assertEqual((report["words"], report["programBytes"], len(report["ranges"])), (3051, 6102, 15))
            self.assertEqual(sum(row["length"] for row in report["ranges"]), 6102)
            self.assertEqual(sum(row["unused"] for row in report["pages"]), 1045)

    def test_lookup_has_both_byte_roles_and_excludes_each_suffix(self):
        for g, image in self.images.items():
            path = code.DEST/(g.lower()+".json")
            for k, byte in enumerate(("low", "high")):
                row, = lookup.matching_spans(g, image, 0x11076+k, [path])
                info = row["context"]
                self.assertEqual((info["pc"], info["byte"]), ("08:3B", byte))
                self.assertEqual(info["mnemonic"], "OR A, #$28" if g == "X2" else "OR A, #$08")
            for p, n in enumerate(code.WORDS):
                offset = code.asm.offset(code.snes(p*256+n))
                self.assertFalse(lookup.matching_spans(g, image, offset, [path]))

    def test_boundary_changes_do_not_become_more_decoded_bytes(self):
        for pc, replacement in ((0x0801, 0xFFFF), (0x08FB, 0)):
            image = bytearray(self.images["X2"])
            off = code.asm.offset(code.snes(pc))
            image[off:off+2] = replacement.to_bytes(2, "little")
            with self.assertRaisesRegex(ValueError, "page boundary"):
                code.program(image)

    def test_host_starts_and_footprints_without_private_data_rom(self):
        code.asm.verify(seg.documents(self.images, self.receipts), code.DEST)
        for game, expected in (("X2", (5, 435, 114, 756, 6711)), ("X3", (11, 806, 538, 1074, 10474))):
            profiles = self.receipts[game]
            for data in profiles.values():
                t = data["totals"]
                self.assertEqual((len(data["rows"]), t["records"], t["continuations"], t["points"], t["romReads"]),
                                 expected)
                self.assertEqual(t["romReads"], 5*t["records"]+6*t["points"])
            self.assertEqual([len(profiles[k]["visits"]) for k in seg.PROFILES], [466, 500, 505])
            self.assertEqual([sum(all(a) for a in profiles[k]["branches"].values()) for k in seg.PROFILES],
                             [3, 14, 15])

    def test_altered_visit_counts_or_address_hash_are_rejected(self):
        for key in ("branches", "totals", "rows"):
            data = deepcopy(self.receipts)
            p = data["X2"]["host"]
            if key == "branches":
                p[key]["08:13"][0] += 1
            elif key == "totals":
                p[key]["instructions"] += 1
            else:
                p[key][0]["romReadSha256"] = "0"*64
            with self.assertRaises(ValueError):
                seg.validate(self.images, data)

    def test_budget_and_illegal_wait_do_not_silently_finish(self):
        d = seg.SegmentProbe(self.images["X2"], ())
        with self.assertRaisesRegex(ValueError, "budget"):
            d.run(0x0801, limit=2)
        with self.assertRaisesRegex(ValueError, "outstanding"):
            d.run(0x082C)
        with self.assertRaisesRegex(ValueError, "outside"):
            d.run(0x08FB)
        with self.assertRaisesRegex(ValueError, "caller"):
            d.run(0x08E8)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CX4"), "Private CX4 data ROM required")
    def test_all_requests_controls_and_neighbor_byte_variants(self):
        fw = seg.data_rom(os.environ["XSHARP_TEST_CX4"])
        actual = seg.trial(self.images, fw)
        self.assertEqual(actual, self.receipts)
        for g, profiles in actual.items():
            for tag in seg.PROFILES:
                self.assertEqual(max(r["stackDepth"] for r in profiles[tag]["rows"]), 2)


if __name__ == "__main__":
    unittest.main()
