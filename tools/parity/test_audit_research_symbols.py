from hashlib import sha1, sha256
import os
from pathlib import Path
import unittest
from unittest.mock import patch

from audit_research_symbols import ROOT, REVISIONS, audit, evidence_ranges, span_game, verify


class ResearchRanges(unittest.TestCase):
    def test_xsharp_only_audit_never_reads_studio_and_weights_images_by_size(self):
        # Identical file positions in separate games count separately.
        images = {"X1": b"abcdef", "X2": b"abcdef0000", "X3": b"abcde"}
        revisions = {g: sha1(b).hexdigest() for g, b in images.items()}
        receipt = {"spans": [
            {"game": "X1", "address": "808000", "bytes": "616263"},
            {"game": "X1", "address": "008002", "bytes": "6364"},
            {"game": "X2", "address": "808000", "bytes": "61"},
        ]}
        with patch.dict(REVISIONS, revisions, clear=True), \
                patch("audit_research_symbols.subprocess.check_output", return_value=b"docs/one.json\0"), \
                patch("audit_research_symbols.read_json", return_value=receipt) as read:
            result = audit(None, images)
        read.assert_called_once_with(ROOT / "docs/one.json")
        self.assertEqual(4, result["X1"]["xsharp_bytes"])
        self.assertEqual(66.667, result["X1"]["xsharp_percent"])
        self.assertEqual(10, result["X2"]["xsharp_percent"])
        self.assertEqual(0, result["X3"]["xsharp_percent"])
        self.assertEqual(dict(rom_bytes=21, xsharp_files=1, xsharp_spans=3,
                              xsharp_bytes=5, xsharp_percent=23.81), result["Total"])
        for game in images:
            self.assertNotIn("combined_bytes", result[game])
            self.assertNotIn("studio_bytes", result[game])

    def test_xsharp_only_rejects_wrong_dumps_before_reading_receipts(self):
        with self.assertRaisesRegex(ValueError, "revision"):
            audit(None, {"X1": b"wrong"})

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in REVISIONS),
                         "Requires three USA ROM fixtures")
    def test_xsharp_alone_retains_the_verified_december_24_baseline(self):
        images = {g: Path(os.environ["XSHARP_TEST_ROM_" + g]).read_bytes() for g in REVISIONS}
        result = audit(None, images)
        for game, (files, spans, size) in {
                "X1": (66, 570, 53683), "X2": (43, 573, 54473), "X3": (24, 303, 27198),
                "Total": (114, 1446, 135354)}.items():
            with self.subTest(game=game):
                self.assertGreaterEqual(result[game]["xsharp_files"], files)
                self.assertGreaterEqual(result[game]["xsharp_spans"], spans)
                self.assertGreaterEqual(result[game]["xsharp_bytes"], size)

    def test_lorom_alias_and_partial_overlap_count_once(self):
        rom = b"abcdef"
        first = verify(rom, "80:8000", 4, sha256(b"abcd").hexdigest(), "Studio")
        second = verify(rom, 0x008002, 4, sha256(b"cdef").hexdigest(), "XSharp")
        self.assertEqual(set(range(6)), set(first) | set(second))

    def test_mismatches_and_truncated_ranges_fail(self):
        digest = sha256(b"ab").hexdigest()
        for rom, address, length in [(b"ac", 0x8000, 2), (b"ab", 0x8000, 3), (b"ab", 0, 2)]:
            with self.subTest(rom=rom, address=address, length=length), self.assertRaises(ValueError):
                verify(rom, address, length, digest, "test")

    def test_comparison_rows_override_the_movie_and_preserve_revision_boundaries(self):
        root = {"romsha1": REVISIONS["X2"]}
        self.assertEqual("X2", span_game(root, {}))
        self.assertEqual("X3", span_game(root, {"game": "X3"}))
        self.assertIsNone(span_game(root, {"game": "X1", "romsha1": "another revision"}))

    def test_nested_ranges_use_their_own_revision_and_all_encodings(self):
        digest = sha256(b"ab").hexdigest()
        root = {"romSha1": REVISIONS["X1"],
                "source": [{"address": "808000", "hex": "6162", "length": 2}],
                "games": [{"romSha1": REVISIONS["X2"],
                           "tables": [{"address": "80:8000", "bytes": "61 62"}]}],
                "Entries": [
                    {"RomSha1": REVISIONS["X3"], "SourceSpans": [
                        {"Address": "008000", "BytesBase64": "YWI=", "Length": 2, "Sha256": digest}]},
                    {"RomSha1": REVISIONS["X1"], "ControlEntry": "808000",
                     "SourceLength": 2, "SourceSha256": digest},
                    {"RomSha1": "other revision", "ControlEntry": "808000",
                     "SourceLength": 2, "SourceSha256": digest},
                    {"ControlEntry": "808000", "SourceLength": 2, "SourceSha256": digest}]}
        rows = list(evidence_ranges(root, "test"))
        self.assertCountEqual([g for g, *_ in rows], ["X1", "X2", "X3", "X1"])
        for game, address, length, actual in rows:
            self.assertEqual(range(2), verify(b"ab", address, length, actual, game))

    def test_reject_inconsistent_embedded_source_even_with_a_valid_digest(self):
        for field in [{"length": 1}, {"sha256": sha256(b"cd").hexdigest()},
                      {"bytesBase64": "Y2Q="}, {"bytesBase64": "YWI=!"}]:
            row = {"address": "008000", "bytes": "6162", **field}
            with self.subTest(field=field), self.assertRaises(ValueError):
                list(evidence_ranges({"romSha1": REVISIONS["X3"], "source": [row]}, "test"))

    def test_spc_upload_maps_only_the_selected_bytes_and_honors_overwrites(self):
        block = {"romSha1": REVISIONS["X3"],
                 "uploads": [{"target": 0x100, "fileOffset": 0x10000, "count": 64},
                             {"target": 0x101, "fileOffset": 0x8000, "count": 3}],
                 "source": [{"space": "APU", "address": "0102", "bytes": "6162"}]}
        game, address, length, digest = next(evidence_ranges(block, "audio"))
        self.assertEqual(("X3", 0x018001, 2, sha256(b"ab").hexdigest()), (game, address, length, digest))
        for location in ("0103", "0000"):
            block["source"][0]["address"] = location
            with self.subTest(location=location), self.assertRaises(ValueError):
                list(evidence_ranges(block, "audio"))

    def test_reference_disassembly_accepts_serialized_byte_array(self):
        digest = sha256(b"ab").hexdigest()
        block = {"RomSha1": REVISIONS["X1"], "ReferenceDisassembly": "reference",
                 "Spans": [{"Address": "008000", "Length": 2, "Sha256": digest, "Bytes": "YWI="}]}
        self.assertEqual([("X1", "008000", 2, digest)], list(evidence_ranges(block, "test")))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_STUDIO") and
                         all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in REVISIONS),
                         "Requires HunterBaseStudio and three USA ROM fixtures")
    def test_catalogs_and_tracked_ranges_retain_the_verified_baseline(self):
        roms = {g: Path(os.environ["XSHARP_TEST_ROM_" + g]).read_bytes() for g in REVISIONS}
        result = audit(Path(os.environ["XSHARP_TEST_STUDIO"]), roms)
        for game, (hashed, spans, size) in {
                "X1": (1064, 558, 114920), "X2": (1208, 573, 102115), "X3": (1113, 300, 89242)}.items():
            with self.subTest(game=game):
                self.assertGreaterEqual(result[game]["hashed_symbols"], hashed)
                self.assertGreaterEqual(result[game]["xsharp_spans"], spans)
                self.assertGreaterEqual(result[game]["combined_bytes"], size)
