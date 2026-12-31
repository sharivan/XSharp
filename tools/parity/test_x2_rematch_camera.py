"""B400 and B401. Keep the completed hub transfer separate from the first pad."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_rematch_camera as camera


class RematchCamera(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = camera.read()
        cls.r = cls.data["route"]
        cls.windows = cls.data["windows"]
        cls.samples = {name: {row[0]: row for row in value["samples"]}
                       for name, value in cls.windows.items()}

    def test_render_and_comparisons(self):
        self.assertEqual(camera.render(self.data), camera.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        self.assertEqual(set(self.windows), set(camera.LABELS))
        self.assertEqual(self.data["calls"], 5*32 + 4*225)
        for name, w in self.windows.items():
            self.assertNotIn("player", w["changes"])
            self.assertEqual(w["visits"], 225 if name.startswith("hub") else 32)
            self.assertEqual(len(w["digest"]), 64)
            self.assertEqual(self.samples[name].keys(), camera.SAMPLES & set(range(225) if name.startswith("hub")
                                                                            else range(480, 512)))

    def test_initial_and_completed_routes(self):
        a, b = self.r["enter"], self.r["reloaded"]
        self.assertEqual(a[0], [2767, 0, 1, 0])
        self.assertEqual(b[0], [2767, 0, 1, 64])
        self.assertEqual(a[1:3], b[1:3])
        self.assertEqual((len(a[1]), a[2], a[3], b[3]), (9, [512, 768, 384, 768], 139, 108))
        self.assertEqual(self.r["room"][0], [2767, 0, 8, 0])
        self.assertEqual(self.r["room"][2], [1584, 1792, 1536, 1792])
        self.assertEqual(self.r["firstContact"][1][1:5], [680, 762, 512, 662])
        self.assertEqual(self.samples["hub"][207][1:5], [672, 767, 512, 662])
        self.assertEqual(dict(self.r["returnPads"])[0x15A8], 7)
        self.assertNotIn(8, dict(self.r["returnPads"]).values())

    def test_victory_and_worker(self):
        self.assertEqual([hp for _, hp, *_ in self.r["hits"]], list(range(29, 0, -3)) + [0])
        self.assertEqual([self.r["hits"][i][0] for i in (0, -1)], [552, 1626])
        self.assertEqual(self.r["requests"], [5, 0, 0])
        self.assertEqual(self.r["events"][0], [1688, 0x2AC016])
        self.assertEqual(self.r["events"][-4:], [[2270, pc] for pc in (0x8F095, 0x8E2F1, 0x8F0AE, 0x9932)])
        self.assertEqual(self.r["stages"], [[0, 0], [62, 1], [154, 2], [246, 3], [368, 4], [488, 5], [520, 255]])
        self.assertEqual(self.r["finish"], [0, 0x1FF, 6, 8, 8, 108])
        self.assertEqual([row[2:5] for row in self.r["writes"] if row[0] == 2270],
                         [[0x1FB4, 1, 8], [0x1F36, 128, 8], [0x1FD9, 64, 8]])

    def test_deferred_hub_top(self):
        for point, index, x, a, b, y, cost in self.data["controls"]["arrival"]:
            self.assertEqual(index, 0x703 + 31*point)
            self.assertEqual(x, index & 255)
            self.assertEqual((a, b, y, cost), ((256, 512, *([1024]*6), 1792, 1280)[point], a, 768, 802))
        self.assertEqual([row[1:5] for row in self.r["writes"] if row[0] == -3],
                         [[0xE609, 0x1E6A, 768, 16], [0xE60C, 0x1E78, 768, 16]])
        self.assertEqual([row[1:] for row in self.r["writes"] if row[0] == 32 and row[3] == 512],
                         [[0xE688, 0x1E6A, 512, 16, 0x9D8, 16, 16],
                          [0xE68B, 0x1E78, 512, 16, 0x9D8, 16, 16]])
        for t, top in ((31, 768), (32, 512)):
            self.assertEqual(self.samples["hub"][t][3:5], [384, 784])
            self.assertEqual(self.samples["hub"][t][7:12:4], [top, top])

    def test_top_controls(self):
        self.assertEqual(self.windows["hubNoEffective"]["changes"],
                         {"effective": [32, 80, 49], "clocks": [32, 81, 50]})
        for scenario in ("hubNoRequest", "hubNoWrites"):
            self.assertEqual(self.windows[scenario]["changes"]["camera"], [87, 224, 138])
            for t, y in ((86, 768), (87, 765), (224, 662)):
                self.assertEqual(self.samples["hub"][t][4], y)
                self.assertEqual(self.samples[scenario][t][4], 768)

    def test_meter_divider_and_stage(self):
        for stage, hp, divider, after, timer, released, *words in self.data["controls"]["meter"]:
            self.assertEqual(timer, 3 - divider)
            self.assertEqual(after, 160 if hp == 31 and divider == 1 else hp)
            self.assertEqual(bool(released), divider == 1 and (hp & 127) == 32)
            self.assertEqual(words[:4], [1536, 1536, 1792, 1808])
            release = [0, 3840, 1816, 1816] if stage == 12 else [4096, 7680, 792, 792]
            self.assertEqual(words[4:], release + [64, 192] if released else words[:4] + [128, 128])
        self.assertEqual(self.r["hp"], [[416 + 2*n, n] for n in range(1, 33)])
        self.assertEqual(self.data["managedOpening"][-1], [482, 11, 32, 3, 1714, 1981])
        self.assertEqual(self.r["changes"][-2], [482, 2, 4, 0, 1714, 1981])

    def test_release_order_and_timing(self):
        writes = [v for v in self.r["writes"] if v[0] == 482]
        self.assertEqual([v[1] for v in writes], sorted(camera.LIMIT | camera.FOCUS))
        self.assertEqual([v[2] for v in writes], [0x1E6E, 0x1E70, 0x1E78, 0x1E7E, 0x1E84, 0x1E86])
        self.assertEqual([v[3] for v in writes], [0, 3840, 1816, 1816, 64, 192])
        self.assertEqual([v[4:] for v in writes], [[16, camera.BODY, 16, 16]]*6)
        self.assertEqual(self.samples["room"][482][3:9], [1536, 1808, 1534, 1538, 1810, 1810])
        self.assertEqual(self.samples["room"][483][3:5], [1534, 1810])
        self.assertEqual(self.samples["roomLate"][483][3:5], [1536, 1808])
        self.assertEqual(self.windows["roomLate"]["changes"]["camera"], [483, 490, 8])
        self.assertEqual(self.windows["roomLate"]["changes"]["clocks"], [482, 491, 10])

    def test_focus_and_requests(self):
        target = self.samples["room"][489]
        self.assertEqual((target[1] - target[3] - target[13], target[5]), (-2, 0))
        self.assertEqual(self.samples["roomNoFocus"][489][5], 1520)
        self.assertEqual(self.samples["roomNoFocus"][511][3], 1478)
        self.assertEqual(self.samples["room"][511][3], 1520)
        self.assertEqual(self.windows["roomNoFocus"]["changes"]["camera"], [491, 511, 21])
        for scenario in ("roomNoRequest", "roomNoWrites"):
            self.assertEqual(self.windows[scenario]["changes"]["camera"], [483, 511, 29])
            self.assertEqual(self.samples[scenario][511][3:5], [1536, 1808])

    def test_synthetic_mask_must_leave_ostrich_open(self):
        for value in (-1, 64, 255, 256):
            with self.assertRaises(ValueError):
                camera.victory(None, prior_mask=value)

    def test_mutations(self):
        for path in (("route", "hits", 0, 0), ("windows", "roomLate", "clocks"),
                     ("route", "writes", 0, 1), ("controls", "arrival", 0, 2),
                     ("route", "stages", 1, 0), ("managedOpening", 1, 3)):
            damaged = deepcopy(self.data)
            node = damaged
            for key in path[:-1]:
                node = node[key]
            node[path[-1]] += 1
            with self.assertRaises(ValueError):
                camera.check(damaged)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires approved X2 revision")
    def test_cpu_controls(self):
        self.assertEqual(camera.controls(camera.asm.load_game("X2")), self.data["controls"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_REMATCH_BUILD") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires the approved X2 image and trusted component build")
    def test_full_route(self):
        build = Path(os.environ["XSHARP_TEST_X2_REMATCH_BUILD"]).resolve(strict=True)
        self.assertEqual(camera.study(camera.asm.load_game("X2"), build), self.data)


if __name__ == "__main__":
    unittest.main()
