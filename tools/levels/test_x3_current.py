import json
from pathlib import Path
import unittest
import zipfile


class CurrentTests(unittest.TestCase):
    def test_current_strips_are_contiguous_and_independently_switchable(self):
        path = Path(__file__).resolve().parents[2] / "XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel"
        with zipfile.ZipFile(path) as package:
            entities = json.loads(package.read("entities/entities.json"))
            strips = [e["Properties"] for e in entities
                      if e["ClassName"] == "trigger_push"]
            motors = [e for e in entities
                      if e["ClassName"] == "func_breakable" and e["Properties"].get("targetname", "").endswith("_current_motor")]
        source, = [e["Properties"] for e in entities if e["ClassName"] == "env_current_particles"]
        self.assertEqual((3008, 4352), (source["MinimumPlayerX"], source["MaximumPlayerX"]))
        self.assertEqual(("upper_current", "lower_current"), (source["UpperCurrent"], source["LowerCurrent"]))
        self.assertEqual(2, len(motors))
        for motor in motors:
            props = motor["Properties"]
            self.assertEqual({"gravity_well:normal": "0", "gravity_well:charged": "0",
                              "ride_armor:punch": "16", "ride_armor:dash_punch": "16",
                              "ride_armor:drill": "16", "ride_armor:hawk": "16", "ride_armor:frog": "16"},
                             dict(rule.split("=") for rule in props["WeaponDamage"].split(";")))
            connection, patch, shutdown, restore, shake = motor["Outputs"]
            self.assertEqual(5, len({o["id"] for o in motor["Outputs"]}))
            self.assertEqual(("OnBreakEffects", "terrain_shake", "StartShake"),
                             (shake["output"], shake["target"], shake["input"]))
            self.assertEqual("-16,-16;16,-4;-20,8;24,16", props["ExplosionOffsets"])
            for event, original, restored in (("OnRestoreDestruction", connection, shutdown),
                                              ("OnRestoreBroken", patch, restore)):
                self.assertEqual((event, original["input"], original["target"], 0),
                                 (restored["output"], restored["input"], restored["target"], restored.get("delay", 0)))
            self.assertEqual(("OnBreak", props["targetname"] + "_patch", "Apply", 4),
                             (patch["output"], patch["target"], patch["input"], patch["delay"] * 60))
            self.assertFalse(props["ReplaceMapOnBreak"])
            self.assertEqual(("OnBreak", props["targetname"].removesuffix("_motor"), "Disable"),
                             (connection["output"], connection["target"], connection["input"]))
            receiver, = [e for e in entities if e["ClassName"] == "env_map_patch"
                         and e["Properties"]["targetname"] == patch["target"]]
            self.assertEqual(10, len(receiver["Properties"]["MapReplacements"].split(";")))
        self.assertEqual(12, len(strips))
        for name, top in [("upper_current", 1088), ("lower_current", 1152)]:
            regions = []
            for p in strips:
                if p["targetname"] != name:
                    continue
                box = p["Hitbox"]
                self.assertTrue(p["OnlyMoving"])
                self.assertTrue(p["DisplaceAfterCamera"])
                self.assertEqual("WallJump, WallSlide, GroundArmFiring", p["ExcludedStates"])
                self.assertEqual(top, box["origin"]["y"])
                self.assertEqual(64, box["maxs"]["y"])
                self.assertEqual(0, p["Push"]["y"])
                x = box["origin"]["x"]
                regions.append((x, x + box["maxs"]["x"], p["Push"]["x"]))
            self.assertEqual([(3200, 3328, -0.25), (3328, 3584, -0.5), (3584, 3712, -1),
                              (3712, 3840, -2), (3840, 3968, -4), (3968, 4026, -8)], sorted(regions))
