"""X2 USA Pararoid opening and door handoff probes."""

from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game, read
from native_probe import N, X, Z, Probe
from test_x2_bank01_pickups import foreground


BODY = 0x0D18
JUNK = BODY + 64
DOOR = 0x1518


def opening(image):
    p = foreground(image, 1)
    p.put(BODY, 1)
    p.put(BODY + 10, 0x12)
    for addr, value in ((BODY + 5, 2976), (BODY + 8, 352), (0x1E5D, 2816), (0x1E60, 256),
                        (0x09DD, 2890), (0x09E0, 432), (0x09FF, 16)):
        p.put(addr, value, 2)
    return p


def advance(p, frame):
    p.put(0x09CC, (frame - 2198 + 100) & 255)
    for addr in (0xA4, 0xE9, 0xEA, 0x09D3):
        p.put(addr, 0)
    p.run(0x00D1C1, limit=20000)


def sample(p, frame, x0, y, mask):
    """Override two adjacent cells in a copy of work RAM for this visit only."""
    q = deepcopy(p)
    q.put(0x09C2, 0x7F0000, 3)
    q.put(0x7F0001, 0x3B)
    for n, x in enumerate((x0, x0 + 16)):
        scene = q.byte(0x7EE800 + (y >> 8) * 32 + (x >> 8))
        cell = (y & 240) + ((x & 240) >> 4)
        q.put(0x7E2800 + 512 * scene + 2 * cell, (mask >> n) & 1, 2)
    advance(q, frame)
    return q


def origin(p):
    return tuple(p.word(BODY + i + 1) * 256 + p.byte(BODY + i) for i in (4, 7))


def pararoid_ceiling_samples(image, before=None):
    """Frame 2417 on y=336..351. Bits zero and one select x=2928..2943 and 2944..2959."""
    if before is None:
        before = opening(image)
        for frame in range(2197, 2417):
            advance(before, frame)
    result = {}
    for mask in range(4):
        p = sample(before, 2417, 2928, 336, mask)
        result[mask] = (p.byte(BODY + 3), *origin(p), p.byte(BODY + 43),
                        p.word(BODY + 28), p.word(BODY + 41))
    return result


