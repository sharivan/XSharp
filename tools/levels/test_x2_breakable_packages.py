"""Check shipped X2 packages against native placements and the reviewed presets."""
import json
from pathlib import Path
import unittest
import zipfile

ROOT = Path(__file__).resolve().parents[2]


class X2BreakablePackageTests(unittest.TestCase):
    def test_all_reviewed_placements_have_semantic_receivers_and_updated_catalog_hashes(self):
        import hashlib
        config = json.loads((ROOT / "tools/levels/x2-breakables.json").read_text())
        profiles = {p["actor"]: p for p in config["profiles"]}
        catalog = {p["id"]: p for p in json.loads((ROOT / "XSharp.LevelSandbox/Assets/Levels/catalog.json").read_text())["levels"]}
        counts = {100: 0, 102: 0}
        for stage in range(13):
            path = ROOT / f"XSharp.LevelSandbox/Assets/Levels/X2/{stage:02}.xlevel"
            self.assertEqual(hashlib.sha256(path.read_bytes()).hexdigest().upper(), catalog[f"X2/{stage:02}"]["sha256"])
            with zipfile.ZipFile(path) as archive:
                events = json.loads(archive.read("events/native.json"))
                entities = json.loads(archive.read("entities/entities.json"))
                metadata = json.loads(archive.read("level.json"))
            self.assertEqual(config["sourceSha1"], metadata["sourceSha1"])
            receivers = [e["Properties"] for e in entities if e["ClassName"] == "func_breakable"]
            expected = [e for e in events if e["type"] == 3 and e["id"] in profiles]
            self.assertEqual(len(expected), len(receivers))
            for event in expected:
                matches = [r for r in receivers if (float(r["origin"]["x"]), float(r["origin"]["y"])) == (event["x"], event["y"])]
                self.assertEqual(1, len(matches))
                actual = matches[0]
                self.assertNotIn("id", actual)
                self.assertNotIn("subid", actual)
                profile = profiles[event["id"]]
                properties = {**profile["properties"], **profile.get("variants", {}).get(str(event["subtype"]), {})}
                for name, value in properties.items():
                    self.assertEqual(value, actual[name], f"X2/{stage:02} {event}: {name}")
                counts[event["id"]] += 1
        self.assertEqual({100: 17, 102: 14}, counts)


if __name__ == "__main__":
    unittest.main()
