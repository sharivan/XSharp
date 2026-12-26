"""X2 USA Magna Centipede probes."""

from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from native_placements import DIRECTORIES, decode_directory
from test_x2_bank01_pickups import foreground


BODY = 0x0D18
TAIL = BODY + 64


def body(image, stage):
    index, address = {5: (118, 0x29E918), 12: (18, 0x29FDB7)}[stage]
    e = decode_directory(image, DIRECTORIES["X2"])[stage][2][index]
    if (e.address, e.kind, e.selector, e.parameter) != (address, 3, 0x34, 0):
        raise ValueError("Unexpected Magna Centipede event")
    p = foreground(image, stage)
    p.run(0x00CE41, limit=1400)
    p.put(0x7F5E, 0)
    for a in range(0x6000, 0x6460):
        p.put(a, 0)  # Synthetic block-copy source on the device side.
    p.put(0x1E5D, e.x - 192, 2)
    p.put(0x1E60, e.y - 186, 2)
    p.put(0x09DD, e.x - 128, 2)
    p.put(0x09E0, e.y, 2)
    p.put(0x09FF, 16)
    p.put(BODY, 1)
    p.put(BODY + 5, e.x, 2)
    p.put(BODY + 8, e.y, 2)
    p.put(BODY + 10, e.selector)
    return p


def tick(p, t, hooks=None):
    for address in (0xA4, 0xE9, 0xEA, 0x09D3):
        p.put(address, 0)
    p.put(0x09CC, t & 255)
    p.run(0x00D1C1, hooks={0x00849D: lambda cpu: None, 0x008457: lambda cpu: None,
                          **(hooks or {})}, limit=20000)


@lru_cache(maxsize=2)
def before_jump(image, stage):
    """Visit zero enters the body. Only the type-three scan runs, without player motion."""
    p = body(image, stage)
    events = {pc: [] for pc in (0x04B740, 0x04AC3E, 0x04B205, 0x04AC46, 0x04AC54,
                                 0x04AC97, 0x08DD02, 0x04ADDD, 0x04AEEE)}
    samples = {}
    for t in range(413):
        tick(p, t)
        for pc, times in events.items():
            if pc in p.trace:
                times.append(t)
        if t in (30, 31, 90, 91, 138, 139, 140, 141, 204, 205, 206, 207, 412):
            samples[t] = tuple(p.byte(BODY + x) for x in (1, 2, 3, 16, 15, 39, 44)) + (
                p.byte(TAIL + 1), p.byte(TAIL + 16), p.byte(TAIL + 15), p.trace.count(0x00D859))
    return p, events, samples


