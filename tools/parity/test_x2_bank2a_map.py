"""X2 USA Hunter rotation, indicator handshake and map band probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe


MAP = 0x1E58
BAND = 0x1E98
OLD = 0x1FD6
OFFSETS = (4, 10, 2, 14, 12, 0, 8, 6)


def acquired(p, mask):
    """Map stage bits zero through seven to the native low bytes in weapon order."""
    for i, offset in enumerate(OFFSETS):
        p.put(0x1FBB + offset, 64 if mask >> i & 1 else 0)


def prediction(mask, slots):
    """Reference rotation for a new unique weapon, using only the still-free stages."""
    count = mask.bit_count()
    if count < 2:
        return 0, 0, 0
    fresh = count == 2 and not any(slots)
    old = (8, 3, 6) if fresh else slots
    remaining = {i + 1 for i in range(8) if not mask & 1 << i}
    after = [0] * 3
    for index in (2, 1, 0):
        previous = old[index]
        if previous == 128:
            after[index] = previous
        elif remaining and previous and (fresh or not mask & (1 << (previous - 1))):
            after[index] = min(remaining, key=lambda stage: (stage - previous - 1) % 8)
            remaining.remove(after[index])
    return tuple(after)


def next_cases(states):
    """One new clear. Allow a recovered part only where a static Hunter room is present."""
    for mask, slots in states:
        for stage in range(1, 9):
            bit = 1 << (stage - 1)
            if not mask & bit:
                yield mask | bit, slots
                if stage != 3 and stage in slots:
                    updated = list(slots)
                    updated[slots.index(stage)] = 128
                    yield mask | bit, tuple(updated)


def map_passes(image, mask, slots, end):
    """One stage-select controller then one family-one scan per visit.

    Supply the queue drains and count both clock bytes from one. The C4 ready
    status and presentation completion are explicit. Stop at the input phase.
    """
    p = Probe(image, db=6)
    p.run(0x801A, stop={0x8047}, limit=4000)
    p.run(0xCE41, limit=1400)
    for address, value in ((0x7F5E, 0), (0x6620, 0), (0x1FAE, 0), (0x1FD5, 18)):
        p.put(address, value)
    acquired(p, mask)
    for i, value in enumerate(slots):
        p.put(OLD + i, value)
    hooks = dict.fromkeys((0xAFB6, 0x815F, 0x8457, 0x849D), lambda c: None)
    for t in range(1, end + 1):
        p.d, p.db = 0, 6
        p.put(0x09CB, t & 255)
        p.put(0x09CC, t & 255)
        for a in (0xE9, 0xEA, 0x9D3, 0x1F38, 0xA4, 0xA5):
            p.put(a, 0)
        p.run(0xBC69, hooks=hooks, stop={0xBF11}, limit=23000)
        if p.pc == 0xBF11:
            break
        trace = list(p.trace)
        if p.byte(0xA5):
            p.run(0x7E227F, limit=1300)
        yield t, p, trace, tuple(span(p, 0x1F54, 3))
        if p.byte(MAP + 1) == 10:
            break


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank2AMap(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_distinct_new_clear_inputs_and_rejection_continuation(self):
        # Cross-check both independent stage-to-weapon lookups.
        self.assertEqual(tuple(read(self.image, 0x069977, 8)), OFFSETS)
        self.assertEqual(tuple(read(self.image, 0x069BA3, 8)), OFFSETS)
        p = self.probe(MAP)
        states = {(0, (0, 0, 0))}
        rejected, sizes = 0, []
        for n in range(1, 9):
            cases = set(next_cases(states))
            states = set()
            for mask, slots in sorted(cases):
                acquired(p, mask)
                for i, value in enumerate(slots):
                    p.put(OLD + i, value)
                p.put(MAP + 0x2E, 0)
                p.run(0x2AABA2)
                self.assertEqual(p.byte(MAP + 0x2C), n)
                p.run(0x2AABB7)
                p.run(0xBE54)
                expected = prediction(mask, slots)
                self.assertEqual(tuple(span(p, OLD, 3)), expected, (mask, slots))
                if 0x2AAC7E in p.trace:
                    rejected += 1
                    self.assertEqual(expected[1], 0)
                    self.assertEqual(p.trace[p.trace.index(0x2AAC7E) + 1], 0x2AACA5)
                    self.assertNotIn(0x2AAC80, p.trace)
                states.add((mask, expected))
            sizes.append((len(cases), len(states)))
        self.assertEqual(sizes, [(8, 8), (28, 28), (193, 172), (958, 827),
                                 (2761, 1777), (2929, 984), (1080, 160), (104, 8)])
        self.assertEqual(rejected, 1598)

    def test_three_indicator_acknowledgements_before_rotation_and_new_requests(self):
        # Two previous clears (stages 1 and 2) followed by stage 4 with no recovery.
        slots = prediction(3, (0, 0, 0))
        self.assertEqual(slots, (3, 4, 7))
        requests, acknowledgements, changes, new = [], [], [], []
        for t, p, trace, after in map_passes(self.image, 11, slots, 260):
            self.assertEqual(trace.count(0xD008), 1)
            self.assertLess(trace.index(0xBC87), trace.index(0xD008))
            if t == 1:
                self.assertEqual(tuple(span(p, OLD, 3)), (3, 0x44, 7))
                self.assertEqual([p.word(0x1822 + i * 32) for i in range(3)], [0x803D, 0x813D, 0x823D])
            if 0xBE34 in trace:
                requests.append(t)
            if any(pc in trace for pc in (0x01F47F, 0x01F34C, 0x01F2CC)):
                acknowledgements.append((t, after))
            if 0x2AABEB in trace:
                self.assertEqual(after, (0, 0, 0))
                self.assertLess(trace.index(0x2AAC7E), trace.index(0x2AACA5))
                changes.append((t, tuple(span(p, OLD, 3))))
            if 0xBE85 in trace:
                new.append(t)
        self.assertEqual(requests, [39, 82, 114])
        self.assertEqual(acknowledgements, [(80, (0, 0, 0)), (112, (0, 0, 0)), (148, (0, 0, 0)),
                                            (182, (1, 0, 0)), (185, (1, 255, 0)), (228, (1, 255, 1))])
        self.assertEqual(changes, [(149, (5, 0, 8))])
        self.assertEqual(new, [151, 184, 187])
        self.assertEqual((t, p.byte(MAP + 1), p.word(0x1F57)), (259, 10, 0x0101))

    def test_marker_pool_failure_retries_only_in_new_assignment_phase(self):
        p = self.probe(MAP)
        for a in range(0x1818, 0x1D18, 32):
            p.put(a, 1)
        p.run(0xBD3D, limit=1800)
        self.assertEqual((p.trace.count(0xDA97), p.byte(MAP + 1), p.byte(MAP + 2)), (3, 2, 0))
        p.run(0xBEB9)
        p.run(0xBE34)
        for _ in range(3):
            p.run(0xBE40)
            self.assertEqual((p.byte(MAP + 2), p.byte(0x1F54)), (4, 1))
        p.put(MAP + 1, 8)
        p.put(MAP + 2, 2)
        p.run(0xBE85)
        self.assertEqual(p.byte(MAP + 2), 2)
        p.put(0x1818, 0)
        p.run(0xBE85)
        self.assertEqual((p.byte(MAP + 2), p.word(0x1822)), (4, 0x003D))

    def verify_publication(self, p, band):
        # Compare the ordered WRAM writes without retaining any color payload in fixtures.
        base = 0x05D800 if band < 2 else 0x05F042
        source = 0x050000 | int.from_bytes(read(self.image, 0x069982 + 2 * band, 2), "little")
        self.assertEqual(source, (0x05D816, 0x05F082, 0x05F088, 0x05F08E, 0x05F058)[band])
        writes = [(a, v) for a, v in p.writes if 0x3C0 <= a & 65535 < 0x400]
        self.assertEqual([a for a, v in writes], [*range(0x3C0, 0x400), *range(0x3D6, 0x3DC)])
        self.assertTrue(bytes(v for a, v in writes) == read(self.image, base, 64) + read(self.image, source, 6))
        self.assertTrue(span(p, 0x3D6, 6) == read(self.image, source, 6))
        self.assertEqual((p.trace.count(0x2AAF18), p.trace.count(0x2AAF2E)), (64, 6))
        self.assertEqual((p.db, p.d, p.m, p.ix), (6, MAP, 8, 8))

    def test_full_course_with_cursor_reversal_and_repeated_forced_refresh(self):
        p = self.probe(MAP)
        p.put(0x1E84, 8)
        p.put(0x1E81, 63)
        p.put(0x1E82, 63)
        changes = []
        for t in range(1, 266):
            p.run(0x2AADF2, limit=600)
            y, band = p.word(BAND + 8), p.byte(BAND + 0x2A)
            self.assertEqual(p.word(0xB7), y & 511)
            if 0x2AAEFA in p.trace:
                self.verify_publication(p, band)
                changes.append((t, y, band))
            self.assertEqual(p.byte(0xA1), len(changes))
            if t in (3, 133):
                # The actual controller updates the map before accepting a direction.
                p.put(0xAD, 2 if t == 3 else 1)
                p.run(0x2AAB3F)
                p.run(0xBF31)
                self.assertEqual((p.byte(0x1E81), p.byte(0x1EBF)), (54 if t == 3 else 63, 0))
        self.assertEqual(changes, [
            (2, 256, 4), (3, 256, 4), (36, 320, 3), (52, 352, 2), (68, 384, 1), (84, 416, 0),
            (183, 414, 1), (199, 382, 2), (215, 350, 3), (231, 318, 4), (264, 256, 4), (265, 256, 4),
        ])

    def test_all_integer_band_boundaries_and_idle_return(self):
        p = self.probe(MAP)
        previous = 255
        for y in range(256, 513):
            p.put(BAND + 1, 6)
            p.put(BAND + 8, y - 2, 2)
            p.put(BAND + 0x2A, previous)
            p.put(0xA1, 255)
            p.run(0x2AADF2, limit=600)
            band = sum(y < limit for limit in (320, 352, 384, 416))
            self.assertEqual((p.word(BAND + 8), p.byte(BAND + 0x2A)), (y, band))
            if band == previous:
                self.assertIn(0x2AAEF9, p.trace)
                self.assertEqual(p.byte(0xA1), 255)
            else:
                self.verify_publication(p, band)
                self.assertEqual(p.byte(0xA1), 0)
            previous = band

    def test_force_both_endpoints_and_ignore_high_byte_of_word_load(self):
        for latch, band in ((1, 0), (255, 4)):
            p = self.probe(MAP)
            p.put(0x1EBF, latch)
            for t in range(1, 4):
                p.run(0x2AADF2, limit=600)
                self.assertEqual((p.word(BAND + 0x2A), p.byte(0xA1)), (0xFF00 | band, t))
                self.verify_publication(p, band)
