"""Verify boss door associations against the original foreground tables."""
import hashlib
import json
from pathlib import Path
import struct
import unittest
import zipfile

from regenerate_levels import stage_events

ROOT = Path(__file__).resolve().parents[2]
LEVELS = ROOT / "XSharp.LevelSandbox/Assets/Levels"


class BossDoorTests(unittest.TestCase):
    def test_penguin_patterns_without_original_assets(self):
        with zipfile.ZipFile(LEVELS / "X1/08.xlevel") as archive:
            entities = json.loads(archive.read("entities/entities.json"))
        doors = [e["Properties"] for e in entities if e["ClassName"] == "boss_door"]
        right = [0x177, 0x1B0, 0x20B]
        self.assertEqual([d["OpeningMaps"] for d in doors], [right * 2, [0x176, 0x207, 0x209] + right])
        for door in doors:
            self.assertEqual(door["ClosingMaps"], [0x172, 0x173, 0x174] * 2)

    def test_generated_projects_match_runtime_and_reference_valid_maps(self):
        sources = LEVELS.parent / "LevelSources"
        if not sources.exists():
            self.skipTest("Generated editable sources unavailable")
        for level in LEVELS.glob("*/*.xlevel"):
            project = sources / level.parent.name / level.stem / (level.stem + ".xproject")
            if not project.exists():
                continue
            data = json.loads(project.read_text(encoding="utf-8-sig"))
            with zipfile.ZipFile(level) as archive:
                entities = json.loads(archive.read("entities/entities.json"))
                maps = json.loads(archive.read("tilemaps/ForegroundTilemap.json"))["maps"]
            source = [e["properties"] for e in data["entities"] if e["className"] == "boss_door"]
            runtime = [e["Properties"] for e in entities if e["ClassName"] == "boss_door"]
            self.assertEqual(len(source), len(runtime), level)
            for original, compiled in zip(source, runtime):
                for key in ("OpeningMaps", "ClosingMaps"):
                    self.assertEqual(original[key], compiled[key], level)
                    self.assertTrue(all(0 <= value < len(maps) for value in compiled[key]), level)
                for key in ("origin", "Style", "Orientation", "secondDoor", "FinalSound",
                            "MaximumScroll", "PostCloseHoldFrames"):
                    self.assertEqual(original.get(key), compiled.get(key), level)

    def test_horizontal_hatch_and_special_rooms_match_closed_foreground(self):
        for game, stages, event_id, counts in [
            ("X2", [0], 0x06, [1]),
            ("X3", range(1, 9), 0x11, [4, 2, 3, 4, 2, 3, 3, 4]),
        ]:
            for stage, count in zip(stages, counts):
                with zipfile.ZipFile(LEVELS / game / f"{stage:02}.xlevel") as archive:
                    events = json.loads(archive.read("events/native.json"))
                    entities = json.loads(archive.read("entities/entities.json"))
                    layout = json.loads(archive.read("layouts/layouts.json"))[0]["scenes"]
                    scenes = json.loads(archive.read("scenes/scenes.json"))
                    blocks = json.loads(archive.read("blocks/blocks.json"))
                    maps = json.loads(archive.read("tilemaps/ForegroundTilemap.json"))["maps"]
                sites = [e for e in events if (e["type"], e["id"]) == (0, event_id)]
                self.assertEqual(len(sites), count)

                def map_at(x, y):
                    scene = layout[y // 256][x // 256]
                    block = scenes[scene]["blocks"][y // 32 % 8][x // 32 % 8]
                    return blocks[block]["maps"][y // 16 % 2][x // 16 % 2]

                for site in sites:
                    with self.subTest(game=game, stage=stage, event=site["index"]):
                        doors = [e["Properties"] for e in entities if e["ClassName"] == "boss_door"
                                 and all(float(e["Properties"]["origin"][k]) == site[k] for k in "xy")]
                        self.assertEqual(len(doors), 1)
                        door = doors[0]
                        self.assertFalse(door["secondDoor"])
                        if game == "X2":
                            self.assertEqual(door["Orientation"], "HORIZONTAL")
                            self.assertTrue(door["FinalSound"])
                            self.assertEqual(door["MaximumScroll"], 1296)
                        else:
                            self.assertEqual(door["Style"], "Room")
                            hold = 255 if stage == 4 and site["index"] == 98 else 0
                            self.assertEqual(door.get("PostCloseHoldFrames", 0), hold)
                        closed = []
                        for i in range(6):
                            strip, offset = divmod(i, 3)
                            dx, dy = (offset - 1, strip) if game == "X2" else (strip, offset - 1)
                            index = map_at(site["x"] + dx * 16, site["y"] + dy * 16)
                            self.assertEqual(maps[index]["collision"], 0x3D)
                            closed.append(index)
                        self.assertEqual(door["ClosingMaps"], closed)
                        self.assertEqual(len(door["OpeningMaps"]), 6)
                        wet = {(4, 94): 6, (4, 98): 3}.get((stage, site["index"]), 0)
                        for i, index in enumerate(door["OpeningMaps"]):
                            self.assertTrue(0 <= index < len(maps))
                            self.assertEqual(maps[index]["collision"], 0x0D if i < wet else 0)
                        if game == "X3":
                            x, y = site["x"], site["y"]
                            for dx in (0, 16):
                                for dy in (-32, 32):
                                    self.assertEqual(maps[map_at(x + dx, y + dy)]["collision"], 0x3B)
                            for side, dx in enumerate((-16, 32)):
                                for dy in (-16, 0, 16):
                                    self.assertEqual(maps[map_at(x + dx, y + dy)]["collision"],
                                                     0x0D if side * 3 < wet else 0)

    def test_original_camera_target_and_arrival_condition(self):
        checked = 0
        for name, write, compare, low, high, scroll in [
            ("ShittyDash", 0xE79F, 0xE7BA, 0x5E, 0x60, 0x4D),
            ("BestGame", 0xE0BD, 0xE0EC, 0x6E, 0x70, 0x5D),
            ("ZeroIsJegue", 0xE199, 0xE1C8, 0x6E, 0x70, 0x5D),
        ]:
            path = ROOT / "XSharp/Assets/ROMs" / (name + ".mmx")
            if not path.exists():
                continue
            data = path.read_bytes()
            bank = data[len(data) % 32768:]
            self.assertEqual(bank[write:write+12], bytes.fromhex("a5 1a 18 69 08 00") +
                             bytes([0x8D, high, 0x1E, 0x8D, low, 0x1E]))
            self.assertEqual(bank[compare:compare+9],
                             bytes([0xAD, scroll, 0x1E, 0xCD, high, 0x1E, 0xE2, 0x20, 0xD0]))
            checked += 1
        if not checked:
            self.skipTest("Original ROMs unavailable")

    def test_door_tables_from_original_sources(self):
        receipt = json.loads((ROOT / "docs/levels/native-boss-doors-source.json").read_text())
        checked = 0
        for game, name, opened, closed, mask in [
            ("X1", "ShittyDash.mmx", 0xD913, 0xD8CB, 127),
            ("X2", "BestGame.mmx", 0xE405, 0xE375, 127),
            ("X3", "ZeroIsJegue.mmx", 0xD653, 0xD59F, 63),
        ]:
            path = ROOT / "XSharp/Assets/ROMs" / name
            if not path.exists():
                continue
            rom = path.read_bytes()
            profile = next(g for g in receipt if g["game"] == game)
            self.assertEqual(profile["romSha1"], hashlib.sha1(rom[len(rom) % 32768:]).hexdigest().upper())
            start = checked
            bank = len(rom) % 32768 + 5 * 32768
            levels = list((LEVELS / game).glob("*.xlevel"))
            if game == "X3":
                levels.append(LEVELS / "X3/14.xlevel")
            for level in levels:
                entries = stage_events(level)
                events = json.loads(entries["events/native.json"])
                entities = json.loads(entries["entities/entities.json"])
                for e in events:
                    if e["type"] != 0:
                        continue
                    if e["id"] == 7:
                        opening_table, closing_table = opened, closed
                        checked += 1
                    elif game == "X2" and level.stem == "00" and e["id"] == 6:
                        opening_table, closing_table = 0xE365, 0xE375
                    elif game == "X3" and e["id"] == 0x11:
                        opening_table, closing_table = 0xD737, 0xD5F9
                    else:
                        continue
                    props = [d["Properties"] for d in entities if d["ClassName"] == "boss_door"]
                    doors = [d for d in props if all(float(d["origin"][k]) == e[k] for k in "xy")]
                    with self.subTest(game=game, level=level.stem, event=e["index"]):
                        self.assertEqual(len(doors), 1)
                        opening = struct.unpack_from("<6H", rom, bank + opening_table + 12 * (e["subtype"] & mask))
                        closing = struct.unpack_from("<3H", rom, bank + closing_table + 6 * int(level.stem))
                        self.assertEqual(doors[0]["OpeningMaps"], list(opening))
                        self.assertEqual(doors[0]["ClosingMaps"], list(closing) * 2)
            self.assertEqual(checked - start, profile["placements"])
        if not checked:
            self.skipTest("Original ROMs unavailable")
