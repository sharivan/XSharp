"""Interrupt Spark Mandrill's leap, recovery and decisions with ordinary Shotgun Ice requests."""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_bee_capacity import Reads
from test_x1_boss_victory import B, P, W, BOUNDARIES, _room, _scan, weapon_visit


FIRST = 430
# Event-only rows fork from the uninterrupted portion of the ground run.
WINDOWS = {"ground": (430, 654), "air": (430, 564), "charged": (430, 654),
           "empty": (550, 550), "buster": (550, 550),
           **{f"again{t}": (t, t) for t in (609, 610, 653, 654)}}
COLUMNS = ("visit", "x", "y", "vx", "upward", "airborne", "action", "substate", "timer",
           "hitTimer", "health", "receiver", "marker", "draw", "shake", "shards", "floor", "samples",
           *(f"{axis}{i}" for i in range(1, 7) for axis in ("probeX", "probeY")))
STOP = (*BOUNDARIES, 0x8087A2, 0x818246, 0x818526, 0x81816B, 0x849D07, 0x80CF02)


def _check(ok, message):
    if not ok:
        raise ValueError(message)


@lru_cache(maxsize=1)
def _start(image):
    p = _room(image, 6)
    for t in range(1, 429):
        _scan(p, t, stop=STOP)
        _check(p.pc in (0x80D50F, 0x80D538), f"Unexpected entrance boundary at {t}")
    p.put(0xBA6, 3, 2)
    _scan(p, 429, stop=STOP)
    _check(p.pc == 0x80D50F and p.word(B+2) == 6 and 0x889D51 in p.trace,
           "Unexpected first action")
    _check((p.word(B+5), p.word(B+8), p.byte(B+7), p.word(P+5), p.word(P+8)) ==
           (7632, 930, 128, 7576, 840), "Unexpected room coordinates")
    # Fixed standing-pose player. Do not synthesize a weapon header or a hit.
    p.put(P+17, 64)
    p.put(P+32, 0xA552, 2)
    p.put(P+51, 16, 2)
    p.put(P+103, 1)
    p.put(0x1F95, 0xDC00, 2)
    return p


def _request(p, kind):
    """Submit the selector and pose to the real player helper. This omits the input/charge buildup."""
    _check(p.byte(P+53) == 0 and not p.byte(W) and not p.byte(0x1F0D), "Weapon pool not ready")
    if kind == "buster":
        p.put(P+51, 0, 2)
    if kind == "empty":
        p.put(0x1F95, 0xC0FF, 2)
    p.put(P+89, 4 if kind == "charged" else 0)
    p.d, p.a = P, 0
    p.run(0x8193A8, limit=10000, stop=STOP)
    _check(p.pc == 0x81942A and 0x8194D0 in p.trace and (p.m, p.ix, p.db) == (8, 8, 0x86),
           "Unexpected player helper boundary")
    return [p.word(0x1F95), p.byte(0x1F0D), p.byte(P+53), p.byte(W), p.byte(W+10),
            p.byte(W+60), int(0x8193E8 in p.trace)]


def _signed(word):
    return (word ^ 32768)-32768


