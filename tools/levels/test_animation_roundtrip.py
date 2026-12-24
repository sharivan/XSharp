import hashlib
import io
import json
import os
from pathlib import Path
import unittest
import zipfile

import regenerate_levels as tool


class AnimationRoundtripTests(unittest.TestCase):
    def setUp(self):
        self.runtime = self.read("X2/08")
        self.assets = dict(self.runtime)
        self.rows = json.loads(self.runtime["entities/entities.json"])

    @staticmethod
    def read(identity):
        path = tool.ROOT / f"XSharp.LevelSandbox/Assets/Levels/{identity}.xlevel"
        return tool.stage_events(path)

    def validate(self):
        buffer = io.BytesIO()
        self.assets["entities/entities.json"] = json.dumps(self.rows).encode()
        tool.write_package(buffer, self.assets)
        with zipfile.ZipFile(buffer) as compiled:
            tool.validate_editable_roundtrip(self.runtime, compiled, "X2/08")

    def test_program_payload_and_asset_inventory_survive_compilation(self):
        name = "animations/palette-22.json"
        self.assets.pop(name)
        with self.assertRaisesRegex(ValueError, name):
            self.validate()
        self.assets[name] = self.runtime[name]
        self.assets["animations/extra.json"] = b"{}"
        with self.assertRaisesRegex(ValueError, "animations/extra.json"):
            self.validate()
        del self.assets["animations/extra.json"]
        for key in ("Duration", "Colors", "LoopFrame"):
            program = json.loads(self.runtime[name])
            if key == "LoopFrame":
                program[key] = -1
            elif key == "Colors":
                program["Frames"][0][key][1] ^= 1
            else:
                program["Frames"][0][key] += 1
            self.assets[name] = json.dumps(program).encode()
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, name):
                self.validate()

    def test_animation_controller_order_properties_and_coordinates(self):
        for row in self.rows:
            p = row["Properties"]
            if "origin" in p:
                p["origin"] = {k: float(v) for k, v in p["origin"].items()}
        self.validate()
        for name, key in (("env_palette_animation", "InitialDelay"), ("env_shake", "Period"),
                          ("env_background_scroll", "Speed"), ("trigger_change_dynamic_property", "forward")):
            props = next(e["Properties"] for e in self.rows if e["ClassName"] == name and key in e["Properties"])
            saved = props.pop(key)
            with self.subTest(name=name), self.assertRaisesRegex(ValueError, name):
                self.validate()
            props[key] = saved
        positions = [i for i, e in enumerate(self.rows) if e["ClassName"] == "env_palette_animation"]
        first, last = positions[0], positions[-1]
        self.rows[first], self.rows[last] = self.rows[last], self.rows[first]
        with self.assertRaisesRegex(ValueError, "env_palette_animation"):
            self.validate()

    def test_camera_trigger_keeps_its_box_limits_and_extensions(self):
        props = next(e["Properties"] for e in self.rows if e["ClassName"] == "trigger_camera_lock")
        box = props["boudingBox"]
        box["origin"] = {k: float(v) for k, v in box["origin"].items()}
        self.validate()
        for target, key, value in ((props, "MinimumX", 16), (box["maxs"], "x", "99"),
                                   (props, "extensions", [{"x": 16, "y": 0}])):
            with self.subTest(key=key):
                saved = target[key]
                target[key] = value
                with self.assertRaisesRegex(ValueError, "trigger_camera_lock"):
                    self.validate()
                target[key] = saved

    def test_every_referenced_frame_matches_the_revision_checked_source(self):
        games = json.loads(tool.CONFIG.read_text())["games"]
        total = 0
        for game, profile in games.items():
            path = os.environ.get("XSHARP_TEST_ROM_" + game)
            if not path:
                self.skipTest("Source image not configured for " + game)
            data = Path(path).read_bytes()
            image = data[512:] if len(data) % 32768 == 512 else data
            self.assertEqual(hashlib.sha1(image).hexdigest().upper(), profile["sha1"])
            for stage in range(profile.get("eventStreams", profile["stages"])):
                identity = f"{game}/{stage:02}"
                with self.subTest(stage=identity):
                    entries = self.read(identity)
                    tool.validate_palette_programs(entries, game, stage, image)
                    total += sum(len(json.loads(v)["Frames"]) for k, v in entries.items()
                                 if k.startswith(("animations/palette-", "animations/gator-sunset.", "animations/fortress-progress.")))
        self.assertEqual(total, 1036)

    def test_fortress_progress_sequence_is_bound_to_the_player_and_source(self):
        with zipfile.ZipFile(tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel") as archive:
            entries = {k: archive.read(k) for k in archive.namelist()}
        path = "animations/fortress-progress.json"
        self.assertIn(path, list(entries))
        for field, invalid in (("HorizontalStep", 127), ("UseControllerSlot", False), ("Respawnable", True),
                               ("SpawnOnCameraColumn", False), ("RequireLivingPlayer", True), ("StartFrame", 1)):
            rows = json.loads(entries["entities/entities.json"])
            actor, = [r["Properties"] for r in rows if r["Properties"].get("Program") == path]
            actor[field] = invalid
            with self.subTest(field=field), self.assertRaisesRegex(ValueError, "fortress"):
                tool.validate_identity({**entries, "entities/entities.json": json.dumps(rows).encode()}, "X1", 10)
        rows = [row for row in json.loads(entries["entities/entities.json"])
                if row["Properties"].get("Program") != path]
        with self.assertRaisesRegex(ValueError, "Palette animation placements"):
            tool.validate_identity({**entries, "entities/entities.json": json.dumps(rows).encode()}, "X1", 10)

    def test_fortress_progress_rejects_mutated_color_or_transfer(self):
        source = os.environ.get("XSHARP_TEST_ROM_X1")
        if not source:
            self.skipTest("Source image not configured for X1")
        entries = self.read("X1/10")
        path = "animations/fortress-progress.json"
        rom = Path(source).read_bytes()
        image = rom[len(rom) % 32768:]
        program = json.loads(entries[path])
        program["Frames"][8]["Colors"][15] ^= 1
        with self.assertRaisesRegex(ValueError, "frame 8 colors"):
            tool.validate_palette_programs({**entries, path: json.dumps(program).encode()}, "X1", 10, image)
        for offset in (0x301D9, 0x304C3, 0x304C6, 0x304C7):
            damaged = bytearray(image)
            damaged[offset] ^= 1
            with self.subTest(offset=offset), self.assertRaisesRegex(ValueError, "fortress"):
                tool.validate_palette_programs(entries, "X1", 10, damaged)

    def test_gator_sunset_needs_the_controller_bank_even_after_hooks(self):
        with zipfile.ZipFile(tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel") as archive:
            entries = {k: archive.read(k) for k in archive.namelist()}
        sunset = [row["Properties"] for row in self.rows
                  if row["Properties"].get("Program") == "animations/gator-sunset.json"]
        self.assertEqual(5, len(sunset))
        for row in sunset:
            row.pop("UseControllerSlot", None)
        for value in (None, True, False):
            if value is not None:
                sunset[-1]["UseControllerSlot"] = value
            entries["entities/entities.json"] = json.dumps(self.rows).encode()
            with self.subTest(value=value):
                if value is False:
                    with self.assertRaisesRegex(ValueError, "controller slot"):
                        tool.validate_identity(entries, "X2", 8)
                else:
                    tool.validate_identity(entries, "X2", 8)

    def test_palette_coordinates_must_equal_the_native_placement_without_rounding(self):
        with zipfile.ZipFile(tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel") as archive:
            entries = {k: archive.read(k) for k in archive.namelist()}
        tool.validate_identity(entries, "X2", 8)
        p = next(row["Properties"] for row in self.rows if row["ClassName"] == "env_palette_animation")
        p["origin"]["x"] = float(p["origin"]["x"]) + 0.5
        entries["entities/entities.json"] = json.dumps(self.rows).encode()
        with self.assertRaisesRegex(ValueError, "Palette animation placements"):
            tool.validate_identity(entries, "X2", 8)

    def test_unreferenced_palette_program_is_not_counted_as_verified(self):
        entries = {"entities/entities.json": b"[]", "animations/scenery.json": b"{}"}
        tool.validate_palette_programs(entries, "X3", 0, b"")
        entries["animations/palette-00.json"] = b"{}"
        with self.assertRaisesRegex(ValueError, "X3/00.*palette-00"):
            tool.validate_palette_programs(entries, "X3", 0, b"")

    def test_source_check_rejects_corruption_even_if_both_products_match(self):
        image = bytearray(0x40000)
        # X2 program 0, two frames, relative jump to the second frame.
        image[0x28000:0x28002] = bytes.fromhex("00 81")
        image[0x28100:0x2810b] = bytes.fromhex("0A 01 02 20 81 03 22 81 00 FC FF")
        image[0x28120:0x28124] = bytes.fromhex("34 12 78 56")
        image[0x36e5b:0x36e63] = bytes.fromhex("00 00 10 00 00 00 10 00")
        name = "animations/palette-00.json"
        program = dict(FirstColor=5, LoopFrame=1, Frames=[dict(Duration=2, Colors=[0x1234]),
                                                         dict(Duration=3, Colors=[0x5678])])
        props = dict(Program=name, ActivationBounds=dict(origin=dict(x=0, y=0), mins=dict(x=0, y=0),
                                                        maxs=dict(x=16, y=16)))

        def check():
            rows = [dict(ClassName="env_palette_animation", Properties=props)]
            tool.validate_palette_programs({"entities/entities.json": json.dumps(rows).encode(),
                                            name: json.dumps(program).encode()}, "X2", 1, image)
        check()
        for obj, key, value in [(program, "LoopFrame", 0), (program, "FirstColor", 4),
                                (program["Frames"][0], "Duration", 3), (program["Frames"][1], "Colors", [1]),
                                (props["ActivationBounds"]["maxs"], "x", 15)]:
            with self.subTest(key=key):
                saved = obj[key]
                obj[key] = value
                with self.assertRaisesRegex(ValueError, "X2/01.*palette-00"):
                    check()
                obj[key] = saved
