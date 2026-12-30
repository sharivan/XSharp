"""X3 USA, R26/B174. Cross individual Snow Rider camera bands before any actor update."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import DIRECTORIES, decode_directory
from native_probe import Probe


SLOTS = range(0x0D18, 0x1099, 64)
# Stage-local event index, source, X, Y, form, writable marker in bank $7E.
EVENTS = (
    (81, 0x3CD76E, 4184, 878, 2, 0xFB97),
    (82, 0x3CD776, 4232, 798, 2, 0xFB9C),
    (83, 0x3CD77E, 4456, 910, 2, 0xFBA1),
    (84, 0x3CD786, 4736, 686, 0, 0xFBA6),
    (85, 0x3CD78E, 4784, 798, 2, 0xFBAB),
    (88, 0x3CD7A5, 4992, 862, 2, 0xFBBA),
    (91, 0x3CD7BC, 5168, 910, 0, 0xFBC9),
)


def enter(image, event, direction="right"):
    """Supply just the camera edge and player input fields to the stage 02 index."""
    _, _, x, y, _, _ = event
    left = x & ~31
    cx, cy, dx, dy = {
        "right": (left-256, y-128, 1, 0),
        "left": (left+31, y-128, -1, 0),
        "down": (left-128, y-240, 0, 1),
        "up": (left-128, y+32, 0, -1),
    }[direction]
    p = Probe(image, db=6)
    p.put(0x1FAE, 2)
    p.run(0x00DD75, limit=55000)
    for a, v in ((0x1E5D, cx), (0x1E7A, cx-dx), (0x1E60, cy), (0x1E7C, cy-dy),
                 (0x09D8, 0x0201), (0x09DD, cx+116), (0x09E0, cy+130), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    for a, v in ((0x4210, 0x82), (0x09FF, 32), (0x1FD2, 32), (0x0A03, 4)):
        p.put(a, v)
    p.run(0x00DE3A, limit=15000)
    return p


def actor(p):
    p.put(0x1E7A, p.word(0x1E5D), 2)
    p.put(0x1E7C, p.word(0x1E60), 2)
    p.run(0x00DCC0, limit=24000)
    if p.pc != 0x00DCE1:
        raise ValueError("Incomplete enemy pass")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class SnowRiderAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_all_rows_and_camera_directions(self):
        directory = decode_directory(self.image, DIRECTORIES["X3"])
        self.assertEqual([(level, i) for level, (_, _, rows) in enumerate(directory)
                          for i, r in enumerate(rows) if r.kind == 3 and r.selector == 0x23],
                         [(2, row[0]) for row in EVENTS])
        for event in EVENTS:
            i, address, x, y, form, flag = event
            e = directory[2][2][i]
            self.assertEqual((e.address, e.column, e.x, e.y, e.parameter, e.flags),
                             (address, x//32, x, y, form, 4))
            for direction in ("right", "left", "down", "up"):
                with self.subTest(row=i, direction=direction):
                    p = enter(self.image, event, direction)
                    horizontal = direction in ("right", "left")
                    self.assertEqual((p.trace.count(0x00DE87), p.trace.count(0x00DEC0)),
                                     (1, 0) if horizontal else (0, 10))
                    self.assertIn(0x00DF65, p.trace)
                    self.assertNotIn(0x07DEAF, p.trace)
                    slots = [a for a in SLOTS if p.byte(a) and p.word(a+12) == flag]
                    self.assertEqual(len(slots), 1)
                    d = slots[0]
                    self.assertEqual([p.word(d+n) for n in (0, 5, 8, 10)],
                                     [1, x, y, 0x23 + 256*form])
                    self.assertEqual(p.byte(0x7E0000+flag), 1)
                    # Repeat the supplied edge with the marker busy.
                    p.run(0x00DE3A, limit=15000)
                    self.assertEqual([a for a in SLOTS if p.byte(a) and p.word(a+12) == flag], [d])
                    if direction == "right":
                        actor(p)
                        self.assertIn(0x07DEAF, p.trace)
                        self.assertIn(0x07DEF9 if form else 0x07DEC9, p.trace)
                        self.assertEqual([p.byte(d+n) for n in (1, 2, 11, 39, 47, 58)],
                                         [2, 10 if form else 0, form, 9, 0, 0])
                        self.assertEqual([p.word(d+n) for n in (26, 28, 32)],
                                         [0, 0x560, 0xC1AA] if form else [0xFD80, 0, 0xC1A0])

    def test_break_and_retirement_after_real_admission(self):
        for event in EVENTS:
            i, _, x, y, form, flag = event
            for reason in (0, 2):
                with self.subTest(row=i, reason=reason):
                    p = enter(self.image, event)
                    actor(p)
                    d = 0x0D18
                    self.assertEqual(p.word(d+12), flag)
                    # Inject only the pending exit and reason. No weapon hit is claimed.
                    p.put(d+1, 4+256*reason, 2)
                    actor(p)
                    if reason or form:
                        self.assertIn(0x02D917, p.trace)
                        self.assertNotIn(0x07DFCA, p.trace)
                        self.assertEqual((p.byte(d), p.byte(0x7E0000+flag)), (0, 0))
                    else:
                        self.assertIn(0x07DFCA, p.trace)
                        self.assertEqual([p.word(d+n) for n in (0, 5, 8, 10, 12)],
                                         [1, x, y, 0x8023, flag])
                        actor(p)
                        self.assertIn(0x07DEB5, p.trace)
                        self.assertNotIn(0x02D8A7, p.trace)
                        self.assertEqual([p.byte(d+n) for n in (1, 2, 11, 47, 58)],
                                         [2, 6, 2, 1, 0x80])
                        self.assertEqual((p.word(d+12), p.word(d+28), p.byte(0x7E0000+flag)),
                                         (flag, 0x560, 1))
                        actor(p)
                        self.assertEqual(p.word(d+28), 0x520)


if __name__ == "__main__":
    unittest.main()
