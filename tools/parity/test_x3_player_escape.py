"""X3 USA. Inject pending $F4 and observe the otherwise unidentified player action $74.

The requested action enters the actual player dispatcher. No naturally
occurring producer of $F4 is assumed. Contact and fresh input are supplied
as snapshots, so these are visits, not measured real-time durations.
"""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, Z, Probe


PLAYER, BODY = 0x09D8, 0x0D18


def conditional_action(image, *, edges=(), floor=4, actor=0, observe=False):
    p = Probe(image, d=0, db=6)
    for offset, value in ((0, 1), (1, 2), (0x27, 16), (0xA3, 0xF4), (0xB6, actor)):
        p.put(PLAYER + offset, value)
    for offset, value in ((5, 160), (8, 144), (0x20, 0xB404)):
        p.put(PLAYER + offset, value, 2)
    if observe:
        p.d = BODY
        p.put(BODY + 10, 0x52)
        p.run(0x02E15C)
        p.put(BODY + 2, 2)
        p.put(BODY + 0x26, 3)
        p.put(BODY + 0x39, 5)
    snapshots = []
    for visit in range(242):
        p.d = 0
        p.put(PLAYER + 0x3B, 1 if visit in edges else 0)
        p.put(PLAYER + 0x2B, floor)
        p.put(0x09D3, 0)
        p.put(0xA4, 0)
        p.run(0x048000, limit=5000)
        if not visit:
            order = [p.trace.index(site) for site in (0x04822B, 0x048241, 0x0486F8, 0x048703, 0x048743)]
            if order != sorted(order):
                raise ValueError("Expected the pending request before the player action")
        row = dict(visit=visit, action=p.word(PLAYER + 2), marker=p.byte(PLAYER + 15),
                   left=p.byte(PLAYER + 0x4E), latch=p.word(PLAYER + 0xB9), lock=p.byte(PLAYER + 0x7C),
                   flash=p.byte(PLAYER + 0x6B), status=p.byte(PLAYER + 0xAC), selector=p.byte(PLAYER + 0xAD),
                   speed=p.word(PLAYER + 28), late=0x048794 in p.trace)
        if observe:
            # Give Blizzard Buffalo just its idle consumer, after the player, with a nonzero timer.
            p.d = BODY
            p.run(0x03CAF9)
            row["observer"] = (p.byte(BODY + 3), p.byte(BODY + 0x26), p.byte(BODY + 0x39))
        snapshots.append(row)
        if row["action"] & 255 != 0x74:
            return p, snapshots
    raise ValueError("Expected action $74 to retire by visit 241")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3PlayerEscapeTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_request_gate_and_separate_ice_hold(self):
        d = PLAYER
        for action, expected in ((0, 0x74), (0x0C, 0x0C), (0x58, 0x58)):
            p = Probe(self.image, db=6, d=d)
            p.put(d + 2, action)
            p.put(d + 0xA3, 0xF4)
            p.run(0x048213, stop=(0x04823F,))
            self.assertEqual((p.word(d + 2), p.byte(d + 0xA3)), (expected, 0xF4 if action else 0))
        # The familiar $01:D082 freeze setup posts action $1E via the shared service.
        p = Probe(self.image, db=6, d=0x1818)
        p.put(0x09FF, 16)
        p.run(0x01D082, stop=(0x01D086,))
        self.assertEqual(p.byte(d + 0xA3), 0x9E)
        p.d = d
        p.run(0x048213, stop=(0x04823F,))
        self.assertEqual((p.word(d + 2), p.byte(d + 0xA3)), (0x001E, 0))

    def test_latch_matches_after_one_edge_unless_the_counter_expired(self):
        for edge, mapped in ((0, 0), (1, 2), (2, 1), (3, 2), (0x40, 0), (0x82, 1)):
            p = Probe(self.image, db=6, d=PLAYER)
            p.put(p.d + 0x3B, edge)
            p.run(0x0487C3)
            self.assertEqual((p.byte(p.d + 0xB9), p.byte(p.d + 0xBA), p.p & C), (15, mapped, 0))
            p.put(p.d + 0x3B, 0)
            p.run(0x0487C3)
            self.assertEqual((p.word(p.d + 0xB9), p.p & C), (16, C) if mapped else (14, 0))
        for remaining in (1, 2):
            p = Probe(self.image, db=6, d=PLAYER)
            p.put(p.d + 0xB9, remaining)
            p.put(p.d + 0x3B, 1)
            p.run(0x0487C3)
            self.assertEqual(p.word(p.d + 0xB9), 0x0200 + remaining - 1)
            p.put(p.d + 0x3B, 0)
            p.run(0x0487C3)
            self.assertEqual((p.word(p.d + 0xB9), p.p & C), (15, 0) if remaining == 1 else (16, C))
        # Inject an otherwise unproduced latch to exercise the failed immediate mask.
        p = Probe(self.image, db=6, d=PLAYER)
        p.put(p.d + 0xB9, 0x0402, 2)
        p.put(p.d + 0x3B, 4)
        p.run(0x0487C3)
        self.assertEqual((p.word(p.d + 0xB9), p.p & C), (0x0401, 0))

    def test_countdown_borrow_is_immediate_but_exact_zero_waits_and_both_contacts_request_idle(self):
        for before in range(0, 11):
            for matching in (False, True):
                for floor in (0, 4):
                    p = Probe(self.image, db=6, d=PLAYER)
                    p.put(p.d + 2, 0x0474, 2)
                    p.put(p.d + 0x2B, floor)
                    p.put(p.d + 0x4E, before)
                    p.put(p.d + 0xB9, 0x0101 if matching else 1, 2)
                    p.run(0x048799)
                    remaining = before - (8 if matching else 1)
                    released = remaining < 0
                    self.assertEqual((p.byte(p.d + 0x4E), bool(p.p & C)), (max(0, remaining), released))
                    self.assertEqual(p.word(p.d + 2), 0 if released else 0x0474)
                    self.assertNotIn(0x0487AA, p.trace)
                    if released:
                        self.assertIn(0x0487A5, p.trace)
                        self.assertEqual(p.p & (N | Z), Z)

    def test_grounded_marker_and_neutral_release(self):
        for actor, at in ((0, 35), (1, 5)):
            _, rows = conditional_action(self.image, actor=actor)
            self.assertEqual([r["left"] for r in rows], list(range(240, -1, -1)) + [0])
            self.assertEqual([r["action"] for r in rows], [0x0274] * at + [0x0474] * (241 - at) + [0])
            self.assertEqual((rows[at - 1]["marker"] & 0x80, rows[at]["selector"]), (0x80, 0x1C))
            self.assertEqual((rows[0]["flash"], rows[60]["flash"], rows[0]["selector"]), (60, 0, 0x1D))
            self.assertEqual((rows[-1]["lock"], rows[-1]["late"]), (0, True))

    def test_horizontal_pulses_airborne_exit_and_real_boss_consumer(self):
        edges = range(1, 55, 2)
        for floor in (0, 4):
            p, rows = conditional_action(self.image, edges=edges, floor=floor, observe=bool(floor))
            self.assertEqual(len(rows), 55)
            self.assertEqual([r["left"] for r in rows], [max(0, 240 - 9 * (t // 2) - t % 2) for t in range(55)])
            self.assertEqual([r["latch"] for r in rows[1:]], [0x020F, 16] * 27)
            self.assertEqual((rows[-1]["action"], rows[-1]["status"] & 16, rows[-1]["flash"]), (0, 16, 6))
            self.assertEqual((rows[-1]["lock"], rows[-1]["late"]), (0, True) if floor else (1, False))
            if floor:
                self.assertEqual([r["observer"] for r in rows], [(1, 0, 5)] + [(2, 0, 5)] * 53 + [(2, 0, 4)])
            else:
                # Without a phase-four handoff the charge precheck still observes +$7C.
                self.assertEqual(rows[-1]["speed"], 0xFA40)
                p.d = PLAYER
                p.put(p.d + 0x58, 7)
                p.run(0x04AB82)
                self.assertEqual(p.byte(p.d + 0x58), 0)
                self.assertIn(0x04AB99, p.trace)
                p.run(0x048646, stop=(0x048652,))
                self.assertEqual((p.byte(p.d + 0x7C), p.byte(p.d + 0xAC) & 16), (0, 0))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires all three USA images")
    def test_two_unusual_immediate_masks_are_specific_to_x3_at_the_byte_level(self):
        for start, length in ((0x04879F, 6), (0x0487E4, 6)):
            signature = asm.read(self.image, start, length)
            self.assertEqual(self.image.count(signature), 1)
            for game in ("X1", "X2"):
                self.assertNotIn(signature, asm.load_game(game))
