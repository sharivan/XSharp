"""X2 USA B94. Morph Moth central tube event and its foreground update.

The two placements are supplied with aligned cameras. Default raw pad input,
a clock and empty per-pass queues are the only regular updates outside the
CPU after setup. Additional camera controls use an isolated enemy pass.
"""
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_layouts import GAMES, pointer_rows
from native_probe import C, M, X
from test_x2_bank02_actors import place, point
from test_x2_bank04_pararoid import BODY, JUNK, stage
from test_x2_pararoid_release import ARMOR
from test_x2_slidame_contact import PLAYER, Watch, fork
from test_x2_slidame_kick import falling


START = 2197
CELLS = tuple(0x7E32AC + line * 32 + col * 2 for line in (0, 1) for col in range(4))
BEFORE = (243, 19, 20, 246, 243, 21, 22, 246)
AFTER = tuple(range(23, 31))
SIDES = (257, 258, 249, 250, 260, 261, 257, 258)
JUMP = 0x8000


def begin(image, index):
    terrain, events = stage(image)
    p = fork(terrain)
    p.run(0x00CE41, limit=1500)
    p.put(0x7F5E, 0)
    marker = events[index]
    place(p, BODY, marker)
    x, y = marker.x - 160, marker.y - 96
    row = pointer_rows(image, GAMES["X2"])[1]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x0082A7, stop={0x0082B4})
    falling(p, x + 74, True)
    p.put(PLAYER + 8, y + 175, 2)
    p.put(PLAYER + 36, y + 175, 2)
    p.put(PLAYER + 47, 8)
    for a, v in ((0x1E5D, x), (0x1E60, y), (0x1E68, x + 256), (0x1E6C, y + 224),
                 (0x1E82, 224), (0x1E86, 256)):
        p.put(a, v, 2)
    return p


def _clock(p, n):
    p.put(0x09CC, (n - 2198 + 100) & 255)
    for a in (0xA4, 0xA5, 0xA6, 0xA7, 0x09D3, *range(0xE8, 0xEE), 0x1F38):
        p.put(a, 0)


def visit(p, n, held=0):
    _clock(p, n)
    camera = p.word(0x1E5D), p.word(0x1E60)
    previous = p.word(PLAYER + 0x36)
    p.put(0xA8, held, 2)
    p.run(0x00E52E)
    if (p.word(PLAYER + 0x36), p.word(PLAYER + 0x3A)) != (held, held & ~previous):
        raise ValueError(f"Unexpected held or rising pad bits on {n}")
    p.run(0x00CE73, limit=90000)
    if (p.pc, p.d, p.s, p.db) != (0x00CF4E, 0, 0x1FF, 6):
        raise ValueError(f"Incomplete scheduler pass on {n}")
    if (p.word(0x1E5D), p.word(0x1E60)) != camera:
        raise ValueError(f"Unexpected camera movement on {n}")


def _cell(p, x, y):
    page = p.byte(0x7EE800 + 32 * (y >> 8) + (x >> 8))
    return 0x7E2800 + 512 * page + 32 * (y >> 4 & 15) + 2 * (x >> 4 & 15)


