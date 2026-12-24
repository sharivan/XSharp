import io
import json
import unittest
import zipfile
from copy import deepcopy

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

    def test_level_identity_spawn_and_default_resource_selectors_survive_compilation(self):
        metadata = dict(game="X1", stageId=4, id="X1/04", spawn=dict(x=20, y=10),
                        objectTile=1, backgroundTile=2, palette=3, checkpointTeleportTimers=True)
        self.runtime["level.json"] = json.dumps(metadata).encode()
        rebuilt = dict(metadata, name="04", authoring="XSharp.LevelEditor")
        self.validate({**self.runtime, "level.json": json.dumps(rebuilt).encode()})
        for key, value in (("game", "X2"), ("stageId", 3), ("id", "X1/03"), ("spawn", dict(x=19, y=10)),
                           ("objectTile", 2), ("backgroundTile", 1), ("palette", 0),
                           ("checkpointTeleportTimers", False)):
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, "X1/04.*level.json"):
                self.validate({**self.runtime, "level.json": json.dumps({**rebuilt, key: value}).encode()})

    def test_checkpoint_state_and_dynamic_resource_bindings_survive_compilation(self):
        checkpoint = "checkpoints/checkpoints.json"
        # ProjectCompiler omits an empty checkpoint collection.
        self.runtime[checkpoint] = b"[]"
        self.validate({k: v for k, v in self.runtime.items() if k != checkpoint})
        for path, value, changed in (
                (checkpoint, [dict(id=0, palette=1)], [dict(id=0, palette=2)]),
                ("resources/index.json", [dict(objectTile=0, path=None)], [dict(objectTile=1, path=None)]),
                ("layouts/variants.json", [dict(weapon="A")], [dict(weapon="B")]),
                ("layouts/palette-variant.json", dict(weapon="A"), dict(weapon="B"))):
            self.runtime[path] = json.dumps(value).encode()
            self.validate({**self.runtime, path: json.dumps(value, indent=2, sort_keys=True).encode()})
            without = {k: v for k, v in self.runtime.items() if k != path}
            with self.subTest(missing=path), self.assertRaisesRegex(ValueError, path):
                self.validate(without)
            with self.subTest(changed=path), self.assertRaisesRegex(ValueError, path):
                self.validate({**self.runtime, path: json.dumps(changed).encode()})
            del self.runtime[path]
            with self.subTest(added=path), self.assertRaisesRegex(ValueError, path):
                self.validate({**self.runtime, path: json.dumps(value).encode()})

    def test_resource_snapshot_contents_survive_zip_normalization(self):
        def snapshot(value):
            buffer = io.BytesIO()
            with zipfile.ZipFile(buffer, "w") as archive:
                archive.writestr(zipfile.ZipInfo("data.json", (2025, 5, 4, 0, 0, 0)), value)
            return buffer.getvalue()

        path = "resources/snapshots/example.xlevel"
        self.runtime[path] = snapshot(b"[]")
        self.validate(self.runtime)
        with self.assertRaisesRegex(ValueError, path):
            self.validate({**self.runtime, path: snapshot(b"[1]")})
        with self.assertRaisesRegex(ValueError, path):
            self.validate({k: v for k, v in self.runtime.items() if k != path})


class EditableEntityRoundtripTests(unittest.TestCase):
    def setUp(self):
        self.target = "D6E357A5-5FBA-46C0-B6E5-B9BA633CF96F"
        self.rows = [
            dict(ClassName="func_breakable", Properties=dict(origin=dict(x="12.5", y="40"), targetname="wall"),
                 Outputs=[dict(id="5f321ba6-f4f8-418a-a283-3897270dd037", output="OnBreak",
                               target=self.target, input="Print")]),
            dict(ClassName="point_console", EditorId=self.target, Properties=dict(message="done")),
            dict(ClassName="original_object", Properties=dict(id=7, subid=2, origin=dict(x=24, y=40))),
            dict(ClassName="func_capsule", Properties=dict(Game="X1", Part="Body", Enhanced=False)),
            dict(ClassName="func_capsule", Properties=dict(Game="X1", Part="Arms", Enhanced=False)),
        ]

    def validate(self, rows):
        path = "entities/entities.json"
        buffer = io.BytesIO()
        tool.write_package(buffer, {path: json.dumps(rows).encode()})
        with zipfile.ZipFile(buffer) as compiled:
            tool.validate_editable_roundtrip({path: json.dumps(self.rows).encode()}, compiled, "X1/04")

    def test_editor_ids_numeric_anchors_and_default_positions_are_equivalent(self):
        rows = deepcopy(self.rows)
        rows[0]["Properties"]["origin"] = dict(x=12.5, y=40)
        rows[0]["EditorId"] = "b25a2c8e-f633-45e0-a663-1c97069627bd"
        rows[0]["Outputs"][0].update(id=self.rows[0]["Outputs"][0]["id"].upper(), delay=0.0,
                                      parameter="", once=False, maxFireCount=None, overrideParameter=False)
        rows[1]["EditorId"] = self.target.lower()
        rows[3].update(EditorClassName="func_capsule", Outputs=[])
        rows[3]["Properties"]["origin"] = dict(x=0, y=0)
        self.validate(rows)

    def test_selector_alias_and_output_identity_errors_identify_the_changed_row(self):
        rows = deepcopy(self.rows)
        rows[2]["EditorClassName"] = "editor_alias"
        with self.assertRaisesRegex(ValueError, "X1/04.*entity 2.*editor_alias"):
            self.validate(rows)
        for value in (None, "invalid", "78b7ae99-db26-4cba-9344-7303633bd9f0"):
            rows = deepcopy(self.rows)
            output = rows[0]["Outputs"][0]
            if value is None:
                del output["id"]
            else:
                output["id"] = value
            with self.subTest(value=value), self.assertRaisesRegex(ValueError, "X1/04.*entity 0.*output"):
                self.validate(rows)

    def test_guid_target_cannot_be_removed_or_reassigned(self):
        for value in (None, "34d1de12-a401-4569-8562-1197b87d3fea"):
            rows = deepcopy(self.rows)
            if value is None:
                del rows[1]["EditorId"]
            else:
                rows[1]["EditorId"] = value
            with self.subTest(value=value), self.assertRaisesRegex(ValueError, "X1/04.*(EditorId|output)"):
                self.validate(rows)

    def test_every_entity_keeps_its_class_placement_and_typed_runtime_properties(self):
        for row, key, value in ((1, "message", "changed"), (2, "subid", 3),
                                (2, "origin", dict(x=24.5, y=40)), (3, "Enhanced", True),
                                (3, "Enhanced", 0), (4, "Part", "Body")):
            rows = deepcopy(self.rows)
            rows[row]["Properties"][key] = value
            with self.subTest(row=row, key=key, value=value), self.assertRaisesRegex(
                    ValueError, f"X1/04.*{rows[row]['ClassName']}.*entity {row}"):
                self.validate(rows)

    def test_coincident_entities_cannot_be_dropped_duplicated_reordered_or_reclassified(self):
        rows = self.rows
        for changed in (rows[:-1], rows + rows[-1:], rows[:-2] + rows[-2:][::-1],
                        rows[:-1] + [{**rows[-1], "ClassName": "func_breakable"}]):
            with self.subTest(rows=changed), self.assertRaisesRegex(ValueError, "X1/04.*entity"):
                self.validate(changed)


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
