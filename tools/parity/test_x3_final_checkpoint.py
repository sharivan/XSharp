"""X3 USA mode six, from the post-reset setup through the first wait.

Normal controls isolate the dispatch before its two common update services,
with an explicit grant counter. Pass --complete for the scheduler, actual
counter increments and those services on the longer route. No script content
is retained. Grant indices do not assert PPU timing.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import N, Probe
from test_x3_gauntlet_history import Staging


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")
EDGES = (0xD6, 0xD8, 0xDA, 0xDC)


def setup(image):
    """Supply the first checkpoint selector, suppress audio and resume at $ABDE."""
    p = Staging(image)
    p.put(0x1FAF, 5)
    p.put(0x1FB2, 1)
    p.run(0x009DD8)
    if (p.byte(0xD1), p.word(0xD2), p.word(0xD4), p.byte(0x1FB3)) != (6, 0, 0, 1):
        raise ValueError("Expected the mode-six branch")
    p.put(0x1FAF, 0)
    p.put(0x1FB5, 4)
    p.put(0xD3, 2)
    p.put(0xB9, 0x1234, 2)
    p.run(0x00ABDE, limit=4000)
    return p


def visit(p, clock):
    """Run the indexed branch with supplied $09CB. Stop before the common update."""
    p.put(0x09CB, clock & 255)
    p.run(0x00AB85, stop=(0x00AC5A, 0x00ACDB))
    if p.pc not in (0x00AC5A, 0x00ACDB):
        raise ValueError("Unexpected dispatch")


class Finale(Staging):
    """Continue a supplied one-count victory deadline through the two transitions.

    Supply stage 0D, the last $03:B965 visit, audio suppression, button mapping
    and scheduler grants. The earlier fight, controller mapping and intervening
    player actions are outside this sample. No CPU calls are intercepted.
    """

    def __init__(self, image):
        super().__init__(image)
        self.checkpoint = 0
        self.phases = []
        self.calls_seen = []
        self.first_steps = []
        self.second_steps = []
        self.posts = []
        self.terminal = []
        self.worker = []
        for a, v in ((0x1FAE, 13), (0x1FD3, 1), (0x1FD2, 32), (0x1FB2, 1),
                     (0xB4, 15), (0x30, 1), (0x7EFFC2, 32)):
            self.put(a, v)
        self.put(0x7EFFC0, 0x8040, 2)
        self.put(0x32, 0x9987, 2)
        self.run(0x009A40)
        self.d = 0x0CC8
        self.put(self.d + 0x3C, 1)
        self.run(0x03B965, limit=9000)
        self.d = 0
        if tuple(self.byte(a) for a in (0x1FAF, 0x1FD5, 0x1F36)) != (5, 1, 1):
            raise ValueError("Expected the stage-0D bypass flag, progress five and a positive signal")
        self.put(0xD0, 0x080402, 3)
        self.put(0xD6, 1, 2)

    def __contains__(self, pc):
        if pc == 0x009987:
            state = tuple(self.byte(a) for a in range(0xD1, 0xD5))
            if not self.phases or self.phases[-1][1:] != state:
                self.phases.append((self.grants, *state))
        elif pc == 0x00ADA7:
            return True
        elif pc in (0x00ABDE, 0x00ABEE, 0x00AC20, 0x00AC24, 0x00AD4D):
            self.calls_seen.append((self.grants, pc, self.d, self.db, self.m, self.ix))
        elif pc == 0x00ACE1:
            self.first_steps.append(self.grants)
        elif pc == 0x00AD40:
            self.second_steps.append((self.grants, self.byte(0x09CB), self.a,
                                      *(self.word(a) for a in EDGES)))
        elif pc == 0x00AD62:
            self.posts.append((self.grants, self.byte(0xDE), self.a & 255))
        elif pc in (0x00E624, 0x00815A) and self.byte(0xA0) == 0x30:
            self.worker.append((self.grants, pc, self.byte(0x09CC)))
        elif pc in (0x00AD78, 0x00AD97):
            self.terminal.append((self.grants, pc, self.byte(0x60)))
        return super().__contains__(pc)

    def follow(self):
        self._grants(23000000)
        return self


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3FinalCheckpointTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_first_window_staged_before_player_reset_and_both_coordinate_writes(self):
        p = setup(self.image)
        self.assertEqual((p.pc, p.d, p.db, p.m, p.ix), (0x0081AE, 0, 6, 8, 8))
        self.assertEqual([pc for pc in p.trace if pc in (0x009571, 0x03B97C, 0x048000, 0x00AC24,
                                                          0x04DC97, 0x0084BC, 0x008669)],
                         [0x009571, 0x03B97C, 0x048000, 0x00AC24, 0x04DC97, 0x0084BC, 0x008669])
        self.assertIn((0x062107, 0x51), p.writes)
        self.assertEqual((p.byte(0x1F2B), p.word(0x70), p.word(0x72), p.word(0xDE)),
                         (1, 0x0101, 0x8675, 120))
        self.assertEqual(tuple(p.word(a) for a in EDGES), (56, 200, 32, 127))
        self.assertEqual(tuple(p.word(a) for a in range(0xB5, 0xC1, 2)), (0xFFC8, 32, 0x1234, 0xFFE0, 0, 0))
        self.assertEqual(tuple(p.word(a) for a in (0x09DD, 0x09E0, 0x0CCD, 0x0CD0)), (168, 160, 208, 152))

    def test_counter_residues_and_boundary_between_byte_and_word_waits(self):
        initial = setup(self.image)
        for seed in range(8):
            p = deepcopy(initial)
            # The last countdown visit still returns before the color step.
            for t in range(120):
                visit(p, seed + t)
                self.assertEqual((p.byte(0xDE), p.byte(0xD4)), (119 - t, 2 if t == 119 else 0))
            start = seed + 120
            first = start + (-start % 4)
            last = first + 120
            second = last + 124
            end = second + 1 + (-(second + 1) % 8) + 240
            for clock in range(start, end + 1):
                visit(p, clock)
                n = max(0, min(31, 1 + (clock - first) // 4))
                m = max(0, min(31, (clock - last) // 4))
                k = max(0, min(31, 31 + (clock - end) // 8))
                self.assertEqual(tuple(p.byte(a) for a in (0xCB, 0xCC, 0xCD)), (n - k, n - m, n - m))
                self.assertEqual(p.byte(0xD4), 2 + 2 * sum(clock >= c for c in (last, second, end)))
                self.assertEqual(p.m, 16 if clock == last else 8)
                self.assertEqual(p.word(0xB5), 0xFEC8 if clock >= last else 0xFFC8)
            self.assertEqual((end % 8, p.word(0xDE), p.word(0xD6)), (0, 120, 56))
        for high in (0, 1):
            # Supply a stale high byte just before the final phase-six write.
            p = deepcopy(initial)
            p.put(0xD4, 6)
            p.put(0xCB, 1)
            p.put(0xDF, high)
            visit(p, 0)
            count = 120 + 256 * high
            self.assertEqual((p.byte(0xD4), p.word(0xDE)), (8, count))
            for t in range(1, count + 1):
                visit(p, t)
                self.assertEqual((p.pc, p.word(0xDE)), (0x00AC5A, count - t))
            visit(p, count + 1)
            self.assertEqual((p.pc, p.m, p.ix), (0x00ACDB, 16, 8))

    def test_phase_twelve_wrap_and_task_lifetime_gate(self):
        for byte in (0, 1, 128):
            p = Probe(self.image, db=6)
            p.put(0xD3, 0x0C02, 2)
            p.put(0xDE, 0xAB00 | byte, 2)
            count = byte or 256
            for t in range(1, count):
                visit(p, t)
                self.assertEqual((p.byte(0xD4), p.word(0xDE), p.byte(0x60)), (12, 0xAB00 + count - t, 0))
                self.assertEqual(bool(p.p & N), count - t >= 128)
            visit(p, count)
            self.assertIn(0x00E97B, p.trace)
            self.assertEqual((p.byte(0xD4), p.word(0xDE), p.word(0x60), p.word(0x62)), (14, 0xAB00, 0x0101, 0xE624))
            self.assertEqual((p.byte(0x1F46), p.byte(0x1F48), p.byte(0x1F4B), p.byte(0x1F5E)), (0x52, 1, 1, 64))
            for active in (1, 2, 128):
                p.put(0x60, active)
                visit(p, 0)
                self.assertEqual((p.word(0xD3), p.word(0xDE)), (0x0E02, 0xAB00))
            p.put(0x60, 0)
            visit(p, 0)
            self.assertEqual((p.word(0xD3), p.word(0xDE)), (4, 0xABB4))

    if COMPLETE:
        def test_victory_deadline_joins_mode_six_and_uses_the_real_task_clocks(self):
            p = Finale(self.image).follow()
            self.assertEqual(p.pc, 0x00ADA7)
            self.assertEqual(p.phases, [
                (1, 4, 8, 0, 0), (2, 4, 10, 0, 0), (3, 4, 10, 2, 0),
                (100, 6, 0, 0, 0), (111, 6, 0, 2, 0), (231, 6, 0, 2, 2),
                (353, 6, 0, 2, 4), (477, 6, 0, 2, 6), (721, 6, 0, 2, 8),
                (953, 6, 0, 2, 10), (1081, 6, 0, 2, 12), (1337, 6, 0, 2, 14),
                (6713, 6, 0, 4, 0), (6924, 6, 2, 0, 0)])
            self.assertEqual(p.calls_seen, [
                (110, 0x00ABDE, 0, 6, 8, 8), (110, 0x00ABEE, 0, 6, 16, 16),
                (110, 0x00AC20, 0xD6, 6, 16, 16), (110, 0x00AC24, 0xD6, 6, 16, 16),
                (1080, 0x00AD4D, 0xD6, 6, 8, 8)])
            self.assertEqual(p.first_steps, list(range(842, 954, 2)))
            self.assertEqual(len(p.second_steps), 64)
            for i, (grant, low, remaining, left, right, top, bottom) in enumerate(p.second_steps, 1):
                self.assertEqual((grant, low), (952 + 2 * i, (952 + 2 * i) & 255))
                self.assertEqual((left, right, top, bottom),
                                 (0, min(255, 144 + 2 * i), 32 - i // 2, 127 + i // 2))
                self.assertEqual(remaining, 1 + (i < 56) + (i < 64))
            self.assertEqual(p.posts, [(1336, 0, 0x52)])
            self.assertEqual(p.worker, [(1336, 0x00E624, 82), (6711, 0x00815A, 81)])
            self.assertEqual(p.terminal, [(6712, 0x00AD78, 0), (6892, 0x00AD97, 0)])
            self.assertEqual((p.word(0x1FAE), p.byte(0x1FB3), p.byte(0x1FB5)), (0, 1, 4))


if __name__ == "__main__":
    unittest.main()
