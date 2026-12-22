from hashlib import sha256
import os
from pathlib import Path
import unittest

from audit_research_symbols import REVISIONS, audit, span_game, verify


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

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_STUDIO") and
                         all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in REVISIONS),
                         "Requires HunterBaseStudio and three USA ROM fixtures")
    def test_catalogs_and_tracked_ranges_retain_the_verified_baseline(self):
        roms = {g: Path(os.environ["XSHARP_TEST_ROM_" + g]).read_bytes() for g in REVISIONS}
        result = audit(Path(os.environ["XSHARP_TEST_STUDIO"]), roms)
        for game, (hashed, spans, size) in {
                "X1": (1064, 277, 94837), "X2": (1208, 277, 78543), "X3": (245, 15, 28548)}.items():
            with self.subTest(game=game):
                self.assertGreaterEqual(result[game]["hashed_symbols"], hashed)
                self.assertGreaterEqual(result[game]["xsharp_spans"], spans)
                self.assertGreaterEqual(result[game]["combined_bytes"], size)