def landing_samples(image, stage=5, player_y=177):
    """Yield t, action, phase, local integer X/Y, fractions, signed VX/up words
    (raw bits), orientation, contact byte, command, tail script and actor marker.
    Set local player Y just before the first timer tie. Two action draws use seed zero.
    """
    p = deepcopy(before_jump(image, stage)[0])
    left, top = p.word(0x1E5D), p.word(0x1E60)
    p.put(0x09E0, top + player_y, 2)
    for t in range(413, 534):
        tick(p, t)
        yield (t, p.byte(BODY + 2), p.byte(BODY + 3), p.word(BODY + 5) - left, p.word(BODY + 8) - top,
               p.byte(BODY + 4), p.byte(BODY + 7), p.word(BODY + 26), p.word(BODY + 28),
               p.byte(BODY + 51), p.byte(BODY + 43), p.byte(0x09A2) if p.byte(0x09D3) else 0,
               p.byte(TAIL + 16), p.byte(BODY + 15))
        if p.word(BODY + 2) == 0:
            return


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04Centipede(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_both_role_visits_across_arrival_marker_and_gauge(self):
        for stage in (5, 12):
            p, events, rows = before_jump(self.image, stage)
            self.assertEqual(events, {
                0x04B740: list(range(31)), 0x04AC3E: [31], 0x04B205: [31],
                0x04AC46: list(range(32, 92)), 0x04AC54: list(range(92, 141)),
                0x04AC97: list(range(142, 205, 2)), 0x08DD02: [206],
                0x04ADDD: [227, 320], 0x04AEEE: [275, 368],
            })
            self.assertEqual((p.word(BODY + 12), p.word(TAIL + 12)), (TAIL, BODY))
            self.assertEqual((p.word(BODY + 10), p.word(TAIL + 10)), (0x0034, 0x0134))
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), (p.word(TAIL + 5), p.word(TAIL + 8)))
            # State, action, phase, countdown, marker, HP, attack countdown.
            # Then tail state, consumed selector, marker and total submissions.
            self.assertEqual(rows[30][7:], (0, 0, 0, 1))
            self.assertEqual(rows[31], (0, 4, 0, 60, 128, 0, 0, 2, 0, 128, 2))
            self.assertEqual(rows[90][3], 1)
            self.assertEqual(rows[91], (0, 6, 0, 0, 0, 0, 0, 2, 8, 0, 2))
            self.assertEqual(rows[138], rows[91])
            self.assertEqual(rows[139], (0, 6, 0, 0, 128, 0, 0, 2, 8, 0, 2))
            self.assertEqual(rows[140], (0, 8, 0, 2, 0, 0, 0, 2, 9, 0, 2))
            self.assertEqual(rows[141][3], 1)
            self.assertEqual((rows[204][5], rows[205][5]), (160, 160))
            self.assertEqual(rows[206], (2, 0, 0, 60, 0, 160, 20, 2, 9, 128, 2))
            self.assertEqual(rows[207], (2, 0, 1, 60, 128, 32, 20, 2, 0, 128, 2))
            self.assertEqual((rows[412][3], rows[412][6]), (1, 1))

    def test_first_timer_tie_changes_landing_contact_by_room_and_player_height(self):
        for stage in (5, 12):
            for y in (176, 177):
                rows = {r[0]: r[1:] for r in landing_samples(self.image, stage, y)}
                self.assertEqual(rows[413][:4], (2 if y == 176 else 6, 0, 192, 187))
                self.assertEqual(rows[443][1:8], (4, 192, 187, 0, 0, 64512 if y == 176 else 65024, 2048))
                self.assertEqual(rows[444][7], 1952)
                if y == 176:
                    impact, x, z, fraction, flags = 486, 51, 187, 160, 6
                    self.assertEqual(rows[465][:6], (4, 0, 104, 105, 0, 224))
                else:
                    impact, x, z, fraction, flags = ((497, 99, 68, 192, 10) if stage == 5
                                                      else (501, 80, 36, 0, 8))
                    self.assertEqual(rows[472][:6], (4, 0, 136, 115, 0, 64))
                    self.assertEqual(rows[472][8], 128)
                self.assertEqual(rows[impact][:6], (4, 2, x, z, 0, fraction))
                self.assertEqual(rows[impact][9:12], (flags, 0, 3))
                self.assertEqual(rows[impact + 1][:6], (4, 4, x, z, 0, fraction))
                self.assertEqual(rows[impact + 1][10:12], (9, 4))
                self.assertEqual([t for t, data in rows.items() if data[10]], [impact + 1])
                self.assertEqual((max(rows), rows[impact + 30][:2]), (impact + 30, (0, 0)))
                self.assertEqual(rows[impact + 30][8], 64 if y == 176 else 128)

    def test_failed_tail_allocation_still_uses_the_cached_slot(self):
        for stale in (0, BODY + 128):
            p = self.probe(BODY)
            for d in range(BODY, 0x10D8, 64):
                p.put(d + 1, 2)  # Even a zero occupancy byte cannot admit a nonzero header word.
            p.put(BODY + 12, stale, 2)
            p.put(stale + 16, 0x99)
            p.put(BODY + 17, 0xD5)
            p.run(0x04AC0B)
            self.assertNotIn(0x04B2F8, p.trace)
            self.assertLess(p.trace.index(0x04B2F2), p.trace.index(0x04B352))
            self.assertEqual((p.word(BODY + 12), p.byte(stale + 16), p.byte(BODY + 16)), (stale, 128, 60))
            self.assertIn((0x060000 + stale + 16, 128), p.writes)
            p.put(BODY + 16, 1)
            p.run(0x04AC46)
            self.assertEqual(p.byte(stale + 16), 0x88)
            p.put(BODY + 4, 0xABCDE, 3)
            p.put(BODY + 7, 0x12345, 3)
            p.put(BODY + 51, 0x80)
            p.run(0x04B379)
            self.assertEqual((p.word(stale + 5), p.word(stale + 8), p.byte(stale + 17)), (0xABC, 0x123, 0x95))

    def test_second_send_overwrites_the_first_even_while_hidden(self):
        for lost, hidden in ((0, 0), (0, 64), (1, 0)):
            p = self.probe(BODY)
            p.put(BODY + 12, TAIL, 2)
            p.put(BODY + 22, 0x3F)
            p.put(TAIL + 22, 0x3F)
            p.put(TAIL + 1, 2)
            p.put(TAIL + 44, hidden)
            p.put(0x1F55, lost)
            for script in (8, 9):
                p.a = script
                p.run(0x04B352)
                self.assertEqual(p.byte(TAIL + 16), 128 + script)
            p.d = TAIL
            p.run(0x04B1FA)
            self.assertEqual((p.byte(TAIL + 16), p.byte(TAIL + 15)), (9, 0))
            self.assertEqual(0x00D859 in p.trace, not (lost or hidden))
            first_duration = p.byte(TAIL + 19)
            p.run(0x04B1FA)
            self.assertEqual((first_duration, p.byte(TAIL + 19)), (6, 5))

    def test_earlier_tail_slot_delays_command_consumption_by_one_scan(self):
        for earlier in (False, True):
            owner, tail = (TAIL, BODY) if earlier else (BODY, TAIL)
            p = self.probe()
            p.put(owner, 1)
            p.put(owner + 2, 2)
            p.put(owner + 10, 0x34)
            p.put(owner + 55, 256, 2)
            p.put(owner + 58, 256, 2)
            p.put(owner + 5, 704, 2)
            p.put(owner + 8, 1210, 2)
            tick(p, 31)
            self.assertEqual((p.word(owner + 12), p.word(tail + 12)), (tail, owner))
            self.assertEqual((p.byte(tail + 1), p.byte(tail + 16)), (0, 128) if earlier else (2, 0))
            tick(p, 32)
            self.assertEqual((p.byte(tail + 1), p.byte(tail + 16)), (2, 0))
            p.put(owner + 16, 1)
            tick(p, 91)
            self.assertEqual(p.byte(tail + 16), 0x88 if earlier else 8)
            tick(p, 92)
            self.assertEqual(p.byte(tail + 16), 8)


if __name__ == "__main__":
    unittest.main()
