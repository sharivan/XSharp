"""X2 USA conditional scene at 03/4, from its selection to the $1F36 sign branch.

Run native CPU workers in shared WRAM after the main task. Supply the preceding
campaign state, drained presentation queues, loader task completion and raw Start.
No video timing or controller sampling relative to an interrupt is represented.
"""

import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_checkpoints as checkpoints
import native_layouts as layouts
import native_placements as placements
from native_probe import Probe
from test_x2_bank01_pickups import foreground
from test_x2_crab_rematch import drain, run, world
from test_x2_gator_wave import CameraTask


FIRST, ACTOR, WINDOW = 0x1818, 0x1878, 0x1898


def progress(p, clears, hunters):
    for i in range(8):
        p.put(0x1FBB + i * 2, 0x40 if i < clears else 0)
    p.put(0x1FD6, hunters, 3)


def select(image, clears=7, hunters=0x8080C0):
    """Supply the foreground and loader inputs, then let the stage code choose the checkpoint."""
    p = foreground(image, 3)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[3]
    p.put(0x1FAD, 0)
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    p.put(0xD0, 0x0A0402, 3)
    p.keys, p.requests = [], []
    progress(p, clears, hunters)
    # Split the JSRs at the waits. The stage and player copies are native.
    call = 0x9B13 if clears == 8 else 0x9AF3
    for start, end in ((0x9A71, call), (0xA219, 0xA223), (0xA1CC, 0x815F), (0xA226, 0xA1F3),
                       (0x9D67, 0x815F), (0xA1F6, None), (call + 3, None)):
        drain(p)
        run(p, start, stop={end} if end else (), limit=90000)
        if end and p.pc != end:
            raise AssertionError((start, end, p.pc))
    return p


def dispatch(p, raw=0):
    drain(p)
    p.put(0xA8, raw, 2)
    run(p, 0x9639, stop={0x963E, 0x9BCD})


