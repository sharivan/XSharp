"""X2 USA, Crystal Snail. B238 downhill motion and B241 vehicle-only bridge."""
from copy import deepcopy
import hashlib
import struct
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
from test_x2_bank01_pickups import foreground
from test_x2_bank03_rabbit import ARMOR, PILOT, boarding_samples, hit, mounted, step
from test_x2_bank08_ice import prepare, signed
from test_x2_bank08_jump_clearance import update


def slope(base, direction, sampled, burner):
    p = deepcopy(base)
    x, y = (648, 627) if direction > 0 else (1880, 1251)
    prepare(p, x, y, x, y, 0, 0)
    right = 64 if direction > 0 else 0
    for a, v in ((0x1E5D, x-128), (0x1E60, y-128), (0x1E66, x-128), (0x1E68, x-128),
                 (0x1E6C, y-128), (0x09D6, 0x0D37), (0x0A09, 0x9609)):
        p.put(a, v, 2)
    for a, v in ((0x1F18, 9), (0x09D9, 2), (0x09DA, 0x5C if burner else 0),
                 (0x09F6, right), (0x0A03, 4), (0x09DC, 64), (0x09DF, 128),
                 (0x09E9, right), (0x0A41, right), (0x1FD1, 16)):
        p.put(a, v)
    if sampled:
        p.run(0xCF10, stop=(0xCF21,), limit=3000)
    return p, x * 256 + 64


