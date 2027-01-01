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

    def transfer(self):
        return work.capture("AC", 1, self.display, self.snapshot, scatter=True)

    def test_transfer_excludes_worker_grants_and_uses_the_saved_stack(self):
        self.assertIsNone(self.transfer())
        self.rows.pop()
        self.memory[0x40] = self.display.low[0x40] = 2
        self.display.low[0x44:0x46] = bytes([0x74, 1])
        self.assertEqual(self.transfer()["Clear"], 34680)
        self.display.low[0x44] = 0x6C
        with self.assertRaises(ValueError):
            self.transfer()
        self.rows[-1] = (0x8131, 34680, 0x16C)
        self.assertEqual(self.transfer()["Key"], "AC")
        self.display.low[0x40] = 0
        with self.assertRaises(ValueError):
            self.transfer()
        self.rows[-1] = (0x8131, 34680, 0x17F)
        self.assertEqual(self.transfer()["Sample"], 1)
        self.assertIsNone(self.capture())

    def test_transfer_rejects_active_worker_stale_loader_and_reversed_return(self):
        self.rows.pop()
        self.memory[0x40] = self.display.low[0x40] = 2
        self.display.low[0x44:0x46] = bytes([0x74, 1])
        for data, at in ((self.memory, 0x40), (self.memory, 0x90), (self.display.low, 0x90),
                         (self.display.low, 0x40)):
            old, data[at] = data[at], 1
            with self.assertRaises(ValueError):
                self.transfer()
            data[at] = old
        self.rows[-1] = (0x8131, 31999, 0x174)
        with self.assertRaises(ValueError):
            self.transfer()

    def test_export_does_not_replace_existing_work_or_write_to_git(self):
        with TemporaryDirectory() as root:
            folder = Path(root)
            saved = folder / "staging.jsonl"
            saved.write_bytes(b"prior")
            with self.assertRaises(ValueError):
                work.export(folder, folder)
            self.assertEqual(saved.read_bytes(), b"prior")
            (folder / "scatter.jsonl").touch()
            with self.assertRaises(ValueError):
                work.export(folder, folder, scatter=True)
            (folder / ".git").mkdir()
            with self.assertRaises(ValueError):
                work.export(folder, folder / "nested")
            self.assertFalse((folder / "nested").exists())


if __name__ == "__main__":
    unittest.main()
