"""B169. BSNES cold entry and first emergence in the Snail stage and the rematch."""

import hashlib
from io import BytesIO
import os
from pathlib import Path
import unittest

from annotated_routines import load_game
from native_obj_order import Submission, ink, project, row_budget, unpack
import native_resource_streams as streams


def digest(data):
    return hashlib.sha256(data).hexdigest()


def dots(entries, vram):
    result = {}
    for e in entries:
        for y in range(e.y, e.y + e.side):
            for x in range(e.x, e.x + e.side):
                index = ink(e, vram, x, y)
                if index:
                    result.setdefault((x - 208, y - 169), index)
    return result


class ColdEntry:
    def setUp(self):
        if not os.environ.get(self.variable):
            self.skipTest(f"Set {self.variable} to the private paired BSNES capture")
        root = Path(os.environ[self.variable])
        self.normal, self.paused = root / "normal", root / "paused"

    def compare(self, name):
        data = (self.normal / name).read_bytes()
        self.assertEqual(data, (self.paused / name).read_bytes(), name)
        return data

    def test_each_landing_leaves_one_clear_line_until_the_shell_opens(self):
        """B267. Compare the PPU frames on either side of each floor contact."""
        from PIL import Image

        def frame(t):
            with Image.open(BytesIO(self.compare(f"{t}.png"))) as screen:
                return screen.convert("RGB")

        trace = [row.split() for row in self.compare("state.tsv").splitlines()]

        def body(t):
            row = trace[t - 1]
            self.assertEqual(t, int(row[0]))
            self.assertEqual(self.camera, (int(row[3]), int(row[4])))
            self.assertEqual(0x0D18, int(row[14]))
            return int(row[15]) - int(row[3]), int(row[16]) - int(row[4])

        # State t has not yet reached the video buffer. The next image
        # shows a 22-pixel contour ending at 189, above BG1 at 191.
        for dt, previous in zip((119, 91, 67, 47, 31), (171, 168, 168, 170, 170)):
            t = self.first - dt
            self.assertEqual((208, previous), body(t - 1))
            self.assertEqual((208, 174), body(t))
            before, after = frame(t), frame(t + 1)
            changed = [(x, y) for y in range(189, 193) for x in range(184, 232)
                       if before.getpixel((x, y)) != after.getpixel((x, y))]
            self.assertEqual([(x, 189) for x in range(195, 217)], changed)
            self.assertEqual({(49, 41, 33)}, {after.getpixel(p) for p in changed})
        self.assertEqual([(208, 174)] * 31,
                         [body(t) for t in range(self.first - 31, self.first)])
        self.assertEqual((208, 169), body(self.first))
        closed, opened = frame(self.first), frame(self.first + 1)
        self.assertEqual((49, 41, 33), closed.getpixel((208, 189)))
        self.assertEqual(self.gap, closed.getpixel((208, 190)))
        self.assertEqual((247, 247, 247), opened.getpixel((208, 190)))
        self.assertEqual(self.floor, closed.getpixel((208, 191)))
        self.assertEqual(self.floor if self.hidden else (49, 41, 33), opened.getpixel((208, 191)))

    def test_every_video_buffer_and_memory_sample(self):
        video = hashlib.sha256()
        for i in range(1, self.length+1):
            video.update(self.compare(f"{i}.png"))
        self.assertEqual(self.video, video.hexdigest())
        self.assertEqual(self.domains, digest(self.compare("domains.csv")))
        self.assertEqual(self.state, digest(self.compare("state.tsv")))
        self.assertEqual(self.selectors, self.compare("events.tsv").splitlines())
        changes = [line.split() for line in self.compare("tiles.tsv").splitlines()]
        self.assertEqual([1, 626, 631], [int(row[0]) for row in changes])
        names = {p.name for p in self.normal.glob("*.bin")}
        self.assertEqual(self.slices, len(names))
        self.assertEqual(names, {p.name for p in self.paused.glob("*.bin")})
        for name in sorted(names):
            self.compare(name)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_first_pose_uses_an_earlier_object_transfer(self):
        from PIL import Image
        from linux_x2_pararoid_order import Plane, colors
        from linux_x2_water import u16

        image = load_game("X2")
        cpu = streams.probe("X2", image, 0x21)[0]
        tile = bytes(cpu.byte(0x7F0400 + i) for i in range(32))
        self.assertEqual("d47ef13765ff39935fbeb7f1316b2840f2bf378053cd277ba7cbc0caa69a2dde", digest(tile))
        self.assertNotEqual(tile, self.compare("626-VRAM.bin")[0xFEC0:0xFEE0])
        for frame in (631, self.first, self.first+1):
            vram = self.compare(f"{frame}-VRAM.bin")
            self.assertEqual(tile, vram[0xFEC0:0xFEE0])

        # The actor advances first. The following display shows the new OAM.
        low = self.compare(f"{self.first}-WRAM.bin")
        camera = u16(low, 0x1E5D), u16(low, 0x1E60)
        self.assertEqual(self.camera, camera)
        actor = 0x0D18
        body = Submission(actor, 2, u16(low, actor+5), u16(low, actor+8), low[actor+17],
                          low[actor+22], low[actor+23] & 127, 0)
        self.assertEqual(Submission(actor, 2, camera[0]+208, camera[1]+169, 41, 46, 19, 0), body)
        predicted = tuple(p.entry for p in project("X2", image, [body], camera, 24))
        self.assertEqual(21, len(predicted))
        self.assertNotEqual(predicted, tuple(unpack(self.compare(f"{self.first}-OAM.bin")))[24:45])
        entries = tuple(unpack(self.compare(f"{self.first+1}-OAM.bin")))
        self.assertEqual(predicted, entries[24:45])
        self.assertEqual((8, 246), (entries[25].tile, entries[41].tile))
        for y in range(145, 193):
            count, tiles = row_budget(entries, y)
            self.assertLessEqual(count, 32)
            self.assertLessEqual(tiles, 34)
        # Isolate the actor. Erasing F6 must lose eleven *visible* samples.
        actor = entries[24:45]
        full = dots(actor, vram)
        erased = bytearray(vram)
        erased[0xFEC0:0xFEE0] = bytes(32)
        front = dots(actor, erased)
        self.assertEqual((1149, 1138), (len(full), len(front)))
        self.assertEqual(front, {p: full[p] for p in front})
        self.assertNotIn((-20, 3), full)
        self.assertEqual(195, full[-20, 5])

        # The two arenas place the same pose over different BG1 priorities.
        plane = Plane(low, vram, self.compare(f"{self.first+1}-CGRAM.bin"))
        # The indexed XSharp atlas coalesces the two identical oranges.
        # Rebuild both 41 by 39 cells from OAM and CGRAM, including holes,
        # in the same coordinates as X2SnailResidualTileControls.cs.
        row = [plane.palette[i] for i in range(192, 208)]
        self.assertEqual((0x1138, 0x1138), (row[4], row[6]))
        distinct = list(dict.fromkeys(row[1:]))
        self.assertEqual(14, len(distinct))
        for source, expected in (
            (front, "953f0fed95456e1d0c410a0af3826094fa762b3f2e7c547864fc1aa5f280961d"),
            (full, "e4db33351760a5219ccb1b1d638918ada37d03d347568256354d839564a37bb0"),
        ):
            self.assertTrue(all(192 < i < 208 for i in source.values()))
            indices = bytes(1 + distinct.index(plane.palette[source[x, y]]) if (x, y) in source else 0
                            for y in range(-16, 23) for x in range(-21, 20))
            self.assertEqual(len(source), sum(i != 0 for i in indices))
            self.assertEqual(expected, digest(indices))
        hidden = set()
        self.assertEqual({2}, {e.priority for e in actor})
        with Image.open(BytesIO(self.compare(f"{self.first+1}.png"))) as im:
            screen = im.convert("RGB")
            for (dx, dy), index in full.items():
                x, y = 208+dx, 169+dy
                layers = plane.layers(x, y)
                top, uncovered, values = colors(actor[0], plane.palette[index], layers, plane.palette[0])
                if top == "BG1H":
                    hidden.add((x, y))
                    self.assertEqual((0x2841, "OBJ2"), (layers[1][0], uncovered))
                else:
                    self.assertEqual("OBJ2", top)
                channels = [(values[0] >> shift) & 31 for shift in (0, 5, 10)]
                self.assertEqual(tuple((c << 3) | (c >> 2) for c in channels), screen.getpixel((x, y)), (x, y))
        self.assertEqual(self.hidden, hidden)


