"""B242 and B243, both X2 stage-seven placements, vehicle followed by player."""
import hashlib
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
        p.put(0x7F8323, 0x7E)
        dispatch(p, 21)
        self.assertEqual(p.byte(V+17), 0x70)
        self.assertEqual((p.byte(V+38), p.byte(V+39)), (120 if hp else 0, hp))
        self.assertEqual((p.byte(V+62), p.byte(V+63)), (0, 0) if hp else (29, 30))
        dispatch(p, 22)
        self.assertEqual(p.byte(V+17), 0x7E)

    def test_aclanda_damage_uses_the_projectile_dispatch_and_moved_box(self):
        slot = 0x1318
        for index in (15, 68):
            initial = self.stage.start(index, 0)
            for t in range(21):
                dispatch(initial, t)
                if t >= 2:
                    initial.d = 0
                    initial.run(0xCE9F, stop={0xCEAB}, limit=15000)
                    initial.d = 0
                    initial.run(0xCF80, limit=4000)
                    initial.d = 0
            self.assertEqual(initial.byte(0xA62), 0x80)
            for kind, first, damage, rx, ry in ((0, 39, 3, 16, 12), (2, 35, 3, 29, 27), (4, 2, 2, 14, 12)):
                with self.subTest(index=index, kind=kind):
                    p = n.fork(initial)
                    p.d = slot
                    p.put(slot, 1)
                    p.put(slot + 10, 0x29)
                    p.put(slot + 11, kind)
                    p.put(slot + 0x38, 0xD18, 2)
                    p.put(0xD18 + 0x27, 8)  # live parent during the charge
                    for visit in range(1, first + 1):
                        # Isolate the receiver by supplying the same overlap
                        # before each projectile visit, without altering its script.
                        for off in (5, 8):
                            p.put(slot + off, p.word(V + off), 2)
                        before = n.fork(p)
                        p.run(0xD1AA, limit=10000)
                        self.assertIn(0x29CA69, p.trace)
                        self.assertEqual(0x08D752 in p.trace, kind == 4 or visit == first)
                        self.assertEqual(0x08DA72 in p.trace, visit == first)
                        self.assertEqual(p.byte(V + 39), (10 - damage) | 128 if visit == first else 10)
                        self.assertEqual(p.byte(0x9FF), 16)
                    # One visit between the draw and retirement bounds,
                    # then two over the hull. The previous draw controls D752.
                    back = n.fork(before)
                    for t in range(3):
                        back.put(slot + 5, back.word(V + 5), 2)
                        back.put(slot + 8, back.word(0x1E60) - 32 if t == 0 else back.word(V + 8), 2)
                        back.run(0xD1AA, limit=10000)
                        self.assertIn(0x08D752, back.trace)
                        self.assertEqual(0x08DA72 in back.trace, t == 2)
                        self.assertEqual(back.byte(V + 39), (10 - damage) | 128 if t == 2 else 10)
                    for off, radius in ((5, rx), (8, ry)):
                        delta = p.word(slot + off) - p.word(V + off)
                        for sign in (-1, 1):
                            for outside in (0, 1):
                                edge = n.fork(before)
                                edge.put(slot + off, edge.word(V + off) + sign * (radius + outside) - delta, 2)
                                edge.run(0xD1AA, limit=10000)
                                self.assertEqual(0x08DA72 in edge.trace, not outside)

    def test_motor_starts_on_the_next_ground_clock_after_startup(self):
        for index in (15, 68):
            for held, motor in ((0, 0x76), (0x80, 0x77)):
                p = self.stage.start(index, 0)
                cues = []
                p.trace = n.Watch(lambda pc: cues.append((tick, pc, p.a & 255))
                                  if pc in (0x851E, 0x8549) else None)
                for tick in range(33):
                    dispatch(p, tick, held if tick >= 21 else 0)
                self.assertEqual(cues, [(2, 0x8549, 0x75), (2, 0x8549, 3), (32, 0x851E, motor)])

    def test_hull_and_flash_pairs(self):
        def rgb(offset):
            color = int.from_bytes(self.stage.image[offset:offset+2], "little")
            return bytes(((color >> shift) & 31) * 8 for shift in (0, 5, 10))

        pairs = sorted(rgb(0x2B500+i) + rgb(0x2B240+i) for i in range(2, 32, 2))
        self.assertEqual(hashlib.sha256(b"".join(pairs)).hexdigest().upper(),
                         "DBE1BA977E47DD42623327F494264E6A9C28BC8A702FDE0871D66C6568D98CA1")

    def test_warning_countdown(self):
        p = Probe(self.stage.image, db=6, d=V)
        p.put(V+1, 2)
        p.put(V+62, 30)
        p.put(V+63, 30)
        pulses = []
        for tick in range(1, 495):
            p.put(V+17, 0x7E)  # Phase two restores the hull attributes at $02:A07D.
            p.run(0x02A810)
            if 0x02A81A in p.trace:
                pulses.append(tick)
            self.assertEqual(p.byte(V+17), 0x70 if 0x02A81A in p.trace else 0x7E)
            self.assertEqual(p.byte(V+1), 2 if tick < 494 else 4)
            if tick == 30:
                self.assertEqual((p.byte(V+62), p.byte(V+63)), (30, 29))
        self.assertEqual([30, 60, 89, 117, 144, 170, 195, 219, 242, 264, 285, 305, 324,
                          342, 359, 375, 390, 404, 417, 429, 440, 450, 459, 467, 474,
                          480, 485, 489, 492, 494], pulses)


if __name__ == "__main__":
    unittest.main()
