"""B99. Keep X1's walking phase across an ordinary two- or eight-HP award.

Exercise every cell of both walk scripts from the successful-contact
action. Separately, approach a settled item on a controlled flat floor
and run the native player, slot selection, overlap and recovery in order.
The tests never supply cartridge feedback, a checkpoint value after the
release boundary, an external response or a permanent pickup.
"""
from copy import copy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x1_bank81_effects import settled


P, I = 0x0BA8, 0x1628
LEFT, RIGHT, FLOOR = 2, 1, 4
ROWS = ((2, 2, 3, 3, 3, 2, 2, 3, 3, 3), (3, 3, 3, 2, 3, 3, 3, 3, 2, 3))


def position(p):
    return p.word(P + 5)*256 + p.byte(P + 4), p.word(P + 8)*256 + p.byte(P + 7)


def pose(p):
    return p.word(P + 20), p.byte(P + 23) & 127, p.byte(P + 19), p.byte(P + 80)


def cell(firing, t):
    """Expected row pointer, cell, ticks and shot timeout after t moving visits."""
    durations = ROWS[firing]
    elapsed = t % sum(durations)
    for i, count in enumerate(durations):
        if elapsed < count:
            return ((0xA424 if firing else 0xA39E) + 3*i, (13 if firing else 3) + i,
                    count - elapsed, 31 - t if firing else 255)
        elapsed -= count
    raise AssertionError("Missing walk cell")


class Window(Probe):
    restored = False

    def _call_stack(self):
        return self.frames

    def byte(self, address):
        if (address & 65535) in (P + 131, 0x1F81):
            target = self._address(address)
            if target == 0x7E0000 + P + 131 or self.restored and target == 0x7E1F81:
                raise ValueError("Read of an omitted counter or unknown checkpoint")
        return super().byte(address)

    def start(self, direct):
        # Independent entries. Retain WRAM. Discard the previous bounded
        # call stack when starting a new player or item window.
        self.d, self.s = direct, 0x1FF
        self.p |= M | X
        self.x &= 255
        self.y &= 255
        self.frames = []
        self.requests = []

    def notify(self):
        self.requests.append(self.trace[-1])


def prepare(image, firing, *, amount=None, hp=14):
    p = Window(image, db=0x86)
    if amount is not None:
        p._ram = settled(image, 2, 2 if amount == 2 else 0)._ram
    for address, value in ((0x1F80, 5), (P, 1), (P + 1, 2), (P + 2, 4), (P + 39, hp), (0x1F9A, 22),
                           (P + 111, 0 if firing else 0x22), (P + 80, 31 if firing else 255)):
        p.put(address, value)
    x, y = (166, 111) if amount is not None else (512, 192)
    for address, value in ((P + 5, x), (P + 8, y), (P + 32, 0xA552)):
        p.put(address, value, 2)
    return p


def walk(p, pad=LEFT, support=FLOOR):
    p.start(P)
    p.put(P + 55, pad)
    p.put(P + 43, support)
    p.run(0x818136, stop=(0x818167,), limit=5000)
    if (p.pc, p.s, p.frames, p.m, p.ix, p.db) != (0x818167, 0x1FF, [], 8, 8, 0x86):
        raise ValueError("Unexpected player action boundary")


def item(p):
    p.start(I)
    p.run(0x82E4CE, stop=(0x849FBF,), hooks={0x8088CD: Window.notify})
    if p.pc == 0x849FBF:
        p.restored = True


