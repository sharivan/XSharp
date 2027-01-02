"""B242 and B243, both X2 stage-seven placements, vehicle followed by player."""
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from native_cx4_bridge import SynchronousMath, cpu
from native_cx4_segments import data_rom
import native_x2_ride_chaser_gear as n
import test_x2_bank08_player as player
from test_x2_bank08_spikes import prepare
from test_x2_bank02_vehicle import dispatch, VEHICLE as V
from native_obj_order import unpack, ink, overflow_pixels
from test_x2_boss_exceptions import actor_call


def actor_plane(oam, data, wreck):
    vram = bytearray(65536)
    if wreck:
        vram[0xEC00:0xF400] = data[1280:-32]
    else:
        for row in range(4):
            start = 0xE000 + 512*row
            vram[start:start+128] = data[128*row:128*row+128]
    palette = [bytes(((c >> shift) & 31)*8 for shift in (0, 5, 10))
               for c in struct.unpack("<16H", data[-32:])]
    plane = bytearray([1]) * (256*224*3)
    for e in reversed(unpack(oam)):
        if wreck:
            if e.attr != 0x6F or not 96 <= e.tile <= 143:
                continue
        elif e.attr != 0x29 or e.side != 16 or e.tile not in (0, 2, 32, 34):
            continue
        for dy in range(e.side):
            y = (e.y + dy) & 255
            if y >= 224:
                continue
            for x in range(max(0, e.x), min(256, e.x+e.side)):
                color = ink(e, vram, x, y)
                if color:
                    i = 3*(256*y+x)
                    plane[i:i+3] = palette[color & 15]
    return plane


