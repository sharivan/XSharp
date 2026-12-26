import json
import unittest
from unittest.mock import patch

import regenerate_levels as tool


class X1SceneryTransitions(unittest.TestCase):
    def rows(self, stage):
        package = tool.stage_events(tool.ROOT / f"XSharp.LevelSandbox/Assets/Levels/X1/{stage:02}.xlevel")
        native = json.loads(package["events/native.json"])
        entities = json.loads(package["entities/entities.json"])
        tool.validate_marker_order(native, entities, "X1", stage)
        receivers = [r for r in entities if r["ClassName"] == "env_background_follow"]
        markers = [r for r in entities if r["ClassName"] == "env_background_transition"]
        self.assertEqual(1, len(receivers))
        self.assertEqual(2 if stage == 5 else 1, len(markers))
        for marker in markers:
            self.assertEqual(receivers[0]["Properties"]["targetname"], marker["Properties"]["Target"])
            self.assertLess(entities.index(receivers[0]), entities.index(marker))
        return native, entities, receivers[0]["Properties"], [m["Properties"] for m in markers]

    def test_airport_entrances_remember_opposite_initial_bands(self):
        native, entities, follow, markers = self.rows(5)
        self.assertEqual("HalfX,Hold", follow["CheckpointModes"])
        for marker, initial in zip(markers, ("Following", "Rising")):
            self.assertEqual(initial, marker["InitialBand"])
            self.assertTrue(marker["RiseAbove"])
            self.assertFalse(marker["HideDuringRise"])
            self.assertEqual("HalfX", marker["FollowMode"])
            self.assertEqual(1280, marker["MinimumY"])
            for key, wrong in dict(InitialBand="None", RiseAbove=False, HideDuringRise=True,
                                   MinimumY=1279, FollowMode="Half", HiddenTicks=20).items():
                with self.subTest(key=key, initial=initial), patch.dict(marker, {key: wrong}), self.assertRaises(ValueError):
                    tool.validate_marker_order(native, entities, "X1", 5)

    def test_power_plant_requires_the_camera_interval_and_two_page_sequence(self):
        native, entities, follow, (marker,) = self.rows(6)
        self.assertEqual("Half,Half,Half", follow["CheckpointModes"])
        self.assertEqual((2816, 3104, 768), (marker["MinimumX"], marker["MaximumX"], marker["MinimumY"]))
        for key, wrong in dict(BandMode="Horizontal", MinimumX=2817, MaximumX=3105, MinimumY=767,
                               FirstPage=dict(x=256, y=1024), SecondPage=dict(x=256, y=0), RisePixels=128,
                               RiseStep=15, HiddenTicks=20, Target="missing").items():
            with self.subTest(key=key), patch.dict(marker, {key: wrong}), self.assertRaises(ValueError):
                tool.validate_marker_order(native, entities, "X1", 6)


if __name__ == "__main__":
    unittest.main()
