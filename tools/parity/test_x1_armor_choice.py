"""Compare X1 actor $32 and $67 decisions at the active dispatcher.

The caller's action offset, player distance, readiness, HP and seed are inputs.
Stop on return to the dispatcher before movement and projectile collision.
"""
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x1_bank83_riders import ACTOR, actor, select, visit


DISPATCH = {0x32: 0x83CFB4, 0x67: 0x83E866}


def next_seed(seed):
    high = (seed * 3 >> 8) & 255
    return high * 256 + ((high + seed) & 255)


def action(p, kind):
    """Return after JSR (table,X). The slot's +2 is an offset in bytes."""
    select(p, ACTOR)
    pc = DISPATCH[kind]
    p.run(pc, stop=(pc + 5,))


def decision(image, kind, dx, hp, seed, ready, *, step=0, flags=0, face=0):
    p = Probe(image, db=0x86, d=ACTOR)
    actor(p, ACTOR, kind, 400 * 256 + 255, 414 * 256)
    # Both init paths install group $52. Supply the active action after arrival.
    p.put(ACTOR + 1, 2)
    p.put(ACTOR + 2, 4 if kind == 0x32 else 0)
    p.put(ACTOR + 3, step)
    p.put(ACTOR + 0x10, flags)
    p.put(ACTOR + 0x16, 0x52)
    p.put(ACTOR + 0x33, face)
    p.put(0x1F7A, 0 if kind == 0x32 else 9)
    p.put(0x0BAD, 400 + dx, 2)
    p.put(0x0BCF, hp)
    p.put(0x0BA6, seed, 2)
    p.put(0x0C26, ready)
    action(p, kind)
    return p


class ArmorChoice(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def assert_action(self, p, kind, expected, seed, count):
        for _ in range(count):
            seed = next_seed(seed)
        self.assertEqual((DISPATCH[kind] + 5, ACTOR, 0x86, 8, 8, 0x1FF),
                         (p.pc, p.d, p.db, p.m, p.ix, p.s))
        self.assertEqual((expected, seed, count),
                         (p.word(ACTOR + 2), p.word(0x0BA6), p.trace.count(0x849086)))

    def test_selector_setup_and_reentry(self):
        for kind in DISPATCH:
            q = Probe(self.image, db=0x86)
            actor(q, ACTOR, kind, 400 * 256, 414 * 256)
            q.put(0x1F7A, 0 if kind == 0x32 else 9)
            visit(q, 0)
            self.assertEqual(0x52, q.byte(ACTOR + 0x16))
            for step in (0, 1):
                for dx in (-1, 0, 1):
                    p = decision(self.image, kind, dx, 7, 1, 0x7F, step=step, flags=0x40)
                    self.assert_action(p, kind, 8 if kind == 0x32 else 4, 1, 1)
                    self.assertEqual((not step, not step, (not step and dx >= 0) * 64),
                                     (0x83CB05 in p.trace, 0x848F07 in p.trace, p.byte(ACTOR + 0x33)))
                    self.assertEqual(not step and kind == 0x32, 0x83D0E9 in p.trace)
                    self.assertEqual(0x40, p.byte(ACTOR + 0x10))

    def test_near_and_middle_include_equal_x_but_exclude_32_and_160_respectively(self):
        for kind, hp_gate, punch, jump, walk, dash, retreat in (
                (0x32, 4, 8, 10, 6, 14, 24), (0x67, 7, 4, 6, 2, 10, 20)):
            for dx in (-159, -32, -31, 0, 31, 32, 159):
                near = abs(dx) < 32
                for seed in range(8):
                    override = near and seed in (0, 3, 4)
                    for hp in (hp_gate - 1, hp_gate, 0x80 | (hp_gate - 1), 0x80 | hp_gate):
                        p = decision(self.image, kind, dx, hp, seed, 1)
                        if near:
                            expected = jump if override else retreat if hp & 127 < hp_gate else punch
                        else:
                            expected = walk if seed in (2, 7) else dash
                        self.assert_action(p, kind, expected, seed, 1)
                        self.assertEqual(128 * override, p.byte(ACTOR + 0x10))
                        self.assertEqual(dx >= 0, bool(p.byte(ACTOR + 0x33)))

    def test_far_even_draw_reverses_the_middle_table_choice(self):
        seeds = {}
        for seed in range(65536):
            first = next_seed(seed)
            if not first & 1:
                seeds.setdefault(next_seed(first) & 7, seed)
            if len(seeds) == 8:
                break
        self.assertEqual(set(range(8)), set(seeds))
        for kind, hp_gate, combo, retreat, walk, dash in (
                (0x32, 4, 38, 24, 6, 14), (0x67, 7, 24, 20, 2, 10)):
            for dx in (-160, 160):
                for hp in (hp_gate - 1, hp_gate):
                    p = decision(self.image, kind, dx, hp, 1, 0)
                    self.assert_action(p, kind, combo if hp >= hp_gate else retreat, 1, 1)
                    for index, seed in seeds.items():
                        p = decision(self.image, kind, dx, hp, seed, 0)
                        self.assert_action(p, kind, dash if index in (2, 7) else walk, seed, 2)

    def test_player_bit_overrides_every_decision_after_both_random_calls(self):
        for kind, ready_action, suffix in ((0x32, 26, 0x83D755), (0x67, 22, 0x83EEC3)):
            for dx in (31, 32, 160):
                for hp in (3, 7):
                    for seed in (0, 1, 2):
                        p = decision(self.image, kind, dx, hp, seed, 0x81)
                        self.assert_action(p, kind, ready_action, seed, 2 if dx == 160 and not seed & 1 else 1)
                        self.assertEqual(0x81, p.byte(0x0C26))
                        self.assertLess(p.trace.index(suffix), len(p.trace) - 4)
                        self.assertEqual(128 * (dx == 31 and seed == 0), p.byte(ACTOR + 0x10))
                        self.assertNotIn(0x849086, p.trace[p.trace.index(suffix):])


if __name__ == "__main__":
    unittest.main()
