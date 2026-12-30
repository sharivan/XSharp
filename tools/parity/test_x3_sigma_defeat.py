"""X3 USA. Two lethal hits, the conditional blackout and the virus handoff.

Use stage 13 geometry, ordinary and frozen enemy walkers, the actual hit
scanner, and the small effect pool. Supply the published statuses of the
separately tested palette worker. Grant every text worker admission. Count
visits from each hit independently. No PPU, CX4 drawing or music is simulated.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import C, X, Probe
from test_x3_bank01_pickups import foreground
from test_x3_banks3c_3f import PALETTE_PHASES
from test_x3_boot_tail import Retired
from test_x3_boss_defeat import BODY, advance, player_visit
from test_x3_maoh_exit import MaohText


CAP, KAISER = 0x5E, 0x5F
LINKS = (BODY + 0x40, BODY + 0x80, BODY + 0xC0)
VIRUS = BODY + 0x100


def prepare_sigma(image, actor):
    """Supply a fixed camera and skip the opening text, effects and HP count.

    Start $5E from its placement. Enter $5F directly at the three-child setup.
    Use the last HP refill visit to enter combat on both paths. Suppress the
    command at $00:84BC by setting $1FB2 to one. No video jobs remain active.
    """
    if actor not in (CAP, KAISER):
        raise ValueError(actor)
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[13][2]
    marker, = [e for e in events if e.kind == 3 and e.selector == CAP]
    if (marker.index, marker.x, marker.y) != (30, 1984, 2576):
        raise ValueError("Unexpected stage 13 placement")
    p = foreground(image, 13, 13)
    p.s = p.word(0x068067)
    p.put(0x66, p.word(0x06806D), 2)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    for a, v in ((BODY, 1), (BODY + 10, actor), (BODY + 5, marker.x), (BODY + 8, marker.y),
                 (0x09D8, 0x0201), (0x09DD, 0x0740), (0x09E0, 0x0AB7), (0x09F8, 0xB404),
                 (0x1E5D, 0x0700), (0x1E60, 0x0A00), (0xC1, 0x1313), (0x1F1F, BODY)):
        p.put(a, v, 2)
    for a, v in ((0x09FF, 16), (0x1FB2, 1), (0xD2, 4), (0x0A03, 4), (0x09F6, 64), (0x1F18, 6)):
        p.put(a, v)
    if actor == CAP:
        advance(p, 0)
        p.put(0x40, 0)
        advance(p, 1)
        p.put(BODY + 8, p.word(BODY + 30), 2)
        p.put(BODY + 26, 0, 2)
        p.put(BODY + 28, 0, 2)
        p.put(BODY + 3, 10)
        p.put(0x1F4F, 0)
    else:
        p.put(BODY + 2, 4)
        advance(p, 0)
        p.put(BODY + 2, 10)
        p.put(BODY + 3, 4)
        p.put(BODY + 57, 0)
        p.put(0x1F38, 0)
        advance(p, 1)
        p.put(BODY + 3, 8)
    p.put(BODY + 57, 1)
    p.put(BODY + 39, 0xA0)
    p.put(0x1F38, 0)
    advance(p, 2)
    if (p.word(BODY), p.byte(BODY + 18), p.byte(BODY + 40)) != (0x0201, 6, 31 if actor == CAP else 32):
        raise ValueError("Unexpected combat entry or damage row")
    return p


def contact(p, column, *, clock=0, hp=1, body=BODY):
    """Use the same projectile rectangle on each column. Aim at each body's vulnerable box."""
    x, y = p.word(body + 5), p.word(body + 8)
    if p.byte(body + 10) == KAISER:
        x, y = x - 12, y - 32
    for a, v in ((0x10D8, 0x0201), (0x10DD, x), (0x10E0, y), (0x10F2, 0x0600), (0x10F8, 0xB7FB)):
        p.put(a, v, 2)
    for a, v in ((0x0A7B, 0), (0x1F38, 0), (body + 39, hp), (0x10E2, column), (0x10E9, 0x44)):
        p.put(a, v)
    advance(p, clock)


