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
