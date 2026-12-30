"""X2 USA Chop Register palette and opening controls probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_placements as placements
from native_probe import C, N, V, Z, Probe
from test_x2_water import launch, ports


SLOT = 0x0D18
PALETTE = (0x7D08, 0x23E8, 0x7D08)
LIMITS = (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)
OLD = (0x0D00, 0x0F80, 0x0101, 0x0155)


def visit(p):
    """Type 3 dispatch through the opening, with contact and projection calls recorded only."""
    external = []
    p.run(0xD211, hooks={0x298649: lambda c: external.append(0x298649),
                        0x298534: lambda c: external.append(0x298534)})
    return external


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank29Chop(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

        cls.event = placements.decode_directory(cls.image, placements.DIRECTORIES["X2"])[5][2][47]

    def probe(self, x=3616, variant=0):
        p = Probe(self.image, db=6, d=SLOT)
        launch(p, SLOT, self.event)
        p.put(0x1FAD, 5)
        p.put(0x1FAE, variant)
        p.put(0x09DD, x, 2)
        p.put(0x09E0, 440, 2)
        p.put(0x09FF, 16)
        for address, value in zip(LIMITS, OLD):
            p.put(address, value, 2)
        for i in range(10):
            p.put(0x0300 + i, 0x60 + i)
        return p

    def test_room_entry_and_redirect_controls(self):
        e = self.event
        self.assertEqual((e.address, e.kind, e.selector, e.parameter, e.x, e.y),
                         (0x29E704, 3, 8, 0, 3704, 392))
        for x, variant in ((0, 0), (3615, 0), (3616, 0), (3617, 3), (65535, 5), (3616, 4)):
            with self.subTest(x=x, variant=variant):
                p = self.probe(x, variant)
                previous = span(p, 0x300, 10)
                self.assertEqual(visit(p), [] if variant == 4 else [0x298649])
                self.assertEqual(p.byte(SLOT + 10), 0x68 if variant == 4 else 8)
                active = variant != 4 and x >= 3616
                self.assertEqual(0x298083 in p.trace, active)
                self.assertEqual((p.byte(SLOT + 2), p.byte(0xA1), p.byte(0xA4)),
                                 (2, 1, 8) if active else (0, 0, 0))
                self.assertEqual(tuple(p.word(a) for a in LIMITS),
                                 (3584, 3584, 280, 280) if active else OLD)
                if active:
                    self.assertEqual(tuple(p.word(a) for a in (0x88E, 0x890, 0x892)), (OLD[1], OLD[3], OLD[2]))
                    self.assertEqual((p.byte(SLOT + 0x27), p.byte(SLOT + 0x26), p.byte(SLOT + 0x0E)), (32, 2, 1))
                else:
                    self.assertEqual(span(p, 0x300, 10), previous)
                    self.assertEqual((p.byte(0xC1), p.word(0xCE)), (0, 0))

    def test_six_byte_window_only_and_transfer_order(self):
        p = self.probe()
        visit(p)
        colors = read(self.image, 0x06C13F, 6)
        self.assertEqual(span(p, 0x300, 10), bytes((0x60, 0x61)) + colors + bytes((0x68, 0x69)))
        self.assertEqual(tuple(p.word(a) for a in (0x302, 0x304, 0x306)), PALETTE)
        selected = [a & 65535 for a, _ in p.writes if (0x300 <= a & 65535 < 0x500)
                    or (a & 65535) in (0xCF, 0xCE, 0xC1, 0xA1, 0xA4)]
        self.assertEqual(selected, [*range(0x302, 0x308), 0xA4, 0xCF, 0xCE, 0xC1, 0xA1])
        self.assertEqual((p.byte(0xC1), p.word(0xCE)), (0x13, 0x0909))
        self.assertEqual((p.word(0x10), p.byte(0xA4)), (0x985B, 8))
        self.assertEqual(span(p, 0x500, 8), bytes.fromhex("80 00 08 00 08 00 D0 7F"))
        self.assertEqual((p.d, p.db, p.m, p.ix), (SLOT, 6, 8, 8))
        p.put(0x302, 0x4321, 2)
        visit(p)
        self.assertNotIn(0x298083, p.trace)
        self.assertEqual((p.word(0x302), p.byte(0xA1), p.word(0x10), p.byte(0xA4)), (0x4321, 1, 0x9863, 16))
        self.assertEqual(span(p, 0x508, 8), bytes.fromhex("80 00 0C 00 08 00 D8 7F"))

    def test_cpu_arms_palette_dma_and_clears_request(self):
        for x, pending, expected in ((3615, 0, False), (3616, 0, True), (3616, 1, True), (3616, 255, False)):
            with self.subTest(x=x, pending=pending):
                p = self.probe(x)
                p.put(0xA1, pending)
                visit(p)
                self.assertEqual(p.byte(0xA1), (pending + int(x >= 3616)) & 255)
                p.d = 0
                p.run(0x801A, stop={0x8047}, limit=4000)
                p.run(0x7E2043, stop={0x7E2158})
                writes = ports(p)
                self.assertEqual((0x2121, 0) in writes, expected)
                if expected:
                    j = writes.index((0x2121, 0))
                    self.assertEqual(writes[j:j+7], [(0x2121, 0), (0x4301, 0x22), (0x4302, 0), (0x4303, 3),
                                                     (0x4305, 0), (0x4306, 2), (0x420B, 1)])
                    self.assertEqual(tuple(p.word(a) for a in (0x302, 0x304, 0x306)), PALETTE)
                self.assertEqual(p.byte(0xA1), 0)

    def test_width_and_status_across_staging_fragment(self):
        for flags in (0, C | N | V | Z):
            p = self.probe()
            p.p |= flags
            p.run(0x298083, stop={0x298099})
            self.assertEqual((p.a, p.p & (N | Z | C | V)), (PALETTE[-1], flags & (C | V)))
            self.assertEqual((p.d, p.db, p.m, p.ix), (SLOT, 6, 8, 8))
            self.assertEqual(p.writes, list(zip(range(0x060302, 0x060308), read(self.image, 0x06C13F, 6))))

    def test_chop_motion_opening_markers(self):
        p = self.probe(3615)
        visit(p)
        p.put(0x09DD, 3616, 2)
        for t in range(1, 129):
            external = visit(p)
            self.assertEqual(external, ([0x298534] if t == 128 else []) + [0x298649])
            self.assertEqual((p.byte(SLOT + 1), p.byte(SLOT + 2), p.byte(SLOT + 0x17)),
                             (0, 2 if t == 1 else 4 if t < 128 else 6, 0 if t == 1 else 128 - t))
            self.assertEqual(p.word(SLOT + 0x3C), 0xFA00 if t == 128 else 0)
            self.assertEqual((p.byte(0x894), p.byte(0xA1)), (0, 1))
            self.assertEqual((p.word(SLOT + 0x37), p.word(SLOT + 0x3A)), (3704, 392))
            self.assertEqual(0x298083 in p.trace, t == 1)
            self.assertEqual(0x008707 in p.trace, t <= 2)

    def test_projection_enables_bg3_over_the_room_until_the_last_death_visit(self):
        p = self.probe()
        visit(p)
        p.put(0x1E5D, 3584, 2)
        p.put(0x1E60, 280, 2)
        for x, expected in ((3704, 0x17), (4000, 0x13), (3800, 0x17)):
            p.d = SLOT
            p.put(SLOT + 5, x, 2)
            p.put(SLOT + 8, 460, 2)
            p.run(0x2985F1)
            self.assertEqual(p.byte(0xC1), expected)
            if expected == 0x17:
                self.assertEqual((p.word(0xBD), p.word(0xBF)), ((3584 - x + 48) & 65535, (280 - 460 + 48) & 65535))
        p.put(SLOT + 1, 4)
        p.put(SLOT + 0x12, 1)
        p.run(0xD211, stop={0x00DB5C})
        self.assertEqual(p.byte(0xC1), 0x13)

    def test_last_explosion_selects_row_one_before_item_allocation(self):
        # The final effect has no random offsets on clock 3. Exercise all
        # rolls at $29:83F5, including a full $1518 item bank.
        for value in range(256):
            for full in (False, True):
                p = self.probe()
                visit(p)
                p.put(0x1E5D, 3584, 2)
                p.put(0x1E60, 280, 2)
                p.put(SLOT + 1, 4)
                p.put(SLOT + 0x12, 1)
                p.put(SLOT + 5, 3661, 2)
                p.put(SLOT + 8, 421, 2)
                p.put(0x09CC, 3)
                p.put(0x151C, 55)
                p.put(0x151F, 199)
                p.put(0x1523, 0xE1)
                if full:
                    for slot in range(0x1518, 0x1818, 48):
                        p.put(slot, 1)
                before = span(p, 0x1518, 0x300)
                draws = []

                def roll(cpu):
                    draws.append(cpu.byte(SLOT + 0x12))
                    cpu.a = (cpu.a & 0xFF00) | value

                p.run(0xD211, stop={0x00DB5C}, hooks={0x08CB42: roll})
                self.assertEqual((p.pc, draws), (0x00DB5C, [0]))
                self.assertLess(p.trace.index(0x2983F5), p.trace.index(0x00DA7D))
                if full:
                    self.assertEqual(span(p, 0x1518, 0x300), before)
                    continue
                item = ((2, 2) if value < 60 else (2, 0) if value < 145 else (1, 1) if value < 195
                        else (1, 0) if value < 240 else (4, 0xE1))
                self.assertEqual((p.byte(0x1518), p.byte(0x1522), p.byte(0x1523)), (1, *item))
                self.assertEqual((p.word(0x151D), p.byte(0x151C), p.word(0x1520), p.byte(0x151F)),
                                 (3661, 55, 421, 199))
                self.assertEqual(span(p, 0x1548, 0x2D0), before[48:])

    def test_final_death_visit_restores_three_limits_without_undoing_colors(self):
        p = self.probe()
        visit(p)
        p.put(0xA1, 0)  # Simulate consumption after opening.
        p.put(0x1E5D, 3584, 2)
        p.put(0x1E60, 280, 2)
        p.put(SLOT + 1, 4)
        p.put(SLOT + 0x12, 2)
        events = []
        hooks = {0x08E10B: lambda c: events.append("effect"), 0x08DFF5: lambda c: events.append(c.a & 255)}
        for remaining in (1, 0):
            p.run(0xD211, stop={0x00DB5C}, hooks=hooks)
            self.assertEqual((p.byte(SLOT + 0x12), p.pc == 0x00DB5C), (remaining, not remaining))
            self.assertEqual(tuple(p.word(a) for a in LIMITS),
                             (3584, 3584, 280, 280) if remaining else (3584, *OLD[1:]))
            self.assertEqual(tuple(p.word(a) for a in (0x302, 0x304, 0x306)), PALETTE)
            self.assertEqual(p.byte(0xA1), 0)
        self.assertEqual(events, ["effect", "effect", 1])
