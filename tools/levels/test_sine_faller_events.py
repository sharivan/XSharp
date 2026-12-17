"""X1 event 05 is a recurring emitter, independent of enemy placement 10."""
import json
from pathlib import Path
import unittest
import zipfile

ROOT = Path(__file__).resolve().parents[2]


class SineFallerEventTests(unittest.TestCase):
    def test_all_emitters_match_pinned_placements(self):
        receipt = json.loads((ROOT / "docs/levels/native-event-handlers-source.json").read_text())
        x1 = next(g for g in receipt["games"] if g["game"] == "X1")
        for level in x1["levels"]:
            with self.subTest(stage=level["stage"]):
                path = ROOT / f"XSharp.LevelSandbox/Assets/Levels/X1/{level['stage']:02}.xlevel"
                with zipfile.ZipFile(path) as package:
                    entities = json.loads(package.read("entities/entities.json"))
                markers = [e["Properties"] for e in entities if e["ClassName"] == "logic_sine_faller_spawner"]
                self.assertCountEqual([(e["x"], e["y"]) for e in level["placements"] if e["eventId"] == "05"],
                                      [(int(p["origin"]["x"]), int(p["origin"]["y"])) for p in markers])
                self.assertTrue(all("subid" not in p for p in markers))
