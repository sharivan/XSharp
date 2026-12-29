"""X3 USA. Two ordinary Intro signal visits and separately supplied offsets.

The first test admits the original stage 00 signal and later the pulse.
The second test supplies a pulse slot and controls the signal byte directly.
The offset-two and offset-twelve controls begin after the ordinary setup,
replace its selected state and call the real bridge. They omit the player
and camera loops. The tests supply any change to those outside fields.
"""
import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x3_bank03_successors import geometry
from test_x3_intro_return import lead
from test_x3_stage01_checkpoint import scene


SLOT = 0x1518
MARKER = 0x7EFB79
LOCKS = range(0x1F25, 0x1F2B)
PULSE = 0x1D28
PULSE_MARKER = 0x7EFB8D


def pulse(p, alias=0):
    p.d = PULSE
    p.run(alias | 0x00DB63, stop=(alias | 0x00DB70,))
    if p.pc != (alias | 0x00DB70) or p.trace.count(0x39BACE) != 1:
        raise ValueError("Expected exactly one type 2 pulse visit")
    return tuple(p.byte(a) for a in range(0xC9, 0xCE))


def slot(image, dx=0, dy=0, *, left=5888, x=6136):
    p = Probe(image, db=6, d=SLOT)
    for a, v in ((SLOT, 1), (SLOT + 5, x), (SLOT + 8, 679), (SLOT + 10, 8),
                 (SLOT + 12, 0xFB79), (0x09D8, 0x0201), (0x09DD, x + dx), (0x09E0, 679 + dy),
                 (0x09F2, 0xFE80), (0x09F8, 0xB404), (0x09FF, 16), (0x1E5D, left), (0x1E60, 512)):
        p.put(a, v, 2)
    p.put(MARKER, 1)
    dispatch(p)
    return p


def dispatch(p):
    p.run(0x00DAF0, limit=6000)
    index = 16 if 0x02D917 in p.trace else 8
    if (p.pc, p.d, p.db, p.m, p.ix, p.trace.count(0x01E439)) != (0x00F4F4, SLOT, 6, 8, index, 1):
        raise ValueError("Expected the signal bridge to return with the original D")


