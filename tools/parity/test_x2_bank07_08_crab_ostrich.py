"""X2 USA Bubble Crab and Overdrive Ostrich hit and carry probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_boss_victory import BODY, SHOT, clear_queues, receiver


def charge(p, action=4, right=True, body_fraction=0):
    """At the stage-seven placement, before a straight run (4) or hop (6)."""
    for off, value in ((2, action), (3, 0), (4, body_fraction), (14, 1),
                       (17, 0x66 if right else 0x26), (38, 4), (59, 255), (51, 6)):
        p.put(BODY + off, value)
    p.put(0x09F8, 0xA153, 2)
    p.put(0x09E6, 1)
    p.put(0x09DD, p.word(BODY + 5) + (96 if right else -96), 2)
    p.put(0x09E0, p.word(BODY + 8), 2)


def _turn(p, t):
    p.d = BODY
    p.p |= M | X
    clear_queues(p)
    p.put(0x09CC, t)
    p.run(0x08E97D, limit=10000)


def armed_charge(base, action=4, right=True):
    """Run real windup through the last marker, still clear of the player."""
    p = deepcopy(base)
    charge(p, action, right)
    for t in range(43):
        _turn(p, t)
    if p.byte(BODY + 3) != 4 or not p.byte(BODY + 15) & 128:
        raise AssertionError("Missing launch marker")
    return p


def collide(p, dx, fraction=0, hp=16, weapon=False):
    """Position the player immediately before the marker is consumed."""
    p.put(0x09DD, p.word(BODY + 5) + dx, 2)
    p.put(0x09DC, fraction)
    p.put(0x09DF, 87)
    p.put(0x09FF, hp)
    if weapon:
        p.put(SHOT + 5, p.word(BODY + 5), 2)
    _turn(p, 43)
    return dict(vx=p.word(BODY + 26), health=p.byte(BODY + 39), raw_player=p.byte(0x09FF),
                request=p.byte(0x0A7B), remaining=p.byte(BODY + 56), step=p.word(BODY + 57),
                x=p.word(0x09DD), y=p.word(0x09E0), sub_x=p.byte(0x09DC), sub_y=p.byte(0x09DF),
                touch=0x08D963 in p.trace, carried=0x08F678 in p.trace, received=0x08DA9B in p.trace)


def carry_samples(image):
    """Compare the same two orientations and carry threshold in run and hop."""
    base = receiver(image, 7, hp=24, dx=78)
    rows = []
    for action in (4, 6):
        for right in (False, True):
            start = armed_charge(base, action, right)
            front = 1 if right else -1
            for dx, fraction, hp, weapon in ((-1, 0, 16, False), (0, 0, 16, False),
                                             (0, 1, 16, False), (0, 255, 16, False),
                                             (1, 0, 16, False), (front, 0, 4, True), (front, 0, 5, True)):
                data = collide(deepcopy(start), dx, fraction, hp, weapon)
                rows.append(dict(action=action, right=right, dx=dx, fraction=fraction, hp=hp, weapon=weapon,
                                 body_x=6184, body_y=908, player_x=6184 + dx, player_y=908, **data))
    return rows


def palette_samples(image):
    """Aligned shot, HP 24, attribute $A7 and saved selector six."""
    for stage, weapon in ((3, 0), (7, 0), (7, 7)):
        base = receiver(image, stage, weapon, hp=24, dx=78)
        for clock in range(4):
            p = deepcopy(base)
            p.put(SHOT + 5, p.word(BODY + 5), 2)
            p.put(0x09CC, clock)
            p.put(BODY + 17, 0xA7)
            p.put(BODY + (58 if stage == 3 else 51), 6)
            p.put(BODY + 2, 4)
            p.run(0x07C2EF if stage == 3 else 0x08E9DD, limit=6000)
            yield dict(stage=stage, weapon=weapon, clock=clock, raw_hp=p.byte(BODY + 39),
                       attr=p.byte(BODY + 17), action=p.byte(BODY + 2),
                       timer=p.byte(BODY + (57 if stage == 3 else 53)))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank0708CrabOstrich(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_surviving_hit_flashes_on_frame_bit_one_except_during_ostrich_recoil(self):
        for row in palette_samples(self.image):
            with self.subTest(row=row):
                recoil = row["weapon"] == 7
                self.assertEqual((149 if recoil else 151, 59), (row["raw_hp"], row["timer"]))
                self.assertEqual(20 if row["stage"] == 3 else 2 if recoil else 4, row["action"])
                self.assertEqual(0xA1 if not recoil and row["clock"] & 2 else 0xA7, row["attr"])

    def test_palette_masks_are_initialized_by_their_own_body_entries(self):
        for actor, key, at, stop, saved, timer in (
                (30, 49, 0x07C101, 0x07C12D, 58, 57), (53, 77, 0x08E79D, 0x08E7FE, 51, 53)):
            p = self.probe(BODY)
            p.put(BODY + 10, actor)
            p.put(0x7F8300 + key, 0xE7)
            p.put(BODY + timer, 0xB1)
            p.put(BODY + 56, 0xB2)
            p.put(BODY + 54, 0xB3)
            p.put(0x1E5D, 6056, 2)
            p.put(0x1E60, 812, 2)
            p.run(at, stop={stop})
            self.assertEqual((6, 0, 0), (p.byte(BODY + saved), p.byte(BODY + timer), p.byte(BODY + 56)))
            if actor == 53:
                self.assertEqual((5928, 940, 0xCF06), tuple(p.word(BODY + off) for off in (5, 8, 32)))
                self.assertEqual((0xA7, 128, 20), tuple(p.byte(BODY + off) for off in (17, 23, 52)))
                self.assertEqual((73, 0xB3, 255, 255), tuple(p.byte(BODY + off) for off in (22, 54, 59, 62)))

    def test_flash_expiry_restores_the_saved_bits_on_the_same_visit(self):
        for at, saved, timer in ((0x07CA70, 58, 57), (0x08F477, 51, 53)):
            for mode in (2, 4):
                for clock in range(4):
                    for ticks in (0, 1, 2):
                        p = self.probe(BODY)
                        p.put(BODY + 2, mode)
                        p.put(BODY + 17, 0xED)
                        p.put(BODY + saved, 6)
                        p.put(BODY + timer, ticks)
                        p.put(0x09CC, clock)
                        p.run(at)
                        recoil = at == 0x08F477 and mode == 2
                        expected = 0xED if not ticks or (recoil and ticks > 1) else (
                            0xE1 if ticks > 1 and clock & 2 else 0xE7)
                        self.assertEqual((max(ticks - 1, 0), expected), (p.byte(BODY + timer), p.byte(BODY + 17)))
                        if not ticks:
                            self.assertEqual([], p.writes)

    def test_charge_carry_uses_integer_coordinates_and_reaches_the_weapon_even_on_player_death(self):
        for row in carry_samples(self.image):
            with self.subTest(row=row):
                right = row["right"]
                speed, step = (816, 4) if right else (-816, -5)
                accepts = (row["dx"] > 0) == right
                carried = accepts and row["hp"] > 4
                self.assertTrue(row["touch"])
                self.assertEqual((speed & 65535, step & 65535 if accepts else 0), (row["vx"], row["step"]))
                self.assertEqual((32 - int(carried) if accepts else 0, carried), (row["remaining"], row["carried"]))
                self.assertEqual((row["player_x"] + (step if carried else 0), 908 - 3 * carried,
                                  row["fraction"], 87), tuple(row[k] for k in ("x", "y", "sub_x", "sub_y")))
                self.assertEqual((128 + row["hp"] - 4, 140 if row["hp"] == 4 else 142),
                                 (row["raw_player"], row["request"]))
                self.assertEqual((row["weapon"], 151 if row["weapon"] else 24), (row["received"], row["health"]))

    def test_contact_precedes_action_and_phase_filters_but_not_the_immunity_gate(self):
        base = receiver(self.image, 7, hp=24, dx=78)
        for action, phase, immune, enabled, hit in (
                (2, 6, 0, 255, 0), (8, 6, 0, 255, 0), (4, 4, 0, 255, 0),
                (6, 6, 1, 255, 0), (6, 6, 0, 255, 1), (4, 6, 0, 0, 1)):
            p = deepcopy(base)
            charge(p, action, True)
            p.put(BODY + 3, phase)
            p.put(BODY + 26, 816, 2)
            p.put(BODY + 32, 0xCF10, 2)
            p.put(BODY + 53, hit)
            p.put(BODY + 59, enabled)
            p.put(0x09DD, 6185, 2)
            p.put(0x0A62, immune)
            p.run(0x08E98E, limit=5000)
            carries = action in (4, 6) and phase >= 6 and not immune
            self.assertEqual((5 if hit else 13) & enabled, p.byte(BODY + 40))
            self.assertEqual((not immune, bool(carries), 31 if carries else 0),
                             (0x08D963 in p.trace, 0x08F625 in p.trace, p.byte(BODY + 56)))

    def test_pending_displacement_pauses_for_zero_hp_and_wraps_both_integer_words(self):
        for dx in (4, -5):
            p = self.probe(BODY)
            p.put(BODY + 56, 32)
            p.put(BODY + 57, dx & 65535, 2)
            start = 65533 if dx > 0 else 1
            p.put(0x09DD, start, 2)
            p.put(0x09E0, 91, 2)
            p.put(0x09DC, 255)
            p.put(0x09DF, 1)
            paid = 0
            for health in (1, 0, 128) + (129,) * 32:
                p.put(0x09FF, health)
                p.run(0x08F66D)
                paid += int(bool(health & 127) and paid < 32)
                self.assertEqual((32 - paid, (start + dx * paid) & 65535, (91 - 3 * paid) & 65535, 255, 1),
                                 (p.byte(BODY + 56), p.word(0x09DD), p.word(0x09E0), p.byte(0x09DC), p.byte(0x09DF)))


if __name__ == "__main__":
    unittest.main()