def _step(p, t, kind=None, weapons=False):
    # Only the shared shot-reset instruction is needed from the player pass.
    _check((p.m, p.ix, p.db) == (8, 8, 0x86), "Bad visit ABI")
    p.run(0x80D21C, stop=(0x80D21F,))
    request = _request(p, kind) if kind else []
    if weapons or kind:
        # The ordinary eight-slot weapon loop and twelve-slot trail loop precede enemies.
        weapon_visit(p, sweep=True, stop=STOP)
        _check(p.pc == 0x80D40F, "Unexpected weapon boundary")
        weapon_visit(p, trails=True, stop=STOP)
        _check(p.pc == 0x80D46C, "Unexpected trail boundary")
    head = [p.word(W+5), p.word(W+8), p.word(W+32), p.byte(W+1)]
    samples, choices, stores = [], [], []
    write = p._write

    def record(address, value, bits):
        pc = p.trace[-1]
        if pc == 0x849101:
            samples.append((p.word(0), p.word(2)))
        if pc in (0x88A1BD, 0x88A2A6):
            _check((address, bits, value, p.db) == (B+32, 16, 0xCFB8, 0x86),
                   "Unexpected leap/freeze terrain descriptor")
            stores.append(pc)
        if pc in (0x88A37D, 0x889E0D):
            _check(address == B+2 and bits == 8, "Wrong action destination")
            choices.append((pc, value & 255))
        write(address, value, bits)

    p._write = record
    try:
        with Reads(p, 0x86CFB8, 0x86CFC2) as raw:
            _scan(p, t, stop=STOP)
    finally:
        del p._write
    _check(p.pc == 0x80D50F, f"Unexpected boss boundary on visit {t}")
    sweep = 0x8491BE in p.trace
    _check(sweep == bool(stores) == bool(samples) and len(samples) <= 6, "Bad sweep")
    raw = [(pc, a) for pc, a in raw if 0x8491F7 <= pc <= 0x849300]
    _check(bool(raw) == sweep and all(0x86CFBD <= a <= 0x86CFC1 for _, a in raw),
           "Invalid terrain field")
    if sweep:
        order = [p.trace.index(pc) for pc in (stores[0], 0x8491BE, raw[0][0], 0x889DA1)]
        _check(order == sorted(order), "Lost pointer before terrain call")
    draws = [value for pc, value in choices if pc == 0x88A37D]
    _check(len(draws) == p.trace.count(0x849086) <= 1, "Unexpected choice calls")
    if draws:
        _check(p.trace.index(0x88A37D) < p.trace.index(0x889DA5), "Late action selection")
    if 0x889E0D in p.trace:
        _check(p.trace.index(0x889DA5) < p.trace.index(0x889E0D), "Premature freeze")
    row = [t, p.word(B+5)*256+p.byte(B+4), p.word(B+8)*256+p.byte(B+7),
           _signed(p.word(B+26)), _signed(p.word(B+28)), int(bool(p.byte(B+47))), p.byte(B+2),
           p.byte(B+3), p.byte(B+52), p.byte(B+53), p.byte(B+39) & 127, p.byte(B+40),
           p.byte(B+15), draws[0] if draws else -1, p.byte(0x1E7A) if 0x84A333 in p.trace else 0,
           p.trace.count(0x88A2FC), int(sweep and bool(p.byte(B+43) & 4)), len(samples),
           *(v for xy in samples for v in xy), *([0]*(12-2*len(samples)))]
    detail = dict(request=request, head=head, choices=choices, latch=p.byte(B+54),
                  read={a for _, a in raw}, store=stores, guarded=0x889E09 in p.trace,
                  column=p.byte(0x1F1D), weapon=p.byte(W+1), projectiles=p.byte(P+53),
                  flags=p.byte(B+17) & 14)
    if weapons or kind:
        # Advance small effects only after the measured enemy action.
        p.run(0x80D35B, limit=30000, stop=STOP)
        _check(p.pc == 0x80D37F, "Unexpected small-effect boundary")
    return row, detail


def leap_and_freeze(image, name):
    if name not in ("ground", "air", "charged"):
        raise ValueError("Expected a full timeline")
    p = deepcopy(_start(image))
    if name != "air":
        p.put(P+8, 930, 2)
    first, last = WINDOWS[name]
    fire = 459 if name == "air" else 550
    rows, detail, forks = [], {}, {}
    for t in range(first, last+1):
        if (name == "ground" and t in (550, 609, 610, 653, 654)) or (name == "air" and t == 462):
            forks[t] = deepcopy(p)
        row, data = _step(p, t, name if t == fire else None, t >= fire)
        rows.append(row)
        detail[t] = data
    return rows, detail, forks