def slot(image):
    p = Probe(image, db=6, d=FIRST)
    p.put(FIRST, 1)
    p.put(FIRST + 10, 0x41)
    p.put(FIRST + 24, 0x88)
    p.put(0x09FF, 16)
    p.run(0x2AF1C4)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Stage03Signal(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_default_package_has_the_actor_but_only_four_checkpoint_ids(self):
        rows = placements.decode_directory(self.image, placements.DIRECTORIES["X2"])[3][2]
        e = rows[72]
        self.assertEqual((e.address, e.kind, e.selector, e.parameter, e.x, e.y),
                         (0x29E01D, 1, 0x41, 0, 1472, 413))
        self.assertEqual(e.exported(), placements.read_events(placements.LEVELS, "X2", 3)[72])
        records = checkpoints.directory(self.image, checkpoints.LAYOUTS["X2"])
        self.assertIn((3, 4, 0x06A501, 0x06A509, 0x06A78B), records)
        with ZipFile(placements.LEVELS / "X2/03.xlevel") as z:
            ids = [r["id"] for r in json.loads(z.read("checkpoints/checkpoints.json"))]
        self.assertEqual(ids, [0, 1, 2, 3])

    def test_complete_mask_routes_both_select_scene_step_18(self):
        for hunters in (0x808080, 0x808000):
            p = select(self.image, 8, hunters)
            self.assertEqual((p.byte(0x1FAD), p.byte(0x1FB4), p.byte(0x1FAF), p.byte(0xD3)),
                             (3, 4, 0xE0, 0x18))
            dispatch(p)
            self.assertIn(0x9B56, p.trace)
            self.assertEqual(world(p), (0, 0, 1280, 64))

    def test_camera_admission_window_status_and_player_departure(self):
        p = select(self.image)
        worker = CameraTask(p)  # Shared task dispatcher and saved stacks, here for $70 then $60.
        self.assertEqual((p.byte(0x1FAD), p.byte(0x1FB4), p.byte(0x1FAF), p.byte(0xD3)),
                         (3, 4, 0x40, 0x1E))
        for scan in range(1, 10):
            dispatch(p)
            self.assertEqual(world(p), (*((0, 0) if scan < 9 else (1344, 288)), 1280, min(288, 32 + 32 * scan)))
            self.assertEqual(p.byte(ACTOR), int(scan >= 4))
        self.assertEqual([p.word(a + 10) for a in range(FIRST, WINDOW, 32)], [0x4433, 0x4233, 0x4333, 0x41])
        self.assertEqual((p.word(ACTOR + 5), p.word(ACTOR + 8)), (1472, 413))
        self.assertEqual((p.byte(0xD3), p.byte(0x70), p.word(0x72)), (0x20, 1, 0x864D))
        worker.advance()
        self.assertIn(0x864D, worker.trace)
        events = {a: [] for a in (0x2AF1CF, 0x2AF206, 0x02E521, 0xEA07, 0x2AF25C, 0x2AF26E,
                                   0x02E66E, 0x2AF24A, 0x08B5C0, 0x08B601, 0x08B60C)}
        for t in range(1, 316):
            clock_gate = p.byte(0x1F51)
            dispatch(p, 0x1000 if t >= 159 else 0)
            for at, times in events.items():
                if at in p.trace:
                    times.append(t)
            self.assertEqual(p.byte(0x09CC), (t + max(0, t - 29)) & 255)
            self.assertEqual(p.byte(0xD3), 0x20 if t < 29 else 0x22)
            self.assertEqual(0x2AF1F1 in p.trace, t > 1 and not clock_gate)
            action = 0 if t < 27 else 4 if 161 <= t < 258 else 6 if t >= 288 else 2
            self.assertEqual((p.byte(ACTOR + 1), p.byte(ACTOR + 2)), (2, action))
            self.assertEqual(p.byte(0x1F3F) & 128, 128 if 27 <= t < 287 else 0)
            self.assertEqual(p.byte(0x1F36), 255 if t == 315 else 0)
            if t == 27:
                self.assertLess(p.trace.index(0x2AF23C), p.trace.index(0x02E521))
                self.assertEqual((p.byte(0x09DA), p.word(0x09E0), p.byte(0x0A7B)), (0, 415, 0x9E))
                self.assertEqual((p.byte(0x1FAF), p.byte(WINDOW + 10), p.byte(WINDOW + 6)), (0x20, 0x2A, 0x18))
            if t == 159:
                self.assertEqual((p.word(0x0A0E), p.byte(0x60), p.word(0x62)), (0x1000, 1, 0xE6B3))
            if t == 287:
                self.assertLess(p.trace.index(0x2AF24F), p.trace.index(0x02E66E))
                self.assertEqual((p.byte(WINDOW + 2), p.byte(0x0A7B)), (6, 0))
            if t == 288:
                self.assertEqual((p.word(WINDOW), p.byte(0x0A7B)), (0, 0xB4))
            if t >= 289:
                self.assertEqual(p.word(0x09DA), 0x0234 if t < 297 else 0x0434 if t < 315 else 0x0018)
                y = p.word(0x09E0) * 256 + p.byte(0x09DF)
                self.assertEqual(y, 415 * 256 - max(0, t - 297) * 0x0AA6)
            if p.byte(0x60) or p.byte(0x70):
                worker.advance()
            self.assertEqual(p.byte(0x60), 2 if 159 <= t < 257 else 0)
            self.assertEqual(p.byte(0x1F50), 2 if 160 <= t < 257 else 0)
        self.assertEqual(events, {
            0x2AF1CF: [1], 0x2AF206: [27], 0x02E521: [27], 0xEA07: [159],
            0x2AF25C: [161], 0x2AF26E: [258], 0x02E66E: [287], 0x2AF24A: [288],
            0x08B5C0: [289], 0x08B601: list(range(298, 316)), 0x08B60C: [315]})
        self.assertEqual(p.keys[-1], (0x08B60C, 0x1F36, 255, 8))
        self.assertLess(p.trace.index(0x08B60C), p.trace.index(0x2AF272))
        self.assertLess(p.trace.index(0x2AF272), p.trace.index(0x9BC8))
        self.assertEqual((world(p), p.pc), ((1344, 223, 1280, 288), 0x9BCD))

    def test_lifetime_clock_and_reset(self):
        p = slot(self.image)
        self.assertEqual([p.byte(FIRST + k) for k in (1, 2, 0x11, 0x13, 0x16, 0x18)], [2, 0, 0x39, 128, 0x9F, 0])
        self.assertNotIn(0x2AF1F1, p.trace)
        p.put(0x09DA, 1)
        for gate, remaining in ((0x80, 128), (1, 128), (0, 127)):
            p.put(0x1F51, gate)
            p.run(0x2AF1C4)
            self.assertIn(0xD859, p.trace)
            self.assertEqual((p.byte(FIRST + 2), p.byte(FIRST + 0x13)), (0, remaining))
        p.put(FIRST + 1, 4)
        p.run(0x2AF1C4)
        self.assertEqual((p.word(FIRST), p.word(FIRST + 2), p.byte(FIRST + 10)), (0, 0, 0x41))
        self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, FIRST))

    def test_selector_edges_and_player_request_guards(self):
        for mask in range(8):
            hunters = sum((128 if mask & 1 << i else 0x7F) << (8 * i) for i in range(3))
            for clears in (7, 8):
                for flags in (0xC1, 0xE1):
                    p = slot(self.image)
                    progress(p, clears, hunters)
                    p.put(0x1FAF, flags)
                    p.run(0x2AF1C4)
                    early = mask == 7 and not flags & 0x20
                    expected = 0x18 if early else 0x13 if clears == 7 else 0x37 if mask == 7 else 0x17
                    self.assertEqual(p.byte(0x1FAF), 0x20 if early else flags)
                    self.assertEqual((p.byte(FIRST + 38), p.byte(FIRST + 42), p.byte(0x0A7B)), (expected, 0x2A, 0x9E))
        for hp, protect, result in ((0x80, 0, 0), (16, 0x90, 0xB0)):
            p = slot(self.image)
            p.put(0x09FF, hp)
            p.put(0x0A7D, protect)
            p.run(0x2AF1C4)
            self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D), p.byte(FIRST + 42)), (0, result, 0x2A))

    def test_exhaustion_clears_only_bit_zero_and_never_retries(self):
        for status in (0x41, 0xC1):
            p = slot(self.image)
            for a in range(FIRST + 32, FIRST + 40 * 32, 32):
                p.put(a + 1, 1)
            p.put(0x1F3F, status)
            p.run(0x2AF1C4)
            self.assertIn(0x02E80B, p.trace)
            self.assertNotIn(0x02E7D1, p.trace)
            self.assertEqual((p.byte(FIRST + 2), p.byte(0x1F3F)), (2, status - 1))
            p.put(FIRST + 33, 0)
            p.run(0x2AF1C4)
            self.assertNotIn(0x02E7CB, p.trace)
            self.assertEqual((p.byte(FIRST + 2), p.byte(0x0A7B)), (2, 0x9E) if status & 128 else (6, 0xB4))


if __name__ == "__main__":
    unittest.main()
