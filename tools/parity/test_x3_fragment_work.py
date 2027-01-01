"""X3 USA $02:FD23/$FD2B motion dispatch, excluding nested bodies."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3FragmentWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_pre_motion_state_and_caller_clocks(self):
        # Gravity low, signed velocity, limit, inside, ice and common
        # caller clocks. Run each with both direct page alignments.
        for gravity, vy, limit, inside, ice, common in (
            (48, 768, 0, True, (624, 588), (570, 534)),
            (48, 768, 255, True, (876, 810), (822, 756)),
            (48, 768, 256, True, (678, 636), (624, 582)),
            (48, 768, 4312, True, (678, 636), (624, 582)),
            (48, -256, 0, True, (646, 610), (646, 604)),
            (48, 0, 0, True, (686, 644), (686, 638)),
            (0, 768, 0, True, (600, 570), (600, 564)),
            (48, 768, 0, False, (634, 592), (540, 498)),
            (48, 0, 255, False, (948, 870), (908, 824)),
        ):
            for family, start, expected in ((0x37, 0x02FD23, ice), (0x2B, 0x02FD2B, common)):
                for d, clocks in zip((0x1818, 0x1900), expected):
                    with self.subTest(d=d, family=family, gravity=gravity, vy=vy, limit=limit, inside=inside):
                        p = Probe(self.image, d=d, db=6)
                        p.put(d, 0x101, 2)
                        p.put(d+8, 256, 2)
                        p.put(d+10, family)
                        p.put(d+12, limit, 2)
                        p.put(d+16, 255)
                        p.put(d+28, vy & 65535, 2)
                        p.put(d+30, 0x100 | gravity, 2)

                        def check(cpu):
                            cpu.p = (cpu.p & 0xFE) | int(not inside)

                        p.trace = PlayerTrace(p)
                        hooks = {0x02D58A: check, 0x02D6F8: lambda _: None, 0x04B94A: lambda _: None}
                        p.run(start, stop=(0x02FDE1, 0x02D928), hooks=hooks)
                        self.assertEqual(0x02FDE1 if inside else 0x02D928, p.pc)
                        self.assertEqual(clocks, sum(cost(*op, nxt) for op, nxt in
                                                     zip(p.trace.operations, p.trace[1:] + [p.pc])))
                        active = 0x41 if family != 0x37 and (gravity == 0 or vy <= 0) else 1
                        remaining = 255 if not inside and family == 0x37 else 0
                        self.assertEqual((active, 0, remaining), (p.byte(d), p.byte(d+16), p.byte(0x0A82)))
                        state = (255, 0, (-vy & 65535) >> 1) if limit == 255 else (256, limit, vy & 65535)
                        self.assertEqual(state, (p.word(d+8), p.word(d+12), p.word(d+28)))

    def test_short_release_resets_three_words_and_keeps_the_remaining_bytes(self):
        # Both fragment families jump here after failing the lifetime
        # test. Keep an aligned control beside the forty live pages.
        for page in (*range(0x1818, 0x1D18, 32), 0x1900):
            with self.subTest(page=page):
                p = Probe(self.image, d=page, db=6)
                for offset in range(32):
                    p.put(page + offset, offset + 1)
                p.trace = PlayerTrace(p)
                p.run(0x02D928)
                clocks = sum(cost(*op, nxt) for op, nxt in zip(p.trace.operations, p.trace[1:] + [p.pc]))
                self.assertEqual(202 if page & 255 else 184, clocks)
                self.assertEqual([0 if n in (0, 1, 2, 3, 14, 15) else n + 1 for n in range(32)],
                                 [p.byte(page + n) for n in range(32)])

    def test_global_release_precedes_the_mode_and_limit_checks(self):
        for mode in (0, 1):
            p = Probe(self.image, d=0x1818, db=6)
            p.put(p.d+1, mode)
            p.put(p.d+8, 256, 2)
            p.put(p.d+12, 255, 2)
            p.put(0x1F5F, 64)
            p.trace = PlayerTrace(p)
            p.run(0x02FD23, stop=(0x02D928,))
            self.assertEqual((255, 255, 0), (p.byte(0x0A82), p.word(p.d+12), p.byte(p.d+16)))
            self.assertEqual(150, sum(cost(*op, nxt) for op, nxt in zip(p.trace.operations, p.trace[1:] + [p.pc])))


if __name__ == "__main__":
    unittest.main()
