"""X1 eight boss callers, gated pose clocks, terminal stage split and player handoff.

The live-player opening stops before the first external cartridge read.
The final-state controls supply an independent countdown, with no device
emulation between the two. A separate zero-HP trace runs across the interval.
Only CPU command selection is observed for the blocking audio interface.
"""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import select
from test_x1_bank83_weapons import visit as weapon_visit


B, P, W = 0x0E68, 0x0BA8, 0x1228
BOUNDARIES = (0x849FBF, 0x84A46D)
# Stage -> event, actor ID, first scan visit, JSL $849B43, JSL $84A66D, rematch stage and event.
# The visit number starts at one and counts only the admitted actor updates in this fixture.
CASES = {
    1: (66, 0x07, 416, 0x81C549, 0x81C9C4, 11, 52),
    2: (74, 0x0A, 532, 0x888744, 0x888CF3, 11, 23),
    3: (118, 0x14, 286, 0x83B32A, 0x83B908, 11, 7),
    4: (94, 0x0C, 210, 0x879316, 0x879639, 11, 82),
    5: (105, 0x52, 352, 0x87D9B7, 0x87DDE0, 10, 56),
    6: (94, 0x31, 430, 0x889DA5, 0x88A334, 11, 36),
    7: (81, 0x05, 304, 0x878C4E, 0x87907E, 9, 93),
    8: (91, 0x02, 201, 0x81B658, 0x81BB4D, 10, 25),
}

VICTORY_CALLS = {r[4] for r in CASES.values()}


def _require(value, message):
    if not value:
        raise ValueError(message)


def _queue_reset(p, age):
    for a in (0xA3, 0xA5, 0xA6, 0x1F25, *range(0xE8, 0xEE)):
        p.put(a, 0)
    p.put(0xB9C, age)


def _scan(p, age, *, stop=(), on_command=None, on_sound=None):
    """Admit only the first record through the ordinary or restricted walker."""
    restricted = bool(p.byte(0x1F15))
    entry, end = (0x80D51D, 0x80D538) if restricted else (0x80D500, 0x80D50F)
    select(p, 0)
    _queue_reset(p, age)
    hooks = {} if on_command is None else {0x8087A2: on_command}
    if on_sound is not None:
        hooks[0x8088A2] = on_sound
    p.run(entry, limit=40000, stop=(end, *BOUNDARIES, *stop), hooks=hooks)
    if p.pc == end:
        _require((p.d, p.db, p.s) == (B, 0x86, 0x1FF), "Unbalanced boss record")


def _room(image, stage):
    index, actor, _, _, _, refight, other = CASES[stage]
    directory = placements.decode_directory(image, placements.DIRECTORIES["X1"])
    event, rematch = directory[stage][2][index], directory[refight][2][other]
    for e in (event, rematch):
        _require((e.kind, e.selector) == ((2, 32) if stage == 5 else (3, actor)), "Unexpected boss source")
    p = foreground(image, stage)
    p.put(0xB95, layouts.pointer_rows(image, layouts.GAMES["X1"])[stage][3], 3)
    p.put(0xBCF, 16)
    p.put(0xC32, 1)
    p.put(0xBA6, 0x1234, 2)
    p.put(0xBAD, event.x - 56, 2)
    p.put(0xBB0, event.y, 2)
    if stage == 5:
        # The real room event creates the actor after the second X comparison.
        p.put(0x1E4D, 7008, 2)
        p.put(0x1E50, 47, 2)
        p.put(0x1D08, 1)
        p.put(0x1D0D, event.x, 2)
        p.put(0x1D10, event.y, 2)
        p.put(0x1D12, 0x20)
        for x in (event.x, event.x + 1):
            select(p, 0x1D08)
            p.put(0xBAD, x, 2)
            p.run(0x87FD4F)
        _require(p.byte(B) == 1 and p.byte(B + 10) == 0x52 and not p.byte(0x1D08), "Missed Eagle admission")
    else:
        p.put(0x1E4D, event.x - 128, 2)
        p.put(0x1E50, event.y - 16, 2)
        p.put(B, 1)
        p.put(B + 5, event.x, 2)
        p.put(B + 8, event.y, 2)
        p.put(B + 10, actor)
    return p


