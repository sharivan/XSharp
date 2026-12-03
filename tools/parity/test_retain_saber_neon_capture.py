import csv
import importlib.util
import json
import os
from pathlib import Path
import tempfile
import unittest

spec = importlib.util.spec_from_file_location("retain_saber", Path(__file__).with_name("retain_saber_neon_capture.py"))
retain = importlib.util.module_from_spec(spec)
spec.loader.exec_module(retain)


class RetainSaberTests(unittest.TestCase):
    def fixture(self, root, floor=True):
        source = root / "capture"
        source.mkdir()
        (root / "XSharp.Tests/Fixtures/Armor").mkdir(parents=True)
        rows = [dict(case="test", step=i, lag=0, x=10000 + 64 * i, y=10000 - 64 * i,
                     vx=64, vy=64, contacts=4 if i == 41 and floor else 0) for i in range(45)]
        rows[40]["y"] += 64  # The original collision clips this displacement.
        with (source / "saber-neon.csv").open("w", newline="") as stream:
            writer = csv.DictWriter(stream, fieldnames=rows[0].keys())
            writer.writeheader(); writer.writerows(rows)
        for name in ("capture.lua", "source.State", "saber-ready.State"):
            (source / name).write_bytes(b"fixture")
        (source / "manifest.json").write_text(json.dumps(dict(core="BSNESv115+",
            romSha1="B226F7EC59283B05C1E276E2F433893F45027CAC")))
        return source

    def test_only_source_confirmed_floor_clipping_can_end_a_window(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            source = self.fixture(root)
            previous = Path.cwd()
            try:
                os.chdir(root)
                retain.retain(source)
                report = json.loads(Path("XSharp.Tests/Fixtures/Armor/x3-saber-neon-capture.json").read_text())
                self.assertEqual(dict(first=23, last=39, rows=17), report["windows"]["test"])
            finally:
                os.chdir(previous)

    def test_unexplained_motion_difference_is_an_error_not_a_shorter_passing_fixture(self):
        with tempfile.TemporaryDirectory() as directory:
            source = self.fixture(Path(directory), floor=False)
            with self.assertRaisesRegex(ValueError, "Unexplained non-ballistic"):
                retain.retain(source)


if __name__ == "__main__":
    unittest.main()
