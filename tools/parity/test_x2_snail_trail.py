"""B75. Compare the shell requests and trail records from takeoff to landing."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank07_snail_contact import BODY, ready
from test_x2_bank07_snail_dive import multiply
from test_x2_bank07_snail_effects import SMALL
from test_x2_bank07_snail_recovery import signed
from test_x2_snail_alignment import parameters, transfers
from test_x2_snail_capture import Watch, drain, fork, pack, point


def prepare(image, right):
    """Stage six. The rush flag forces the initial reaction. Hold a fixed target."""
    p = ready(image)
    p.put(BODY+5, 5424 if right else 5584, 2)
    p.put(BODY+17, 105 if right else 41)
    p.put(BODY+57, 64 if right else 0)
    p.put(0x09DD, 5608 if right else 5400, 2)
    p.put(0x09E0, 687, 2)
    p.put(0x09D6, 31, 2)
    return p


def pos(p, s):
    return (*point(p, s), p.byte(s+4), p.byte(s+7))


def speed(p, s):
    return signed(p.word(s+26)), signed(p.word(s+28))


def visit(p, t):
    """Advance from weapons through small objects. Record headers, no coprocessor results."""
    p.d = 0
    p.p |= M | X
    p.put(0x09CC, t & 255)
    p.put(0x1F55, 8 if t < 2 else 0)
    drain(p)
    for a in (0xE8, 0xEB, 0xEC, 0xED):
        p.put(a, 0)

    requests, sources, queues, birth, before = [], [], [], [], []

    def observe(pc):
        if pc == 0x07BE33:
            writes = {a & 65535: v for a, v in p.writes if 0x7F80 <= a & 65535 <= 0x7F97}
            values = tuple(sum(writes[a+i] << (8*i) for i in range(3)) for a in range(0x7F80, 0x7F98, 3))
            requests.append((p.byte(BODY+61), values))
        if pc in (0x08C9F4, 0x08CAF9) and p.d == BODY:
            sources.append((p.db, p.word(BODY+49), p.x))
        if pc == 0x08CB3A and p.y == 0x6600:
            sources.append(((p.x-p.word(0)) & 65535, p.y, p.a+1))
        if pc == 0x08E303:
            queues.append((p.trace[-1], p.x))
        if pc == 0x07C038:
            birth.append((p.x, pos(p, BODY), pos(p, p.x)[2:]))
        if pc == 0x08CD5E and p.d == BODY:
            before.append(pos(p, BODY))

    p.trace = Watch(observe)
    with multiply(p):
        p.run(0x00CEAB, stop={0x00CF3C}, hooks={0x08E39B: lambda q: None}, limit=24000)
    p.trace = list(p.trace)
    return requests, sources, queues, birth, before


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SnailTrailTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.left = prepare(cls.image, False)
        for t in range(32):
            visit(cls.left, t)

    def check_shot(self, p, t, right, birth, before):
        first = 32 if t < 79 else 178
        slot = SMALL+32*(((t-first)//2) % 5)
        self.assertEqual(len(birth), 1)
        s, origin, subpixels = birth[0]
        self.assertEqual((s, before), (slot, [origin]))
        self.assertEqual(pos(p, s), (*origin[:2], *subpixels))
        self.assertEqual([pc for pc in p.trace if pc in (0x07C038, 0x07B696, 0x00D008)],
                         [0x07C038, 0x07B696, 0x00D008])
        self.assertEqual((p.word(s), p.byte(s+2), p.word(s+10)), (257, 16, 16))
        self.assertEqual((p.byte(s+14), p.byte(s+17), p.byte(s+18)), (0, 107 if right else 43, 6))
        self.assertEqual((p.byte(s+22), p.byte(s+23) & 127), (46, 42))
        if t < 79:
            self.assertEqual(speed(p, s), (99 if right else -99, -501))
            self.assertEqual(origin, (5424 if right else 5584, 677-4*(t-32) if t <= 64 else 546, 0, 76))
            self.assertEqual(p.word(BODY+8), max(origin[1], 550))
            self.assertEqual(p.byte(BODY+43), 8 if t >= 64 else 0)
        else:
            self.assertEqual(speed(p, s), (-425 if right else 425, 284))
            self.assertEqual(speed(p, BODY), (850 if right else -850, -568))
            self.assertEqual((p.word(BODY+59), p.word(BODY+62)), (164, 24 if t == 230 else 0x1818))
            if t < 230:
                self.assertEqual(origin, pos(p, BODY))
            else:
                self.assertEqual(origin, (5601 if right else 5406, 670, 76 if right else 180, 28))
                self.assertEqual(subpixels, (16 if right else 240, 232))
                self.assertEqual(point(p, BODY), (5597 if right else 5410, 670))

    def mission(self, right):
        p = prepare(self.image, right)
        latest = [None]*3
        requests_seen, copies, mixed = [], [], []
        for t in range(293):
            req, src, queues, birth, before = visit(p, t)
            self.assertEqual(bool(birth), t % 2 == 0 and (32 <= t <= 78 or 178 <= t <= 230), t)
            if birth:
                self.check_shot(p, t, right, birth, before)
            if 31 <= t <= 79:
                self.assertEqual(src, [(5, 0xA44B, 0xA453+6*i) for i in range(6)])
                self.assertEqual(transfers(p), [(128, 0x7000+256*i, 192, 192*i, 127) for i in range(6)])
            self.assertEqual(bool(req), 80 <= t <= 176 or 232 <= t <= 245, t)
            if req:
                (i, values), = req
                angle = values[0]
                self.assertEqual(req, [parameters(len(requests_seen) % 3, angle)])
                self.assertIn(0x07BE3C, p.trace)
                frame = p.byte(BODY+23) & 127
                self.assertIn(frame, (2, 3))
                self.assertEqual(src, [(5, 0xA49C, 0xA4A4+6*(frame-2)), (1152*frame, 0x6600, 1152)])
                latest[i] = angle
                requests_seen.append((t, i, angle, frame))
            if queues:
                self.assertEqual(transfers(p), [(128, 0x7000+256*i, 192, 0xC040+256*i, 127) for i in range(6)])
                self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (48, 36))
                if 177 <= t <= 230:
                    self.assertEqual((queues, latest), ([(0x07B9D0, 8)], [164, 188, 188]))
                    mixed.append(t)
                else:
                    self.assertEqual((queues, i, latest), ([(0x07BE4C, 8)], 2, [angle]*3))
                    copies.append((t, angle, p.word(BODY+59)))
            if t in (32, 33, 42, 43, 64, 78, 80, 81, 82, 175, 176, 178, 179, 229, 230, 231, 232, 233,
                     238, 239, 245, 246, 278, 279, 292):
                slots, records = pack(p)
                self.assertEqual(slots[0], BODY)
                self.assertEqual(records[BODY][:2], point(p, BODY))
                self.assertEqual((records[BODY][2], records[BODY][4]), (41, 64*right))
                if birth:
                    self.assertNotIn(birth[0][0], slots)
                if t == 33:
                    self.assertEqual(records[SMALL][:5], (5424 if right else 5583, 678, 43, 0, 64*right))
                if t == 43:
                    self.assertEqual(records[SMALL][:2], (5424 if right else 5584, 639))
                if t == 229:
                    self.assertEqual(p.byte(BODY+43), 1 if right else 2)
                if t == 231:
                    self.assertEqual(records[SMALL+32][:2], (5599 if right else 5408, 669))
                if t == 238:
                    self.assertEqual(records[SMALL+32][-2:], (46, 47))
                if t >= 239:
                    self.assertEqual(slots, [BODY])
                if t in (246, 278, 279, 292):
                    self.assertEqual(records[BODY][-2:], (46, {246: 21, 278: 3, 279: 1, 292: 0}[t]))
                    self.assertEqual(p.word(BODY+8), 670 if t == 246 else 681)
        self.assertEqual(requests_seen[:6], [(80, 0, 0, 2), (81, 1, 0, 3), (82, 2, 0, 3),
                                            (83, 0, 511, 2), (84, 1, 511, 2), (85, 2, 511, 2)])
        self.assertEqual(requests_seen[96:99], [(176, 0, 164, 2), (232, 1, 164, 2), (233, 2, 164, 2)])
        self.assertEqual(mixed, list(range(177, 231)))
        self.assertEqual([t for t, _, _ in copies], [*range(82, 176, 3), *range(233, 246, 3)])
        self.assertEqual(copies[-6:], [(175, 188, 164), (233, 164, 132), (236, 132, 100), (239, 100, 68),
                                       (242, 68, 36), (245, 36, 4)])

    def test_left_dive_and_opening_until_exposed_idle(self):
        self.mission(False)

    def test_right_dive_and_opening_until_exposed_idle(self):
        self.mission(True)

    def test_eight_moves_and_last_negative_control_reach_the_cpu_packer(self):
        p = fork(self.left)
        frames = []
        for t in range(32, 42):
            visit(p, t)
            slots, records = pack(p)
            if SMALL in slots:
                self.assertEqual(records[SMALL][:2], point(p, SMALL))
                frames.append((t, records[SMALL][-1], p.byte(SMALL+15)))
            if t == 41:
                self.assertEqual((p.word(SMALL), p.byte(SMALL+4), p.byte(SMALL+7)), (0, 232, 168))
                self.assertIn(0x03EBC7, p.trace)
        self.assertEqual(frames, [(i, f, 128 if i == 40 else 0)
                                  for i, f in enumerate((42, 43, 43, 46, 46, 47, 47, 47), 33)])

    def test_toggling_one_reused_fraction_changes_only_its_own_coordinate(self):
        p = fork(self.left)
        for t in range(32, 42):
            visit(p, t)
        for reset_x in (False, True):
            for reset_y in (False, True):
                q = fork(p)
                if reset_x:
                    q.put(SMALL+4, 0)
                if reset_y:
                    q.put(SMALL+7, 0)
                visit(q, 42)
                self.assertNotIn(SMALL, pack(q)[0])
                visit(q, 43)
                self.assertEqual(pack(q)[1][SMALL][:2], (5584-int(reset_x), 639-int(reset_y)))

    def test_the_display_bit_and_horizontal_launch_use_different_body_bytes(self):
        for displayed in (False, True):
            for aimed in (False, True):
                p = fork(self.left)
                p.put(BODY+17, 105 if displayed else 41)
                p.put(BODY+57, 64 if aimed else 0)
                visit(p, 32)
                self.assertEqual((point(p, SMALL), speed(p, SMALL)), ((5584, 677), (99 if aimed else -99, -501)))
                self.assertEqual((p.byte(SMALL+17), p.byte(BODY+17)), (107 if displayed else 43, 105 if aimed else 41))
                visit(p, 33)
                self.assertEqual(pack(p)[1][SMALL][:5], (5584 if aimed else 5583, 678, 43, 0, 64*displayed))

    def test_retiring_forty_prior_effects_after_the_search_misses_one_request(self):
        p = fork(self.left)
        for s in range(SMALL, SMALL+40*32, 32):
            p.put(s, 257, 2)
            p.put(s+2, 16)
            p.put(s+10, 16)
            p.put(s+15, 128)
        self.assertFalse(visit(p, 32)[3])
        self.assertEqual(p.trace.count(0x03EBC7), 40)
        self.assertLess(p.trace.index(0x00DA97), p.trace.index(0x03EBC7))
        self.assertFalse(visit(p, 33)[3])
        self.assertEqual(visit(p, 34)[3][0][:2], (SMALL, (5584, 669, 0, 76)))


if __name__ == "__main__":
    unittest.main()
