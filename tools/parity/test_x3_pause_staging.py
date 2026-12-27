"""X3 USA. Observe the pause dispatcher, four queued menu programs and the deferred stage source.

Run the real task scheduler and the two copied command consumers between grants.
We supply the foreground, HP, stage, player form, the otherwise discarded VRAM
read, a close request and brightness. No CPU hook or visual frame comparison.
--complete repeats the opening and closing sequence for the other stages.
"""
from collections import deque
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_resource_streams as streams
import native_stage_jobs as jobs
from native_probe import C, M, X, Probe
from test_x3_bank01_pickups import foreground
from test_x3_gauntlet_rooms import LastPC, Reload


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")

TABLE, LIMIT = 0x06F3C3, 0x06F732
BASE, COUNT = 0x7F0000, 0x2E00
STAGES = (0x1B, 0x27, 0x0C, 0x1C, 0x10, 0x0E, 0x0D, 0x6C,
          0x80, 0x84, 0x79, 0x7A, 0x7B, 0x7C, 0x7A)
RETURNS = (60, 62, 64, 67, 60, 66, 64, 62, 65, 63, 65, 64, 60, 60, 63)
# Offset at $B47A, resource ID, length and VRAM word.
INTRO = ((0x7C, 0x4C, 7584, 0x1000), (0x84, 0x4D, 2048, 0x5000),
         (0x7E, 0x52, 2048, 0x5800))
FORMS = {0: (0x94, 0x8E, 1152, 0x6800), 2: (0x92, 0x8D, 1440, 0x6800),
         4: (0x96, 0x8B, 640, 0x6800)}


class ListRead(Probe):
    """Collect the addressed bytes of the near-table load and the indirect word."""

    def __init__(self, image, **kw):
        super().__init__(image, db=6, **kw)
        self.reads = []

    def byte(self, addr):
        if self.pc in (0xCC1B, 0xCC1F) and addr >= 0x068000:
            self.reads.append(addr)
        return super().byte(addr)


class Pause(Reload):
    def __init__(self, image, stage, form):
        super().__init__(image)
        self._ram.update(foreground(image, stage, stage)._ram)
        self.put(0x213A, 0x55)
        self.put(0x1FD2, 32)
        self.put(0x09FF, 16)
        self.put(0x0A8E, form)
        self.put(0x32, 0xC5CE, 2)
        self.trace = LastPC()
        self.writes = deque(maxlen=32)
        self.running = True
        self.groups, self.jobs_sent, self.requests = [], [], []
        self.pending, self.returns, self.publications = [], [], []
        self.starts_at = None
        self.written = 0
        self.first_later = None

    def prefix(self):
        # Compare live bytes within the test without recording any payload.
        return bytes(self._ram.get(i, 0) for i in range(BASE, BASE + COUNT))

    def __contains__(self, pc):
        if pc == 0xB47A:
            self.groups.append((self.grants, self.y, self.byte(0x1F11)))
        elif pc == 0xCC27:
            self.jobs_sent.append((self.grants, self.word(0x10), self.y, self.a, self.word(0xF9),
                                   self.byte(0x98), self.db, self.d, self.m, self.ix))
        elif pc in (0xCC2A, 0xCC4F, 0xCCAD, 0xCCB3):
            self.pending.append((pc, self.grants, self.byte(0xF5), self.word(0xF9)))
        elif pc == 0x873B:
            self.requests.append((self.grants, self.y))
        elif pc in (0xC64E, 0xCB2B):
            self.returns.append((pc, self.grants, self.d, self.db, self.m, self.ix))
        elif pc == 0xC5DD:
            return True
        return super().__contains__(pc)

    def _write(self, addr, value, bits):
        if BASE <= addr < BASE + COUNT:
            if self.grants == 10:
                if bits != 8 or addr != BASE + self.written:
                    raise ValueError("Unexpected stage write")
                self.written += 1
            elif self.grants > 10 and self.first_later is None:
                self.first_later = self.grants
        super()._write(addr, value, bits)

    def drain(self):
        count = self.byte(0xA4)
        super().drain()
        if not count:
            return
        # The inherited consumer checks all $0500 requests precede the inline list.
        ports = {}
        for addr, value in self.nmi.writes:
            ports[addr] = value
            if addr != 0x420B:
                continue
            src = ports[0x4302] | ports[0x4303] << 8 | ports[0x4304] << 16
            size = ports[0x4305] | ports[0x4306] << 8
            dest = ports[0x2116] | ports[0x2117] << 8
            if src >> 16 == 0x7F:
                self.publications.append((self.grants, src, size, dest))
                if dest == 0x1100:
                    self.starts_at = self.prefix()
            count -= 8
            if not count:
                break

    def dispatch(self, phase):
        self.put(0x30, 1)
        self.put(0x1ED9, phase)
        self.put(0xB4, 15)
        self.run(0x0080FB, stop=self, limit=3000000)
        if self.pc != 0xC5DD or any(self.calls.frames.values()):
            raise ValueError("Expected return from the pause dispatcher with empty task stacks")