class SnailEmergence(ColdEntry, unittest.TestCase):
    variable = "XSHARP_TEST_X2_SNAIL_ENTRY"
    length, first, slices = 2570, 2292, 152
    camera = (5376, 512)
    gap, floor = (41, 57, 74), (41, 41, 41)
    selectors = [b"902\t009761\t6\t0\t0\t0", b"936\t009779\t6\t3\t0\t0"]
    video = "c15bf0260377b3420309f2a006278aecf7cc5a461edb0874f9857b56fe1aae37"
    domains = "3bb6e5520ec11e544f6e50191734957e319aadb95cce8662be6f7ac165285325"
    state = "8142fbbf571b3b4f5692efaa34554576bceecdc8a12dade8e656a66db9880c31"
    hidden = set()


class SnailRematch(ColdEntry, unittest.TestCase):
    variable = "XSHARP_TEST_X2_SNAIL_REMATCH"
    length, first, slices = 2400, 1741, 220
    camera = (0, 1024)
    gap, floor = (8, 8, 33), (41, 41, 66)
    selectors = [b"902\t009761\t12\t0\t0\t0", b"920\t009779\t12\t7\t0\t0"]
    video = "d0ad27d16aa470cc273fd1b6249dbe5b970b7acae6a65a82d03c0e863c1321c2"
    domains = "3ec60c79ad4c5d4283ee483fb9e612c53fe70a934d2528bcd461e2b44087ad52"
    state = "242e58bbb4422235eea07df5c3c4471b9a9376b3ce300118e040bf4d88ace95c"
    hidden = {(207, 191), (208, 191), (209, 191)}
