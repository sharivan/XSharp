"""X1 action $1C. Keep stage approach and synthetic traversal independent.

The first replay stops before the access at $84:9FBF. The second seeds
a different player location and a fresh door dispatch, exercising only
the movement request, animation, terrain and camera on that input.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import M, Probe
from test_x1_bank81_effects import ITEM, foreground
from test_x1_bank82_successors import motion, select
from test_x1_bank83_riders import actor
from test_x1_boss_victory import _queue_reset
from test_x1_player_stagger import LIMITS, P, _check
from test_x1_spawn_delay import _initialize
from test_x1_stage_admission import _ready_step


def _inputs(p, image):
    for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)


def _player(p, t):
    p.put(P + 0x22, p.word(P + 5), 2)
    p.put(P + 0x24, p.word(P + 8), 2)
    select(p, P)
    p.run(0x818136, stop=(*LIMITS, 0x818167), limit=8000)
    _check((p.pc, p.s) == (0x818167, 0x1FF), f"Player exit at t{t}")
    return frozenset(p.trace)


def _terrain_and_camera(p, t):
    select(p, 0)
    p.run(0x80D274, stop=(0x80D28D, *LIMITS), limit=25000)
    _check((p.pc, p.s) == (0x80D28D, 0x1FF), f"Terrain or camera exit at t{t}")


def approach(image, before_contact=None):
    """Stage 01 CP2 through the second door hold. Player, item and camera passes only."""
    q = foreground(image, 1)
    for address, value in ((0x1F81, 2), (0x1F9A, 16), (0x1F11, 6), (0x1F12, 6),
                           (0xC0, 0x17), (0xB3, 15), (0xD2, 6)):
        q.put(address, value)
    for i in range(10):
        _ready_step(q, i)
    _inputs(q, image)
    seed = _initialize(q, 2)
    p = Probe(image, db=0x86)
    p._ram = seed._ram
    door = ITEM + 0x30
    _check((p.word(door + 10), p.word(door + 5), p.word(door + 8)) == (0x8007, 7416, 679),
           "CP2 did not admit door 07/80")
    rows, sites = [], {}
    for t in range(157):
        _queue_reset(p, t)
        p.put(0xA7, 0x100 if t >= 32 else 0, 2)
        select(p, 0)
        p.run(0x80E559)
        _player(p, t)
        before = p.word(P + 2)
        select(p, 0)
        if t == 104 and before_contact is not None:
            before_contact(p, door)
        p.run(0x80D25A, stop=(*LIMITS, 0x80D267), limit=18000)
        for pc in (0x81E715, 0x81E767, 0x81E77B, 0x81E78C):
            if pc in p.trace:
                sites.setdefault(pc, []).append(t)
        x, y, vx, up = motion(p, P)
        rows.append(dict(t=t, x=x, y=y, vx=vx, vy=-up, left=p.word(0x1E4D), before=before,
                         action=p.word(P + 2), door=p.word(door), gate=p.byte(P + 0x2F),
                         timer=p.byte(P + 19), cursor=p.word(P + 20), marker=p.byte(P + 15)))
        if p.pc == 0x849FBF:
            break
        _check((p.pc, p.s) == (0x80D267, 0x1FF), f"Item pass at t{t}")
        _terrain_and_camera(p, t)
    return rows, sites, p


def _request(image):
    event = placements.decode_directory(image, placements.DIRECTORIES["X1"])[1][2][64]
    p = foreground(image, 1)
    p.put(0x1F81, 2)
    p.run(0x80E60D)
    select(p, P)
    p.p &= ~M
    p.run(0x818208, stop=(0x818220,))
    select(p, 0)
    p.run(0x80DDF1, limit=15000)
    _inputs(p, image)
    # Supply the walking slot independently. The coordinates, slot, phase
    # and animation clock differ from those at the device boundary above.
    for i, v in ((0, 1), (1, 2), (2, 4), (3, 2), (0x11, 0x62), (0x1E, 64), (0x27, 16),
                 (0x2B, 4), (0x50, 255), (0x69, 64), (0x6F, 0x22)):
        p.put(P + i, v)
    for i, v in ((0x20, 0xA552), (0x31, 0xA597), (0x5F, 0xFA80), (5, 7404), (8, 687), (0x1A, 376)):
        p.put(P + i, v, 2)
    select(p, P)
    p.a = 2
    p.run(0x848F07)
    actor(p, ITEM, 7, event.x * 256, event.y * 256)
    p.put(ITEM + 11, event.parameter)
    select(p, ITEM)
    p.run(0x81E6B5)
    p.put(ITEM, 255)
    p.put(ITEM + 0x1C, 376, 2)
    for i in range(0x1F13, 0x1F19):
        p.put(i, 1)
    select(p, ITEM)
    p.run(0x81E78C, stop=LIMITS, limit=15000)
    _check(p.pc not in LIMITS and p.s == 0x1FF and 0x849FC9 in p.trace, "No traversal request")
    return p


def _step(p, t):
    _queue_reset(p, t)
    before, old_x, left = p.word(P + 2), motion(p, P)[0], p.word(0x1E4D)
    player = _player(p, t)
    after_player, timer = motion(p, P)[0], p.byte(P + 19)
    select(p, ITEM)
    p.run(0x81E6B5, stop=LIMITS, limit=8000)
    _check(p.pc not in LIMITS and p.s == 0x1FF, f"Door step at t{t}")
    advance = 0x81E7B3 in p.trace
    after_door = motion(p, P)[0]
    _terrain_and_camera(p, t)
    x, y, vx, up = motion(p, P)
    return dict(t=t, oldX=old_x, afterPlayer=after_player, afterDoor=after_door, x=x, y=y, vx=vx,
                vy=-up, oldLeft=left, left=p.word(0x1E4D), before=before, action=p.word(P + 2),
                timer=timer, door=p.word(ITEM), tick=0x818B48 in player, wait=0x818B43 in player,
                traverse=0x818B44 in player, advance=advance)


def traversal(image):
    p = _request(image)
    start, rows = deepcopy(p), []
    for t in range(1, 211):
        rows.append(_step(p, t))
        if not p.byte(ITEM):
            break
    return start, rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class DoorPlayer(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_walking_contact_includes_the_last_pixel_on_both_axes(self):
        def inspect(p, door):
            # Fork just before the item pass. Keep the incoming walking
            # pose and both fractions. Change only one integer coordinate.
            for offset, low, high in ((5, -19, 19), (8, -25, 27)):
                for delta in (low - 1, low, low + 1, high - 1, high, high + 1):
                    q = deepcopy(p)
                    q.put(P + offset, q.word(door + offset) + delta, 2)
                    q.run(0x80D25A, stop=(*LIMITS, 0x80D267), limit=18000)
                    self.assertEqual(q.pc, 0x80D267)
                    self.assertIn(0x81E70C, q.trace)
                    self.assertEqual(0x81E715 in q.trace, low <= delta <= high, (offset, delta))

        approach(self.image, before_contact=inspect)

    def test_cp2_walk_reaches_the_second_hold_and_stops_before_device_access(self):
        e = placements.decode_directory(self.image, placements.DIRECTORIES["X1"])[1][2][64]
        self.assertEqual((e.address, e.kind, e.selector, e.parameter, e.x, e.y),
                         (0x8587A3, 0, 7, 0x80, 7416, 679))
        rows, sites, p = approach(self.image)
        self.assertEqual((len(rows), p.pc, p.d), (157, 0x849FBF, 0x1658))
        self.assertEqual(sites, {0x81E715: [104], 0x81E767: list(range(105, 157)), 0x81E77B: [146]})
        self.assertEqual((rows[103]["x"], rows[104]["before"]), (1893616, 0x204))
        for r in rows[104:]:
            self.assertEqual((r["x"], r["y"], r["vx"], r["vy"], r["left"], r["door"]),
                             (1893992, 687 * 256, 376, 0, 7168, 0x4FF))
            self.assertEqual((r["gate"], r["cursor"], r["timer"], r["marker"]), (0, 0xA3B0, 2, 6))
        self.assertTrue(all(r["action"] == 0x218 for r in rows[104:156]))
        self.assertEqual((rows[156]["before"], rows[156]["action"]), (0x218, 0x204))

    def test_player_visit_ticks_without_moving_and_door_uses_old_camera(self):
        p, rows = traversal(self.image)
        self.assertEqual((p.word(P + 2), p.word(P + 20), p.byte(P + 19)), (0x21C, 0xA472, 4))
        self.assertEqual((p.word(0x1E4D), p.word(0x1E5E), p.word(0x1E60)), (7168, 7424, 7424))
        self.assertEqual(len(rows), 202)
        self.assertEqual([r["timer"] for r in rows[:4]], [3, 2, 1, 4])
        for r in rows:
            t = r["t"]
            self.assertEqual((r["traverse"], r["tick"], r["advance"]), (t <= 118,) * 3)
            self.assertEqual((r["afterPlayer"], r["afterDoor"]), (r["oldX"], r["x"]))
            self.assertEqual((r["x"], r["y"]), (7404 * 256 + 116 * min(t, 118), 687 * 256))
            self.assertEqual(r["vx"], 116 if t < 202 else 376)
        self.assertEqual([r["oldLeft"] for r in rows[115:119]], [7420, 7422, 7424, 7424])
        self.assertEqual([r["door"] for r in rows[116:119]], [0x6FF, 0x8FF, 0x8FF])
        self.assertEqual((rows[117]["action"], rows[-1]["action"], rows[-1]["door"]), (0x1E, 0, 0))

    def test_wait_byte_blocks_only_the_animation(self):
        start = _request(self.image)
        for gate in (0, 1, 8, 0x80, 0xFF):
            p = deepcopy(start)
            p.put(P + 0x2F, gate)
            r = _step(p, 1)
            self.assertEqual((r["wait"], r["tick"], r["timer"]), (bool(gate), not gate, 4 if gate else 3))
            self.assertEqual((r["afterPlayer"], r["x"]), (7404 * 256, 7404 * 256 + 116))


if __name__ == "__main__":
    unittest.main()
