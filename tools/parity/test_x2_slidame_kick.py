"""X2 USA Slidame field publication and the player's following wall kick."""

from itertools import product
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank08_spikes import prepare
from test_x2_slidame_contact import PAIR, PLAYER, Watch, fork
from test_x2_slidame_defeat import prefix
from test_x2_slidame_pressure import point


TIMES = (181, 196, 213, 232)
DISTANCES = (12, 17, 18)
CASES = tuple(product(TIMES, (0, 1), DISTANCES))


def falling(p, x, right):
    prepare(p, x, 551, x, 551, False, False)
    for off, value in ((0, 1), (1, 2), (2, 8), (0x69, 64*right), (0x11, 64*right),
                       (0x50, 255), (0x1E, 64), (0x6F, 0x49), (0x67, 3)):
        p.put(PLAYER + off, value)
    for addr, value in ((PLAYER+0x5C, 0x178), (PLAYER+0x5F, 0xFA80), (0x1E68, 6656), (0x1E6C, 816)):
        p.put(addr, value, 2)
    p.put(0x1F18, 9)


def update(p, held, fresh):
    for addr in (0x9D3, 0xA4, *range(0xE8, 0xEE)):
        p.put(addr, 0)
    p.put(PLAYER + 0x37, 0x80 if held else 0)
    p.put(PLAYER + 0x3B, 0x80 if fresh else 0)
    p.run(0x00CE73, limit=50000)


def foreground_mask(p):
    """Three rows of eleven 16-pixel cells around the two middle fields, with bit zero at X=6448."""
    base = p.word(0x09C2) | p.byte(0x09C4) << 16
    rows = []
    for y in (528, 544, 560):
        row = 0
        for i, x in enumerate(range(6448, 6609, 16)):
            page = p.byte(0x7EE800 + 32*(y >> 8) + (x >> 8))
            tile = p.word(0x7E2800 + 512*page + 32*(y >> 4 & 15) + 2*(x >> 4 & 15))
            material = p.byte(base + tile)
            if material not in (0, 0x3B):
                raise ValueError(f"Unexpected material at {x},{y}")
            row |= int(material == 0x3B) << i
        rows.append(row)
    if len(set(rows)) != 1:
        raise ValueError("Expected equal foreground rows")
    return rows[0]


def first(p, t, right, delta):
    fx, y = point(p, PAIR[right])
    x = fx + delta * (1 - 2*right)
    falling(p, x, right)
    before = []

    def observe(pc):
        if pc == 0x00CFA1:
            before.append(point(p, PLAYER))

    with patch.object(p, "trace", Watch(observe)):
        update(p, False, False)
    if y != 551 or p.byte(0x09CC) != (t + 51) & 255 or len(before) != 1:
        raise ValueError("Unexpected field position, logic counter or dispatch")
    return [t, right, delta, fx, x, *before[0], *point(p, PLAYER), foreground_mask(p)]


def kick_cases(image, controls=False):
    for t, current in prefix(image, TIMES):
        for right, delta in product((0, 1), DISTANCES):
            p = fork(current)
            row = first(p, t, right, delta)
            contact = p.byte(0x0A04)
            if controls:
                clear = fork(p)
                clear.put(0x0A04, contact & 0x3F)
                update(clear, True, True)
                held = fork(p)
                update(held, True, False)
            updates = []

            def observe(pc):
                if pc in (0x089438, 0x0898EE, 0x0898F9, 0x089493, 0x00CEA8, 0x00CFA1):
                    updates.append((pc, p.byte(0x0A04)))

            with patch.object(p, "trace", Watch(observe)):
                update(p, True, True)
                path = (0x0898FC in p.trace, 0x08BA47 in p.trace)
            row.append(int(p.byte(PLAYER + 2) == 16))
            key = t, right, delta
            if controls:
                yield key, (row, contact, updates, path, p, clear, held)
            else:
                yield key, [row]


def kick_samples(image):
    return dict(kick_cases(image))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameKick(unittest.TestCase):
    def test_adjusted_publication_precedes_grid_input_and_clears_before_reuse(self):
        samples = kick_cases(load_game("X2"), controls=True)
        for expected_key, (key, result) in zip(CASES, samples, strict=True):
            self.assertEqual(key, expected_key)
            t, right, delta = key
            row, contact, updates, path, p, clear, held = result
            with self.subTest(t=t, right=right, dx=delta):
                linked = delta < 18
                tile = t in (181, 213)
                mask = 0x601 if t in (181, 196) else 0x703
                x = row[4]
                self.assertEqual(row[5:10], [x, 551, x + (4 if delta == 12 else 0)*(1-2*right), 551, mask])
                self.assertEqual(contact, (0x81 if right else 0xC2) if linked else 0)
                expected = [(0x089438, contact), (0x0898EE, contact)]
                if linked:
                    expected.append((0x0898F9, contact))
                self.assertEqual(updates, expected + [(0x089493, contact), (0x00CEA8, 0), (0x00CFA1, 0)])
                self.assertEqual(row[10], int(linked or tile))
                self.assertEqual(path, (not linked, linked or tile))
                self.assertEqual((p.byte(PLAYER + 0x5E), p.byte(PLAYER + 0x81)),
                                 (contact, 1 if linked else 0 if tile else 2))
                if linked:
                    self.assertEqual(p.byte(PLAYER + 0x4F), right * 64)
                self.assertIn(0x0898FC, clear.trace)
                self.assertEqual(clear.byte(PLAYER + 2), 16 if tile else 8)
                self.assertNotIn(0x0898EE, held.trace)
                self.assertNotIn(0x08BA47, held.trace)
