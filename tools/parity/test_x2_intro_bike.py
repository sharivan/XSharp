"""X2 USA stage zero. Run READY and action $5A through release.

No pad commands or actor corrections are supplied during gameplay.
This is a controlled CPU regression. It does not time the presentation
tasks, replace an emulator recording or assert a match for every entity.
"""
from copy import deepcopy
from hashlib import sha256
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
from test_x2_bank01_pickups import foreground
from test_x2_crab_rematch import drain, play, run, world
from test_x2_scanner_route import Resources


def stage_zero(image):
    p = foreground(image, 0)
    p.run(0x801A, stop={0x8047}, limit=4000)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[0]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    p.put(0x1FAD, 0)
    p.put(0xD0, 2)
    p.keys, p.requests = [], []
    run(p, 0x972A, limit=50000)
    return p


def ready(p):
    run(p, stop={0x97E3})
    run(p, 0x9D67, stop={0x815F}, limit=80000)
    run(p, 0x97E6)
    rows = []
    for _ in range(180):
        # Include READY in the presentation drain. Otherwise the staged
        # transfers can extend into the freshly copied event columns.
        drain(p)
        run(p, stop={0x8465})
        p.put(0xB4, 15)
        # $00:98B7 enters the READY update. Two setup visits also
        # finish with $D2=2 but have not dispatched the HUD yet.
        if 0x98B7 in p.trace:
            rows.append(world(p))
        if p.byte(0xD2) == 4:
            return rows
    raise AssertionError("The stage-zero opening did not release")


def small_slots(p):
    for base in range(0x1818, 0x1D18, 32):
        if not p.byte(base):
            continue
        # Slot, life, identity, selector, phases, position, fractions,
        # velocity, attributes, queue, animation, draw and retained data.
        yield (base, p.byte(base), p.byte(base + 10), p.byte(base + 11),
               p.byte(base + 1), p.byte(base + 2), p.byte(base + 3),
               p.word(base + 5), p.word(base + 8), p.byte(base + 4), p.byte(base + 7),
               p.word(base + 26), p.word(base + 28), p.byte(base + 17), p.byte(base + 18),
               p.byte(base + 19), p.word(base + 20), p.byte(base + 23), p.byte(base + 25),
               p.byte(base + 22), p.byte(base + 24), p.byte(base + 14),
               p.word(base + 12), p.byte(base + 16), p.word(base + 30))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class IntroBike(unittest.TestCase):
    def test_continue_uses_the_saved_checkpoint_before_ready_and_spawn(self):
        base = stage_zero(load_game("X2"))
        ready(base)
        play(base)
        # Exercise the life branch rather than the stage-selection branch.
        # Supply only the saved point and a spare life. Restore coordinates,
        # camera, resource sets, HUD and entry action through the original.
        for point, spawn in enumerate(((128, 384, 0, 512), (4288, 512, 4160, 512), (7304, 0, 7168, 0))):
            with self.subTest(point=point):
                p = deepcopy(base)
                p.put(0x1FB3, 1)
                p.put(0x1FB4, point)
                run(p, 0x99AA, stop={0x86CD}, limit=60000)
                self.assertEqual((0, point), (p.byte(0x1FB3), p.byte(0x1FB4)))
                rows = ready(p)
                self.assertEqual(164, len(rows))
                self.assertEqual(spawn, rows[0])
                if point:
                    self.assertEqual([spawn] * len(rows), rows)
                else:
                    self.assertEqual((660, 384, 652, 512), rows[-1])
                for turn in range(4):
                    play(p)
                    self.assertEqual(point, p.byte(0x1FB4))
                    self.assertEqual((0x22 if point else 0x5A, 0 if turn == 0 else 2),
                                     (p.byte(0x09DA), p.byte(0x09DB)))
                    bikes = [record[3] for record in small_slots(p) if record[2] == 0x14 and record[3] < 2]
                    self.assertEqual([0, 1] if point == 0 and turn else [], bikes)
                    if point:
                        x, y, left, top = spawn
                        self.assertEqual((x, y + max(0, turn - 1) * 8, left, top), world(p))

    def test_ready_bounds_partner_first_draw_vehicle_release_and_dismount(self):
        p = stage_zero(load_game("X2"))
        rows = ready(p)
        self.assertEqual(164, len(rows))
        self.assertEqual((128, 384, 0, 512), rows[0])
        self.assertEqual((128, 384, 4, 512), rows[1])
        self.assertEqual((128, 384, 120, 512), rows[30])
        self.assertEqual((132, 384, 124, 512), rows[31])
        self.assertEqual((660, 384, 652, 512), rows[-1])
        self.assertEqual((0, 0), (p.byte(0x1FB4), p.byte(0x09CC)))
        motion, clocks, slots = sha256(), sha256(), sha256()
        turn = 0

        def step(_selector=0):
            nonlocal turn
            play(p)
            motion.update(pack("<10H", p.word(0x09DD), p.byte(0x09DF), p.word(0x09E0),
                               p.word(0x09F2), (-p.word(0x09F4)) & 0xFFFF,
                               p.byte(0x09DB), p.byte(0x09EF) & 127, p.byte(0x09EB),
                               p.byte(0x0A63), p.word(0x1E5D)))
            clocks.update(pack("<6H", p.word(0x09D6), p.byte(0x09CC), p.word(0x1E60),
                               p.word(0x1E62), p.word(0x1E64), p.word(0x1E66)))
            live = {}
            for record in small_slots(p):
                slots.update(pack("<26H", turn, *record))
                if record[2] == 0x14 and record[3] < 3:
                    self.assertNotIn(record[3], live)
                    live[record[3]] = record
            self.assertEqual(1 <= turn <= 555, 0 in live, turn)
            self.assertEqual(1 <= turn <= 387, 1 in live, turn)
            self.assertEqual(255 <= turn <= 290, 2 in live, turn)
            if 1 in live:
                self.assertEqual(0x1858, live[1][0])
                self.assertEqual(turn >= 154, bool(live[1][21] & 128), turn)
            if turn in (266, 267, 268):
                self.assertEqual({266: (4, 2322, 0, 2320), 267: (6, 2327, 2, 2316), 268: (6, 2332, 4, 2316)}[turn],
                                 (live[1][5], live[1][7], live[2][5], live[2][7]))
            if turn in (554, 555):
                self.assertEqual((4072, 0) if turn == 554 else (4084, 4), (live[0][7], p.byte(0x1F53)))
            if turn == 555:
                self.assertEqual((3920, 608, 3912, 512), world(p))
                self.assertEqual(191, p.byte(0x09DF))
            if turn in (570, 571):
                self.assertEqual((4016, 655, 3936, 512), world(p))
                self.assertEqual(34, p.byte(0x09DF))
                self.assertEqual(8 if turn == 570 else 10, p.byte(0x09DB))
            self.assertEqual(0x5A if turn < 691 else 0, p.byte(0x09DA))
            turn += 1

        while turn < 692:
            if p.byte(0x40) == 1:
                Resources(p, step)
            else:
                step()

        self.assertEqual("487b49970d30b49677d30e41ce4fa3a4cc1179d26a2cc356c506b1ce3a836b9d", motion.hexdigest())
        self.assertEqual("c2efaa34d907460be0b2ac79c8b732183cdf0fb982e61b6b29f526648db2749e", clocks.hexdigest())
        self.assertEqual("33325fee445cf8e4278c9b316cf716817c796702ecbf2d046433c0bdc7241998", slots.hexdigest())


if __name__ == "__main__":
    unittest.main()
