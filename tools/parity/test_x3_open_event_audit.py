"""Check X3 scenery metadata without decoding assets or starting an emulator."""
import csv
import hashlib
import json
import os
from pathlib import Path
import unittest
from zipfile import ZipFile


ROOT = Path(__file__).resolve().parents[2]
DOCS = ROOT / "docs/levels"
ROM = Path(os.environ.get("XSHARP_TEST_ROM_X3") or ROOT / "XSharp/Assets/ROMs/ZeroIsJegue.mmx")
ROUTES = {
    0x05: (3, [34, 124], "Direct"),
    0x09: (2, [49, 71], "Open"),
    0x0E: (4, [70, 71, 72, 73, 84, 85, 86, 87], "Shared"),
    0x10: (0, [94], "Shared"),
    0x1E: (3, [42, 56], "Shared"),
}


def address(n):
    return f"{n >> 16:02X}:{n & 65535:04X}"


class X3OpenEventAuditTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        inventory = json.loads((DOCS / "native-event-handlers-source.json").read_text(encoding="utf-8-sig"))
        cls.game, = [g for g in inventory["games"] if g["game"] == "X3"]
        cls.report = (DOCS / "x3-open-event-audit.md").read_text(encoding="utf-8")

    def test_source_rows_and_shared_receivers(self):
        matrix = (DOCS / "type2-runtime-coverage.md").read_text(encoding="utf-8").split("## X3\n")[1]
        for selector, (stage, indices, classification) in ROUTES.items():
            with self.subTest(selector=selector), ZipFile(
                    ROOT / f"XSharp.LevelSandbox/Assets/Levels/X3/{stage:02d}.xlevel") as package:
                events = json.loads(package.read("events/native.json"))
                hits = [r for r in events if r["type"] == 2 and r["id"] == selector]
                self.assertEqual(indices, [r["index"] for r in hits])
                key = f"{selector:02X}"
                level, = [level for level in self.game["levels"] if level["stage"] == stage]
                self.assertEqual([(r["x"], r["y"], int(r["sourceParameter"], 16))
                                  for r in level["placements"] if r["eventId"] == key],
                                 [(r["x"], r["y"], r["subtype"]) for r in hits])
                handler, = [h for h in self.game["handlers"] if h["eventId"] == key]
                entry = address(int(handler["entry"], 16))
                self.assertIn(f"| `{key}` | `{entry}` | {len(indices)} | {classification} |", matrix)
                self.assertIn(f"`{address(int(handler['trampoline'], 16))}` → `{entry}`", self.report)
                rows = json.loads(package.read("entities/entities.json"))

                def props(name):
                    return [r["Properties"] for r in rows if r["ClassName"] == name]

                if selector == 0x05:
                    self.assertEqual("Half,Hold,Hold", props("env_background_follow")[0]["CheckpointModes"])
                elif selector == 0x09:
                    self.assertEqual([True] * 3, [p["Snowfall"] for p in props("env_scrolling_overlay")])
                elif selector == 0x0E:
                    emitter, = props("env_current_particles")
                    for field in ("UpperCurrent", "LowerCurrent"):
                        self.assertEqual(6, sum(p.get("targetname") == emitter[field] for p in props("trigger_push")))
                else:
                    actor, = props("env_parallax_plane" if stage == 0 else "env_scrolling_overlay")
                    self.assertIs(actor["SpawnOnNear"], False)
                    self.assertEqual(140 if stage == 0 else 32, actor["StartDelay"])
                if stage in (2, 3):
                    states = json.loads(package.read("resources/index.json"))
                    self.assertEqual({0}, {s["backgroundTile"] for s in states})

    def test_pause_samples_cover_only_the_ordinary_background_selector(self):
        for prefix in ("x3", "x3-exit"):
            path = ROOT / f"docs/parity/pause-menus/{prefix}-restore-contexts.csv"
            with path.open(encoding="utf-8-sig", newline="") as f:
                rows = list(csv.DictReader(f))
            for stage in ("2", "3"):
                self.assertEqual({"0"}, {r["backgroundTile"] for r in rows if r["stage"] == stage})

    @unittest.skipUnless(ROM.is_file(), "Supply XSHARP_TEST_ROM_X3 to verify the USA transfer tables")
    def test_native_pause_keys_and_tile_descriptors(self):
        image = ROM.read_bytes()
        base = len(image) % 0x8000
        self.assertEqual(self.game["romSha1"].upper(), hashlib.sha1(memoryview(image)[base:]).hexdigest().upper())

        def read(cpu, size=1):
            pos = base + ((cpu >> 16) & 127) * 0x8000 + (cpu & 0x7FFF)
            return int.from_bytes(image[pos:pos + size], "little")

        self.assertEqual((0x1F60, 0x1F61), (read(0x00CCE0, 2), read(0x00CD14, 2)))
        self.assertEqual((0x32, 0x66), (read(0x068943 + 2), read(0x068943 + 3)))
        for writer, field, key, graphics, source, size, destination in (
                (0x03C540, 0x1F61, 0x68, 0x55, 0x229E17, 0x1000, 0x5800),
                (0x03C678, 0x1F60, 0x3A, 0x44, 0x21BDC3, 0x1000, 0x0800),
                (0x03C270, 0x1F60, 0x3C, 0x51, 0x229123, 0x0800, 0x0800),
                (0x39BD47, 0x1F60, 0x4C, 0xA3, 0x28BFF4, 0x1000, 0x07FC),
                (0x04E29B, 0x1F60, 0x64, 0x86, 0x27E79E, 0x1000, 0x0800)):
            with self.subTest(key=key):
                self.assertEqual((0xA9, key, 0x8D, field),
                                 (read(writer-2), read(writer-1), read(writer), read(writer+1, 2)))
                record = 0x060000 | read(0x06F3C3 + key, 2)
                self.assertEqual((graphics, size, destination | 0x8000, 0xFF),
                                 (read(record), read(record+1, 2), read(record+3, 2), read(record+5)))
                descriptor = 0x06F732 + graphics * 5
                self.assertEqual((source, size), (read(descriptor, 3), read(descriptor+3, 2)))
                self.assertIn(f"`{address(writer)}` | `{field:04X}={key:02X}` | `{address(record)}` | "
                              f"`{graphics:02X}` at `{address(source)}` | {size:04X} | {destination:04X} |", self.report)

        directory = 0x088623
        stage = directory + read(directory + 3 * 2, 2)
        entry = directory + read(stage + 0x13 * 2, 2)
        self.assertEqual((0x088A57, 0x55, 0x8000), (entry, read(entry), read(entry+1, 2)))
        table = 0x06A085
        for level, selector, source, size, word in ((3, 1, 0x7F0000, 0x1000, 0x5800),
                                                    (2, 1, 0x2C82E0, 0x0200, 0),
                                                    (2, 2, 0x3EE580, 0x1000, 0x0800)):
            stage = table + read(table + level * 2, 2)
            row = table + read(stage + selector * 2, 2)
            self.assertEqual((size, word, source), (read(row, 2), read(row+2, 2), read(row+4, 3)))
        self.assertTrue(all(read(0x3EE580 + i, 2) & 0x3C00 == 0 for i in range(0, 0x1000, 2)))
        self.assertTrue(all(read(0x3EED80 + i, 2) == 0 for i in range(0, 0x0800, 2)))
        self.assertTrue(all(read(0x2C82E0 + i) == 0 for i in range(16)))
