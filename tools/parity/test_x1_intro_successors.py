"""X1 USA v1.0. Intro farewell, text task, window and ally.

The archived encounter is a Rev 1 fixture. Only its last recorded positions,
camera and reference visit numbers enter this experiment. The worker uses its
own stack. Each suspension contributes the progress bytes sampled by the next
enemy pass. No text, picture or sound is extracted.
"""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, Probe
from test_x1_bank83_riders import ACTOR, BOUNDARIES, SMALL, actor, fixture, level, motion, select, visit

ALLY = ACTOR + 128
WINDOW = 0x80F51D


def farewell_task(image, host):
    # $83:F5E5 has launched the task in the window visit. Reuse the register
    # fields for this run. The caller applies the resulting samples in order.
    q = Probe(image, db=0x86)
    for i in range(0x1F32, 0x1F3E):
        q.put(i, host.byte(i))
    q.put(0x60, 2)
    q.put(0xA0, 0x30)
    q.put(0x0BDE, 0x1000, 2)
    samples = []

    def suspension(p, count=1):
        samples.extend([(p.byte(0x1F3C), p.byte(0x1F3D), p.byte(0x60))] * count)
        p.put(0xA4, 0)

    q.run(0x80E6C7, hooks={0x808100: suspension, 0x80810C: lambda p: suspension(p, p.a & 255 or 256)},
          stop=(0x8080B9,), limit=150000)
    suspension(q)
    return q, samples


def board(image):
    p = level(image, 0)
    row = fixture("rescue")[-1]
    actor(p, ALLY, 0x33, *row[15:17])
    p.put(0x0BAC, row[10], 3)
    p.put(0x0BAF, row[11], 3)
    p.put(0x1E4D, 7251, 2)
    p.put(0x1E50, 256, 2)
    p.put(0x1F26, 1)
    visit(p, 0, ALLY)
    p.put(ALLY + 2, 6, 2)
    return p


def ally_visit(p, tick=0, commands=None):
    # Resources and the presentation queue drain between visits.
    p.put(0xA3, 0, 2)
    p.put(0x1F25, 0)
    visit(p, tick, ALLY, requests=commands)
    if p.pc in BOUNDARIES:
        raise AssertionError(f"Unexpected boundary at {asm.label(p.pc)}")
    return tuple(p.byte(ALLY + n) for n in (1, 2, 3, 14, 15, 19, 23, 51, 52))


