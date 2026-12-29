"""B166. Distinguish inverted native scroll words, viewport motion and collision."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import DIRECTORIES, decode_directory
import native_x2_moth_corridor as c

ROM = os.getenv("XSHARP_TEST_ROM_X2")
ROOM = (4864, 4864, 1792, 1792)
INVERTED = (4864, 4608, 1792, 1792)
EFFECTIVE = (4864, 4862, 1792, 1792)
DESTINATION = (5120, 5120, 1792, 1792)


@unittest.skipUnless(ROM, "Supply X2 USA")
class CameraEdges(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.events = decode_directory(cls.image, DIRECTORIES["X2"])[1][2]

    def test_all_sides_and_ordered_commands(self):
        for index, address, arg, x, y, slot, camera, box, pointer, codes, dest in (
                (133, 0x29DA08, 26, 4224, 1888, c.LOCK, 4096,
                 (4208, 1856, 4240, 1920), 0xF03A, (36, 40), c.NORMAL),
                (154, 0x29DAA7, 24, 4992, 1952, c.LOCK, 4864,
                 (4976, 1920, 5008, 1984), 0xF023, (36, 37, 41), c.ENTRY),
                (156, 0x29DAB6, 28, 5104, 1952, c.NEXT, 4864,
                 (5104, 1952, 5136, 1984), 0xF04F, (38,), c.EXIT)):
            event = self.events[index]
            self.assertEqual((event.address, event.kind, event.selector, event.parameter, event.x, event.y),
                             (address, 2, 0, arg, x, y))
            left, top, right, bottom = box
            for px in (left-1, left, right-1, right):
                for py in (top-1, top, bottom-1, bottom):
                    p = c.isolated(self.image, event, slot, (px, py), (camera, 1792))
                    inside = left <= px < right and top <= py < bottom
                    expected = [(slot, pointer, n, a, v) for n, (a, v) in zip(codes, dest, strict=True)]
                    self.assertEqual(p.commands_seen, expected if inside else [], (index, px, py))
                    self.assertEqual([(a, v) for pc, a, v in p.stores if pc == c.WRITE],
                                     list(dest) if inside else [])
                    self.assertEqual((p.word(slot+4), p.word(0x1E62)), (pointer, 2 if inside else 0))

    def test_right_limit_clips_first_even_if_the_left_limit_wins(self):
        for right in (4862, 4864):
            for x in (4871, 4872, 5109, 5110, 5111, 5112, 5113, 5114):
                p = c.horizontal(self.image, x, 4872, right)
                self.assertEqual(tuple((pc, v) for pc, a, v in p.stores if a == 0x1E5D),
                                 ((0xE095, right), (0xE0B9, 4864)))
                self.assertEqual((p.word(0x1E5D), p.word(0x09DD), p.byte(0x09DC)),
                                 (4864, max(4872, min(x, right+248)), 177))
                self.assertEqual(0xE0B0 in p.trace, x >= right+248)
                self.assertEqual(0xE0CC in p.trace, x < 4872)
            # At candidate == max, E093 skips right-side player correction.
            q = c.horizontal(self.image, 5114, right, right)
            self.assertEqual((q.word(0x1E5D), q.word(0x09DD)), (4864, 5114))
            self.assertNotIn(0xE095, q.trace)


@unittest.skipUnless(ROM, "Supply X2 USA")
class CorridorRestart(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        p = c.checkpoint(load_game("X2"), 4)
        if c.world(p) != (4992, 1792, 4864, 1792) or c.words(p, c.REQUEST) != ROOM:
            raise ValueError("Expected stage 01 checkpoint 4")
        for d, index, kind, code in ((0x1518, 150, 7, 0), (0x1548, 157, 7, 129),
                                     (0x1D18, 153, 11, 4), (c.LOCK, 154, 0, 24), (c.NEXT, 156, 0, 28)):
            if (p.word(d), p.byte(d+10), p.byte(d+11), p.word(d+12)) != (1, kind, code, 0xFA02+5*index):
                raise ValueError("Unexpected door or marker")
        cls.rows = [c.advance(p, 0x100 if t >= 45 else 0) for t in range(288)]

    def test_request_precedes_the_effective_inversion(self):
        rows = self.rows
        self.assertEqual([r.world for r in rows[16:19]],
                         [(4992, y, 4864, 1792) for y in (1912, 1920, 1928)])
        self.assertEqual([r.world[0] for r in rows[58:60]], [5007, 5009])
        commands = tuple((c.LOCK, 0xF023, n, a, v)
                         for n, (a, v) in zip((36, 37, 41), c.ENTRY, strict=True))
        for i, row in enumerate(rows):
            with self.subTest(t=i):
                self.assertEqual(row.locks, commands if 17 <= i <= 58 else ())
                self.assertEqual(row.request, ROOM if i < 17 else INVERTED if i < 169 else DESTINATION)
                if 17 <= i <= 58:
                    self.assertLess(row.sites.index(0xE166), row.sites.index(c.WRITE))
                if i < 169:
                    self.assertEqual(row.world[2:], (4864, 1792))
                    self.assertEqual(row.effective, ROOM if i < 18 else EFFECTIVE)
                if 19 <= i <= 168:
                    self.assertEqual([(pc, v) for pc, a, v in row.stores if pc in c.CLAMP],
                                     [(0xE095, 4862), (0xE0B9, 4864)])
                    self.assertNotIn(0xE0B0, row.sites)

    def test_door_replaces_both_before_the_next_lock_can_write(self):
        rows = self.rows
        self.assertEqual([i for i, r in enumerate(rows) if r.hold], list(range(117, 288)))
        self.assertEqual([i for i, r in enumerate(rows) if c.DOOR[0] in r.sites], [169])
        self.assertEqual(rows[117].world[:2], (5094, 1967))
        self.assertEqual(rows[117].doors, ((0x1548, 4, 129),))
        open_door = rows[169]
        self.assertEqual([(pc, a, v) for pc, a, v in open_door.stores if pc in c.DOOR],
                         [(0x01E0C3, 0x1E70, 5120), (0x01E0C6, 0x1E6E, 5120)])
        self.assertLess(open_door.sites.index(0x01E0C6), open_door.sites.index(0xE166))
        self.assertEqual((open_door.world[2], open_door.effective[:2]), (4864, (4866, 4866)))
        self.assertEqual(rows[170].world[2], 4866)
        self.assertEqual([r.world[0] for r in rows[190:192]], [5103, 5104])
        self.assertFalse(any(0x02EB57 in r.sites for r in rows[118:288]))
        self.assertEqual(rows[220].effective[:2], (4991, 5120))
        self.assertEqual([r.world[2] for r in rows[285:288]], [5119, 5120, 5120])
        self.assertEqual([r.effective for r in rows[285:288]], [DESTINATION]*3)
        self.assertEqual([r.doors for r in rows[286:288]], [((0x1548, n, 129),) for n in (6, 8)])
        self.assertEqual([i for i, r in enumerate(rows) if 0x01E0FE in r.sites], [287])


@unittest.skipUnless(ROM, "Supply X2 USA")
class ApproachFromThree(unittest.TestCase):
    def test_first_door_enters_the_lock_before_the_checkpoint(self):
        p = c.approach(load_game("X2"))
        self.assertEqual((c.world(p), p.byte(0x1FB4)), ((4830, 1967, 4608, 1792), 3))
        self.assertEqual((p.word(0x1518), p.word(0x1522), p.word(0x1524)), (1, 7, 0xFCF0))
        rows = [c.advance(p, 0x100) for _ in range(344)]
        self.assertEqual([i for i, r in enumerate(rows) if r.hold], list(range(8, 260)))
        self.assertEqual([i for i, r in enumerate(rows) if c.DOOR[0] in r.sites], [60])
        self.assertEqual(rows[8].world, (4838, 1967, 4608, 1792))
        self.assertEqual(rows[59].request, (4096, 4608, 1792, 1792))
        self.assertEqual((rows[60].request, rows[60].effective[:2]), (ROOM, (4610, 4610)))
        self.assertEqual([r.world[2] for r in rows[176:179]], [4863, 4864, 4864])
        self.assertEqual([i for i, r in enumerate(rows) if 0x01E0FE in r.sites], [178])
        self.assertEqual(rows[260].world, (4891, 1967, 4864, 1792))
        self.assertEqual([r.world[0] for r in rows[320:323]], [4975, 4976, 4978])
        self.assertEqual([i for i, r in enumerate(rows) if r.locks], list(range(321, 343)))
        self.assertEqual((rows[320].request, rows[321].request), (ROOM, INVERTED))
        self.assertEqual((rows[321].effective, rows[322].effective), (ROOM, EFFECTIVE))
        self.assertEqual([r.world[0] for r in rows[332:334]], [4992, 4994])
        self.assertEqual([r.checkpoint for r in rows], [3]*333 + [4]*11)
        self.assertEqual([i for i, r in enumerate(rows) if 0x01FCA0 in r.sites], [333])
        self.assertLess(rows[333].sites.index(0x01FCA0), rows[333].sites.index(c.WRITE))
        self.assertEqual([r.world[0] for r in rows[342:344]], [5007, 5008])
        self.assertEqual((rows[343].request, rows[343].effective), (INVERTED, EFFECTIVE))


if __name__ == "__main__":
    unittest.main()
