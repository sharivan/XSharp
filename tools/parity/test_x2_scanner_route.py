"""Stage 05 scanner capture, avoidance and Raider Killer handoff on X2 USA.

The long test supplies checkpoint one and raw pad input. The shorter tests
provide individual actor records and controlled pressure at the allocators.
"""

from collections import defaultdict
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_layouts as layouts
from native_probe import M, X, Probe
from test_x2_bank01_pickups import foreground
from test_x2_bank07_snail_entry import _RoomLoader
from test_x2_boss_victory import BODY, clear_queues
from test_x2_crab_rematch import play, run, start, world


ACTORS = tuple(range(BODY, 0x10D8, 64))
PIECES = tuple(range(0x1518, 0x1818, 48))
SHOTS = tuple(range(0x1318, 0x1518, 64))
CENTERS = (4240, 4560, 4912)
THRESHOLDS = (4184, 4496, 4856)


class Resources(_RoomLoader):
    def run(self, pc, **opts):
        if pc == 0x80F8:
            opts["limit"] = 460000
        super().run(pc, **opts)


def stage_five(image):
    """Prepare stage 5 and seed before loading CP1. Return at the end of Ready."""
    p = foreground(image, 5)
    p.run(0x801A, stop={0x8047}, limit=4000)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[5]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    p.put(0x1FAD, 5)
    p.put(0x1FB4, 1)
    p.put(0xD0, 2)
    p.keys, p.requests = [], []
    run(p, 0x972A, limit=50000)
    p.put(0x1FB4, 1)
    start(p)
    return p


def buttons(t):
    if 156 <= t < 169:
        return 0x0200
    if 400 <= t < 1720 and t % 20:
        return 0x8180
    if 36 <= t < 92 or 239 <= t < 263 or 320 <= t < 2025:
        return 0x0100
    return 0


def route(image, count, observe, *, inputs=buttons):
    p = stage_five(image)
    jobs = []
    t = 0

    def step(_=0):
        nonlocal t
        play(p, inputs(t))
        observe(t, p)
        t += 1

    while t < count:
        if p.byte(0xD2) != 4 or p.byte(0x50) == 1:
            raise AssertionError((t, p.byte(0xD2), p.word(0x50)))
        if p.byte(0x40) != 1:
            step()
            continue
        if p.word(0x42) != 0xAD38:
            raise AssertionError((t, p.word(0x42)))
        first = t
        job = Resources(p, step)
        if p.byte(0x40):
            raise AssertionError((t, p.word(0x40)))
        jobs.append((first, len(job.polls), t))
    return p, jobs


def scanner(image, subtype, *, level=0, count=0):
    """Prepare a stationary target centered on one station and a single waiting ID $3D."""
    p = Probe(image, db=6)
    for a, v in ((BODY, 1), (BODY + 10, 0x3D), (BODY + 11, subtype), (BODY + 51, level),
                 (0x1F59, count), (0x09FF, 16), (0x09E6, 1), (0x09D9, 2)):
        p.put(a, v)
    x = CENTERS[subtype]
    for a, v in ((0x09DD, x), (0x09E0, 1608), (0x1E5D, x - 128), (0x1E60, 1500), (0x09F8, 0xA153)):
        p.put(a, v, 2)
    return p


def advance(p):
    """Advance the projectile, type 0 and type 3 scans, keeping player and camera fixed."""
    p.d = 0
    p.p |= M | X
    clear_queues(p)
    p.put(0x1F38, 0)
    p.put(0x09CC, p.byte(0x09CC) + 1)
    p.run(0xCECA, stop={0xCF10}, hooks={0x84FB: lambda c: None}, limit=12000)


def pieces(p):
    return [p.byte(d + 11) for d in PIECES if p.byte(d) and p.byte(d + 10) == 0x14]


