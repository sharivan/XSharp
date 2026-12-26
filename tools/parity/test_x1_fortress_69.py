"""The stage 09 actor $69 resolves the current attack before its own incoming-hit test.

Visits count only the regular actor. The controlled re-entry, clock, first pellet
and effect occupancy isolate the release path from player input and rendering.
"""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_hdma_tables as hdma
from native_probe import X
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import select
from test_x1_boss_victory import B, W, _scan
from test_x1_fortress_victory import SMALL, _launch, _reserve


CONTACT_LIMIT = 0x849D07


def _check(condition, reason):
    if not condition:
        raise ValueError(reason)


@lru_cache(maxsize=1)
def _entry(image):
    """Reach the first ordinary combat visit via the existing progress-two gate."""
    p = foreground(image, 9)
    select(p, B)
    p.put(0x1F7D, 2)
    p.run(0x88D808)
    _check((p.byte(B + 10), p.word(B + 5), p.word(B + 8)) == (0x69, 2864, 1435), "Wrong partner")
    for address, value in ((0x1E4D, 0xB00), (0x1E50, 0x500), (0x1E5E, 0xB00), (0x1E60, 0xB00),
                           (0xBAD, 0xB80), (0xBB0, 0x59C), (0xBC8, 0xA552)):
        p.put(address, value, 2)
    p.put(0xBD3, 4)  # Supplied floor bit.
    p.put(0xBCF, 16)
    for t in range(1, 131):
        _scan(p, t, stop=(CONTACT_LIMIT,))
        _check(p.pc == 0x80D50F and p.byte(B + 1) == (4 if t == 130 else 2), "Unexpected admission")
    _check((p.byte(B + 39), p.word(0x1F0E), p.word(B + 32)) == (0xA0, B, 0xD820), "Meter not ready")
    _reserve(p, SMALL)
    p.put(0xBA6, 0x1357, 2)
    return p


def _impact(image, *, hp=1, dx=0, player_hp=16, delay=0, clock=131, palette=0, saved=0):
    p = deepcopy(_entry(image))
    p.put(B + 0x3A, delay)
    p.put(B + 0x28, 5 if delay else 3)
    if palette or saved:
        p.put(B + 0x11, palette)
        p.put(B + 0x34, saved)
    _launch(p, B, 2862, 1427, 0xD820, hp=hp, dx=dx)
    p.put(0xBCF, player_hp)  # A simultaneous knockout is supplied after weapon launch.
    _scan(p, clock, stop=(CONTACT_LIMIT,))
    return p


def _snapshot(p, age):
    return dict(age=age, present=p.byte(B), phase=p.byte(B + 1), step=p.byte(B + 2),
                timer=p.byte(B + 12), hp=p.byte(B + 39), level=p.byte(B + 59),
                pointer=p.word(B + 20), pose=p.byte(B + 23), marker=p.byte(B + 15),
                queued=p.byte(0xEA), player=p.byte(0xBAA), meter=p.byte(0x1F10),
                hold=(p.byte(0xBD8), p.byte(0x1F0C)), lock=tuple(p.byte(a) for a in (0x1F13, 0x1F14, 0x1F17)),
                cameraRight=p.word(0x1E60), stageEnd=p.byte(0x1F23), progress=p.byte(0x1F7B),
                burst=0x84A4C6 in p.trace, attempt=0x84A462 in p.trace, shake=0x84A333 in p.trace,
                request=(p.word(0), p.word(2)) if 0x84A462 in p.trace else None,
                draws=p.trace.count(0x849086), rng=p.word(0xBA6), flash=0x88E1E8 in p.trace,
                hdma=p.byte(0xAA1), fade=tuple(p.byte(0xCB + i) for i in range(3)))


def _timeline(image, clock):
    p = _impact(image, clock=clock)
    _check(p.pc == 0x80D50F and p.byte(B + 1) == 6, "No lethal hit")
    rows = [_snapshot(p, 0)]
    for age in range(1, 655):
        _scan(p, clock + age, stop=(CONTACT_LIMIT,))
        _check(p.pc == 0x80D50F, "Unexpected device or contact boundary")
        rows.append(_snapshot(p, age))
        if age in (398, 415, 589, 590):
            channels, _ = hdma.display(p)
            _check(channels == ({7: (0x40, 0x32, 0xAD2, 0x7F)} if age < 590 else {}),
                   "Unexpected COLDATA channel")
        if not p.byte(B):
            return rows, p
    raise ValueError("No slot retirement")


