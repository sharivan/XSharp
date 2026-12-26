"""X1 stage $0C. Defeat of one form starts the other on the same direct page.

The first baseline starts at the last +$03=$12 update of the shared defeat path.
A second, independent case starts at the end of the final form's $04 wait.
Both dispatch the native regular and small-record scans. No cartridge peripheral,
APU, video, text input, interrupts or additional scheduler tasks are modelled.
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
from native_probe import Probe
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import select
from test_x1_bank83_weapons import visit as weapon_visit


B, W, S = 0x0E68, 0x1228, 0x1928
REGULAR = range(B, W, 64)
HANDS = REGULAR[1:3]
SMALL = range(S, 0x1D08, 32)
STOP = 0x80D2A0
FRONTIERS = (0x849FBF, 0x84A46D, 0x80CF02)


def _require(condition, msg):
    if not condition:
        raise ValueError(msg)


def _fields(p, addr, offsets):
    return tuple(p.byte(addr + i) for i in offsets)


def _zero_word_slots(p, records):
    for addr in records:
        p.put(addr, 0, 2)


def _reserve(p, records):
    # Synthetic capacity control. Both allocators require a zero word. Each
    # dispatcher checks the low byte, so these headers have no update code.
    for addr in records:
        p.put(addr, 0x100, 2)


@lru_cache(maxsize=1)
def _event(image):
    event = placements.decode_directory(image, placements.DIRECTORIES["X1"])[12][2][1]
    _require((event.address, event.kind, event.selector, event.parameter, event.x, event.y)
             == (0x85A576, 3, 0x65, 0, 128, 176), "Wrong stage 12 placement")
    return event


def _fixture(image, capacity=2, owner=B):
    event = _event(image)
    p = Probe(image, db=0x86)
    for off, value in ((0, 0xFF), (1, 12), (3, 18), (5, 128), (8, 144), (10, event.selector), (39, 128)):
        p.put(owner + off, value)
    for addr, value in ((0x1F7A, 12), (0x1F19, 1), (0x1F49, 1), (0x1F31, 1), (0x1F3B, 1), (0x1F1A, 1),
                        (0xBCF, 16), (0xBAD, 128), (0xBB0, 176), (0xC32, 1), (0x7FE001, 1)):
        p.put(addr, value)
    p.put(0xBA6, 0x1234, 2)
    _reserve(p, [s for s in REGULAR if s != owner][capacity:])
    # Keep the last shared scatter request from adding live effects.
    _reserve(p, SMALL)
    return p


def _step(p, t, *, end=STOP):
    """Reset presentation counts and the player contact field. $1F19 skips intermediate services."""
    commands = []
    select(p, 0)
    for a in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE8, 0xEE)):
        p.put(a, 0)
    p.put(0xB9C, t)
    p.run(0x80D267, stop=(end, *FRONTIERS, STOP), limit=16000,
          hooks={0x8087A2: lambda q: commands.append(q.a & 255)})
    _require(p.pc == end, f"Unexpected stop {p.pc:06X} at {t}")
    if p.pc == STOP:
        _require((p.s, p.db, p.m, p.ix) == (0x1FF, 0x86, 8, 8), "Unbalanced scan")
    return tuple(commands)


def _ack_worker(p):
    # Supply completion of the task registered at $0040. Its real time and
    # external work are independent of this actor admission experiment.
    p.put(0x40, 0, 2)
    _zero_word_slots(p, SMALL[:3])


def _row(p, t, commands):
    return dict(t=t, phase=p.byte(B + 1), action=p.byte(B + 2), shared=p.byte(B + 3),
                countdown=p.byte(0x7FE000), latch=p.byte(B + 61), hold=p.byte(B + 51),
                hp=p.byte(B + 39), center=(p.word(B + 5), p.word(B + 8)),
                window=p.byte(0x1F3F), request=p.word(0x1F40), enabled=p.byte(0x1F43),
                hands=tuple(p.byte(s + 1) for s in HANDS), small=tuple(p.byte(s + 1) if p.byte(s) else 0 for s in SMALL[:3]),
                firstY=p.word(S + 8), secondTimer=p.byte(S + 0x3A), secondStep=p.byte(S + 0x3B),
                markers=tuple(p.byte(s + 15) for s in SMALL[:3]), commands=commands,
                owner=p.word(0x1F0E), timerTask=p.byte(0x40), taskTarget=p.word(0x42),
                event=p.byte(0x1F08), finish=p.byte(0x1F10), playerRequest=p.byte(0x1F23),
                refill=0x88CB75 in p.trace, paletteRequest=0x88D036 in p.trace, release=0x849FFE in p.trace)


@lru_cache(maxsize=1)
def _conversion(image):
    p = _fixture(image)
    rows, saves = [], {}
    for t in range(693):
        if t == 3:
            _ack_worker(p)
        commands = _step(p, t)
        rows.append(_row(p, t, commands))
        if t in (2, 3, 287, 399, 431, 463, 495, 527, 528, 690, 692):
            saves[t] = deepcopy(p)
    return rows, saves


def sigma_handoff(image):
    """Return 693 consecutive admitted scans. t0 already requests the worker."""
    return deepcopy(_conversion(image)[0])


def _active(image, capacity=2, *, owner=B):
    """Independent request-choice fixture, keeping actual child creation and order."""
    p = _fixture(image, capacity, owner)
    _step(p, 0)
    _ack_worker(p)
    _step(p, 3)
    # Opening another vacancy cannot restore a skipped allocation.
    _zero_word_slots(p, [s for s in REGULAR if not p.byte(s)])
    _step(p, 4)
    _require(0x88CAA8 not in p.trace and p.byte(owner + 61) == 128, "Setup ran twice")
    for off, value in ((1, 16), (2, 0), (3, 0), (51, 1), (39, 32)):
        p.put(owner + off, value)
    p.put(0x1F43, 1)
    return p


def _weapon(p, selector, passes, hp, dx=0):
    """Center the first eligible launch on $86:D79D, without moving the target."""
    p.put(W, 1)
    p.put(W + 10, selector)
    p.put(0xBAD, (128 if selector == 18 else 112) + dx, 2)
    p.put(0xBB0, 39 if selector == 18 else 42, 2)
    p.put(0xBB9, 64)
    p.put(0xBDD, 1)
    for _ in range(passes):
        weapon_visit(p)
    _require((p.word(W + 5), p.word(W + 8)) == (128 + dx, 39), f"Launch {selector} dx={dx} moved away from receiver")
    p.put(B + 39, hp)


def _floor(image, codes):
    """Independent final falling state. Start with a fresh stage 12 foreground."""
    p = foreground(image, 12)
    p.put(0xB95, layouts.pointer_rows(image, layouts.GAMES["X1"])[12][3], 3)
    for addr, value in ((B, 255), (B + 1, 18), (B + 2, 4), (B + 10, 101), (B + 39, 128),
                        (B + 5, 128), (B + 8, 62), (B + 51, 1), (B + 57, 121),
                        (0x1F19, 1), (0x1F31, 1), (0x1F3B, 1), (0xBCF, 16), (0xBAD, 128),
                        (0xBB0, 176), (0xC32, 1), (0x1F3F, 128), (0xBAA, 30)):
        p.put(addr, value)
    _reserve(p, SMALL)
    p.put(0xBA6, 0x1234, 2)
    for code in codes:
        select(p, B)
        p.a = code
        p.run(0x848000, limit=9000)
    return p


def _map_cells(p):
    return tuple(p.word(0x7E21AC + 2 * i) for i in range(4))


def _fall_sample(p, t):
    return dict(t=t, phase=p.byte(B + 2), timer=p.byte(B + 51), x=p.word(B + 5),
                y=256 * p.word(B + 8) + p.byte(B + 7), vy=32768 - ((p.word(B + 28) + 32768) % 65536),
                floor=bool(p.byte(B + 43) & 4), progress=p.byte(0x1F7B), ramp=p.byte(0xCB),
                window=p.byte(0x1F2C), action=p.byte(0xBAA), textCall=0x83F74A in p.trace)


@lru_cache(maxsize=1)
def _fall(image):
    p = _floor(image, (0, 1))
    rows = []
    for t in range(106):
        _step(p, t)
        rows.append(_fall_sample(p, t))
    return rows, p


def sigma_fall(image, *, available):
    """t0 arms gravity. y and vy are in subpixels, positive down. No text input."""
    rows, before = _fall(image)
    rows, p = deepcopy(rows), deepcopy(before)
    if available:
        p.put(S, 0, 2)
    for t in range(106, 170):
        _step(p, t)
        rows.append(_fall_sample(p, t))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the X1 USA image")
class SigmaHandoff(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.rows, cls.saves = _conversion(cls.image)

    def test_final_strip_visit_registers_worker_before_wait_or_allocation(self):
        rows = self.rows
        self.assertEqual([(r["shared"], r["countdown"], r["latch"], r["timerTask"]) for r in rows[:4]],
                         [(20, 40, 1, 1), (20, 39, 1, 1), (20, 38, 1, 1), (20, 37, 128, 0)])
        self.assertEqual(rows[0]["taskTarget"], 0xB0A7)
        self.assertTrue(all(r["hands"] == (0, 0) and r["small"] == (0, 0, 0) for r in rows[:3]))
        self.assertEqual(rows[3]["center"], (128, 62))
        p = self.saves[3]
        self.assertEqual([(p.word(s + 10), p.byte(s + 1), p.word(s + 5), p.word(s + 8))
                          for s in (*HANDS, S)], [(0x6B, 2, 214, 112), (0x806B, 2, 42, 112), (0x43, 2, 128, 196)])
        self.assertEqual(p.word(S + 12), B)
        self.assertLess(p.trace.index(0x88CA97), p.trace.index(0x88CAA8))
        self.assertEqual([(r["t"], r["shared"], r["countdown"]) for r in rows if r["t"] in (99, 100, 129, 130)],
                         [(99, 20, 1), (100, 22, 30), (129, 22, 1), (130, 0, 0)])
        self.assertEqual((rows[130]["phase"], rows[130]["finish"], rows[130]["playerRequest"]), (14, 4, 0))
        self.assertEqual([r["t"] for r in rows if r["release"]], [675])

    def test_first_effect_deadline_applies_to_both_exhaustion_and_pending_worker(self):
        for pending in (True, False):
            for release in (129, 130):
                p = deepcopy(self.saves[2])
                # Independent deadline control with two common countdowns remaining.
                p.put(B + 3, 22)
                p.put(0x7FE000, 2)
                if pending:
                    p.put(S, 0, 2)
                else:
                    p.put(0x40, 0, 2)
                for t in range(129, 140):
                    if t == release:
                        _ack_worker(p)
                    _step(p, t)
                    self.assertEqual(0x88CA84 in p.trace, t == 129 and (not pending or t == release))
                success = release == 129
                self.assertEqual(_fields(p, B, (1, 2, 61)), (14, 2, 128 if success else 1))
                self.assertEqual((p.byte(S + 1), p.word(S + 8)), (4, 188) if success else (0, 0))
                self.assertEqual(p.byte(0x1F3F), 1)

    def test_active_regular_headers_confirm_partial_allocation_and_latch(self):
        for capacity in (0, 1, 2):
            p = deepcopy(self.saves[2])
            _ack_worker(p)
            for s in REGULAR[1 + capacity:]:
                p.put(s, 1, 2)
            # Stop before scanning any unrelated live slots.
            select(p, 0)
            p.run(0x80D500, stop=(0x80D50F,), limit=5000)
            self.assertEqual((p.pc, p.byte(B + 61), p.word(S + 12)), (0x80D50F, 128, B))
            self.assertEqual(p.trace.count(0x828321), min(capacity + 1, 2))
            self.assertEqual([p.word(h + 10) for h in HANDS], [0x6B if capacity else 0, 0x806B if capacity == 2 else 0])
            _zero_word_slots(p, REGULAR[1 + capacity:])
            _step(p, 4)
            self.assertNotIn(0x828321, p.trace)
            self.assertEqual([p.byte(h + 1) for h in HANDS], [2] * capacity + [0] * (2 - capacity))

    def test_three_effect_markers_and_follow_positions(self):
        rows = self.rows
        self.assertEqual([(r["t"], r["window"]) for r in rows[1:] if r["window"] != rows[r["t"] - 1]["window"]],
                         [(131, 1), (287, 0), (288, 1), (528, 0), (529, 1), (581, 0)])
        self.assertEqual([r["firstY"] for r in rows[131:289]], [*range(196, 39, -1), 39])
        self.assertEqual([rows[t]["small"] for t in (131, 287, 288, 528, 529, 581)],
                         [(4, 0, 0), (10, 0, 0), (10, 8, 0), (10, 14, 0), (10, 14, 6), (10, 14, 12)])
        self.assertEqual([rows[t]["markers"][1] for t in (399, 400, 527, 528)], [0, 128, 128, 0])
        self.assertEqual([r["t"] for r in rows if r["paletteRequest"]], [432, 464, 496, 528])
        self.assertEqual([(rows[t]["secondTimer"], rows[t]["secondStep"]) for t in (400, 431, 432, 464, 496, 528)],
                         [(32, 0), (1, 0), (32, 1), (32, 2), (32, 3), (32, 4)])
        self.assertEqual((rows[580]["markers"][2], rows[581]["markers"][2]), (0, 128))
        self.assertEqual((rows[287]["owner"], rows[288]["owner"]), (0, B))
        p = self.saves[692]
        self.assertEqual([(p.word(s + 10), p.word(s + 12), p.word(s + 8)) for s in SMALL[:3]],
                         [(0x43, B, 39), (0x8043, B, 62), (0x143, B, 62)])

    def test_second_child_observes_marker_before_the_first_decrement(self):
        p = deepcopy(self.saves[399])
        for t, timer, branch in ((400, 32, 0x88D056), (401, 31, 0x88D022)):
            _step(p, t)
            self.assertIn(0x88D01E, p.trace)
            self.assertIn(branch, p.trace)
            self.assertNotIn(0x88D036, p.trace)
            self.assertEqual((p.byte(S + 0x2F), p.byte(S + 0x3A), p.byte(0x1F3F)), (128, timer, 1))
        for step, t in enumerate((432, 464, 496, 528), 1):
            p = deepcopy(self.saves[t - 1])
            self.assertEqual(p.byte(S + 0x3A), 1)
            _step(p, t)
            self.assertIn(0x88D01E, p.trace)
            self.assertIn(0x88D036, p.trace)
            self.assertEqual((p.byte(S + 0x3A), p.byte(S + 0x3B)), (32, step))
            self.assertEqual((p.byte(S + 0x21), p.byte(0x1F3F)), (14, 0) if step == 4 else (8, 1))

    def test_later_effect_allocations_retry_until_room_reappears(self):
        for age, child, current, call, subtype in ((287, 1, 2, 0x88CB02, 128), (528, 2, 4, 0x88CB33, 1)):
            p = deepcopy(self.saves[age])
            _reserve(p, SMALL[child:])
            for t in range(age + 1, age + 4):
                _step(p, t)
                self.assertIn(call, p.trace)
                self.assertEqual((p.byte(B + 2), p.byte(0x1F3F)), (current, 0))
            p.put(SMALL[-1], 0, 2)
            _step(p, age + 4)
            self.assertEqual((p.byte(B + 2), p.byte(0x1F3F)), (current + 2, 1))
            self.assertEqual((p.word(SMALL[-1] + 10), p.word(SMALL[-1] + 12)), (67 + 256 * subtype, B))

    def test_odd_refill_and_first_attack(self):
        rows = self.rows
        self.assertEqual([r["t"] for r in rows if r["refill"]], list(range(583, 646, 2)))
        self.assertEqual([r["hp"] for r in rows if r["refill"]], list(range(129, 161)))
        self.assertEqual([(r["t"], r["commands"]) for r in rows if r["commands"]], [(131, (47,)), (675, (43,))])
        self.assertEqual([(rows[t]["phase"], rows[t]["action"], rows[t]["hold"], rows[t]["hp"])
                          for t in (645, 674, 675, 676, 690, 691)],
                         [(14, 10, 30, 160), (14, 10, 1, 160), (16, 0, 16, 160), (16, 0, 15, 32),
                          (16, 0, 1, 32), (16, 2, 0, 32)])
        self.assertEqual([(rows[t]["event"], rows[t]["enabled"]) for t in (674, 675)], [(1, 0), (2, 1)])
        self.assertEqual((rows[691]["request"], rows[691]["hands"]), (256, (2, 6)))

    def test_missing_hand_holds_choice_but_not_damage_or_defeat(self):
        for capacity in (0, 1, 2):
            for side, seed in ((0, 343), (1, 1)):
                p = _active(self.image, capacity)
                p.put(0xBA6, seed, 2)
                _step(p, 691)
                self.assertEqual((p.byte(B + 2), p.word(0x1F40)), (2, 1 << (8 * side)))
                self.assertEqual(p.byte(HANDS[side] + 1), 6 if capacity > side else 0)
                for t in range(692, 704):
                    _step(p, t)
                    self.assertIn(0x88CC8E, p.trace)
                    self.assertIn(0x88CBE4, p.trace)
                    self.assertNotIn(0x88CC95, p.trace)
                _weapon(p, 9, 6, 2)
                _step(p, 704)
                self.assertEqual(_fields(p, B, (1, 2, 3, 39)), (18, 0, 0, 128))
                self.assertEqual(_fields(p, 0x1F3F, range(5)), (128, 0, 0, 0, 0))
                self.assertEqual([p.byte(h + 1) for h in HANDS], [10] * capacity + [0] * (2 - capacity))
                self.assertEqual((p.byte(0xBD8), p.byte(0x1F0C)), (1, 1))

    def test_hand_acknowledgement_and_scan_order(self):
        for owner, side, seed in ((B, 0, 343), (B, 1, 1), (HANDS[1], 1, 1)):
            p = _active(self.image, owner=owner)
            hand = [s for s in REGULAR if s != owner][side]
            p.put(0xBA6, seed, 2)
            _step(p, 691)
            self.assertEqual(p.byte(hand + 1), 2 if hand < owner else 6)
            if hand < owner:
                _step(p, 692)
            self.assertEqual(_fields(p, hand, (1, 2)), (6, 0))
            # Independent entrance at the animation following the hand's
            # distance-dependent attack. No multiplication port is supplied.
            select(p, hand)
            p.put(hand + 2, 12)
            p.a = 10
            p.run(0x848F07)
            for t in range(1, 14):
                _step(p, t)
                self.assertEqual(p.word(0x1F40), (1 << (8 * side)) if t < 12 else 0)
                self.assertEqual((0x88E710 if side == 0 else 0x88E70A) in p.trace, t == 12)
                self.assertEqual(0x88CC95 in p.trace, t == (12 if hand < owner else 13))
            self.assertEqual((p.byte(hand + 1), p.byte(owner + 2)), (4, 0))

    def test_late_owner_changes_rng_consumption_before_attack_choice(self):
        p = _active(self.image, owner=HANDS[1])
        p.put(0xBA6, 343, 2)
        _step(p, 691)
        self.assertLess(p.trace.index(0x849086), p.trace.index(0x88CC45))
        self.assertEqual((p.byte(HANDS[1] + 2), p.word(0x1F40)), (4, 0))

    def test_weapon_row_and_launch_contact_gate(self):
        self.assertEqual(asm.read(self.image, 0x86D79D, 4), bytes((0, 233, 10, 9)))
        base = 0x86EF37
        self.assertEqual(base + self.saves[692].word(base + 2 * 19), 0x86F199)
        for selector, visits, descriptor, damage in ((0, 1, 0xBE1D, 0), (2, 7, 0xBE7D, 1),
                                                     (9, 6, 0xBF02, 2), (18, 2, 0xBFAE, 2)):
            for dx in (0, 48):
                p = deepcopy(self.saves[692])
                self.assertEqual(p.byte(0x86F199 + selector), damage or 128)
                _weapon(p, selector, visits, 3, dx)
                self.assertEqual((p.word(W + 32), p.byte(W + 48)), (descriptor, 0))
                _step(p, 693)
                self.assertEqual(0x849E10 in p.trace, dx == 0)
                self.assertEqual(_fields(p, B, (1, 2, 39, 53)),
                                 (16, 2, 131 - damage, 59) if not dx and damage else (16, 2, 3, 0))

    def test_hit_pending_channel_then_stop_at_cartridge_input(self):
        p = deepcopy(self.saves[692])
        _weapon(p, 9, 6, 2)
        _step(p, 693)
        self.assertIn(0x88CBEC, p.trace)
        self.assertEqual(_fields(p, B, (1, 2, 39)), (18, 0, 128))
        self.assertEqual([p.byte(s + 1) for s in HANDS], [10, 10])
        for t in range(694, 754):
            _step(p, t)
            self.assertEqual(_fields(p, B, (2, 51)), (2, 754 - t))
            self.assertEqual(p.byte(0x1F15), 1)
            if t > 694:
                self.assertIn(0x80D51D, p.trace)
        _step(p, 754, end=0x849FBF)
        self.assertIn(0x88CD82, p.trace)
        self.assertNotIn(0x88CD86, p.trace)

    def test_entrance_seals_the_shaft_in_two_steps(self):
        p = foreground(self.image, 12)
        p.put(0xB95, layouts.pointer_rows(self.image, layouts.GAMES["X1"])[12][3], 3)
        event = _event(self.image)
        for addr, value in ((B, 1), (B + 10, event.selector), (B + 5, event.x), (B + 8, event.y),
                            (0x1F19, 1), (0xBCF, 16), (0xBB0, 192)):
            p.put(addr, value)
        _step(p, 0)
        self.assertEqual(p.byte(B + 1), 0)
        p.put(0xBB0, 191)
        _step(p, 1)
        self.assertEqual((p.byte(B + 1), p.byte(0xBAA), p.byte(0x1F49)), (2, 24, 1))
        p.put(0x1E50, 1)
        _step(p, 2)
        self.assertEqual(p.byte(B + 2), 0)
        p.put(0x1E50, 0)
        for t in range(3, 50):
            _step(p, t, end=0x88C43E if t == 49 else STOP)
            self.assertEqual(0x848000 in p.trace, t in (33, 49))
            expected = ((0, 0, 0, 0) if t < 33 else (34, 0, 0, 37) if t < 49 else (34, 35, 36, 37))
            self.assertEqual(_map_cells(p), expected)
        self.assertIn(0x88C432, p.trace)
        self.assertEqual(_fields(p, B, (2, 51)), (6, 60))

    def test_map_programs_change_the_fall_even_without_the_other_half(self):
        self.assertEqual(asm.read(self.image, 0x86D793, 4), bytes((0, 244, 23, 22)))
        for codes, expected in (((), (0, 0, 0, 0)), ((0,), (34, 0, 0, 37)), ((1,), (0, 35, 36, 0))):
            p = _floor(self.image, codes)
            self.assertEqual(_map_cells(p), expected)
            for t in range(40):
                _step(p, t)
                if t == 31:
                    self.assertEqual((p.byte(B + 2), p.word(B + 8)), (8, 181) if codes else (6, 186))
            self.assertEqual(p.word(B + 8), 174 if codes else 257)
        rows, p = _fall(self.image)
        self.assertEqual(_map_cells(p), (34, 35, 36, 37))
        self.assertTrue(all(row["x"] == 128 for row in rows))
        self.assertEqual([(rows[t]["y"], rows[t]["vy"], rows[t]["floor"]) for t in (0, 31, 39, 45)],
                         [(62 * 256, 0, False), (181 * 256, -512, True),
                          (174 * 256, 0, False), (181 * 256 + 64, 384, True)])
        self.assertEqual([(rows[t]["phase"], rows[t]["timer"]) for t in (45, 104, 105)],
                         [(10, 60), (10, 1), (12, 0)])

    def test_last_message_allocation_changes_the_victory_deadline(self):
        failed = sigma_fall(self.image, available=False)
        admitted = sigma_fall(self.image, available=True)
        self.assertEqual(failed[:106], admitted[:106])
        for rows in (failed, admitted):
            self.assertEqual([r["t"] for r in rows if r["textCall"]], [106])
        self.assertTrue(all((r["phase"], r["window"], r["progress"], r["action"]) == (14, 128, 0, 30)
                            for r in admitted[106:]))
        self.assertEqual([(failed[t]["progress"], failed[t]["ramp"], failed[t]["action"])
                          for t in (106, 107, 154, 155, 169)],
                         [(0, 0, 30), (4, 0, 30), (4, 23, 30), (4, 24, 52), (4, 31, 52)])

    def test_message_parameters_and_preexisting_window_bit(self):
        for available, before in ((True, 3), (False, 131), (False, 3)):
            p = deepcopy(_fall(self.image)[1])
            p.put(0x1F2C, before)
            if available:
                p.put(S, 0, 2)
            _step(p, 106)
            self.assertEqual(p.byte(0x1F2C), before | (128 if available else 0))
            if available:
                self.assertEqual(_fields(p, S, (0, 1, 2, 4, 5, 6, 7, 8, 10)), (1, 0, 1, 128, 80, 30, 88, 48, 42))
            _step(p, 107)
            self.assertEqual(p.byte(0x1F7B), 0 if available or before & 128 else 4)
            if not available and before & 128:
                p.put(0x1F2C, 3)
                _step(p, 108)
                self.assertEqual((p.byte(0x1F7B), p.byte(B + 2)), (4, 16))


if __name__ == "__main__":
    unittest.main()
