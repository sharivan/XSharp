import base64
import io
import json
from pathlib import Path
import unittest
import zipfile

from scenery_programs import validate_scenery_programs


LEVELS = Path(__file__).resolve().parents[2] / "XSharp.LevelSandbox/Assets/Levels/X3"
IMAGE = "animations/scenery.json"
ENTITIES = "entities/entities.json"
EVENTS = "events/native.json"


def read_stage(stage):
    with zipfile.ZipFile(LEVELS / f"{stage:02}.xlevel") as package:
        return {name: package.read(name) for name in (IMAGE, ENTITIES, EVENTS) if name in package.namelist()}


class SceneryProgramTests(unittest.TestCase):
    def check_both(self, entries, stage, error=None):
        # Feed exactly the same data to both checks. Comparing one export
        # against the other alone cannot detect these mutations.
        buffer = io.BytesIO()
        with zipfile.ZipFile(buffer, "w") as archive:
            for path, value in entries.items():
                archive.writestr(path, value)
        with zipfile.ZipFile(buffer) as compiled:
            for product in (entries, compiled):
                with self.subTest(stage=stage, product=type(product).__name__):
                    if error is None:
                        validate_scenery_programs(product, "X3", stage)
                    else:
                        with self.assertRaisesRegex(ValueError, f"X3/{stage:02}.*{error}"):
                            validate_scenery_programs(product, "X3", stage)

    def test_packaged_planes_and_camera_bindings(self):
        for stage in (0, 2, 3):
            entries = read_stage(stage)
            self.check_both(entries, stage)
            # ProjectCompiler materializes missing anchors and writes numeric coordinates.
            rows = json.loads(entries[ENTITIES])
            for row in rows:
                props = row["Properties"]
                if props.get("Image") == IMAGE or props.get("targetname") == "buffalo_turbine":
                    point = props.get("origin", {"x": 0, "y": 0})
                    props["origin"] = {key: float(value) for key, value in point.items()}
            self.check_both({**entries, ENTITIES: json.dumps(rows).encode()}, stage)

    def test_shared_corruption_of_a_single_valid_index(self):
        for stage in (0, 2, 3):
            entries = read_stage(stage)
            plane = json.loads(entries[IMAGE])
            indices = bytearray(base64.b64decode(plane["indices"]))
            indices[0] ^= 1
            plane["indices"] = base64.b64encode(indices).decode()
            self.check_both({**entries, IMAGE: json.dumps(plane).encode()}, stage, "indices")

    def test_exact_dimensions_encoding_and_length(self):
        entries = read_stage(3)
        plane = json.loads(entries.pop(IMAGE))
        self.check_both(entries, 3, IMAGE)
        for change in (dict(width=256, height=512), dict(width=512.0), dict(height=255),
                       dict(indices="!" + plane["indices"]), dict(indices="AA=="), dict(indices=None)):
            self.check_both({**entries, IMAGE: json.dumps(plane | change).encode()}, 3, IMAGE)

    def test_unexpected_planes_and_missing_or_extra_controllers(self):
        plain = read_stage(1)
        self.check_both(plain, 1)
        self.check_both({**plain, IMAGE: read_stage(2)[IMAGE]}, 1, "unexpected")
        for stage in (0, 2, 3):
            entries = read_stage(stage)
            rows = json.loads(entries[ENTITIES])
            actor = next(e for e in rows if e["Properties"].get("Image") == IMAGE)
            for altered in (rows + [actor], [e for e in rows if e is not actor]):
                self.check_both({**entries, ENTITIES: json.dumps(altered).encode()}, stage, "controller")
            actor["Properties"]["Image"] = "animations/missing.json"
            self.check_both({**entries, ENTITIES: json.dumps(rows).encode()}, stage, "Image")

    def test_expected_plane_modes_and_camera_regions(self):
        for stage, field, value in ((0, "BackgroundTileBank", 0), (0, "BackdropRgb", 0),
                                    (2, "FirstTone", 0), (2, "Snowfall", False),
                                    (2, "targetname", "other"), (2, "SpawnOnCameraColumn", False),
                                    (3, "ScrollStep", 2), (3, "Snowfall", True)):
            entries = read_stage(stage)
            rows = json.loads(entries[ENTITIES])
            props = next(e["Properties"] for e in rows if e["Properties"].get("Image") == IMAGE)
            props[field] = value
            self.check_both({**entries, ENTITIES: json.dumps(rows).encode()}, stage, field)
        for stage, field in ((2, "SustainBounds"), (3, "AdditionalBounds")):
            entries = read_stage(stage)
            rows = json.loads(entries[ENTITIES])
            props = next(e["Properties"] for e in rows if e["Properties"].get("Image") == IMAGE)
            props[field]["maxs"]["x"] = 10
            self.check_both({**entries, ENTITIES: json.dumps(rows).encode()}, stage, field)

    def test_intro_parallax_offsets_cannot_drift(self):
        entries = read_stage(0)
        rows = json.loads(entries[ENTITIES])
        props = next(e["Properties"] for e in rows if e["ClassName"] == "env_parallax_plane")
        for field in ("CameraScale", "CameraOffset", "InitialScroll", "BackgroundOffset", "RestoredBackgroundOffset"):
            original = props[field]
            props[field] = {"x": float(original["x"]) + 0.5, "y": original["y"]}
            self.check_both({**entries, ENTITIES: json.dumps(rows).encode()}, 0, field)
            props[field] = original

    def test_snow_placements_and_turbine_shutdown(self):
        entries = read_stage(2)
        rows = json.loads(entries[ENTITIES])
        turbine = next(e for e in rows if e["Properties"].get("targetname") == "buffalo_turbine")
        original = turbine["Outputs"][0]
        for field, value in (("target", "other"), ("input", "Reset"), ("output", "OnSpawn"), ("delay", 1)):
            turbine["Outputs"] = [original | {field: value}]
            self.check_both({**entries, ENTITIES: json.dumps(rows).encode()}, 2, "buffalo_turbine")
        turbine["Outputs"] = [original]
        turbine["Properties"]["id"] = 0x25
        self.check_both({**entries, ENTITIES: json.dumps(rows).encode()}, 2, "buffalo_turbine")
        turbine["Properties"]["id"] = 0x24
        snow = next(e["Properties"] for e in rows if e["Properties"].get("Image") == IMAGE)
        snow["origin"]["x"] = 3968.5
        self.check_both({**entries, ENTITIES: json.dumps(rows).encode()}, 2, "placement")
        events = json.loads(entries[EVENTS])
        next(e for e in events if e["type"] == 2 and e["id"] == 3)["x"] += 1
        self.check_both({**entries, EVENTS: json.dumps(events).encode()}, 2, "events/native")
