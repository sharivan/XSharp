"""X2 USA Rabbit Ride Armor actions probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, V, Z, Probe
from test_x2_bank03_rabbit import ARMOR, hit, mounted, step


def action_samples(source, controls):
    """Clone a boarded slot, advance only the singleton and leave weapon children pending."""
    p = deepcopy(source)
    for tick, (held, pressed) in enumerate(controls):
        step(p, tick + 65, held, pressed)
        yield tick, p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank03RabbitAttacks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.boarded = mounted(cls.image)

    def callback(self, action, substate=1, flags=64, held=0, pressed=0, contact=4, marker=0,
                 charge=0, face=64, timer=4, vy=0, speed=0x0178):
        p = Probe(self.image, db=6, d=ARMOR)
        for offset, value in ((2, action | substate << 8), (5, 500), (8, 512), (15, marker | flags << 8),
                              (26, speed), (28, vy), (30, 64), (43, contact | timer << 8),
                              (51, face), (52, speed), (54, held), (58, pressed), (73, charge)):
            p.put(ARMOR + offset, value, 2)
        p.put(ARMOR + 22, 30)
        p.put(0x09CC, 1)
        return p

    def test_jump_hover_and_air_strike_on_stage_six(self):
        v = ARMOR
        controls = ((0x8000, 0x8000 if t == 0 else 0) for t in range(94))
        for t, p in action_samples(self.boarded, controls):
            if t in (0, 1, 23, 24, 60, 92):
                self.assertEqual((p.word(v + 2), p.word(v + 8), p.word(v + 28)), {
                    0: (8, 868, 0xFFC0), 1: (0x0108, 862, 0x0513), 23: (24, 814, 0xFFD3),
                    24: (0x0118, 813, 0x00C0), 60: (0x0118, 791, 0x00C0), 92: (10, 868, 0xFA40),
                }[t])
            if 24 <= t < 65:
                self.assertEqual(p.byte(v + 74), max(63 - t, 0))
            if t == 60:
                self.assertTrue(p.byte(v + 43) & 8)
        self.assertEqual((p.byte(v + 47), p.byte(0x1E8A)), (0, 10))
        self.assertIn(0x03830D, p.trace)
        self.assertLess(p.trace.index(0x038BFF), p.trace.index(0x038C24))
        controls = ((0x8000 if t < 3 else 0, {0: 0x8000, 2: 0x4000}.get(t, 0)) for t in range(26))
        for t, p in action_samples(self.boarded, controls):
            if t in (2, 3, 10, 11, 25):
                self.assertEqual((p.word(v + 2), p.word(v + 8)), {
                    2: (12, 862), 3: (0x010C, 863), 10: (10, 868), 11: (0x010A, 868), 25: (2, 868),
                }[t])
            if t == 3:
                self.assertEqual((p.word(v + 28), p.byte(0x10E2), p.byte(0x1F1E)), (0xFFC0, 25, 26))

    def test_dash_and_interleaved_attack_preserve_postdecrement_sign(self):
        v = ARMOR
        for punch in (False, True):
            controls = ((128, 128 if t == 0 else 0x4000 if punch and t == 2 else 0) for t in range(73))
            for t, p in action_samples(self.boarded, controls):
                if t == 0:
                    self.assertEqual((p.word(v + 2), p.word(v + 52), p.byte(v + 44)), (0x010E, 1024, 63))
                if punch and t in (2, 3, 21):
                    self.assertEqual((p.word(v + 2), p.word(v + 5), p.byte(v + 44)), {
                        2: (18, 1065, 62), 3: (0x0112, 1069, 61), 21: (0x010E, 1137, 43),
                    }[t])
                if punch and t == 3:
                    self.assertEqual((p.byte(0x10E2), p.byte(0x1F1E)), (25, 26))
                if t == 64 + int(punch):
                    self.assertEqual((p.word(v + 2), p.word(v + 5), p.byte(v + 44)),
                                     (16, 1313 if punch else 1317, 255))
                    self.assertIn(0x00D9E3, p.trace)
                    self.assertNotIn(0x08C673, p.trace)
            self.assertEqual((p.word(v + 2), p.word(v + 52)), (0x0110, 0x0178))
        for timer, marker, contact in ((2, 128, 4), (1, 0, 5), (0, 128, 4)):
            p = self.callback(18, timer=timer, marker=marker, contact=contact)
            p.run(0x038496)
            self.assertEqual((p.word(v + 2), p.byte(v + 44)), (0x010E if timer else 0x0110, timer - 1 & 255))
            self.assertNotIn(0x00D9E3, p.trace)

    def test_charge_release_with_and_without_a_dash(self):
        v = ARMOR
        for dash in (False, True):
            release = 68 if dash else 65
            controls = (
                ((0x4000 if t < release else 0) | (128 if dash and t >= 64 else 0),
                 0x4000 if t == 0 else 128 if dash and t == 64 else 0) for t in range(release + 20)
            )
            for t, p in action_samples(self.boarded, controls):
                if t <= 60:
                    self.assertEqual((p.byte(v + 73), p.byte(v + 72)), (4 if t == 60 else 2, 60 - t))
                if t in (0, 1, 19, 20, 60, 61):
                    self.assertEqual(p.word(v + 2), {0: 6, 1: 0x0106, 19: 2, 20: 0x0102,
                                                     60: 26, 61: 0x021A}[t])
                if t in (1, 61):
                    self.assertEqual((p.byte(0x10E2 if t == 1 else 0x1122), p.byte(0x1F1E)), (25, 26))
                if dash and t == 64:
                    self.assertEqual((p.word(v + 2), p.word(v + 26), p.byte(v + 44)), (0x081A, 1024, 64))
                if t == release:
                    self.assertEqual((p.word(v + 2), p.word(v + 26), p.byte(v + 44)),
                                     (0x0A1A if dash else 0x041A, 1536, 16))
                    self.assertEqual((p.word(v + 5), p.byte(v + 73)), (1073 if dash else 1057, 0))
                if t == release + 16:
                    self.assertEqual((p.word(v + 2), p.word(v + 5), p.byte(v + 44)),
                                     (0x061A, 1169 if dash else 1153, 0))
            self.assertEqual(p.word(v + 2), 2)

    def test_dash_recognizers_eligibility_order_and_intersection_window(self):
        v = ARMOR
        for action in range(0, 28, 2):
            p = self.callback(action)
            p.run(0x0388EA)
            self.assertEqual(bool(p.p & Z), action in (2, 4, 10, 26))
            self.assertEqual(bool(p.p & V), action == 26)
            for sub in (1, 2):
                for tap, button in ((False, True), (True, False), (True, True)):
                    for frozen in ("none", "hurt", "terminal"):
                        p = self.callback(action, substate=sub, flags=66 if frozen == "hurt" else 64,
                                          pressed=(0x100 if tap else 0) | (0x80 if button else 0))
                        if tap:
                            p.put(v + 11, 1)
                            p.put(v + 12, 0x0105, 2)
                        if frozen == "terminal":
                            p.put(v + 62, 4)
                        p.run(0x0380D1, stop={0x0380D7})
                        enabled = frozen == "none"
                        dash = enabled and action in (2, 4, 10)
                        boost = enabled and action == 26 and sub == 2
                        flags = 66 if frozen == "hurt" else 64
                        if boost:
                            flags |= 16
                        if boost and button or dash and button and not tap:
                            flags |= 8
                        self.assertEqual((p.word(v + 2), p.byte(v + 16)), (14 if dash else action | sub << 8, flags))
                        if tap:
                            self.assertEqual(p.byte(v + 12), 4 if enabled and not dash else 5)
        for misses in (0, 11, 12):
            for first, second in ((1, 1), (1, 2), (3, 2)):
                p = self.callback(2, pressed=first << 8)
                p.run(0x0388A2)
                self.assertEqual((p.byte(v + 11), p.byte(v + 12), p.byte(v + 13)), (1, 12, first))
                p.put(v + 59, 0)
                for _ in range(misses):
                    p.run(0x0388A2)
                p.put(v + 59, second)
                p.run(0x0388A2)
                self.assertEqual(p.byte(v + 2), 14 if misses < 12 and first & second else 2)
                if misses == 12:
                    self.assertEqual(p.word(v + 12), 12 | second << 8)

    def test_lethal_flash_window_still_accepts_dash_after_knockback(self):
        v = ARMOR
        p = deepcopy(self.boarded)
        hit(p, 2)
        for t in range(1, 11):
            if t == 9:
                q = deepcopy(p)
                step(q, 64 + t, 128, 128)
                self.assertEqual(q.byte(v + 2), 2)
            step(p, 64 + t, 128 if t == 10 else 0, 128 if t == 10 else 0)
            self.assertEqual((p.byte(v + 39), p.byte(v + 62), p.byte(v + 50)), (0, 0, 30 - t))
            if t == 9:
                self.assertEqual((p.byte(v + 16), p.word(v + 2), p.word(v + 5)), (0xC0, 0x0102, 1050))
            if t == 10:
                self.assertEqual((p.byte(v + 16), p.word(v + 2), p.word(v + 5)), (0xC8, 0x010E, 1054))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the comparison")
    def test_x1_matches_ordinary_dash_duration_but_rejects_the_same_terminal_input(self):
        x1 = load_game("X1")
        for terminal in (False, True):
            p = Probe(x1, db=0x86, d=0x0E18)
            for off, value in ((2, 0x0102), (5, 500), (8, 512), (10, 0xC0 if terminal else 64), (22, 0x4A),
                               (43, 4), (51, 64), (54, 128), (58, 128)):
                p.put(p.d + off, value, 2)
            p.run(0x8380DB, stop={0x8380E1})
            if terminal:
                self.assertEqual(p.word(p.d + 2), 0x0102)
                continue
            self.assertEqual((p.word(p.d + 2), p.byte(p.d + 10)), (14, 72))
            q = self.callback(14, substate=0, flags=72, held=128)
            for i in range(65):
                p.run(0x8383BB, hooks={0x83CDB3: lambda _: None})
                q.run(0x0383C9)
                self.assertEqual((p.word(p.d + 5), p.byte(p.d + 44)), (q.word(ARMOR + 5), q.byte(ARMOR + 44)))
            self.assertEqual((p.word(p.d + 5), p.word(p.d + 2), q.word(ARMOR + 2)), (760, 16, 16))

    def test_dash_inputs_and_speed_rows(self):
        v = ARMOR
        self.assertEqual(read(self.image, 0x06B2E8, 6), bytes((0, 4, 0, 6, 64, 16)))
        for face in (0, 64):
            for y, speed, timer in ((0, 1024, 64), (2, 1536, 16)):
                p = self.callback(26, face=face)
                p.y = y
                p.run(0x038CD3)
                self.assertEqual((p.word(v + 52), p.word(v + 26), p.byte(v + 44)),
                                 (speed, speed if face else 65536 - speed, timer))
            for direction in range(4):
                for button in (0, 128):
                    for flag in (0, 8):
                        p = self.callback(14, flags=64 | flag, held=direction << 8 | button, face=face)
                        p.p |= C
                        p.run(0x038AD2)
                        opposite = direction & (2 if face else 1)
                        keep = bool(button and not opposite) if flag else bool(direction & (1 if face else 2))
                        self.assertEqual((p.p & (C | Z), p.writes), (C if keep else C | Z, []))
                        p.run(0x038AF7)
                        self.assertEqual(bool(p.p & Z), not opposite)

    def test_idle_walk_and_landing_transition_priority(self):
        v = ARMOR
        for action, site in ((2, 0x03818F), (4, 0x0381EB)):
            for setup, expect in (
                (dict(charge=4, held=0x0800, pressed=0x8000), 26),
                (dict(held=0x0800, pressed=0x8000, contact=0), 22),
                (dict(contact=0, flags=66), 24),
                (dict(held=0x0100, pressed=0x8000, flags=66), action),
                (dict(held=0x0100, pressed=0x8000), 4 if action == 2 else 8),
                (dict(held=0, pressed=0x8000), 8 if action == 2 else 2),
                (dict(held=0x0100, pressed=0x4000), 4 if action == 2 else 6),
                (dict(held=0, pressed=0x4000), 6 if action == 2 else 2),
            ):
                p = self.callback(action, **setup)
                p.run(site)
                self.assertEqual(p.byte(v + 2), expect)
        for direction, speed in ((1, 0x0178), (2, 0xFE88), (3, 0xFE88)):
            p = self.callback(4, substate=0, held=direction << 8)
            commands = []
            for _ in range(64):
                p.run(0x0381EB)
                self.assertEqual(p.word(v + 26), speed)
                if 0x008549 in p.trace:
                    commands.append(p.byte(v + 15) & 3)
            self.assertEqual(set(commands), {1, 2})
        for setup, action in (
            (dict(held=0x0800, pressed=0x8000), 22), (dict(marker=128, flags=66), 2),
            (dict(flags=66, contact=0), 10), (dict(contact=0), 24), (dict(pressed=0x4000), 6),
            (dict(held=0x0100), 10), (dict(), 10),
        ):
            p = self.callback(10, **setup)
            p.run(0x0382ED)
            self.assertEqual((p.byte(v + 2), 0x00D9E3 in p.trace), (action, setup == dict(held=0x0100)))

    def test_jump_and_air_attack_use_different_steering_and_returns(self):
        v = ARMOR
        for setup, expect in (
            (dict(held=0x0800, pressed=0xC000), 12), (dict(held=0x0800, pressed=0x8000), 22),
            (dict(flags=66, contact=8), 8), (dict(held=0x8000, contact=8), 24),
            (dict(held=0x8000, vy=0xFFFF), 24), (dict(held=0), 24),
            (dict(held=0x8200, vy=0x0100), 8),
        ):
            p = self.callback(8, **setup)
            p.run(0x038285)
            self.assertEqual(p.byte(v + 2), expect)
            if 0x00D919 in p.trace:
                self.assertEqual((p.word(v + 26), p.byte(v + 51)), (0xFE88, 0))
        for held, speed in ((0, 0), (0x0100, 0x0178), (0x0200, 0xFE88), (0x0300, 0xFE88)):
            p = self.callback(12, held=held, contact=0, vy=0x0100)
            p.run(0x038378)
            self.assertEqual((p.word(v + 26), p.word(v + 28), p.byte(v + 51)), (speed, 0xFFC0, 64))
        for vy, held, contact, marker, hurt, action, after in (
            (256, 0x8000, 8, 0, False, 12, 0xFFC0), (256, 0x8000, 0, 0, False, 12, 192),
            (256, 0x8000, 0, 128, False, 8, 256), (0xFFFF, 0, 0, 128, False, 24, 0xFFFF),
            (0xF900, 0, 0, 0, False, 12, 0xFA40), (256, 0, 0, 128, True, 12, 256),
        ):
            p = self.callback(12, vy=vy, held=held, contact=contact, marker=marker, flags=66 if hurt else 64)
            p.run(0x038378)
            self.assertEqual((p.word(v + 2), p.word(v + 28)), (0x0100 | action, after))

    def test_dash_interrupts_recovery_and_strike_order(self):
        v = ARMOR
        chord = dict(held=0x0800, pressed=0x8000)
        for action, site, matrix in (
            (14, 0x0383C9, ((chord, 22), (dict(flags=66), 14), (dict(pressed=0xC000), 8),
                             (dict(pressed=0x4000), 18), (dict(contact=0), 24), (dict(contact=5), 16),
                             (dict(held=0), 16), (dict(held=0x0100), 14))),
            (16, 0x03842A, ((chord, 22), (dict(flags=66, marker=128), 16), (dict(marker=128), 2),
                             (dict(pressed=0xC000), 8), (dict(pressed=0x4000), 6), (dict(held=0x0100), 4),
                             (dict(), 16))),
            (18, 0x038496, ((dict(contact=0, flags=66), 24), (dict(contact=4, flags=66), 18),
                             (dict(held=0), 18), (dict(held=0x0100), 18))),
        ):
            for setup, expected in matrix:
                p = self.callback(action, **setup)
                p.run(site)
                self.assertEqual(p.byte(v + 2), expected)
                self.assertEqual(0x00D9E3 in p.trace, action in (14, 18) and setup.get("held") == 0x0100)

    def test_charge_reset_pause_and_exhausted_weapon_pool(self):
        v = ARMOR
        for freeze_at in (1, 60):
            p = self.callback(2, held=0x4000)
            for tick in range(61):
                p.run(0x038C98)
                self.assertEqual((p.byte(v + 73), p.byte(v + 72)), (2 if tick < 60 else 4, 60 - tick))
                if tick == freeze_at:
                    p.put(v + 16, 66)
                    p.put(v + 55, 0)
                    p.run(0x038C98)
                    self.assertEqual((p.byte(v + 73), p.byte(v + 72)), (2 if tick < 60 else 4, 60 - tick))
                    p.put(v + 16, 64)
                    p.run(0x038C98)
                    self.assertEqual((p.byte(v + 73), p.byte(v + 72)), (0, 60 - tick))
                    break
        for action, site, expected in ((6, 0x03825F, 0x0106), (12, 0x038360, 0x010C),
                                       (18, 0x03847E, 0x0112), (26, 0x03860D, 0x021A)):
            p = self.callback(action, substate=0, contact=0 if action == 12 else 4, charge=4)
            for a in range(0x10D8, 0x1318, 64):
                p.put(a, 1)
            p.run(site, limit=2000)
            self.assertEqual((p.byte(0x1F1E), p.word(v + 2)), (2, expected))
            self.assertEqual(p.trace.count(0x00DB02), 1)
            self.assertIn(0x08C690, p.trace)
            self.assertTrue(all(p.byte(a + 10) == 0 for a in range(0x10D8, 0x1318, 64)))

    def test_charged_action_steering_exit_and_chained_substates(self):
        v = ARMOR
        for sub in (2, 4, 8, 10):
            p = self.callback(26, substate=sub, held=0x0800, pressed=0x8000)
            p.run(0x03860D)
            self.assertEqual(p.word(v + 2), 22)
        for setup, substate, moved, timer in (
            (dict(substate=2, flags=66, charge=0), 2, False, 4),
            (dict(substate=2, flags=80, charge=0), 8, False, 64),
            (dict(substate=4, flags=66), 4, False, 4),
            (dict(substate=4, contact=0), 0, False, 4),
            (dict(substate=4, held=0x0200), 6, True, 4),
            (dict(substate=4), 4, True, 3),
            (dict(substate=8, flags=66, charge=4), 8, False, 4),
            (dict(substate=8, flags=66, charge=0), 10, False, 16),
            (dict(substate=8, contact=0), 0, False, 4),
            (dict(substate=8, held=0x0200, charge=4), 2, True, 4),
            (dict(substate=8, held=0x0100, charge=4, timer=1), 2, True, 0),
            (dict(substate=8, held=0x0100, charge=4), 8, True, 3),
            (dict(substate=8, held=0x0200, charge=0), 10, True, 16),
            (dict(substate=10, held=0x0200), 6, True, 4),
        ):
            p = self.callback(26, **setup)
            p.run(0x03860D)
            self.assertEqual((p.byte(v + 3), 0x00D9E3 in p.trace, p.byte(v + 44)), (substate, moved, timer))
            self.assertEqual(p.byte(v + 2), 26 if substate else 24)
            self.assertEqual(p.word(v + 5), 501 if moved else 500)
            if setup.get("flags") == 80:
                self.assertEqual((p.byte(v + 16), 0x08C673 in p.trace), (64, False))
            if setup.get("charge") == 0 and substate == 10:
                self.assertEqual((p.word(v + 26), p.byte(0x0A53)), (0x0600, 16))
        for frame in (0, 1, 15, 16):
            p = self.callback(26, substate=2, charge=4)
            p.put(0x09CC, frame)
            p.run(0x038634)
            self.assertEqual(0x03863D in p.trace, frame in (0, 16))


if __name__ == "__main__":
    unittest.main()
