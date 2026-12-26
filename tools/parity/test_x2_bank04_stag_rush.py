"""X2 USA Flame Stag dash and grab startup probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M, X, Probe
from test_x2_bank04_stag import BODY, COMMANDS, HEAD


def body_visit(p, frame, contact=None):
    """Supply fixed terrain responses. The body owns its timers, contact and allocation calls."""
    def terrain(c):
        if contact == "ground":
            c.put(BODY + 4, 100 << 8, 3)
            c.put(BODY + 7, 256 << 8, 3)
            c.put(BODY + 43, 5)
        elif contact == "turn":
            c.put(BODY + 7, 63 << 8, 3)
            c.put(BODY + 43, 1)
        else:
            c.put(BODY + 43, int(contact == "wall"))

    p.d = BODY
    p.p |= M | X
    p.put(0x09CC, frame & 255)
    for a in (0xE9, 0xEA, 0x09D3, 0x1F38, 0xA4):
        p.put(a, 0)
    p.run(0x04BE8F, hooks=COMMANDS | {0x08CD5E: terrain}, limit=6000)


def decision(image, stage):
    """Match X2FlameStagControlTests.Decision using the same ground, turn and ground inputs."""
    p = Probe(image, d=BODY, db=6)
    p.put(BODY, 1)
    p.put(BODY + 10, 0x38)
    p.put(0x1FAD, stage)
    p.put(0x09FF, 16)
    p.put(0x09DD, 100, 2)
    p.put(0x09E0, 256, 2)
    p.put(0x1E60, 128, 2)
    for t in range(300):
        if t == 1:
            p.put(0x40, 0)
        phase = (p.byte(BODY + 1), p.byte(BODY + 2), p.byte(BODY + 3))
        contact = {(2, 4, 4): "turn", (2, 4, 8): "ground"}.get(phase)
        body_visit(p, t, "ground" if t == 2 else contact)
        if p.byte(BODY + 1) == 2 and p.word(BODY + 2) == 0:
            return p
    raise ValueError("Decision missing")


def _rush(p, blocked=0, draw=0, player_x=100, wall=None):
    grab = p.byte(0x1FAD) == 12
    p.put(0x09DD, player_x, 2)
    p.put(0x09D6, 8 if grab else 4, 2)
    for n in range(-1, blocked + 64):
        if n == 0:
            p.put(0x09D6, draw, 2)
            if blocked:
                for a in range(0x1318, 0x1518, 64):
                    p.put(a, 1)
        if blocked and n == blocked:
            p.put(0x1318, 0)
        body_visit(p, n, "wall" if n == wall else None)
        yield n, p
        if p.byte(BODY + 2) == 4 or n == blocked + 41 and grab:
            return
    raise ValueError("Rush exceeded bound")


def _row(p):
    slots = range(HEAD + 64, 0x10D8, 64)
    trail = next((a for a in slots if p.word(a) == 0), 0x10D8) - 64
    spawned = None
    if 0x04C465 in p.trace or 0x04C6FA in p.trace:
        spawned = "GrabFlame" if p.byte(0x1318 + 11) else "DashFlame"
    elif 0x04CB10 in p.trace:
        spawned = "Trail"
    raw = p.word(BODY + 26)
    return dict(action=p.byte(BODY + 2), substep=p.byte(BODY + 3), timer=p.byte(BODY + 52),
                x256=p.word(BODY + 5) * 256 + p.byte(BODY + 4),
                y256=p.word(BODY + 8) * 256 + p.byte(BODY + 7),
                horizontal=raw - 65536 if raw & 32768 else raw, right=bool(p.byte(BODY + 17) & 64),
                flags=p.byte(BODY + 15), pose=p.byte(BODY + 23) & 127, ticks=p.byte(BODY + 19),
                recovery=p.byte(BODY + 57), spawn=spawned, random=0x08CB42 in p.trace,
                signal=0x04C49B in p.trace or 0x04C756 in p.trace,
                trail=(p.word(trail + 5), p.word(trail + 8)) if spawned == "Trail" else None,
                terrain=0x04C502 in p.trace or 0x04C7A3 in p.trace)


def rush_samples(image, stage=4, blocked=0, draw=0, player_x=100):
    """Owner clock. Decision at -1, opening attempts from zero, first success at blocked."""
    p = decision(image, stage)
    return {n: _row(p) for n, p in _rush(p, blocked, draw, player_x)}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04StagRush(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.start = {stage: decision(cls.image, stage) for stage in (4, 12)}

    def test_same_visit_windup_on_success_and_clean_retries(self):
        for stage, action, child, wait in ((4, 6, 0, 20), (12, 12, 8, 40)):
            p = deepcopy(self.start[stage])
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.byte(0x7FCD91)),
                             (100, 256, 0 if stage == 4 else 4))
            for n, p in _rush(p, blocked=2):
                self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 2)), (2, action))
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, BODY, 6))
                self.assertEqual((0x08CB42 in p.trace, 0xDB1C in p.trace), (n == -1, n >= 0))
                self.assertEqual((p.byte(BODY + 59), p.byte(BODY + 60)),
                                 (49, 0) if stage == 12 and n >= 0 else (0, 0))
                if n < 2:
                    self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 52), p.byte(BODY + 19)), (0, 2, 14))
                    self.assertNotIn(0x08C673, p.trace)
                    if n >= 0:
                        self.assertEqual(p.trace.count(0xDB21), 8)
                        self.assertNotIn(0x08C690, p.trace)
                        self.assertIn(0x04C488 if stage == 4 else 0x04C71F, p.trace)
                        if stage == 12:
                            p.put(BODY + 59, 0xFFFF, 2)
                    continue
                self.assertEqual(p.word(0x1318), 255)
                self.assertEqual((p.word(0x1322), p.word(0x134F)), (0x1A | child << 8, BODY))
                self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 52), p.byte(BODY + 19)), (2, wait - 1, 2))
                trace = [0xDB1C, 0x08C690, 0x04C48B if stage == 4 else 0x04C722,
                         0x08C673, 0x04C099, 0x08D752, 0x08D79A]
                self.assertEqual([pc for pc in p.trace if pc in trace], trace)
                break

    def test_rush_clocks_charge_pose_trails_and_last_tick(self):
        for stage, ticks, speed, flame in ((4, 20, 1024, "DashFlame"), (12, 40, 1088, "GrabFlame")):
            for blocked in (0, 1):
                q = deepcopy(self.start[stage])
                rows = {t: _row(p) for t, p in _rush(q, blocked)}
                self.assertEqual(rows[blocked]["spawn"], flame)
                self.assertEqual([t for t, r in rows.items() if r["signal"]], [blocked + ticks - 1])
                for age in range(1, ticks):
                    row = rows[blocked + age - 1]
                    self.assertEqual((row["timer"], row["ticks"]), (ticks - age, 3 - age % 3))
                    self.assertEqual((row["pose"], row["flags"]), (6, 2) if age % 6 < 3 else (7, 131))
                    self.assertFalse(row["random"] or row["terrain"])
                first = blocked + ticks
                start = rows[first - 1]
                self.assertEqual((start["x256"], start["right"], start["horizontal"]), (25600, True, speed))
                self.assertEqual((start["ticks"], start["pose"], start["flags"]), (15, 12, 132))
                self.assertEqual((start["random"], start["timer"]), (True, 16) if stage == 4 else (False, 0))
                self.assertFalse(start["terrain"])
                for t in range(first, max(rows) + 1):
                    row = rows[t]
                    terminal = stage == 4 and t == max(rows)
                    self.assertEqual((row["terrain"], row["recovery"]), (not terminal, 63 if terminal else 0))
                    steps = t - first + 1
                    self.assertEqual(row["x256"], 25600 + speed * (steps - int(terminal)))
                    self.assertEqual(row["spawn"], None if t % 4 else "Trail")
                    self.assertEqual(row["trail"], None if t % 4 else (78 + speed * (steps - 1) // 256, 265))
                if stage == 4:
                    self.assertEqual((max(rows), row["action"], row["substep"], row["timer"]),
                                     (35 + blocked, 4, 0, 0))

    def test_dash_table_draw_signed_motion_and_terrain(self):
        for draw, duration in enumerate((16, 24, 32, 40)):
            for x, vx in ((99, -1024), (100, 1024)):
                q = deepcopy(self.start[4])
                random = []
                for n, p in _rush(q, draw=draw, player_x=x):
                    if 0x08CB42 in p.trace:
                        random.append(n)
                    if n < 19:
                        continue
                    k = n - 19
                    self.assertEqual(_row(p)["horizontal"], vx)
                    self.assertEqual(p.word(BODY + 28), 0)
                    self.assertEqual(p.word(BODY + 32), 0xD058)
                    self.assertEqual(p.byte(BODY + 52), duration - k)
                    self.assertEqual(0x00D9AF in p.trace, 0 < k < duration)
                    self.assertEqual(0x04C502 in p.trace, 0 < k < duration)
                    self.assertEqual(p.word(BODY + 5), (100 + min(k, duration - 1) * (vx // 256)) & 65535)
                self.assertEqual((random, n, p.byte(BODY + 57)), ([-1, 19], 19 + duration, 63))

    def test_wall_consumes_motion_and_only_dash_ticks_the_animation(self):
        for stage, wait in ((4, 20), (12, 40)):
            p = deepcopy(self.start[stage])
            for n, p in _rush(p, player_x=99, wall=wait):
                pass
            self.assertEqual(n, wait)
            self.assertEqual(p.word(BODY + 2), 4)
            self.assertEqual((_row(p)["x256"], _row(p)["trail"]),
                             (25600 - (1024 if stage == 4 else 1088), (122, 265)))
            self.assertEqual((p.byte(BODY + 57), p.byte(BODY + 19), 0x08C673 in p.trace),
                             (63, 14, True) if stage == 4 else (0, 15, False))

    def test_real_contact_between_motion_and_next_grab_predicate(self):
        for x in (90, 91, 92, 108, 109, 110):
            p = deepcopy(self.start[12])
            for n, p in _rush(p, player_x=x, wall=41):
                if n == 39:
                    # Arm the player overlap only for the first moving scan.
                    p.put(0x09F8, 0xA153, 2)
                if n == 40:
                    self.assertEqual((p.byte(BODY + 58), p.byte(0x09FF), p.byte(0x0A62)), (1, 142, 1))
                    self.assertEqual((p.word(BODY + 2), p.byte(BODY + 38)), (0x040C, 2))
                    self.assertLess(p.trace.index(0x04C7A3), p.trace.index(0x08D963))
                    self.assertNotIn(0x08F625, p.trace)
            self.assertEqual(n, 41)
            self.assertEqual(_row(p)["x256"], 25600 + (2176 if x > 100 else -2176))
            caught = x <= 91 or x > 108
            self.assertLess(p.trace.index(0xD9AF), p.trace.index(0x08F625))
            self.assertEqual((0x04C7A3 in p.trace, 0x08C673 in p.trace), (not caught, caught))
            self.assertEqual((p.word(BODY + 2), p.byte(BODY + 38)), (0x060C, 255) if caught else (4, 2))
            self.assertEqual((p.byte(BODY + 58), p.byte(0x09FF)), (0, 142))


if __name__ == "__main__":
    unittest.main()
