"""X3 USA bank $05 call-site and dependency checks.

These probes execute the pinned CPU instructions on synthetic slot and display
state. Audio requests are intercepted at the CPU boundary. No media is rendered.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Bank05Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    @staticmethod
    def fill(p, start, end, stride):
        for slot in range(start, end, stride):
            p.put(slot + 1, 1)

    def countdown(self, owner, *, full=False):
        p = self.probe()
        if full:
            self.fill(p, 0x0D18, 0x10D8, 64)
        p.put(owner, 1, 2)
        p.put(owner + 10, 0x40)
        p.put(owner + 5, 2592, 2)
        p.put(owner + 8, 544, 2)
        p.put(0x1E5D, 2336, 2)
        p.put(0x1E60, 448, 2)
        p.put(0x09CC, 1)
        p.put(0x1F5D, 2)
        p.run(0x00DCC0, limit=2000)
        return p

    def test_timer_initialization_copies_target_words_twice_if_later_free(self):
        owner, tens = 0x0D18, 0x0D58
        p = self.countdown(owner)
        self.assertEqual((p.trace.count(0x05C2A5), p.trace.count(0x05C2B1)), (2, 448))
        self.assertEqual((p.byte(0x00C1), p.word(0x1F60), p.word(0x7FCDA4)), (0x17, 0xCA, 3000))
        self.assertEqual([p.word(owner + off) for off in (0, 2, 10, 0x34, 0x36)], [0x0201, 0, 0x40, 60, 0])
        self.assertEqual([p.word(tens + off) for off in (0, 2, 10, 0x34, 0x36)], [0x0201, 2, 0x140, 60, 5])
        self.assertEqual((p.word(tens + 5), p.word(tens + 8)), (2576, 544))
        self.assertEqual(p.byte(0xA5), 0)
        p.d = tens
        p.put(0x7FC95F, 0xA5)
        p.put(0x7FCA40, 0xAA)
        p.run(0x05C2A5)
        self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0xFFFF, 0x4E, 0x40, tens, 6, 8, 8))
        self.assertEqual((p.byte(0x7FC95F), p.byte(0x7FCA40)), (0xA5, 0xAA))
        self.assertEqual([a for a, _ in p.writes if a >> 16 == 0x7F], list(range(0x7FC960, 0x7FCA40)))
        self.assertTrue(all(p.byte(0x7FC960 + i) == v
                            for i, v in enumerate(asm.read(self.image, 0x06C76E, 224))))

    def test_timer_full_enemy_pool_leaves_units_and_timeout_independent(self):
        for protection in (0, 1, 2, 3):
            p = self.countdown(0x0D18, full=True)
            self.assertEqual(p.trace.count(0x05C2A5), 1)
            self.assertNotIn(0x05C155, p.trace)
            self.assertEqual(p.word(0x7FCDA4), 3000)
            p.put(0x1F5D, protection)
            p.put(0x7FCDA4, 1, 2)
            p.put(0x0D18 + 0x36, 1)
            p.put(0x09FF, 16)
            p.run(0x00DCC0)
            self.assertEqual((p.word(0x7FCDA4), p.word(0x0D18 + 0x36), p.byte(0xA5)), (0, 0x0100, 8))
            self.assertEqual((p.byte(0x09FE), p.byte(0x09FF)), (0, 16) if protection & 2 else (127, 128))
            self.assertEqual(0x04D065 in p.trace, not protection & 2)
            self.assertNotIn(0x05C2B8, p.trace)
            p.run(0x00DCC0)
            self.assertNotIn(0x04D065, p.trace)
            self.assertEqual(p.word(0x7FCDA4), 0)

    def test_timer_complete_deadline_commands_tint_and_digit_transfer_order(self):
        # Make the initial scheduler decisions from ROM. After that step only
        # the two admitted actions in ascending slot order, with a drained queue.
        for earlier_child in (False, True):
            owner, tens = (0x0D58, 0x0D18) if earlier_child else (0x0D18, 0x0D58)
            p = self.countdown(owner)
            self.assertEqual(p.trace.count(0x05C2A5), 1 if earlier_child else 2)
            p.run(0x00DCC0)
            self.assertEqual((p.word(0x7FCDA4), p.word(owner + 0x34), p.word(tens + 0x34)),
                             (2999, 59, 60 if earlier_child else 59))
            self.assertEqual(p.byte(0xA5), 8 if earlier_child else 16)
            commands, changes, skipped = [], [], []
            hooks = {0x01802B: lambda q: commands.append((q.a & 255, q.word(0x7FCDA4)))}
            for tick in range(2, 3003):
                p.put(0xA5, 0)
                left = max(0, 3000 - tick)
                for slot in sorted((owner, tens)):
                    p.d = slot
                    p.run(0x05C199 if slot == owner else 0x05C1F2, hooks=hooks, limit=7000)
                    if 0x02E016 in p.trace:
                        changes.append((p.word(0x7FCDA4), left))
                        self.assertEqual(p.trace.count(0x02E022), 112)
                self.assertEqual((p.word(0x7FCDA4), p.byte(owner + 0x36)),
                                 (left, (left + 59) // 60 % 10))
                self.assertEqual(p.byte(tens + 0x36), (max(0, 3000 - tick + int(earlier_child)) + 59) // 600)
                if p.byte(0xA5) == 8:
                    skipped.append(left)
                    self.assertEqual(p.word(0x0601), 0x0890)
                else:
                    self.assertEqual((p.byte(0xA5), p.word(0x0601), p.word(0x0609)),
                                     (16, 0x088F, 0x0890) if earlier_child else (16, 0x0890, 0x088F))
            self.assertEqual(skipped, [539 if earlier_child else 540])
            alarms = [2880, 2640, 2400, 2160, 1920, 1800, 1680, 1560, 1440, 1320, 1200, 1080,
                      960, 840, 688, 600, 540, 480, 420, 360, 300, 240, 180, 120, 60, 0]
            self.assertEqual(commands, [(0x55, value) for value in alarms])
            schedule = [2400, 2160, 1944, 1714, 1566, 1404, 1260, 1134, 1017, 907,
                        810, 729, 648, 576, 513, 459, 405, 360, 324, 288]
            self.assertEqual(changes, [(v, v - int(earlier_child)) for v in schedule])
            self.assertEqual((p.byte(owner + 0x39), p.byte(tens + 0x38)), (52, 40))
            self.assertEqual(p.word(0x06C6FC + 40), 4046)


    def test_timer_bursts_per_record_draw_two_rng_values_only_after_reservation(self):
        for free in (0, 1, 2):
            for clock in (15, 16):
                p = self.countdown(0x0D18)
                self.fill(p, 0x1818 + free * 32, 0x1D18, 32)
                p.put(0x09D6, 0x1273, 2)
                p.put(0x09CC, clock)
                p.run(0x00DCC0, limit=1600)
                count = free if clock == 16 else 0
                self.assertEqual(p.trace.count(0x05C247), 2)
                self.assertEqual((p.trace.count(0x04BE35), p.word(0x09D6)),
                                 (count * 2, (0x1273, 0xA650, 0xD618)[count]))
                for index, (dx, dy) in enumerate(((55, 166), (242, 214))[:count]):
                    slot = 0x1818 + index * 32
                    self.assertEqual([p.word(slot + i) for i in (0, 5, 8, 10, 20)],
                                     [0x0101, 2336 + dx, 448 + dy, 0x10, 0x8598])
                    self.assertEqual((p.byte(slot + 17), p.byte(slot + 22)), (0x24, 8))

    def test_digit_queue_uses_byte_cursor_and_payload_wraps_after_header(self):
        for digit in range(10):
            p = self.probe(d=0x0D58, a=digit, p=C | V)
            p.put(0xA5, 0xFC)
            p.put(2, 1, 2)
            p.run(0x05C32D)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.x), (0x0D58, 6, 8, 8, 4))
            self.assertEqual((p.word(0x10), p.byte(0xA5)), (0xC862 + digit * 8, 4))
            self.assertEqual((p.byte(0x6FC), p.word(0x6FD), p.byte(0x6FF)), (0x81, 0x088F, 4))
            self.assertTrue(all(p.byte(0x600 + j) == p.byte(0x060000 + p.word(0x10) + 3 + j)
                                for j in range(4)))

    def test_each_digit_reads_its_record_before_publishing_eight_queue_bytes(self):
        class Recorder(Probe):
            def _data(self, name, mode, arg, pc):
                if pc == 0x05C339 or mode == "iy":
                    self.reads.append((pc, self._effective(mode, arg), self.m, self.ix, self.d, self.db))
                return super()._data(name, mode, arg, pc)

        for digit in range(10):
            record = 0x06C862 + 8 * digit
            fields = [(0x05C339, 0x06C84E + 2 * digit, 16),
                      (0x05C345, record, 8), (0x05C357, record + 1, 16)]
            fields.extend((0x05C367, record + offset, 8) for offset in range(3, 7))
            fields.append((0x05C345, record + 7, 8))
            for tens in (0, 1):
                for cursor in (0, 0x24, 0xF8, 0xFC):
                    with self.subTest(digit=digit, tens=tens, cursor=cursor):
                        owner = 0x0D18 + tens * 0x40
                        p = Recorder(self.image, d=owner, db=6, a=digit, p=C | V)
                        p.reads = []
                        p.put(0xA5, cursor)
                        p.put(2, tens, 2)
                        p.run(0x05C32D)
                        self.assertEqual(p.reads, [(*field, 8, 0, 6) for field in fields])
                        self.assertEqual((p.d, p.db, p.m, p.ix, p.s, p.y), (owner, 6, 8, 8, 0x1FF, 7))
                        self.assertEqual((p.p & (C | N | Z | V), p.byte(record + 7)), (C, 0))
                        end = (cursor + 8) & 255
                        self.assertEqual((p.byte(0xA5), p.x, p.word(0x10)), (end, end, record & 65535))
                        self.assertEqual((p.byte(0x600 + cursor), p.word(0x601 + cursor),
                                          p.byte(0x603 + cursor)), (0x81, 0x0890 - tens, 4))
                        self.assertTrue(all(p.byte(0x600 + ((cursor + 4 + j) & 255)) ==
                                            p.byte(record + 3 + j) for j in range(4)))

    def test_vile_pilot_bullet_and_companion_have_independent_capacity(self):
        for full_shots in (False, True):
            for full_effects in (False, True):
                for facing in (0, 64):
                    p = self.probe(d=0x0D18)
                    p.put(p.d + 5, 3, 2)
                    p.put(p.d + 8, 8, 2)
                    p.put(p.d + 0x0F, 64)
                    p.put(p.d + 0x11, facing)
                    if full_shots:
                        self.fill(p, 0x1318, 0x1518, 64)
                    if full_effects:
                        self.fill(p, 0x1818, 0x1D18, 32)
                    calls = []
                    hooks = {0x01802B: lambda q: calls.append(
                        (q.a & 255, q.byte(q.d + 0x3B), q.byte(0x1318), q.byte(0x1818)))}
                    p.run(0x05A6A7, hooks=hooks)
                    self.assertEqual(calls, [(0x70, 1, int(not full_shots), int(not full_effects))])
                    self.assertLess(p.trace.index(0x02D8DE), p.trace.index(0x02D859))
                    if not full_shots:
                        self.assertEqual((p.word(0x1322), p.word(0x1354)), (0x042B, p.d))
                    if not full_effects:
                        self.assertEqual((p.word(0x181D), p.word(0x1820)), (0xFFFB if facing else 11, 0xFFF8))
                        self.assertEqual((p.word(0x1832), p.word(0x1834)), (0, 0))
                    p.run(0x05A6A7, hooks=hooks)
                    self.assertEqual(len(calls), 1)
                    self.assertNotIn(0x05AA37, p.trace)

    def test_vile_rush_trail_samples_before_motion_at_clock_multiples_of_four(self):
        for facing in (0, 64):
            for clock in (0, 1, 2, 3, 4, 252, 255):
                p = self.probe(d=0x0D18)
                p.put(p.d + 5, 128, 2)
                p.put(p.d + 8, 100, 2)
                p.put(p.d + 0x11, facing)
                p.put(p.d + 0x1A, 0x0400 if facing else 0xFC00, 2)
                p.put(0x09CC, clock)
                p.put(0x181C, 0xDD)
                p.put(0x181F, 0x28)
                p.run(0x05A7DB, stop=(0x05A7E2,))
                self.assertEqual((p.word(p.d + 5), p.m, p.ix), (132 if facing else 124, 8, 8))
                if clock & 3:
                    self.assertNotIn(0x02DF8A, p.trace)
                else:
                    self.assertEqual([p.word(0x1818 + i) for i in (0, 2, 5, 8, 20, 26, 28)],
                                     [0x0101, 0x10, 104 if facing else 152, 124, 0xA98E, 0, 192])
                    self.assertEqual((p.byte(0x181C), p.byte(0x181F)), (0xDD, 0x28))

    def test_vile_both_pilot_effects_move_for_24_admitted_passes(self):
        for start, initial_y, speed in [(0x05AA37, 112, 0), (0x05AA52, 152, 192)]:
            p = self.probe(d=0x0D18)
            p.put(p.d + 5, 128, 2)
            p.put(p.d + 8, 128, 2)
            p.run(start)
            for visit in range(1, 26):
                p.run(0x00DB07)
                self.assertEqual(0x02D636 in p.trace, visit <= 24)
                self.assertEqual(p.word(0x181F), initial_y * 256 - speed * min(visit, 24))
                self.assertEqual(p.word(0x1818), 0x0101 if visit <= 24 else 0)
            self.assertIn(0x02D928, p.trace)

    def test_vile_passage_applies_six_changes_independent_of_effects_and_refresh_clip(self):
        cells = [0x7E3280, 0x7E3260, 0x7E3240, 0x7E2E9E, 0x7E2E7E, 0x7E2E5E]
        destinations = [0x5500, 0x54C0, 0x5480, 0x511E, 0x50DE, 0x509E]
        for free in (0, 1, 3):
            for camera, visible in [(0x0800, 6), (0x07F0, 3), (0x0100, 0)]:
                p = self.probe(d=0x0D18)
                self.fill(p, 0x1818 + free * 32, 0x1D18, 32)
                p.put(0x1E5D, camera, 2)
                p.put(0x1E60, 0x0200, 2)
                p.put(0x7EE848, 3)
                p.put(0x7EE849, 5)
                p.put(0x1FD8, 0x11)
                p.put(0x1F5F, 0xFF)
                for cell in cells:
                    p.put(cell, 0xFFFF, 2)
                events = []
                p.run(0x05AA06, stop=(0x05AA1F,), limit=3000, hooks={
                    0x01802B: lambda q: events.append((q.a & 255, q.byte(0x1818), q.byte(0x1FD8)))})
                self.assertEqual(events, [(0x23, 0, 0x11)])
                self.assertEqual(p.trace.count(0x04D6AE), 3)
                self.assertEqual([a for a in p.trace if a in (0x04BEC0, 0x00BB6C)], [0x04BEC0, 0x00BB6C] * 6)
                self.assertEqual([a for a, _ in p.writes if a in cells], cells)
                self.assertEqual([p.word(cell) for cell in cells], [0x13C, 0x12C, 0x11C, 0, 0, 0])
                self.assertEqual(p.word(0xA6), visible * 16)
                self.assertEqual([p.word(0x7EF001 + i * 16) for i in range(visible)], destinations[6-visible:])
                self.assertEqual([p.byte(a) for a in (0x1FD8, 0x1F5F, p.d + 0x39, p.d + 0x3A, 0x1F18)],
                                 [0x31, 0x7E, 0xFF, 12, 3])
                for i in range(3):
                    slot = 0x1818 + 32 * i
                    self.assertEqual(p.byte(slot), int(i < free))
                    if i < free:
                        self.assertEqual((p.word(slot + 10), p.word(slot + 5), p.word(slot + 8)),
                                         (0x0502, 0x08F8, 0x0230 + 16 * i))

    def test_vile_shield_clock_bit_is_overridden_by_expiry(self):
        for clock in range(8):
            for timer in (0, 1, 2):
                p = self.probe(d=0x0D18, p=C | V)
                p.put(0x09CC, clock)
                p.put(p.d + 0x11, 0xD7)
                p.put(p.d + 0x39, timer)
                p.put(p.d + 3, 2)
                p.run(0x05AE51)
                expected = 0xD5 | (0 if timer == 1 else clock & 2)
                self.assertEqual((p.byte(p.d + 0x11), p.byte(p.d + 0x39)), (expected, (timer - 1) & 255))
                self.assertEqual((p.byte(p.d + 3), p.byte(p.d + 0x28), p.byte(0x1F57)),
                                 (4, 29, 29) if timer == 1 else (2, 0, 0))
                self.assertEqual(p.byte(0), clock & 2)

    def test_vile_wreck_clocks_draw_before_allocation_even_when_full(self):
        for clock, seed, after, command, x, y in [
            (0, 0x1273, 0xF242, 0x23, 112, 112), (16, 0x0100, 0x1B27, 0x26, 116, 148),
            (8, 0x1273, 0xA650, None, 144, 112), (9, 0x1273, 0x1273, None, 0, 0),
        ]:
            for full in (False, True):
                p = self.probe(d=0x0D18)
                p.put(0x09CC, clock)
                p.put(0x09D6, seed, 2)
                p.put(p.d + 5, 128, 2)
                p.put(p.d + 8, 128, 2)
                p.put(0x1F57, 3)
                if full:
                    self.fill(p, 0x1818, 0x1D18, 32)
                calls = []
                p.run(0x05AF56, stop=(0x05AF73,), hooks={0x018000: lambda q: calls.append(q.a & 255)})
                self.assertEqual((p.byte(p.d + 0x3B), p.byte(0x1F18)), (4, 8))
                self.assertEqual((p.word(0x09D6), calls), (after, [command] if command else []))
                self.assertEqual(p.trace.count(0x04BE35), 0 if clock & 7 else 3 if command else 2)
                if not full and not clock & 7:
                    self.assertEqual((p.word(0x181D), p.word(0x1820), p.word(0x1822)), (x, y, 0x0502))
                else:
                    self.assertEqual(p.byte(0x1818), 0)


    def test_vile_wreck_transfer_depends_on_incoming_palette_and_clock_alignment(self):
        # A controlled color value across both ranges. The clocks are advanced
        # together here. Other actors and the visibility tail are not stepped.
        for color, exit_visit in ((0x7FFF, 65), (0x4210, 185), (0, 313)):
            p = self.probe(d=0x0D18)
            for address in range(0x0300, 0x0500, 2):
                p.put(address, color, 2)
            p.run(0x05AF16, stop=(0x05AF7B,), limit=3600)
            self.assertEqual((p.byte(p.d + 0x39), p.byte(0x1F57)), (60, 0))
            tint, effects, commands = [], [], []
            for visit in range(1, exit_visit + 1):
                p.put(0x09CB, visit & 255)
                p.put(0x09CC, visit & 255)
                p.run(0x05AF56, stop=(0x05AF73, 0x05AF7B), limit=8500,
                      hooks={0x018000: lambda q: commands.append(visit)})
                if 0x02E016 in p.trace:
                    tint.append(visit)
                if 0x04D6AE in p.trace:
                    effects.append(visit)
                self.assertEqual(p.pc, 0x05AF73 if visit == exit_visit else 0x05AF7B)
            self.assertEqual(tint, list(range(64, exit_visit, 8)))
            self.assertEqual(effects, list(range(8, exit_visit, 8)))
            self.assertEqual(commands, list(range(16, exit_visit, 16)))
            self.assertEqual((p.byte(0x1F57), p.word(0x0320), p.word(0x0480)), (3, 0x7FFF, 0x7FFF))


if __name__ == "__main__":
    unittest.main()
