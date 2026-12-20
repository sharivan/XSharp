import io
import json
import unittest
import zipfile

import regenerate_levels as tool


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