@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class PauseStaging(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.programs = jobs.directory(cls.image, TABLE, LIMIT)

    def test_byte_stage_mask_remap_and_index_wrap_before_the_read(self):
        for value in range(256):
            for carry in (0, C):
                p = Probe(self.image, db=6, p=carry, y=0xAA)
                p.put(0x1FAE, 0xB700 | value, 2)
                p.run(0xCC03, stop=(0xCC18,))
                expected = 4 + 2 * (11 if value == 14 else value)
                self.assertEqual((p.a, p.y, p.m, p.ix, p.p & C), (expected, expected & 255, 16, 8, 0))
                self.assertEqual(0xCC10 in p.trace, value == 14)

    def test_list_word_read_and_single_byte_post_on_all_stage_rows(self):
        for stage, resource in enumerate(STAGES):
            selector = 2 * (11 if stage == 14 else stage) + 4
            addr = self.programs[selector // 2]
            entry = TABLE + selector
            p = ListRead(self.image, p=C, x=0x83)
            p.put(0x1FAE, 0xA500 | stage, 2)
            p.put(0x98, 0xB8E5, 2)
            p.put(0xF9, 0xAE88, 2)
            p.put(0xF6, 0x6B)
            # The nonzero guard at $99 is safe only before dispatching the worker.
            p.run(0xCC03, stop=(0xCC2A,))
            self.assertEqual(p.reads, [entry, entry + 1, addr, addr + 1])
            self.assertEqual((p.word(0x10), p.word(0x98), p.word(0xF9)), (addr & 65535, 0xB800 | resource, 0))
            self.assertEqual((p.word(0x90), p.word(0x92), p.word(0xF5)), (0x0101, 0xB730, 0x6B01))
            self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.p & (C | M | X)), (0x0101, 0x83, selector, 0, 6, X))
            self.assertEqual((p.m, p.ix, p.s), (16, 8, 0x1FF))
        direct = self.programs[16]
        self.assertEqual((direct, asm.read(self.image, direct, 1)[0]), (0x06F505, 0x0F))
        self.assertEqual(streams.descriptor("X3", self.image, 0x0F)[2], 2560)
        self.assertTrue(all(streams.descriptor("X3", self.image, n)[2] >= COUNT for n in STAGES))

    def test_opening_groups_and_form_priority(self):
        for stage, action, special, form, gate, flag, page in (
            (1, 0, 0, 0, 0, 0, 0), (1, 0, 0, 2, 0, 0, 2),
            (1, 0, 0, 2, 1, 64, 2), (1, 0, 0, 0, 1, 0, 4),
            (1, 0, 0, 0, 0, 64, 4), (1, 0, 128, 2, 0, 0, 4),
            (1, 0x2C, 0, 2, 0, 0, 4), (1, 0x76, 0, 2, 0, 0, 4),
            *((s, 0, 0, 2, 0, 0, 4) for s in (0, 9, 12, 13))
        ):
            p = Probe(self.image, db=6)
            for addr, v in zip((0x1FAE, 0x09DA, 0x1F5D, 0x0A8E, 0x1FE1, 0x1FB2),
                               (stage, action, special, form, gate, flag)):
                p.put(addr, v)
            p.put(0x1F11, 0xFF)
            path = []
            p.run(0xCB9A, stop=(0xCC03,), hooks={0xB47A: lambda q: path.append(q.y),
                                                  0x8162: lambda q: path.append(None)})
            self.assertEqual(path, [0x7C, None, 0x84, None, 0x7E, None, FORMS[page][0], None])
            self.assertEqual(p.byte(0x1F11), page)

    def test_deferred_expansion_reaches_the_close_request_before_any_reuse(self):
        stages = range(15) if COMPLETE else (14,)
        for stage in stages:
            with self.subTest(stage=stage):
                form = 2 if stage in (0, 1) else 0
                page = 4 if stage in (0, 9, 12, 13) else form
                source = STAGES[stage]
                size = streams.descriptor("X3", self.image, source)[2]
                selector = 4 + 2 * (11 if stage == 14 else stage)
                addr = self.programs[selector // 2]
                pair = int.from_bytes(asm.read(self.image, addr, 2), "little")
                p = Pause(self.image, stage, form)
                p.dispatch(0)
                self.assertEqual((p.grants, p.byte(0x1F11), p.written, p.first_later), (14, page, COUNT, None))
                groups = INTRO + (FORMS[page],)
                self.assertEqual(p.groups, [(g, offset, page if g == 8 else 0)
                                            for g, (offset, *_) in zip((2, 4, 6, 8), groups)])
                self.assertEqual(p.workers, [(g, n, 0) for g, (_, n, *_) in zip((2, 4, 6, 8), groups)]
                                 + [(10, source, 0)])
                self.assertEqual(p.jobs_sent, [(10, addr & 65535, selector, pair, 0, source, 6, 0, 16, 8)])
                self.assertEqual(p.publications, [(g, BASE, n, dest) for g, (_, _, n, dest)
                                                  in zip((3, 5, 7, 9), groups)])
                self.assertEqual(p.pending, [(0xCC2A, 10, 1, 0), (0xCC4F, 11, 0, size)])
                self.assertEqual(p.requests, [(10, 0x92), (14, 0x1C if form else 0x14)])
                before = p.prefix()
                self.assertIsNone(p.starts_at)
                p.dispatch(4)
                self.assertEqual(p.pending[-2:], [(0xCCAD, 33, 0, size), (0xCCB3, 34, 0, size)])
                self.assertEqual(p.requests[2], (33, 0))
                self.assertEqual([v for v in p.publications if v[3] == 0x1100], [(33, BASE, COUNT, 0x1100)])
                self.assertTrue(before == p.starts_at, "The staged prefix changed before transfer")
                self.assertEqual(p.first_later, 34)
                self.assertEqual(p.returns, [(0xC64E, 14, 0x1ED8, 6, 8, 8),
                                             (0xCB2B, RETURNS[stage], 0x1ED8, 6, 8, 8)])


if __name__ == "__main__":
    unittest.main()
