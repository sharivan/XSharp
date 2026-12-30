"""X3 USA Blizzard Buffalo body dispatches, entry, wall and contact decisions."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import C, M, N, V, X, Z
from test_x3_bank01_pickups import foreground
from test_x3_bank03_successors import drain, geometry, setup_jobs


BODY = 0x0D18
ROOMS = {2: (124, 6048, 880, 5888, 768), 12: (75, 3456, 1152, 3328, 1024)}
# Stage, number of struggle pulses in the first 30 carrying visits.
CASES = {"stage02": (2, 0), "stage0c": (12, 0), "three": (2, 3), "four": (2, 4)}


def arena(image, stage):
    """Supply one original placement to the active-body pass in its static room.

    The camera and a stationary vulnerable-size target are fixtures. Suppress
    ordinary body damage with $0A43 while still testing the real grab check.
    Other actors, player input processing and the boss-room trigger are absent.
    """
    index, x, y, cx, cy = ROOMS[stage]
    e = placements.decode_directory(image, placements.DIRECTORIES["X3"])[stage][2][index]
    if (e.kind, e.selector, e.x, e.y) != (3, 0x52, x, y):
        raise ValueError("Unexpected Buffalo placement")
    p = foreground(image, stage, stage)
    setup_jobs(p)
    for a, v in ((0x1E5D, cx), (0x1E60, cy), (BODY + 5, e.x), (BODY + 8, e.y),
                 (0x09DD, cx + 128), (0x09E0, cy + (143 if stage == 2 else 159)),
                 (0x09F8, 0xB404), (0x09D8, 0x0201), (0x09D6, 0x8AAC)):
        p.put(a, v, 2)
    for a, v in ((BODY, 1), (BODY + 10, e.selector), (BODY + 11, e.parameter), (0x09FF, 16),
                 (0x0A43, 1), (0x1F54, 0x99), (0x1F55, 0x99), (0x1F56, 0x99), (0x7FCD90, 0x99)):
        p.put(a, v)
    return p


def visit(p, tick):
    """Run the ordinary $00:DD10 dispatch including both prior coordinate saves.

    Use a completed command stub only for the synchronous $F9 service.
    Device wait times, request payloads and effect-slot advancement are outside
    this probe. Give both frame bytes a common clock and drain outstanding lists.
    """
    requests = []

    def request(q):
        requests.append((q.a & 255, q.d, q.m, q.ix))
        q._reg("a", 1, 8)
        q.x = 0
        q._status((q.p & ~(N | V | Z)) | C)  # PLD returns the positive body page.

    drain(p, tick)
    p.d = BODY
    p.put(0x09CB, tick & 255)
    p._status(p.p | M | X)
    p.run(0x00DD10, hooks={0x00850F: request}, limit=9000)
    if (p.d, p.db, p.m, p.ix, p.pc) != (BODY, 6, 8, 8, 0x00FCA5):
        raise ValueError("Unexpected return from the $52 trampoline")
    return requests


def action(p):
    return tuple(p.byte(BODY + i) for i in (1, 2, 3))


def record(p, t):
    """Position, health, contact byte, action, timer and RNG low byte after a visit."""
    return [t, *geometry(p, BODY), *geometry(p, 0x09D8), p.byte(BODY + 0x27) & 127,
            p.byte(BODY + 0x26), *action(p), p.byte(BODY + 0x39), p.byte(0x09D6)]


def walk(p, stage, pulses, start, end, observer=None):
    """Move the supplied camera with the target inside the two-scene bounds."""
    rows = []
    base = ROOMS[stage][3]
    for t in range(start, end):
        if t == 1 and stage == 12:
            p.put(0x40, 0)  # Grant completion of the rematch job between visits.
        p.put(0x1E5D, min(base + 256, max(base, p.word(0x09DD) - 128)), 2)
        p.put(0x0A13, 0x80 if 451 <= t < 451 + pulses else 0)
        if observer:
            observer(p, t, pulses)
        visit(p, t)
        rows.append(record(p, t))
    return rows


def buffalo_runs(image, observer=None):
    """Fork the body history after its first successful grab.

    End at the first return to Choosing after release. A successful struggle
    removes four visits from the route. All other clocks are body visits too.
    """
    cases = {}
    for stage in ROOMS:
        start = arena(image, stage)
        prefix = walk(start, stage, 0, 0, 451)
        for name, (level, pulses) in CASES.items():
            if level == stage:
                stop = 626 if pulses == 4 else 630
                cases[name] = prefix + walk(deepcopy(start), stage, pulses, 451, stop, observer)
    return cases


def ready(image, seed=2):
    """Short decision control. Retain the loaded descriptor and actual room."""
    p = arena(image, 2)
    visit(p, 0)
    visit(p, 1)
    for offset, value in ((1, 2), (2, 0), (3, 0), (14, 0x81), (0x27, 32), (0x3B, 4)):
        p.put(BODY + offset, value)
    p.put(BODY + 5, 6080, 2)
    p.put(0x09D6, seed, 2)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class BlizzardBuffaloTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_loading_waits_for_the_byte_job_faces_before_reposition_and_wraps_x(self):
        for stage, (_, x, y, left, top) in ROOMS.items():
            p = arena(self.image, stage)
            if stage == 12:
                p.put(0x09DA, 4)
                p.put(0x1FC8, 64)
                self.assertEqual(visit(p, 0), [])
                self.assertEqual((action(p), p.byte(0x1F54)), ((0, 0, 0), 0x99))
                p.put(0x09DA, 0)
            self.assertEqual(visit(p, 0), [(0x5F, BODY, 8, 8)])
            self.assertEqual((action(p), p.byte(0x0A7B), p.byte(0x0A46)), ((0, 2, 0), 0x9E, 0x80))
            self.assertEqual((p.byte(0x40), p.byte(0x1F18)), (1, 5) if stage == 12 else (0, 0))
            self.assertEqual([p.byte(a) for a in (0x1F54, 0x1F55, 0x1F56, 0x7FCD90)], [0] * 4)
            for busy in (1, 0x80):
                p.put(0x40, busy)
                visit(p, 1)
                self.assertEqual((action(p), geometry(p, BODY)), ((0, 2, 0), (x, y)))
                self.assertIn(0x03C8EF, p.trace)
                self.assertNotIn(0x03C8F5, p.trace)
            p.put(0x40, 0)
            p.put(0x41, 1)
            p.put(0x1E60, top + 223, 2)
            for target, camera, direction in ((x - 1, left, 0), (x, left, 64), (x + 1, 0xFFC0, 64)):
                q = deepcopy(p)
                q.put(0x09DD, target, 2)
                q.put(0x1E5D, camera, 2)
                visit(q, 2)
                self.assertEqual((action(q), q.byte(BODY + 17) & 64), ((0, 4, 0), direction))
                self.assertEqual(geometry(q, BODY), ((camera + 320) & 65535, top + (159 if stage == 12 else 143)))
                self.assertEqual([q.word(BODY + a) for a in (0x1A, 0x20, 0x31)], [0xFE00, 0xEA8D, 0xF0DD])
                self.assertEqual((q.word(0x1F1F), q.byte(0x1F55), q.byte(0x1F57)), (BODY, 4, 19))

    def test_old_markers_then_every_second_tick_and_explicit_release(self):
        p = arena(self.image, 2)
        expected = {2: (0, 4, 2), 66: (0, 4, 4), 79: (0, 4, 6),
                    149: (0, 4, 8), 215: (2, 2, 0)}
        changes, effects, refills = {}, [], []
        for t in range(216):
            if t == 215:
                p.put(0x09DA, 0x1E)  # Model a player that accepted the pending lock.
            old = action(p)
            marker = p.byte(BODY + 15)
            visit(p, t)
            if t > 1 and action(p) != old:
                changes[t] = action(p)
            if 0x03CE03 in p.trace:
                effects.append(t)
            if 0x03C9D5 in p.trace:
                refills.append((t, p.byte(BODY + 0x27)))
            if t in (78, 79, 148, 149):
                self.assertEqual(bool(marker & 128), t in (79, 149))
            if 2 <= t <= 66:
                self.assertEqual(geometry(p, BODY), (6208 - 2 * (t - 2), 911))
            if t == 2:
                self.assertEqual((p.byte(BODY + 0x3D), p.word(0x1818 + 10)), (2, 0x001C))
            if t == 66:
                self.assertEqual(p.byte(BODY + 0x3D), 0)
            if t == 149:
                self.assertEqual(p.byte(BODY + 0x39), 2)
            if t == 214:
                self.assertEqual((p.byte(BODY + 0x27), p.byte(0x0A7B)), (0xA0, 0x9E))
        self.assertEqual(changes, expected)
        self.assertEqual(effects, list(range(7, 67, 5)))
        self.assertEqual(refills, [(149 + 2 * i, 128 + i) for i in range(1, 33)])
        self.assertEqual((p.byte(BODY + 0x39), p.byte(0x0A7B), p.byte(0x0A46)), (30, 0x80, 0))


    def test_refill_checks_equality_and_wrapping_byte_countdown(self):
        for hp, timer, result, next_timer in ((31, 1, 0xA0, 2), (0xA0, 1, 0xA0, 30),
                                             (0xA1, 1, 0xA2, 2), (0xFF, 1, 0x80, 2), (0x9F, 0, 0x9F, 255)):
            p = ready(self.image)
            p.put(BODY + 1, 0)
            p.put(BODY + 2, 4)
            p.put(BODY + 3, 8)
            p.put(BODY + 0x27, hp)
            p.put(BODY + 0x39, timer)
            visit(p, 0)
            self.assertEqual((p.byte(BODY + 0x27), p.byte(BODY + 0x39)), (result, next_timer))
            self.assertEqual(0x03C9DA in p.trace, next_timer == 30)

    def test_selection_tables_thresholds_fallback_and_draw_count(self):
        p = ready(self.image)
        # Seed $0000..03 keeps the low byte unchanged under $04:BE35.
        # Vary only the low-byte sign of player Y, not its full-word sign.
        for seed, y, mode, wall, hp, off, target, command, calls in (
            (0, 911, 4, 0, 32, 0, 0x03CEC1, 10, 1),
            (1, 911, 4, 0, 16, 0, 0x03CF1C, 12, 1),
            (1, 911, 4, 0, 17, 0, 0x03CF1C, 4, 2),
            (2, 911, 4, 0, 32, 0, 0x03CF46, 8, 1),
            (3, 911, 4, 0, 32, 0, 0x03CEA2, 6, 1),
            (0, 895, 4, 0, 32, 0, 0x03CF46, 8, 0),
            (0, 895, 4, 2, 32, 0, 0x03CEE0, 4, 0),
            (0, 911, 5, 0, 32, 0, 0x03CEA2, 6, 0),
            (0, 911, 4, 0, 32, 1, 0x03CEA2, 6, 1),
            (1, 911, 4, 0, 16, 1, 0x03CF1C, 12, 1),
            (1, 911, 5, 0, 16, 1, 0x03CF1C, 4, 2),
        ):
            q = deepcopy(p)
            for a, v in ((0x09D6, seed), (0x09E0, y), (BODY + 5, 6349 if off else 6080)):
                q.put(a, v, 2)
            for a, v in ((14, 0 if off else 0x81), (0x27, hp), (0x3B, mode), (0x2B, wall)):
                q.put(BODY + a, v)
            visit(q, 2)
            self.assertIn(target, q.trace)
            self.assertEqual((action(q), q.trace.count(0x04BE35)), ((2, command, 0), calls))
            if command == 12:
                self.assertEqual((q.byte(BODY + 0x28), q.byte(0x1F57), q.byte(BODY + 0x30)), (13, 13, 0))
            if command == 4:
                self.assertEqual((q.byte(BODY + 0x39), q.word(BODY + 0x1A)),
                                 (30, 0x0300) if wall else (120, 0xFD00))

    def test_volley_recovery_consumes_missed_attempts_on_the_same_markers(self):
        for free in (0, 1, 3):
            p = ready(self.image)
            for i in range(free, 8):
                p.put(0x1318 + 64 * i, 1)
            shots, changes = [], []
            for t in range(176):
                before = action(p)
                visit(p, t)
                if action(p) != before:
                    changes.append((t, *action(p)[1:]))
                if 0x03CE2F in p.trace:
                    shots.append((t, p.byte(BODY + 0x3A), 0x03CE6D in p.trace))
            self.assertEqual(changes, [(0, 8, 0), (1, 8, 2), (39, 8, 4), (45, 8, 6), (59, 8, 2),
                                       (97, 8, 4), (103, 8, 6), (117, 8, 2), (155, 8, 4),
                                       (161, 8, 6), (175, 2, 0)])
            self.assertEqual(shots, [(39 + 58 * j, 2 - j, j < free) for j in range(3)])
            self.assertEqual((p.byte(BODY + 0x3B), p.byte(BODY + 0x39)), (4 + free, 30))
            for i, bias in enumerate((0xFFE0, 0, 32)[:free]):
                slot = 0x1318 + 64 * i
                self.assertEqual((geometry(p, slot), p.byte(slot + 10), p.word(slot + 26),
                                  p.byte(slot + 54), p.word(slot + 56)), ((6048, 891), 32, bias, 0, BODY))

    def test_live_shard_charge_to_the_opposite_wall_takes_138_steps(self):
        p = ready(self.image)
        p.put(BODY + 5, 5938, 2)
        p.put(BODY + 0x11, 0x40)
        p.put(BODY + 0x3B, 5)
        p.put(BODY + 0x39, 1)
        for t in range(155):
            visit(p, t)
            self.assertEqual(action(p), (2, 6, 0 if t < 16 else 2 if t < 154 else 4))
            self.assertEqual(p.byte(BODY + 0x39), 60 if t == 154 else 1)
            self.assertEqual(p.word(BODY + 0x1A), 0x0300)
            self.assertEqual(geometry(p, BODY), (min(6349, 5938 + 3 * max(t - 16, 0)), 911))
            self.assertEqual(0x03CB75 in p.trace, t == 154)

    def test_wall_precedes_timeout_and_unbounded_charge_preserves_timer(self):
        p = ready(self.image)
        for command, timer, x, want, delay, flags in (
            (4, 2, 5941, 2, 1, 4), (4, 1, 5940, 4, 60, 6), (4, 0, 6070, 2, 255, 4),
            (6, 1, 6070, 2, 1, 4), (6, 0, 5940, 4, 60, 6), (4, 1, 6070, 4, 2, 4),
        ):
            q = deepcopy(p)
            q.put(BODY + 5, x, 2)
            q.put(BODY + 26, 0xFD00, 2)
            for a, v in ((2, command), (3, 2), (0x39, timer), (0x3D, 0x83)):
                q.put(BODY + a, v)
            visit(q, 0)
            self.assertEqual((q.byte(BODY + 3), q.byte(BODY + 0x39), q.byte(BODY + 0x2B)),
                             (want, delay, flags))
            self.assertEqual((q.word(BODY + 0x22), q.word(BODY + 5)), (x, max(x - 3, 5938)))
            self.assertEqual(0x03CB75 in q.trace, flags == 6)
            self.assertEqual(0x03CB82 in q.trace, flags == 4 and command == 4)
            if want == 4:
                for t in range(1, delay + 1):
                    visit(q, t)
                    self.assertEqual((q.byte(BODY + 3), q.byte(BODY + 0x3D)),
                                     (6, 128) if t == delay else (4, 131))

    def test_wall_slam_real_overlap_damage_and_escape_boundary(self):
        checks = []

        def inspect(p, t, pulses):
            if t == 451:
                # First visit after $03:CC5F captured the target. The owner
                # draws behind the player and posts the held action for
                # the next player pass, with one initial and one loop cell.
                self.assertEqual(p.byte(BODY + 0x12), 6)
                self.assertEqual(p.byte(0x0A7B), 0x96)
                script = 0x3FCB64 + p.word(0x3FCB64 + 2 * 0x7B)
                self.assertEqual(bytes(p.byte(script + i) for i in range(8)),
                                 bytes.fromhex("08 00 33 08 80 34 fd ff"))
            if pulses or t not in (575, 578, 579, 599, 628, 629):
                return
            # Isolated single-visit forks. Keep the actual held player coordinates.
            # The branches do not feed back into the charge history.
            for gated in (False, True):
                q = deepcopy(p)
                if not gated:
                    q.put(0x0A43, 0)
                visit(q, t)
                self.assertEqual(0x04CB31 in q.trace, not gated)
                self.assertEqual(0x04CD6A in q.trace, not gated)
                self.assertEqual(q.byte(0x09FF), 16 if gated else 0x8D if t == 629 else 0x8B)
                if not gated:
                    self.assertEqual(q.byte(0x0A7B), 0x8E)
                if t == 579:
                    self.assertIn(0x03CCD6, q.trace)
                    self.assertIn(0x03CCC5, q.trace)
                    self.assertNotIn(0x03CCC3, q.trace)
                if t == 629:
                    self.assertIn(0x03CB23, q.trace)
            checks.append((p.byte(0x1FAE), t))

        rows = buffalo_runs(self.image, inspect)
        self.assertEqual(checks, [(s, t) for s in ROOMS for t in (575, 578, 579, 599, 628, 629)])
        for key, (stage, pulses) in CASES.items():
            data = rows[key]
            base, top = ROOMS[stage][3:]
            y = top + (143 if stage == 2 else 159)
            self.assertEqual([t for t, *rest in data], list(range(626 if pulses == 4 else 630)))
            self.assertEqual([r[11] for r in (data[245], data[246], data[413], data[414])],
                             [0xAC, 0x4C, 0x4C, 0x2C])
            self.assertEqual(data[262][6:11], [5, 2, 4, 2, 120])
            self.assertEqual(data[309][1:3], [base + 51, y])
            self.assertEqual(data[310][1:3], [base + 50, y])
            self.assertEqual(data[310][6:11], [5, 2, 4, 4, 60])
            self.assertEqual(data[370][6:11], [5, 2, 4, 6, 0])
            self.assertEqual(data[383][6:11], [3, 2, 2, 0, 30])
            self.assertEqual(data[437][7:10], [2, 10, 2])
            self.assertEqual(data[449][1:5], [base + 86, y, base + 128, y])
            self.assertEqual(data[450][1:5], [base + 89, y, base + 113, y - 6])
            self.assertEqual(data[450][7:10], [2, 10, 4])
            self.assertEqual(data[480][7:10], [2, 10, 6 if pulses == 4 else 4])
            self.assertEqual(data[575][1:3], [base + 461, y])
            self.assertEqual(data[-1][6:11], [3, 2, 0, 0, 0])
            if pulses == 4:
                self.assertEqual(data[575][3:5], [base + 203, y - 6])
                self.assertEqual(data[575][6:11], [3, 2, 10, 10, 30])
                self.assertEqual(data[595][6:11], [3, 2, 2, 0, 30])
            else:
                self.assertEqual(data[575][3:5], [base + 488, y - 6])
                self.assertEqual([r[10] for r in data[575:580]], [4, 3, 2, 1, 0])
                self.assertEqual(data[579][7:10], [2, 10, 10])
                self.assertEqual(data[599][7:11], [2, 2, 0, 30])
                self.assertEqual([r[6] for r in data[575:629]], [5] * 54)


if __name__ == "__main__":
    unittest.main()
