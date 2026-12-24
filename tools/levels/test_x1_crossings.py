import json
from pathlib import Path
import unittest
import zipfile

import regenerate_levels as tool
from hooks import x1_crossings


class CrossingTests(unittest.TestCase):
    @staticmethod
    def published_entries(stage):
        path = tool.ROOT / f"XSharp.LevelSandbox/Assets/Levels/X1/{stage:02}.xlevel"
        with zipfile.ZipFile(path) as archive:
            return {name: archive.read(name) for name in archive.namelist()
                    if name.startswith(("scripts/", "animations/")) or name in (
                        "level.json", "events/native.json", "entities/entities.json",
                        "checkpoints/checkpoints.json", "resources/index.json", "layouts/variants.json")}

    def test_regeneration_accepts_reviewed_crossing_actions(self):
        for stage in (5, 9, 10, 11):
            with self.subTest(stage=stage):
                tool.validate_identity(self.published_entries(stage), "X1", stage)

    def test_regeneration_requires_the_bound_crossing_script_and_lock(self):
        stage = 11
        entries = self.published_entries(stage)
        rows = json.loads(entries["entities/entities.json"])
        lock, = [row for row in rows if row["ClassName"] == "trigger_camera_lock"
                 and row["Properties"].get("targetname") == "fortress_blend_lock"]
        action, = [output for output in lock["Outputs"] if output["output"] == "OnApplyLimits"]
        action["parameter"] = "DisableFortressBlend"
        for change in ({"scripts/scripts.json": b"[]"}, {"scripts/Crossings.lua": b""},
                       {"entities/entities.json": json.dumps(rows).encode()}):
            with self.subTest(change=list(change)):
                with self.assertRaisesRegex(ValueError, "(?i)crossing"):
                    tool.validate_identity({**entries, **change}, "X1", stage)

    def test_regeneration_rejects_miswired_airport_crossings(self):
        entries = self.published_entries(5)
        # Both callbacks exist. Only RemoveFirstGroup belongs to the return
        # crossing on each of the four camera rows at X=256.
        self.assertIn(b"function RemoveSecondGroup()", entries["scripts/Crossings.lua"])
        for change in ("wrong return", "shifted row", "duplicate output"):
            with self.subTest(change=change):
                rows = json.loads(entries["entities/entities.json"])
                trigger, = [row for row in rows if row["ClassName"] == "trigger_player_crossing"
                            and row["Properties"]["origin"] == {"x": 256, "y": 864}]
                backward, = [o for o in trigger["Outputs"] if o["output"] == "OnBackward"]
                self.assertEqual("RemoveFirstGroup", backward["parameter"])
                if change == "wrong return":
                    backward["parameter"] = "RemoveSecondGroup"
                elif change == "shifted row":
                    trigger["Properties"]["origin"]["y"] += 0.5
                else:
                    trigger["Outputs"].append({**backward, "id": "0a11bb28-a774-4142-a7f9-1bf51ba29ce5"})
                damaged = {**entries, "entities/entities.json": json.dumps(rows).encode()}
                with self.assertRaisesRegex(ValueError, "(?i)crossing"):
                    tool.validate_identity(damaged, "X1", 5)

    def test_published_directional_outputs_and_script_targets(self):
        root = Path(__file__).resolve().parents[2] / "XSharp.LevelSandbox/Assets/Levels/X1"
        ids = set()
        for stage, count in [(5, 10), (9, 2), (10, 2), (11, 1)]:
            with self.subTest(stage=stage), zipfile.ZipFile(root / f"{stage:02}.xlevel") as archive:
                entities = json.loads(archive.read("entities/entities.json"))
                triggers = [e for e in entities if e["ClassName"] == "trigger_player_crossing"]
                self.assertEqual(count, len(triggers))
                scripts = json.loads(archive.read("scripts/scripts.json"))
                script, = [s for s in scripts if s["id"] == f"X1/{stage:02}/crossings"]
                source = archive.read(script["file"]).decode()
                scope, = [e for e in entities if e["ClassName"] == "logic_script"
                          and e["Properties"]["script"] == script["id"]]
                for trigger in triggers:
                    props = trigger["Properties"]
                    self.assertNotIn("subid", props)
                    self.assertEqual("vertical", props["orientation"].lower())
                    outputs = {o["output"]: o for o in trigger["Outputs"]}
                    self.assertEqual({"OnForward", "OnBackward"}, outputs.keys())
                    for o in outputs.values():
                        self.assertEqual(scope["Properties"]["targetname"], o["target"])
                        self.assertEqual("CallScriptFunction", o["input"])
                        self.assertIn("function " + o["parameter"] + "()", source)
                        ids.add(o["id"])
                    x = int(props["origin"]["x"])
                    forward = {256: "CreateFirstGroup", 944: "RemoveFirstGroup",
                               1600: "CreateSecondGroup", 3424: "RemoveSecondGroup",
                               2816: "DisableFortressBlend"}.get(x)
                    if stage in (9, 10):
                        forward = ("Create" if x == (1024 if stage == 9 else 208) else "Remove") + "FortressGroup"
                    self.assertEqual(forward, outputs["OnForward"]["parameter"])
                    self.assertNotEqual(forward, outputs["OnBackward"]["parameter"])
        self.assertEqual(30, len(ids))

    def test_blend_follows_named_lock_when_moved(self):
        def lock(x, name):
            return {"ClassName": "trigger_camera_lock", "Properties": {
                "targetname": name, "boudingBox": {"origin": {"x": x, "y": 656}}}}
        entries = {"level.json": b'{"id":"X1/11"}',
                   "entities/entities.json": json.dumps([lock(1664, "ordinary"), lock(1800, "fortress_blend_lock")]),
                   "events/native.json": b'[{"type":2,"id":4,"subtype":11,"x":2816,"y":624}]'}
        x1_crossings.apply(entries, Path("."))
        ordinary, blend = json.loads(entries["entities/entities.json"])[:2]
        self.assertNotIn("Outputs", ordinary)
        self.assertEqual("OnApplyLimits", blend["Outputs"][0]["output"])
        self.assertEqual("EnableFortressBlend", blend["Outputs"][0]["parameter"])

    def test_hook_keeps_existing_scripts_and_skips_implemented_actions(self):
        entries = {"level.json": b'{"id":"X1/05"}', "entities/entities.json": b"[]",
                   "scripts/scripts.json": b'[{"id":"existing"}]',
                   "events/native.json": b'[{"type":2,"id":4,"subtype":1}]'}
        x1_crossings.apply(entries, Path("."))
        self.assertEqual(b"[]", entries["entities/entities.json"])
        entries["events/native.json"] = b'[{"type":2,"id":4,"subtype":3,"x":256,"y":864}]'
        other = entries.copy()
        for package in (entries, other):
            x1_crossings.apply(package, Path("."))
        self.assertEqual(entries, other)
        self.assertEqual("existing", json.loads(entries["scripts/scripts.json"])[0]["id"])
