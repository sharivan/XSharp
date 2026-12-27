"""Checks for the offline X3 interrupt and gameplay measurements."""
import csv
import hashlib
import json
import os
import unittest
from pathlib import Path

from extract_x23_movie_checks import clock_summary, task_boundaries


ROOT = Path(__file__).resolve().parents[2] / "docs/parity/x23-movies"


class X3ClockTests(unittest.TestCase):
    def test_hold_and_counter_wrap_are_distinct_from_input_lag(self):
        scene = bytearray(3 * 8192)
        scene[0x9CE] = scene[0x9CF] = 255
        scene[8192 + 0x9CE] = 255
        scene[2 * 8192 + 0x9CB] = 1
        rows = [{"lag": "0"}] * 3
        self.assertEqual(["test", 2, 1, 0, 0, 1], clock_summary(scene, rows, "test"))
        scene[8192 + 0x9DD] = 9
        with self.assertRaisesRegex(ValueError, "changed range"):
            clock_summary(scene, rows, "test")

    def test_boundary_requires_an_active_call_chain(self):
        scene = bytearray(2 * 8192)
        scene[0x9CE] = 255
        scene[0x9D9] = 2
        scene[0x30] = 3
        scene[0x132:0x13E] = bytes.fromhex("228fe28d365cdd005c9c8b99")
        scene[0xEC] = 3
        scene[0x0E] = 1
        scene[0x802:0x804] = bytes.fromhex("580d")
        scene[0xD62] = 0x26
        self.assertEqual([["probe", 0, 1, "list", "8DE2", "8F22", "0D58", "26"]],
                         list(task_boundaries(scene, "probe")))
        scene[0x0E] = 3
        with self.assertRaisesRegex(ValueError, "queue"):
            list(task_boundaries(scene, "probe"))
        # A yielded stack can still contain addresses from an earlier call.
        scene[0x30:0x32] = bytes([2, 1])
        scene[0x13C:0x13E] = bytes.fromhex("8e99")
        self.assertEqual([["probe", 0, 1, "yielded", "", "", "", ""]],
                         list(task_boundaries(scene, "probe")))
        scene[8192 + 0x9CB] = 1
        self.assertEqual(0, next(task_boundaries(scene, "probe"))[2])

    def test_post_dispatch_boundaries(self):
        with (ROOT / "task-boundaries.csv").open() as stream:
            rows = list(csv.reader(stream))[1:]
        self.assertEqual(38, len(rows))
        self.assertEqual(34, sum(row[3] != "yielded" for row in rows))
        self.assertEqual(2, sum(row[3] == "yielded" and row[2] == "1" for row in rows))
        self.assertEqual(2, sum(row[3] == "yielded" and row[2] == "0" for row in rows))
        self.assertIn(["Catfish Stage (begin)", "537", "1", "list", "8DE2", "8F22", "0D58", "26"], rows)

    def test_command_returns_and_yields_against_the_two_weapon_clocks(self):
        with (ROOT / "task-boundaries.csv").open() as stream:
            rows = {(r["movie"], int(r["sample"])): r for r in csv.DictReader(stream)}
        frost, opening, climb = "Frost Shield", "Catfish Stage (begin)", "Catfish Stage (climbing to body armor)"
        self.assertEqual(38, len(rows))
        for key in ((frost, 733), (frost, 789), (opening, 877), (climb, 154), (climb, 160)):
            row = rows[key]
            self.assertEqual(("wram", "8DEF", "1"), (row["path"], row["callerReturn"], row["nextHeld"]))
        yielded = {key: int(r["nextHeld"]) for key, r in rows.items() if r["path"] == "yielded"}
        self.assertEqual({(opening, 832): 0, (frost, 827): 0, (frost, 2910): 1, (frost, 4011): 1}, yielded)

        with (ROOT / "projectiles.csv").open() as stream:
            shot = [r for r in csv.DictReader(stream) if r["start"] == "583" and r["slot"] == "1"
                    and 732 <= int(r["frame"]) <= 735]
        self.assertEqual([732, 733, 734, 735], [int(r["frame"]) for r in shot])
        self.assertEqual([0, 0, 1, 0], [int(r["held"]) for r in shot])
        for field in ("actor", "routine", "image", "phase", "x", "y", "vx", "vy", "visible"):
            self.assertEqual(shot[1][field], shot[2][field], field)
        self.assertLess(int(shot[0]["x"]), int(shot[1]["x"]))
        self.assertLess(int(shot[2]["x"]), int(shot[3]["x"]))

        with (ROOT / "charged-shield.csv").open() as stream:
            shield = [r for r in csv.DictReader(stream) if r["start"] == "2760" and 2909 <= int(r["frame"]) <= 2912]
        self.assertEqual([2909, 2910, 2911, 2912], [int(r["frame"]) for r in shield])
        self.assertEqual([1, 1, 0, 1], [int(r["tick"]) for r in shield])
        self.assertEqual([255, 254, 254, 253], [int(r["timer"]) for r in shield])
        for field in ("image", "phase", "actorX", "actorY", "requestedX", "requestedY", "visible", "shards"):
            self.assertEqual(shield[1][field], shield[2][field], field)

    def test_pinned_x3_measurements(self):
        manifest = json.loads((ROOT / "movies.json").read_text(encoding="utf-8"))
        with (ROOT / "clock-summary.csv").open() as stream:
            report = list(csv.reader(stream))[1:]
        sources = {Path(m["movie"]).stem: m for m in manifest if m["game"] == "x3"}
        self.assertEqual(set(sources), {row[0] for row in report})
        self.assertEqual([11449, 73, 36, 0, 2],
                         [sum(int(row[k]) for row in report) for k in range(1, 6)])
        with (ROOT / "task-boundaries.csv").open() as stream:
            captured = list(csv.reader(stream))[1:]
        for name, *values in report:
            source = sources[name]
            self.assertEqual(source["inputs"], int(values[0]))
            if not os.environ.get("XSHARP_TEST_X3_CAPTURES"):
                continue
            folder = Path(os.environ["XSHARP_TEST_X3_CAPTURES"]) / name
            scene = (folder / "scene-memory.bin").read_bytes()
            self.assertEqual(source["scene_sha256"], hashlib.sha256(scene).hexdigest().upper())
            with (folder / "frames.csv").open() as stream:
                rows = list(csv.DictReader(stream))
            self.assertEqual([name, *map(int, values)], clock_summary(scene, rows, name))
            boundaries = [r for r in captured if r[0] == name]
            self.assertEqual(boundaries, [list(map(str, r)) for r in task_boundaries(scene, name)])

    def test_catfish_platform_support_and_release(self):
        if not os.environ.get("XSHARP_TEST_X3_CAPTURES"):
            self.skipTest("X3 captures not configured")
        folder = Path(os.environ["XSHARP_TEST_X3_CAPTURES"]) / "Catfish Stage (begin)"
        scene = (folder / "scene-memory.bin").read_bytes()

        def sample(frame):
            return memoryview(scene)[frame * 8192:(frame + 1) * 8192]

        def word(row, start):
            return int.from_bytes(row[start:start + 2], "little")

        # The same slot being submitted at 537 supports the player at 541.
        slot = 0xD58
        before = sample(540)
        self.assertEqual((0x26, 0x84, 4, 1224, 2736),
                         (before[slot + 10], before[slot + 11], before[slot + 2],
                          word(before, slot + 5), word(before, slot + 8)))
        self.assertEqual(2, sum(bool(b & 0x40) for b in before[0x1FBC:0x1FCC:2]))
        self.assertEqual(0, before[0x1FD8] & 0x30)
        self.assertEqual(0, before[0xA04] & 4)
        impact = sample(541)
        self.assertEqual(0xB404, word(impact, 0x9F8))
        self.assertEqual(0xC1C8, word(impact, slot + 0x20))
        # Integrate the falling velocity first. Resolve the contact in whole pixels.
        y = (word(before, 0x9E0) << 8) + before[0x9DF]
        y += 0x10000 - word(impact, 0x9F4)
        self.assertEqual((2716, 0xDD), divmod(y, 256))
        self.assertEqual(2736 - 8 - 14 + 1, word(impact, 0x9E0))
        self.assertEqual(y & 255, impact[0x9DF])
        self.assertEqual(1, impact[slot + 0x39] & 1)
        self.assertEqual(0x1858, word(impact, slot + 0x3E))
        self.assertEqual(0x1E, impact[0x1862])
        for frame in range(541, 602):
            row = sample(frame)
            self.assertEqual(2, row[slot + 2])
            self.assertEqual(0xFF10, word(row, slot + 0x1C))
            position = (word(row, slot + 8) << 8) + row[slot + 7]
            self.assertEqual((2736 << 8) + (frame - 541) * 0xF0, position)
            if frame <= 545:
                self.assertEqual(4, row[0xA04] & 4)
                self.assertEqual((position >> 8) - 21, word(row, 0x9E0))
                self.assertEqual(0xDD, row[0x9DF])
        self.assertEqual(0, sample(546)[0xA04] & 4)
        self.assertLess(word(sample(602), slot + 5) - word(sample(602), 0x1E5D), -64)
        self.assertEqual(4, sample(602)[slot + 1])
        self.assertEqual(0, sample(603)[slot])

    def test_catfish_lift_motor_tracks_the_deck_until_the_owner_releases_it(self):
        if not os.environ.get("XSHARP_TEST_X3_CAPTURES"):
            self.skipTest("X3 captures not configured")
        folder = Path(os.environ["XSHARP_TEST_X3_CAPTURES"]) / "Catfish Stage (begin)"
        scene = (folder / "scene-memory.bin").read_bytes()

        def word(row, offset):
            return int.from_bytes(row[offset:offset + 2], "little")

        owner, effect = 0xD58, 0x1858
        for frame in range(540, 605):
            ram = memoryview(scene)[frame * 8192:(frame + 1) * 8192]
            row = ram[effect:effect + 32]
            self.assertEqual(541 <= frame <= 603, bool(row[0]), frame)
            if not row[0]:
                continue
            self.assertEqual((0x1E, 0x41, owner, owner), (row[10], row[22], word(row, 27), word(row, 30)))
            self.assertEqual(4 if frame == 603 else 2, row[1])
            if frame == 603:
                self.assertEqual(0, ram[owner])
                self.assertEqual(2, row[19])  # no animation step on the way out
                continue
            self.assertEqual(effect, word(ram, owner + 0x3E))
            self.assertEqual((word(ram, owner + 5), word(ram, owner + 8)), (word(row, 5), word(row, 8)))
            elapsed = frame - 541
            pose = elapsed // 3 % 2
            self.assertEqual((3 - elapsed % 3, 0x984F + 3 * pose, 0x87 + pose),
                             (row[19], word(row, 20), row[23]), frame)
            self.assertEqual(542 <= frame <= 590, bool(row[14] & 128), frame)

    def test_station_dispatch_and_centers_when_available(self):
        if not os.environ.get("XSHARP_TEST_ROM_X3"):
            self.skipTest("X3 US ROM not configured")
        rom = Path(os.environ["XSHARP_TEST_ROM_X3"]).read_bytes()[-0x200000:]

        def read(address, size):
            offset = (address >> 16) * 32768 + (address & 32767)
            return rom[offset:offset + size]

        self.assertEqual(bytes.fromhex("f2fb"), read(0x00FA2F + 2 * 0x2F, 2))
        self.assertEqual(bytes.fromhex("22b3d60360"), read(0x00FBF2, 5))
        self.assertEqual(bytes.fromhex("c220adae1f29ff003a0a0aaabdbcb08505bdbeb08508"), read(0x03D6EE, 22))
        self.assertEqual(bytes.fromhex("add71f8901f024ade11f8904"), read(0x03D75C, 12))
        self.assertEqual(bytes.fromhex("01020408"), read(0x06C46D, 4))
        self.assertEqual(bytes.fromhex("a5081869d9ff8dd00c"), read(0x03DA51, 9))
        # Each 32-wide panel opens for 52 updates. Shot wins over jump.
        self.assertEqual(bytes.fromhex("a838a8a83838383838a8a83838a8"), read(0x06B0F4, 14))
        self.assertEqual(bytes.fromhex("a93485356434"), read(0x03D877, 6))
        self.assertEqual(bytes.fromhex("ad130a8940d03e8980d0468908"), read(0x03D8B1, 13))
        self.assertEqual(bytes.fromhex("a9348535"), read(0x03D90C, 4))
        # Beam hold, graphics load, vehicle creation and station release.
        self.assertEqual(bytes.fromhex("a91d8535"), read(0x03D9BF, 4))
        self.assertEqual(bytes.fromhex("a9788535"), read(0x03DA22, 4))
        self.assertEqual(bytes.fromhex("a93c8535"), read(0x03DA38, 4))
        self.assertEqual(bytes.fromhex("a9002a8dc90c"), read(0x03DA5A, 6))
        self.assertEqual(bytes.fromhex("a91e8535"), read(0x03DA72, 4))
        self.assertEqual(bytes.fromhex("a695"), read(0x039516 + 0x2A, 2))
        self.assertEqual(bytes.fromhex("2049a1"), read(0x0395AC, 3))
        for stage, x, y in ((1, 1712, 432), (2, 1360, 656), (3, 4784, 1168), (4, 2992, 624),
                            (5, 2896, 896), (6, 352, 896), (8, 3136, 624), (10, 4016, 400),
                            (11, 1712, 1392), (14, 1712, 1392)):
            self.assertEqual(x.to_bytes(2, "little") + y.to_bytes(2, "little"),
                             read(0x06B0BC + (stage - 1) * 4, 4), stage)

    def test_ride_armor_model_dispatch_and_water_when_available(self):
        if not os.environ.get("XSHARP_TEST_ROM_X3"):
            self.skipTest("X3 US ROM not configured")
        rom = Path(os.environ["XSHARP_TEST_ROM_X3"]).read_bytes()[-0x200000:]
        self.assertEqual("B226F7EC59283B05C1E276E2F433893F45027CAC", hashlib.sha1(rom).hexdigest().upper())

        def read(address, size):
            offset = (address >> 16) * 32768 + (address & 32767)
            return rom[offset:offset + size]

        def word(address):
            return int.from_bytes(read(address, 2), "little")

        for action, entry in ((8, 0x99B0), (14, 0x9B56), (24, 0x9D79), (30, 0x9767),
                              (32, 0x98CF), (34, 0x9908), (36, 0x9815)):
            self.assertEqual(entry, word(0x039516 + action))
        # The four assemblies share the selector 03 timing and marker.
        for model in read(0x06B517, 4):
            table = int.from_bytes(read(0x3F8000 + model * 3, 3), "little")
            pose = table + word(table + 6)
            self.assertEqual(bytes.fromhex("040000040010308112"), read(pose, 9))
        for address, pattern in (
                (0x0399EC, "224ab90422f3d702a50f297fd00160"),
                (0x02D7F3, "08c221a504651a8504"),
                (0x039A44, "a54bc902d00fa5378980d009"),
                (0x039D96, "a928854a"), (0x039E14, "a54bc902d01ca5378980f016"),
                (0x039E2B, "c64ac220a90001851c"),
                (0x039775, "a905854a"), (0x0397C0, "c64ad005a9204c72a2"),
                (0x039B5A, "a54bc903d0034c1598"),
                (0x03981E, "a54c8901d007a92285024c0899"),
                (0x039833, "a9058548"), (0x039856, "a910854a"),
                (0x0398B7, "c64aa53a8980f007c6484c4098"),
                (0x0398EC, "a97801"), (0x039900, "a94003851c"),
                (0x039925, "a93001"), (0x039939, "a95305851c"),
                (0x0394E0, "20bfa7900320d9a7"),
                (0x03A7C5, "a5081869f0ff2216df02"),
                (0x03A7D9, "a54bc903f042240b303e"),
                (0x03A7E9, "044ca9ff854e800b"),
                (0x03A7F1, "a54ef02c3a854e293fd025a52738e908"),
                (0x03A80F, "a9040ce11fa9008527")):
            self.assertEqual(bytes.fromhex(pattern), read(address, len(pattern) // 2), hex(address))

    def test_ride_armor_projectile_dispatch_when_available(self):
        if not os.environ.get("XSHARP_TEST_ROM_X3"):
            self.skipTest("X3 US ROM not configured")
        rom = Path(os.environ["XSHARP_TEST_ROM_X3"]).read_bytes()[-0x200000:]

        def read(address, size):
            offset = (address >> 16) * 32768 + (address & 32767)
            return rom[offset:offset + size]

        self.assertEqual(bytes.fromhex("a54dc906300238601860"), read(0x03A2F7, 10))
        self.assertEqual(bytes.fromhex("a9028549a93c8548"), read(0x03A76A, 8))
        self.assertEqual(bytes.fromhex("2324"), read(0x06B545, 2))
        for actor, entry, data, offsets, speed, cue in (
                (0x23, 0x01C8AF, 0x06BBEA, (-48, -6), -0x600, 0x51),
                (0x24, 0x01C97A, 0x06BBF2, (-28, -2), -0x400, 0x50)):
            slot = int.from_bytes(read(0x00F7A8 + 2 * actor, 2), "little")
            self.assertEqual(b"\x22" + entry.to_bytes(3, "little") + b"\x60", read(slot, 5))
            self.assertEqual(bytes((0, 0, 9, 5)), read(data, 4))
            self.assertEqual(offsets, tuple(int.from_bytes(read(data + i, 2), "little", signed=True)
                                            for i in (4, 6)))
            self.assertIn(b"\xa9" + speed.to_bytes(2, "little", signed=True) + bytes.fromhex("22a48c01"),
                          read(entry, 120))
            self.assertIn(bytes((0xA9, cue, 0, 0x22, 0x2B, 0x80, 1)), read(entry, 120))

        # The pair check occurs outside the allocation loop. The swimming
        # path calls the allocator directly, bypassing selector 11.
        for address, code in (
                (0x03A315, "22c4d802d019e64dfe0000ad00009d0a00989d0b00a51109299d11008810e1"),
                (0x03986D, "a53b8940f00820f7a2b0032001a3"),
                (0x01C9FF, "a538f002c638c220a508"),
                (0x01CA23, "a538f016a53df004c63d8044a537290fd00820e0ca903920b8caa5372903d030"),
                (0x01CA76, "a53df004c63d8028a5372907d022"),
                (0x01CB43, "a00000a200009c1000a9ff7f8d00008d0200"),
                (0x01CB78, "ad0400cd00003012ad0600cd0200300a8d0200ad04008d00009b"),
                (0x06E55A, "0107")):
            self.assertEqual(bytes.fromhex(code), read(address, len(code) // 2), hex(address))
        for offset in (0, 20, 40):
            script = read(0x3FD6C3 + offset, 18)
            self.assertEqual([2, 2, 1, 10, 2, 2], list(script[::3]))
            self.assertEqual([0, 0, 64, 0, 0, 128], list(script[1::3]))
        components = [0, 228, 361, 457, 512, 457, 361, 228]
        components += [-v for v in components]
        for sector in range(16):
            pair = read(0x06E18E + sector * 8, 4)
            self.assertEqual((components[sector], components[(sector + 4) & 15]),
                             tuple(int.from_bytes(pair[i:i + 2], "little", signed=True) for i in (0, 2)))

    def test_kangaroo_charge_and_drill_when_available(self):
        if not os.environ.get("XSHARP_TEST_ROM_X3"):
            self.skipTest("X3 US ROM not configured")
        rom = Path(os.environ["XSHARP_TEST_ROM_X3"]).read_bytes()[-0x200000:]

        def read(address, size):
            offset = (address >> 16) * 32768 + (address & 32767)
            return rom[offset:offset + size]

        def word(address):
            return int.from_bytes(read(address, 2), "little")

        self.assertEqual(0x9E48, word(0x039516 + 0x1A))
        for action in (0x0396A2, 0x039706):
            self.assertEqual(bytes.fromhex("a549c904d005a91a4c72a2"), read(action, 11))
        for address, pattern in (
                (0x03A75E, "a54bc901d00ea5378940f008a9028549a93c854860"),
                (0x03A773, "a5378940d003644960c648d004a904854960a5378940d002644960"),
                (0x039E6F, "adcc09290fd006a935222b8001"),
                (0x039EBF, "a549d015a9048503207ca6a002208ea7a90d2067a22267b904224ab904"),
                (0x039EDD, "a50b8902d01a240f7005a92220d4a5c64fd00da9068503a90e2067"),
                (0x039F36, "22f3d702200da6f004c64fd00da9028503a90b2067a22267b904"),
                (0x06BB16, "f5081b10"), (0x01C7D3, "a539c9071004e6398008e602e602a91c8537"),
                (0x01C803, "a539d0045c33d902c639"), (0x01C85A, "c220a53929ff000a0a0a"),
                (0x01C86F, "a9d4ff2410500449ffff1a186dcd0c186d00008505a90500186dd00c8508")):
            self.assertEqual(bytes.fromhex(pattern), read(address, len(pattern) // 2), hex(address))
        self.assertEqual(bytes.fromhex("2263c70160"), read(word(0x00F7A8 + 2 * 0x22), 5))
        self.assertEqual(30, read(0x06E4A5 + word(0x06E4A5) + 0x22, 1)[0])
        for selector, durations, flags in (
                (11, [1, 1, 1, 1], [112, 112, 112, 240]),
                (12, [1, 1, 1, 1], [112, 112, 112, 240]),
                (13, [4, 4, 1, 48], [112, 64, 32, 224]),
                (14, [4, 2, 3, 4, 4, 48], [0, 0, 0, 0, 0, 128])):
            frames = read(0x3FD589 + word(0x3FD589 + 2 * selector), len(flags) * 3)
            self.assertEqual(durations, list(frames[::3]))
            self.assertEqual(flags, list(frames[1::3]))

    def test_chimera_attack_slots_and_damage_when_available(self):
        if not os.environ.get("XSHARP_TEST_ROM_X3"):
            self.skipTest("X3 US ROM not configured")
        rom = Path(os.environ["XSHARP_TEST_ROM_X3"]).read_bytes()[-0x200000:]
        self.assertEqual("B226F7EC59283B05C1E276E2F433893F45027CAC", hashlib.sha1(rom).hexdigest().upper())

        def read(address, length):
            offset = (address >> 16) * 32768 + (address & 32767)
            return rom[offset:offset + length]

        def word(address):
            return int.from_bytes(read(address, 2), "little")

        # Follow the dispatch and animation tables, including the first
        # decrement in the same update as selector initialization.
        scripts = int.from_bytes(read(0x3F8000 + 3 * 0x1E, 3), "little")
        for action, selector, duration in ((6, 2, 6), (12, 5, 6), (18, 8, 3)):
            routine = 0x030000 + word(0x039516 + action)
            self.assertEqual(bytes.fromhex("a91920d4a5"), read(routine + 6, 5))
            self.assertEqual(selector, read(routine + 16, 1)[0])
            start = scripts + word(scripts + selector * 2)
            frames = read(start, 18)
            self.assertEqual([3, 3, duration, 3, 3, 6], list(frames[::3]))
            self.assertEqual([0x40, 0x50, 0x60, 0, 0, 0x80], list(frames[1::3]))
            self.assertFalse(any(flags & 8 for flags in frames[1::3]))
        self.assertEqual(0xF871, word(0x00F7A8 + 0x19 * 2))
        self.assertEqual(bytes.fromhex("2295c00160"), read(0x00F871, 5))
        self.assertEqual(bytes.fromhex("1020"), read(0x06E4A5 + word(0x06E4A5) + 0x19, 2))
        for address, pattern in (
                (0x03A3C3, "a610d00fa53b2903f008850de610a90c850c60"),
                (0x03A3D6, "a50d243bf01e2001a4"), (0x03A3FA, "c60cd002641060"),
                (0x03A401, "a502c902f00cc904f008c90af004c91af003"),
                (0x03A60D, "a50b8908d00ba90124337002a902243760"),
                (0x039B8A, "d043a53b8980f007"), (0x039BCA, "02c64f30f3"),
                (0x06B53F, "000400064030"), (0x039B16, "a51d300aa5378980d004641c641d"),
                (0x039A6E, "a202a001a90a22a2d504"), (0x039DD1, "a202a001a90a22a2d504"),
                (0x04D5A2, "08e2308d8a1e8e931e8c8f1e8c911e9c951ea9020c881e286b"),
                (0x00E348, "e220c632f024c639d00aa53d4980853da5378539a53d3016"),
                (0x00E360, "a53b8d00009c0100c221a5086d0000850860a9021430"),
                (0x03A56C, "a9048540"), (0x03A58C, "a940851f"),
                (0x04B94A, "088be230c613"), (0x01C0AF, "86302cd70c502eadd70c8908f004a91a850a6430"),
                (0x01C0CA, "add70c2930004a4a690abb8520"), (0x06BB0A, "f907150fe002150fd8041513"),
                (0x04CE8F, "a5263046eef80ca9798dee0c"), (0x04CEAC, "a526c9089002a907"),
                (0x03948F, "0ce11fa91e85478532"), (0x03A4B7, "a50b1014c632d010"),
                (0x03A4C3, "a5478532c647d004a902853e"), (0x03A513, "c64fd00922e0d604"),
                (0x04D713, "adcc092c0800d03a"), (0x06B471, "2326")):
            self.assertEqual(bytes.fromhex(pattern), read(address, len(pattern) // 2), hex(address))

    def test_interrupt_and_dispatch_instructions_when_available(self):
        if not os.environ.get("XSHARP_TEST_ROM_X3"):
            self.skipTest("X3 US ROM not configured")
        rom = Path(os.environ["XSHARP_TEST_ROM_X3"]).read_bytes()[-0x200000:]
        self.assertEqual("B226F7EC59283B05C1E276E2F433893F45027CAC", hashlib.sha1(rom).hexdigest().upper())
        for address, pattern in ((0x088014, "eecf09"), (0x088034, "8dce09"),
                                 (0x008103, "adce09f0fbeecb09"), (0x008128, "9cce094cfb809cce09"),
                                 (0x00D970, "eecc09"), (0x009C5A, "2059dd"),
                                 (0x00DD59, "22a08d03"), (0x038DD7, "20b38e203f8f20e28f20f98e"),
                                 (0x038DEC, "22a0267e"), (0x038F1D, "be000820708f"),
                                 (0x038F70, "a900ebad2066ee2066"),
                                 (0x06B404, "00ff060e"), (0x06C1C8, "00002008"),
                                 # Hanger slot, release, ownership, motion and cabin transitions.
                                 (0x05C5FB, "eec80c9cd20c9cfc0c9cc90ca92c8dca0c9ccb0c"),
                                 (0x05C60F, "c221a5086920008dd00ca5058dcd0c"),
                                 (0x05C69A, "a9048dcb0c"),
                                 (0x0395FB, "c220a903b58520e220a9010cd71fa9184c72a2"),
                                 (0x0399CC, "a95305851c"), (0x03A344, "a93001"),
                                 (0x039E37, "20a980fac51c3002851c22f8d602"),
                                 (0x03A5EC, "c22038a505ed5d1e18698000c90002b00d38a508ed601e18696000c9a001"),
                                 (0x06B503, "00ff0f210000ff0f210a0a0010060000090f170a"),
                                 (0x3FD658, "080001060002040003010100018000"),
                                 (0x3FD669, "080000080003080002308001"),
                                 # Empty and occupied vehicle shape selectors, second boxes and contact flags.
                                 (0x039616, "a90db58520"), (0x039670, "a903b58520"),
                                 (0x06B512, "00090f17"), (0x06B508, "00ff0f21"),
                                 (0x039624, "a52b052c8904d005"), (0x04BFB3, "2cd30c7015"),
                                 (0x04BF77, "adc80c29fff02eadef0c297ff027"),
                                 (0x04BF8A, "ade80c186905008de80ce220225ccc04"),
                                 (0x07E483, "22aebf04a52c8539a901142c2272bf04"),
                                 (0x07E520, "2272bf04a52c853922aebf04"),
                                 (0x07E5A8, "2272bf04a52c853922aebf04228ed702"),
                                 (0x04C0CC, "a50838e524186dd00c8dd00c"),
                                 (0x07E49F, "204ee6c9023051c908f04d"),
                                 (0x07E4C3, "a9f000851c"), (0x07E5B0, "22aebf04228ed702"),
                                 (0x07E60C, "c2102259d802d037"), (0x07E630, "a5024a1869049d1e00"),
                                 (0x00F563, "40f6"), (0x00F640, "2230f70260"),
                                 (0x02F763, "c210a61ebd0000f015"), (0x02F773, "2236d602224ab904"),
                                 (0x02F79B, "bd05008505bd08008508"), (0x02F7C2, "2228d90260"),
                                 (0x3F80C3, "24983f"), (0x3F982C, "20002b00"),
                                 (0x3F9844, "030004030005038006f7ff"), (0x3F984F, "030007038008faff"),
                                 (0x04C08E, "a50838e524186de0098de009")):
            offset = (address >> 16) * 32768 + (address & 32767)
            expected = bytes.fromhex(pattern)
            self.assertEqual(expected, rom[offset:offset + len(expected)], hex(address))
