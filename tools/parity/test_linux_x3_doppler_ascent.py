"""B194, B195. X3 USA cold ascent with the menu handoff set to Doppler IV."""
import os
from pathlib import Path
from struct import unpack_from
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

import linux_x3_doppler_ascent as route


def u(w, offset):
    return unpack_from("<H", w, offset)[0]


def s(w, offset):
    return unpack_from("<h", w, offset)[0]


def series(values):
    """First display of each change, preserving repeated states after an interruption."""
    rows = []
    for n, entry in values:
        if not rows or rows[-1][1] != entry:
            rows.append((n, entry))
    return rows


class InputChecks(unittest.TestCase):
    def test_edges_and_holds(self):
        self.assertEqual(route.program([(1, "S"), (2, "."), (3, "BYRA"), (4, "U")]),
                         "{1,4096},{2,0},{3,49536},{4,2048}")
        for run in [(0, "R"), (True, "B"), (3, "DU"), (1, "LR"), (2, ".B"), (1, "AA"), (2, "")]:
            with self.assertRaises(ValueError):
                route.program([run])

    def test_ascent_starts_after_the_menu(self):
        self.assertEqual(sum(n for n, _ in route.INPUTS[:5]), 1229)
        self.assertEqual([s for s in route.INPUTS if "S" in s[1]], [(1, "S"), (1, "S")])
        self.assertEqual(len(set(route.SITES)), len(route.SITES))
        self.assertEqual(route.LUA.count("memory.write_"), 3)
        self.assertNotIn("savestate.", route.LUA)
        self.assertEqual((route.FIRST, route.LAST), (1228, 4088))

    def test_only_the_pause_flag_changes_between_observers(self):
        with TemporaryDirectory() as folder:
            dest = Path(folder)
            normal = route.script(dest, "normal")
            paused = route.script(dest, "paused")
            self.assertEqual(normal.replace("local STEP=false", "local STEP=true"), paused)
            self.assertIn("local STEP=true", paused)
            self.assertNotIn("@SITES@", paused)
            self.assertNotIn("@PAD@", paused)
            self.assertIn("client.SetSoundOn(false)", paused)
            self.assertIn("cfg.SpeedPercent==100", paused)
            for check in ("display(0)", "  display(n)", "memory.hash_region", "client.screenshot",
                          "samples:close()", "cfg.FrameSkip==0", "not client.isturbo()"):
                self.assertIn(check, normal)
            self.assertLess(normal.index("display(0)"), normal.index("client.unpause()"))
            self.assertLess(normal.index("if STEP then client.pause() end"), normal.index("  display(n)"))
            self.assertNotIn("client.screenshot", route.script(dest, "normal", full=False))
            for bad, mode in [(dest / "]]", "normal"), (dest, "turbo")]:
                with self.assertRaises(ValueError):
                    route.script(bad, mode)
            (dest / ".git").mkdir()
            with self.assertRaises(ValueError):
                route.script(dest / "runs", "normal")

    def test_domain_history_cannot_skip_the_first_or_last_display(self):
        heading = "frame,WRAM,VRAM,CGRAM,OAM,APURAM"
        digests = ("," + "A" * 64) * 5
        rows = ["0" + digests, "1" + digests, "2" + digests]
        with TemporaryDirectory() as folder:
            path = Path(folder) / "domains.csv"
            path.write_text("\n".join([heading, *rows]), encoding="ascii")
            self.assertEqual(len(route.domain_history(path, 2)), 3)
            for invalid in [rows[1:], rows[:-1], rows + rows[-1:], rows[::-1],
                            [rows[0], rows[0], rows[2]], [*rows[:2], rows[2][:-1]],
                            [*rows[:2], rows[2].replace("A", "G", 1)]]:
                path.write_text("\n".join([heading, *invalid]), encoding="ascii")
                with self.assertRaises(ValueError):
                    route.domain_history(path, 2)

    def test_block_offsets_are_relative_to_the_first_sample(self):
        samples = bytes(8192) + bytes([123]) * 8192
        self.assertEqual(tuple(route.block(samples, route.FIRST + 1)[:2]), (123, 123))
        for n in (route.FIRST - 1, route.LAST + 1, route.FIRST + 2):
            with self.assertRaises(ValueError):
                route.block(samples, n)

    def test_display_mismatches_name_the_first_affected_domain_or_image(self):
        try:
            from PIL import Image
        except ImportError:
            self.skipTest("Pillow is needed to compare decoded displays")
        heading = "frame," + ",".join(route.DOMAINS)
        line = "0" + ("," + "A" * 64) * len(route.DOMAINS)
        with TemporaryDirectory() as folder, patch.object(route, "LAST", 0):
            paths = [Path(folder) / name for name in route.MODES]
            for path in paths:
                path.mkdir()
                (path / "domains.csv").write_text(heading + "\n" + line, encoding="ascii")
                Image.new("RGB", (256, 224), (9, 9, 9)).save(path / "native-0.png")
            route.compare_displays(paths)
            image = paths[1] / "native-0.png"
            Image.new("RGB", (256, 224), (9, 9, 8)).save(image)
            with self.assertRaisesRegex(ValueError, "Different image on display 0"):
                route.compare_displays(paths)
            Image.new("RGB", (224, 256)).save(image)
            with self.assertRaisesRegex(ValueError, "Unexpected resolution on display 0"):
                route.compare_displays(paths)
            (paths[1] / "domains.csv").write_text(heading + "\n" + line[:-1] + "B", encoding="ascii")
            with self.assertRaisesRegex(ValueError, "APURAM differs on display 0"):
                route.compare_displays(paths)


