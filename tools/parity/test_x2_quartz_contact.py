"""B168. X2 USA actual core, satellite movement, piercing, contact order and resistance."""
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from native_x2_quartz_contact import (
    BODY, CORE, CX, CY, DRONE, FIRST, LIST, NEXT, SELECT, W, WIDE, advance,
    controlled, fork, install, opening, point, request, single_response, swap, weapon,
)


class QuartzPlacement(unittest.TestCase):
    def test_one_crystal_and_no_placed_drones(self):
        with ZipFile(ROOT/"XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel") as archive:
            native = json.loads(archive.read("events/native.json"))
        selected = [e for e in native if e["type"] == 3 and e["id"] in (0x53, 0x4C)]
        self.assertEqual(selected, [dict(index=80, type=3, id=83, subtype=0, x=CX, y=CY, match=0, flags=4)])


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class QuartzContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.room = opening(load_game("X2"))
        cls.shots = {(code, right, flight): weapon(cls.room, code, right, flight=flight)
                     for code in (0, 3, 10) for right in (False, True)
                     for flight in ((False, True) if code == 3 else (False,))}

    def shot(self, column):
        return self.shots[column, True, False]

    def test_outer_preselection_and_all_numeric_columns(self):
        p = self.room
        for address, center_x, center_y, rx, ry in ((0xD85C, 0, 0, 24, 40), (0xD866, 0, -4, 10, 12),
                                                    (0xD664, 1, 0, 6, 6)):
            self.assertEqual(tuple(p.byte(0x060000+address+i) for i in range(4)),
                             (center_x, center_y & 255, rx, ry))
        self.assertEqual(tuple(p.byte(0x06D870+i) for i in range(20)), LIST+(255,))
        self.assertEqual({p.byte(0x06F456+i) for i in range(38)}, {128})
        for column in range(38):
            for timer in (0, 1):
                with self.subTest(id=column, timer=timer):
                    # Change the column only. The compact descriptor stays centered.
                    q = controlled(self.shot(0))
                    q.put(W+10, column)
                    q.put(BODY+57, timer)
                    visit = advance(q, FIRST)
                    hit, = visit.hits
                    self.assertIn(SELECT, visit.trace)
                    self.assertIn(WIDE if column in LIST else CORE, visit.trace)
                    row, address, response = single_response(q, column, timer)
                    self.assertEqual((hit.row, hit.address, hit.response), (row, address, response))
                    self.assertEqual(address-column, {24: 0x06F701, 8: 0x06F53A, 5: 0x06F430}[row])
                    if timer:
                        self.assertEqual(response, {4: 8, 7: 128, 29: 1}.get(column, 0))
                    expected = (0, 0x42, 4, 1, 20) if response == 128 else (
                        (255, 128, 6, 0, 128) if response >= 20 else
                        (int(response > 0), 0 if response else 2, 8, int(column != 15), 148-response))
                    self.assertEqual((hit.result, hit.flags, hit.routine, hit.inhibit, hit.remaining), expected)
                    self.assertEqual(q.byte(BODY+57), (29 if column in LIST else 59) if hit.result else 0)

    def test_exact_horizontal_vertical_and_corner_edges(self):
        for (code, right, flying), source in self.shots.items():
            addr, signed_x, rx, ry = {
                (0, False): (0xB5DA, 0, 14, 16),
                (3, False): (0xB688, -3, 23, 21),
                (3, True): (0xB68C, 9, 34, 30),
                (10, False): (0xB754, 0, 33, 49),
            }[code, flying]
            self.assertEqual(source.word(W+32), addr)
            dx = signed_x if right else -signed_x
            dy = 0 if code == 10 else -4
            for sign in (-1, 1):
                for extra in (0, 1):
                    x, y = sign*(rx+extra), sign*(ry+extra)
                    for a, b in ((x, 0), (0, y), (x, -y)):
                        with self.subTest(code=code, right=right, flight=flying, dx=dx+a, dy=dy+b):
                            q = controlled(source, dx+a, dy+b)
                            visit = advance(q, FIRST)
                            self.assertEqual(bool(visit.hits), extra == 0)
                            self.assertEqual(q.byte(BODY+39) & 127, (20 if extra else 18 if code == 3 else 19))
                            self.assertEqual(SELECT in visit.trace, not extra or code != 10)
                            if not extra:
                                self.assertIn(0x08D902, visit.trace)
                                self.assertIn(0x08D949, visit.trace)

    def test_stationary_player_real_muzzle_and_flight_in_both_directions(self):
        for right, x, y, code, present, first_outer, age, shot_x, receiver, response in (
                (True, 2953, 908, 0, True, 0, 0, 2978, BODY, 1),
                (False, 3031, 908, 0, True, 0, 0, 3006, BODY, 1),
                (True, 2954, 896, 0, True, 0, 0, 2979, BODY, 1),
                (False, 3030, 928, 0, True, 0, 0, 3005, BODY, 1),
                (True, 2864, 908, 0, True, 14, 16, 2980, BODY, 1),
                (False, 3070, 908, 0, True, 6, 8, 3004, BODY, 1),
                (True, 2864, 908, 3, True, 14, 16, 2969, BODY, 2),
                (False, 3070, 908, 3, True, None, 7, 3037, NEXT, 128),
                (False, 3070, 908, 3, False, 8, 10, 3013, BODY, 2),
                (True, 2954, 908, 10, True, 1, 1, 2979, BODY, 1),
                (False, 3030, 908, 10, True, 1, 1, 3005, BODY, 1),
                (False, 3070, 908, 10, True, None, 13, 3045, NEXT, 128)):
            with self.subTest(origin=(x, y), right=right, code=code, drone=present):
                p = request(self.room, code, right, x, y)
                if not present:
                    p.put(NEXT, 0, 2)
                first = None
                for n in range(age+1):
                    visit = advance(p, FIRST+n)
                    if first is None and SELECT in visit.trace:
                        first = n
                    if n < age:
                        self.assertFalse(visit.hits)
                hit, = visit.hits
                self.assertEqual((first, point(p, W), hit.receiver, hit.response),
                                 (first_outer, (shot_x, y-8), receiver, response))
                self.assertEqual((hit.routine, hit.inhibit), (4 if receiver == NEXT else 8, 1))
                self.assertEqual(p.byte(BODY+39) & 127, 20 if receiver == NEXT else 20-response)
                if code == 3:
                    self.assertEqual(p.word(W+32), 0xB68C)

    def test_one_shared_overlap_and_lethal_pass_through(self):
        for code, damage, delay in ((0, 1, 59), (3, 2, 59), (10, 1, 29)):
            for reverse in (False, True):
                for hp in (20, 1):
                    with self.subTest(code=code, reverse=reverse, hp=hp):
                        p = controlled(self.shot(code), 0, 1, drone=True, reverse=reverse)
                        parent, child = (NEXT, BODY) if reverse else (BODY, NEXT)
                        p.put(parent+39, hp)
                        visit = advance(p, FIRST)
                        self.assertEqual(point(p, child), (2998, 913))
                        self.assertEqual(p.byte(child+39), 127)
                        self.assertEqual(p.byte(parent+57), 0 if reverse else delay)
                        self.assertEqual(SELECT in visit.trace, not reverse)
                        self.assertEqual(p.byte(parent+39) & 127, hp if reverse else max(0, hp-damage))
                        self.assertEqual([(h.receiver, h.response, h.routine, h.inhibit) for h in visit.hits],
                                         ([(parent, damage, 8 if hp == 20 else 6, int(hp == 20))]
                                          if not reverse else []) +
                                         ([(child, 128, 4, 1)] if reverse or hp == 1 else []))
                        self.assertEqual(visit.trace.index(DRONE) < visit.trace.index(0x2ACE5B), reverse)
                        self.assertEqual(visit.scans[-1][1:], (127, 0, 1))

    def test_recycled_slot_waits_until_the_next_pass_for_its_first_sweep(self):
        for lower in (False, True):
            with self.subTest(lower=lower):
                p = fork(self.room)
                if lower:
                    swap(p)
                parent, child = (NEXT, BODY) if lower else (BODY, NEXT)
                # Prepare a clean vacancy and the last count before a second request.
                for i in range(64):
                    p.put(child+i, 0)
                p.put(parent+55, 1, 2)
                first = advance(p, FIRST)
                self.assertEqual((p.word(parent+55), p.word(child+10)), (0, 0x4C))
                if lower:
                    self.assertNotIn(DRONE, first.trace)
                    self.assertFalse(first.scans)
                    self.assertEqual((p.byte(child+1), p.byte(child+14)), (0, 0))
                    first = advance(p, FIRST+1)
                self.assertIn(DRONE, first.trace)
                self.assertEqual(first.scans, ((child, 127, 0, 0),))
                self.assertEqual((point(p, child), p.byte(child+4), p.byte(child+7)), ((2994, 910), 203, 212))
                second = advance(p, FIRST+1+int(lower))
                self.assertEqual(second.scans, ((child, 127, 0, 1),))
                self.assertEqual((point(p, child), p.byte(child+4), p.byte(child+7)), ((2998, 913), 23, 12))

    def test_shared_launch_on_the_first_eligible_satellite_pass(self):
        for right in (False, True):
            for hp in (1, 20):
                with self.subTest(right=right, hp=hp):
                    p = request(self.room, 0, right, CX+(-25 if right else 25), CY+8, rising=True)
                    p.put(BODY+39, hp)
                    first = advance(p, FIRST)
                    expected = ([(BODY, W, 1, 6, 0), (NEXT, W, 128, 4, 1)] if hp == 1 else [(BODY, W, 1, 8, 1)])
                    self.assertEqual([(h.receiver, h.weapon, h.response, h.routine, h.inhibit) for h in first.hits],
                                     expected)
                    self.assertEqual((point(p, W), point(p, NEXT), p.byte(NEXT+39)), ((CX, CY), (2998, 913), 127))
                    self.assertEqual(p.byte(BODY+39) & 127, hp-1)
                    self.assertFalse(advance(p, FIRST+1).hits)
                    self.assertEqual(point(p, NEXT), (3001, 915))
                    if hp != 1:
                        self.assertEqual(p.byte(W), 0)
                        continue
                    self.assertEqual((p.byte(W+1), point(p, W)), (2, (CX, CY)))
                    for i in range(1, 4):
                        self.assertFalse(advance(p, FIRST+1+i).hits)
                        self.assertEqual(point(p, W), (CX+(-4 if right else 4)*i, CY-3*i))
                        self.assertEqual((point(p, NEXT), p.byte(NEXT+39)), ((3001, 915), 127))

    def test_prescribed_facing_does_not_shift_the_core(self):
        for bit in (0, 64):
            for dx in (-15, -14, 14, 15):
                p = controlled(self.shot(0), dx, 0)
                p.put(BODY+17, bit)
                event = advance(p, FIRST)
                self.assertEqual((point(p, BODY), p.byte(BODY+17) & 64), ((CX, CY), bit))
                self.assertEqual(bool(event.hits), abs(dx) == 14)
                self.assertIn(CORE, event.trace)

    def test_disabled_drone_has_no_reflection_priority(self):
        for offset, value in ((14, 0), (14, 128), (48, 1)):
            p = controlled(self.shot(0), 0, 1, drone=True, reverse=True)
            p.put(BODY+offset, value)
            event = advance(p, FIRST)
            self.assertEqual(event.scans[0], (BODY, 127, int(offset == 48), int(offset == 48)))
            self.assertEqual(event.scans[1], (NEXT, 20, 0, 1))
            hit, = event.hits
            self.assertEqual((hit.receiver, hit.response, hit.routine, hit.inhibit), (NEXT, 1, 8, 1))

    def test_drone_direction_and_non_contact(self):
        prefix = fork(self.room)
        for tick in range(3, 24):
            if tick in (19, 23):
                x, y, facing = (3051, 903, 64) if tick == 19 else (3056, 888, 0)
                for sign in (-1, 1):
                    for distance in (10, 11):
                        p = fork(prefix)
                        install(p, self.shot(0), x+(-1 if facing else 1)+sign*distance-CX, y-CY)
                        p.put(0x1F25, 1)
                        visit = advance(p, tick)
                        self.assertEqual((point(p, NEXT), p.byte(NEXT+17) & 64), ((x, y), facing))
                        self.assertNotIn(SELECT, visit.trace)
                        self.assertEqual(bool(visit.hits), distance == 10)
                        if visit.hits:
                            hit, = visit.hits
                            self.assertEqual((hit.receiver, hit.address, hit.result, hit.flags),
                                             (NEXT, 0x06F456, 0, 0x42))
            advance(prefix, tick)

    def test_fresh_hits_probe_the_last_resistant_update(self):
        for code, span, amount in ((0, 60, 1), (10, 30, 1)):
            shot = self.shot(code)
            p = controlled(shot)
            for age in range(span+1):
                install(p, shot)
                visit = advance(p, FIRST+age)
                hit, = visit.hits
                normal = age in (0, span)
                self.assertEqual((hit.response, hit.routine, hit.inhibit, hit.flags),
                                 (amount if normal else 0, 8, 1, 0 if normal else 2))
                self.assertEqual(p.byte(BODY+57), span-1-(age % span))
                self.assertEqual(p.byte(BODY+39), 147-int(age == span))
                self.assertIn(0x2AD07C, visit.trace)
                if normal:
                    self.assertEqual((p.byte(BODY+2), p.byte(BODY+3)), (4, 0))
                else:
                    self.assertEqual((hit.row, p.byte(BODY+2)), (5, 4 if age < 32 else 2))

    def test_restarted_scan_can_choose_a_different_weapon(self):
        for reverse, second_x in ((False, 0), (False, 30), (True, 0)):
            a, b = (10, 0) if reverse else (0, 10)
            p = controlled(self.shot(a), 0 if reverse else -17)
            install(p, self.shot(b), -17 if reverse else second_x, slot=W+64)
            p.put(0x0A0D, 2)
            visit = advance(p, FIRST)
            self.assertEqual(visit.trace.count(0x2AD012), 1)
            self.assertIn(WIDE if reverse else CORE, visit.trace)
            if second_x == 30:
                self.assertFalse(visit.hits)
                self.assertEqual(p.byte(BODY+39), 20)
            else:
                hit, = visit.hits
                self.assertEqual((hit.weapon, hit.row, hit.address, hit.response, p.byte(BODY+57)),
                                 (W, 24, 0x06F70B, 1, 29) if reverse else (W+64, 8, 0x06F544, 3, 59))

    def test_fresh_satellite_only_reflects_after_first_submission(self):
        p = fork(self.room)
        p.put(BODY+55, 1, 2)  # Advance the linked allocation condition without simulating 1,279 calls.
        p.put(W, 1)
        p.put(W+10, 15)
        p.put(0x0A0D, 1)
        new = NEXT+64
        first = advance(p, FIRST)
        self.assertEqual((p.word(BODY+55), p.word(new+10), point(p, new)), (0, 0x4C, (2994, 910)))
        self.assertEqual(first.scans[-2:], ((NEXT, 127, 0, 1), (new, 127, 0, 0)))
        self.assertEqual([(h.receiver, h.response) for h in first.hits], [(BODY, 1), (NEXT, 128)])
        self.assertEqual(p.byte(new+14), 129)
        between = advance(p, FIRST+1)
        self.assertEqual(between.scans, ((NEXT, 127, 0, 1), (new, 127, 0, 1)))
        self.assertFalse(between.hits)
        again = advance(p, FIRST+2)
        self.assertEqual([(h.receiver, h.response) for h in again.hits],
                         [(BODY, 0), (NEXT, 128), (new, 128)])

    def test_piercing_giga_crush_keeps_both_lookups(self):
        for reverse in (False, True):
            p = fork(self.room)
            if reverse:
                swap(p)
            parent, child = (NEXT, BODY) if reverse else (BODY, NEXT)
            # Start with an allocated main-zero weapon, after the player's deferred admission.
            p.put(W, 1)
            p.put(W+10, 15)
            p.put(0x0A0D, 1)
            for age in range(5):
                visit = advance(p, FIRST+age)
                self.assertEqual((point(p, W), p.word(W+32), p.byte(W+48), p.byte(W+55)),
                                 ((2944, 896), 0xB7CE, age % 2, 120-age))
                self.assertEqual((p.byte(parent+39) & 127, p.byte(parent+57), p.byte(child+39)),
                                 (19, 59-age, 127))
                if age % 2:
                    self.assertFalse(visit.hits)
                else:
                    core = (parent, 0x06F43F if age else 0x06F549, int(not age), 8, 0)
                    drone = (child, 0x06F465, 128, 4, 0)
                    self.assertEqual([(h.receiver, h.address, h.response, h.routine, h.inhibit) for h in visit.hits],
                                     [drone, core] if reverse else [core, drone])
                    self.assertIn(0x08DB21, visit.trace)
                    self.assertIn(0x08DB91, visit.trace)
                    self.assertNotIn(0x08DB23, visit.trace)
                    self.assertNotIn(0x08DB93, visit.trace)


if __name__ == "__main__":
    unittest.main()
