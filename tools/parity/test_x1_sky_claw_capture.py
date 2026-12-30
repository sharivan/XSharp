"""Stage 05, A05. Controlled Sky Claw capture, shots, struggle and timeout.

Begin at checkpoint zero with the original layout, scanner and player
windows. No repositioning or actor setup. After actual overlap the separate
contact suffix begins at $84:9D23. Fall initialization uses the independent
$81:8542 window. Both retain the CPU return stack. No cartridge readback,
device response, counter update, interrupt or presentation is simulated.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import Probe
from test_x1_chameleon_axemax import (
    BOUNDS, JUMP, LEFT, P, RIGHT, begin, entry, fork, load_game, location, placements, step,
)


A, B, W = 0x0E68, 0x0EA8, 0x1228
SHOT = 0x4000
MOUTH, BLAST = (A, 0xD2ED, 0), (B, 0xD2F5, 3)


def _check(test, message):
    if not test:
        raise ValueError(message)


class CaptureWindow(Probe):
    """Keep return addresses when pausing a CPU call at a device boundary."""

    def __init__(self, source, *, share=False):
        super().__init__(source.image, db=source.db)
        self.__dict__.update(vars(fork(source, share=share)))
        self.frames = []

    def _call_stack(self):
        return self.frames

    def byte(self, address):
        if address & 65535 == 0x1F9F and self._address(address) == 0x7E1F9F:
            # This separate counter starts clear. Even two contacts cannot
            # set bit seven. Only the scheduler's sign check may consult it.
            _check(self.trace[-1] == 0x809A75, "Additional counter reader")
        return super().byte(address)


def tick(p, held, *, contact=None, fall=False):
    def player(owner):
        q = CaptureWindow(owner, share=True)
        q.d = P
        q.run(0x818136, stop=BOUNDS, limit=32000)
        if fall:
            _check((q.pc, q.m, q.ix, q.s) == (0x818526, 8, 8, owner.s - 2), "Unexpected fall entry")
            _check(q.frames == [("RTS", q.s)], "Unexpected action caller")
            q.run(0x818542, stop=BOUNDS, limit=32000)
        _check(q.pc == 0x81816B and q.s == owner.s and not q.frames, f"Action ended at {q.pc:06X}")
        q.run(0x81817F, stop=(*BOUNDS, 0x818197), limit=9000)
        _check(q.pc == 0x818197 and q.s == owner.s and not q.frames, f"Suffix ended at {q.pc:06X}")
        owner.before_actor = (location(q, P), q.byte(P + 4), q.byte(P + 7), q.byte(P + 17))

    clock = p.byte(0xB9C)
    entry._clear_lists(p)
    p.put(0xA7, held, 2)
    p.run(0x809976, stop=BOUNDS, hooks={0x81812E: player}, limit=75000)
    prefix = []
    if contact is not None:
        _check((p.pc, p.x, p.m, p.ix) == (0x849D07, P, 8, 16), "Expected the overlap boundary")
        _check((p.d, p.word(p.d + 32), p.byte(p.d + 38)) == contact, "Wrong contact source")
        _check(p.trace[-1] == 0x849B25 and p.frames[-1] == ("RTL", p.s), "Unexpected contact caller")
        prefix = p.trace.copy()
        # The two local counter paths rejoin here. Leave the external
        # operation and counter outside this independent CPU segment.
        p.run(0x849D23, stop=(0x809B04, *BOUNDS), limit=75000)
    _check((p.pc, p.s, p.d, p.db) == (0x809B04, 0x1FF, 0, 0x86) and not p.frames,
           f"Scheduler ended at {p.pc:06X}")
    _check((p.byte(0xB9C), p.word(P + 54)) == ((clock + 1) & 255, held), "Clock or input changed")
    pcs = prefix + p.trace
    _check(0x809A78 in pcs and 0x809A7A not in pcs, "Unexpected scheduler input path")
    return pcs


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SkyClawCapture(unittest.TestCase):
    def test_entrance_to_mouth_and_both_exits(self):
        image = load_game("X1")
        markers = placements.decode_directory(image, placements.DIRECTORIES["X1"])[5][2]
        p = begin(image, stage=5)
        for t in range(175, 528):
            step(p, RIGHT if t <= 383 else 0)
            if t == 314:
                self.assertEqual((p.word(0x1E4D), p.word(A)), (159, 0))
            if t == 315:
                self.assertEqual((location(p, P), p.word(0x1E4D)), ((289, 1679), 161))
                self.assertEqual(entry.preload.claims(p, markers), [(9, A)])
                self.assertEqual((p.word(A), location(p, A), p.word(A + 10), p.word(A + 12)),
                                 (1, (431, 1624), 0x49, 0xFA2F))
            if t >= 316:
                self._patrol(p, t)
        self.assertEqual((p.byte(0x1F9F), p.byte(0xC26), location(p, P)), (0, 0, (389, 1679)))
        self.assertIn(0x87C620, p.trace)
        self.assertNotIn(0x87C62E, p.trace)
        p = CaptureWindow(p)
        pcs = tick(p, 0, contact=MOUTH)
        self.assertLess(pcs.index(0x87C620), pcs.index(0x849D23))
        self.assertLess(pcs.index(0x849D25), pcs.index(0x87C62E))
        self.assertNotIn(0x849D29, pcs)
        self.assertNotIn(0x87C6B1, pcs)
        self.assertEqual((p.word(A + 2), location(p, A), p.byte(A + 38)), (4, (392, 1652), 2))
        self.assertEqual((p.byte(0xC26), p.byte(P + 39), location(p, P)), (1, 16, (389, 1679)))
        self._escape(CaptureWindow(p))
        self._timeout(CaptureWindow(p))

    def _patrol(self, p, t):
        self.assertEqual((p.byte(A + 1), p.word(A + 55)), (2, 431))
        self.assertEqual((p.byte(A + 38), p.byte(A + 39)), (2, 2))
        if t <= 513:
            if t < 360:
                raw_x = 431 * 256 - 384 * max(t - 317, 0)
            elif t < 445:
                raw_x = 368 * 256 + 384 * (t - 360)
            else:
                raw_x = 494 * 256 - 384 * (t - 445)
            velocity = 0 if t == 316 else 384 if 360 <= t < 445 else -384
            self.assertEqual((p.word(A + 5) * 256 + p.byte(A + 4), p.word(A + 26)),
                             (raw_x, velocity & 65535), t)
            self.assertEqual(0x87C6F7 in p.trace, t in (360, 445))
            self.assertEqual(p.byte(A + 2), 2 if t == 513 else 0)
        else:
            self.assertEqual((p.word(A + 2), p.byte(A + 51)), (0x202, 535 - t))
            self.assertEqual((location(p, A), p.word(A + 28)), ((392, 1624 + 2 * (t - 514)), 0xFE00))

    def _held(self, p, t):
        x = 392 + 3 * max(t - 530, 0) // 2
        y = 1652 if t == 529 else 1650
        _, fx, fy, facing = p.before_actor
        self.assertEqual((p.byte(0xC26), location(p, A)), (1, (x, y)))
        self.assertEqual(location(p, P), (x - 6 if facing & 64 else x + 6, y + 16))
        self.assertEqual((p.byte(P + 4), p.byte(P + 7)), (fx, fy))
        self.assertEqual(p.byte(P + 25), p.byte(A + 15) & 1)
        self.assertEqual(p.byte(P + 39), 16)

    def _escape(self, p):
        # Jump and shoot on the first placement. Alternate the directions
        # before and during the 15 counted edges. Fire again on visit 538.
        for t in range(529, 546):
            if t == 538:
                self._turn_and_shoot(p)
            raw = JUMP | (LEFT if t % 2 else RIGHT) | (SHOT if t in (529, 538) else 0)
            pcs = tick(p, raw)
            self._held(p, t)
            self.assertEqual((p.byte(P + 2), p.word(P + 28)), (6, 1363 - 64 * (t - 529)))
            self.assertEqual(0x87C562 in pcs, t >= 531)
            self.assertEqual(p.byte(A + 38), 2 if t == 545 else 0)
            if t == 529:
                self.assertEqual((p.byte(A + 3), p.byte(A + 51), p.byte(P + 23)), (2, 1, 49))
                self.assertEqual((p.byte(W), p.byte(W + 10), location(p, W), p.word(W + 26)),
                                 (1, 0, (405, 1676), 1024))
            if 530 <= t < 545:
                self.assertEqual((p.byte(A + 3), p.byte(A + 51), p.byte(A + 54)), (4, 590 - t, 545 - t))
        self.assertEqual((p.byte(A + 3), p.byte(A + 51), p.byte(A + 54)), (8, 30, 0))
        self.assertEqual((location(p, A), location(p, P)), ((414, 1650), (420, 1666)))
        self.assertLess(pcs.index(0x87C568), pcs.index(0x87C6D0))
        self._continued_jump(CaptureWindow(p))
        for t in range(546, 576):
            pcs = tick(p, 0, fall=t == 546)
            self.assertNotIn(0x87C6B1, pcs)
            self.assertEqual((p.byte(A + 51), p.byte(0xC26)), (575 - t, int(t < 575)))
            self.assertEqual(p.word(A + 55), 431 if t < 575 else 430)
            if t >= 555:
                self.assertEqual(location(p, P), (420, 1679))
            self.assertEqual(p.byte(P + 39), 16)
        self.assertEqual((p.word(A + 2), p.byte(P + 2)), (0, 0))
        # Remaining still permits a second dive and a fresh claim.
        for t in range(576, 582):
            tick(p, 0, contact=MOUTH if t == 581 else None)
            self.assertEqual(p.byte(0xC26), int(t == 581))
        self.assertEqual((p.word(A + 2), p.word(A + 55), location(p, A)), (4, 431, (419, 1652)))

    def _turn_and_shoot(self, start):
        for right in (False, True):
            for fire in (False, True):
                p = CaptureWindow(start)
                raw = JUMP | (RIGHT if right else LEFT) | (SHOT if fire else 0)
                pcs = tick(p, raw)
                self._held(p, 538)
                edges = (RIGHT if right else 0) | (SHOT if fire else 0)
                self.assertEqual((p.word(P + 58), p.byte(A + 54)), (edges, 7 if edges else 8))
                self.assertEqual((p.byte(P + 105), p.byte(P + 17)), (64, 98) if right else (0, 34))
                self.assertEqual((p.before_actor[0], location(p, P)),
                                 ((409, 1663), (398, 1666)) if right else ((406, 1663), (410, 1666)))
                self.assertEqual(0x87C6CA in pcs, right)
                self.assertEqual(bool(p.byte(W + 64)), fire)
                if fire:
                    self.assertEqual((location(p, W + 64), p.word(W + 64 + 26)),
                                     ((434, 1655), 1024) if right else ((381, 1655), 0xFC00))
                # Holding the same direction and shot gives no further edge.
                tick(p, raw)
                self.assertEqual((p.word(P + 58), p.byte(A + 54)), (0, 7 if edges else 8))

    def _continued_jump(self, p):
        # The first six recovery visits here need no fall-entry suffix.
        for t, y in enumerate((1665, 1664, 1664, 1664, 1663, 1664), 546):
            pcs = tick(p, JUMP | (LEFT if t % 2 else RIGHT))
            self.assertEqual((location(p, A), p.byte(0xC26), p.byte(P + 2)), ((414, 1650), 1, 6))
            self.assertNotIn(0x87C6B1, pcs)
            self.assertEqual(location(p, P), (420 if t % 2 else 421, y))

    def _timeout(self, p):
        for t in range(529, 609):
            pcs = tick(p, 0, fall=t == 531, contact=BLAST if t == 592 else None)
            if 529 <= t <= 551:
                # The first placement happens after the standing dispatch.
                # The next visit requests fall. Only then do the tiles change.
                self.assertEqual(p.word(P + 2), 0x200 if t == 529 else 8 if t == 530 else 0x208)
                self.assertEqual(p.byte(P + 23), 1 if t < 531 else 0x19 if t < 534 else 0x1A if t < 538 else 0x1B)
            if t < 590:
                self._held(p, t)
                if t >= 530:
                    self.assertEqual((p.byte(A + 51), p.byte(A + 54)), (590 - t, 15))
            if t == 590:
                self.assertNotIn(0x87C6B1, pcs)
                self.assertLess(pcs.index(0x87C555), pcs.index(0x87C70A))
                self.assertEqual((p.word(B), p.byte(B + 10), location(p, B)), (0x201, 0x4A, (480, 1650)))
                self.assertEqual((p.word(B + 32), p.byte(B + 14), location(p, P)), (0xD2F5, 0, (474, 1671)))
            if 590 <= t <= 594:
                self.assertEqual((p.byte(A + 3), p.byte(A + 51)), (6, 594 - t))
            self.assertEqual(0x87C752 in pcs, 591 <= t <= 604)
            if t == 591:
                start = pcs.index(0x87C752)
                self.assertNotIn(0x849C0E, pcs[start:pcs.index(0x87C756, start)])
                self.assertEqual(p.byte(B + 14), 0x81)
            if t == 592:
                self.assertLess(pcs.index(0x87C752), pcs.index(0x849D54))
                self.assertEqual(p.byte(P + 2), 14)
            self.assertEqual(p.byte(P + 39), 16 if t < 592 else 13)
            self.assertEqual(p.byte(0xC26), int(t < 594))
            if t == 594:
                self.assertLess(pcs.index(0x87C58E), pcs.index(0x87C6D0))
                self.assertEqual((p.before_actor[0], location(p, P)), ((473, 1664), (474, 1666)))
                self.assertEqual(p.word(A + 1), 0x0404)
            if t == 595:
                self.assertEqual((p.word(A), pcs.count(0x8282D3), p.byte(0x7EFA2F)), (0, 8, 0))
                self.assertEqual(location(p, P), (473, 1665))


if __name__ == "__main__":
    unittest.main()
