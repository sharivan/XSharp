"""B162. Separate the shared silhouettes of Garakuta effects and returning attackers."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x2_moth_scraps import (ACTOR, BODY, CONTACT, DEBIT, EFFECT, FIRST, LINK, PLAYER,
                                  SECOND, breaks, point, pose, repair, source, trial)


# layer, first damaging t, slot, initial home-step anchor, local descriptor and pose
PIECES = (
    (1, 175, FIRST, (3980, 1758), 0xDE26, 9),
    (1, 176, SECOND, (3865, 1757), 0xDE30, 10),
    (2, 171, FIRST, (3963, 1757), 0xDE3A, 11),
    (2, 172, SECOND, (3814, 1757), 0xDE44, 12),
)
BOXES = ((2, -33, 4, 4), (8, -14, 6, 7), (2, -29, 6, 6), (5, -13, 6, 6))


def stages(events, pc):
    return [e for e in events if e.pc == pc]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class GarakutaContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        base = breaks(load_game("X2"))
        first, a = repair(base[82], 82, 257, (104, 112, 173, 174, 175, 176, 207, 256, 257))
        second, b = repair(base[93], 93, 242, (132, 169, 170, 171, 172, 210, 241, 242))
        cls.saved = (base, first, second)
        cls.events = a, b

    def verify_hp(self, p, events, owner, pos):
        self.assertEqual(source(events), [(owner, pos, 16, 15)])
        self.assertEqual([(e.pc, e.owner, e.m, e.ix, e.hp) for e in events
                          if e.pc in (0x08D963, DEBIT, 0x08D9FF, 0x08DA0D)],
                         [(pc, owner, 8, 16, hp) for pc, hp in
                          ((0x08D963, 16), (DEBIT, 16), (0x08D9FF, 15), (0x08DA0D, 143))])
        self.assertEqual((p.byte(PLAYER+39), p.byte(0x0A62), p.byte(0x0A7B)), (143, 1, 0x8E))

    def test_visible_grounded_body_and_wheel_break_are_different_contacts(self):
        base = self.saved[0]
        p, events = trial(base[13], 13, (3862, 1695))
        self.assertEqual((pose(p, BODY)[:2], p.word(BODY+32)), ((22, 31), 0xC491))
        self.verify_hp(p, events, BODY, (3862, 1695))
        for t, effects, hp in ((81, (0x1838, 0x1858), 6), (92, (0x1838, 0x1858, 0x1898, 0x18B8), 10)):
            p, events = trial(base[t], t, (3895, 1695))
            self.assertEqual((p.byte(BODY+39), p.byte(PLAYER+39)), (hp, 16))
            self.assertEqual([e.owner for e in stages(events, 0x07A47B)], [BODY])
            self.assertFalse(stages(events, ACTOR) or stages(events, CONTACT) or source(events))
            self.assertEqual(tuple(e.owner for e in stages(events, EFFECT)), effects)

    def test_four_late_effects_have_the_linked_poses_but_no_damage_scan(self):
        cases = ((1, 104, 0x1838, (3941, 1643), 10), (1, 112, 0x1858, (3848, 1726), 9),
                 (2, 132, 0x1898, (3935, 1708), 12), (2, 132, 0x18B8, (3975, 1648), 11))
        for layer, t, d, pos, frame in cases:
            dx, dy, _, _ = BOXES[frame-9]
            for anchor in (pos, (pos[0]-dx, pos[1]+dy+1)):
                with self.subTest(t=t, d=d, anchor=anchor):
                    p, events = trial(self.saved[layer][t], t, anchor)
                    self.assertEqual((point(p, d), pose(p, d)), (pos, (43, 31, frame)))
                    self.assertIn(d, [e.owner for e in stages(events, EFFECT)])
                    self.assertEqual([e.owner for e in stages(events, CONTACT)], [BODY])
                    self.assertEqual((p.byte(PLAYER+39), source(events)), (16, []))

    def test_allocation_initialization_first_home_step_and_rebuild(self):
        for i, (start, finish) in enumerate(((173, 257), (169, 242)), 1):
            self.assertEqual(self.events[i-1], [(start, 0x07A4C3), (start+1, 0x07E514),
                                                (start+1, 0x07A4C3), (start+2, 0x07E514),
                                                (finish, 0x07A54C)])
            p = self.saved[i][finish+1]
            self.assertEqual((p.byte(FIRST), p.byte(SECOND), p.byte(BODY+39)), (0, 0, 6))
        for index, (layer, t, d, pos, desc, frame) in enumerate(PIECES):
            with self.subTest(layer=layer, t=t):
                dx, dy, _, _ = BOXES[index]
                target = pos[0]+dx, pos[1]+dy+1
                setup, before = trial(self.saved[layer][t-1], t-1, target)
                self.assertEqual((pose(setup, d), setup.byte(d+11), setup.byte(d+38), setup.byte(d+39)),
                                 ((4, 31, frame), index, 1, 1))
                self.assertEqual([e.owner for e in stages(before, 0x07E514)], [d])
                self.assertNotIn(d, [e.owner for e in stages(before, CONTACT)])
                self.assertFalse(source(before))
                p, events = trial(self.saved[layer][t], t, target)
                self.assertEqual((pose(p, d), p.word(d+32), p.word(d+55)), ((4, 31, frame), desc, BODY))
                self.assertEqual([(e.pc, e.m, e.ix, e.status) for e in events
                                  if e.owner == d and e.pc in (LINK, CONTACT)],
                                 [(LINK, 16, 16, 0x8000), (CONTACT, 16, 16, 0x8000)])
                self.verify_hp(p, events, d, pos)

    def test_both_facings_include_each_exact_edge_and_exclude_the_next_pixel(self):
        for index, (layer, t, d, pos, desc, frame) in enumerate(PIECES):
            base = self.saved[layer][t]
            box = tuple(base.byte(0x060000+desc+j) for j in range(4))
            self.assertEqual((box[0], box[1]-256, *box[2:]), BOXES[index])
            dx, dy, w, h = BOXES[index]
            for right in (False, True):
                attr = (base.byte(d+17) & 191) | (64 if right else 0)
                x, y = pos[0]+(-dx if right else dx), pos[1]+dy+1
                for axis, radius in enumerate((w+6, h+14)):
                    for sign in (-1, 1):
                        for farther in (0, 1):
                            delta = sign * (radius+farther)
                            target = (x+delta, y) if axis == 0 else (x, y+delta)
                            with self.subTest(index=index, right=right, target=target):
                                p, events = trial(base, t, target, piece=d, setup=((d+17, attr),))
                                if farther:
                                    self.assertEqual((source(events), p.byte(PLAYER+39)), ([], 16))
                                else:
                                    self.verify_hp(p, events, d, pos)

    def test_word_gate_skips_the_byte_return_only_when_overlap_did_not_normalize_width(self):
        for a in (0x0A62, 0x0A60, 0x1F1E, FIRST+15):
            for device in (0, 0xFFFF):
                config = ((a, 0 if a == FIRST+15 else 1),)
                p, events = trial(self.saved[1][175], 175, (3982, 1726), setup=config,
                                  device=device, piece=FIRST)
                self.assertEqual((source(events), p.byte(PLAYER+39)), ([], 16))
                self.assertEqual([(e.m, e.ix, e.a) for e in stages(events, 0x08D7A3)], [(16, 16, 0)])
                self.assertEqual([e.x for e in stages(events, 0x08D7AF)],
                                 [] if a == FIRST+15 else list(range(0x10D8, 0x1318, 64)))
        p, events = trial(self.saved[1][207], 207, (3864, 1683), setup=((0x0A62, 1),), piece=SECOND)
        self.assertEqual([e.m for e in stages(events, CONTACT)], [8])
        self.assertFalse(stages(events, 0x08D7A3) or source(events))
        self.assertIn(0x08D799, p.trace)

    def test_protected_flicker_and_first_of_three_overlapping_origins(self):
        one = self.saved[1]
        p, events = trial(one[175], 175, (3871, 1695))
        self.verify_hp(p, events, BODY, (3871, 1695))
        self.assertEqual((p.byte(BODY+39), p.byte(BODY+14)), (127, 1))
        self.assertLess(events.index(stages(events, DEBIT)[0]), events.index(stages(events, 0x07A474)[0]))
        for t, target, muted, winner, pos in (
                (207, (3864, 1683), (), SECOND, (3856, 1696)),
                (207, (3864, 1683), (SECOND,), BODY, (3855, 1695)),
                (256, (3834, 1663), (), FIRST, (3832, 1695)),
                (256, (3834, 1663), (FIRST,), SECOND, (3832, 1695)),
                (256, (3834, 1663), (FIRST, SECOND), BODY, (3832, 1695))):
            with self.subTest(t=t, muted=muted):
                p, events = trial(one[t], t, target, setup=tuple((d+14, 0) for d in muted))
                self.assertEqual([e.owner for e in stages(events, CONTACT)], [FIRST, SECOND, BODY])
                self.verify_hp(p, events, winner, pos)


if __name__ == "__main__":
    unittest.main()
