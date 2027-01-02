"""X3 USA capsule, hologram and Press Disposer CPU checks.

The slot, player and camera states are synthetic. Some tests load original
object metadata and the stage 10 background in memory. No media is rendered.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_object_programs as obj
from native_probe import C, N, V, Z, Probe


def capsule_opening(image, stage, slot):
    """Stage a visible $4D at its opening marker with the player in action $1E."""
    p = Probe(image, db=6)
    p.put(slot, 0x0201, 2)
    p.put(slot + 2, 0x0404, 2)
    p.put(slot + 5, 129, 2)
    p.put(slot + 8, 102, 2)
    p.put(slot + 10, 0x4D)
    p.put(slot + 15, 0x80)
    p.put(slot + 17, 0x3F)
    p.put(0x09DA, 0x1E)
    p.put(0x1FAE, stage)
    return p


def hologram_facing(image):
    """Return stage, initialized child attributes and player facing request for all $89 sets."""
    catalog = obj.catalogue("X3", image)
    sets = {row["address"]: row["records"] for row in catalog["loadSets"]}
    result = []
    for stage, source in enumerate(catalog["stages"]):
        for selector, address in enumerate(source["selectors"]):
            if not any(row["resource"] == "89" for row in sets[address]):
                continue
            task, _ = obj.probe_set("X3", image, catalog, stage, selector)
            p = capsule_opening(image, stage, 0x0D18)
            for at in (0x7F8288, 0x7F8289, 0x7F8388, 0x7F8389):
                p.put(at, task.byte(at))
            p.run(0x00DCC0, stop=(0x00856D,), limit=3000)
            if (p.pc, p.d, p.a & 255, p.y, p.word(0x0D58)) != (0x00856D, 0x0D58, 0xF6, 2, 0x0201):
                raise AssertionError(f"Stage {stage} missed hologram initialization")
            writes = [v for a, v in p.writes if a & 0xFFFF == 0x0D69]
            if writes[:4] != [0x3F, 0x2F, 0x21, 0x21] or len(writes) not in (4, 5):
                raise AssertionError(f"Stage {stage} changed attribute order {writes}")
            result.append((stage, p.byte(0x0D69), p.byte(0x0A41)))
    return result


def press_core(image):
    """Two setup updates and 94 fill updates. Only the CPU command at battle start is intercepted."""
    p = Probe(image, db=6, d=0x0D18)
    for at, value in ((0x0D18, 1), (0x0D22, 0x5A), (0x1FAE, 10),
                      (0x1E5D, 5632), (0x1E60, 1536)):
        p.put(at, value, 2)
    calls = []
    for update in range(1, 97):
        p.run(0x13C5FD, hooks={0x0084BC: lambda cpu: calls.append((update, cpu.a & 255))}, limit=5000)
    if (calls, p.word(0x0D19), p.byte(0x0D1B), p.byte(0x0D3F), p.byte(0x0D51), p.byte(0x7FCD90)) != (
            [(96, 0x1A)], 2, 0, 0xA0, 2, 0):
        raise AssertionError("Unexpected Press Disposer initial state")
    return p


def press_waiting_cases(image):
    """One waiting step per independent player and cargo vector, with the core alone scheduled."""
    result = []
    for x, y, cargo in ((208, 127, 192), (207, 127, 192), (208, 128, 100), (207, 128, 191)):
        p = press_core(image)
        p.put(0x09DD, 5632 + x, 2)
        p.put(0x09E0, 1536 + y, 2)
        p.put(0x7FCD92, 0x1318, 2)
        p.put(0x131D, 5632 + cargo, 2)
        p.run(0x13C5FD)
        phase = {0: "Waiting", 2: "Warning"}[p.byte(0x0D1B)]
        if (0x13CEFB in p.trace) != (x < 208) or p.byte(0x7FCD90) != (4 if phase == "Warning" else 0):
            raise AssertionError(f"Unexpected cargo test or request at {x}, {y}, {cargo}")
        result.append((x, y, cargo, phase, p.byte(0x0D51)))
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Banks13To3FTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    @staticmethod
    def fill(p, start, end, stride):
        for slot in range(start, end, stride):
            p.put(slot + 1, 1)

    def test_hologram_stage_facing_includes_hyper_chip_and_the_opposite_player_request(self):
        self.assertEqual(hologram_facing(self.image), [
            (1, 0x21, 0x40), (2, 0x21, 0x40), (3, 0x21, 0x40), (4, 0x21, 0x40),
            (5, 0x21, 0x40), (6, 0x61, 0), (7, 0x21, 0x40), (8, 0x21, 0x40),
            (10, 0x61, 0)])

    def test_hologram_earlier_slot_defers_dispatch_one_enemy_sweep(self):
        for owner, child in ((0x0D18, 0x0D58), (0x0D58, 0x0D18)):
            p = capsule_opening(self.image, 6, owner)
            p.put(0x7FCFFF, 2)
            p.run(0x00DCC0, stop=(0x05C842,), limit=2000)
            self.assertEqual((p.word(owner + 2), p.word(child), p.word(child + 10)), (6, 1, 0x025C))
            self.assertEqual((p.byte(child + 17), p.word(child + 5), p.word(child + 8)), (0x3F, 129, 112))
            self.assertEqual(p.trace.count(0x13C591), 1)
            self.assertEqual(0x05C837 in p.trace, child > owner)
            if child < owner:
                self.assertEqual(p.pc, 0x00DCE1)
                p.run(0x00DCC0, stop=(0x05C842,))
                self.assertNotIn(0x13C591, p.trace)
            self.assertEqual((p.pc, p.d), (0x05C842, child))

    def test_hologram_preserving_cleanup_last_vacancy_or_failure_with_refusal(self):
        owner, tail = 0x0D58, 0x1098
        for x, y, flags in ((0, 0xFFF6, C | Z), (0x8001, 0x7FFF, N | V), (1, 2, 0)):
            for full in (True, False):
                p = self.probe(d=owner, y=13, p=N | C | V)
                self.fill(p, 0x0D18, 0x10D8, 64)  # +0 is zero but +1 prevents reuse.
                if not full:
                    p.put(tail, 0, 2)
                p.put(tail + 4, 0x7C)
                p.put(tail + 7, 0xA3)
                p.put(0x1F45, 9)
                p.put(0x10D8, 0x0305, 2)
                p.put(owner + 5, x, 2)
                p.put(owner + 8, y, 2)
                p.put(owner + 15, 0x80)
                p.put(owner + 17, 0x65)
                p.put(0x7FCFFF, 1)
                p.run(0x13C1FE)
                self.assertEqual((p.pc, p.m, p.ix, p.db, p.d, p.y), (0x13C5BC, 8, 8, 6, owner, 13))
                self.assertEqual((p.word(owner + 2), p.byte(0x1F45), p.word(0x10D8)), (6, 9, 0))
                self.assertEqual(p.trace.count(0x02D8AC), 15)
                self.assertEqual((p.byte(tail + 4), p.byte(tail + 7)), (0x7C, 0xA3))
                if full:
                    self.assertEqual((p.word(tail), p.word(tail + 10)), (0x100, 0))
                    self.assertEqual((p.a, p.x, p.p & (N | V | Z | C)), (0x1001, 0xD8, C))
                    self.assertNotIn(0x13C597, p.trace)
                    continue
                self.assertEqual((p.word(tail), p.word(tail + 10), p.byte(tail + 17)), (1, 0x15C, 0x65))
                self.assertEqual((p.word(tail + 5), p.word(tail + 8)), (x, (y + 10) & 0xFFFF))
                self.assertEqual((p.a, p.x, p.p & (N | V | Z | C)), (x, 0x98, flags))

    def test_press_waiting_cargo_only_on_the_x_below_208_path(self):
        self.assertEqual(press_waiting_cases(self.image), [
            (208, 127, 192, "Waiting", 1), (207, 127, 192, "Warning", 48),
            (208, 128, 100, "Warning", 48), (207, 128, 191, "Waiting", 1)])

    def test_press_core_hit_disables_layer_then_decrement_precedes_toggle(self):
        p = press_core(self.image)
        p.put(0x00C1, 0x93)
        p.put(0x1F57, 0x56)
        p.run(0x13C84B)
        self.assertEqual((p.byte(0x0D4F), p.byte(0x0D40), p.word(0xC1)), (60, 1, 0x1391))
        for t in range(1, 62):
            p.put(0x09CC, t)
            p.run(0x13C5FD)
            self.assertLess(p.trace.index(0x02DF64), p.trace.index(0x13D299))
            self.assertLess(p.trace.index(0x13D299), p.trace.index(0x13C86F))
            self.assertEqual(p.byte(0x0D4F), max(0, 60 - t))
            self.assertEqual(p.byte(0x0D40), 1 if t < 60 else 0x56)
            self.assertEqual(p.word(0xC1), 0x1393 if t & 1 or t >= 60 else 0x1391)
            self.assertEqual(p.byte(0x0D29) & 14, 8 if t & 2 or t >= 60 else 0)
            self.assertEqual(0x13D2A8 in p.trace, t >= 60)

    def test_press_display_toggle_and_idle_tsb_have_distinct_flag_sources(self):
        for countdown in (0, 1, 255):
            for display in (0, 2, 0x80, 0xFF):
                p = self.probe(d=0x0D18, a=0x4567, x=9, y=10, p=C | V | N)
                p.put(0x0D4F, countdown)
                p.put(0xC1, display)
                p.run(0x13D299)
                new = (display ^ 2) if countdown else (display | 2)
                nz = (N if new & 128 else (Z if not new else 0)) if countdown else (0 if display & 2 else Z)
                self.assertEqual((p.byte(0xC1), p.byte(0x0D4F)), (new, countdown))
                self.assertEqual((p.a, p.x, p.y), (0x4500 | (new if countdown else 2), 9, 10))
                self.assertEqual(p.p & (N | V | Z | C), C | V | nz)

    def test_press_waiting_request_three_cancels_tether_before_latched_warning(self):
        p = press_core(self.image)
        for request, published, broken in ((1, 1, 0), (2, 2, 0), (3, 6, 1), (6, 6, 1), (5, 5, 1)):
            p.put(0x7FCD90, request)
            p.run(0x13C5FD)
            self.assertEqual((p.byte(0x7FCD90), p.byte(0x7FCD96)), (published, broken))
            self.assertEqual((p.byte(0x0D1B), p.byte(0x0D51)), (0, 2))
            self.assertNotIn(0x13C889, p.trace)
        p.put(0x7FCD90, 0)  # Supply the cancellation acknowledgement externally.
        p.run(0x13C5FD)
        self.assertEqual((p.byte(0x7FCD90), p.byte(0x0D1B), p.byte(0x0D51)), (4, 2, 48))
        self.assertNotIn(0x13CEEC, p.trace)

    def test_press_nozzle_break_patches_loaded_background_before_debris(self):
        spec = layouts.GAMES["X3"]
        row = layouts.pointer_rows(self.image, spec)[10]
        layer = layouts.read_layer(layouts.Footprint(self.image), spec, row, True, descriptors=False)
        p = layouts.run_layer(self.image, spec, layer, True)
        p.d, p.x, p.y = 0x0D58, 0, 0
        p.p |= 0x30  # New byte-width actor invocation after loading the background.
        p.put(0x1FAE, 10)
        p.put(0x09C8, row[8], 3)
        for at, word in ((0x1E5D, 0x1600), (0x1E60, 0x600), (0x1E9D, 0x0F00),
                         (0x1EA4, 0x500), (p.d + 5, 0x16A2), (p.d + 8, 0x639)):
            p.put(at, word, 2)
        for off, byte in ((0x39, 1), (0x16, 0x95), (0x18, 0x48), (0x11, 0x53)):
            p.put(p.d + off, byte)
        self.assertEqual(p.byte(0x7EEC00 + 5 * 32 + 15), 7)
        cells = [0x7EB472 + y * 32 + x * 2 for y in range(2) for x in range(4)]
        self.assertEqual([p.word(a) for a in cells], [0x2C0, 0x2C1, 0x25B, 0x25C, 0x2D0, 0x2D1, 0x26B, 0x26C])
        p.run(0x13CA89, limit=2000)
        self.assertEqual([p.word(a) for a in cells], [0, 0, 0x2E0, 0x2E1, 0, 0, 0x2C3, 0x26C])
        self.assertEqual([a for a, _ in p.writes if 0x7EA600 <= a < 0x7EE800],
                         [a + j for a in cells for j in (0, 1)])
        self.assertEqual((p.word(0), p.word(2), p.word(0x20), p.word(0x24)), (0x0FD0, 0x1878, 0xEEA6, 0xF02C))
        self.assertLess(p.trace.index(0x13CA8F), p.trace.index(0x13D002))
        self.assertLess(max(i for i, a in enumerate(p.trace) if a == 0x02C4C4), p.trace.index(0x13D17E))
        self.assertEqual((p.byte(0x7FCD90), p.word(p.d + 1), p.byte(p.d + 3), p.byte(p.d + 59)), (3, 4, 0, 4))
        for index, subtype in enumerate((13, 12, 12, 12)):
            slot = 0x1818 + 32 * index
            self.assertEqual((p.word(slot), p.word(slot + 10)), (1, (subtype << 8) | 0x2B))
            self.assertEqual([p.byte(slot + i) for i in (17, 18, 22, 24)], [0x53, 0xD0, 0x95, 0x48])
            self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (0x16A2, 0x639))

    def test_press_nozzle_attempts_all_four_and_retires_with_insufficient_space(self):
        for free in range(5):
            p = self.probe(d=0x0D58)
            p.put(0x1FAE, 10)
            p.put(p.d + 57, 1)
            first = 0x1D18 - 32 * free
            self.fill(p, 0x1818, first, 32)
            p.run(0x13CA89, limit=3500)
            self.assertEqual(p.trace.count(0x02D9C0), 4)
            self.assertEqual(p.trace.count(0x02DA18), 4 - free)
            self.assertEqual([p.byte(first + 32 * i + 11) for i in range(free)], [13, 12, 12, 12][:free])
            self.assertEqual((p.word(2), p.p & C), (0x1CF8, 0) if free == 4 else (0x2B0C, C))
            self.assertEqual((p.byte(0x7FCD90), p.word(p.d + 1), p.byte(p.d + 59)), (3, 4, 4))
            self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, 0x0D58))

    def test_press_setup_queues_two_tasks_and_only_flood_enables_both_window_channels(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.db, p.d = 6, 0x0D18
        for at, value in ((0x1FAE, 10), (0x0D22, 0x5A), (0x1F3F, 9), (0x1F5D, 1)):
            p.put(at, value)
        tables = (0x7FD040, 0x7FD080, 0x7FD0C0, 0x7FD100)
        for base in tables:
            for offset in range(-1, 43):
                p.put(base + offset, 0xA1)
        p.run(0x13C62B, stop=(0x13C646,))
        self.assertEqual((p.a, p.x, p.y, p.m, p.ix, p.db, p.d), (0, 0xFE, 0x1A, 8, 8, 6, 0x0D18))
        self.assertEqual(p.p & (N | Z), N)
        self.assertEqual([p.word(a) for a in (0x40, 0x42, 0x50, 0x52)], [0x101, 0xB51C, 0x101, 0xB5CC])
        self.assertLess(p.trace.index(0x00B5A5), p.trace.index(0x00B4FF))
        self.assertEqual([p.byte(a) for a in (0x1F19, 0x1F3F, 0x1F5D, 0xF2, 0xC4)], [1, 0x89, 5, 0x70, 3])
        self.assertEqual([p.byte(a) for a in (0xC9, 0xCA)], [2, 0x7F])
        self.assertEqual(asm.read(self.image, 0x068180 + 0x54, 2), bytes.fromhex("4b 84"))
        self.assertEqual(asm.read(self.image, 0x06844B, 5), bytes.fromhex("10 ba db 00 00"))
        self.assertEqual(asm.read(self.image, 0x0CDBBA, 32), bytes.fromhex("00 00 e2 1c a7 2d 6c 42") * 4)
        self.assertEqual([p.word(a) for a in (0x1F60, 0xC1, 0x1FA9, 0xBD, 0xBF)], [112, 0x1313, 0x404, 0, 0])
        self.assertEqual([(a & 0xFFFF, v) for a, v in p.writes if 0x062100 <= a <= 0x0621FF],
                         [(0x2126, 255), (0x2127, 0), (0x212E, 4), (0x212F, 4)])
        for pc, source, dest, size in ((0x13D265, 0x06CEC1, 0x08ED, 14), (0x13D271, 0x06CECF, 0x7FD000, 26)):
            self.assertEqual(p.trace.count(pc), size)
            self.assertEqual(bytes(p.byte(dest + i) for i in range(size)), asm.read(self.image, source, size))
        for base, expected in zip(tables, (255, 255, 0, 0)):
            self.assertEqual((p.byte(base - 1), p.byte(base + 42)), (0xA1, 0xA1))
            self.assertEqual([p.byte(base + i) for i in range(42)], [expected] * 42)
        p.d, p.db = 0, 0
        p.run(0x7E2156)
        self.assertEqual(p.byte(0xC4), 0)
        self.assertFalse(any(0x4300 <= a <= 0x437F for a, _ in p.writes))
        p.d, p.db = 0x1318, 6
        p.put(0x1327, 0x80)
        p.run(0x08D1D6, stop=(0x08D1F0,))
        self.assertEqual((p.byte(0x08ED), p.byte(0x08F4)), (1, 1))
        p.d, p.db = 0, 0
        p.run(0x7E2156)
        self.assertEqual(p.byte(0xC4), 12)
        # The second pointer starts at D004 inside the first run. The second
        # block of four A8 triplets starts at D00D. No scanlines are emulated.
        self.assertEqual([(a, v) for a, v in p.writes if 0x4300 <= a <= 0x437F], [
            (0x4330, 64), (0x4331, 38), (0x4332, 0), (0x4333, 208), (0x4334, 127), (0x4337, 127),
            (0x4320, 64), (0x4321, 39), (0x4322, 4), (0x4323, 208), (0x4324, 127), (0x4327, 127)])

    def test_press_attachment_exhaustion_changes_immediate_lengths_before_next_child(self):
        for free in range(5):
            p = self.probe(d=0x0D18)
            p.put(0x0D18, 1)
            self.fill(p, 0x0D58 + free * 64, 0x10D8, 64)
            p.run(0x13C646, stop=(0x13C658,))  # Stop before DB:$60CD on the misaligned path.
            self.assertEqual(p.trace.count(0x13CD2D), min(free + 1, 4))
            for i in range(free):
                slot = 0x0D58 + i * 64
                self.assertEqual((p.byte(slot + 11), p.byte(slot + 2), p.word(slot + 62)),
                                 (i + 1, 6 + 2 * i, 0x0D18))
            self.assertEqual((p.m, p.ix), (8, 8 if free == 4 else 16))
            self.assertEqual(p.pc, 0x13C65A if free >= 3 else 0x13C658)
            if free < 3:
                self.assertEqual((p.x, p.y), (0x10D8, 0x2002 + free))
                self.assertNotIn(0x13C64D + 5 * free, p.trace)
                self.assertEqual(0x13C656 in p.trace, free < 2)
                self.assertEqual(0x13C64E in p.trace, free == 0)

    def test_press_dispenser_admits_new_cargo_after_the_pour(self):
        # At $13:CD51 the broken nozzle suppresses delivery only until
        # the flood actor raises $7F:CD97. Exercise the real allocator.
        for broken in (0, 1):
            for flooded in (0, 1):
                with self.subTest(broken=broken, flooded=flooded):
                    p = Probe(self.image, db=6, d=0x0D58)
                    p.put(0x7FCD96, broken)
                    p.put(0x7FCD97, flooded)
                    p.run(0x13CD51)
                    admitted = not broken or flooded == 1
                    self.assertEqual(0x02D8DE in p.trace, admitted)
                    self.assertEqual(p.word(0x7FCD92), 0x1318 if admitted else 0)
                    self.assertEqual(p.byte(0x1322), 0x1B if admitted else 0)
                    self.assertEqual(p.word(0x1356), 0x0D58 if admitted else 0)

    def test_press_flood_uses_two_real_markers_and_96_pour_updates_before_signalling(self):
        p = press_core(self.image)
        p.put(0x7FCD96, 1)
        p.put(0x0D1B, 4)
        p.put(0x0D51, 1)
        p.run(0x13C5FD)
        self.assertEqual((p.byte(0x0D1B), p.word(0x1322), p.word(0x1356)), (10, 0x041B, 0x0D18))
        self.assertEqual((p.word(0x131D), p.word(0x1320)), (0x16B5, 0x0694))
        for t in range(1, 164):
            p.put(0x09CB, t)
            p.put(0x09CC, t)
            p.d = 0
            p.run(0x00DC59, limit=3000)
            self.assertEqual((p.byte(0x08ED), p.byte(0x08F4)), (int(t >= 34),) * 2)
            self.assertEqual(0x08D1E6 in p.trace, t == 34)
            self.assertEqual(0x08D202 in p.trace, 34 < t <= 130)
            self.assertEqual(p.word(0xBF), 312 + min(24, max(0, t - 34)))
            self.assertEqual(p.byte(0x134C), 130 - t if 34 <= t <= 130 else 0)
            self.assertEqual(p.byte(0x131B), 0 if t < 34 else 2 if t < 130 else 4 if t < 163 else 6)
            self.assertEqual(p.byte(0x7FCD97), int(t == 163))
            p.d = 0x0D18
            p.run(0x13C5FD, limit=4000)
            self.assertEqual((p.byte(0x0D1B), p.byte(0x0D51)), (10, 0) if t < 163 else (6, 50))
        self.assertEqual((p.word(0x131D), p.word(0x1320)), (5632 + 128, 1536 + 184))

    def test_press_flood_failure_keeps_the_core_waiting_after_a_vacancy_returns(self):
        p = press_core(self.image)
        p.put(0x7FCD96, 1)
        p.put(0x0D1B, 4)
        p.put(0x0D51, 1)
        self.fill(p, 0x1318, 0x1518, 64)
        p.run(0x13C5FD, stop=(0x13C925,))
        self.assertEqual((p.trace.count(0x02D8E3), p.m, p.ix, p.x), (8, 8, 16, 0x1518))
        self.assertNotIn(0x13CE19, p.trace)
        # A separate inclusive invocation also follows the submission and
        # contact calls which narrow the index registers again.
        p = press_core(self.image)
        p.put(0x7FCD96, 1)
        p.put(0x0D1B, 4)
        p.put(0x0D51, 1)
        self.fill(p, 0x1318, 0x1518, 64)
        p.run(0x13C5FD)
        self.assertEqual((p.byte(0x0D1B), p.m, p.ix, p.pc), (10, 8, 8, 0x13C602))
        self.assertEqual(p.trace.count(0x02D8E3), 8)
        p.put(0x1318, 0, 2)
        for _ in range(164):
            p.run(0x13C5FD)
            self.assertIn(0x13C967, p.trace)
            self.assertNotIn(0x13CE11, p.trace)
            self.assertEqual((p.byte(0x0D1B), p.byte(0x7FCD97), p.word(0x1318)), (10, 0, 0))
        p.put(0x7FCD97, 1)
        p.run(0x13C5FD, limit=4000)
        self.assertEqual((p.byte(0x0D1B), p.byte(0x0D51)), (6, 50))


if __name__ == "__main__":
    unittest.main()
