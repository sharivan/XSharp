"""ROM-backed X1 service cases with private WRAM and no media output.

The dispatcher counts are isolated CPU visits. A scheduler call, a queued DMA
request and a displayed frame have separate meanings. Cross-game cases use the
pinned images only when the corresponding environment variables are available.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, N, V, X, Z, Probe


SELECT = 0x1E48
PAUSE = 0x1EC8
BACKUP = 0x7FB400
WORDS = range(0x1F87, 0x1F99, 2)
FLAGS = N | V | Z | C


def long_address(cpu, at):
    return cpu.word(at) | cpu.byte(at + 2) << 16


def descriptor(cpu, displacement):
    at = 0x500 + displacement
    return (cpu.byte(at), cpu.word(at + 1), cpu.word(at + 3), long_address(cpu, at + 5))


def map_exceptions(cpu, foreground, background):
    """Compare raw long pointers only. No claim that all 37 rows are reachable."""
    return [row for row in range(37) if long_address(cpu, foreground + row * 3)
            != long_address(cpu, background + row * 3)]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class X1SharedServices(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, **registers):
        return Probe(self.rom, db=0x86, **registers)

    def test_8be4_twenty_selectors_nineteen_rectangles_and_one_publication_each(self):
        for index in range(20):
            with self.subTest(index=index):
                cpu = self.probe(d=SELECT, y=2 * index, x=0xF8, a=0xBEEF, p=FLAGS)
                cpu.put(0xA3, 8)
                cpu.put(0x500, 0xA5)
                record = 0x860000 | cpu.word(0x869AB4 + 2 * index)
                self.assertEqual(record, 0x869AF4 + 7 * (index - (index >= 8)))
                rows = 6 if index < 7 else 12
                self.assertEqual((cpu.byte(record), cpu.byte(record + 1)), (rows, rows))
                dest, source = cpu.word(record + 2), long_address(cpu, record + 4)
                cpu.run(0x808BE4)
                for row in range(rows):
                    self.assertEqual(descriptor(cpu, 8 + 8 * row),
                                     (0x80, dest + 32 * row, 2 * rows, source + 2 * rows * row))
                end = 8 + 8 * rows
                self.assertEqual(cpu.byte(0x500), 0xA5)
                self.assertEqual([w for w in cpu.writes if w[0] == 0xA3], [(0xA3, end)])
                self.assertEqual(cpu.writes[-1], (0xA3, end))
                self.assertEqual((cpu.x, cpu.y, cpu.d, cpu.db), (end, 0, SELECT, 0x86))
                self.assertEqual((cpu.a, cpu.p), ((source + 2 * rows ** 2) & 65535, M | X))

    def test_8be4_page_change_appends_twice_before_the_consumer_runs(self):
        for previous, current in ((2, 4), (4, 0), (0, 2)):
            cpu = self.probe(d=SELECT, a=current)
            cpu.put(SELECT + 3, previous)
            cpu.put(SELECT + 0x16, 0x7F)
            cpu.run(0x80C24A)
            self.assertEqual(cpu.trace.count(0x808BE4), 2)
            self.assertEqual((cpu.byte(SELECT + 0x14), cpu.byte(SELECT + 3), cpu.byte(SELECT + 0x16)),
                             (previous, current, 0))
            self.assertEqual([v for addr, v in cpu.writes if addr == 0xA3], [48, 96])
            for displacement, index in ((0, previous + 1), (48, current)):
                record = 0x860000 | cpu.word(0x869AB4 + 2 * index)
                self.assertEqual(descriptor(cpu, displacement),
                                 (0x80, cpu.word(record + 2), 12, long_address(cpu, record + 4)))
            cpu.db, cpu.d = 0x80, 0
            cpu.put(0x1F25, 1)
            cpu.run(0x808332, stop=(0x808378,))
            self.assertEqual(cpu.writes.count((0x80420B, 1)), 12)
            self.assertEqual((cpu.byte(0xA3), cpu.byte(0x1F25)), (0, 0))

    def test_8be4_twelve_rows_can_wrap_the_byte_cursor_to_empty(self):
        cpu = self.probe(d=SELECT, y=0x14)
        cpu.put(0xA3, 0xA0)
        cpu.put(0x1F25, 1)
        cpu.run(0x808BE4)
        self.assertEqual((cpu.x, cpu.byte(0xA3), cpu.byte(0x5F8)), (0, 0, 0x80))
        self.assertEqual(cpu.trace.count(0x808C27), 12)
        cpu.d, cpu.db = 0, 0x80
        cpu.run(0x808332, stop=(0x808378,))
        self.assertEqual(cpu.writes, [])
        self.assertEqual(cpu.byte(0x1F25), 1)

    def test_8be4_navigation_grid_progress_substitution_and_locked_cell(self):
        pages = {
            0: (0, 10, 16, 0, 13, 0, 0, 14, 15, 0, 0, 17, 0, 11, 12, 18),
            2: (0,) * 16,
            4: (0, 9, 9, 0, 9, 0, 0, 9, 9, 0, 0, 9, 0, 9, 9, 0),
        }
        for page, grid in pages.items():
            for cell, request in enumerate(grid):
                for progress, unlocked in ((0x80, 0), (0x40, 1)):
                    cpu = self.probe(d=SELECT, p=C)
                    cpu.put(SELECT + 3, page)
                    cpu.put(SELECT + 4, cell % 4)
                    cpu.put(SELECT + 7, cell // 4)
                    cpu.put(SELECT + 0x1E, unlocked)
                    cpu.put(0x1F90, progress)
                    cpu.run(0x80C0F1, stop=(0x80C125, 0x80C13B))
                    if not request or (request == 18 and not unlocked):
                        self.assertNotIn(0x808BE4, cpu.trace)
                        self.assertEqual(cpu.byte(0xA3), 0)
                    else:
                        index = 19 if request == 15 and progress == 0x40 else request
                        self.assertEqual(cpu.word(0x10), cpu.word(0x869AB4 + 2 * index))
                        self.assertEqual(cpu.byte(0xA3), 96)

    def test_8be4_setup_does_not_apply_navigation_rejections(self):
        for cell, expected in ((0, 0), (8, 19), (15, 18)):
            cpu = self.probe(d=SELECT)
            cpu.put(SELECT + 4, cell % 4)
            cpu.put(SELECT + 7, cell // 4)
            cpu.put(0x1F90, 0x40)
            cpu.run(0x80BDD8, stop=(0x80BDF7,))
            self.assertIn(0x808BE4, cpu.trace)
            self.assertEqual(cpu.word(0x10), cpu.word(0x869AB4 + expected * 2))

    def test_9f01_descending_clear_preserves_both_guards_and_arithmetic_flags(self):
        for flags in (0, C | V | Z):
            cpu = self.probe(a=0xBEEF, d=SELECT, y=0xCD, p=flags)
            for at in range(0x1F86, 0x1F9A):
                cpu.put(at, 0xA5)
            cpu.run(0x809F01)
            self.assertEqual(cpu.writes, [(0x860000 + at + i, 0) for at in reversed(WORDS) for i in range(2)])
            self.assertEqual((cpu.byte(0x1F86), cpu.byte(0x1F99)), (0xA5, 0xA5))
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d), (0xBEEF, 0xFE, 0xCD, SELECT))
            self.assertEqual(cpu.p, M | X | N | (flags & (C | V)))

    def test_9f01_session_seeds_ninth_word_without_completing_any_stage(self):
        cpu = self.probe()
        for at in range(0x1F83, 0x1F9B):
            cpu.put(at, 0xFF)
        cpu.run(0x8094E7, stop=(0x809529,))
        self.assertIn(0x809F01, cpu.trace)
        self.assertEqual([cpu.word(at) for at in WORDS], [0] * 8 + [0x4000])
        self.assertEqual((cpu.word(0x1F83), cpu.word(0x1F85), cpu.byte(0x1F99)), (0, 0, 0))
        self.assertEqual((cpu.byte(0xD1), cpu.word(0xD2), cpu.byte(0x1F9A), cpu.byte(0x1F80)), (2, 0, 16, 2))
        cpu.d = SELECT
        cpu.run(0x80C13C, stop=(0x80C153,))
        self.assertEqual((cpu.trace.count(0x80C140), cpu.byte(SELECT + 13)), (8, 0))
        cpu.d, cpu.a = PAUSE, 9
        cpu.run(0x80C7A6, stop=(0x80C807, 0x80C7B4))
        self.assertEqual((cpu.pc, cpu.x, cpu.p & C), (0x80C807, 16, C))
        for stage, high, allowed in ((0, 0x40, False), (1, 0, False), (1, 0x40, True),
                                     (8, 0x80, False), (8, 0x40, True), (9, 0x40, False)):
            cpu.put(0x1F7A, stage)
            cpu.put(0x1F86 + stage * 2, high)
            cpu.run(0x80C952, stop=(0x80C965,))
            self.assertEqual(cpu.pc, 0x80C964 if allowed else 0x80C965)

    def test_9f0f_all_512_ownership_masks_ignore_bit_15_and_the_incoming_a(self):
        for mask in range(512):
            cpu = self.probe(a=0xB00B, y=0xAB, d=SELECT, p=C | V)
            before = []
            for i, at in enumerate(WORDS):
                word = (0x8001 if i % 2 else 0x01FE) | (0x4000 if mask >> i & 1 else 0)
                cpu.put(at, word, 2)
                before.append(word)
            cpu.run(0x809F0F)
            expected = [0xDC00 if word & 0x4000 else word for word in before]
            self.assertEqual([cpu.word(at) for at in WORDS], expected)
            writes = [(0x860000 + at + i, value) for at in reversed(WORDS)
                      if before[WORDS.index(at)] & 0x4000 for i, value in enumerate((0, 0xDC))]
            self.assertEqual(cpu.writes, writes)
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d), (0xDC00 if mask else 0xB00B, 0xFE, 0xAB, SELECT))
            self.assertEqual(cpu.p, M | X | N | C | (V if mask & 1 else 0))

    def test_9f0f_stage_entry_refills_after_both_checkpoint_choices(self):
        for flag in (0, 1, 0x80):
            cpu = self.probe()
            cpu.put(0x1F81, 5)
            cpu.put(0x1F7F, flag)
            for at, value in zip(WORDS, (0x8001, 0x4001, 0xC000)):
                cpu.put(at, value, 2)
            cpu.put(0x1F97, 0x4000, 2)
            cpu.put(0xD3, 0xFFFF, 2)
            cpu.run(0x80995D)
            self.assertEqual(cpu.byte(0x1F81), 3 if flag else 0)
            self.assertEqual((cpu.byte(0xD2), cpu.word(0xD3)), (4, 0))
            self.assertEqual([cpu.word(at) for at in WORDS], [0x8001, 0xDC00, 0xDC00] + [0] * 5 + [0xDC00])
            self.assertLess(cpu.trace.index(0x809F0F), cpu.trace.index(0x80996F))

    def test_9f0f_retry_keeps_fraction_and_enters_the_later_dispatch(self):
        cpu = self.probe()
        cpu.put(0x1F80, 1)
        cpu.put(0x1F81, 2)
        cpu.put(0x1F87, 0x410E, 2)
        cpu.put(0xD3, 0xFFFF, 2)
        cpu.run(0x809B54, stop=(0x809B64,))
        self.assertEqual((cpu.byte(0x1F80), cpu.byte(0x1F81), cpu.word(0xD3)), (0, 2, 0))
        cpu.run(0x80953F, stop=(0x80998F,))
        self.assertEqual((cpu.byte(0xD2), cpu.byte(0xD4)), (4, 1))
        self.assertIn(0x809976, cpu.trace)
        self.assertNotIn(0x809F0F, cpu.trace)
        self.assertEqual(cpu.word(0x1F87), 0x410E)
        cpu.run(0x809B54, stop=(0x809B64, 0x809B7D))
        self.assertEqual(cpu.pc, 0x809B7D)

    def test_9f0f_pause_gain_distinguishes_the_fraction_and_last_high_byte(self):
        for hp, low, expected in ((14, 13, 1), (14, 14, 2), (14, 15, 2), (31, 14, 1)):
            cpu = self.probe(d=PAUSE)
            cpu.put(0x1F9A, 32)
            cpu.put(0x1F87, 0x8000 | low, 2)
            cpu.put(0x1F97, 0x4000, 2)
            cpu.run(0x809F0F)
            cpu.a = hp
            cpu.run(0x80C6EE, stop=(0x80C70E,))
            self.assertEqual((cpu.x, cpu.byte(PAUSE + 0x10), cpu.byte(PAUSE + 0x11)), (hp - 10, 4, expected))

    def test_9ec3_snapshot_and_restore_are_exact_copies_with_d_and_db_preserved(self):
        live = [*range(0xE3, 0xED), *range(0x920, 0xAA0)]
        for db in (0, 0x86):
            cpu = Probe(self.rom, db=db, d=PAUSE, p=C | V)
            guards = (0xE2, 0xED, 0x91F, 0xAA0, BACKUP - 1, BACKUP + len(live))
            for at in guards:
                cpu.put(at, 0xA5)
            original = [(i * 37 + 11) & 255 for i in range(len(live))]
            for at, value in zip(live, original):
                cpu.put(at, value)
            cpu.run(0x809EC3)
            self.assertEqual(cpu.writes[1:], list(enumerate(original, BACKUP)))  # After PHB
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d, cpu.db), (0xFFFF, 0xA0, 0x8A, PAUSE, db))
            self.assertEqual(cpu.p, M | X | C | V | (N if db else Z))
            for at in live:
                cpu.put(at, 0)
            cpu.run(0x809EE2)
            self.assertEqual(cpu.writes[1:], list(zip(live, original)))
            self.assertEqual([cpu.byte(at) for at in live], original)
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d, cpu.db), (0xFFFF, 0x8A, 0xA0, PAUSE, db))
            self.assertEqual(cpu.p, M | X | C | V | (N if db else Z))
            self.assertTrue(all(cpu.byte(at) == 0xA5 for at in guards))

    def test_9ec3_pause_admission_precedes_display_consumption(self):
        for suppression, hp, presses, admit in ((0, 0x81, 0x10, True), (1, 1, 0x10, False),
                                               (0, 0x80, 0x10, False), (0, 1, 0xEF, False)):
            cpu = self.probe()
            cpu.put(0x1F3B, suppression)
            cpu.put(0xBCF, hp)
            cpu.put(0xBE3, presses)
            cpu.put(0xE8, 2)
            cpu.put(0x960, 0x1228, 2)
            cpu.run(0x809E7E, stop=(0x809E9E,), hooks={0x80888B: lambda c: None})
            self.assertEqual(0x809EC3 in cpu.trace, admit)
            self.assertEqual(cpu.byte(0x1F24), int(admit))
            self.assertEqual(cpu.byte(BACKUP + 5), 2 if admit else 0)
            self.assertEqual(cpu.word(BACKUP + 10 + 0x40), 0x1228 if admit else 0)
            self.assertEqual(cpu.pc, 0x809E9E if admit else 0x809EC2)

    def test_9ec3_return_routes_distinguish_sign_change_and_departure(self):
        for route in (0x80910D, 0x809A91):
            for flags in (1, 0x41, 0x80, 0x81, 0xC0, 0xC1):
                cpu = self.probe()
                cpu.put(0x1F24, flags)
                cpu.put(0xD7, 0x55)
                cpu.put(0xD4, 0xAA)
                cpu.put(0x1E4D, 0x200, 2)
                # The restored count is zero. The last pointer in that list survives.
                cpu.put(BACKUP + 10 + 0x7E, 0x1228, 2)
                displayed = []
                cpu.run(route, stop=(0x808979, 0x80C43A), limit=1600, hooks={
                    0x80D585: lambda c: displayed.append((c.byte(0x1F24), c.byte(0xBB6), c.word(0x122D)))})
                if flags < 0x80:
                    self.assertEqual(cpu.pc, 0x80C43A)
                elif route == 0x809A91 and flags & 1:
                    self.assertEqual((cpu.pc, cpu.byte(0xD3), cpu.byte(0xD4), cpu.byte(0x1FA0)),
                                     (0x809B13, 10, 0, 10))
                else:
                    change = bool(flags & 0x40)
                    self.assertEqual(displayed, [(flags, int(change), 0x380 if change else 0)])
                    self.assertEqual((cpu.pc, cpu.byte(0x1F24), cpu.x, cpu.y), (0x808979, 0, 1, 2))
                    self.assertEqual(cpu.byte(0xBA1), 0x55 if route == 0x809A91 else 0)
                    self.assertIn(0x809EE2, cpu.trace)
                    self.assertEqual(0x809F25 in cpu.trace, change)
                    continue
                self.assertEqual(displayed, [])
                self.assertNotIn(0x809EE2, cpu.trace)

    def test_9ec3_change_checks_both_half_open_intervals_and_visits_duplicates(self):
        cases = (0xC97, 0xC98, 0xE17, 0xE18, 0x1227, 0x1228, 0x1427, 0x1428)
        for camera, result, overflow in ((0xFF00, 0x80, 0), (0x7FFF, 0x817F, V)):
            cpu = self.probe(p=C)
            cpu.put(0x1E4D, camera, 2)
            for base in (0x960, 0x9A0):
                for i, pointer in enumerate(cases):
                    cpu.put(base + 62 - 2 * i, pointer, 2)
            cpu.run(0x809F25)
            selected = (0xC98, 0xE17, 0x1228, 0x1427) * 2
            self.assertEqual((cpu.trace.count(0x809F32), cpu.trace.count(0x809F58)), (32, 32))
            self.assertEqual(cpu.writes[2:], [(0x860005 + p + i, byte) for p in selected
                                              for i, byte in enumerate((result & 255, result >> 8))])
            self.assertEqual((cpu.word(0), cpu.x, cpu.y, cpu.p), (result, 0xFE, 0x27, M | X | N | overflow))

    def test_bad7_both_layers_for_each_directory_row_preserve_original_status(self):
        for row in range(37):
            cpu = self.probe(p=N | C | V)
            cpu.put(0x1F7A, row)
            original = cpu.p
            directories = [long_address(cpu, 0x868D24 + 0x6F * i + 3 * row) for i in range(9)]
            entries = []

            def expansion(c):
                entries.append((c.word(0xD7), c.x, c.m, c.ix,
                                [long_address(c, at) for at in (0x10, 0x18, 0x20)]))
                # The actual BB6A expansion returns with both registers wide.
                c.p &= ~(M | X)

            # Here test the selection logic. An unhooked case below covers both expansions.
            cpu.run(0x80BAD7, hooks={0x80BC5B: lambda c: None, 0x80BB6A: expansion})
            self.assertEqual(entries, [(0, 3 * row, 8, 8, directories[:3]),
                                       (2, 3 * row, 8, 8, directories[5:8])])
            self.assertEqual([long_address(cpu, at) for at in (0xB95, 0xB92, 0xB98)],
                             [directories[3], directories[4], directories[8]])
            self.assertEqual((cpu.p, cpu.byte(0x1F7A), cpu.db, cpu.d), (original, row, 0x86, 0))
            self.assertEqual(cpu.trace.count(0x80BC72), 1)
            self.assertLess(cpu.trace.index(0x80BB22), cpu.trace.index(0x80BC72))
            self.assertLess(cpu.trace.index(0x80BC72), cpu.trace.index(0x80BB65))
        self.assertEqual(map_exceptions(cpu, 0x868E71, 0x86909C), [0x0D, 0x24])

    def test_bad7_loads_both_layers_for_final_rows_without_hooks(self):
        for row, foreground, count in ((0x23, 0x99E418, 2), (0x24, 0x95B230, 14)):
            cpu = self.probe(p=C | V | N)
            cpu.put(0x1F7A, row)
            cpu.put(0x7EE7FF, 0xAB)
            cpu.put(0x7EEBFF, 0xAC)
            cpu.put(0x7EEFFF, 0xAD)
            cpu.run(0x80BAD7, limit=40000)
            self.assertEqual((cpu.trace.count(0x80BB6A), cpu.trace.count(0x80BC15)), (2, 2))
            self.assertEqual(cpu.trace.count(0x80BBD2), 64 * (count + 3))
            self.assertEqual((cpu.byte(0x7EE7FF), cpu.byte(0x7EEBFF), cpu.byte(0x7EEFFF)), (0xAB, 0, 0))
            self.assertEqual([long_address(cpu, at) for at in (0xB95, 0xB98)], [foreground, 0x99E418])
            self.assertEqual((cpu.word(0xD7), long_address(cpu, 0x10), cpu.byte(0x7EF002)), (2, 0x7EF000, 3))
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p), (0x180, 0, 0x80, M | X | N | V | C))

    def test_bad7_temporary_rows_are_undone_only_after_the_call(self):
        for start, stop, delta in ((0x80961E, 0x809633, 13), (0x80AC1E, 0x80AC33, 26)):
            for stage in range(1, 9):
                cpu = self.probe(p=C)
                cpu.put(0x1F7A, stage)
                selected = []
                cpu.run(start, stop=(stop,), hooks={0x80BAD7: lambda c: selected.append(c.byte(0x1F7A))})
                self.assertEqual((selected, cpu.byte(0x1F7A)), ([stage + delta], stage))

    def test_935d_order_cursor_and_real_tail_suspension_for_both_callers(self):
        for start, continuation in ((0x808D26, 0x8D29), (0x809266, 0x9269)):
            cpu = self.probe()
            cpu.put(0xA0, 0x10)
            wakes = []

            def resume(c):
                wakes.append((c.trace[-1], c.m, c.byte(0x98), c.byte(0xA3)))
                # Worker completion at the first wait. Cache starts at zero. No intervening drain.
                if c.trace[-1] == 0x80B322:
                    self.assertEqual(c.word(0xF4), 1)
                    c.put(0xF4, 0)

            cpu.run(start, stop=(0x8080B9,), hooks={0x808100: resume}, limit=2000)
            self.assertEqual(wakes, [(0x80B322, 16, 0x13, 0), (0x80936E, 8, 0x13, 8),
                                     (0x809376, 8, 0x13, 16), (0x80B322, 16, 0x14, 16)])
            self.assertEqual(cpu.trace.count(0x82805A), 96)
            color_writes = [addr for addr, _ in cpu.writes if 0x860300 <= addr < 0x860500]
            self.assertEqual(color_writes, [base + i for base in (0x860300, 0x860380, 0x860340)
                                            for i in range(64)])
            self.assertEqual(cpu.byte(0xA1), 1)
            self.assertEqual([descriptor(cpu, i) for i in (0, 8, 16)], [
                (0x80, 0x1100, 0x3200, 0x7F0000),
                (0x80, 0x5800, 0x0F80, 0xACCCA0),
                (0x80, 0x5000, 0x0800, 0x7F0000),
            ])
            # The tail JMP executes the real scheduler save. Inspect the return address
            # immediately before RTS, the boundary between the two isolated probe runs.
            self.assertIn(0x80937E, cpu.trace)
            self.assertEqual((cpu.word(0x40), cpu.word(0x44), cpu.s), (0x0102, 0x1FA, 0x1FA))
            cpu.x = 0x10
            cpu.put(0xA3, 0)
            cpu.run(0x8080E9, stop=(0x8080F7,))
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.s, cpu.p & FLAGS), (0x1FA, 24, 6, 0x1FD, C))
            self.assertEqual(cpu.word(cpu.s + 1) + 1, continuation)

    def test_935d_a_pending_worker_delays_publication_and_drains_can_split_the_queue(self):
        cpu = self.probe()
        waits, requests = [], []

        def resume(c):
            if c.trace[-1] == 0x80B322:
                waits.append(c.byte(0x98))
                if len(waits) > 1:
                    c.put(0xF4, 0)
                self.assertEqual(c.byte(0xA3), 0)
            else:
                self.assertEqual(c.byte(0xA3), 8)
                requests.append(descriptor(c, 0)[1])
                c.put(0xA3, 0)

        cpu.run(0x80935D, stop=(0x80937E,), hooks={0x808100: resume}, limit=2000)
        self.assertEqual(waits, [0x13, 0x13, 0x14])
        self.assertEqual(requests, [0x1100, 0x5800])
        self.assertEqual((cpu.byte(0xA3), descriptor(cpu, 0)[1]), (8, 0x5000))

    def test_9390_zero_stays_untouched_and_synthetic_high_palettes_set_priority(self):
        cpu = self.probe(y=0xCAFE, ix=16, p=C | V)
        cpu.put(0x7EFFFF, 0xAD)
        cpu.put(0x7F0800, 0xBC)
        cpu.put(0, 0xA55A, 2)
        cpu.put(2, 0x1234, 2)
        cpu.run(0x809390, limit=6500)
        self.assertEqual(cpu.writes, [])
        self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p), (0, 0xFE, 0xFE, M | X | N | V | C))
        before = [0xC001 | (palette << 10) for palette in range(8)] + [0x2000, 0x4000]
        for i, word in enumerate(before):
            cpu.put(0x7F0000 + 2 * i, word, 2)
        cpu.put(0x7F07FE, 0x3FF, 2)
        cpu.run(0x809390, limit=6500)
        expected = [0xC801, 0xCC01, 0xD001, 0xD401, 0xD801, 0xDC01, 0xE001, 0xE401, 0x2800, 0x4800]
        self.assertEqual([cpu.word(0x7F0000 + 2 * i) for i in range(len(before))], expected)
        self.assertEqual((cpu.byte(0x7EFFFF), cpu.word(0x7F07FE), cpu.byte(0x7F0800)), (0xAD, 0xBFF, 0xBC))
        self.assertEqual((cpu.trace.count(0x809395), cpu.trace.count(0x8093AD)), (1024, 11))
        self.assertEqual((cpu.word(0), cpu.word(2), cpu.a, cpu.p), (0xC001, 0x800, 0xC801, M | X | N))

    def test_9390_real_worker_output_uses_only_palette_two_on_its_nonzero_words(self):
        cpu = self.probe()
        cpu.put(0x98, 0x14)
        cpu.put(0xF4, 1)
        cpu.run(0x80B271, stop=(0x8080F8,), limit=23000)
        self.assertEqual((cpu.word(0xF8), cpu.byte(0xF4)), (2048, 0))
        # Retain only aggregate facts about the private buffer. No media is exported.
        def counts():
            words = [cpu.word(at) for at in range(0x7F0000, 0x7F0800, 2)]
            return words.count(0), {word >> 10 & 7 for word in words if word}

        self.assertEqual(counts(), (819, {2}))
        cpu.run(0x808D2F, stop=(0x808D37,), limit=7500)
        self.assertEqual(cpu.trace.count(0x8093AD), 205)
        self.assertEqual(counts(), (819, {4}))
        self.assertEqual(descriptor(cpu, 0), (0x80, 0x5800, 2048, 0x7F0000))

    def test_9390_color_subtraction_clamps_each_component_and_wraps_refresh_byte(self):
        for amount in (0, 1, 9, 31, 32):
            cpu = self.probe(d=0x0E68, x=0x80)
            cpu.put(0xE1, amount)
            cpu.put(0xA1, 0xFF)
            cpu.put(0x37F, 0xAA)
            cpu.put(0x3A0, 0xBB)
            channels = [(i, 31 - i, 2 * i) for i in range(16)]
            for i, (red, green, blue) in enumerate(channels):
                cpu.put(0x380 + 2 * i, 0x8000 | red | green << 5 | blue << 10, 2)
            cpu.run(0x8093B8)
            for i, rgb in enumerate(channels):
                expected = sum(max(0, color - amount) << (5 * j) for j, color in enumerate(rgb))
                self.assertEqual(cpu.word(0x380 + 2 * i), expected)
            self.assertEqual((cpu.x, cpu.y, cpu.d, cpu.byte(0xA1)), (0xA0, 0, 0xE68, 0))
            self.assertEqual((cpu.byte(0x37F), cpu.byte(0x3A0)), (0xAA, 0xBB))

    def test_9390_uninterrupted_pair_reaches_hold_on_visit_130(self):
        cpu = self.probe()
        for record in (0xBA8, 0xE68):
            cpu.put(record + 1, 0xFF)
            cpu.put(record + 0x11, 0xFF)
        # Omit staging, scheduler and command handling in setup. Run the real
        # record clear and the controller with its ROM tables on every visit.
        cpu.run(0x808CE1, stop=(0x808D8D,), limit=26000, hooks={
            target: lambda c: None for target in (0x808A45, 0x808100, 0x80B301, 0x80935D)})
        self.assertIn(0x809390, cpu.trace)
        self.assertEqual((cpu.word(0xD7), cpu.byte(0x3A)), (0x5A0, 2))
        self.assertEqual((cpu.byte(0xBB8), cpu.byte(0xE78)), (1, 20))
        milestones = {1: (2, 2), 2: (4, 2), 21: (4, 4), 24: (6, 4), 25: (8, 4), 41: (0, 4),
                      111: (8, 6), 112: (0, 10), 113: (2, 10), 129: (6, 10), 130: (10, 10)}
        for n in range(1, 131):
            cpu.run(0x808D95, limit=3100)
            countdown = 0x5A0 - n
            self.assertEqual(cpu.word(0xD7), countdown)
            self.assertEqual(cpu.byte(0xBA8), sum(countdown < t for t in (0x588, 0x56B, 0x54C, 0x531)))
            self.assertEqual((cpu.word(0xBB9), cpu.word(0xE79)), (int(n >= 112),) * 2)
            self.assertEqual((cpu.d, cpu.byte(0x3A)), (0, 4 if n == 130 else 2))
            if n in milestones:
                self.assertEqual((cpu.byte(0xBA9), cpu.byte(0xE69)), milestones[n])
            if n == 41:
                self.assertEqual(cpu.byte(0xBAB), 32)
        self.assertEqual((cpu.word(0xB4), cpu.word(0xB6), cpu.word(0xB8), cpu.word(0xBA)), (0, 0, 0, 0))

    def check_later_game(self, game, entry, base, foreground, background, exceptions):
        """Use identical sentinel positions to distinguish X1's shorter structures."""
        cpu = Probe(asm.load_game(game), db=0x06)
        cpu.put(0xE2, 0xA5)
        cpu.put(0xED, 0xB4)
        cpu.put(0x700, 0xC3)
        cpu.put(0x87F, 0xD2)
        cpu.run(entry)
        self.assertEqual(cpu.writes[1:][0][0], BACKUP)
        self.assertEqual(len(cpu.writes[1:]), 396)
        self.assertEqual([cpu.byte(BACKUP + i) for i in (0, 11, 12, 395)], [0xA5, 0xB4, 0xC3, 0xD2])
        for at in (0xE2, 0xED, 0x700, 0x87F):
            cpu.put(at, 0)
        cpu.run(entry + 0x1F)
        self.assertEqual([cpu.byte(at) for at in (0xE2, 0xED, 0x700, 0x87F)], [0xA5, 0xB4, 0xC3, 0xD2])
        for offset in range(0, 22, 2):
            cpu.put(base + offset, 0x4102, 2)
        cpu.run(entry + 0x4C)
        self.assertEqual([cpu.word(base + i) for i in range(0, 22, 2)],
                         [0xDC00] * 8 + [0x4102] + [0xDC00] * 2)
        cpu.run(entry + 0x3E)
        self.assertEqual([cpu.word(base + i) for i in range(0, 22, 2)], [0] * 11)
        self.assertEqual(map_exceptions(cpu, foreground, background), exceptions)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 for comparison")
    def test_x2_longer_snapshot_eleventh_word_and_map_exceptions(self):
        self.check_later_game("X2", 0x009F9D, 0x1FBA, 0x8689D5, 0x868C00, [0x0D, 0x24])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 for comparison")
    def test_x3_longer_snapshot_eleventh_word_and_matching_raw_map_directories(self):
        self.check_later_game("X3", 0x00A370, 0x1FBB, 0x868B00, 0x868D2B, [])


if __name__ == "__main__":
    unittest.main()
