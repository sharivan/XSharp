"""B162. A real Pararoid scrap shot, plus the separate hit in the extended Slope Jumps branch."""

from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_obj_order import Submission, address, project
from native_probe import M, X
from native_x2_moth_hold import BINDINGS
from native_x2_moth_scraps import (BODY, CONTACT, FIRST, PLAYER, clear, fork, observe, player,
                                  point, pose, source)
from test_x2_bank04_pararoid import JUNK, fixture, stage
from test_x2_pararoid_tube import CELLS, AFTER

# Initial RNG, collision pointer, logical pose, part pointer, left-facing OBJ offset and side.
SHAPES = ((1, 0xDE64, 47, 0x0DE8F1, -4, -4, 8),
          (3, 0xDE6E, 48, 0x0DE8F6, -10, -10, 16),
          (5, 0xDE6E, 48, 0x0DE8F6, -10, -10, 16),
          (7, 0xDE78, 49, 0x0DE8FB, -7, -8, 16))


def base(image):
    p = fork(stage(image)[0])
    p.run(0x00CE41, limit=1500)
    p.put(0x7F5E, 0)
    for a, v in zip(CELLS, AFTER, strict=True):
        p.put(a, v, 2)
    return p


def shot(start, seed, right):
    p = fork(start)
    for a, v in ((0x1E5D, 2816), (0x1E60, 256), (0x1E68, 3072), (0x1E6C, 480),
                 (0x09D6, seed), (PLAYER, 0x0201), (PLAYER+32, 0xA153), (JUNK, 0x0201),
                 (JUNK+10, 0x14), (JUNK+5, 3024), (JUNK+8, 406)):
        p.put(a, v, 2)
    p.put(PLAYER+39, 16)
    p.put(PLAYER+17, 64)
    player(p, 3024+(7 if right else -7), 407)
    p.put(JUNK+17, 64 if right else 0)
    p.d = JUNK
    p.p |= M | X
    p.run(0x0488CF, limit=3500)
    return p


def projectile(p, t):
    clear(p, t)
    p.p |= M | X
    p.d = p.x = p.y = 0
    events = observe(p)
    p.run(0x00D15A, limit=9000)
    p.trace = list(p.trace)
    return events