def writes(p, a):
    return [v for addr, v in p.writes if addr & 0xFFFF == a]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class IntroSignal(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_ordinary_marker_75_precedes_the_door_and_retires_without_rearming(self):
        p = lead(self.image)
        self.assertEqual([(p.word(a + 10), geometry(p, a), p.word(a + 12))
                          for a in (SLOT, SLOT + 48, SLOT + 96)],
                         [(8, (6136, 679), 0xFB79), (7, (6136, 679), 0xFB7E), (22, (6128, 679), 0xFB83)])
        for t in range(3):
            p.d = 0
            p.put(0xA8, 256, 2)
            scene(p, t)
            self.assertEqual((p.byte(MARKER), p.word(SLOT + 48)), (1, 0x0201))
            self.assertNotIn(0x01E47A, p.trace)
            if t < 2:
                self.assertLess(p.trace.index(0x00F4F4), p.trace.index(0x00F4EB))
                inside = p.trace[p.trace.index(0x00F4F0):p.trace.index(0x00F4F4)]
                self.assertEqual((0x01E463 in inside, 0x02D58A in inside, 0x01E5CD in inside),
                                 (t == 0, t == 0, t == 1))
            else:
                self.assertNotIn(0x00F4F0, p.trace)
            self.assertEqual((p.word(SLOT), p.byte(0x1F53)), (0x0E01, 0) if t == 0 else (0, 1))

        # Advance only the entering-column scan. Give the pulse uninterrupted
        # visits to isolate its own divider from pauses during the door.
        self.assertEqual(p.byte(PULSE_MARKER), 0)
        for col in (5920, 5952, 5984, 6016):
            p.d = 0
            for a, v in ((0x1E5D, col), (0x1E7A, col - 1), (0x1E60, 512), (0x1E7C, 512)):
                p.put(a, v, 2)
            p.run(0x00DE3A, limit=6000)
            self.assertEqual(p.byte(PULSE_MARKER), int(col == 6016))
        self.assertEqual((p.byte(PULSE + 10), p.word(PULSE + 12), geometry(p, PULSE)), (13, 0xFB8D, (6272, 640)))
        for i in range(186):
            shadows = pulse(p)
            if i < 184:
                level = min(i // 8, 23 - i // 8)
                self.assertEqual(shadows, (1, 0x83, level // 2, level, level))
            elif i == 184:
                self.assertEqual((shadows, p.word(PULSE)), ((1, 0x83, 0, 0, 1), 0x0401))
            else:
                self.assertEqual((shadows, p.word(PULSE)), ((0, 0, 0, 0, 0), 0))
            self.assertEqual((p.byte(PULSE_MARKER), p.byte(MARKER), p.byte(0x1F53)), (int(i < 185), 1, 1))

    def test_pulse_duplicate_and_signal_on_either_side_of_the_rebound(self):
        for signal_at in (160, 161):
            p = Probe(self.image, db=6, d=PULSE)
            p.put(PULSE, 1)
            p.put(PULSE + 10, 13)
            p.put(PULSE + 12, 0xFB8D, 2)
            p.put(PULSE_MARKER, 1)
            end = 185 if signal_at == 160 else 305
            for i in range(end + 1):
                if i == signal_at:
                    p.put(0x1F53, 0x80)
                shadows = pulse(p)
                if i == 160:
                    self.assertEqual((shadows[3], p.byte(PULSE + 14)), (3, 255) if signal_at == 160 else (5, 1))
                if i == end - 1:
                    self.assertEqual(shadows, (1, 0x83, 0, 0, 1))
                self.assertEqual((p.word(PULSE) != 0, p.byte(PULSE_MARKER)), (i < end, int(i < end)))
        p.put(PULSE, 1)
        p.put(PULSE_MARKER, 1)
        p.put(PULSE - 16, 0x0201, 2)
        p.put(PULSE - 6, 13)
        p.put(0xCC, 9)
        self.assertEqual(pulse(p, 0x800000)[3], 9)
        self.assertIn(0x80F74D, p.trace)
        self.assertEqual((p.word(PULSE), p.byte(PULSE_MARKER)), (0, 0))
        self.assertNotIn(0x39BB00, p.trace)
        self.assertIn(0x39BB0F, p.trace)

    def test_outer_proximity_can_rearm_at_setup_and_camera_equality_signals_later(self):
        for left in (5816, 5817, 6200, 6201):
            p = slot(self.image, left=left)
            kept = 5817 <= left <= 6200
            self.assertEqual((p.word(SLOT), p.byte(MARKER), p.byte(0x1F53)), (0x0E01 if kept else 0, int(kept), 0))
        # Shift the source too. At X=6136 the earlier proximity test would
        # prevent testing either side of the low camera threshold in isolation.
        p = slot(self.image, left=5119, x=5120)
        dispatch(p)
        self.assertEqual((p.word(SLOT), p.byte(0x1F53)), (0x0E01, 0))
        p.put(0x1E5D, 5120, 2)
        dispatch(p)
        self.assertEqual((p.word(SLOT), p.byte(0x1F53), p.byte(MARKER)), (0, 1, 1))
        self.assertNotIn(0x02D58A, p.trace)

    def test_supplied_contact_state_checks_player_before_geometry(self):
        for action, flags, gate, companion, passable in (
                (0x58, 0, 0, 0, False), (0, 0x10, 0, 0, False), (0, 0, 1, 0, False),
                (0, 0, 0, 0, True), (0, 0, 1, 1, True), (0x59, 0x08, 128, 128, True)):
            p = slot(self.image)
            for a, value in ((SLOT + 1, 2), (0x09DA, action), (0x0A7D, flags),
                             (0x0A08, gate), (0x0A43, companion)):
                p.put(a, value)
            dispatch(p)
            self.assertEqual((0x04CC5C in p.trace, p.word(SLOT)), (passable, 0x04FF if passable else 0x0201))

    def test_supplied_contact_state_edges_and_distinct_cleanup_groups(self):
        for dx in (-20, -19, 0, 19, 20):
            for dy in (-26, -25, 0, 27, 28):
                with self.subTest(dx=dx, dy=dy):
                    p = slot(self.image, dx, dy)
                    p.put(SLOT + 1, 2)
                    self.assertEqual((p.word(SLOT + 32), p.word(0x09F8)), (0xD7F7, 0xB404))
                    dispatch(p)
                    accepted = abs(dx) <= 19 and -25 <= dy <= 27
                    self.assertEqual((0x01E4A0 in p.trace, p.word(SLOT)), (accepted, 0x04FF if accepted else 0x0201))
                    self.assertEqual([p.byte(a) for a in LOCKS], [int(accepted)] * 6)
        for weapon in (5, 6, 7):
            p = slot(self.image)
            p.put(SLOT + 1, 2)
            p.put(0x0A0B, weapon)
            p.put(0x0A30, 0x88)
            p.put(0x0A33, 0x41)
            for addr in (0x0D18, 0x10D8, 0x1318):
                for off in (0, 2, 14, 39):
                    p.put(addr + off, 0x2424, 2)
            dispatch(p)
            self.assertEqual((p.byte(0x0A30), p.byte(0x0A33)), (0, 0) if weapon == 6 else (0x88, 0x41))
            self.assertEqual([pc for pc in p.trace if pc in (0x04D394, 0x04D4A3, 0x04D4C9)],
                             [0x04D394, 0x04D4A3, 0x04D4C9])
            for addr in (0x0D18, 0x10D8, 0x1318):
                self.assertEqual([p.word(addr + off) for off in (0, 2, 14, 39)],
                                 [0, 0, 0, 0 if addr == 0x0D18 else 0x2424])

    def test_supplied_contact_state_crosses_two_boundaries_and_restores_velocity(self):
        p = slot(self.image)
        p.put(SLOT + 1, 2)
        for i in (0, 1):
            origin = 6136 + 256 * i
            # Supply the next contact, then the player actions and scroll.
            p.put(0x09DD, origin, 2)
            p.put(0x09DC, 0)
            p.put(0x09DA, 0)
            p.put(0x0A7B, 0)
            dispatch(p)
            self.assertEqual((p.word(SLOT), p.word(SLOT + 28), p.byte(0x0A7B)), (0x04FF, 0xFE80, 0x98))
            p.put(0x09DA, 0x18)
            dispatch(p)
            self.assertEqual(writes(p, 0x0A7B), [0x80, 0x9C])
            self.assertEqual((p.word(SLOT), p.word(0x09F2), p.word(0x1E6E), p.word(0x1E70)),
                             (0x06FF, 116, origin + 8, origin + 8))
            p.put(0x09DA, 0x1C)
            for j, distance in enumerate((-1, 1, 0), 1):
                p.put(0x1E5D, origin + 8 + distance, 2)
                dispatch(p)
                self.assertEqual((p.word(0x09DD) - origin) * 256 + p.byte(0x09DC), 116 * j)
                self.assertEqual(p.word(SLOT), 0x06FF if distance else 0x08FF)
            self.assertEqual((p.word(SLOT + 5), writes(p, 0x0A7B)), (origin + 16, [0x98, 0x9E]))
            p.put(0x09DA, 0x1E)
            dispatch(p)
            self.assertEqual((p.word(0x09F2), p.byte(0x0A7B), p.byte(0x1F53)), (0xFE80, 0x80, i))
            self.assertEqual([p.byte(a) for a in LOCKS], [0] * 6)
            self.assertEqual((p.word(SLOT), p.word(SLOT + 5), p.byte(SLOT + 11), p.byte(MARKER)),
                             (0x02FF, 6392, 1, 1) if not i else (0, 7432, 1, 1))
            self.assertEqual(writes(p, SLOT + 5), [8, 248] if not i else [8])

    def test_supplied_timer_is_word_sized_and_terminal_offset_is_not_directly_callable(self):
        p = slot(self.image)
        p.put(SLOT + 1, 12)
        p.put(0x0A7D, 0x95)
        for remaining in range(179, -1, -1):
            dispatch(p)
            self.assertEqual((p.word(SLOT + 30), p.byte(SLOT + 1)), (remaining, 12 if remaining else 4))
            self.assertEqual(0x04B967 in p.trace, remaining == 0)
        self.assertEqual((p.byte(0x0A42), p.byte(0x0A7D)), (4, 0))
        p.put(SLOT + 1, 12)
        dispatch(p)
        self.assertEqual((p.word(SLOT + 30), p.byte(SLOT + 1)), (0xFFFF, 12))
        # Loading $0A *as entry* issues a near JSR into a long-return tail.
        # Setting it before a normal RTS instead reaches the outer cleanup.
        p.put(SLOT + 1, 10)
        with self.assertRaisesRegex(ValueError, "Unmatched RTL or stack at 02:D932"):
            dispatch(p)
        self.assertEqual(p.trace[-1], 0x02D932)


if __name__ == "__main__":
    unittest.main()
