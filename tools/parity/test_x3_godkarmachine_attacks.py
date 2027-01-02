"""X3 USA Godkarmachine entrance, hand recovery and wall-split slot order.

Run the actor instructions with explicit owner positions and free slots.
This exercises the actual velocity integrators without a renderer or mixer.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class GodkarmachineAttacks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_attack_selection_setup_and_height_comparison_are_separate_visits(self):
        body = 0x0D18
        for x in (159, 160):
            p = Probe(self.image, db=6, d=body)
            p.put(0x09DD, x)
            p.put(0x09E0, 106)
            p.put(body + 8, 138)
            p.put(body + 0x39, 1)
            calls = []

            def draw(q):
                calls.append((tick, "rng"))
                q.a = 0

            actions = {0: 0x058FFC, 2: 0x059020, 6: 0x0591C8}
            for tick in range(23 if x == 159 else 32):
                p.run(actions[p.byte(body + 2)], stop=(0x059364,), hooks={
                    0x04BE35: draw,
                    0x04B967: lambda q: calls.append((tick, q.a & 255)),
                    0x0592A9: lambda q: None,
                    0x05927F: lambda q: calls.append((tick, "pair"))})
                if tick == 0:
                    self.assertEqual(0, p.byte(body + 3))
                elif tick == 1:
                    self.assertEqual(20 if x == 159 else 30, p.byte(body + 0x39))
                elif tick == 21 and x == 159:
                    self.assertEqual(4, p.byte(body + 3))
            if x == 159:
                self.assertEqual([(0, "rng"), (1, "rng"), (1, 2)], calls)
                self.assertEqual((6, 80), (p.byte(body + 3), p.byte(body + 0x39)))
            else:
                self.assertEqual([(1, 1), (31, "pair")], calls)

    def test_cannon_rise_includes_minus_32_but_excludes_plus_32(self):
        body = 0x0D18
        for dy in (-33, -32, -31, 0, 31, 32, 33, 224):
            p = Probe(self.image, db=6, d=body)
            p.put(body + 3, 6)
            p.put(body + 8, 1792 + 138, 2)
            p.put(body + 0x39, 80)
            p.put(0x09E0, 1792 + 138 + dy, 2)
            calls = []
            p.run(0x059090, hooks={0x04B967: lambda q: calls.append(q.a & 255),
                                   0x01802B: lambda q: calls.append(q.a & 255)})
            charge = -32 <= dy < 32
            self.assertEqual([4, 0x46] if charge else [], calls, dy)
            self.assertEqual((8, 138, 80) if charge else (6, 137, 79),
                             (p.byte(body + 3), p.byte(body + 8), p.byte(body + 0x39)), dy)

    def test_first_stationary_wave_reads_the_animation_marker_on_visit_38(self):
        body = 0x0D18
        p = Probe(self.image, db=6, d=body)
        p.put(body, 1)
        p.put(body + 10, 0x5D)
        p.put(0x1E60, 1792, 2)
        p.put(0x1E5D, 5632, 2)
        p.run(0x058E8E)
        self.assertEqual(0x69, p.byte(body + 0x16))
        p.put(0x09DD, 5632 + 60, 2)
        p.put(0x09E0, 1792 + 138, 2)
        p.a = 0
        p.run(0x04B967)
        p.run(0x058F6F, stop=(0x058F80,))
        waves = []
        for tick in range(1, 70):
            # The dispatcher reads the old flags before the animation clock.
            p.run(0x058F96, stop=(0x058F9B,), hooks={
                0x04BE35: lambda q: setattr(q, "a", 0),
                0x0592A9: lambda q: None,
                0x0592BB: lambda q: waves.append(tick),
                0x01802B: lambda q: None})
            p.run(0x04B94A)
            if tick in (36, 37):
                self.assertEqual(tick == 37, bool(p.byte(body + 15) & 64))
        self.assertEqual([38], waves)

    def test_a_damaging_pellet_skips_the_torso_but_not_the_living_follower(self):
        from test_x3_background_defeat import BODY, advance, prepare_body

        child = BODY + 64
        for dy in (-12, 44):
            for hp, guarded in ((32, False), (32, True), (1, False)):
                with self.subTest(dy=dy, hp=hp, guarded=guarded):
                    p = prepare_body(self.image, 0x5D, hp=hp)
                    if guarded:
                        p.put(BODY + 0x37, 5)
                        p.put(BODY + 0x28, 1)
                    p.put(0x09DD, p.word(BODY + 5), 2)
                    p.put(0x09E0, p.word(BODY + 8) + dy, 2)
                    p.d = BODY
                    p.run(0x0592FC)
                    self.assertEqual(0x43, p.byte(child + 10))
                    p.d = child
                    p.run(0x32F2FA)
                    p.put(child + 14, 1)  # Visible on the preceding submission.
                    advance(p, 0)
                    self.assertEqual(hp if guarded else hp - 1, p.byte(BODY + 39) & 127)
                    self.assertEqual(8 if guarded or dy == 44 and hp > 1 else 16,
                                     p.byte(0x09FF) & 127)
                    self.assertEqual(hp > 1, 0x32F3FB in p.trace)
                    self.assertEqual(guarded + (hp > 1), p.trace.count(0x04CB31))
                    if hp > 1:
                        follower = p.trace[p.trace.index(0x32F3FB):]
                        self.assertLess(follower.index(0x04CB74), follower.index(0x04CB31))
                        self.assertLess(follower.index(0x04CB31), follower.index(0x04BFAE))

    def test_entry_waits_for_the_object_program_then_dispatches_each_survivor_before_dialogue(self):
        # Stop before the player request, loader, draw and message itself.
        # Keep both parent and later officer slots on the original dispatcher.
        body = 0x0D18
        for flags, roles, message in ((0, (2, 4), 0x4C), (2, (4,), 0x4B), (12, (2,), 0x4A)):
            with self.subTest(flags=flags):
                p = Probe(self.image, db=7, d=body)
                p.put(body, 1)
                p.put(body + 10, 0x45)
                p.put(0x1FD8, flags)
                p.put(0x1E5D, 5632, 2)
                p.put(0x1E60, 1792, 2)
                cues = []
                p.run(0x078AA3, stop=(0x04D1CA,), hooks={0x00856D: lambda q: cues.append((q.a & 255, q.y))})
                self.assertEqual([(0xF6, 1)], cues)
                self.assertEqual((0x04D1CA, 1), (p.pc, p.byte(body + 2)))
                p.run(0x078AA3, stop=(0x00B1DC,))
                self.assertEqual((0x00B1DC, 2, 13), (p.pc, p.byte(body + 2), p.byte(0x1F18)))
                for busy in (2, 2, 1):
                    p.put(0x40, busy)
                    p.run(0x078AA3)
                    self.assertEqual((0, 0), (p.byte(body + 1), p.byte(body + 64)))
                    self.assertNotIn(0x078AF1, p.trace)
                p.put(0x40, 0)
                p.run(0x078AA3, limit=3000)
                slots = [body + (i + 1) * 64 for i in range(len(roles))]
                self.assertEqual(roles, tuple(p.byte(s + 11) for s in slots))
                self.assertEqual(0, p.byte(slots[-1] + 64))
                for t in range(33):
                    if t:
                        p.d = body
                        p.run(0x078AA3, stop=(0x02FCB1,))
                        self.assertNotEqual(0x02FCB1, p.pc)
                    for s, role in zip(slots, roles):
                        p.d = s
                        p.run(0x078AA3, stop=(0x02D636,))
                        self.assertEqual(5792 if role == 2 else 5840, p.word(s + 5))
                        self.assertEqual(5 if role == 2 else 7, p.byte(s + 23) & 127)
                        if t in (0, 1, 2, 31, 32):
                            self.assertEqual({0: 0, 1: 2160, 2: 1744}.get(t, 1952), p.word(s + 8))
                        self.assertEqual(2 if t >= 32 else 0, p.byte(s + 2))
                    self.assertEqual(int(t >= 32), p.byte(0x7FCD90))
                p.d = body
                p.run(0x078AA3, stop=(0x02FCB1,))
                self.assertEqual((0x02FCB1, message), (p.pc, p.byte(8)))

    def test_both_returns_integrate_x_then_correct_only_low_y(self):
        body, hand = 0x0D18, 0x0D58
        for entry in (0x32F591, 0x32F63A):
            for distance in (7, 8, 104):
                for dy in (-54, -4, -3, 3, 4, 37):
                    with self.subTest(pc=hex(entry), gap=distance, height=dy):
                        p = Probe(self.image, db=6, d=hand)
                        p.put(0x7FCD90, 3)
                        p.put(body + 5, 5632 + 156, 2)
                        p.put(body + 8, 1792 + 138, 2)
                        p.put(hand + 1, 2)
                        p.put(hand + 4, 0x48)
                        p.put(hand + 5, 5632 + 154 - distance, 2)
                        p.put(hand + 7, 0x90)
                        p.put(hand + 8, 1792 + 138 + dy, 2)
                        p.put(hand + 0x1A, 0x0200, 2)
                        p.put(hand + 0x3E, body, 2)
                        p.run(entry)
                        self.assertIn(0x02D7F3, p.trace)
                        self.assertIn(0x08B170, p.trace)
                        self.assertEqual((p.byte(hand + 4), p.word(hand + 5)), (0x48, 5788 - distance))
                        self.assertEqual((p.byte(hand + 7), p.word(hand + 8)),
                                         (0x90, 1930 + dy + (dy <= -4) - (dy >= 4)))
                        self.assertEqual((p.word(hand + 0x1A), p.word(hand + 0x1C)), (512, 0))
                        self.assertEqual((p.byte(hand + 1), p.byte(0x7FCD90)),
                                         (4, 0x83) if distance < 8 else (2, 3))

    def test_wall_split_preserves_the_first_child_if_only_one_slot_is_free(self):
        parent = 0x1318
        for free in (0, 1, 2):
            p = Probe(self.image, db=6, d=parent)
            for i in range(8 - free):
                p.put(parent + i * 64, 1)
            p.put(parent + 1, 2)
            p.put(parent + 5, 5664, 2)
            p.put(parent + 8, 1930, 2)
            p.put(parent + 0x1A, 0xFC00, 2)
            p.run(0x089B46)
            self.assertEqual(p.byte(parent + 1), 2)
            p.put(parent + 0x0F, 0x80)
            p.run(0x089B46, stop=(0x089B74,))
            self.assertEqual(p.trace.count(0x02D8DE), 2)
            self.assertEqual(p.byte(parent + 1), 4)
            for i in range(free):
                child = 0x1518 - (free - i) * 64
                self.assertEqual([p.byte(child + j) for j in (0, 1, 3, 10, 17)],
                                 [1, 2, 4, 0x1D, (0x80, 0)[i]])
                self.assertEqual([p.word(child + j) for j in (5, 8, 26, 28, 62)],
                                 [5664, 1930, 0, (0xFC00, 0x0400)[i], parent])

    def test_split_terrain_and_damage_use_different_widths(self):
        # $04:C14C and $04:C1B6 use the second record, after the first five bytes.
        record = self.image[0x36E27:0x36E31]
        self.assertEqual(record, bytes((0, 0, 18, 8, 0, 0, 0, 16, 8, 0)))


if __name__ == "__main__":
    unittest.main()