def replay(start, before, held, *, strength=None, armor=True):
    """Use only the preceding low WRAM state and a separately reconstructed tube floor."""
    p = fork(start)
    for a, value in enumerate(before):
        p.put(a, value)
    for i, mask in enumerate(BINDINGS):
        p.put(0x7EFFC0+i, mask)
    if strength is not None:
        p.put(BODY+38, strength)
    if not armor:
        p.put(0x1FD0, p.byte(0x1FD0) & ~4)
    p.put(0xA8, held, 2)
    for a in (0xA4, 0xA5, 0xA6, 0xA7, 0x09D3, *range(0xE8, 0xEE), 0x1F38):
        p.put(a, 0)
    events = observe(p)
    p.run(0x0098EE, stop={0x009902}, limit=90000)
    if p.pc != 0x009902 or 0x0098FB not in p.trace:
        raise AssertionError("Incomplete encounter pass")
    p.trace = []
    # Apply the HUD acknowledgement only. This is a bounded CPU control.
    p.run(0x00D564, stop={0x00D569})
    return p, events


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class ScrapShots(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.p = base(cls.image)

    def test_queued_projectile_first_contact_and_rebound(self):
        record = next(r for r in fixture(False) if r[7] == 6)
        self.assertEqual((record[0], record[3] >> 8, record[4] >> 8), (2799, 3024, 406))
        for seed, box, frame, pointer, dx, dy, side in SHAPES:
            for right in (False, True):
                with self.subTest(seed=seed, right=right):
                    p = shot(self.p, seed, right)
                    self.assertEqual((p.pc, p.byte(JUNK+24), p.byte(JUNK+39)), (0x048919, 60, 2))
                    self.assertEqual((p.word(FIRST+10), point(p, FIRST)), (6+0x4000*right, (3024, 406)))
                    events = projectile(p, 0)
                    self.assertEqual((p.pc, p.word(FIRST+32), pose(p, FIRST)),
                                     (0x00D17B, box, (6, 20, frame)))
                    self.assertEqual((p.word(0x09D6), p.byte(FIRST+11)), (seed, 64*right))
                    half = {47: (4, 3), 48: (6, 5), 49: (8, 7)}[frame]
                    for record_offset in (0, 5):
                        addr = 0x060000 + box + record_offset
                        self.assertEqual((p.word(addr), p.byte(addr+2), p.byte(addr+3)), (0, *half))
                    self.assertEqual((p.byte(FIRST+38), p.byte(FIRST+39), p.byte(FIRST+40)), (2, 4, 3))
                    self.assertEqual([e.status & 255 for e in events if e.pc == CONTACT], [0])
                    self.assertEqual((p.byte(PLAYER+39), source(events)), (16, []))
                    x, y = point(p, FIRST)
                    sub = Submission(FIRST, 0, x, y, p.byte(FIRST+17), 20, frame, p.byte(FIRST+24))
                    self.assertEqual(address("X2", self.image, sub), pointer)
                    part, = project("X2", self.image, (sub,), (2816, 256), 0)
                    self.assertEqual((part.entry.x+2816-x, part.entry.y+256-y, part.entry.side),
                                     (-dx-side if right else dx, dy, side))
                    events = projectile(p, 1)
                    self.assertEqual(source(events), [(FIRST, (3031 if right else 3017, 406), 16, 14)])
                    self.assertEqual((p.word(FIRST+1), p.byte(PLAYER+39)), (4, 142))
                    self.assertIn(0x04CD9D, p.trace)
                    self.assertNotIn(0x04CDA3, p.trace)
                    p.put(PLAYER+39, 16)
                    p.put(0x0A62, 0)
                    events = projectile(p, 2)
                    self.assertIn(0x04CDD5, p.trace)
                    self.assertFalse([e for e in events if e.pc == CONTACT])
                    self.assertEqual((p.word(FIRST+26), p.byte(PLAYER+39)), (0xFE40 if right else 448, 16))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_PARAROID_DISPLAY"), "Supply the private P164 captures")
    def test_only_player_debit_in_the_observed_extension_and_strength_forks(self):
        import linux_x2_pararoid_order as display
        low = display.receipt(Path(os.environ["XSHARP_TEST_PARAROID_DISPLAY"])/"normal", "normal")[0]
        totals = Counter()
        for t in range(1, 1148):
            row = display.block(low, t)
            self.assertEqual(row[PLAYER+39], 28 if t < 959 else 27, t)
            self.assertFalse(any(row[FIRST:0x1518:64]), t)
            for d in range(0x1818, 0x1D18, 32):
                if row[d] and row[d+10] in (22, 43):
                    totals[row[d+10], row[d+22]] += 1
        self.assertEqual(totals, {(22, 20): 4876, (43, 20): 707})
        before, after = (display.block(low, t) for t in (958, 959))
        self.assertEqual((before[BODY+10], before[BODY+38], before[0x1FD0]), (18, 2, 111))
        held = display.held(959)
        self.assertEqual(held, 0xC000)
        for strength, armor, hp in ((None, True, 27), (0, True, 28), (None, False, 26), (4, True, 25)):
            p, events = replay(self.p, before, held, strength=strength, armor=armor)
            expected = [] if strength == 0 else [(BODY, (2899, 382), 28, hp)]
            self.assertEqual(source(events), expected)
            self.assertEqual((p.byte(PLAYER+39), p.byte(BODY+39)), (hp, 128))
            self.assertEqual(p.byte(0x09CC), after[0x09CC])
            changes = {a for a in range(0x09D6, 0x1D18) if p.byte(a) != after[a]}
            if strength is None:
                self.assertEqual(changes, set() if armor else {PLAYER+39})
            elif strength == 0:
                self.assertEqual(changes, {PLAYER+39, 0x0A08, 0x0A62, 0x0A7B, BODY+38})
            else:
                self.assertEqual(changes, {PLAYER+39, BODY+38})


if __name__ == "__main__":
    unittest.main()