def packed_pointers(p):
    """Read the three final bytes of each assembled pointer in submission order.

    Device reads at $6620 are pinned to zero. Each record therefore uses the
    same output index. The word writes overlap at $6228.
    """
    p.d = 0
    p.p &= ~X
    p.put(0x6620, 0)
    p.run(0x038EF9)
    p.p |= X
    writes = [(addr - 0x066227, v) for addr, v in p.writes if 0x066227 <= addr <= 0x066229]
    if [k for k, v in writes] != [0, 1, 1, 2] * p.trace.count(0x038F70):
        raise AssertionError("Unexpected CX4 pointer assembly")
    return tuple(sum(v << (8 * k) for k, v in dict(writes[i:i + 4]).items()) for i in range(0, len(writes), 4))


def sigma_timeline(p, *, clock=0, color=0x4CA5, body=BODY, links=LINKS):
    """Follow one prepared form through retirement. Supply one synthetic BG color.

    Slot $20 restores its original two ranges after admission 521. Changes in
    between are represented by its independently measured $58 status. The late
    fade and window palette transfers execute here. Slot $30 receives mapped
    input $80. Only the player visits with an active request are included.
    """
    actor = p.byte(body + 10)
    p.put(0x0300, color, 2)
    contact(p, 0 if actor == CAP else 1, clock=clock, body=body)
    if p.byte(body + 1) != 4 or p.byte(body + 39) != 0x80 or 0x04CF5C not in p.trace:
        raise AssertionError("Missing lethal weapon contact")
    hit_trace = p.trace[:p.trace.index(0x04B94A) + 1]
    order = (0x04B967, 0x04CB74, 0x04CF5C, 0x02D636, 0x04B94A)
    result = dict(order=[pc for pc in hit_trace if pc in order], controls=[], bursts=[], moving=[],
                  queues=[], stages=[], fade=[], writes=[], child_modes=[], worker=[], window=[])
    result["hit"] = (p.byte(body + 22), p.byte(body + 23) & 127, p.word(body + 20),
                     p.byte(body + 15), p.byte(body + 19), p.trace.count(0x078F19))
    result["pointers"] = packed_pointers(p)
    phases = dict(PALETTE_PHASES)
    t = 0

    def visit():
        nonlocal t
        t += 1
        if "posted" in result:
            age = t - result["posted"]
            if age in phases:
                p.put(0x58, phases[age])
                result["worker"].append((t, phases[age]))
                if phases[age] == 255:
                    p.put(0x50, 0)
        p.d = 0
        if p.word(0xA4):
            p.run(0x7E2239, stop=(0x7E22CC,), limit=5000)
        if p.byte(0x0A7B) & 128:
            result["controls"].append((t, p.byte(0x0A7B), player_visit(p)))
        p.put(0x1F38, 0)
        advance(p, t + clock)
        if p.byte(0x1F36):
            raise AssertionError("Unexpected player victory request")
        if p.byte(0xEC):
            result["queues"].append((t, p.byte(0xEC)))
        if 0x3FE21B in p.trace:
            result["posted"] = t
            if (p.word(0x50), p.word(0x52)) != (0x0101, 0x96F6):
                raise AssertionError("Wrong task posted")
        if 0x3FE303 in p.trace:
            result["moving"].append(t)
            if len(result["moving"]) == 1 and 0x3FE30E not in p.trace:
                raise AssertionError("Missing first moving smoke")
        if 0x3FE38F in p.trace:
            result["bursts"].append(t)
        for pc in (0x3FE1E5, 0x3FE2BA, 0x3FE23D, 0x3FE25F, 0x3FE28B):
            if pc in p.trace:
                result["stages"].append((t, pc))
        if 0x05979C in p.trace:
            result["save"] = (t, p.word(0x7FCB40), p.word(0x7FC940), p.byte(body + 57))
        if 0x0597C9 in p.trace:
            result["fade"].append((t, p.word(0x300), p.byte(body + 59)))
        if 0x059E02 in p.trace:
            result["hide"] = (t, p.byte(0xC1), p.byte(body + 52), p.byte(0x58))
        if 0x059E14 in p.trace:
            result["offset"] = (t, p.word(0x1EA2), p.word(0x1EA4), p.byte(0x58))
        if 0x059E43 in p.trace:
            result["message"] = (t, p.byte(0x1F3F), p.byte(0x58))
        if 0x059E67 in p.trace:
            result["child_modes"] = [(p.word(i), p.word(i + 62)) for i in links]
            result["spawn"] = [pc for pc in p.trace if pc in (0x059E67, 0x02D928, 0x078F2D, 0x059FAE)]
        if 0x01804A in p.trace:
            result["writes"].append((t, [a & 65535 for a, v in p.writes if 0x0440 <= a & 65535 < 0x0460]))
        if actor == KAISER:
            p.d = 0
            p.run(0x00DA16, stop=(0x00DA23,), limit=30000)
            for pc in (0x02FB10, 0x02FB21, 0x02FB52, 0x02FB9D):
                if pc in p.trace:
                    result["window"].append((t, pc))
        if t > 1200:
            raise AssertionError("Unfinished transformation")

    while p.byte(body) and p.byte(body + 10) == actor:
        visit()
        if p.byte(0x60):
            if p.word(0x62) != 0xE624:
                raise AssertionError("Unexpected text job")
            q = MaohText(p, 0, visit)
            q.run(0x0080FB, stop=Retired(q), limit=180000)
            result["text"] = (t, q.admissions, p.byte(0x1F46))
    result["end"] = (t, p.word(body), p.byte(body + 10), p.word(0x09DA), p.byte(0x1F36))
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3SigmaDefeatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.start = {a: prepare_sigma(cls.image, a) for a in (CAP, KAISER)}

    def test_setup_boxes_links_and_a_rejected_column_before_the_same_kaiser_hit(self):
        for actor, x, y, row, box in ((CAP, 2000, 2720, 31, 0xED9B), (KAISER, 1972, 2688, 32, 0xEDA8)):
            p = prepare_sigma(self.image, actor)
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 32), p.byte(0x1F57)),
                             (x, y, box, row))
        self.assertEqual([(p.word(i + 10), p.word(i + 62)) for i in LINKS],
                         [(0x0444, BODY), (0x0044, BODY), (0x0244, BODY)])
        contact(p, 0)
        self.assertIn(0x04CF19, p.trace)
        self.assertNotIn(0x04CF5C, p.trace)
        self.assertEqual((p.word(BODY), p.byte(BODY + 39), p.word(0x10D8), p.byte(0x0A7B)),
                         (0x0201, 1, 0x0401, 0))

    def test_cap_reuses_the_queued_body_then_waits_for_negative_and_a_completed_fade(self):
        p = deepcopy(self.start[CAP])
        result = sigma_timeline(p)
        self.assertEqual(result["order"], [0x02D636, 0x04CB74, 0x04CF5C, 0x04B967, 0x04B94A])
        self.assertEqual(result["hit"], (0xB1, 0, 0xC8B3, 128, 254, 0))
        self.assertEqual(result["pointers"], (0x12C6F0,))
        self.assertEqual(result["queues"], [(i, 1) for i in range(1, 584)])
        self.assertEqual(result["controls"], [(1, 0x9E, 0x041E), (35, 0x98, 0x0018), (95, 0x9E, 0x041E)])
        self.assertEqual(result["posted"], 95)
        self.assertEqual(result["moving"], list(range(96, 341, 4)))
        self.assertEqual((result["bursts"][0], result["bursts"][-1], len(result["bursts"])), (96, 582, 43))
        self.assertEqual(result["stages"], [(34, 0x3FE1E5), (94, 0x3FE2BA), (584, 0x3FE23D),
                                            (616, 0x3FE25F), (676, 0x3FE28B)])
        self.assertEqual(result["save"], (677, 0x4CA5, 0, 30))
        self.assertEqual(result["fade"], [(677 + i, max(0, 5 - i) * 33 + max(0, 19 - i) * 1024,
                                            12 if i < 20 else 14) for i in range(1, 21)])
        self.assertEqual(result["writes"], [(697, list(range(0x440, 0x460)))])
        self.assertEqual(result["end"], (698, 1, KAISER, 0x041E, 0))
        self.assertEqual((p.word(BODY + 2), p.byte(BODY + 14), p.word(0x1F1F)), (0, 0, BODY))

    def test_airborne_cap_keeps_the_jump_height_unless_the_separate_gate_is_set(self):
        base = deepcopy(self.start[CAP])
        base.put(BODY + 2, 4)
        for i in range(1, 10):
            base.put(0x1F38, 0)
            advance(base, i)
        self.assertEqual((base.byte(BODY + 47), base.word(BODY + 30)), (0, 64))
        for gate, count, height in ((0, 1, 2677), (1, 18, 2719)):
            p = deepcopy(base)
            p.put(BODY + 47, gate)
            contact(p, 0)
            self.assertIn(0x04CF5C, p.trace)
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 26), p.word(BODY + 28)),
                             (1964, 2677, 0, 0))
            player_visit(p)
            for t in range(1, count + 1):
                advance(p, t)
                self.assertEqual(0x04C0F7 in p.trace, bool(gate))
                self.assertEqual(0x059752 in p.trace, t == count)
            self.assertEqual((p.word(BODY + 8), p.byte(BODY + 47), p.byte(BODY + 43) & 4,
                              p.byte(BODY + 59), p.byte(BODY + 57)), (height, 0, gate * 4, 4, 30))

    def test_last_entry_at_the_far_end_controls_the_extra_blackout_visits(self):
        # Enter just the post-$FF path. A zero palette still needs one comparison.
        for color, count in ((0, 0), (0x03E0, 31), (0x0421, 1), (0x7FFF, 31)):
            p = Probe(self.image, db=6, d=BODY)
            for a, v in ((BODY, 0x0401), (BODY + 10, CAP), (0x03FE, color), (0x0400, 0x7654),
                         (0x7FC940, 0x2300), (0x7FCA40, 0x1234), (0x7FCC40, 0x5678)):
                p.put(a, v, 2)
            p.put(BODY + 59, 10)
            p.put(BODY + 57, 30)
            p.run(0x059726)
            self.assertEqual((p.trace.count(0x0597A8), p.trace.count(0x0597B2), p.byte(BODY + 59),
                              p.word(0x7FCC3E), p.word(0x7FCC40), p.word(0x7FC940), p.word(0x7FCA40)),
                             (256, 128, 12, color, 0x5678, 0, 0x1200))
            for i in range(count + 1):
                p.run(0x059726, limit=10000)
                self.assertEqual((p.p & C, p.byte(BODY + 59)), (1, 12) if i < count else (0, 14))
                self.assertEqual(p.byte(BODY + 57), 30)
            self.assertEqual((p.word(0x3FE), p.word(0x400), p.word(0x440)), (0, 0x7654, 0x3DF2))
            p.run(0x059726)
            self.assertEqual((p.byte(BODY + 10), p.word(BODY), p.word(BODY + 2)), (KAISER, 1, 0))

    def test_kaiser_leaves_on_one_before_palette_restoration_then_opens_the_window(self):
        p = deepcopy(self.start[KAISER])
        result = sigma_timeline(p)
        self.assertEqual(result["order"], [0x04B967, 0x04CB74, 0x04CF5C, 0x02D636, 0x04B94A])
        self.assertEqual(result["hit"], (0xB3, 40, 0xCB30, 0, 5, 3))
        self.assertEqual(result["pointers"], (0x12D994, 0x12D091, 0x12D580, 0x12D613))
        self.assertEqual(result["queues"], [(i, 4) for i in range(1, 643)])
        self.assertEqual(result["controls"], [(1, 0x9E, 0x041E), (94, 0x98, 0x0018),
                                              (154, 0x9E, 0x041E), (1074, 0x80, 0x0200)])
        self.assertEqual(result["posted"], 154)
        self.assertEqual(result["moving"], list(range(156, 401, 4)))
        self.assertEqual((result["bursts"][0], result["bursts"][-1], len(result["bursts"])), (155, 641, 43))
        self.assertEqual(result["stages"], [(93, 0x3FE1E5), (153, 0x3FE2BA), (643, 0x3FE23D)])
        self.assertEqual(result["hide"], (643, 0x11, 1, 5))
        self.assertEqual(result["offset"], (673, 0x8000, 0x8000, 5))
        self.assertEqual(result["writes"], [(673, list(range(0x440, 0x460)))])
        self.assertEqual(result["worker"][-2:], [(643, 5), (675, 255)])
        self.assertEqual(result["message"], (703, 128, 255))
        self.assertEqual(result["text"], (1022, 229, 0x1F))
        self.assertEqual(result["window"], [(794, 0x02FB10), (1023, 0x02FB21),
                                            (1072, 0x02FB52), (1073, 0x02FB9D)])
        self.assertEqual(result["spawn"], [0x059E67, 0x02D928, 0x078F2D, 0x078F2D, 0x078F2D, 0x059FAE])
        self.assertEqual(result["child_modes"], [(0x0401, BODY)] * 3)
        self.assertEqual(result["end"], (1074, 0, KAISER, 0x0200, 0))
        self.assertEqual((p.word(VIRUS), p.byte(VIRUS + 10), p.word(VIRUS + 2), p.byte(0x1F60)), (1, 0x60, 2, 255))
        advance(p, 1075)
        self.assertIn(0x059FCB, p.trace)
        self.assertEqual((p.byte(0xC1), p.byte(VIRUS + 58), p.word(0x0884), p.word(0x0886)),
                         (0x13, 126, 128, 72))

    def test_no_dialogue_slot_shortens_kaiser_exit_but_does_not_skip_player_release(self):
        # Supply the last wait, a held player and 40 unavailable small-effect slots.
        p = deepcopy(self.start[KAISER])
        for a, v in ((BODY + 1, 4), (BODY + 58, 8), (BODY + 57, 1), (BODY + 52, 1), (0x0A7B, 0)):
            p.put(a, v)
        p.put(0x09DA, 0x041E, 2)
        for i in LINKS:
            p.put(i + 1, 4)
        for s in range(0x1818, 0x1D18, 32):
            p.put(s, 1)
        advance(p, 703)
        self.assertIn(0x02FCCC, p.trace)
        self.assertNotIn(0x02FCCE, p.trace)
        self.assertEqual((p.byte(BODY + 58), p.byte(0x1F3F), p.byte(0x60)), (10, 0, 0))
        advance(p, 704)
        self.assertEqual((p.byte(BODY + 58), p.byte(0x0A7B)), (12, 0x80))
        self.assertEqual(player_visit(p), 0x0200)
        advance(p, 705)
        self.assertEqual((p.word(BODY), p.byte(VIRUS + 10), p.byte(0x1F36)), (0, 0x60, 0))

    def test_full_enemy_pool_preserves_the_owner_until_a_new_slot_can_be_reserved(self):
        p = deepcopy(self.start[KAISER])
        p.d = BODY
        p.put(BODY + 1, 4)
        p.put(BODY + 58, 12)
        for s in range(VIRUS, 0x10D8, 64):
            p.put(s + 1, 1)
        p.run(0x059DAD)
        self.assertEqual((p.pc, p.ix, p.word(BODY), p.byte(BODY + 58)), (0x059E77, 8, 0x0401, 12))
        self.assertNotIn(0x02D928, p.trace)
        p.put(0x1098, 0, 2)
        p.run(0x059DAD)
        self.assertEqual((p.word(BODY), p.word(0x1098), p.byte(0x10A2)), (0, 1, 0x60))
        self.assertLess(p.trace.index(0x059E6C), p.trace.index(0x02D928))

    def test_odd_word_clear_preserves_the_low_byte_of_the_first_target(self):
        p = Probe(self.image, db=6, d=BODY)
        self.assertEqual(asm.read(self.image, 0x05979C, 30), asm.read(self.image, 0x3CB62B, 30))
        p.put(BODY + 1, 4)
        p.put(BODY + 59, 10)
        p.put(0x7FC940, 0x2345, 2)
        p.put(0x7FCA40, 0x1234, 2)
        p.run(0x059726)
        self.assertEqual([a for a, v in p.writes if 0x7FC940 <= a <= 0x7FCA41],
                         [a + i for a in range(0x7FCA3F, 0x7FC940, -2) for i in (0, 1)])
        self.assertEqual((p.word(0x7FC940), p.word(0x7FCA40)), (0x0045, 0x1200))
        for i, value in enumerate((0x21, 0x42, 0x43, 0x44, 0x45, 0x45)):
            p.run(0x059726, limit=10000)
            self.assertEqual((p.word(0x300), p.byte(BODY + 59)), (value, 12 if i < 5 else 14))
        p.run(0x059726)
        self.assertEqual(p.byte(BODY + 10), KAISER)
        p.put(BODY + 2, 2)
        p.run(0x059904, limit=1000)
        self.assertEqual((p.trace.count(0x05999D), p.word(0x7FC940)), (256, 0))
