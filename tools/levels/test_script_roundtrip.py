import io
import json
import unittest
import zipfile

import regenerate_levels as tool


class NativeEventRoundtripTests(unittest.TestCase):
    def setUp(self):
        # X1/04 uses high bits C0 to select player Y <= marker Y. The
        # exported checkpoint entity itself only retains the low six bits.
        self.events = [
            dict(type=2, id=11, subtype=0xC1, x=4192, y=544),
            dict(type=2, id=11, subtype=2, x=7424, y=648),
        ]
        markers = [dict(ClassName="trigger_checkpoint", Properties=dict(
            id=e["subtype"] & 63, origin=dict(x=e["x"], y=e["y"]))) for e in self.events]
        self.runtime = {"level.json": b'{"id":"X1/04","game":"X1","stageId":4}',
                        "events/native.json": json.dumps(self.events).encode(),
                        "entities/entities.json": json.dumps(markers).encode()}

    def validate(self, assets):
        buffer = io.BytesIO()
        tool.write_package(buffer, assets)
        with zipfile.ZipFile(buffer) as compiled:
            tool.validate_editable_roundtrip(self.runtime, compiled, "X1/04")

    def test_event_order_count_and_checkpoint_activation_bits_survive_compilation(self):
        path = "events/native.json"
        self.validate({**self.runtime, path: json.dumps(self.events, indent=2, sort_keys=True).encode()})
        for events in (self.events[::-1], self.events[:-1], self.events + self.events[:1],
                       [{**self.events[0], "subtype": 1}, self.events[1]]):
            with self.subTest(events=events), self.assertRaisesRegex(ValueError, "X1/04.*events/native.json"):
                self.validate({**self.runtime, path: json.dumps(events).encode()})

    def test_native_event_file_cannot_disappear_or_appear_during_compilation(self):
        without = self.runtime.copy()
        del without["events/native.json"]
        with self.assertRaisesRegex(ValueError, "X1/04.*events/native.json"):
            self.validate(without)
        with_events, self.runtime = self.runtime, without
        with self.assertRaisesRegex(ValueError, "X1/04.*events/native.json"):
            self.validate(with_events)

    def test_native_controller_setting_uses_engine_default_and_preserves_explicit_opt_out(self):
        metadata = json.loads(self.runtime["level.json"])
        enabled = json.dumps({**metadata, "nativeControllers": True, "authoring": "XSharp.LevelEditor"}).encode()
        disabled = json.dumps({**metadata, "nativeControllers": False}).encode()
        self.validate({**self.runtime, "level.json": enabled})
        with self.assertRaisesRegex(ValueError, "X1/04.*nativeControllers"):
            self.validate({**self.runtime, "level.json": disabled})
        original = self.runtime.copy()
        self.runtime["level.json"] = disabled
        self.validate(self.runtime)
        with self.assertRaisesRegex(ValueError, "X1/04.*nativeControllers"):
            self.validate(original)


class ScriptRoundtripTests(unittest.TestCase):
    def setUp(self):
        path = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel"
        with zipfile.ZipFile(path) as archive:
            self.runtime = {name: archive.read(name) for name in archive.namelist()
                            if name.startswith("scripts/") or name == "entities/entities.json"}
        self.rows = json.loads(self.runtime["entities/entities.json"])
        self.crossing, = [row for row in self.rows if row["ClassName"] == "trigger_player_crossing"]
        self.scope, = [row for row in self.rows if row["ClassName"] == "logic_script"]
        self.assets = {name: data for name, data in self.runtime.items() if name.startswith("scripts/")}

    def validate(self):
        buffer = io.BytesIO()
        tool.write_package(buffer, {**self.assets, "entities/entities.json": json.dumps(self.rows).encode()})
        with zipfile.ZipFile(buffer) as compiled:
            tool.validate_editable_roundtrip(self.runtime, compiled, "X1/11")

    def test_runtime_outputs_have_resolvable_sources_before_editor_import(self):
        # The editor can synthesize ids. The binary loaded by a game has no such pass.
        packages = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels"
        for path in sorted(packages.glob("*/*.xlevel")):
            with zipfile.ZipFile(path) as archive:
                entities = json.loads(archive.read("entities/entities.json"))
            for entity in entities:
                if not entity.get("Outputs"):
                    continue
                names = [v for k, v in entity["Properties"].items() if k.lower() == "targetname"]
                with self.subTest(level=path.stem, game=path.parent.name, source=entity["ClassName"]):
                    self.assertTrue(entity.get("EditorId") or any(
                        isinstance(v, str) and v.strip() for v in names))

    def test_editor_metadata_and_explicit_output_defaults_do_not_change_connections(self):
        self.crossing["EditorId"] = "d2b7702c-c39c-4cc7-a46d-1bb6401b2607"
        self.crossing["Properties"]["origin"] = {"x": 2816, "y": 624}
        self.crossing["Outputs"][0].update(delay=0, once=False, maxFireCount=None, overrideParameter=False)
        self.validate()

    def test_lost_reordered_or_changed_connections_and_changed_bindings_are_rejected(self):
        outputs = self.crossing["Outputs"]
        for replacement in (outputs[:-1], outputs[::-1], [{**outputs[0], "delay": 0.5}, outputs[1]],
                            [{**outputs[0], "parameter": "OtherFunction"}, outputs[1]]):
            self.crossing["Outputs"] = replacement
            with self.subTest(outputs=replacement), self.assertRaisesRegex(ValueError, "X1/11.*output"):
                self.validate()
        self.crossing["Outputs"] = outputs
        self.scope["Properties"]["script"] = "other"
        with self.assertRaisesRegex(ValueError, "X1/11.*output"):
            self.validate()

    def test_missing_changed_and_added_script_files_or_manifests_are_rejected(self):
        for name in ("scripts/Crossings.lua", "scripts/scripts.json"):
            data = self.assets.pop(name)
            with self.subTest(missing=name), self.assertRaisesRegex(ValueError, name):
                self.validate()
            self.assets[name] = data + b"\n"
            with self.subTest(changed=name), self.assertRaisesRegex(ValueError, name):
                self.validate()
            self.assets[name] = data
        self.assets["scripts/extra.lua"] = b""
        with self.assertRaisesRegex(ValueError, "scripts/extra.lua"):
            self.validate()


if __name__ == "__main__":
    unittest.main()
