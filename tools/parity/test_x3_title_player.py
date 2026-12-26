"""X3 USA. Title cursor, acceptance shot and the helmet resource gate.

Enter the relevant main-task sections on a real scheduler stack. Reuse the
reset and queue fixtures, including serial auxiliary grants and CX4 responses,
from test_x3_boot_tail. Title inputs here are direct $AD bytes. The two
resource gates run separately on the same checkpoint fields. No video frame,
full menu navigation, graphics content or device timing is inferred.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x3_boot_tail import Count, Startup


class Milestones(Count):
    """Retain the short caller path and the instruction count for long jobs."""
    def clear(self):
        super().clear()
        self.steps = []

    def append(self, pc):
        super().append(pc)
        if pc in (0x008108, 0x008307, 0x008309, 0x00816E, 0x008E83, 0x008E9C, 0x008EB3,
                  0x008EEA, 0x008EFA, 0x008EFF, 0x008F1D, 0x008F23, 0x00A22A, 0x00A22F,
                  0x00A242, 0x00A24A, 0x00A24F, 0x00A255, 0x00A258):
            self.steps.append(pc)


class Visit(list):
    @property
    def last(self):
        return self[-1] if self else 0


def scheduled(image, entry):
    """Set slot zero to the selected section after installing the boot copies."""
    p = Startup(image, False)
    p.db = 6
    p.s = p.word(0x068067)
    p.trace = Milestones()
    p.run(0x008016, stop=(0x008047,), limit=6000)
    for slot in range(0, 0x70, 16):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.put(0x30, 1)
    p.put(0x32, entry, 2)
    return p


def title_visit(p, keys, *, stop=()):
    # Consume the previous menu packet. Use no additional input processing.
    p.put(0xA5, 0)
    p.put(0xAD, keys)
    p.run(0x008E14, stop=stop, limit=20000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3TitlePlayerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_invalid_configuration_defers_thirty_grants_after_defaults(self):
        for valid in (False, True):
            p = scheduled(self.image, 0x82B4)
            if valid:
                for i in range(27):
                    p.put(0x7EFFC0 + i, p.byte(0x06E0E3 + i))
            p.run(0x0080FB, stop=(0x00830C,), limit=30000)
            self.assertEqual((p.trace.steps.count(0x008108), p.byte(0x09CB)), (1, 1) if valid else (31, 31))
            self.assertEqual([pc for pc in p.trace.steps if pc != 0x8108],
                             [] if valid else [0x8307, 0x8309, 0x816E])
            self.assertEqual((p.s, p.db, p.d, p.m, p.ix), (0x013F, 6, 0, 8, 8))
            self.assertTrue(all(p.byte(0x7EFFC0 + i) == p.byte(0x06E0E3 + i) for i in range(27)))

    def test_choice_precedence_queue_coordinates_wrap_and_simultaneous_start(self):
        for before in range(3):
            for move, shift in ((0, 0), (4, 1), (8, -1), (0x20, 1), (0x24, 1), (0x2C, -1)):
                for accept in (0, 16):
                    p = Probe(self.image, db=6)
                    p.put(0x39, 2)
                    p.put(0x3B, 9)
                    p.put(0x3C, before)
                    p.put(0x09E0, 0x12AB, 2)
                    title_visit(p, move | accept, stop=(0x008F81,))
                    selection = (before + shift) % 3
                    self.assertEqual((p.byte(0x3C), p.word(0x09E0), p.byte(0xA5)),
                                     (selection, 0x12A6 + 16 * selection if move else 0x12AB, 74 if move else 0))
                    if move:
                        self.assertEqual((p.word(0x09A2), p.byte(0x09D3)), (0x001C, 2))
                        self.assertEqual(p.word(0x10), p.word(0x068DBA + selection * 2))
                        self.assertEqual([(p.byte(i), p.word(i + 1), p.byte(i + 3))
                                          for i in (0x0600, 0x061A, 0x0630)],
                                         [(128, 0x0A8A, 22), (128, 0x0ACA, 18), (128, 0x0B0A, 22)])
                    self.assertEqual((p.pc, p.byte(0x39), p.byte(0x3B), p.byte(0x0A31)),
                                     (0x8F80, 4, 60, 8) if accept else (0x8F81, 2, 240 if move else 9, 0))

    def test_title_player_fires_before_acceptance_countdown_and_early_exit(self):
        p = scheduled(self.image, 0x8E5D)
        p.put(0x39, 2)
        p.run(0x0080FB, stop=(0x008F35,), limit=700000)
        self.assertEqual([pc for pc in p.trace.steps if pc != 0x8108],
                         [0x8E83, 0x8E9C, 0x8EB3, 0x8EEA, 0x8EFA, 0x8EFF] + [0x8F1D, 0x8F23] * 4)
        self.assertEqual(p.tasks, [0xB1FC])
        self.assertEqual([job[0] for job in p.jobs], [15, 1, 19, 20, 15, 19])
        self.assertEqual((p.byte(0x1FAE), p.byte(0x1FB5), p.word(0x09D8), p.word(0x09DA),
                          p.word(0x09DD), p.word(0x09E0), p.byte(0x09FF), p.byte(0x09E9)),
                         (0, 0, 0x0200, 0x0200, 32, 166, 30, 0x72))
        self.assertEqual((p.word(0x1E5D), p.word(0x1E60), p.word(0x1F22), p.byte(0x3B),
                          p.byte(0x0D22), p.word(0x72)), (0, 0, 0x0408, 255, 7, 0x8675))
        p.x = 0x40
        p.auxiliary(0x40)
        self.assertEqual((p.byte(0x70), p.byte(0xB4)), (0, 15))
        p.trace, p.writes = Visit(), []
        for index, key, skip in ((0, 16, 0), (1, 20, 1), (2, 24, 5)):
            q = deepcopy(p)
            title_visit(q, key)
            y = 166 + index * 16
            self.assertEqual((q.byte(0x3C), q.word(0x09E0), q.byte(0x0A31),
                              q.word(0x10D8), q.byte(0x3B)), (index, y, 8, 0, 60))
            for t in range(1, (skip or 60) + 1):
                title_visit(q, 16 if t == skip else 0)
                order = (0x8FA9, 0x8FAF, 0x8FB2, 0x8FB5, 0x8FBA, 0x8FC1)
                self.assertEqual(tuple(pc for pc in q.trace if pc in order), order)
                self.assertEqual((q.byte(0x3A), q.byte(0x3B), q.byte(0x0A31), q.pc),
                                 (0, 0 if t == skip else 60 - t, 0, 0x8FCC))
                if t <= 36:
                    self.assertEqual((q.word(0x10D8), q.word(0x10E2), q.word(0x10DD), q.word(0x10E0)),
                                     (0x0201 if t < 36 else 0x0801, 3, 46 + 8 * max(0, t - 5), y - 4))
                elif t == 37:
                    self.assertEqual(q.word(0x10D8), 0)
            title_visit(q, 0)
            self.assertEqual((q.byte(0x3A), q.byte(0x70), q.word(0x72)), (1, 1, 0x8687))
            title_visit(q, 0)
            self.assertEqual(q.pc, 0x8FDC)
            q.x = 0x40
            q.auxiliary(0x40)
            self.assertEqual((q.byte(0x70), q.byte(0xB4)), (0, 0x80))
            title_visit(q, 0, stop=(0x8FF2, 0x8FFE, 0x9031))
            self.assertEqual((q.pc, q.word(0x09D8), q.word(0x09DD), q.word(0x09E0)),
                             ((0x8FF2, 0x8FFE, 0x9031)[index], 0, 0, 0))

    def test_hardware_map_buffer_fill_then_twelve_short_rows_for_both_call_forms(self):
        for entry, m, ix in ((0xA4B9, 16, 8), (0xA4BD, 8, 16)):
            p = Probe(self.image, db=6, d=0x1200, m=m, ix=ix, p=C | V | N)
            p.put(0x7FCFFF, 0xAB)
            p.put(0x7FE000, 0xCD)
            p.run(entry, limit=15000)
            self.assertEqual((p.trace.count(0xA4C5), p.trace.count(0xA4DF)), (2048, 144))
            self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix, p.p & (N | Z | V | C)),
                             (0x2090, 0xD8, 0, 0x1200, 6, 8, 8, Z))
            self.assertEqual((p.byte(0x7FCFFF), p.byte(0x7FE000), p.word(0), p.word(2)),
                             (0xAB, 0xCD, 0x0300, 0))
            targets = [(a, v) for a, v in p.writes if 0x7FD000 <= a < 0x7FE000]
            self.assertEqual(targets[:4096], [(0x7FD000 + i + j, 2 * j)
                                               for i in range(4094, -1, -2) for j in (0, 1)])
            self.assertEqual(targets[4096:], [(0x7FD000 + row * 64 + col * 2 + j, value)
                                               for row in range(12) for col in range(12)
                                               for j, value in enumerate((12 * row + col, 32))])

    def test_resource_gate_all_stage_bytes_and_inherited_y_at_the_latch(self):
        # Here the worker calls record selector and order only. The next
        # control grants every scan on representative original rows.
        ordinary = (0x66, 0, 0x32, 0x66, 0x74, 0, 0, 0, 0, 0, 0x74, 0x74, 0, 0, 0)
        for stage, key in enumerate(ordinary):
            for complete in (0, 2):
                for helmet in (0, 1):
                    for resource in (0, 3):
                        p = Probe(self.image, db=6)
                        p.put(0x1FAE, stage)
                        p.put(0x1FE1, complete)
                        p.put(0x1FD1, helmet)
                        p.put(0x1F18, resource)
                        requests = []
                        p.run(0xA223, stop=(0xA25B,), hooks={0xB47A: lambda q: requests.append(q.y),
                                                               0x8162: lambda q: None})
                        if complete:
                            self.assertNotIn(0x00A22A, p.trace)
                            expected = [0x66]
                        elif helmet and not resource and stage in (*range(1, 8), 14):
                            expected = [0x98, 0xCE]
                        else:
                            expected = [key] if key else []
                        self.assertEqual(requests, expected)
                        self.assertEqual(p.trace.count(0x00A258) + p.trace.count(0x00A245), len(expected))

    def test_checkpoint_workers_and_later_helmet_request_use_different_indexes(self):
        intro = [(0x0F, 2560, 0x0100)]
        special = [(0xA6, 64, 0x0080), (0x39, 1056, 0x6300)]
        for stage, cp, complete, resource, jobs, action, next_key in (
                (7, 0, 0, 0, special, 0x78, 0xA6), (8, 0, 0, 0, [], 0x78, 0xA8),
                (14, 0, 0, 0, special, 0, None), (14, 1, 0, 4, [], 0, None),
                (7, 0, 2, 0, [(0x83, 736, 0)], 0, None)):
            p = scheduled(self.image, 0xA1C9)
            p.put(0x1FAE, stage)
            p.put(0x1FB5, cp)
            p.put(0x1FD1, 1)
            p.put(0x1FE1, complete)
            p.run(0x80FB, stop=(0x00A25B,), limit=100000)
            self.assertEqual((p.byte(0x1F18), p.s), (resource, 0x013F))
            self.assertEqual(p.jobs, [[which, size] for which, size, dest in intro + jobs])
            self.assertEqual(p.dma, [(0x7F0000, size, dest) for which, size, dest in intro + jobs])
            self.assertEqual(0x00A22A in p.trace.steps, not complete)
            self.assertEqual(0x00A242 in p.trace.steps, jobs == special)
            # Enter the separate player gate on the same fields. This cuts
            # out intervening gameplay and the rest of the stage load.
            p.d = 0x09D8
            p.put(0xF2, 0xEF)
            p.run(0x04A81C, limit=3000)
            self.assertEqual((p.d, p.word(0x09DA)), (0x09D8, action))
            self.assertEqual(p.byte(0x1FE1), 2 if action else complete)
            self.assertEqual((p.word(0x40), p.word(0x42)), (0x0101, 0xB51C) if next_key else (0, 0))
            if next_key:
                self.assertEqual(p.byte(0xF2), next_key)
            else:
                self.assertEqual(p.byte(0xF2), 0 if not resource and not complete else 0xEF)
