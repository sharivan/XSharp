"""Verify boss door associations against the original foreground tables."""
import hashlib
import json
from pathlib import Path
import struct
import unittest
import zipfile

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

    def test_all_standard_doors(self):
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
            for level in (LEVELS / game).glob("*.xlevel"):
                with zipfile.ZipFile(level) as archive:
                    events = json.loads(archive.read("events/native.json"))
                    entities = json.loads(archive.read("entities/entities.json"))
                for e in events:
                    if (e["type"], e["id"]) != (0, 7):
                        continue
                    props = [d["Properties"] for d in entities if d["ClassName"] == "boss_door"]
                    doors = [d for d in props if all(float(d["origin"][k]) == e[k] for k in "xy")]
                    with self.subTest(game=game, level=level.stem, event=e["index"]):
                        self.assertEqual(len(doors), 1)
                        opening = struct.unpack_from("<6H", rom, bank + opened + 12 * (e["subtype"] & mask))
                        closing = struct.unpack_from("<3H", rom, bank + closed + 6 * int(level.stem))
                        self.assertEqual(doors[0]["OpeningMaps"], list(opening))
                        self.assertEqual(doors[0]["ClosingMaps"], list(closing) * 2)
                        checked += 1
            self.assertEqual(checked - start, profile["placements"])
        if not checked:
            self.skipTest("Original ROMs unavailable")
