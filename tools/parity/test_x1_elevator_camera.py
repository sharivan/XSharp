"""Kuwanger lift support followed by the X1 foreground camera.

The player remains on the same support. The player and enemy schedulers,
interrupts and rendering are outside this isolated actor/camera experiment.
"""
from hashlib import sha256
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x1_bank81_effects import foreground, PLAYER


LIFT = 0x0E68


def select(cpu, owner):
    cpu.d = owner
    cpu.p |= M | X
    cpu.x &= 255
    cpu.y &= 255
    cpu.db = 0x86


def initialize():
    cpu = foreground(load_game('X1'), 7)
    for address, value in ((PLAYER+5, 1408), (PLAYER+8, 4448), (PLAYER+34, 1408), (PLAYER+36, 4448),
                           (0x1E4D, 1206), (0x1E50, 4352), (0x1E56, 1024), (0x1E58, 1280),
                           (0x1E5A, 4352), (0x1E5C, 4352)):
        cpu.put(address, value, 2)
    for address, value in ((LIFT, 1), (LIFT+10, 0x3D), (LIFT+7, 128),
                           (PLAYER, 1), (PLAYER+1, 2), (PLAYER+7, 9), (PLAYER+39, 16), (0x1F7A, 7)):
        cpu.put(address, value)
    select(cpu, PLAYER)
    cpu.p &= ~M
    cpu.run(0x818208, stop=(0x818220,))
    select(cpu, 0)
    cpu.run(0x80DDF1, limit=15000)
    select(cpu, LIFT)
    cpu.run(0x87ADD8, limit=9000)
    return cpu


def visit(cpu):
    for owner in (PLAYER, LIFT):
        cpu.put(owner+34, cpu.word(owner+5), 2)
        cpu.put(owner+36, cpu.word(owner+8), 2)
    cpu.put(PLAYER+43, 0, 2)
    select(cpu, LIFT)
    cpu.run(0x87ADD8, limit=17000)
    select(cpu, 0)
    cpu.run(0x80DDF1, limit=10000)

    def y(owner):
        return cpu.word(owner+8)*256 + cpu.byte(owner+7)

    return (y(LIFT), y(PLAYER), cpu.word(0x1E4D), cpu.word(0x1E50), cpu.word(0x1E6A), cpu.word(0x1E6C),
            cpu.word(0x1E56), cpu.word(0x1E58), cpu.word(0x1E5A), cpu.word(0x1E5C))


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Requires X1 USA')
class ElevatorCamera(unittest.TestCase):
    def test_rider_scroll_history_and_all_four_limits_through_arrival(self):
        cpu = initialize()
        self.assertEqual((cpu.word(LIFT), cpu.word(LIFT+5), cpu.word(LIFT+8)), (0x201, 1408, 4480))
        digest = sha256()
        for t in range(1365):
            row = visit(cpu)
            if t == 0:
                self.assertEqual(row, (1147008, 1138697, 1214, 4352, 1206, 4352, 1216, 1280, 4350, 4352))
            if 1327 <= t <= 1331:
                i = t - 1327
                self.assertEqual(row[3], (2606, 2608, 2607, 2606, 2604)[i])
                self.assertEqual(row[5], (2606, 2606, 2608, 2607, 2606)[i])
                self.assertEqual(row[9], (4352, 2606, 2605, 2604, 2602)[i])
            digest.update(pack('<II8H', *row))
        self.assertEqual(digest.hexdigest().upper(), '496EAB086A43CA56A49DAD14F6B01C7609C19B544B9370B68E572325D9EAEEDA')


if __name__ == '__main__':
    unittest.main()
