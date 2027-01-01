"""P02 and P04. X3 Frost Shield firing pose across load, hold and detachment."""
from dataclasses import dataclass
from functools import cache
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_fragment_probe import AVAILABLE, OLD, camera_run
from test_x3_frost_receiver_recording import ChangedPath


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
PLAYER, SHIELD = 0x09D8, 0x10D8
TIMER, SELECTOR = PLAYER + 0x50, PLAYER + 0x6F
START, START_ALT = 0x04A3D8, 0x04A4B1
TICK, TICK_ALT = 0x04A5E0, 0x04A61B
FORM, HOLD, END, HIT = 0x01BB7A, 0x01BBF1, 0x01BC1B, 0x04865F
CASES = ((168, 168), (573, 573), (2760, 2761), (2841, 2844), (3508, 3508), (3560, 3560),
         (3819, 3819), (3962, 3963), (3971, 3972), (4035, 4035), (4044, 4044), (4116, 4116),
         (4573, 4574), (5294, 5296), (5384, 5384))
EXITS = ((3166, 3215), (4976, 4993))
LOST = ((3561, 3593), (4117, 4151), (5385, 5409))


@dataclass(frozen=True)
class Write:
    pc: int
    direct: int
    address: int
    before: int
    after: int
    index_bits: int


class PoseClock(TaskProbe):
    keep_pose = False

    def __init__(self, image, prior):
        self.events = []
        self.changes = 0
        super().__init__(image, prior)

    def _write(self, addr, value, bits):
        if addr & 65535 in (TIMER, SELECTOR) and self.trace:
            pc = self.trace[-1]
            if self.keep_pose and pc in (END, HOLD):
                if (self.d, self.byte(SHIELD + 10), addr & 65535) != (SHIELD, 22, TIMER):
                    raise ValueError("Unexpected charged parent")
                # Change the stored result of one instruction. Preserve actual
                # registers and flags, including the flags computed by INC.
                if pc == END:
                    if (self.byte(SHIELD + 1), value & 255) != (10, 0):
                        raise ValueError("Unexpected detachment write")
                    value = 16
                else:
                    if value & 255 not in (1, 21, 33):
                        raise ValueError("Unexpected failed attachment")
                    value = 0 if value & 255 == 1 else 16
                self.changes += 1
            if bits != 8 or self.m != 8:
                raise ValueError("Unexpected player firing-clock width")
            self.events.append(Write(pc, self.d, addr & 65535, self.byte(addr), value & 255, self.ix))
        super()._write(addr, value, bits)


class ContinuePose(PoseClock):
    keep_pose = True


