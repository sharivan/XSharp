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
                "X1": (85, 802, 68937), "X2": (62, 783, 67036), "X3": (40, 606, 48718),
                "Total": (144, 2191, 184691)}.items():
            with self.subTest(game=game):
                self.assertGreaterEqual(result[game]["xsharp_files"], files)
                self.assertGreaterEqual(result[game]["xsharp_spans"], spans)
                self.assertGreaterEqual(result[game]["xsharp_bytes"], size)

    def test_navigation_and_messages_require_the_matching_versioned_source(self):
        span = {"address": "808000", "length": 2, "sha256": sha256(b"ab").hexdigest()}
        receipt = {"profiles": [{"game": g, "romSha1": v} for g, v in REVISIONS.items()],
                   "x2ReviewedSource": [span], "messages": [{"stage": 3, "message": 5}]}
        self.assertEqual(["X2"], [g for g, *_ in evidence_ranges(receipt, "test")])
        receipt["profiles"][1]["romSha1"] = "other revision"
        self.assertEqual([], list(evidence_ranges(receipt, "test")))
        receipt["profiles"][1]["romSha1"] = REVISIONS["X1"]
        with self.assertRaisesRegex(ValueError, "revision"):
            list(evidence_ranges(receipt, "test"))

    def test_actor_and_weapon_sources_keep_their_own_revisions_and_ranges(self):
        digest = sha256(b"ab").hexdigest()
        span = {"Address": "808000", "Length": 2, "Sha256": digest}
        root = {"SourceSha1": REVISIONS["X1"], "Ranges": [dict(span, Hex="6162")],
                "Actors": [dict(span, Game="X2", RomSha1=REVISIONS["X2"], Spans=[span]),
                           {"RomSha1": "other revision", "Spans": [span]},
                           {"Name": "descriptor only", "Entry": 0},
                           {"Spans": [span]}],
                "Sources": [{"RomSha1": REVISIONS["X3"], "Spans": [span]},
                            dict(span, RomSha1=REVISIONS["X2"]), {"Address": "808000", "Hex": "61 62"}]}
        rows = list(evidence_ranges(root, "test"))
        self.assertCountEqual([g for g, *_ in rows], ["X1", "X1", "X1", "X2", "X2", "X2", "X3"])
        for game, address, length, actual in rows:
            self.assertEqual(range(2), verify(b"ab", address, length, actual, game))

    def test_actor_descriptions_and_indirect_sound_audits_are_not_new_rom_reads(self):
        span = {"Address": "808000", "Length": 2, "Sha256": sha256(b"ab").hexdigest()}
        root = {"Actors": [{"game": "X1", "sourceSpans": [dict(span, source="elsewhere.json")]},
                           {"Spans": [span]}, {"Name": "name only", "Entry": "008000"}]}
        self.assertEqual([], list(evidence_ranges(root, "test")))

    def test_nested_actor_cannot_silently_attribute_spans_to_a_conflicting_game(self):
        span = {"Address": "808000", "Length": 2, "Sha256": sha256(b"ab").hexdigest()}
        with self.assertRaisesRegex(ValueError, "revision"):
            list(evidence_ranges({"Actors": [{"Game": "X2", "RomSha1": REVISIONS["X3"],
                                               "Spans": [span]}]}, "test"))

    def test_logic_receipts_decode_their_declared_spaces_and_origins(self):
        digest = sha256(b"ab").hexdigest()
        span = {"address": "808000", "length": 2, "sha256": digest}
        x1 = {"game": "X1", "romSha1": REVISIONS["X1"]}
        sound = {"spanStart": "808000", "bytes": "6162", "sha256": digest, "address": "808001"}
        program = {"fileOffset": 0, "address": "02C0", "length": 2, "sha256": digest}
        roots = [{"games": {"X1": dict(x1, ranges=[span])}},
                 {"games": [dict(x1, ranges=[span])]},
                 dict(x1, messages=[span]), dict(x1, sheets=[{"frames": [span]}]),
                 dict(x1, controller=span), dict(x1, stageRoute={"spans": [span]}),
                 dict(x1, source=span), {"helpers": [dict(x1, spans=[span])]},
                 {"mappings": [dict(x1, calls=[sound], dataEvidence=[span])]},
                 {"results": [dict(x1, table=span, dispatchCandidate=span)]},
                 {"captures": [dict(x1, driverSpans=[program])]},
                 {"drivers": [dict(x1, fileOffset=0, apuAddress="02C0", bytes="6162", sha256=digest)]},
                 {"records": [dict(x1, spanStart="808000", spanLength=2, spanSha256=digest)]},
                 {"romSha1": {"X1": REVISIONS["X1"]}, "hits": [
                     {"game": "X1", "spanAddress": "808000", "spanLength": 2,
                      "spanBytes": "6162", "spanSha256": digest}]}]
        for index, root in enumerate(roots):
            with self.subTest(index=index):
                rows = list(evidence_ranges(root, "test"))
                self.assertEqual(2 if index in (8, 9) else 1, len(rows))
                for game, address, length, actual in rows:
                    self.assertEqual("X1", game)
                    self.assertEqual(range(2), verify(b"ab", address, length, actual, game))

    def test_nested_driver_and_actor_records_never_mask_inconsistent_bytes(self):
        root = {"romSha1": REVISIONS["X1"]}
        with self.assertRaisesRegex(ValueError, "offset"):
            list(evidence_ranges({"drivers": [dict(root, fileOffset=-1, bytes="6162")]}, "test"))
        with self.assertRaisesRegex(ValueError, "inconsistent source bytes"):
            list(evidence_ranges(dict(root, actors=[{"address": "808000", "bytes": "61",
                                                      "sha256": sha256(b"ab").hexdigest()}]), "test"))

    def test_reviewed_tests_add_only_nonoverlapping_image_bytes(self):
        images = {"X1": b"abcdef", "X2": b"baaa", "X3": b"cccc"}
        revisions = {g: sha1(b).hexdigest() for g, b in images.items()}
        controls = [("X1", 0x808001, 3, sha256(b"bcd").hexdigest(), "ActorTests.cs"),
                    ("X1", 0x008001, 3, sha256(b"bcd").hexdigest(), "ActorTests.cs"),
                    ("X2", 0x008000, 1, sha256(b"b").hexdigest(), "StateTests.cs")]
        receipt = {"Spans": [{"Game": "X1", "Address": "808000", "Hex": "61 62"}]}
        with patch.dict(REVISIONS, revisions, clear=True), \
             patch("audit_research_symbols.subprocess.check_output", return_value=b"docs/one.json\0"), \
             patch("audit_research_symbols.read_json", return_value=receipt), \
             patch("audit_research_symbols.managed_ranges", return_value=controls):
            result = audit(None, images, include_tests=True)
        self.assertEqual(2, result["Total"]["xsharp_bytes"])
        self.assertEqual(3, result["Total"]["test_assertions"])
        self.assertEqual(2, result["Total"]["test_files"])
        self.assertEqual(4, result["Total"]["test_bytes"])
        self.assertEqual(3, result["Total"]["additional_test_bytes"])
        self.assertEqual(5, result["Total"]["reviewed_bytes"])
        self.assertEqual(35.714, result["Total"]["reviewed_percent"])

    def test_test_receipts_require_the_expected_address_digest_and_scope(self):
        from managed_research_ranges import reviewed_ranges
        digest = sha256(b"abc").hexdigest()
        text = ('public void Checked() { Check(0x808000, 3, "' + digest + '"); }')
        rows = list(reviewed_ranges(text, "Checked", "808000+3", "test"))
        self.assertEqual([(0x808000, 3, digest)], rows)
        for wrong in (text.replace("808000", "808001"), text.replace(", 3,", ", 4,"),
                      text.replace("Checked", "Other"), text.replace(digest, "bad")):
            with self.assertRaises(ValueError):
                list(reviewed_ranges(wrong, "Checked", "808000+3", "test"))

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in REVISIONS),
                         "Requires three USA ROM fixtures")
    def test_reviewed_test_ranges_extend_the_documented_baseline(self):
        images = {g: Path(os.environ["XSHARP_TEST_ROM_" + g]).read_bytes() for g in REVISIONS}
        result = audit(None, images, include_tests=True)
        for game, (count, size) in {"X1": (32, 82149), "X2": (81, 90007), "X3": (93, 73444),
                                    "Total": (206, 245600)}.items():
            with self.subTest(game=game):
                self.assertGreaterEqual(result[game]["test_assertions"], count)
                self.assertGreaterEqual(result[game]["reviewed_bytes"], size)

    def test_rom_file_offsets_in_managed_hash_tests_are_not_cpu_addresses(self):
        from managed_research_ranges import reviewed_ranges
        digest = "B" * 64
        code = 'public void Gator() { Assert.Equal("' + digest + '", Hash(0x25DB0, 116)); }'
        self.assertEqual([(0x04DDB0, 116, digest.lower())],
                         list(reviewed_ranges(code, "Gator", "@25DB0+116", "test")))
        with self.assertRaises(ValueError):
            list(reviewed_ranges(code.replace("0x25DB0", "0x04DDB0"), "Gator", "@25DB0+116", "test"))
        with self.assertRaises(ValueError):
            list(reviewed_ranges(code.replace("0x25DB0", "0x425DB0"), "Gator", "@425DB0+116", "test"))

    def test_local_catalog_layer_counts_only_code_and_never_counts_an_alias_twice(self):
        from local_research_ranges import local_catalog_ranges
        rom = b'abcde'
        symbol = dict(kind="Code", address="80:8001", bytes=3, sha256=sha256(b"bcd").hexdigest())
        doc = dict(rom_sha1=sha1(rom).hexdigest(), rom_sha256=sha256(rom).hexdigest(),
                   symbols=[symbol, dict(symbol, address="00:8001"), dict(symbol, kind="Data"),
                            dict(kind="Code", address="00:8004", bytes=1), dict(kind="Ram")])
        ranges = list(local_catalog_ranges(doc, "test", rom))
        self.assertEqual(2, len(ranges))
        self.assertEqual({1, 2, 3}, {b for addr, length, digest in ranges
                         for b in verify(rom, addr, length, digest, 'test')})
        for field in ('rom_sha1', 'rom_sha256'):
            with self.subTest(field=field), self.assertRaises(ValueError):
                list(local_catalog_ranges(dict(doc, **{field: 'bad'}), 'test', rom))

    def test_local_review_requires_the_expected_digest_from_the_document(self):
        from local_research_ranges import markdown_ranges
        digest = sha256(b"abc").hexdigest()
        spec = "808000+3/" + digest[:10]
        self.assertEqual([(0x808000, 3, digest)], list(markdown_ranges('tag ' + digest.upper(), spec, "test")))
        for body in ('', digest[1:], digest + ' ' + digest, '1' + digest):
            with self.subTest(body=body), self.assertRaises(ValueError):
                list(markdown_ranges(body, spec, "test"))

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in REVISIONS),
                         "Requires three local USA ROMs")
    def test_local_inventory_can_be_rebuilt_without_a_studio_checkout(self):
        images = {g: Path(os.environ["XSHARP_TEST_ROM_" + g]).read_bytes() for g in REVISIONS}
        result = audit(None, images, include_local=True)
        for game, (count, size) in {"X1": (313, 97932), "X2": (847, 116680), "X3": (250, 82189),
                                    "Total": (1410, 296801)}.items():
            data = result[game]
            self.assertGreaterEqual(data["catalog_code_ranges"], count)
            self.assertGreaterEqual(data["local_bytes"], size)
            self.assertEqual(data["local_percent"], round(100 * data["local_bytes"] / data["rom_bytes"], 3))
            self.assertEqual(data["reviewed_bytes"] + data["extra_receipt_gain"] + data["catalog_code_gain"],
                             data["local_bytes"])
            self.assertLessEqual(data["local_bytes"], data["rom_bytes"])
            self.assertNotIn("studio_bytes", data)
        self.assertEqual(result["Total"]["local_bytes"], sum(result[g]["local_bytes"] for g in images))
        with self.assertRaises(ValueError):
            audit(ROOT.parent, images, include_local=True)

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
