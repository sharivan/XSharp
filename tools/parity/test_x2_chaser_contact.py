"""B242 and B243, both X2 stage-seven placements, vehicle followed by player."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
import native_x2_ride_chaser_gear as n
from test_x2_bank02_vehicle import dispatch, VEHICLE as V


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
class ChaserContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.stage = n.Stage(load_game("X2"), None)  # No crest division before the turn.

    def test_startup_contact_cues_and_break(self):
        for index in (15, 68):
            p = self.stage.start(index, 0)
            for t in range(24):
                cues = []
                p.trace = n.Watch(lambda pc: cues.append(p.a & 255) if pc == 0x8549 else None)
                dispatch(p, t, 0x200 if t >= 21 else 0, 0x200 if t == 21 else 0)
                self.assertEqual(cues, {2: [0x75, 3], 23: [0x75]}.get(t, []))
                p.trace = []
                if t < 2:
                    continue
                p.d = 0
                p.run(0xCE9F, stop={0xCEAB}, limit=15000)
                p.d = 0
                p.run(0xCF80, limit=4000)
                p.d = 0
                if t in (19, 20):
                    # Without the player dispatch $0A62 is zero and this probe hits X instead.
                    self.assertEqual(p.byte(0xA62), 0x80)
                    self.assertEqual(p.byte(V+48), 34 if t == 19 else 0)
                    for damage in (2, 10, 12):
                        self.check_hit(n.fork(p), t, damage)

    def check_hit(self, p, tick, damage):
        slot = 0x1428
        p.d = slot
        p.put(slot+0x27, 1)
        p.put(slot+0x0E, 1)
        p.put(slot+0x26, damage)
        p.put(slot+5, p.word(V+5), 2)
        p.put(slot+8, p.word(V+8), 2)
        p.put(slot+0x20, 0xB2F8, 2)
        p.run(0x08D752)
        self.assertEqual(p.byte(0x9FF), 16)
        if tick == 19:
            self.assertNotIn(0x08DA72, p.trace)
            self.assertEqual(p.byte(V+39), 10)
            return
        self.assertIn(0x08DA72, p.trace)
        hp = max(0, 10-damage)
        self.assertEqual((p.byte(V+38), p.byte(V+39), p.byte(V+48)), (121, hp | 128, 1))
        p.run(0x08D752)
        self.assertNotIn(0x08DA72, p.trace)
        p.d = 0
        dispatch(p, 21)
        self.assertEqual((p.byte(V+38), p.byte(V+39)), (120 if hp else 0, hp))
        self.assertEqual((p.byte(V+62), p.byte(V+63)), (0, 0) if hp else (29, 30))

    def test_warning_countdown(self):
        p = Probe(self.stage.image, db=6, d=V)
        p.put(V+1, 2)
        p.put(V+62, 30)
        p.put(V+63, 30)
        for tick in range(1, 495):
            p.run(0x02A810)
            self.assertEqual(p.byte(V+1), 2 if tick < 494 else 4)
            if tick == 30:
                self.assertEqual((p.byte(V+62), p.byte(V+63)), (30, 29))


if __name__ == "__main__":
    unittest.main()
