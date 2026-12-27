"""X3 USA optional stage presentation between admission and level setup.

The default scheduler sample selects one stage and tests the earliest skip.
Use --complete to also run all eight presentations with no skip. Device reads
and task grants follow test_x3_gauntlet_history. No art or sound is retained.
"""
from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x3_gauntlet_history import MASK, SECOND, TAIL, Staging, digest


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")
MASKS = (2, 64, 32, 1, 4, 8, 128, 16)


class Preview(Staging):
    """Start the scheduler at option evaluation. Keep observations at stable boundaries."""

    def __init__(self, image, skip=()):
        super().__init__(image)
        self.checkpoint = 0
        self.skip = dict(skip)
        self.changes = []
        self.previous = None
        self.auxiliary = []
        self.stages = []
        self.rows = []
        self.wait = []
        self.exit = []
        self.skip_checks = []
        self.colors = []
        self.reads = []
        self.dispatch = []
        self.copy = []
        self.requests = []
        self.steps = Counter()
        self.ends = []

    def __contains__(self, pc):
        if pc == 0x00998C:
            state = (self.byte(0xD2), self.byte(0xD3), self.byte(0xD4))
            if state != self.previous:
                self.changes.append((self.grants, *state, self.byte(0x0D4D)))
            self.previous = state
            return state[0] == 4
        if pc == 0x00BEE0:
            buttons = self.skip.get(self.grants, 0)
            self.put(0xA9, buttons)
            if buttons:
                self.skip_checks.append((self.grants, self.byte(0xD3), buttons))
        elif pc == 0x00B1E0:
            self.starts.append((self.grants, self.d, self.word(0x09DA), self.byte(0x1F18)))
            self.stages.append((self.grants, self.byte(0x1FAE), self.byte(0x1F18), self.byte(0x0D3E)))
        elif pc == 0x00B47A:
            self.auxiliary.append((self.grants, self.y, self.word(0x06F3C3 + self.y)))
        elif pc in (0x00BF7D, 0x00BF84, 0x00BF8B):
            self.colors.append((self.grants, self.y, self.d, self.db, self.m, self.ix))
        elif pc == 0x00BF37:
            self.copy.append((self.x, self.a & 255))
        elif pc == 0x00BF73:
            self.wait.append((self.grants, self.word(0x40)))
        elif pc == 0x00BED6:
            self.steps[self.x] += 1
        elif pc in (0x00BF32, 0x00BF6D, 0x00BF78, 0x00BF97, 0x00BF9B, 0x00BFA1):
            self.dispatch.append((self.grants, pc, self.d, self.db, self.m, self.ix, self.s))
        elif pc == 0x018129:
            self.requests.append((self.grants, self.byte(0), self.byte(1)))
        elif pc == 0x00C0F7 or pc == 0x00C156:
            self.reads.append((self.grants, self.word(0x0D24)))
        elif pc == 0x00C0FB:
            self.rows.append((self.grants, self.word(0x0D49), self.byte(0x0D2E), self.word(0x0D24)))
        elif pc == 0x00C1D6 and self.byte(0x0D4D) == 1:
            self.exit.append(self.grants)
        elif pc == 0x00C1ED:
            self.ends.append((self.grants, self.byte(0x1FAE), self.a & 255, self.d))
        elif pc == 0x009C28:
            raise ValueError("Stage setup should not yet have run")
        return super().__contains__(pc)

    def launch(self, stage):
        for a, v in ((0x1FAE, stage), (0x1FD2, 32), (0x1FB2, 1), (0xD0, 2), (0xD1, 2),
                     (0x30, 1), (0x7EFFC2, 0x20)):
            self.put(a, v)
        self.put(0x7EFFC0, 0x8040, 2)
        self.put(0x32, 0x9987, 2)
        # Tag the two overlong source intervals in the stage six presentation.
        for span in (TAIL, SECOND):
            for addr in span:
                self.put(addr, (addr ^ MASK) & 255)
        self.initial = digest(self), digest(self, SECOND)
        self._grants(4500000, dict.fromkeys((0x0083D5, 0x0084CA), lambda _: None))
        if any(self.calls.frames.values()):
            raise ValueError("Unbalanced task return after stage presentation")
        return self


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3StagePreviewTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_entry_masks_use_the_owned_bit_from_each_even_slot(self):
        for stage in range(15):
            for inventory in (0, 1, 2, 4, 8, 16, 32, 64, 128, 255):
                p = Probe(self.image, db=6)
                p.put(0x1FAE, stage)
                p.put(0x1FD5, 0xAA)
                for slot in range(8):
                    # Only bit 6 on the even byte may contribute.
                    p.put(0x1FBC + 2 * slot, 0xFFFF if inventory & (1 << slot) else 0xFFBF, 2)
                p.run(0x009A40)
                checked = 1 <= stage <= 8
                bypass = not checked or bool(inventory & MASKS[stage - 1])
                step = 4 if bypass else 2
                self.assertEqual((p.pc, p.a & 255, p.x, p.byte(0xD2), p.byte(0x1FD5)),
                                 (0x009A5C if bypass else 0x009A71, step, stage, step, int(bypass)))
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, 0, 6))
                self.assertEqual(0x00A49D in p.trace, checked)
                if checked:
                    self.assertEqual((p.byte(0), p.byte(1)), (inventory, inventory.bit_count()))
                    self.assertEqual(p.p & (N | V | Z | C),
                                     (V if inventory & 1 else 0) | (C if inventory == 255 else 0))

    def test_skip_gate_reads_the_state_after_dispatch_and_only_three_buttons(self):
        # Start after both pool passes. Sweep states and button bits independently.
        for state in range(0, 20, 2):
            for buttons in (0, 1, 2, 4, 8, 16, 32, 64, 128, 255):
                p = Probe(self.image, db=6)
                p.put(0xD3, state)
                p.put(0x0D4D, 90)
                p.put(0xA9, buttons)
                p.run(0x00BEE0, stop=(0x00BF00,))
                window = 4 <= state < 18
                accepted = window and buttons & 0xD0
                self.assertEqual(0x00BEEB in p.trace, window)
                self.assertEqual((p.byte(0xD3), p.byte(0x0D4D)), (18, 1) if accepted else (state, 90))
                self.assertEqual((p.pc, p.m, p.ix, p.d, p.p & (N | Z | C)),
                                 (0x00BF00, 8, 8, 0, Z | (C if state == 18 else 0)))

    def check_load(self, p, stage, resource, size, returned):
        self.assertEqual((p.pc, p.s, p.d, p.db, p.m, p.ix, p.byte(0x1FAE), p.byte(0x1F18), p.byte(0x1FD5)),
                         (0x00998C, 0x013F, 0, 6, 8, 8, stage, stage - 1, 0))
        self.assertEqual(p.auxiliary[:5], [(3, 0x20, 0xF505), (5, 0x38, 0xF54D), (7, 0x36, 0xF547),
                                           (9, 0xDE, 0xF726), (11, 0x20, 0xF505)])
        self.assertEqual(p.workers[:5], [(3, 0x0F, 0), (5, 0x60, 0), (7, 0x53, 0), (9, 0xB4, 0), (11, 0x0F, 0)])
        self.assertEqual([index for index, v in p.copy], [2, 1, 0])
        self.assertTrue(all(p.byte(0x7FCD90 + index) == v for index, v in p.copy))
        self.assertEqual(p.stages, [(13, 15, stage - 1, stage)])
        start = 0x089161 + 13 * (stage - 1)
        self.assertEqual(p.jobs, [(13, start, resource), (returned - 6, start + 6, 0xD2)])
        self.assertEqual(p.workers[5:7], [(13, resource, 0), (returned - 6, 0xD2, size)])
        self.assertEqual(p.finishes, [(returned - 1, stage - 1, size + 0xC20)])
        self.assertEqual(p.wait, [(g, 0x0102) for g in range(14, returned)] + [(returned, 0)])
        self.assertEqual(p.colors, [(returned, key, 0, 6, 8, 16) for key in (0x7E, 14, 0x1F6)])
        self.assertEqual(p.dispatch, [
            (5, 0x00BF32, 0, 6, 8, 8, 0x137), (13, 0x00BF6D, 0, 6, 8, 8, 0x137),
            (returned, 0x00BF78, 0, 6, 8, 8, 0x137), (returned, 0x00BF97, 0xD18, 6, 8, 8, 0x139),
            (returned, 0x00BF9B, 0, 6, 8, 8, 0x139), (returned, 0x00BFA1, 0xD18, 6, 8, 8, 0x139)])
        self.assertEqual(p.ends, [(p.grants, 15, stage, 0x0D18)])
        self.assertEqual(p.exit, [p.grants - 31])

    def test_stage_six_publishes_then_takes_the_first_allowed_skip(self):
        p = Preview(self.image, {58: 0xD0, 59: 0x10}).launch(6)
        self.check_load(p, 6, 0x5F, 0x14E0, 26)
        self.assertEqual(p.publications[0], (19, 0x7F1400, 0x120, 0x7E00, p.initial[0]))
        self.assertEqual(p.stores, {(20, 0xD2, 0x00B7AC): 22, (20, 0xD2, 0x00B7EB): 42})
        self.assertEqual(p.secondary, [(24, 0x7F20E0, 0x220, 0x6600, p.initial[1])])
        self.assertEqual(p.skip_checks, [(58, 2, 0xD0), (59, 4, 0x10)])
        self.assertEqual(p.steps, {0: 1, 2: 33, 18: 1})
        self.assertEqual(p.requests, [(59, 3, 5)])
        self.assertEqual((p.rows, p.reads), ([], []))
        self.assertEqual(p.changes, [(1, 2, 0, 0, 0), (26, 2, 2, 0, 0), (59, 2, 18, 0, 1), (91, 4, 0, 0, 0)])

    if COMPLETE:
        def test_all_eight_presentations_finish_without_input(self):
            # ID, expanded size, palette-resume grant, auxiliary data pointer,
            # descriptor selector, script address, subsequent read offsets.
            rows = (
                (0x23, 0x1B80, 27, 0,      0x52, 0x9BF3, (123,)),
                (0x5A, 0x1A00, 27, 0xF0DD, 0x61, 0x9BF5, (104,)),
                (0x59, 0x1DE0, 28, 0,      0x5B, 0x9BF7, (122,)),
                (0x99, 0x1A00, 27, 0xF34E, 0x92, 0x9BF9, (62, 70)),
                (0xCD, 0x1600, 26, 0xF5B0, 0xAE, 0x9BFC, (82,)),
                (0x5F, 0x14E0, 26, 0xF128, 0x68, 0x9BFE, (108,)),
                (0x1D, 0x1800, 26, 0,      0x25, 0x9C00, (110,)),
                (0x26, 0x1600, 26, 0xF23C, 0x79, 0x9C02, (130,)),
            )
            for stage, (resource, size, r, dynamic, key, script, times) in enumerate(rows, 1):
                with self.subTest(stage=stage):
                    p = Preview(self.image).launch(stage)
                    self.check_load(p, stage, resource, size, r)
                    first = r + 477
                    last = first + times[-1]
                    self.assertEqual(p.rows, [(first, dynamic, key, script)])
                    self.assertEqual(p.reads, [(first + dt, script + i) for i, dt in enumerate((0, *times))])
                    self.assertEqual(p.requests, [(r + 33, 3, 5), (r + 53, 5, 9), (r + 419, 0, 3)])
                    self.assertEqual(p.auxiliary[5:], [(r + 153, 0xC8, 0xF6E4), (last + 20, 0x36, 0xF547)])
                    self.assertEqual(p.changes, [
                        (1, 2, 0, 0, 0), (r, 2, 2, 0, 0), (r + 33, 2, 4, 0, 24), (r + 57, 2, 6, 0, 96),
                        (r + 155, 2, 8, 0, 31), (r + 188, 2, 10, 0, 255), (r + 443, 2, 12, 0, 31),
                        (r + 476, 2, 14, 0, 255), (first, 2, 14, 2, 31), (r + 510, 2, 14, 4, 255),
                        (last, 2, 14, 6, 20), (last + 22, 2, 16, 6, 31), (last + 55, 2, 18, 6, 90),
                        (last + 176, 4, 0, 0, 0)])


if __name__ == "__main__":
    unittest.main()
