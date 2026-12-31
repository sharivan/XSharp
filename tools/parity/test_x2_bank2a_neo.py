"""X2 USA Neo Sigma entrance, projectiles and HP admission probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_layouts import GAMES, pointer_rows
import native_placements as placements
from native_probe import Probe
from test_x2_bank01_pickups import foreground
from test_x2_bank29_hologram import text_states
from test_x2_bank29_reunion import map_writes
from test_x2_boss_victory import clear_queues
from test_x2_room_effects import NEO
from test_x2_water import launch


def neo_room(image):
    """Stock layout. Supply grounded pose, camera and the stage-five placement."""
    p = foreground(image, 5)
    row = pointer_rows(image, GAMES["X2"])[5]
    for a, v in ((0x09C5, row[3]), (0x09C8, row[8])):
        p.put(a, v, 3)
    p.put(0x1FEC, row[3] >> 16)
    e = placements.decode_directory(image, placements.DIRECTORIES["X2"])[5][2][50]
    if (e.address, e.kind, e.selector, e.parameter, e.x, e.y) != (0x29E71A, 3, 0x67, 0, 3712, 2048):
        raise ValueError("Unexpected Neo Sigma placement")
    launch(p, NEO, e)
    for a, v in ((0x09DD, 3712), (0x09E0, 3488), (0x1E5D, 3584), (0x1E60, 3328), (0x09D6, 0x634B),
                 (0x09D8, 0x0201), (0x09F8, 0xA153), (0x0A09, 0x9609)):
        p.put(a, v, 2)
    for a, v in ((0x1FAE, 4), (0x0A03, 4), (0x09FF, 16), (0x1FD1, 16), (0x1F39, 1), (0x09E6, 0x81)):
        p.put(a, v)
    # B275: the continuous stage route reaches the lower arena with
    # TM=$13, TS=$00. The dialogue temporarily enables BG3.
    p.put(0xC1, 0x13)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    for a in range(0x7F80, 0x7F92):
        p.put(a, 0)
    return p


def neo_step(p, t):
    """Scan in game order. Acknowledge the loader and output queues between visits."""
    p.d = 0
    clear_queues(p)
    p.put(0x1F38, 0)
    p.put(0xA5, 0)
    p.put(0x09CB, t & 255)
    p.run(0xCE8C, stop={0xCF10}, limit=48000, hooks={0x8457: lambda c: None, 0x849D: lambda c: None})
    trace, writes = list(p.trace), list(p.writes)
    if p.byte(0x40):
        p.put(0x40, 0)
    p.run(0xCF2F, stop={0xCF3C}, limit=26000)
    return trace + p.trace, writes + p.writes


def neo_visits(image, end=782):
    """Apply the text worker's two status bytes and task state after each small scan."""
    p = neo_room(image)
    timeline = None
    for t in range(1, end + 1):
        trace, writes = neo_step(p, t)
        if 0xEA07 in trace:
            selector = next(p.byte(a + 6) for a in range(0x1818, 0x1D18, 32)
                            if p.byte(a) and p.byte(a + 10) == 0x2A)
            if selector != 0x35 or timeline:
                raise ValueError("Unexpected opening message")
            timeline = text_states(image, selector, t, 1)
        if timeline:
            for a, v in zip((0x60, 0x1F50, 0x1F51), timeline.popleft()):
                p.put(a, v)
        yield t, p, trace, writes


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank2ANeo(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_placement_to_first_decision_runs_actor_projectile_and_window_in_order(self):
        d = NEO
        posts = (199, 219, 238, 255, 271, 286, 300, 314, 327, 339, 351, 362, 373)
        releases = tuple(t - 1 for t in posts[1:]) + (383,)
        anchors = {1: 0x0100, 2: 2, 3: 0x0202, 4: 0x0402, 35: 0x0602, 92: 0x0802, 122: 0x0A02,
                   197: 4, 198: 0x0204, 383: 6, 384: 0x0206, 610: 0x0406, 670: 8, 671: 0x0208,
                   679: 0x0408, 688: 0x0608, 782: 0, 783: 0x0202}
        palettes = {3: 0, 137: 0, 152: 32, 167: 64, 182: 96, 197: 128}
        for t, p, trace, writes in neo_visits(self.image, 783):
            self.assertEqual(p.byte(0x09CC), t & 255)
            self.assertEqual(p.byte(d + 1), 2 if t >= 782 else 0)
            self.assertEqual(p.word(0x1F1F), d if t >= 670 else 0)
            self.assertEqual(p.byte(0x1F72), 0)
            self.assertEqual(p.byte(0x1F3F), 128 if 384 <= t < 609 else 0)
            self.assertEqual(p.byte(0x60), 2 if 475 <= t < 559 else 0)
            self.assertEqual(0xEA07 in trace, t == 475)
            self.assertEqual(0x2AE083 in trace, t in posts)
            self.assertEqual(0x2AE6DE in trace, t in palettes)
            self.assertEqual(trace.count(0x2AEC3F), 2 if t in releases else 0)
            if t in anchors:
                self.assertEqual(p.word(d + 2), anchors[t], t)
            if t in palettes:
                offset = palettes[t]
                self.assertEqual(trace.count(0x2AE6CC), 64)
                for source, destination in ((0x05F134, 0x0320), (0x05F1D4, 0x03A0)):
                    self.assertEqual(span(p, destination, 32), read(self.image, source + offset, 32))
            if t == 1:
                self.assertEqual([(a & 65535, v) for a, v in writes if a & 65535 in (0x0A7B, 0x1F18)],
                                 [(0x0A7B, 0x9E), (0x1F18, 15)])
            if t == 3:
                self.assertEqual(p.word(0x1822), 0x3B33)
            if t == 4:
                self.assertEqual((p.word(d + 5), p.word(d + 8), p.word(0x1E78), p.word(0x1E7E)),
                                 (3776, 3487, 3328, 3328))
                projected = map_writes(self.image, 10)
                self.assertEqual(len(projected), 28)
                self.assertEqual([(a, v) for a, v in writes if 0x7E2800 <= a < 0x7EA600], projected)
            if t == 35:
                self.assertEqual(p.byte(0x0A7B), 0xBA)
            if t == 92:
                self.assertLess(trace.index(0x08B634), trace.index(0x2AE006))
                self.assertEqual((p.word(0x09DA), p.word(0x09DD), p.byte(0x09DC)), (0x083A, 3632, 176))
            if t == 198:
                self.assertEqual(span(p, 0xC9, 5), bytes([0, 144, 16, 16, 16]))
            if t in posts:
                index = posts.index(t)
                self.assertEqual((p.byte(0x1F60), p.byte(0x134F), p.byte(0x138F)), (2, 2 * index, 2 * index + 1))
                self.assertEqual((p.word(0x1322), p.word(0x1362)), (0x0C2F, 0x0C2F))
            if t in releases:
                self.assertEqual([v for a, v in writes if a & 65535 == 0x1F60], [1, 0])
                self.assertLess(trace.index(0x2AEC3F), trace.index(0x2AE0A0))
                self.assertEqual(p.byte(d + 0x35), 2 * (1 + releases.index(t)))
            if t == 383:
                self.assertEqual([v for a, v in writes if a & 65535 == 0xCD], [252, 0])
                self.assertEqual(span(p, 0xC9, 5), bytes([0, 16, 0, 0, 0]))
            if 679 <= t <= 781:
                self.assertEqual(p.byte(0x1F60), int(t >= 688))
            if 688 <= t <= 782:
                hp = 0 if t < 718 else min(32, (t - 718) // 2 + 1) | 128
                self.assertEqual(p.byte(d + 0x27), hp)
                self.assertEqual(0x2AE195 in trace, 718 <= t <= 780 and t % 2 == 0)
            if t in (385, 386, 609, 610, 782):
                self.assertEqual(span(p, 0xC1, 2), bytes([0x17 if 386 <= t < 610 else 0x13, 0]))
            if t == 782:
                self.assertEqual(span(p, 0xC9, 5), bytes([0, 16, 0, 0, 0]))
                self.assertEqual((p.byte(0x0A7B), p.byte(0x1F60), p.word(d + 0x20)), (128, 255, 0))
            if t == 783:
                self.assertEqual((p.word(0x09DA), p.word(d + 0x20), p.word(0x09D6)), (0x0200, 0xDC37, 0x2974))
                self.assertLess(trace.index(0x2AE1DF), trace.index(0x2AE249))
                self.assertLess(trace.index(0x2AE249), trace.index(0x2AE644))

    def test_small_slot_full_still_copies_both_first_bands(self):
        for full in (False, True):
            p = self.probe(NEO)
            if full:
                for a in range(0x1818, 0x1D18, 32):
                    p.put(a, 0x0100, 2)
            p.put(NEO + 2, 2)
            p.put(NEO + 0x35, 0x60)
            p.put(0xA1, 250)
            p.run(0x2ADF28, limit=1800)
            self.assertEqual((p.byte(0xA1), p.word(NEO + 2), p.d, p.db, p.m, p.ix), (1, 0x0202, NEO, 6, 8, 8))
            self.assertEqual((p.a & 255, p.x, p.y), (2, 0xC0, 32))
            self.assertEqual(p.word(0x1822), 0 if full else 0x3B33)
            self.assertEqual((p.word(0x181D), p.word(0x1820)), (0, 0) if full else (3712, 3328))
            self.assertEqual(span(p, 0x0320, 32), read(self.image, 0x05F134, 32))
            self.assertEqual(span(p, 0x03A0, 32), read(self.image, 0x05F1D4, 32))

    def test_two_support_checks_use_different_gates_and_zero_is_a_separate_visit(self):
        p = self.probe(NEO)
        p.put(NEO + 2, 0x0202, 2)
        p.put(0x0A03, 0x80)
        p.run(0x2ADF28)
        self.assertEqual((p.word(NEO + 2), p.word(0x1E78)), (0x0202, 0))
        p.put(NEO + 3, 4)
        p.put(NEO + 0x34, 1)
        p.put(0x0A03, 4)
        p.run(0x2ADF28)
        self.assertEqual((p.byte(NEO + 0x34), p.byte(0x0A7B)), (0, 0))
        p.put(0x0A03, 0)
        p.run(0x2ADF28)
        self.assertEqual((p.byte(NEO + 3), p.byte(0x0A7B)), (4, 0))
        p.put(0x0A03, 4)
        p.run(0x2ADF28)
        self.assertEqual((p.byte(NEO + 3), p.byte(0x0A7B)), (6, 0xBA))

    def test_math_setup_posts_second_command_only_when_1f39_nonzero(self):
        for flag in (0, 1, 0x80):
            p = self.probe(NEO)
            p.put(0x1F39, flag)
            p.put(NEO + 2, 4)
            p.put(NEO + 0x16, 0x94)
            p.put(0xC9, 0xFF)
            calls = []
            p.run(0x2ADF28, hooks={pc: lambda c, target=pc: calls.append((target, c.a & 255))
                                   for pc in (0x849D, 0x8457)})
            self.assertEqual(calls, [(0x849D, 0x63)] + ([(0x8457, 0x2D)] if flag else []))
            self.assertEqual((p.word(NEO + 2), span(p, 0xC9, 5)), (0x0204, bytes([0, 144, 16, 16, 16])))
            self.assertLess(p.trace.index(0x2AE05D), p.trace.index(0x08C690))

    def test_missed_pair_requests_survive_the_first_opportunity_to_advance(self):
        for free in range(3):
            p = self.probe(NEO)
            for slot in range(0x1318 + free * 64, 0x1518, 64):
                p.put(slot, 0x0100, 2)
            p.put(NEO, 1)
            p.put(NEO + 2, 0x0204, 2)
            p.put(NEO + 10, 0x67)
            p.put(NEO + 0x16, 0x94)
            p.put(NEO + 5, 3776, 2)
            p.put(NEO + 8, 3487, 2)
            p.put(NEO + 0x34, 2)
            p.put(0x09FF, 16)
            p.put(0x1E5D, 3584, 2)
            p.put(0x1E60, 3328, 2)
            p.put(0xCD, 16)
            p.run(0x2ADF28)
            self.assertEqual((p.byte(0x1F60), p.trace.count(0xDB1C), p.trace.count(0x2AE5B1)), (2, 2, free))
            decrements = []
            for t in range(1, 20 if free == 2 else 65):
                p.d = 0
                clear_queues(p)
                p.run(0xCECA, stop={0xCF10}, limit=8000)
                decrements.extend([t] * p.trace.count(0x2AEC3F))
                self.assertEqual(p.byte(0x1F60), 2 - (free if t >= 19 else 0))
            self.assertEqual(decrements, [19] * free)
            self.assertEqual((p.word(NEO + 2), p.byte(NEO + 0x35), p.byte(0xCD)),
                             (0x0204, 2, 12) if free == 2 else (0x0404, 0, 16))

    def test_health_wait_accepts_any_nonzero_and_only_32_releases(self):
        for ack in (0, 1, 2, 255):
            p = self.probe(NEO)
            p.put(NEO + 2, 0x0408, 2)
            p.put(0x1F60, ack)
            p.run(0x2AE174)
            self.assertEqual((p.byte(NEO + 3), p.byte(NEO + 0x34)), (6, 30) if ack else (4, 0))
        for hp in (0, 31, 32, 33, 160):
            p = self.probe(NEO)
            p.put(NEO + 2, 0x0608, 2)
            p.put(NEO + 0x27, hp)
            p.put(NEO + 0x34, 1)
            p.run(0x2AE182)
            self.assertEqual(p.byte(NEO + 0x34), 2)
            if hp & 127 == 32:
                self.assertEqual((p.byte(0x0A7B), p.byte(0x1F60), p.byte(NEO + 1), p.word(NEO + 2)), (128, 255, 2, 0))
                self.assertEqual(p.byte(NEO + 0x27), hp)
            else:
                self.assertEqual((p.byte(NEO + 0x27), p.byte(NEO + 1)), ((hp + 1) | 128, 0))
