"""B331. X1 USA stage 09 pre-door effect, linked actor and portrait.
Window inputs are supplied. The real terrain pass handles Zero's landing.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x1_bank83_riders import ACTOR, SMALL, level, select


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X1"), "Requires X1 USA 1.0")
class FortressPursuit(unittest.TestCase):
    def setUp(self):
        p = self.p = level(load_game("X1"), 9)
        for addr, value in ((SMALL, 1), (SMALL + 10, 0x41), (0xBD3, 4)):
            p.put(addr, value)
        for addr, value in ((SMALL + 5, 2251), (SMALL + 8, 1301), (0xBB0, 1439),
                            (0xBAD, 2176), (0x1E4D, 2048), (0x1E50, 1280)):
            p.put(addr, value, 2)

    def test_requires_exact_height_floor_contact_and_no_progress(self):
        p = self.p
        for y, contact, progress in ((1438, 4, 0), (1440, 4, 0), (1439, 3, 0), (1439, 4, 1)):
            p.put(0xBB0, y, 2)
            p.put(0xBD3, contact)
            p.put(0x1F7D, progress)
            select(p, SMALL)
            p.run(0x88E3DE)
            self.assertEqual(p.byte(SMALL + 1), 0)
            self.assertEqual(p.byte(SMALL), int(not progress))

    def test_post_actor_effect_and_delayed_departures(self):
        p = self.p
        calls = []
        # Stop at the player lock, sound, message, portrait and release services.
        hooks = {addr: lambda c, addr=addr: calls.append((t, addr, c.a & 255))
                 for addr in (0x849FE6, 0x8088A2, 0x83F74A, 0x88D838, 0x849FFE)}
        effects, body = [], []
        for t in range(1, 295):
            p.put(0xB9C, t & 255)
            if t == 131:
                p.put(0x1F2C, 128)
            if t in (155, 165):
                p.put(0x1F3C, 1 if t == 155 else 2)
            if t == 175:
                p.put(0x1F2C, 0)
            for slot, entry in ((ACTOR, 0x88D1B1), (SMALL, 0x88E3DE)):
                if p.byte(slot):
                    select(p, slot)
                    p.run(entry, hooks=hooks, limit=5000)
            if not effects or effects[-1][1] != p.byte(SMALL + 1):
                effects.append((t, p.byte(SMALL + 1), p.word(SMALL + 5), p.word(SMALL + 8)))
            if t == 101:
                self.assertEqual(p.word(ACTOR + 10), 0x0066)
            if t in (101, 102, 122, 123, 256, 257, 293):
                body.append((t, p.word(ACTOR + 5), p.word(ACTOR + 8), p.byte(ACTOR + 23) & 127))
        self.assertEqual(effects, [
            (1, 2, 2251, 1301), (2, 4, 2251, 1301), (35, 6, 2251, 1435),
            (40, 8, 2251, 1435), (101, 10, 2251, 1435), (175, 12, 2251, 1435),
            (236, 14, 2251, 1435), (250, 0, 2307, 1435)])
        self.assertEqual(body, [
            (101, 2178, 1268, 0), (102, 2176, 1280, 0), (122, 2176, 1431, 17),
            (123, 2176, 1431, 16), (256, 2176, 1431, 0), (257, 2180, 1431, 0),
            (293, 2324, 1431, 0)])
        self.assertEqual(calls, [(1, 0x849FE6, 2), (103, 0x8088A2, 14), (131, 0x83F74A, 21),
                                 (131, 0x88D838, 8), (293, 0x849FFE, 16)])
        self.assertEqual(p.byte(ACTOR), 0)

    def test_variant_eight_tracks_the_left_portrait_during_the_reply(self):
        p = self.p
        p.put(ACTOR, 1)
        p.put(ACTOR + 10, 0x3C)
        p.put(ACTOR + 11, 8)
        for cue in (0, 0, 1, 1, 2):
            p.put(0x1F3C, cue)
            select(p, ACTOR)
            p.run(0x87ABA3)
            self.assertEqual((p.word(ACTOR + 5), p.word(ACTOR + 8)), (2112, 1384))
            self.assertEqual(p.byte(ACTOR), int(cue < 2))
            self.assertEqual(p.byte(ACTOR + 14) & 128, 128 if cue == 1 else 0)
            if cue == 1:
                self.assertEqual(p.byte(ACTOR + 23) & 127, 5)
