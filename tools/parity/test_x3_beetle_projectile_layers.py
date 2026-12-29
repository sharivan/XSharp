"""Private, input-only X3 USA captures. Compare the managed art at the
native actor position to the OBJ list before unrelated objects can mask it.
"""

from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from x3_beetle_window import ALL, BOTH, LEFT, OLD, check_frame, next_phases, row_phases


class X3BeetleProjectileLayers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        if not any(os.getenv("XSHARP_TEST_BEETLE_" + name) for name in ("ORBS", "FIELD", "CLOSE")):
            raise unittest.SkipTest("Requires the private Gravity Beetle capture")
        from PIL import Image
        root = Path(__file__).resolve().parents[2] / "XSharp.Bosses.X3" / "Assets" / "Enemies"
        asset = root / "GravityBeetleProjectile"
        atlas = json.loads(asset.with_suffix(".json").read_text(encoding="utf-8"))
        with Image.open(asset.with_suffix(".png")) as source:
            image = source.convert("RGBA")
        palette = atlas["Palette"]
        cls.frames = []
        for frame in atlas["Frames"]:
            values = []
            for y in range(frame["Height"]):
                for x in range(frame["Width"]):
                    color = image.getpixel((frame["Left"] + x, frame["Top"] + y))
                    if color[3]:
                        values.append((x - frame["OriginX"], y - frame["OriginY"], palette.index(list(color))))
            cls.frames.append(values)

    @staticmethod
    def read(folder, i, domain):
        return (folder / f"{i}-{domain}.bin").read_bytes()

    def compare_shot(self, folder, i, images):
        from linux_x3_tunnel import object_colors, u16
        state = self.read(folder, i-1, "WRAM")
        colors = self.read(folder, i, "CGRAM")
        expected = {}
        overlaps = 0
        # The first slot wins. The actor table is scanned before submission
        # to OAM, whose display follows the producer by one frame.
        for k in range(0x1318, 0x1518, 0x40):
            if not state[k] or state[k+10] != 0x22 or state[k+14] != 0x81:
                continue
            frame = state[k+23] & 127
            images.append(frame)
            self.assertEqual((0x2B, 0, 0x5C), (state[k+17] & 63, state[k+18], state[k+22]))
            x = u16(state, k+5) - u16(state, 0x1E5D)
            y = u16(state, k+8) - u16(state, 0x1E60)
            for dx, dy, index in self.frames[frame]:
                point = x + (~dx if state[k+17] & 64 else dx), y + dy
                if 0 <= point[0] < 256 and 0 <= point[1] < 224:
                    value = u16(colors, 416 + 2*index)
                    overlaps += expected.setdefault(point, value) != value
        oam = self.read(folder, i, "OAM")
        slots = [n for n in range(128) if oam[4*n+1] != 240 and oam[4*n+3] & 62 == 42]
        # The OBJ page has already been transferred. BG animation may continue.
        vram = self.read(folder, i - i % 5, "VRAM")
        actual = object_colors(vram, oam, colors, slots, 2, 5)
        self.assertEqual(expected, actual, f"OBJ 2, row 5 at {i}")
        return len(actual), overlaps

    @unittest.skipUnless(os.getenv("XSHARP_TEST_BEETLE_ORBS"), "Requires the private orb capture")
    def test_throw_growth_crossing_and_viewport_exit(self):
        folder = Path(os.environ["XSHARP_TEST_BEETLE_ORBS"])
        images, conflicts = [], {}
        size = 0
        for i in (*range(31031, 31232), *range(31400, 31651)):
            count, overlaps = self.compare_shot(folder, i, images)
            size += count
            if overlaps:
                conflicts[i] = overlaps
        self.assertEqual({31640: 13, 31641: 2}, conflicts)
        self.assertEqual((set(range(12)), 346, 83907), (set(images), len(images), size))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_BEETLE_FIELD"), "Requires the private field capture")
    def test_rise_opening_and_hold(self):
        folder = Path(os.environ["XSHARP_TEST_BEETLE_FIELD"])
        images = []
        for start, end, expected in ((32405, 32536, 52210), (32555, 32700, 56210)):
            size = 0
            for i in range(start, end + 1):
                count, overlaps = self.compare_shot(folder, i, images)
                self.assertEqual(0, overlaps)
                size += count
            self.assertEqual(expected, size)
        self.assertEqual(278, len(images))
        self.assertTrue({12, 13}.issubset(images))

        self.assertEqual(0, self.read(folder, 32598, "WRAM")[0x8ED])
        stream = sha256()
        for i in range(32599, 32680):
            self.assertEqual(1, self.read(folder, i, "WRAM")[0x8ED])
            page = self.read(folder, i, "edge-WRAM")
            stream.update(bytes(page[y+offset] for y in range(89) for offset in (0, 256)))
        self.assertEqual("5d394ca5d10619f77386c1bf41900435d6a59a635bab3e5d318c4ced2740e2ec",
                         stream.hexdigest())
        self.assertEqual(page, self.read(folder, 32700, "edge-WRAM"))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_BEETLE_FIELD"), "Requires the private field capture")
    def test_window_masks_both_backgrounds_and_spares_objects(self):
        folder = Path(os.environ["XSHARP_TEST_BEETLE_FIELD"])
        # Counts are visible BG2, masked background and pixels that already
        # read the next width on later scanlines while the window was growing.
        for i, counts in ((32595, (12924, 0, 0)), (32625, (13247, 905, 16)),
                          (32645, (13124, 2397, 16)), (32660, (11781, 3875, 0)),
                          (32675, (11629, 5324, 0)), (32680, (11702, 6231, 0)),
                          (32690, (11812, 5891, 0))):
            self.assertEqual(counts, check_frame(folder, i)[1])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_BEETLE_CLOSE"), "Requires the private closing capture")
    def test_closing_stops_during_the_restricted_sweep(self):
        folder = Path(os.environ["XSHARP_TEST_BEETLE_CLOSE"])
        stream = sha256()
        previous = None
        for i in range(34771, 34909):
            state = self.read(folder, i, "WRAM")
            edges = self.read(folder, i, "edge-WRAM")
            self.assertEqual((4, 0, 4), (state[0xD19], state[0xD3F], state[0x1F54]))
            if i == 34908:
                self.assertEqual((0, 0, 0), (state[0x08ED], state[0x08F4], state[0x1878]))
                break
            self.assertEqual((1, 1, 6), (state[0x08ED], state[0x08F4], state[0x187A]))
            restricted = 34842 <= i < 34902
            self.assertEqual(0x7F if restricted else 0, state[0x1F27])
            # One display repeats the logic counter after the restricted pass.
            if restricted or i == 34906:
                self.assertEqual(previous, edges)
                if restricted:
                    self.assertEqual((137, 149), (edges[44], edges[300]))
                else:
                    self.assertEqual(self.read(folder, i-1, "WRAM")[0x09CC], state[0x09CC])
                continue
            stream.update(bytes(edges[y+offset] for y in range(89) for offset in (0, 256)))
            previous = edges
        self.assertEqual("38ae80458889ace344a1419e598ee6c521738761d8eb8fb1ba34a380dc6728aa",
                         stream.hexdigest())


