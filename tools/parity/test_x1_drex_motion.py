"""D-Rex regular and projectile dispatch against X1 USA, with a stationary player.

This fixture enters the regular room record and runs each bank in native order.
Player movement, stage entities outside the room, small effects and the PPU
remain outside this comparison. The existing fortress fixture fills the small
effect bank to exercise unsuccessful requests and their RNG cost.
"""
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import Probe
from test_x1_fortress_victory import B, RIGHT, REX_SHOT, _launch, _room, _scan, asm, select

SHOTS = range(0x1428, 0x1628, 64)


def projectiles(p, visit):
    # $80:D24D precedes $80:D267. Isolate the projectile scan so a
    # newly created secondary can run only in an unvisited higher slot.
    select(p, 0)
    p.put(0xB9C, visit)
    for addr in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE8, 0xEE)):
        p.put(addr, 0)
    p.run(0x80D24D, stop=(0x80D25A,), limit=30000)


def movement(p, slot, visit):
    b = lambda n: p.byte(slot + n)
    w = lambda n: p.word(slot + n)
    values = (visit, slot, b(1), b(2), b(3), w(5), b(4), w(8), b(7), w(26), w(28))
    if slot in (B, RIGHT):
        values += (b(39) & 127, b(51), b(52))
    if slot == RIGHT:
        values += (b(38), b(57), b(58), b(59))
    if slot in SHOTS:
        values += (b(11), b(30), b(31), b(48), w(32))
    return values


def animation(p, slot):
    return p.word(slot + 20), p.byte(slot + 15), p.byte(slot + 19), p.byte(slot + 23) & 127


def append(buffer, values):
    buffer.extend(struct.pack('<' + 'H' * len(values), *values))


def digest(buffer):
    return hashlib.sha256(buffer).hexdigest().upper()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
class DRexMovement(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game('X1')

    def sequence(self, visits, defeat=False):
        p = _room(self.image, 11)
        actors, shots = bytearray(), bytearray()
        for t in range(visits):
            if defeat and t == 246:
                _launch(p, *REX_SHOT)
            projectiles(p, t)
            _scan(p, t)
            if p.byte(B):
                append(actors, movement(p, B, t))
            if p.byte(RIGHT):
                append(actors, movement(p, RIGHT, t) + animation(p, RIGHT))
            for addr in SHOTS:
                if p.byte(addr):
                    append(shots, movement(p, addr, t) + animation(p, addr))
        return digest(actors), digest(shots)

    def test_first_room_scans_and_attacks(self):
        self.assertEqual(self.sequence(2000),
                         ('01D20CAA3E1A19299C425B98FEA5F9A952B10AB92E076D7478AFC1B4484D8675',
                          '7BFEC57E64771A66CD6D87901F64378461B7AA7013BF63ADD5D2320FA06836CF'))

    def test_lethal_pellet_at_the_first_bounce_recovery(self):
        self.assertEqual(self.sequence(799, defeat=True)[0],
                         'EC77A7A976BDFDD08DB26B8DD4A6EECDB3064D3B4CFC714249C86C6DB965AB59')

    def contact(self, dx, dy, *, ground=False, prior=0, guarded=False):
        # $88:C002 with the normal player descriptor, stationary input
        # and an unaligned player. Stop at each damage request.
        p = Probe(self.image, db=0x86, d=B)
        x, y = 4544, 663
        for addr, value in ((B+5, x), (B+8, y), (B+32, 0xD643), (B+34, x-3), (B+36, y+2),
                            (0xBAD, x+dx), (0xBB0, y+dy), (0xBC8, 0xA552)):
            p.put(addr, value, 2)
        for addr, value in ((0xBCF, 16), (0xC32, int(guarded)), (0xC06, prior),
                            (0xBD3, 4*int(ground)), (0xBAC, 0xFE), (0xBAF, 1)):
            p.put(addr, value)
        p.run(0x88C002, stop=(0x88C017, 0x849F2A))
        self.assertEqual((p.byte(0xBAC), p.byte(0xBAF)), (0xFE, 1))
        if p.pc == 0x849F2A:
            return p.byte(0xBCE)
        self.assertEqual(p.pc, 0x88C017)
        return p.word(0xBAD)-x-dx, p.word(0xBB0)-y-dy, p.byte(0xBD4), p.byte(B+44)

    def test_wider_wall_probe_after_push_before_carry(self):
        for x, movement, flags in ((-53, 0, 0), (-52, 0, 128), (-45, 0, 128), (-44, 0, 129),
                                   (-43, -1, 129), (0, -6, 129), (1, 6, 194), (43, 1, 194),
                                   (44, 0, 194), (45, 0, 192), (52, 0, 192), (53, 0, 0)):
            self.assertEqual(self.contact(x, 0), (movement, 0, flags, 0), x)
        for y, dx, dy, flags in ((-30, 0, 0, 0), (-29, 3, -2, 132), (-28, 3, -3, 132),
                                 (-23, 3, -4, 132), (-22, -6, 0, 129), (24, -6, 0, 129),
                                 (25, 0, 3, 136), (28, 0, 3, 136), (29, 0, 3, 8),
                                 (31, 0, 1, 8), (32, 0, 0, 0)):
            self.assertEqual(self.contact(-15, y), (dx, dy, flags, int(bool(flags & 4))), y)

    def test_crush_and_prior_pin_stop_before_applying_damage(self):
        self.assertEqual(self.contact(-15, 24, ground=True), (-6, 0, 129, 0))
        for y in (25, 31):
            self.assertEqual(self.contact(-15, y, ground=True), 127)
        self.assertEqual(self.contact(-15, 32, ground=True), (0, 0, 0, 0))
        for prior in (0, 1, 2, 3, 7):
            for guarded in (False, True):
                expected = 6 if prior & 3 == 3 and not guarded else (0, 0, 0, 0)
                self.assertEqual(self.contact(80, 0, prior=prior, guarded=guarded), expected)


if __name__ == '__main__':
    unittest.main()
