"""X3 title playback from selector zero through the first input.

Supply the title task at its transition and run the reset copy, the actual
header loader and a continuous outer loop. Queue consumption and grants
are immediate. Let each auxiliary slot retire on its own stack before
resuming the interrupted scan. Read back CX4 register writes as fixture
values. These simplifications preclude using the probe as a video clock.
"""
from copy import copy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_boot_tail import Retired
from test_x3_stage01_checkpoint import clear_outputs


class Opening(Probe):
    isolated = None

    def __init__(self, image):
        super().__init__(image, db=6)
        self.jobs = []
        self.run(0x8016, stop=(0x8047,), limit=7500)
        self.s = self.word(0x068067)
        for i in range(0, 0x70, 16):
            self.put(0x36+i, self.word(0x068067+i//8), 2)
        for address in range(0x6000, 0x6C00):
            self.put(address, 0)
        self.put(0x4210, 0x82)
        self.put(0x7F5E, 0)
        self.put(0x30, 3)
        self.put(0x39, 6)
        self.put(0x7EFFC7, 0)
        # The title leaves these bytes in place. State and seed are replaced
        # by the setup code, but the old clock survives until the first read.
        self.put(0x09CC, 0xC8)
        self.put(0x09D6, 10478, 2)
        self.put(0x7F8400, 80)
        self.hooks = dict.fromkeys((0x01804A, 0x01805B, 0x0083D5, 0x0084CA), lambda _: None)

    def _write(self, address, value, bits):
        reg = address & 0xFFFF
        if address >> 16 not in (0x7E, 0x7F) and (0x6000 <= reg < 0x6C00 or 0x7F40 <= reg <= 0x7FAF):
            self.put(address, value, bits//8)
        super()._write(address, value, bits)

    def aux(self, slot):
        worker = copy(self)
        worker.trace, worker.writes = [], []
        worker.ram_code, worker.executed, worker.branch_results = {}, {}, {}
        worker.isolated = slot
        self.jobs.append((slot, self.word(slot+0x32)))
        worker.run(0x813C, stop=Retired(worker), limit=2400000, hooks=self.hooks)
        if worker.pc != 0x811B:
            raise AssertionError("Worker did not retire")

    def byte(self, addr):
        if self.pc == 0x810F and addr == 0x30+self.x:
            if self.isolated is not None and self.x != self.isolated:
                return 0
            if self.isolated is None and self.x and super().byte(addr) == 1:
                self.aux(self.x)
        if self.pc == 0x8106 and addr & 65535 == 0x09CE:
            clear_outputs(self)
            return 1
        return super().byte(addr)


class Visits:
    """Observe the dispatcher return before the next scheduler yield."""

    def __init__(self, p):
        self.p = p
        self.visits = []
        self.path = []

    def __contains__(self, pc):
        if pc in (0x8BE1, 0x8C27, 0x8C65, 0x8C68, 0x8C6D, 0xA2CD, 0xA2D3, 0xA2DB,
                  0x8C73, 0x8C8B, 0x8C9C, 0xDED3, 0x8CA1, 0x8CB0, 0x8CBC, 0x8CCF,
                  0x8CFA, 0x8D1E, 0x8D20, 0x8D23, 0x8D26, 0x8D2B, 0x8D31, 0x8D33,
                  0x8D3D, 0x0588B2, 0x8D63):
            self.path.append(pc)
        if pc != 0x8869:
            return False
        p = self.p
        self.visits.append(dict(
            action=p.byte(0x9DA), hp=p.byte(0x9FF),
            path=self.path, phase=(p.byte(0x3B), p.byte(0x3C)), poses=[
                (s, p.byte(s+10), p.word(s+5), p.word(s+8))
                for s in (*range(0xD18, 0x1018, 64), *range(0x1818, 0x1C18, 32)) if p.byte(s)],
            camera=tuple(p.word(i) for i in (0xD6, 0x1E5D, 0x1E60, 0x1E7C)),
            player=tuple(p.word(i) for i in (0x9DD, 0x9E0)),
            banner=tuple(p.byte(i) for i in (0x1CF8, 0x1CF9, 0x1D02, 0x1F39)),
            setup=tuple(p.byte(i) for i in (0x1E6F, 0x1E64, 0x1E62, 0x1FB2)),
            playback=(p.byte(0x7F8400), p.byte(0x9CC), p.word(0xA0E), p.word(0x9D6))))
        self.path = []
        return len(self.visits) == 183


def entry_path(image):
    """Return CPU observations by outer dispatch visit, independent of elapsed video."""
    p = Opening(image)
    p.run(0x89EC, limit=800000, hooks=p.hooks)
    header = (p.word(0x7F8406), p.byte(0x1FAE), p.byte(0x7F840C), p.byte(0x7EFFC7))
    visits = Visits(p)
    p.run(0x8864, stop=visits, limit=2200000, hooks=p.hooks)
    return p, header, visits.visits


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class AttractEntry(unittest.TestCase):
    def test_title_loader_workers_preload_and_first_input(self):
        p, header, v = entry_path(asm.load_game("X3"))
        self.assertEqual(header, (0xF822, 0, 1, 1))
        self.assertEqual((len(v), p.byte(0x1FB5)), (183, 1))
        self.assertEqual(p.jobs, [(16, 0xB1FC), (32, 0xB5CC), (64, 0x8675)])
        self.assertEqual(v[0]["path"], [0x8BE1])
        self.assertEqual(v[1]["path"], [0x8BE1, 0x8C27, 0x8C65, 0x8C68, 0x8C6D,
                                        0xA2CD, 0xA2D3, 0xA2DB, 0x8C73])
        for t in range(1, 10):
            self.assertEqual(v[t]["camera"], (1024, 2560, 736+32*t, 736), t)
            self.assertEqual(v[t]["phase"], (0, 1), t)
            if t > 1:
                self.assertEqual(v[t]["path"], [0x8BE1, 0x8C27, 0x8C8B, 0x8C9C]+[0xDED3]*10, t)
        self.assertEqual(v[4]["poses"], [])
        self.assertEqual(v[5]["poses"], [(0xD18, 2, 2720, 1152), (0x1818, 51, 2688, 1152),
                                         (0x1838, 51, 2688, 1152)])
        self.assertEqual(v[9]["player"], (0, 0))
        self.assertEqual(v[10]["path"], [0x8BE1, 0x8C27, 0x8C8B, 0x8CA1, 0x8CB0])
        self.assertEqual(v[10]["phase"], (2, 0))
        self.assertEqual(v[10]["camera"], (1024, 2560, 1024, 1024))
        self.assertEqual(v[10]["player"], (2688, 1024))
        self.assertEqual(v[11]["path"], [0x8BE1, 0x8CBC, 0x8CCF, 0x8CFA])
        self.assertEqual(v[11]["banner"], (1, 0, 10, 0))
        self.assertEqual(v[11]["setup"], (5, 4, 4, 1))
        for t in range(12, 176):
            self.assertEqual(v[t]["path"], [0x8BE1, 0x8CBC, 0x8D1E, 0x8D20, 0x8D23, 0x8D26,
                                            0x8D2B, 0x8D31]+([0x8D33] if t == 175 else []), t)
            self.assertEqual(v[t]["phase"], (2, 1) if t < 175 else (4, 0), t)
            self.assertEqual(v[t]["banner"][0::3], (1, 0) if t < 175 else (0, 1), t)
            self.assertEqual(v[t]["playback"], (0, 0xC8, 0, 0xF822), t)
        self.assertEqual(v[176]["path"], [0x8BE1, 0x8D3D, 0x0588B2, 0x8D63])
        for i, seed in enumerate((59402, 47298, 10988, 32876, 33261, 34162, 36866)):
            r = v[176+i]
            self.assertEqual(r["playback"], (2, 0xB6+i, 0x4000, seed))
            self.assertEqual((r["action"], r["hp"]), (34, 16))
            self.assertEqual(r["player"], (2688, 1024+8*max(0, i-1)))
        self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))

    def test_preload_wrap_uses_the_subtraction_sign_and_includes_equality(self):
        for goal, start, scan in ((0, 0xFFC0, True), (0, 0xFFE0, True), (0, 0, False),
                                  (0x1000, 0x8FE0, True), (0x1000, 0x8FDF, False),
                                  (0x8000, 0x7FC0, True)):
            p = Probe(asm.load_game("X3"), db=6, p=1)
            p.put(0xD6, goal, 2)
            p.put(0x1E60, start, 2)
            p.put(0x1E7C, 0x5555, 2)
            p.put(0x3C, 1)
            calls = []
            p.run(0x8C27, stop=(0xDE3A,), hooks={0xE5CC: lambda q: calls.append(q.d)})
            self.assertEqual(p.pc, 0xDE3A if scan else 0x8CBB, (goal, start))
            self.assertEqual(calls, [] if scan else [0x09D8])
            self.assertEqual((p.d, p.m, p.ix, p.byte(0x3C)), (0, 8, 8, int(scan)))
            self.assertEqual((p.word(0x1E60), p.word(0x1E7C)),
                             (((start+32) & 65535), 0x5555) if scan else (goal, goal))

    def test_setup_requires_zero_stage_and_zero_alternate_flag(self):
        for stage, flag, skip, keep in ((0, 0, 1, True), (0, 1, 1, False), (1, 0, 1, False),
                                        (0, 1, 0, True), (1, 0, 0, True), (1, 1, 1, False)):
            p = Probe(asm.load_game("X3"), db=6)
            p.put(0x1FAE, stage)
            p.put(0x1F18, flag)
            p.put(0x1FB3, skip)
            special = stage == flag == 0
            p.run(0x8CBC, stop=(0x8669,), hooks={0xDD59: lambda _: None, 0xDFC6: lambda _: None})
            self.assertEqual((p.pc, p.byte(0x3C), p.byte(0x1F23)), (0x8669, 1, 4))
            self.assertEqual((p.byte(0x1CF8), p.byte(0x1D02)), (int(keep), 10))
            self.assertEqual(tuple(p.byte(x) for x in (0x1E6F, 0x1E64, 0x1E62)),
                             (5, 4, 4) if special else (0, 0, 0))
            self.assertEqual(tuple(p.word(x) for x in range(0x1E80, 0x1E88, 2)), (96, 128, 128, 128))
            self.assertEqual(p.byte(0x1FB2), 1)
            self.assertEqual(0x8CDC in p.trace, special)

    def test_loader_waits_for_the_owner_even_if_the_second_slot_is_clear(self):
        for busy in (0, 1, 2, 255):
            p = Probe(asm.load_game("X3"), db=6)
            called = []

            def grant(q):
                called.append(q.trace[-1])
                if len(called) == 1:
                    return
                q.put(0x40, int(len(called) <= busy+1))

            p.run(0xA2CD, stop=(0xA2DE,), limit=2000,
                  hooks={0x8162: grant, 0xB1E0: lambda q: q.put(0x40, 1),
                         0xB5A9: lambda q: q.put(0x50, 1)})
            self.assertEqual(called, [0xA2CD]+[0xA2D3]*(busy+1))
            self.assertEqual((p.trace.count(0xA2DB), p.byte(0x50), p.byte(0x40)), (1, 1, 0))


if __name__ == "__main__":
    unittest.main()
