"""Synthetic checks do not need any of the local game images."""
from copy import deepcopy
import hashlib
import json
import os
from pathlib import Path
import sys
import tempfile
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from audit_research_symbols import evidence_ranges, verify as verify_range


def sample():
    return {
        "id": "x1-table", "game": "X1", "title": "Synthetic dispatch",
        "summary": "The second table entry is outside this example.",
        "sources": ["tools/parity/test_annotated_routines.py"],
        "blocks": [
            {"at": "008000", "m": 8, "x": 8, "count": 2,
             "role": "Offset zero selects the first handler.",
             "notes": {"008000": "Read the offset.", "008002": "Dispatch in PBR."}},
            {"at": "008007", "m": 8, "x": 8, "count": 1,
             "role": "The first handler returns immediately.", "notes": {"008007": "Return."}},
        ],
        "fields": [{"base": "DP", "offset": "+$04", "size": 1,
                    "meaning": "Bit 1 | bit 2.", "refs": ["008000"]}],
        "pointers": [{"at": "008005", "width": 2, "bank": "00", "target": "008007",
                      "use": "008002", "meaning": "First table entry."}],
        "gaps": ["Other handlers have not been reviewed."],
    }


IMAGE = bytes.fromhex("A6 04 7C 05 80 07 80 6B")


class DecodeTests(unittest.TestCase):
    def test_every_opcode_has_a_mode(self):
        self.assertEqual(len(asm.OPCODES), 256)
        for opcode, (name, mode) in enumerate(asm.OPCODES):
            for width in (8, 16):
                item = asm.decode(bytes([opcode, 3, 2, 1]), 0x008000, width, width)
                self.assertEqual(item.mnemonic, name)
                self.assertIn(len(item.raw), (1, 2, 3, 4))
                self.assertEqual(not item.operand, mode == "i")

    def test_widths_and_updated_instruction_addresses(self):
        raw = bytes.fromhex("C2 30 A9 34 12 A2 78 56 E2 20 A9 56 C0 12 34 E2 10 A0 23 60")
        items = list(asm.walk(raw, 0x8000, 9, 8, 8, {"008013": "Return."}))
        self.assertEqual([(i.m, i.x, i.operand) for i in items if i.mnemonic in ("LDA", "LDX", "LDY", "CPY")],
                         [(16, 16, "#$1234"), (16, 16, "#$5678"), (8, 16, "#$56"),
                          (8, 16, "#$3412"), (8, 8, "#$23")])
        self.assertEqual(items[-1].comment, "Return.")

    def test_lorom_mirror_and_signed_relative_offsets_stay_in_bank(self):
        image = bytes.fromhex("80 FE 82 FB FF D0 01 00 00")
        self.assertEqual(asm.decode(image, 0x808000, 8, 8).operand, "$80:8000")
        self.assertEqual(asm.decode(image, 0x008002, 8, 8).operand, "$00:8000")
        self.assertEqual(asm.decode(image, 0x008005, 8, 8).operand, "$00:8008")
        self.assertEqual(asm.decode(bytes(32766) + b"\x80\x01", 0x80FFFE, 8, 8).operand, "$80:0001")
        for bad in (0x7E8000, 0x7F8000, 0x104000, -1, 0x1008000):
            with self.assertRaises(ValueError):
                asm.offset(bad)
        for start in (0x008007, 0x00FFFF):
            with self.assertRaises(ValueError):
                asm.read(IMAGE if start == 0x8007 else bytes(65536), start, 2)

    def test_operand_forms(self):
        for data, expected in (("54 7E 06", "$06,$7E"), ("44 7F 86", "$86,$7F"),
                               ("22 34 91 1F", "$1F9134"), ("7C 12 81", "($8112,X)"),
                               ("B7 03", "[$03],Y"), ("B3 FA", "($FA,S),Y"),
                               ("DC 20 01", "[$0120]"), ("6C 10 80", "($8010)")):
            self.assertEqual(asm.decode(bytes.fromhex(data), 0x8000, 8, 8).operand, expected)

    def test_control_flow_boundaries_and_comment_locations(self):
        for opcode in (0x6B, 0x80, 0x7C, 0x28, 0xFB, 0x40, 0x60):
            with self.assertRaisesRegex(ValueError, "Split block"):
                list(asm.walk(bytes([opcode, 0xEA, 0xEA, 0xEA]), 0x8000, 2, 8, 8, {}))
        with self.assertRaisesRegex(ValueError, "Comment outside"):
            list(asm.walk(IMAGE, 0x8000, 1, 8, 8, {"008001": "This is an operand."}))

    def test_require_expected_revision_even_when_mapping_is_valid(self):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "sample.bin"
            path.write_bytes(IMAGE)
            # Restoring os.environ in place drops empty values on Windows,
            # breaking Git subprocesses in later suites. Only this reader
            # needs the synthetic ROM path.
            with patch.object(asm, "os", environ={"XSHARP_TEST_ROM_X1": str(path)}):
                with self.assertRaisesRegex(ValueError, "revision"):
                    asm.load_game("X1")
                with patch.dict(asm.REVISIONS, X1=hashlib.sha1(IMAGE).hexdigest()):
                    self.assertEqual(asm.load_game("X1"), IMAGE)


