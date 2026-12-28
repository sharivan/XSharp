"""X1 snow stage scheduler return. USA routines on retained Rev 1 inputs.

This measures relative CPU work. The trace does not simulate an interrupt,
the video device or the clock phase at the start of each dispatch.
"""
import gzip
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_camera_preload as preload
import native_layouts as layouts
import native_placements as placements
from native_probe import Probe, M, X
from test_x1_bank81_effects import foreground
from test_x1_penguin_main_work import instruction_cost
from test_x1_stage_admission import _clear_lists


def word(row, offset):
    return row[offset] | row[offset + 1] << 8


class Costs(list):
    """Use the actual widths, branch and direct-page alignment on each visit."""

    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu
        self.paths = []

    def append(self, pc):
        super().append(pc)
        cpu = self.cpu
        self.paths.append((cpu.executed[pc, cpu.p & (M | X)], bool(cpu.d & 255)))

    def clocks(self):
        return sum(instruction_cost(item, following != pc + len(item.raw), unaligned)
                   for pc, following, (item, unaligned) in zip(self, self[1:] + [self.cpu.pc], self.paths))


class Stage(Probe):
    # No SRAM on this cartridge. The two player bookkeeping reads see
    # the last address byte on the bus. Keep the rest of Probe strict.
    def byte(self, address):
        if address in (0x700800, 0x700804):
            return self.trace.paths[-1][0].raw[-1]
        return super().byte(address)

    def _write(self, address, value, bits):
        if address not in (0x700800, 0x700804):
            super()._write(address, value, bits)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SnowScheduler(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = cls.recording("penguin-stage-ending")
        image = cls.image = asm.load_game("X1")
        cls.base = foreground(image, 8)
        spec = layouts.GAMES["X1"]
        row = layouts.pointer_rows(image, spec)[8]
        bg = layouts.read_layer(layouts.Footprint(image), spec, row, True, descriptors=False)
        for i, value in enumerate(bg.layout.grid):
            y, x = divmod(i, bg.layout.width)
            cls.base.put(0x7EEC00 + 32 * y + x, value)
        for i, value in enumerate(bg.expanded()):
            cls.base.put(0x7EA600 + i, value)
        events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[8][2]
        cls.base._ram.update(preload.build(image, 8, events)._ram)
        for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
            cls.base.put(0x7EFFC0 + i, mask)

    def task(self, r, following):
        cpu = Stage(self.image, db=0x86, s=0x13B)
        cpu._ram = self.base._ram.copy()
        cpu._ram.update(enumerate(r, 0x7E0000))
        # Recover occupancy from the owners' retained placement links.
        for start, end, offset, stride in ((0xE68, 0x1228, 45, 64), (0x1D08, 0x1E48, 12, 16)):
            for k in range(start, end, stride):
                link = word(r, k + offset)
                if r[k] and 0xFA00 <= link < 0xFFC0:
                    cpu.put(0x7E0000 + link, 1)
        cpu.put(0x7F8302, r[0xE79] & 0x3F)  # $81:C06C, previous Flammingle attributes
        _clear_lists(cpu)
        pad = word(following, 0xA7)
        cpu.put(0xA7, pad, 2)
        cpu.put(0xA9, word(r, 0xA7), 2)
        cpu.put(0xAB, pad & ~word(r, 0xA7), 2)
        cpu.put(0xB9B, r[0xB9B] + 1)
        cpu.put(0xB9D, 255)
        cpu.put(0xB9E, r[0xB9E] + 1)
        cpu.trace = Costs(cpu)
        return cpu

    def dispatch(self, sample, *, omit=(), reserved=False, firing=None, shift_ammo=0, previous=None):
        r = self.rows[sample - 1] if previous is None else previous
        cpu = self.task(r, self.rows[sample])
        for address in omit:
            self.assertNotEqual(0, r[address])
            cpu.put(address, 0)
        if reserved:
            cpu.put(0x7EFBBA, 1)  # occupied placement, not a slot pre-populated by the test
        if firing is not None:
            cpu.put(0xBF8, firing)
        if shift_ammo:
            cpu.put(0x165D, word(r, 0x165D) + shift_ammo, 2)
        cpu.run(0x809A6A, limit=20000)
        self.assertEqual(0x809B04, cpu.pc)
        return cpu

    def test_finished_stage_records_across_the_obj_returns(self):
        # The Rev 1 worker stops partway through OBJ. Compare its completed
        # output on the following sample. That second row is never an input.
        for sample, completed, clocks in (
                (284, 284, 322494), (285, 286, 330550), (289, 290, 339090),
                (291, 292, 350390), (315, 316, 337368), (370, 371, 340556),
                (381, 382, 346452), (404, 404, 183056), (405, 405, 182782),
                (406, 406, 173216), (525, 525, 212942), (526, 526, 327264),
                (528, 528, 203628)):
            with self.subTest(sample=sample):
                p = self.dispatch(sample)
                goal = self.rows[completed]
                self.assertEqual(goal[0xBA5:], bytes(p.byte(j) for j in range(0xBA5, 8192)))
                self.assertEqual(goal[0xE3], p.byte(0xE3))
                self.assertEqual(clocks, p.trace.clocks())

    def test_landing_keeps_the_last_shooting_tick_for_the_idle_dispatch(self):
        for ticks in range(3):
            request = self.dispatch(404, firing=ticks)
            self.assertEqual((0, ticks, 3, 38), tuple(request.byte(i) for i in (0xBAA, 0xBF8, 0xBBB, 0xBBF)))
            self.assertIn(0x8195CC, request.trace)
            idle = self.dispatch(405, firing=ticks)
            self.assertIn(0x81957F, idle.trace)
            self.assertEqual(((ticks - 1) & 255, 2 if ticks else 80, 49 if ticks else 0),
                             tuple(idle.byte(i) for i in (0xBF8, 0xBBB, 0xBBF)))
            prior = bytearray(self.rows[405])
            prior[0xBA5:] = bytes(idle.byte(i) for i in range(0xBA5, 8192))
            following = self.dispatch(406, previous=prior)
            self.assertEqual(((255, 79, 0), (255, 80, 0), (0, 1, 49))[ticks],
                             tuple(following.byte(i) for i in (0xBF8, 0xBBB, 0xBBF)))

    def test_live_item_door_locks_and_checkpoint_are_separate_costs(self):
        # No changes to the pad, X's initial record or either camera axis.
        baseline = self.dispatch(526)
        self.assertEqual((4, 6, 0x100, 0xFBBA), (baseline.byte(0x1659), baseline.byte(0x165A),
                         baseline.word(0x1E6E), baseline.word(0x1D34)))
        total = baseline.trace.clocks()
        costs = 0
        for omit, reserved, increment in (
                ((0x1658,), False, 21568), ((0x1688,), False, 3096),
                ((0x1D08,), False, 1262), ((0x1D18,), False, 1928), ((), True, 1844)):
            changed = self.dispatch(526, omit=omit, reserved=reserved)
            self.assertEqual(increment, total - changed.trace.clocks())
            costs += increment
        quiet = self.dispatch(526, omit=(0x1658, 0x1688, 0x1D08, 0x1D18), reserved=True)
        self.assertEqual(costs, total - quiet.trace.clocks())
        self.assertEqual(29698, costs)
        self.assertEqual(19648, self.dispatch(525).trace.clocks() -
                         self.dispatch(525, omit=(0x1658,)).trace.clocks())

    def test_one_pixel_separates_the_collection_and_falling_branches(self):
        empty = self.dispatch(526, omit=(0x1658,)).trace.clocks()
        for delta, phase, state, clocks in ((1, 4, 6, 21568), (2, 2, 2, 20014)):
            with self.subTest(delta=delta):
                changed = self.dispatch(526, shift_ammo=delta)
                self.assertEqual((phase, state, clocks), (changed.byte(0x1659), changed.byte(0x165A),
                                 changed.trace.clocks() - empty))

    def test_resume_from_yield_precedes_the_next_dispatch(self):
        before, after = self.rows[526:528]
        self.assertEqual((2, 255, 0), (before[0x30], before[0xB9D], before[0xE4]))
        self.assertEqual(0x138, word(before, 0x34))
        self.assertEqual((0x138, 0x30, 0x80B9, 0x80),
                         (word(after, 0x133), after[0x135], word(after, 0x136), after[0x138]))
        self.assertEqual((2, 0, before[0xB9E] + 1), (after[0x30], after[0xB9D], after[0xB9E]))
        self.assertEqual(before[0xB9B:0xB9D], after[0xB9B:0xB9D])
        self.assertEqual(before[0xBA5:], after[0xBA5:])

    def test_event_owner_must_wait_for_the_door_to_release_the_bank(self):
        for t in (555, 556, 557, 664, 666, 809, 810):
            with self.subTest(t=t):
                cpu = self.dispatch(t)
                restricted = 556 <= t < 810
                self.assertEqual(self.rows[t][0xBA5:], bytes(cpu.byte(i) for i in range(0xBA5, 8192)))
                self.assertEqual((restricted, not restricted), (0x80D3DA in cpu.trace, 0x80D3B9 in cpu.trace))
                self.assertEqual(not restricted, 0x81FF35 in cpu.trace)
                self.assertEqual(t == 810, 0x81FF4E in cpu.trace)
        # $80:D3DC skips non-negative owners only. Setting the priority
        # bit on the same marker makes it write and retire during closing.
        prior = bytearray(self.rows[808])
        prior[0x1D28] |= 128
        high = self.dispatch(809, previous=prior)
        self.assertIn(0x81FF4E, high.trace)
        self.assertEqual((2, 0), (high.byte(0x1F81), high.byte(0x1D28)))

    @staticmethod
    def recording(name):
        path = asm.ROOT / "docs/parity" / name / "native/scene.bin.gz"
        with gzip.open(path, "rb") as source:
            data = source.read()
        return [data[i:i + 8192] for i in range(0, len(data), 8192)]

    def test_buster_dispatch_distinguishes_vehicle_cancel_ice_wait_and_shot_ownership(self):
        for name, samples in (
                ("penguin-stage-post-capsule", (662, 663, 664)),
                ("penguin-stage-ride-armor", (140, 141, 142)),
                ("penguin-stage-cave", (1849,)),
                ("penguin-stage-capsule", (99, 947, 948)),
                ("penguin-fight", (1855, 1856, 1857, 1976, 1977, 2172, 2173, 2234))):
            self.rows = self.recording(name)
            for t in samples:
                with self.subTest(name=name, t=t):
                    if t == 947:
                        # $87:CCD4 clears the input after the dispatched walk.
                        row = bytearray(self.rows[t])
                        row[0xA7:0xA9] = self.rows[t-1][0xA7:0xA9]
                        self.rows[t] = row
                    cpu = self.dispatch(t)
                    self.assertIn(0x8197C8, cpu.trace)
                    self.assertEqual(self.rows[t][0xBA8:0xC30],
                                     bytes(cpu.byte(i) for i in range(0xBA8, 0xC30)))
                    if t == 1856:
                        self.assertLess(cpu.trace.index(0x8197C8), cpu.trace.index(0x81BD16))

        def held(t, owner=0):
            prior = bytearray(self.rows[t - 1])
            prior[0xC25] = owner
            prior[0xBFF:0xC01] = bytes((101, 4))
            prior[0xC02:0xC04] = bytes((1, 3))
            prior[0xC2A] = 2
            prior[0xC2F] |= 64
            current = bytearray(self.rows[t])
            current[0xA8] |= 64
            cpu = self.task(prior, current)
            cpu.run(0x809A6A, limit=20000)
            self.assertEqual(0x809B04, cpu.pc)
            return tuple(cpu.byte(i) for i in (0xBFF, 0xC00, 0xC02, 0xC03, 0xC2A))

        self.assertEqual((100, 4, 2, 3, 0), held(1856))
        self.assertEqual((101, 4, 2, 3, 0), held(1857))
        self.assertEqual((101, 4, 2, 3, 0), held(1976))
        self.assertEqual((100, 4, 2, 3, 0), held(1977))
        self.assertEqual((101, 4, 1, 3, 2), held(2234, owner=1))
        self.assertEqual((101, 4, 2, 3, 0), held(2234))
        self.rows = self.recording("penguin-stage-post-capsule")
        for t in (663, 664):
            self.assertEqual((101, 0, 0, 0, 2), held(t))

    def test_recoil_blink_precedes_the_palette_tick_but_never_stops_the_charge(self):
        self.rows = self.recording("penguin-fight")
        for t in (2006, 2007, 2008, 2065, 2066, 2067):
            for shift in (0, 1):
                with self.subTest(t=t, shift=shift):
                    prior = bytearray(self.rows[t - 1])
                    prior[0xB9C] += shift
                    prior[0xC25] = 0
                    prior[0xBFF:0xC01] = bytes((101, 4))
                    prior[0xC02:0xC04] = bytes((1, 3))
                    prior[0xC2A] = 2
                    prior[0xC2F] |= 64
                    cpu = self.dispatch(t, previous=prior)
                    self.assertLess(cpu.trace.index(0x81826C), cpu.trace.index(0x8197F9))
                    clock = (self.rows[t][0xB9C] + shift) & 255
                    visible = t in (2006, 2066, 2067) or clock & 1
                    self.assertEqual((clock, int(visible), 100, 2 if visible else 1, 0 if visible else 2),
                                     tuple(cpu.byte(i) for i in (0xB9C, 0xBB6, 0xBFF, 0xC02, 0xC2A)))

    def test_departure_dispatch_and_the_suspended_cue(self):
        rows = self.recording("penguin-fight")
        self.assertEqual(0x809B86, 0x800000 | word(asm.read(self.image, 0x80997B, 10), 8))
        # Stop before the audio call or the video standard read. Neither
        # device is simulated. The actor records are complete at both stops.
        for t in (2677, 2678, 2681, 2682, 2699, 2700, 3058, 3066, 3067, 3116, 3124, 3146, 3147):
            with self.subTest(t=t):
                prior, expected = rows[t - 1:t + 1]
                self.assertEqual(8, prior[0xD3])
                cpu = self.task(prior, expected)
                cpu.run(0x809B86, stop=(0x8087A2, 0x809B91), limit=20000)
                self.assertEqual({2682: 0x8087A2, 3147: 0x809B91}.get(t, 0x809BA2), cpu.pc)
                self.assertEqual((expected[0xB9B], 139), (cpu.byte(0xB9B), cpu.byte(0xB9C)))
                self.assertEqual(expected[0xBA5:], bytes(cpu.byte(j) for j in range(0xBA5, 8192)))
                if t == 2682:
                    self.assertEqual(0x21, cpu.a & 255)
                    self.assertIn(0x818CA5, cpu.trace)
        for t in range(2682, 2700):
            row = rows[t]
            suspended = t < 2698
            self.assertEqual((3 if suspended else 2, 53 if t < 2699 else 54, 139, 255 if suspended else 0),
                             (row[0x30], *row[0xB9B:0xB9E]), t)
            self.assertEqual(360 if t < 2699 else 359, word(row, 0xBA8 + 0x8B), t)
