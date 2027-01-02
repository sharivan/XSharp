"""Action $36, the first Flame Mammoth landing and two independent wall senders.

Each t is one body visit, not an emulator frame. Reuse the stage 04 entrance
and terrain. The player joins on t210. From there on the Mammoth rows use a
fixed camera, the real input mapper, a bounded player dispatch, the enemy
walker and the player's final terrain pass. No actor step, ground contact,
position or animation marker is injected after the join. Queue consumption,
the camera and peripheral checks outside these windows are not modelled.
"""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, Z
from test_x1_bank81_successors import player_probe
from test_x1_bank82_successors import motion, select
from test_x1_boss_victory import B, CASES, P, _opening, _queue_reset
from test_x1_stage_admission import STOP

LIMITS = (*STOP, 0x81816B, 0x849D07, 0x8087A2)
FIRST, FINAL = 285, 349
GATES = (0, 1, 29, 30)


def _check(condition, why):
    if not condition:
        raise ValueError(why)


def _room(image, *, x=7879, y=687):
    p = deepcopy(_opening(image, 4)[0])
    q = player_probe(image)
    for address in range(P, P + 0x90):
        p.put(address, q.byte(address))
    p.put(P, 1)
    for off, value in ((5, x), (8, y), (0x22, x), (0x24, y)):
        p.put(P + off, value, 2)
    for off, value in ((0x2B, 4), (0x69, 64), (0x2F, 0)):
        p.put(P + off, value)
    for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)
    return p


def _one(p, t, raw=0, *, actors=True):
    _queue_reset(p, t)
    select(p, 0)
    p.put(0xA7, raw, 2)
    p.run(0x80E559)
    p.put(P + 0x22, p.word(P + 5), 2)
    p.put(P + 0x24, p.word(P + 8), 2)
    select(p, P)
    p.run(0x818136, stop=(0x818167, *LIMITS), limit=8000)
    _check((p.pc, p.s, p.d, p.db) == (0x818167, 0x1FF, P, 0x86), f"Player {t} at {p.pc:06X}")
    actions = frozenset(p.trace)
    select(p, 0)
    p.run(0x80D267 if actors else 0x80D274, stop=(0x80D285, *LIMITS), limit=45000)
    _check((p.pc, p.s, p.db) == (0x80D285, 0x1FF, 0x86), f"Actor or terrain {t} at {p.pc:06X}")
    return actions


@lru_cache(maxsize=1)
def _airborne(image):
    p = _room(image)
    _check((p.word(0x1E4D), p.word(0x1E50), p.word(0xBA6)) == (7807, 656, 0x1234), "Room fixture")
    for t in range(CASES[4][2], FIRST):
        _one(p, t, 0x100 if 232 <= t < 273 else 0)
    _check(motion(p, B) == (7890 * 256 + 192, 668 * 256 + 130, -480, -1357)
           and p.byte(B + 3) == 6 and not p.byte(B + 0x3A), "Last falling sample")
    _check((motion(p, P), p.byte(P + 0x2B), p.byte(P + 2)) ==
           ((7971 * 256 + 232, 687 * 256, 0, 0), 4, 0), "Player outside the body")
    return p


def check_floor(image):
    """Verify the managed belt strip and the free space over its sampled part."""
    p = deepcopy(_airborne(image))
    for y in range(624, 705, 16):
        for x in range(7808, 8065 if y == 704 else 8032, 16):
            select(p, B)
            p.put(B + 5, x, 2)
            p.put(B + 8, y, 2)
            p.put(B + 0x29, 0, 2)
            p.run(0x8490A0)
            _check(p.a & 255 == (0x38 if y == 704 else 0), f"Material at {x}, {y}")