class ReviewTests(unittest.TestCase):
    def test_pointer_reconstruction_includes_ram_and_mirrors(self):
        self.assertEqual(asm.pointer(bytes.fromhex("00 21"), {
            "at": "808000", "bank": "86", "width": 2, "target": "862100"
        }), (0x808000, b"\x00\x21", 0x862100))
        self.assertEqual(asm.pointer(bytes.fromhex("00 20 7E"), {
            "at": "008000", "width": 3, "target": "7E2000"
        })[2], 0x7E2000)
        with self.assertRaisesRegex(ValueError, "resolves to"):
            asm.pointer(IMAGE, {"at": "008005", "bank": "01", "width": 2, "target": "008007"})

    def test_decode_and_audit_use_identical_data(self):
        with tempfile.TemporaryDirectory() as folder:
            source = Path(folder) / "x1-table.json"
            source.write_text(json.dumps(sample()), encoding="utf-8")
            files = asm.compile_notes([source], {"X1": IMAGE})
            markdown = files["x1/x1-table.md"]
            self.assertIn("JMP ($8005,X)", markdown)
            self.assertIn(r"Bit 1 \| bit 2", markdown)
            self.assertIn("07 80", markdown)
            spans = list(evidence_ranges(json.loads(files["ranges.json"]), "ranges.json"))
            reviewed = set()
            for game, bus, length, digest in spans:
                self.assertEqual(game, "X1")
                reviewed.update(verify_range(IMAGE, bus, length, digest, "sample"))
            self.assertEqual(len(spans), 3)
            self.assertEqual(reviewed, set(range(len(IMAGE))))
            destination = Path(folder) / "result"
            with self.assertRaisesRegex(ValueError, "Stale"):
                asm.verify(files, destination)
            asm.verify(files, destination, True)
            asm.verify(files, destination)
            stale = destination / "x1/old.md"
            stale.write_text("Do not delete this file.", encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "orphaned"):
                asm.verify(files, destination, True)
            self.assertTrue(stale.is_file())

    def test_inconsistent_metadata_fails(self):
        for key, name, invalid in (("pointers", "use", "008003"), ("fields", "refs", ["008006"]),
                                   ("fields", "size", 0), ("blocks", "notes", {}),
                                   ("blocks", "m", 12), ("pointers", "target", "008008")):
            note = sample()
            note[key][0][name] = invalid
            with self.subTest(name=name), self.assertRaises(ValueError):
                asm.render_note(note, IMAGE, "rev")
        note = sample()
        note["blocks"].append(deepcopy(note["blocks"][0]))
        with self.assertRaisesRegex(ValueError, "Overlapping"):
            asm.render_note(note, IMAGE, "rev")

    def test_duplicate_json_keys_cannot_overwrite_a_comment(self):
        with self.assertRaisesRegex(ValueError, "Duplicate"):
            json.loads('{"018007":"A", "018007":"B"}', object_pairs_hook=asm.reject_duplicates)


