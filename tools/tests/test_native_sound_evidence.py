import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
ROMS = ROOT / "XSharp/Assets/ROMs"


@unittest.skipUnless(all((ROMS / name).is_file() for name in ("ShittyDash.mmx", "BestGame.mmx", "ZeroIsJegue.mmx")),
                     "Requires the local supported X1/X2/X3 ROMs; no ROM is distributed with tests.")
class SoundTableEvidenceTests(unittest.TestCase):
    def check_catalog(self, fault):
        catalog = json.loads((ROOT / "AudioExtractor/Data/native-sound-names.json").read_text(encoding="utf-8-sig"))
        entry = next(row for row in catalog if row.get("DataEvidence"))
        if fault == "command":
            entry["Command"] ^= 1
        elif fault == "hash":
            entry["DataEvidence"][0]["Sha256"] = "00" * 32
        elif fault == "call":
            entry["Evidence"] = "818493" # LDA #06 is not the JSL at818495.
        with tempfile.TemporaryDirectory(prefix="xsharp-sound-evidence-") as temporary:
            path = Path(temporary)
            (path / "catalog.json").write_text(json.dumps(catalog), encoding="utf-8")
            result = subprocess.run([sys.executable, str(ROOT / "tools/Export-NativeSoundEvidence.py"),
                                     "--rom-root", str(ROMS), "--catalog", str(path / "catalog.json"),
                                     "--output", str(path / "result.json")], text=True, capture_output=True)
            if fault:
                self.assertNotEqual(0, result.returncode)
                self.assertFalse((path / "result.json").exists())
            else:
                self.assertEqual(0, result.returncode, result.stderr)
                mappings = json.loads((path / "result.json").read_text())["mappings"]
                table_rows = [row for row in mappings if row.get("dataEvidence")]
                self.assertGreaterEqual(len(table_rows), 2)
                for row in table_rows:
                    for evidence in row["dataEvidence"]:
                        self.assertEqual(row["command"], bytes.fromhex(evidence["bytes"])[evidence["commandOffset"]])
                rotor = next(row for row in mappings if row["game"] == "X1" and row["name"] == "Bee Blader Rotor")
                self.assertEqual(0x1C, rotor["command"])
                call, = rotor["calls"]
                self.assertEqual(("82F470", "8088A2"), (call["address"], call["target"]))
                self.assertEqual("A91C22A28880", call["bytes"][28:40])
                jump = next(row for row in mappings if row["game"] == "X1" and row["command"] == 6)
                self.assertEqual(["818495", "818725"], [call["address"] for call in jump["calls"]])
                dash = next(row for row in mappings if row["game"] == "X1" and row["command"] == 8)
                self.assertEqual("X Dash", dash["name"])
                wave = next(row for row in mappings if row["game"] == "X1" and row["command"] == 5)
                self.assertEqual("81A025", wave["calls"][0]["address"])
                self.assertIn("request04", wave["evidenceNotes"])
                dialogue = next(row for row in mappings if row["game"] == "X3" and row["command"] == 30)
                self.assertEqual("00E714", dialogue["calls"][0]["address"])
                self.assertEqual("008579", dialogue["calls"][0]["target"])
                theme = next(row for row in mappings if row["game"] == "X3" and row["command"] == 91)
                self.assertEqual("05C919", theme["calls"][0]["address"])

    def test_preserves_checked_dynamic_command_tables(self):
        self.check_catalog(None)

    def test_rejects_a_sound_id_that_disagrees_with_the_rom_table(self):
        self.check_catalog("command")

    def test_rejects_a_changed_source_table(self):
        self.check_catalog("hash")

    def test_rejects_an_immediate_instruction_mistaken_for_a_queue_call(self):
        self.check_catalog("call")


if __name__ == "__main__":
    unittest.main()
