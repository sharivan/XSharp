import hashlib
import json
import unittest
import extract_x1_basic_buster as source


class BasicBusterSourceTests(unittest.TestCase):
    def test_native_normal_movement_precedes_its_stored_speed_cap(self):
        data = json.loads(source.OUTPUT.read_text())
        spans = {span["address"]: bytes.fromhex(span["bytes"]) for span in data["source"]}
        # Right calls the accelerator/mover, then loads0600 and compares/stores1A.
        self.assertEqual(bytes.fromhex("22958182C220A90006C51A1002851A"), spans["81A21E"][0x58:0x67])
        # Left uses the signed counterpart before loading FA00 (-0600).
        self.assertEqual(bytes.fromhex("22748182C220A900FAC51A3002851A"), spans["81A21E"][0x45:0x54])
        self.assertEqual(1600, data["normalMotion"]["maximumDisplacement"])
        self.assertEqual(1536, data["normalMotion"]["storedMaximum"])
        for span in data["source"]:
            raw = bytes.fromhex(span["bytes"])
            self.assertEqual(span["length"], len(raw))
            self.assertEqual(span["sha256"], hashlib.sha256(raw).hexdigest().upper())
        self.assertEqual(9, len(data["animations"]))

    def test_unknown_revision_is_rejected_before_decoding(self):
        with self.assertRaisesRegex(ValueError, "revision"):
            source.extract(bytes(32768))

    @unittest.skipUnless((source.ROOT / "XSharp/Assets/ROMs/ShittyDash.mmx").is_file(), "Supported source ROM unavailable")
    def test_supported_rom_regenerates_all_retained_code_and_scripts(self):
        path = source.OUTPUT
        self.assertNotIn(b"\r", path.read_bytes())
        self.assertEqual(json.loads(path.read_text()), source.extract((source.ROOT / "XSharp/Assets/ROMs/ShittyDash.mmx").read_bytes()))


if __name__ == "__main__":
    unittest.main()
