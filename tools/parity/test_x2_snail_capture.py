"""B73. Crystal Snail, the actor-16 player, CPU display records and two releases."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank07_snail_contact import BODY, SHELL, body_turn, ready
from test_x2_bank07_snail_entry import _RoomLoader, room
from test_x2_crab_rematch import drain
from test_x2_slidame_contact import Watch, fork

PLAYER = 0x09D8
TRAPS = tuple(range(SHELL, SHELL+192, 64))
FIRST = TRAPS[0]


def point(p, s):
    return p.word(s+5), p.word(s+8)


def start(image, x=5398, y=687, boss_x=5558, right=True):
    """Stage six exposed-idle fixture. Keep a 160-pixel separation in the two base cases."""
    p = ready(image)
    p.put(0x1FAD, 6)
    p.put(0x09D6, 1, 2)
    p.put(0x1FD1, 16)
    p.put(BODY+5, boss_x, 2)
    p.put(BODY+56, 24)
    for addr in (0x1E66, 0x1E68, 0x1E7A):
        p.put(addr, 5376, 2)
    for addr in (0x1E6A, 0x1E6C, 0x1E7C):
        p.put(addr, 512, 2)
    p.put(0x7F8230, 72)
    p.put(0x7F8330, 42)
    p.d = PLAYER
    p.p |= M | X
    p.run(0x089573, limit=7000)
    p.put(PLAYER+100, 0)
    p.put(PLAYER+105, 64 if right else 0)
    for off, value in ((0, 0x0201), (2, 0), (5, x), (8, y), (92, 0x0178)):
        p.put(PLAYER+off, value, 2)
    p.d = 0
    p.run(0x0082A7, stop={0x0082B4})
    return p


def visit(p, t, raw=0):
    """Default mapper, then player, projectiles, boss, foreground, camera and small objects."""
    p.d = 0
    p.p |= M | X
    p.put(0xA8, raw, 2)
    p.run(0x00E52E)
    drain(p)
    for a in (0xE8, 0xEB, 0xEC, 0xED):
        p.put(a, 0)
    p.put(0x09CC, (t-1) & 255)
    p.run(0x00CE73, limit=35000)


def pack(p):
    """Independent CPU submission pass up to the first coprocessor request.

    Mirror just the record count at $6620 for the next CPU read. The probe's
    ordinary port writes are observable but not implicitly read back.
    """
    q = fork(p)
    q.d = 0
    q.p |= M | X
    slots, offsets = [], []

    def sample(pc):
        if pc == 0x00D42A:
            q.put(0x6620, len(slots))
            slots.append(q.x)
        if pc == 0x00D491:
            offsets.append((q.x, q.y))

    q.trace = Watch(sample)
    q.run(0x00D25A, stop={0x00D29D}, limit=9000)
    if offsets != [(s, i*16) for i, s in enumerate(slots)]:
        raise AssertionError("Record packing did not follow submission order")
    header = {addr & 65535: v for addr, v in q.writes if 0x6220 <= (addr & 65535) < 0x6620}
    records = {}
    for i, s in enumerate(slots):
        a = 0x6220 + 16*i
        records[s] = (header[a] | (header[a+1] << 8), header[a+2] | (header[a+3] << 8),
                      header[a+4], header[a+5], header[a+6], q.byte(s+22), q.byte(s+23) & 127)
    return slots, records


def after(p, first, last):
    q = fork(p)
    for t in range(first, last+1):
        visit(q, t)
    return q


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SnailCaptureTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.initial = start(cls.image)
        cls.before_jump = after(cls.initial, 0, 21)
        cls.hold = after(cls.before_jump, 22, 41)

    def test_independent_room_loader_publishes_the_trap_pair(self):
        p = room(self.image, 6)
        body_turn(p, 0)
        task = _RoomLoader(p, lambda t: body_turn(p, t))
        self.assertEqual((len(task.polls), p.byte(0x7F8230), p.byte(0x7F8330)), (15, 72, 42))

    def test_turning_away_from_the_wall_consumes_a_blocked_dash_edge(self):
        for right, x in ((False, 5398), (True, 5609)):
            p = start(self.image, x=x, right=right)
            p.put(BODY, 0, 2)
            for t in range(16):
                visit(p, t, 0x100 if right else 0x200)
            for dash in (0, 0x80):
                q = fork(p)
                for i, distance in enumerate((0, 0, 256, 512, 768, 1024, 1024, 1400)):
                    visit(q, 16+i, (0x200 if right else 0x100) | dash)
                    expected = x*256 + (240-distance if right else 16+distance)
                    self.assertEqual(expected, q.word(PLAYER+5)*256 + q.byte(PLAYER+4))
                    self.assertEqual(0 if right else 64, q.byte(PLAYER+17) & 64)
                    self.assertEqual((0x200, 2, 0x202, 0x202, 0x202, 0x202, 4, 0x204)[i],
                                     q.word(PLAYER+2))

    def test_same_opposite_dash_in_open_space_requests_the_stop_before_walking(self):
        p = start(self.image, x=5510)
        p.put(BODY, 0, 2)
        for t in range(16):
            visit(p, t)
        for i, (action, x) in enumerate(((0x20, 5510), (4, 5510), (0x204, 5508))):
            visit(p, 16+i, 0x280)
            self.assertEqual((action, x), (p.word(PLAYER+2), p.word(PLAYER+5)))

    def test_body_overlap_posts_recoil_from_whole_pixels(self):
        for dx in (-1, 0, 1):
            base = start(self.image, x=5584+dx, boss_x=5584)
            for fraction in (0, 47, 255):
                p = fork(base)
                p.put(PLAYER+4, fraction)
                visit(p, 0)
                self.assertEqual((0x8E, 12, 0), (p.byte(0x0A7B), p.byte(PLAYER+39) & 127, p.word(PLAYER+26)))
                visit(p, 1)
                impulse = -138 if dx <= 0 else 138
                self.assertEqual((impulse & 65535, 512), (p.word(PLAYER+26), p.word(PLAYER+28)))
                visit(p, 2)
                self.assertEqual((5584+dx)*256 + fraction + impulse, p.word(PLAYER+5)*256+p.byte(PLAYER+4))

    def test_real_volley_and_next_player_request(self):
        p = start(self.image)
        for t in range(42):
            visit(p, t)
            self.assertEqual(p.byte(PLAYER+39), 16)
            self.assertEqual(p.byte(PLAYER+14), 1)
            self.assertEqual(p.byte(0x1F55), 0 if t < 30 else 8)
            self.assertEqual(0x02DA3A in p.trace, t == 30)
            if t == 7:
                self.assertEqual([p.word(s+10) for s in TRAPS], [0x30B, 0x20B, 0x10B])
                self.assertEqual([point(p, s) for s in TRAPS], [(5521, 681)]*3)
            if t == 30:
                self.assertEqual((point(p, FIRST), p.word(FIRST+2), p.word(FIRST+32)),
                                 ((5411, 674), 8, 0xDEDE))
                self.assertEqual((p.byte(0x0A7B), p.word(PLAYER+2), p.byte(PLAYER+23)), (0x96, 0x200, 0))
                self.assertLess(p.trace.index(0x02DA3A), p.trace.index(0x08DBD0))
            if t == 31:
                self.assertEqual((p.byte(0x0A7B), p.word(PLAYER+2), p.word(FIRST+2)), (0, 0x116, 0x208))
                self.assertEqual((p.word(PLAYER+20), p.word(FIRST+20), p.word(FIRST+32)), (0xA522, 0xCB7F, 0xA153))
                order = (0x08961E, 0x08A72A, 0x08A72C, 0x08C65A, 0x02DB1E, 0x02DB33, 0x02DB48, 0x02DB4E)
                self.assertEqual([pc for pc in p.trace if pc in order], list(order))
            if 31 <= t <= 41:
                slots, records = pack(p)
                self.assertEqual(slots, [*TRAPS, BODY, PLAYER])
                self.assertEqual(records[PLAYER], (5398, 687, 34, 0, 64, 0, 51 if t < 39 else 52))
                self.assertEqual(records[FIRST], (5398, 687, 42, 72, 64, 48, min(11, 7+(t-30)//2)))
        self.assertEqual((p.word(FIRST+2), p.byte(FIRST+56)), (0x608, 50))

    def test_both_facings_and_only_the_explicit_visibility_gate_remove_the_player(self):
        for right in (False, True):
            p = after(start(self.image, 5424, 687, 5584, right), 0, 36)
            slots, records = pack(p)
            self.assertEqual(slots, [*TRAPS, BODY, PLAYER])
            self.assertEqual(records[PLAYER], (5424, 687, 34, 0, 64*right, 0, 51))
            self.assertEqual(records[FIRST], (5424, 687, 42, 72, 64*right, 48, 10))
            p.put(PLAYER+14, 0)
            without, altered = pack(p)
            self.assertEqual(without, slots[:-1])
            self.assertEqual(altered[FIRST], records[FIRST])

    def test_edge_word_moves_only_the_crystal_and_a_hold_spends_nothing_more(self):
        p = fork(self.hold)
        for t, buttons, edge, remaining in ((42, 0xC000, 0xC000, 49), (43, 0xC000, 0, 49),
                                             (44, 0, 0, 49), (45, 0x0080, 0x0080, 48),
                                             (46, 0x0200, 0x0200, 47)):
            visit(p, t, buttons)
            self.assertEqual((p.word(0x0A12), p.byte(FIRST+56)), (edge, remaining))
            self.assertEqual(0x02DBC9 in p.trace, bool(edge))
            _, records = pack(p)
            self.assertEqual(records[FIRST][0], 5398+int(bool(edge)))
            self.assertEqual(records[PLAYER][0], 5398)

    def test_fifty_fresh_edges_release_then_break_then_retire(self):
        p = fork(self.hold)
        for t in range(42, 92):
            visit(p, t, 0x8000 if t % 2 == 0 else 0x4000)
            self.assertEqual((p.byte(FIRST+56), p.word(FIRST+5), p.word(PLAYER+5)), (91-t, 5399, 5398))
            self.assertEqual((p.byte(0x1F55), p.byte(0x0A7B)), (8, 0) if t < 91 else (0, 0x88))
            self.assertEqual(0x02DBD4 in p.trace, t == 91)
            self.assertEqual((p.word(PLAYER+2), p.byte(PLAYER+14), p.byte(PLAYER+39)), (0x116, 1, 16))
        self.assertEqual(p.word(FIRST+2), 0x60A)
        self.assertIn(PLAYER, pack(p)[0])
        visit(p, 92)
        self.assertEqual((p.word(PLAYER+2), p.byte(0x0A7B), p.word(FIRST)), (0x208, 0, 0x401))
        self.assertEqual(p.trace.count(0x02DBE4), 9)
        self.assertIn(FIRST, pack(p)[0])
        visit(p, 93)
        self.assertEqual((p.word(FIRST), p.word(FIRST+2)), (0, 0))
        self.assertNotIn(FIRST, pack(p)[0])
        visit(p, 94)
        self.assertEqual((p.word(PLAYER+2), p.byte(PLAYER+39)), (0x20A, 16))

    def test_hurt_facing_only_changes_on_the_next_player_submission(self):
        for dx in (-21, 21):
            p = fork(self.hold)
            p.put(BODY+5, 5398+dx, 2)
            visit(p, 42)
            self.assertEqual(0x8E, p.byte(0x0A7B))
            self.assertEqual((64, 0, 52), pack(p)[1][PLAYER][-3:])
            visit(p, 43)
            self.assertEqual((0 if dx < 0 else 64, 0, 51), pack(p)[1][PLAYER][-3:])

    def test_hurt_uses_the_new_action_on_the_following_projectile_scan(self):
        # Only the boss X is relocated to bracket the two contact receivers.
        for dx, descriptor in ((11, 0xC628), (12, 0xC61E), (21, 0xC61E), (22, None)):
            p = fork(self.hold)
            p.put(BODY+5, 5398+dx, 2)
            hits = []

            def observe(pc):
                if pc == 0x08D963:
                    hits.append((p.d, p.word(p.d+32)))

            p.trace = Watch(observe)
            visit(p, 42)
            p.trace = list(p.trace)
            self.assertEqual(hits, [(BODY, descriptor)] if descriptor else [])
            self.assertEqual((p.byte(0x1F55), p.word(PLAYER+2)), (8, 0x116))
            self.assertEqual((p.byte(0x0A7B), p.byte(PLAYER+39)), (0x8E, 0x8C) if descriptor else (0, 16))
            visit(p, 43)
            if not descriptor:
                self.assertEqual((p.byte(0x1F55), p.word(FIRST+2)), (8, 0x608))
                continue
            self.assertEqual((p.word(PLAYER+2), p.byte(0x1F55), p.word(FIRST+2)), (0x20E, 0, 0x60A))
            self.assertIn(0x02DB09, p.trace)
            self.assertNotIn(0x02DBD4, p.trace)
            self.assertEqual(p.byte(FIRST+56), 50)
            visit(p, 44)
            self.assertEqual((p.trace.count(0x02DBE4), p.word(PLAYER+8), p.word(FIRST+8)), (9, 685, 687))
            visit(p, 45)
            self.assertEqual((p.word(FIRST), p.word(PLAYER+8)), (0, 684))

    def test_lethal_contact_selects_the_held_scheduler_before_the_next_scan(self):
        for life in (4, 5):
            p = fork(self.hold)
            p.put(PLAYER+39, life)
            p.put(BODY+5, 5419, 2)
            visit(p, 42)
            self.assertEqual((p.byte(PLAYER+39), p.byte(0x0A7B)), (128, 0x8C) if life == 4 else (129, 0x8E))
            visit(p, 43)
            if life == 5:
                self.assertEqual((p.byte(0x1F26), p.byte(0x1F55), p.word(FIRST+2)), (0, 0, 0x60A))
                continue
            self.assertLess(p.trace.index(0x08A651), p.trace.index(0x00D17C))
            for t in range(43, 46):
                if t > 43:
                    visit(p, t)
                self.assertIn(0x00D193, p.trace)
                self.assertNotIn(0x02DAF6, p.trace)
                self.assertEqual((p.byte(0x1F26), p.byte(0x1F55), p.word(FIRST+2)), (1, 8, 0x608))
            # Isolate the normally skipped active scan on this same zero-HP state.
            p.run(0x00D15A, limit=5000)
            self.assertIn(0x02DB00, p.trace)
            self.assertNotIn(0x02DB02, p.trace)
            self.assertEqual((p.byte(0x1F55), p.word(FIRST+2)), (0, 0x60A))

    def test_stage_exit_clears_ownership_before_a_hit_or_escape(self):
        p = fork(self.hold)
        p.put(0x1F36, 1)
        visit(p, 42)
        self.assertIn(0x02DAF9, p.trace)
        self.assertNotIn(0x02DAFB, p.trace)
        self.assertEqual((p.byte(0x1F55), p.word(FIRST+2), p.byte(FIRST+56)), (0, 0x60A, 50))

    def test_burst_capacity_only_limits_the_breakup_slots(self):
        q = fork(self.hold)
        q.put(0x1F36, 1)
        visit(q, 42)
        for space in (0, 1, 8, 9):
            p = fork(q)
            for s in range(0x1818+space*32, 0x1D18, 32):
                self.assertEqual(p.word(s), 0)
                p.put(s+1, 2)
            visit(p, 43)
            self.assertEqual((p.trace.count(0x02DBDE), p.trace.count(0x02DBE4)), (min(space+1, 9), space))
            self.assertEqual((p.word(FIRST), p.byte(0x1F55)), (0x401, 0))
            visit(p, 44)
            self.assertEqual(p.word(FIRST), 0)
            self.assertNotIn(0x02DBDE, p.trace)

    def test_two_bounces_copy_integer_height_before_motion_and_shake_vertically(self):
        p = fork(self.before_jump)
        events = []
        for t in range(22, 65):
            old_height = p.word(FIRST+8)
            visit(p, t, 0x8000 if t < 28 else 0)
            if t == 31:
                self.assertEqual((point(p, PLAYER), point(p, FIRST)), ((5398, 666), (5398, 666)))
                self.assertEqual((p.byte(PLAYER+7), p.byte(FIRST+7)), (33, 208))
            if t == 41:
                self.assertEqual((p.word(FIRST+2), p.byte(FIRST+56)), (0x408, 2))
            if 42 <= t <= 62:
                self.assertLess(p.trace.index(0x02DBAD), p.trace.index(0x02DBB2))
                self.assertEqual((p.word(PLAYER+8), p.byte(PLAYER+7)), (old_height, 33))
            if t == 42:
                self.assertEqual((p.word(FIRST+8), p.byte(FIRST+7)), (667, 16))
            if 0x02DB8A in p.trace:
                self.assertLess(p.trace.index(0x08DFA9), p.trace.index(0x00E137))
                events.append((t, p.byte(FIRST+56), p.word(FIRST+28), p.word(0x1E60)))
                self.assertEqual((p.byte(0x1E88), p.byte(0x1E8A), p.byte(0x1E93), p.byte(0x1E8F)), (2, 29, 3, 1))
            self.assertEqual(p.word(0x1E5D), 5376)
            self.assertNotIn(0x00E126, p.trace)
            if t == 55:
                self.assertIn(0x00E15C, p.trace)
                self.assertEqual(p.word(0x1E60), 515)
        self.assertEqual(events, [(54, 1, 320, 512), (62, 50, 0, 524)])
        self.assertEqual((p.word(FIRST+2), p.byte(PLAYER+39)), (0x608, 16))


if __name__ == "__main__":
    unittest.main()