def mammoth_stun(image, gate=0, *, jump=False):
    """End-of-visit rows. Only nonzero gates supply $1F0C before release."""
    _check(gate in GATES and not (jump and gate), "Use the documented controls")
    p = deepcopy(_airborne(image))
    rows = []
    for t in range(FIRST, FINAL + 1):
        if gate and t in (FIRST, FIRST + gate):
            p.put(0x1F0C, int(t == FIRST))
        pcs = _one(p, t, 0x8000 if jump and t == FIRST else 0)
        _check(0x87971B in p.trace and 0x819D5D in p.trace, f"Lost actor or floor at {t}")
        _check((0x84A008 in p.trace) == (0x879732 in p.trace), f"Unexpected sender at {t}")
        x, y, vx, vy = motion(p, P)
        bx, by, _, _ = motion(p, B)
        rows.append(dict(t=t, step=p.byte(B + 3), offer=p.byte(B + 0x3A), bx=bx, by=by,
                         sent=int(0x84A008 in p.trace), x=x, y=y, vx=vx, vy=vy,
                         action=p.byte(P + 2), sub=p.byte(P + 3), count=p.byte(P + 0x85),
                         bit=p.byte(P + 0x87) >> 7, marker=p.byte(P + 0x0F),
                         image=p.byte(P + 0x17) & 0x7F,
                         blocked=p.byte(P + 0x8A), prior=p.byte(P + 0x5E), floor=p.byte(P + 0x2B),
                         advance=int(0x828174 in pcs), dec=int(0x8192BE in pcs),
                         dispatch=int(0x81923F in pcs), release=int(0x8192C6 in pcs)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class PlayerStagger(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_managed_floor_strip_uses_the_stage_04_belt(self):
        check_floor(self.image)

    def test_stagger_images_from_entry_through_the_last_ground_wait(self):
        rows = mammoth_stun(self.image)
        expected = [0x33] * 2 + [0x34] * 3 + [0x4B] * 26
        # $81:929D also advances $4C on the landing visit.
        expected += ([0x4B, 0x4C, 0x4C, 0x4B] * 8)[:30]
        self.assertEqual([r["image"] for r in rows if r["bit"]], expected)

    def test_first_landing_sets_then_waits_for_two_independent_edges(self):
        rows = mammoth_stun(self.image)
        by = {r["t"]: r for r in rows}
        self.assertEqual([r["t"] for r in rows if r["sent"]], [285])
        self.assertEqual([r["t"] for r in rows if r["dispatch"]], list(range(286, 348)))
        self.assertEqual([r["t"] for r in rows if r["dec"]], list(range(318, 348)))
        self.assertEqual([r["t"] for r in rows if r["release"]], [347])
        for t, r in by.items():
            self.assertEqual(r["action"], 0x36 if t <= 346 else 0)
            self.assertEqual(r["bit"], int(286 <= t <= 346))
            self.assertEqual(r["count"], min(30, max(0, 347 - t)))
        self.assertEqual([(by[t]["sub"], by[t]["marker"], by[t]["vy"]) for t in (285, 286, 290, 291, 292)],
                         [(0, 0, 0), (8, 0, 512), (8, 128, 512), (4, 128, 864), (4, 128, 800)])
        self.assertTrue(all(r["advance"] == int(292 <= r["t"] <= 317) for r in rows if r["dispatch"]))
        self.assertEqual([(by[t]["prior"], by[t]["floor"], by[t]["sub"]) for t in (286, 316, 317, 347, 348)],
                         [(4, 0, 8), (0, 4, 4), (4, 4, 6), (4, 4, 0), (4, 4, 2)])
        self.assertEqual(min((r["y"], r["t"]) for r in rows), (665 * 256 + 224, 304))
        self.assertEqual([(by[t]["x"], by[t]["vx"], by[t]["vy"]) for t in (292, 317, 347)],
                         [(7971 * 256 + 222, -138, 800), (7959 * 256 + 100, -138, -800),
                          (7974 * 256 + 100, -138, -800)])

    def test_one_jump_on_the_landing_visit_reaches_the_airborne_branch(self):
        rows = mammoth_stun(self.image, jump=True)
        by = {r["t"]: r for r in rows}
        self.assertEqual([r["t"] for r in rows if r["sent"]], [285])
        self.assertEqual([(by[t]["sub"], by[t]["prior"], by[t]["floor"], by[t]["vy"])
                          for t in (285, 286, 302, 303, 306, 307)],
                         [(0, 4, 0, 0x553), (2, 0, 0, 512), (2, 0, 4, -512),
                          (4, 4, 0, 192), (4, 0, 4, 0), (6, 4, 4, -64)])
        self.assertEqual([r["t"] for r in rows if r["dec"]], list(range(308, 338)))
        self.assertEqual([r["t"] for r in rows if r["release"]], [337])
        self.assertFalse(any(r["sub"] == 8 for r in rows))

    def test_first_last_and_expired_offers_with_a_supplied_input_gate(self):
        for gate in GATES[1:]:
            rows = mammoth_stun(self.image, gate)
            self.assertEqual([r["blocked"] for r in rows], [1] * gate + [0] * (len(rows) - gate))
            self.assertEqual([r["offer"] for r in rows], list(range(29, 29 - gate, -1)) + [0] * (len(rows) - gate))
            self.assertEqual([(r["t"], r["count"]) for r in rows if r["sent"]],
                             [(FIRST + gate, 30 - gate)] if gate < 30 else [])
            self.assertEqual([r["t"] for r in rows if r["dec"]], list(range(318 + gate, 348)))
            self.assertEqual([r["t"] for r in rows if r["release"]], [347] if gate < 30 else [])
            self.assertTrue(all((r["action"] == 0x36) == (gate < 30 and FIRST + gate <= r["t"] < 347)
                                for r in rows))

    def test_two_wall_senders_see_different_contact_sources(self):
        # Synthetic contact snapshots, no Mandrill or D-Rex room simulation.
        for prior, current, mandrill, rex in ((1, 0, 32, 0), (0, 2, 0, 30), (5, 5, 32, 0),
                                              (0, 4, 0, 0), (3, 3, 32, 30)):
            for source, expected in ((0x88A146, mandrill), (0x88C1AC, rex)):
                for lock, bit in ((0, 0), (1, 0), (8, 0), (0, 0x80)):
                    p = player_probe(self.image)
                    p.put(P + 0x5E, prior)
                    p.put(P + 0x2B, current)
                    p.put(P + 0x8A, lock)
                    p.put(P + 0x87, bit)
                    select(p, B)
                    p.run(source)
                    timer = 0 if lock or bit else expected
                    self.assertEqual((p.byte(P + 0x85), p.word(P + 2), 0x84A008 in p.trace),
                                     (timer, 0x36 if timer else 0, bool(timer)))

    def test_side_gates_do_not_select_the_boss_facing_or_a_single_wall(self):
        for facing in (0, 0x40):
            for side in (1, 2):
                for ground in (0, 4):
                    for source in (0x88A146, 0x88C1AC):
                        p = player_probe(self.image)
                        p.put(B + 0x0A, facing)
                        p.put(B + 0x33, 1)
                        p.put(B + 3, 4)
                        p.put(P + 0x5E, side | ground)
                        p.put(P + 0x2B, side | ground)
                        select(p, B)
                        p.run(source)
                        amount = 32 if source == 0x88A146 else 0 if ground else 30
                        self.assertEqual(p.byte(P + 0x85), amount)
                        if source == 0x88C1AC:
                            # The final recovery visit resets the platform
                            # before the side test. It still offers the stun.
                            self.assertEqual((p.byte(B + 3), p.byte(B + 0x33)), (0, 0))

    def test_wall_requests_over_a_supplied_drop_integrate_on_both_contact_visits(self):
        for source, side, timer, x in ((0x88C1AC, 64, 30, 7870 * 256 + 180),
                                       (0x88A146, 0, 32, 7921 * 256 + 76)):
            p = _room(self.image, y=640)
            for offset, value in ((0x2B, 1), (0x5E, 1), (0x69, side)):
                p.put(P + offset, value)
            select(p, B)
            p.run(source)
            self.assertEqual((p.word(P + 2), p.byte(P + 0x85)), (54, timer))
            for t in range(1, 48 + timer):
                pcs = _one(p, t, actors=False)
                self.assertEqual(0x828174 in pcs, 2 <= t <= 47)
                self.assertEqual(0x8192BE in pcs, t >= 48)
                self.assertEqual(p.byte(P + 0x85), min(timer, 47 + timer - t))
                if t in (29, 30, 46, 47):
                    self.assertEqual((p.byte(P + 3), motion(p, P)[3]), {
                        29: (2, -1280), 30: (4, 576), 46: (4, -448), 47: (6, -512)}[t])
            self.assertEqual((motion(p, P)[0], p.word(P + 2)), (x, 0))

    def test_velocity_reader_consumes_five_bytes_at_index_a2_in_both_orientations(self):
        for side in (0, 64):
            p = player_probe(self.image, 0x36)
            p.put(P + 0x69, side)
            p.put(P + 0x1F, 0x12)
            accesses = []
            original = p.byte

            def observe(address):
                if 0x86BA53 <= address <= 0x86BA58:
                    accesses.append((address, p.trace[-1], p.x, p.m, p.ix, p.db))
                return original(address)

            p.byte = observe
            p.run(0x81829C)
            self.assertEqual(accesses, [(0x86BA53 + i, pc, 0xA2, 16 if i < 4 else 8, 8, 0x86)
                                        for i, pc in enumerate((0x819937, 0x819937, 0x819944, 0x819944, 0x81994B))])
            self.assertEqual((motion(p, P)[2:], p.word(P + 0x1E)), ((-138 if side else 138, 512), 0x1240))
            self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, P, 0x86))

    def test_airborne_rebound_is_a_logical_shift_of_the_negated_word(self):
        # Include off-path inputs to distinguish the 16-bit operation from abs(v) / 2.
        for vy in (0, -1, -801, -1280, -32768, 1):
            p = player_probe(self.image, 0x36, 2)
            p.put(P + 0x5E, 4)
            p.put(P + 0x1C, vy, 2)
            p.run(0x81923F, stop=(0x819294,))
            expected = (-vy & 65535) >> 1
            flags = (C if vy & 1 else 0) | (Z if not expected else 0)
            self.assertEqual((p.pc, p.word(P + 0x1C), p.p & (C | N | Z), p.m, p.ix),
                             (0x819294, expected, flags, 8, 8))

    def test_countdown_zero_wraps_and_one_clears_only_the_stagger_bit(self):
        for initial in (0, 1, 2, 128):
            p = player_probe(self.image, 0x36, 6, a=0x4C)
            p.put(P + 0x87, 0xA4)
            p.put(P + 0x85, initial)
            p.put(P + 0x55, 3)
            p.run(0x848F07)
            p.run(0x81923F)
            self.assertEqual(p.byte(P + 0x85), (initial - 1) & 255)
            self.assertEqual((p.byte(P + 0x87), p.word(P + 2), p.byte(P + 0x55), p.byte(P + 0x2F)),
                             (0x24, 0, 0, 0) if initial == 1 else (0xA4, 0x636, 3, 8))


if __name__ == "__main__":
    unittest.main()
