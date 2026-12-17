import json
from pathlib import Path
import unittest
import zipfile


class CameraLocks(unittest.TestCase):
    def test_x3_camera_entry_points_reconstruct_original_coordinates(self):
        root = Path(__file__).resolve().parents[2] / "XSharp.LevelSandbox/Assets/Levels/X3"
        for stage in range(15):
            with self.subTest(stage=stage), zipfile.ZipFile(root / f"{stage:02}.xlevel") as package:
                events = json.loads(package.read("events/native.json"))
                expected = [(e["x"], e["y"]) for e in events if e["type"] == 2 and e["id"] == 0]
                actual = []
                for entry in json.loads(package.read("entities/entities.json")):
                    if entry["ClassName"] != "trigger_camera_lock":
                        continue
                    props = entry["Properties"]
                    box = props.get("boundingBox") or props["boudingBox"]
                    self.assertIn("CameraEntryOffset", props)
                    actual.append(tuple(int(box["origin"][key]) + int(props["CameraEntryOffset"][key])
                                        for key in ("x", "y")))
                self.assertCountEqual(expected, actual)
