import hashlib
import json
import os
from pathlib import Path
import unittest
import extract_native_event_handlers as source

ROOT = Path(__file__).resolve().parents[2]
RECEIPT = ROOT / "docs/levels/native-event-handlers-source.json"
NAMES = {"X1": "ShittyDash.mmx", "X2": "BestGame.mmx", "X3": "ZeroIsJegue.mmx"}
ROMS = {g: Path(os.environ.get("XSHARP_TEST_ROM_" + g, str(ROOT / "XSharp/Assets/ROMs" / n))) for g, n in NAMES.items()}


class NativeEventHandlersTests(unittest.TestCase):
    @unittest.skipUnless(all(p.is_file() for p in ROMS.values()), "Provide all supported trilogy ROMs.")
    def test_splitter_dispatch_precedes_camera_test_and_conditional_rearm(self):
        receipts = json.loads((RECEIPT.parent / "native-spatial-triggers-source.json").read_text())
        for game in receipts["games"]:
            name = game["game"]
            data = ROMS[name].read_bytes()
            if len(data) % 32768 == 512:
                data = data[512:]
            self.assertEqual(game["romSha1"], hashlib.sha1(data).hexdigest().upper())

            def code(address, count):
                start = ((address >> 16) & 127) * 32768 + (address & 32767)
                return data[start:start + count]

            entry = {"X1": 0x83FD7B, "X2": 0x01FD1F, "X3": 0x39BF8D}[name]
            body = code(entry, 22)
            self.assertEqual(0xFC, body[7])  # JSR (dispatch table,X)
            self.assertEqual(0x22, body[10])
            self.assertEqual(bytes.fromhex("90 04 22"), body[14:17])  # BCC past rearm JSL
            bounds = code(int.from_bytes(body[11:14], "little"), 33)
            rearm = code(int.from_bytes(body[17:20], "little"), 28)
            digest = ("8f349d253088565a818685203525fd593573631f57bd854097ba15896c94db8f" if name == "X1"
                      else "b52162a45364ecb793fdbfc88c9f341e566cca55c5d5e72ff3fbdac11580d6eb")
            self.assertEqual(digest, hashlib.sha256(bounds + rearm).hexdigest())

    @unittest.skipUnless(ROMS["X1"].is_file(), "Provide the supported X1 ROM.")
    def test_x1_palette_exception_is_the_pre_stage_dispatch_state(self):
        import csv
        data = ROMS["X1"].read_bytes()
        bank = data[len(data) % 32768:][:32768]

        def check(address, expected):
            code = bytes.fromhex(expected)
            start = address - 0x8000
            self.assertEqual(code, bank[start:start + len(code)])

        check(0x953F, "A6 D2 7C 44 95 50 95 79 95 76 99")
        check(0x9589, "A6 D3 7C 8E 95")
        check(0x95A4, "1B 99")
        check(0x961E, "AD 7A 1F 18 69 0D 8D 7A 1F 20 D7 BA AD 7A 1F 18 69 F3 8D 7A 1F")
        check(0x996D, "A9 04 85 D2 64 D3 64 D4 60")
        check(0x9976, "A6 D3 7C 7B 99 89 99 30 9A 6A 9A")
        with (ROOT / "docs/parity/pause-menus/x1-full-timing.csv").open() as stream:
            row = next(csv.DictReader(stream))
            self.assertEqual(("opening", "4", "4"), (row["transition"], row["d2"], row["d3"]))

    def test_unreviewed_rom_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "Unsupported ROM"):
            source.extract(bytes(32768))

    def test_retained_directories_and_known_shared_roots_have_explicit_scope(self):
        data = json.loads(RECEIPT.read_text())
        self.assertIn("no semantic", data["scope"])
        expected = {"X1": ("80F5B0", "83FD7B"), "X2": ("80F838", "01FD1F"), "X3": ("80F6CF", "39BF8D")}
        self.assertEqual(41, sum(len(game["levels"]) for game in data["games"]))
        for game in data["games"]:
            self.assertEqual(expected[game["game"]][0], game["directory"])
            raw = bytes.fromhex(game["directoryBytes"])
            self.assertEqual(70, len(raw)); self.assertEqual(35, len(game["handlers"]))
            self.assertEqual(game["directorySha256"], hashlib.sha256(raw).hexdigest().upper())
            self.assertEqual({expected[game["game"]][1]}, {h["entry"] for h in game["handlers"] if 0x15 <= int(h["eventId"], 16) <= 0x1A})
            self.assertTrue(all(h["semanticReview"] == "pending" for h in game["handlers"]))
        x1 = next(g for g in data["games"] if g["game"] == "X1")
        self.assertEqual("82FB6D", x1["handlers"][15]["entry"])
        x2 = next(g for g in data["games"] if g["game"] == "X2")
        self.assertEqual("04DDB0", x2["handlers"][18]["entry"])

    @unittest.skipUnless(all(p.is_file() for p in ROMS.values()), "Provide all supported trilogy ROMs.")
    def test_supported_roms_and_imported_events_regenerate_the_inventory(self):
        data = json.loads(RECEIPT.read_text())
        for expected in data["games"]:
            game = expected["game"]
            self.assertEqual(expected, source.extract(ROMS[game].read_bytes(), (ROOT / "XSharp.LevelSandbox/Assets/Levels" / game).glob("*.xlevel")))


if __name__ == "__main__":
    unittest.main()
