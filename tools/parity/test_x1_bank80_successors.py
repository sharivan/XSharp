"""X1 CPU-level checks for possible successors after annotated instructions in bank $80.

Use the verified images as read-only input. No task switching, external audio
processing, interrupt scheduling or hardware rendering is performed.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, N, V, X, Z, Probe


def ignore(cpu):
    """Hook a dependency outside the reviewed contract."""


def values(cpu, addr, count):
    return tuple(cpu.byte(addr + i) for i in range(count))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class X1Bank80Successors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, **registers):
        return Probe(self.rom, db=0x86, **registers)

    def checkpoint_hooks(self, events, first_wait, second_wait):
        def stage_service(cpu):
            site = cpu.trace[-1]
            events.append((site, cpu.x, cpu.y))

        def wait(cpu):
            site = cpu.trace[-1]
            events.append((site, cpu.word(0x40), cpu.word(0x50)))
            # A deterministic stand-in for the other task's completion.
            if site == 0x809E5F:
                self.assertEqual((cpu.word(0x40), cpu.word(0x42)), (0x101, 0xB0A7))
                if cpu.trace.count(site) >= first_wait:
                    cpu.put(0x40, 0, 2)
            if site == 0x809E6A:
                self.assertEqual((cpu.word(0x50), cpu.word(0x52)), (0x101, 0xB44C))
                if cpu.trace.count(site) >= second_wait:
                    cpu.put(0x50, 0, 2)

        hooks = dict.fromkeys((0x828011, 0x80BAD7, 0x808B90, 0x80B584, 0x80B58D, 0x828000, 0x80B301), stage_service)
        hooks[0x808100] = wait
        return hooks

    def test_9e36_all_checkpoint_selectors_and_extra_stage_five_background_pass(self):
        def word_at(offset):
            return int.from_bytes(asm.read(self.rom, 0x86A780 + offset, 2), "little")

        rows = 0
        for stage in range(13):
            start = word_at(2 * stage)
            end = word_at(2 * stage + 2)
            for point, pos in enumerate(range(start, end, 2)):
                rows += 1
                cpu = self.probe()
                cpu.put(0x1F7A, stage)
                cpu.put(0x1F81, point)
                cpu.put(0x1F82, point & 1)
                cpu.put(0x1F0E, 0xABCD, 2)
                cpu.put(0xA1, 255, 2)
                cpu.put(0x7F83FF, 0xFF)
                cpu.put(0x7F8400, 0xFE)
                events = []
                cpu.run(0x809DB4, stop=(0x80DB87,), hooks=self.checkpoint_hooks(events, 1, 1), limit=12000)
                record = word_at(pos)
                resource = tuple(asm.read(self.rom, 0x86A780 + record, 3))
                self.assertEqual(values(cpu, 0x1F08, 3), resource)
                self.assertEqual((cpu.word(0x1F0E), cpu.byte(0xBCF)), (0, 0xA0))
                self.assertEqual((cpu.byte(0x7F83FF), cpu.byte(0x7F8400)), (0, 0xFE))
                self.assertEqual((cpu.word(0x1E4D), cpu.word(0x1E50)), (word_at(record + 7), word_at(record + 9)))
                raw_x = word_at(record + 11)
                extra = stage == 5 and resource[0] != 0
                self.assertEqual((cpu.word(0x1E8D), cpu.word(0x1EAA)), ((raw_x + 256 * extra) & 65535, raw_x))
                self.assertEqual(cpu.trace.count(0x809E30), int(extra))
                self.assertEqual([y for pc, x, y in events if pc in (0x809DEB, 0x809DF7, 0x809E55)],
                                 [18, 96 + stage * 2, 160])
                self.assertEqual([(x, y) for pc, x, y in events if pc in (0x809E3A, 0x809E42, 0x809E4F)],
                                 [(16, 0), (48, 64), (32, 28)])
                self.assertEqual((cpu.word(0xA1), cpu.byte(0x1E48), cpu.byte(0x1E88)), (256, 1, 1))
                self.assertEqual((cpu.pc, cpu.db, cpu.d, cpu.s, cpu.m, cpu.ix), (0x80DB87, 0x86, 0, 0x1FF, 8, 8))
        self.assertEqual(rows, 44)

    def test_9e36_sequential_stage_tasks_wait_before_poll_even_when_immediately_complete(self):
        for first, second in ((1, 1), (1, 4), (5, 2)):
            cpu = self.probe()
            events = []
            cpu.run(0x809E36, stop=(0x80DB87,), hooks=self.checkpoint_hooks(events, first, second), limit=5000)
            self.assertEqual([pc for pc, x, y in events],
                             [0x809E3A, 0x809E42, 0x809E48, 0x809E4F, 0x809E55, 0x809E59] +
                             [0x809E5F] * first + [0x809E6A] * second)
            self.assertEqual(cpu.trace.count(0x809E62), first)
            self.assertEqual(cpu.trace.count(0x809E6D), second)
            self.assertLess(cpu.trace.index(0x80B08B), cpu.trace.index(0x80B430))
            self.assertLess(cpu.trace.index(0x80B430), cpu.trace.index(0x80B4FD))
            self.assertEqual(cpu.byte(0xA1), 1)

    def test_90c3_camera_preload_dispatches_eight_ten_column_rows_then_advances_on_overshoot(self):
        for y in (0, 16, 256, 1536, 0x7FF0):
            cpu = self.probe()
            cpu.put(0x1E4D, 64)
            cpu.put(0x1E6A, 64)
            cpu.put(0x1E50, y, 2)
            scans = []
            hooks = {0x809DB4: ignore, 0x80DCF1: lambda p: scans.append((p.word(0), p.word(2), p.word(4)))}
            cpu.run(0x8090A7, hooks=hooks, limit=3000)
            self.assertEqual((cpu.byte(0x3C), cpu.word(0xD7), cpu.word(0x1E50), cpu.word(0x1E6C)),
                             (1, y, (y - 256) & 65535, (y - 288) & 65535))
            for step in range(1, 9):
                cpu.run(0x8090A7, hooks=hooks)
                self.assertEqual(cpu.word(0x1E50), (y - 256 + 32 * step) & 65535)
                self.assertEqual(cpu.byte(0x3B), 0)
                self.assertEqual(scans[-10:], [(32 + 32 * i, (y - 16 + 32 * step) & 65535, 32) for i in range(10)])
            cpu.run(0x8090A7, hooks=hooks)
            self.assertEqual(len(scans), 80)
            self.assertEqual((cpu.word(0x1E50), cpu.word(0x1E6C), cpu.byte(0x3B)), (y, y, 2))
            self.assertEqual((cpu.word(0x70), cpu.word(0x72)), (0x101, 0x89C9))

    def test_90c3_occupancy_clear_only_on_initial_zero_branch(self):
        for reset in (0, 1, 255):
            cpu = self.probe()
            cpu.put(0x1F82, reset)
            for addr in (0x7EFA01, 0x7EFA02, 0x7EFE01, 0x7EFE02):
                cpu.put(addr, 17)
            cpu.run(0x8090B2, hooks={0x809DB4: ignore}, limit=3000)
            self.assertEqual(0x80DB70 in cpu.trace, reset == 0)
            self.assertEqual([cpu.byte(addr) for addr in (0x7EFA01, 0x7EFA02, 0x7EFE01, 0x7EFE02)],
                             [17, 17 if reset else 0, 17 if reset else 0, 17])

    def chameleon(self, column, recovery=0, hidden=0, timer=20):
        # Start in the pursuit hold. Feed a controlled overlapping weapon shape
        # to the real box, damage and recovery code. Prevent player damage.
        cpu = self.probe(d=0xE68)
        for pos, value in ((0, 1), (1, 4), (2, 4), (3, 12), (5, 128), (8, 112), (10, 10),
                           (14, 0x81), (17, 14), (38, 6), (39, 32), (47, 1), (48, 1),
                           (51, recovery), (52, timer), (55, hidden), (57, 1)):
            cpu.put(cpu.d + pos, value)
        for pos, value in ((0, 1), (5, 128), (8, 112), (10, column)):
            cpu.put(0x1228 + pos, value)
        cpu.put(0x1248, 0xBFAE, 2)
        cpu.put(0xBCF, 8)
        cpu.put(0xC32, 1)
        return cpu

    def chameleon_visit(self, cpu):
        cpu.run(0x88870E, stop=(0x8280B4,), limit=3000)
        self.assertEqual((cpu.pc, cpu.d, cpu.db, cpu.m, cpu.ix, cpu.s), (0x8280B4, 0xE68, 0x86, 8, 8, 0x1FF))

    def test_877b_all_columns_both_rows_recovery_cadence_and_lethal_precedence(self):
        normal = (1, 1, 2, 2, 32, 2, 2, 1, 1, 1, 1, 1, 1, 3, 1, 1, 2, 0, 2, 2, 2, 2, 4, 2, 1, 1, 1, 127, 1, 1)
        for column, base in enumerate(normal):
            for old in (0, 1, 2, 4, 5, 59):
                cpu = self.chameleon(column, old)
                self.chameleon_visit(cpu)
                self.assertEqual((cpu.byte(0x1F1D), cpu.word(0x1F1E)), (column, 0x1228))
                self.assertEqual(cpu.byte(cpu.d + 40), 5 if old else 6)
                damage = base if not old or column == 27 else 0
                lethal = damage >= 32
                self.assertEqual(cpu.byte(cpu.d + 39), 128 + max(0, 32 - damage))
                self.assertEqual(0x88877B in cpu.trace, 0 < damage < 32)
                self.assertEqual(values(cpu, cpu.d + 1, 3), (6, 0, 0) if lethal else
                                 (4, 12, 0) if damage and column in (13, 22) else (4, 4, 12))
                timer = old if lethal else 59 if damage else max(0, old - 1)
                self.assertEqual(cpu.byte(cpu.d + 51), timer)
                self.assertEqual(0x849B03 in cpu.trace, not lethal and timer % 4 == 0)
                if not lethal:
                    self.assertEqual(cpu.byte(cpu.d + 17), 0 if old and timer % 4 == 0 else 14)

    def test_877b_reveal_tick_clears_previous_suppression_before_real_hit(self):
        for column in (13, 22, 27):
            cpu = self.chameleon(column, hidden=1, timer=2)
            self.chameleon_visit(cpu)
            self.assertEqual((cpu.byte(cpu.d + 48), cpu.byte(cpu.d + 55)), (1, 1))
            self.assertNotIn(0x849B43, cpu.trace)
            self.chameleon_visit(cpu)
            self.assertLess(cpu.trace.index(0x888ADA), cpu.trace.index(0x88873B))
            self.assertLess(cpu.trace.index(0x88873B), cpu.trace.index(0x849B43))
            self.assertEqual((cpu.byte(cpu.d + 48), cpu.byte(cpu.d + 55)), (0, 0))
            self.assertEqual(values(cpu, cpu.d + 1, 3), (6, 0, 0) if column == 27 else (4, 12, 0))

    def test_877b_recoil_selected_on_hit_but_velocity_written_next_visit(self):
        for facing in (0, 64):
            cpu = self.chameleon(13)
            cpu.put(cpu.d + 17, facing)
            self.chameleon_visit(cpu)
            self.assertEqual(cpu.word(cpu.d + 26), 0)
            self.chameleon_visit(cpu)
            self.assertEqual((cpu.word(cpu.d + 26), cpu.word(cpu.d + 28)), (0xFF00 if facing else 0x0100, 0x0200))
            self.assertEqual((cpu.byte(cpu.d + 30), cpu.byte(cpu.d + 47), cpu.byte(cpu.d + 51)), (64, 255, 58))
            self.assertEqual(values(cpu, cpu.d + 2, 2), (12, 2))

    def title_hooks(self):
        return dict.fromkeys((0x808100, 0x80810C, 0x808A45, 0x808B90, 0x828000, 0x828011, 0x80B301,
                              0x81812E, 0x80D585, 0x80935D, 0x80EE9B, 0x80EA1D), ignore)

    def title(self, choice=0, countdown=255, edge=0):
        cpu = self.probe()
        for addr, value in ((0x38, 2), (0x39, 2), (0x3B, countdown), (0x3C, choice), (0xAC, edge)):
            cpu.put(addr, value)
        cpu.put(0xBB0, 0x3A6 + 16 * choice, 2)
        cpu.put(0xBA6, 0x1234, 2)
        return cpu

    def test_91dc_title_initialization_and_negative_index_clear_bound(self):
        cpu = self.title()
        cpu.put(0x39, 0)
        for addr in (0x7EA5FC, 0x7EA5FE, 0x7EA600, 0x7EE7FE, 0x7EE800, 0x7EEBFE, 0x7EEC00):
            cpu.put(addr, 0xCDAB, 2)
        cpu.run(0x8091AA, hooks={**self.title_hooks(), 0x808995: ignore}, limit=24000)
        self.assertIn(0x8091DC, cpu.trace)
        self.assertEqual((cpu.trace.count(0x809451), cpu.trace.count(0x80943D)), (512, 1))
        self.assertEqual([cpu.word(addr) for addr in (0x7EA5FC, 0x7EA5FE, 0x7EA600)], [0xCDAB, 0, 0xCDAB])
        self.assertEqual([cpu.word(addr) for addr in (0x7EE7FE, 0x7EE800, 0x7EEBFE, 0x7EEC00)], [0xCDAB, 0, 0, 0xCDAB])
        self.assertEqual((cpu.word(0xBAD), cpu.word(0xBB0), cpu.byte(0xB3)), (32, 166, 15))
        self.assertEqual((cpu.m, cpu.ix, cpu.d, cpu.db, cpu.s), (8, 8, 0, 0x86, 0x1FF))
        self.assertEqual(values(cpu, 0x38, 5), (2, 2, 0, 255, 0))

    def test_92a2_title_choice_priority_and_simultaneous_start(self):
        for choice in range(3):
            for mask in (0, 4, 8, 12, 32, 36, 40, 44):
                for start in (0, 16):
                    cpu = self.title(choice, 111, start | mask)
                    cpu.run(0x8091AA, hooks=self.title_hooks())
                    next_choice = (choice + (-1 if mask & 8 else 1 if mask else 0)) % 3
                    self.assertEqual(cpu.byte(0x3C), next_choice)
                    self.assertEqual(cpu.word(0xBB0), 0x3A6 + 16 * next_choice)
                    self.assertEqual(cpu.byte(0x3B), 60 if start else 239 if mask else 110)
                    self.assertEqual((cpu.byte(0x39), cpu.byte(0xC01)), (4, 2) if start else (2, 0))
                    self.assertEqual(0x8089E1 in cpu.trace, bool(mask))
                    self.assertEqual(0x849086 in cpu.trace, not start)
                    self.assertEqual(cpu.word(0xBA6) == 0x1234, bool(start))

    def test_92a2_zero_count_wrap_and_expiry_clear_all_five_bytes(self):
        for old in (0, 1, 2):
            cpu = self.title(2, old)
            cpu.put(0xB3, 3)
            cpu.run(0x8091AA, stop=(0x808100,), hooks=self.title_hooks())
            self.assertEqual(values(cpu, 0x38, 5), (0,) * 5 if old == 1 else (2, 2, 0, (old - 1) & 255, 2))
            self.assertEqual(cpu.byte(0xB3), 128 if old == 1 else 3)
            self.assertEqual(cpu.trace.count(0x8089B1), 3 if old == 1 else 0)
            self.assertEqual(values(cpu, 0xB72, 2), (246, 4) if old == 1 else (0, 0))

    def test_9344_confirm_wait_skip_and_three_post_fade_paths(self):
        for choice in range(3):
            for skip in (False, True):
                cpu = self.title(choice, 1, 16)
                hooks = self.title_hooks()
                cpu.run(0x8091AA, hooks=hooks)
                cpu.put(0xAC, 16 if skip else 0)
                for i in range(1 if skip else 60):
                    cpu.run(0x8091AA, hooks=hooks)
                    self.assertEqual(cpu.byte(0x3B), 0 if skip else 59 - i)
                    self.assertEqual((cpu.byte(0x3A), cpu.byte(0x70)), (0, 0))
                cpu.run(0x8091AA, hooks=hooks)
                self.assertEqual((cpu.byte(0x3A), cpu.word(0x70), cpu.word(0x72)), (1, 0x101, 0x89DB))
                cpu.run(0x8091AA, hooks=hooks)
                self.assertNotIn(0x809381, cpu.trace)
                cpu.put(0x70, 0, 2)
                for addr in (0xD1, 0xD2, 0xD3, 0xD4, 0xBA8, 0xC36, 0xC38):
                    cpu.put(addr, 0x4B)
                cpu.run(0x8091AA, stop=(0x8094D9,), hooks=hooks, limit=19000)
                self.assertEqual((cpu.d, cpu.s, cpu.m, cpu.ix), (0, 0x1FF, 8, 8))
                self.assertEqual(values(cpu, 0xB72, 2), (246, 2))
                self.assertEqual((cpu.byte(0xBA8), cpu.byte(0xC36), cpu.byte(0xC38)), (0, 0, 0 if choice == 1 else 0x4B))
                self.assertIn((0x80931F, 0x80932B, 0x80934F)[choice], cpu.trace)
                if choice == 0:
                    self.assertEqual(values(cpu, 0xD1, 4), (0,) * 4)
                elif choice == 1:
                    self.assertIn(0x809344, cpu.trace)
                    self.assertEqual(values(cpu, 0xD1, 4), (2, 0, 0, 0x4B))
                else:
                    self.assertEqual(values(cpu, 0x38, 5), (0,) * 5)

    def test_ef64_editor_moves_before_edit_ignores_bottom_row_and_prioritizes_decrement(self):
        # Observe the UI up to a request for validation, never the validator.
        d = 0x1E48
        for old_y, old_x, direction in ((0, 0, 0), (0, 0, 15), (3, 3, 5), (3, 0, 8), (1, 0, 2)):
            for buttons in (0, 64, 128, 192, 16, 80, 144, 208):
                for initial in (0, 7):
                    cpu = self.probe(d=d)
                    cpu.put(d + 4, old_x)
                    cpu.put(d + 7, old_y)
                    cpu.put(0xAC, direction | buttons)
                    for i in range(12):
                        cpu.put(d + 24 + i, initial)
                    cpu.run(0x80EF4A, stop=(0x80F1A2,))
                    x = (old_x + (-1 if direction & 2 else int(bool(direction & 1)))) % 4
                    y = (old_y + (-1 if direction & 8 else int(bool(direction & 4)))) % 4
                    self.assertEqual((cpu.byte(d + 4), cpu.byte(d + 7)), (x, y))
                    expected = [initial] * 12
                    if y < 3:
                        delta = -1 if buttons & 128 else int(bool(buttons & 64))
                        expected[4 * y + x] = (initial + delta) % 8
                    self.assertEqual(values(cpu, d + 24, 12), tuple(expected))
                    self.assertEqual(cpu.pc == 0x80F1A2, bool(buttons & 16 or y == 3 and buttons & 64))

    def test_f025_modal_setup_editor_and_output_share_four_waits_with_d_zero(self):
        for first, editing in ((0x80EEDC, True), (0x80F00E, False)):
            d = 0x1E48
            cpu = self.probe(d=d)
            events = []

            def record(p):
                events.append((p.trace[-1], p.d, p.x, p.y))

            hooks = dict.fromkeys((0x80F0A6, 0x8087A2, 0x80B301, 0x808100, 0x828011, 0x828000, 0x8089E1), record)
            cpu.run(first, hooks=hooks, limit=16000)
            self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix, cpu.s), (d, 0x86, 8, 8, 0x1FF))
            self.assertEqual((cpu.byte(d), cpu.byte(d + 1)), (1, 2))
            self.assertEqual((cpu.byte(d + 4), cpu.byte(d + 7)), (0, 0) if editing else (3, 3))
            self.assertEqual((0x80F025 in cpu.trace, 0x80EF28 in cpu.trace), (not editing, editing))
            self.assertEqual([base for pc, base, x, y in events], [d] * (1 if editing else 2) + [0] * (11 if editing else 10))
            common = events[1 if editing else 2:]
            self.assertEqual([y for pc, base, x, y in common[:8:2]], [72, 74, 76, 86])
            self.assertEqual([pc for pc, base, x, y in common[1:8:2]],
                             [0x80EEFD, 0x80EF05, 0x80EF0D, 0x80EF15] if editing else
                             [0x80F038, 0x80F040, 0x80F048, 0x80F050])
            self.assertEqual((common[8][3], common[9][2:]), (248, (64, 236)))


if __name__ == "__main__":
    unittest.main()
