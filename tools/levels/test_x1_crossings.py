import json
from pathlib import Path
import unittest
import zipfile

from hooks import x1_crossings


class CrossingTests(unittest.TestCase):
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
