"""X3 USA. Blast Hornet placement admission, wing timing and tracker disposal.

Supply one centered room and execute the enemy and effect sweeps, with two
player visits only to consume the control requests. Capture commands at $00:850F and
$00:84BC without executing those transfers. The rematch worker gets a grant every scan. Tracker
scenarios select the attack directly or isolate the producer and child.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import Probe
from test_x3_boss_defeat import BODY, player_visit
from test_x3_boot_tail import Retired
from test_x3_maoh_exit import MaohText


SHOT = 0x1318
WING = 0x1818


def opening(image, stage, *, cleared=False, action=0):
    records = placements.decode_directory(image, placements.DIRECTORIES["X3"])[stage][2]
    marker, = [e for e in records if e.kind == 3 and e.selector == 0x53]
    if (marker.index, marker.parameter, marker.x, marker.y) != {
            1: (123, 0, 8096, 2208), 12: (83, 0, 3968, 1152)}[stage]:
        raise ValueError("Unexpected Hornet marker")
    x, y = marker.x - 128, marker.y - 112
    p = Probe(image, db=6)
    for a, v in ((BODY, 1), (BODY + 5, marker.x), (BODY + 8, marker.y), (BODY + 10, marker.selector),
                 (0x1E5D, x), (0x1E60, y), (0x09D8, 0x0201), (0x09DD, x + 64),
                 (0x09E0, y + 176), (0x09F8, 0xB404), (0xC1, 0x1313)):
        p.put(a, v, 2)
    for a, v in ((0x09DA, action), (0x09FF, 16), (0x1FAE, stage), (0x1FB2, 1), (0x1F18, 6),
                 (0x0A03, 4), (0xD2, 4), (0x09F6, 64), (0x1FBE, 64 if cleared else 0)):
        p.put(a, v)
    p.s = p.word(0x068067)
    for slot in (0x10, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    return p


def admit(p, tick):
    p.d = 0
    if p.word(0xA4) or p.word(0xA6):
        p.run(0x7E2239, stop=(0x7E22CC,), limit=10000)
    p.put(0x09CB, tick)
    p.put(0x1F38, 0)
    p.put(0x09CC, tick)
    for addr in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
        p.put(addr, 0)
    commands = []
    hooks = dict.fromkeys((0x00850F, 0x0084BC), lambda q: commands.append((q.d, q.a & 255)))
    p.run(0x00D9CB, stop=(0x00D9D8,), hooks=hooks, limit=16000)
    return commands


def tracker(image, *, x=114, y=108, fractions=(64, 128), clock=0, isolated=True):
    """Call $39:A211 at (92,125) or the parent dispatch with the attack countdown at one."""
    p = Probe(image, d=BODY, db=6, a=4)
    for off, value in ((0, 1), (1, 2), (2, 8), (10, 0x53), (22, 0x52), (39, 17), (57, 1)):
        p.put(BODY + off, value)
    for a, v in ((BODY + 5, 92), (BODY + 8, 125), (0x09D8, 0x0201), (0x09DD, x),
                 (0x09E0, y), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    p.put(0x09FF, 16)
    p.put(SHOT + 4, fractions[0])
    p.put(SHOT + 7, fractions[1])
    p.put(0x09CC, clock)
    p.run(0x04B967)
    if isolated:
        p.put(0x1F54, 0x020802, 3)
        p.put(BODY + 17, 0x40)
        p.put(BODY + 59, 4)
        p.run(0x39A211)
    else:
        p.run(0x00DCC0, limit=4500)
    return p


def advance(p, tick, *, owner=False):
    p.d = 0
    p.put(0x09CC, tick)
    p.put(0x09CB, tick)
    for a in (0xE8, 0xEA, 0xEC, 0xA4):
        p.put(a, 0, 2)
    if owner:
        p.run(0x00D9B1, stop=(0x00D9D8,), limit=16000)
    else:
        p.run(0x00DC59, limit=6000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class X3HornetTracker(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def intro(self, stage):
        p = opening(self.image, stage)
        p.put(0x1F39, int(stage == 12))
        clock, jobs, phases, pulses, motion = -1, [], [], [], {}
        previous = None
        shift = 8 if stage == 12 else 0

        def step():
            nonlocal clock, previous
            clock += 1
            commands = admit(p, clock)
            t = clock - shift
            if not clock:
                self.assertEqual(commands, [(BODY, 0x58)] + ([(BODY, 0x27)] if stage == 12 else []))
                self.assertEqual((p.byte(0x0A7B), p.byte(0x0A46)), (0x9E, 0x80))
                self.assertEqual(player_visit(p), 0x041E)
            elif stage == 12 and t == 335:
                self.assertEqual(commands, [(BODY, 0x1A)])
            else:
                self.assertFalse(commands)
            if t <= 0:
                self.assertEqual(p.word(BODY + 2), 2)
            if t > 0:
                phase = p.word(BODY + 2)
                if phase != previous:
                    phases.append((t, phase))
                    previous = phase
                if t == 1:
                    widths = {i.bus: (i.m, i.x) for i in p.executed.values()}
                    self.assertEqual(widths[0x399D0E], (16, 16))
                    self.assertEqual((p.byte(0x1F57), p.word(BODY + 32), p.word(0x1F1F)), (18, 0xEAC7, BODY))
                    self.assertEqual((p.word(WING), p.byte(WING + 10), p.word(WING + 30)), (1, 29, BODY))
                if t in (1, 61, 79, 80, 122, 123):
                    motion[t] = ((p.word(BODY + 8) - p.word(0x1E60)) * 256 + p.byte(BODY + 7),
                                 p.word(BODY + 28), p.byte(BODY + 57))
                if 0x399DC8 in p.trace:
                    pulses.append(t)
                    self.assertEqual(p.byte(BODY + 39), 128 + len(pulses))
                    self.assertIn(0x01802B, p.trace)
                if p.byte(BODY + 1) == 2:
                    self.assertIn(0x04D200, p.trace)
                    self.assertEqual((p.byte(BODY + 57), p.byte(0x0A7B), p.byte(0x0A46)), (30, 128, 0))
                    self.assertEqual(player_visit(p), 0x0200)
            p.d = 0
            p.run(0x00DA16, stop=(0x00DA23,), limit=25000)
            if t == 1:
                self.assertEqual((p.word(WING), p.word(WING + 5), p.word(WING + 20)), (0x0201, 0, 0xB0C0))
            if t >= 2:
                self.assertEqual((p.word(WING + 5), p.word(WING + 8)), (p.word(BODY + 5), p.word(BODY + 8)))
                self.assertEqual(p.word(WING + 20), 0xB0C0 + 3 * ((t - 1) % 3))

        def between():
            step()
            p.put(0x09CB, clock - 1)

        while clock < 350:
            step()
            if p.byte(0x40):
                q = MaohText(p, 0, between)
                q.isolated = 0x10
                entry = p.word(0x42)
                p.put(0x09CB, clock - 1)
                q.run(0x0080FB, stop=Retired(q), limit=300000)
                jobs.append((entry, q.admissions, clock, q.s, p.byte(0x40)))
            if p.byte(BODY + 1) == 2:
                break
        self.assertEqual(jobs, [(0xB1FC, 9, 8, 0x17F, 0)] if stage == 12 else [])
        self.assertEqual(clock, 335 + shift)
        self.assertEqual(phases, [(1, 4), (61, 0x0204), (123, 0x0404), (144, 0x0604), (248, 0x0804),
                                  (269, 0x0A04), (335, 0)])
        self.assertEqual(pulses, list(range(271, 335, 2)))
        self.assertEqual(motion, {
            1: (-8192, 0xFA00, 60), 61: (-8192, 0xFA00, 18), 79: (19456, 0xFA00, 0),
            80: (20928, 0xFA40, 0), 122: (24960, 0x04C0, 0), 123: (24960, 0x04C0, 20),
        })

    def test_normal_and_rematch_workers_end_with_the_same_descent_wing_and_health_intervals(self):
        for stage in (1, 12):
            with self.subTest(stage=stage):
                self.intro(stage)

    def test_ordinary_cleared_room_and_rematch_wait_check_different_inputs(self):
        p = opening(self.image, 1, cleared=True)
        self.assertEqual(admit(p, 0), [])
        self.assertIn(0x39A143, p.trace)
        self.assertEqual((p.word(BODY), p.byte(0x1FBE), p.byte(0x1F36)), (0, 255, 1))
        p = opening(self.image, 12, cleared=True, action=2)
        p.put(0x1F54, 0x030201, 3)
        for t in range(3):
            self.assertEqual(admit(p, t), [])
            self.assertEqual((p.word(BODY + 2), p.byte(0x40), p.byte(0x1F56)), (0, 0, 3))
        p.put(0x09DA, 0)
        self.assertEqual(admit(p, 3), [(BODY, 0x58)])
        self.assertEqual((p.word(0x1F54), p.byte(0x1F56), p.byte(0x1F18), p.byte(0x40)), (0, 0, 4, 1))

    def test_facing_uses_the_placed_coordinate_and_effect_failure_changes_index_width(self):
        for full in (False, True):
            p = opening(self.image, 1, action=2)
            p.put(0x09DD, p.word(BODY + 5) + 24, 2)
            if full:
                for s in range(WING, 0x1D18, 32):
                    p.put(s, 0x0200, 2)
            self.assertEqual(admit(p, 0), [(BODY, 0x58)])
            self.assertEqual(admit(p, 1), [])
            widths = {i.bus: (i.m, i.x) for i in p.executed.values()}
            self.assertEqual(widths[0x399D0E], (16, 8 if full else 16))
            self.assertEqual(widths[0x399D2C], (8, 8 if full else 16))
            self.assertEqual((p.word(BODY + 5), p.byte(BODY + 17), p.byte(BODY + 56)), (8176, 0x69, 0x69))
            self.assertEqual(p.byte(WING + 10), 0 if full else 0x1D)
            p.put(WING, 0, 2)
            for t in range(2, 5):
                admit(p, t)
                self.assertNotIn(0x39A245, p.trace)
                self.assertEqual(p.word(WING), 0)

    def test_tracker_uses_the_previous_odd_marker_and_retains_each_fraction(self):
        for odd in (False, True):
            p = tracker(self.image, clock=int(odd))
            self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8), p.word(SHOT + 56)), (100, 101, BODY))
            last = 39 if odd else 40
            for turn in range(45):
                if turn == 43:
                    p.put(BODY + 59, 0x84)
                advance(p, turn + 1 + odd)
                if turn == 0:
                    self.assertEqual((p.word(SHOT + 52), p.word(SHOT + 20)), (300, 0xB1DB))
                    continue
                if turn == 44:
                    self.assertIn(0x08A527, p.trace)
                    self.assertEqual((p.word(SHOT), p.byte(BODY + 63)), (0, 0xC0))
                    continue
                self.assertEqual(0x08A2FA in p.trace, bool((turn + 1 + odd) & 1))
                self.assertEqual(0x08A336 in p.trace, turn == 1)
                self.assertEqual(0x08A36D in p.trace, turn == last + 1)
                self.assertEqual(p.byte(SHOT + 1), 4 if turn == 43 else 2)
                self.assertEqual((p.byte(SHOT + 2), p.byte(BODY + 63)), (2, 0) if turn <= last else (6, 128))
                self.assertEqual((p.byte(SHOT + 4), p.byte(SHOT + 7), p.word(SHOT + 52)), (64, 128, 299))
                self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (102, 101) if turn == 1 else (114, 108))
                if turn <= last:
                    self.assertEqual(bool(p.byte(SHOT + 15) & 128), turn == last)
                    poses = [1, 4, 1, 4, 2, 5]
                    self.assertEqual(p.byte(SHOT + 23) & 127, poses[((turn + int(odd)) // 2) // 4])

    def test_retirement_on_outside_odd_turn_ticks_the_script_then_publishes_on_the_next_visit(self):
        for x, y, visible in ((-32, -32, True), (287, 255, True), (-33, 0, False),
                              (288, 0, False), (0, -33, False), (0, 256, False)):
            p = tracker(self.image, x=570, y=101)
            advance(p, 1)
            p.put(0x1E5D, 500, 2)
            p.put(0x1E60, 500, 2)
            advance(p, 2)
            self.assertNotIn(0x08A2FA, p.trace)
            self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 19)), (2, 4))
            p.put(0x1E5D, 104 - x, 2)
            p.put(0x1E60, 101 - y, 2)
            advance(p, 3)
            self.assertEqual(0x08A304 in p.trace, not visible)
            self.assertIn(0x08A306, p.trace)
            self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 19), p.byte(BODY + 63)),
                             (2 if visible else 4, 3, 0))
            advance(p, 4)
            self.assertEqual((p.word(SHOT), p.byte(BODY + 63)), (0x0201, 0) if visible else (0, 64))

    def test_terminal_seek_still_accepts_contact_but_expired_seek_only_moves(self):
        p = tracker(self.image, x=570, y=101, fractions=(0, 0))
        for turn in range(300):
            p.put(0x1E5D, p.word(SHOT + 5), 2)
            advance(p, turn + 1)
            self.assertEqual(p.word(SHOT + 52), 300 - turn)
            self.assertEqual(0x08A547 in p.trace, bool(turn and turn % 10 == 0))
        self.assertEqual((p.word(SHOT + 5), p.byte(SHOT + 4)), (553, 128))
        q = deepcopy(p)
        q.put(0x09DD, 555, 2)
        advance(q, 301)
        self.assertIn(0x08A336, q.trace)
        self.assertEqual((q.byte(SHOT + 2), q.word(SHOT + 52), q.byte(BODY + 63)), (2, 0, 0))
        advance(p, 301)
        self.assertEqual((p.word(SHOT + 52), p.byte(SHOT + 11), p.byte(SHOT + 3)), (0, 10, 18))
        for tick, x, frac in ((302, 556, 128), (303, 558, 0)):
            p.put(0x09DD, x, 2)
            advance(p, tick)
            self.assertIn(0x08A34E, p.trace)
            self.assertNotIn(0x08A328, p.trace)
            self.assertEqual((p.word(SHOT), p.byte(SHOT + 2), p.word(SHOT + 5),
                              p.byte(SHOT + 4), p.byte(BODY + 63)), (0x0201, 0, x, frac, 64))

    def test_shutdown_after_owner_death_differs_from_a_zero_swarm_step(self):
        for dead in (False, True):
            p = tracker(self.image)
            advance(p, 1)
            if dead:
                p.put(0x1F54, 4)
            else:
                p.put(0x1F56, 0)
            advance(p, 2)
            self.assertEqual(0x08A336 in p.trace, not dead)
            self.assertEqual(0x08A1E1 in p.trace, dead)
            self.assertEqual(p.word(SHOT), 0 if dead else 0x0401)
            advance(p, 3)
            self.assertEqual((p.word(SHOT), p.byte(BODY + 63)), (0, 0 if dead else 64))

    def test_armed_parent_dispatches_three_bees_then_observes_lock_on_its_next_decision(self):
        for clock in (0, 1):
            p = tracker(self.image, isolated=False, clock=clock)
            self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (216, 59 + 2 * clock))
            events = []
            for t in range(147):
                advance(p, clock + 1 + t, owner=True)
                for pc in (0x08A336, 0x08A36D, 0x39A1A1, 0x39A0A9):
                    if pc in p.trace:
                        events.append((t, pc))
            self.assertEqual(events, [(65, 0x39A1A1), (90 - clock, 0x08A336), (92, 0x39A1A1),
                                      (119, 0x39A1A1), (129 - clock, 0x08A36D), (146, 0x39A0A9)])
            self.assertEqual((p.byte(BODY + 59), p.byte(BODY + 63), p.byte(0x1F56)), (1, 128, 12))


if __name__ == "__main__":
    unittest.main()
