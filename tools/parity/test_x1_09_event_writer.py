"""Static X1/09 source checks. See docs/levels/x1-09-event-writer.md."""
import hashlib
import json
import os
from pathlib import Path
import unittest
import zipfile


ROOT = Path(__file__).resolve().parents[2]
IMAGE = Path(os.environ.get("XSHARP_TEST_ROM_X1", ROOT / "XSharp/Assets/ROMs/ShittyDash.mmx"))


class FortressPackage(unittest.TestCase):
    def test_placements_and_dynamic_actor(self):
        with zipfile.ZipFile(ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel") as archive:
            events = json.loads(archive.read("events/native.json"))
        self.assertEqual([(37, 1, 0x41, 0), (45, 3, 0x66, 6), (47, 2, 0x0C, 0), (48, 3, 0x67, 0)],
                         [(e["index"], e["type"], e["id"], e["subtype"]) for e in events
                          if e["index"] in (37, 45, 47, 48)])
        self.assertFalse(any(e["type"] == 3 and e["id"] == 0x69 for e in events))


@unittest.skipUnless(IMAGE.is_file(), "Provide X1 USA 1.0 via XSHARP_TEST_ROM_X1.")
class FortressSource(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        data = IMAGE.read_bytes()
        cls.rom = data[len(data) % 32768:]
        if hashlib.sha1(cls.rom).hexdigest() != "449a00631208fbcc8d58209e66d0d488674b7fb1":
            raise unittest.SkipTest("This review covers X1 USA 1.0 only.")

    def check(self, address, hex_bytes):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        expected = bytes.fromhex(hex_bytes)
        self.assertEqual(expected, self.rom[offset:offset + len(expected)], f"at ${address:06X}")

    def test_dispatch_and_allocation(self):
        self.check(0x80D556, "A5 0A 0A AA 7C F3 F8")
        for actor, stub, entry in ((0x66, 0xFBC5, 0x88D1B1), (0x67, 0xFBCA, 0x83E7E1),
                                   (0x69, 0xFBD4, 0x88DAD3)):
            self.check(0x80F8F3 + 2 * actor, stub.to_bytes(2, "little").hex())
            self.check(0x800000 | stub, "22" + entry.to_bytes(3, "little").hex() + "60")
        self.check(0x88E422, "A9 69 85 0A 22 7D 82 82 A9 41 85 0A")
        self.check(0x83EF28, "A9 66 9D 0A 00 A9 08 9D 0B 00")
        self.check(0x88D60E, "A9 0A 8D 08 1F 22 87 B0 80")
        self.check(0x80B09A, "A2 10 8E 40 00")
        self.check(0x80B127, "9C 40 00")
        self.check(0x88D661, "AD 40 00 D0 0B A9 08 85 03 EE 42 1F 22 08 D8 88")
        self.check(0x88D808, "22 21 83 82 D0 16 FE 00 00 A9 69 9D 0A 00")
        self.check(0x88D818, "A9 30 0B 9D 05 00 A9 9B 05 9D 08 00")

    def test_window_flag_writer_and_reentry(self):
        self.check(0x83E931, "A9 01 8D 7D 1F")
        self.check(0x83E7EC, "AD 7D 1F C9 03 F0 18 C9 02 D0 18")
        self.check(0x83E804, "20 1F EF 22 08 D8 88 5C 98 83 82")
        self.check(0x88DB19, "AD 7D 1F C9 02 D0 0B A9 08 85 02 A9 2E 85 0C")
        self.check(0x88DB36 + 6, "D9 DB")
        self.check(0x88DB68, "A9 1A 8D 08 00 22 4A F7 83")
        self.check(0x88DBBF, "A9 1B 8D 08 00 22 4A F7 83")
        self.check(0x83F75B, "A9 80 0C 2C 1F")
        self.check(0x83F623, "A9 80 1C 2C 1F")
        self.check(0x88DBD9, "AD 2C 1F 30 0B A9 08 85 02 A9 02 8D 7D 1F 64 0C")
        self.check(0x88D7F8, "A9 03 8D 7D 1F")

    def test_camera_exit_precedes_latched_request(self):
        self.check(0x80F5B0 + 2 * 0x0C, "32 F6")
        self.check(0x80F632, "22 BA EB 88 60")
        self.check(0x88EBBA, "C2 20 AD AD 0B C9 80 0A 90 0A A9 00 0F 8D 60 1E 5C 98 83 82")
        self.check(0x88EBCE, "E2 20 AD 7D 1F C9 02 D0 0F A6 01 D0 0B E6 01")
        self.check(0x88EBDD, "A9 0A 8D 08 1F 5C 87 B0 80 6B")


if __name__ == "__main__":
    unittest.main()
