"""X1 stage 01 Anglerge attack decisions, window staging and pellet response.

Discrete calls, body only, after the real stage marker. The window observations
are CPU port writes and WRAM edge pairs, not scanline output from a PPU.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import test_x1_anglerge as ag
from test_x1_anglerge import ACTOR, ITEM, Reads, actor, admit, choose, position
from test_x1_bee_capacity import WEAPON, weapon_visit

layers = ag.entry.layers
SHOT = 0x1428
BOUNDS = (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)
PORTS = (0x2123, 0x2124, 0x2125, 0x212A, 0x212B, 0x212E, 0x212F)


def _prepare(image):
    p = choose(image, 19, -63, 0)
    actor(p, 102)
    return p


def _span(p, left=0xD3FC, right=0xD4FB):
    rows = [(k, p.byte(0x7F0000+left+k), p.byte(0x7F0000+right+k)) for k in range(225)]
    valid = [r for r in rows if r[1] <= r[2]]
    return len(valid), valid[0], valid[-1]


def _pellet(p, dx=0, dy=0, hp=1, *, slot=ACTOR):
    """Real fresh ID 00 at a specified offset from the selected descriptor center."""
    local_x, local_y = (53, 9) if slot == ACTOR else (-5, -12)
    x = p.word(slot + 5) + local_x + dx
    y = p.word(slot + 8) + local_y + dy
    before = p.word(0xBAD), p.word(0xBB0)
    p.put(WEAPON, 1)
    p.put(0xBAD, x-16, 2)
    p.put(0xBB0, y+3, 2)
    p.put(0xBB9, 64)
    p.put(0xBCF, 16)
    p.put(0xBDD, 1)
    weapon_visit(p)
    ag._require((p.word(WEAPON + 5), p.word(WEAPON + 8), p.word(WEAPON + 32)) ==
                (x, y, 0xBE1D), "Pellet missed its requested entry point")
    p.put(0xBAD, before[0], 2)
    p.put(0xBB0, before[1], 2)
    p.put(slot + 39, hp)


def _x(p):
    return p.word(0xBAD)*256 + p.byte(0xBAC)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class AnglergeWindow(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = ag.asm.load_game("X1")
        cls.addClassCleanup(ag.water.cache_clear)
        cls.addClassCleanup(ag._idle.cache_clear)

    def test_two_placed_selectors_and_a_direct_unplaced_control(self):
        for index, variant, choices in ((19, 0, (2, 4, 4, 8)), (33, 2, (2, 6, 8, 4)),
                                        (19, 1, (2, 6, 6, 8))):
            p = admit(self.image, index)
            position(p, index, 1, -63)
            if variant == 1:
                p.put(ACTOR+11, 0x81)  # No such selector in the placements.
            with Reads(p, 0x86CB74, 0x86CBF8) as log:
                actor(p, 1)
            self.assertEqual(log, [(0x82AE3A, 0x86CB74+j) for j in range(14)] +
                             [(op, a+2*variant+j) for op, a in ((0x82AEAD, 0x86CBEC),
                                                                  (0x82AEB3, 0x86CBF2)) for j in (0, 1)])
            self.assertEqual((p.byte(0xAA1), p.byte(0xAA8)), (0, 0))
            if variant != 1:
                self.assertEqual((p.word(0x1F28), p.word(0x1F2A)), (600, 671))
            for j, expected in enumerate(choices):
                q = choose(self.image, index, -63 if j < 2 else -64, j & 1)
                if variant == 1:
                    q.put(ACTOR+11, 0x81)
                with Reads(q, 0x86CBB6, 0x86CBC2) as log:
                    actor(q, 102)
                self.assertEqual(log, [(0x82B033, 0x86CBB6+4*variant+j)])
                self.assertEqual((q.byte(ACTOR+2), q.byte(ACTOR+24), q.byte(0x1F2C) & 64),
                                 (expected, expected, 64 if expected == 2 else 0))

    def test_repeat_suppression_reservation_and_late_override(self):
        for gate, busy, repeats, detected, expected, flag in (
                (64, 0, 0, 0, 2, 64), (64, 0, 1, 0, 4, 0), (0, 0, 0, 0, 4, 0),
                (64, 64, 0, 0, 4, 64), (64, 0, 0, 1, 6, 64)):
            p = choose(self.image, 19, -63, 0)
            p.put(ACTOR+41, gate)
            p.put(ACTOR+24, 2)
            p.put(ACTOR+25, repeats)
            p.put(ACTOR+58, detected)
            p.put(0x1F2C, busy | 5)
            actor(p, 102)
            self.assertEqual((p.byte(ACTOR+2), p.byte(ACTOR+24), p.byte(0x1F2C)), (expected, expected, flag | 5))
            self.assertEqual(p.trace.count(0x82B075), int(expected == 4))

    def test_window_opens_sweeps_and_releases_without_a_second_descriptor_flip(self):
        p = _prepare(self.image)
        samples = {103: (1, (106, 162, 162), (106, 162, 162)),
                   136: (119, (106, 162, 162), (224, 103, 103)),
                   152: (119, (106, 162, 162), (224, 73, 133)),
                   155: (119, (106, 162, 162), (224, 68, 129)),
                   423: (123, (102, 158, 159), (224, 0, 73))}
        steps, script = [], []
        for t in range(103, 461):
            actor(p, t)
            stage = p.byte(ACTOR+3)
            if not steps or steps[-1][1] != stage:
                steps.append((t, stage))
            if 0x82B29A in p.trace:
                script.append((t, p.byte(ACTOR+30), p.byte(ACTOR+22), p.byte(ACTOR+31)))
                self.assertEqual(0x82B2AB in p.trace, t != 423)
            self.assertEqual((p.byte(ACTOR+23), p.byte(ACTOR+24)), (t & 1, 2))
            self.assertIn(0x82B181, p.trace)
            self.assertNotIn(0x82B15B, p.trace)
            if t in (124, 125, 126):
                self.assertEqual(p.word(ACTOR+59), 257 if t == 124 else 256)
            if t == 104:
                self.assertEqual([layers._port(p, a) for a in PORTS], [[136], [8], [0], [0], [0], [7], [0]])
            if t in samples:
                self.assertEqual(_span(p), samples[t])
            if t in (103, 104, 152, 423, 459, 460):
                self.assertEqual((p.word(0x300), p.byte(0x1F2C) & 64), (0x2800, 0) if t == 460 else (0x231D, 64))
                if t == 460:
                    self.assertEqual([layers._port(p, a) for a in PORTS], [[0], [0], [], [], [], [], []])
                layers._publish(p)
                self.assertEqual(layers._port(p, 0x420C), [0 if t == 460 else 192])
                if t != 460:
                    self.assertEqual(layers._channels(p), {7: (64, 40, 0xAD2, 127), 6: (64, 41, 0xADC, 127)})
                    for address, start in ((0xAD2, 0xD3FC), (0xADC, 0xD4FB)):
                        self.assertEqual([p.byte(address+j) for j in (0, 3, 6, 9)], [240, 240, 1, 0])
                        self.assertEqual([p.word(address+j) for j in (1, 4, 7)], [start, start+112, start+224])
        self.assertEqual(steps, [(103, 2), (104, 4), (136, 6), (152, 8), (423, 10), (439, 12), (460, 0)])
        self.assertEqual(script, [(153, 2, 0, 60), (213, 4, 1, 90), (303, 6, 0, 30),
                                  (333, 8, 1, 30), (363, 10, 0, 60), (423, 12, 16, 0)])

    def test_zero_word_template_is_reachable_only_under_changed_history_in_this_trial(self):
        p = _prepare(self.image)
        p.put(ACTOR+24, 0)
        with Reads(p, 0x86CB82, 0x86CBAA) as first:
            actor(p, 103)
        self.assertEqual(first, [(0x82B15B, 0x86CB82+j) for j in range(20)])
        self.assertEqual(_span(p, 0xD1FE, 0xD2FD), (1, (106, 162, 162), (106, 162, 162)))
        with Reads(p, 0x86CB82, 0x86CBAA) as second:
            actor(p, 104)
        self.assertEqual(second, [(0x82B181, 0x86CB96+j) for j in range(20)])

    def test_detection_interrupts_the_script_and_overrides_a_fresh_reservation(self):
        base = _prepare(self.image)
        for t in range(103, 156):
            actor(base, t)
        for dx, dy, hit in ((-48, 20, True), (-80, 30, False)):
            p = deepcopy(base)
            p.put(0xC32, 0)
            p.put(0xBAD, 3022+dx, 2)
            p.put(0xBB0, 633+dy, 2)
            actor(p, 156)
            self.assertEqual(0x82B585 in p.trace, hit)
            self.assertEqual((p.byte(ACTOR+56), p.byte(ACTOR+57), p.byte(ACTOR+58)), (18, 18, int(hit)))
            actor(p, 157)
            self.assertEqual(p.byte(ACTOR+3), 10 if hit else 8)
            if not hit:
                continue
            for t in range(158, 262):
                actor(p, t)
                if t == 190:
                    self.assertEqual((p.word(ACTOR+2), p.byte(ACTOR+58), p.byte(0x1F2C)), (0, 28, 0))
                if t == 211:
                    self.assertIn(0x82B05C, p.trace)
                    self.assertIn(0x82B06A, p.trace)
                    self.assertEqual((p.word(ACTOR+2), p.byte(0x1F2C)), (6, 64))
                if t == 212:
                    self.assertEqual((p.byte(ACTOR+58), p.byte(ACTOR+31)), (0, 0))
                if 213 <= t <= 240:
                    self.assertEqual(_x(p), (2974-4*(t-212))*256)
                if t == 241:
                    self.assertIn(0x82B62B, p.trace)
                    self.assertEqual((p.word(ACTOR+2), _x(p), p.byte(0x1F2C)), (0, 2862*256, 64))
            # Bring the player back across the decision line for a paired
            # control, toggling only the outstanding reservation.
            for clear in (False, True):
                q = deepcopy(p)
                q.put(0xBAD, 2960, 2)
                if clear:
                    q.put(0x1F2C, 0)
                actor(q, 262)
                self.assertEqual(q.byte(ACTOR+2), 2 if clear else 4)
                self.assertEqual(0x82B075 in q.trace, not clear)

    def test_direct_displacement_uses_the_player_bit_and_mode(self):
        for timed, rates in ((False, (512, 512, 448, 448)), (True, (-1024, -512, -768, -320))):
            base = ag._ready(self.image, timed)
            for k, rate in enumerate(rates):
                p = deepcopy(base)
                p.put(0xC32, 0)
                p.put(0x1F0C, 0)
                p.put(0xBD3, 4 if k >= 2 else 0)
                p.put(ACTOR+31, k & 1)  # Controlled mode independent of the previous scan.
                before = _x(p)
                with Reads(p, 0x86CBAE, 0x86CBB6) as log:
                    actor(p, 104)
                self.assertEqual(log, [(0x82B114, 0x86CBAE+2*k+j) for j in (0, 1)] if timed else [])
                self.assertEqual(_x(p), before+rate)
            for lock in (0xC32, 0x1F0C):
                p = deepcopy(base)
                p.put(0xC32, 0)
                p.put(lock, 1)
                before = _x(p)
                actor(p, 104)
                self.assertNotIn(0x84A097, p.trace)
                self.assertEqual(_x(p), before)

    def test_four_projectiles_descend_in_parameter_order_with_one_random_mode(self):
        base = choose(self.image, 19, -88, 1)
        actor(base, 102)
        self.assertEqual(base.byte(ACTOR+2), 8)
        for seed, action in enumerate((0, 0, 2, 2, 2, 4, 4, 6)):
            p = deepcopy(base)
            p.put(0xBA6, seed, 2)
            with Reads(p, 0x86CBCD, 0x86CBDE) as log:
                actor(p, 103)
            self.assertEqual((p.trace.count(0x849086), p.trace.count(0x828358)), (1, 4))
            self.assertEqual(log, [(0x82B6AC, 0x86CBCD+seed)] +
                             [(op, a+j+k) for k in (6, 4, 2, 0)
                              for op, a in ((0x82B6E0, 0x86CBD5), (0x82B6EC, 0x86CBD6)) for j in (0, 1)])
            for k, (x, y) in enumerate(((3067, 623), (3067, 661), (3079, 623), (3079, 661))):
                s = SHOT + 64*k
                self.assertEqual((p.byte(s), p.byte(s+10), p.byte(s+2), p.byte(s+11),
                                  p.word(s+12), p.word(s+5), p.word(s+8)), (1, 15, action, 3-k, ACTOR, x, y))
        for n in (0, 1, 2, 3):
            p = deepcopy(base)
            for s in range(SHOT+n*64, ITEM, 64):
                p.put(s, 1)
            actor(p, 103)
            self.assertEqual((p.trace.count(0x849086), p.trace.count(0x828358)), (1, n+1))
            self.assertEqual([p.byte(s+11) for s in range(SHOT, ITEM, 64) if p.byte(s+10) == 15],
                             list(range(3, 3-n, -1)))

    def test_pellet_inclusive_edges_and_surviving_control(self):
        base = _prepare(self.image)
        actor(base, 103)
        for sign in (-1, 1):
            for dx, dy, hit in ((50, 29, True), (51, 0, False), (0, 30, False)):
                p = deepcopy(base)
                _pellet(p, sign*dx, sign*dy)
                actor(p, 104)
                self.assertEqual((p.byte(ACTOR+1), p.byte(ACTOR+39)), (4, 0) if hit else (2, 1))
        p = deepcopy(base)
        _pellet(p, hp=64)
        actor(p, 104)
        self.assertEqual((p.byte(ACTOR+1), p.byte(ACTOR+39), p.byte(ACTOR+61)), (2, 0xBF, 9))

    def test_scan_damage_and_the_last_drop_step(self):
        p = admit(self.image, 19)
        saved = [p.word(a) for a in BOUNDS]
        for t in range(1, 104):
            position(p, 19, t, -63)
            actor(p, t)
        self.assertEqual((p.word(ACTOR+32), p.word(ACTOR+2), p.word(0x300)), (0xCBAA, 0x0202, 0x231D))
        _pellet(p)
        with Reads(p, 0x86CBAA, 0x86CBAE) as log:
            actor(p, 104)
        self.assertEqual({a for _, a in log}, set(range(0x86CBAA, 0x86CBAE)))
        self.assertLess(p.trace.index(0x82B1F7), p.trace.index(0x849B43))
        self.assertEqual((p.byte(ACTOR+1), p.byte(ACTOR+39), p.byte(0x1F2C)), (4, 0, 64))
        self.assertNotIn(0x82B3E3, p.trace)
        actor(p, 105)
        self.assertEqual((p.byte(ACTOR+22), p.byte(0x1F2C), p.word(0x300)), (120, 0, 0x2800))
        self.assertIn(0x82B3E3, p.trace)
        final = deepcopy(p)
        for t in range(106, 112):
            actor(p, t)
            self.assertEqual((p.byte(ACTOR+22), p.trace.count(0x848011)), (225-t, 1))
        # Stop at the first unmodelled device write. Do not resume it.
        ag.entry._clear_lists(p)
        ag.select(p, ACTOR)
        p.put(0xB9C, 112)
        p.run(0x80D546, stop=ag.STOP, limit=20000)
        self.assertEqual((p.pc, p.byte(ACTOR+22)), (0x84A46D, 113))

        # An independent last-count fixture from the entrance to phase 4.
        final.put(ACTOR+22, 1)
        with Reads(final, 0x86CBDD, 0x86CBEC) as log:
            actor(final, 225)
        self.assertEqual(log, [(op, a+step*k+j) for k in (2, 1, 0) for op, a, step in
                               ((0x82B806, 0x86CBDD, 2), (0x82B80E, 0x86CBDF, 2), (0x82B81C, 0x86CBE9, 1))
                               for j in range(step)])
        self.assertEqual([final.word(a) for a in BOUNDS], saved)
        self.assertEqual((final.trace.count(0x848011), final.trace.count(0x84A37F)), (1, 3))
        self.assertEqual((final.word(ACTOR), final.word(ACTOR+5), final.word(ACTOR+8)), (0, 3088, 575))
        s = ITEM + 48
        self.assertEqual((final.byte(s), final.word(s+10), final.word(s+5), final.word(s+8)), (1, 0x0202, 3068, 575))

    def test_middle_part_is_scanned_before_its_parent_and_can_cancel_the_window(self):
        base = admit(self.image, 19)
        for t in range(1, 104):
            position(base, 19, t, -63)
            if t == 102:
                base.put(0xBA6, 0, 2)
            ag.sweep(base, t)
            if t in (2, 81, 82):
                self.assertEqual(0x82EB58 in base.trace, t == 82)
                self.assertEqual(base.byte(ITEM+43), 10 if t == 2 else 0)
        self.assertEqual((base.word(ITEM+32), base.byte(ITEM+39), base.word(ITEM+5), base.word(ITEM+8)),
                         (0xDA9F, 6, 3036, 615))
        self.assertEqual((base.word(ACTOR+2), base.byte(ACTOR+41)), (0x0202, 64))
        for dx, dy, hp, left in ((0, 0, 6, 0x85), (-14, -16, 1, 0x80), (14, 16, 1, 0x80),
                                 (-15, 0, 1, 1), (15, 0, 1, 1), (0, 17, 1, 1)):
            q = deepcopy(base)
            _pellet(q, dx, dy, hp, slot=ITEM)
            with Reads(q, 0x86DA9F, 0x86DAA3) as log:
                ag.sweep(q, 104)
            lethal = left == 0x80
            self.assertLess(q.trace.index(0x82EB58), q.trace.index(0x82B13B))
            self.assertEqual((q.byte(ITEM+39), q.byte(ITEM+1)), (left, 4 if lethal else 2))
            second = (dx, dy) in ((14, 16), (0, 17))
            self.assertEqual((q.byte(ACTOR+39), q.byte(ACTOR+41)),
                             (0xBF if second else 64, 0 if lethal else 64))
            self.assertEqual(q.word(ACTOR+2), 0 if lethal else 0x0402)
            self.assertEqual((q.byte(0x1F2C), q.word(0x300)), (0, 0x2800) if lethal else (64, 0x231D))
            if lethal:
                self.assertEqual({a for _, a in log}, set(range(0x86DA9F, 0x86DAA3)))
                self.assertLess(q.trace.index(0x82EB6E), q.trace.index(0x82B3E3))
                self.assertNotIn(0x82B1F7, q.trace)

        # The same pellet at the overlap can kill both. Split the two
        # calls to inspect the weapon state before the body scans it.
        for hp in (1, 2, 6):
            q = deepcopy(base)
            _pellet(q, 14, 16, hp, slot=ITEM)
            q.put(ACTOR+39, 1)
            ag.select(q, ITEM)
            ag._run(q, 104, 0x80D344, 0x80F392)
            self.assertEqual((q.byte(WEAPON+1), q.byte(WEAPON+48)), (6, 0) if hp == 1 else (8, 1))
            actor(q, 104)
            self.assertEqual(0x849B64 in q.trace, hp == 1)
            self.assertEqual((q.byte(ACTOR+1), q.byte(ACTOR+39)), (4, 0) if hp == 1 else (2, 1))
        q = deepcopy(base)
        _pellet(q, 14, 16, 1, slot=ITEM)
        q.put(ACTOR+39, 1)
        ag.sweep(q, 104)
        self.assertEqual((q.byte(ITEM+1), q.byte(ACTOR+1), q.trace.count(0x849B64)), (4, 4, 2))

    def test_middle_part_writes_stale_activity_to_its_neighbor_on_parent_death(self):
        base = _prepare(self.image)
        # Body-only steps left the item pending. Its first visit now sees
        # a live owner and initializes the descriptor and animation.
        ag.select(base, ITEM)
        ag._run(base, 103, 0x80D344, 0x80F392)
        for hp in (64, 0):
            q = deepcopy(base)
            q.put(ITEM+48, 0x82)
            q.put(ITEM+42, 0x20)
            q.put(ACTOR+39, hp)
            ag.select(q, ITEM)
            ag._run(q, 104, 0x80D344, 0x80F392)
            writes = [b for a, b in q.writes if a & 65535 == ITEM+48]
            self.assertEqual(writes, [0, 0x82] if hp else [0x20])
            self.assertEqual(q.byte(ITEM+1), 2 if hp else 4)
            self.assertEqual(0x82EB58 in q.trace, bool(hp))
