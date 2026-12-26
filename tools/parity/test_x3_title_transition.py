"""X3 opening to attract playback, following the original scheduler code on a bounded grant schedule.

The IRQ source is external. Give the program the even and odd halves of
the installed handler on each main grant while the opening vector is live.
Supply one sample per CX4 line as a device fixture. Never use these counts
to predict elapsed video frames. See linux_x3_attract_intro for the clock.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x3_attract_entry import Opening, asm
from native_probe import Probe


class Logo(Opening):
    def __init__(self, image, *, old_top, clock, seed, state):
        super().__init__(image)
        self.put(0x39, 4)
        self.put(0x1F18, 0xFF)
        self.put(0xD6, old_top, 2)
        self.put(0x09CC, clock)
        self.put(0x09D6, seed, 2)
        self.put(0x7F8400, state)
        self.irq = []
        self.d6_writes = []
        self.returns = []
        self.video = []
        for i in range(54):
            self.put(0x6600+8*i, 1)

    def _write(self, address, value, bits):
        for i in range(bits//8):
            if self._address(address+i) in (0x7E00D6, 0x7E00D7):
                self.d6_writes.append((self.trace[-1], (address+i)&65535, value >> (8*i) & 255))
        super()._write(address, value, bits)

    def interrupts(self):
        cpu = Probe(self.image, db=self.db, d=self.d, s=self.s-4)
        cpu._ram = self._ram
        cpu.put(0x4211, 128)
        cpu.put(0x4212, 64)
        cpu.put(0x4218, 0, 2)
        cpu.put(0x421A, 0, 2)
        for _ in range(2):
            before = (cpu.byte(0x1FDC), cpu.byte(0x1FDD), cpu.byte(0xA1))
            cpu.run(0x7E24AE, stop=(0x7E2539,), limit=400)
            self.irq.append((*before, cpu.byte(0x1FDD), cpu.byte(0xA1)))

    def byte(self, address):
        if (self.pc == 0x8106 and address & 65535 == 0x09CE and self.isolated is None
                and self.word(0x1FF8) == 0x24AE and self.byte(0x1FFA) == 0x7E):
            self.interrupts()
        return super().byte(address)

    def __contains__(self, pc):
        if pc == 0x8869 or pc == 0x89EC:
            self.returns.append((tuple(self.byte(a) for a in range(0x38, 0x3D)),
                                 self.byte(0x1FAE), self.byte(0x1F18), self.word(0xD6),
                                 self.byte(0x09CC), self.word(0x09D6), self.byte(0x7F8400)))
        if pc == 0x897C:
            self.video.append(tuple(self.word(a) for a in (0xB5, 0xB7, 0xB9, 0xBB, 0xC1, 0xC9)))
        return pc == 0x89EC


def logo_path(image, old_top=0x55ED, clock=0xC8, seed=0x28EE, state=0x50):
    p = Logo(image, old_top=old_top, clock=clock, seed=seed, state=state)
    p.run(0x8864, stop=p, limit=1600000, hooks=p.hooks)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class OpeningTransition(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_the_three_selector_offsets_and_the_opening_family_converge_at_the_loader(self):
        p = logo_path(self.image)
        self.assertEqual((p.pc, p.db, p.s, p.d, p.m, p.ix), (0x89EC, 6, 0x13B, 0, 8, 8))
        self.assertEqual(p.jobs, [(16, 0xB1FC), (16, 0x9668)])
        self.assertEqual(p.returns, [
            (modes, 17, 0, 0x55FF, 0xC8, 0x28EE, 0x50)
            for modes in ((0, 4, 2, 0, 0), (4, 0, 0, 0, 0), (0, 4, 4, 0, 0), (0, 6, 0, 0, 0))])
        self.assertEqual(p.d6_writes, [(0x8928, 0xD6, 0xFF)])
        self.assertEqual(p.video, [(0, 256, 0, 256, 0x1213, 0x6302)])
        self.assertEqual([(a, x) for a, x in p.writes if a in (0x62107, 0x62108)],
                         [(0x62107, 0x52), (0x62108, 0x5A)])
        self.assertEqual((p.word(0x06F409), p.byte(0x06F571)), (0xF571, 0x43))
        checks = (0x8913, 0x891E, 0x8935, 0x8944, 0x897C, 0x89A8, 0x89BE, 0x89D0, 0x078000,
                  0x0780CC, 0x0780E4, 0x07841F, 0x0780EA, 0x0780F5, 0x078111, 0x07814F,
                  0x078165, 0x07816E, 0x89E0)
        self.assertEqual([p.trace.count(pc) for pc in checks],
                         [3, 1, 1, 1, 1, 1, 150, 1, 1, 48, 48, 48*54, 48, 48, 1, 163, 126, 1, 1])
        self.assertEqual(p.irq, [(i, 1, int(i<2), 1-i%2, int(i==0)) for i in range(96)])
        self.assertEqual((p.word(0x1FF8), p.byte(0xD55)), (0x23C0, 1))

    def test_busy_reads_do_not_repeat_the_worker_or_replace_both_camera_bytes(self):
        for busy, high in ((0, 0), (1, 4), (2, 128), (255, 255)):
            p = Probe(self.image, db=6, p=1)
            p.put(0x3A, 0)
            p.put(0xD6, high*256+7, 2)
            p.put(0x1F18, 0xA5)
            p.put(0x4210, 0x82)
            p.put(0xB4, 0x0E)
            grants = []

            def grant(q):
                grants.append(q.byte(0x40))
                if len(grants) > busy:
                    q.put(0x40, 0)

            p.run(0x8913, stop=(0x893F,), limit=1900, hooks={
                0xB1E0: lambda q: q.put(0x40, 1), 0x8162: grant})
            self.assertEqual((p.pc, p.m, p.ix, p.y, p.db, p.d), (0x893F, 8, 8, 0x46, 6, 0))
            self.assertEqual(grants, [1]*(busy+1))
            self.assertEqual((p.trace.count(0x8932), p.trace.count(0x893B)), (1, busy+1))
            self.assertEqual((p.byte(0xB4), p.byte(0x3A), p.word(0xD6), p.byte(0x1FAE), p.byte(0x1F18)),
                             (0x8E, 2, high*256+255, 17, 0))
            self.assertIn((0x62100, 0x8E), p.writes)


if __name__ == "__main__":
    unittest.main()
