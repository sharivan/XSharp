"""Bubble Crab's two pressure doors, separate from the boss and carrier gates."""
import json
import os
from pathlib import Path
import sys
import unittest
import zipfile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set X2 USA")
class CrabShutters(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def gate(self, x, mirror=False):
        p = Probe(self.image, db=6)
        p.d = 0x1518
        for at, value in ((0x1FAD, 3), (p.d, 1), (p.d + 10, 15),
                          (p.d + 17, 64 if mirror else 0), (0x9D8, 1)):
            p.put(at, value)
        for at, value in ((p.d + 5, x), (p.d + 8, 1384), (0x9F8, 0xA153),
                          (0x9DD, x + (16 if mirror else -16)), (0x9E0, 1385)):
            p.put(at, value, 2)
        return p

    def test_both_panels_use_solid_3_and_open_10(self):
        with zipfile.ZipFile(ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel") as z:
            def resource(key):
                return json.loads(z.read(key + ".json"))
            rows = [r for r in resource("events/native") if (r["type"], r["id"]) == (0, 15)]
            self.assertEqual([(r["index"], r["x"], r["y"], r["subtype"]) for r in rows],
                             [(113, 2984, 1384, 0), (125, 3224, 1384, 0)])
            maps = resource("tilemaps/ForegroundTilemap")["maps"]
            self.assertEqual([maps[i]["collision"] for i in (3, 10)], [61, 0])
            layout = resource("layouts/layouts")[0]["scenes"]
            scenes = resource("scenes/scenes")
            blocks = resource("blocks/blocks")
            for row in rows:
                x = row["x"]
                for y in (1368, 1384, 1400):
                    scene = scenes[layout[y // 256][x // 256]]
                    block = blocks[scene["blocks"][y // 32 % 8][x // 32 % 8]]
                    self.assertEqual(block["maps"][y // 16 % 2][x // 16 % 2], 3)

    def test_open_wait_close_release_and_map_writes(self):
        for x in (2984, 3224):
            for mirror in (False, True):
                p = self.gate(x, mirror)
                edits, cues = [], []
                for visit in range(39):
                    if visit == 19:
                        p.put(0x9DD, x + (-80 if mirror else 80), 2)
                    # The foreground write has already occurred at A8C4.
                    # Leave the sound service and downstream VRAM upload out.
                    p.run(0x2AEECD, hooks={
                        0x851E: lambda c: cues.append((visit, c.a & 255)),
                        0x2AA8EF: lambda c: edits.append(
                            (visit, c.word(0x2C), c.word(0x2E), c.word(0x7E2800 + c.x)))})
                    self.assertEqual(p.byte(p.d), int(visit < 38))
                self.assertEqual(edits, [(2, x, 1400, 10), (10, x, 1384, 10), (18, x, 1368, 10),
                                         (21, x, 1368, 3), (29, x, 1384, 3), (37, x, 1400, 3)])
                self.assertEqual(cues, [(i, 12) for i, *_ in edits])

    def test_standing_descriptor_inclusive_contact_on_both_sides(self):
        for mirror in (False, True):
            for phase, descriptor, offset in ((0, 0xE68B, -16), (4, 0xE68F, 80)):
                for sign in (-1, 1):
                    for dx, dy, hit in ((14, 0, True), (15, 0, False), (0, 34, True), (0, 35, False)):
                        p = self.gate(2984, mirror)
                        p.put(p.d + 1, 2)
                        p.put(p.d + 2, phase)
                        p.put(p.d + 32, descriptor, 2)
                        p.put(0x9DD, 2984 + (-offset if mirror else offset) + sign * dx, 2)
                        p.put(0x9E0, 1385 + sign * dy, 2)
                        p.run(0x2AEECD)
                        self.assertEqual(p.byte(p.d + 2), phase + 2 * hit)


if __name__ == "__main__":
    unittest.main()
