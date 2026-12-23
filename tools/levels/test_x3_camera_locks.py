import json
from pathlib import Path
import unittest
import zipfile

from regenerate_levels import stage_events


class CameraLocks(unittest.TestCase):
    def test_coincident_background_and_palette_markers_keep_both_native_orders(self):
        import regenerate_levels as tool

        root = Path(__file__).resolve().parents[2] / "XSharp.LevelSandbox/Assets/Levels/X3"
        with zipfile.ZipFile(root / "00.xlevel") as package:
            events = json.loads(package.read("events/native.json"))
            entities = json.loads(package.read("entities/entities.json"))
        for x, y, ids in [(3392, 1376, [4, 0x1A]), (4160, 1632, [0x1A, 4])]:
            with self.subTest(x=x, y=y):
                self.assertEqual(ids, [e["id"] for e in events if e["type"] == 2 and (e["x"], e["y"]) == (x, y)])
                a, b = [i for i, e in enumerate(entities)
                        if e["ClassName"] in ("trigger_background_scroll", "trigger_change_dynamic_property")
                        and tuple(float(e["Properties"]["origin"][k]) for k in "xy") == (x, y)]
                reordered = entities.copy()
                reordered[a], reordered[b] = reordered[b], reordered[a]
                with self.assertRaisesRegex(ValueError, "camera marker order mismatch"):
                    tool.validate_marker_order(events, reordered, "X3", 0)

    def test_x3_streamed_markers_follow_source_row_order(self):
        import regenerate_levels as tool

        root = Path(__file__).resolve().parents[2] / "XSharp.LevelSandbox/Assets/Levels/X3"
        for stage in range(15):
            with self.subTest(stage=stage):
                package = stage_events(root / f"{stage:02}.xlevel")
                events = json.loads(package["events/native.json"])
                entities = json.loads(package["entities/entities.json"])
                tool.validate_marker_order(events, entities, "X3", stage)
                if stage == 2:
                    index = next(i for i, e in enumerate(entities) if e["ClassName"] == "logic_camera_group")
                    entities.insert(0, entities.pop(index))
                    with self.assertRaisesRegex(ValueError, "camera marker order mismatch"):
                        tool.validate_marker_order(events, entities, "X3", stage)

    def test_x3_overlapping_camera_edges(self):
        from itertools import combinations

        root = Path(__file__).resolve().parents[2] / "XSharp.LevelSandbox/Assets/Levels/X3"
        pairs = conflicts = 0
        for stage in range(15):
            with self.subTest(stage=stage):
                package = stage_events(root / f"{stage:02}.xlevel")
                locks = []
                for entry in json.loads(package["entities/entities.json"]):
                    if entry["ClassName"] != "trigger_camera_lock":
                        continue
                    props = entry["Properties"]
                    box = props.get("boundingBox") or props["boudingBox"]
                    rect = [int(box["origin"][axis]) + int(box[key][axis])
                            for axis in "xy" for key in ("mins", "maxs")]
                    edges = {k: props[k] for k in ("MinimumX", "MaximumX", "MinimumY", "MaximumY") if k in props}
                    locks.append((rect, edges))
            for (a, first), (b, second) in combinations(locks, 2):
                if all(max(a[k], b[k]) < min(a[k+1], b[k+1]) for k in (0, 2)):
                    pairs += 1
                    conflicts += any(first[k] != second[k] for k in first.keys() & second.keys())
            if stage == 1:
                active = [e for (left, right, top, bottom), e in locks if left <= 1600 < right and top <= 576 < bottom]
                self.assertCountEqual([(1280, 2304), (None, 1792)],
                                      [(e.get("MinimumX"), e["MaximumX"]) for e in active])
        self.assertEqual((26, 10), (pairs, conflicts))

    def test_camera_entry_points_reconstruct_original_coordinates(self):
        import regenerate_levels as tool

        root = Path(__file__).resolve().parents[2] / "XSharp.LevelSandbox/Assets/Levels"
        for game, count in (("X2", 13), ("X3", 15)):
            for stage in range(count):
                with self.subTest(game=game, stage=stage):
                    package = stage_events(root / game / f"{stage:02}.xlevel")
                    events = json.loads(package["events/native.json"])
                    entities = json.loads(package["entities/entities.json"])
                    expected = [(e["x"], e["y"]) for e in events if e["type"] == 2 and e["id"] == 0]
                    actual = []
                    for entry in entities:
                        if entry["ClassName"] != "trigger_camera_lock":
                            continue
                        props = entry["Properties"]
                        box = props.get("boundingBox") or props["boudingBox"]
                        self.assertIn("CameraEntryOffset", props)
                        actual.append(tuple(int(box["origin"][key]) + int(props["CameraEntryOffset"][key])
                                            for key in ("x", "y")))
                    self.assertEqual(expected, actual)
                    tool.validate_marker_order(events, entities, game, stage)
