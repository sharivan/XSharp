"""X2 USA. The indirect Hunter room and the two selections of its type 3 owner."""

from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_layouts import GAMES, pointer_rows
from native_placements import decode_directory, DIRECTORIES
from native_probe import M, X
import native_map_programs as maps
from test_x2_bank01_pickups import foreground
from test_x2_bank04_hunters import BODY, COMMANDS, ROWS, SHOT, SMALL, room
from test_x2_water import launch


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2HunterDispatch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        stream = decode_directory(cls.image, DIRECTORIES["X2"])[3][2]
        cls.event, = [e for e in stream if (e.kind, e.selector) == (1, 0x36)]
        cls.row = pointer_rows(cls.image, GAMES["X2"])[3]

    @classmethod
    @lru_cache(maxsize=1)
    def crab(cls):
        p = foreground(cls.image, 3)
        p.put(0x09C5, cls.row[3], 3)
        p.put(0x1FEC, cls.row[3] >> 16)
        p.d = SMALL
        launch(p, SMALL, cls.event)
        for a, value in ((0x1E5D, 3072), (0x1E60, 610), (0x09DD, 3182), (0x09E0, 687)):
            p.put(a, value, 2)
        p.put(0x1FD6, 3)
        p.put(0x1F5B, 1)
        return p

    def test_entry_checks_completion_before_assignment_and_only_allocates_once(self):
        for veto in ("missing", "recovered", "second", "cleared", "none"):
            p = deepcopy(self.crab())
            p.put(0x1F5B, 0)
            p.run(0x29D30E)
            self.assertNotIn(0x04BE69, p.trace)
            self.assertEqual(1, p.word(SMALL))
            p.put(0x1F5B, 1)
            p.put(0x1FD6, 0x83 if veto == "recovered" else 0)
            p.put(0x1FD7, 0 if veto == "missing" else 3)
            p.run(0x29D30E, hooks=COMMANDS, limit=20000)
            if veto in ("missing", "recovered"):
                self.assertEqual(0, p.word(SMALL))
                self.assertNotIn(0x2AA800, p.trace)
                continue
            self.assertEqual((2, 688), (p.byte(SMALL + 1), p.word(0x1F40)))
            p.put(0x1E68, 3072, 2)
            p.put(0x1E6C, 512, 2)
            for _ in range(48):
                p.run(0x29D30E, hooks=COMMANDS)
            self.assertEqual((4, 0x10E0), (p.byte(SMALL + 1), p.word(0x1F40)))
            for offset in range(BODY, SHOT, 64):
                p.put(offset, 0x0100, 2)
            with_slot = veto != "none"
            if with_slot:
                p.put(SHOT - 64, 0, 2)
            if veto == "cleared":
                p.put(0x1FD7, 0)
            p.put(0x09DB, 7)
            p.run(0x29D30E)
            self.assertNotIn(0x00DAE5, p.trace)
            self.assertEqual(4, p.byte(SMALL + 1))
            p.put(0x09DB, 8)
            p.run(0x29D30E)
            self.assertEqual(0, p.word(SMALL))
            self.assertIn(0x00DAE5, p.trace)
            self.assertNotIn(0x04BE69, p.trace)
            self.assertEqual((1, 0x36) if with_slot else (0x0100, 0),
                             (p.word(SHOT - 64), p.word(SHOT - 54)))

    def test_busy_defers_reselection_and_slot_pressure_preserves_the_first_request(self):
        for initial, final in ((0, 1), (1, 2), (2, 0)):
            p = room(self.image, 1, initial)
            p.d = BODY
            p.run(0x04B793, hooks=COMMANDS)
            self.assertEqual((3, 16 + initial), (p.byte(BODY + 55), p.byte(0x1F18)))
            p.put(0x1FD6 + initial, 0)
            p.put(0x1FD6 + final, 0xC1)
            p.put(0x40, 0x80)
            p.run(0x04B793, hooks=COMMANDS)
            self.assertNotIn(0x04BE69, p.trace)
            self.assertEqual(2, p.byte(BODY + 2))
            p.put(0x40, 0)
            for slot in range(BODY + 64, SHOT, 64):
                p.put(slot, 1)
            p.run(0x04B793, hooks=COMMANDS)
            if final == 0:
                self.assertNotIn(0x00DAE5, p.trace)
                self.assertEqual((0, 4), (p.byte(BODY + 1), p.byte(BODY + 2)))
            else:
                self.assertEqual((0, 2), (p.byte(BODY + 1), p.byte(BODY + 2)))
                p.put(SHOT - 64, 0)
                p.run(0x04B793, hooks=COMMANDS)
                self.assertEqual((8, SHOT - 64, 0x56 if final == 1 else 0x5A),
                                 (p.byte(BODY + 1), p.word(BODY + 56), p.word(SHOT - 54)))
            self.assertEqual(16 + initial, p.byte(0x1F18))

    def test_crab_child_releases_the_same_map_directory_as_the_seven_direct_rooms(self):
        counts = []
        stages = list(ROWS) + [(3, 126, 9, (3072, 3328, 512, 1280), 0xE2FC)]
        for stage, _, _, target, recipe in sorted(stages):
            p = deepcopy(self.crab()) if stage == 3 else room(self.image, stage)
            p.d = BODY
            p.p |= M | X
            p.put(BODY, 1)
            p.put(BODY + 10, 0x36)
            p.put(BODY + 1, 4)
            p.put(BODY + 2, 14)
            p.run(0x04B793, hooks=COMMANDS, limit=15000)
            self.assertEqual(target, tuple(p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)))
            self.assertEqual(recipe, p.word(0x20))
            layer, _, strips = maps.program(self.image, 0x040000 | recipe)
            _, grid = maps.fixture(self.image, "X2", stage, layer)
            writes = maps.project(self.image, "X2", layer, strips, grid, (0, 0))
            self.assertEqual(writes, [(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7EA600])
            counts.append(p.trace.count(0x2AA8C4))
        self.assertEqual([6, 6, 3, 9, 12, 9, 6, 9], counts)


if __name__ == "__main__":
    unittest.main()
