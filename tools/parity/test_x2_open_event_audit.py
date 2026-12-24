"""Static source and placement checks for the five reviewed X2 type 2 selectors."""
import hashlib
import json
import os
from pathlib import Path
import struct
import unittest
import zipfile


ROOT = Path(__file__).resolve().parents[2]
ROM = Path(os.environ.get("XSHARP_TEST_ROM_X2", ROOT / "XSharp/Assets/ROMs/BestGame.mmx"))
SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"
ROOTS = {
    "05": ("80F897", "01FAE6"), "07": ("80F8A1", "04DC11"),
    "0E": ("80F8C0", "03F615"), "0F": ("80F8C5", "03F6F5"),
    "11": ("80F8CB", "04DD70"),
}


class X2OpenEventAuditTests(unittest.TestCase):
    def test_reviewed_roots_and_native_indices(self):
        inventory = ROOT / "docs/levels/native-event-handlers-source.json"
        games = json.loads(inventory.read_text(encoding="utf-8-sig"))["games"]
        game = next(item for item in games if item["game"] == "X2")
        self.assertEqual((SHA1, "80F838"), (game["romSha1"], game["directory"]))
        self.assertEqual(ROOTS, {h["eventId"]: (h["trampoline"], h["entry"])
                                 for h in game["handlers"] if h["eventId"] in ROOTS})
        expected = {
            0: [(20, 5, 4560, 640), (34, 5, 5472, 832), (38, 7, 5552, 912), (45, 7, 6352, 912)],
            6: [(4, 17, 128, 640), (78, 17, 2712, 880), (86, 17, 3168, 880)],
            7: [(32, 14, 1536, 4784), (37, 14, 1696, 5312), (97, 15, 6112, 384)],
        }
        for level in game["levels"]:
            stage = level["stage"]
            rows = expected.get(stage, [])
            self.assertEqual([(f"{key:02X}", "00", x, y) for _, key, x, y in rows],
                             [(p["eventId"], p["sourceParameter"], p["x"], p["y"])
                              for p in level["placements"] if p["eventId"] in ROOTS])
            if not rows:
                continue
            with zipfile.ZipFile(ROOT / f"XSharp.LevelSandbox/Assets/Levels/X2/{stage:02}.xlevel") as package:
                events = json.loads(package.read("events/native.json"))
            self.assertEqual([(*row, 0) for row in rows],
                             [(e["index"], e["id"], e["x"], e["y"], e["subtype"]) for e in events
                              if e["type"] == 2 and f"{e['id']:02X}" in ROOTS])
            if stage == 6:
                indices = [e["subtype"] for e in events if e["type"] == 3 and e["id"] == 0x40]
                self.assertEqual(sorted(indices), sorted([*range(18), *range(10, 18)]))


@unittest.skipUnless(ROM.is_file(), "Provide the supported X2 source ROM.")
class X2OpenEventOperandTests(unittest.TestCase):
    def setUp(self):
        data = ROM.read_bytes()
        self.rom = data[512:] if len(data) % 32768 == 512 else data
        self.assertEqual(SHA1, hashlib.sha1(self.rom).hexdigest().upper())

    def read(self, address, count):
        start = (address >> 16 & 127) * 32768 + (address & 32767)
        return self.rom[start:start + count]

    def test_overdrive_axes_exit_and_interrupted_rise(self):
        self.assertEqual(struct.unpack("<3H", self.read(0x06F176, 6)), (1600, 5936, 256))
        self.assertEqual(self.read(0x03F630, 14), bytes.fromhex("AD E0 09 C9 80 04 E2 20 B0 04 5C 5C DB 00"))
        self.assertEqual(self.read(0x03F6D9, 8), bytes.fromhex("A0 02 AD DD 09 DD 76 F1"))
        self.assertEqual(self.read(0x03F7A6, 8), bytes.fromhex("A0 01 AD E0 09 DD 7A F1"))
        self.assertEqual(self.read(0x03F66A, 3), bytes.fromhex("9C 3A 1F"))
        self.assertEqual(self.read(0x03F739, 3), bytes.fromhex("1E A9 01"))
        for address in (0x03F659, 0x03F729):
            self.assertEqual(self.read(address, 2), bytes((0xA9, 20)))
        self.assertEqual(self.read(0x03F68C, 0x49), self.read(0x03F759, 0x49))
        self.assertEqual(self.read(0x03F699, 2), struct.pack("<H", 256))
        for address in (0x03F6A5, 0x03F6BD):
            self.assertEqual(self.read(address, 4), bytes.fromhex("22 19 E0 00"))
        self.assertEqual(self.read(0x03F6D0, 4), bytes.fromhex("22 09 E0 00"))

    def test_constructor_counts_group_before_exit_and_ice_table(self):
        for address, child in ((0x01FAF1, 3), (0x04DC1C, 6)):
            self.assertEqual(self.read(address, 4), bytes((0xA9, child, 0x85, 0x0A)))
        self.assertEqual(self.read(0x01F78D, 2), bytes((0xA9, 120)))
        self.assertEqual(self.read(0x04DB4D, 6), bytes.fromhex("FC 5A DB 20 FA DB"))
        self.assertEqual(self.read(0x04DBB6, 2), bytes((0xC9, 5)))
        self.assertEqual(self.read(0x04DBBA, 8), bytes.fromhex("A9 2C 85 0E A9 01 85 0F"))
        self.assertEqual(self.read(0x04DD8E, 2), bytes((0xA2, 17)))
        self.assertEqual(self.read(0x04DD9B, 9), bytes.fromhex("A2 22 BD 7C F1 9F B0 CD 7F"))


if __name__ == "__main__":
    unittest.main()
