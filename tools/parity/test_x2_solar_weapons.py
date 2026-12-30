"""G03. Continuous X2 weapon updates with both surviving and fatal contacts in stage 02."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x2_solar_weapons import BODY, INNER, ORB, WEAPON, fork, launch, series, visit

# Selection, charge, native ID, retirement age, occupied visits, damage, receiver and weapon order.
CASES = (
    (10, False, 11, 95, 163, 4, ((37, BODY, 1), (39, BODY, 0))),
    (10, True, 20, 92, 404, 1, tuple((n, BODY, 3) for n in range(63, 71)) + ((72, ORB, 3), (73, ORB, 3))),
    (6, False, 9, 87, 167, 15, ((56, BODY, 4),)),
    (6, True, 18, 74, 431, 30, ((10, BODY, 1),)),
    (14, False, 13, 50, 50, 5, ((25, BODY, 0), (27, BODY, 0))),
    (14, True, 22, 451, 451, 5, ((72, ORB, 0), (92, BODY, 0), (94, BODY, 0))),
)
# Age, occupied request count, remaining energy in 1/256 units.
METERS = {
    11: ((0, 2, 7040), (25, 3, 7040), (93, 2, 7040), (95, 0, 7040)),
    20: ((0, 1, 6656), (92, 0, 6656)),
    9: ((0, 1, 6912), (47, 5, 6912), (48, 4, 6912), (58, 3, 6912),
        (78, 2, 6912), (84, 1, 6912), (87, 0, 6912)),
    18: ((0, 8, 6912), (1, 8, 6400), (23, 7, 6400), (51, 6, 6400), (52, 5, 6400),
         (54, 4, 6400), (57, 3, 6400), (59, 2, 6400), (61, 1, 6400), (74, 0, 6400)),
    13: ((0, 1, 6912), (50, 0, 6912)),
    22: ((0, 1, 6400), (451, 0, 6400)),
}
# One synthetic target per occupied slot with routine 10 and no scanner inhibit.
TERMINALS = {
    20: ((90, 1), (90, 2), (91, 0), (91, 4)),
    9: ((47, 0), (57, 4), (77, 3), (83, 1), (86, 2)),
    18: ((22, 1), (50, 6), (51, 5), (53, 7), (56, 3), (58, 8), (60, 4), (73, 2)),
    13: ((49, 0),),
}


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class SolarWeapons(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_six_complete_lifetimes_and_terminal_probes(self):
        for selection, charged, weapon, end, count, damage, expected in CASES:
            with self.subTest(weapon=weapon):
                rows = series(self.image, selection, charged)
                self.assertEqual((len(rows), sum(len(r.slots) for r in rows)), (end+1, count))
                self.assertEqual([r.age for r in rows if not r.slots], [end])
                changes = tuple((r.age, r.active, r.energy) for i, r in enumerate(rows)
                                if i == 0 or (r.active, r.energy) != (rows[i-1].active, rows[i-1].energy))
                self.assertEqual(changes, METERS[weapon])
                hits = [h for r in rows for h in r.impacts]
                self.assertEqual(tuple((h.age, h.target, (h.before.address-WEAPON)//64) for h in hits), expected)
                remaining = {BODY: 8, ORB: 2}
                for h in hits:
                    self.assertEqual(h.owner, 26 if h.target == BODY else 8)
                    self.assertEqual((h.row, h.hp, h.damage, h.before.inhibit), (3, remaining[h.target], damage, 0))
                    self.assertEqual((h.before.weapon, h.cell), (weapon, 0x06F4C8+weapon))
                    hp = max(h.hp-damage, 0)
                    remaining[h.target] = hp
                    self.assertEqual(h.raw, hp | 128)
                    self.assertEqual((h.after.routine, h.after.phase, h.after.inhibit),
                                     (8, 0, 1) if hp else (6, h.before.phase, 0))
                self.assertEqual(remaining[BODY], 0)
                terminal = [(r.age, (addr-WEAPON)//64, raw) for r in rows for addr, raw in r.terminal]
                self.assertEqual(terminal, [(n, k, max(8-damage, 0) | 128) for n, k in TERMINALS.get(weapon, ())])

    def test_slicer_survival_resets_the_next_toggle(self):
        rows = series(self.image, 10, True)
        slot = lambda n: next(s for s in rows[n].slots if s.address == INNER)
        self.assertEqual((slot(63).routine, slot(63).phase, slot(63).box), (2, 4, 0xB9F1))
        for n in range(64, 74):
            self.assertEqual(rows[n].toggle, (n, int(n != 71), int(n == 71), 0 if n == 64 else 2))
            self.assertEqual(rows[n].checks, (BODY,) if n <= 70 else () if n == 71 else (ORB,))
            self.assertEqual((slot(n).routine, slot(n).phase, slot(n).box), (8, 0, 0xB9F5))
        self.assertEqual([slot(n).inhibit for n in range(74, 82)], [1, 0, 1, 0, 1, 0, 1, 10])
        self.assertFalse(any(s.address == INNER for s in rows[82].slots))

    def test_one_store_changes_both_final_hits(self):
        p = launch(self.image, 10, True)
        for n in range(63):
            visit(p, n, 10)
        # Isolate the lethal case on the first contact while the flight phase is still four.
        fatal = fork(p)
        fatal.put(BODY+39, 1)
        h, = visit(fatal, 63, 10).impacts
        self.assertEqual((h.raw, h.after.routine, h.after.phase, h.after.inhibit), (128, 6, 4, 0))
        self.assertEqual([visit(fatal, n, 10).toggle for n in range(64, 67)],
                         [(64, 0, 1, 0), (65, 0, 1, 2), (66, 1, 0, 2)])
        for n in (63, 64):
            visit(p, n, 10)
        self.assertEqual(p.byte(INNER+48), 1)
        # Remove just the surviving hit's inhibit increment before age 65.
        p.put(INNER+48, 0)
        rows = [visit(p, n, 10) for n in range(65, 75)]
        self.assertEqual((rows[0].toggle, rows[0].checks), ((65, 0, 1, 2), ()))
        self.assertEqual([(r.age, h.target, h.raw) for r in rows for h in r.impacts],
                         [(n, BODY, 128+71-n) for n in range(66, 72)] + [(73, ORB, 129), (74, ORB, 128)])


if __name__ == "__main__":
    unittest.main()
