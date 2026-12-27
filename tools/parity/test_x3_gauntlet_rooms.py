"""X3 USA Doppler III admission from the stage 0C teleporter markers.

The regular tests compare all five restart records, all eight bosses and
misrouted selectors. The path from pad 8 also runs the entire short reload
through the selected worker and its first completed enemy scan. Pass
--complete to exercise the seven other reloads with the same instrumentation.

The player starts on a supplied pad as in test_x3_gauntlet. After its signed
transition decision, grant the scheduler on every scan, run the two copied
DMA list consumers between grants and assume the remaining outputs drained.
There is no PPU, audio, input, interrupted decompression or real-time model.
"""
from collections import deque
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_object_programs as objects
import native_placements as placements
from native_probe import Probe
from test_x3_boot_tail import Count
from test_x3_boss_defeat import BODY
from test_x3_gauntlet import PADS, pads, transfer
from test_x3_hornet_tracker import admit
from test_x3_intro_identity import TaskCalls
from test_x3_stage01_checkpoint import clear_outputs, load_stage


COMPLETE = False
# Pad -> marker index, actor ID, slot, first command, resource ID,
# expanded bytes, queued bytes, first VRAM word, first installed palette row.
BOSSES = {
    1: (83, 0x53, BODY,   0x58, 0x23, 0x1B80, 0x1B80, 0x7000, 18),
    2: (75, 0x52, BODY,   0x5F, 0x5A, 0x1A00, 0x1A00, 0x7200, 19),
    3: (67, 0x57, 0x0DD8, 0x5E, 0x99, 0x1A00, 0x1A00, 0x7200, 21),
    4: (61, 0x56, BODY,   0x59, 0x26, 0x1600, 0x1600, 0x7400, 25),
    5: (71, 0x58, BODY,   0x5C, 0xCD, 0x1600, 0x1600, 0x7400, 22),
    6: (62, 0x59, 0x0D58, 0x5A, 0x59, 0x1DE0, 0x1DE0, 0x7000, 20),
    7: (76, 0x55, BODY,   0x5D, 0x1D, 0x1800, 0x1800, 0x7000, 24),
    8: (63, 0x54, 0x0D98, 0x5B, 0x5F, 0x14E0, 0x1520, 0x7400, 23),
}
# Camera X,Y before the player descends.
ROOMS = {3: (3840, 1024), 4: (3328, 1024), 5: (3072, 1024), 6: (2816, 1024), 8: (3840, 768)}
TAIL = range(0x7F14E0, 0x7F1520)


def candidates(cp):
    return sorted((slot, actor) for i, (_, actor, slot, *_) in BOSSES.items() if PADS[i][3] == cp)


def alive(p):
    return [(s, p.byte(s + 10)) for s in range(BODY, 0x10D8, 64) if p.byte(s)]


def room(image, cp):
    """Use the actual checkpoint table and initial scans. Supply the later grounded player."""
    p = load_stage(image, cp, stage=12)
    if alive(p) != candidates(cp) or (p.word(0x1E5D), p.word(0x1E60)) != ROOMS[cp]:
        raise ValueError("Unexpected initial markers or camera")
    p.s = p.word(0x068067)
    for slot in range(0, 0x70, 16):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x008016, stop=(0x008047,), limit=7500)
    clear_outputs(p)
    for a in range(0x1FBC, 0x1FCC, 2):
        p.put(a, 0x5C)
    for a, v in ((0x09D8, 0x0201), (0x09F8, 0xB404), (0x09E0, p.word(0x1E60) + 175)):
        p.put(a, v, 2)
    for a, v in ((0x09FF, 16), (0x1F39, 1), (0x1FD2, 32), (0x1FB2, 1), (0x09F6, 64), (0x0A03, 4)):
        p.put(a, v)
    return p


