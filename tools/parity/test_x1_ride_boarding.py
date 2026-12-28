"""X1 stage 08 CP1. Falling, walking and boarding the vacant vehicle.

Replay selected CPU passes in their relative order. The stage, checkpoint,
initial foreground and ordinary phase-zero slot are supplied, as in the
spawn study. No frames, object art, device results or playback are needed.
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
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import motion, select
from test_x1_bank83_riders import ACTOR, VEHICLE as V
from test_x1_boss_victory import _queue_reset
from test_x1_player_stagger import LIMITS, P, _check
from test_x1_spawn_delay import _initialize


def _start(image):
    q = foreground(image, 8)
    q.run(0x80DB70, limit=5000)
    q.run(0x80DB87, limit=30000)
    for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
        q.put(0x7EFFC0 + i, mask)
    seed = _initialize(q, 1)
    p = Probe(image, db=0x86)
    p._ram = seed._ram
    _check((p.word(P + 5), p.word(P + 8), p.byte(P + 0x64)) == (4608, 256, 8), "Unexpected CP1")
    return p


def _begin(p, t, raw):
    _queue_reset(p, t)
    p.put(0xA7, raw, 2)
    select(p, 0)
    p.run(0x80E559)
    # The ordinary outer wrapper samples these before its call at $80:D229.
    p.put(P + 0x22, p.word(P + 5), 2)
    p.put(P + 0x24, p.word(P + 8), 2)
    p.run(0x80D21F, stop=(*LIMITS, 0x80D22C), limit=12000)
    _check((p.pc, p.s) == (0x80D22C, 0x1FF), f"Vehicle exit on t{t}")
    return frozenset(p.trace)


def _player(p, t):
    select(p, P)
    p.run(0x818136, stop=(0x818167, *LIMITS), limit=8000)
    _check((p.pc, p.s) == (0x818167, 0x1FF), f"Player exit on t{t}")
    return frozenset(p.trace)


def _world(p, t):
    select(p, 0)
    p.put(P + 0x2C, 0)  # STZ $0BD4 at $80:D230. The three projectile and item passes are absent.
    p.run(0x80D267, stop=(0x80D2AD, *LIMITS), limit=24000)
    _check((p.pc, p.s) == (0x80D2AD, 0x1FF), f"Actor or camera exit on t{t}")
    world = frozenset(p.trace)
    select(p, 0)
    p.run(0x80DC4C, stop=LIMITS, limit=9000)
    _check(p.pc not in LIMITS and p.s == 0x1FF, f"Event scan on t{t}")
    return world


def _row(p, t):
    x, y, vx, up = motion(p, P)
    return dict(t=t, x=x, y=y, vx=vx, vy=-up, left=p.word(0x1E4D), top=p.word(0x1E50),
                vehicleX=p.word(V + 5), vehicleY=p.word(V + 8), vehicleStep=p.word(V + 2),
                status=p.byte(V + 10), vehicleBox=p.word(V + 32), vehicleMarker=p.byte(V + 15),
                playerBox=p.word(P + 32), action=p.word(P + 2), group=p.byte(P + 22),
                selector=p.byte(P + 0x7B), pose=p.byte(P + 23), marker=p.byte(P + 15),
                timer=p.byte(P + 19), cursor=p.word(P + 20))


def boarding_trace(image, *, save=()):
    """Return per-visit samples, selected execution sites and optional pre-visit forks."""
    p = _start(image)
    rows, sites, forks = [], {}, {}
    for t in range(166):
        if t in save:
            forks[t] = deepcopy(p)
        raw = 0x0200 if 94 <= t < 120 else 0x8800 if t == 165 else 0
        vehicle = _begin(p, t, raw)
        player = _player(p, t)
        world = _world(p, t)
        for pc in (0x838000, 0x838134, 0x838157, 0x83817B, 0x838181, 0x8384E5, 0x838198,
                   0x838605, 0x8386ED, 0x838747, 0x8381A6, 0x818E75, 0x818E7B, 0x818E81,
                   0x83C61F, 0x8384FA, 0x83C5AB):
            if pc in vehicle or pc in player or pc in world:
                sites.setdefault(pc, []).append(t)
        if t == 67:
            _check((p.word(ACTOR + 10), p.word(ACTOR + 5), p.word(ACTOR + 8)) ==
                   (0x012F, 4608, 928), "Wrong armor placement")
        rows.append(_row(p, t))
    return rows, sites, forks, p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class RideBoarding(unittest.TestCase):
    def test_placement_boarding_and_egress(self):
        self.image = asm.load_game("X1")
        self.rows, self.sites, self.forks, self.last = boarding_trace(self.image, save=(68, 120, 121, 122))
        for check in (self._actual_placement_creates_the_vehicle_before_the_walking_route,
                      self._neutral_placement_compares_only_integer_words,
                      self._repeated_selector_restarts_setup_before_the_same_player_pass,
                      self._integer_edge_and_gear_controls,
                      self._selector_and_entry_latch_are_separate_inputs,
                      self._exit_chord_queues_a_distinct_next_visit):
            with self.subTest(check=check.__name__):
                check()

    def _neutral_placement_compares_only_integer_words(self):
        # Isolate the first soldier visit. The fixed record starts empty
        # while an earlier owner left fractions in the enemy record.
        for x, body, facing in ((4607, 4640, 0), (4608, 4577, 64), (4609, 4577, 64)):
            p = deepcopy(self.forks[68])
            self.assertEqual((p.byte(ACTOR), p.word(ACTOR + 10), p.byte(V)), (1, 0x012F, 0))
            p.put(ACTOR + 4, 0xE4)
            p.put(ACTOR + 7, 0x36)
            p.put(P + 4, x * 256, 3)
            select(p, ACTOR)
            p.run(0x83C5C7, stop=(0x828387,), limit=200)
            self.assertEqual((p.pc, p.byte(V), p.byte(V + 0x33)), (0x828387, 1, facing))
            self.assertEqual((p.word(V + 5), p.word(V + 8), p.byte(V + 4), p.byte(V + 7)), (body, 912, 0, 0))
            self.assertEqual((p.byte(ACTOR + 4), p.byte(ACTOR + 7), p.word(ACTOR + 0x20)), (0xE4, 0x36, 0xCF31))

    def _actual_placement_creates_the_vehicle_before_the_walking_route(self):
        e = placements.decode_directory(self.image, placements.DIRECTORIES["X1"])[8][2][61]
        self.assertEqual((e.address, e.kind, e.selector, e.parameter, e.x, e.y),
                         (0x859BF5, 3, 0x2F, 1, 4608, 928))
        self.assertEqual(self.sites[0x83C61F], [68])
        self.assertEqual(self.sites[0x838000][0], 69)
        self.assertEqual(self.sites[0x838134][0], 70)
        a = self.rows
        self.assertEqual((a[67]["top"], a[68]["vehicleX"], a[68]["vehicleY"]), (664, 4577, 912))
        self.assertEqual((a[70]["vehicleY"], a[70]["vehicleBox"]), (902, 0xBB4C))
        self.assertEqual((a[84]["action"], a[84]["y"], a[93]["action"]), (0x222, 927 * 256, 0))
        self.assertEqual((a[118]["x"], a[119]["x"], a[119]["y"]), (1171480, 1171104, 235008))
        self.assertIn(119, self.sites[0x838157])
        self.assertEqual(self.sites[0x83817B], [120])
        self.assertEqual(self.sites[0x838605], [120])
        self.assertEqual((a[119]["playerBox"], a[120]["playerBox"], a[120]["vehicleBox"]),
                         (0xA552, 0xBB56, 0xBB42))
        # Only the integer player coordinates are replaced. Preserve the
        # fraction and incoming velocity even though the player stops moving.
        for r in a[120:]:
            self.assertEqual((r["x"], r["y"], r["vx"], r["vy"]),
                             (4577 * 256 + 160, 902 * 256, -376, 0))

    def _repeated_selector_restarts_setup_before_the_same_player_pass(self):
        self.assertEqual(self.sites[0x838181], [120])
        self.assertEqual(self.sites[0x8384E5], [121])
        self.assertEqual(self.sites[0x838198], [162])
        self.assertEqual(self.sites[0x8386ED], [120, 121, 162])
        self.assertEqual(self.sites[0x818E7B], self.sites[0x8386ED])
        self.assertEqual(self.sites[0x818E75], list(range(120, 166)))
        self.assertEqual(self.sites[0x818E81], self.sites[0x818E75])
        self.assertEqual([r["timer"] for r in self.rows[120:129]], [7, 7, 6, 5, 4, 3, 2, 1, 8])
        for t, cursor, pose in ((120, 0xD1DD, 144), (121, 0xD1DD, 144), (128, 0xD1E0, 145),
                                (136, 0xD1E3, 146), (144, 0xD1E6, 128), (152, 0xD1E9, 138),
                                (160, 0xD1EC, 138), (161, 0xD1EC, 138), (162, 0xD167, 128)):
            r = self.rows[t]
            self.assertEqual((r["action"], r["group"], r["selector"], r["cursor"], r["pose"]),
                             (0x012C, 0x6A, 9 if t < 162 else 0, cursor, pose))
            self.assertEqual(r["marker"], 0 if t < 160 else 128)
        self.assertEqual(self.sites[0x8384FA], [161])
        self.assertEqual([r["vehicleStep"] for r in self.rows[160:163]], [0x114, 2, 0x102])

    def _integer_edge_and_gear_controls(self):
        # These are forks at the last pre-admission sample, not the walking route.
        for gear in (0, 1):
            for x, y in ((4575, 923), (4576, 923), (4575, 924)):
                p = deepcopy(self.forks[120])
                p.put(0x1F99, gear)
                p.put(P + 5, x, 2)
                p.put(P + 8, y, 2)
                sites = _begin(p, 120, 0)
                admitted = (x, y) == (4575, 923)
                self.assertEqual(0x838605 in sites, admitted)
                self.assertEqual(p.word(P + 2), 0x2C if admitted else 0x204)
                if admitted:
                    _player(p, 120)
                    self.assertEqual((p.byte(P + 22), p.byte(P + 19), p.word(P + 20)),
                                     (0x6A + gear, 7, 0xD1DD))

    def _selector_and_entry_latch_are_separate_inputs(self):
        p = deepcopy(self.forks[122])
        _begin(p, 122, 0)
        p.put(P + 0x7B, 0)  # Synthetic selector change without clearing step.
        self.assertNotIn(0x818E7B, _player(p, 122))
        self.assertEqual((p.word(P + 20), p.byte(P + 19)), (0xD1DD, 6))

    def _exit_chord_queues_a_distinct_next_visit(self):
        self.assertEqual(self.sites[0x8381A6], [165])
        self.assertEqual((self.rows[165]["vehicleStep"], self.rows[165]["action"]), (0x16, 0x12C))
        p = deepcopy(self.last)
        self.assertIn(0x838673, _begin(p, 166, 0))
        self.assertEqual((p.word(P + 2), p.word(P + 32), p.byte(P + 0x64)), (6, 0xA552, 0))
        select(p, P)
        p.run(0x818136, stop=(0x818167, *LIMITS), limit=6000)
        self.assertEqual(p.pc, 0x818526)
        self.assertIn(0x818481, p.trace)
        self.assertEqual((p.word(P + 2), p.word(P + 28)), (8, 1363))


if __name__ == "__main__":
    unittest.main()