class ChaserPlanes(unittest.TestCase):
    def check_planes(self, env, route, slope, debris, scene):
        if not os.environ.get(env):
            self.skipTest("Set " + env)
        root = Path(os.environ[env])

        def paired(name):
            data = (root / "normal" / name).read_bytes()
            self.assertEqual(data, (root / "paused" / name).read_bytes(), name)
            return data

        if not (root / "normal/1968-slope-oam.bin").is_file():
            self.skipTest("Recapture with OAM enabled")
        log = {v[0]: v for line in paired("probe.csv").splitlines()[1:]
               if (v := tuple(map(int, line.split(b","))))}
        self.assertEqual(route_digest(log), route)
        # OBJ display uses the preceding simulation visit. Repeated NMI
        # samples still have to agree between normal and paused starts.
        from io import BytesIO
        from PIL import Image
        ramp, pieces, screen = hashlib.sha256(), hashlib.sha256(), hashlib.sha256()
        shot = env == "XSHARP_TEST_X2_CHASER_SHOT"
        boost = env == "XSHARP_TEST_X2_CHASER_BOOST"
        for n in (*range(1905 if boost else 1968, 1979 if shot else 2010), 2010, *range(2018, 2041), 2050):
            oam = paired(f"{n}-slope-oam.bin")
            square = paired(f"{n}-slope.bin")
            wreck = paired(f"{n}-wreck.bin")
            self.assertEqual((len(square), len(wreck)), (544, 3360))
            if not (shot or boost) and 1998 <= n <= 2000:
                # At 1999 the newly admitted sand reuses the trail slot.
                self.assertEqual((wreck[0], wreck[10], struct.unpack_from("<H", wreck, 5)[0]),
                                 ((1, 16, 2297), (1, 50, 2432), (1, 50, 4))[n-1998])
            image = paired(f"{n}-slope.png")
            if log[n][22] == log[n-1][22]:
                continue
            t = sum(log[k][22] != log[k-1][22] for k in range(1421, n)) - 1
            with Image.open(BytesIO(image)) as frame:
                self.assertEqual(frame.size, (256, 224))
                screen.update(frame.convert("RGB").tobytes())
            ramp.update(actor_plane(oam, square, False))
            # Before the crash this tile range also contains the intact bike.
            if t >= (576 if boost else 594):
                pieces.update(actor_plane(oam, wreck, True))
        self.assertEqual(ramp.hexdigest().upper(), slope)
        self.assertEqual(pieces.hexdigest().upper(), debris)
        self.assertEqual(screen.hexdigest().upper(), scene)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_TRANSFER"), "Requires paired --chaser-transfer runs")
    def test_transfer_during_recoil(self):
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_TRANSFER"])
        data = (root / "normal/probe.csv").read_bytes()
        self.assertEqual(data, (root / "paused/probe.csv").read_bytes())
        log = {r[0]: r for line in data.splitlines()[1:] if (r := tuple(map(int, line.split(b","))))}
        route = hashlib.sha256()
        visits = 0
        for n in range(1421, 3510):
            r = log[n]
            if r[22] == log[n+1][22]:
                continue
            # Exclude the uninitialized record admitted by the late small slot.
            body = r[13] and r[14]
            route.update(struct.pack("<2H2IB2IBH", r[1], r[2], r[8]*256 + r[257], r[9]*256 + r[258],
                                     r[24] & 127 if body else 0,
                                     r[17]*256 + r[26] if body else 0,
                                     r[18]*256 + r[27] if body else 0, r[3], r[23]))
            visits += 1
        self.assertEqual(visits, 2017)
        self.assertEqual(route.hexdigest().upper(), "77F9DDB6F2697711E80C6625ED51045E66761F256D70DA5AC4453A7D492FD44C")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_TRANSFER"), "Requires paired --chaser-transfer runs")
    def test_sand_over_the_second_chaser(self):
        from io import BytesIO
        from PIL import Image
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_TRANSFER"])
        # Include both neighbors of the ramp overflow. A hidden rider
        # frees the fetch columns on the display between the two losses.
        memory = hashlib.sha256()
        overflow = {}
        for n in range(2976, 2981):
            domains = {}
            for domain in ("WRAM", "VRAM", "OAM", "CGRAM", "APURAM"):
                name = f"{n}-{domain}.bin"
                raw = (root / "normal" / name).read_bytes()
                self.assertEqual(raw, (root / "paused" / name).read_bytes(), name)
                memory.update(raw)
                domains[domain] = raw
            entries = unpack(domains["OAM"])
            count = sum(len(overflow_pixels(entries, domains["VRAM"], y)) for y in range(224))
            if count:
                overflow[n] = count
        self.assertEqual(memory.hexdigest(), "2b10d0254c056ac441c0eb55261863fe10cb343f574e8cf05eea40f7d23bc9a2")
        self.assertEqual(overflow, {2977: 15, 2979: 6})
        screen = hashlib.sha256()
        hull = hashlib.sha256()
        recoil = hashlib.sha256()
        for n in range(2783, 3009):
            name = f"{n}-sand.png"
            image = (root / "normal" / name).read_bytes()
            self.assertEqual(image, (root / "paused" / name).read_bytes(), name)
            with Image.open(BytesIO(image)) as frame:
                self.assertEqual(frame.size, (256, 224))
                rgb = frame.convert("RGB").tobytes()
                if n <= 2843 or 2878 <= n <= 2903 or n >= 2988:
                    screen.update(rgb)
                if n >= 2871:
                    hull.update(rgb)
                if 2844 <= n <= 2870:
                    recoil.update(rgb)
        self.assertEqual(recoil.hexdigest().upper(), "A574D0C6AFC88AFDC51BB4651DA85E94A16E54B2E0B3B80DC2A1412DF07E82FA")
        self.assertEqual(hull.hexdigest().upper(), "D3E5C3A2DDF5AB6482324FEF92DEA01EEDAC49220BDC2F27D087EAD07DB24D0B")
        self.assertEqual(screen.hexdigest().upper(), "5384037B128E70B42AAF4C2559F733C35C32870A344BF68BBBAEAE66E434CE5F")

    def test_wind_transfer_scroll_and_clock(self):
        image = load_game("X2")
        slot = 0xD18
        for scroll in (3871, 3872, 4255, 4256):
            p = Probe(image, db=6, d=slot)
            for address, value in ((slot, 1), (slot+10, 0x602), (slot+5, 4176), (slot+8, 4992),
                                   (0x1FAD, 7), (0x1E5D, scroll), (0x1E60, 4864)):
                p.put(address, value, 2)
            actor_call(p, slot, 0xD1C1)
            self.assertEqual((p.byte(slot+1), p.byte(slot+19), p.byte(slot+23)), (2, 3, 128))
            if not 3872 <= scroll < 4256:
                actor_call(p, slot, 0xD1C1)
                self.assertEqual((p.byte(slot+1), p.byte(slot+23)), (4, 128))
                continue
            for tick in range(1, 10):
                actor_call(p, slot, 0xD1C1)
                self.assertEqual((p.byte(slot+19), p.byte(slot+23)), (3-tick%3, tick//3%3))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_TRANSFER"), "Requires paired --chaser-transfer runs")
    def test_second_chaser_approaches_wind(self):
        from io import BytesIO
        from PIL import Image
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_TRANSFER"])
        data = (root / "normal/probe.csv").read_bytes()
        log = {r[0]: r for line in data.splitlines()[1:] if (r := tuple(map(int, line.split(b","))))}
        wind = hashlib.sha256()
        for n in range(3009, 3036):
            name = f"{n}-sand.png"
            image = (root / "normal" / name).read_bytes()
            self.assertEqual(image, (root / "paused" / name).read_bytes(), name)
            if log[n][22] != log[n-1][22]:
                with Image.open(BytesIO(image)) as frame:
                    self.assertEqual(frame.size, (256, 224))
                    wind.update(frame.convert("RGB").tobytes())
        self.assertEqual(wind.hexdigest().upper(), "C9044C0E9407D2FDD2A97FA6E52E2D4E27482E20A3FD196FAA0D8DC2EA5050FF")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_TRANSFER"), "Requires paired --chaser-transfer runs")
    def test_effect_positions_after_the_second_crash(self):
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_TRANSFER"])
        data = (root / "normal/probe.csv").read_bytes()
        log = {r[0]: r for line in data.splitlines()[1:] if (r := tuple(map(int, line.split(b","))))}
        effects = hashlib.sha256()
        visits = count = 0
        for n in range(3034, 3100):
            name = f"{n}-effects.bin"
            block = (root / "normal" / name).read_bytes()
            self.assertEqual(block, (root / "paused" / name).read_bytes(), name)
            self.assertEqual(len(block), 1280)
            if log[n][22] == log[n+1][22]:
                continue
            for slot in range(40):
                row = block[32*slot:32*slot+32]
                if row[0]:
                    count += 1
                    effects.update(bytes([slot]) + row[5:7] + row[8:10])
            effects.update(b"\xff")
            visits += 1
        self.assertEqual((visits, count), (63, 2064))
        self.assertEqual(effects.hexdigest().upper(), "47E55951A06B0179C6A96E161D55DEDD3A9072270E40E35DBE88A77939D1A7FA")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_TRANSFER") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires paired --chaser-transfer captures and X2 USA")
    def test_wall_after_the_second_crash(self):
        from io import BytesIO
        from PIL import Image

        root = Path(os.environ["XSHARP_TEST_X2_CHASER_TRANSFER"])

        def paired(name):
            data = (root / "normal" / name).read_bytes()
            self.assertEqual(data, (root / "paused" / name).read_bytes(), name)
            return data

        log = {r[0]: r for line in paired("probe.csv").splitlines()[1:] if (r := tuple(map(int, line.split(b","))))}
        memory, wall, step = hashlib.sha256(), hashlib.sha256(), hashlib.sha256()
        image = load_game("X2")
        complete = hashlib.sha256()
        overflow = {}
        visits = 0
        for n in range(3034, 3101):
            for domain in ("WRAM", "VRAM", "OAM", "CGRAM", "APURAM"):
                memory.update(paired(f"{n}-{domain}.bin"))
            with Image.open(BytesIO(paired(f"{n}.png"))) as frame:
                pixels = frame.convert("RGB").tobytes()
            if n >= 3036 and log[n][22] != log[n-1][22]:
                entries = unpack(paired(f"{n}-OAM.bin"))
                vram = paired(f"{n}-VRAM.bin")
                changes = sum(len(overflow_pixels(entries, vram, y)) for y in range(224))
                if changes:
                    overflow[n] = changes
                complete.update(pixels)
                visits += 1
            if 3036 <= n <= 3052 and log[n][22] != log[n-1][22]:
                wall.update(pixels)
            if 3068 <= n <= 3085:
                step.update(pixels)
            if n == 3089:
                self.assertEqual(hashlib.sha256(pixels).hexdigest(),
                                 "d001e6ccb49c2cd5d4807e83226ac2f5479f720f640c421b0abd2382dbad421f")
            if not (3064 <= n <= 3067 or 3085 <= n <= 3089):
                continue
            # Replay the player visit before the next display. The actor
            # holds $33 on the request and changes to $27 on the next visit.
            p = Probe(image, db=6)
            p._ram.update(enumerate(paired(f"{n}-WRAM.bin"), 0x7E0000))
            for a in (0x09D3, 0xA4, *range(0xE8, 0xEE)):
                p.put(a, 0)
            p.put(0x09CC, (p.byte(0x09CC) + 1) & 255)
            p.run(0x00CE73, limit=32000)
            after = paired(f"{n+1}-WRAM.bin")
            for k in (2, 3, *range(4, 10), *range(0x13, 0x18)):
                self.assertEqual(p.byte(0x09D8 + k), after[0x09D8 + k], (n, k))
            if n in range(3064, 3068):
                # $9706 tests the old facing, $9784 consumes the previous
                # contact one visit later. The x fraction survives both.
                self.assertEqual((2, 2, 0, 0)[n-3064], p.byte(0x09DA))
                self.assertEqual((0, 0x100, 0x100, 0)[n-3064], p.word(0x09D8 + 0x1A))
                self.assertEqual(6, p.byte(0x09D8 + 4))
                self.assertEqual(4121, p.word(0x09D8 + 5))
            if n == 3087:
                self.assertEqual((0x12, 0, 0x33, 1), tuple(p.byte(0x09D8 + k) for k in (2, 3, 0x17, 0x13)))
        self.assertEqual(memory.hexdigest(), "20f990da3bbdb19be87c92ee15ff3643dbdf0dff6ba19a58da15e0b0283df6e5")
        self.assertEqual(visits, 62)
        self.assertEqual(overflow, {
            3053: 155, 3056: 22, 3057: 60, 3058: 599, 3059: 95, 3061: 177, 3062: 339, 3063: 96,
            3067: 22, 3086: 37, 3087: 85, 3090: 3, 3094: 12, 3095: 92, 3099: 27,
        })
        self.assertEqual(complete.hexdigest(), "ef3af95c8b83b49f774499b9c86238bf09d24681cec95f66dc9548ae38d57218")
        self.assertEqual(step.hexdigest(), "295d8167c8b62e521b6bfc9cddd21fb08d2e663e993bc2fcd3094c21989d0237")
        self.assertEqual(wall.hexdigest(), "14df4c620572420c7b70a5949761f7a0e9325736de69289d5c66a9825fc7710b")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_REVERSE") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires paired --chaser-reverse runs and X2 USA")
    def test_reverse_after_the_second_crash(self):
        from io import BytesIO
        from PIL import Image
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_REVERSE"])

        def paired(name):
            data = (root / "normal" / name).read_bytes()
            self.assertEqual(data, (root / "paused" / name).read_bytes(), name)
            return data

        log = {r[0]: r for line in paired("probe.csv").splitlines()[1:] if (r := tuple(map(int, line.split(b","))))}
        visits = [log[n] for n in range(1421, 3510) if log[n][22] != log[n+1][22]]
        self.assertEqual(2015, len(visits))
        self.assertEqual((3065, 2, 0, 4121), tuple(visits[1572][i] for i in (0, 6, 12, 8)))
        self.assertEqual([4120, 4119, 4118, 4117, 4117], [r[8] for r in visits[1573:1578]])
        self.assertEqual([8, 6, 6], [r[3] for r in visits[1584:1587]])
        self.assertEqual([0x33, 0x34, 0x35], sorted({r[12] for r in visits[1586:1605]}))
        # The spark precedes the blue body in the CX4 output. Rebuild
        # both from their controller poses before checking the next scanout.
        from native_obj_order import Submission, project
        rom = load_game("X2")
        for n, first, count in ((3087, 69, 83), (3088, 69, 85), (3090, 69, 86),
                                (3091, 67, 81), (3095, 66, 80), (3096, 67, 85)):
            r = log[n]
            ram = paired(f"{n}-WRAM.bin")
            actors = []
            for base, group in ((0x1878, 0x60), (0x09D8, 0)):
                self.assertEqual(ram[base+22], group)
                x, y = struct.unpack_from("<HxH", ram, base+5)
                actors.append(Submission(base, ram[base+18], x, y, ram[base+17], group, ram[base+23], 0))
            expected = project("X2", rom, actors, (r[1], r[2]), first)
            actual = unpack(paired(f"{n+1}-OAM.bin"))
            self.assertEqual(count, sum(e.y != 224 and e.y != 240 for e in actual[16:]))
            self.assertEqual([p.entry for p in expected], list(actual[first:first+len(expected)]))
        # The Roader still occupies 21 slots during its recovery, even
        # when X blinks out. Check both sides of its return to image zero.
        for n, first in ((3123, 66), (3124, 62), (3129, 69), (3134, 94), (3135, 102)):
            ram = paired(f"{n}-WRAM.bin")
            base = 0x0D18
            self.assertEqual((0x9B, 0x83 if n < 3135 else 0x80), tuple(ram[base+22:base+24]))
            x, y = struct.unpack_from("<HxH", ram, base+5)
            actor = Submission(base, ram[base+18], x, y, ram[base+17], 0x9B, ram[base+23], 0x48)
            expected = project("X2", rom, [actor], log[n][1:3], first)
            self.assertEqual(21, len(expected))
            actual = unpack(paired(f"{n+1}-OAM.bin"))
            self.assertEqual([p.entry for p in expected], list(actual[first:first+21]))

        # Three offscreen drops still consume nine slots before the
        # Roader. Only its first 18 pieces fit in the remaining space.
        ram = paired("3172-WRAM.bin")
        actual = unpack(paired("3173-OAM.bin"))
        actors = []
        for base in (0x1518, 0x1548, 0x1578, 0x0D18):
            x, y = struct.unpack_from("<HxH", ram, base+5)
            actors.append(Submission(base, ram[base+18], x, y, ram[base+17], ram[base+22],
                                     ram[base+23], 0x48 if base == 0x0D18 else 0))
        for start, count, group in ((16, 9, actors[:3]), (110, 18, actors[3:])):
            expected = project("X2", rom, group, log[3172][1:3], start)
            self.assertEqual(count, len(expected))
            self.assertEqual([p.entry for p in expected], list(actual[start:start+count]))

        def dispatch_player(n):
            p = Probe(rom, db=6)
            p._ram.update(enumerate(paired(f"{n}-WRAM.bin"), 0x7E0000))
            for address in (0x09D3, 0xA4, *range(0xE8, 0xEE)):
                p.put(address, 0)
            p.put(0x09CC, (p.byte(0x09CC) + 1) & 255)
            p.run(0x00CE73, limit=32000)
            return p

        # $95E7 samples the incoming timer. Recovery starts after this
        # read, and expiry at $95F7 restores visibility and clears +$30.
        for n in range(3110, 3171):
            p = dispatch_player(n)
            self.assertIn(0x0895DF, p.trace)
            self.assertEqual(n > 3110, 0x0895E7 in p.trace)
            self.assertEqual(n == 3170, 0x0895F7 in p.trace)
            after = paired(f"{n+1}-WRAM.bin")
            for offset, value in ((0x0E, 1 - n % 2), (0x30, 8 if n < 3170 else 0), (0x6B, 3170 - n)):
                self.assertEqual(value, p.byte(0x09D8 + offset), (n, offset))
                self.assertEqual(value, after[0x09D8 + offset], (n, offset))

        # The blocked landing calls WALK and immediately requests idle.
        # The first low-health cell must not run on the landing visit.
        for n in range(3297, 3310):
            p = dispatch_player(n)
            after = paired(f"{n+1}-WRAM.bin")
            for offset in (2, 3, 19, 20, 21, 23):
                self.assertEqual(after[0x09D8 + offset], p.byte(0x09D8 + offset), (n, offset))
            if n == 3298:
                self.assertIn(0x0897F7, p.trace)
                self.assertEqual((0, 3), (p.byte(0x09DB), p.byte(0x09EF)))
            elif 3299 <= n <= 3307:
                self.assertEqual((0xA54B, 3308 - n, 30), (p.word(0x09EC), p.byte(0x09EB), p.byte(0x09EF)))
            elif n == 3308:
                self.assertEqual((0xA54E, 10, 0), (p.word(0x09EC), p.byte(0x09EB), p.byte(0x09EF)))

        route, screen, objects = hashlib.sha256(), hashlib.sha256(), hashlib.sha256()
        for r in visits[1572:]:
            route.update(struct.pack("<HHIIBH", r[1], r[2], r[8]*256 + r[257], r[9]*256 + r[258], r[3], r[23]))
            n = r[0] + 1
            objects.update(paired(f"{n}-OAM.bin"))
            with Image.open(BytesIO(paired(f"{n}.png"))) as image:
                self.assertEqual((256, 224), image.size)
                screen.update(image.convert("RGB").tobytes())
        self.assertEqual(route.hexdigest().upper(), "6AC2942AE1D30EA0BD89C8221792C6EC708AFC42A4BCA45EAB5F7E043D0C6D50")
        self.assertEqual(objects.hexdigest().upper(), "13D38A648F247AB1560F1C3D276E14AC7E5D50176FA7A1896F5D7B16CC7D7883")
        self.assertEqual(screen.hexdigest().upper(), "626594613DDE350877F72C84D3721AC45A16A3E8CEF42556E62BAD58D4DD37AC")

    def test_direct_impact(self):
        self.check_planes("XSHARP_TEST_X2_CHASER_RUN", (947,
            "C45EC2772CF9785B7B7D448E0D4227534F58EC735CDBE843C34AFA22F13E4AEE"),
            "AC010448CD9B5CA4D46E6795E32EDAEDE87F34FD7D349C05B0EC9C57399FC302",
            "2762EAF23CED5DD1FC002041A9B7A690B1E17919D73F20A0AD744423027DDE5B",
            "194A894E5D331DFD40B87A65FAD5E6BF3F72FFB095C340274ACACC14DCBE7758")

    def test_shot_before_impact(self):
        self.check_planes("XSHARP_TEST_X2_CHASER_SHOT", (948,
            "AB15E3091E17234263FD3BC63F1DD0C56B951D11D8394CA6DDA6984825EF492B"),
            "F8F1C547CFF0A7D6692D17CCC7F5EE39E64E052A9ADA3FFEF3D2B91DFB0F2812",
            "B2E7943F40511ED9931DFE34D9897A465E9E7AEB039F7FAD1B779163C91CB197",
            "026B340A0873DAB90AD1099131BB84249D059FD042C9D5B2E02315FF52641B3D")

    def test_boost_into_slope(self):
        self.check_planes("XSHARP_TEST_X2_CHASER_BOOST", (917,
            "F53AC1B47F2B8859CCCC2A96F63CAE570E16DC9955C0C3BA2D1E7BD7A8FA72CA"),
            "BE5C8362C4FDD5A4925764683860769B6C18A7EC0855A3FD09DCE2BC737808C3",
            "CFC0B8A2B23D0045081952C0C32E282E1CA6382FC7C810F8FA55C1BC18BE56C1",
            "C59F114049A1B4C82C57D873073B4FFB569A88C0E67DE7F7C66D5BF0EBC52819")


