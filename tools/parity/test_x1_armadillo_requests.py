"""Armadillo's two request maps and the independent ball script on X1 USA."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x1_armadillo import BOSS


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X1"), "Approved X1 USA image required")
class Requests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def check_request(self, lost, request, width, facing, selector):
        ball = request == 11
        assembly, directory = (99, 0xAFCE13) if ball else (98, 0xAFCCB8)
        mode = C | N if facing else V | Z
        p = Probe(self.image, d=BOSS, db=0x86, a=0xB100 | request,
                  x=0x14, y=0x20, m=width, ix=width, p=mode)
        attr = (64 if facing else 0) | 0xAC | int(ball)
        p.put(BOSS + 17, attr)
        p.put(BOSS + 24, 0xFF)
        p.put(BOSS + 51, lost)
        p.put(BOSS + 19, 1)
        prior = p.p
        cursor = directory + p.word(directory + selector * 2)
        observed = []
        data = p._data

        def watch(name, kind, arg, pc):
            if pc in (0x83B9D7, 0x848F1C, 0x848F24, 0x848F34, 0x848F3C, 0x848F42, 0x848F47):
                self.assertEqual(name, "LDA")
                observed.append((pc, p._effective(kind, arg), p.m, p.ix, p.db))
            return data(name, kind, arg, pc)

        p._data = watch
        p.run(0x83B9C8)
        table = 0xAFA000 + 3 * assembly
        reads = [] if ball else [(0x83B9D7, 0x86C95D + request + 11 * bool(lost), 8, 8, 0x86)]
        reads.extend([(0x848F1C, table, 16, 16, 0x86), (0x848F24, table + 2, 8, 16, 0x86),
                      (0x848F34, directory + selector * 2, 16, 16, 0xAF),
                      (0x848F3C, cursor, 8, 8, 0xAF), (0x848F42, cursor + 1, 8, 8, 0xAF),
                      (0x848F47, cursor + 2, 8, 8, 0xAF)])
        self.assertEqual(observed, reads)
        self.assertEqual((p.p, p.d, p.db, p.s), (prior, BOSS, 0x86, 0x1FF))
        self.assertEqual((p.byte(BOSS + 17), p.byte(BOSS + 22), p.byte(BOSS + 24)),
                         (attr & ~1 if ball else attr | 1, assembly, 64 if ball else 0))
        self.assertEqual((p.word(BOSS + 20), p.byte(BOSS + 19), p.byte(BOSS + 15), p.byte(BOSS + 23)),
                         (cursor & 65535, p.byte(cursor), p.byte(cursor + 1), p.byte(cursor + 2) | 128))

    def test_only_the_nineteen_reviewed_bytes_and_both_ball_paths(self):
        for lost in (0, 1, 128):
            selectors = (0, 1, 4, 2, 3, 4, 5, 6) if lost else (7, 1, 11, 9, 10, 11, 12, 22, 13, 15, 14)
            for width in (8, 16):
                for facing in (0, 1):
                    for request, selector in [*enumerate(selectors), (11, 0)]:
                        with self.subTest(lost=lost, request=request, width=width, facing=facing):
                            self.check_request(lost, request, width, facing, selector)

    def test_same_idle_request_reloads_without_waiting_for_timer(self):
        p = Probe(self.image, db=0x86, d=BOSS)
        p.run(0x83B9C8)
        self.assertEqual((p.word(BOSS + 20), p.byte(BOSS + 19)), (0xCD3C, 20))
        p.put(BOSS + 19, 8)
        p.a = 0
        p.run(0x83B9C8)
        self.assertEqual((p.word(BOSS + 20), p.byte(BOSS + 19)), (0xCD3C, 20))
        self.assertEqual(p.trace.count(0x848F07), 1)
