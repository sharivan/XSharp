"""X3 USA $62/01. The original arena and the linked X are present.

The first selection is made by the real generator. Each branch restarts
from the completed selection, overriding only the selector and target X.
The controlled dispatch does not let projectiles alter the player.
"""

from copy import deepcopy
from hashlib import sha256
import os
from struct import pack
import unittest

from test_x3_intro_return import lead, load_game, PLAYER


OWNER = 0x1578
MAC = 0x0D18
HANGER = 0x0D58


def fight():
    p = lead(load_game("X3"))
    p.d = OWNER
    for field in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(field, 6144, 2)
    for field, value in ((OWNER + 5, 6272), (OWNER + 8, 560), (PLAYER + 5, 6224),
                         (PLAYER + 0x22, 6224), (PLAYER + 0x20, 0xB40E)):
        p.put(field, value, 2)
    p.put(PLAYER + 0x67, 3)
    p.run(0x03BD21)
    p.run(0x03BD51)
    return p


def turn(p, tick):
    p.d = MAC
    for field in (0x09D3, *range(0xE8, 0xEE)):
        p.put(field, 0)
    p.put(0x09CB, tick)
    p.put(0x09CC, tick - 1)
    # $00:DD10 saves both integer coordinates before the actor runs.
    # Running the body alone can make an upward wall contact look like a floor.
    p.run(0x00DCC0, stop=(0x00DCCF,), limit=6000)
    if 0x08B7B1 not in p.trace:
        raise ValueError("Expected the linked actor in the first ordinary slot")

    def word(base, offset):
        return (p.word(base + offset) + 32768) % 65536 - 32768

    row = [p.byte(MAC + i) for i in (1, 2, 3)]
    for i in (5, 8):
        row.extend((p.word(MAC + i), p.byte(MAC + i - 1)))
    row.extend((word(MAC, 26), word(MAC, 28)))
    row.extend(p.byte(MAC + i) for i in (0x34, 0x35, 0x37, 0x2B, 15, 0x13))
    row.extend((p.byte(MAC + 0x17) & 127, p.byte(MAC + 0x11)))
    shots = []
    for slot in range(0x1318, 0x1518, 64):
        if p.byte(slot):
            shots.append((p.byte(slot + 11), p.word(slot + 5), p.word(slot + 8),
                          word(slot, 26), word(slot, 28)))
            p.put(slot, 0, 2)
    return row, shots


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Private X3 USA image required")
class MacBattle(unittest.TestCase):
    def test_selector_timers_facing_and_first_displacement(self):
        original = fight()
        self.assertEqual((original.word(OWNER + 39), original.word(OWNER + 41)), (MAC, HANGER))
        for tick in range(166):
            row, shots = turn(original, tick)
            self.assertFalse(shots)
            self.assertEqual(0x04D130 in original.trace, tick == 45)
            if tick == 20:
                self.assertEqual((row[1], row[9]), (2, 120))
            if tick == 45:
                self.assertEqual(row[:10], [2, 4, 0, 6320, 0, 671, 64, 0, -1600, 120])
        self.assertEqual(row[:3], [2, 6, 8])
        fingerprint = sha256()
        for mode, distance, ticks, launches in (
                (0, -96, 68, [48, 56, 64]), (8, -96, 185, [0, *range(128, 177, 8)]),
                (14, -96, 65, list(range(8, 57, 8))), (18, -96, 58, []),
                (18, -128, 66, []), (18, -127, 58, []), (18, -64, 58, []),
                (18, -63, 42, []), (18, 96, 58, []), (18, 32, 42, [])):
            with self.subTest(mode=mode, distance=distance):
                p = deepcopy(original)
                p.put(MAC + 3, mode)
                p.put(PLAYER + 5, 6320 + distance, 2)
                for tick in range(ticks):
                    row, shots = turn(p, tick + 166)
                    self.assertEqual(len(shots), int(tick in launches))
                    self.assertEqual(row[1] == 4, tick == ticks - 1)
                    if mode == 18 and tick == 0:
                        step = 1 if abs(distance) < 64 else 3 if abs(distance) < 128 else 5
                        self.assertEqual(row[3], 6320 + (step if distance > 0 else -step))
                    if shots:
                        self.assertEqual(shots[0][0], int(tick != 0))
                    fingerprint.update(pack("<22i", *row, *(shots[0] if shots else [-1] * 5)))
        self.assertEqual(fingerprint.hexdigest(),
                         "8280bae697b726e144b8bb2325ce1e51f081583eae825935d365bdba4c70f1dd")


if __name__ == "__main__":
    unittest.main()
