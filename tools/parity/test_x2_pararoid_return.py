"""B164/B165. Recycle marker 118, then distinguish queue, OAM, opacity and visible rows."""
import json
import os
from pathlib import Path
import unittest

from annotated_routines import load_game
import linux_x2_pararoid_return as second
from native_x2_moth_approach import requests
from test_x2_pararoid_draw_managed import HOST_BACK, NATIVE_FRONT
from test_x2_pararoid_tube import begin, START, visit, Watch


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class SlotOrder(unittest.TestCase):
    def test_only_move_the_initial_marker_in_the_aligned_room(self):
        image = load_game("X2")
        for parent, body, rise in ((0xD18, 0xD58, 2388), (0xDD8, 0xD18, 2389)):
            with self.subTest(parent=hex(parent)):
                p = begin(image, 118)
                if parent != 0xD18:
                    self.assertEqual(p.byte(parent), 0)
                    for i in range(64):
                        left, right = p.byte(0xD18+i), p.byte(parent+i)
                        p.put(0xD18+i, right)
                        p.put(parent+i, left)
                self.assertEqual(p.word(parent+10), 0x112)
                first = {}
                for n in range(START, rise+3):
                    gates = []
                    if n >= 2387:
                        def trace(pc):
                            if pc == 0xD859 and p.d == parent:
                                gates.append((p.m, p.ix, p.word(parent+8), p.word(body+8)))

                        p.trace = Watch(trace)
                    visit(p, n)
                    if n == 2198:
                        self.assertEqual((p.word(body+10), p.word(body+51)), (0x214, parent))
                        self.assertEqual(p.word(body+8), 2032 if parent < body else 0)
                    if n >= 2387:
                        self.assertEqual(len(gates), 1)
                        if n in (2388, 2389):
                            self.assertEqual(gates[0][2], 2032 if n == 2388 else 2031)
                    for base, slot in requests(p):
                        if 0xD18 <= slot <= 0xF98:
                            self.assertEqual(base, 0x800 if slot == parent else 0x7C0)
                            first.setdefault(slot, n)
                top, plate = (0xD98, 0xDD8) if parent < body else (0xD58, 0xD98)
                self.assertEqual(first, {
                    parent: 2389, 0xE58: rise, 0xF18: rise,
                    top: rise+1, plate: rise+1, 0xE98: rise+1,
                    0xE18: rise+2, 0xED8: rise+2,
                })


class RoomOrder(unittest.TestCase):
    def test_role_map_keeps_the_recycled_parent_out_of_the_seven_part_order(self):
        self.assertEqual(len(second.controller()), 5075)
        self.assertEqual(second.controller()[:1147], second.room.controller(False, None))
        by_slot = dict(zip(second.MAIN, NATIVE_FRONT, strict=True))
        self.assertEqual(tuple(by_slot[slot] for slot in second.RANK), HOST_BACK[::-1])
        self.assertNotIn(second.PARENT, second.RANK)
        self.assertEqual(second.ROLES[0xDD8], 0xD98)
        self.assertEqual(second.ROLES[0xD18], 0xDD8)

    def test_reject_a_wrong_rank_or_misassigned_arm(self):
        from types import SimpleNamespace as Item
        side, arm = Item(owner=0xD98, queue=4), Item(owner=0xE18, queue=4)
        self.assertEqual(second.roles(4100, [arm]), ())
        self.assertEqual(second.roles(4357, [side, arm]), (side, arm))
        for altered in ([arm, side], [side, side], [Item(owner=0xE18, queue=6)]):
            with self.assertRaises(ValueError):
                second.roles(4357, altered)


class Boundaries(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.proof = json.loads(second.DATA.read_bytes())

    def test_insect_and_lower_actor_admitted_together_with_distinct_visibility(self):
        actors = self.proof["actors"]
        for key in ("DD8", "F18", "E58"):
            self.assertEqual(actors[key]["command"], [4355, 5074, 720])
        self.assertEqual(actors["DD8"]["firstVisible"], [68, 16, 3, 187, 202, 187, 190])
        self.assertEqual([actors["F18"][k][0] for k in ("accepted", "opaque", "visible")],
                         [4391, 4397, 4470])
        self.assertEqual(actors["E58"]["visible"][0], 4375)
        self.assertEqual([actors[k]["visible"][0] for k in ("D58", "D98", "E98")],
                         [4380, 4378, 4401])
        self.assertEqual(self.proof["paired"], 975)
        self.assertEqual((self.proof["commands"], self.proof["accepted"]), (15628, 58426))

    def test_each_arm_has_four_separate_boundaries(self):
        for slot, expected in (("E18", [4357, 4373, 4373, 4448]), ("ED8", [4357, 4389, 4389, 4475])):
            arm = self.proof["actors"][slot]
            self.assertEqual([arm[prop][0] for prop in ("command", "accepted", "opaque", "visible")], expected)
            self.assertEqual(arm["firstRows"], [190, 190])
        self.assertEqual(self.proof["pairs"]["E98>ED8"], [4455, 5018, 559, 22698, 169, 190, 50, 56, 8523, 5252])
        self.assertEqual(self.proof["pairs"]["E18>E58"], [4887, 4887, 1, 25, 80, 145, 45, 53, 5252, 6377])
        self.assertEqual(self.proof["pairs"]["ED8>F18"][3], 437)

    def test_fixed_geometry_and_fetch_limits(self):
        change = self.proof["hypothetical"]
        self.assertEqual(change["complete"], [4391, 5042, 640])
        self.assertEqual(change["changed"], change["complete"])
        self.assertEqual(change["first"], [4391, {"D58>E58": 52}])
        self.assertEqual(change["counts"], {"D58>E58": 109208, "D58>E98": 5802, "E58>E98": 37892, "E18>E58": 25})
        self.assertEqual(self.proof["counts"], {"OBJ2": 2032005, "BG1H": 193754, "changed": 205})
        self.assertEqual((self.proof["maxObjects"], self.proof["maxTiles"]), (27, 39))
        self.assertEqual(self.proof["overflow"], [4378, 4490, 49])
        self.assertEqual((self.proof["clippedRows"], self.proof["clippedPoints"]), (134, 415))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_PARAROID_RETURN"), "Supply both private render paths")
    def test_private_pair(self):
        report, warnings = second.verify(Path(os.environ["XSHARP_TEST_PARAROID_RETURN"]))
        self.assertEqual(self.proof, report)
        self.assertEqual(len(warnings), 2)


if __name__ == "__main__":
    unittest.main()
