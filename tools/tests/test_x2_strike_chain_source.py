import hashlib
from pathlib import Path
import tempfile
import unittest

from tools.parity.extract_x2_strike_chain_source import ROOT, SHA1, extract


class StrikeChainSourceTests(unittest.TestCase):
    def test_rejects_unknown_revision_before_emitting_a_receipt(self):
        with tempfile.TemporaryDirectory(prefix="xsharp-chain-source-") as directory:
            path = Path(directory) / "unsupported.sfc"
            path.write_bytes(bytes(32768))
            before = path.read_bytes()
            with self.assertRaises(ValueError):
                extract(path)
            self.assertEqual(before, path.read_bytes())
            self.assertEqual([path], list(Path(directory).iterdir()))

    @unittest.skipUnless((ROOT / "XSharp/Assets/ROMs/BestGame.mmx").is_file(), "Requires the supported local X2 ROM.")
    def test_native_bindings_costs_palettes_and_raw_sources_are_reproducible(self):
        rom = ROOT / "XSharp/Assets/ROMs/BestGame.mmx"
        packet = extract(rom)
        self.assertEqual(packet, extract(rom))
        self.assertEqual(SHA1, packet["romSha1"])
        self.assertEqual((12, "019816", 1024, 16), tuple(packet["ordinary"].values()))
        self.assertEqual((21, "01A6A4", 1536, 18), tuple(packet["charged"].values()))
        self.assertEqual(128, packet["energy"]["ordinaryInitial"])
        self.assertEqual(0, packet["energy"]["chargedAdditional"])
        self.assertEqual(128, packet["energy"]["chargedInitial"])
        self.assertEqual((128,16), (packet["energy"]["ordinaryImpact"],packet["energy"]["chargedImpact"]))
        self.assertEqual([0x4C, 0x10C], [p["resource"] for p in packet["palettes"]])
        self.assertEqual([176, 144], [p["cgramColor"] for p in packet["palettes"]])
        for span in packet["source"]:
            raw = bytes.fromhex(span["bytes"])
            self.assertEqual(span["length"], len(raw))
            self.assertEqual(span["sha256"], hashlib.sha256(raw).hexdigest().upper())
        self.assertEqual(11, packet["graphics"]["selectors"])


if __name__ == "__main__":
    unittest.main()
