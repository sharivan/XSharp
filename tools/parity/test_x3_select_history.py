"""X3 USA Stage Select to the optional stage six presentation.

Supply the menu admission flag, the entry phase, inventory and discrete
button edges. Pass --complete for two extra owned-weapon routes. The real scheduler runs the loader and scripts. CX4 ports
provide storage only and no graphics, sound or device output is retained.
"""
from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_resource_streams as streams
from native_probe import C, Probe
from test_x3_gauntlet_history import SECOND, digest
from test_x3_stage_preview import Preview


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")
HISTORY = ("f87ccde5c41bb42196c13ad1c061f3eb97a16a53401ef8a42c56bfa4a16c097a",
           "f4f9a1c4eca062e3f2df0f42d6b115e9c8249f192fa3b04fd0ee72a9cafa4e3e")


class Select(Preview):
    def __init__(self, image, edges):
        super().__init__(image)
        self.run(0x00D8BF, limit=1500)
        self.edges = edges
        self.buttons = []
        self.total = Counter()
        self.branch = []
        self.presets = []
        self.menu = None
        self.entry_reads = []
        self.mode = []
        self.exit_steps = []
        self.raw_cursor = []
        self.cursor_init = []
        self.last = None

    def _write(self, addr, value, bits):
        if addr in SECOND:
            self.total[self.grants, self.byte(0x98), self.trace[-1]] += 1
        super()._write(addr, value, bits)

    def drain(self):
        super().drain()
        if self.grants == 2:
            self.menu = digest(self), digest(self, SECOND)

    def __contains__(self, pc):
        if pc == 0x00C44A:
            key = self.edges.get(self.grants, 0)
            self.buttons.append((self.grants, self.byte(0x1E81), self.byte(0x1E82), self.byte(0x1FD6),
                                 self.byte(0x1EBF), self.byte(0x1E84), key))
            self.put(0xAD, key)
        elif pc == 0x00C268:
            self.branch.append((self.grants, self.byte(0x2C), self.byte(0x1E84), self.word(0xB5),
                                self.y, self.d, self.m, self.ix))
        elif pc in (0x00C28F, 0x00C296, 0x00C2A0, 0x00C2AA):
            x = None if pc == 0x00C296 else self.x
            self.presets.append((self.grants, x, self.y, self.d, self.db, self.m, self.ix))
        elif pc == 0x0380EA:
            self.cursor_init.append(self.grants)
        elif pc == 0x0380F6:
            self.raw_cursor.append(self.x)
        elif pc == 0x00C4AF:
            self.entry_reads.append((self.grants, self.x))
        elif pc == 0x00C522:
            self.exit_steps.append((self.grants, self.x))
        elif pc == 0x00BEE0 and self.byte(0xD3) == 4:
            # Use the earliest skippable state, after both transfer jobs.
            self.skip[self.grants] = 0x10
        elif pc == 0x00998C:
            state = self.byte(0xD1), self.byte(0xD2), self.byte(0xD3), self.byte(0x1FAE)
            if state != self.last:
                self.mode.append((self.grants, *state))
                self.last = state
        return super().__contains__(pc)

    def follow_select(self, cursor, inventory):
        """The owned-weapon controls set $1FB2.5 to bypass the separate all-eight display."""
        for addr, v in ((0x1FD3, 1), (0x1FD6, cursor), (0x1FD2, 32), (0x1FB2, 0x21 if inventory else 1),
                        (0xD0, 2), (0x30, 1), (0x7EFFC2, 0x20)):
            self.put(addr, v)
        self.put(0x7EFFC0, 0x8040, 2)
        self.put(0x32, 0x9987, 2)
        for i in range(8):
            if inventory & (1 << i):
                self.put(0x1FBC + 2 * i, 0x40)
        self._grants(2500000, dict.fromkeys((0x0083D5, 0x0084CA), lambda _: None))
        if any(self.calls.frames.values()):
            raise ValueError("Pending calls at step four")
        return self


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3SelectHistoryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_eighth_slot_threshold_changes_a_word_and_a_selector(self):
        for count in range(9):
            p = Probe(self.image, db=6)
            p.put(0x2C, count)
            p.put(0xB5, 0x45D9, 2)
            p.put(0x1E84, 8 - count)
            p.run(0x00C252, stop=(0x00C268,))
            self.assertEqual((p.pc, p.y, p.m, p.ix, p.p & C),
                             (0x00C268, 0xE0 if count == 8 else 0x40, 8, 8, C if count == 8 else 0))
            self.assertEqual((p.word(0xB5), p.byte(0x1E84)), (0x0100 if count == 8 else 0x45D9, 8 - count))

    def check_menu(self, p, owned, confirmation):
        full = owned == 8
        self.assertEqual((p.pc, p.db, p.d, p.m, p.ix, p.s), (0x00998C, 6, 0, 8, 8, 0x013F))
        self.assertEqual(p.menu, HISTORY)
        self.assertEqual(p.auxiliary[:6], [
            (2, 0x2E, 0xF529), (4, 0x72, 0xF5EF), (6, 0xE0, 0xF72C) if full else (6, 0x40, 0xF52F),
            (8, 0, 0xF4A5), (10, 0x20, 0xF505), (12, 0x7A, 0xF605)])
        self.assertEqual(p.workers[:6], [(2, 0x37, 0), (4, 0x61, 0), (6, 0xC4 if full else 0x3E, 0),
                                         (8, 0x0A, 0), (10, 0x0F, 0), (12, 0x5B, 0)])
        self.assertEqual(p.branch, [(6, owned, 0, 0x100 if full else 0, 0xE0 if full else 0x40, 0, 8, 8)])
        self.assertEqual(p.presets, [(14, x, y, 0x1E58, 6, 8, 16)
                                     for x, y in ((32, 28), (None, 24), (64, 246), (96, 2))])
        self.assertEqual(p.entry_reads, [(confirmation, 63 if full else 54)])
        self.assertEqual(p.exit_steps, list(enumerate([0] + [2, 4] * 8 + [6] * 30, confirmation + 1)))
        self.assertEqual(p.byte(0x1FD6), 63 if full else 54)
        self.assertEqual(p.total, {(2, 0x37, 0x00B7AC): 186, (2, 0x37, 0x00B7EB): 326})

    def test_move_right_down_confirm_then_consume_both_menu_intervals(self):
        self.assertEqual(streams.descriptor("X3", self.image, 0x37), (0x06F845, 0x20B70D, 0x5CE0))
        p = Select(self.image, {48: 1, 49: 4, 50: 16}).follow_select(0, 0)
        self.check_menu(p, 0, 50)
        self.assertEqual(p.buttons, [(48, 0, 255, 0, 1, 0, 1), (49, 9, 9, 0, 1, 0, 4),
                                     (50, 54, 54, 0, 1, 0, 16)])
        self.assertEqual(p.cursor_init, [48])
        self.assertEqual(p.raw_cursor, [9] + [54] * 48)
        self.assertEqual(p.jobs, [(110, 0x0891A2, 0x5F), (117, 0x0891A8, 0xD2)])
        self.assertEqual(p.stores, {(2, 0x37, 0x00B7AC): 40, (2, 0x37, 0x00B7EB): 24,
                                    (117, 0xD2, 0x00B7AC): 22, (117, 0xD2, 0x00B7EB): 42})
        self.assertEqual(p.publications[0], (116, 0x7F1400, 0x120, 0x7E00, HISTORY[0]))
        self.assertEqual(p.secondary, [(121, 0x7F20E0, 0x220, 0x6600, HISTORY[1])])
        self.assertEqual(p.finishes, [(122, 5, 0x2100)])
        self.assertEqual(p.skip_checks, [(156, 4, 16)])
        self.assertEqual(p.mode[-1], (188, 2, 4, 0, 6))
        self.assertEqual(p.byte(0x1FD5), 0)

    if COMPLETE:
        def test_owning_the_weapon_or_all_eight_skips_the_presentation(self):
            for inventory, grant, stage in ((8, 49, 6), (255, 56, 10)):
                with self.subTest(inventory=inventory):
                    p = Select(self.image, {grant: 16}).follow_select(54, inventory)
                    count = inventory.bit_count()
                    self.check_menu(p, count, grant)
                    self.assertEqual(p.buttons, [(grant, 63 if count == 8 else 54, 255, 54, 1, count, 16)])
                    self.assertEqual(p.cursor_init, [grant])
                    self.assertEqual(p.raw_cursor, [63 if count == 8 else 54] * 47)
                    self.assertEqual(p.mode[-1], (grant + 48, 2, 4, 0, stage))
                    self.assertEqual((p.jobs, p.stages, p.skip_checks, p.byte(0x1FD5)), ([], [], [], 1))
                    self.assertEqual((digest(p), digest(p, SECOND)), HISTORY)


if __name__ == "__main__":
    unittest.main()
