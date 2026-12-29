"""R36/B184. X3 USA Doppler II selection, Mosquitus admission and first approach.

Camera edges, prior progress and pause availability are controlled inputs.
The enemy sweep is native. A terminal-mode control is labeled separately.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import DIRECTORIES, decode_directory
from native_probe import Probe
from test_x3_snow_rider_admission import actor, SLOTS

BODY, FLAG = 0x0D18, 0x7EFACA
# X, previous X, Y, previous Y. Cross just one edge on a rightward pass.
CAMERA = ((2496, 2495, 1792, 1792), (2783, 2784, 1792, 1792),
          (2624, 2624, 1680, 1679), (2624, 2624, 1952, 1953))
# Character, prior-use bit, progress restriction, door bit, pause result.
CONDITIONS = ((0, 0, 0, 0, 0), (0, 1, 0, 0, 4), (0, 0, 0x40, 0, 4),
              (0, 0, 0, 0x80, 4), (2, 1, 0, 0, 2), (2, 1, 0, 0x80, 4))


def start(image, outcome, direct, controls, *, prior=0):
    p = Probe(image, db=6)
    character, used, restricted, door, selector = controls
    for addr, v in ((0x1FD8, outcome), (0x1FAF, 1), (0x1FB2, restricted),
                    (0x1FE1, used), (0x0A8E, character), (0x1F5D, door), (FLAG, prior)):
        p.put(addr, v)
    if direct is None:
        p.run(0xC4D4, stop=(0xC4F5,))
    else:
        p.put(0x1FAE, direct)
    p.run(0xCBB2, stop=(0xCBFD,))
    if p.byte(0x1F11) != selector:
        raise AssertionError("Unexpected character selector")
    p.run(0xDD75, limit=55000)
    return p


def cross(p, edge=0, *, busy=0):
    x, old_x, y, old_y = CAMERA[edge]
    for a, v in ((0x1E5D, x), (0x1E7A, old_x), (0x1E60, y), (0x1E7C, old_y),
                 (0x09D8, 0x0201), (0x09DD, x+116), (0x09E0, y+130), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    for a, v in ((0x4210, 0x82), (0x09FF, 32), (0x1FD2, 32), (0x0A03, 4)):
        p.put(a, v)
    for slot in SLOTS[:busy]:
        p.put(slot+1, 1)
    p.run(0xDE3A, limit=20000)


def receivers(p):
    return [d for d in SLOTS if p.byte(d) and p.word(d+10) == 0x5B]


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3")
class Mosquitus(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_menu_and_two_level_streams(self):
        levels = decode_directory(self.image, DIRECTORIES["X3"])
        self.assertEqual([(n, e.index, e.address, e.parameter, e.x, e.y, e.flags)
                          for n, (_, _, events) in enumerate(levels)
                          for e in events if (e.kind, e.selector) == (3, 0x5B)],
                         [(11, 40, 0x3CF6EE, 0, 2752, 1920, 4)])
        for stage in (11, 14):
            events = levels[stage][2]
            self.assertEqual([(e.x, e.y, e.parameter) for e in events
                              if (e.kind, e.selector) == (0, 7) and 2500 < e.x < 3100],
                             [(2552, 1943, 4), (3064, 1943, 4)])
            self.assertEqual([(e.index, e.selector, e.x, e.y) for e in events
                              if e.kind == 3 and e.selector in (0x4A, 0x63)],
                             [(87, 0x4A, 4384, 384)] if stage == 11 else [(90, 0x63, 5024, 640)])
        p = Probe(self.image, db=6)
        p.put(0x1FAF, 1)
        for outcome in range(256):
            p.put(0x1FD8, outcome)
            p.run(0xC4D4, stop=(0xC4F5,))
            expected = [11] if outcome & 16 else [11, 14]
            self.assertEqual([v for a, v in p.writes if a & 65535 == 0x1FAE], expected)
            self.assertEqual((p.byte(0x1FAE), p.byte(0x1FD8)), (expected[-1], outcome))

    def test_direct_and_menu_entries_with_the_same_camera_and_character_controls(self):
        for source in (None, 11, 14):
            for outcome in (0, 0x10, 0x20, 0x30):
                for cond in CONDITIONS:
                    with self.subTest(source=source, outcome=outcome, cond=cond):
                        p = start(self.image, outcome, source, cond)
                        stage = source or (11 if outcome & 0x10 else 14)
                        self.assertEqual(p.byte(0x1FAE), stage)
                        cross(p)
                        self.assertEqual(receivers(p), [BODY] if stage == 11 else [])
                        self.assertEqual((0x02D8A7 in p.trace, 0x00DF65 in p.trace), (stage == 11,)*2)
                        self.assertNotIn(0x0891F2, p.trace)
                        if stage == 11:
                            self.assertEqual([p.word(BODY+k) for k in (0, 5, 8, 10, 12)],
                                             [1, 2752, 1920, 0x5B, 0xFACA])
                            self.assertEqual(p.byte(FLAG), 1)
                        actor(p)
                        self.assertEqual(0x089231 in p.trace, stage == 11)
                        self.assertEqual(p.byte(0x1F5F), int(stage == 11))
                        self.assertEqual(p.byte(BODY+57), 30 if stage == 11 else 0)

    def test_crossing_marker_history_and_capacity(self):
        for edge in range(len(CAMERA)):
            p = start(self.image, 0, 11, CONDITIONS[0])
            cross(p, edge)
            self.assertEqual(receivers(p), [BODY])
            p.run(0xDE3A, limit=20000)
            self.assertEqual(receivers(p), [BODY])
            self.assertNotIn(0x02D8A7, p.trace)
        for prior in (0x01, 0x87, 0xFF):
            p = start(self.image, 0, 11, CONDITIONS[0], prior=prior)
            self.assertEqual((p.byte(FLAG), p.word(FLAG+1), p.word(FLAG+3)),
                             (0x87 if prior == 0x87 else 0, 1920, 0xF6EE))
            cross(p)
            self.assertEqual(receivers(p), [] if prior == 0x87 else [BODY])
        p = start(self.image, 0, 11, CONDITIONS[0])
        cross(p, busy=15)
        self.assertEqual((p.byte(FLAG), receivers(p)), (0, []))
        p.put(SLOTS[-1]+1, 0)
        p.run(0xDE3A, limit=20000)
        self.assertEqual((p.byte(FLAG), receivers(p)), (1, [SLOTS[-1]]))

    def test_release_approach_and_separate_defeat_selection(self):
        for cond in CONDITIONS:
            with self.subTest(cond=cond):
                p = start(self.image, 0x20, 11, cond)
                cross(p)
                p.put(0x40, 1)
                for _ in range(8):
                    actor(p)
                    self.assertIn(0x089234, p.trace)
                    self.assertEqual((p.byte(FLAG), p.word(BODY), p.byte(BODY+2), p.byte(0x1F5F)), (1, 1, 0, 0))
                p.put(0x40, 0)
                for t in range(75):
                    actor(p)
                    self.assertEqual((p.byte(FLAG), p.byte(0x1F5F)), (1, 1))
                    self.assertEqual(p.byte(BODY+14), 0 if t < 42 else 0x81)
                    if t <= 30:
                        self.assertEqual((p.byte(BODY+2), p.byte(BODY+57), p.byte(BODY+39)), (2, 30-t, 0))
                    elif t < 74:
                        self.assertEqual((p.word(BODY), p.byte(BODY+2), p.word(BODY+5), p.word(BODY+8)),
                                         (1, 4, 2816-3*(t-31), 1856))
                        self.assertEqual((p.word(BODY+26), p.word(BODY+32), p.word(BODY+38)),
                                         (0xFD00, 0xED48, 0x2008))
                self.assertEqual((p.word(BODY), p.byte(BODY+2), p.word(BODY+5), p.byte(BODY+39)),
                                 (0x201, 0, 2687, 32))
                # Jump to defeat dispatch to isolate the actual Zero check.
                p.put(BODY+1, 4)
                p.put(BODY+59, 0)
                actor(p)
                self.assertIn(0x0895F7, p.trace)
                self.assertEqual((p.byte(BODY+59), p.byte(BODY+11)), (8, 0) if cond[0] else (2, 2))


if __name__ == "__main__":
    unittest.main()
