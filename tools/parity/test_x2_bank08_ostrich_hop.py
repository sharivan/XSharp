"""X2 USA Overdrive Ostrich interrupted hop probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_bank07_08_crab_ostrich import charge
from test_x2_boss_victory import BODY, SHOT, clear_queues, receiver


def snapshot(p):
    def b(off):
        return p.byte(BODY + off)

    def w(off):
        return p.word(BODY + off)

    def signed(off):
        return (w(off) ^ 0x8000) - 0x8000

    return dict(action=b(2), phase=b(3), flags=b(15), timer=b(52), hit=b(53), hop=b(54), hop_count=b(55), flight=b(47),
                hp=b(39), right=bool(b(17) & 64), row=b(40), mask=b(59), box=w(32), display=b(14),
                vx=signed(26), vy=signed(28), land=b(43), x256=256 * w(5) + b(4), y256=256 * w(8) + b(7),
                player_x=p.word(0x09DD), player_y=p.word(0x09E0), p_hp=p.byte(0x09FF),
                immune=p.byte(0x0A62), seed=p.word(0x09D6))


def _dispatch(p, t, *, launch=False, clear=False):
    p.d = BODY
    p.p |= M | X
    clear_queues(p)
    p.put(0x09CC, t)
    if t == 44:
        # Align a previously initialized Crystal Hunter with the pre-move body.
        p.put(SHOT + 5, p.word(BODY + 5), 2)
        p.put(SHOT + 8, p.word(BODY + 8), 2)
    if t == 45:
        # Drop the consumed weapon, then let the HUD clear the pending-HP flag.
        p.put(SHOT, 0, 2)
        p.put(0x1F1F, BODY, 2)
        p.d = 0
        p.p &= ~X
        p.run(0xD748, stop={0xD79E})
        p.d = BODY
        p.p |= M | X
    if 201 <= t <= 233:
        # Supply integer player inputs off the returning volley and clear of the next charge.
        p.put(0x09DD, 6280 - (t - 200), 2)
        p.put(0x09E0, 908 + (t - 200), 2)
    if clear:
        p.put(BODY + 54, 0)
    slot = SHOT + 64
    if launch:
        p.put(0x09E9, 64)
        p.put(0x0A0D, 1)
        p.put(slot, 1, 2)
        p.put(slot + 60, 2)
        p.d = 0
        p.run(0xD0A0, limit=1400)
        p.d = BODY
        p.p |= M | X
    before = snapshot(p)
    shot = slot if launch else SHOT
    projectile = (p.word(shot + 5), p.word(shot + 8), p.word(shot + 32), p.byte(shot + 48))
    division = []
    get_byte = p.byte

    def quotient(addr):
        if addr == 0x064214:
            (a, lo), (b, hi), (c, by) = p.writes[-3:]
            if (a, b, c, by) != (0x064204, 0x064205, 0x064206, 48):
                raise AssertionError("Unexpected division owner")
            dividend = lo + hi * 256
            division.append((dividend, by, dividend // by))
            p.put(0x4214, dividend // by, 2)
        return get_byte(addr)

    p.byte = quotient
    try:
        p.run(0xD211, limit=5000)
    finally:
        del p.byte
    ix = next(item.x for (pc, _), item in p.executed.items() if pc == 0x08E990)
    draws = tuple(value for addr, value in p.writes if addr & 65535 == 0x09D6)
    return dict(t=t, clear=clear, launch=launch, before=before, after=snapshot(p), ix=ix, draws=draws,
                shot=projectile, gate=p.byte(shot + 48), division=division, speed=0x08F644 in p.trace,
                weapon=0x08DA9B in p.trace, touch=0x08D963 in p.trace, shards=p.trace.count(0x08F691))


def _impact(image, seed):
    p = receiver(image, 7, weapon=7, hp=24, dx=78)
    charge(p, 6, True)
    p.put(0x09D6, seed, 2)
    return p


def interrupted_hop_samples(image, seed=0x4567):
    """Stage 7 body turns and three buster controls, with other actors held."""
    p = _impact(image, seed)
    rows = [_dispatch(p, t) for t in range(381)]
    aligned = _dispatch(deepcopy(p), 381, launch=True)
    cleared = _dispatch(deepcopy(p), 381, launch=True, clear=True)
    rows.append(_dispatch(p, 381))
    delayed = _dispatch(p, 382, launch=True)
    return rows, (aligned, cleared, delayed)


def recoil_samples(image, seed=0x4567, *, clear_flight=False, last=381):
    """Repeat the interruption with the ordinary type-one pass after every body visit.

    clear_flight removes the extra floor-probe restriction on recoil entry.
    No other actor families move. The final buster uses the same integer origin.
    """
    p = _impact(image, seed)
    rows = []
    for t in range(last + 1):
        if clear_flight and t == 45:
            p.put(BODY + 47, 0)
        row = _dispatch(p, t, launch=t == 381)
        # The allocator uses the low byte as an activity flag, but searches
        # both header bytes when claiming a slot.
        slots = [d for d in range(0x1818, 0x1D18, 32) if p.byte(d)]
        row["allocated"] = tuple((d, p.byte(d + 10), p.byte(d + 11)) for d in slots if not p.byte(d + 1))
        p.d = 0
        p.p |= M | X
        p.run(0xCF2F, stop={0xCF3C}, limit=10000)
        row["effect_draws"] = tuple(value for addr, value in p.writes if addr & 65535 == 0x09D6)
        row["effect_seed"] = p.word(0x09D6)
        row["particles"] = tuple((d, p.byte(d + 22), p.byte(d + 23), p.word(d + 26), p.word(d + 28))
                                 for d in slots if p.byte(d) and p.byte(d + 10) == 0x37)
        rows.append(row)
    return rows


def windup_samples(image, offsets=range(-40, 41)):
    """First prelaunch visit after facing has been chosen. Positive offsets lie ahead."""
    for action in (4, 6):
        for right in (False, True):
            base = Probe(image, db=6, d=BODY)
            base.put(BODY, 1)
            base.put(BODY + 10, 53)
            base.run(0xDA22)
            base.put(BODY + 5, 6184, 2)
            base.put(BODY + 8, 908, 2)
            base.put(BODY + 18, 4)
            base.put(BODY + 32, 0xCF06, 2)
            base.put(BODY + 39, 24)
            base.put(0x1E5D, 6056, 2)
            base.put(0x1E60, 812, 2)
            base.put(0x09D9, 2)
            base.put(0x09FF, 16)
            base.put(0x1F22, 2)
            charge(base, action, right)
            _dispatch(base, 0)
            for dx in offsets:
                p = deepcopy(base)
                p.put(0x09DD, 6184 + (dx if right else -dx), 2)
                yield dict(dx=dx, **_dispatch(p, 1))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08OstrichHop(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_launch_speed_rows_restore_only_the_accumulator_width(self):
        speeds = (896, 896, 896, 856, 856, 816, 816, 776, 776)
        for hp in range(1, 33):
            for right in (False, True):
                p = self.probe(BODY)
                p.put(BODY + 39, hp)
                p.put(BODY + 40, 255)
                p.put(BODY + 17, 0x40 if right else 0)
                p.put(BODY + 28, 65535, 2)
                p.run(0x08F644)
                speed = speeds[hp // 4] * (1 if right else -1)
                self.assertEqual((8, 16, 2 * (hp // 4), speed & 65535, 0),
                                 (p.m, p.ix, p.x, p.word(BODY + 26), p.word(BODY + 28)))

    def test_run_and_hop_use_different_body_boxes_before_either_marker(self):
        for row in windup_samples(self.image, (-22, -21, -18, -17, 0, 17, 18, 30, 35, 36)):
            with self.subTest(dx=row["dx"], action=row["before"]["action"], right=row["before"]["right"]):
                run = row["before"]["action"] == 4
                expect = -17 <= row["dx"] <= 35 if run else -21 <= row["dx"] <= 17
                state = row["after"]
                self.assertEqual((0xCF06, 4, 0xCF10 if run else 0xCF06, 0, 0, 0),
                                 (row["before"]["box"], state["phase"], state["box"], state["vx"],
                                  state["mask"], state["row"]))
                self.assertEqual((expect, 140 if expect else 16), (row["touch"], state["p_hp"]))

    def test_interrupted_hop_changes_the_next_run_launch_buster_despite_zero_hit_timer(self):
        rows, (aligned, cleared, delayed) = interrupted_hop_samples(self.image)
        self.assertFalse(any(r["touch"] for r in rows))
        self.assertEqual([43, 381], [r["t"] for r in rows if r["ix"] == 16])
        self.assertEqual([43, 381], [r["t"] for r in rows if r["speed"]])
        self.assertEqual([44], [r["t"] for r in rows if r["weapon"]])
        self.assertEqual([(167, [(111 * 256, 48, 592)])], [(r["t"], r["division"]) for r in rows if r["division"]])
        self.assertEqual([(264, (55,)), (272, (167,)), (280, (248,)), (288, (237,)), (296, (206,)), (319, (115,))],
                         [(r["t"], r["draws"]) for r in rows if r["draws"]])
        self.assertEqual([(127, 5)], [(r["t"], r["shards"]) for r in rows if r["shards"]])
        # These fields are sampled at body return, after both the hit and its timer update.
        fields = ("action", "phase", "hop", "flight", "hp", "hit", "timer", "row", "vx", "vy")
        for t, expected in (
                (43,  (6, 6, 0, 0, 24, 0, 45, 13, 816, 0)),
                (44,  (2, 0, 2, 1, 149, 59, 44, 13, 816, 1216)),
                (45,  (2, 2, 2, 1, 21, 58, 44, 5, -256, -64)),
                (62,  (2, 4, 2, 0, 21, 41, 65, 5, -256, 0)),
                (103, (2, 4, 2, 0, 21, 0, 24, 5, -256, 0)),
                (127, (10, 0, 2, 0, 21, 59, 0, 5, -256, 0)),
                (167, (10, 6, 2, 0, 21, 19, 0, 5, 592, 1805)),
                (196, (10, 8, 2, 0, 21, 0, 0, 13, 592, -51)),
                (233, (10, 10, 2, 0, 21, 0, 0, 13, 592, -51)),
                (257, (10, 12, 2, 0, 21, 0, 0, 13, 592, -1587)),
                (318, (0, 0, 2, 0, 21, 0, 0, 13, 592, -1587)),
                (319, (4, 0, 2, 0, 21, 0, 0, 13, 592, -1587)),
                (320, (4, 2, 2, 0, 21, 0, 45, 13, 0, 0)),
                (339, (4, 4, 2, 0, 21, 0, 45, 13, 0, 0)),
                (340, (4, 4, 2, 0, 21, 0, 45, 0, 0, 0)),
                (380, (4, 4, 2, 0, 21, 0, 45, 0, 0, 0)),
                (381, (4, 6, 2, 0, 21, 0, 45, 5, -816, 0))):
            self.assertEqual(expected, tuple(rows[t]["after"][k] for k in fields), t)
        self.assertTrue(all(r["after"]["hop"] == 2 for r in rows[44:]))
        for row in (aligned, cleared, delayed):
            self.assertEqual((6272, 935, 0xB5DA, 0), row["shot"])
            self.assertEqual((True, 1, False), (row["weapon"], row["gate"], row["touch"]))
            self.assertEqual((1610688, 235791, 6247, 941, 16, 0, 0),
                             tuple(row["before"][k] for k in ("x256", "y256", "player_x", "player_y",
                                                             "p_hp", "immune", "hit")))
        self.assertEqual(aligned["before"] | {"hop": 0}, cleared["before"])
        self.assertEqual([(381, 16, 5, 149, 0), (381, 16, 13, 148, 59), (382, 8, 13, 148, 59)],
                         [(r["t"], r["ix"], r["after"]["row"], r["after"]["hp"], r["after"]["hit"])
                          for r in (aligned, cleared, delayed)])

    def test_freeze_palette_follower_and_fragments_have_independent_clocks(self):
        p = _impact(self.image, 0x4567)
        # The receiver fixture omits the object loader. Supply its palette
        # assignment once and retain the live row through all actor passes.
        p.put(0x7F834D, 8)
        p.put(BODY + 17, (p.byte(BODY + 17) & 0xF1) | 8)
        p.put(BODY + 51, 8)
        follower = 0x1838
        slots = range(0x1818, 0x1D18, 32)
        for t in range(142):
            row = _dispatch(p, t)["after"]
            tint = p.byte(BODY + 17) & 14
            if 45 <= t < 127:
                self.assertEqual(8 if t == 103 else 12, tint, t)
            if 127 <= t:
                self.assertEqual(0 if t & 2 else 8, tint, t)
            if t == 44:
                self.assertEqual([0x20, 0x21], [p.byte(0x09A2 + i) for i in range(0, p.byte(0x09D3), 2)])
            if t == 45:
                self.assertEqual((36, 4, 106), tuple(p.byte(follower + i) for i in (10, 11, 17)))
                self.assertEqual((1583664, 231296, -256, -64),
                                 tuple(row[k] for k in ("x256", "y256", "vx", "vy")))
            if t == 62:
                self.assertEqual((4, 65), (row["phase"], row["timer"]))
            if t == 127:
                shards = [d for d in slots if p.byte(d) and not p.byte(d + 1) and p.byte(d + 10) == 0x37]
                self.assertEqual([0x1818, 0x1858, 0x1878, 0x1898, 0x18B8], shards)
                self.assertEqual([0x8E, 0x8E, 0x8F, 0x8F, 0x8F], [p.byte(d + 11) for d in shards])
                self.assertEqual([0x6C] * 5, [p.byte(d + 17) for d in shards])
            p.d = 0
            p.p |= M | X
            p.run(0xCF2F, stop={0xCF3C}, limit=10000)
            if 45 <= t < 141:
                age = t - 45
                self.assertEqual((1, 4, 10, 96 - age, (57, 57, 56, 56, 56, 56, 55, 55)[age % 8]),
                                 (p.byte(follower), p.byte(follower + 11), p.byte(follower + 17),
                                  p.byte(follower + 26), p.byte(follower + 23) & 127), t)
            if t == 127:
                self.assertEqual(10, sum(addr & 65535 == 0x09D6 for addr, _ in p.writes))
        self.assertEqual(0, p.byte(follower))

    def test_recoil_side_halts_horizontal_only_in_the_absence_of_floor(self):
        base = receiver(self.image, 7, hp=24, dx=78)
        # Real stage 7 samples. The mixed side+floor branch preserves horizontal velocity.
        for x, flags, end_x, end_y, vx, vy, phase in (
                (6200, 5, 6195, 933, -256, 0, 4),
                (6276, 6, 6290, 921, -256, 0, 4),
                (6340, 2, 6354, 940, 0, -64, 2)):
            p = deepcopy(base)
            for off, value in ((2, 0x0202), (5, x), (8, 940), (26, -256), (28, 0),
                               (30, 64), (32, 0xCF06), (43, 0), (47, 1)):
                p.put(BODY + off, value, 2)
            p.put(BODY + 17, 0x66)
            p.run(0x08F01F, stop={0x08F04D}, limit=2500)
            self.assertEqual((flags, end_x, end_y, vx & 65535, vy & 65535, phase),
                             (p.byte(BODY + 43), p.word(BODY + 5), p.word(BODY + 8),
                              p.word(BODY + 26), p.word(BODY + 28), p.byte(BODY + 3)))

    def test_recoil_releases_five_small_slot_requests_even_when_the_pool_is_exhausted(self):
        for capacity in range(6):
            p = self.probe(BODY)
            p.put(BODY + 2, 0x0402, 2)
            p.put(BODY + 5, 6169, 2)
            p.put(BODY + 8, 941, 2)
            p.put(BODY + 17, 0x66)
            p.put(BODY + 19, 6)
            p.put(BODY + 52, 1)
            for i in range(40):
                d = 0x1818 + 32 * i
                if i >= capacity:
                    p.put(d + 1, 1)
                p.put(d + 4, 31)
                p.put(d + 7, 32)
                p.put(d + 12, 0xAABB, 2)
            p.run(0x08F051, limit=4000)
            self.assertEqual((5, 5, capacity), tuple(p.trace.count(pc) for pc in (0x08F691, 0xDA97, 0x08F69A)))
            self.assertEqual((10, 60, 0, 0x6C, 8, 8),
                             (p.word(BODY + 2), p.byte(BODY + 53), p.byte(BODY + 52),
                              p.byte(BODY + 17), p.m, p.ix))
            for i in range(40):
                d = 0x1818 + 32 * i
                if i < capacity:
                    self.assertEqual((1, 0x8E37 if i < 2 else 0x8F37, 0x6C, 6169, 941, 31, 32, 0xAA00),
                                     (p.word(d), p.word(d + 10), p.byte(d + 17), p.word(d + 5), p.word(d + 8),
                                      p.byte(d + 4), p.byte(d + 7), p.word(d + 12)))
                else:
                    self.assertEqual((256, 0, 0xAABB), (p.word(d), p.word(d + 10), p.word(d + 12)))

    def test_recoil_keeps_the_flight_gate_and_ordinary_children_shift_the_choice(self):
        live = recoil_samples(self.image)
        no_flight = recoil_samples(self.image, clear_flight=True, last=127)
        self.assertEqual(live[44], no_flight[44])
        for rows, t, x, y in ((live, 62, 1579312, 240896), (no_flight, 61, 1579568, 241024)):
            contact = rows[t]["after"]
            self.assertEqual((4, 65, 4, 0, 2, x, y), tuple(contact[k] for k in
                             ("phase", "timer", "land", "flight", "hop", "x256", "y256")))
            self.assertEqual((0, 2), (rows[t - 1]["after"]["land"], rows[t - 1]["after"]["phase"]))
            self.assertEqual(5, rows[t + 65]["shards"])
        self.assertEqual((1, 1, 0), tuple(live[t]["after"]["flight"] for t in (45, 61, 62)))
        self.assertEqual(((0x1818, 36, 0),), live[44]["allocated"])
        self.assertEqual(((0x1838, 36, 4),), live[45]["allocated"])
        self.assertEqual(((0x1818, 55, 142), (0x1858, 55, 142), (0x1878, 55, 143),
                          (0x1898, 55, 143), (0x18B8, 55, 143)), live[127]["allocated"])
        self.assertEqual(((0x1818, 73, 186, 384, 640), (0x1858, 73, 186, 64896, 1280),
                          (0x1878, 73, 187, 512, 1024), (0x1898, 73, 187, 65280, 1408),
                          (0x18B8, 73, 187, 384, 768)), live[127]["particles"])
        # A second seed keeps the next choice on Run, including all ten shard draws.
        alternate = recoil_samples(self.image, 0x457F)
        for rows, choices, effect_seed, later, retirement, action, hop, response, weapon, hp in (
                (live, (55, 167, 248, 237, 206, 115, 99, 52, 167, 1), 0x5A01,
                 (15, 57, 183, 51, 167, 4), (184, 188, 195, 199, 208), 6, 0, 13, False, 21),
                (alternate, (79, 191, 17, 7, 233, 145, 138, 118, 59, 138), 0x4F8A,
                 (120, 67, 164, 200, 54, 128), (181, 184, 184, 188, 199), 4, 2, 5, True, 149)):
            self.assertEqual([(127, choices)], [(r["t"], r["effect_draws"]) for r in rows if r["effect_draws"]])
            self.assertEqual(effect_seed, rows[127]["effect_seed"])
            self.assertEqual(list(zip((264, 272, 280, 288, 296, 319), later)),
                             [(r["t"], value) for r in rows for value in r["draws"]])
            self.assertEqual(retirement, tuple(t for t in range(128, 382)
                             for _ in range(len(rows[t - 1]["particles"]) - len(rows[t]["particles"]))))
            self.assertEqual(action, rows[319]["after"]["action"])
            final = rows[381]
            after = final["after"]
            self.assertEqual((16, hop, response, weapon, hp, 0), (final["ix"], after["hop"], after["row"],
                                                                 final["weapon"], after["hp"], after["hit"]))


if __name__ == "__main__":
    unittest.main()
