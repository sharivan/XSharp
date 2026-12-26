"""X2 USA title playback from first setup to the live input loop probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_attract_inputs as attract
from native_layouts import GAMES, pointer_rows
from native_probe import Probe, C, N, V, Z
from test_x2_bank01_pickups import foreground
from test_x2_boss_victory import clear_queues
from test_x2_crab_rematch import drain, run, world


def demo_visits(image, last=176, *, clock=228, seed=3835, video=None, inherited=(0, 0, 0)):
    """Yield (zero-based $8E21 visit, live Probe, instruction order).

    Visit zero includes the preceding PHB and move. Visit one includes the
    three slices around the stage loader's tail wait. The clock and seed
    arguments precede the title copy. No NMI, live loader or video time is
    assumed. An optional callable supplies a video counter for each visit.
    Inherited values are the pre-copy run count, saved seed and $D6 word.
    """
    p = foreground(image, 0)
    row = pointer_rows(image, GAMES["X2"])[0]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    for a in (0x7F5E, 0x6620, 0x4210, *range(0x7F80, 0x7F92)):
        p.put(a, 0)
    p.keys, p.requests = [], []
    p.put(0x39, 6)
    p.put(0x1FB4, 5)
    p.put(0x09CC, clock)
    p.put(0x09D6, seed, 2)
    p.put(0x7EFFC7, 0)
    counter, old_seed, saved_y = inherited
    p.put(0x7F8401, counter)
    p.put(0x7F8402, old_seed, 2)
    p.put(0xD6, saved_y, 2)
    p.run(0x8C2C, stop={0xAFB6}, limit=1800)
    trace = list(p.trace)
    for visit in range(last + 1):
        drain(p)
        clear_queues(p)
        if video is not None:
            p.put(0x09CB, video(visit) & 255)
        if visit == 0:
            p.run(0x8E21, stop={0x815F}, limit=25000)
        elif visit == 1:
            run(p, 0x8E21, stop={0x8EAD}, limit=20000)
            trace.extend(p.trace)
            run(p, 0x9D67, stop={0x815F}, limit=80000)
            trace.extend(p.trace)
            run(p, 0x8EB0)
        else:
            run(p, 0x8E21, stop={0x8619}, limit=80000)
        trace.extend(p.trace)
        yield visit, p, trace
        if p.pc == 0x8619:
            break
        trace = []


def terminal_visits(image, *, clock=0xFF, seed=0x1234, hp=16, flag=0):
    """Yield the terminal phase-four visit and its phase-six successor.

    Supply the last cursor with one count left. Keep the two actual actor
    passes on empty pools. Bypass player movement, the event scan, $9F3E
    and final OAM submission.
    This is a terminal-state control, independent of any earlier gameplay.
    """
    report = attract.catalogue("X2", image)
    p = attract.load(image, report, 0)
    p.put(0x09D6, p.word(attract.HEADER), 2)
    p.run(0xE28B)
    p.put(0x7F8408, report["pairBytes"] - 2, 2)
    p.put(0x7F8401, 1)
    p.put(0x09CC, clock)
    p.put(0x09D6, seed, 2)
    p.put(0x09FF, hp)
    p.put(0x1F36, flag)
    p.put(0x39, 6)
    p.put(0x3A, 2)
    p.put(0x3B, 4)
    for a in (0x60, 0x70):
        p.put(a, 0xFFFF, 2)
    hooks = dict.fromkeys((0x089428, 0xDC50, 0x9F3E, 0xD25A), lambda c: None)
    for i in range(2):
        p.run(0x8E21, stop={0x8619}, hooks=hooks, limit=10000)
        yield i, p, list(p.trace)


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2DemoRoute(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_first_copy_checkpoint_ready_and_live_input(self):
        retained = (0x3D, 0x3D50, 0x0800)
        ready = 0
        dispatch = (0xE28B, 0x8F9A, 0x08CB42, 0xCE73, 0xCE8C, 0xDC50, 0x9F3E, 0xD25A)
        for t, p, trace in demo_visits(self.image, 201, inherited=retained):
            with self.subTest(visit=t):
                self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))
                self.assertEqual((p.byte(0x1FAD), p.byte(0x1FB4), p.byte(0x1FB5)), (0, 2, 0))
                if t < 176:
                    self.assertNotIn(0xE28B, trace)
                    self.assertEqual((p.byte(0x09CC), p.byte(0x7F8400)), (228, 0))
                    self.assertEqual((p.byte(0x7F8401), p.word(0x7F8402)), retained[:2])
                    self.assertEqual(p.word(0x09D6), 0x8EEE if t else 3835)
                if t == 0:
                    self.assertEqual((trace[0], trace.count(0x8C45), p.pc), (0x8C2C, 1024, 0x815F))
                    self.assertLess(trace.index(0x8C48), trace.index(0x8E21))
                    self.assertEqual((p.byte(0x7EFFC7), p.word(0x7F8406), p.word(0xD6)), (1, 0x8EEE, 0x800))
                elif t == 1:
                    self.assertEqual([q for q in trace if q in (0x8E98, 0x8EA8, 0xDB74, 0x9D67)],
                                     [0x8E98, 0x8EA8, 0xDB74, 0x9D67])
                    self.assertEqual((p.byte(0x1F18), p.byte(0x9FF), p.word(0xD6)), (1, 0xA0, 0))
                    self.assertEqual(world(p), (0, 0, 7168, 0xFF00))
                elif t <= 9:
                    self.assertIn(0xDC50, trace)
                    self.assertNotIn(0xE65B, trace)
                    self.assertEqual(world(p), (0, 0, 7168, (32 * (t - 9)) & 65535))
                elif t == 10:
                    self.assertIn(0xE65B, trace)
                    self.assertEqual((p.word(0x3B), world(p)), (2, (7304, 0, 7168, 0)))
                elif t == 11:
                    self.assertEqual((p.word(0x3B), p.byte(0x9FF), p.byte(0x1CF8), p.byte(0x1D02)),
                                     (0x102, 16, 1, 10))
                elif t < 176:
                    ready += trace.count(0x01EABF)
                    self.assertEqual((p.word(0x3B), p.byte(0x1CF8), p.byte(0x1F39)),
                                     (4, 0, 1) if t == 175 else (0x102, 1, 0))
                else:
                    self.assertEqual(tuple(q for q in trace if q in dispatch), dispatch)
                    self.assertEqual((p.byte(0x7F8400), p.word(0x7F8402), p.byte(0x9CC)),
                                     (2, 0x8EEE, 94 + t - 176))
                    if t == 176:
                        self.assertEqual((p.word(0x09D6), p.byte(0x9DA), p.byte(0x1F39)), (0xAC9A, 34, 0))
                    elif t == 177:
                        self.assertEqual((p.word(0x09D6), world(p)), (0x059F, (7304, 0, 7168, 0)))
                    elif t <= 182:
                        self.assertEqual(world(p), (7304, 8 * (t - 177), 7168, 0))
        self.assertEqual((ready, t, p.word(0x09D6), world(p)), (164, 201, 0x9DF7, (7304, 192, 7168, 64)))

    def test_terminal_priority_and_clock_before_title_reset(self):
        for hp, flag in ((16, 0), (0, 0), (16, 0x80)):
            for t, p, trace in terminal_visits(self.image, hp=hp, flag=flag):
                with self.subTest(hp=hp, flag=flag, visit=t):
                    self.assertEqual((p.byte(0x7F8400), p.word(0x7F8408), p.word(0x09D6)), (4, 622, 0xAC9A))
                    self.assertEqual(p.byte(0x1E99), 2)
                    if t == 0:
                        self.assertEqual((p.pc, p.byte(0x09CC), span(p, 0x39, 4)), (0x8FDB, 0, bytes([6, 2, 6, 0])))
                        order = [0xE28B, 0x08CB42, 0xCE73, 0xCE8C, 0xDF1B, 0x8FCE]
                        self.assertEqual([q for q in trace if q in order], order)
                        self.assertTrue({0x8FBE, 0x8FC9, 0x902E}.isdisjoint(trace))
                        self.assertEqual([p.byte(a) for a in (0xA0E, 0xA10, 0xA12)], [0, 0, 0])
                        self.assertEqual((p.word(0x60), p.word(0x70)), (65535, 65535))
                    else:
                        self.assertEqual((p.pc, p.byte(0x09CC), span(p, 0x39, 4)), (0x8619, 2, bytes(4)))
                        order = [0x9015, 0xCE73, 0xCE8C, 0x902E, 0x81B6, 0x81B6]
                        self.assertEqual([q for q in trace if q in order], order)
                        self.assertTrue({0xE28B, 0x08CB42, 0xDF1B}.isdisjoint(trace))
                        self.assertEqual((p.word(0x60), p.word(0x70)), (0, 0))
            self.assertEqual(t, 1)

    def test_background_mode_zero_changes_one_byte(self):
        p = self.probe(0x1E98, m=16, a=0xA5FF, p=C | N | V)
        p.put(0x1E9A, 0x4A)
        p.run(0xDF1B)
        self.assertEqual((p.a, p.m, p.ix, p.p & (C | Z | N | V)), (0xA502, 16, 8, C | V))
        self.assertEqual((p.pc, p.word(0x1E99)), (0xDF23, 0x4A02))
        for m, hold in ((8, 0), (16, 1)):
            p = self.probe(0x400, m=m, p=C | Z | V)
            flags = p.p
            p.put(0x1EAA, hold)
            p.put(0x1E9D, 0x1234, 2)
            p.put(0x1EA0, 0x8765, 2)
            p.run(0xDEDC)
            self.assertEqual((p.d, p.p, p.s, p.word(0x1E99)), (0x400, flags, 0x1FF, 2))
            self.assertEqual((p.word(0xB9), p.word(0xBB)), (0x1234, 0x8765))
            self.assertEqual((p.word(0x1EBA), p.word(0x1EBC)), (0, 0) if hold else (0x1234, 0x8765))
            self.assertIn(0xDF1B, p.trace)
            self.assertNotIn(0xB3B7, p.trace)


    def test_background_entry_delays_half_tracking_one_dispatch(self):
        for mode, expected in ((0, [(0, 0), (16, 8)]), (2, [(16, 8), (32, 8)])):
            p = self.probe()
            p.put(0x1E99, mode)
            p.put(0x1E5D, 64, 2)
            p.put(0x1E60, 16, 2)
            for i, pair in enumerate(expected):
                p.run(0xDEDC)
                self.assertEqual((p.word(0xB9), p.word(0xBB)), pair)
                self.assertEqual(0xDF24 in p.trace, bool(mode or i))


    def test_checkpoint_scratch_clear_before_stage_loader(self):
        for flag in (0, 1, 0x80):
            p = self.probe()
            p.put(0x1FB5, flag)
            for addr in (0x7EFA00, 0x7EFA02, 0x7EFE00, 0x7EFE02):
                p.put(addr, 0xA55A, 2)
            p.run(0x8EA5, stop={0x8EAD}, limit=2500)
            self.assertEqual((p.pc, p.db, p.d, p.m, p.ix), (0x8EAD, 6, 0, 8, 8))
            trace_count = p.trace.count(0xDB7F)
            self.assertEqual(trace_count, 0 if flag else 512)
            self.assertEqual((p.word(0x7EFA00), p.word(0x7EFE02)), (0xA55A, 0xA55A))
            writes = [(a, v) for a, v in p.writes if a >> 16 == 0x7E]
            self.assertEqual(len(writes), 2 * trace_count)
            self.assertEqual([a for a, v in writes if v == 0],
                             [] if flag else [a + k for a in range(0x7EFE00, 0x7EFA01, -2) for k in (0, 1)])
