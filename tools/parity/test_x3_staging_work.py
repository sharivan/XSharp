"""Public controls for the private X3 staging export."""
from base64 import b64decode
from pathlib import Path
from tempfile import TemporaryDirectory
from types import SimpleNamespace
import unittest

import x3_staging_work as work


class StagingVisits(unittest.TestCase):
    def setUp(self):
        self.rows = [(0x9C54, 120, 0x13B), (0x998C, 32000, 0x13D), (0x8159, 32780, 0x179),
                     (0x8131, 34680, 0x174), (0x8159, 35008, 0x2BA)]
        self.display = SimpleNamespace(rows=self.rows, tasks=[[3200, 7, 50]], low=bytearray(8192))
        self.display.low[0x98] = 8
        self.memory = bytearray(8192)
        self.memory[0x98] = 7
        self.snapshot = self.memory, bytes(151)

    def capture(self):
        return work.capture("HC", 1, self.display, self.snapshot)

    def test_only_the_camera_input_precedes_the_grant(self):
        result = self.capture()
        self.assertEqual((result["Clear"], result["Grant"], result["Request"]), (34680, 35008, 8))
        self.assertEqual(b64decode(result["Memory"]), self.memory)
        self.rows.pop()
        self.assertIsNone(self.capture())

    def test_incompatible_timing_and_stale_stack_are_rejected(self):
        for row in ((0x8159, 34678, 0x2BA), (0xB730, 35008, 0x2BA)):
            self.rows[-1] = row
            with self.assertRaises(ValueError):
                self.capture()
        self.rows[-1] = (0xB730, 35008, 0x2BF)
        self.assertEqual(self.capture()["Grant"], 35008)
        self.snapshot = None
        with self.assertRaises(ValueError):
            self.capture()

    def test_export_does_not_replace_existing_work_or_write_to_git(self):
        with TemporaryDirectory() as root:
            folder = Path(root)
            saved = folder / "staging.jsonl"
            saved.write_bytes(b"prior")
            with self.assertRaises(ValueError):
                work.export(folder, folder)
            self.assertEqual(saved.read_bytes(), b"prior")
            (folder / ".git").mkdir()
            with self.assertRaises(ValueError):
                work.export(folder, folder / "nested")
            self.assertFalse((folder / "nested").exists())


if __name__ == "__main__":
    unittest.main()
