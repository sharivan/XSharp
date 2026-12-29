"""A07. Five separate Chameleon approaches and an isolated timing control.

Use the checkpoint and player windows from test_x1_chameleon_axemax. Each
cave approach supplies one initial alignment and the reset seed, then only
controller data and queue consumption. The flat-floor control instead runs
just the two slot bridges with the managed test's fixed player and camera.
No interrupts, device feedback or display.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import M, Probe
from test_x1_bank82_successors import motion
from test_x1_bank83_riders import actor, visit
from test_x1_chameleon_axemax import (
    P, LEFT, RIGHT, JUMP, begin, step, fork, entry, location, load_game, placements,
)


BODY, ROCK, SEED = 0x0E68, 0x1428, 0x0BA6
POOL = range(ROCK, 0x1628, 64)
# Initial alignment, start and claim ages, two floor ages, settled Y,
# post-debris seed, reload draws and age of actual receiver collision.
CAVE = {
    25: (1599, 719, -67, -43, 28, 39, 687, 0xB3F8, (0xC0C8, 0x0825, 0xC8B4, 0xF56B), 280),
    26: (1836, 719, -67, -52, 31, 44, 719, 0xF458, (0x5424, 0xD95E), 226),
    28: (2144, 703, -23, -23, 32, 46, 687, 0x8245, (0x9016, 0x7FEC), 224),
    29: (2395, 687, -42, -37, 31, 44, 687, 0x8640, (0x1756, 0x4992, 0xAF9B), 253),
    30: (2914, 687, -6, -6, 30, 42, 671, 0x558C, (0x8814, 0xEF9D), 220),
}


def sequence(p):
    return p.word(BODY + 20), p.byte(BODY + 19), p.byte(BODY + 23)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class ChameleonCragMan(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X1")
        cls.markers = placements.decode_directory(image, placements.DIRECTORIES["X1"])[2][2]
        cls.start = begin(image)
        for _ in range(175, 208):
            step(cls.start, RIGHT)
        cls.addClassCleanup(delattr, cls, "start")

    def test_all_five_cave_placements(self):
        self.assertEqual([r.index for r in self.markers if (r.kind, r.selector) == (3, 0x34)], list(CAVE))
        for index, case in CAVE.items():
            with self.subTest(marker=index):
                self._approach(index, *case)

    def _approach(self, index, x, y, first, claim, fall, settle, floor, debris, rolls, catch):
        p = fork(self.start)
        q = fork(p, share=True)
        q.p &= ~M
        q.run(0x808077, stop=(0x80807D,), limit=4)
        self.assertEqual(p.word(SEED), 0x0D37)
        left = {28: 1983, 30: 2848}.get(index, x - 128)
        entry.layers._camera(p, left, 512, x)
        for address, value in ((P + 8, y), (P + 34, x), (P + 36, y)):
            p.put(address, value, 2)
        marker = self.markers[index]
        side = 1 if index == 30 else -1
        direction = LEFT if side > 0 else RIGHT
        for age in range(first, 0):
            step(p, direction)
            if age == claim:
                self.assertEqual(entry.preload.claims(p, self.markers), [(index, BODY)])
                self.assertEqual((p.word(BODY), p.word(BODY + 10)), (1, 0x34))
                self.assertEqual(p.word(BODY + 12), 0xFA02 + 5 * index)
                self.assertEqual(location(p, BODY), (marker.x, marker.y))
            if age > claim:
                self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 39)), (2, 127))
                self.assertEqual(location(p, BODY), (marker.x, marker.y))
        # Release at the cutoff versus one more input toward the actor.
        held = fork(p)
        for _ in range(4):
            step(held, 0)
            self.assertEqual(location(held, P), (marker.x + side * 80, y))
            self.assertEqual((held.byte(BODY + 1), held.word(BODY + 28)), (2, 0))
            self.assertNotIn(0x83D8FD, held.trace)
        ready = fall + 97
        offer = ready + 30 * len(rolls)
        release = catch + 61
        # Use a jump after the first movement to stay out of the aimed path.
        end = release + 26 if index in (28, 30) else catch + 1
        for age in range(end + 1):
            step(p, direction if age == 0 else JUMP if age >= release + 6 else 0)
            if age < release + 6:
                self.assertEqual(location(p, P), (marker.x + side * 79, y), age)
            self.assertEqual(0x83D8FD in p.trace, age == 0)
            self.assertEqual(p.byte(P + 39), 16)
            self._body(p, age, marker, fall, settle, floor, ready, offer, catch, release)
            if age == fall:
                self._debris(p, marker.x, floor, debris)
            draw = ready < age <= offer and (age - ready) % 30 == 0
            self.assertEqual(0x83D9B7 in p.trace, draw)
            if draw:
                self.assertEqual(p.word(SEED), rolls[(age - ready) // 30 - 1])
                self.assertEqual((p.word(SEED) & 15) >= 10, age == offer)
            if age >= offer:
                self._rock(p, age, marker.x, floor, side, offer, catch, release)
            else:
                self.assertEqual(p.word(ROCK), 0)

    def _body(self, p, age, marker, fall, settle, floor, ready, offer, catch, release):
        if age < fall:
            raw_y = marker.y * 256 + 32 * age * (age + 1)
            upward = -64 * age
        else:
            n = min(age, settle) - fall
            fraction = 32 * fall * (fall + 1) & 255
            raw_y = floor * 256 + fraction - n * fall * 16 + 32 * n * (n + 1)
            if age >= settle:
                raw_y = floor * 256 + (raw_y & 255)
            upward = fall * 16 - 64 * n
        self.assertEqual(motion(p, BODY), (marker.x * 256, raw_y, 0, upward), age)
        self.assertEqual(p.byte(BODY + 47), 255 if age < fall else 0)
        self.assertEqual(bool(p.byte(BODY + 43) & 4), age == fall or age >= settle)
        for pc, when in ((0x83D924, fall), (0x83D965, settle), (0x83D972, fall + 51),
                         (0x83D998, ready), (0x83D9C7, offer), (0x83DA1C, catch),
                         (0x83DA43, release), (0x83DA8E, release + 25)):
            self.assertEqual(pc in p.trace, age == when, (age, hex(pc)))
        phase = (4 if age < fall else 6 if age < fall + 51 else 8 if age < ready else
                 10 if age < offer or age >= release + 25 else 12 if age < catch else 14)
        latch = settle <= age < fall + 51 or release <= age < release + 25
        self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 2), p.byte(BODY + 3)), (phase, int(latch), 0))
        self.assertEqual(p.word(BODY + 32), 0xD024 if age < fall + 51 else 0xD02E)
        self.assertEqual(p.word(BODY + 39), 127 if age < ready else 0x0308)
        if age >= ready:
            elapsed = max(0, min(age, offer) - ready) + max(0, age - release - 25)
            self.assertEqual(p.byte(BODY + 53), 30 - elapsed % 30)
        else:
            self.assertEqual(p.byte(BODY + 53), 0)

    def _debris(self, p, x, y, seed):
        self.assertLess(p.trace.index(0x83D940), p.trace.index(0x83D947))
        self.assertEqual((p.trace.count(0x8282D3), p.trace.count(0x849086)), (8, 16))
        self.assertEqual(p.word(SEED), seed)
        for i, slot in enumerate(range(0x1968, 0x1A68, 32)):
            self.assertEqual((p.byte(slot), p.byte(slot + 10)), (1, 0x2B))
            if i < 3:
                dx, dy, vx, vy = ((11, 4, 805, 895), (-10, 9, -560, 1059), (0, -13, 0, 1383))[i]
                self.assertEqual(location(p, slot), (x + dx, y + dy))
                self.assertEqual(motion(p, slot)[2:], (vx, vy))
            else:
                self.assertEqual(location(p, slot), (x, y))

    def _rock(self, p, age, x, floor, side, offer, catch, release):
        if age < catch:
            self.assertEqual(sequence(p), (0xA99B, 1, 142))
            self.assertEqual((p.word(ROCK + 10), p.word(ROCK + 12)), (0x17, BODY))
            self.assertEqual(p.word(ROCK), 1 if age == offer else 0x201)
        if offer < age <= catch:
            n = age - offer - 1
            self.assertEqual(motion(p, ROCK), (256 * x, 520 * 256 + 32 * n * (n + 1), 0, -64 * n))
            self.assertEqual(p.word(ROCK + 32), 0xC2D5)
        self.assertEqual(0x83A7DC in p.trace, age == catch)
        if age == catch:
            self.assertLess(p.trace.index(0x83A7DC), p.trace.index(0x83DA1E))
            self.assertEqual((p.byte(BODY + 11), sequence(p)), (1, (0xA99E, 4, 143)))
        if catch <= age < release:
            self.assertEqual(p.word(ROCK), 0)
        if age == release:
            self.assertEqual((p.word(ROCK), p.word(ROCK + 10)), (1, 0x1717))
            self.assertEqual(sequence(p), (0xA9AD, 1, 146))
            self.assertEqual(location(p, ROCK), (x + side * 22, floor - 8))
        if age > release:
            self.assertEqual(p.word(ROCK), 0x401)
            self.assertEqual(p.byte(ROCK + 11), 10 if side > 0 else 22)
            n = age - release - 1
            # Integer spawn stores leave the incoming fractional Y in place.
            fraction = 0 if side > 0 else 192
            self.assertEqual(motion(p, ROCK), (
                (x + side * 22) * 256 + n * side * 914,
                (floor - 8) * 256 + fraction + n * 456, side * 914, -456,
            ))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class CragManSlotControl(unittest.TestCase):
    def test_managed_floor_and_target_with_both_slot_orders(self):
        # Recreate the isolated CommonEnemyIntegrationTests geometry. The
        # material table is a fixture, separate from the five stage runs.
        p = Probe(load_game("X1"), db=0x86)
        p.put(0x0B92, 0x7F0000, 3)
        p.put(0x7F0001, 0x34)
        for column in range(16):
            p.put(0x7E2000 + 2 * (192 + column), 1, 2)
        p.put(0x1F9A, 16)
        p.put(0x1E50, 16, 2)
        p.put(SEED, 1, 2)
        actor(p, BODY, 0x34, 100 * 256, 100 * 256)
        actor(p, P, 0, 150 * 256, 100 * 256)
        p.put(P + 32, 0xA552, 2)
        p.put(P + 39, 32)
        for t in range(153):
            visit(p, t)
            self.assertEqual(p.pc, 0x80FACF)
            self.assertEqual(0x83D924 in p.trace, t == 26)
            self.assertEqual(0x83D965 in p.trace, t == 35)
            self.assertEqual(0x83D998 in p.trace, t == 123)
            if t == 35:
                p.put(SEED, 0x0109, 2)
            if t >= 35:
                self.assertEqual((p.word(SEED), p.word(ROCK)), (0x0109, 0))
                self.assertEqual(motion(p, BODY), (25600, 44912, 0, -176))
                self.assertEqual(p.byte(BODY + 53), 0 if t < 123 else 153 - t)
        # Saturation at the gate consumes the same draw.
        full = fork(p)
        for slot in POOL:
            full.put(slot, 1)
        visit(full, 153)
        self.assertEqual((full.word(SEED), full.byte(BODY + 1), full.byte(BODY + 53)), (0x030C, 10, 30))
        self.assertNotIn(0x83D9C7, full.trace)
        visit(p, 153)
        self.assertEqual((p.word(SEED), location(p, ROCK), p.word(ROCK + 10)), (0x030C, (100, 24), 0x17))
        for parent_first in (False, True):
            self._catch(fork(p), parent_first)

    def _catch(self, p, parent_first):
        # In the test order, factor projectile initialization out as a
        # separate NotifySpawn equivalent before its first motion call.
        if parent_first:
            visit(p, 154)
        visit(p, 154, ROCK, 0x80D4E9)
        self.assertEqual((p.pc, motion(p, ROCK)), (0x80F86B, (25600, 6144, 0, 0)))
        if not parent_first:
            visit(p, 154)
        for n in range(1, 33):
            if parent_first and n > 1:
                visit(p, 153 + n)
            visit(p, 154 + n, ROCK, 0x80D4E9)
            self.assertEqual(0x83A7DC in p.trace, n == 32)
            self.assertEqual(motion(p, ROCK), (25600, 6144 + 32 * n * (n + 1), 0, -64 * n))
            if not parent_first and n < 32:
                visit(p, 154 + n)
        self.assertEqual((p.word(ROCK), p.byte(BODY + 11), p.byte(BODY + 1)), (0, 1, 12))
        self.assertEqual(sequence(p), (0xA99B, 1, 142))
        for update in range(1, 63):
            visit(p, 185 + update)
            self.assertEqual(0x83DA1E in p.trace, update == 1)
            self.assertEqual(0x83DA43 in p.trace, update == 62)
            self.assertEqual(bool(p.word(ROCK)), update == 62)
            if update == 1:
                self.assertEqual(sequence(p), (0xA99E, 4, 143))
                if not parent_first:
                    self._restart(fork(p), 7, 0xA99B, 1, 62)
                    self._restart(fork(p), 8, 0xA9A7, 32, 37)
            if update == 37:
                self.assertEqual(sequence(p), (0xA9A7, 20, 143))
        self.assertEqual((p.word(ROCK + 10), location(p, ROCK)), (0x1717, (122, 167)))
        visit(p, 248, ROCK, 0x80D4E9)
        self.assertEqual((p.byte(ROCK + 11), motion(p, ROCK)[2:]), (2, (722, 722)))
        self.assertIn(0x83A782, p.trace)

    def _restart(self, p, selector, pointer, timer, release):
        # Counterfactual selector restart on a clone after acceptance.
        p.d, p.a = BODY, selector
        p.run(0x848F07)
        self.assertEqual(sequence(p)[:2], (pointer, timer))
        for tick in range(1, release + 1):
            visit(p, 186 + tick)
            self.assertEqual(bool(p.word(ROCK)), tick == release)
        self.assertEqual((p.word(ROCK + 10), location(p, ROCK)), (0x1717, (122, 167)))


if __name__ == "__main__":
    unittest.main()
