"""Reproduce X2 clock evidence independently of engine simulation."""
import csv
import hashlib
import json
import os
import unittest
from pathlib import Path

from extract_x23_movie_checks import x2_clock_summary


ROOT = Path(__file__).resolve().parents[2] / "docs/parity/x23-movies"


class X2ClockTests(unittest.TestCase):
    def test_interrupt_does_not_imply_an_idle_player(self):
        scene = bytearray(2 * 8192)
        scene[0x30] = 3
        scene[0x13C:0x13E] = bytes.fromhex("3d96")
        scene[0x9CF] = 255
        scene[8192 + 0x9DD] = 1
        rows = [{"lag": "0"}] * 2
        self.assertEqual(["test", 1, 1, 0, 0, 0, 0, 1, 0], x2_clock_summary(scene, rows, "test"))
        scene[0x13D] = 0
        with self.assertRaisesRegex(ValueError, "task boundary"):
            x2_clock_summary(scene, rows, "test")
        scene[0x9CC] = 1
        with self.assertRaisesRegex(ValueError, "gameplay clock"):
            x2_clock_summary(scene, rows, "test")

    def test_moth_clocks(self):
        manifest = json.loads((ROOT / "movies.json").read_text(encoding="utf-8"))
        sources = {Path(m["movie"]).stem: m for m in manifest if m["game"] == "x2"}
        with (ROOT / "x2-clock-summary.csv").open() as stream:
            report = list(csv.reader(stream))[1:]
        self.assertCountEqual(sources.keys(), [row[0] for row in report])
        self.assertEqual([4717, 105, 59, 0, 104, 5, 10, 5],
                         [sum(int(row[k]) for row in report) for k in range(1, 9)])
        for name, *values in report:
            source = sources[name]
            self.assertEqual(source["inputs"], int(values[0]))
            if not os.environ.get("XSHARP_TEST_X2_CAPTURES"):
                continue
            folder = Path(os.environ["XSHARP_TEST_X2_CAPTURES"]) / name
            scene = (folder / "scene-memory.bin").read_bytes()
            self.assertEqual(source["scene_sha256"], hashlib.sha256(scene).hexdigest().upper())
            with (folder / "frames.csv").open() as stream:
                rows = list(csv.DictReader(stream))
            self.assertEqual(source["inputs"] + 1, len(rows))
            self.assertEqual([name, *map(int, values)], x2_clock_summary(scene, rows, name))
            if name == "Moth Stage (begin with neons)":
                holds = [i for i in range(1, len(rows)) if scene[i*8192 + 0x9D9] == 2
                         and scene[i*8192 + 0x9CB] == scene[(i-1)*8192 + 0x9CB]]
                self.assertEqual([484, 491], holds)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the US X2 ROM")
    def test_dispatch_and_interrupt_counters(self):
        rom = Path(os.environ["XSHARP_TEST_ROM_X2"]).read_bytes()
        rom = rom[len(rom) % 32768:]
        for address, pattern in ((0x088014, "eecf09"), (0x088032, "a9ff8dce09"),
                                 (0x008100, "adce09f0fbeecb09"), (0x00CE8C, "eecc09"),
                                 (0x00963B, "fc4396205f81"), (0x00815F, "da5a08c220e210a90201")):
            offset = (address >> 16) * 32768 + (address & 32767)
            expected = bytes.fromhex(pattern)
            self.assertEqual(expected, rom[offset:offset + len(expected)], hex(address))
