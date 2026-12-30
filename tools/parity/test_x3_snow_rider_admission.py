"""X3 USA, R26/B174. Check Snow Rider admission, bridge placement and ejection."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_layouts as layouts
from native_resource_streams import probe
from native_x3_bg_coverage import initial_tiles, occupied
from native_placements import DIRECTORIES, decode_directory
from native_probe import Probe


SLOTS = range(0x0D18, 0x1099, 64)
# Stage-local event index, source, X, Y, form, writable marker in bank $7E.
EVENTS = (
    (81, 0x3CD76E, 4184, 878, 2, 0xFB97),
    (82, 0x3CD776, 4232, 798, 2, 0xFB9C),
    (83, 0x3CD77E, 4456, 910, 2, 0xFBA1),
    (84, 0x3CD786, 4736, 686, 0, 0xFBA6),
    (85, 0x3CD78E, 4784, 798, 2, 0xFBAB),
    (88, 0x3CD7A5, 4992, 862, 2, 0xFBBA),
    (91, 0x3CD7BC, 5168, 910, 0, 0xFBC9),
)


def enter(image, event, direction="right"):
    """Supply just the camera edge and player input fields to the stage 02 index."""
    _, _, x, y, _, _ = event
    left = x & ~31
    cx, cy, dx, dy = {
        "right": (left-256, y-128, 1, 0),
        "left": (left+31, y-128, -1, 0),
        "down": (left-128, y-240, 0, 1),
        "up": (left-128, y+32, 0, -1),
    }[direction]
    p = Probe(image, db=6)
    p.put(0x1FAE, 2)
    p.run(0x00DD75, limit=55000)
    for a, v in ((0x1E5D, cx), (0x1E7A, cx-dx), (0x1E60, cy), (0x1E7C, cy-dy),
                 (0x09D8, 0x0201), (0x09DD, cx+116), (0x09E0, cy+130), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    for a, v in ((0x4210, 0x82), (0x09FF, 32), (0x1FD2, 32), (0x0A03, 4)):
        p.put(a, v)
    p.run(0x00DE3A, limit=15000)
    return p


def actor(p):
    p.put(0x1E7A, p.word(0x1E5D), 2)
    p.put(0x1E7C, p.word(0x1E60), 2)
    p.run(0x00DCC0, limit=24000)
    if p.pc != 0x00DCE1:
        raise ValueError("Incomplete enemy pass")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class SnowRiderAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_all_rows_and_camera_directions(self):
        directory = decode_directory(self.image, DIRECTORIES["X3"])
        self.assertEqual([(level, i) for level, (_, _, rows) in enumerate(directory)
                          for i, r in enumerate(rows) if r.kind == 3 and r.selector == 0x23],
                         [(2, row[0]) for row in EVENTS])
        for event in EVENTS:
            i, address, x, y, form, flag = event
            e = directory[2][2][i]
            self.assertEqual((e.address, e.column, e.x, e.y, e.parameter, e.flags),
                             (address, x//32, x, y, form, 4))
            for direction in ("right", "left", "down", "up"):
                with self.subTest(row=i, direction=direction):
                    p = enter(self.image, event, direction)
                    horizontal = direction in ("right", "left")
                    self.assertEqual((p.trace.count(0x00DE87), p.trace.count(0x00DEC0)),
                                     (1, 0) if horizontal else (0, 10))
                    self.assertIn(0x00DF65, p.trace)
                    self.assertNotIn(0x07DEAF, p.trace)
                    slots = [a for a in SLOTS if p.byte(a) and p.word(a+12) == flag]
                    self.assertEqual(len(slots), 1)
                    d = slots[0]
                    self.assertEqual([p.word(d+n) for n in (0, 5, 8, 10)],
                                     [1, x, y, 0x23 + 256*form])
                    self.assertEqual(p.byte(0x7E0000+flag), 1)
                    # Repeat the supplied edge with the marker busy.
                    p.run(0x00DE3A, limit=15000)
                    self.assertEqual([a for a in SLOTS if p.byte(a) and p.word(a+12) == flag], [d])
                    if direction == "right":
                        actor(p)
                        self.assertIn(0x07DEAF, p.trace)
                        self.assertIn(0x07DEF9 if form else 0x07DEC9, p.trace)
                        self.assertEqual([p.byte(d+n) for n in (1, 2, 11, 39, 47, 58)],
                                         [2, 10 if form else 0, form, 9, 0, 0])
                        self.assertEqual([p.word(d+n) for n in (26, 28, 32)],
                                         [0, 0x560, 0xC1AA] if form else [0xFD80, 0, 0xC1A0])

    def test_bridge_floor_wall_and_broken_lamp_locate_the_first_rider(self):
        # R26. Coordinates in the 256 x 224 playfield. Compare foreground
        # coverage, excluding X, the rider, falling snow and the HUD.
        stage = 2
        spec = layouts.GAMES["X3"]
        row = layouts.pointer_rows(self.image, spec)[stage]
        layer = layouts.read_layer(layouts.Footprint(self.image), spec, row, False)
        scenes = [layer.map_words(i) for i in range(layer.layout.count)]
        pointer = 0x060000 | int.from_bytes(read(self.image, 0x06F3C3 + 2 * (stage + 2), 2), "little")
        self.assertEqual(read(self.image, pointer, 6), bytes.fromhex("0c 60 77 00 91 ff"))
        worker, _ = probe("X3", self.image, 0x0C)
        tiles = initial_tiles(self.image) + bytes(worker.byte(0x7F0000 + i) for i in range(worker.x))

        def cell(x, y):
            index = layer.layout.grid[(y // 256) * layer.layout.width + x // 256]
            return scenes[index][(y // 16 % 16) * 16 + x // 16 % 16]

        def ink(x, y):
            descriptor = layer.maps[cell(x, y)][(y // 8 % 2) * 2 + x // 8 % 2]
            return bool(occupied(tiles, descriptor, y % 8) & (128 >> (x % 8)))

        # Treat screen (134, 144) as the first floor cell. Require a
        # complete viewport inside the layout at every candidate origin.
        u0, v0 = 134, 144
        candidates = [(left, top)
                      for left in range(-u0 % 16, layer.layout.width * 256 - 256 + 1, 16)
                      for top in range(-v0 % 16, layer.layout.height * 256 - 224 + 1, 16)
                      if layer.materials[cell(left + u0, top + v0)]]
        self.assertEqual(len(candidates), 7318)
        for v, solid, clear, count in (
            (160, (134, 135, 205, 253), (133,), 198),
            (96, (246, 255), (198, 245), 4),
            (160, (72, 76), (71, 77, 90), 1),
            (42, (0, 36), (37, 39), 1),
            (207, (40, 99, 102), (100, 101), 1),
        ):
            candidates = [(x, y) for x, y in candidates
                          if all(ink(x + u, y + v) for u in solid) and not any(ink(x + u, y + v) for u in clear)]
            self.assertEqual(len(candidates), count)
        self.assertEqual(candidates, [(3962, 752)])
        left, top = candidates[0]
        self.assertEqual([i for i, _, x, y, _, _ in EVENTS
                          if left <= x < left + 256 and top <= y < top + 224], [81])

    def test_camera_passes_the_bridge_marker_before_the_reported_view(self):
        # Advance the camera reader and enemy scans. Supply the camera
        # and X separately so a skipped column cannot hide this actor.
        p = Probe(self.image, db=6)
        p.put(0x1FAE, 2)
        p.run(0x00DD75, limit=55000)
        for address, value in ((0x4210, 0x82), (0x09FF, 32), (0x1FD2, 32), (0x0A03, 4)):
            p.put(address, value)
        # Supply two different initial slot fractions. Running the
        # projectile dispatcher only twice leaves the first slot busy.
        p.put(0x1318 + 4, 0)
        p.put(0x1358 + 4, 0xC0)
        for tick in range(179):
            left = min(3904 + tick, 3962)
            previous = min(3903 + tick, 3962)
            for address, value in (
                (0x1E5D, left), (0x1E7A, previous), (0x1E60, 752), (0x1E7C, 752),
                (0x09D8, 0x0201), (0x09DD, left + 128), (0x09E0, 879), (0x09F8, 0xB404)
            ):
                p.put(address, value, 2)
            p.run(0x00DE3A, limit=15000)
            actor(p)
            slots = [d for d in SLOTS if p.byte(d) and p.byte(d + 10) == 0x23]
            self.assertEqual(len(slots), 1, left)
            d = slots[0]
            self.assertEqual([p.word(d + n) for n in (5, 8, 10, 12)], [4184, 878, 0x0223, 0xFB97], left)
            phase = 10 if tick == 0 else 14 if 62 <= tick <= 101 or tick >= 163 else 12
            self.assertEqual(p.byte(d + 2), phase, tick)
            self.assertEqual(p.byte(d + 15) == 1, tick in (76, 177), tick)
            self.assertEqual(0x07E12D in p.trace, tick in (77, 178), tick)
            if tick in (77, 178):
                shot, fraction = (0x1318, 0) if tick == 77 else (0x1358, 0xC0)
                self.assertEqual([p.word(shot + n) for n in (5, 8, 10)], [4184, 878, 0x0201])
                self.assertEqual(p.byte(shot + 4), fraction)
                saved = p.d
                p.d = shot
                for x in (4162, 4159):
                    p.run(0x08BC6B, limit=3000)
                    self.assertEqual(0x08BDDF in p.trace, x == 4159)
                    self.assertEqual((p.word(shot + 5), p.word(shot + 8), p.byte(shot + 4)), (x, 874, fraction))
                p.d = saved

    def test_break_and_retirement_after_real_admission(self):
        for event in EVENTS:
            i, _, x, y, form, flag = event
            for reason in (0, 2):
                with self.subTest(row=i, reason=reason):
                    p = enter(self.image, event)
                    actor(p)
                    d = 0x0D18
                    self.assertEqual(p.word(d+12), flag)
                    # Inject only the pending exit and reason. No weapon hit is claimed.
                    p.put(d+1, 4+256*reason, 2)
                    actor(p)
                    if reason or form:
                        self.assertIn(0x02D917, p.trace)
                        self.assertNotIn(0x07DFCA, p.trace)
                        self.assertEqual((p.byte(d), p.byte(0x7E0000+flag)), (0, 0))
                    else:
                        self.assertIn(0x07DFCA, p.trace)
                        self.assertEqual([p.word(d+n) for n in (0, 5, 8, 10, 12)],
                                         [1, x, y, 0x8023, flag])
                        actor(p)
                        self.assertIn(0x07DEB5, p.trace)
                        self.assertNotIn(0x02D8A7, p.trace)
                        self.assertEqual([p.byte(d+n) for n in (1, 2, 11, 47, 58)],
                                         [2, 6, 2, 1, 0x80])
                        self.assertEqual((p.word(d+12), p.word(d+28), p.byte(0x7E0000+flag)),
                                         (flag, 0x560, 1))
                        actor(p)
                        self.assertEqual(p.word(d+28), 0x520)


if __name__ == "__main__":
    unittest.main()