def _plate(p):
    return tuple(p.word(a) for a in CELLS)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class PararoidTube(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_first_entry_keeps_the_rewrite_when_jump_returns(self):
        p = begin(self.image, 62)
        self.assertEqual(point(p, BODY), (2976, 352))
        self.assertEqual(tuple(_cell(p, x, y) for y in (336, 352) for x in range(2912, 2976, 16)), CELLS)
        materials = p.word(0x09C2) | p.byte(0x09C4) << 16
        self.assertEqual(materials, 0x16E3A4)
        self.assertEqual([p.byte(materials + i) for i in BEFORE + AFTER], [0] * 16)
        sides = tuple(_cell(p, x, y) for y in (336, 352) for x in (2880, 2896, 2976, 2992))
        self.assertEqual(tuple(map(p.word, sides)), SIDES)
        frames = []
        pulses = []
        for n in range(START, 2554):
            held = JUMP if n == 2213 or 2536 <= n <= 2540 else 0
            flag = p.byte(BODY + 15)
            if n == 2416:
                self.assertEqual(flag, 0x80)
                self._clip_controls(p)
                self._change(p)
            else:
                visit(p, n, held)
                self.assertNotIn(0x01C87A, p.trace)
                self.assertNotIn(0x2AA8C4, p.trace)
            frame = p.byte(BODY + 23)
            if 2198 <= n <= 2416 and (not frames or frame != frames[-1][1]):
                frames.append((n, frame, flag))
            if 0x01C866 in p.trace or 0x01C870 in p.trace:
                pulses.append(n)
            self.assertEqual(_plate(p), BEFORE if n < 2416 else AFTER, n)
            self.assertEqual(tuple(map(p.word, sides)), SIDES, n)
            self.assertEqual((p.byte(0x0A08), p.byte(PLAYER + 39)), (int(n < 2535), 16), n)
            if n in (2213, 2535):
                self.assertEqual((p.word(PLAYER + 2), point(p, PLAYER)), (0x41E, (2890, 431)))
                self.assertNotIn(0x08B9DD, p.trace)
            if n == 2536:
                self.assertIn(0x08B9DD, p.trace)
                self.assertEqual(p.word(PLAYER + 2), 6)
            if n in (2537, 2540, 2552):
                self.assertEqual(p.word(PLAYER + 8), {2537: 425, 2540: 412, 2552: 431}[n])
            if n == 2548:
                self._attached(p, (3022, 444))
        self.assertEqual(frames, [(2198, 0xB9, 0), (2270, 0xBA, 0x40), (2343, 0xBB, 0x40),
                                  (2416, 0xAD, 0x80)])
        self.assertEqual(pulses, [2198, 2270, 2343])

    def _attached(self, p, where):
        self.assertEqual((point(p, BODY), point(p, JUNK), point(p, ARMOR)), (where,) * 3)
        self.assertEqual((p.byte(BODY + 57), p.word(BODY + 32), p.byte(BODY + 39)), (4, 0xC33E, 36))
        self.assertEqual((p.word(ARMOR + 32), p.byte(ARMOR + 39), p.byte(ARMOR + 40)), (0xC3C5, 30, 3))

    def _change(self, p):
        calls, reads, writes, runs = [], [], [], []

        def observe(pc):
            if pc == 0x01C87A:
                self.assertEqual((p.a & 255, p.d, p.db, p.m, p.ix), (4, BODY, 6, 8, 8))
            if pc in (0x2AA82F, 0x2AA833, 0x2AA836, 0x2AA84F):
                self.assertEqual((p.d, p.db, p.m, p.ix), (0, 4, 16, 16))
                reads.append((pc, p.a, p.x))
            if pc == 0x2AA84F:
                self.assertTrue(p.p & C)
            if pc == 0x2AAAA3:
                self.assertEqual((p.m, p.ix, p.a & 255), (8, 16, 0x18))
            if pc == 0x2AA8C4:
                self.assertEqual((p.db, p.m, p.ix), (4, 16, 16))
                a = 0x7E2800 + p.x
                writes.append((p.word(0), p.word(2), p.word(0x24), a, p.word(a), p.a))
            if pc == 0x2AA97F:
                runs.append((p.word(0x0C), p.word(0x1C), p.word(0x1FE0)))
            if pc == 0x2AD034:
                calls.append(p.y)

        with patch.object(p, "trace", Watch(observe)):
            visit(p, 2416)
            self.assertIn((0x01C87A, M | X), p.executed)
            self.assertIn((0x2AA833, 0), p.executed)
            self.assertLess(p.trace.index(0x2AA8EE), p.trace.index(0x01C883))
            self.assertLess(p.trace.index(0x01C8A7), p.trace.index(0x01C8C1))
        self.assertEqual(reads, [(0x2AA82F, 8, 2), (0x2AA833, 58, 58),
                                 (0x2AA836, 0xE190, 58), (0x2AA84F, 0x4400, 0)])
        self.assertEqual(writes, [(2912 + 16 * (i % 4), 336 + 16 * (i // 4), 0xE1A0 + 2 * i,
                                   CELLS[i], BEFORE[i], AFTER[i]) for i in range(8)])
        self.assertEqual((p.word(0x1FDE), p.word(0x1FEA), p.byte(0x1FEC)), (0x5000, 0x9D20, 0x18))
        self.assertEqual(runs, [(0x554C, 0xE1A0, 4), (0x558C, 0xE1A8, 4)])
        self.assertEqual(calls, [0x34] + [0x35] * 3 + [0x36] * 3)
        self._headers(p, (0, 1), 0, 4)

    def _headers(self, p, lines, skip, cells):
        length = 4 * cells
        stride = length + 4
        wanted = [(0x80, 0x554C + 64 * row + 32 * half + 2 * skip, length)
                  for row in lines for half in (0, 1)]
        self.assertEqual(p.word(0xA6), stride * len(wanted))
        self.assertEqual([(p.byte(a), p.word(a + 1), p.byte(a + 3))
                          for a in range(0x7EF000, 0x7EF000 + p.word(0xA6), stride)], wanted)

    def _clip_controls(self, p):
        # Identical pre-event WRAM. Vary only the two camera words. No player or camera tick.
        for x, y, lines, skip, cells in (
                (2944, 256, (0, 1), 0, 4), (2945, 256, (0, 1), 1, 3),
                (2639, 256, (), 0, 0), (2640, 530, (0, 1), 0, 1), (2641, 530, (), 0, 0),
                (2816, 111, (), 0, 0), (2816, 112, (0,), 0, 4),
                (2816, 352, (0, 1), 0, 4), (2816, 353, (1,), 0, 4),
                (2816, 368, (1,), 0, 4), (2816, 369, (), 0, 0)):
            with self.subTest(x=x, y=y):
                q = fork(p)
                _clock(q, 2416)
                q.put(0x1E5D, x, 2)
                q.put(0x1E60, y, 2)
                q.run(0x00D1C1, limit=50000)
                self.assertEqual(q.trace.count(0x2AA8C4), 8)
                self.assertEqual(_plate(q), AFTER)
                self._headers(q, lines, skip, cells)
                if x == 2640:
                    self.assertEqual(q.trace.count(0x2AA93E), 0)
                    self.assertEqual(q.trace.count(0x2AA8F6), 2)

    def test_second_entry_skips_the_tube(self):
        p = begin(self.image, 118)
        self.assertEqual(point(p, BODY), (4000, 1888))
        for n in range(START, 2212):
            visit(p, n)
            self.assertEqual(p.byte(0x0A08), int(n == START))
            self.assertNotIn(0x01C834, p.trace)
            self.assertNotIn(0x2AA800, p.trace)
            self.assertEqual(_plate(p), BEFORE)
        self._attached(p, (4032, 2032))


if __name__ == "__main__":
    unittest.main()
