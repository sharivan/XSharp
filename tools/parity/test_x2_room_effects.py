"""X2 USA Giga Crush and defeat room control probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_placements as placements
from native_probe import C, M, N, X, Z, Probe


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

    def test_dc1e_asymmetric_edges_preserve_fractions_and_vertical_priority(self):
        d = VIRUS
        for x in (0, 0x0E1F, 0x0E20, 0x0E21, 0x0EDF, 0x0EE0, 0xFFFF):
            for y in (0, 0x0D1F, 0x0D20, 0x0D21, 0x0D8F, 0x0D90, 0xFFFF):
                p = self.probe(d, y=0x47)
                p.put(d + 4, x * 256 + 0x35, 3)
                p.put(d + 7, y * 256 + 0x8B, 3)
                p.run(0x2ADC1E)
                new_x = 0x0E21 if x < 0x0E20 else min(x, 0x0EDF)
                new_y = 0x0D21 if y < 0x0D20 else min(y, 0x0D8F)
                code = 2 if new_y != y else int(new_x != x)
                self.assertEqual((p.word(d + 5), p.word(d + 8), p.byte(d + 4), p.byte(d + 7)),
                                 (new_x, new_y, 0x35, 0x8B))
                self.assertEqual((p.a & 255, p.x, p.y, p.m, p.ix), (code, code, 0x47, 8, 8))
                self.assertEqual(p.p & (C | N | Z), (C if y >= 0x0D90 else 0) | (0 if code else Z))
                self.assertEqual((0x2ADC36 in p.trace, 0x2ADC4E in p.trace), (new_x != x, new_y != y))

    def test_d25e_move_time_and_bounds_have_different_countdown_effects(self):
        d = VIRUS
        for fixed_read in (0, 1, 2, 0x1234):
            for dx, dy in ((0, 0), (-1, 0), (0, 256), (-1, 256)):
                p = self.probe()
                p.run(0x00CE41, limit=1400)
                p.d = d
                p.put(0x7F5E, 0)
                p.put(0x7F80, fixed_read, 2)  # constant device readback for commands $15 and $05
                p.put(0x7F86, dx, 3)
                p.put(0x7F89, dy, 3)
                p.put(0x0884, 0x5678, 2)
                p.put(0x0886, 0x89AB, 2)
                p.put(d + 2, 0x0204, 2)
                p.put(d + 5, 0x0E20, 2)
                p.put(d + 8, 0x0D8F, 2)
                p.put(d + 20, 0x0134, 2)
                p.run(0x2AD25E)
                timer = max(1, fixed_read & 255)
                self.assertEqual((p.word(d + 2), p.byte(d + 57)), (0x0404, timer))
                self.assertEqual([b for addr, b in p.writes if addr == 0x7F4F], [0x15, 0x05])
                self.assertEqual([b for addr, b in p.writes if 0x067F80 <= addr < 0x067F86],
                                 [0x78, 0x56, 0xAB, 0x89, 0, 0, fixed_read & 255, fixed_read >> 8, 0, 3, 0, 0])
                p.run(0x2AD25E)
                hit = dx != 0 or dy != 0
                self.assertEqual([b for addr, b in p.writes if addr == 0x7F4F], [0x10])
                self.assertEqual([b for addr, b in p.writes if 0x067F80 <= addr < 0x067F86],
                                 [0x34, 1, 0, 3])
                self.assertEqual((p.byte(d + 4), p.word(d + 5), p.word(d + 8)),
                                 (dx & 255, 0x0E21 if dx else 0x0E20, 0x0D8F))
                self.assertEqual((p.word(d + 2), p.byte(d + 57)),
                                 (8 if hit or timer == 1 else 0x0404, timer if hit else timer - 1))
                self.assertLess(p.trace.index(0x7E2683), p.trace.index(0x2ADC1E))

    def defeated_virus(self):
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
        return p

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CX4"), "Requires the CX4 data ROM")
    def test_sigma_virus_centered_head_and_jaw_through_the_last_visible_frame(self):
        # Match X2SigmaVirusControlTests. This checks the actual commands and
        # the output of the device program, independently of display timing.
        from hashlib import sha256
        import native_cx4_segments as seg

        p = self.defeated_virus()
        firmware = seg.data_rom(os.environ["XSHARP_TEST_CX4"])
        source, = [s for s in seg.code.inputs.SOURCES["X2"] if s.producer == 0x2AD939]
        commands = seg.host("X2", self.image, source)
        self.assertEqual(list(source.headers), [4, 8])
        poses, planes = sha256(), sha256()
        cache = {}
        for visit in range(1, 997):
            virus_visit(p, visit)
            if visit < 435:
                continue
            visible = 495 <= visit < 996
            self.assertEqual(p.byte(0xC1), 0x17 if visible else 0x13)
            if not visible:
                continue
            self.assertEqual((p.word(VIRUS + 5), p.word(VIRUS + 8)), (3712, 3456))
            self.assertEqual([p.word(i) for i in (0x302, 0x304, 0x306)], [0x0417, 0x6888, 0x0411])
            packet = bytes(p.byte(0x1E28 + i) for i in range(16))
            self.assertEqual((packet[0], packet[7], packet[8], packet[15]), (4, min(114, visit - 494), 8, 31))
            self.assertEqual(packet[2:7], packet[10:15])
            self.assertEqual(packet[5:7], bytes([0, 16]))
            poses.update(bytes(packet[i] for i in (1, 2, 3, 4, 7, 9, 15)))
            if packet not in cache:
                device = seg.SegmentProbe(self.image, firmware)
                for offset, writes in zip((0, 8), commands):
                    row = packet[offset:offset + 8]
                    regs = list(writes)
                    self.assertEqual(regs[4][0], 0x6295)
                    regs[4] = (0x6295, row[7])
                    angles = int.from_bytes(row[1:4], "little")
                    seg.exercise(device, regs, transform=(angles, row[4] << 8))
                cache[packet] = bytes(device.data[0x300:])
            planes.update(cache[packet])
        self.assertEqual(len(cache), 384)
        self.assertEqual(poses.hexdigest(), "5f1e6a28ee199ab62d12b0534db6fcd02ba1326303f5782fe478f2e332af87b3")
        self.assertEqual(planes.hexdigest(), "4793fa79154201d3446298d15929081b40f246beed3a641d73820bc00ef1b57c")

    def test_sigma_virus_defeat_retains_ff_to_the_status_four_handoff(self):
        p = self.defeated_virus()
        d = VIRUS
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
