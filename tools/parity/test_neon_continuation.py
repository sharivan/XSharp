"""US ROM and recorded controller evidence for airborne arm firing."""
import csv
import hashlib
import os
import unittest
from pathlib import Path

from extract_x23_movie_checks import ROM_SHA1, X3_SHA1


ROOT = Path(__file__).resolve().parents[2] / "docs/parity/x23-movies"


class NeonContinuationTests(unittest.TestCase):
    def test_captured_holds_are_explicit(self):
        with (ROOT / "neons.csv").open() as stream:
            rows = list(csv.DictReader(stream))
        self.assertEqual(213, len(rows))
        held = []
        for previous, current in zip(rows, rows[1:]):
            if int(current["advanced"]):
                continue
            held.append(int(current["frame"]))
            for key in current.keys() - {"frame", "advanced"}:
                self.assertEqual(previous[key], current[key], (current["frame"], key))
        self.assertEqual([484, 491, 237, 239, 242, 245, 249], held)

    def check_rom(self, name, digest):
        if not os.environ.get(name):
            self.skipTest("Requires " + name)
        rom = Path(os.environ[name]).read_bytes()
        rom = rom[len(rom) % 32768:]
        self.assertEqual(digest.upper(), hashlib.sha1(rom).hexdigest().upper())

        def read(address, size):
            start = (address >> 16) * 32768 + (address & 32767)
            return rom[start:start + size]

        return read

    def test_x2_wall_checks(self):
        read = self.check_rom("XSHARP_TEST_ROM_X2", ROM_SHA1)
        for address in (0x08AE8C, 0x08AFDE):
            self.assertEqual(bytes.fromhex("a5372903245ef00fa52dc936f009"), read(address, 14))

    def test_x3_upward_entry_and_wall_checks(self):
        read = self.check_rom("XSHARP_TEST_ROM_X3", X3_SHA1)
        for address in (0x049984, 0x049AD9):
            self.assertEqual(bytes.fromhex("a5372903245ef00fa52dc936f009"), read(address, 14))
        self.assertEqual(bytes.fromhex("a5372903245ef006a52dc936d003"), read(0x0489E5, 14))
        self.assertEqual(bytes.fromhex("000100fe0000"), read(0x06B2A8, 6))
        self.assertEqual(bytes.fromhex("a9048503a908854e"), read(0x048896, 8))
        self.assertEqual(bytes.fromhex("c64ed01aa5378980"), read(0x048922, 8))
        self.assertEqual(bytes.fromhex("a50f29078590"), read(0x04986B, 6))
        for sheet in (0x33, 0x34):
            table = int.from_bytes(read(0x3F8000 + 3 * sheet, 3), "little")
            entry = table + int.from_bytes(read(table + 2 * 0x36, 2), "little")
            self.assertEqual(0x3FD162, entry)
            self.assertEqual(bytes((3, 3, 5)), read(entry, 3))
        table = int.from_bytes(read(0x3F8000, 3), "little")
        self.assertEqual(0x3FCDBD, table + int.from_bytes(read(table + 2 * (0x49 + 3), 2), "little"))
