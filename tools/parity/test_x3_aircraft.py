"""X3 opening aircraft, pilot, saber and speech regression controls."""
import os
from pathlib import Path
import unittest

import linux_x3_aircraft as capture
import native_x3_aircraft as study


class AircraftObserver(unittest.TestCase):
    def test_lua_has_only_controller_input_and_private_observations(self):
        import tempfile
        with tempfile.TemporaryDirectory() as directory:
            for advance, count in ((False, 3700), (True, 2940)):
                code = capture.script(Path(directory), advance)
                self.assertNotIn("memory.write", code)
                self.assertNotIn("savestate", code)
                self.assertNotIn("movie.load(", code)
                self.assertNotIn("@", code)
                self.assertIn("for n=1,"+str(count)+" do", code)
                self.assertIn("Start=n==636 or n==720", code)
                self.assertEqual(advance, "A=n>=2418 and n<=2730" in code)
                self.assertEqual(advance, 'store(n.."-LOW"' in code)
                self.assertIn("cfg.FrameSkip==0", code)
                self.assertEqual(1, code.count("emu.frameadvance()"))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class Aircraft(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.asm.load_game("X3")
        cls.cells = study.measure(cls.image)

    def test_airborne_marker_precedence(self):
        for marker, goal, wide, child in ((0, 0x03A95F, 8, 0), (64, 0x03A95F, 16, 0x8202),
                                          (128, 0x03A964, 8, 0), (192, 0x03A964, 8, 0)):
            p = study.initialize(self.image, marker)
            self.assertEqual((p.pc, p.m, p.ix, p.word(study.SABER+10)), (goal, 8, wide, child))

    def test_player_parts_and_isolated_flip(self):
        self.assertEqual([(c.actor.pose, c.parts, c.opaque, c.changed)
                          for c in self.cells.values() if c.actor.owner == study.X],
                         [(25, 10, 460, 428), (39, 11, 544, 484), (40, 12, 550, 476),
                          (41, 8, 509, 451), (46, 8, 526, 472), (35, 9, 498, 474),
                          (36, 12, 559, 521), (27, 10, 510, 466), (0, 8, 525, 443)])
        carry, shoot, stand = [self.cells[study.X, pose] for pose in (41, 46, 0)]
        self.assertEqual(carry.rows, shoot.rows)
        self.assertEqual([c.assembly for c in (carry, shoot, stand)], [0x0DBEB3, 0x0DBF6C, 0x0DB92A])
        self.assertEqual([c.two_greys for c in (carry, shoot, stand)], [26, 19, 19])

    def test_palette_control_across_empty_transfer_lists(self):
        blade = [self.cells[study.SABER, i] for i in range(7, 14)]
        self.assertEqual([c.source_pose for c in blade], [7, 7, 9, 10, 11, 11, 11])
        self.assertEqual([c.changed for c in blade], [181, 213, 662, 964, 103, 70, 23])
        for cell in blade:
            self.assertEqual(cell.indices, (1, 6, 7, 8, 9))
            self.assertEqual(cell.changed, cell.opaque)

    def test_mouth_adds_one_piece_to_the_same_page(self):
        still, talk = [self.cells[study.ZERO, i] for i in (0, 99)]
        self.assertEqual(still.rows, talk.rows)
        self.assertEqual((still.opaque, still.parts, talk.opaque, talk.parts, talk.overlaps, talk.changed),
                         (889, 7, 889, 8, 62, 4))

    def test_wait_completes_the_speaking_cell_and_freezes_idle(self):
        active = (128, 1, 0)
        for freeze in ((128, 1, 1), (128, 0, 0), (128, 2, 0)):
            rows = study.speech(self.image, [freeze]*3 + [active]*8 + [freeze]*10 + [(0, 0, 1)])
            self.assertEqual(rows[:4], [(14, 0, 8, 0xCD84, 128, 0)]*4)
            self.assertEqual(rows[10], (14, 0, 1, 0xCD84, 128, 1))
            self.assertEqual(rows[11:19], [(14, 128, n, 0xCD87, 227, 1) for n in range(8, 0, -1)])
            self.assertEqual(rows[19], (14, 0, 8, 0xCD84, 128, 1))
            self.assertEqual(rows[20:22], rows[:2])
            self.assertEqual(rows[22], (16, 0, 80, 0xCEBD, 128, 0))

    def test_published_static_controls(self):
        from x3_aircraft_review import DEST, static
        self.assertTrue(DEST.read_text(encoding="utf-8").startswith(static(self.cells)))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_AIRCRAFT"), "Requires both private X3 cold starts")
    def test_exposures_and_held_signal_replay(self):
        from x3_aircraft_review import DEST, collect, render
        r = collect(Path(os.environ["XSHARP_TEST_X3_AIRCRAFT"]), self.image, self.cells)
        self.assertEqual(r["effects"]["Diagonal"], (1287, 2241, 2219, 881))
        self.assertEqual(r["effects"]["Secondary"], (1587, 2376, 1681, 370))
        self.assertEqual(tuple(r["witnesses"].values()), (14, 208, 36, 36))
        self.assertEqual(r["pilots"][41], (2033, 2098, 66, 509))
        self.assertEqual(r["pilots"][46], (2099, 2209, 111, 514))
        self.assertEqual(r["pilots"][0], (2367, 3700, 1334, 525))
        self.assertEqual(r["mouth"], (2414, 2713, 97, 9, 151))
        self.assertEqual(r["speaking"], 4)
        self.assertEqual(r["neutral"], tuple((t, t+7) for t in range(2516, 2677, 16)))
        self.assertEqual(r["accelerated"], ((2516, 2523), (2532, 2539), (2548, 2555),
                                             (2598, 2605), (2614, 2621), (2630, 2637)))
        self.assertEqual(r["blade"][7], (362, 293, 357))
        self.assertEqual(r["blade"][10], (2892, 179, 2892))
        self.assertEqual(tuple(map(sum, zip(*r["blade"].values(), strict=True))), (6831, 981, 6768))
        self.assertEqual(DEST.read_text(encoding="utf-8"), render(self.cells, r))


if __name__ == "__main__":
    unittest.main()