def admit_selector(base, selector):
    """Hold two player actions, then supply zero. Capture the calls at the command boundary."""
    p = Probe(base.image, db=base.db, s=base.s)
    p._ram, p._ports = base._ram.copy(), base._ports.copy()
    p.put(0x1FE0, selector)
    before = alive(p)
    for t, action in enumerate((0x22, 0x1E)):
        p.put(0x09DA, action)
        if admit(p, t) or p.byte(0x40) or p.byte(0x0A7B) or p.byte(0x1F18) != 2:
            raise ValueError("Early setup with nonzero player action")
        if not t:
            pending = alive(p)
            if p.trace.count(0x02D928) != len(before) - len(pending):
                raise ValueError("Unexpected removal path")
        if alive(p) != pending or any(p.word(d + 2) for d, _ in pending):
            raise ValueError("Candidate advanced while player action was nonzero")
    p.put(0x09DA, 0)
    commands = admit(p, 2)
    if alive(p) != pending:
        raise ValueError("Unexpected change of selected slot")
    return p, commands


def gauntlet_admissions(image):
    """One actual candidate per placed route, for a separate placement factory comparison."""
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[12][2]
    markers = pads(image)
    rooms = {cp: room(image, cp) for cp in ROOMS}
    rows = []
    for pad, marker in sorted(markers.items()):
        cpu = Probe(image, db=6)
        transfer(cpu, marker)
        cp, selector = cpu.byte(0x1FB5), cpu.byte(0x1FE0)
        p, commands = admit_selector(rooms[cp], selector)
        (d, actor), = alive(p)
        x, y, variant = p.word(d + 5), p.word(d + 8), p.byte(d + 11)
        record, = (e for e in events if (e.kind, e.selector, e.parameter, e.x, e.y) ==
                   (3, actor, variant, x, y))
        if commands != [(d, BOSSES[pad][3]), (d, 0x27)] or p.trace.count(0x00B1DC) != 1:
            raise ValueError("Expected one deferred load and the two command calls")
        rows.append(dict(pad=pad, checkpoint=cp, selector=selector, marker=record.index, actor=actor,
                         variant=variant, x=x, y=y, slot=d, phase=p.word(d + 2), action=p.byte(0x0A7B),
                         setup=p.byte(0x1F18), job=p.word(0x42), status=p.word(0x40)))
    return rows


class LastPC(Count):
    """TaskCalls checks the most recent instruction on every RTS."""

    def __getitem__(self, i):
        if i != -1 or not self.total:
            raise IndexError(i)
        return self.last