class CrossReviewTests(unittest.TestCase):
    def test_interrupt_copy_boundaries_and_branch_banks(self):
        for game, last in (("X2", 0x0885DD), ("X3", 0x088623)):
            self.assertEqual(asm.runtime(game, last), 0x7E2000 + last - 0x088000)
            self.assertEqual(asm.runtime(game, last + 1), last + 1)
            self.assertEqual(asm.storage(game, asm.runtime(game, last)), last)
            self.assertEqual(asm.storage(game, asm.runtime(game, last) + 1), asm.runtime(game, last) + 1)
            jsr = asm.Instruction(0x088024, bytes.fromhex("20 E0 22"), "JSR", "$22E0", 8, 16, "")
            self.assertEqual(asm.destination(game, jsr), 0x7E22E0)
            branch = asm.Instruction(0x088024, bytes.fromhex("D0 FD"), "BNE", "", 8, 16, "")
            self.assertEqual(asm.destination(game, branch), 0x7E2023)
        self.assertEqual(asm.runtime("X1", 0x088000), 0x088000)
        self.assertEqual(asm.destination("X1", jsr), 0x0822E0)

    def test_cross_note_aliases_share_addresses_and_check_operand_boundaries(self):
        note = sample()
        review = asm.Review("X1")
        asm.render_note(note, IMAGE, "test", review)
        alias = deepcopy(note)
        alias["id"] = "x1-other"
        blocks = alias["blocks"]
        blocks[1].update(at="808007", notes={"808007": "Return through the mirror."})
        asm.render_note(alias, IMAGE, "test", review)
        self.assertEqual(len(review.code), 3)
        self.assertEqual(len(review.covered), 6)
        self.assertEqual(len(review.pointer_sites), 1)
        bad = deepcopy(note)
        bad["blocks"][1].update(at="808001", notes={"808001": "Wrong entry."})
        with self.assertRaisesRegex(ValueError, "overlap"):
            asm.render_note(bad, IMAGE, "test", review)

    def test_short_truncated_pointer_does_not_validate_inside_a_long_call(self):
        note = sample()
        note["blocks"][0].update(count=1, notes={"008000": "Call."})
        note["pointers"][0].update(at="008001", use="008000")
        with self.assertRaisesRegex(ValueError, "partial instruction"):
            asm.render_note(note, bytes.fromhex("22 07 80 01 00 07 80 6B"), "test")

    def test_branch_into_known_operand_is_detected(self):
        review = asm.Review("X1")
        note = sample()
        asm.render_note(note, bytes.fromhex("A6 04 D0 FD 00 07 80 6B"), "test", review)
        with self.assertRaisesRegex(ValueError, "targets an operand"):
            review.index()

    def test_documented_interior_call_keeps_the_containing_instruction(self):
        image = bytes.fromhex("20 04 80 A9 00 60")
        note = sample()
        note["blocks"] = [{"at": "008000", "count": 3, "m": 8, "x": 8,
                           "role": "Test overlap.", "notes": {"008000": "Call into the following literal."}}]
        note["fields"][0]["refs"] = ["008003"]
        ptr = note["pointers"][0]
        ptr.update(at="008001", target="008004", use="008000", interiorOf="008003")
        review = asm.Review("X1")
        content, _, _ = asm.render_note(note, image, "test", review)
        self.assertIn("Inside the item at `00:8003`", content)
        index = review.index()
        self.assertIn("Calls into operand or pointer bytes", index)
        self.assertIn("00:8004", index)
        self.assertIn("Targets with a listing (0)", index)
        self.assertIn("Targets without a listing (0)", index)
        for wrong in ("008000", "008004", "008005"):
            ptr["interiorOf"] = wrong
            review = asm.Review("X1")
            asm.render_note(note, image, "test", review)
            with self.assertRaisesRegex(ValueError, "Unsubstantiated interior call"):
                review.index()
        del ptr["interiorOf"]
        review = asm.Review("X1")
        asm.render_note(note, image, "test", review)
        with self.assertRaisesRegex(ValueError, "targets an operand"):
            review.index()

    def test_interior_of_a_verified_pointer_has_a_separate_listing(self):
        note = sample()
        note["blocks"][0].update(count=1, notes={"008000": "Call into a table pointer."})
        note["pointers"][0].update(use="008000")
        note["pointers"].append({"at": "008001", "width": 2, "bank": "00", "target": "008006",
                                 "use": "008000", "meaning": "High byte of the table.", "interiorOf": "008005"})
        review = asm.Review("X1")
        asm.render_note(note, bytes.fromhex("20 06 80 EA EA 07 80 6B"), "test", review)
        self.assertIn("(table entry)", review.index())

    def test_conditional_branch_cannot_opt_out_of_boundary_checks(self):
        note = sample()
        note["pointers"][0]["interiorOf"] = "008000"
        with self.assertRaisesRegex(ValueError, "Invalid interior call"):
            asm.render_note(note, bytes.fromhex("A6 04 D0 FD 00 07 80 6B"), "test", asm.Review("X1"))

    def test_invalid_file_reference_is_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            note = sample()
            source = Path(folder) / "x1-table.json"
            for ref in ("../outside.cs", "C:/private.txt", "no-such-file/notes.md"):
                note["sources"] = [ref]
                source.write_text(json.dumps(note), encoding="utf-8")
                with self.subTest(ref=ref), self.assertRaisesRegex(ValueError, "source"):
                    asm.compile_notes([source], {"X1": IMAGE})

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in asm.REVISIONS),
                         "Requires all three headerless USA images")
    def test_every_review_matches_the_source_revision_and_tracked_output(self):
        images = {g: asm.load_game(g) for g in asm.REVISIONS}
        files = asm.compile_notes(asm.SOURCE.glob("*.json"), images)
        asm.verify(files, asm.DEST)
        entries = json.loads(files["ranges.json"])["entries"]
        self.assertEqual({e["game"] for e in entries}, set(images))
        spans = list(evidence_ranges({"entries": entries}, "native-code"))
        self.assertEqual(len(spans), sum(len(e["ranges"]) for e in entries))
        for game, bus, length, digest in spans:
            verify_range(images[game], bus, length, digest, "native-code")

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in ("X2", "X3")),
                         "Requires local X2 and X3 USA images")
    def test_boot_copy_bounds_come_from_the_two_real_loaders(self):
        for game in ("X2", "X3"):
            image = asm.load_game(game)
            # The loop copies a word at a time in descending order, starting
            # at the last even index computed by (upper - lower) & $FFFE.
            ins = list(asm.walk(image, 0x00801A, 15, 8, 8, {}))
            self.assertEqual([i.mnemonic for i in ins],
                             ["LDA", "PHA", "PLB", "REP", "LDA", "SEC", "SBC", "AND", "TAX",
                              "LDA", "STA", "DEX", "DEX", "BPL", "SEP"])
            source = int.from_bytes(ins[9].raw[1:], "little") | (ins[0].raw[1] << 16)
            self.assertEqual(source, 0x088000)
            self.assertEqual(asm.runtime(game, source), int.from_bytes(ins[10].raw[1:], "little"))
            self.assertEqual(asm.destination(game, ins[13]), ins[9].bus)
            start = int.from_bytes(ins[6].raw[1:], "little")
            last = int.from_bytes(ins[4].raw[1:], "little")
            mask = int.from_bytes(ins[7].raw[1:], "little")
            self.assertEqual(source + ((last - start) & mask) + 2, asm.COPY_END[game])


