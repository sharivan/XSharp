"""X2 USA, Strike Chain crossing Jelly Seeker in the Bubble Crab stage.

The actor starts at the original placement. The firing input, camera and
player height are controlled. No audio output or video timing is involved.
"""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank02_actors import foreground, placements
from test_x2_solar_flight import BODY, PLAYER, WEAPON, Watch, admit, clear, counterfire, fork


def visit(cpu, i):
    clear(cpu, i)
    lookups = []

    def inspect(pc):
        if pc == 0x08DAD4:
            address = 0x06F3A4 + cpu.y
            lookups.append((cpu.d, cpu.x, address, cpu.byte(address), cpu.word(WEAPON + 5)))

    cpu.trace = Watch(inspect)
    cpu.run(0xCEAB, stop={0xCF10}, limit=38000)
    cpu.trace = list(cpu.trace)
    return lookups


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the US X2 image")
class JellyChainTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.events = placements.decode_directory(cls.image, placements.DIRECTORIES["X2"])[3][2]
        cls.start = foreground(cls.image, 3)
        cls.start.run(0xCE41, limit=1400)
        cls.start.put(0x7F5E, 0)

    def firing(self, index, dx, charged):
        p = fork(self.start)
        e = self.events[index]
        self.assertEqual((e.kind, e.selector, e.parameter), (3, 0x32, 0))
        admit(p, e, e.x + dx, e.y + 8)
        for i in range(4):
            self.assertFalse(visit(p, i))
        self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 40)), (4, 3))
        self.assertEqual(p.byte(p.word(BODY + 56) + 10), 0x23)
        counterfire(p, self.image, 12, 4 if charged else 0)
        p.d = PLAYER
        p.put(PLAYER + 17, 64 if dx < 0 else 0)
        p.put(PLAYER + 59, 0 if charged else 64)
        p.put(PLAYER + 2, 8)
        p.put(PLAYER + 3, 1)
        p.run(0x0898CD, stop={0x0898DC}, limit=5000)
        self.assertEqual((p.byte(WEAPON + 10), p.word(0x1FC4)), (21 if charged else 12, 0xDB80))
        return p

    def test_body_and_weapon_eligibility_precede_the_response(self):
        p = self.firing(49, 56, False)
        for i in range(6):
            self.assertFalse(visit(p, i + 4))
        self.assertEqual(p.word(WEAPON + 5), 1025)
        for address, value in ((BODY + 48, 1), (BODY + 14, 0), (WEAPON + 48, 1)):
            blocked = fork(p)
            blocked.put(address, value)
            self.assertFalse(visit(blocked, 10))
            self.assertEqual((blocked.byte(BODY + 39) & 127, blocked.word(0x1FC4)), (4, 0xDB80))
        for hp, expected in ((4, 0), (5, 0), (6, 1)):
            control = fork(p)
            control.put(BODY + 39, hp)
            self.assertEqual(visit(control, 10), [(BODY, WEAPON, 0x06F4D4, 5, 1025)])
            self.assertEqual(control.byte(BODY + 39) & 127, expected)
            self.assertEqual((control.byte(WEAPON + 1), control.word(0x1FC4)), (10 if expected else 2, 0xDB00))

    def test_ordinary_and_charged_overlaps_on_both_sides(self):
        for index, dx in ((49, 56), (52, -56)):
            for charged in (False, True):
                p = self.firing(index, dx, charged)
                offsets = [1037, 1031, 1025, 1019] if dx > 0 else [1027, 1027, 1033, 1039]
                first = (12 if dx > 0 else 11) if charged else 6
                tips = offsets if charged else [1025 if dx > 0 else 1039]
                debit = 16 if charged else 128
                hp = 4
                for age in range(17):
                    found = visit(p, age + 4)
                    if first <= age < first + len(tips):
                        self.assertEqual(found, [(BODY, WEAPON, 0x06F4DD if charged else 0x06F4D4,
                                                  1 if charged else 5, tips[age - first])])
                        self.assertLess(p.trace.index(0x2AC588), p.trace.index(0x08DAD4))
                        self.assertLess(p.trace.index(0x08DAD4), p.trace.index(0x00CEF1))
                        hp = max(0, hp - (1 if charged else 5))
                        self.assertEqual(p.byte(BODY + 39) & 127, hp)
                        self.assertEqual(0x01A866 in p.trace, charged and hp == 0)
                    else:
                        self.assertFalse(found)
                    self.assertEqual(p.word(0x1FC4), 0xDB80 - min(len(tips), max(0, age - first + 1)) * debit)


if __name__ == "__main__":
    unittest.main()
