"""X2 USA. Resistance lookup and contact writeback for the three BK2 probes."""
import json
import os
from pathlib import Path
import re
import unittest

from annotated_routines import load_game, read

ROOT = Path(__file__).resolve().parents[2]
RUNS = json.loads((ROOT/"docs/parity/cloud-reviews/x2-weapon-penetration.json").read_text())
COMMON = ROOT/"XSharp.Enemies.X2/Enemies/Functional/X2CommonDamage.cs"


class Penetration(unittest.TestCase):
    def test_receipts_cover_every_recorded_contact(self):
        self.assertEqual([(r["core"], r["inputs"], len(r["contacts"])) for r in RUNS],
                         [("BSNESv115+", 910, 4), ("BSNESv115+", 532, 3), ("BSNESv115+", 1005, 13)])
        for run in RUNS:
            for key in ("movie", "domains", "slots", "frames"):
                self.assertRegex(run[key], r"^[0-9A-F]{64}$")
            for c in run["contacts"]:
                hp, remaining = c["hp"]
                amount = c["response"]
                routine, phase, gate = c["before"]
                self.assertEqual(gate, 0)
                self.assertEqual(remaining, hp if amount == 128 else max(0, hp-amount))
                self.assertEqual(c["after"], [4, 0, 1] if amount == 128 else
                                 [8, 0, 1] if remaining else [6, phase, 0])
        first, second, third = [r["contacts"] for r in RUNS]
        self.assertEqual([c["slot"] for c in first], [0x1218, 0x1258, 0x10D8, 0x1158])
        self.assertEqual([c["frame"] for c in second], [318, 353, 355])
        self.assertEqual([c["frame"] for c in third[:9]], list(range(200, 217, 2)))
        self.assertEqual([(c["frame"], c["hp"]) for c in third[-2:]], [(830, [7, 2]), (831, [2, 0])])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_original_receivers_and_all_weapon_columns(self):
        image = load_game("X2")
        for pc, row in [(0x2ADD47, 1), (0x01B4A9, 1), (0x01BBFD, 1), (0x079055, 1),
                        (0x01BDF5, 2), (0x29B174, 2), (0x29AEAB, 3)]:
            self.assertEqual(read(image, pc, 4), bytes([0xA9, row, 0x85, 0x28]))
        self.assertEqual(read(image, 0x2ADD4B, 4), bytes.fromhex("A9 07 85 27"))
        base = 0x06F3A4

        def table(group):
            offset = int.from_bytes(read(image, base+group*2, 2), "little")
            return read(image, base+offset, 38)

        for group, name in enumerate(("One", "Two", "Three"), 1):
            data = COMMON.read_text().split("Class"+name+" =>", 1)[1].split("];", 1)[0]
            self.assertEqual(bytes(map(int, re.findall(r"\d+", data))), table(group))
        for run in RUNS:
            for c in run["contacts"]:
                self.assertEqual(c["response"], table(c["row"])[c["weapon"]])
