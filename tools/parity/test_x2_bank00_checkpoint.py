"""X2 USA checkpoint and level setup probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank00Checkpoint(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_desert_underground_tracks_after_load_while_the_arena_holds(self):
        for point, mode, start in ((2, 2, (256, 256)), (3, 12, (0, 256))):
            p = self.probe()
            p.put(0x1FAD, 7)
            p.put(0x1FB4, point)
            p.run(0xE5E2)
            self.assertEqual((p.byte(0x1E99), p.word(0x1E9D), p.word(0x1EA0)), (mode, *start))
            for step in range(17):
                p.run(0xDEDC)
                target = (2600 + 16 * step, 2062 + 16 * step) if point == 2 else start
                self.assertEqual((p.word(0x1E9D), p.word(0x1EA0)), target)

    def test_short_reload_uses_camera_y_for_current_and_requested_top(self):
        # Each record has an independent top word at +20. The hub and
        # cocoon rematch have space above the entry viewport.
        for point, camera, minimum, maximum in ((1, 768, 512, 784), (2, 1280, 1024, 1280),
                                                (5, 1024, 1024, 1280), (8, 1792, 1792, 1808)):
            p = self.probe()
            p.put(0x1FAD, 12)
            p.put(0x1FB4, point)
            p.run(0xE5E2)
            self.assertIn(0xE609, p.trace)
            directory = 0x06A4C5
            checkpoints = directory + p.word(directory + 12 * 2)
            row = directory + p.word(checkpoints + point * 2)
            self.assertEqual(p.word(row + 20), minimum)
            self.assertEqual(tuple(p.word(a) for a in (0x1E60, 0x1E6A, 0x1E78)), (camera,) * 3)
            self.assertEqual((p.word(0x1E6C), p.word(0x1E7E)), (maximum, maximum))

    def test_9823_checkpoint_precedes_the_command_selector_and_its_single_exception(self):
        for stage in range(13):
            for mode in (0, 4):
                p = self.probe()
                p.put(0x1FAD, stage)
                p.put(0x1FAE, mode)
                p.put(0xD3, 1)
                p.put(0xD6, 0x100, 2)
                p.put(0x1E60, 0x100, 2)
                p.run(0x9785, stop={0x8465})
                special = (stage, mode) == (5, 4)
                self.assertEqual((p.pc, p.word(0xD2), p.d, p.m, p.ix, p.s), (0x8465, 2, 0, 8, 8, 0x1FF))
                self.assertEqual(p.a & 255, 0x2B if special else read(self.image, 0x06883A + stage, 1)[0])
                self.assertEqual((0x9843 in p.trace, 0x984C in p.trace), (special, not special))
                self.assertLess(p.trace.index(0xE65B), p.trace.index(0x9833))
                self.assertEqual(p.word(0x1E7C), 0x100)
                if stage == 1:
                    self.assertEqual((p.a & 255, p.word(0x9DD), p.word(0x9E0)), (0x12, 128, 480))

    def test_98b7_real_setup_and_ordinary_release_after_164_visits(self):
        p = self.probe()
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0x6620, 0)
        p.put(0xD0, 0x0402, 2)
        p.put(0xD2, 2)
        p.put(0x1FAD, 1)
        p.put(0x9D6, 0x634B, 2)
        requests = []
        write = p._write

        def observe_store(address, value, bits):
            # The header declares zero SRAM. Observe only this bus request without retaining it.
            if address == 0x700006:
                requests.append((p.trace[-1], value, bits))
                return
            write(address, value, bits)

        p._write = observe_store
        p.run(0x9785, limit=3000)
        self.assertEqual(requests, [(0x985F, 0x634B, 16)])
        self.assertEqual(read(self.image, 0xFFD8, 1), bytes(1))
        self.assertEqual((p.word(0xD2), p.word(0x70), p.word(0x72), p.byte(0x1CF8)), (0x0102, 0x0101, 0x864D, 1))
        visible = []
        for visit in range(1, 165):
            p.run(0x9785, limit=2500)
            self.assertEqual([pc for pc in p.trace if pc in (0xD008, 0xDDDC, 0xDEDC, 0xD25A)],
                             [0xD008, 0xDDDC, 0xDEDC, 0xD25A])
            self.assertEqual((p.d, p.db, p.m, p.ix, p.s, p.pc), (0, 6, 8, 8, 0x1FF, 0x98D5))
            self.assertEqual((p.word(0xD2), p.byte(0x1F39)), (0x0102, 0) if visit < 164 else (4, 1))
            if p.byte(0x1D06):
                visible.append(visit)
            if visit == 1:
                self.assertEqual((p.word(0x1D0C), p.byte(0x1D04), p.byte(0x1D0B)), (0xC7D1, 32, 2))
            if visit == 163:
                self.assertEqual((p.word(0x1D0C), p.byte(0x1D0B)), (0xC81C, 8))
        self.assertEqual(visible, list(range(34, 164)))
        self.assertEqual(len(requests), 1)
        self.assertEqual(p.byte(0x1CF8), 0)

    def test_98b7_zero_slot_releases_even_without_an_effect_visit(self):
        p = self.probe()
        p.put(0xD2, 0x0102, 2)
        p.put(0x1F39, 0xFF)
        p.run(0x9785, hooks={0xD25A: lambda c: None, 0xDDDC: lambda c: None, 0xDEDC: lambda c: None})
        self.assertNotIn(0x01EABF, p.trace)
        self.assertEqual((p.word(0xD2), p.byte(0x1F39), p.p & (N | Z)), (4, 0, Z))
        self.assertEqual(read(self.image, 0x98B7, 23), read(self.image, 0x8F56, 23))

    def test_9d98_resource_and_stage_selectors_order_the_initial_lists(self):
        cases = [(s, 0, 0) for s in range(13)] + [(12, 4, 0), (12, 5, 0), (12, 9, 0), (7, 3, 1), (7, 4, 0)]
        for stage, point, variant in cases:
            with self.subTest(stage=stage, point=point, variant=variant):
                p = self.probe()
                p.put(0x1FAD, stage)
                p.put(0x1FB4, point)
                p.put(0x1FB2, variant)
                p.put(0xC1, 0x55)
                p.put(0x1F1F, 0xFFFF, 2)
                p.put(0x7F83FF, 0xAA)
                p.put(0x7F8400, 0xBC)
                calls = []
                hooks = {0xAFB6: lambda c: calls.append(c.y), 0x815F: lambda c: calls.append("wait"),
                         0xA155: lambda c: calls.append("stage-five")}
                p.run(0x9D67, stop={0x9E66}, hooks=hooks, limit=2500)
                selected = [32, "wait"]
                if stage == 2:
                    selected += [0x68, "wait", 0x6E, "wait"]
                if stage in (3, 10) or (stage, point) == (12, 4):
                    selected += [0x6A, "wait", 0x22, "wait"]
                if stage == 4:
                    selected += [0x3A, "wait", 0x3C, "wait"]
                if stage == 5:
                    selected += ["stage-five"]
                if stage == 7 and variant == 0:
                    selected += [0x76, "wait", 0x74, "wait"]
                if stage == 8 or (stage, point) == (12, 9):
                    selected += [0x30, "wait", 0x32]
                self.assertEqual(calls, selected + ["wait"])
                if stage == 12:
                    self.assertEqual(p.byte(0x1F18), point)
                self.assertEqual((p.word(0x1F22), p.word(0x1F1F), p.byte(0xCF)), (0x400, 0, 1 if stage == 4 else 9))
                changed = stage in (2, 3, 5, 8, 10) or stage == 7 and not variant or stage == 12 and point in (4, 9)
                self.assertEqual((p.byte(0xC1), p.byte(0x7F83FF), p.byte(0x7F8400)), (19 if changed else 85, 0, 188))

    def test_9eee_common_tail_follows_the_conditional_second_camera_pass(self):
        for stage, point, resource, latch, shifted in ((0, 0, 0, 0, True), (0, 0, 1, 1, False), (1, 0, 0, 0, False),
                                                       (7, 2, 0, 0, False), (7, 3, 0, 1, True), (7, 4, 0, 0, True)):
            p = self.probe()
            p.put(0x1FAD, stage)
            p.put(0x1FB4, point)
            p.put(0x1F18, resource)
            p.put(0x1FB5, latch)
            p.put(0x1E9D, 0xFF80, 2)
            calls = []
            hooks = {0x018011: lambda c: calls.append(("descriptor", c.y)),
                     0x018000: lambda c: calls.append(("partial", c.x, c.y)),
                     0xAFB6: lambda c: calls.append(("list", c.y)),
                     0xB350: lambda c: calls.append(("second", c.word(0x1E9D))),
                     0x815F: lambda c: None, 0x87AF: lambda c: None, 0xE5E2: lambda c: None,
                     0xB83A: lambda c: calls.append("load"), 0xB347: lambda c: calls.append("first")}
            p.run(0x9E66, stop={0x9F14}, hooks=hooks)
            expected = [("descriptor", 0x60 + stage * 2), "load", "first", ("second", 0xFF80)]
            if shifted:
                expected.append(("second", 0x0080))
            self.assertEqual(calls, expected + [("partial", 16, 0), ("partial", 48, 64), ("list", 0),
                                                ("partial", 32, 28), ("descriptor", 160)])
            self.assertEqual((p.word(0x1E9D), p.pc, p.d, p.m, p.ix), (0xFF80, 0x9F14, 0, 8, 8))

    def test_9f14_both_registered_tasks_yield_at_least_once_and_are_serial(self):
        for first, second in ((1, 1), (3, 4)):
            p = self.probe()
            waits = []
            p.put(0x1E58, 0xFF)
            p.put(0x1E98, 7)

            def resume(cpu):
                slot = 0x40 if cpu.pc == 0x9F1A else 0x50
                self.assertIn(cpu.pc, (0x9F1A, 0x9F25))
                self.assertEqual(cpu.word(slot), 0x0101)
                self.assertEqual(cpu.word(slot + 2), 0xAD38 if slot == 0x40 else 0xB101)
                self.assertEqual(cpu.byte(0x90 - slot), 0)
                waits.append(slot)
                if waits.count(slot) == (first if slot == 0x40 else second):
                    cpu.put(slot, 0)  # Emulate independent task retirement, leaving the delay byte unchanged.

            tail = []
            hooks = {0x815F: resume, 0xB1B2: lambda c: tail.append("post"),
                     0xDB8B: lambda c: tail.append((c.byte(0x1E58), c.byte(0x1E98))),
                     0x87AF: lambda c: tail.append(("clear", c.x))}
            p.run(0x9F14, stop={0x815F}, hooks=hooks)
            self.assertEqual(waits, [0x40] * first + [0x50] * second)
            self.assertEqual(tail, ["post", (0, 8), ("clear", 0)])
            self.assertEqual((p.pc, p.word(0x40), p.word(0x50), p.s), (0x815F, 0x100, 0x100, 0x1FF))


if __name__ == "__main__":
    unittest.main()