def route_digest(log):
    route = hashlib.sha256()
    # Compare complete logic visits. At 2020 the small-slot pass
    # finishes in the next video frame before $09CC changes again.
    visits = 0
    for n in range(1421, 2431):
        a = log[n]
        if n < 2430 and a[22] == log[n+1][22]:
            continue
        visits += 1
        body = n >= 1487 and a[13]
        route.update(struct.pack("<4H2B2IH", a[1], a[2], a[8], a[9], a[3],
                                 a[24] & 127 if body else 0,
                                 a[17]*256 + a[26] if body else 0,
                                 a[18]*256 + a[27] if body else 0, a[23]))
    return visits, route.hexdigest().upper()


class SurfaceMath(SynchronousMath):
    """Only the page-two math used by event 55. No timing or DMA simulation."""
    def __init__(self, host, image, firmware):
        super().__init__(image, firmware)
        self.host = host

    def write(self, address, value):
        super().write(address, value)
        # $05:8B6D copies the product back into general purpose registers.
        # Probe normally logs device writes without feeding them back.
        if 0x7F80 <= address < 0x7FB0:
            self.host.put(address, value)

    def execute(self, p, pc):
        if self.page != 2 or pc not in (0x13, 0x25, 5) or len(self.pages) != 2:
            raise ValueError("Unexpected segmented surface command")
        # The last multiplication uses the result of the preceding division.
        reuse = pc == 0x25 and self.calls and self.calls[-1] == 5
        if not set(range(0x7F83 if reuse else 0x7F80, 0x7F86)) <= self.loaded:
            raise ValueError("Missing surface input")
        d = self.core
        d.run(0x200 | pc, limit=5000)
        if d.pending is not None or d.stack or d.bus:
            raise ValueError("Unexpected segmented surface I/O or return")
        for i, value in enumerate(d.gpr):
            p.put(0x7F80 + 3*i, value, 3)
        self.calls.append(pc)
        self.loaded.clear()
        self.pages.clear()