def second_checks(forks):
    variants = {}
    for name, (start, end) in WINDOWS.items():
        if start == end:
            q = deepcopy(forks[start])
            variants[name] = _step(q, start, name, True)
    return variants


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class MandrillLeapAndIce(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        # The comparison report can run first in discovery. Its cached room
        # must not hide the opening leap ($88:9D51) from this suite's trace.
        _start.cache_clear()
        cls.addClassCleanup(_start.cache_clear)
        cls.image = asm.load_game("X1")

    def test_leap_then_hit_on_the_choice_and_second_ice_boundaries(self):
        rows, detail, forks = leap_and_freeze(self.image, "ground")
        row = {r[0]: r for r in rows}
        self.assertEqual(row[430][1:8], [7632*256, 930*256+128, -224, 1805, 0, 6, 2])
        self.assertEqual(row[450][1:8], [7632*256, 930*256+128, -224, 1805, 1, 6, 4])
        self.assertEqual(row[451][17:], [6, 7613, 923, 7613, 902, 7613, 944,
                                         7631, 894, 7613, 894, 7649, 894])
        self.assertEqual(detail[451]["store"], [0x88A1BD])
        self.assertEqual(detail[451]["read"], set(range(0x86CFBD, 0x86CFC2)))
        self.assertEqual(sum(r[17] > 3 for r in rows), 49)
        self.assertEqual(row[506][1:8], [7583*256, 930*256+168, -224, -1779, 0, 6, 6])
        self.assertEqual(row[506][14:20], [30, 0, 1, 1, 7583, 963])
        self.assertEqual(row[518][6:9], [6, 8, 32])
        self.assertEqual(detail[550]["request"], [0xDB00, 15, 1, 1, 14, 0, 1])
        self.assertEqual(detail[550]["head"], [7592, 927, 0xBF6C, 2])
        self.assertEqual(detail[550]["choices"], [(0x88A37D, 6), (0x889E0D, 10)])
        self.assertEqual(row[550][6:12], [10, 0, 0, 59, 29, 10])
        self.assertEqual(row[551][6:12], [10, 4, 60, 58, 29, 5])
        self.assertEqual(row[611][7:10], [4, 0, 0])
        self.assertEqual(row[612][7:10], [6, 0, 0])
        self.assertEqual(row[624][7:9], [8, 30])
        self.assertEqual(row[624][15], 16)
        self.assertEqual(row[654][6:9], [6, 0, 0])
        checks = second_checks(forks)
        empty, no_header = checks["empty"]
        self.assertEqual(no_header["request"], [0xC0FF, 0, 0, 0, 0, 0, 0])
        self.assertEqual(empty[6:11], [6, 0, 0, 0, 32])
        pellet, buster = checks["buster"]
        self.assertEqual(buster["request"], [0xDC00, 1, 1, 1, 0, 0, 1])
        self.assertEqual(buster["head"], [7592, 927, 0xBE1D, 2])
        self.assertEqual(pellet[6:11], [6, 0, 0, 59, 31])
        for t, state, latch, guarded in (
                (609, [10, 4, 2, 0, 29, 5], 1, False),
                (610, [10, 4, 1, 59, 26, 10], 1, True),
                (653, [10, 8, 1, 59, 26, 10], 1, True),
                (654, [10, 0, 0, 59, 26, 10], 0, True)):
            result, d = checks[f"again{t}"]
            self.assertEqual(d["request"], [0xDA00, 15, 1, 1, 14, 0, 1])
            self.assertEqual(d["head"], [7592, 927, 0xBF6C, 2])
            self.assertEqual(d["weapon"], 8)
            self.assertEqual(result[6:12], state)
            self.assertEqual((d["latch"], d["guarded"]), (latch, guarded))
            self.assertEqual(d["choices"], detail[550]["choices"] if t == 654 else [])
        # Follow the exact re-entry once. The latch is set on the next visit.
        q = deepcopy(forks[654])
        _step(q, 654, "again654", True)
        next_row, data = _step(q, 655, weapons=True)
        self.assertEqual((next_row[7:10], data["latch"]), ([4, 60, 58], 1))

    def test_charged_request_has_a_distinct_column_and_debit(self):
        rows, detail, _ = leap_and_freeze(self.image, "charged")
        self.assertEqual(detail[550]["request"], [0xDA80, 24, 1, 1, 23, 0, 1])
        self.assertEqual(detail[550]["head"], [7592, 927, 0xC020, 2])
        self.assertEqual((detail[550]["column"], detail[550]["weapon"]), (23, 8))
        self.assertEqual(detail[550]["choices"], [(0x88A37D, 6), (0x889E0D, 10)])
        self.assertEqual(rows[550-FIRST][6:12], [10, 0, 0, 59, 28, 10])
        self.assertEqual(rows[-1][6:12], [6, 0, 0, 0, 28, 10])

    def test_midair_hit_counts_fall_and_waits_for_floor(self):
        rows, detail, forks = leap_and_freeze(self.image, "air")
        row = {r[0]: r for r in rows}
        self.assertEqual(detail[459]["head"], [7592, 837, 0xBF6C, 2])
        self.assertEqual(detail[460]["head"][:3], [7600, 837, 0xBF6C])
        self.assertEqual(row[459][10], 32)
        self.assertEqual(row[460][1:11], [1951552, 223678, -224, 1165, 1, 10, 0, 0, 59, 29])
        self.assertEqual(row[461][1:11], [1951552, 223678, 0, 0, 1, 10, 2, 60, 58, 29])
        self.assertEqual(detail[462]["store"], [0x88A2A6])
        self.assertEqual(detail[462]["read"], set(range(0x86CFBD, 0x86CFC1)))
        self.assertEqual(row[482][1:11], [1951552, 238206, 0, -1344, 0, 10, 4, 39, 37, 29])
        self.assertEqual(row[482][14:20], [30, 0, 1, 1, 7623, 960])
        self.assertEqual(row[522][7:9], [6, 0])
        self.assertEqual(row[534][15], 16)
        self.assertEqual(row[564][6:9], [6, 0, 0])
        # Synthetic zero tests the saturated countdown before landing.
        q = deepcopy(forks[462])
        q.put(B+52, 0)
        for t in range(462, 484):
            r, _ = _step(q, t, weapons=True)
            self.assertEqual(r[8], 0)
            self.assertEqual(r[7], 2 if t < 482 else 4 if t == 482 else 6)
