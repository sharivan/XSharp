"""A04. The moving bubble reaches X before Thunder Slimer releases room input."""
from copy import copy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_slimer_anchor import A, P, STOP, _select, _tick, actions, asm, pending, stage


SHOT = 0x14A8


def inputs(t):
    if t in (157, 165, 174):
        return 0x4000 | (0x8000 if t == 165 else 0) | (0x200 if t == 174 else 0)
    return 0


def approach(image):
    p = pending(image)
    for t in range(1, 149):
        _tick(p, t)
    return p


def launch(p):
    # A pending subtype one with a live parent. Use the existing room
    # and player controller. The earlier randomized throw is not part
    # of this controlled entry.
    if p.word(SHOT):
        raise ValueError('Bubble slot is not free')
    for k, value in ((0, 1), (10, 0x19), (11, 1)):
        p.put(SHOT + k, value)
    for k, value in ((5, p.word(P + 5) + 1), (8, p.word(P + 8) + 2), (12, A)):
        p.put(SHOT + k, value, 2)


def contact(p):
    # $84:9D07 reads and writes a cartridge register. Follow the real
    # descriptor test up to that boundary. Run the independent damage
    # decision from its common entry, without assigning an external read
    # or inferring the intervening counter. Only the original no-damage
    # receiver is used for the special attachment.
    q = copy(p)
    q.trace, q.writes, q.executed, q.branch_results = [], [], {}, {}
    q.run(0x849B03, stop=STOP, limit=1000)
    if q.pc == 0x849D07:
        if q.d != SHOT or 0 < q.byte(q.d + 38) < 128:
            raise ValueError(f'Unexpected contact {q.d:04x} {q.byte(q.d + 38)}')
        q.run(0x849D23, stop=STOP)
    if q.pc in STOP or q.s != p.s or q.db != p.db or q.d != p.d:
        raise ValueError('Unexpected contact exit')
    p.a, p.x, p.y, p.p = q.a, q.x, q.y, q.p


def visit(p, t):
    def player(q):
        r = copy(q)
        r.trace, r.writes, r.executed, r.branch_results = [], [], {}, {}
        actions.salvo._slot(r, 0)
        r.put(0xA7, inputs(t), 2)
        r.run(0x80E559, stop=STOP)
        _select(r, P)
        r.run(0x81813C, stop=(0x818162, *STOP), limit=10000)
        if r.pc != 0x818162 or r.x != 2:
            raise ValueError(f'Player prelude at {t}, {r.pc:06X}, {r.x:04x}')
        r.run(0x818258, stop=STOP, limit=10000)
        if r.pc == 0x818526:
            # Both bookkeeping paths enter $8542. Leave $1F9E unread.
            r.run(0x818542, stop=STOP, limit=10000)
        if r.pc in STOP:
            raise ValueError(f'Player boundary at {t}, {r.pc:06X} {[hex(pc) for pc in r.trace[-12:]]}')
        r.run(0x818165, stop=(0x81816B,))
        # The independent post-action pass begins after $70:0800
        # accounting. Leave +$83 unread.
        r.run(0x81817F, stop=(0x818197, *STOP), limit=12000)
        if r.pc != 0x818197:
            raise ValueError(f'Player postlude at {t}, {r.pc:06X} {[hex(pc) for pc in r.trace[-12:]]}')
        if r.s != q.s or r.word(P+0x36) != inputs(t):
            raise ValueError(f'Return at {t}, {r.s:04X} {r.word(P+0x36):04X}')


    _select(p, 0)
    stage._clear_lists(p)
    p.put(0xB9C, t)
    p.run(0x809A96, hooks={0x81812E: player, 0x849B03: contact}, stop=(0x809AA0, *STOP), limit=75000)
    if (p.pc, p.s, p.db) != (0x809AA0, 0x1FF, 0x86):
        raise ValueError(f'Unexpected scheduler exit at {t}, {p.pc:06x} {p.s:04X} {p.db:02x}, {[hex(q) for q in p.trace[-10:]]}')


def shots(p):
    return [(base, p.byte(base + 10), p.byte(base + 17) & 64)
            for base in range(0x1228, 0x1428, 64) if p.byte(base)]


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Requires X1 USA')
class SlimerSeal(unittest.TestCase):
    def test_bubble_contact_and_two_shots_straddle_the_seal_release(self):
        from copy import deepcopy
        image = asm.load_game('X1')
        base = approach(image)
        # The integer launch retains the slot's Y fraction. Either
        # side of the terrain threshold changes the first grounded visit.
        for fraction, grounded in ((0, 155), (127, 156), (255, 155)):
            with self.subTest(fraction=fraction):
                p = deepcopy(base)
                p.put(P+0x67, asm.read(image, 0x86BAB8, 1)[0])
                p.put(SHOT+7, fraction)
                launch(p)
                for t in range(149, 176):
                    visit(p, t)
                    if t <= 163:
                        self.assertEqual((p.word(P+2), p.word(A+2)), (0x041E, 0x0400), t)
                    if t == 150:
                        self.assertEqual(p.word(SHOT+2), 0x000E)
                    if 150 < t < grounded:
                        self.assertEqual(p.word(SHOT+2), 0x010E)
                    if t == grounded:
                        self.assertEqual(p.word(SHOT+2), 0x000C)
                    if t > grounded:
                        self.assertEqual(p.word(SHOT+2), 0x010C)
                    if t == 157:
                        self.assertEqual(p.byte(SHOT+16), 114 - (156 - grounded))
                    if t == 164:
                        self.assertEqual((p.word(P+2), p.word(A+2)), (0, 6))
                    if t in (165, 166, 174):
                        self.assertEqual(p.byte(P+2), {165: 6, 166: 8, 174: 2}[t])
                    self.assertEqual(shots(p), [(0x1228, 0, 64), (0x1268, 0, 0)][:int(t>=165)+int(t>=174)], t)


if __name__ == '__main__':
    unittest.main()
