import hashlib
import json
import os
from pathlib import Path
import unittest
import extract_x2_stage07_presentation as source

ROOT = Path(__file__).resolve().parents[2]
RECEIPT = ROOT / "docs/parity/native-level-animation/x2-stage07-overlay-source.json"
ROM = Path(os.environ.get("XSHARP_TEST_ROM_X2", str(ROOT / "XSharp/Assets/ROMs/BestGame.mmx")))
ROM_X1 = Path(os.environ.get("XSHARP_TEST_ROM_X1", str(ROOT / "XSharp/Assets/ROMs/ShittyDash.mmx")))


class Stage07PresentationSourceTests(unittest.TestCase):
    def test_unsupported_source_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "supported X2"):
            source.extract(bytes(32768))

    def test_retained_palette_and_source_spans_have_explicit_scope_and_identity(self):
        data = json.loads(RECEIPT.read_text())
        self.assertEqual(source.SHA1, data["romSha1"])
        self.assertEqual([2560, 5312], data["policy"]["activationX"])
        self.assertEqual([1472, 7392], data["policy"]["presenceX"])
        self.assertFalse(data["policy"]["requiresLivingPlayer"])
        self.assertEqual(5, data["palette"]["FirstColor"])
        self.assertEqual([5, 5, 5], [f["Duration"] for f in data["palette"]["Frames"]])
        self.assertIn("not full overlay", data["scope"])
        for span in data["spans"]:
            raw = bytes.fromhex(span["bytes"])
            self.assertEqual(span["length"], len(raw))
            self.assertEqual(span["sha256"], hashlib.sha256(raw).hexdigest().upper())

    @unittest.skipUnless(ROM.is_file(), "Provide the supported X2 source ROM.")
    def test_supported_rom_regenerates_every_retained_byte_and_program(self):
        self.assertEqual(json.loads(RECEIPT.read_text()), source.extract(ROM.read_bytes()))

    @unittest.skipUnless(ROM.is_file() and ROM_X1.is_file(), "Provide the supported X1/X2 source ROMs.")
    def test_additional_controller_call_receipts_match_pinned_source_spans(self):
        data = json.loads((RECEIPT.parent / "additional-palette-calls-source.json").read_text())
        roms = {"X1": ROM_X1.read_bytes(), "X2": ROM.read_bytes()}
        for game, raw in roms.items():
            if len(raw) % 32768 == 512:
                raw = raw[512:]
            self.assertEqual(data["romSha1"][game], hashlib.sha1(raw).hexdigest().upper())
            roms[game] = raw
        for hit in data["hits"]:
            def read(address, size):
                at = (address >> 16 & 127) * 32768 + (address & 32767)
                return roms[hit["game"]][at:at + size]
            raw = read(int(hit["spanAddress"], 16), hit["spanLength"])
            self.assertEqual(hit["spanBytes"], raw.hex().upper())
            self.assertEqual(hit["spanSha256"], hashlib.sha256(raw).hexdigest().upper())
            for call in hit["initializations"]:
                self.assertEqual(bytes([0xA9, int(call["program"], 16)]), read(int(call["site"], 16) - 2, 2))


if __name__ == "__main__":
    unittest.main()
