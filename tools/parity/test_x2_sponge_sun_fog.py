"""B207. Stage 02 solar and fog transitions, secondary colors and HDMA handoff."""
from copy import deepcopy
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_sponge_sun_fog as weather


def sky_digests(image):
    """Hash sun offsets and full fog operands, before composition or global brightness."""
    p = weather.stage(image)
    surface = weather.fog_source(image)
    light, sun, fog = sha256(), sha256(), sha256()
    for t in range(881):
        if t == 96:
            weather.launch(p, image, 2)
        weather.advance(p, t, capture=True)
        mask, fixed, _, offsets = weather.publish(p)
        light.update(bytes([mask, p.byte(0xB4)]))
        if mask == 48:
            sun.update(bytes(fixed))
            for base, table in zip((592, 296), offsets, strict=True):
                sun.update(bytes(v-base for v in table))
        if mask == 32:
            channels = [[], [], []]
            for i in range(3):
                word = p.word(0x0312+2*i)
                for j in range(3):
                    v = word >> (5*j) & 31
                    channels[j].append((v << 3) | (v >> 2))
            maps = [bytes.maketrans(b"\x01\x02\x03", bytes(values)) for values in channels]
            rows = []
            for y, row in enumerate(surface):
                x = offsets[0][y % 32]
                rows.append(row[x:] + row[:x])
            dots = b"".join(rows)
            for table in maps:
                fog.update(dots.translate(table))
    return [d.hexdigest() for d in (light, sun, fog)]


class SpongeSunFog(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.doc = weather.read()

    def test_report_and_camera_timeline(self):
        self.assertEqual(weather.render(self.doc), weather.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        n = self.doc["native"]
        self.assertEqual(n["changes"][9], [226, 2, 10, 2, 32, 20, 10])
        self.assertEqual(n["changes"][12:14], [[726, 2, 6, 0, 0, 0, 10], [727, 1, 6, 4, 0, 59, 6]])
        self.assertEqual(n["changes"][-1], [857, 0, 2, 4, 48, 19, 2])
        self.assertEqual(n["croaker"][2:7], [[226, 1, 2, 1], [227, 2, 2, 0], [726, 2, 2, 0],
                                            [727, 2, 1, 0], [728, 1, 1, 1]])
        self.assertEqual(n["misses"]["first"], [232, 3045, 0])
        self.assertEqual(n["misses"]["firstColor"], [246, 5152, 3006])
        self.assertEqual(n["misses"]["peak"], [337, 12323, 12323])

    def test_index_changes_need_distinct_colors(self):
        rows = [bytes([1, 2]*128)]*224
        last = [0]*31+[1]
        self.assertEqual(weather.shift_misses(rows, [0]*32, last, [1, 1, 3]), (1792, 0))
        self.assertEqual(weather.shift_misses(rows, [0]*32, last, [1, 2, 3]), (1792, 1792))
        self.assertEqual(weather.shift_misses(rows, [0]*32, [2]*32, [1, 2, 3]), (0, 0))

    def test_reject_modified_observations(self):
        for keys in (("native", "queue", 1, 0), ("native", "brightness", 4, 1),
                     ("native", "pixels", 1), ("native", "croaker", 4, 3), ("native", "misses", "colors"),
                     ("managed", "columns", 5), ("recording", "held", 1)):
            altered = deepcopy(self.doc)
            node = altered
            for key in keys[:-1]:
                node = node[key]
            node[keys[-1]] += 1
            with self.subTest(keys=keys), self.assertRaises(ValueError):
                weather.verify(altered)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_SCENE_DIR"), "Private Basic Movements capture required")
    def test_solar_shadow_handoff(self):
        self.assertEqual(weather.recording(os.environ["XSHARP_TEST_SCENE_DIR"]), self.doc["recording"])


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Private X2 USA image required")
class SpongeSunFogReplay(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.doc = weather.read()
        cls.image = weather.asm.load_game("X2")
        cls.native, cls.states = weather.study(cls.image)

    def test_display_operands_for_the_managed_stage(self):
        self.assertEqual(sky_digests(self.image), [
            "01e7265918b8f79a82c2229328995d9d424059ae1656b5d9d237a908bff14aa7",
            "1a698799a44930b7caf81ad527bb115cf2894358166feb0ffb02d49e1804f479",
            "d51fe01d2d1eabb1e53a837af52381e04e9a44a09dcfc3a796e06af217a6dc21",
        ])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CURRENT_BUILD"), "Set XSHARP_TEST_CURRENT_BUILD to a fresh test build")
    def test_current_transition_matches_the_native_fog_divider_and_exit(self):
        from managed_field_symbols import current_documents
        build = Path(os.environ["XSHARP_TEST_CURRENT_BUILD"]).resolve(strict=True)
        lines = weather.run_control(build, weather.PROGRAM, current_documents(build, weather.SOURCES), x2_gameplay=True)
        host = [list(map(int, line.split())) for line in lines]
        comparison = weather.compare(self.states, host)
        self.assertEqual(comparison["columns"], [0] * 7, comparison["first"])

    def test_color_and_port_writes(self):
        self.assertEqual(self.native, self.doc["native"])
        self.assertEqual(weather.fog_colors(self.image, 0), [0]*3)
        self.assertEqual(weather.fog_colors(self.image, 30), [0x3D8E, 0x354C, 0x312B])
        self.assertEqual(weather.fog_colors(self.image, 499), [0x400, 0, 0])
        self.assertEqual(weather.fog_colors(self.image, 500), [0]*3)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_PIPE_BUILD"), "Pinned net9.0 build required")
    def test_managed_reload_and_last_toggle(self):
        host = weather.managed(os.environ["XSHARP_TEST_X2_PIPE_BUILD"])
        self.assertEqual(weather.compare(self.states, host), self.doc["managed"])
        self.assertEqual([r[5] for r in self.states[226:232]], [2, 1, 3, 2, 1, 3])
        self.assertEqual([r[5] for r in host[226:232]], [2, 1, 5, 4, 3, 2])


if __name__ == "__main__":
    unittest.main()
