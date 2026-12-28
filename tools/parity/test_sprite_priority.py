"""Stage OBJ defaults and the instructions that change the player priority."""
from collections import Counter
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


class SpritePriority(unittest.TestCase):
    def verify_player(self, game, player, stage, field, first, stop, priorities):
        if not os.environ.get("XSHARP_TEST_ROM_" + game):
            self.skipTest("Supply the " + game + " image")
        image = asm.load_game(game)
        for number, expected in enumerate(priorities):
            p = Probe(image, d=player, db=6)
            p.put(stage, number)
            p.put(player + field, 0xFF)
            p.run(first, stop={stop}, limit=20)
            self.assertEqual((p.byte(player + field) >> 4) & 3, expected, (game, number))
        return image

    def test_x1(self):
        image = self.verify_player("X1", 0xBA8, 0x1F7A, 0x11, 0x8181D4, 0x8181DE, [2, 3] + [2] * 11)
        for x, attr in ((0x14FF, 0x62), (0x1500, 0x72), (0x191F, 0x72), (0x1920, 0x62)):
            p = Probe(image, db=6)
            p.put(0xBAD, x, 2)
            p.put(0xBB9, 0x42)
            p.run(0x87C242, stop={0x87C268})
            self.assertEqual(p.byte(0xBB9), attr)
        # $87:C114 drops the high bit for this scripted passage, then restores it.
        p = Probe(image, db=6)
        p.put(0xBB9, 0x72)
        p.run(0x87C112, stop={0x87C117})
        self.assertEqual(p.byte(0xBB9), 0x62)
        p.run(0x87C1D4, stop={0x87C1D9})
        self.assertEqual(p.byte(0xBB9), 0x72)

    def test_x1_explosion_samples_live_player_and_tombot_raises_before_cargo(self):
        if not os.environ.get("XSHARP_TEST_ROM_X1"):
            self.skipTest("Supply the X1 image")
        image = asm.load_game("X1")
        for live in (0x62, 0x32, 0xF6, 0x26):
            p = Probe(image, d=0x1928, db=6)
            p.put(0xBB9, live)
            p.run(0x81EE87, stop={0x81EE98})
            self.assertEqual((p.byte(p.d + 1), p.byte(p.d + 17)), (1, (live & 0x30) | 4))
        for subtype in (0, 2, 0x10, 0x12, 0x13, 0x80):
            p = Probe(image, d=0xF68, db=6)
            p.put(p.d + 17, 0x29)
            p.put(p.d + 11, subtype)
            p.run(0x83E45C, stop={0x83E477})
            self.assertEqual(p.byte(p.d + 17), 0x29 if subtype & 2 else 0x39)
            p.run(0x83E5E6, stop={0x83E5EC})
            self.assertEqual(p.byte(p.d + 17), 0x39)

    def test_x2(self):
        image = self.verify_player("X2", 0x9D8, 0x1FAD, 0xA2, 0x089577, 0x08957F,
                                   [2] * 5 + [3] + [2] * 7)
        for stage, first, stop in ((0, 0x07934F, 0x079358), (7, 0x01CB70, 0x01CB79)):
            p = Probe(image, d=0xD18, db=6)
            p.put(0x1FAD, stage)
            p.put(0xA7A, 0x20)
            p.run(first, stop={stop})
            self.assertEqual(p.byte(0xA7A), 0x30)

    def test_x3(self):
        image = self.verify_player("X3", 0x9D8, 0x1FAE, 0xA2, 0x048168, 0x048170, [2] * 15)
        p = Probe(image, d=0xD18, db=6)
        p.put(0xA7A, 0x20)
        p.put(0xCC8, 1)
        p.put(0xCFB, 0x65)
        p.run(0x07B10B, stop={0x07B126})
        self.assertEqual(p.byte(0xCFB), 0x75)
        self.assertEqual((p.byte(0xA7A), p.byte(p.d + 0x3C)), (0x30, 0x20))
        p.put(0xCFB, 0x33)
        p.run(0x07B212, stop={0x07B226})
        self.assertEqual(p.byte(0xCFB), 0x23)
        self.assertEqual(p.byte(0xA7A), 0x20)

    def test_buster_priority_is_copied_at_launch(self):
        for game, live, pc in (("X1", 0xBB9, 0x81A562), ("X2", 0x9E9, 0x0188E1),
                               ("X3", 0x9E9, 0x018B7F)):
            with self.subTest(game=game):
                if not os.environ.get("XSHARP_TEST_ROM_" + game):
                    self.skipTest("Supply the " + game + " image")
                image = asm.load_game(game)
                for flags in (0x22, 0x32, 0x66, 0x72):
                    p = Probe(image, d=0xD18, db=6)
                    p.put(live, flags)
                    p.put(0, 6)
                    p.run(pc, stop={pc + 10})
                    self.assertEqual(p.byte(p.d + 0x11), flags & 0x70 | 6)
                    if game == "X2":
                        p.run(0x018976, stop={0x01897F})
                        self.assertEqual(p.byte(p.d + 0x11), flags & 0x70 | 0x36)

    def test_resource_defaults_before_actor_specific_writes(self):
        for game, count in (("x1", 467), ("x2", 467), ("x3", 379)):
            path = asm.ROOT / "docs/parity/native-object-programs" / (game + ".json")
            entries = json.loads(path.read_text(encoding="utf8"))["loadSets"]
            priorities = Counter()
            for group in entries:
                for record in group["records"]:
                    tile = int(record["destinationWord"], 16) >> 4
                    attr = tile >> 8 | record["adjustment"] >> 3 | 0x20
                    priorities[(attr >> 4) & 3] += 1
            self.assertEqual(priorities, {2: count}, game)
