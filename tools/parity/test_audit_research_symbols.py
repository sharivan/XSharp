from hashlib import sha256
import os
from pathlib import Path
import unittest

from audit_research_symbols import REVISIONS, audit, evidence_ranges, span_game, verify


class ResearchRanges(unittest.TestCase):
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
                "X1": (1064, 558, 114920), "X2": (1208, 573, 102115), "X3": (1050, 300, 84433)}.items():
            with self.subTest(game=game):
                self.assertGreaterEqual(result[game]["hashed_symbols"], hashed)
                self.assertGreaterEqual(result[game]["xsharp_spans"], spans)
                self.assertGreaterEqual(result[game]["combined_bytes"], size)
