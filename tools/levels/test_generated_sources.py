from pathlib import Path
import tempfile
import unittest
import generated_sources as source


class GeneratedSourceTests(unittest.TestCase):
    def setup_paths(self, temporary):
        root = Path(temporary)
        staged = root / "staged"
        staged.mkdir()
        (staged / "01.xproject").write_text("project")
        (staged / "01.assets").mkdir()
        (staged / "01.assets/data").write_bytes(b"asset")
        package = root / "01.xlevel"
        package.write_bytes(b"runtime")
        output = root / "LevelSources"
        return staged, output / "X3/01", output, package

    def test_publish_and_unchanged_runtime_retain_existing_editor_identities(self):
        with tempfile.TemporaryDirectory() as temporary:
            staged, target, output, package = self.setup_paths(temporary)
            source.publish(source.prepare(staged, target, output, package))
            self.assertEqual("project", (target / "01.xproject").read_text())
            (staged / "01.xproject").write_text("different regenerated editor IDs")
            plan = source.prepare(staged, target, output, package)
            self.assertFalse(plan["changed"])
            source.publish(plan)
            self.assertEqual("project", (target / "01.xproject").read_text())

    def test_a_new_project_basename_updates_only_owned_snapshot_files(self):
        with tempfile.TemporaryDirectory() as temporary:
            staged, target, output, package = self.setup_paths(temporary)
            source.publish(source.prepare(staged, target, output, package))
            (staged / "01.xproject").rename(staged / "01_Stage_(Boss).xproject")
            (staged / "01.assets").rename(staged / "01_Stage_(Boss).assets")
            plan = source.prepare(staged, target, output, package)
            self.assertTrue(plan["changed"])
            source.publish(plan)
            self.assertEqual(source.files(staged), source.files(target))
            self.assertFalse(source.prepare(staged, target, output, package)["changed"])

    def test_modified_missing_and_unmanaged_files_are_never_overwritten(self):
        for change in ("modified", "missing", "unmanaged"):
            with self.subTest(change=change), tempfile.TemporaryDirectory() as temporary:
                staged, target, output, package = self.setup_paths(temporary)
                source.publish(source.prepare(staged, target, output, package))
                if change == "modified": (target / "01.xproject").write_text("edited")
                elif change == "missing": (target / "01.assets/data").unlink()
                else: (target / "notes.txt").write_text("preserve")
                with self.assertRaisesRegex(ValueError, "manual changes"):
                    source.prepare(staged, target, output, package)

    def test_new_package_replaces_only_verified_owned_files(self):
        with tempfile.TemporaryDirectory() as temporary:
            staged, target, output, package = self.setup_paths(temporary)
            source.publish(source.prepare(staged, target, output, package))
            (staged / "01.assets/data").unlink()
            (staged / "new").write_bytes(b"updated")
            package.write_bytes(b"new runtime")
            source.publish(source.prepare(staged, target, output, package))
            self.assertFalse((target / "01.assets/data").exists())
            self.assertEqual(b"updated", (target / "new").read_bytes())
            self.assertEqual(source.files(staged), source.files(target))

    def test_validation_cannot_publish_outside_output_or_over_unmanaged_project(self):
        with tempfile.TemporaryDirectory() as temporary:
            staged, target, output, package = self.setup_paths(temporary)
            with self.assertRaises(ValueError): source.prepare(staged, output.parent / "outside", output, package)
            target.mkdir(parents=True)
            (target / "01.xproject").write_text("manual project")
            with self.assertRaises(ValueError): source.prepare(staged, target, output, package)

    def test_changes_after_validation_are_detected_before_writing(self):
        with tempfile.TemporaryDirectory() as temporary:
            staged, target, output, package = self.setup_paths(temporary)
            source.publish(source.prepare(staged, target, output, package))
            package.write_bytes(b"new runtime")
            plan = source.prepare(staged, target, output, package)
            (target / "01.xproject").write_text("edited after validation")
            with self.assertRaises(ValueError): source.publish(plan)
            self.assertEqual("edited after validation", (target / "01.xproject").read_text())

    def test_rebuilt_converter_does_not_replace_byte_identical_project(self):
        with tempfile.TemporaryDirectory() as temporary:
            staged, target, output, package = self.setup_paths(temporary)
            source.publish(source.prepare(staged, target, output, package, "original"))
            plan = source.prepare(staged, target, output, package, "rebuilt")
            self.assertFalse(plan["changed"])
            source.publish(plan)
            self.assertEqual("original", source.previous(target)["converterSha256"])

    def test_converter_update_regenerates_source_even_when_runtime_package_is_unchanged(self):
        with tempfile.TemporaryDirectory() as temporary:
            staged, target, output, package = self.setup_paths(temporary)
            source.publish(source.prepare(staged, target, output, package, "old converter"))
            (staged / "01.xproject").write_text("fixed conversion")
            plan = source.prepare(staged, target, output, package, "new converter")
            self.assertTrue(plan["changed"])
            source.publish(plan)
            self.assertEqual("fixed conversion", (target / "01.xproject").read_text())


if __name__ == "__main__":
    unittest.main()
