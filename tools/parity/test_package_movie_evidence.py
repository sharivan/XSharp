"""Run with: python -m unittest discover -s tools/parity -p test_package_movie_evidence.py"""
import json
from pathlib import Path
import tempfile
import unittest
import zipfile

from package_movie_evidence import package, sha256, verify


class EvidenceTests(unittest.TestCase):
    def setUp(self):
        self.temporary = tempfile.TemporaryDirectory()
        self.addCleanup(self.temporary.cleanup)
        self.root = Path(self.temporary.name)
        self.capture, self.comparison = self.root / "capture", self.root / "comparison"
        self.capture.mkdir()
        self.comparison.mkdir()
        self.output = self.root / "evidence.zip"
        (self.capture / "frames.csv").write_text("frame,x\n0,123\n")
        (self.capture / "scene-memory.bin").write_bytes(b"raw memory")
        self.metadata = dict(movie="Synthetic.bk2", movie_sha256="ABC", rom_sha1="DEF",
            trace_sha256=sha256(self.capture / "frames.csv"),
            scene_memory=dict(file="scene-memory.bin", sha256=sha256(self.capture / "scene-memory.bin")))
        self.report = dict(movieSha256="ABC", romSha1="DEF", referenceSha256=self.metadata["trace_sha256"], status="diverged")
        self.write_metadata()

    def write_metadata(self):
        (self.capture / "metadata.json").write_text(json.dumps(self.metadata))
        (self.comparison / "report.json").write_text(json.dumps(self.report))

    def test_relocates_raw_data_report_tools_and_note_without_adjacent_native_files(self):
        for directory in (self.capture, self.comparison):
            for name in ("source.bk2", "ROM.sfc", "config.json", "Core", "firmware.bin"):
                (directory / name).write_text("DO-NOT-ARCHIVE-NATIVE-PRIVATE-CONTENT")
        note = self.root / "note.md"
        note.write_text("A bounded observation.")
        manifest = package(self.capture, self.comparison, self.output, note)
        moved = self.root / "moved.zip"
        self.output.rename(moved)
        self.assertEqual(manifest, verify(moved))
        with zipfile.ZipFile(moved) as archive:
            self.assertEqual(b"raw memory", archive.read("original/scene-memory.bin"))
            self.assertEqual(b"A bounded observation.", archive.read("research/notes.md"))
            self.assertTrue(all("DO-NOT-ARCHIVE-NATIVE-PRIVATE-CONTENT" not in archive.read(name).decode(errors="ignore") for name in archive.namelist()))

    def test_rejects_changed_original_measurements(self):
        (self.capture / "scene-memory.bin").write_bytes(b"changed")
        with self.assertRaisesRegex(ValueError, "hash mismatch"):
            package(self.capture, self.comparison, self.output)
        self.assertFalse(self.output.exists())

    def test_rejects_mismatched_comparison_provenance(self):
        for key in ("movieSha256", "romSha1", "referenceSha256"):
            with self.subTest(key=key):
                old = self.report[key]
                self.report[key] = "OTHER"
                self.write_metadata()
                with self.assertRaisesRegex(ValueError, "provenance"):
                    package(self.capture, self.comparison, self.output)
                self.report[key] = old
        self.assertFalse(self.output.exists())

    def test_rejects_paths_outside_original_capture(self):
        for name in ("../scene-memory.bin", "..\\scene-memory.bin", "/tmp/scene.bin"):
            with self.subTest(name=name):
                self.metadata["scene_memory"]["file"] = name
                self.write_metadata()
                with self.assertRaisesRegex(ValueError, "sibling"):
                    package(self.capture, self.comparison, self.output)

    def test_refuses_overwriting_existing_archive(self):
        self.output.write_bytes(b"existing investigation")
        with self.assertRaises(FileExistsError):
            package(self.capture, self.comparison, self.output)
        self.assertEqual(b"existing investigation", self.output.read_bytes())

    def test_detects_tampering_with_listed_evidence(self):
        package(self.capture, self.comparison, self.output)
        tampered = self.root / "tampered.zip"
        with zipfile.ZipFile(self.output) as source, zipfile.ZipFile(tampered, "w") as target:
            for name in source.namelist():
                target.writestr(name, b"changed" if name == "original/frames.csv" else source.read(name))
        with self.assertRaisesRegex(ValueError, "hash mismatch"):
            verify(tampered)

    def test_detects_unlisted_archive_entries(self):
        package(self.capture, self.comparison, self.output)
        with zipfile.ZipFile(self.output, "a") as archive:
            archive.writestr("unexpected.bin", "extra")
        with self.assertRaisesRegex(ValueError, "unlisted"):
            verify(self.output)


if __name__ == "__main__":
    unittest.main()
