"""Public integrity checks for the X3 camera producer export."""
from base64 import b64decode
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

import x3_camera_work as work


class CameraWork(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.ram[0x30] = 3
        self.ram[0x9CE] = 255

    def test_scroll_excludes_the_caller_and_rejects_partial_or_gated_dispatch(self):
        trace = [(0xDFC6, 100, 0), (0xDFFD, 180, 136), (0xE0C6, 240, 136), (0xE0F2, 268, 288)]
        self.assertEqual(work.scroll(trace, 0, 288), (108, 288))
        self.assertEqual(work.scroll([], 1, 0), (0, 0))
        for bad, gate, queue in ((trace, 1, 288), (trace, 0, 136), ([], 0, 0), ([], 1, 136),
                                 (trace[1:], 0, 288), (trace[::-1], 0, 288), (trace * 2, 0, 288),
                                 ([(0xDFC6, 100, 4)] + trace[1:], 0, 288),
                                 ([(0xDFC6, 180, 0)] + trace[1:], 0, 288),
                                 (trace[:2] + [(0xE0C6, 240, 144)] + trace[3:], 0, 288)):
            with self.assertRaises(ValueError):
                work.scroll(bad, gate, queue)

    def test_only_the_initial_group_request_crosses_the_boundary(self):
        for address in (0x41, 0x4F, 0x98, 0xA8, 0xB3, 0xEE, 0xF1, 0xF9, 0xFF, 0x140, 0x17F,
                        0x280, 0x2BF, 0x9CB, 0x9CF, 0x1F18, 0xA4, 0x503, 0x1F38):
            self.ram[address] = 8
        for status in (0, 1, 2):
            self.ram[0x40] = status
            encoded, request = work.scene_only(self.ram)
            self.assertEqual(request, 8 if status == 1 else None)
            scene = b64decode(encoded)
            self.assertEqual(len(scene), 8192)
            self.assertEqual([i for i, value in enumerate(scene) if value], [0x30, 0xA4, 0x503, 0x9CE, 0x1F38])
            self.assertEqual(self.ram[0x1F18], 8)
        self.ram[0x90] = 2
        self.ram[0xF5] = 1
        self.assertEqual(work.scene_only(self.ram), (encoded, None))

    def test_an_invalid_scheduler_pair_cannot_be_erased_before_validation(self):
        for at, value in ((0x30, 2), (0x40, 3), (0x90, 2), (0xF5, 1), (0xA0, 16), (0x9CE, 0)):
            with self.subTest(at=at):
                ram = self.ram.copy()
                ram[at] = value
                with self.assertRaises(ValueError):
                    work.scene_only(ram)
        with self.assertRaises(ValueError):
            work.scene_only(self.ram[:-1])

    def test_window_export_needs_a_valid_scene_and_its_own_unused_destination(self):
        with TemporaryDirectory() as path:
            root = Path(path)
            with self.assertRaises(ValueError):
                work.export(root, root, "HC", dialogue=True)
            fixture = root / "AC.window.jsonl.gz"
            fixture.write_bytes(b"existing")
            with self.assertRaises(ValueError):
                work.export(root, root, "AC", dialogue=True)
            self.assertEqual(fixture.read_bytes(), b"existing")
            self.assertFalse((root / "AC.camera.jsonl.gz").exists())

    def test_do_not_overwrite_or_accept_a_path_as_a_key(self):
        with TemporaryDirectory() as path:
            root = Path(path)
            saved = root / "HC.camera.jsonl.gz"
            saved.write_bytes(b"earlier")
            for key in ("HC", "../other"):
                with self.assertRaises(ValueError):
                    work.export(root, root, key)
            self.assertEqual(saved.read_bytes(), b"earlier")
            (root / ".git").mkdir()
            with self.assertRaises(ValueError):
                work.export(root, root / "nested", "AC")
            self.assertFalse((root / "nested").exists())


if __name__ == "__main__":
    unittest.main()
