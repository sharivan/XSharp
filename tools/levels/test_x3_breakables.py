import json
from pathlib import Path
import unittest
import zipfile


class GroupBreakables(unittest.TestCase):
    def test_receivers_are_unique_and_apply_their_own_delayed_patch(self):
        root = Path(__file__).resolve().parents[2] / "XSharp.LevelSandbox/Assets/Levels/X3"
        for stage, indices in [(1, range(8)), (2, range(8, 16)), (3, [20]), (6, [21, 22, 23]), (8, [19])]:
            with self.subTest(stage=stage), zipfile.ZipFile(root / f"{stage:02}.xlevel") as package:
                entities = json.loads(package.read("entities/entities.json"))
                blocks = [e for e in entities if e["ClassName"] == "func_breakable"]
                self.assertCountEqual([f"terrain_{i}" for i in indices], [b["Properties"]["targetname"] for b in blocks])
                for block in blocks:
                    props = block["Properties"]
                    name = props["targetname"]
                    index = int(name.split("_")[1])
                    self.assertEqual(15 if index in (20, 22, 23) else 10, props["StartingHealth"])
                    self.assertEqual(index in (4, 5), "SecondaryBounds" in props)
                    self.assertFalse(props["ReplaceMapOnBreak"])
                    action, restore, shake = block["Outputs"]
                    self.assertEqual(("OnBreakEffects", "terrain_shake", "StartShake"),
                                     (shake["output"], shake["target"], shake["input"]))
                    self.assertEqual(3, len({o["id"] for o in block["Outputs"]}))
                    self.assertNotEqual(action["id"], restore["id"])
                    self.assertEqual(("OnRestoreBroken", name + "_patch", "Apply", 0),
                                     (restore["output"], restore["target"], restore["input"], restore["delay"]))
                    self.assertEqual(("OnBreak", name + "_patch", "Apply", 4),
                                     (action["output"], action["target"], action["input"], action["delay"] * 60))
                    patch, = [e["Properties"] for e in entities if e["ClassName"] == "env_map_patch"
                              and e["Properties"]["targetname"] == action["target"]]
                    self.assertEqual(props["origin"], patch["origin"])
                    if index == 8:
                        self.assertEqual("-24,-24,0;-24,-8,26;-24,8,27;-8,-24,0;-8,-8,26;-8,8,28;8,-24,0;8,-8,32;8,8,31",
                                         patch["MapReplacements"])
