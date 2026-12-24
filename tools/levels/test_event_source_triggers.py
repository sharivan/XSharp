import hashlib
import json
import os
from pathlib import Path
import unittest
import zipfile

import regenerate_levels as tool


ROOT = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3"
PROFILE = json.loads(tool.CONFIG.read_text())["games"]["X3"]
ROM = Path(os.environ.get("XSHARP_TEST_ROM_X3", tool.ROOT / "XSharp/Assets/ROMs" / PROFILE["rom"]))


def stage_entries(path):
    with zipfile.ZipFile(path) as archive:
        return {key: archive.read(key) for key in archive.namelist()
                if key in ("level.json", "entities/entities.json", "checkpoints/checkpoints.json",
                           "layouts/variants.json", "events/native.json", "events/vile-alive.json")
                or key.startswith("animations/")}


def changed_route(entries, stage, edit):
    if stage == 11:
        rows = json.loads(entries["entities/entities.json"])
        edit(rows)
        return {**entries, "entities/entities.json": json.dumps(rows).encode()}
    route = json.loads(entries["events/vile-alive.json"])
    edit(route["entities"])
    return {**entries, "events/vile-alive.json": json.dumps(route).encode()}


class EventSourceTriggerTests(unittest.TestCase):
    def setUp(self):
        self.entries = stage_entries(ROOT / "11.xlevel")

    def test_each_route_needs_one_background_driver_and_its_checkpoint_modes(self):
        tool.validate_identity(self.entries, "X3", 11)
        for stage in (11, 14):
            for change in ("remove", "duplicate", "wrong mode"):
                def edit(rows):
                    driver, = [row for row in rows if row["ClassName"] == "env_background_follow"]
                    if change == "remove":
                        rows.remove(driver)
                    elif change == "duplicate":
                        rows.append(driver)
                    else:
                        props = driver["Properties"]
                        modes = props["CheckpointModes"].split(",")
                        modes[-1] = "Full" if modes[-1] != "Full" else "Half"
                        props["CheckpointModes"] = ",".join(modes)

                with self.subTest(stage=stage, change=change):
                    damaged = changed_route(self.entries, stage, edit)
                    with self.assertRaisesRegex(ValueError, f"X3/{stage}.*background"):
                        tool.validate_identity(damaged, "X3", 11)

    @unittest.skipUnless(ROM.is_file(), "Provide the X3 ROM.")
    def test_directional_actions_are_validated_before_both_products_can_inherit_a_mistake(self):
        raw = ROM.read_bytes()
        image = raw[len(raw) % 32768:]
        self.assertEqual(PROFILE["sha1"], hashlib.sha1(image).hexdigest().upper())
        for path in sorted(ROOT.glob("*.xlevel")):
            with self.subTest(package=path.name):
                tool.validate_identity(stage_entries(path), "X3", int(path.stem), image)

        for stage in (11, 14):
            for key in ("Orientation", "BackwardOffset", "ForwardOffset", "BackwardMode", "ForwardMode"):
                def edit(rows):
                    # The second crossing is specific to the Vile-alive stream.
                    props = [row["Properties"] for row in rows if row["ClassName"] == "trigger_background_scroll"][-1]
                    if key == "Orientation":
                        props[key] = "Vertical" if props[key] == "Horizontal" else "Horizontal"
                    elif key.endswith("Mode"):
                        props[key] = "Full" if props[key] != "Full" else "Half"
                    else:
                        axis = "x" if key == "ForwardOffset" else "y"
                        props[key][axis] = float(props[key][axis]) + 0.5

                with self.subTest(stage=stage, key=key):
                    damaged = changed_route(self.entries, stage, edit)
                    with self.assertRaisesRegex(ValueError, f"X3/{stage}.*background"):
                        tool.validate_identity(damaged, "X3", 11, image)


if __name__ == "__main__":
    unittest.main()
