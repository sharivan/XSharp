"""B72, X1 stage 07. Keep the player, actor $3D and camera on one clock.

The short controls cover boarding, the starts of both pulses and the
speed thresholds. For an uninterrupted ascent run the optional course.
No device feedback, later scene events or additional actors are supplied.
"""
from copy import copy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M
from test_x1_bank81_successors import player_probe
from test_x1_bank83_riders import actor, level, motion
from test_x1_pickup_walk import Window


D, P = 0x0E68, 0x0BA8
RIGHT, LEFT = 0x0100, 0x0200
LAST = 1364


def boarding(image):
    p = Window(image, db=0x86)
    p._ram = level(image, 7)._ram
    p.put(0x1F80, 7)
    # $85:98A1, stage 07 placement 31. Retain the Y fraction of the
    # managed entrance test. $87:ADD8 supplies both integer coordinates.
    actor(p, D, 0x3D, 1280*256, 4416*256 + 128)
    pre = player_probe(image, action=8, sub=2)
    for offset in range(0xA0):
        p.put(P + offset, pre.byte(P + offset))
    p.put(P, 1)
    p.put(P + 17, 0x62)
    p.put(P + 4, 341749, 3)
    p.put(P + 7, 1137993, 3)
    for offset, value in ((26, 376), (28, 0xFD80), (54, RIGHT), (56, RIGHT)):
        p.put(P + offset, value, 2)
    p.start(P)
    p.a = 0x26
    p.run(0x848F07)
    # Fall just outside the lift's contact window. The active room
    # spans X 1024..1535 and Y 4352..4575, with 256 by 224 visible.
    for address, value in ((0x1E4D, 1206), (0x1E50, 4352), (0x1E56, 1024),
                           (0x1E58, 1280), (0x1E5A, 4352), (0x1E5C, 4352)):
        p.put(address, value, 2)
    p.start(0)
    p.run(0x80DDF1)
    p.p &= ~M
    p.run(0x818208, stop=(0x818220,))
    p.start(D)
    p.run(0x80D546, limit=12000)
    return p


def visit(p, pad):
    p.start(0)
    p.put(0xA7, pad, 2)
    p.put(0xE8, 0)
    hooks = {0x8088A2: Window.notify, 0x8088CD: Window.notify}
    stops = (0x818526, 0x849FBF, 0x84A46D, 0x849D07)
    p.run(0x809A6A, stop=(0x81816B, *stops), hooks=hooks, limit=6000)
    if (p.pc, p.d, p.m, p.ix, p.trace[-1]) != (0x81816B, P, 8, 8, 0x818169):
        raise ValueError("Unexpected player boundary")
    before = p.trace.copy()
    player = (motion(p, P), p.byte(P + 43), p.byte(P + 44))
    # Preserve the real call stack. Both comparison paths meet here.
    # Window guards every subsequent read of the omitted +$83 counter.
    p.run(0x81817F, stop=(0x80D28D, *stops), hooks=hooks, limit=16000)
    if (p.pc, p.s, p.frames, p.trace[-1], p.m, p.ix, p.db) != (
            0x80D28D, 0x1FA, [("RTS", 0x1FD)], 0x80DE28, 8, 8, 0x86):
        raise ValueError("Unexpected foreground camera boundary")
    return before + p.trace, player


def lift_y(t):
    # Upward motion in units of 1/256 pixel. Count boarding as visit zero.
    y = 4480*256 + 128
    for first, count, speed in ((61, 321, 256), (382, 128, 384), (510, 384, 512), (894, 433, 256)):
        y -= max(0, min(t - first + 1, count))*speed
    return y + (256 if t >= 1328 else 0)


def pulse(t):
    if 62 <= t <= 74 and t % 2 == 0:
        return 3
    return int(1328 <= t <= 1330 or 1335 <= t <= 1338)


