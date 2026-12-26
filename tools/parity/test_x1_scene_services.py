"""X1 USA scene controllers in isolated 65C816 contexts.

These counts are visits to the named CPU code. No PPU, scheduler, audio or
player simulation is involved. The hooks isolate those call boundaries.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, N, V, X, Z, Probe


SCENE = 0x1E48
FIRST = 0x1428
MOVER = 0x0E68
FOLLOW = 0x0EA8
FIXED = 0x0EE8
SMALL = range(0x1928, 0x1D08, 32)


def ignore(cpu):
    """Stub for a call whose effects are outside the current case."""


def values(cpu, at, size):
    return tuple(cpu.byte(at + n) for n in range(size))


def descriptor(cpu, offset):
    at = 0x500 + offset
    return (cpu.byte(at), cpu.word(at + 1), cpu.word(at + 3),
            cpu.word(at + 5) | cpu.byte(at + 7) << 16)


def draw(state):
    high = 3 * state >> 8 & 255
    return high << 8 | ((state + high) & 255)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class X1SceneServices(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, **registers):
        return Probe(self.rom, db=0x86, **registers)

    def test_a1ca_enclosing_setup_and_first_display_pass(self):
        cpu = self.probe()
        staged = []
        for base in (SCENE, FIRST, MOVER, FOLLOW, FIXED, *SMALL):
            cpu.put(base, 0xFFFF, 2)
        hooks = {0x80B301: lambda q: staged.append(q.y), 0x808100: ignore, 0x80D585: ignore}
        cpu.run(0x80A03E, hooks=hooks, stop=(0x80A064,), limit=24000)
        self.assertEqual(staged, [0x6A, 0x6C, 0x6E, 0x70])
        order = (0x80A1CA, 0x80A258, 0x80A2CD, 0x80A371, 0x80A441, 0x80A061)
        self.assertEqual(tuple(pc for pc in cpu.trace if pc in order), order)
        self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix), (0, 0x86, 8, 8))
        self.assertEqual((cpu.word(SCENE), cpu.word(SCENE + 0x10)), (0x0201, 720))
        self.assertEqual((cpu.word(MOVER + 12), cpu.word(FOLLOW + 5)), (720, 112))
        self.assertEqual(values(cpu, 0xE8, 3), (0, 1, 1))
        self.assertEqual((cpu.word(0x9A0), cpu.word(0x9E0)), (FIXED, MOVER))

    def test_a1ca_ten_moves_then_thirty_waits_then_sixty_four_clock_samples(self):
        cpu = self.probe(d=0xFFFF)
        cpu.run(0x80A1CA)
        self.assertEqual((cpu.d, cpu.m, cpu.ix, cpu.byte(FIRST + 1)), (FIRST, 8, 8, 2))
        self.assertEqual((cpu.word(FIRST + 5), cpu.word(FIRST + 8), cpu.word(FIRST + 0x1C)),
                         (160, 0, 0xF800))
        self.assertEqual((cpu.word(FIRST + 0x14), cpu.word(FIRST + 0x31)), (0xA345, 0xA597))
        self.assertEqual((cpu.byte(0xA3), cpu.byte(0xE8), cpu.word(0xB72)), (16, 0, 0x0E))
        self.assertEqual(descriptor(cpu, 0), (0x80, 0x6000, 0xE0, 0xAF9EE0))
        self.assertEqual(descriptor(cpu, 8), (0x80, 0x6100, 0x40, 0xAF9FC0))
        for move in range(1, 11):
            cpu.run(0x80A1CA)
            self.assertEqual(cpu.word(FIRST + 8), move * 8)
            self.assertEqual(cpu.word(0x960 + (move - 1) * 2), FIRST)
            self.assertEqual(cpu.byte(0xA3), 16 if move < 10 else 56)
        self.assertEqual((cpu.byte(FIRST + 1), cpu.byte(FIRST + 30)), (4, 30))
        for _ in range(30):
            cpu.run(0x80A1CA)
        self.assertEqual((cpu.byte(FIRST + 1), cpu.byte(FIRST + 31)), (6, 64))
        for tick in range(1, 257):
            cpu.put(0xB9B, tick)
            cpu.run(0x80A1CA)
            self.assertEqual(cpu.word(0xB4), -(tick // 4) & 0xFFFF)
            self.assertEqual(cpu.byte(FIRST + 31), 64 - tick // 4)
        cpu.run(0x80A1CA)
        self.assertEqual((cpu.x, cpu.p & (N | Z), cpu.word(0xB4), cpu.byte(0xE8)), (8, 0, 0xFFC0, 10))

    def test_a1ca_armor_rows_all_sixteen_combinations_and_cursor_wrap(self):
        for armor in range(16):
            with self.subTest(armor=armor):
                cpu = self.probe()
                cpu.put(FIRST + 1, 2)
                cpu.put(FIRST + 31, 1)
                cpu.put(0x1F99, armor | 0xF0)
                cpu.put(0xA3, 0xD8)
                cpu.put(0x500, 0xAA)
                cpu.run(0x80A1CA)
                index = (armor & 1) | (armor & 4) >> 1
                for row in range(5):
                    self.assertEqual(descriptor(cpu, 0xD8 + 8 * row),
                                     (0x80, 0x5172 + 32 * row, 8, 0x8688E8 + 40 * index + 8 * row))
                self.assertEqual(cpu.byte(0x500), 0xAA)
                self.assertEqual([v for addr, v in cpu.writes if addr & 0xFFFF == 0xA3], [0])

    def test_a1ca_enclosing_hdma_sequence_then_text_wait_and_last_display_pass(self):
        cpu = self.probe(d=SCENE)
        cpu.put(SCENE, 0x0201, 2)
        cpu.put(SCENE + 0x10, 2, 2)
        cpu.put(0xAA1, 1)  # Force the second channel.
        cpu.run(0x80A101)
        self.assertEqual(cpu.word(SCENE + 0x10), 1)
        cpu.run(0x80A101)
        self.assertEqual((cpu.byte(SCENE + 1), cpu.byte(SCENE + 0x13), cpu.byte(0xAA8)), (4, 7, 1))
        for tick in range(1, 81):
            cpu.put(0xB9B, tick)
            cpu.run(0x80A13A)
            self.assertEqual(cpu.byte(SCENE + 0x12), tick // 4)
            if tick % 4 == 0:
                self.assertEqual(cpu.word(0xAAB), cpu.word(0x868988 + 2 * (tick // 4 - 1)))
        self.assertEqual((cpu.byte(0xAA1), cpu.byte(0xAA8), cpu.byte(SCENE + 1)), (1, 0, 6))
        for visit in range(1, 121):
            cpu.run(0x80A165)
            color = 31 if visit < 60 else 30 - (visit - 60) // 2
            self.assertEqual(values(cpu, 0xCB, 3), (color,) * 3)
        commands = []
        for phase, at in ((8, 0x80A18D), (10, 0x80A1A0)):
            self.assertEqual((cpu.byte(SCENE + 1), cpu.byte(SCENE + 0x10)), (phase, 60))
            for _ in range(60):
                cpu.run(at, hooks={0x8087A2: lambda q: commands.append(q.a & 255)})
        self.assertEqual(commands, [0x2C])
        self.assertEqual((cpu.byte(0x60), cpu.byte(0x1F32), cpu.byte(0x1F34), cpu.byte(0x1F37)),
                         (1, 0x60, 1, 1))
        cpu.put(0xB9C, 255)
        cpu.run(0x80A1B7)
        self.assertEqual((cpu.word(SCENE), cpu.byte(0xB9C)), (0x0C01, 0))
        cpu.put(0x60, 0)
        cpu.run(0x80A045, hooks={0x80D585: ignore}, stop=(0x80A06E,), limit=3000)
        self.assertEqual((cpu.byte(SCENE), cpu.byte(0xB9C), cpu.word(0xB74)), (0, 1, 0x03F6))
        self.assertIn(0x80A441, cpu.trace)
        self.assertEqual(cpu.trace[-3:], [0x80A061, 0x80A064, 0x80A067])

    def test_a258_full_motion_and_hold_including_last_moving_spawn(self):
        cpu = self.probe()
        cpu.run(0x80A258)
        self.assertEqual((cpu.d, cpu.word(0x9E0), cpu.word(MOVER + 12)), (MOVER, MOVER, 720))
        self.assertEqual((cpu.word(MOVER + 0x1A), cpu.word(MOVER + 0x1C)), (0xFFF8, 0xFFE0))
        for visit in range(1, 721):
            cpu.put(0xEA, 0)
            cpu.put(0xB9B, visit != 720)
            cpu.run(0x80A258)
            self.assertEqual(cpu.byte(0xEA), 1)
            for off, step in ((4, -8), (7, 32)):
                pos = (cpu.word(MOVER + off + 1) << 8) | cpu.byte(MOVER + off)
                self.assertEqual(pos, (112 << 8) + step * visit)
        self.assertEqual((cpu.byte(MOVER + 1), cpu.word(MOVER + 12)), (4, 60))
        self.assertEqual((cpu.word(0x1928), cpu.word(0x192D), cpu.word(0x1930)), (1, 89, 202))
        for _ in range(60):
            cpu.put(0xEA, 0)
            cpu.run(0x80A258)
            self.assertEqual(cpu.byte(0xEA), 1)
        cpu.put(0xEA, 0)
        cpu.run(0x80A258)
        self.assertEqual((cpu.byte(MOVER + 1), cpu.byte(0xEA), cpu.word(0x1948), cpu.byte(0xBA3)),
                         (6, 0, 0, 2))

    def test_a258_vacancy_before_random_draws_and_command(self):
        for clock, free in ((1, 0), (2, 0), (3, 0), (4, None), (0, 0), (252, 30)):
            with self.subTest(clock=clock, free=free):
                cpu = self.probe(d=MOVER)
                cpu.put(0xB9B, clock)
                cpu.put(0xBA6, 0x1A2B, 2)
                cpu.put(MOVER + 5, 100, 2)
                cpu.put(MOVER + 8, 130, 2)
                for i, slot in enumerate(SMALL):
                    cpu.put(slot, 0 if i == free else 0x100, 2)
                cpu.run(0x80A316)
                self.assertEqual((cpu.d, cpu.m, cpu.ix), (MOVER, 8, 8))
                if clock % 4 or free is None:
                    self.assertEqual((cpu.word(0xBA6), cpu.byte(0xBA3)), (0x1A2B, 0))
                    self.assertNotIn(0x849086, cpu.trace)
                    continue
                slot = SMALL[free]
                self.assertEqual(cpu.trace.count(0x849086), 4)
                self.assertEqual((cpu.word(0xBA6), cpu.byte(0xBA3), cpu.word(0xB72)), (0x466C, 2, 0x93))
                self.assertEqual((cpu.word(slot), cpu.byte(slot + 10), cpu.word(slot + 5), cpu.word(slot + 8)),
                                 (1, 6, 119, 126))

    def test_a258_draw_order_sign_and_word_wrap(self):
        offsets = set()
        commands = set()
        for seed in range(0, 65536, 991):
            cpu = self.probe(d=MOVER)
            cpu.put(0xBA6, seed, 2)
            cpu.put(0x192C, 123)
            cpu.put(0x192F, 45)
            cpu.run(0x80A316)
            first = draw(seed)
            second = draw(first)
            third = draw(second)
            fourth = draw(third)
            vertical = -(second & 31)
            horizontal = ((third & 63) >> 1) * (-1 if third & 1 else 1)
            offsets.add(horizontal)
            commands.add(cpu.byte(0xB72))
            self.assertEqual((cpu.word(0xBA6), cpu.word(0xB72)), (fourth, 0x93 + (fourth & 3)))
            self.assertEqual((cpu.byte(0x1932), cpu.word(0x192D), cpu.word(0x1930)),
                             (6 * (first & 1), horizontal & 65535, vertical & 65535))
            self.assertEqual((cpu.byte(0x192C), cpu.byte(0x192F)), (123, 45))
        self.assertTrue(min(offsets) < 0 < max(offsets))
        self.assertEqual(commands, set(range(0x93, 0x97)))

    def test_a2cd_terminal_pose_retires_without_attempting_submission(self):
        for selector, terminal in ((0, 0xE8C2), (6, 0xE92E)):
            for hidden in (False, True):
                with self.subTest(selector=selector, hidden=hidden):
                    cpu = self.probe(p=N | V, d=MOVER)
                    slot = SMALL[-1]
                    cpu.put(slot, 1)
                    cpu.put(slot + 2, 0xBEEF, 2)
                    cpu.put(slot + 4, 0x44)
                    cpu.put(slot + 7, 0x77)
                    cpu.put(slot + 8, 240 if hidden else 100, 2)
                    cpu.put(slot + 10, selector)
                    cpu.put(0x1D08, 1)  # Exclusive end.
                    for visit in range(1, 26):
                        cpu.put(0xE9, 0)
                        cpu.run(0x80A2CD)
                        self.assertEqual((cpu.d, cpu.a, cpu.db, cpu.p), (0x1D08, 0x1D08, 0x86, M | X | C | Z))
                        self.assertEqual(cpu.trace.count(0x80A2D3), 31)
                        self.assertEqual(cpu.trace.count(0x80A2EC), 1)
                        self.assertEqual(cpu.trace.count(0x8280B4), int(visit < 25))
                        self.assertEqual(cpu.byte(0xE9), int(visit < 25 and not hidden))
                        if visit == 1:
                            self.assertEqual((cpu.word(slot), cpu.byte(slot + 19), cpu.byte(slot + 22)),
                                             (0x0101, 1, 0xAD))
                            if not hidden:
                                self.assertEqual(cpu.word(0x9A0), slot)
                    self.assertEqual(values(cpu, slot, 4), (0, 0, 0, 0))
                    self.assertEqual((cpu.word(slot + 14), cpu.word(slot + 20)), (0, terminal))
                    self.assertEqual((cpu.byte(slot + 4), cpu.byte(slot + 7), cpu.byte(slot + 10)),
                                     (0x44, 0x77, selector))
                    self.assertEqual(cpu.word(0x1D08), 1)

    def test_a2cd_nonzero_phase_alone_is_enough_to_advance(self):
        cpu = self.probe()
        slot = SMALL[0]
        cpu.put(slot, 0x7F00, 2)
        cpu.put(slot + 18, 2)
        cpu.put(slot + 19, 5)
        cpu.run(0x80A2CD)
        self.assertNotIn(0x80A2F0, cpu.trace)
        self.assertEqual((cpu.word(slot), cpu.byte(slot + 19), cpu.word(0x9A0)), (0x7F00, 4, slot))

    def test_a258_then_a2cd_same_visit_creation_and_release_order(self):
        cpu = self.probe()
        cpu.run(0x80A258)
        cpu.put(0xBA6, 0x1A2B, 2)
        for tick in range(29):
            cpu.put(0xB9B, tick)
            cpu.put(0xE9, 0, 2)
            cpu.run(0x80A051, stop=(0x80A054,))
            count = sum(bool(cpu.word(slot)) for slot in SMALL)
            self.assertEqual(count, min(6, (tick + 3) // 4) + int(tick % 4 == 0))
            if tick == 24:
                self.assertEqual(cpu.word(SMALL[6]), 1)
            cpu.run(0x80A054, stop=(0x80A057,), limit=3000)
            self.assertEqual(cpu.byte(0xE9), min(6, 1 + tick // 4))
            if tick == 0:
                self.assertEqual((cpu.word(SMALL[0]), cpu.byte(SMALL[0] + 19)), (0x101, 1))
            if tick == 24:
                self.assertEqual((cpu.word(SMALL[0]), cpu.word(SMALL[6])), (0, 0x101))
            if tick == 28:
                self.assertEqual((cpu.word(SMALL[0]), cpu.word(SMALL[1])), (0x101, 0))

    def test_a371_complete_follower_timeline_and_terminal_submission(self):
        cpu = self.probe()
        cpu.put(MOVER + 5, 112, 2)
        changes, submitted = {}, []
        for visit in range(1, 740):
            old = cpu.byte(FOLLOW + 1)
            cpu.put(0xE8, 0)
            cpu.run(0x80A371)
            phase = cpu.byte(FOLLOW + 1)
            if phase != old:
                changes[visit] = phase
            if cpu.byte(0xE8):
                submitted.append(visit)
                self.assertEqual((cpu.byte(0xE8), cpu.word(0x960)), (1, FOLLOW))
            self.assertEqual((cpu.word(FOLLOW + 5), cpu.word(FOLLOW + 8)), (112, 208))
        self.assertEqual(changes, {1: 2, 256: 4, 383: 6, 510: 8, 600: 10, 690: 12, 738: 14})
        self.assertEqual(submitted, list(range(257, 739)))
        self.assertEqual((cpu.word(FOLLOW + 20), cpu.byte(FOLLOW + 15)), (0xE905, 0x80))

    def test_a371_view_gate_precedes_copy_and_idle_still_copies(self):
        cpu = self.probe()
        cpu.run(0x80A371)
        cpu.put(FOLLOW + 1, 4)
        cpu.put(FOLLOW + 31, 127)
        cpu.put(FOLLOW + 4, 0xAB)
        for old, new, admitted in ((287, 288, 1), (288, 287, 0)):
            cpu.put(0xE8, 0)
            cpu.put(FOLLOW + 5, old, 2)
            cpu.put(MOVER + 5, new, 2)
            cpu.run(0x80A371)
            self.assertLess(cpu.trace.index(0x8280B4), cpu.trace.index(0x80A37F))
            self.assertEqual((cpu.byte(0xE8), cpu.word(FOLLOW + 5), cpu.byte(FOLLOW + 4)),
                             (admitted, new, 0xAB))
            if admitted:
                self.assertEqual(cpu.word(cpu.word(0x960) + 5), 288)
        cpu.put(FOLLOW + 1, 14)
        for new, flags in ((0, Z), (0x100, 0), (0x8000, N)):
            cpu.put(MOVER + 5, new, 2)
            cpu.run(0x80A371)
            self.assertNotIn(0x8280B4, cpu.trace)
            self.assertEqual((cpu.d, cpu.m, cpu.ix, cpu.a, cpu.p & (N | Z)), (FOLLOW, 8, 8, new, flags))

    def test_a441_fixed_pose_persists_across_view_boundaries_and_a_full_list(self):
        cpu = self.probe()
        cpu.put(FIXED + 4, 0x56)
        cpu.put(FIXED + 7, 0x78)
        cpu.run(0x80A441)
        self.assertEqual((cpu.word(FIXED), cpu.word(FIXED + 5), cpu.word(FIXED + 8)), (0x100, 93, 223))
        self.assertEqual((cpu.byte(FIXED + 4), cpu.byte(FIXED + 7), cpu.byte(FIXED + 22)), (0x56, 0x78, 0xAD))
        for delta, visible in ((-17, False), (-16, True), (239, True), (240, False)):
            cpu.put(0x1E50, 223 - delta, 2)
            cpu.put(0xE9, 0)
            cpu.run(0x80A441)
            self.assertEqual((cpu.byte(0xE9), cpu.byte(FIXED + 14)), (int(visible), 0x81 if visible else 0))
            self.assertEqual((cpu.byte(FIXED + 15), cpu.byte(FIXED + 19), cpu.word(FIXED + 20)),
                             (0x80, 16, 0xE938))
        cpu.put(0x1E50, 0, 2)
        cpu.put(0xE9, 32)
        cpu.put(0x9E0, 0xABCD, 2)
        cpu.run(0x80A441)
        self.assertEqual((cpu.d, cpu.p & C, cpu.byte(0xE9), cpu.byte(FIXED + 14), cpu.word(0x9E0)),
                         (FIXED, C, 32, 0x81, 0xABCD))

    def test_a441_fixed_record_follows_thirty_one_small_records_at_the_consumer(self):
        cpu = self.probe()
        for slot in SMALL:
            cpu.put(slot, 1)
        cpu.run(0x80A054, stop=(0x80A05D,), limit=7000)
        self.assertEqual((cpu.byte(0xE9), cpu.word(0x9DE)), (32, FIXED))
        cpu.db, cpu.d = 0x8D, 0
        cpu.p &= ~X
        seen = []
        cpu.run(0x80D623, hooks={0x80D6BD: lambda q: seen.append(q.x)})
        self.assertEqual(seen, [*SMALL, FIXED])

    def test_a520_final_countdown_and_negative_stage_gate_reach_the_modal_loop(self):
        cpu = self.probe(d=SMALL[0])
        cpu.put(cpu.d + 0x16, 0x101, 2)
        cpu.run(0x83F868)
        self.assertEqual((cpu.word(cpu.d + 0x16), cpu.byte(0x1F7F)), (0x100, 0))
        cpu.put(cpu.d + 0x16, 1, 2)
        cpu.run(0x83F868)
        self.assertEqual(cpu.byte(0x1F7F), 0x80)
        cpu.d = 0
        cpu.put(0xD4, 6)
        cpu.run(0x809AE2)
        self.assertEqual(cpu.word(0xD3), 0x000C)
        cpu.run(0x809976, hooks={0x808995: ignore, 0x808A45: ignore},
                stop=(0x80A52C,), limit=50000)
        self.assertIn(0x809D65, cpu.trace)
        self.assertIn(0x80A520, cpu.trace)
        self.assertEqual(cpu.trace.count(0x80891B), 2)
        self.assertEqual(cpu.byte(SCENE + 1), 0)

    def test_a520_two_requests_with_only_one_text_poll_and_an_idle_loop(self):
        cpu = self.probe()
        stages, palettes, commands = [], [], []

        def command(q):
            commands.append(q.a & 255)
            q.y = 0x7D  # Sentinel for a subsequent call that does not load Y.

        hooks = {0x808A45: ignore, 0x80B301: lambda q: stages.append(q.y), 0x808100: ignore,
                 0x8087A2: command, 0x808973: ignore, 0x828011: lambda q: palettes.append(q.y)}
        cpu.run(0x80A520, stop=(0x80A539,), hooks=hooks, limit=26000)
        self.assertEqual((cpu.d, cpu.byte(SCENE + 1)), (0, 2))
        self.assertEqual(stages, [0x72, 0x74, 0x76, 0x20])
        self.assertEqual(palettes, [0x12, 0x1F4, 0x24, 0x1A])
        self.assertEqual(descriptor(cpu, 0), (0x80, 0x1200, 0x720, 0xABF8E0))
        self.assertEqual((cpu.byte(0x1F32), cpu.byte(0x1F34), cpu.word(0x60), cpu.word(0x62)),
                         (0xE2, 1, 0x101, 0xE6C7))
        for status in (1, 2, 255, 0):
            cpu.put(0x60, status)
            cpu.run(0x80A52C, stop=(0x80A539,), hooks=hooks)
            self.assertEqual((cpu.byte(SCENE + 1), cpu.byte(SCENE + 16)), (2, 0) if status else (4, 60))
        self.assertEqual(cpu.word(0xB72), 0x02F6)
        cpu.put(0xA2, 0x81)
        transitions = {}
        for count in range(1, 212):
            old = cpu.byte(SCENE + 1)
            cpu.run(0x80A52C, stop=(0x80A539,), hooks=hooks)
            if old != cpu.byte(SCENE + 1):
                transitions[count] = cpu.byte(SCENE + 1)
            self.assertEqual(values(cpu, 0xCB, 3), (min(31, 211 - count),) * 3)
        self.assertEqual(transitions, {60: 6, 120: 8, 150: 10, 180: 12, 211: 14})
        self.assertEqual((cpu.byte(SCENE + 16), cpu.byte(0xA2), cpu.word(0xB74)), (60, 0x85, 0x7DF5))
        self.assertEqual(commands, [0x30, 0x1D])
        self.assertEqual(palettes[4:], [0x2A, 0x28, 0x24])
        self.assertEqual((cpu.byte(0x1F32), cpu.byte(0x1F34), cpu.byte(0x60)), (0x61, 2, 1))
        for status in (1, 0):
            cpu.put(0x60, status)
            cpu.run(0x80A539, stop=(0x80A52C,), hooks=hooks)
            self.assertEqual(cpu.trace, [0x80A539, 0x80A53C])
            cpu.run(0x80A52C, stop=(0x80A539,), hooks=hooks)
            self.assertIn(0x80A64D, cpu.trace)
            self.assertNotIn(0x80A632, cpu.trace)
            self.assertEqual((cpu.d, cpu.byte(SCENE + 1), cpu.byte(0x60)), (0, 14, status))

    def test_abb0_ordinary_route_gate_and_late_suppression(self):
        for stage in range(13):
            for cleared in (False, True):
                cpu = self.probe()
                cpu.put(0x1F7A, stage)
                for n in range(1, 9):
                    # On the eligible case every *other* stage has been cleared.
                    if cleared or n != stage:
                        cpu.put(0x1F86 + 2 * n, 0x40)
                cpu.run(0x8095A6, stop=(0x8095CE,))
                skip = cleared or not 1 <= stage <= 8
                self.assertEqual((cpu.byte(0x1FA0), cpu.byte(0xD3)), (0x16, 0x16) if skip else (0, 2))
                cpu.run(0x809BEB, stop=(0x80ABB0, 0x809BF3))
                self.assertEqual(cpu.pc, 0x809BF3 if skip else 0x80ABB0)
        cpu = self.probe()
        cpu.run(0x809B0A)
        cpu.run(0x809BEB, stop=(0x80ABB0, 0x809BF3))
        self.assertEqual((cpu.byte(0x1FA0), cpu.pc), (10, 0x809BF3))

    def test_abb0_stage_substitutions_map_patch_and_skip_after_first_update(self):
        for stage, armor, button in ((1, 0, 0x0100), (8, 2, 0x0080)):
            with self.subTest(stage=stage):
                cpu = self.probe()
                cpu.put(0x1F7A, stage)
                cpu.put(0x1F99, armor)
                cpu.put(0xA7, button, 2)
                cpu.put(0x60, 0xFF01, 2)
                cpu.put(0xB9C, 0xFF)
                stages, loads, waits, passes = [], [], [], []

                def request(q):
                    loads.append(q.byte(0x1F7A))
                    q.put(0x40, 2)

                def wait(q):
                    self.assertEqual(q.d, 0)
                    if q.trace[-1] == 0x80ACA1:
                        waits.append(q.byte(0x1F7A))
                        q.put(0x40, q.byte(0x40) - 1)

                hooks = {0x8087B0: ignore, 0x80B301: lambda q: stages.append(q.y), 0x808100: wait,
                         0x80BAD7: lambda q: loads.append(q.byte(0x1F7A)), 0x80B584: ignore, 0x80B58D: ignore,
                         0x80B08B: request, 0x808973: ignore, 0x808995: ignore}
                update = [0x80D3F3, 0x80D35B, 0x80DDF1, 0x80DEF1, 0x80D2D3, 0x80D450, 0x80D585]
                for target in update:
                    hooks[target] = lambda q, t=target: passes.append(t)
                cpu.run(0x80ABB0, hooks=hooks, limit=6000)
                self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix, cpu.p & (N | Z)), (0, 0x86, 8, 8, Z))
                self.assertEqual(stages, [0x20, 0x54, 0x56 + 2 * stage])
                self.assertEqual(loads, [stage + 26] * 2)
                self.assertEqual(waits, loads)
                self.assertEqual(cpu.byte(0x1F7A), stage)
                patch = [cpu.word(a) for a in (0x7E2556, 0x7E255A, 0x7E2576, 0x7E257A)]
                self.assertEqual(patch, [0x6A, 0x6B, 0x68, 0x69] if armor else [0] * 4)
                self.assertEqual(passes, update)
                self.assertEqual((cpu.word(MOVER + 1), cpu.byte(MOVER + 0x35), cpu.byte(0xB9C)), (0x0204, 1, 2))
                self.assertEqual((cpu.word(0xB72), cpu.word(0x60)), (0x04F6, 0))

    def test_abb0_unskipped_dispatch_with_instant_worker_completion(self):
        cpu = self.probe()
        cpu.put(0x1F7A, 4)
        sequence, shots = [], []

        def wait(q):
            # Finish both text tasks and the background change before the
            # next play visit. Observe the step *after* the preceding call.
            q.put(0x60, 0)
            q.put(0x1F27, 0)
            if q.trace[-1] == 0x80AF5A:
                sequence.append((q.byte(MOVER + 1), q.byte(MOVER + 2)))

        def player(q):
            step = q.byte(MOVER + 2)
            if q.trace[-1] == 0x80AFE8:
                self.assertEqual(q.byte(0x1F7A), 0)
            elif step == 20:
                q.put(0xBB0, 0x181, 2)
            elif step == 22:
                if q.byte(0xBE3) == 0x40:
                    shots.append(q.byte(MOVER + 0x34))
            elif step == 24:
                q.put(0xBB0, 0xFF, 2)

        hooks = dict.fromkeys((0x8087B0, 0x80B301, 0x80BAD7, 0x80B584, 0x80B58D, 0x80B08B,
                               0x808973, 0x808995, 0x80D3F3, 0x80D35B, 0x80DDF1, 0x80DEF1,
                               0x80D2D3, 0x80D450, 0x80D585, 0x808A7B, 0x828000, 0x828011), ignore)
        hooks.update({0x808100: wait, 0x81812E: player})
        cpu.run(0x80ABB0, hooks=hooks, limit=50000)
        # Setup yields with local step zero. Each transition visit then
        # charges the next interval with its first post-call observation.
        steps = [(0, 1), (2, 32), (4, 31), (6, 1), (8, 1), (10, 31), (12, 1), (14, 1),
                 (28, 4), (30, 60), (16, 16), (18, 17), (20, 1), (22, 240), (24, 1), (26, 32)]
        self.assertEqual(sequence, [(2, step) for step, count in steps for _ in range(count)] + [(4, 26)])
        self.assertEqual(shots, list(range(220, 119, -2)))
        self.assertNotIn(0x80ACE5, cpu.trace)
        self.assertEqual(cpu.trace.count(0x80AF5F), len(sequence) - 1)
        self.assertEqual((cpu.pc, cpu.d, cpu.byte(0xB9C)), (0x80ABC9, 0, (len(sequence) + 1) & 255))

    def test_abb0_both_ramps_text_delays_and_strict_background_threshold(self):
        cpu = self.probe(d=MOVER)
        cpu.put(MOVER + 1, 2)
        cpu.put(0x1F7A, 4)
        cpu.put(0x1E90, 0x200, 2)
        palettes = []
        hooks = {0x828011: lambda q: palettes.append((q.y, q.m, q.ix)), 0x80AFD6: ignore}

        def advance(step, count):
            for _ in range(count):
                self.assertEqual(cpu.byte(MOVER + 2), step)
                cpu.run(0x80ACBA, hooks=hooks, stop=(0x80AF5F,))
                self.assertEqual((cpu.m, cpu.ix, cpu.d), (8, 8, MOVER))

        advance(0, 1)
        advance(2, 32)
        self.assertEqual((cpu.word(0x1E50), cpu.word(0x1E90)), (0x100, 0x100))
        self.assertEqual((cpu.word(0x1E6C), cpu.word(0x1EAC)), (0xF8, 0x108))
        advance(4, 31)
        self.assertEqual(values(cpu, 0xCB, 3), (255,) * 3)
        advance(6, 1)
        self.assertEqual((cpu.byte(0x1F27), cpu.word(0x1E8D)), (6, 0x200))
        advance(8, 3)
        self.assertEqual(cpu.word(0x1E4D), 48)
        cpu.put(0x1F27, 0)
        advance(8, 1)
        self.assertEqual(cpu.word(0x1E4D), 0x100)
        advance(10, 31)
        self.assertEqual((cpu.byte(0x1F32), cpu.byte(0x60)), (0xC2, 1))
        advance(12, 1)
        self.assertEqual(palettes, [(0x1C8, 16, 16), (0x1C0, 8, 16)] * 2)
        cpu.put(0x60, 0)
        advance(12, 1)
        self.assertEqual((cpu.byte(0x1F32), cpu.byte(0x60)), (0xC6, 1))
        advance(14, 1)
        cpu.put(0x60, 0)
        advance(14, 1)
        advance(28, 4)
        self.assertEqual(palettes[-1], (0x1B6, 16, 16))
        advance(30, 60)
        advance(16, 16)
        self.assertEqual(values(cpu, 0xCB, 3), (0xF0,) * 3)
        advance(18, 16)
        self.assertEqual((cpu.word(0x1E8D), cpu.byte(MOVER + 2)), (0x100, 18))
        self.assertNotIn(0x80AE7F, cpu.trace)
        advance(18, 1)
        self.assertIn(0x80AE7F, cpu.trace)
        self.assertEqual((cpu.word(0x1E8D), cpu.byte(MOVER + 2)), (0x100, 20))

    def test_abb0_four_fixed_armor_slots_ignore_occupancy(self):
        for mask in range(16):
            cpu = self.probe(d=MOVER)
            cpu.put(0x1F99, 0xF0 | mask)
            for slot in SMALL[:5]:
                cpu.put(slot, 7)
            cpu.run(0x80AF80)
            for bit, slot in enumerate(SMALL[:5]):
                if bit == 4 or not mask & (1 << bit):
                    self.assertEqual(values(cpu, slot, 32), (7,) + (0,) * 31)
                    continue
                self.assertEqual((cpu.byte(slot), cpu.byte(slot + 2), cpu.word(slot + 5), cpu.word(slot + 8)),
                                 (8, 6, 0x148, 0x19E if bit == 3 else 0x16E))
                self.assertEqual((cpu.byte(slot + 10), cpu.byte(slot + 11), cpu.byte(slot + 17)),
                                 (0x10, 0x24 - bit, 0x20))

    def test_abb0_player_setup_zero_stage_and_high_byte_only(self):
        for stage, quota in enumerate((3, 2, 1, 1, 6, 1, 3, 3, 1)):
            with self.subTest(stage=stage):
                cpu = self.probe(d=MOVER, m=16)
                offset = 2 * stage
                cpu.put(0x1F7A, stage)
                cpu.put(0x1F85 + offset, 0x5544, 2)
                cpu.put(0x0C26, 3)
                initial, loads = [], []

                def initialize(q):
                    initial.append((q.byte(0x1F7A), q.byte(0x0C26), q.d, q.m, q.ix))

                def resource(q):
                    loads.append((q.byte(0x1F7A), q.y, q.ix))

                cpu.run(0x80AFD6, hooks={0x81812E: initialize, 0x808A7B: resource, 0x828000: resource, 0x828011: resource})
                self.assertEqual(initial, [(0, 0x13, MOVER, 8, 8)])
                self.assertEqual(loads, [(stage, 0x3E + offset, 8), (stage, 0x40 + offset, 8),
                                         (stage, 0x100 + offset, 16)])
                self.assertEqual((cpu.m, cpu.ix, cpu.word(0xBAD), cpu.word(0xBB0)), (16, 8, 0x140, 0x100))
                self.assertEqual((cpu.byte(0xBCF), cpu.byte(0xBDB), cpu.byte(0xC0F), cpu.word(0x1F85 + offset)),
                                 (16, offset, quota, 0xFF44))

    def test_abb0_player_thresholds_scripted_pulses_and_final_motion(self):
        for stage in (1, 4, 8):
            cpu = self.probe(d=MOVER)
            cpu.put(0x1F7A, stage)
            cpu.put(MOVER + 1, 2)
            cpu.put(MOVER + 2, 20)
            cpu.put(0xBB0, 0x180, 2)
            cpu.run(0x80AE85, hooks={0x81812E: ignore})
            self.assertEqual(cpu.byte(MOVER + 2), 20)
            cpu.run(0x80AE85, hooks={0x81812E: lambda q: q.put(0xBB0, 0x181, 2)})
            self.assertEqual((cpu.word(0xBB0), cpu.byte(MOVER + 2)), (0x180, 22))
            inputs = []
            for _ in range(240):
                cpu.run(0x80AEAC, hooks={0x81812E: lambda q: inputs.append((q.byte(MOVER + 0x34), q.byte(0xBE3)))})
            self.assertEqual(len(inputs), 239)
            self.assertEqual([r for r, b in inputs if b == 0x40], list(range(220, 119, -2 if stage == 4 else -20)))
            self.assertEqual({b for _, b in inputs}, {0, 0x40})
            self.assertEqual((cpu.byte(MOVER + 2), cpu.word(0xBAA), cpu.word(0xB72)), (24, 0x34, 0x02F6))
            for y, phase in ((0x100, 24), (0xFF, 26)):
                cpu.put(0xBB0, y, 2)
                cpu.run(0x80AEE9, hooks={0x81812E: ignore})
                self.assertEqual(cpu.byte(MOVER + 2), phase)
            for addr in (0x1E50, 0x1E90):
                cpu.put(addr, 0x100, 2)
            for visit in range(1, 33):
                cpu.run(0x80AF10)
                self.assertEqual(cpu.byte(MOVER + 1), 4 if visit == 32 else 2)
            self.assertEqual((cpu.word(0x1E50), cpu.word(0x1E90)), (0x200, 0))


if __name__ == "__main__":
    unittest.main()
