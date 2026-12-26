"""X2 USA scripted stage seven window probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_dialogue_programs import PROFILES, Reader
from native_probe import Probe, X
from test_x2_crab_rematch import drain, run, world
from test_x2_bank01_pickups import foreground
import native_layouts as layouts


PLAYER = 0x09D8
LEFT = PLAYER + 0x91
RIGHT = PLAYER + 0x92


def resident(image):
    """Choose D1=6,D2=4 as entry context. Preserve the resource and device
    limits of test_x2_crab_rematch. Split the loader at tail calls to wait.
    """
    p = foreground(image, 7)
    p.run(0x801A, stop={0x8047}, limit=4000)
    p.put(0x1FAD, 0)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[7]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x09D6, 0x634B, 2)
    p.put(0xD1, 6)
    p.put(0xD2, 4)
    p.put(0x1FAE, 5)
    p.keys, p.requests = [], []
    for start, stop in ((0xA556, 0xA565), (0xA1CC, 0x815F), (0xA568, 0xA57A),
                        (0xA6B5, 0xA6B8), (0x9D67, 0x815F), (0xA6BB, 0x815F), (0xA57D, 0x815F)):
        drain(p)
        run(p, start, stop={stop}, limit=90000)
        if p.pc != stop:
            raise AssertionError(f"Unexpected return {p.pc:06X} from {start:06X}")
    scene(p)
    return p


def scene(p):
    drain(p)
    run(p, 0xA556)


def bounds(p):
    return p.byte(PLAYER + 3), p.byte(LEFT), p.byte(RIGHT)


def edges(p):
    return [(addr & 65535, v) for addr, v in p.writes if addr & 65535 in (0x2126, 0x2127)]


def worker(image, mode):
    """Re-run the real worker with the action's scroll override and command waits.

    Only the saved button sample is varied. Suspension calls stand in for the
    scheduler. Include the initial wait, exclude the final retirement.
    """
    task = PROFILES["X2"]
    p = Reader(image, task, 0xE0, mode)
    p.run(task.register)
    p.put(0x1F48, 1)
    p.put(0xA0, 0x30)
    elapsed = 0
    gates = []

    def wait(c, counted=False):
        nonlocal elapsed
        if c.trace[-1] in (0xE995, 0xE9A1):
            gates.append((elapsed, c.trace[-1], c.byte(0x1F50)))
        elapsed += (c.a & 255 or 256) if counted else 1
        c.put(0xA5, 0)

    p.run(task.task, hooks={task.suspend: wait, task.suspend+12: lambda c: wait(c, True)},
          stop={task.end}, limit=350000)
    if (p.pc, p.byte(0x60), p.byte(0x1F50)) != (task.end, 0, 0):
        raise AssertionError("Worker did not retire")
    return gates, elapsed


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08Window(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_stage_assignment_survives_player_startup(self):
        p = resident(self.image)
        self.assertEqual((7, 4, 0, 2, 0), tuple(p.byte(a) for a in (0x1FAD, 0x1FB4, 0x1FAE, 0xD3, 0xD4)))
        self.assertEqual((7680, 1040), world(p)[2:])
        scene(p)
        self.assertIn(0x08950B, p.trace)
        self.assertIn(0x089591, p.trace)
        self.assertNotIn(0x08AAB1, p.trace)
        self.assertEqual((7952, 1174, 7680, 1040), world(p))
        self.assertEqual((2, 0x64, 0), tuple(span(p, PLAYER + 1, 3)))
        self.assertEqual(0x0120, p.word(0x1E86))
        scene(p)
        sequence = (0xA59D, 0xCE73, 0x089428, 0x08AAB1, 0x08AB24, 0x08AB58,
                    0xEA07, 0xD008, 0x2AF40D, 0xD25A)
        self.assertEqual(list(sequence), [pc for pc in p.trace if pc in sequence])
        self.assertEqual((7952, 1174, 7680, 1040), world(p))
        self.assertEqual([(0x14, 4, 7952), (0x44, 0, 4096), (0x28, 0, 7808)],
                         [(p.byte(d+10), p.byte(d+11), p.word(d+5))
                          for d in range(0x1818, 0x1D18, 32) if p.byte(d)])
        self.assertEqual([(0xC5, 0x33), (0xC8, 3), (0x212E, 0x13), (0x2126, 0), (0x2127, 255),
                          (0x1F48, 2), (0x1F48, 1)],
                         [(a & 65535, v) for a, v in p.writes
                          if a & 65535 in (0xC5, 0xC8, 0x212E, 0x2126, 0x2127, 0x1F48)])
        self.assertEqual((0xE0, 1, 1, 0, 0), tuple(p.byte(a) for a in (0x1F46, 0x1F47, 0x1F48, 0x1F4B, 0x1F50)))
        self.assertEqual((1, 0xE6B3), (p.byte(0x60), p.word(0x62)))
        self.assertEqual((0xFF00, 0, 192), (p.word(PLAYER+0x1A), p.word(PLAYER+0x1C), p.word(0x1E84)))
        self.assertEqual((2, 0, 255), bounds(p))
        self.assertEqual([2]*4, [p.byte(PLAYER + off) for off in (0x30, 0x64, 0x7D, 0x8B)])

        p.p &= ~X
        p.run(0x7E2109, stop={0x7E2118})
        self.assertEqual([(0x2123, 0x33), (0x2124, 0), (0x2125, 3)],
                         [(a & 65535, v) for a, v in p.writes])

    def test_injected_selector_and_ownership_controls(self):
        for point, alt, action in ((3, 0, 0x22), (4, 5, 0x44), (4, 0, 0x64)):
            # Inject at startup only, after the CP4 loader and the variant clear.
            p = resident(self.image)
            p.put(0x1FB4, point)
            p.put(0x1FAE, alt)
            p.put(0x1FD0, 0x11)
            p.put(0x1FD3, 1)
            scene(p)
            self.assertEqual(action, p.byte(PLAYER + 2))
            scene(p)
            self.assertEqual(action == 0x64, 0x08AB24 in p.trace)
            self.assertEqual(action == 0x64, 0x2AF428 in p.trace)
            self.assertEqual(0, p.byte(0x1838))
            if action == 0x64:
                self.assertEqual((2, 0, 255), bounds(p))
                self.assertEqual(0x28, p.byte(0x1858+10))

    def test_allocations_and_entry_widths(self):
        for free in range(4):
            p = self.probe(PLAYER)
            for i in range(40):
                p.put(0x1818 + i*32, int(i >= free))
            p.put(0x1858 + 11, 0x73)
            p.run(0x08AAB1, stop={0x08AB24}, limit=3000)
            self.assertEqual((0x08AB24, 16 if free == 3 else 8, 16), (p.pc, p.m, p.ix))
            self.assertEqual([0x14, 0x44, 0x28][:free] + [0]*(3-free),
                             [p.byte(0x1818 + i*32 + 10) for i in range(3)])
            self.assertEqual(0x73, p.byte(0x1858 + 11))
            p.run(0x08AB24)
            self.assertEqual((8, 8, PLAYER, 6), (p.m, p.ix, p.d, p.db))
            self.assertEqual((2, 0, 255), bounds(p))
            self.assertEqual([(0x2126, 0), (0x2127, 255)], edges(p))

    def test_register_order_gates_and_final_motion(self):
        p = self.probe(PLAYER)
        p.put(PLAYER + 5, 1000, 2)
        p.put(PLAYER + 8, 200, 2)
        p.run(0x08AAB1, limit=3000)
        moved = 0

        def step(expected, writes=()):
            nonlocal moved
            p.run(0x08AAB1)
            moved += 1
            self.assertEqual(expected, bounds(p))
            self.assertEqual(list(writes), edges(p))
            self.assertEqual((1000-moved, 200), world(p)[:2])
            self.assertEqual(2 - moved % 2, p.byte(PLAYER + 0x8B))
            self.assertIn(0xD9AF, p.trace)

        for t in range(1, 130):
            right = 255 - min(31, max(0, t-96))
            writes = [(0x2127, right)] if 97 <= t <= 127 else []
            if t <= 128:
                writes.append((0x2126, t))
            step((4 if t == 129 else 2, min(128, t), right), writes)
        for _ in range(2):
            step((4, 128, 224))
        self.assertEqual(192, p.word(0x1E84))
        p.put(0x1F50, 0x80)
        step((6, 128, 224))
        self.assertEqual(96, p.word(0x1E84))
        p.put(0x1F50, 0)
        for t in range(1, 97):
            step((8 if t == 96 else 6, 128-t, 224-t), [(0x2127, 224-t), (0x2126, 128-t)])
        for status in (1, 2, 3):
            p.put(0x60, status)
            step((8, 32, 128))
        p.put(0x60, 0)
        step((10, 32, 128))
        for t in range(1, 50):
            step((12 if t == 49 else 10, 32+t, 128-t), [(0x2126, 32+t), (0x2127, 128-t)])
            self.assertEqual(128 if t == 49 else 0, p.byte(0x1F36))
        self.assertLess(p.trace.index(0x08ABE4), p.trace.index(0xD9AF))
        # Calling the leaf directly once more tests the local idle path.
        p.run(0x08AAB1)
        self.assertEqual(0x08ABEA, p.pc)
        self.assertEqual((1000-moved, 200), world(p)[:2])
        self.assertEqual([], edges(p))

    def test_exact_compares_and_vertical_phase(self):
        p = self.probe(PLAYER)
        p.put(PLAYER + 3, 2)
        p.put(PLAYER + 8, 200, 2)
        p.put(PLAYER + 0x1C, 0x0100, 2)
        p.put(PLAYER + 0x8B, 2)
        p.put(LEFT, 129)
        p.put(RIGHT, 223)
        p.run(0x08AAB1)
        self.assertEqual((2, 130, 222), bounds(p))
        self.assertEqual(199, p.word(PLAYER + 8))
        p.put(PLAYER + 3, 6)
        p.put(LEFT, 32)
        p.put(RIGHT, 0)
        p.run(0x08AAB1)
        self.assertEqual((6, 31, 255), bounds(p))
        self.assertEqual((200, 0xFF00), (p.word(PLAYER + 8), p.word(PLAYER + 0x1C)))

    def test_slow_worker_and_selected_object_passes(self):
        for mode, visible, total in (("start", 3000, 4594), ("advance", 3000, 5033), ("page", 4272, 8049)):
            gates, duration = worker(self.image, mode)
            self.assertEqual(([(1, 0xE9A1, 0), (visible, 0xE9A1, 1)], total), (gates, duration))
        # Pair the last (no buttons) worker with one player call per wait.
        # The $30 task is before $60 in the slot scan. A write after N waits
        # first reaches the player on movement N+1. Inject just those gates.
        p = resident(self.image)
        scene(p)
        scene(p)
        p.put(0x60, 2)
        samples = {}
        for movement in range(1, duration + 51):
            if movement == gates[1][0] + 1:
                p.put(0x1F50, 1)
            if movement == duration + 1:
                p.put(0x60, 0)
                p.put(0x1F50, 0)
            # Execute the full passes around child admission, object wrap,
            # camera clamp and exit. Recenter on entry to each sampled group.
            if movement in (4112, 5137, 7943):
                p.put(0x1E5D, max(0, p.word(PLAYER + 5) - p.word(0x1E84)), 2)
            if 4112 <= movement <= 4114 or 5137 <= movement <= 5139 or movement >= 7943:
                scene(p)
            else:
                p.d = PLAYER
                p.run(0x08AAB1)
                if 4114 < movement < 5137:
                    p.d = 0x1838
                    p.run(0x2AF4B0)
                p.d = 0
            if movement in (4112, 4113, 4114, 4272, 4273, 4369, 5137, 5138, 5139, 7944, 7945, 8049, 8050, 8098, 8099):
                samples[movement] = (p.word(PLAYER + 5), bounds(p), p.byte(0x1838), p.byte(0x1839),
                                     p.word(0x183D), p.byte(0x1878), p.word(0x187D))
            if movement == 4113:
                self.assertEqual(0x1838, p.word(0x1878 + 12))
                self.assertEqual((0x44, 1, 4), tuple(p.byte(0x1878 + i) for i in (10, 11, 2)))
                self.assertEqual(2, p.trace.count(0x2AF40D))
            if movement == 7945:
                self.assertIn(0xE0CC, p.trace)
        self.assertEqual((3840, 3839, 3838), tuple(samples[t][0] for t in (4112, 4113, 4114)))
        self.assertEqual([(1, 2, 4096, 0, 0), (1, 2, 4096, 1, 4096), (1, 2, 4092, 1, 4092),
                          (1, 2, 0, 1, 0), (1, 4, 65532, 1, 65532), (0, 0, 65532, 1, 65532)],
                         [samples[t][2:] for t in (4112, 4113, 4114, 5137, 5138, 5139)])
        self.assertEqual([(4, 128, 224), (6, 128, 224), (8, 32, 128), (8, 32, 128),
                          (10, 32, 128), (10, 80, 80), (12, 81, 79)],
                         [samples[t][1] for t in (4272, 4273, 4369, 8049, 8050, 8098, 8099)])
        self.assertEqual([8, 8, 8], [samples[t][0] for t in (7944, 7945, 8099)])
        self.assertEqual((8, 1174, 0, 1040), world(p))
        self.assertEqual(0x80, p.byte(0x1F36))
        self.assertIn(0xD25A, p.trace)
        scene(p)
        self.assertEqual((4, 0, 0, 0), tuple(p.byte(a) for a in (0xD3, 0xD4, 0xD5, 0xB4)))
        self.assertFalse(set((0xCE73, 0xD25A, 0x08ABEA)).intersection(p.trace))