def fortress_69_handoff(image, clock=131):
    """Age zero is the impact. Clock supplies the global counter at that visit."""
    return _timeline(image, clock)[0]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class Fortress69(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_first_jump_precedes_the_hit_and_zero_hp_skips_the_entire_receiver(self):
        p = _impact(self.image)
        self.assertEqual((p.word(W + 5), p.word(W + 8), p.word(W + 32)), (2862, 1427, 0xBE1D))
        self.assertEqual((p.word(B + 5), p.word(B + 8), p.word(B + 32)), (2862, 1429, 0xD820))
        self.assertEqual(tuple(asm.read(self.image, 0x86D820, 2)), (0, 254))
        sites = (0x88DD23, 0x88DC93, 0x88DCA7, 0x88DCBC, 0x88DCDF, 0x88DD03)
        self.assertEqual([pc for pc in p.trace if pc in sites], list(sites))
        self.assertEqual((p.byte(B + 1), p.word(B + 2), p.byte(B + 39), p.byte(0xBAA)), (6, 0, 128, 24))
        p = _impact(self.image, hp=0)
        self.assertNotIn(0x88DC97, p.trace)
        self.assertNotIn(0x849B43, p.trace)
        self.assertEqual((p.byte(B + 1), p.word(B + 2), p.byte(0xEA)), (4, 512, 1))

    def test_survival_and_simultaneous_knockout_rejoin_before_contact(self):
        # Comparison stops at a device instruction if player contact reaches it.
        for hp, player, after, bits in ((32, 16, 0x9F, 0), (1, 0, 0x80, 14), (1, 128, 0x80, 14)):
            p = _impact(self.image, hp=hp, player_hp=player, palette=14, saved=6)
            self.assertEqual((p.pc, p.byte(B + 1), p.byte(B + 39), p.byte(B + 17)), (CONTACT_LIMIT, 4, after, bits))
            self.assertEqual((p.byte(B + 58), p.byte(B + 40)), (24, 5))
            self.assertEqual(0x88DCE8 in p.trace, hp > 1)
            self.assertIn(0x88DCEA, p.trace)
            self.assertNotIn(0x88DCCA, p.trace)
        p = _impact(self.image, player_hp=129)
        self.assertEqual((p.byte(B + 1), p.byte(B + 39)), (6, 128))

    def test_delay_one_decrements_without_restoring_row_three_until_next_visit(self):
        for delay, remaining, row in ((24, 23, 5), (1, 0, 5), (0, 0, 3)):
            p = _impact(self.image, dx=-78, delay=delay, palette=0, saved=6)
            self.assertEqual((p.pc, p.byte(B + 39), p.byte(B + 17)), (0x80D50F, 1, 6))
            self.assertEqual((p.byte(B + 58), p.byte(B + 40)), (remaining, row))
            self.assertIn(0x88DCFD, p.trace)
            if delay == 1:
                _scan(p, 132, stop=(CONTACT_LIMIT,))
                self.assertEqual((p.pc, p.byte(B + 58), p.byte(B + 40)), (0x80D50F, 0, 3))
        p = _impact(self.image, delay=1)
        self.assertEqual((p.pc, p.byte(B + 39), p.byte(B + 40)), (CONTACT_LIMIT, 129, 5))
        self.assertIn(0x88DCFD, p.trace)

    def test_actor_handoff_and_hud_release_without_a_stage_clear(self):
        rows, p = _timeline(self.image, 131)
        transitions = [(r["age"], r["step"], r["timer"]) for i, r in enumerate(rows)
                       if not i or rows[i - 1]["step"] != r["step"]]
        self.assertEqual(transitions, [(0, 0, 20), (21, 12, 120), (142, 2, 255), (397, 4, 0),
                                       (398, 6, 192), (590, 8, 0), (651, 10, 0), (652, 0, 0)])
        self.assertEqual([rows[i]["timer"] for i in (20, 141)], [0, 0])
        self.assertTrue(all(r["player"] == 24 and r["lock"] == (1, 1, 1) for r in rows[:21]))
        self.assertTrue(all(r["player"] == 30 and r["lock"] == (0, 0, 0) for r in rows[21:-1]))
        self.assertTrue(all(r["hold"] == (1, 1) and r["cameraRight"] == 2816 for r in rows[:-1]))
        self.assertTrue(all((r["progress"], r["stageEnd"]) == (0, 0) for r in rows))
        self.assertEqual([rows[i]["pointer"] for i in (0, 21, 142, 143, 145)], [0xE77B, 0xE7D4, 0xE7D4, 0xE7D7, 0xE7DA])
        self.assertEqual((rows[145]["pose"], rows[145]["marker"]), (0x96, 128))
        self.assertEqual([r["age"] for r in rows if r["burst"]], list(range(143, 398)))
        self.assertEqual([r["age"] for r in rows if r["attempt"]], list(range(145, 398, 4)))
        positions = [r["request"] for r in rows if r["attempt"]]
        self.assertEqual((positions[0], positions[-1]), ((2831, 1411), (2844, 1408)))
        for x, y in positions:
            for delta in (x - 2862, y - 1429):
                self.assertTrue(-31 <= delta <= -16 or 1 <= delta <= 16)
        self.assertEqual([r["age"] for r in rows if r["shake"]], list(range(157, 382, 32)))
        self.assertEqual((sum(r["draws"] for r in rows), rows[-1]["rng"]), (192, 0xFD5A))
        self.assertEqual([r["age"] for r in rows if r["flash"]], [415])
        self.assertEqual([r["age"] for r in rows if r["hdma"]], list(range(398, 590)))
        self.assertEqual([r["age"] for r in rows if r["queued"]], list(range(590)))
        self.assertEqual([rows[i]["level"] for i in (398, 415, 589)], [1, 10, 31])
        self.assertEqual([rows[i]["fade"] for i in (590, 591, 592, 651)], [(31,) * 3, (30,) * 3, (30,) * 3, (0,) * 3])
        self.assertEqual((rows[-1]["hold"], rows[-1]["player"], rows[-1]["meter"], rows[-1]["cameraRight"]),
                         ((0, 0), 0, 4, 3840))
        self.assertEqual((p.word(0x1F0E), p.word(B), p.word(B + 2), p.word(B + 14)), (B, 0, 0, 0))
        # Schedule the next HUD visit separately. The actor did not clear the owner itself.
        select(p, 0)
        p.p &= ~X
        p.run(0x80DA24)
        self.assertEqual((p.word(0x1F0E), p.byte(0x1F10)), (0, 0))
        self.assertEqual([p.byte(0x741 + i * 4) for i in range(7)], [224] * 7)

    def test_one_free_effect_slot_changes_the_exit_after_the_same_three_draws(self):
        p = _impact(self.image)
        p.put(0x1928, 0, 2)
        for age in range(1, 146):
            _scan(p, 131 + age, stop=(CONTACT_LIMIT,))
            self.assertEqual(p.pc, 0x80D50F if age < 145 else 0x84A46D)
        self.assertEqual((p.word(0), p.word(2), p.word(4), p.word(0xBA6)), (2831, 1411, 0x508, 0xD4D))
        self.assertEqual((p.x, p.word(0x1928), p.trace.count(0x849086)), (0x1928, 0, 3))

    def test_shifted_clock_has_one_less_attempt_and_one_more_fade_visit(self):
        rows = fortress_69_handoff(self.image, 130)
        self.assertEqual([r["age"] for r in rows if r["attempt"]], list(range(146, 395, 4)))
        self.assertEqual((sum(r["draws"] for r in rows), rows[-1]["rng"]), (189, 0x5EED))
        self.assertEqual((rows[415]["level"], rows[591]["fade"]), (9, (31,) * 3))
        self.assertEqual((rows[-1]["age"], rows[-1]["meter"], rows[-1]["stageEnd"]), (653, 4, 0))
        self.assertEqual(asm.read(self.image, 0x86D848, 17), asm.read(self.image, 0x86D526, 17))


if __name__ == "__main__":
    unittest.main()
