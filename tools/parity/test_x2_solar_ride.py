"""B92. X2 USA player at Sole Solar's actor entry and return, with both horizontal edges."""
from dataclasses import dataclass
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_solar_support import BODY, PLAYER, Watch, fork, point, position, setup, solar, state, table, through, visit

XS = (1013, 1014, 1015, 1035, 1046, 1047, 1048, 1049)


@dataclass(frozen=True)
class Tick:
    t: int
    entry: int  # Player origin in 1/256 px at body entry
    after: int
    body: int
    flag: int
    previous: int
    damage: int
    contacts: tuple


def falling(high, x):
    p = position(fork(high), x, 780, 728)
    for t in range(82, 207 if x == 1035 else 101):
        marks = []

        def observe(pc):
            if p.d == BODY and pc in (0x07AE25, 0x07B3AE, 0x08CCE7, 0x08CD25, 0x08CD46):
                marks.append((pc, p.word(PLAYER+5), p.word(PLAYER+8)*256+p.byte(PLAYER+7),
                              p.word(BODY+8), p.byte(PLAYER+44)))

        p.trace = Watch(observe)
        visit(p, t)
        p.trace = list(p.trace)
        if ([v[0] for v in marks[:2]] != [0x07AE25, 0x07B3AE] or marks[0][1:] != marks[1][1:]
                or marks[0][1] != x or point(p, PLAYER)[0] != x):
            raise ValueError(f"Unexpected body entry on {t} for x={x}")
        if t == 206 and (p.word(0x1318), p.byte(0x1322), point(p, 0x1318)) != (1, 7, (1040, 877)):
            raise ValueError("Expected the first bright beam on the last visit")
        _, y, fraction, _, _, mask, previous = state(p)
        yield Tick(t, marks[0][2], y*256+fraction, p.word(BODY+8), mask, previous,
                   16-p.byte(PLAYER+39), tuple(marks[2:]))


def cases(image):
    high = through(setup(table(image), solar(image)[1]), 81)
    return {x: list(falling(high, x)) for x in XS}


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class OriginalRider(unittest.TestCase):
    def test_support_before_and_after_body_visit(self):
        for x, rows in cases(load_game("X2")).items():
            self.assertEqual([r.entry for r in rows[13:17]], [802*256+192, 806*256+64, 810*256, 814*256])
            inside = 1014 <= x <= 1048
            for row in rows:
                t = row.t
                touch = inside and t >= 98
                self.assertEqual(row.damage, 0)
                self.assertEqual((row.flag, row.previous), (4*touch, 4*(inside and t >= 99)))
                if not touch:
                    self.assertEqual((row.entry, row.contacts, row.body), (row.after, (), 840))
                    continue
                y = 840+min(42, max(0, t-142))
                prev_y = y-int(143 <= t <= 184)
                correction = prev_y-29+int(t == 98)
                self.assertEqual((row.body, row.after), (y, (y-29+int(t == 98))*256))
                self.assertEqual(row.contacts, (
                    (0x08CCE7, x, row.entry, prev_y, 0),
                    (0x08CD25, x, row.entry, prev_y, 0),
                    (0x08CD46, x, correction*256, y, 4),
                ))


if __name__ == "__main__":
    unittest.main()