def state(p, d=BODY):
    return tuple(p.byte(d + offset) for offset in (0, 1, 2, 3))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class ScannerRoute(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_station_thresholds_lock_ramps_and_cap(self):
        for sub, before, initial, final in ((0, 3, 0, 1), (1, 1, 1, 2), (2, 2, 2, 3), (2, 3, 3, 3)):
            p = scanner(self.image, sub, level=sub, count=before)
            p.put(0x09DD, THRESHOLDS[sub] - 1, 2)
            advance(p)
            self.assertEqual(state(p), (1, 0, 0, 0))
            p.put(0x09DD, THRESHOLDS[sub], 2)
            advance(p)
            self.assertEqual((state(p), p.byte(0x1F59)), ((1, 0, 1, 0), before))
            p.put(0x09DD, CENTERS[sub], 2)
            first, acknowledge, onset = [], [], []
            for t in range(1, 169):
                advance(p)
                if t == 1:
                    self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), (CENTERS[sub], 1608))
                    self.assertEqual(p.word(BODY + 60), (4464, 4864, 5344)[sub])
                self.assertEqual(p.byte(0x1F59), final if t >= 152 else initial)
                if 0x03C614 in p.trace:
                    first.append((t, p.trace.count(0x03C614)))
                if 0x03C694 in p.trace:
                    acknowledge.append((t, p.trace.count(0x03C694)))
                if 0x03C481 in p.trace or 0x03C4DF in p.trace or 0x03C506 in p.trace or 0x03C548 in p.trace:
                    onset.append(t)
                if t == 27:
                    self.assertEqual(pieces(p), list(range(7, -1, -1)))
                if t == 53:
                    self.assertEqual(pieces(p), [])
                if t == 73:
                    self.assertEqual((state(p), p.word(BODY + 32)), ((1, 2, 2, 0), 0xD46A + 5 * sub))
                if t == 74:
                    self.assertEqual(state(p), (1, 2, 6, 0))
                if 76 <= t <= 168:
                    self.assertEqual([p.byte(a) for a in range(0xCB, 0xCE)], [min(t - 76, 16, 168 - t)] * 3)
                    self.assertIn(0xD1E3, p.trace)
                held = 75 <= t < 168
                self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2D)], [127 if held else 0] * 8)
                self.assertEqual((p.byte(BODY), p.byte(0x0A46)), (128, 1) if held else (1, 0))
                if t == 152:
                    self.assertEqual(0x03C52B in p.trace, initial < 3)
            self.assertEqual((first, acknowledge), ([(3, 4), (28, 4)], [(26, 4), (51, 4)]))
            self.assertEqual(onset, [75, 76, 92, 168])

    def test_exit_and_capture_on_the_same_visit_use_the_inclusive_live_player_box(self):
        for level in range(3):
            radius = 11 + 8 * level
            extents = (radius + 6, radius + 14)
            for axis in (0, 1):
                for sign in (-1, 1):
                    for delta in (-1, 0, 1):
                        with self.subTest(level=level, axis=axis, sign=sign, delta=delta):
                            p = scanner(self.image, 2, level=level)
                            dx = sign * (extents[0] + delta) if not axis else 0
                            dy = sign * (extents[1] + delta) if axis else 0
                            p.put(0x09DD, 5344, 2)
                            p.put(0x09E0, 1609, 2)
                            p.put(BODY + 1, 0x060202, 3)  # Pursuit pause and exit check
                            p.put(BODY + 5, 5344 - dx, 2)
                            p.put(BODY + 8, 1608 - dy, 2)
                            p.put(BODY + 32, 0xD46A + 5 * level, 2)
                            p.put(BODY + 52, 15)
                            p.put(BODY + 60, 5344, 2)
                            advance(p)
                            self.assertLess(p.trace.index(0x03C3B9), p.trace.index(0x08D865))
                            self.assertEqual(state(p), (1, 2, 6, 0) if delta <= 0 else (1, 2, 2, 8))

    def test_outbound_piece_capacity_and_delayed_siblings_after_retirement(self):
        ready = scanner(self.image, 2, level=1, count=1)
        for _ in range(187):
            advance(ready)
        self.assertEqual(state(ready), (1, 2, 4, 0))
        for capacity in range(9):
            with self.subTest(capacity=capacity):
                p = deepcopy(ready)
                # Force the allocator's word test to fail above this cutoff.
                # The zero status keeps these synthetic reservations unscheduled.
                for d in PIECES[capacity:]:
                    p.put(d + 1, 1)
                signal = []
                for t in range(68):
                    advance(p)
                    if t == 0:
                        self.assertEqual(pieces(p), list(range(135, 135 - capacity, -1)))
                        self.assertEqual(p.byte(BODY + 53), capacity)
                    if 0x03C465 in p.trace:
                        signal.append(t)
                    if t == 63:
                        self.assertEqual(p.byte(BODY + 1), 4)
                    if t == 64:
                        self.assertEqual(p.word(BODY), 0)
                self.assertEqual(signal, [] if capacity < 4 else [1 if capacity == 4 else 12])
                self.assertEqual(len(pieces(p)), capacity if capacity < 4 else 0)
                if not 1 <= capacity <= 3:
                    continue
                for d in PIECES[:capacity]:
                    self.assertEqual((p.word(d + 45), p.byte(d + 2)), (BODY, 0))
                # Replace the owner with a waiting station. Only the negative
                # byte at the old address releases these surviving pieces.
                p.put(BODY, 1)
                p.put(BODY + 10, 0x3D, 2)
                p.put(0x09DD, 4100, 2)
                advance(p)
                self.assertEqual(p.byte(PIECES[0] + 2), 0)
                p.put(BODY + 53, 128)
                advance(p)
                self.assertEqual(p.byte(PIECES[0] + 2), 1)
                for _ in range(18):
                    advance(p)
                self.assertEqual((pieces(p), p.byte(BODY + 53)), ([], 128 - capacity))

    def test_intro_acknowledgement_for_later_earlier_and_full_enemy_slots(self):
        # Start at the first scanner-repeat request, keeping the combat body
        # stationary. The child is a new type-3 $43 even though its first
        # assembly steps reuse the station logic.
        for index, full in ((0, False), (1, False), (0, True)):
            with self.subTest(index=index, full=full):
                p = Probe(self.image, db=6)
                d, peer = ACTORS[index], ACTORS[1 - index]
                if full:
                    for slot in ACTORS:
                        p.put(slot + 1, 1)
                for a, v in ((d, 1), (d + 1, 0), (d + 2, 6), (d + 10, 0x33), (d + 17, 41),
                             (d + 22, 61), (d + 39, 32), (0x1F59, 1), (0x09FF, 16), (0x09E6, 1),
                             (0x09D9, 2), (0x0A46, 128), (0x1F45, 1), (0x1F4F, 127)):
                    p.put(a, v)
                for a, v in ((0x09DD, 5698), (0x09E0, 1471), (0x1E5D, 5632), (0x1E60, 1296),
                             (0x09F8, 0xA153), (d + 5, 5824), (d + 8, 1460)):
                    p.put(a, v, 2)
                hits = defaultdict(list)
                for t in range(2 if full else 186):
                    advance(p)
                    for pc in (0x039FF7, 0x03C72A, 0x03C769, 0x03C776, 0x03A017):
                        if pc in p.trace:
                            hits[pc].append(t)
                    self.assertEqual(p.byte(0x1F59), 1)
                    signalled = not full and index <= t < 184 + index
                    self.assertEqual(p.byte(0x1F58), 2 if signalled else 0)
                    if not full:
                        self.assertEqual((p.byte(peer + 10), p.word(peer + 5), p.word(peer + 8)), (0x43, 5824, 1460))
                        if index and t == 1:
                            self.assertLess(p.trace.index(0x03C72A), p.trace.index(0x03A012))
                self.assertEqual(state(p, d), (1, 0, 6, 4))
                expected = {0x03A017: [1]} if full else {
                    0x039FF7: [0], 0x03C72A: [index], 0x03C769: [150 + index],
                    0x03C776: [184 + index], 0x03A017: [185]}
                self.assertEqual(dict(hits), expected)

    def test_first_attack_partitions_and_zero_capture_intro(self):
        # Seeds 0..15 keep the upper byte of the tripled word zero. The
        # selector therefore consumes every possible low nibble exactly once.
        table = read(self.image, 0x03A15F, 8)
        self.assertEqual([int.from_bytes(table[i:i + 2], "little") for i in range(0, 8, 2)],
                         [0xA167, 0xA167, 0xA176, 0xA18B])
        for count in range(4):
            p = Probe(self.image, db=6, d=BODY)
            p.put(0x1F59, count)
            if count == 0:
                p.run(0x039FE6)
                self.assertEqual(p.byte(BODY + 2), 8)
                self.assertNotIn(0x00DAE5, p.trace)
            choices = []
            for seed in range(16):
                p.put(0x09D6, seed, 2)
                p.put(BODY + 3, 255)
                p.run(0x03A149)
                self.assertEqual((p.word(0x09D6), p.byte(BODY + 3), p.word(BODY + 32)), (seed, 0, 0xCE26))
                choices.append(p.byte(BODY + 2))
            expected = ([6] * 10 + [2] * 6 if count < 2 else
                        [4] * 6 + [6] * 7 + [2] * 3 if count == 2 else
                        [8] * 4 + [4] * 4 + [6] * 5 + [2] * 3)
            self.assertEqual(choices, expected)

    def test_checkpoint_one_to_raider_killer_with_two_captures_and_one_escape(self):
        # All times start at the first normal $D2=4 pass after Ready.
        expected = {
            0x03C1F7: [420, 694, 955], 0x03C1FA: [421, 695, 956], 0x03C223: [421],
            0x03C27D: [422, 696, 957, 2232, 2546], 0x03C2AB: [447, 721, 982, 2257, 2571],
            0x03C2D3: [471, 745, 1006, 2281, 2595], 0x03C307: [479, 753, 1022, 2299, 2613],
            0x03C330: [510, 1445], 0x03C3CB: [953], 0x03C412: [637, 954, 1590],
            0x03C41E: [637, 954], 0x03C465: [650, 967, 1607, 2433, 2747],
            0x03C481: [511, 1446, 2304, 2618], 0x03C4DF: [526, 1479, 2305, 2619],
            0x03C506: [542, 1495, 2321, 2635], 0x03C52B: [602, 1555],
            0x03C548: [618, 1571, 2397, 2711], 0x03C58B: [636, 1589],
            0x03C592: [701, 1018, 1654, 2480, 2794],
            0x039EA7: [2024], 0x039EED: [2056], 0x039EF6: [2086], 0x039F77: [2087],
            0x039FA5: [2166], 0x039FCB: [2230], 0x039FF7: [2231, 2545],
            0x03C72A: [2231, 2545], 0x03C769: [2381, 2695], 0x03C776: [2415, 2729],
            0x03A017: [2416, 2730], 0x03A047: [2481, 2795], 0x03A09F: [2544, 2858],
            0x03A0E8: [2859], 0x03A152: [2860], 0x03A176: [2860],
            0x03A1B3: [2956], 0x03A1BF: [2956, 3030], 0x03A519: [2989, 3063],
        }
        hits, hp, fire = defaultdict(list), [], []
        stations = {421: (0x0D18, 0, 0), 695: (0x0ED8, 1, 0), 956: (0x0E58, 2, 1)}

        def observe(t, p):
            for pc in set(p.trace).intersection(expected):
                hits[pc].append(t)
            if not hp or hp[-1][1] != p.byte(0x09FF):
                hp.append((t, p.byte(0x09FF)))
            self.assertEqual(p.byte(0x09CC), (t + 1) & 255, t)
            self.assertEqual(p.byte(0x1F59), int(t >= 602) + int(t >= 1555), t)
            if t == 384:
                self.assertEqual((world(p), p.word(BODY + 10)), ((4096, 1727, 3968, 1536), 0x3D))
            if t in stations:
                d, subtype, level = stations[t]
                self.assertEqual((p.byte(d + 10), p.byte(d + 11), p.byte(d + 51)), (0x3D, subtype, level))
                self.assertEqual((p.word(d + 5), p.word(d + 8)), (CENTERS[subtype], 1608))
            if t == 637:
                self.assertLess(p.trace.index(0x03C41E), p.trace.index(0x03C1E3))
            if t == 954:
                self.assertEqual(p.word(0x0E58), 1)
                self.assertNotIn(0x03C1E3, p.trace)
            if t == 2023:
                self.assertEqual(world(p), (5696, 1471, 5568, 1296))
                self.assertEqual((p.word(BODY + 10), p.word(BODY + 5), p.word(BODY + 8)), (51, 5824, 1460))
            if 2024 <= t <= 2859:
                self.assertEqual((p.word(0x1E6E), p.word(0x1E70)), (5632, 5632))
                self.assertEqual(p.byte(0x1F58), 2 if 2231 <= t < 2415 or 2545 <= t < 2729 else 0)
            if t in (2231, 2545):
                self.assertLess(p.trace.index(0x039FF7), p.trace.index(0x03C72A))
                self.assertEqual((p.word(0x0D58), p.word(0x0D62)), (0x0201, 0x0743))
            if t in (2415, 2729):
                self.assertLess(p.trace.index(0x03A012), p.trace.index(0x03C776))
                self.assertEqual(p.byte(BODY + 3), 2)
            if t == 2860:
                self.assertEqual((p.word(BODY + 2), p.word(0x09D6)), (4, 3632))
            if t in (2989, 2990, 3027, 3028, 3063, 3064):
                fire.append((t, p.byte(SHOTS[0]), p.byte(SHOTS[0] + 1), p.word(SHOTS[0] + 10)))

        p, jobs = route(self.image, 3065, observe)
        self.assertEqual(jobs, [(363, 12, 374), (1839, 18, 1856)])
        self.assertEqual(dict(hits), expected)
        self.assertEqual(hp, [(0, 16), (133, 15), (435, 14), (771, 13), (879, 12),
                              (1062, 11), (1162, 10), (2923, 6), (3015, 2)])
        self.assertEqual(fire, [(2989, 1, 0, 21), (2990, 1, 2, 21), (3027, 1, 4, 21), (3028, 0, 0, 21),
                                (3063, 1, 0, 21), (3064, 1, 2, 21)])
        self.assertEqual((world(p), p.byte(0x1F59)), ((5666, 1471, 5632, 1296), 2))


if __name__ == "__main__":
    unittest.main()
