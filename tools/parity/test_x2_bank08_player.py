"""X2 USA bank 08 player probes."""

import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from native_probe import C, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08Player(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    @staticmethod
    def terrain(p, points):
        # Build only the page, tile and type entries consumed by CB60.
        p.put(0x09C2, 0x7EB000, 3)
        pages = {}
        for x, y, kind in points:
            cell = (x >> 8 & 31) + 32 * (y >> 8 & 31)
            page = pages.setdefault(cell, len(pages) + 1)
            offset = 32 * (y >> 4 & 15) + 2 * (x >> 4 & 15)
            p.put(0x7EE800 + cell, page)
            p.put(0x7E2800 + 512 * page + offset, kind, 2)
            p.put(0x7EB000 + kind, kind)

    def test_ladder_entry_wrappers_clear_phase_and_narrow(self):
        for pc, state in ((0x08BACB, 0x26), (0x08BAD2, 0x28), (0x08BAD9, 0x2A)):
            p = self.probe(0x09D8, m=16, ix=16, a=0xABC0, x=0x3456, y=0x789A, p=C | V | N)
            p.put(p.d + 2, 0xFFFFFF, 3)
            p.run(pc)
            self.assertEqual((p.m, p.ix, p.a, p.x, p.y), (8, 8, 0xAB00 | state, 0x56, 0x9A))
            self.assertEqual(span(p, p.d + 2, 3), bytes([state, 0, 0xFF]))
            self.assertEqual(p.p & (N | V | Z | C), V | C)
            self.assertEqual(p.pc, 0x08C668)

    def test_ladder_point_conditions_and_descent_handoff(self):
        for pc, held, dy, state, rejected in ((0x08971A, 4, 24, 0x28, 0x089730),
                                             (0x08B362, 8, 0, 0x26, 0x08B378)):
            for keys, kind, accepted in ((held, 0x13, True), (held, 0x12, False), (0, 0x13, False)):
                p = self.probe(0x09D8)
                p.put(p.d + 5, 0x1234, 2)
                p.put(p.d + 8, 0x0170, 2)
                p.put(p.d + 2, 0x5502, 2)
                p.put(p.d + 0x37, keys)
                self.terrain(p, [(0x1234, 0x0170 + dy, kind)])
                p.run(pc, stop={rejected})
                self.assertEqual(p.word(p.d + 2), state if accepted else 0x5502)
        p = self.probe(0x09D8)
        p.put(p.d + 8, 0xFFF8, 2)
        p.put(p.d + 0x0F, 0x80)
        p.put(p.d + 2, 0x0128, 2)
        p.run(0x08B2DC, stop={0x08B304})
        self.assertEqual((p.word(p.d + 8), p.word(p.d + 2)), (0x0010, 0x012A))
        self.assertEqual((p.byte(p.d + 0x64), p.byte(p.d + 0x5E)), (1, 0))

    def test_wall_sample_uses_raw_type_and_descriptor(self):
        for side, dx in ((0, -14), (0x40, 14)):
            for kind in (0x3B, 0x3C, 0x3E, 0x3F, 0xFE):
                p = self.probe(0x09D8)
                p.put(p.d + 5, 0x1234, 2)
                p.put(p.d + 8, 0x0178, 2)
                p.put(p.d + 0x20, 0xA153, 2)
                p.put(p.d + 0x4F, side)
                self.terrain(p, [(0x1234 + dx, 0x0180, kind)])
                p.run(0x08C2A6)
                self.assertEqual(span(p, p.d + 0x29, 2), bytes([dx & 255, 8]))
                self.assertEqual((p.a & 255, p.x, p.m, p.ix), (kind, 0x53, 8, 8))
                self.assertEqual((bool(p.p & C), bool(p.p & Z)), (kind >= 0x3C, kind == 0x3C))
                p.run(0x089C41, stop={0x089C48, 0x089C55, 0x089C58})
                self.assertEqual(p.pc, {0x3E: 0x089C48, 0x3F: 0x089C55}.get(kind, 0x089C58))
        p.put(p.d + 0x7E, 0x10)
        p.run(0x08C2A6)
        self.assertNotIn(0x08CB5C, p.trace)
        self.assertEqual((p.a & 255, p.p & (N | Z | C)), (0, N))

    def test_wall_kick_dust_replays_all_existing_geometry_inputs(self):
        path = ROOT / "XSharp.Tests/Fixtures/X2/wall-kick-dust-gap.json"
        rows = json.loads(path.read_text(encoding="utf-8-sig"))["cases"]
        self.assertEqual(len(rows), 24)
        for row in rows:
            p = self.probe(0x09D8)
            p.put(p.d + 0x20, 0xA153, 2)
            p.put(p.d + 4, row["request_x"], 3)
            p.put(p.d + 7, row["request_y"], 3)
            self.terrain(p, row["samples"])
            p.run(0x08D673)
            self.assertEqual((p.p & C, p.byte(p.d + 0x81)), (C, row["probe"]))
            p.run(0x08BA47)
            p.put(p.d + 4, row["player_x"], 3)
            p.put(p.d + 7, row["player_y"], 3)
            p.put(p.d + 0x11, 0xBF)
            p.put(0x181C, 0x45)
            p.put(0x181F, 0x67)
            p.run(0x089AA7, stop={0x089AC4})
            self.assertEqual((p.word(0x1818), p.word(0x1822)), (1, 0x0E10))
            self.assertEqual((p.byte(0x181C), p.byte(0x181F)), (0x45, 0x67))
            self.assertEqual((p.word(0x181D), p.word(0x1820)), (row["effect_x"] >> 8, row["effect_y"] >> 8))
            self.assertEqual(p.byte(0x1829), 0x35 | (0x40 if row["facing_right"] else 0))

    def test_kick_input_latch_precedes_drop_on_full_pool(self):
        p = self.probe(0x09D8)
        p.put(p.d + 0x4F, 0x40)
        p.put(p.d + 0x36, 0x80)
        p.put(p.d + 0x79, 0xFFFF, 2)
        for at in range(0x1818, 0x1D18, 32):
            p.put(at, 1)
        p.run(0x089AA7, stop={0x089AC4})
        self.assertEqual((p.byte(p.d + 0x56), p.word(p.d + 0x79)), (16, 0))
        self.assertEqual(p.byte(p.d + 0x69), 0x40)
        self.assertNotIn(0x08C37B, p.trace)

    def test_player_effect_allocators_distinguish_status_and_exhaustion(self):
        for caller, resume, status, selector in ((0x089AC1, 0x089AC4, 1, 0x0E),
                                                 (0x08A671, 0x08A674, 0xFF, 0x11)):
            p = self.probe(0x09D8)
            p.put(p.d + 0x11, 0xA9)
            p.put(p.d + 0x81, 2)
            p.put(p.d + 5, 5, 2)
            p.put(p.d + 8, 1, 2)
            for at in range(0x1818, 0x1CF8, 32):
                p.put(at, 0x0100, 2)
            p.run(caller, stop={resume})
            self.assertEqual((p.word(0x1CF8), p.word(0x1D02)), (status, 0x10 + 256 * selector))
            self.assertEqual((p.word(0x1CFD), p.word(0x1D00)), (5, 1) if status == 255 else (65527, 65521))
            self.assertEqual(p.byte(0x1D09), 0xA9 if status == 255 else 0xA5)
            p.run(caller, stop={resume})
            self.assertFalse(any(0x1818 <= a & 65535 < 0x1D18 for a, _ in p.writes))
            self.assertEqual((p.a & 255, p.x, p.m, p.ix), (1, 0x18, 8, 8))

    def test_charge_palette_consumes_current_selector_then_toggles(self):
        # Observe the requested programs and execute the actual descriptor
        # copier. The post-update index describes the following request.
        for initial, program in ((0, 0x0136), (4, 0x0138)):
            p = self.probe(0x09D8)
            p.put(p.d + 0x5A, 1)
            p.put(p.d + 0x5B, 1)
            p.put(p.d + 0x82, initial)
            p.put(p.d + 0x33, 0xCC0C, 2)
            p.put(0xA1, 0x7D6A44, 3)
            for elapsed, request in enumerate((program, None, 0x010C, None, program)):
                p.run(0x08BBD4, stop={0x08BBD7})
                written = [a & 65535 for a, _ in p.writes if 0x300 <= a & 65535 < 0x500]
                self.assertEqual((p.d, p.db, p.m, p.ix), (0x09D8, 6, 8, 8))
                self.assertEqual(p.byte(p.d + 0x5A), 2 - elapsed % 2)
                if request is None:
                    self.assertFalse(written)
                    continue
                self.assertEqual(sorted(written), list(range(0x420, 0x440)))
                self.assertIn(0x018011 if request == 0x010C else 0x018000, p.trace)
                self.assertEqual((p.byte(0xA1), p.word(0xA2)), (0, 0x7D01))
                expected = self.probe(0x09D8, m=16, ix=16, x=16, y=request)
                expected.run(0x018011 if request == 0x010C else 0x018000)
                self.assertEqual(span(p, 0x420, 32), span(expected, 0x420, 32))
                self.assertEqual(p.byte(p.d + 0x82), initial if request == 0x010C else initial ^ 2)

    def test_charge_level_setup_leaves_selector_pending_for_four_ticks(self):
        p = self.probe(0x09D8)
        p.put(p.d + 0x57, 19)
        p.put(p.d + 0x37, 0x40)
        p.put(p.d + 0x87, 1)
        p.put(p.d + 0x82, 4)
        p.run(0x08BC26)
        self.assertEqual((p.word(p.d + 0x5A), p.byte(p.d + 0x82)), (0x0404, 0))
        for step in range(4):
            p.run(0x08BE18)
            self.assertEqual(0x018000 in p.trace, step == 3)
            self.assertEqual(p.byte(p.d + 0x82), 2 if step == 3 else 0)
        p.put(p.d + 0x5A, 0)
        p.run(0x08BE18)
        self.assertEqual(p.byte(p.d + 0x5A), 255)
        p.put(p.d + 0x5B, 0)
        p.run(0x08BE18)
        self.assertEqual(p.byte(p.d + 0x5A), 255)

    def test_stored_arm_notification_uses_original_gate_and_counter(self):
        for level, first, second, events in ((1, 0, 2, [0, 16, 32]), (1, 2, 2, []),
                                             (1, 0, 0, []), (2, 0, 2, [])):
            p = self.probe(0x09D8)
            p.put(p.d + 0x5B, level)
            p.put(p.d + 0x8E, first)
            p.put(p.d + 0x8F, second)
            active = []
            for frame in range(48):
                p.put(0x09CC, frame)
                p.run(0x08BE18, hooks={0x008549: lambda c: active.append((c.byte(0x09CC), c.a & 255))})
            self.assertEqual(active, [(f, 7) for f in events])

    def test_quarter_health_threshold_only_restarts_specific_recovered_actions(self):
        for capacity in (16, 17, 18, 19, 32):
            threshold = capacity // 4
            for state, inhibit, reset in ((0, 1, True), (0x18, 0, True), (0x18, 1, False), (2, 0, False)):
                p = self.probe(0x09D8)
                p.put(0x1FD1, capacity)
                p.put(p.d + 0x6A, inhibit)
                p.put(p.d + 2, 0x5500 | state, 2)
                for hp in (threshold - 1, threshold, threshold + 1):
                    p.put(p.d + 0x27, hp)
                    p.run(0x08960E, stop={0x089611})
                    self.assertEqual(p.byte(p.d + 0x73), 30 if hp <= threshold else 0)
                    self.assertEqual(p.byte(p.d + 3), 0 if hp > threshold and reset else 0x55)
                p.put(p.d + 3, 0xEE)
                p.run(0x08BFAD)
                self.assertEqual(p.byte(p.d + 3), 0xEE)

    def test_waterline_gravity_uses_unsigned_word_and_equality_retains_prior_value(self):
        for surface, y, gravity, result in (
            (0, 0x180, 0xA6, 0xA6), (0x180, 0x17F, 0xA6, 64),
            (0x180, 0x180, 32, 32), (0x180, 0x180, 64, 64),
            (0x180, 0x181, 0xA6, 32), (0xFFFF, 0x0001, 0xA6, 64),
        ):
            p = self.probe(0x09D8)
            p.put(0x1F40, surface, 2)
            p.put(p.d + 8, y, 2)
            p.put(p.d + 0x1E, 0xDE00 | gravity, 2)
            p.run(0x089445, stop={0x089448})
            self.assertEqual(p.word(p.d + 0x1E), 0xDE00 | result)
            modified = any(a == p.d + 0x1E for a, _ in p.writes)
            self.assertEqual(modified, surface != 0 and surface != y)
            self.assertEqual((p.x, p.m, p.ix), (32 if modified and y > surface else 64, 8, 8))

    def test_death_palette_one_pass_lifts_each_channel_and_clears_bit_15(self):
        p = self.probe(0x09D8)
        p.put(0xA1, 0xCCFF, 2)
        source = [((i & 1) << 15) | ((i * 7 & 31) << 10) | ((i * 13 & 31) << 5) | (i & 31)
                  for i in range(256)]
        for i, value in enumerate(source):
            p.put(0x300 + 2 * i, value, 2)
        p.put(p.d + 0x4F, 1)
        p.run(0x08A6F7, stop={0x08A702}, limit=8000)
        expected = [sum(min(31, 1 + (v >> bit & 31)) << bit for bit in (0, 5, 10)) for v in source]
        self.assertEqual([p.word(0x300 + 2 * i) for i in range(256)], expected)
        self.assertEqual((p.word(0xA1), p.x, p.m, p.ix, p.p & (N | Z)), (0xCC00, 0xFE, 8, 8, Z))
        self.assertEqual(p.byte(p.d + 0x4F), 3)
        writes = [a & 65535 for a, _ in p.writes if 0x300 <= a & 65535 < 0x500]
        self.assertEqual(writes, [0x300 + i + j for i in range(510, -1, -2) for j in (0, 1)])
        for remaining in (2, 1):
            p.run(0x08A6F7, stop={0x08A702})
            self.assertEqual(p.byte(p.d + 0x4F), remaining)
            self.assertNotIn(0x08C253, p.trace)

    def test_strike_chain_injects_one_pressed_bit_without_altering_held_state(self):
        for weapon, shots, owner in ((10, 1, 1), (12, 0, 1), (12, 1, 0), (12, 2, 0x80)):
            for pressed in (0, 0x95, 0x40):
                p = self.probe(0x09D8)
                p.put(p.d + 0x33, weapon)
                p.put(p.d + 0x35, shots)
                p.put(0x1F35, owner)
                p.put(p.d + 0x37, 0x12)
                p.put(p.d + 0x3B, pressed)
                p.run(0x089470, stop={0x089473})
                active = weapon == 12 and shots and owner
                self.assertEqual(p.byte(p.d + 0x3B), pressed | (64 if active else 0))
                self.assertEqual(p.byte(p.d + 0x37), 0x12)
                if active:
                    self.assertEqual(bool(p.p & Z), not (pressed & 64))

    def command_context(self, state=0):
        p = self.probe(0x09D8)
        p.put(p.d + 2, 0x5500 | state, 2)
        p.put(p.d + 0x27, 32)
        p.put(p.d + 0x7E, 0x40)
        p.put(0x1FB1, 0x80)
        return p

    def test_shoryuken_exact_directions_and_expiry_update(self):
        for facing, forward in ((0, 2), (64, 1)):
            p = self.command_context()
            p.put(p.d + 0x69, facing)
            for direction in range(16):
                p.put(p.d + 0x7F, 0, 2)
                p.put(p.d + 0x37, 0x80 | direction)
                p.run(0x0895FF, stop={0x089602})
                self.assertEqual(p.word(p.d + 0x7F), 0x1402 if direction == forward else 0)
            p.put(p.d + 0x7F, 0x1402, 2)
            for direction, phase in ((4, 4), (4 | forward, 6)):
                p.put(p.d + 0x37, 0x0F)
                for _ in range(19):
                    p.run(0x08C52E)
                self.assertEqual(p.word(p.d + 0x7F), 0x0100 | (phase - 2))
                p.put(p.d + 0x37, direction)
                p.run(0x08C52E)
                self.assertEqual(p.word(p.d + 0x7F), 0x1400 | phase)
            p.put(p.d + 0x37, 0)
            for _ in range(19):
                p.run(0x08C52E)
            p.put(p.d + 0x39, 0x40)
            p.run(0x08C52E)
            self.assertEqual((p.word(p.d + 2), p.word(p.d + 0x7F)), (0x0042, 0))
            self.assertEqual(p.byte(p.d + 0x7E), 0x41)

    def test_shoryuken_direction_can_change_and_attack_can_be_press_or_release(self):
        for previous, held, pressed, accepted in (
            (0, 0, 0, False), (64, 64, 0, False), (64, 0, 0, True), (0, 64, 64, True)
        ):
            p = self.command_context()
            p.put(p.d + 0x69, 64)
            for direction in (1, 4, 6):
                if direction == 6:
                    p.put(p.d + 0x69, 0)
                p.put(p.d + 0x37, direction)
                p.run(0x08C52E)
            self.assertEqual(p.word(p.d + 0x7F), 0x1406)
            p.put(p.d + 0x39, previous)
            p.put(p.d + 0x37, held)
            p.put(p.d + 0x3B, pressed)
            p.run(0x08C52E)
            self.assertEqual(p.word(p.d + 2), 0x0042 if accepted else 0x5500)
            self.assertEqual(p.word(p.d + 0x7F), 0x1300 if accepted else 0x1306)

    def test_shoryuken_gate_exact_actions_and_inhibits(self):
        for state in range(0, 0x60, 2):
            p = self.command_context(state)
            p.put(p.d + 0x7F, 0x0206, 2)
            p.put(p.d + 0x3B, 64)
            p.run(0x08C52E)
            accepted = state in (0, 2, 4, 10, 20)
            self.assertEqual(p.word(p.d + 2), 0x0042 if accepted else 0x5500 | state)
            self.assertEqual(p.word(p.d + 0x7F), 0x0100 if accepted else 0x0106)
        for offset, value in ((0x8D, 1), (0x7D, 1), (0x33, 12), (0x27, 31), (0x27, 33), (None, 127)):
            p = self.command_context()
            p.put(p.d + 0x7F, 0x0106, 2)
            p.put(p.d + 0x3B, 64)
            p.put(0x1FB1 if offset is None else p.d + offset, value)
            p.run(0x08C52E)
            self.assertEqual((p.word(p.d + 2), p.word(p.d + 0x7F)), (0x5500, 0))


    def test_death_palette_clock_is_independent_of_particle_capacity(self):
        p = self.probe(0x09D8)
        p.put(p.d + 3, 4)
        for at in range(0x1818, 0x1D18, 32):
            p.put(at, 0x0100, 2)
        p.run(0x08A6B7, hooks={0x008707: lambda _: None})
        self.assertEqual((p.byte(p.d + 0x4F), p.byte(p.d + 0x8B)), (60, 160))
        palette, denied = [], []
        for step in range(1, 161):
            p.run(0x08A632, limit=8500)
            if 0x08C253 in p.trace:
                palette.append(step)
            if 0x00DA97 in p.trace:
                denied.append(step)
            if step in (59, 60, 149, 150, 160):
                value = {59: 0, 60: 0x421, 149: 0x7BDE, 150: 0x7FFF, 160: 0x7FFF}[step]
                self.assertEqual((p.word(0x300), p.word(0x4FE)), (value, value))
        self.assertEqual(palette, list(range(60, 160, 3)))
        self.assertEqual(denied, [1, 33, 65, 97, 129])
        self.assertEqual((p.byte(p.d + 3), p.byte(0x1F1C), p.byte(0xA1)), (6, 1, 34))


if __name__ == "__main__":
    unittest.main()