class WindowScanlineTests(unittest.TestCase):
    def test_split_requires_the_left_store_first(self):
        def permissions(a, b):
            return row_phases((8, 9), (7, 10), [(7, "BG1L", 5, a), (10, "BG2L", 2, b)])

        self.assertEqual((OLD, 0), permissions(5, 2))
        self.assertEqual((LEFT, 1), permissions(0, 2))
        self.assertEqual((BOTH, 2), permissions(0, 0))
        with self.assertRaisesRegex(ValueError, "Unreachable"):
            permissions(5, 0)
        self.assertEqual((LEFT, 1), row_phases((7, 10), (8, 9),
                         [(7, "BG1L", 5, 5), (10, "BG2L", 2, 1024)], backdrop=1024))

    def test_no_jump_back_or_second_split(self):
        self.assertEqual(LEFT, next_phases(OLD, LEFT))
        self.assertEqual(BOTH, next_phases(LEFT, ALL))
        self.assertEqual(0, next_phases(LEFT, OLD | LEFT))
        self.assertEqual(0, next_phases(BOTH, OLD | LEFT))
        self.assertEqual(ALL, next_phases(ALL, ALL))

    def test_opaque_objects_and_identical_colors_do_not_imply_a_crossing(self):
        self.assertEqual((ALL, 0), row_phases((8, 9), (7, 10),
                         [(7, "OBJ2", 5, 5), (10, "BG2L", 0, 0)]))
        with self.assertRaisesRegex(ValueError, "Different OBJ"):
            row_phases((8, 9), (7, 10), [(7, "OBJ2", 5, 0)])
        with self.assertRaisesRegex(ValueError, "Unreachable"):
            row_phases((8, 9), (7, 10), [(6, "BG1L", 5, 0)])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_BEETLE_RASTER"), "Requires both full-VRAM exports")
    def test_opening_defeat_hold_and_release(self):
        root = Path(os.environ["XSHARP_TEST_BEETLE_RASTER"])
        for name, first, last, expected, digest in (
                ("gbw1", 32598, 32682, (39, 766, 2),
                 "c8bedc685ac70f2fe880a1c02fa4bc063046ce67344f98b2025b8f72a6563897"),
                ("gbw3", 34770, 34910, (76, 4304, 6),
                 "73a531ba3d181d090df0b7d4781ad46f1916141e5f50dd48332e2303030f39da")):
            samples = sha256()
            partial = changed = split = 0
            for frame in range(first, last + 1):
                phases, (_, _, count) = check_frame(root / name, frame)
                partial += count > 0
                changed += count
                split += LEFT in phases
                samples.update(phases)
            self.assertEqual((partial, changed, split), expected)
            self.assertEqual(samples.hexdigest(), digest)


if __name__ == "__main__":
    unittest.main()