@unittest.skipUnless(os.getenv("XSHARP_TEST_DOPPLER_ASCENT"), "Set XSHARP_TEST_DOPPLER_ASCENT")
class DopplerAscent(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.low, cls.rows, cls.warnings = route.paired(Path(os.environ["XSHARP_TEST_DOPPLER_ASCENT"]))

    def sample(self, n):
        return route.block(self.low, n)

    def at(self, pc):
        return [row[0] for row in self.rows if row[1] == pc]

    def test_corridor_band_motion_and_scroll_publication(self):
        folder = Path(os.environ["XSHARP_TEST_DOPPLER_ASCENT"]) / "normal"
        if not (folder / "domains.csv").is_file():
            self.skipTest("Prior WRAM-only control has no video")
        from PIL import Image

        def band(n):
            with Image.open(folder / f"native-{n}.png") as image:
                raw = image.convert("RGB").crop((0, 63, 256, 127)).convert("RGBA").tobytes()
                return memoryview(raw).cast("I")

        def scroll(n):
            return unpack_from("<h", self.sample(n), 0xB9)[0]

        colors, minima, matches, exact = [], [], [], []
        black = int.from_bytes(bytes((0, 0, 0, 255)), sys.byteorder)
        current = band(2999)
        for n in range(2999, 3053):
            following = band(n + 1)
            colors.append(len(set(current)))
            self.assertNotIn(black, set(current))
            minima.append(min(len(set(current[y:y + 256])) for y in range(0, len(current), 256)))
            # All five shifts score the same 252 columns. Other planes can still move.
            scores = [sum(current[x + dx] != following[x]
                          for y in range(0, len(current), 256) for x in range(y, y + 252))
                      for dx in range(5)]
            self.assertEqual(scores.count(min(scores)), 1, n)
            shift = scores.index(min(scores))
            self.assertEqual(shift, scroll(n) - scroll(n - 1), n)
            matches.append(shift == scroll(n + 1) - scroll(n))
            exact.append(scores[shift] == 0)
            if n == 3037:
                self.assertEqual((shift, scores[0], scroll(n), scroll(n + 1)), (0, 12, 715, 716))
            current = following
        self.assertEqual((min(colors), max(colors), min(minima)), (17, 32, 3))
        self.assertEqual((sum(matches), sum(exact)), (23, 1))

    def test_command_and_first_scripted_movement(self):
        self.assertEqual(self.at(0x009ABC), [828])
        self.assertEqual(self.at(0x03C11D), [1894])
        earlier = self.sample(1893)
        self.assertEqual((u(earlier, 0x09DD), u(earlier, 0x09E0), earlier[0x09DA]), (1599, 3750, 8))
        posted = self.sample(1894)
        self.assertEqual((u(posted, 0x09DD), u(posted, 0x09E0), u(posted, 0x0CD4),
                          u(posted, 0x0A88), posted[0x0A7B]), (1602, 3752, 1600, 1664, 0xE6))
        self.assertEqual(series((n, u(self.sample(n), 0x09DA)) for n in range(1895, 1950)), [
            (1895, 0x0266), (1904, 0x0466), (1905, 0x0666), (1948, 0x0866)])
        settled = self.sample(1948)
        self.assertEqual((u(settled, 0x09DD), u(settled, 0x09E0)), (1664, 3759))
        self.assertEqual((u(settled, 0x1E5D), u(settled, 0x1E60)), (1536, 3584))

    def test_camera_limits_and_signed_second_plane(self):
        # These four values are the logical scrolls before any host transform.
        points = {}
        for n in range(route.FIRST, route.LAST + 1):
            w = self.sample(n)
            self.assertEqual(tuple(w[0x1FAE:0x1FB0]), (13, 1), n)
            x, y, bx, by = (s(w, k) for k in (0x1E5D, 0x1E60, 0x1E9D, 0x1EA0))
            self.assertEqual((bx, by), (x // 2 - 128, y - 3072), n)
            points[n] = (x, y)
        self.assertEqual(len(set(points.values())), 1102)
        self.assertEqual(sum(points[n] == points[n - 1] for n in range(route.FIRST + 1, route.LAST + 1)), 1715)
        self.assertEqual(max(x for x, y in points.values() if y == 3584), 1536)
        self.assertEqual(max(y for x, y in points.values() if x == 1792), 3328)
        self.assertEqual([points[n] for n in range(2677, 2682)], [
            (1528, 3584), (1530, 3576), (1532, 3568), (1534, 3560), (1536, 3553)])
        for bound, display, xy in (
            (3583, 2678, (1530, 3576)), (3328, 2905, (1536, 3328)),
            (3071, 3284, (1792, 3069)), (2792, 3440, (1792, 2791)),
            (2688, 3609, (1792, 2687)), (2656, 3625, (1792, 2655)),
            (2608, 3649, (1792, 2607)), (2560, 3673, (1792, 2560))):
            self.assertEqual(next((n, value) for n, value in points.items() if value[1] <= bound),
                             (display, xy), bound)

    def test_arrival_during_wall_jump(self):
        self.assertEqual([(u(self.sample(n), 0x09DD), u(self.sample(n), 0x09E0), u(self.sample(n), 0x09DA),
                           s(self.sample(n), 0x09F4), u(self.sample(n), 0x1E60)) for n in range(3606, 3610)], [
            (1920, 2789, 0x0410, 979, 2693), (1919, 2785, 0x0410, 915, 2689),
            (1919, 2785, 0x0018, 192, 2689), (1919, 2784, 0x0018, 192, 2687)])
        self.assertEqual(series((n, u(self.sample(n), 0x09DA)) for n in range(3608, 3810)), [
            (3608, 0x0018), (3757, 0x021E), (3758, 0x041E), (3759, 0x0466),
            (3760, 0x0666), (3803, 0x0866)])
        self.assertEqual(series((n, u(self.sample(n), 0x1F1F)) for n in range(3440, 4089)),
                         [(3440, 0), (3802, 0x0D58)])


    def test_requested_bounds_and_mirrors(self):
        limits = [(n, tuple(u(self.sample(n), k) for k in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)))
                  for n in range(2600, 3651)]
        self.assertEqual(series(limits), [
            (2600, (256, 1536, 3584, 3584)), (2676, (1536, 1536, 3328, 3584)),
            (2893, (1536, 1792, 3328, 3328)), (3053, (1792, 1792, 2560, 3328)),
            (3608, (1792, 1792, 2560, 2560))])
        for n in range(route.FIRST, route.LAST + 1):
            w = self.sample(n)
            self.assertEqual(tuple(s(w, k) for k in (0xB5, 0xB7, 0xB9, 0xBB)),
                             tuple(s(w, k) for k in (0x1E5D, 0x1E60, 0x1E9D, 0x1EA0)), n)
        self.assertEqual([(r[1], r[3], r[17], r[18]) for r in self.rows if r[0] == 2529
                          and r[1] in (0x03B4CA, 0x04D180, 0x03B4D8)], [
            (0x03B4CA, 0x0CC8, 2, 0), (0x04D180, 0x0CC8, 1, 0), (0x03B4D8, 0x0CC8, 0, 0)])
        self.assertEqual(self.sample(2529)[0x1FE0], 1)

    def test_discovery_and_dispatch_do_not_share_a_clock(self):
        self.assertEqual(len(self.rows), 16073)
        self.assertEqual([(r[0], r[5], r[11], r[12]) for r in self.rows
                          if r[1] == 0x00DF75 and r[0] in (3440, 3625, 3649)], [
            (3440, 0x1518, 2791, 0), (3625, 0x0D18, 2655, 1), (3649, 0x0D58, 2607, 1)])
        self.assertEqual(self.at(0x01DCC7), list(range(3441, 3759)))
        self.assertEqual(self.at(0x01DD16), list(range(3442, 3608)))
        self.assertEqual(self.at(0x01DD66), [3607])
        self.assertEqual(self.at(0x01DDB7), [3608])
        self.assertEqual(self.at(0x01DE37), [3756])
        self.assertEqual(self.at(0x01DE76), [3758])
        self.assertEqual(self.at(0x0593D1), list(range(3756, route.LAST + 1)))
        self.assertEqual(self.at(0x059487), [3802])
        self.assertEqual([(r[1], r[2], r[3], r[12], r[13]) for r in self.rows if r[0] == 3756
                          and r[1] in (0x01DE37, 0x00DCC0, 0x0593D1)], [
            (0x01DE37, 1341900802, 0x1518, 1, 0),
            (0x00DCC0, 1341927710, 0x17E8, 0, 0),
            (0x0593D1, 1341934160, 0x0D58, 0, 0)])
        self.assertEqual(series((n, u(self.sample(n), 0x1518)) for n in range(3439, 3761)), [
            (3439, 0), (3440, 1), (3441, 0x0201), (3607, 0x04FF), (3608, 0x06FF),
            (3674, 0x08FF), (3756, 0x0AFF), (3758, 0)])
        for n in range(3649, 3756):
            w = self.sample(n)
            self.assertEqual((u(w, 0x0D18), w[0x0D22], u(w, 0x0D58), w[0x0D62],
                              u(w, 0x0D5A), w[0x1F25]), (1, 2, 1, 0x5E, 0, 1), n)
        self.assertEqual([(s(self.sample(n), 0x09F4), self.sample(n)[0x0A7B],
                           self.sample(n)[0x0A03] & 4) for n in (3756, 3757, 3758)],
                         [(915, 0x9E, 0), (0, 0, 4), (0, 0xE6, 4)])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 for the occupancy control")
    def test_rate_control_on_the_observed_camera_path(self):
        from test_x3_doppler_opacity import DopplerOpacity, coverage, differences, loaded
        DopplerOpacity.setUpClass()
        view = coverage(loaded(), DopplerOpacity.tiles)
        seen = {}
        results = {}
        for n in range(route.FIRST, route.LAST + 1):
            w = self.sample(n)
            pair = (u(w, 0x1E5D), u(w, 0x1E60))
            if pair not in seen:
                seen[pair] = differences(view, *pair)
            results[n] = seen[pair]
        self.assertEqual(len(seen), 1102)
        # The two observations bracket the camera position inferred from the corridor image.
        self.assertNotIn((1688, 3328), seen)
        for n, x in ((3037, 1687), (3038, 1689)):
            w = self.sample(n)
            self.assertEqual((u(w, 0x1E5D), u(w, 0x1E60)), (x, 3328))
            self.assertEqual(results[n], (0, 64, 16386, 0))
            self.assertEqual([j for j in range(224)
                              if not (view(0, x, 3329+j) | view(1, x//2-128, 385+j))], list(range(63, 127)))
        self.assertEqual({(native_clear, gain) for native_clear, _, _, gain in seen.values()}, {(0, 0)})
        self.assertEqual([(n, other) for n, (_, other, _, _) in results.items() if other],
                         [(n, 64) for n in range(2999, 3053)])
        losses = [(n, loss) for n, (_, _, loss, _) in results.items() if loss]
        self.assertEqual([n for n, _ in losses], list(range(2678, 3256)))
        self.assertEqual((losses[0], losses[-1]), ((2678, 832), (3255, 102)))
        self.assertEqual(sum(loss for _, loss in losses), 5298097)
        self.assertEqual(max(loss for _, loss in losses), 16386)


if __name__ == "__main__":
    unittest.main()