class Reload(Probe):
    """Interleave the main, fade, object, map and expansion stacks using the game scheduler."""

    def __init__(self, image):
        super().__init__(image, db=6)
        self.running = False
        self.run(0x008016, stop=(0x008047,), limit=7500)
        self.s = self.word(0x068067)
        for i in range(0, 0x70, 16):
            self.put(0x36 + i, self.word(0x068067 + i // 8), 2)
        for addr in range(0x6000, 0x6C00):
            self.put(addr, 0)
        self.put(0x4210, 0x82)
        self.put(0x7F5E, 0)
        self.grants = 0
        self.arrival = None
        self.jobs, self.workers, self.finishes, self.transfers = [], [], [], []
        self.tail_owners = {}
        self.frames, self.starts, self.controls = {}, [], []
        self.nmi = Probe(image, db=0, s=0x02FF)
        self.nmi._ram = self._ram

    def _call_stack(self):
        if not self.running:
            return super()._call_stack()
        self.calls = TaskCalls(self)
        self.calls.frames = {i: [] for i in range(0, 0x70, 16)}
        return self.calls

    def _write(self, addr, value, bits):
        if addr in TAIL or addr == TAIL.start - 1:
            if bits != 8:
                raise ValueError("Expected byte staging writes")
            self.tail_owners[addr] = self.grants, self.byte(0x98), self.trace[-1]
        # Port storage only, without a device or a generated response.
        reg = addr & 65535
        if addr >> 16 not in (0x7E, 0x7F) and (0x6000 <= reg < 0x6C00 or 0x7F40 <= reg <= 0x7FAF):
            self.put(addr, value, bits // 8)
        super()._write(addr, value, bits)

    def drain(self):
        count = self.byte(0xA4)
        if self.word(0xA4):
            q = self.nmi
            q.run(0x7E2239, stop=(0x7E22CC,), limit=7500)
            if q.pc != 0x7E22CC or self.word(0xA4) or self.byte(0x1F38) or count != 8 * q.trace.count(0x7E226D):
                raise ValueError("Transfer list did not drain")
            ports = {}
            for a, v in q.writes:
                ports[a] = v
                if a != 0x420B or not count:
                    continue
                if (v, ports[0x4300], ports[0x4301]) != (1, 1, 0x18):
                    raise ValueError("Expected channel zero to VMDATA")
                count -= 8
                source = ports[0x4302] | ports[0x4303] << 8 | ports[0x4304] << 16
                length = ports[0x4305] | ports[0x4306] << 8
                word = ports[0x2116] | ports[0x2117] << 8
                if self.starts and source >> 16 == 0x7F:
                    self.transfers.append((self.grants, source, length, word))
            if count:
                raise ValueError("No channel trigger for a queued transfer")
        clear_outputs(self)

    def byte(self, addr):
        if self.pc == 0x008106 and addr & 65535 == 0x09CE:
            self.drain()
            self.grants += 1
            return 1
        return super().byte(addr)

    def __contains__(self, pc):
        # Observer only. The Probe stop is just before the main task's next yield.
        if pc == 0x009C28 and self.arrival is None:
            self.arrival = (self.grants, self.word(0x09DD), self.word(0x09E0), self.word(0x1E5D),
                            self.word(0x1E60), alive(self))
        elif pc == 0x00998C and self.arrival:
            self.frames[self.grants] = (self.word(0x09DA), self.word(0x09E0), self.byte(0x0A7B),
                                        self.byte(0x1F18), self.byte(0x40), self.word(0x1F1F),
                                        self.byte(0x1F57), alive(self))
            return self.grants >= 148
        elif pc == 0x00B1DC:
            self.starts.append((self.grants, self.d, self.word(0x09DA), self.byte(0x1F18)))
        elif pc == 0x00B231:
            self.jobs.append((self.grants, self.db << 16 | (0x8623 + self.x), self.a & 255))
        elif pc == 0x00B730:
            self.workers.append((self.grants, self.byte(0x98), self.word(0xF9)))
        elif pc == 0x00B280:
            self.finishes.append((self.grants, self.byte(0x1F18), self.word(0xF9)))
        elif pc in (0x009F26, 0x00A1D0, 0x009F96, 0x00A013, 0x00A07E):
            self.controls.append((self.grants, pc, self.d, self.db, self.m, self.ix))
        return False

    def follow(self):
        self.put(0x30, 1)
        self.put(0x32, 0x9987, 2)
        self.running = True
        self.trace = LastPC()
        self.writes = deque(maxlen=32)
        self.run(0x0080FB, stop=self, limit=1150000,
                 hooks=dict.fromkeys((0x0083D5, 0x0084CA), lambda _: None))
        # $00:A0A1 cancels the fade with two suspended calls. They do not return.
        canceled = [(("RTS", 0x023D), 0x008678), (("RTS", 0x023B), 0x00863E)]
        outstanding = {s: calls for s, calls in self.calls.frames.items() if calls}
        if self.pc != 0x00998C or self.word(0x70) or outstanding != {0x40: canceled}:
            raise ValueError("Unexpected outstanding subroutine")
        return self


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class X3GauntletRooms(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_one_slot_and_one_job_on_each_real_route(self):
        rows = gauntlet_admissions(self.image)
        self.assertEqual(len(rows), 8)
        for i, row in enumerate(rows, 1):
            cp, sel = PADS[i][-2:]
            index, actor, d = BOSSES[i][:3]
            x, y = ROOMS[cp]
            self.assertEqual(row, dict(pad=i, checkpoint=cp, selector=sel, marker=index, actor=actor,
                                       variant=0, x=x + 128, y=y + 128, slot=d, phase=2,
                                       action=0x9E, setup=sel, job=0xB1FC, status=0x0101))

    def test_wrong_selector_after_a_controlled_marker_scan(self):
        for cp in ROOMS:
            base = room(self.image, cp)
            for sel in (0, 0x89, 255):
                p, commands = admit_selector(base, sel)
                self.assertEqual(p.byte(0x1FE0), sel)
                if cp in (6, 8):
                    self.assertEqual((alive(p), commands, p.byte(0x40), p.byte(0x0A7B)), ([], [], 0, 0))
                    self.assertNotIn(0x00B1DC, p.trace)
                else:
                    i, = (i for i in PADS if PADS[i][3] == cp)
                    self.assertEqual((alive(p), commands, p.word(0x42), p.byte(0x1F18)),
                                     (candidates(cp), [(BODY, BOSSES[i][3]), (BODY, 0x27)],
                                      0xB1FC, PADS[i][-1]))
                    self.assertEqual(p.trace.count(0x00B1DC), 1)

    def test_short_reload_worker_and_queued_dma_registers(self):
        markers = pads(self.image)
        program = objects.catalogue("X3", self.image)
        for i in (BOSSES if COMPLETE else [8]):
            with self.subTest(pad=i):
                p = Reload(self.image)
                for a in TAIL:
                    p.put(a, a ^ 0xA5)
                transfer(p, markers[i])
                p.follow()
                cp, selector = PADS[i][-2:]
                _, actor, d, _, resource, expanded, queued, word, palette = BOSSES[i]
                x, y = ROOMS[cp]
                self.assertEqual((p.db, p.d, p.s, p.m, p.ix), (6, 0, 0x013F, 8, 8))
                calls = [(1, 0x009F26), (35, 0x00A1D0), (67, 0x009F96)]
                calls.extend((t, 0x00A013 if t < 77 else 0x00A07E) for t in range(68, 106))
                self.assertEqual(p.controls, [(*args, 0, 6, 8, 8) for args in calls])
                self.assertEqual(p.arrival, (106, x + 48, y, x, y, candidates(cp)))
                self.assertEqual((p.byte(0x09FF), p.byte(0x1FE0), p.byte(0x1FB5)), (16, selector, cp))
                self.assertEqual(p.starts, [(138, d, 0, selector)])
                self.assertEqual(p.workers, [(32, 15, 0), (35, 15, 0), (54, 10, 0), (56, 198, 0),
                                             (59, 80, 0x0580), (62, 25, 0x0B80), (138, resource, 0)])
                target = program["stages"][12]["selectors"][selector]
                load, = (s for s in program["loadSets"] if s["address"] == target)
                row, = load["records"]
                self.assertEqual((row["resource"], row["outputBytes"], row["requestedBytes"]),
                                 (f"{resource:02X}", expanded, queued))
                self.assertEqual(p.jobs, [(56, 0x089032, 0xC6), (59, 0x089038, 0x50),
                                          (62, 0x08903E, 0x19), (138, objects.snes(target), resource)])
                chunks = [(139 + k, 0x7F0000 + offset, min(1024, queued - offset), word + offset // 2)
                          for k, offset in enumerate(range(0, queued, 1024))]
                self.assertEqual(p.transfers, chunks)
                end = 139 + len(chunks)
                self.assertEqual(p.finishes, [(64, 2, 0x0CE0), (end, selector, expanded)])
                self.assertEqual(sorted(p.frames), list(range(106, 149)))
                for t, state in p.frames.items():
                    action = (0x0022 if t == 106 else 0x0222 if t < 130 else 0x0422 if t < 138
                              else 0 if t == 138 else 0x041E)
                    status = 1 if t == 138 else 2 if 138 < t <= end else 0
                    self.assertEqual(state[0], action, (i, t))
                    if t >= 129:
                        self.assertEqual(state[1], y + 175, (i, t))
                    self.assertEqual(state[2:], (0x9E if t == 138 else 0, selector if t >= 138 else 2,
                                                 status, d if t > end else 0, palette if t > end else 0,
                                                 [(d, actor)]), (i, t))
                if i == 8:
                    self.assertEqual(p.tail_owners, {TAIL.start - 1: (138, 0x5F, 0x00B7AC)})
                    self.assertTrue(all(p.byte(a) == (a ^ 0xA5) & 255 for a in TAIL))
                    self.assertEqual(chunks[-1], (144, 0x7F1400, 0x0120, 0x7E00))
                    self.assertEqual(queued - expanded, len(TAIL))
                else:
                    self.assertEqual({p.tail_owners[a][0:2] for a in TAIL}, {(138, resource)})


if __name__ == "__main__":
    if "--complete" in sys.argv:
        sys.argv.remove("--complete")
        COMPLETE = True
    unittest.main()
