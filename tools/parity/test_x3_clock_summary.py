"""Checks for the offline X3 interrupt and gameplay measurements."""
import csv
import hashlib
import json
import os
import unittest
from pathlib import Path

from extract_x23_movie_checks import clock_summary


ROOT = Path(__file__).resolve().parents[2] / "docs/parity/x23-movies"


class X3ClockTests(unittest.TestCase):
    def test_hold_and_counter_wrap_are_distinct_from_input_lag(self):
        scene = bytearray(3 * 8192)
        scene[0x9CE] = scene[0x9CF] = 255
        scene[8192 + 0x9CE] = 255
        scene[2 * 8192 + 0x9CB] = 1
        rows = [{"lag": "0"}] * 3
        self.assertEqual(["test", 2, 1, 0, 0, 1], clock_summary(scene, rows, "test"))
        scene[8192 + 0x9DD] = 9
        with self.assertRaisesRegex(ValueError, "changed range"):
            clock_summary(scene, rows, "test")

    def test_pinned_x3_measurements(self):
        manifest = json.loads((ROOT / "movies.json").read_text(encoding="utf-8"))
        with (ROOT / "clock-summary.csv").open() as stream:
            report = list(csv.reader(stream))[1:]
        sources = {Path(m["movie"]).stem: m for m in manifest if m["game"] == "x3"}
        self.assertEqual(set(sources), {row[0] for row in report})
        self.assertEqual([11449, 73, 36, 0, 2],
                         [sum(int(row[k]) for row in report) for k in range(1, 6)])
        for name, *values in report:
            source = sources[name]
            self.assertEqual(source["inputs"], int(values[0]))
            if not os.environ.get("XSHARP_TEST_X3_CAPTURES"):
                continue
            folder = Path(os.environ["XSHARP_TEST_X3_CAPTURES"]) / name
            scene = (folder / "scene-memory.bin").read_bytes()
            self.assertEqual(source["scene_sha256"], hashlib.sha256(scene).hexdigest().upper())
            with (folder / "frames.csv").open() as stream:
                rows = list(csv.DictReader(stream))
            self.assertEqual([name, *map(int, values)], clock_summary(scene, rows, name))

    def test_interrupt_and_dispatch_instructions_when_available(self):
        if not os.environ.get("XSHARP_TEST_ROM_X3"):
            self.skipTest("X3 US ROM not configured")
        rom = Path(os.environ["XSHARP_TEST_ROM_X3"]).read_bytes()[-0x200000:]
        self.assertEqual("B226F7EC59283B05C1E276E2F433893F45027CAC", hashlib.sha1(rom).hexdigest().upper())
        for address, pattern in ((0x088014, "eecf09"), (0x088034, "8dce09"),
                                 (0x008103, "adce09f0fbeecb09"), (0x008128, "9cce094cfb809cce09"),
                                 (0x00D970, "eecc09")):
            offset = (address >> 16) * 32768 + (address & 32767)
            expected = bytes.fromhex(pattern)
            self.assertEqual(expected, rom[offset:offset + len(expected)], hex(address))