@lru_cache(maxsize=8)
def _opening(image, stage):
    """Run the original entrance through the last visit before the first weapon check."""
    p = _room(image, stage)
    time, site = CASES[stage][2:4]
    for age in range(1, time):
        _scan(p, age, stop=(0x849B43,))
        _require(p.pc in (0x80D50F, 0x80D538), f"Unexpected early stop {stage} at {age}, {p.pc:06X}")
    target = deepcopy(p)
    _scan(target, time, stop=(0x849B43,))
    _require(target.pc == 0x849B43 and target.trace[-1] == site and target.byte(B + 39) == 0xA0,
             f"Wrong first weapon check for stage {stage}")
    shape = target.word(B + 32)
    dx, dy = (v - 256 if v >= 128 else v for v in asm.read(image, 0x860000 | shape, 2))
    _require(not dx or not target.byte(B + 17) & 64, "Mirrored X offset requires a different aim")
    return p, target.word(B + 5) + dx, target.word(B + 8) + dy, shape


def receiver(image, stage, *, hp=1, dx=0, on_sound=None):
    """Launch an ordinary pellet at the measured descriptor center and run the full body action."""
    base, x, y, shape = _opening(image, stage)
    p = deepcopy(base)
    p.put(W, 1)
    p.put(W + 10, 0)
    p.put(W + 60, 0)
    p.put(0xBAD, x - 16 + dx, 2)
    p.put(0xBB0, y + 3, 2)
    p.put(0xBB9, 64)
    p.put(0xBCF, 16)
    p.put(0xBDD, 1)
    weapon_visit(p)
    _require((p.word(W + 5), p.word(W + 8), p.word(W + 32)) == (x + dx, y, 0xBE1D),
             f"Wrong pellet at stage {stage}")
    p.put(B + 39, hp)
    _scan(p, CASES[stage][2], on_sound=on_sound)
    _require(CASES[stage][3] in p.trace and p.word(B + 32) == shape and p.pc == 0x80D50F,
             f"Boss did not take the expected action at stage {stage}")
    return p