def bridge(image, x, y, shape=0xB2B0, free=40):
    p = foreground(image, 6)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[6]
    for a, v in ((0x09C5, row[3]), (0x09C8, row[8])):
        p.put(a, v, 3)
    p.put(0x1FEC, row[3] >> 16)
    for a, v in ((0x1E5D, 1344), (0x1E60, 1096), (PILOT, 1), (PILOT + 5, 1472), (PILOT + 8, 1208),
                 (PILOT + 10, 0x4F), (ARMOR, 1), (ARMOR + 5, x), (ARMOR + 8, y), (ARMOR + 32, shape)):
        p.put(a, v, 2)
    for i in range(free, 40):
        p.put(0x1818 + i * 32, 1)
    p.d = PILOT
    p.run(0x059145, limit=18000)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CrystalSnail(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_landing_pulse_reaches_the_half_speed_background_after_camera_motion(self):
        from native_probe import M
        p = mounted(self.image)
        p.d = ARMOR
        for offset, value, size in ((2, 24, 2), (16, 0, 1), (43, 4, 1), (54, 0, 2), (58, 0, 2)):
            p.put(ARMOR + offset, value, size)
        p.run(0x038569)
        self.assertIn(0x08DFB2, p.trace)
        for tick in range(10):
            p.d = 0x1E58
            y = 1174 + tick
            p.put(0x1E60, y, 2)
            p.run(0x00E135)
            p.d = 0x1E98
            p.p &= ~M
            p.put(p.d + 12, 0, 2)
            p.run(0x00E085)
            pulse = int(tick in (1, 3, 5, 7))
            self.assertEqual((p.word(0x1E60), p.word(0x1EA0)), (y + 2 * pulse, y // 2 + pulse))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_RABBIT_SHAFT"), "Requires paired --shaft observations")
    def test_rabbit_shaft_opening_and_emitters(self):
        root = Path(os.environ["XSHARP_TEST_X2_RABBIT_SHAFT"])
        data = root / "normal/actors.csv"
        if not data.is_file():
            self.skipTest("Older --shaft observations omit the slot clocks")
        self.assertTrue(data.read_bytes() == (root / "paused/actors.csv").read_bytes())
        records = {n: fields for n, *fields in (list(map(int, line.split(","))) for line in data.read_text().splitlines())}
        for n in range(1067, 1236):
            row = records[n]
            # Eleven fields per record, with READY after both palettes and emitters.
            self.assertEqual(row[51], int(1068 <= n < 1232), n)
            self.assertEqual(row[2], 33 + max(0, n - 1232), n)
        for n, state, timers in ((1068, 0, (0, 0)), (1069, 2, (0, 0)), (1070, 4, (47, 79)), (1420, 4, (15, 75))):
            self.assertEqual(tuple(records[n][i] for i in (8, 19)), (state, state), n)
            self.assertEqual(tuple(records[n][i] for i in (12, 23)), timers, n)
        for offset, first in ((29, 2157), (40, 2183)):
            for age, image in ((0, 8), (1, 8), (2, 10), (48, 14), (49, 8)):
                entry = records[first + age][offset:offset + 11]
                self.assertEqual((entry[3], entry[7] & 127), (0x44, image), (first, age))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_RABBIT_SHAFT"), "Requires paired --shaft observations")
    def test_rabbit_shaft_displays(self):
        from io import BytesIO
        from PIL import Image
        root = Path(os.environ["XSHARP_TEST_X2_RABBIT_SHAFT"])
        if not (root / "normal/2204.png").is_file():
            self.skipTest("Older --shaft observations only include memory")
        screen = hashlib.sha256()
        for n in range(2204, 2315):
            data = (root / "normal" / f"{n}.png").read_bytes()
            self.assertTrue(data == (root / "paused" / f"{n}.png").read_bytes(), n)
            with Image.open(BytesIO(data)) as image:
                self.assertEqual(image.size, (256, 224))
                screen.update(image.convert("RGB").tobytes())
        self.assertEqual(screen.hexdigest(), "e054670f73307cef2e28109fe26e1d8997c996fb4dbc7dddfe1642b1a751e774")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_RABBIT_SHAFT"), "Requires paired --shaft observations")
    def test_from_ready_through_both_battons_to_the_spike_floor(self):
        root = Path(os.environ["XSHARP_TEST_X2_RABBIT_SHAFT"])
        data = (root / "normal/probe.csv").read_bytes()
        self.assertEqual(data, (root / "paused/probe.csv").read_bytes())
        rows = data.splitlines()
        self.assertEqual(rows[0], b"901,935")
        log = {v[0]: v for line in rows[1:] if (v := tuple(map(int, line.split(b","))))}
        self.assertEqual(log[1420][22:24], (221, 62622))
        path = hashlib.sha256()
        mounted = hashlib.sha256()
        for n in range(1421, 2431):
            row = log[n]
            self.assertEqual(row[22], (log[n-1][22] + 1) & 255)
            self.assertEqual(row[3], 16 if n < 1664 else 15)
            self.assertEqual(row[6] == 44, n >= 1913)
            self.assertEqual(bool(row[24]), 2198 <= n < 2227)
            if n <= 2268:
                self.assertEqual(row[25], 13 if n >= 2227 else 0)
            if n >= 2314:
                self.assertEqual(row[25], 0)
            x, y = row[17]*256 + row[31], row[18]*256 + row[32]
            path.update(struct.pack("<iiHHBii", row[8]*256 + row[26], row[9]*256 + row[27],
                                    row[28], -row[29] & 65535, row[3], x, y))
            path.update(struct.pack("<HHH", row[23], row[1], row[2]))
            if n >= 1913:
                self.assertEqual(row[94], 32 if n < 2204 else 158 if n == 2204 else 30, n)
            if 2245 <= n <= 2249:
                # $2F:F7E9 reads the previous draw window. The hidden
                # pass selects retirement without integrating a third time.
                self.assertEqual(row[95:97], (1, 2) if n <= 2247 else (1, 4) if n == 2248 else (0, 0))
                self.assertEqual(row[99:102] + row[104:106], (
                    (1516, 1124, 29, 0, 0),
                    (1513, 1126, 29, 226, 30),
                    (1511, 1128, 29, 196, 60),
                )[min(2, n - 2245)])
            if 1913 <= n <= 2268:
                mounted.update(struct.pack("<iiHHB", x, y, row[8], row[9], row[3]))
        self.assertEqual(path.hexdigest(), "70f4390c9adb70e1b092903a5b8af476b559b534d98ffb6d5188ef023c73a158")
        self.assertEqual(mounted.hexdigest(), "66e0270bb503c638b676012581b6058bcab8aeaa8e8ab0b06a889c4a0d251372")

        # Replay the second bat alone with the observed player and camera.
        # The first contact occurs before the next steering step.
        p = foreground(self.image, 6)
        v = 0x0D18
        for address, value in ((v, 1), (v+5, 524), (v+8, 597), (v+10, 0x50), (0x09D8, 0x201),
                               (0x09F8, 0xA153), (0x09FF, 16), (0x1E66, 300), (0x1E6C, 740)):
            p.put(address, value, 2)
        for n in range(1600, 1667):
            row = log[n]
            for address, value in ((0x09DD, row[8]), (0x09E0, row[9]), (0x1E5D, row[1]), (0x1E60, row[2])):
                p.put(address, value, 2)
            for address in (0xE9, 0xEA, 0xA4, 0x09D3, 0x1F1E):
                p.put(address, 0)
            p.run(0x00D1C1, limit=20000)
            self.assertEqual(tuple(p.byte(v+i) for i in range(4)) + (p.word(v+5), p.word(v+8)), row[49:55], n)
            self.assertEqual(p.byte(0x09FF) & 127, row[3], n)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_RABBIT_ARMS") and os.environ.get("XSHARP_TEST_X2_RABBIT_FULL"),
                         "Requires paired --shaft --shaft-armor arms and full observations")
    def test_rabbit_armored_displays(self):
        from io import BytesIO
        from PIL import Image

        for gear, mask, repeat, digest in (
                ("ARMS", 2, 2248, "acb235fce45efb2a82427505a808f87a6149e4094930766fee62f9af3fb7bd52"),
                ("FULL", 15, 2236, "5637c50a65f6be746c633f1325bd92cebf9372b1e3509545b62573b4db6f403e")):
            root = Path(os.environ[f"XSHARP_TEST_X2_RABBIT_{gear}"])

            def paired(name):
                data = (root / "normal" / name).read_bytes()
                self.assertTrue(data == (root / "paused" / name).read_bytes(), name)
                return data

            def displays(first, last, expected):
                clock = previous = None
                screen = hashlib.sha256()
                for n in range(first, last + 1):
                    ram = paired(f"{n}-WRAM.bin")
                    self.assertEqual(ram[0x1FD0], mask, n)
                    with Image.open(BytesIO(paired(f"{n}.png"))) as image:
                        pixels = image.convert("RGB").tobytes()
                    if n == repeat:
                        self.assertEqual(clock, ram[0x9CC])
                        self.assertTrue(previous == pixels)
                        for domain in ("VRAM", "OAM", "CGRAM"):
                            self.assertTrue(paired(f"{n}-{domain}.bin") == paired(f"{n-1}-{domain}.bin"))
                        continue
                    if clock is not None:
                        self.assertEqual(ram[0x9CC], (clock + 1) & 255, n)
                    screen.update(pixels)
                    clock, previous = ram[0x9CC], pixels
                self.assertEqual(screen.hexdigest(), expected)

            if mask == 2:
                for n in range(1942, 1964):
                    ram = paired(f"{n}-WRAM.bin")
                    self.assertEqual(ram[0x1878], int(n < 1963))
                    if n < 1963:
                        self.assertEqual((ram[0x1882], ram[0x1889], ram[0x188E], ram[0x188F] & 127),
                                         (0x10, 0x2B, 0x1E, 36 + min(4, (n - 1942) // 4)))
                displays(1900, 2010, "11b6173931b939b0585915759131ce98c098679d9c5c216e81cc8e1735c41cb3")
            displays(2204, 2314, digest)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_RABBIT_SHAFT"), "Requires paired --shaft observations")
    def test_rabbit_landing_companion_on_the_spike_floor(self):
        from native_obj_order import Submission, project, unpack
        root = Path(os.environ["XSHARP_TEST_X2_RABBIT_SHAFT"])

        def paired(n, domain):
            rel = f"{n}-{domain}.bin"
            data = (root / "normal" / rel).read_bytes()
            self.assertTrue(data == (root / "paused" / rel).read_bytes(), rel)
            return data

        # Project the transferred OBJ entries, including clipped pieces
        # and overlaps. Earlier OAM wins, so paint in reverse order.
        from native_obj_order import ink

        def check_plane(first, last, matches, digest):
            trace = hashlib.sha256()
            for n in range(first, last+1):
                vram = paired(n, "VRAM")
                paired(n, "CGRAM")
                plane = bytearray(256 * 224)
                for entry in reversed(unpack(paired(n, "OAM"))):
                    if not matches(entry):
                        continue
                    for row in range(entry.y, entry.y + entry.side):
                        y = row & 255
                        if y >= 224:
                            continue
                        for x in range(max(entry.x, 0), min(entry.x + entry.side, 256)):
                            if color := ink(entry, vram, x, y):
                                plane[y * 256 + x] = color & 15
                trace.update(plane)
            self.assertEqual(trace.hexdigest(), digest)

        check_plane(2206, 2227, lambda e: e.attr & 127 == 0x61 and 164 <= e.tile <= 167,
                    "2aab8a8bf35055d2600712cd04b4b35aa7d526b38f96a7a09d82c7130a7a4204")
        check_plane(2228, 2314, lambda e: e.attr & 127 == 0x38 and e.tile in (94, 126),
                    "5a4b45a36e40996d6143e4ce6b7f1678bfbfcc755b986e8dca7c914bc3fc42f7")
        check_plane(2254, 2275, lambda e: e.attr == 0x6B and 152 <= e.tile <= 157,
                    "2e9b93aaf25c425cf8a31ba849a82b4ed90360b1d9e2283280323c37b3984add")

        # $2C/13 follows the vehicle even on blink frames. The OAM position
        # changes with the number of earlier submissions, including the hull.
        expected = ()
        for n in range(2204, 2229):
            ram = paired(n, "WRAM")
            obj = unpack(paired(n, "OAM"))
            self.assertEqual(hashlib.sha256(paired(n, "VRAM")[0xF480:0xF500]).hexdigest(),
                             "c6cc27c12749ce816e6176f264e83d5291f99dc700c639f60385f655f0cfce5b")
            self.assertEqual(hashlib.sha256(paired(n, "CGRAM")[256:288]).hexdigest(),
                             "e2e3ad93522d4e864717e80d652c473404e84589ffbb4d92ba20f79b06c72bf8")
            actual = tuple(o for o in obj if 164 <= o.tile <= 167 and o.attr & 127 == 0x61 and o.y < 224)
            self.assertEqual(actual, expected, n)
            expected = ()
            slot = ram[0x1878:0x1898]
            active = slot[0] and slot[10] == 0x2C and slot[11] == 19
            self.assertEqual(bool(active), 2205 <= n <= 2225, n)
            if n == 2227:
                self.assertEqual((slot[10], ram[0x18A2], ram[0x18C2]), (0x37, 0x10, 0x10))
            if not active:
                continue
            pose = 42 + min(4, (n - 2205) % 12 // 2)
            self.assertEqual((slot[17], slot[18], slot[22], slot[23] & 127), (0x61, 4, 30, pose))
            if n > 2205:
                x, y = struct.unpack_from("<HxH", slot, 5)
                self.assertEqual((x, y), struct.unpack_from("<HxH", ram, ARMOR + 5))
                camera = struct.unpack_from("<HxH", ram, 0x1E5D)
                actor = Submission(0x1878, 4, x, y, slot[17], slot[22], pose, 0)
                start = (28, 73, 32, 74, 33, 74, 33, 71, 30, 71, 30, 72, 31, 69, 28, 69, 26, 68, 27, 67)
                expected = tuple(p.entry for p in project("X2", self.image, [actor], camera, start[n-2206]))

        debris = hashlib.sha256()
        count = 0
        for n in range(2227, 2315):
            ram = paired(n, "WRAM")
            for a in range(0x1818, 0x1D18, 32):
                if not ram[a] or ram[a+10] != 0x37:
                    continue
                x, y = struct.unpack_from("<HxH", ram, a + 5)
                debris.update(struct.pack("<HHBiiBB", n, a, ram[a+23] & 127, 256*x + ram[a+4],
                                          256*y + ram[a+7], ram[a+14] == 129, ram[a+16]))
                count += 1
        self.assertEqual(count, 924)
        self.assertEqual(debris.hexdigest(), "1da730b2c079a59fd58f0d84b6def36bb400be5c1d56bc07599dde092790ce69")

        # $10/13 is a separate submission in front of the two $09 clouds.
        # On creation it has a pose but hasn't entered the display queue.
        expected = ()
        for n in range(2250, 2279):
            wram = paired(n, "WRAM")
            obj = unpack(paired(n, "OAM"))
            tiles = paired(n, "VRAM")[0xF300:0xF3C0]
            colors = paired(n, "CGRAM")[416:448]
            self.assertEqual(hashlib.sha256(tiles).hexdigest(),
                             "8ec3346e5e15500453e756cb9321526b58e6573520440d9c115147a52382e634")
            self.assertEqual(hashlib.sha256(colors).hexdigest(),
                             "1610c24c3f6f56a224a664f9847c9704a6eff3303c13e8f971e8d27116ba6534")
            actual = tuple(o for o in obj if 152 <= o.tile <= 157 and o.attr == 0x6B and o.y < 224)
            self.assertEqual(actual, expected, n)
            expected = ()
            slot = wram[0x18B8:0x18D8]
            active = slot[0] and slot[10] == 16 and slot[13] == 19
            self.assertEqual(bool(active), 2253 <= n <= 2273, n)
            if not active:
                continue
            x, y = struct.unpack_from("<HxH", slot, 5)
            pose = min(40, 36 + (n - 2253) // 4)
            self.assertEqual((x, y, slot[17], slot[18], slot[22], slot[23] & 127),
                             (1520, 1302, 0x6B, 0, 30, pose))
            if n > 2253:
                camera = struct.unpack_from("<HxH", wram, 0x1E5D)
                actor = Submission(0x18B8, 0, x, y, slot[17], slot[22], pose, 0)
                expected = tuple(p.entry for p in project("X2", self.image, [actor], camera, 18))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_RABBIT_SHAFT"), "Requires paired --shaft observations")
    def test_fixed_color_owner_stays_between_the_palette_programs(self):
        from native_probe import Probe
        root = Path(os.environ["XSHARP_TEST_X2_RABBIT_SHAFT"])
        data = (root / "normal/cycle.csv").read_bytes()
        self.assertEqual(data, (root / "paused/cycle.csv").read_bytes())
        log = {v[0]: v for line in data.splitlines() if (v := tuple(map(int, line.split(b","))))}
        self.assertEqual(log[1022][2], 0)
        self.assertEqual(log[1420][4:9], (10, 39, 6, 0, 1280))
        p = Probe(self.image, db=6)
        p.put(0x1838, 1)
        p.put(0x1842, 0x27)
        for i in range(0xCB, 0xCE):
            p.put(i, 224)
        for n in range(1023, 2431):
            if n >= 1069:
                p.run(0xD008, limit=10000)
            self.assertEqual(log[n][2:], (p.byte(0x1838), p.byte(0x1839), p.byte(0x183A),
                             p.byte(0x1842), p.byte(0x1848), p.word(0x184C), p.word(0x1850),
                             *(p.byte(i) for i in range(0xC9, 0xCE))), n)
        # A second copy from a later checkpoint must not reset the cycle.
        p.put(0x1858, 1)
        p.put(0x1862, 0x27)
        p.run(0xD008, limit=10000)
        self.assertEqual((p.byte(0x1838), p.byte(0x183A), p.byte(0x1858)), (1, 12, 0))

    def test_burner_release_after_walking_down_the_ice_ramp(self):
        base = foreground(self.image, 6)
        base.run(0xCE41, limit=1400)
        base.put(0x7F5E, 0)
        base.put(0x6620, 0)
        p, _ = slope(base, 1, True, True)
        x, y = 184768, 170052
        for address, value in ((0x09DD, x >> 8), (0x09E0, y >> 8), (0x09FA, x >> 8), (0x09FC, y >> 8)):
            p.put(address, value, 2)
        p.put(0x09DC, x & 255)
        p.put(0x09DF, y & 255)
        p.run(0xCF10, stop=(0xCF21,), limit=3000)
        for t in range(9):
            row = update(p, t, 0x8001)
            self.assertEqual(row[0] - x, 2157 if t <= 6 else 1008 if t == 7 else 2141)
            self.assertEqual((row[2], row[4], row[6]), (1141, 0x5C if t <= 6 else 8, 4 if t < 6 else 0))
            x = row[0]

    def test_prior_ice_drift_with_dash_and_ground_burner(self):
        base = foreground(self.image, 6)
        base.run(0xCE41, limit=1400)
        base.put(0x7F5E, 0)
        base.put(0x6620, 0)
        rows = ["direction,sampled,burner,visit,x,bottom,vx,slope,action,flags"]
        for direction in (1, -1):
            for sampled in (True, False):
                for burner in (False, True):
                    with self.subTest(direction=direction, sampled=sampled, burner=burner):
                        p, previous = slope(base, direction, sampled, burner)
                        drive = 1141 if burner else 885
                        last = (14 if burner else 16) + int(not sampled) if direction > 0 else 3 - int(burner and sampled)
                        for t in range(last + 3):
                            r = update(p, t, 0x8000 | (1 if direction > 0 else 2))
                            air = direction > 0 and t > last
                            drift = 0 if not sampled and t == 0 else 1016 if t <= last else 0
                            if air:
                                drift = 1016 - 8 * (t - last)
                            self.assertEqual(r[0] - previous, direction * (drift + (0 if air and t == last+1 else drive)))
                            self.assertEqual(r[2], direction * drive)
                            self.assertEqual(r[4], 8 if air else 0x5C if burner else 0x14)
                            self.assertEqual(r[6], 0 if direction > 0 and t >= last else 4)
                            self.assertLess(p.trace.index(0x08C624), p.trace.index(0x00CF10))
                            self.assertEqual(signed(p.word(0x0A7F)), direction * (
                                1024 if t < last else drift if direction > 0 else 0))
                            rows.append(",".join(map(str, (direction, int(sampled), int(burner), t,
                                r[0], r[1] + 17 * 256, r[2], signed(p.word(0x0A7F)), r[4], r[6]))))
                            previous = r[0]
        fixture = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b238-snail-motion.csv"
        self.assertEqual(fixture.read_text(encoding="utf8").splitlines(), rows)

    def test_mounted_descent_through_bridge_and_onto_spikes(self):
        # Power-on route, stage 6, checkpoint 0. Isolate the singleton
        # from boarding at 1913. Supply camera bounds and one right-side
        # contact at 2204, leaving the motion and the bridge to the CPU.
        p = next(p for tick, p in boarding_samples(self.image, dx=-1) if tick == 32)
        row = layouts.pointer_rows(self.image, layouts.GAMES["X2"])[6]
        p.put(0x09C5, row[3], 3)
        p.put(0x09C8, row[8], 3)
        p.put(0x1FEC, row[3] >> 16)
        p.put(0x09FF, 15)
        p.put(0x09D8, 0x0201, 2)
        p.run(0x089428, limit=7000)
        digest = hashlib.sha256()
        for age in range(356):
            if age:
                x, y = p.word(ARMOR + 5), p.word(ARMOR + 8)
                for address, value in ((0x1E5D, x-128), (0x1E60, y-128), (0x1E66, x-128), (0x1E6C, y+128)):
                    p.put(address, value, 2)
                if age == 340:
                    # The companion takes the first slot without drawing a
                    # random number. Each admitted smoke puff then draws once.
                    for free in range(4):
                        variant = deepcopy(p)
                        for i in range(40):
                            variant.put(0x1818 + 32*i, int(i >= free))
                        step(variant, 202 + age, 0x100)
                        self.assertEqual(variant.trace.count(0x08CB42), max(0, free-1))
                        if free:
                            self.assertEqual(variant.word(0x1822), 0x1310)
                        for i, side in enumerate((1, -1)[:max(0, free-1)]):
                            slot = 0x1838 + 32*i
                            self.assertEqual((variant.word(slot+10), variant.word(slot+8)), (9, y+28))
                            self.assertIn(side * (variant.word(slot+5)-x), range(8, 16))
                    # $03:8C0D merges the palette and facing. The first
                    # submission follows initialization by one visit.
                    for facing in (0, 64):
                        variant = deepcopy(p)
                        for i in range(40):
                            variant.put(0x1818 + 32*i, 0)
                        variant.put(ARMOR+17, 0)
                        variant.put(ARMOR+51, facing)
                        step(variant, 202 + age, 0x100 if facing else 0x200)
                        self.assertEqual(variant.byte(0x1829) & 64, facing)
                        for visit in range(22):
                            for address in (0xE9, 0xEA, 0xA4, 0x09D3, 0x1F1E):
                                variant.put(address, 0)
                            variant.run(0xD008, limit=15000)
                            self.assertEqual(variant.byte(0x1818), visit < 21)
                            self.assertEqual(variant.byte(0x1826), 0x81 if 1 <= visit <= 20 else 0)
                            self.assertEqual(variant.byte(0x1827), 0x80 if visit == 20 else 0)
                            if visit < 21:
                                self.assertEqual(variant.byte(0x182F) & 127, min(40, 36 + visit // 4))
                step(p, 202 + age, 0x100)
            if age == 285:
                for offset, value in ((0, 1), (5, 1472), (8, 1208), (10, 0x4F)):
                    p.put(PILOT + offset, value, 2)
            if age == 291:
                hit(p, 32, 2, 1)
            if p.byte(PILOT):
                p.d = PILOT
                p.run(0x059145, limit=18000)
            self.assertEqual(bool(p.byte(PILOT)), 285 <= age < 314, age)
            if age == 314:
                self.assertEqual(sum(p.byte(a+10) == 0x37 for a in range(0x1818, 0x1D18, 32)), 13)
            if age >= 338:
                self.assertEqual((p.word(ARMOR + 8), p.byte(ARMOR + 43) & 4), (1302, 4))
            digest.update(struct.pack("<iiHHB", p.word(ARMOR + 5)*256 + p.byte(ARMOR + 4),
                                      p.word(ARMOR + 8)*256 + p.byte(ARMOR + 7),
                                      p.word(0x9DD), p.word(0x9E0), p.byte(0x9FF)))
        self.assertEqual(digest.hexdigest(), "66e0270bb503c638b676012581b6058bcab8aeaa8e8ab0b06a889c4a0d251372")

    def test_vehicle_descriptor_and_inclusive_bounds(self):
        for x, y, shape in ((1392, 1165, 0xB2B0), (1552, 1165, 0xB2B0), (1472, 1164, 0xB2B0), (1472, 1208, 0)):
            p = bridge(self.image, x, y, shape)
            self.assertEqual(p.word(PILOT), 0x101)
            self.assertNotIn(0x2AA800, p.trace)

    def test_foreground_before_partial_effect_pool(self):
        for x, free in ((1393, 0), (1472, 3), (1551, 40)):
            p = bridge(self.image, x, 1165, free=free)
            self.assertEqual(p.word(PILOT), 0)
            self.assertLess(p.trace.index(0x851E), p.trace.index(0x2AA800))
            self.assertLess(p.trace.index(0x2AA8C4), p.trace.index(0x05917F))
            self.assertEqual([(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7E8000],
                             [(a, 0) for a in range(0x7E6F70, 0x7E6F80)])
            self.assertEqual(p.trace.count(0x08CB42), min(13, free))
            for i in range(min(13, free)):
                slot = 0x1818 + 32*i
                self.assertEqual((p.word(slot+5), p.word(slot+8), p.byte(slot+10)), (1504 - 8*i, 1208, 0x37))
                self.assertIn(p.byte(slot+11), range(0x85, 0x89))
                self.assertEqual(p.byte(slot+17), 0x30)

    def test_bridge_fragments_keep_the_unflipped_crystal_group(self):
        p = bridge(self.image, 1472, 1165)
        for i in range(4):
            slot = 0x1818 + i*32
            p.d = slot
            p.p |= 0x30
            p.put(slot+11, 0x85+i)
            p.run(0x01F068, stop={0x01F0DF})
            self.assertEqual((p.byte(slot+22), p.byte(slot+17) & 0x40), (0x8B, 0))
