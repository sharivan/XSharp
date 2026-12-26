"""X1 CPU-level checks for scenes and task handoffs in bank $80.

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
class X1Bank80Scenes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, **registers):
        return Probe(self.rom, db=0x86, **registers)

    def stage(self, stage=0, point=0, special=0, victory=False):
        cpu = self.probe()
        for addr, value in ((0x1F7A, stage), (0x1F81, point), (0x1F7F, special), (0xD3, 10 if victory else 0),
                            (0xD4, 4 if victory else 1), (0x1F11, 6), (0x1F12, 6), (0x1F9A, 16)):
            cpu.put(addr, value)
        return cpu

    def test_9a07_all_record_placements_and_cpu_selectors_after_clamp(self):
        def word(offset):
            return int.from_bytes(asm.read(self.rom, 0x86A780 + offset, 2), "little")

        requests = (17, 19, 18, 20, 21, 25, 24, 22, 23, 26, 27, 28, 29)
        tested = 0
        for stage, command in enumerate(requests):
            for point, index in enumerate(range(word(2 * stage), word(2 * stage + 2), 2)):
                cpu = self.stage(stage, point)
                record = word(index)
                target = word(record + 9)
                cpu.put(0xD7, target, 2)
                cpu.put(0x1E50, target, 2)
                cpu.put(0x1E6C, target - 32 & 65535, 2)
                cpu.run(0x809976, stop=(0x8087B0,))
                tested += 1
                self.assertIn(0x809A07, cpu.trace)
                self.assertEqual((cpu.word(0x1E50), cpu.word(0x1E6C)), (target, target))
                self.assertEqual((cpu.word(0xBAD), cpu.word(0xBB0), cpu.byte(0xC0C)),
                                 (word(record + 3), word(record + 5), word(record + 28) & 255))
                self.assertEqual((cpu.pc, cpu.d, cpu.db, cpu.m, cpu.ix, cpu.s), (0x8087B0, 0, 0x86, 8, 8, 0x1FF))
                self.assertEqual((cpu.a & 255, cpu.x, cpu.byte(0xD3), cpu.byte(0xD4)), (command, 0, 2, 0))
        self.assertEqual(tested, 44)

    def test_9a07_normal_ready_all_164_live_visits_and_release_on_next_update(self):
        cpu = self.stage()
        cpu.put(0xD7, 256, 2)
        cpu.put(0x1E50, 0, 2)
        for i in range(8):
            cpu.run(0x809976, stop=(0x80DC4C,))
            self.assertEqual((cpu.pc, cpu.word(0x1E50)), (0x80DC4C, 32 * (i + 1)))
        cpu.run(0x809976, stop=(0x8087B0,))
        self.assertEqual((cpu.a & 255, cpu.word(0xD3)), (17, 2))
        cpu.run(0x809976)
        self.assertEqual((cpu.byte(0x1CE8), cpu.byte(0x1CE9), cpu.byte(0x1CF2)), (1, 0, 10))
        self.assertEqual((cpu.word(0x70), cpu.word(0x72)), (0x101, 0x89C9))
        # Independent reconstruction of StageReadySequence.At's cursor and
        # remaining duration, in forward order. One allocated interval above.
        expected = [(0, 2, wait) for wait in range(32, 0, -1)]
        for frame in range(25):
            duration = 2 if frame < 12 else 10 if frame == 12 else 8
            expected.extend((frame, remaining, 0) for remaining in range(duration, 0, -1))
        expected.append((25, 8, 0))
        self.assertEqual(len(expected) + 1, 164)
        for i, (frame, ticks, wait) in enumerate(expected):
            cpu.run(0x809976, limit=2600)
            self.assertEqual((cpu.word(0x1CFC), cpu.byte(0x1CFB), cpu.byte(0x1CF4)), (0xAF76 + 3 * frame, ticks, wait))
            self.assertEqual(cpu.byte(0x1CF7), 128 if frame == 25 else 0)
            self.assertEqual((cpu.byte(0x1CE8), cpu.byte(0x1CE9), cpu.byte(0xD3), cpu.byte(0x1F26)), (1, 1, 2, 0))
            self.assertEqual(0x848EEA in cpu.trace, i >= 33)
        cpu.run(0x809976, limit=2600)
        self.assertIn(0x81F0BB, cpu.trace)
        self.assertEqual((cpu.byte(0x1CE8), cpu.byte(0xD3), cpu.byte(0xD4), cpu.byte(0x1F26)), (0, 4, 0, 1))

    def test_9a07_special_entry_uses_word_palette_and_skips_the_ready_dispatch(self):
        for flag in (1, 255):
            cpu = self.stage(point=3, special=flag)
            cpu.run(0x809976, stop=(0x8087B0,))
            self.assertIn(0x828011, cpu.trace)
            self.assertEqual((cpu.word(0xBAD), cpu.word(0xBB0)), (0x2010, 0x37F))
            self.assertEqual((cpu.a & 255, cpu.byte(0x1F31), cpu.byte(0x1F3B)), (45, 45, 45))
            self.assertEqual((cpu.ix, values(cpu, 0x1F11, 2)), (8, (4, 4)))
            cpu.run(0x809976)
            self.assertEqual((cpu.byte(0x1CE8), cpu.byte(0x1CF2)), (0, 10))
            self.assertEqual((cpu.word(0x70), cpu.word(0x72)), (0x101, 0x89C9))
            cpu.run(0x809976)
            self.assertNotIn(0x81F081, cpu.trace)
            self.assertEqual((cpu.byte(0xD3), cpu.byte(0xD4), cpu.byte(0x1F26)), (4, 0, 1))

    def test_9d0e_stage_nine_nested_exit_never_arms_ready(self):
        cpu = self.stage(stage=9, point=3, victory=True)
        cpu.put(0xD7, 1024, 2)
        cpu.put(0x1E50, 768, 2)
        for i in range(8):
            cpu.run(0x809976, stop=(0x80DC4C,))
            self.assertEqual((cpu.pc, cpu.word(0x1E50)), (0x80DC4C, 768 + 32 * (i + 1)))
        events = []

        def observe(p):
            events.append((p.trace[-1], p.a & 255, p.d))

        cpu.run(0x809976, hooks={0x8087B0: observe, 0x80810C: observe})
        self.assertIn(0x809D0E, cpu.trace)
        self.assertEqual((cpu.word(0xBAD), cpu.word(0xBB0), cpu.word(0x1E6C)), (128, 1280, 1024))
        self.assertEqual((cpu.byte(0xD3), cpu.byte(0xD4), cpu.byte(0x1F31), cpu.byte(0x1F3B)), (10, 6, 6, 6))
        self.assertEqual(events, [(0x809D10, 37, 0)] + [(0x80898F, 2, 0)] * 15)
        self.assertEqual((cpu.byte(0xB3), cpu.word(0x70), cpu.byte(0x1CE8), cpu.pc), (15, 0, 0, 0x808994))
        cpu.run(0x809976, hooks=dict.fromkeys((0x80E559, 0x80D203, 0x80D585), ignore))
        self.assertIn(0x809D16, cpu.trace)
        self.assertEqual((cpu.word(0x1E68), cpu.byte(0x1F7A)), (0x500, 9))

    def test_9604_completion_filter_only_bypasses_matching_stage(self):
        for stage in range(13):
            for acquired in range(9):
                cpu = self.probe()
                cpu.put(0xD2, 2)
                cpu.put(0x1F7A, stage)
                cpu.put(0x1FA0, 1)
                if acquired:
                    cpu.put(0x1F86 + 2 * acquired, 64)
                cpu.run(0x809579, stop=(0x8095CA,))
                show = 1 <= stage <= 8 and stage != acquired
                self.assertEqual((cpu.pc, cpu.byte(0x1FA0), cpu.byte(0xD3)),
                                 (0x8095CA, 0, 0) if show else (0x8095B5, 22, 22))
                if 1 <= stage <= 8:
                    self.assertEqual(cpu.byte(0), 1 << (acquired - 1) if acquired else 0)

    def card(self, stage):
        cpu = self.probe()
        cpu.put(0xD2, 2)
        cpu.put(0x1F7A, stage)
        cpu.put(0x1F9A, 16)
        calls = []

        def service(p):
            site = p.trace[-1]
            calls.append((site, p.byte(0x1F7A), p.x, p.y, p.a & 255))
            if site == 0x809681:
                self.assertEqual((p.word(0x40), p.word(0x42)), (0x101, 0xB0A7))
                if sum(item[0] == site for item in calls) == 2:
                    p.put(0x40, 0)

        hooks = dict.fromkeys((0x80B301, 0x828011, 0x828000, 0x808B90, 0x808A45, 0x80BAD7,
                               0x80B584, 0x80B58D, 0x8087B0, 0x80810C, 0x808100, 0x808995), service)
        hooks.update(dict.fromkeys((0x80B5E6, 0x80B5F4), ignore))
        return cpu, calls, hooks

    def test_9604_temporary_selectors_and_9633_restore_after_worker(self):
        for stage, (subtype, hold) in enumerate(zip((6, 41, 22, 30, 37, 43, 20, 24),
                                                     (102, 204, 114, 70, 96, 70, 96, 91)), 1):
            cpu, calls, hooks = self.card(stage)
            cpu.put(0x4A0, 0x3412, 2)
            cpu.put(0x4BE, 0x5678, 2)
            cpu.run(0x809579, hooks=hooks, limit=30000)
            self.assertIn(0x809604, cpu.trace)
            self.assertIn(0x809633, cpu.trace)
            self.assertEqual([s for pc, s, *_ in calls if pc in (0x809627, 0x809649, 0x80964C, 0x809681, 0x80969D)],
                             [stage + 13, stage, stage, stage + 13, stage + 13, stage])
            self.assertEqual([y for pc, _, _, y, _ in calls if pc == 0x809618], [46 + 2 * stage])
            self.assertEqual([a for pc, *_, a in calls if pc == 0x80898F], [2] * 15)
            self.assertEqual((cpu.word(0x4C0), cpu.word(0x4DE)), (0x3412, 0x5678))
            self.assertEqual((cpu.byte(0xD3), cpu.byte(0xD7), cpu.byte(0xB3), cpu.byte(0x1F7A)), (2, 88, 15, stage))
            self.assertEqual([cpu.byte(b + 11) for b in range(0x1928, 0x19A8, 32)], [4, 5, 4, subtype])
            self.assertEqual((cpu.byte(0x1979) & 64, cpu.byte(0x198A)), (64, 2))
            # Isolate a crossing on the last motion pass for every stage.
            cpu.put(0xD3, 14)
            cpu.put(0x1E50, 256, 2)
            cpu.put(0xD9, 0xFC00, 2)
            cpu.put(0xDB, 0x0400, 2)
            cpu.run(0x809579, hooks=hooks, stop=(0x809F7E,))
            self.assertEqual((cpu.byte(0xD3), cpu.byte(0xD7), cpu.byte(0x1933)), (16, hold, subtype + 1))
            self.assertEqual((cpu.byte(2), cpu.byte(0x19D2), cpu.byte(0x19D3)), (55 + stage, 51, 19))

    def test_9604_twelve_steps_include_camera_overshoot_and_frozen_final_hold(self):
        cpu, calls, hooks = self.card(1)
        cpu.put(0x4A0, 0x1234, 2)
        commands, motion = [], []
        for phase, visits in enumerate((1, 88, 31, 16, 31, 48, 26, 5, 102, 33, 120, 1)):
            for tick in range(1, visits + 1):
                self.assertEqual((cpu.byte(0xD2), cpu.byte(0xD3)), (2, phase * 2))
                previous = (cpu.word(0x1E50), cpu.word(0x1E90))
                cpu.run(0x809579, stop=(0x80D585,), hooks=hooks, limit=30000)
                self.assertEqual((cpu.d, cpu.s, cpu.m, cpu.ix), (0, 0x1FF, 8, 8))
                if 0x80888B in cpu.trace:
                    commands.append((phase * 2, tick, cpu.byte(0xB70 + cpu.byte(0xBA3))))
                if phase in (2, 4):
                    value = 224 + tick if phase == 2 else 255 - tick
                    self.assertEqual(values(cpu, 0xCB, 3), (value,) * 3)
                if 5 <= phase <= 7:
                    self.assertEqual((cpu.word(0x1E6C), cpu.word(0x1EAC)), previous)
                if phase == 10:
                    self.assertNotIn(0x809F7E, cpu.trace)
            if phase == 2:
                cpu.put(0x4A0, 0, 2)
            if phase == 3:
                self.assertEqual(cpu.word(0x4A0), 0x1234)
                self.assertEqual((cpu.trace.count(0x809F7E), cpu.byte(0x198A)), (2, 4))
            if 5 <= phase <= 7:
                motion.append(tuple(cpu.word(r) for r in (0x1E50, 0x1E90, 0xD9, 0xDB)) +
                              (cpu.byte(0x1E4F), cpu.byte(0x1E8F)))
            if phase == 8:
                self.assertEqual([values(cpu, b, 3) for b in range(0x1948, 0x19C8, 32)], [(0, 0, 0)] * 4)
                self.assertEqual([cpu.word(b + 10) for b in range(0x1948, 0x19C8, 32)], [29, 285, 541, 797])
        self.assertEqual(motion, [(224, 287, 1024, 0xFC00, 64, 192), (273, 238, 0xFC00, 1024, 104, 152),
                                  (256, 256, 0xFC00, 1024, 104, 152)])
        self.assertEqual(commands, [(2, 5, 31), (2, 41, 31), (2, 88, 31), (14, 5, 32)])
        self.assertEqual((values(cpu, 0xD2, 3), cpu.byte(0x1F81)), ((4, 0, 0), 0))

    def test_9604_only_high_nibbles_skip_last_hold_before_decrement(self):
        for key in (0, 15, 0xF0, 0xF00, 0x1000, 0x8000):
            cpu, calls, hooks = self.card(4)
            cpu.put(0x1F7F, 1)
            cpu.put(0xD3, 20)
            cpu.put(0xD7, 120)
            cpu.put(0xA7, key, 2)
            cpu.run(0x809579, hooks=hooks)
            skip = bool(key & 0xF0F0)
            self.assertEqual((cpu.byte(0xD3), cpu.byte(0xD7)), (22, 120) if skip else (20, 119))
            self.assertEqual(bool(calls), skip)
            if skip:
                cpu.run(0x809579, hooks=hooks, limit=30000)
                self.assertEqual((cpu.byte(0xD2), cpu.byte(0x1F81)), (4, 3))

    def test_a676_scene_setup_a6bf_worker_and_a89d_second_scene(self):
        cpu = self.probe()
        cpu.put(0x39, 2)
        cpu.put(0x1F9A, 16)
        # Inject milestones at scene waits. Include one nonmatching value
        # before 2 and 9. Neither test is an at-least comparison.
        sequence = ([0, 0, 3, 2, 3, 4, 5, 0, 6] + [7] * 120 + [10] + [9] * 16 +
                    [12] + [12] * 31 + [13, 0] + [0] * 62 + [1, 0])
        seen, palettes, layouts = [], [], []

        def service(p):
            site = p.trace[-1]
            if site == 0x80A6F9:
                self.assertEqual((p.word(0x40), p.word(0x42)), (0x101, 0xB0A7))
                p.put(0x40, 0)
            if site in (0x80A6A9, 0x80A89A):
                layouts.append((p.byte(0x1F7A), p.d))
            if site == 0x80A7F3:
                palettes.append((len(seen), p.y, p.m, p.ix))
            if site == 0x80A94B:
                self.assertEqual(p.d, 0)
                seen.append((p.byte(0xE69), p.byte(0xE6A), p.byte(0x1F3C), p.word(0x1E4D),
                             p.byte(0xCB), p.byte(0x1F32), p.byte(0x1F35)))
                p.put(0x1F3C, sequence[len(seen)])

        hooks = dict.fromkeys((0x80B301, 0x828011, 0x808995, 0x80BAD7, 0x80B584, 0x80B58D,
                               0x80810C, 0x808100, 0x80B5E6, 0x80B5F4, 0x80D585), service)
        cpu.run(0x808C64, hooks=hooks, limit=150000)
        self.assertEqual((cpu.pc, cpu.d, cpu.db, cpu.s, cpu.m, cpu.ix), (0x808C84, 0, 0x86, 0x1FF, 8, 8))
        self.assertTrue({0x80A676, 0x80A6BF, 0x80A89D, 0x80A961, 0x80A91B} <= set(cpu.trace))
        self.assertEqual(layouts, [(35, 0), (36, 0)])
        self.assertEqual(palettes, [(38 + 30 * n, 0x176 + 2 * n, 16, 16) for n in range(4)])
        self.assertEqual([row[1] for row in seen], [0, 22, 22, 24, 26, 14, 16, 2] + [4] * 120 + [6] * 17 +
                         [8] + [10] * 31 + [12, 18] + [20] * 64)
        self.assertEqual([row[3] for row in seen[129:146]], list(range(256, 127, -8)))
        self.assertEqual([row[4] for row in seen[146:178]], list(range(31, -1, -1)))
        self.assertEqual(seen[178][3:], (0, 0, 143, 0))
        self.assertEqual(seen[179][3:], (0, 0, 144, 1))
        pulse = list(range(1, 16)) + list(range(14, -1, -1)) + [1]
        self.assertEqual([row[4] for row in seen[180:-1]], [v for v in pulse for _ in range(2)])
        self.assertEqual((seen[-1][:3], cpu.byte(0xE9D), cpu.byte(0x39)), ((4, 20, 1), 1, 4))
        self.assertEqual((cpu.word(0x60), cpu.word(0x62)), (0, 0xE6C7))

    def test_a676_any_held_bit_selects_exit_after_the_substep_and_before_scan(self):
        for bit in range(16):
            cpu = self.probe(d=0xE68)
            cpu.put(0xE69, 2)
            cpu.put(0xE6A, 22)
            cpu.put(0x1F3C, 2)
            cpu.put(0xA7, 1 << bit, 2)
            cpu.run(0x80A719, stop=(0x80A931,))
            self.assertEqual((cpu.pc, cpu.d, cpu.byte(0xE69), cpu.byte(0xE6A)), (0x80A931, 0xE68, 4, 24))
            self.assertEqual(values(cpu, 0xB72, 4), (0x89, 0, 0xF6, 4))

    def test_a676_progress_windows_of_both_real_tasks_without_input(self):
        for selector, marks, total in (
            (0x8F, (1, 963, 1025, 1117, 1159, 1344, 1496, 1641, 1864, 2003, 2304, 2336, 2598), 2599),
            (0x90, (3672,), 3673),
        ):
            cpu = self.probe(a=selector)
            cpu.run(0x80E9EE)
            cpu.put(0x1F35, int(selector == 0x90))
            ticks, progress = 0, []

            def wait(p):
                nonlocal ticks
                site = p.trace[-1]
                if site == 0x80E98E:
                    progress.append((p.byte(0x1F3C), ticks))
                ticks += ((p.a & 255) or 256) if site in (0x80E7AE, 0x80E955) else 1
                # Assume the inline queue drains at each yield.
                p.put(0xA4, 0)

            cpu.run(0x80E6C7, hooks={0x808100: wait, 0x80810C: wait}, stop=(0x8080F8,), limit=150000)
            self.assertEqual(progress, list(enumerate(marks, 1)))
            self.assertEqual((cpu.pc, ticks, cpu.byte(0x60), cpu.byte(0x1F3C), cpu.byte(0x1F3D)),
                             (0x8080F8, total, 0, 0, 1))


if __name__ == "__main__":
    unittest.main()