def tick(p):
    # Keep the actual player caller, including the stored direct page
    # and return addresses. The paths around +$83 meet at $81:817F.
    p.start(0)
    p.put(P + 55, LEFT)
    p.put(P + 43, FLOOR)
    p.put(0xE8, 0)
    p.run(0x80D203, stop=(0x81816B,), limit=6000)
    if (p.pc, p.d, p.m, p.ix, p.trace[-1]) != (0x81816B, P, 8, 8, 0x818169):
        raise ValueError("Unexpected player boundary")
    before = p.trace.copy()
    p.run(0x81817F, stop=(0x80D267, 0x849FBF), hooks={0x8088CD: Window.notify}, limit=6000)
    if p.pc == 0x849FBF:
        p.restored = True
    elif (p.pc, p.s, p.frames) != (0x80D267, 0x1FC, []):
        raise ValueError("Unexpected item suffix")
    return before + p.trace


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
class PickupWalk(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X1")

    def _hold(self, prior, amount):
        p = copy(prior)
        p._ram, p._ports = prior._ram.copy(), prior._ports.copy()
        p.trace, p.writes, p.executed, p.branch_results, p.ram_code = [], [], {}, {}, {}
        for off, value in ((0, 1), (1, 2), (2, 6), (10, 2), (11, 2 if amount == 2 else 0)):
            p.put(I + off, value)
        item(p)
        self.assertIn(0x849F85, p.trace)
        self.assertEqual((p.word(P + 2), p.byte(0x0C12), p.byte(0x0C16)), (0x0218, 4, 4))
        self.assertEqual((p.byte(I + 39), p.byte(I + 38), p.byte(I)), (amount, 4, 129))
        for v in range(1, 4*amount + 2):
            walk(p)
            self.assertIn(0x818B43, p.trace)
            self.assertEqual(p.word(P + 2), 0x0218)
            item(p)
            self.assertEqual(p.requests, [0x82E58E] if v % 4 == 0 else [])
            self.assertEqual(p.restored, v == 4*amount + 1)
            self.assertEqual((p.byte(P + 39) & 127, p.byte(0x0C16)), (14 + v//4, 0 if p.restored else 4))
            self.assertEqual((position(p), pose(p)), (position(prior), pose(prior)))
        self.assertEqual((p.pc, p.trace[-1], p.word(P + 2), p.byte(0x0C12)),
                         (0x849FBF, 0x849FBB, 0x0204, 4))
        return p

    def test_both_sizes_every_phase_of_both_walks(self):
        for firing in (False, True):
            prior = prepare(self.image, firing)
            seen = set()
            for t in range(1, sum(ROWS[firing]) + 1):
                walk(prior)
                self.assertEqual(pose(prior), cell(firing, t))
                seen.add(pose(prior)[1:3])
                for amount in (2, 8):
                    with self.subTest(firing=firing, contact=t, amount=amount):
                        p = self._hold(prior, amount)
                        walk(p)
                        path = (0x818403, 0x818405, 0x818425, 0x818446, 0x818468, 0x81847D)
                        self.assertEqual(tuple(pc for pc in p.trace if pc in path), path)
                        self.assertNotIn(0x81840C, p.trace)
                        self.assertEqual((p.word(P + 2), pose(p)), (0x0204, cell(firing, t + 1)))
                        self.assertEqual(position(p), (512*256 - (t + 1)*376, 192*256))
            self.assertEqual(len(seen), sum(ROWS[firing]))

    def test_timeout_reaches_zero_at_contact_and_wraps_after_release(self):
        for t in range(1, 29):
            prior = prepare(self.image, True)
            prior.put(P + 80, t)
            for _ in range(t):
                walk(prior)
            _, index, remaining, timer = pose(prior)
            self.assertEqual(timer, 0)
            p = self._hold(prior, 2)
            walk(p)
            self.assertIn(0x819552, p.trace)
            self.assertIn(0x819559, p.trace)
            i = index - 13
            if remaining == 1:
                i = (i + 1) % 10
                ticks = ROWS[0][i]
            else:
                ticks = remaining - 1
            self.assertEqual(pose(p), (0xA39E + 3*i, 3 + i, ticks, 255), t)
            self.assertEqual(p.byte(P + 111), 0x22)

    def test_direction_and_support_on_release(self):
        for firing in (False, True):
            prior = prepare(self.image, firing)
            for _ in range(19):
                walk(prior)
            for pad, support, action, resume, delta in (
                (RIGHT, FLOOR, 0x0204, 0, 376), (0, FLOOR, 0, 10, 0),
                (LEFT, LEFT | FLOOR, 0, 0, 0), (LEFT, 0, 8, 0, 0),
            ):
                p = self._hold(prior, 2)
                walk(p, pad, support)
                self.assertNotIn(0x81840C, p.trace)
                self.assertEqual((p.word(P + 2), p.byte(P + 79)), (action, resume))
                self.assertEqual(position(p)[0] - position(prior)[0], delta)
                self.assertEqual(pose(p), cell(firing, 20 if delta else 19))

    def test_real_contact_item_selection_awards_and_release(self):
        for amount, hp, firing in ((2, 14, False), (8, 14, True), (8, 21, False)):
            p = prepare(self.image, firing, amount=amount, hp=hp)
            contact, item_y, shape = (19, 123, 0xD89B) if amount == 2 else (18, 121, 0xD8A5)
            self.assertEqual((p.word(I + 5), p.word(I + 8), p.byte(I + 2), p.word(I + 32)),
                             (128, item_y, 4, shape))
            due = min(amount, 22 - hp)
            release = 4*due + 1
            for t in range(1, contact + release + 2):
                pcs = tick(p)
                v = t - contact
                moved = t if v < 0 else contact + int(v > release)
                with self.subTest(amount=amount, hp=hp, contact_offset=v):
                    self.assertIn(0x80D22C, pcs)
                    self.assertEqual(0x818B43 in pcs, 1 <= v <= release)
                    self.assertEqual(0x80D25F in pcs, 1 <= v <= release)
                    self.assertEqual(0x80D264 in pcs, not 1 <= v <= release)
                    self.assertEqual(0x82E4B9 in pcs, v <= 0)
                    self.assertEqual(0x82E4C1 in pcs, v == 0)
                    self.assertEqual(0x849F85 in pcs, v == 0)
                    self.assertEqual(0x849FAD in pcs, v == release)
                    self.assertEqual(p.pc == 0x849FBF, v == release)
                    self.assertEqual(p.requests, [0x82E58E] if 0 < v < release and v % 4 == 0 else [])
                    self.assertEqual(p.word(P + 2), 0x0218 if 0 <= v < release else 0x0204)
                    self.assertEqual(p.byte(P + 39) & 127, hp + min(due, max(0, v)//4))
                    self.assertEqual([p.byte(0x1F13 + i) for i in range(7)], [int(0 <= v < release)]*7)
                    self.assertEqual(position(p), (166*256 - moved*376, 111*256))
                    self.assertEqual(pose(p), cell(firing, moved))
                    self.assertEqual(0x81840C in pcs, t == 1)
            self.assertEqual(p.word(I), 0)


if __name__ == "__main__":
    unittest.main()