def edges(t):
    """World scroll and four effective limits after the foreground pass."""
    if t < 0:
        return 1206, 4352, 1024, 1280, 4352, 4352
    if t < 1328:
        left = min(1280, 1208 + 2*t)
        top = max(4352 - 2*t, lift_y(t)//256 - 160) + pulse(t)
        minimum = 4350 - 2*t if t < 15 else 2560
        return left, top, min(1280, left + 2), 1280, minimum, 4352
    # The effective lower edge closes from the published, pulsed top.
    # The rider remains left of the focus. Only two pixels open on the right.
    added = sum(pulse(i) for i in range(1328, min(t + 1, 1339)))
    top = max(2560, 2607 - 2*(t - 1328) + added)
    return 1280, top, 1280, 1282, 2560, max(2560, top - 2)


def expected(t):
    """Lift Y, player X/Y, scroll, limits, pulse, downward speed, old scroll."""
    x = 341749 + 376*(min(2, t + 1) - max(0, min(12, t - 1)))
    y = (lift_y(t)//256 - 32)*256 + 9
    return lift_y(t), x, y, *edges(t), pulse(t), 704 if t == 0 else 0, *edges(t - 1)[:2]


def camera(p):
    return tuple(p.word(address) for address in (0x1E4D, 0x1E50, 0x1E56, 0x1E58, 0x1E5A, 0x1E5C))


def requests(p):
    return tuple(p.word(address) for address in (0x1E5E, 0x1E60, 0x1E68, 0x1E6E, 0x1E70, 0x1E72))


def clone(p):
    q = copy(p)
    q._ram, q._ports = p._ram.copy(), p._ports.copy()
    return q


def countdown(t):
    n = min(1267, max(0, t - 60))
    return 64 - n if n < 64 else 16 - n % 16


def check_entry(test, p):
    test.assertEqual(motion(p, D), (1408*256, lift_y(-1), 0, 0))
    test.assertEqual(motion(p, P), (341749, 1137993, 376, -640))
    test.assertEqual(camera(p), edges(-1))
    test.assertEqual(requests(p), (1024, 1280, 4352, 4352, 96, 128))
    test.assertEqual((p.word(D + 2), p.byte(D + 44), p.byte(P + 44)), (0, 0, 0))


def check_visit(test, p, t):
    pad = RIGHT if t < 2 else LEFT if t < 14 else 0
    pcs, pre = visit(p, pad)
    order = (0x80D203, 0x818136, 0x81817F, 0x80D271, 0x80D546, 0x87AE07,
             0x87AE13, 0x80D28A, 0x80DDF1, 0x80E1CB, 0x80DE28)
    steps = [pcs.index(addr) for addr in order]
    test.assertEqual(steps, sorted(steps))
    test.assertEqual(p.byte(0x0B9C), (t + 1) & 255)
    test.assertEqual(camera(p), edges(t))
    test.assertEqual((p.word(0x1E6A), p.word(0x1E6C)), edges(t - 1)[:2])
    test.assertEqual(requests(p), (1280, 1280, 2560, 4352, 128, 160) if t < 1328 else
                     (1280, 1536, 2560, 2560, 96, 128))
    test.assertEqual(p.byte(0x1E7A), 76 - t if 61 <= t <= 75 else 1343 - t if 1328 <= t <= 1342 else 0)
    test.assertEqual(0x80E1C1 in pcs, pulse(t) != 0)
    y, x, py = expected(t)[:3]
    vy = -704 if t == 0 else 0
    vx = 376 if t < 2 else -376 if t <= 14 else 0
    test.assertEqual(pre, ((x, 1138697 if t == 0 else expected(t - 1)[2], vx, vy), 0, 0))
    test.assertEqual(motion(p, P), (x, py, vx, vy))
    test.assertEqual((p.byte(P + 39), p.byte(P + 44), p.byte(D + 44)), (16, 4, 4))
    speed = lift_y(t - 1) - y if t <= 1326 else 0
    test.assertEqual(motion(p, D), (1408*256, y, 0, speed))
    phase = 2 if t < 60 else 0x0202 if t == 60 else 0x0402 if t <= 1326 else 4 if t == 1327 else 0x0104
    test.assertEqual(p.word(D + 2), phase)
    test.assertEqual((p.byte(D + 51), p.byte(D + 52), p.byte(D + 53)),
                     (max(0, 60 - t), countdown(t), 64 if t <= 60 else 16))
    if t in (0, 1, 1328):
        calls = [{0: 0x87AE31, 1: 0x818612, 1328: 0x87AEB4}[t]]
    else:
        calls = [0x87AE8A] if 124 <= t <= 1324 and (t - 124) % 16 == 0 else []
    test.assertEqual(p.requests, calls)
    test.assertEqual(0x87AE2B in pcs, t == 0)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 image")
class ElevatorFollow(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X1")

    def test_boarding_delay_ascent_thresholds_and_settlement(self):
        p = boarding(self.image)
        check_entry(self, p)
        for t in range(77):
            check_visit(self, p, t)
        # These are local inputs for the remaining seam checks. The
        # optional course repeats every check without these assignments.
        for first, last in ((123, 125), (380, 383), (508, 511), (892, 895), (1323, LAST)):
            t = first - 1
            p.put(0x0B9C, (t + 1) & 255)
            p.put(D + 7, lift_y(t), 3)
            p.put(D + 28, lift_y(t - 1) - lift_y(t), 2)
            p.put(D + 52, countdown(t))
            p.put(P + 7, expected(t)[2], 3)
            p.put(0x1E50, edges(t)[1], 2)
            for t in range(first, last + 1):
                check_visit(self, p, t)

    def test_dispatch_and_anchor_boundaries(self):
        entry = boarding(self.image)
        for x, distance, hp, accepted in (
                (1311, -32, 16, False), (1312, -33, 16, False), (1312, -32, 16, True),
                (1502, 45, 16, True), (1502, 46, 16, False), (1503, 0, 16, False),
                (1408, 0, 0x80, False)):
            p = clone(entry)
            p.put(P + 4, x*256 + 255, 3)
            y = (4480 + distance)*256 + 37
            p.put(P + 7, y, 3)
            p.put(P + 39, hp)
            p.start(D)
            p.run(0x80D546, hooks={0x8088A2: Window.notify}, limit=12000)
            with self.subTest(x=x, distance=distance, hp=hp):
                self.assertEqual(motion(p, P), (x*256 + 255, 4448*256 + 37 if accepted else y, 376, -640))
                self.assertEqual((p.byte(P + 44), p.byte(D + 44)), (4, 4) if accepted else (0, 0))
                self.assertEqual(p.requests, [0x87AE31] if accepted else [])
                self.assertEqual(0x87AE2B in p.trace, accepted)
                self.assertEqual(p.word(D + 2), 2 if accepted else 0)

    def test_visibility_boundary_and_departed_rider(self):
        # The controller gates on the previous scroll and only clears
        # its contact after entry. Losing the rider does not restart it.
        entry = boarding(self.image)
        check_visit(self, entry, 0)
        for sx, sy, active in ((-65, 128, False), (-64, 128, True), (319, 128, True), (320, 128, False),
                               (128, -65, False), (128, -64, True), (128, 287, True), (128, 288, False)):
            p = clone(entry)
            p.put(P + 5, 1311, 2)
            p.put(0x1E4D, 1408 - sx, 2)
            p.put(0x1E50, 4480 - sy, 2)
            p.start(D)
            p.run(0x80D546, hooks={0x8088A2: Window.notify}, limit=12000)
            with self.subTest(sx=sx, sy=sy):
                self.assertEqual((p.word(D + 2), p.byte(D + 51), p.byte(D + 44)),
                                 (2, 59, 0) if active else (2, 60, 4))
                self.assertEqual(0x87AE07 in p.trace, active)
                self.assertEqual(0x87AE04 in p.trace, not active)
                self.assertNotIn(0x87AE13, p.trace)
                self.assertFalse(p.requests)


if __name__ == "__main__":
    unittest.main()