@cache
def firing_visits(root, *, keep_pose):
    image = asm.load_game("X3")
    scene = load_scene(root, FROST)
    play = ChangedPath(scene) if keep_pose else scene
    prepare = ContinuePose if keep_pose else PoseClock
    observations = {}
    for a, b in (() if keep_pose else CASES) + EXITS + LOST:
        for t, p in replay_tasks(image, play, a, b, vectors(FROST), prepare=prepare):
            observations[t] = (tuple(p.events), p.low())
            p.events.clear()
        if p.changes != int(keep_pose):
            raise ValueError("Expected at most one detachment override per window")
    return observations


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private X3 USA and Frost Shield")
class PoseClockChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = firing_visits(ROOT, keep_pose=False)
        cls.changed = firing_visits(ROOT, keep_pose=True)

    def writes(self, t):
        return [(w.pc, w.before, w.after) for w in self.native[t][0] if w.address == TIMER]

    def test_firing_byte_owner_and_width(self):
        for t, (events, r) in self.native.items():
            for w in events:
                if w.address == TIMER:
                    self.assertEqual(w.direct, SHIELD if w.pc in (FORM, HOLD, END) else PLAYER, t)
                    self.assertEqual(w.index_bits, 16 if w.pc in (START, START_ALT) else 8, t)
                    expected = {START: 16, START_ALT: 16, TICK: w.before - 1, TICK_ALT: w.before - 1,
                                FORM: w.before + 1, HOLD: w.before + 1, END: 0, HIT: 0}
                    self.assertEqual(w.after, expected[w.pc] & 255, t)
            if updates := self.writes(t):
                self.assertEqual(r[TIMER], updates[-1][-1], t)

    def test_released_child_clears_and_lost_attachment_decays(self):
        for first, last in EXITS:
            self.assertEqual(self.writes(first)[-1][0], END)
            self.assertEqual(self.writes(first)[-1][-1], 0)
            self.assertEqual(self.native[first][1][SELECTOR], 0)
            self.assertEqual((self.native[first + 1][1][TIMER], self.native[first + 1][1][SELECTOR]), (255, 80))
            self.assertEqual(self.changed[first][1][TIMER], 16)
            self.assertEqual((self.changed[first + 1][1][TIMER], self.changed[first + 1][1][SELECTOR]), (15, 0))
        for detach, delay, idle in ((4117, 33, 0), (5385, 21, 2)):
            self.assertEqual(self.writes(detach)[-1][0], HOLD)
            self.assertEqual(self.native[detach][1][TIMER], delay)
            self.assertEqual(self.native[detach + delay + idle][1][TIMER], 0)
            self.assertEqual(self.native[detach + delay + idle + 1][1][TIMER], 255)

    def test_cast_consumes_the_reload_before_the_late_increment(self):
        for t in (168, 573):
            self.assertEqual(self.writes(t), [(START_ALT, 255, 16), (TICK_ALT, 16, 15)])
        for t in (2760, 3508, 3819, 5294):
            self.assertEqual(self.writes(t), [(START, 255, 16), (TICK, 16, 15), (FORM, 15, 16)])
        self.assertEqual(self.writes(4573), [(START, 255, 16), (FORM, 16, 17)])
        self.assertEqual(word(self.native[4573][1], PLAYER + 2), 32)
        self.assertEqual(self.writes(2761), [(TICK, 16, 15), (FORM, 15, 16)])
        self.assertEqual(self.writes(2841), [(TICK, 16, 15), (HOLD, 15, 16)])
        self.assertEqual(self.writes(2842), [(HOLD, 16, 17)])
        self.assertEqual(self.writes(2843), [(HOLD, 17, 18)])
        self.assertEqual(self.writes(2844), [(TICK, 18, 17), (HOLD, 17, 18)])

    def test_player_only_on_pickup_and_shield_only_on_release(self):
        for start, value in ((3962, 16), (4035, 25)):
            self.assertEqual(self.writes(start), [(TICK, value, value - 1)])
            self.assertEqual(self.writes(start + 9), [(HOLD, value - 1, value)])
        self.assertEqual(self.writes(3963), [])
        self.assertEqual(self.writes(3972), [(TICK, 16, 15), (HOLD, 15, 16)])

    def test_only_the_requested_write_changes_on_the_first_visit(self):
        for start, stop in EXITS + LOST:
            original_events, original = self.native[start]
            altered_events, altered = self.changed[start]
            self.assertEqual([i for i in range(8192) if original[i] != altered[i]], [TIMER], start)
            self.assertEqual(altered[TIMER], 0 if start == 3561 else 16)
            self.assertEqual([e.pc for e in original_events], [e.pc for e in altered_events])
            for t in range(start, stop + 1):
                a, b = self.native[t][1], self.changed[t][1]
                self.assertEqual(a[0x09D6:0x09E2], b[0x09D6:0x09E2], t)
                self.assertEqual(a[0x09F2:0x09F6], b[0x09F2:0x09F6], t)
                self.assertEqual(a[0x09FF], b[0x09FF], t)
                self.assertEqual(a[SHIELD:SHIELD + 128], b[SHIELD:SHIELD + 128], t)

    def test_selector_underflow_uses_the_correct_fallback(self):
        for t, pc in ((3167, 0x04A5E6), (4977, 0x04A624), (4151, 0x04A5E6),
                      (3593, 0x04A5E6), (5409, 0x04A624)):
            events, r = self.native[t]
            self.assertIn(Write(pc, PLAYER, SELECTOR, 0, 80, 8), events, t)
            self.assertEqual((r[TIMER], r[SELECTOR]), (255, 80))
        for t in (5402, 5403):
            self.assertEqual(self.writes(t), [])
            self.assertEqual((self.native[t][1][TIMER], self.changed[t][1][TIMER]), (5, 0))
        self.assertEqual(self.writes(3170), [])
        self.assertEqual(self.changed[3170][1][TIMER], 13)

    def test_duration_and_selector_deltas_in_the_five_branches(self):
        counts = []
        for start, stop in EXITS + LOST:
            counts.append(tuple(sum(self.native[t][1][addr] != self.changed[t][1][addr]
                                    for t in range(start, stop + 1)) for addr in (TIMER, SELECTOR)))
        self.assertEqual(counts, [(17, 48), (17, 16), (32, 1), (34, 17), (24, 5)])
        self.assertEqual((len(self.native), len(self.changed)), (185, 161))