def pararoid_landing_samples(image, before=None):
    """Frame 2475 on a two-cell floor controlled by bits zero and one.

    Return substate, x256, y256, integer terrain query X and Y and wait byte.
    Bit zero makes x=3008..3023 solid, bit one x=3024..3039, both in y=448..463.
    The first pass at frame 2197 installs the camera lock before the fixture.
    """
    if before is None:
        before = opening(image)
        for frame in range(2197, 2475):
            advance(before, frame)
    result = {}
    for mask in range(4):
        p = sample(before, 2475, 3008, 448, mask)
        result[mask] = (p.byte(BODY + 3), *origin(p), p.word(0), p.word(2), p.byte(BODY + 44))
    return result


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank01Handoffs(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_threshold_then_alignment_ignores_player_retreat(self):
        p = opening(self.image)
        p.put(0x09DD, 2848, 2)
        bounds = (3568, 256, 480)
        for addr, value in zip((0x1E70, 0x1E78, 0x1E7E), bounds):
            p.put(addr, value, 2)
        advance(p, 2194)
        self.assertEqual((p.byte(BODY + 2), p.byte(0x0A08)), (2, 0))
        self.assertEqual((p.word(BODY + 60), p.word(JUNK + 51)), (JUNK, BODY))
        self.assertEqual((p.word(JUNK + 5), p.word(JUNK + 8)), (3022, 444))
        p.put(0x09DD, 2849, 2)
        advance(p, 2195)
        self.assertEqual((p.byte(BODY + 2), p.byte(0x0A08)), (4, 1))
        self.assertEqual(tuple(p.word(x) for x in (0x7FCDB1, 0x7FCDB3, 0x7FCDB5)), bounds)
        self.assertEqual(tuple(p.word(x) for x in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)),
                         (2816, 2816, 256, 256))
        p.put(0x09DD, 2848, 2)
        for frame, left in enumerate((2815, 2817, 2816), start=2196):
            p.put(0x1E5D, left, 2)
            advance(p, frame)
            self.assertEqual(0x01C834 in p.trace, frame == 2198)
        self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 3), p.byte(0x09A2)), (12, 2, 0x75))

    def test_opening_fixture_on_original_terrain_and_first_attachment(self):
        p = opening(self.image)

        def cell_at(x, y):
            scene = p.byte(0x7EE800 + (y >> 8) * 32 + (x >> 8))
            cell = (y & 240) + ((x & 240) >> 4)
            return p.word(0x7E2800 + 512 * scene + 2 * cell)

        def tube():
            return tuple(cell_at(x, y) for y in (336, 352) for x in range(2912, 2976, 16))

        intact = (243, 19, 20, 246, 243, 21, 22, 246)
        self.assertEqual(tube(), intact)
        broken = tuple(range(0x17, 0x1F))
        advance(p, 2197)
        path = ROOT / "XSharp.Tests/Fixtures/Enemies/pararoid-s38-opening.csv"
        with path.open(encoding="utf-8") as source:
            rows = list(csv.reader(source))[1:]
        self.assertEqual(len(rows), 338)
        for frame, row in enumerate(rows, start=2198):
            advance(p, frame)
            data = (frame, p.byte(0x09CC), p.byte(BODY + 3), *origin(p),
                    p.word(BODY + 26), p.word(BODY + 28), p.byte(BODY + 15),
                    p.byte(BODY + 19), p.word(BODY + 20), p.byte(BODY + 23),
                    p.byte(0x09A2) if p.byte(0x09D3) else 0)
            self.assertEqual(data, tuple(map(int, row)))
            self.assertEqual(p.trace.count(0x01C8C9), int(frame <= 2416))
            self.assertEqual(p.trace.count(0x01C47A), 1)
            self.assertEqual(p.byte(0x0A08), int(frame < 2535))
            self.assertEqual(tube(), intact if frame < 2416 else broken)
            self.assertEqual((cell_at(2880, 336), cell_at(2976, 352)), (257, 257))
            self.assertEqual(p.trace.count(0x2AA8C4), 8 if frame == 2416 else 0)
            if frame == 2416:
                # $01:C87A posts map edit 4 before the seven pieces and the launch.
                self.assertLess(p.trace.index(0x2AA800), p.trace.index(0x2AD034))
                self.assertEqual(p.trace.count(0x2AD034), 7)
                self.assertLess(p.trace.index(0x01CA3A), p.trace.index(0x01CA6B))
                self.assertLess(p.trace.index(0x01CA6B), p.trace.index(0x01C8B7))
                slots = [p.byte(i + 11) for i in range(0x1818, 0x1D18, 32)
                         if p.byte(i) and p.byte(i + 10) == 0x37]
                self.assertEqual(slots, [0xB4] + [0xB5] * 3 + [0xB6] * 3)
                self.assertEqual(span(p, BODY + 57, 3), bytes((0, 4, 0)))
                # A solid cell exclusively over the left corner cancels ascent.
                self.assertEqual(pararoid_ceiling_samples(self.image, p), {
                    0: (4, 753984, 89136, 0, 976, 0xFB0D),
                    1: (6, 753984, 91440, 8, 0, 0xFBFB),
                    2: (4, 750144, 89136, 1, 976, 0xFB0D),
                    3: (6, 750144, 91440, 9, 0, 0xFB04),
                })
            if 2438 <= frame <= 2475:
                self.assertEqual(p.word(BODY + 41), 0x050D)
            if frame == 2474:
                for mask, data in pararoid_landing_samples(self.image, p).items():
                    phase, wait = (8, 60) if mask & 2 else (6, 0)
                    self.assertEqual(data, (phase, 772544, 113472, 3030, 448, wait))
            if 2475 <= frame:
                self.assertEqual(p.byte(BODY + 44), 2535 - frame)
        for frame in range(2536, 2550):
            advance(p, frame)
            ready = frame >= 2548
            self.assertIn(0x01C666, p.trace)
            self.assertEqual((p.byte(BODY + 57), p.byte(BODY + 51), p.byte(JUNK + 14) & 1),
                             (4 if ready else 2, 0 if ready else 2, 1))
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), (3022, 444))
            self.assertEqual((p.byte(BODY + 4), p.byte(BODY + 7)), (192, 64))
            self.assertEqual((p.word(BODY + 32), p.byte(0x7FCDB7)),
                             (0xC33E, 36) if ready else (0xC320, 0))
            self.assertEqual(0x01C6AC in p.trace, frame == 2548)

    def test_linked_pose_samples_a_change_then_applies_on_the_next_parent_visit(self):
        # Stage the pose comparison after attachment, with the linked slot fixed.
        scripts = {2: 0xAD23, 4: 0xAD36, 6: 0xAD41, 8: 0xACAA, 10: 0xAD46}
        for pose, expected in scripts.items():
            p = self.probe(BODY)
            p.put(BODY + 60, JUNK, 2)
            p.put(BODY + 57, 4)
            p.put(BODY + 22, 12)
            p.put(BODY + 20, 0xACAA, 2)
            p.put(BODY + 17, 2)
            p.put(BODY + 51, 255)
            p.put(JUNK + 17, 0x40)
            p.put(JUNK + 55, pose)
            p.put(JUNK + 56, pose)
            p.run(0x01C666)
            self.assertEqual((p.byte(BODY + 62), p.byte(BODY + 17), p.byte(BODY + 51)), (0, 0x42, 255))
            p.put(JUNK + 56, 0)
            p.put(JUNK + 57, 1)
            p.run(0x01C666)
            self.assertEqual((p.byte(BODY + 62), p.word(BODY + 20), p.byte(BODY + 51)), (pose, 0xACAA, 0))
            p.put(JUNK + 17, 0)
            p.put(JUNK + 55, 0)
            p.run(0x01C666)
            self.assertEqual((p.byte(BODY + 62), p.word(BODY + 20), p.byte(BODY + 51)), (0, expected, 1))
            self.assertEqual(0x08C690 in p.trace, pose != 8)
            self.assertEqual((p.byte(BODY + 17), p.d, p.db, p.m, p.ix), (2, BODY, 6, 8, 8))

    def test_room_setup_predicates_at_door_and_checkpoint(self):
        for stage, kind, parameter in ((7, 7, 0x8F), (8, 6, 0x8F), (8, 7, 0x7F), (8, 7, 0x80)):
            p = self.probe(DOOR)
            p.put(0x1FAD, stage)
            p.put(DOOR + 10, parameter << 8 | kind, 2)
            p.put(DOOR + 26, 3832, 2)
            p.run(0x01E0B1)
            self.assertEqual((p.word(0x09F2), p.word(0x1E70), p.word(0x1E6E)), (116, 3840, 3840))
            self.assertEqual(0x01E32F in p.trace, parameter == 0x80)
            self.assertEqual(p.word(0x82), 0x9371 if parameter == 0x80 else 0)
        for stage, index in ((8, 9), (12, 8), (12, 10), (12, 9)):
            p = self.probe()
            p.put(0x1FAD, stage)
            p.put(0x1FB4, index)
            p.run(0x009CCF, stop={0x009CEC})
            self.assertEqual(0x01E32F in p.trace, (stage, index) == (12, 9))

    def test_task_post_and_descending_device_setup_then_real_relocated_submission(self):
        for checkpoint in (False, True):
            for old in (0, 126, 127, 255):
                p = self.probe()
                p.run(0x00CE41, limit=1400)
                p.put(0x7F5E, 0)
                p.put(0x1F6C, old)
                p.put(0x1F6D, 0x1234, 2)
                if checkpoint:
                    p.put(0x1FAD, 12)
                    p.put(0x1FB4, 9)
                    p.run(0x009CCF, stop={0x009CEC})
                else:
                    p.d = DOOR
                    p.put(DOOR + 10, 0x8F07, 2)
                    p.put(DOOR + 26, 3832, 2)
                    p.put(0x1FAD, 8)
                    p.run(0x01E0B1)
                self.assertEqual((p.word(0x80), p.word(0x82)), (0x0101, 0x9371))
                self.assertLess(p.trace.index(0x0081AC), p.trace.index(0x01E31D))
                self.assertEqual((p.d, p.db, p.m, p.ix, p.x), (0 if checkpoint else DOOR, 6, 8, 8, 255))
                changed = (old + 1) & 255
                self.assertEqual((p.byte(0x1F6A), p.byte(0x1F6C), p.word(0x1F6D)), (1, changed, 0))
                self.assertEqual(p.p & (N | Z), N if changed >= 128 else 0 if changed else Z)
                writes = [(a, v) for a, v in p.writes if 0x6000 <= (a & 65535) <= 0x7FFF]
                self.assertEqual(writes[:128], [(0x066B00 + i, 0) for i in reversed(range(128))])
                self.assertEqual([a for a, v in writes[128:]], list(range(0x066A1F, 0x0669FF, -1)))
                self.assertTrue(bytes(v for a, v in writes[128:]) == read(self.image, 0x2F9FE0, 32)[::-1])
                self.assertEqual(p.trace.count(0x01E331), 32)
                # Skip the task's own update. The pre-existing display code can now
                # observe the two independent flags, even if the increment wrapped.
                p.d = 0
                p.p &= ~X
                for i in range(544):
                    p.put(0x6000 + i, i & 255)
                p.run(0x00D2AF, stop={0x00D2F6}, limit=4500)
                self.assertEqual(span(p, 0x7FC040, 544), bytes(i & 255 for i in range(544)))
                self.assertEqual((p.byte(0x1F6A), p.byte(0x1F6C), p.byte(0xA4)), (1, 0, 8 if changed else 0))
                self.assertEqual((p.trace.count(0x7E2680), p.trace.count(0x008707)), (int(bool(changed)),) * 2)
                writes = [(a, v) for a, v in p.writes if 0x7F00 <= (a & 65535) <= 0x7FFF]
                self.assertEqual(writes, [(0x067F80 + i, 0) for i in range(6)] +
                                 [(0x7F4D, 12), (0x7F4E, 0), (0x7F48, 1), (0x7F4F, 0)] if changed else [])


if __name__ == "__main__":
    unittest.main()
