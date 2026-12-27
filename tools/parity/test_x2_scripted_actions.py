"""X2 USA Rabbit pilot and scene player probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
from native_probe import C, N, V, Z, Probe
from test_x2_bank01_pickups import foreground
from test_x2_bank03_rabbit import ARMOR, boarding_samples
from test_x2_crab_rematch import drain, run, world
from test_x2_room_effects import VIRUS


D = 0x09D8


def checkpoint_seven(image):
    """Join the final virus timer to the selector at $9A67. Intervening fades are omitted."""
    p = foreground(image, 5)
    p.run(0x801A, stop={0x8047}, limit=4000)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[5]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x09D6, 0x634B, 2)
    for a, b in ((0x1FAD, 5), (0x1FAE, 4), (0x1FB4, 3), (0x1F1D, 1), (0x1F4F, 127),
                 (0x1F72, 255), (VIRUS+2, 0x22), (VIRUS+57, 1)):
        p.put(a, b)
    p.d = VIRUS
    p.run(0x2AD8D9)
    if (p.byte(0x1F36), p.byte(0x1FAE), p.byte(VIRUS+2)) != (1, 5, 0x24):
        raise AssertionError("Expected the final countdown to post variant five")
    p.d = 0
    p.run(0x9A67)
    if (p.byte(0xD1), p.word(0xD2), p.byte(0xD4), p.byte(0x1FB2)) != (6, 0, 0, 1):
        raise AssertionError("Expected the mode-six redirect")
    p.keys, p.requests = [], []
    # Split JSRs ending at a wait. Use the same presentation and queue hooks
    # as the rematch test. No inputs, actor signals or movement are patched.
    for start, stop in ((0x96AE, 0xA26A), (0xA1CC, 0x815F), (0xA26D, 0xA27F),
                        (0xA6B5, 0xA6B8), (0x9D67, 0x815F), (0xA6BB, 0x815F), (0xA282, 0x815F)):
        drain(p)
        run(p, start, stop={stop}, limit=96000)
        if p.pc != stop:
            raise AssertionError(f"Wrong loader boundary {p.pc:06X}")
    drain(p)
    run(p, 0x96AE)
    return p


def scene_visits(p):
    """t1 is the first $D3=2 pass. Yield the mutable player and actor state after each call."""
    for visit in range(1, 519):
        drain(p)
        run(p, 0x96AE)
        yield visit, p


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2ScriptedActions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_variant_five_scene_changes_owner_before_the_local_hide(self):
        p = checkpoint_seven(self.image)
        self.assertEqual((p.byte(0x1FAD), p.byte(0x1FAE), p.byte(0x1FB4)), (5, 5, 7))
        self.assertEqual((p.word(0xD3), p.word(0xD22), p.byte(0x1F54)), (2, 0x6B, 0))
        self.assertEqual(world(p), (0, 0, 3840, 3840))
        start = p.byte(0x09CC)
        moving = 0
        for t, p in scene_visits(p):
            self.assertEqual(p.byte(0x09CC), (start + min(t, 517)) & 255)
            phase = 0 if t == 1 else 2 if t < 109 else 4 if t < 469 else 6
            self.assertEqual((p.byte(D+2), p.byte(D+3)), (0x44, phase))
            self.assertEqual(p.byte(D+14), 1 if t == 1 else 0 if t < 109 else 4)
            self.assertEqual((p.byte(0x1F53), p.byte(0x1F54)),
                             (0 if t < 109 else 1 if t < 469 else 255, 0 if t < 38 else 1 if t < 517 else 255))
            self.assertEqual(0x08B522 in p.trace, 2 <= t <= 517)
            self.assertNotIn(0x08B5B1, p.trace)
            if t == 1:
                self.assertLess(p.trace.index(0x089517), p.trace.index(0x089591))
                self.assertEqual(world(p), (4096, 3584, 3840, 3840))
                continue
            if t == 2:
                self.assertEqual((p.word(0x1E84), p.word(0x1E86), p.word(0x1E70)), (128, 256, 3840))
                self.assertEqual((p.word(D+26), p.byte(D+0x69)), (0xFE88, 0))
            if t == 38:
                self.assertLess(p.trace.index(0xA2BE), p.trace.index(0x2FF887))
            if t in (109, 469):
                expected = (0xA2FA, 0x08B56F) if t == 109 else (0xA315, 0x08B57B)
                self.assertLess(p.trace.index(expected[0]), p.trace.index(expected[1]))
            if t == 469:
                self.assertLess(p.trace.index(0x08B589), p.trace.index(0x08B58E))
                self.assertLess(p.trace.index(0x08B58E), p.trace.index(0x00DDDC))
            self.assertEqual(0x08B58E in p.trace, 110 <= t <= 469)
            self.assertEqual(0x08B597 in p.trace, 470 <= t <= 517)
            moving += int(110 <= t <= 517)
            expected_x = 4096 * 256 - 376 * moving
            self.assertEqual((p.word(D+5) * 256 + p.byte(D+4), p.word(D+8)), (expected_x, 3952))
            expected_camera = max(3440 if t >= 470 else 0, min(3840, expected_x // 256 - 128))
            self.assertEqual((p.word(0x1E5D), p.word(0x1E6E)), (expected_camera, 3440 if t >= 469 else 0))
            if t == 517:
                self.assertEqual((p.word(0xD3), p.word(D+5), p.byte(D+4)), (4, 3496, 192))
            if t == 518:
                self.assertEqual((p.byte(0xD2), p.word(0xD3)), (2, 0))
                self.assertNotIn(0x00CE73, p.trace)
        self.assertEqual(moving, 408)
        extra = deepcopy(p)
        drain(p)
        run(p, 0x96AE, stop={0xA365})
        self.assertEqual(p.pc, 0xA365)
        drain(p)
        run(p, 0xA1CC, stop={0x815F}, limit=60000)
        self.assertEqual(span(p, D, 4), bytes(4))
        run(p, 0xA368, stop={0xA382})
        self.assertEqual((p.pc, p.byte(0x1FAD), p.byte(0x1FB4)), (0xA382, 3, 5))
        # Isolate the local exit after the real caller has already switched scenes.
        extra.d = D
        for j in range(1, 30):
            extra.run(0x08962F)
            self.assertEqual((extra.byte(D+3), extra.byte(D+14)), (6, 4) if j < 28 else (8, 0))
            self.assertEqual(extra.word(D+5)*256 + extra.byte(D+4), 3496*256 + 192 - 376*min(j, 28))
            self.assertEqual(0x08B5B1 in extra.trace, j == 28)

    def test_scene_bound_compares_integer_x_after_moving_with_word_wrap(self):
        # Distinguish equality, a positive fraction, and unsigned camera wrap.
        for camera, final, hides in ((3440, 3457, False), (3440, 3456, True),
                                     (65530, 11, False), (65530, 10, True)):
            p = self.probe(d=D)
            p.put(D+2, 0x0644, 2)
            p.put(D+4, (final*256 + 255 + 376) & 0xFFFFFF, 3)
            p.put(D+26, 0xFE88, 2)
            p.put(D+14, 4)
            p.put(D+19, 2)
            p.put(0x1E5D, camera, 2)
            p.run(0x08962F)
            self.assertEqual((p.word(D+5), p.byte(D+4), p.byte(D+19)), (final, 255, 1))
            self.assertEqual((p.byte(D+3), p.byte(D+14), p.p & C), (8, 0, C) if hides else (6, 4, 0))

    def test_armor_publishes_before_player_and_same_selector_restarts(self):
        # Stage 6, event 11. Run the prior unoccupied visits once, then
        # activate the player before the first successful boarding contact.
        base = next(p for tick, p in boarding_samples(self.image) if tick == 31)
        self.assertEqual((base.byte(0x0A7B), base.word(ARMOR+2)), (0, 0x100))
        for boots in (0, 1):
            p = deepcopy(base)
            p.put(D, 0x0201, 2)
            p.put(0x1FD0, boots)
            for t in range(1, 41):
                p.d = 0
                drain(p)
                p.put(0x0A0E, 0x100 if t >= 37 else 0, 2)
                p.put(0x0A12, 0x100 if t == 37 else 0, 2)
                p.run(0x00CE8C, stop={0x00CEA8}, limit=5000)
                self.assertEqual((p.byte(0x09CC), p.word(D+2), p.byte(0x0A7B), p.byte(D+22)),
                                 (31+t, 0x12C, 0, 0x6A+boots))
                self.assertEqual(0x038831 in p.trace, t in (1, 2, 32, 38))
                self.assertEqual(0x08B3AC in p.trace, 0x038831 in p.trace)
                if 0x038831 in p.trace:
                    path = (0x038831, 0x038834, 0x089428, 0x08B3A4, 0x08B3AC, 0x08B3AF)
                    self.assertEqual(tuple(pc for pc in p.trace if pc in path), path)
                    start = p.trace.index(0x08B3A4)
                    script = (0x08B3AC, 0x08C65A, 0x08C690, 0x08B3AF, 0x08C65F, 0x08C673)
                    self.assertEqual(tuple(pc for pc in p.trace[start:] if pc in script), script)
                self.assertEqual(0x03873B in p.trace, t == 1)
                cursor = p.word(D+20)
                state = p.byte(D+0x7B), cursor, p.byte(D+19), p.byte(D+15)
                if t <= 8:
                    self.assertEqual(state, (9, 0xD2B1, 7 if t == 1 else 9 - t, 0))
                if t in (29, 30, 31):
                    self.assertEqual(state, (9, 0xD2BA, 1, 1) if t == 29 else (9, 0xD2BD, 78-t, 128))
                if 32 <= t <= 37:
                    self.assertEqual(state, (0, 0xD224, 47-t, 128))
                if t >= 38:
                    self.assertEqual(state, (1, 0xD229, 43-t, 0))
            # The armor gate can reject a producer. Even altering the
            # selector alone does not make phase one initialize a script.
            p.d, p.a = ARMOR, 9
            p.put(ARMOR+62, 1)
            p.run(0x03882D)
            self.assertEqual((p.byte(D+0x7B), p.byte(D+3)), (1, 1))
            p.d = D
            p.put(D+0x7B, 9)
            p.run(0x08962F)
            self.assertNotIn(0x08B3AC, p.trace)
            self.assertEqual((p.word(D+20), p.byte(D+19)), (0xD229, 2))
            p.d, p.a = ARMOR, 9
            p.put(ARMOR+62, 0)
            p.run(0x03882D)
            self.assertEqual((p.byte(D+0x7B), p.byte(D+3)), (9, 0))
            p.d = D
            p.run(0x08962F)
            self.assertEqual((p.byte(D+3), p.word(D+20), p.byte(D+19)), (1, 0xD2B1, 7))

    def test_five_return_actions_use_distinct_stubs(self):
        for action, pc in ((0x2E, 0x08B3B2), (0x30, 0x08B3B4), (0x32, 0x08B5B4),
                           (0x3C, 0x08B3B3), (0x3E, 0x08B3B5)):
            p = self.probe(d=D, a=0x8A00, y=0x41, p=C | V | N | Z)
            p.put(D+2, action | 0xFE00, 2)
            p.put(D+19, 3)
            p.run(0x08962F)
            self.assertEqual(p.trace, [0x08962F, 0x089631, pc])
            self.assertEqual((p.writes, p.pc, p.a, p.x, p.y, p.p & (C | V | N | Z)),
                             ([], pc, 0x8A00, action, 0x41, C | V))


if __name__ == "__main__":
    unittest.main()
