"""B74. Track Crystal Snail's requested angles separately from the next-part accumulator."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank07_snail_entry import BODY, ALIGN, BOUNCE, PAUSE, EMERGE, body_turn, room
from test_x2_snail_capture import Watch, fork, pack, point


def observe_body(p, clock):
    """Observe the parameter writes before each relocated command and before queue generation."""
    requests = []
    commits = []

    def observe(pc):
        if pc == 0x07BE33:
            writes = {a & 65535: v for a, v in p.writes if 0x7F80 <= a & 65535 <= 0x7F97}
            values = tuple(sum(writes[a+i] << (8*i) for i in range(3)) for a in range(0x7F80, 0x7F98, 3))
            requests.append((p.byte(BODY+61), values))
        if pc == 0x07BE4C:
            commits.append((len(requests), p.word(BODY+59), p.byte(0xA4)))

    p.trace = Watch(observe)
    body_turn(p, clock)
    p.trace = list(p.trace)
    return requests, commits


def parameters(i, angle):
    return i, (angle, 24, 24, 48, 48, 4096, 4096, 4096+16*i)


def transfers(p):
    return [(p.byte(a), p.word(a+1), p.word(a+3), p.word(a+5), p.byte(a+7))
            for a in range(0x500, 0x500+p.byte(0xA4), 8)]


def ready_intro(image):
    p = room(image, 6)
    body_turn(p, 0)
    p.put(0x40, 0)
    body_turn(p, 1)
    body_turn(p, 2)
    return p


def prepare_alignment(base, angle=6, part=0, right=False):
    """Re-enter at clock-zero visit 370. Preserve the actual admission and shell script."""
    p = fork(base)
    for off, value in ((3, ALIGN), (7, 188), (17, 64 if right else 0), (30, 64), (51, 30), (53, 0), (61, part)):
        p.put(BODY+off, value)
    for off, value in ((8, 657), (28, 40), (59, angle), (62, 8)):
        p.put(BODY+off, value, 2)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SnailAlignmentTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.start = ready_intro(cls.image)

    def check_queue(self, p):
        self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (48, 36))
        self.assertEqual(transfers(p), [(128, 0x7000+256*i, 192, 0xC040+256*i, 127) for i in range(6)])

    def test_three_metadata_records_stop_before_the_device_copy(self):
        # Decode the same selector received by the callback, without simulating result bytes.
        for i in range(3):
            p = Probe(self.image, db=6, a=3+i)
            p.run(0x08E39B, stop={0x08E3B0})
            self.assertEqual((p.x, p.y, p.a), (0x6000+512*i, 0xC040+512*i, 511))
            self.assertNotIn(0x08E3B0, p.trace)

    def test_first_commit_submits_zero_before_the_accumulator_moves_to_470(self):
        p = ready_intro(self.image)
        self.assertEqual((point(p, BODY), p.byte(BODY+22), p.byte(BODY+23) & 127), ((5584, 512), 47, 2))
        for t in range(3, 7):
            requests, commits = observe_body(p, t)
            self.assertEqual(requests, [parameters((t-3) % 3, 470 if t == 6 else 0)])
            self.assertEqual(commits, [(1, 0, 0)] if t == 5 else [])
            self.assertEqual(p.word(BODY+59), 470 if t >= 5 else 0)
            if t == 5:
                self.assertLess(p.trace.index(0x08E397), p.trace.index(0x07BE5D))
                self.check_queue(p)

    def test_complete_clock_zero_entry_finishes_with_three_level_requests(self):
        p = fork(self.start)
        angles = [None]*3
        for t in range(3, 371):
            requests, commits = observe_body(p, t)
            self.assertEqual(len(requests), 3 if t == 370 else 0 if t == 63 else 1)
            self.assertEqual(p.copies, [3+i for i, values in requests])
            for i, values in requests:
                self.assertEqual((i, values), parameters(i, values[0]))
                angles[i] = values[0]
            if commits:
                self.assertEqual(angles, [commits[0][1]]*3)
                self.check_queue(p)
            if t == 272:
                self.assertEqual((p.byte(BODY+3), p.word(BODY+62)), (ALIGN, 8))
            if t == 369:
                self.assertEqual((angles, p.word(BODY+59), p.byte(BODY+61)), ([14]*3, 6, 0))
        self.assertEqual((angles, commits, p.copies), ([0]*3, [(3, 0, 0)], [3, 4, 5]))
        self.assertEqual((p.byte(BODY+3), p.word(BODY+59), p.byte(BODY+61), p.byte(BODY+52)), (BOUNCE, 504, 0, 5))
        self.assertEqual((point(p, BODY), p.byte(BODY+7), p.word(BODY+28)), ((5584, 657), 188, 0))
        order = (0x07B592, 0x07B598, 0x07B59B, 0x07B59E, 0x07BE4C, 0x08E397, 0x07BE5D, 0x07B46D)
        self.assertEqual([pc for pc in p.trace if pc in order], list(order))

    def test_the_alignment_threshold_is_twelve_without_modular_bias(self):
        for angle in (0, 6, 11, 12, 508, 511):
            p = prepare_alignment(self.start, angle)
            events, commits = observe_body(p, 370)
            if angle < 12:
                self.assertEqual(events, [parameters(i, 0) for i in range(3)])
                self.assertEqual((commits, p.word(BODY+59)), ([(3, 0, 0)], 504))
                self.assertIn(0x07B58E, p.trace)
            else:
                self.assertEqual((events, commits), ([parameters(0, angle)], []))
                self.assertEqual((p.byte(BODY+3), p.word(BODY+59)), (ALIGN, angle))
                self.assertNotIn(0x07B592, p.trace)

    def test_forced_partial_cursors_can_submit_after_the_queue(self):
        for part in (0, 1, 2):
            p = prepare_alignment(self.start, 11, part)
            events, commits = observe_body(p, 370)
            self.assertEqual(events, [parameters(i, 0) for i in range(part, 3)] +
                             [parameters(i, 504) for i in range(part)])
            self.assertEqual((commits, p.byte(BODY+61), p.word(BODY+59)), ([(3-part, 0, 0)], part, 504))
            self.check_queue(p)

    def test_five_landing_contacts_reuse_the_last_sources_with_no_new_rotation(self):
        # Left is the room facing. The right branch changes only the display facing bit.
        for right in (False, True):
            p = prepare_alignment(self.start, right=right)
            hits = []
            markers = []
            for t in range(370, 505):
                events, commits = observe_body(p, t)
                if t == 370:
                    self.assertEqual(events, [parameters(i, 0) for i in range(3)])
                    self.assertEqual(commits, [(3, 0, 0)])
                else:
                    self.assertEqual((events, commits, p.copies), ([], [], []))
                if t < 474:
                    self.check_queue(p)
                    self.assertEqual(0x07B5DA in p.trace, t > 370)
                else:
                    self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (0, 0))
                self.assertEqual(p.word(BODY+59), 504)
                if t < 504:
                    self.assertEqual((p.word(BODY+32), p.byte(BODY+22), p.byte(BODY+23) & 127), (0xC60A, 47, 2))
                if p.byte(BODY+43) & 4 and t < 474:
                    hits.append((t, p.word(BODY+8), p.byte(BODY+7)))
                if 0x07B5BA in p.trace:
                    markers.append((t, p.byte(BODY+52), p.word(BODY+8), p.byte(BODY+7)))
                if t in (385, 413, 437, 457, 473, 474, 503, 504):
                    if t in (474, 503):
                        self.assertEqual(p.byte(BODY+3), PAUSE)
                    slots, records = pack(p)
                    self.assertEqual(slots, [BODY])
                    x, y, _, _, facing, group, frame = records[BODY]
                    self.assertEqual((x, y, facing, group, frame),
                                     (5584, 686, 64*right, 47, 2) if t < 504 else (5584, 681, 64*right, 46, 19))
            self.assertEqual(hits, [(385, 686, 188), (413, 686, 144), (437, 686, 144), (457, 686, 76), (473, 686, 76)])
            self.assertEqual(markers, [(386, 4, 683, 63), (414, 3, 683, 144), (438, 2, 684, 19),
                                       (458, 1, 684, 76), (474, 0, 686, 76)])
            self.assertEqual((p.byte(BODY+3), p.word(BODY+32), p.byte(BODY+7)), (EMERGE, 0xC61E, 76))
            self.assertLess(p.trace.index(0x07BE96), p.trace.index(0x08D261))

    def test_emergence_offset_tracks_the_terrain_descriptor(self):
        p = prepare_alignment(self.start)
        p.put(BODY+3, PAUSE)
        p.put(BODY+51, 1)
        p.put(BODY+47, 0)
        p.put(BODY+7, 76)
        p.put(BODY+8, 686, 2)
        p.put(BODY+28, 0xFE40, 2)
        body_turn(p, 504)
        self.assertEqual((point(p, BODY), p.byte(BODY+7)), ((5584, 681), 76))
        for shape, expected, facing in ((0xC60A, 686, 0), (0xC60A, 686, 64), (0xC61E, 681, 0), (0xC61E, 681, 64)):
            q = fork(p)
            q.d = BODY
            q.put(BODY+17, facing)
            q.put(BODY+32, shape, 2)
            q.put(BODY+8, 686, 2)
            q.put(BODY+34, 5585, 2)
            q.put(BODY+36, 686, 2)
            q.run(0x08CD5E, limit=4000)
            self.assertEqual(0x08CE62 in q.trace, bool(facing))
            self.assertIn(0x08CE89, q.trace)
            self.assertIn(0x08D261, q.trace)
            self.assertEqual((q.word(BODY+8), q.byte(BODY+7), q.byte(BODY+43)), (expected, 76, 4))


if __name__ == "__main__":
    unittest.main()
