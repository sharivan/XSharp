"""X2 USA Giga Crush and defeat room control probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_placements as placements
from native_probe import M, X, Probe


NEO = 0x0D18
VIRUS = 0x0D58


def replacement(image, loading=False, full=False):
    events = placements.decode_directory(image, placements.DIRECTORIES["X2"])[5][2]
    source = events[50]
    if (source.address, source.kind, source.selector, source.parameter) != (0x29E71A, 3, 0x67, 0):
        raise AssertionError("Expected the stage-five Neo Sigma placement")
    p = Probe(image, db=6)
    p.run(0x00CE41, limit=1400)
    p.put(0x7F5E, 0)
    for a in range(0x7F80, 0x7F92):
        p.put(a, 0)
    p.d = NEO
    p.put(NEO, 1)
    p.put(NEO + 10, source.selector)
    p.put(NEO + 1, 6)
    p.put(NEO + 2, 1)
    for a, value in ((0x1FAD, 5), (0x1FAE, 4), (0x0A03, 4), (0x09DB, 8), (0x09FF, 8)):
        p.put(a, value)
    for a, value in ((0x1E5D, 0x0E00), (0x1E60, 0x0D00), (0x09DD, 0x0E80), (0x09E0, 0x0D80)):
        p.put(a, value, 2)
    p.put(0x40, int(loading))
    if full:
        for slot in range(VIRUS, 0x10D8, 64):
            p.put(slot, 1)
    p.run(0x00D211)
    return p


def virus_visit(p, tick):
    """One scheduled enemy dispatch. Device reads are fixed, with zero displacement."""
    p.d = VIRUS
    p.p |= M | X
    p.put(0x09CC, tick)
    p.put(0x09CB, tick)
    for a in (0x09D3, 0xA4, 0x1F69, 0xE9, 0xEA):
        p.put(a, 0)
    # Omit the external audio request and, after the first pair, repeated particles.
    hooks = {0x008457: lambda cpu: None}
    if p.byte(0x08A5):
        hooks[0x08E10B] = lambda cpu: None
    p.run(0x00D211, limit=6500, hooks=hooks)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2RoomEffects(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_neo_sigma_load_and_capacity_gates(self):
        for loading, full in ((True, False), (False, True), (False, False)):
            p = replacement(self.image, loading, full)
            self.assertEqual((p.byte(NEO), p.byte(VIRUS + 10), p.byte(0x1F72)),
                             (int(loading), 0 if loading or full else 0x5E, 0))
            self.assertEqual(0x00DAE5 in p.trace, not loading)
            self.assertIn(0x2AE57B, p.trace)

    def test_rotation_boundaries_with_zero_device_displacement(self):
        for index in range(4):
            for x, y, flip in ((0x0E80, 0x0D80, 0), (0x0E1F, 0x0D80, 1),
                               (0x0EE0, 0x0D80, 1), (0x0E80, 0x0D1F, 3),
                               (0x0E80, 0x0D90, 3), (0x0EE0, 0x0D90, 3)):
                p = self.probe()
                p.run(0x00CE41, limit=1400)
                p.put(0x7F5E, 0)
                for a in range(0x7F86, 0x7F8C):
                    p.put(a, 0)
                p.d = VIRUS
                p.put(VIRUS + 5, x, 2)
                p.put(VIRUS + 8, y, 2)
                p.put(VIRUS + 19, index)
                p.put(0x089F, 0x05FC, 2)
                p.run(0x2AD766, stop={0x2AD7A4})
                self.assertEqual((p.byte(VIRUS + 19), p.word(0x089F)), (index ^ flip, 0x0600))
                self.assertIn(0x7E2683, p.trace)
                self.assertEqual([v for a, v in p.writes if a in (0x067F80, 0x067F81)],
                                 [64 + 128 * (index & 1), index // 2])

    def test_sigma_virus_defeat_retains_ff_to_the_status_four_handoff(self):
        p = replacement(self.image)
        d = VIRUS
        self.assertEqual((p.byte(d), p.word(d + 5), p.word(d + 8)), (1, 0x0E80, 0x0D80))
        for visit in range(1, 428):
            virus_visit(p, visit)
            self.assertEqual(p.byte(0x1F72), int(visit >= 3))
            self.assertEqual(0x2AD124 in p.trace, visit == 3)
        self.assertEqual((p.byte(d + 1), p.byte(d + 2), p.byte(0x0895), p.byte(d + 39)), (2, 2, 0, 64))
        # Freeze the action at the first vulnerable update. Use real weapon and
        # receiver code, with no separate player body descriptor in this fixture.
        p.put(0x10D8, 1)
        p.put(0x10E2, 4)
        p.put(0x09DA, 0x42)
        for tick in range(17):
            p.put(0x09CC, tick)
            p.d = 0x10D8
            p.run(0x018C34)
            p.d = d
            p.run(0x2AD1D6)
            self.assertEqual(p.byte(0x1F72), 1 if tick < 16 else 255)
            self.assertEqual(0x2ADCB4 in p.trace, tick == 16)
        self.assertEqual((p.byte(d + 39), p.word(d + 1), p.byte(0x1F1D)), (128, 4, 1))
        first = {}
        for visit in range(1, 1239):
            virus_visit(p, visit)
            self.assertEqual(p.byte(0x1F72), 255)
            first.setdefault(p.byte(d + 2), visit)
            if visit == 996:
                self.assertEqual((p.byte(0x08A4), p.byte(0x08A5), p.trace.count(0x08E10B)), (1, 1, 2))
        self.assertEqual(first, {
            2: 1, 4: 121, 6: 122, 8: 123, 10: 435, 12: 495, 14: 608, 16: 621, 18: 634,
            20: 816, 22: 829, 24: 860, 26: 996, 28: 1236, 30: 1237,
        })
        self.assertEqual((p.byte(0x1F3F), p.word(0x50)), (128, 0))
        self.assertIn(0x2AD8B5, p.trace)
        # Enter the existing dialogue close test with exactly one extent still
        # changing. This models completion, not the time the reader took.
        slots = [s for s in range(0x1818, 0x1D18, 32) if p.byte(s) and p.byte(s + 10) == 0x2A]
        self.assertEqual(len(slots), 1)
        p.d = slots[0]
        self.assertEqual(p.byte(p.d + 6), 0x36)
        p.put(p.d + 26, 40, 2)
        p.run(0x02E642)
        self.assertEqual((p.byte(0x1F3F), p.byte(0x1F72)), (0, 255))
        virus_visit(p, 1239)
        self.assertEqual((p.byte(d + 2), p.word(0x50), p.word(0x52)), (32, 0x0101, 0x93A8))
        p.d = 0
        p.put(0xA0, 32)
        elapsed = 0
        history = []

        def wait(cpu):
            nonlocal elapsed
            self.assertEqual(cpu.byte(0x1F72), 255)
            state = cpu.byte(0x58)
            if not history or history[-1][1] != state:
                history.append((elapsed, state))
            elapsed += cpu.a & 255

        # All component and range walks run natively. Only accumulate waits.
        p.run(p.word(0x52), stop={0x008118}, hooks={0x00816B: wait}, limit=720000)
        self.assertEqual(history, [(0, 0), (62, 1), (154, 2)])
        self.assertEqual([v for a, v in p.writes if a == 0x060058], [0, 1, 2, 3, 4])
        self.assertEqual((elapsed, p.byte(0x50), p.byte(0x58), p.byte(0x1F72)), (246, 0, 4, 255))
        self.assertLess(p.trace.index(0x00945D), p.trace.index(0x00948C))
        self.assertNotIn(0x009467, p.trace)
        self.assertNotIn(0x00949C, p.trace)
        self.assertEqual((p.word(0x300), p.word(0x480)), (0x7FFF, 0))
        for i in range(64):
            virus_visit(p, 1240 + i)
            self.assertEqual((p.byte(0x1F72), p.byte(0x1F1D), p.byte(0x1F4F)), (255, 1, 127))
            self.assertEqual((p.byte(d + 57), p.byte(d + 2), p.byte(0x1F36), p.byte(0x1FAE)),
                             (63 - i, 34, 0, 4) if i < 63 else (0, 36, 1, 5))


if __name__ == "__main__":
    unittest.main()