def expand(*ranges):
    return [i for a, b in ranges for i in range(a, b + 1)]


@unittest.skipUnless(AVAILABLE, "Requires X3 USA, private Frost Shield, initial WRAM and enemy metadata")
class ManagedFiring(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, FROST)
        cls.run_data = camera_run(OLD)

    def test_real_source_counter_and_shooting_are_sampled_at_three_points(self):
        sources = ((2760, 3165), (3508, 3560), (3819, 4116), (4573, 4975), (5294, 5384))
        before, late, changed = [], [], []
        for t, v in self.run_data.items():
            if v.before.source:
                before.append(t)
            if v.late.source:
                late.append(t)
            if v.before.source != v.player.source:
                changed.append(t)
            # $01:BB7A/BBF1 increment the same byte the player just
            # decremented. This also runs on the final lost-attachment
            # visit, and resumes after the two pickup freezes.
            writes = (v.before.source or v.late.source) and not v.late.frozen
            counter = v.player.counter - int(writes)
            if t in (3166, 4976):  # $01:BC1B releases a child and writes zero.
                counter = 16
            self.assertEqual((v.player.shooting, counter), (v.late.shooting, v.late.counter), t)
            self.assertEqual(v.main[1][0], 16 - v.late.counter if v.late.shooting else 255, t)
            if v.late.shooting:
                self.assertIn(v.late.counter, range(-18, 17), t)
        self.assertEqual(late, expand(*sources))
        self.assertEqual(before, [t + 1 for t in late])
        self.assertEqual(changed, [3561])
        for (t, end), following in zip(sources, (1, 1, 1, -1, 0), strict=True):
            launch = self.run_data[t]
            self.assertEqual((launch.before.source, launch.player.source, launch.late.source), (0, 0, 1))
            self.assertEqual((launch.player.counter, launch.late.counter),
                             (0, -1) if t == 4573 else (1, 0))
            self.assertEqual(self.run_data[t + 1].player.counter, following)
            self.assertEqual(self.run_data[end + 1].late.source, 0)

    def test_timer_projection_and_selector_have_different_error_sets(self):
        timer, active, selector, over = [], [], [], []
        for t, v in self.run_data.items():
            r = self.scene.sample(t)
            if r[TIMER] != v.main[1][0]:
                timer.append(t)
            if (r[TIMER] != 255) != v.late.shooting:
                active.append(t)
            if (r[SELECTOR] == 0) != v.late.shooting:
                selector.append(t)
            if 16 < r[TIMER] < 255:
                over.append(t)
        self.assertEqual((len(over), over[0]), (1026, 2842))
        # The diagnostic projects $FF for an inactive selector. The CPU
        # can still retain a zero timer during and just after recoil.
        self.assertEqual(timer, expand((3183, 3214)))
        self.assertEqual(active, timer)
        self.assertEqual(selector, [])

    def test_each_exit_matches_the_late_write_instead_of_the_control_mutation(self):
        for shifted in (False, True):
            visits = firing_visits(ROOT, keep_pose=shifted)
            timer, selector = [], []
            for a, b in EXITS + LOST:
                for t in range(a, b + 1):
                    r = visits[t][1]
                    v = self.run_data[t]
                    if v.main[1][0] != r[TIMER]:
                        timer.append(t)
                    if v.late.shooting != (r[SELECTOR] == 0):
                        selector.append(t)
            if shifted:
                self.assertEqual(timer, expand((3166, 3214), (4976, 4992), (3561, 3592),
                                               (4117, 4150), (5385, 5408)))
                self.assertEqual(selector, expand((3167, 3214), (4977, 4992), (3592, 3592),
                                                  (4134, 4150), (5404, 5408)))
            else:
                self.assertEqual(timer, expand((3183, 3214)))
                self.assertEqual(selector, [])
        end = self.run_data[3591]
        self.assertEqual((end.main[0], end.before.shooting, end.player.shooting,
                          end.before.counter, end.player.counter), ("FALL", 1, 1, 15, 15))
        # The neutral fall at $04:86AE does not clear the selector. Only
        # the later underflow at $04:A5E6 can retire it.
        for t, timer, shooting in ((3591, 1, 1), (3592, 0, 1), (3593, 255, 0)):
            v = self.run_data[t]
            self.assertEqual((v.main[1][0], v.late.shooting), (timer, shooting), t)
        self.assertEqual((visits[3591][1][TIMER], visits[3591][1][SELECTOR]), (0, 0))
