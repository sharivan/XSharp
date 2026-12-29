"""X2 USA roaming hunters. Test the selected row before and during recovery."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank04_agile import ready
from test_x2_bank04_hunters import BODY as AGILE, COMMANDS, SHOT, active
from test_x2_bank29_serges import BODY as SERGES, SHIELD, prepare, serges_visits


def hit(p, body, column):
    """A fresh shot entering the actor pass after the player's movement."""
    p.d = 0
    p.p |= M | X
    p.put(0x09CC, (p.byte(0x09CC) + 1) & 255)
    for addr in (0xE9, 0xEA, 0x09D3, 0xA4, 0x1F38):
        p.put(addr, 0)
    for offset, value in ((0, 1), (1, 2), (2, 0), (10, column), (14, 0x81), (17, 0), (48, 0)):
        p.put(SHOT + offset, value)
    p.put(SHOT + 32, 0xB690 if column == 4 else 0xB5DA, 2)
    for axis in (5, 8):
        p.put(SHOT + axis, p.word(body + axis), 2)
    p.run(0xD1C1, hooks=COMMANDS, limit=25000)
    return p.byte(body + 39) & 127, p.byte(body + 40), p.byte(SHOT + 1), p.byte(SHOT + 48)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class HunterWeaponRows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        cls.agile = ready(active(image), 0x634B)
        cls.serges = {}
        p = prepare(image)
        p.put(0x09FF, 16)  # $08:E2E5 inhibits the receiver once the player dies.
        for t, _ in serges_visits(p):
            if t in (197, 198):
                p.put(0x0A10, 0 if t == 197 else 0x4000, 2)
                p.put(0x0A0E, 0x4000, 2)
                p.run(0xE55A)
            if t in (186, 207, 208, 209, 210, 211, 212, 259, 260, 261, 262, 266, 267, 268):
                cls.serges[t] = deepcopy(p)
            if t == 268:
                break

    def test_row_five_rejects_a_pellet_but_allows_the_fourth_column(self):
        for actor, start in ((AGILE, self.agile), (SERGES, self.serges[186])):
            with self.subTest(actor=hex(actor)):
                p = deepcopy(start)
                self.assertEqual([hit(p, actor, column) for column in (0, 0, 4, 4, 4, 4)],
                                 [(31, 5, 8, 1), (31, 5, 8, 1), (23, 5, 8, 1),
                                  (15, 5, 8, 1), (7, 5, 8, 1), (0, 5, 6, 0)])

    def test_serges_shield_writes_the_next_body_gate(self):
        for t, p in self.serges.items():
            with self.subTest(t=t):
                protected = 208 <= t <= 266
                self.assertEqual(p.byte(SERGES + 48), 267 - t if protected else 0)
                trial = deepcopy(p)
                observed = hit(trial, SERGES, 0)
                # $29:9D60 clears the inhibit on every spin step. The body
                # runs before its shield installs the next value at $29:9FE0.
                spinning = p.byte(SERGES + 2) == 0x0A
                self.assertEqual(spinning, 0x299D60 in trial.trace)
                if protected and not spinning:
                    # $08:D7A8 still sees the last completed submission.
                    expected = (32, 9, 4, 1) if p.byte(SHIELD + 14) else (32, 9, 2, 0)
                else:
                    expected = (31, 5, 8, 1)
                self.assertEqual(observed, expected)

    def test_dead_player_closes_the_body_without_charging_the_weapon(self):
        p = deepcopy(self.serges[186])
        p.put(0x09FF, 0)
        self.assertEqual(hit(p, SERGES, 0), (32, 9, 2, 0))
        self.assertIn(0x08E2EE, p.trace)


if __name__ == "__main__":
    unittest.main()