class TrackedReviewTests(unittest.TestCase):
    def test_generated_reviews_keep_local_observations_distinct_from_open_questions(self):
        note = sample()
        note["blocks"][0]["observations"] = ["First observation.", "Second observation."]
        note["observations"] = {"title": "Recorded transitions",
                                "lines": ["Initial state.", "", "### Return", "", "Restored state."]}
        output, spans, count = asm.render_note(note, IMAGE, "fixture")
        self.assertIn("First observation.\n\nSecond observation.\n\n```asm", output)
        self.assertIn("## Recorded transitions\n\nInitial state.\n\n### Return\n\n"
                      "Restored state.\n\n## Open questions", output)
        _, original_spans, original_count = asm.render_note(sample(), IMAGE, "fixture")
        self.assertEqual((spans, count), (original_spans, original_count))

    def test_each_source_has_a_review_and_revision_pinned_ranges(self):
        catalog = asm.read_note(asm.DEST / "ranges.json")["entries"]
        sources = sorted(asm.SOURCE.glob("*.json"))
        self.assertGreaterEqual(len(sources), 101)
        records = {row["document"]: row for row in catalog}
        self.assertEqual(len(records), len(catalog))
        self.assertEqual(len(sources), len(records))
        for source in sources:
            note = asm.read_note(source)
            game = note["game"]
            self.assertEqual(source.stem, note["id"])
            name = f"{game.lower()}/{note['id']}.md"
            with self.subTest(name=name):
                entry = records[name]
                self.assertEqual(entry["game"], game)
                self.assertEqual(entry["romSha1"], asm.REVISIONS[game])
                doc = (asm.DEST / name).read_text(encoding="utf-8-sig")
                self.assertEqual(doc.count("```asm\n"), len(note["blocks"]))
                for block, span in zip(note["blocks"], entry["ranges"]):
                    self.assertEqual(asm.label(asm.address(block["at"])), span["address"])
                    self.assertGreaterEqual(span["length"], block["count"])
                    self.assertRegex(span["sha256"], "^[0-9a-f]{64}$")
                self.assertGreaterEqual(len(entry["ranges"]), len(note["blocks"]))
                for field in note["fields"]:
                    self.assertIn(asm.cell(field["meaning"]), doc)
                for pointer in note["pointers"]:
                    self.assertIn(asm.cell(pointer["meaning"]), doc)
                for gap in note["gaps"]:
                    self.assertIn("- " + asm.text(gap), doc)

    def test_same_input_in_different_directories_has_the_same_order(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            paths = []
            for n in (1, 2):
                note = sample()
                note["id"] = f"x1-sample-{n}"
                folder = root / str(3 - n)
                folder.mkdir()
                path = folder / (note["id"] + ".json")
                path.write_text(json.dumps(note), encoding="utf-8")
                paths.append(path)
            docs = asm.compile_notes(paths, {"X1": IMAGE})
            entries = json.loads(docs["ranges.json"])["entries"]
            self.assertEqual([e["document"] for e in entries], ["x1/x1-sample-1.md", "x1/x1-sample-2.md"])


if __name__ == "__main__":
    unittest.main()
