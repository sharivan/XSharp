"""B162. Distinguish the first guard debit, a second arm hit and the loose shot by CPU dispatch."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import linux_x2_pararoid_order as room
import native_x2_pararoid_shot as shot
from native_x2_moth_scraps import BODY, FIRST, PLAYER, fork, point
from native_x2_pararoid_shot import ARM, CENTER, GUARD, JUNK


class Input(unittest.TestCase):
    def test_recording_prefix_then_turn_back_and_jump(self):
        pads = shot.shot_keys()
        self.assertEqual(len(pads), 1240)
        self.assertEqual(pads[:915], room.controller(True, None))
        self.assertEqual(pads[915:], (256,)*195 + (512,)*82 + (0,)*38 + (32768,)*10)
        self.assertEqual(room.controller(False, pads), pads)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_PARAROID_TURN"),
                     "Supply the approved X2 image and the private 915-visit continuation")
class ControlledShot(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        base = Path(os.environ["XSHARP_TEST_PARAROID_TURN"])
        cls.turn = room.receipt(base/"normal", "normal", turn=True)[0]

    def match(self, p, data, n):
        changes = shot.differences(p, room.block(data, n))
        self.assertFalse(changes, (n, len(changes), [f"{a:04X}" for a in changes[:10]]))

    def test_guard_has_priority_over_a_center_at_the_exact_vertical_limit(self):
        for n in range(1, 916):
            row = room.block(self.turn, n)
            self.assertEqual(row[PLAYER+39], 28 if n < 542 else 27, n)
            self.assertFalse(any(row[FIRST:0x1518:64]), n)
        start = shot.checkpoint(self.image, self.turn, 541)
        guard = GUARD, (2, 22), (21, 22), True
        center = CENTER, (4, 20), (36, 36), True
        for muted, owner in (((), GUARD), ((CENTER,), GUARD), ((GUARD,), CENTER), ((GUARD, CENTER), None)):
            with self.subTest(muted=muted):
                p, checks = fork(start), []
                for slot in muted:
                    p.put(slot+38, 0)
                debits, _ = shot.advance(p, shot.keys(542), checks)
                self.assertEqual(point(p, PLAYER), (3017, 396))
                self.assertEqual(checks[0], (BODY, (16, 14), None, False))
                self.assertEqual([x for x in checks if x[-1]], [guard] if owner == GUARD else [guard, center])
                self.assertEqual(shot.actors(p, GUARD), ((21, 20, 0), (3024, 444), 0xC3FD, 0 if GUARD in muted else 2))
                self.assertEqual(shot.actors(p, CENTER), ((20, 35, 0), (3022, 444), 0xC3C5, 0 if CENTER in muted else 2))
                expected = [] if owner is None else [(owner, point(p, owner), 28, 27)]
                self.assertEqual(debits, expected)
                self.assertEqual(p.byte(PLAYER+39), 28 if owner is None else 27)
                changed = {d+38 for d in muted}
                if owner is None:
                    changed.update((PLAYER+39, 0x0A08, 0x0A62, 0x0A7B))
                self.assertEqual(set(shot.differences(p, room.block(self.turn, 542))), changed)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_PARAROID_DISPLAY"), "Supply the private 1,147-visit continuation")
    def test_same_draw_different_distance_in_both_controls(self):
        base = Path(os.environ["XSHARP_TEST_PARAROID_DISPLAY"])
        primary = room.receipt(base/"normal", "normal")[0]
        self.assertEqual(primary[:(room.START+426)*room.BLOCK], self.turn[:(room.START+426)*room.BLOCK])
        for data, turn, x, script, action in ((primary, False, 2923, 9, 6), (self.turn, True, 3064, 13, 10)):
            p = shot.checkpoint(self.image, data, 664)
            for n in range(665, 669):
                hits, trace = shot.advance(p, room.held(n, turn))
                self.assertFalse(hits)
                self.assertEqual(trace.count(0x048648), int(n == 668))
                self.match(p, data, n)
            self.assertEqual((point(p, PLAYER), point(p, JUNK)), ((x, 431), (3022, 406)))
            self.assertEqual((p.word(0x09D6), p.byte(JUNK+53), p.byte(JUNK+3)), (0x5B65, script, action))

    def test_reversal_enables_shot_and_jump_takes_the_hit(self):
        extended = None
        if root := os.getenv("XSHARP_TEST_PARAROID_SHOT"):
            extended = shot.paired(Path(root))[0]
            self.assertEqual(extended[:len(self.turn)], self.turn)
        p = shot.checkpoint(self.image, self.turn, 664)
        events, decisions, allocations = [], [], []
        for n in range(665, shot.END+1):
            if n in (1108, 1235):
                control = fork(p)
            if n == 1111:
                right = fork(p)
            if n == 1231:
                ground = fork(p)
            checks = [] if n in (1108, 1234, 1235) else None
            pad = shot.keys(n)
            hits, path = shot.advance(p, pad, checks)
            if n <= 915:
                self.match(p, self.turn, n)
            elif extended is not None:
                self.match(p, extended, n)
            events.extend((n, *result) for result in hits)
            if 0x048648 in path:
                decisions.append((n, point(p, PLAYER)[0], point(p, JUNK)[0],
                                  p.word(0x09D6), p.byte(JUNK+53), p.byte(JUNK+3)))
            if 0x0488E6 in path:
                allocations.append(n)
            self.assertEqual([d for d in range(FIRST, 0x1518, 64) if p.byte(d)], [FIRST] if n >= 1221 else [], n)
            if n == 1108:
                self.assertEqual(checks[-1], (ARM, (26, 27), (35, 39), True))
                self.assertEqual(shot.actors(p, ARM), ((21, 20, 36), (3035, 381), 0xC407, 2))
                self.assertEqual(point(p, PLAYER), (3064, 431))
            if n == 1221:
                self.assertEqual((p.word(FIRST+10), p.byte(FIRST+1), point(p, FIRST)), (6, 0, (3035, 406)))
                self.assertNotIn(0x04CD15, path)
            if n == 1222:
                self.assertIn(0x04CD15, path)
                self.assertEqual((p.byte(0x7F8212), p.byte(0x7F8312)), (0, 0x29))
                self.assertEqual((p.byte(FIRST+24), p.byte(FIRST+17)), (0, 0x29))
                self.assertEqual((p.byte(BODY+24), p.byte(BODY+17)), (0xA0, 0x2D))
                self.assertEqual(shot.actors(p, FIRST), ((6, 20, 47), (3032, 406), 0xDE64, 2))
            if n == 1234:
                self.assertEqual(checks[0], (FIRST, (13, 10), None, False))
            if n == 1235:
                self.assertEqual(checks, [(FIRST, (9, 10), (2, 17), True)])
                self.assertEqual((point(p, PLAYER), p.word(FIRST+1), p.word(FIRST+26)),
                                 ((2977, 412), 4, 0xFC80))
            if n == 1236:
                self.assertIn(0x04CDD5, path)
                self.assertEqual((point(p, FIRST), p.word(FIRST+26)), ((2988, 409), 0x01C0))
            if n in (1108, 1235):
                owner = ARM if n == 1108 else FIRST
                control.put(owner+38, 0)
                self.assertEqual(shot.advance(control, pad)[0], [])
                self.assertEqual(control.byte(PLAYER+39), p.byte(PLAYER+39)+1)
                changed = {a for a in range(0x09D6, 0x1D18) if control.byte(a) != p.byte(a)}
                self.assertEqual(changed, {PLAYER+39, 0x0A08, 0x0A41, 0x0A62, 0x0A7B, owner+38})
        self.assertEqual(events, [(1108, ARM, (3035, 381), 27, 26), (1235, FIRST, (2986, 409), 26, 25)])
        self.assertEqual(decisions, [(668, 3064, 3022, 0x5B65, 13, 10), (792, 3064, 2970, 0x4D90, 0, 4),
                                     (1178, 2998, 3035, 0x01CF, 17, 14), (1220, 2977, 3035, 0xE614, 15, 12)])
        self.assertEqual(allocations, [1221])
        self.assertEqual((point(p, FIRST), p.byte(PLAYER+39)), ((2995, 413), 25))
        # Keep Right from +1111, preserving the selector draw while staying in the close band.
        for n in range(1111, 1222):
            hits, path = shot.advance(right, 256)
            self.assertFalse(hits)
            self.assertNotIn(0x0488E6, path)
            if n == 1220:
                self.assertEqual((point(right, PLAYER), point(right, JUNK)), ((3064, 431), (3035, 406)))
                self.assertEqual((right.word(0x09D6), right.byte(JUNK+53), right.byte(JUNK+3)), (0xE614, 7, 4))
        # Omit only Jump. The identical projectile reaches the same position and misses vertically.
        for n in range(1231, shot.END+1):
            checks = []
            hits, _ = shot.advance(ground, shot.keys(n, jump=False), checks)
            self.assertFalse(hits)
            self.assertEqual((point(ground, PLAYER), ground.byte(FIRST+1)), ((2977, 431), 2))
            if n == 1235:
                self.assertEqual((point(ground, FIRST), checks[0]), ((2986, 409), (FIRST, (9, 10), (21, 17), False)))
        self.assertEqual((point(ground, FIRST), ground.byte(PLAYER+39)), ((2969, 410), 26))


if __name__ == "__main__":
    unittest.main()