def carrier(p):
    actor(p, ACTOR, 0x1A, 7443 * 256, 230 * 256)
    p.put(ACTOR + 1, 2)
    p.put(ACTOR + 3, 0x16)
    p.put(ACTOR + 0x33, 1)
    select(p, ACTOR)
    p.run(0x8896E3)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class IntroSuccessors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.ally = board(cls.image)

    def test_farewell_from_initial_hold_through_last_movement(self):
        p = deepcopy(self.ally)
        self.assertEqual(motion(p, ALLY), (1880896, 108528, 0, 0))
        commands = []
        for age in range(189):
            if age == 188:
                muted = deepcopy(p)
                muted.put(0x1F26, 0)
                no_command = []
                state = ally_visit(muted, age, no_command)
                self.assertEqual((state[2], state[6], no_command), (6, 4, []))
            state = ally_visit(p, age, commands)
            sub, timer = (2, 128 - age) if age < 128 else (4, 188 - age) if age < 188 else (6, 0)
            self.assertEqual((state[2], state[6], state[8]), (sub, 18 if age < 188 else 4, timer))
            self.assertEqual(p.byte(0xBA3), 2 if age >= 128 else 0)
        self.assertEqual((commands, p.word(0xB72)), ([(188, 0x26)], 0x02F6))
        # The ship's remaining ascent supplies no text progress. Skip that
        # idle interval and run the final ascent update with both pools free.
        carrier(p)
        self.assertEqual((p.byte(0x1F2C), p.byte(SMALL + 10), p.byte(ACTOR + 3)), (128, 0x2A, 24))
        self.assertEqual([p.word(s + 10) for s in (ACTOR + 64, ALLY + 64)], [0x023C, 0x003C])
        samples, start = [], None
        cues, images = [], []
        for tick in range(2200, 2721):
            if tick > 2200 and p.byte(ACTOR + 1) == 2:
                select(p, ACTOR)
                p.run(0x88970E)
            before = p.byte(0x1F3C)
            primary, action, step, visible, marker, timer, image, facing, _ = ally_visit(p, tick)
            wanted = (6, 6) if tick < 2292 else (6, 8) if tick < 2332 else (6, 10) if tick < 2603 else (
                6, 12) if tick < 2693 else (8, 0) if tick == 2693 else (8, 2) if tick < 2700 else (
                8, 4) if tick < 2720 else (0, 0)
            self.assertEqual((action, step), wanted, tick)
            if tick in (2292, 2332, 2603):
                self.assertEqual(before, {2292: 1, 2332: 4, 2603: 0}[tick])
            if tick < 2720:
                self.assertEqual(facing, 64 if tick < 2292 else 0)
            if 2694 <= tick <= 2700:
                images.append((image, marker, timer))
            moves = max(0, min(tick - 2700, 19))
            self.assertEqual(motion(p, ALLY)[1], 108528 - 2726 * moves)
            self.assertEqual(bool(visible), tick < 2718)
            self.assertEqual(primary, 2 if tick < 2719 else 4 if tick == 2719 else 0)
            self.assertEqual((p.byte(0x1F23), p.byte(0x1F9B)), (4, 4) if tick >= 2719 else (0, 0))
            if tick == 2700:
                self.assertEqual((motion(p, ALLY)[3], p.byte(0xB74)), (2726, 0x0F))
            if tick == 2719:
                self.assertLess(p.trace.index(0x88A700), p.trace.index(0x82825D))
            if p.byte(SMALL):
                visit(p, tick, SMALL, WINDOW)
                if 0x83F5E5 in p.trace:
                    self.assertEqual((tick, p.byte(0x1F32), p.byte(0x1F34)), (2290, 0, 2))
                    start = tick
                    task, samples = farewell_task(self.image, p)
                    self.assertEqual((task.pc, len(samples), task.word(0xBE)), (0x8080B9, 313, 456))
                    self.assertEqual(task.trace.count(0x80E92C), 57)
            self.assertEqual(p.byte(0x1F2C), 0x80 if tick < 2692 else 0)
            self.assertEqual(p.byte(ACTOR + 1), 2 if tick < 2693 else 4)
            if start and tick - start < len(samples):
                progress, mouth, active = samples[tick - start]
                if progress != before:
                    cues.append((tick, progress))
                p.put(0x1F3C, progress)
                p.put(0x1F3D, mouth)
                p.put(0x60, active)
        self.assertEqual(cues, [(2291, 1), (2292, 2), (2299, 3), (2331, 4), (2382, 5), (2602, 0)])
        self.assertEqual(images, [(k, 0, 1) for k in range(12, 17)] + [(17, 128, 20), (17, 128, 19)])
        self.assertEqual(p.byte(ALLY), 0)

    def test_exhausted_window_is_not_an_exhausted_portrait(self):
        for no_window in (False, True):
            p = deepcopy(self.ally)
            p.put(ALLY + 3, 6)
            p.put(0x1F2C, 5)
            if no_window:
                for i in range(31):
                    p.put(SMALL + i * 32, 1)
            else:
                for i in range(15):
                    p.put(ACTOR + i * 64, 1)
            carrier(p)
            self.assertEqual(p.byte(ACTOR + 3), 24)
            self.assertEqual(0x83F755 in p.trace, not no_window)
            self.assertEqual(p.trace.count(0x8897AB), 2 if no_window else 0)
            self.assertEqual(p.byte(0x1F2C), 5 if no_window else 133)
            # A freed slot after the one-shot request does not cause a retry.
            if no_window:
                p.put(SMALL, 0)
            else:
                p.put(ACTOR + 64, 0)
            select(p, ACTOR)
            p.run(0x88970E)
            self.assertEqual(p.byte(ACTOR + 1), 4 if no_window else 2)
            for _ in range(3):
                self.assertEqual(ally_visit(p)[1:3], (6, 6))
            self.assertEqual(p.byte(0x1F23), 0)
            if no_window:
                self.assertEqual((p.byte(SMALL), p.byte(0x60)), (0, 0))
            else:
                p.put(0x1F25, 1)
                visit(p, 0, SMALL, WINDOW)
                self.assertEqual(p.word(SMALL + 1), 0)
                p.put(0x1F25, 0)
                visit(p, 1, SMALL, WINDOW)
                self.assertEqual(p.word(SMALL + 1), 0x100)

    def test_exact_cue_mouth_restart_and_window_sign(self):
        p = deepcopy(self.ally)
        p.put(ALLY + 3, 6)
        p.put(ALLY + 51, 0x43)
        # Landing on four in the first gate consumes only the turn.
        p.put(0x1F3C, 4)
        state = ally_visit(p)
        self.assertEqual((state[2], state[7], state[5]), (8, 3, 6))
        for cue in (5, 0, 1, 0x84, 0xFF, 3):
            p.put(0x1F3C, cue)
            self.assertEqual(ally_visit(p)[2], 8)
        p.put(0x1F3C, 4)
        self.assertEqual(ally_visit(p)[2], 10)
        p.put(0x1F3C, 5)
        self.assertEqual([ally_visit(p)[5] for _ in range(5)], [5, 4, 3, 2, 1])
        for mouth in (1, 255):
            p.put(0x1F3D, mouth)
            self.assertEqual(ally_visit(p)[5:7], (6, 4))
            self.assertIn(0x88A6B6, p.trace)
        p.put(0x1F3C, 0)
        self.assertEqual(ally_visit(p)[2], 12)
        for busy in (128, 255, 127):
            p.put(0x1F2C, busy)
            self.assertEqual(ally_visit(p)[1:3], (6, 12) if busy & 128 else (8, 0))

    def test_action_four_is_a_latched_pose_and_departure_tests_the_marker_sign(self):
        p = deepcopy(self.ally)
        p.put(ALLY + 2, 4, 2)
        state = ally_visit(p)
        self.assertIn(0x88A621, p.trace)
        self.assertEqual(state[1:3], (4, 1))
        self.assertEqual(ally_visit(p), state)
        self.assertNotIn(0x88A621, p.trace)
        p.put(ALLY + 2, 0x0208, 2)
        for marker in (0x7F, 0x81):
            p.put(ALLY + 15, marker)
            self.assertEqual(ally_visit(p)[2], 2 if marker == 0x7F else 4)
        self.assertEqual(motion(p, ALLY)[1::2], (108528, 2726))

    def test_previous_visibility_differs_from_a_post_move_camera_cutoff(self):
        # Keep the floor at 423. Higher synthetic start positions would snap
        # to that floor, so vary the camera and fraction instead. Normalize
        # to top=256 for the comparisons at movements 19 and 20.
        for start, native, managed_formula in ((108528, 19, 19), (109137, 19, 19),
                                               (109138, 19, 20), (110507, 19, 20), (110508, 20, 20)):
            p = deepcopy(self.ally)
            p.put(ALLY + 2, 8, 2)
            y = 423 * 256 + start % 256
            top = 256 - (start - y) // 256
            p.put(0x1E50, top, 2)
            p.put(ALLY + 7, y, 3)
            for _ in range(7):
                ally_visit(p)
            self.assertEqual((motion(p, ALLY)[1::2], p.byte(ALLY + 3)), ((y, 2726), 4))
            for i in range(1, native + 1):
                self.assertEqual(bool(p.byte(ALLY + 14)), i < native)
                ally_visit(p)
                self.assertEqual(motion(p, ALLY)[1], y - 2726 * i)
                self.assertEqual(p.byte(0x1F23), 4 if i == native else 0)
            self.assertEqual(next(i for i in range(1, 23) if (y - 2726 * i) // 256 < top - 32),
                             managed_formula)


def scene_scroll(image, selector, initial=0, *, step=None, gate=None):
    """Three callers set a one-pixel increment after registration.

    Run the worker in isolation. At each yield the presentation cursor drains
    and the selected clock advances once per requested suspension unit. The
    scene $60 clock models the increment at $80:A1B7 before the next test.
    """
    p = Probe(image, db=0x86)
    if selector == 0x60:
        p.d = 0x1E48
        p.put(p.d + 16, 1)
        p.run(0x80A1A0)
    elif selector == 0xE2:
        p.put(0x1F7F, 128)
        p.run(0x80A5B8, stop=(0x80A5C3,))  # Before PLD from the enclosing handler.
    elif selector == 0xDF:
        p.d = 0xBA8
        p.put(0x1F7F, 1)
        p.run(0x819087)
    else:
        raise ValueError("Unreviewed scene")
    p.d = 0
    # Explicit comparison controls can remove one or both overrides.
    if step is not None:
        p.put(0x1F34, step)
    if gate is not None:
        p.put(0x1F37, gate)
    p.put(0x60, 2)
    p.put(0xA0, 0x30)
    p.put(0xB9C, initial)
    rows, cues, units = [], [], 0

    def wait(q, count=1):
        nonlocal units
        pc = q.trace[-1]
        if pc == 0x80E98E:
            cues.append(units)
        if pc == 0x80E92C:
            cursor = (q.byte(0xA4) - 68) & 255
            rows.append((units, q.word(0xBE), q.word(0x601 + cursor)))
        q.put(0xB9C, q.byte(0xB9C) + count)
        q.put(0xA4, 0)
        units += count

    p.run(0x80E6C7, hooks={0x808100: wait, 0x80810C: lambda q: wait(q, q.a & 255 or 256)},
          stop=(0x8080B9,), limit=350000)
    return p, rows, cues, units


def line_request(image, *, origin=0, last=None, cursor=0, count=1, step=2, gate=0, initial=0,
                 mouth=0, tail=0, single=False):
    # Synthetic command in a WRAM mirror under DBR $84. Execute dispatch,
    # all yields and retirement of the command before the next opcode.
    p = Probe(image, db=0x86, p=C)
    p.put(0x68, 0x1800, 2)
    p.put(0x1800, 0x86)
    p.put(0x1801, count)
    p.put(0xBE, origin, 2)
    p.put(0x1F38, origin if last is None else last, 2)
    p.put(0xA4, cursor)
    p.put(0x1F34, step)
    p.put(0x1F35, 0xA5)
    p.put(0x1F37, gate)
    p.put(0xB9C, initial)
    p.put(0x1F3D, mouth)
    p.put(0x1F7F, tail)
    for addr in range(0x600, 0x704):
        p.put(addr, 0x55)
    samples = []

    def wait(q):
        samples.append((q.trace[-1], q.word(0xBE), q.byte(0x1F3A), q.byte(0x1F3D), q.byte(0xA4), q.m))
        q.put(0xB9C, q.byte(0xB9C) + 1)
        if count != 1:
            q.put(0xA4, 0)

    p.run(0x80E6FF, stop=(0x80E8B5,))
    p.run(0x80E8B5, hooks={0x808100: wait}, stop=(0x80E8E9,) if single else (0x80E6FF,),
          limit=100000)
    return p, samples


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class TextScroll(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_scene_callers_override_the_default_step_and_tail(self):
        # Idle buttons, queues drained and clock zero at the initial wait.
        for selector, total, count, tails, end in (
                (0x60, 6274, 98, 32, 6272), (0xE2, 5507, 313, 0, 3175), (0xDF, 6731, 344, 0, 6730)):
            p, rows, visible, units = scene_scroll(self.image, selector)
            self.assertEqual((p.pc, p.byte(0x60), p.byte(0x1F34), p.byte(0x1F37)),
                             (0x8080B9, 0, 1, int(selector == 0x60)))
            self.assertEqual((units, len(rows), p.trace.count(0x80E93C), rows[-1][0]),
                             (total, count, tails, end))
            self.assertEqual([offset for _, offset, _ in rows], list(range(8, 8 * count + 1, 8)))
            self.assertEqual([addr for _, _, addr in rows],
                             [0x0800 + (i + 28) % 64 * 32 for i in range(1, count + 1)])
            if selector == 0x60:
                self.assertEqual([at for at, _, _ in rows], list(range(64, 6273, 64)))
            self.assertEqual(visible, [3230, 3527, 3830, 4115, 4436, 4733, 5042, 5345, 5770, 6013,
                                       6262, 6505, 6506] if selector == 0xDF else [])

    def test_neighbor_pair_writers_under_synthetic_commands_only(self):
        # Slots four and five are absent from the pinned program census.
        # This exercises dispatch and the request header on a WRAM stream.
        for command, first in ((0x84, 0x49), (0x85, 0x47)):
            p = Probe(self.image, db=0x86)
            p.put(0x68, 0x1800, 2)
            p.put(0x1800, command)
            p.put(0x1801, 0x82)  # Treated as the operand.
            p.put(0x1802, 0x82)  # Real termination after the writer.
            p.put(0x6A, 0x0FFE, 2)
            p.put(0x6C, 1, 2)
            p.put(0x6E, 0x35)
            p.put(0xA4, 7)
            p.run(0x80E6FF, stop=(0x80E83C,))
            self.assertEqual((p.pc, p.byte(0xA4), p.y, p.word(0x6C)), (0x80E83C, 19, 3, 2))
            for j, addr, tile in ((0x607, 0x0FFF, first), (0x60D, 0x081F, 0x82)):
                self.assertEqual((p.byte(j), p.word(j + 1), p.byte(j + 3), p.word(j + 4)),
                                 (0x81, addr, 2, 0x3500 | tile))

    def test_one_row_header_byte_cursor_zero_words_and_optional_tail(self):
        for tail in (0, 1, 128):
            p, samples = line_request(self.image, cursor=5, tail=tail, mouth=255)
            self.assertEqual(samples[:3], [(0x80E8E6, y, 1, 0, 5, 16) for y in (2, 4, 6)])
            self.assertEqual(samples[3], (0x80E92C, 8, 1, 0, 73, 8))
            self.assertEqual(samples[4:], [] if tail else [(0x80E93C, 8, 0, 0, 73, 8)])
            self.assertEqual((p.byte(0x605), p.word(0x606), p.byte(0x608)), (128, 0x0BA0, 64))
            self.assertEqual([p.byte(k) for k in range(0x609, 0x649)], [0] * 64)
            self.assertEqual((p.byte(0x604), p.byte(0x649)), (0x55, 0x55))
            self.assertEqual((p.pc, p.y, p.db, p.m, p.ix, p.word(0x1F38)), (0x80E6FF, 2, 0x86, 8, 8, 8))

    def test_eighth_clock_skips_even_a_stale_row_and_zero_step_can_stall(self):
        for initial in range(8):
            p, samples = line_request(self.image, step=1, gate=128, initial=initial, tail=1)
            first = -initial % 8
            self.assertEqual(len(samples), first + 57)
            self.assertEqual([row[1] for row in samples], [0] * first + [i for i in range(1, 8) for _ in range(8)] + [8])
            self.assertEqual(p.word(0x1F38), 8)
        p, samples = line_request(self.image, origin=20, last=0, step=0, initial=7, gate=1)
        self.assertEqual(samples[:2], [(0x80E8E6, 20, 1, 1, 0, 16), (0x80E92C, 20, 1, 1, 68, 8)])
        p, samples = line_request(self.image, origin=20, step=0, single=True)
        self.assertEqual((p.pc, samples), (0x80E8E9, [(0x80E8E6, 20, 1, 1, 0, 16)]))

    def test_zero_means_256_rows_and_a_multirow_increment_clears_only_the_destination(self):
        p, samples = line_request(self.image, count=0, step=8)
        self.assertEqual([r[2] for r in samples], [0, *range(255, 0, -1), 0])
        self.assertEqual((p.trace.count(0x80E92C), p.word(0xBE), p.word(0x1F38)), (256, 2048, 2048))
        for origin, step, expected in ((0xFFFE, 2, 0), (0xFFFE, 255, 253), (0x011F, 1, 0x0120)):
            p, samples = line_request(self.image, origin=origin, step=step)
            self.assertEqual(len(samples), 2)
            self.assertEqual((p.word(0xBE), p.word(0x1F38)), (expected, expected))
            self.assertEqual(p.word(0x601), 0x800 | ((expected + 224) & 0x1F8) * 4)

    def test_overfull_cursor_wraps_at_x_not_the_absolute_write_address(self):
        # An artificial near-full queue. No claim that these callers reach it.
        p, _ = line_request(self.image, cursor=0xFE, origin=6)
        self.assertEqual((p.byte(0x6FE), p.word(0x6FF), p.byte(0x701), p.word(0x702)),
                         (128, 0x0BA0, 64, 0))
        self.assertEqual([p.byte(k) for k in range(0x604, 0x642)], [0] * 62)
        self.assertEqual((p.byte(0x603), p.byte(0x642), p.byte(0xA4)), (0x55, 0x55, 0x42))


if __name__ == "__main__":
    unittest.main()