def _snapshot(p, t):
    queue = p.byte(B + 18)
    base = 0x0960 + (queue // 2) * 64
    pointer = [(a, v) for a, v in p.writes if a & 65535 in (base, base + 1)]
    if pointer:
        _require(pointer == [(0x860000 | base, B & 255), (0x860000 | (base + 1), B >> 8)]
                 and p.byte(0xE8 + queue // 2) == 1, "Unexpected display queue")
    return dict(t=t, active=p.byte(B), phase=p.byte(B + 3), wait=p.byte(0x7FE000), group=p.byte(B + 22),
                frame=p.byte(B + 23), cursor=p.word(B + 20), clock=p.byte(B + 19), marker=p.byte(B + 15),
                queue=base if pointer else 0, advance=p.trace.count(0x848EEA), player=p.byte(0xBAA),
                saved=p.byte(0xC12), second=p.byte(0xC16), lock=p.byte(0x1F0C), hold=p.byte(0xBD8),
                pc=p.pc, caller=next((pc for pc in p.trace if pc in VICTORY_CALLS), 0))


def defeat_timeline(image, stage, *, action=6):
    """t=0 is the impact visit. t=61 is a partial visit through $84:9FBB."""
    p = receiver(image, stage)
    rows = [_snapshot(p, 0)]
    p.put(0xBAA, action)
    for t in range(1, 62):
        _scan(p, CASES[stage][2] + t)
        row = _snapshot(p, t)
        _require(row["caller"] == CASES[stage][4] and row["pc"] == (
            0x849FBF if t == 61 else 0x80D50F if t == 1 else 0x80D538), f"Unexpected defeat path {stage}/{t}")
        rows.append(row)
    return rows


def finish(image, stage, *, hp=16, rematch=False, record=0x83, request=0, step=22, timer=1, hold=0):
    """Independent terminal dispatch. Use a real post-impact slot and supply the late shared state."""
    p = receiver(image, stage)
    p.put(B, 0xFF)
    p.put(B + 3, step)
    p.put(0x7FE000, timer)
    p.put(0x7FE001, 1)
    for a in range(0x1F13, 0x1F19):
        p.put(a, hold)
    for a in (0x1F1A, 0x1F31, 0x1F3B, 0x1F49):
        p.put(a, 1)
    p.put(0xBCF, hp)
    p.put(0xBAA, 6)
    p.put(0x1F86 + 2 * stage, record)
    p.put(0x1F23, request)
    p.put(0x1F26, 1)
    p.put(0x1FA0, 0)
    p.put(0x1E5E, 0x1234, 2)
    p.put(0x1E60, 0x2345, 2)
    p.put(0xC0, 0xFFFF, 2)
    if rematch:
        p.put(0x1F7A, CASES[stage][5])
    for slot in range(0x1928, 0x1D08, 32):
        p.put(slot, 1)
    commands = []
    _scan(p, CASES[stage][2] + 504, on_command=lambda q: commands.append(q.a & 255))
    _require(CASES[stage][4] in p.trace and p.pc in (0x80D50F, 0x80D538), "Incomplete terminal dispatch")
    return p, commands


def player_trace(p, *, grounded=True, screen_x=96, screen_y=96, landing=None, limit=550):
    """Count player visits only. Visit zero is the first positive $1F23 check.

    Coordinates are camera-relative subpixels, with positive velocity down and right.
    The landing argument is a supplied first floor bit. No collision pass, NMI or
    blocking transfer time is inserted between player actions.
    """
    select(p, P)
    for off, value in ((1, 2), (2, 6), (3, 0), (4, 0), (7, 0), (0x6F, 0x22), (0x50, 255), (0x27, 16),
                       (0x11, 0x22), (0x1E, 64), (0x2F, 8)):
        p.put(P + off, value)
    cx, cy = p.word(0x1E4D), p.word(0x1E50)
    for off, value in ((0x20, 0xA552), (0x31, 0xA597), (5, cx + screen_x), (8, cy + screen_y),
                       (0x5C, 376), (0x5F, 0xFA80), (26, 0), (28, 0)):
        p.put(P + off, value, 2)
    rows = []

    def signed(value):
        return (value + 32768) % 65536 - 32768

    for age in range(limit):
        p.put(P + 43, 4 if grounded or (landing is not None and age >= landing) else 0)
        controls = []
        p.run(0x818258, hooks={0x8087A2: lambda q: controls.append(q.a & 255)}, limit=5000)
        rows.append(dict(age=age, action=p.byte(P + 2), phase=p.byte(P + 3), timer=p.word(P + 0x8B),
                         request=p.byte(0x1F23), controls=controls, cursor=p.word(P + 20),
                         x=256 * signed(p.word(P + 5) - cx) + p.byte(P + 4),
                         y=256 * signed(p.word(P + 8) - cy) + p.byte(P + 7),
                         vx=signed(p.word(P + 26)), vy=-signed(p.word(P + 28)), pc=p.pc))
        if p.byte(0x1F23) & 128:
            break
    return rows


# group, first frame byte, cursor, clock, marker, queue base
POSES = {
    1: (0x76, 0x80, 0xD589, 6, 0, 0x9E0),
    2: (0x23, 0x80, 0xB62D, 4, 0, 0x9E0),
    3: (0x62, 0x9F, 0xCE0E, 16, 128, 0x9E0),
    4: (0x06, 0xAF, 0xA76A, 5, 0, 0xA20),
    5: (0x89, 0x98, 0xDBB4, 16, 128, 0x9A0),
    6: (0x91, 0x83, 0xDFDF, 2, 0, 0x9E0),
    7: (0x75, 0x9B, 0xD3D2, 3, 15, 0x9A0),
    8: (0x67, 0x8B, 0xD058, 16, 0, 0x9E0),
}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the X1 USA image")
class BossVictory(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.rows = {stage: defeat_timeline(cls.image, stage) for stage in CASES}

    @classmethod
    def tearDownClass(cls):
        _opening.cache_clear()

    def test_first_normal_pellet_and_nonlethal_or_displaced_control(self):
        for stage, damage in enumerate((12, 6, 11, 8, 7, 10, 13, 9), 1):
            with self.subTest(stage=stage):
                for hp, dx, result, shot, action in ((1, 0, 128, 6, 6), (24, 0, 151, 8, 4), (1, 128, 1, 2, 4)):
                    p = receiver(self.image, stage, hp=hp, dx=dx)
                    self.assertEqual(p.byte(B + 39), result | (128 if stage == 1 else 0))
                    self.assertEqual((p.byte(B + 40), p.byte(W + 1), p.byte(B + 1)), (damage, shot, action))
                    self.assertEqual((0x849E10 in p.trace, p.byte(0xBCF)), (dx == 0, 16))
                    self.assertNotIn(0x84A66D, p.trace)
                    if not dx:
                        self.assertEqual((p.word(0x1F1E), p.byte(0x1F1D)), (W, 0))
                    if action == 6:
                        self.assertEqual((p.word(B + 2), p.byte(0x1F42)), (0, int(stage == 5)))
                        self.assertEqual((p.byte(0x1F0C), p.byte(0xBD8)), (int(stage not in (2, 6)),) * 2)
                        self.assertEqual((0x848000 in p.trace, p.word(0xA5)),
                                         (stage == 4, 144 if stage == 4 else 0))

    def test_lethal_hit_command_survives_sixty_visits_before_the_burst(self):
        # The first scatter is gated by the running $0B9C counter.
        # The command at $84:A77F precedes that gate for all eight.
        for stage, first in enumerate((64, 64, 62, 62, 64, 62, 64, 63), 1):
            with self.subTest(stage=stage):
                sounds = []
                def sound(cpu):
                    sounds.append((t, cpu.trace[-1], cpu.a & 255))

                t = 0
                p = receiver(self.image, stage, on_sound=sound)
                self.assertEqual((sounds[-1][0], sounds[-1][2]), (0, 0x13))
                sounds.clear()
                for t in range(1, first + 1):
                    # Bypass the external player transfer at $84:9FBF on
                    # release, as in the full zero-HP Penguin trace below.
                    if t == 61:
                        p.put(0xBCF, 0x80)
                    _scan(p, CASES[stage][2] + t, on_sound=sound)
                    self.assertEqual(0x84AA63 in p.trace, t >= 61)
                    self.assertEqual(0x84A4DA in p.trace, t == first)
                    self.assertEqual(any(p.byte(a) and p.byte(a + 10) == 9
                                         for a in range(0x1928, 0x1D08, 32)), t == first)
                self.assertEqual(sounds[0], (61, 0x84A77F, 0x21))
                self.assertEqual(len(sounds), 2)
                self.assertEqual(sounds[1][:2], (first, 0x84A4DA))

    def test_impact_pose_and_first_real_queue_insert(self):
        for stage, rows in self.rows.items():
            with self.subTest(stage=stage):
                first = rows[0]
                self.assertEqual(tuple(first[k] for k in ("group", "frame", "cursor", "clock", "marker")),
                                 POSES[stage][:5])
                self.assertEqual(next(r["t"] for r in rows if r["queue"]), int(stage == 4))
                self.assertEqual(first["active"], 1)
                self.assertEqual([r["queue"] for r in rows[1:61]], [POSES[stage][5]] * 60)
                self.assertEqual([r["wait"] for r in rows[1:]], list(range(60, -1, -1)))

    def test_first_positive_visit_then_sign_restricted_enemy_and_partial_restore(self):
        for stage, rows in self.rows.items():
            with self.subTest(stage=stage):
                self.assertEqual([r["pc"] for r in rows], [0x80D50F] * 2 + [0x80D538] * 59 + [0x849FBF])
                self.assertEqual([r["active"] for r in rows[1:]], [255] * 61)
                self.assertEqual([r["phase"] for r in rows[1:]], [2] * 61)
                self.assertEqual([(r["player"], r["saved"], r["second"]) for r in rows[1:]],
                                 [(24, 6, 6)] * 60 + [(6, 6, 0)])

    def test_two_bosses_keep_advancing_the_pose_during_the_hold(self):
        for stage, rows in self.rows.items():
            with self.subTest(stage=stage):
                self.assertEqual(sum(r["advance"] for r in rows[1:]), 60 if stage in (2, 6) else 0)
                changes = [(r["t"], r["cursor"]) for r, prev in zip(rows[1:], rows)
                           if r["cursor"] != prev["cursor"]]
                expected = {2: [(4, 0xB630), (8, 0xB633)],
                            6: [(2 * i, 0xDFDF + 3 * i) for i in range(1, 9)]}
                self.assertEqual(changes, expected.get(stage, []))
                if stage in (2, 6):
                    self.assertEqual((rows[60]["frame"], rows[60]["marker"], rows[60]["clock"]),
                                     (0x85, 0x80, 75 if stage == 2 else 83))

    def test_shared_visibility_cutoff_is_separate_from_pose_advancement(self):
        for stage in CASES:
            for step, hold in ((18, 0), (18, 1), (20, 0), (22, 0)):
                with self.subTest(stage=stage, step=step, hold=hold):
                    p, controls = finish(self.image, stage, step=step, hold=hold, timer=3)
                    row = _snapshot(p, 0)
                    self.assertEqual((controls, row["phase"], row["queue"]),
                                     ([], step, POSES[stage][5] if step < 20 else 0))
                    advance = stage == 6 or (stage == 2 and step < 20) or (stage in (1, 3, 7) and not hold)
                    self.assertEqual(row["advance"], int(advance))

    def test_clear_precedes_health_and_only_survivors_receive_departure(self):
        for stage in CASES:
            for hp in (0, 0x80, 16, 0x81):
                with self.subTest(stage=stage, hp=hp):
                    p, commands = finish(self.image, stage, hp=hp)
                    live = int(bool(hp & 127))
                    self.assertEqual((commands, p.byte(B), p.byte(0x1F86 + 2 * stage)), ([], 0, 0xC3))
                    self.assertLess(p.trace.index(0x84AA15), p.trace.index(0x84AA18))
                    self.assertEqual((p.byte(0x1F23), p.byte(0x1F10), p.byte(0x1F1A)), (live, 0, 1))
                    self.assertEqual(tuple(p.byte(a) for a in (0x1F49, 0x1F31, 0x1F3B)), (1 - live,) * 3)
                    self.assertEqual((p.word(0x1E5E), p.word(0x1E60)),
                                     (p.word(0x1E4D),) * 2 if live else (0x1234, 0x2345))
                    self.assertIn(0x828398, p.trace)
                    self.assertNotIn(0x8280B4, p.trace)

    def test_all_rematch_commands_and_distinct_releases(self):
        for stage in CASES:
            with self.subTest(stage=stage):
                p, commands = finish(self.image, stage, rematch=True)
                self.assertEqual(commands, [{7: 26, 5: 27, 8: 27}.get(stage, 28)])
                self.assertEqual((p.byte(B), p.byte(0x1F86 + 2 * stage), p.byte(0x1F23),
                                  p.byte(0x1F10), p.byte(0x1F1A)), (0, 0x83, 0, 4, 0))
                self.assertEqual(tuple(p.byte(a) for a in (0x1F49, 0x1F31, 0x1F3B, 0x1F0C, 0xBD8)), (0,) * 5)
                self.assertEqual((p.word(0x1E5E), p.word(0x1E60), p.byte(0x1F81)),
                                 (0xD00, 0x1200, 2) if stage == 5 else (0x1234, 0x2345, 0))
                self.assertEqual(p.word(0xC0), 0x17 if stage == 2 else 0xFFFF)
                writes = [(a & 65535, v) for a, v in p.writes if a & 65535 in (0x2130, 0x2131)]
                self.assertEqual(writes, [(0x2131, 0), (0x2130, 0)] if stage == 2 else [])
                self.assertIn(0x849FFE, p.trace)
                self.assertIn(0x828398, p.trace)

    def test_positive_gate_requests_without_executing_the_action(self):
        for stage in CASES:
            with self.subTest(stage=stage):
                p, _ = finish(self.image, stage)
                rows = player_trace(p, limit=3)
                self.assertEqual([(r["pc"], r["action"], r["phase"], r["x"], r["vx"]) for r in rows],
                                 [(0x8196E4, 26, 0, 24576, 0), (0x818C24, 26, 4, 24576, 376),
                                  (0x818C8A, 26, 4, 24952, 376)])
        for before in (0x7E, 0x7F, 0xFF):
            p, _ = finish(self.image, 8, request=before)
            select(p, P)
            p.run(0x818258, stop=(0x81826C,))
            self.assertEqual((p.byte(0x1F23), p.pc), ((before + 1) & 255, 0x8196E4 if before == 126 else 0x81826C))

    def test_walk_tolerance_pose_rise_and_signed_departure(self):
        for x, centered, at in ((96, 32848, 24), (128, 32768, 2), (160, 33064, 23)):
            with self.subTest(x=x):
                p, _ = finish(self.image, 8)
                rows = player_trace(p, screen_x=x)
                changes = [(r["age"] - at, r["phase"]) for i, r in enumerate(rows)
                           if i >= at and rows[i - 1]["phase"] != r["phase"]]
                self.assertEqual(changes, [(0, 6), (1, 8), (361, 10), (419, 12), (427, 14), (443, 0)])
                self.assertEqual((rows[at]["x"], rows[at]["timer"], rows[at + 1]["timer"]), (centered, 360, 360))
                self.assertEqual([r["age"] for r in rows if r["controls"] == [33]], [at + 1])
                self.assertEqual((rows[-1]["action"], rows[-1]["request"], rows[-1]["vy"]), (24, 255, -2726))
                self.assertEqual((rows[-1]["x"], rows[-1]["y"]), (centered, -19040))

    def test_airborne_request_precedes_gravity_and_landing_restarts_initialization(self):
        p, _ = finish(self.image, 8)
        rows = player_trace(p, grounded=False, landing=4, limit=7)
        self.assertEqual([r["phase"] for r in rows], [0, 2, 2, 2, 0, 4, 4])
        self.assertEqual([r["y"] for r in rows], [24576, 24576, 24640, 24768, 24768, 24768, 24768])
        self.assertEqual([r["vy"] for r in rows], [0, 0, 64, 128, 128, 128, 128])
        self.assertEqual([r["x"] for r in rows], [24576] * 6 + [24952])

    def test_penguin_zero_hp_reaches_stage_clear_without_an_injected_terminal_step(self):
        p = receiver(self.image, 8)
        p.put(0xBCF, 0x80)
        for slot in range(0x1928, 0x1D08, 32):
            p.put(slot, 1)
        visible, smoke, scatter = [], [], []
        for t in range(1, 505):
            _scan(p, CASES[8][2] + t)
            self.assertIn(p.pc, (0x80D50F, 0x80D538))
            if 0x8280B4 in p.trace:
                visible.append(t)
            if 0x84AA85 in p.trace:
                smoke.append(t)
            if 0x84AA63 in p.trace:
                scatter.append(t)
            self.assertEqual((p.byte(0x1F96), p.byte(0x1F23)), (64 if t == 504 else 0, 0))
        self.assertEqual(visible, list(range(1, 374)))
        self.assertEqual(smoke, list(range(61, 193)) + list(range(194, 253, 2)))
        self.assertEqual(scatter, list(range(61, 375)))
        self.assertEqual((p.byte(B), p.byte(0x1F49)), (0, 1))

    def test_kuwanger_interrupted_grab_skips_dash_pose_on_both_grab_outcomes(self):
        p = receiver(self.image, 7, hp=24)
        for right in (False, True):
            for distance in (31, 32):
                q = deepcopy(p)
                select(q, B)
                for off, value in ((2, 8), (3, 4), (17, int(right) * 64), (0x35, 0), (0x36, 1),
                                   (0x3C, 0), (0x3E, 6)):
                    q.put(B + off, value)
                q.put(0xC32, 0)
                q.put(0x1F0C, 0)
                q.put(0xBD3, 4)
                q.put(0xBAD, q.word(B + 5) + (distance if right else -distance), 2)
                before = q.word(B + 20)
                q.run(0x879041)
                self.assertIn(0x879113, q.trace)
                self.assertNotIn(0x848F07, q.trace)
                self.assertEqual((q.byte(B + 2), q.byte(B + 3), q.byte(B + 0x36)),
                                 (6, 0, 0) if distance == 31 else (0, 0, 1))
                self.assertEqual((q.word(B + 20), q.word(0)), (before, 32))

    def test_kuwanger_interruption_before_defeat_uses_all_five_saved_actions(self):
        p = receiver(self.image, 7, hp=24)
        for action in range(0, 10, 2):
            for horn in (0, 1):
                for step in (2, 4, 6):
                    q = deepcopy(p)
                    select(q, B)
                    for off, value in ((2, 8), (3, step), (0x35, horn), (0x3E, action)):
                        q.put(B + off, value)
                    before = q.word(B + 20)
                    q.run(0x879041)
                    self.assertEqual(q.trace[2], (0x879050, 0x879059, 0x87906A, 0x879077, 0x879050)[action // 2])
                    restart = (action == 2 and not horn and step != 4) or (action == 4 and step < 4)
                    self.assertEqual((q.byte(B + 2), q.byte(B + 3)), (action if restart else 0, 0))
                    self.assertEqual(q.word(B + 20), before if restart or action == 6 else (0xD45B if horn else 0xD3A1))


if __name__ == "__main__":
    unittest.main()
