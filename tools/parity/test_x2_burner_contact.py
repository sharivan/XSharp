"""B167. Distinguish the ordinary impact, a fresh flame, water conversion and the carried attack."""
import json
import os
from pathlib import Path
import unittest

from annotated_routines import load_game
from native_x2_burner_contact import AIR, CARRIED, SHOT, WET, advance, approach, fire, stage
from native_x2_spin_contact import BODY, LOOKUP, NEXT, PLAYER, SCAN, W, fork, point, receiver_pair, step

CHILD = W+64


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class Burner(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        cls.solar = stage(image, False)
        cls.swimmer = stage(image, True)
        cls.immediate = fire(approach(cls.solar, 32), False)
        cls.carried = fire(approach(cls.solar, 8), True)

    def test_ordinary_nonlethal_impact_holds_the_same_origin_until_release(self):
        p = fork(self.immediate)
        self.assertEqual((point(p, PLAYER), point(p, BODY)), ((936, 952), (904, 952)))
        for age in range(13):
            _, visit = advance(p, age, run_player=False)
            if age == 0:
                hit, = visit.hits
                self.assertEqual((hit.weapon, hit.row, hit.address, hit.response, hit.hp, hit.remaining),
                                 (W, 3, 0x06F4D6, 5, 8, 0x83))
                self.assertEqual((hit.previous, hit.routine, hit.inhibit, hit.result), (2, 8, 1, 1))
                self.assertLess(visit.trace.index(0x02AE51), visit.trace.index(SCAN))
            else:
                self.assertFalse(visit.hits)
                self.assertEqual(p.byte(BODY+39), 3)
                self.assertIn(0x02AF3A if age == 12 else 0x02AF16, visit.trace)
            self.assertEqual(p.byte(W+1), 8 if age < 11 else 10 if age == 11 else 0)
            if age < 12:
                self.assertEqual((point(p, W), p.byte(W+48), p.byte(W+10)), ((911, 944), 1, SHOT))
            self.assertEqual(p.word(CHILD), 0)
        self.assertFalse(p.word(W))

    def test_last_impact_cell_retains_the_previous_upper_row(self):
        from PIL import Image
        from annotated_routines import offset

        p = fork(self.immediate)
        image = p.image
        def value(addr, count=2):
            i = offset(addr)
            return int.from_bytes(image[i:i+count], "little")

        # Replay the actual six-byte transfers, including the no-op at pose 15.
        table = 0x05A139
        tiles = {}
        for age, expected in enumerate((6, 12, 13, 13, 14, 14, 15, 15, 16, 16, 16, 16)):
            _, visit = advance(p, age, run_player=False)
            self.assertIn(0x08C9B8, visit.trace)
            frame = p.byte(W+23) & 127
            self.assertEqual(frame, expected)
            row = table + value(table + 2*frame)
            while value(row, 1):
                src = offset(value(row+1, 3))
                dest = value(row+4)
                for j in range(value(row, 1)//2):
                    tiles[((dest & 0x7FFF)-0x6000)//16+j] = (frame, image[src+32*j:src+32*j+32])
                if dest & 0x8000:
                    break
                row += 6
        assembly = value(0x8D8000+37*3, 3)
        cell = value(assembly+16*3, 3)
        self.assertEqual((value(cell, 1), value(cell+1, 4)), (1, 0x2BFCFD00))
        owner, tile = tiles[0x2B]
        self.assertEqual(owner, 14)
        base = Path(__file__).resolve().parents[2] / "XSharp.Assets.X2/Weapons/SpeedBurnerX2"
        atlas = json.loads(base.with_suffix(".json").read_text())
        last = atlas["Frames"][16]
        self.assertEqual((last["Origin"], last["Width"], last["Height"]), ([3, 4], 8, 8))
        with Image.open(base.with_suffix(".png")) as sheet:
            pixels = sheet.convert("RGBA")
            for y in range(8):
                for x in range(8):
                    index = sum(((tile[2*y+k] >> (7-x)) & 1) << bit
                                for bit, k in enumerate((0, 1, 16, 17)))
                    actual = pixels.getpixel((last["Left"]+x, last["Top"]+y))
                    if index:
                        self.assertEqual(actual, tuple(atlas["Palette"][index]), (x, y))
                    else:
                        self.assertEqual(actual[3], 0, (x, y))

    def test_standing_muzzle_and_ground_child_in_raider_room(self):
        from native_x2_spin_contact import foreground, player
        for right in (False, True):
            p = foreground(self.immediate.image, 5)
            p.run(0x00CE41, limit=1400)
            for a, value in ((0x1E5D, 5632), (0x1E60, 1296), (0x09FF, 16), (0x09D6, 1)):
                p.put(a, value, 2)
            player(p, 5760, 1471)
            p = fire(p, False, right=right)
            p.put(W+60, 0)  # standing socket, independent of the airborne request fixture
            sign = 1 if right else -1
            for t in range(19):
                step(p, 4+t)
                self.assertEqual(point(p, W), (5760+sign*(16+5*t), 1468))
                if t < 4:
                    self.assertFalse(p.byte(CHILD))
                    continue
                age = t-4
                dx = age if age <= 4 else 4+2*(age-4)
                self.assertEqual(point(p, CHILD), (5760+sign*(31+dx), min(1483, 1468+4*age)))
                self.assertEqual((p.byte(CHILD+2), p.word(CHILD+28)), (0 if age < 5 else 2, 0xFC00))
                self.assertEqual(p.byte(CHILD+14), 0x81 if age >= 6 else 0)
                self.assertEqual(p.byte(CHILD+43), 4 if age >= 4 else 0)
                self.assertEqual(p.word(CHILD+32), 0xB7C4)

    def test_second_debit_is_the_ground_child_and_depends_on_the_request_tick(self):
        p = fire(approach(self.solar, 64), False)
        for t in range(4):
            self.assertFalse(step(p, 4+t).hits)
        self.assertEqual(point(p, W), (928, 944))
        for tick in (7, 8):
            q = fork(p)
            first = step(q, tick)
            parent, = first.hits
            self.assertEqual((parent.weapon, parent.remaining, point(q, W)), (W, 0x83, (923, 944)))
            self.assertEqual(0x02AF8E in first.trace, tick == 8)
            if tick == 8:
                self.assertLess(first.trace.index(0x02AF99), first.trace.index(0x02ADE2))
                self.assertLess(first.trace.index(0x02ADE2), first.trace.index(LOOKUP))
                self.assertEqual((q.word(CHILD+10), q.byte(CHILD+1), q.byte(CHILD+48), q.word(CHILD+32),
                                  point(q, CHILD)), (0x010E, 12, 12, 0xB7C4, (928, 944)))
            for age in range(5, 13):
                visit = step(q, tick+age-4)
                self.assertEqual((q.byte(W+1), q.byte(W+48), point(q, W)), (8, 1, (923, 944)))
                if tick == 7:
                    self.assertFalse(visit.hits)
                    self.assertEqual((q.word(CHILD), q.byte(BODY+39)), (0, 3))
                    continue
                if age == 6:
                    self.assertIn(0x02AEC0, visit.trace)
                    self.assertEqual((q.byte(CHILD+2), q.byte(CHILD+48), q.byte(CHILD+55)), (2, 0, 60))
                if age == 11:
                    flame, = visit.hits
                    self.assertEqual((flame.weapon, flame.part, flame.address, flame.response, flame.hp),
                                     (CHILD, 1, 0x06F4D6, 5, 3))
                    self.assertEqual((point(q, CHILD), flame.previous, flame.remaining, flame.routine,
                                      flame.phase, flame.inhibit, flame.result, flame.flags),
                                     ((920, 935), 12, 128, 6, 2, 0, 255, 128))
                else:
                    self.assertFalse(visit.hits)
            self.assertFalse(q.word(CHILD))

    def test_water_alias_is_still_an_eligible_weapon(self):
        for dx, age, x in ((32, 0, 1013), (64, 5, 1025)):
            p = fire(approach(self.swimmer, dx), False)
            for t in range(age+1):
                result = step(p, 4+t)
                if not t:
                    self.assertIn(0x02B049, result.trace)
                if t < age:
                    self.assertFalse(result.hits)
            shot, = result.hits
            self.assertEqual((p.word(W+10), point(p, W), shot.weapon, shot.part), (0x0E00+WET, (x, 1586), W, 14))
            self.assertEqual((shot.address, shot.response, shot.hp, shot.remaining, shot.routine, shot.inhibit),
                             (0x06F4EB, 1, 4, 0x83, 8, 1))
            self.assertEqual(shot.visible, 129 if not age else 1)
            self.assertIn(0x02AF3A, step(p, 5+age).trace)
            self.assertEqual(p.word(W), 0)

    def test_carried_attack_reopens_every_other_update_during_live_motion(self):
        for case, dx, ages, xs, hp in (
            (self.solar, 8, (0, 2, 4, 6, 8), (912, 903, 894, 885, 876), 8),
            (self.swimmer, 8, (0, 2, 4, 6), (1014, 1005, 996, 987), 4),
            (self.swimmer, 36, (2, 4, 6, 8), (1033, 1024, 1015, 1006), 4),
        ):
            p = fire(approach(case, dx), True)
            accepted = []
            for age in range(11):
                path, visit = advance(p, age)
                if age == 0:
                    self.assertEqual(p.byte(0x0A7B), 0xDE)
                else:
                    self.assertEqual((p.byte(PLAYER+2), p.byte(0x0A7B)), (AIR, 0))
                    self.assertIn(0x02B0D1, visit.trace)
                    if age == 1:
                        self.assertLess(path.index(0x08C664), path.index(0x08ACFD))
                self.assertEqual((p.byte(W+10), point(p, W)), (CARRIED, point(p, PLAYER)))
                if age in ages:
                    h, = visit.hits
                    accepted.append(point(p, W)[0])
                    hp -= 1
                    self.assertEqual((h.address, h.response, h.hp, h.remaining), (0x06F4DF, 1, hp+1, hp | 128))
                    self.assertEqual((h.routine, h.inhibit, h.result), (8, 1, 1) if hp else (6, 0, 255))
                else:
                    self.assertFalse(visit.hits)
                    self.assertEqual(p.byte(W+48), age & 1)
                    if age-1 in ages:
                        self.assertLess(visit.trace.index(0x02B0B3), visit.trace.index(0x02B0D1))
            self.assertEqual(tuple(accepted), xs)

    def test_first_target_may_pass_the_same_slot_to_the_next_receiver(self):
        for before, damage in ((self.immediate, 5), (self.carried, 1)):
            for hp, expected in (((damage, 8), (6, 8)), ((8, damage), (8,)), ((damage, damage), (6, 6))):
                p = receiver_pair(before, hp)
                visit = step(p, 4)
                self.assertEqual(tuple(x.receiver for x in visit.hits), (BODY, NEXT)[:len(expected)])
                self.assertEqual(tuple(x.routine for x in visit.hits), expected)
                for i, hit in enumerate(visit.hits):
                    self.assertEqual((hit.weapon, hit.previous, hit.inhibit),
                                     (W, 2 if i == 0 else 6, int(hit.routine == 8)))

    def test_row_and_scanner_controls(self):
        for before in (self.immediate, self.carried):
            for row, result in ((0, (128, 8, 4, 1, 0, 66)), (5, (0, 136, 8, 1, 0, 2))):
                p = fork(before)
                p.put(BODY+40, row)
                hit, = step(p, 4).hits
                self.assertEqual((hit.response, hit.remaining, hit.routine, hit.inhibit, hit.result, hit.flags), result)
            for register in (BODY+48, 0x1F25, 0x1F27, 0x1F35):
                p = fork(before)
                p.put(register, 1)
                visit = step(p, 4)
                self.assertFalse(visit.hits)
                self.assertEqual(p.byte(BODY+39), 8)
                self.assertEqual(bool(visit.scans), register != 0x1F27)
                if register == 0x1F35:
                    self.assertLess(visit.trace.index(SCAN), visit.trace.index(0x02B05D if before is self.carried
                                                                                else 0x02ADCA))

    def test_suppressed_draw_stores_a_byte_not_a_boolean(self):
        # An isolated state after the first hit. Hold the player at Y=952 and supply the queued air action.
        initial = fork(self.carried)
        self.assertEqual(len(step(initial, 4).hits), 1)
        initial.put(PLAYER+2, AIR)
        for line, water, gate in ((0, 0, None), (767, 0, 255), (768, 0, 0), (769, 0, 1),
                                  (951, 0, 183), (952, 0, None), (953, 0, None), (0, 1, 1)):
            p = fork(initial)
            p.put(0x1F40, line, 2)
            p.put(0x0A48, water)
            visit = step(p, 5)
            self.assertEqual((0x02B0F9 in visit.trace, 0x02B148 in visit.trace), (gate is not None,)*2)
            self.assertEqual(len(visit.hits), int(gate == 0))
            if gate == 0:
                h, = visit.hits
                self.assertEqual((h.visible, h.hp, h.remaining, h.routine, h.inhibit), (1, 7, 134, 8, 1))
            else:
                self.assertEqual(p.byte(W+48), 1 if gate is None else gate)


if __name__ == "__main__":
    unittest.main()
