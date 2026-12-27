"""X2 USA held charge and selection probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe


PLAYER = 0x09D8
COUNTERS = (19, 20, 49, 79, 80, 99, 139, 140, 199, 200)
SCENARIOS = [(source, count) for source in (0, 2, 4) for count in COUNTERS
             if source == 0 or count in (49, 99, 140, 200)]
NATIVE = ("t selection counter phase level timer index first second released request "
          "actor energy restore bind toggle").split()


def arm(image, source):
    p = Probe(image, db=6, d=PLAYER)
    for off, value in ((0, 1), (1, 2), (0x11, 64), (0x1E, 64), (0x27, 16), (0x2B, 4),
                       (0x33, source), (0x37, 64), (0x67, (3, 1, 7)[source//2]), (0x69, 64)):
        p.put(PLAYER + off, value)
    for off, value in ((5, 136), (8, 192), (0x20, 0xA153), (0x5C, 0x178), (0x5F, 0xFA80)):
        p.put(PLAYER + off, value, 2)
    p.put(0x1FD0, 2)
    p.put(0x1FBA, 0xDC00, 2)
    p.put(0x1FBC, 0xDC00, 2)
    p.put(0x1F23, 4 if source == 0 else 0)
    p.put(0x1F18, 9)
    return p


def empty_queues(p):
    for a in (0xA1, 0xA2, 0xA4, 0xE9, 0x1F38, 0x1F1E):
        p.put(a, 0)


def warm(p, count):
    # Initial activation costs one call without an increment. Isolate the
    # common clock so attack-specific held-input behavior cannot pre-fire.
    for t in range(count + 1):
        empty_queues(p)
        p.put(0x09CC, t)
        p.run(0x08BBD1, limit=4500)


def row(p, t):
    v = [p.byte(PLAYER+off) for off in (0x33, 0x57, 0x58, 0x5B, 0x5A, 0x82, 0x8E, 0x8F)]
    request = next((val for a, val in p.writes if a & 65535 == PLAYER+0x59 and val), 0)
    actor = p.byte(0x10E2) if p.byte(0x10D8) else 0
    return dict(zip(NATIVE, (t, *v, (2 if request == 4 else 1) if actor else 0,
                             request, actor, p.word(0x1FBA), p.trace.count(0x08BD44),
                             p.trace.count(0x018011), p.trace.count(0x08BE56)), strict=True))


def held_selection(image, source, count):
    """Make one selection while Shot remains held. Release on visit seven."""
    p = arm(image, source)
    warm(p, count)
    result = [row(p, 0)]
    for t in range(1, 8):
        empty_queues(p)
        edge = {0: 16, 2: 0, 4: 32}[source] if t == 1 else 0
        p.put(PLAYER+0x36, edge)
        p.put(PLAYER+0x3A, edge)
        p.put(PLAYER+0x37, 64 if t < 7 else 0)
        p.put(0x09CC, count + t)
        p.run(0x089428, limit=16000)
        if p.trace.index(0x08BECC) >= p.trace.index(0x08BBD1):
            raise AssertionError("Selection did not precede charge processing")
        result.append(row(p, t))
    return result


def selection_samples(image):
    return {case: held_selection(image, *case) for case in SCENARIOS}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08ChargeSwitch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_all_destination_limits_and_copy_order(self):
        # Only one extra ownership bit at a time. The all-clear case cycles
        # from zero back to the base helper through BF38 without BF56.
        limits = (3, 1, 7, 1, 1, 2, 2, 1, 1, 1, 1)
        writes = (0, 32, 16, 16, 16, 16, 16, 32, 24, 32, 16)
        for index, limit in enumerate(limits):
            selection = 2*index
            for edge in (16, 32):
                p = self.probe(PLAYER)
                if selection:
                    p.put(0x1FB9 + selection, 0x40)
                p.put(PLAYER+0x3A, edge)
                p.put(PLAYER+0x36, edge)
                p.put(PLAYER+0x11, 0xBF)
                p.put(PLAYER+0x87, 0x41)
                p.put(PLAYER+0x57, 49)
                p.put(PLAYER+0x58, 4)
                p.put(PLAYER+0x5A, 3)
                p.put(PLAYER+0x5B, 4)
                p.put(PLAYER+0x8F, 2)
                p.put(0xA1, 0x1234, 2)
                p.put(0x1F64, 6)
                p.run(0x08BECC, limit=8500)
                self.assertEqual((8, 8, PLAYER, 6), (p.m, p.ix, p.d, p.db))
                self.assertEqual((selection, limit, 49, 4), tuple(p.byte(PLAYER+i) for i in (0x33, 0x67, 0x57, 0x58)))
                self.assertEqual((2, 1, 0, 0, 0) if selection else (0xBF, 0x41, 3, 4, 2),
                                 tuple(p.byte(PLAYER+i) for i in (0x11, 0x87, 0x5A, 0x5B, 0x8F)))
                self.assertEqual((0, 32, 0, 20, 0) if selection else (4, 0, 0, 19, 0),
                                 tuple(p.byte(i) for i in (0x1F23, 0x1F38, 0xA1, 0xA2, 0x1F64)))
                self.assertEqual(writes[index], sum(0x0500 <= a & 65535 < 0x0600 for a, _ in p.writes))
                call = (0x8549, 0x018011, 0x8707, 0x018000)
                self.assertEqual(([0x8549, 0x018011, 0x8707] if selection else []) + [0x018000, 0x018011],
                                 [pc for pc in p.trace if pc in call])

    def test_nonzero_first_marker_skips_reset_and_counter_increments_wrap(self):
        for first in (0, 1, 2):
            p = arm(self.image, 0)
            p.put(PLAYER+0x8E, first)
            p.put(PLAYER+0x8F, 2)
            p.put(PLAYER+0x5A, 0x0102, 2)
            p.put(PLAYER+0x3A, 16)
            p.put(PLAYER+0x36, 16)
            p.put(0xA2, 0x46FF, 2)
            p.put(0x1F38, 254)
            p.run(0x08BECC, limit=10000)
            self.assertEqual((0x0102, 2) if first else (0, 0), (p.word(PLAYER+0x5A), p.byte(PLAYER+0x8F)))
            self.assertEqual(first, p.byte(PLAYER+0x8E))
            self.assertEqual(first == 0, 0x08BD44 in p.trace)
            self.assertEqual((30, 0, int(not first), 70), tuple(p.byte(i) for i in (0x1F38, 0xA1, 0xA2, 0xA3)))

    def test_chord_takes_base_path_and_eligibility_precedes_it(self):
        for blocked in (0, 1):
            p = arm(self.image, 2)
            p.put(PLAYER+0x35, blocked)
            p.put(PLAYER+0x3A, 32)
            p.put(PLAYER+0x36, 48)
            p.put(PLAYER+0x5A, 0x0201, 2)
            p.put(0x1F64, 0x4E)
            p.run(0x08BECC, limit=10000)
            self.assertNotIn(0x08BF56, p.trace)
            self.assertEqual(not blocked, 0x08BF86 in p.trace)
            self.assertEqual((2, 0x4E) if blocked else (0, 0), (p.byte(PLAYER+0x33), p.byte(0x1F64)))
            self.assertEqual(0x0201, p.word(PLAYER+0x5A))

    def test_switch_stock_gate_survives_dispatch_and_buster_bypasses_it(self):
        # Seed distinct markers to distinguish copying the bytes from
        # reconstructing them from the phase. Run the entire input visit.
        cases = (
            # source, shoulders, held, initial and final charge, destination
            (0, 16, False, (200, 0, 1, 2, 4, 0, 2), (200, 0, 0, 0, 4, 0, 0), 2),
            (0, 16, False, (140, 0, 1, 2, 6, 1, 1), (140, 0, 1, 1, 6, 1, 1), 2),
            (0, 16, True, (2, 2, 1, 1, 4, 0, 2), (3, 2, 0, 0, 4, 0, 0), 2),
            (0, 16, True, (140, 8, 1, 2, 6, 1, 2), (141, 8, 1, 1, 6, 1, 2), 2),
            (2, 16, True, (140, 8, 1, 2, 6, 1, 2), (141, 8, 1, 1, 6, 1, 2), 4),
            (2, 32, True, (49, 4, 4, 1, 2, 0, 0), (50, 4, 4, 2, 0, 0, 0), 0),
            (2, 48, True, (49, 4, 4, 1, 2, 0, 0), (50, 4, 4, 2, 0, 0, 0), 0),
            (4, 16, True, (140, 8, 1, 2, 6, 1, 2), (141, 8, 1, 1, 6, 1, 2), 0),
        )
        fields = (0x57, 0x58, 0x5B, 0x5A, 0x82, 0x8E, 0x8F)
        for source, edge, held, initial, expected, destination in cases:
            with self.subTest(source=source, edge=edge, initial=initial):
                p = arm(self.image, source)
                for off, value in zip(fields, initial, strict=True):
                    p.put(PLAYER+off, value)
                p.put(PLAYER+0x36, edge)
                p.put(PLAYER+0x3A, edge)
                p.put(PLAYER+0x37, 64 if held else 0)
                p.put(0x09CC, 1)
                p.run(0x089428, limit=16000)
                self.assertEqual(destination, p.byte(PLAYER+0x33))
                self.assertEqual(bool(destination), 0x08BF56 in p.trace)
                self.assertEqual(bool(destination) and not initial[5], 0x08BD44 in p.trace)
                self.assertEqual(expected, tuple(p.byte(PLAYER+off) for off in fields))

    def test_held_edge_then_release(self):
        for source, count in ((0, 19), (0, 49), (0, 79), (0, 99), (0, 139), (0, 140), (4, 49), (2, 49)):
            with self.subTest(source=source, counter=count):
                rows = held_selection(self.image, source, count)
                self.assertEqual([source] + [2]*7, [r["selection"] for r in rows])
                self.assertEqual([count + min(6, t) for t in range(8)], [r["counter"] for r in rows])
                self.assertEqual([0]*7 + [2 if count >= 139 else 1], [r["released"] for r in rows])
                self.assertEqual((4, 16, 0xDA00) if count >= 139 else
                                 (8 if count >= 79 else 2, 7, 0xDB00),
                                 tuple(rows[7][k] for k in ("request", "actor", "energy")))
                if count in (49, 99) and source != 2:
                    self.assertEqual((1, 2), (rows[1]["restore"], rows[1]["bind"]))
                    self.assertEqual([(0, 0, 0)]*6, [(r["level"], r["timer"], r["toggle"]) for r in rows[1:7]])
                if count == 140:
                    self.assertEqual((0, 1, 1), tuple(rows[1][k] for k in ("restore", "first", "second")))
                    self.assertEqual((0, 0), (rows[7]["first"], rows[7]["second"]))

    def test_selected_command_ids_and_restored_word_slot(self):
        # Observe the command ID before dispatch only. No downstream device.
        for selection in range(0, 22, 2):
            for request in (0, 2, 4, 6, 8, 10):
                calls = []
                p = self.probe(PLAYER, ix=16, x=0x125A)
                p.put(PLAYER+0x33, selection)
                p.put(PLAYER+0x59, request)
                p.run(0x08C4E9, hooks={0x8549: lambda c: calls.append(c.a & 255)})
                target = read(self.image, 0x06AFC4+selection+int(request == 4), 1)[0]
                if not selection:
                    target = {2: 4, 6: 5, 8: 5}.get(request, target)
                self.assertEqual([target] if target < 128 else [], calls)
                self.assertEqual((16, 0x125A, 8, PLAYER), (p.ix, p.x, p.m, p.d))

    def test_both_admission_sites_publish_command_before_activation_gate(self):
        for entry, site in ((0x08B711, 0x08B720), (0x08B79A, 0x08B7D3)):
            for request, command, actor in ((0, 1, 0), (2, 4, 1), (4, 5, 3), (6, 5, 29), (8, 5, 3)):
                for suppress in (0, 1):
                    p = arm(self.image, 0)
                    p.put(PLAYER+0x59, request)
                    p.put(PLAYER+0x3D, suppress)
                    calls = []

                    def issue(cpu):
                        calls.append((cpu.a & 255, cpu.byte(0x1F1E), cpu.byte(0x10D8), cpu.byte(PLAYER+0x35)))

                    p.run(entry, hooks={0x8549: issue}, limit=5000)
                    self.assertIn(site, p.trace)
                    self.assertEqual([(command, actor+1, 0, 0)], calls)
                    self.assertEqual((1-suppress, 1-suppress), (p.byte(0x10D8), p.byte(PLAYER+0x35)))