def surface(image, firmware, angle, x, y):
    actor = 0x0D18
    p = cpu("X2", image, actor)
    p.put(actor+5, 2360, 2)
    p.put(actor+8, 5096, 2)
    p.put(actor+51, angle, 2)
    p.put(actor+60, 13)
    for i in range(13):
        p.put(0x7FD400+2*i, 0x1818+32*i, 2)
        p.put(0x1818+32*i+4, 1+i)
        p.put(0x1818+32*i+7, 128-i)
    p.put(V, 0x0201, 2)
    p.put(V+5, x, 2)
    p.put(V+8, y, 2)
    link = SurfaceMath(p, image, firmware)
    with link.attach(p):
        p.run(0x058AD4, limit=12000)
        p.run(0x0589EC, limit=12000)
    for i in range(13):
        if (p.byte(0x1818+32*i+4), p.byte(0x1818+32*i+7)) != (1+i, 128-i):
            raise AssertionError("Segment center replaced a retained small-slot fraction")
    parts = tuple(p.word(0x1818+32*i+offset) for i in range(13) for offset in (5, 8))
    return parts, p.word(V+8), p.byte(V+44), link.calls


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
class ChaserContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.stage = n.Stage(load_game("X2"), None)  # No crest division before the turn.

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_RUN"), "Requires paired --chaser observations")
    def test_checkpoint_one_through_both_crash_roaders_and_segmented_surface(self):
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_RUN"])
        data = (root / "normal/probe.csv").read_bytes()
        self.assertEqual(data, (root / "paused/probe.csv").read_bytes())
        rows = data.splitlines()
        self.assertEqual(rows[0], b"901,945")
        log = {v[0]: v for line in rows[1:] if (v := tuple(map(int, line.split(b","))))}
        self.assertEqual(log[1420][22:24], (200, 14352))
        self.assertEqual([n for n in range(1421, 2021) if log[n][22] == log[n-1][22]],
                         [1976, 1986, 1991, 1995, 2003])
        for n in range(1421, 2021):
            row = log[n]
            self.assertEqual(row[3], 16)
            self.assertEqual(row[6] == 44, 1569 <= n <= 2019)
            if n >= 1487:
                self.assertEqual(row[24] & 127, 10 if n < 1726 else 8 if n < 1911 else 6, n)
        for n, hull, x, y, body in ((1726, 8, 1377, 5512, (1398, 5509)),
                                    (1911, 6, 2013, 5204, (2034, 5191))):
            row = log[n]
            self.assertEqual(row[17:19], (x, y))
            self.assertEqual(row[24:26], (hull | 128, 121))
            self.assertEqual(row[36:39], body + (0x65,))
            self.assertEqual(log[n+1][24:26], (hull, 120))

        self.assertEqual(route_digest(log), (947,
            "C45EC2772CF9785B7B7D448E0D4227534F58EC735CDBE843C34AFA22F13E4AEE"))

        # $05:8AB6 changes the vehicle word after the player pass.
        row = log[2018]
        self.assertEqual(row[36:39], (2360, 5096, 0x48))
        self.assertEqual(row[8:10], (2369, 5058))
        self.assertEqual(row[17:19], (2369, 5049))
        self.assertEqual(row[31], 1)
        self.assertEqual(row[45:47], (416, 13))
        self.assertEqual(log[2024][45:47], (422, 13))
        self.assertEqual(log[2019][14:19], (4, 0, 1, 2373, 5051))
        self.assertEqual(log[2020][8:10], (2377, 5032))
        self.assertEqual(log[2082][13], 0)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_RUN") and os.environ.get("XSHARP_TEST_CX4"),
                         "Requires --chaser and CX4")
    def test_all_thirteen_segment_centers_before_and_after_impact(self):
        firmware = data_rom(os.environ["XSHARP_TEST_CX4"])
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_RUN"])
        rows = (root / "normal/probe.csv").read_bytes().splitlines()[1:]
        for frame, angle in ((1969, 416), (2018, 416), (2024, 422)):
            row = tuple(map(int, rows[frame-1001].split(b",")))
            self.assertEqual((row[0], row[45], row[46]), (frame, angle, 13))
            parts, height, contact, _ = surface(self.stage.image, firmware, angle, 2369, 5058)
            self.assertEqual(row[-26:], parts)
            if frame == 2018:
                self.assertEqual((height, contact), (row[18], row[31]))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CX4"), "Set XSHARP_TEST_CX4")
    def test_secondary_surface_threshold_and_vertical_window(self):
        firmware = data_rom(os.environ["XSHARP_TEST_CX4"])
        for angle, snapped in ((416, 5049), (446, 5061), (448, 5062), (484, 5067)):
            for offset in (-6, -5, 18, 19):
                y = snapped + offset
                _, height, contact, calls = surface(self.stage.image, firmware, angle, 2369, y)
                self.assertEqual(calls, [0x13, 0x25, 0x25, 0x25, 5, 0x25])
                accepted = -5 <= offset < 19
                self.assertEqual(height, snapped if accepted else y)
                self.assertEqual(contact, (1 if angle < 448 else 4) if accepted else 0)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CX4"), "Requires CX4")
    def test_segment_centers_and_inclusive_end_of_each_slope(self):
        digest = hashlib.sha256()
        firmware = data_rom(os.environ["XSHARP_TEST_CX4"])
        for angle in range(416, 485, 2):
            parts, _, _, _ = surface(self.stage.image, firmware, angle, 2360, 5070)
            reach = parts[-2] - 2360
            # The last center is rounded separately from the quotient for contact.
            _, height, side, _ = surface(self.stage.image, firmware, angle, 2360 + reach, parts[-1] - 25)
            self.assertNotEqual(side, 0)
            digest.update(struct.pack("<27HB", *parts, height, side))
        self.assertEqual(digest.hexdigest().upper(),
                         "A3A4CB2CFB1592C3D037028155B975C1DCFB1637AE97F033B31A29EC86E30E74")

    def test_crash_roader_exhaust_and_wall_offsets(self):
        slot = 0x1838
        for choice, offset in enumerate(((18, -12), (-18, -12), (-14, 6), (14, 6))):
            p = Probe(self.stage.image, db=6, d=0xD18)
            for addr, value in ((0x1818, 1), (0xD1D, 1900), (0xD20, 5104),
                                (0x1FAD, 7), (0x1E5D, 1770), (0x1E60, 5010)):
                p.put(addr, value, 2)
            p.a = choice
            p.run(0x2ADEE5, stop={0x2ADF27}, limit=500)
            self.assertEqual((p.word(slot+10), p.byte(slot+17)), (0x2B10, 0x34))
            for t in range(9):
                actor_call(p, slot, 0xD008)
                self.assertEqual((p.word(slot+5)-1900, p.word(slot+8)-5104), offset)
                self.assertEqual(0xD859 in p.trace, 0 < t < 8)
                self.assertEqual(p.byte(slot), int(t < 8))
                if t < 8:
                    self.assertEqual((p.byte(slot+18), p.byte(slot+23) & 127), (0, 27+t//2))

    def test_road_hdma_owns_its_small_slot_until_ascent(self):
        p = Probe(self.stage.image, db=0)
        slot = 0x1858
        for addr, value in ((slot, 1), (slot+10, 0x28), (slot+5, 1888), (slot+8, 5200),
                            (0x1FAD, 7), (0x1E5D, 1612), (0x1E60, 5114)):
            p.put(addr, value, 2)
        actor_call(p, slot, 0xD008)
        self.assertEqual((p.byte(slot+1), p.byte(slot+16)), (2, 0))
        for visit, (x, y, enabled) in enumerate(((1583, 5200, 0), (1584, 5200, 1), (5807, 5200, 1),
                                                  (5808, 5200, 0), (2000, 1152, 1)), 1):
            p.put(0x9DD, x, 2)
            p.put(0x9E0, y, 2)
            actor_call(p, slot, 0xD008)
            self.assertEqual((p.byte(slot), p.byte(0x8DF), p.byte(slot+16)), (1, enabled, visit))
            self.assertEqual(p.word(0x8E2), 0xD200 if visit & 1 else 0xD000)
        p.put(0x9E0, 1151, 2)
        actor_call(p, slot, 0xD008)
        self.assertEqual((p.byte(slot), p.byte(0x8DF)), (0, 0))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_RUN"), "Requires paired --chaser observations")
    def test_four_strip_updates_commit_together_after_the_vehicle_hits(self):
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_RUN"])
        def resident(t):
            path = f"{t}-slope.bin"
            data = (root / "normal" / path).read_bytes()
            self.assertEqual(data, (root / "paused" / path).read_bytes())
            self.assertEqual(len(data), 544)
            self.assertEqual(hashlib.sha256(data[512:]).hexdigest(),
                             "6197461c40d91e4fffd6abf4d5bfa1d0d521f9ec9f3c7eb4a8b6b5dac9314968")
            plane = bytearray()
            for y in range(32):
                for x in range(32):
                    i = 32 * (x//8 + 4*(y//8)) + 2*(y%8)
                    plane.append(sum((data[i+offset] >> (7-x%8) & 1) << bit
                                     for bit, offset in enumerate((0, 1, 16, 17))))
            return hashlib.sha256(plane).hexdigest().upper()

        first = "CA1336F3DF94F81B7C977FFA90ECF380A388154227143D00CD3012605C2BE94A"
        mixed = "247AFB7023E5E7BF84DC65B304964A055A218F80416EE847CBD54C3427C5B829"
        last = "D44FD8B9A510790D003EF993E8A7606A9463E87A8AA312949A953BC65EEF7696"
        for t in range(1968, 1979):
            self.assertEqual(resident(t) == first, t >= 1973)
        self.assertEqual(resident(2010), first)
        for t in range(2018, 2041):
            self.assertEqual(resident(t), first if t < 2024 else mixed if t < 2032 else last, t)
        self.assertEqual(resident(2050), last)

    def test_wall_slide_floor_after_leaving_the_segmented_surface(self):
        # Reproduce both sides independently of the route and camera.
        for left in (False, True):
            for gap in range(1, 8):
                p = Probe(self.stage.image, db=6)
                wall = [(112 if left else 160, row, 0x3B) for row in range(128, 192, 16)]
                player.X2Bank08Player.terrain(p, wall + [(128, 192, 0x3B), (144, 192, 0x3B)])
                x, y = 134 if left else 153, 175-gap
                prepare(p, x, y, x, y-2, False, False)
                p.put(0x9DA, 18)
                p.run(0x00CF10, stop={0x00CF21}, limit=4000)
                self.assertEqual((p.word(0x9E0), p.byte(0xA03) & 4),
                                 (175, 4) if gap < 6 else (y, 0), (left, gap))

    def test_startup_contact_cues_and_break(self):
        for index in (15, 68):
            p = self.stage.start(index, 0)
            for t in range(24):
                cues = []
                p.trace = n.Watch(lambda pc: cues.append(p.a & 255) if pc == 0x8549 else None)
                dispatch(p, t, 0x200 if t >= 21 else 0, 0x200 if t == 21 else 0)
                self.assertEqual(cues, {2: [0x75, 3], 23: [0x75]}.get(t, []))
                p.trace = []
                if t < 2:
                    continue
                p.d = 0
                p.run(0xCE9F, stop={0xCEAB}, limit=15000)
                p.d = 0
                p.run(0xCF80, limit=4000)
                p.d = 0
                if t in (19, 20):
                    # Without the player dispatch $0A62 is zero and this probe hits X instead.
                    self.assertEqual(p.byte(0xA62), 0x80)
                    self.assertEqual(p.byte(V+48), 34 if t == 19 else 0)
                    for damage in (2, 10, 12):
                        self.check_hit(n.fork(p), t, damage)

    def test_ride_chaser_breakup_emits_before_slot_admission_for_thirty_visits(self):
        p = self.stage.start(15, 0)
        for tick in range(5):
            dispatch(p, tick)
        p.put(V+1, 4, 2)
        p.put(0x9D6, 12345, 2)
        dispatch(p, 27)
        self.assertEqual(p.byte(0x09FE), 0)  # no player damage grace on ejection
        for tick in range(28, 58):
            p.d = 0
            p.trace = []
            p.writes = []
            vacant = [i for i in range(0x1818, 0x1D18, 32) if not p.byte(i)]
            if tick == 32:
                full = n.fork(p)
                for i in vacant:
                    full.put(i, 1)
                full.trace = []
                dispatch(full, tick)
                self.assertEqual(full.trace.count(0x08CB42), 3)
            dispatch(p, tick)
            self.assertEqual(p.trace.count(0x00851E), int(tick % 16 == 0))
            draws = [v & 15 for a, v in p.writes if p._address(a) == 0x7E09D6]
            self.assertEqual(len(draws), 2 * (tick % 4 == 0) + (tick % 16 == 0))
            if draws:
                slot, = [i for i in vacant if p.byte(i) and p.byte(i+10) == 2]
                self.assertEqual((p.word(slot+5), p.word(slot+8)),
                                 (p.word(V+5)+draws[-2]-16, p.word(V+8)+draws[-1]-16))
        self.assertEqual(p.byte(V+2), 4)
        p.d = 0
        dispatch(p, 58)
        self.assertEqual(p.byte(V), 0)

    def test_vehicle_hit_smoke_before_and_after_motion_and_full_pool(self):
        p = self.stage.start(15, 0)
        for tick in range(21):
            dispatch(p, tick)
            if tick >= 2:
                p.d = 0
                p.run(0xCE9F, stop={0xCEAB}, limit=15000)
                p.d = 0
                p.run(0xCF80, limit=4000)
                p.d = 0
        p.d = 0x1428
        for offset, value in ((39, 1), (14, 1), (38, 2), (5, p.word(V+5)), (8, p.word(V+8)), (32, 0xB2F8)):
            p.put(p.d+offset, value, 2 if offset in (5, 8, 32) else 1)
        p.run(0x08D752)
        p.d = 0
        denied = n.fork(p)
        slots = range(0x1818, 0x1D18, 32)
        for slot in slots:
            denied.put(slot, 1)
        dispatch(denied, 21)
        self.assertIn(0x02A7C1, denied.trace)
        self.assertNotIn(0x08CB42, denied.trace)
        for tick in range(21, 45):
            origin = p.word(V+5), p.word(V+8)
            vacant = [slot for slot in slots if not p.word(slot)]
            dispatch(p, tick)
            emit = tick == 21 or tick <= 40 and tick % 2 == 0
            self.assertEqual(p.trace.count(0x08CB42), 2 if emit else 0)
            if not emit:
                continue
            rolls = [value & 31 for addr, value in p.writes if p._address(addr) == 0x7E09D6]
            self.assertEqual(len(rolls), 2)
            if tick != 21:
                origin = p.word(V+5), p.word(V+8)
            smoke, = [slot for slot in vacant if p.byte(slot) and p.word(slot+10) == 0x31]
            self.assertEqual(p.byte(smoke+17) & 0x40, 0 if tick == 21 else 0x40)
            self.assertEqual((p.word(smoke+5), p.word(smoke+8)),
                             (origin[0]+rolls[0]-16, origin[1]+rolls[1]-16))

    def check_hit(self, p, tick, damage):
        slot = 0x1428
        p.d = slot
        p.put(slot+0x27, 1)
        p.put(slot+0x0E, 1)
        p.put(slot+0x26, damage)
        p.put(slot+5, p.word(V+5), 2)
        p.put(slot+8, p.word(V+8), 2)
        p.put(slot+0x20, 0xB2F8, 2)
        p.run(0x08D752)
        self.assertEqual(p.byte(0x9FF), 16)
        if tick == 19:
            self.assertNotIn(0x08DA72, p.trace)
            self.assertEqual(p.byte(V+39), 10)
            return
        self.assertIn(0x08DA72, p.trace)
        hp = max(0, 10-damage)
        self.assertEqual((p.byte(V+38), p.byte(V+39), p.byte(V+48)), (121, hp | 128, 1))
        p.run(0x08D752)
        self.assertNotIn(0x08DA72, p.trace)
        p.d = 0
        p.put(0x7F8323, 0x7E)
        dispatch(p, 21)
        self.assertEqual(p.byte(V+17), 0x70)
        self.assertEqual((p.byte(V+38), p.byte(V+39)), (120 if hp else 0, hp))
        self.assertEqual((p.byte(V+62), p.byte(V+63)), (0, 0) if hp else (29, 30))
        dispatch(p, 22)
        self.assertEqual(p.byte(V+17), 0x7E)

    def test_aclanda_damage_uses_the_projectile_dispatch_and_moved_box(self):
        slot = 0x1318
        for index in (15, 68):
            initial = self.stage.start(index, 0)
            for t in range(21):
                dispatch(initial, t)
                if t >= 2:
                    initial.d = 0
                    initial.run(0xCE9F, stop={0xCEAB}, limit=15000)
                    initial.d = 0
                    initial.run(0xCF80, limit=4000)
                    initial.d = 0
            self.assertEqual(initial.byte(0xA62), 0x80)
            for kind, first, damage, rx, ry in ((0, 39, 3, 16, 12), (2, 35, 3, 29, 27), (4, 2, 2, 14, 12)):
                with self.subTest(index=index, kind=kind):
                    p = n.fork(initial)
                    p.d = slot
                    p.put(slot, 1)
                    p.put(slot + 10, 0x29)
                    p.put(slot + 11, kind)
                    p.put(slot + 0x38, 0xD18, 2)
                    p.put(0xD18 + 0x27, 8)  # live parent during the charge
                    for visit in range(1, first + 1):
                        # Isolate the receiver by supplying the same overlap
                        # before each projectile visit, without altering its script.
                        for off in (5, 8):
                            p.put(slot + off, p.word(V + off), 2)
                        before = n.fork(p)
                        p.run(0xD1AA, limit=10000)
                        self.assertIn(0x29CA69, p.trace)
                        self.assertEqual(0x08D752 in p.trace, kind == 4 or visit == first)
                        self.assertEqual(0x08DA72 in p.trace, visit == first)
                        self.assertEqual(p.byte(V + 39), (10 - damage) | 128 if visit == first else 10)
                        self.assertEqual(p.byte(0x9FF), 16)
                    # One visit between the draw and retirement bounds,
                    # then two over the hull. The previous draw controls D752.
                    back = n.fork(before)
                    for t in range(3):
                        back.put(slot + 5, back.word(V + 5), 2)
                        back.put(slot + 8, back.word(0x1E60) - 32 if t == 0 else back.word(V + 8), 2)
                        back.run(0xD1AA, limit=10000)
                        self.assertIn(0x08D752, back.trace)
                        self.assertEqual(0x08DA72 in back.trace, t == 2)
                        self.assertEqual(back.byte(V + 39), (10 - damage) | 128 if t == 2 else 10)
                    for off, radius in ((5, rx), (8, ry)):
                        delta = p.word(slot + off) - p.word(V + off)
                        for sign in (-1, 1):
                            for outside in (0, 1):
                                edge = n.fork(before)
                                edge.put(slot + off, edge.word(V + off) + sign * (radius + outside) - delta, 2)
                                edge.run(0xD1AA, limit=10000)
                                self.assertEqual(0x08DA72 in edge.trace, not outside)

    def test_motor_starts_on_the_next_ground_clock_after_startup(self):
        for index in (15, 68):
            for held, motor in ((0, 0x76), (0x80, 0x77)):
                p = self.stage.start(index, 0)
                cues = []
                p.trace = n.Watch(lambda pc: cues.append((tick, pc, p.a & 255))
                                  if pc in (0x851E, 0x8549) else None)
                for tick in range(33):
                    dispatch(p, tick, held if tick >= 21 else 0)
                self.assertEqual(cues, [(2, 0x8549, 0x75), (2, 0x8549, 3), (32, 0x851E, motor)])

    def test_hull_and_flash_pairs(self):
        def rgb(offset):
            color = int.from_bytes(self.stage.image[offset:offset+2], "little")
            return bytes(((color >> shift) & 31) * 8 for shift in (0, 5, 10))

        pairs = sorted(rgb(0x2B500+i) + rgb(0x2B240+i) for i in range(2, 32, 2))
        self.assertEqual(hashlib.sha256(b"".join(pairs)).hexdigest().upper(),
                         "DBE1BA977E47DD42623327F494264E6A9C28BC8A702FDE0871D66C6568D98CA1")

    def test_warning_countdown(self):
        p = Probe(self.stage.image, db=6, d=V)
        p.put(V+1, 2)
        p.put(V+62, 30)
        p.put(V+63, 30)
        pulses = []
        for tick in range(1, 495):
            p.put(V+17, 0x7E)  # Phase two restores the hull attributes at $02:A07D.
            p.run(0x02A810)
            if 0x02A81A in p.trace:
                pulses.append(tick)
            self.assertEqual(p.byte(V+17), 0x70 if 0x02A81A in p.trace else 0x7E)
            self.assertEqual(p.byte(V+1), 2 if tick < 494 else 4)
            if tick == 30:
                self.assertEqual((p.byte(V+62), p.byte(V+63)), (30, 29))
        self.assertEqual([30, 60, 89, 117, 144, 170, 195, 219, 242, 264, 285, 305, 324,
                          342, 359, 375, 390, 404, 417, 429, 440, 450, 459, 467, 474,
                          480, 485, 489, 492, 494], pulses)


if __name__ == "__main__":
    unittest.main()
