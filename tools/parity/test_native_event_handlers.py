import hashlib
import json
import os
from pathlib import Path
import unittest
import struct
import zipfile
import extract_native_event_handlers as source

ROOT = Path(__file__).resolve().parents[2]
RECEIPT = ROOT / "docs/levels/native-event-handlers-source.json"
NAMES = {"X1": "ShittyDash.mmx", "X2": "BestGame.mmx", "X3": "ZeroIsJegue.mmx"}
ROMS = {g: Path(os.environ.get("XSHARP_TEST_ROM_" + g, str(ROOT / "XSharp/Assets/ROMs" / n))) for g, n in NAMES.items()}


def event_streams(game):
    root = ROOT / "XSharp.LevelSandbox/Assets/Levels" / game
    for path in sorted(root.glob("*.xlevel")):
        with zipfile.ZipFile(path) as package:
            yield (f"{game}/{path.stem}", json.loads(package.read("events/native.json")),
                   json.loads(package.read("entities/entities.json")),
                   json.loads(package.read("checkpoints/checkpoints.json")))
            if game == "X3" and path.stem == "11":
                route = json.loads(package.read("events/vile-alive.json"))
                yield (f"{game}/{route['stageId']:02}", route["events"], route["entities"], route["checkpoints"])


class NativeEventHandlersTests(unittest.TestCase):
    @unittest.skipUnless(ROMS["X2"].is_file(), "Provide the supported X2 ROM.")
    def test_scriver_initial_flags_and_proximity_checks(self):
        rom = ROMS["X2"].read_bytes()
        bank = rom[len(rom) % 32768 + 7 * 32768:]
        self.assertEqual(bank[0x105F:0x1063], bytes.fromhex("A5 0B 04 11"))
        self.assertEqual(bank[0x109A:0x10AF], bytes.fromhex(
            "A9 02 85 01 64 02 A5 0B 29 0F D0 09 A9 10 85 01 A9 04 85 02 60"))
        self.assertEqual(bank[0x10C6:0x10CB], bytes.fromhex("C9 60 00 B0 22"))
        self.assertEqual(bank[0x10D7:0x10DC], bytes.fromhex("C9 20 00 B0 11"))

    @unittest.skipUnless(ROMS["X2"].is_file(), "Provide the supported X2 ROM.")
    def test_x2_camera_enemy_pool_precedes_linked_actor_initialization(self):
        rom = ROMS["X2"].read_bytes()
        rom = rom[len(rom) % 32768:]
        self.assertEqual(hashlib.sha1(rom).hexdigest().upper(), "637079014421563283CDED6AEAA0604597B2E33C")
        # Mask the type, double for the word table, allocate, skip full.
        self.assertEqual(rom[0x5D4A:0x5D57], bytes.fromhex("B2 18 29 0F 00 0A AA 22 70 DA 00 D0 3E"))
        self.assertEqual(rom[0x5A70:0x5A75], bytes.fromhex("C2 30 7C 75 DA"))
        entry = struct.unpack_from("<H", rom, 0x5A75 + 3 * 2)[0]
        self.assertEqual(entry, 0xDAE5)
        code = rom[entry & 32767:][:26]
        self.assertEqual(code, bytes.fromhex(
            "C2 30 A2 18 0D BD 00 00 F0 10 8A 18 69 40 00 AA E0 D8 10 90 F0 E2 20 A9 01 6B"))
        start, stride, end = (struct.unpack_from("<H", code, i)[0] for i in (3, 13, 17))
        self.assertEqual((start, stride, (end - start) // stride), (0x0D18, 64, 15))

    @unittest.skipUnless(all(path.is_file() for path in ROMS.values()), "Provide the three supported ROMs.")
    def test_camera_dispatches_lateral_column_before_ten_vertical_columns(self):
        for game, entry, digest in (
            ("X1", 0xDC61, "b87481c0e91c2b9200db4b6331de8a6cccbdc75b346401a0b689a049646cad44"),
            ("X2", 0xDC59, "c43aca382d91368189ca8fd42a15c8b694e7d0d2b070f4ce8603ebfb52accfc8"),
            ("X3", 0xDE43, "922e3e22aa97276cb039f8688e9d50bc7d65f9562c38380f50fc9973d1c032ae"),
        ):
            with self.subTest(game=game):
                rom = ROMS[game].read_bytes()
                pc = len(rom) % 32768 + (entry & 32767)
                code = rom[pc:pc+144]
                self.assertEqual(hashlib.sha256(code).hexdigest(), digest)
                call = struct.pack("<BH", 0x20, entry + 144)
                self.assertEqual(code[68:71], call)
                self.assertEqual(code[120:125], bytes.fromhex("A9 0A 00 85 06"))
                self.assertEqual(code[125:128], call)
                self.assertEqual(code[131:140], bytes.fromhex("69 20 00 85 00 C6 06 D0 F1"))

    @unittest.skipUnless(ROMS["X2"].is_file(), "Provide the supported X2 ROM.")
    def test_x2_camera_lock_dispatch_player_bounds_and_retirement(self):
        rom = ROMS["X2"].read_bytes()
        rom = rom[len(rom) % 32768:]
        allocator = struct.unpack_from("<H", rom, 0x5A75 + 2 * 2)[0]
        self.assertEqual(allocator, 0xDACB)
        self.assertEqual(rom[0x5ACB:0x5AE5], bytes.fromhex(
            "C2 30 A2 18 1D BD 00 00 F0 2A 8A 18 69 10 00 AA E0 18 1E 90 F0 E2 20 A9 01 6B"))
        self.check_camera_dispatch(rom, 0xD05E, 0xF838)
        for address, length, digest in (
            (0x02EB1C, 15, "46303ab5b468f2ffaee0c9a24d01480c34e02c98d4e500daf69a3619a76b8550"),
            (0x02EB2B, 110, "7498d98f67fca84de57c4db9f0cbfacb83bb7bb57800580833eb3a70744b0a78"),
            (0x02EB99, 80, "20db41fa38bda27970a6c99845d3985e864f055558798a9291c281983291aee0"),
        ):
            pc = (address >> 16) * 32768 + (address & 32767)
            self.assertEqual(hashlib.sha256(rom[pc:pc + length]).hexdigest(), digest, hex(address))

    def check_camera_dispatch(self, rom, first, table):
        # Standard and restricted type-2 passes both advance the direct page
        # by 16 from 1D18 through 1E08, calling the same event table.
        for start, branch in ((first, 0xF0), (first + 33, 0x10)):
            pc = start & 32767
            dispatch = rom[pc:pc + 33]
            self.assertEqual(dispatch[:10], bytes.fromhex("C2 20 A9 18 1D 5B E2 30 A5 00"))
            self.assertEqual(dispatch[10], branch)
            self.assertEqual(dispatch[16:30], struct.pack("<BH", 0xFC, table) +
                             bytes.fromhex("C2 21 7B 69 10 00 C9 18 1E 90 E7"))

    @unittest.skipUnless(ROMS["X3"].is_file(), "Provide the supported X3 ROM.")
    def test_x3_camera_lock_dispatch_player_bounds_and_retirement(self):
        rom = ROMS["X3"].read_bytes()
        rom = rom[len(rom) % 32768:]
        self.check_camera_dispatch(rom, 0xDB5D, 0xF6CF)
        for address, length, digest in (
            (0x03DD76, 15, "7e3a070299e5cc65c6617dcb1981b76e3f6c318ffef58609b2390b2f16aa52d0"),
            (0x03DD85, 110, "246dda0a1ad1feb9b4fb826cc851ac6779fb45e2c824b96c291465f1d165c04a"),
            (0x03DDF3, 80, "4ecfd343df672bb7888921c7919cbcc9e2f3143754257310c216221ca826d28a"),
        ):
            pc = (address >> 16) * 32768 + (address & 32767)
            self.assertEqual(hashlib.sha256(rom[pc:pc + length]).hexdigest(), digest, hex(address))

    @unittest.skipUnless(ROMS["X3"].is_file(), "Provide the supported X3 ROM.")
    def test_x3_terrain_geometry_and_foreground_runs(self):
        rom = ROMS["X3"].read_bytes()
        rom = rom[len(rom) % 32768:]
        self.assertEqual(hashlib.sha1(rom).hexdigest().upper(), "B226F7EC59283B05C1E276E2F433893F45027CAC")
        # Camera events dispatch by type, terrain members directly request
        # the same first-free entry as type 3 after consuming their row.
        def read(address, length):
            pc = (address >> 16) * 32768 + (address & 32767)
            return rom[pc:pc + length]
        self.assertEqual(read(0x00DF3B, 4), bytes.fromhex("22 32 D8 02"))
        self.assertEqual(struct.unpack("<HH", read(0x02D83B, 4)), (0xD88D, 0xD8A7))
        for routine, start, size, count in [(0x02D88D, 0x1D18, 16, 16), (0x02D8A7, 0x0D18, 64, 15)]:
            code = read(routine, 19)
            self.assertEqual(code[:3], bytes.fromhex("C2 30 A2"))
            self.assertEqual(code[5:9], bytes.fromhex("BD 00 00 F0"))
            self.assertEqual(code[12], 0x69)
            self.assertEqual(code[16], 0xE0)
            self.assertEqual([int.from_bytes(code[i:i + 2], "little") for i in (3, 13, 17)],
                             [start, size, start + size * count])
        self.assertEqual(read(0x03C7D9, 7), bytes.fromhex("C6 0E 20 37 C8 A5 0E"))
        self.assertEqual(read(0x03C837, 8), bytes.fromhex("C2 10 22 A7 D8 02 D0 1F"))
        self.assertEqual(read(0x07B9FC, 10), bytes.fromhex("BD 00 00 85 05 BD 02 00 85 08"))
        # Lethal contact clears HP. Initialization reloads HP but leaves +36 alone.
        for address, sequence in (
            # Camera group phases, remaining rows and pre-initialization records.
            (0x03C7B3, "A6 01 7C B8 C7 BE C7 1A C8 E7 C7 A6 02 7C C3 C7 C7 C7 D9 C7"),
            (0x03C7CE, "A9 02 85 02 A6 0B BD 33 E0 85 0E C6 0E 20 37 C8 A5 0E D0 04 A9 02 85 01 6B"),
            (0x03C81A, "A5 0B 0A 0A AA C2 20 AD 5D 1E DD 43 E0 90 07 DD 45 E0 E2 20 90 06 E2 20 A9 04 85 01 6B"),
            (0x03C849, "FE 00 00 9E 01 00 B9 2B E0 9D 0A 00 B9 3B E0 18 65 0E 9D 0B 00"),
            (0x02E17B, "A9 02 85 01 BD 90 E2 85 26 BD 91 E2 85 27"),
            (0x07B9D8, "E2 30 22 5C E1 02 A9 0C 85 12 64 02 64 03 A9 30 04 11 C2 30 A5 0B 29 FF 00 0A 0A 0A 0A 18 69 51 BE 85 34"),
            # Stage initialization, death with lives remaining and fresh entry.
            (0x009B2E, "AD B6 1F D0 09 9C E0 1F 9C E1 1F 20 5E DD 20 C9 A1 A9 01 8D B6 1F"),
            (0x009D1C, "AD B4 1F F0 35 CE B4 1F A9 04 85 D1 64 D2 64 D3 20 41 86"),
            (0x009D56, "A9 0A 85 D1 64 D2 64 D3 60"),
            (0x0099C0, "9C B6 1F"),
            (0x009DA2, "9C B6 1F"),
            (0x00A182, "9C B6 1F"),
            (0x00D9D5, "20 C0 DC"),  # normal enemy pass before camera events
            (0x00DCC0, "C2 20 A9 18 0D 5B"),
            (0x00DA2D, "20 5D DB"),
            (0x00DB5D, "C2 20 A9 18 1D 5B"),
            (0x04CF5C, "64 27 A9 06 9D 01 00"),
            (0x02E184, "BD 91 E2 85 27"),
            (0x07BA49, "A9 04 85 01 64 02 6B"),
            (0x07BA7B, "A6 34 BD 0C 00 0C E0 1F E2 30 E6 02 A9 04 85 36"),
            (0x07BA8B, "A9 1E A2 01 A0 01 22 A2 D5 04 20 AA BA"),
            (0x07BAAA, "08 E2 30 A5 38 29 7F AA C2 20 BD 09 BE F0 0A DA 22 D5 DE 02"),
            (0x02DF02, "A9 08 05 8D 04 00 22 AE D6 04 E2 20 A9 23 22 00 80 01"),
            (0x07BAF7, "E2 20 A5 38 24 80 F0 2A"),
            # READY runs effects before camera, gameplay reverses this order.
            (0x009C09, "08 0B 20 07 DB 20 C6 DF 20 C6 E0"),
            (0x00DA0D, "20 C6 DF 20 27 DD 20 C6 E0 AE 29 1F F0 05 20 2C DB 80 03 20 07 DB"),
            (0x00DFC6, "08 0B C2 20 A9 58 1E 5B A6 01 FC FE DF A5 30 89 01 00 F0 03 20 17 E3 A5 30 89 02 00 F0 03 20 48 E3"),
            (0x00E317, "E2 20 C6 31 F0 24 C6 38 D0 0A A5 3C 49 80 85 3C A5 36 85 38 A5 3C 30 16 A5 3A 8D 00 00 9C 01 00 C2 21 A5 05 6D 00 00 85 05 60 A9 01 14 30 C2 20 60"),
            (0x00E348, "E2 20 C6 32 F0 24 C6 39 D0 0A A5 3D 49 80 85 3D A5 37 85 39 A5 3D 30 16 A5 3B 8D 00 00 9C 01 00 C2 21 A5 08 6D 00 00 85 08 60 A9 02 14 30 C2 20 60"),
            # Small effect 02 runs after the enemy pass. The dispatcher clears
            # visibility bit 7 before the actor tests its prior draw admission.
            (0x00DB07, "C2 20 A9 18 18 5B E2 30 A5 00 F0 0B A9 80 14 0E A5 0A 0A AA FC 27 F5"),
            (0x00F52B, "B9 F5"),
            (0x00F5B9, "22 1C F3 01 60"),
            (0x01F338, "A5 0B 22 67 B9 04 5C 36 D6 02 A5 0E F0 0C 22 4A B9 04 A5 0F 30 04 5C 36 D6 02 5C 28 D9 02"),
            # The native admission rectangle is [-32,288) x [-32,256).
            (0x02D636, "C2 20 38 A5 05 ED 5D 1E 18 69 20 00 C9 40 01 B0 0F 38 A5 08 ED 60 1E 18 69 20 00 C9 20 01 90 05"),
            (0x07BA99, "E2 20 C6 36 D0 0A 20 C5 BA 20 F7 BA 5C 28 D9 02"),
            (0x07BAC5, "C2 30 A6 34 AD E0 1F 3D 0C 00 F0 23"),
            (0x07BAE5, "A9 04 85 01 A9 01 85 02 BD 0A 00 22 11 C4 02"),
            (0x02D928, "C2 20 64 00 64 02 64 0E E2 20 6B"),
        ):
            expected = bytes.fromhex(sequence)
            self.assertEqual(read(address, len(expected)), expected, f"{address:06X}")
        sheet = int.from_bytes(read(0x3F8000 + 8 * 3, 3), "little")
        script = sheet + int.from_bytes(read(sheet + 5 * 2, 2), "little")
        entries = list(struct.iter_unpack("BBB", read(script, 30)))
        self.assertEqual(0x3F8598, script)
        self.assertEqual([1, 2, 3, 3, 3, 3, 3, 2, 2], [t for t, _, _ in entries[:-1]])
        self.assertEqual([5, 6, 5, 7, 8, 9, 10, 11, 13], [image for _, _, image in entries[:-1]])
        self.assertEqual(0x80, entries[-1][1])
        bank5 = memoryview(rom)[4 * 32768:6 * 32768]
        bank6 = memoryview(rom)[5 * 32768:7 * 32768]
        self.assertEqual(bank6[0xE02B:0xE043], bytes.fromhex("1312121a131a131a08080102010101020008101113141516"))
        self.assertEqual(rom[7 * 32768 + 0x3A56:7 * 32768 + 0x3A5A], bytes.fromhex("A9 0F 85 28"))
        for stage, groups in [(1, [0]), (2, [1]), (3, [5]), (4, [3]), (6, [6, 7]), (8, [4])]:
            with zipfile.ZipFile(ROOT / f"XSharp.LevelSandbox/Assets/Levels/X3/{stage:02}.xlevel") as package:
                props = {e["Properties"].get("targetname"): e["Properties"]
                         for e in json.loads(package.read("entities/entities.json"))}
            for group in groups:
                first = bank6[0xE03B + group]
                with zipfile.ZipFile(ROOT / f"XSharp.LevelSandbox/Assets/Levels/X3/{stage:02}.xlevel") as package:
                    events = json.loads(package.read("events/native.json"))
                    controls = [e["Properties"] for e in json.loads(package.read("entities/entities.json"))
                                if e["ClassName"] == "logic_camera_group"]
                expected = [(e["x"], e["y"]) for e in events if e["type"] == 2 and e["id"] == 12
                            and e["subtype"] == group]
                bounds = struct.unpack_from("<HH", bank6, 0xE043 + 4 * group)
                members = ",".join({17: "upper_current_motor", 18: "lower_current_motor"}.get(i, f"terrain_{i}")
                                   for i in reversed(range(first, first + bank6[0xE033 + group])))
                self.assertCountEqual(expected, [(int(c["origin"]["x"]), int(c["origin"]["y"])) for c in controls
                                                 if (c["MinimumScrollX"], c["MaximumScrollX"]) == bounds
                                                 and c["Members"] == members])
                for index in range(first, first + bank6[0xE033 + group]):
                    name = {17: "upper_current_motor", 18: "lower_current_motor"}.get(index, f"terrain_{index}")
                    self.assertTrue(props[name]["SpawnWithGroup"])
                    # Attack columns independently verified by the X3 weapon controllers.
                    attacks = {0: "buster:normal", 1: "buster:semi_charged", 2: "z_saber:melee",
                               3: "buster:charged", 4: "z_saber:beam", 5: "z_saber:beam:attached",
                               6: "buster:dash", 9: "triad_thunder:normal", 12: "gravity_well:normal",
                               13: "frost_shield:normal", 14: "tornado_fang:normal", 15: "triad_thunder:charged:ground",
                               18: "triad_thunder:charged", 21: "gravity_well:charged", 22: "frost_shield:charged",
                               23: "tornado_fang:charged", 25: "ride_armor:punch", 26: "ride_armor:dash_punch",
                               27: "triad_thunder:normal:arc", 29: "buster:super_charged",
                               31: "buster:cross", 32: "buster:cross:second", 34: "ride_armor:drill",
                               35: "ride_armor:hawk", 36: "ride_armor:frog"}
                    primary_row = 0xE511 if index < 4 else 0xE9D1 if index in (17, 18, 20, 22, 23) else 0xE4EB
                    for field, row in [("WeaponDamage", primary_row), ("SecondaryDamage", 0xE511)]:
                        if field == "SecondaryDamage" and index not in (4, 5):
                            continue
                        expected = {key: str(bank6[row + column]) for column, key in attacks.items()
                                    if bank6[row + column] != 128}
                        self.assertEqual(expected, dict(rule.split("=") for rule in props[name][field].split(";")))
                        if field == "WeaponDamage":
                            self.assertCountEqual(expected.keys(), props[name]["AcceptedWeapons"].split(","))
                    x, y, box, dx, dy, patch, effect, mask, box2 = struct.unpack_from("<HHHhhBBHH", bank6, 0xBE51 + 16 * index)
                    if index in (17, 18):
                        self.assertEqual(0, effect)  # Both motor rows skip the four fragment requests.
                    offsets = []
                    for pos in range(0xBE09 + (effect & 0x7f), 0xBE51, 2):
                        point = struct.unpack_from("bb", bank6, pos)
                        if point == (0, 0):
                            break
                        offsets.append(point)
                    self.assertEqual(offsets, [tuple(map(int, p.split(","))) for p in
                                               props[name]["ExplosionOffsets"].split(";")])
                    self.assertEqual((30, 1, {"x": "0", "y": "1"}),
                                     tuple(props["terrain_shake"][k] for k in ("Duration", "Period", "Amplitude")))
                    self.assertEqual(mask, props[name]["DestructionMask"])
                    self.assertEqual(props[name]["origin"], {"x": str(x), "y": str(y)})
                    for key, pointer in zip(("Bounds", "SecondaryBounds"), filter(None, (box, box2))):
                        cx, cy, w, h = struct.unpack_from("bbBB", bank6, pointer)
                        self.assertEqual(props[name][key]["mins"], {"x": str(cx - w), "y": str(cy - h)})
                        self.assertEqual(props[name][key]["maxs"], {"x": str(cx + w), "y": str(cy + h)})
                    offset, = struct.unpack_from("<H", bank5, 0xE739 + 2 * stage)
                    base, = struct.unpack_from("<H", bank5, 0xE739 + offset + patch * 2)
                    writes = []
                    for pos in range(base + 1, base + 256, 7):
                        if not bank5[pos]:
                            break
                        flags, left, top, data = struct.unpack_from("<BhhH", bank5, pos)
                        for i in range((flags & 127) // 2):
                            tile, = struct.unpack_from("<H", bank5, base + data + i * 2)
                            writes.append((dx + left, dy + top, tile))
                            if flags & 1:
                                top += 16
                            else:
                                left += 16
                    self.assertEqual(writes, [tuple(map(int, row.split(","))) for row in
                                              props[name + "_patch"]["MapReplacements"].split(";")])

    @unittest.skipUnless(ROMS["X3"].is_file(), "Provide the supported X3 ROM.")
    def test_x3_current_thresholds_and_movement_gate(self):
        rom = ROMS["X3"].read_bytes()
        rom = rom[len(rom) % 32768:]
        self.assertEqual(hashlib.sha1(rom).hexdigest().upper(), "B226F7EC59283B05C1E276E2F433893F45027CAC")

        def read(address, size):
            pc = (address >> 16) * 32768 + (address & 32767)
            return rom[pc:pc + size]

        def row(address):
            return (int.from_bytes(read(address, 2), "little"),
                    int.from_bytes(read(address + 2, 2), "little", signed=True))
        self.assertEqual([row(0x06E06B + 5*i) for i in range(9)],
                         [(0, 0), (3200, -64), (3328, -128), (3456, -128), (3584, -256),
                          (3712, -512), (3840, -1024), (3968, -2048), (4026, 0)])
        self.assertEqual(read(0x39BB9F, 17), bytes.fromhex("08 C2 30 AD E0 1F A0 40 04 4A 90 03 A0 80 04 8C 00"))
        self.assertEqual(read(0x39BBB1, 9), bytes.fromhex("A0 C0 04 4A 90 03 A0 80 04"))
        # Player motion, foreground/background camera, then the type-2 event pool.
        self.assertEqual(read(0x00D98B, 4), bytes.fromhex("22 00 80 04"))
        self.assertEqual(read(0x00DA0D, 9), bytes.fromhex("20 C6 DF 20 27 DD 20 C6 E0"))
        self.assertEqual(read(0x00DA2D, 3), bytes.fromhex("20 5D DB"))
        self.assertEqual(read(0x00DB65, 11), bytes.fromhex("A5 00 F0 07 A5 0A 0A AA FC CF F6"))
        dispatch = int.from_bytes(read(0x00F6CF + 2 * 14, 2), "little")
        self.assertEqual(read(dispatch, 5), bytes.fromhex("22 61 BB 39 60"))
        self.assertEqual(read(0x39BBC4, 25), bytes.fromhex(
            "AD E0 09 CD 00 00 90 11 CD 02 00 B0 0C AD DD 09 20 E0 BB F0 04 22 6F DB 04"))
        # Signed 8.8 addition directly into X, including carry to the high byte.
        self.assertEqual(read(0x04DB86, 29), bytes.fromhex(
            "AD DC 09 18 6D 00 00 8D DC 09 E2 20 A9 00 2C 01 00 10 01 3A 6D DE 09 8D DE 09 28 18 6B"))
        self.assertEqual(read(0x04DB77, 5), bytes.fromhex("20 23 DC F0 27"))
        self.assertEqual(read(0x04DC23, 29), bytes.fromhex(
            "AD FF 09 29 7F F0 15 AD DA 09 C9 10 F0 0E C9 12 F0 0A C9 4A F0 06 C9 4C F0 02 C9 2C 60"))
        self.assertEqual(read(0x04DB7E, 8), bytes.fromhex("AD F2 09 0D F4 09 F0 1D"))
        # Camera, not player X, selects the rate and speed. Draw height only after allocation.
        self.assertEqual([read(0x06E06F + 5*i, 1)[0] for i in range(9)],
                         [255, 127, 63, 63, 31, 31, 15, 7, 255])
        self.assertEqual(read(0x39BBF2, 12), bytes.fromhex("C2 20 AD 5D 1E 18 69 80 00 20 E0 BB"))
        self.assertEqual(read(0x39BC0B, 15), bytes.fromhex("22 35 BE 04 2D 04 00 D0 64 22 59 D8 02 D0 5E"))
        self.assertEqual(read(0x39BC41, 15), bytes.fromhex("AD 5D 1E 18 69 10 01 C9 BA 0F 90 03 A9 BA 0F"))
        self.assertEqual(read(0x39BC6A, 12), bytes.fromhex("22 35 BE 04 2D 02 00 18 6D 00 00 9D"))
        self.assertEqual(read(0x00F527 + 2*0x10, 2), bytes.fromhex("FF F5"))
        self.assertEqual(read(0x00F5FF, 5), bytes.fromhex("22 63 F2 02 60"))
        self.assertEqual(read(0x06D8DE + 4*0x10, 4), bytes.fromhex("18 1A 02 00"))
        self.assertEqual(read(0x02F2AC + 8, 2), bytes.fromhex("FE F2"))
        self.assertEqual(read(0x02F2FE, 28), bytes.fromhex(
            "22 8A D5 02 B0 04 A5 03 D0 04 5C 28 D9 02 C6 03 22 4A B9 04 22 C2 D7 02 5C 36 D6 02"))
        group = int.from_bytes(read(0x3F8000 + 3*0x1A, 3), "little")
        script = group + int.from_bytes(read(group + 2*2, 2), "little")
        self.assertEqual(script, 0x3FAB50)
        self.assertEqual(read(script, 26), bytes.fromhex(
            "05 00 0A 05 00 0B 05 00 0C 05 00 0B 05 00 07 05 00 08 05 00 09 05 80 08 F4 FF"))
        for offset, expected in [(0x06E02B, 0x1A), (0x06E033, 2), (0x06E03B, 0x11)]:
            self.assertEqual(read(offset + 3, 1), bytes([expected]))
        for index, y in enumerate((1120, 1184)):
            address = 0x06BE51 + 16 * (0x11 + index)
            self.assertEqual(row(address), (4048, y))
            self.assertEqual(row(address + 12), (1 << index, 0))
        self.assertEqual(read(0x07BA87, 4), bytes.fromhex("A9 04 85 36"))
        self.assertEqual(read(0x07BA9B, 7), bytes.fromhex("C6 36 D0 0A 20 C5 BA"))
        self.assertEqual(read(0x07BAF0, 4), bytes.fromhex("22 11 C4 02"))
        self.assertEqual(read(0x06E30B, 5), bytes.fromhex("02 00 01 0F 0C"))
        self.assertEqual(read(0x06E9D1 + 0x19, 2), bytes([16, 16]))
        self.assertEqual(read(0x05EB58, 23), bytes.fromhex(
            "01 85 00 00 10 00 17 00 89 10 00 00 00 1B 00 89 20 00 00 00 23 00 00"))
        self.assertEqual(read(0x05EB58 + 23, 20), bytes(12) + bytes.fromhex("0D00 0E00 0F00 1000"))

    @unittest.skipUnless(ROMS["X2"].is_file(), "Provide the supported X2 ROM.")
    def test_x2_debris_splitters_share_checkpoint_and_weapon_selector(self):
        rom = ROMS["X2"].read_bytes()
        rom = rom[len(rom) % 32768:]
        self.assertEqual(hashlib.sha1(rom).hexdigest().upper(), "637079014421563283CDED6AEAA0604597B2E33C")

        def read(address, size):
            pc = (address >> 16) * 32768 + (address & 32767)
            return rom[pc:pc + size]

        def word(address):
            return int.from_bytes(read(address, 2), "little")

        self.assertEqual(read(0x009D8D, 6), bytes.fromhex("BD C8 A4 8D 1B 1F"))
        for event, axis in [(0x1C, 5), (0x1D, 8)]:
            index = event - 0x15
            self.assertEqual(read(0x06F1B8 + index, 1), bytes([axis]))
            self.assertEqual(word(0x01FD91 + index * 2), 0xFDF4)
            self.assertEqual(word(0x01FDA3 + index * 2), 0xFDFB)
        self.assertEqual(read(0x01FDF4, 17), bytes.fromhex("E2 30 20 88 FD 80 06 E2 30 A5 0B 29 0F 8D 1B 1F 60"))
        for actor, entry, selector in [(9, 0x019181, 0x0191D0), (0x12, 0x01A122, 0x01A15E)]:
            veneer = word(0xF90D + actor * 2)
            self.assertEqual(read(veneer, 5), b"\x22" + entry.to_bytes(3, "little") + b"\x60")
            self.assertEqual(read(selector, 5), bytes.fromhex("AD 1B 1F 85 38"))
        self.assertEqual(read(0x01A3D5, 18), bytes.fromhex("A5 38 C9 05 F0 06 A9 00 5C CB DF 08 A9 00 5C 36 E0 08"))
        self.assertEqual(read(0x08DFD9, 5), bytes.fromhex("A9 01 9D 0A 00"))
        self.assertEqual(read(0x08E044, 5), bytes.fromhex("A9 02 9D 0A 00"))

    @unittest.skipUnless(ROMS["X1"].is_file(), "Provide the supported X1 ROM.")
    def test_fortress_camera_lock_combines_video_and_camera_writes(self):
        import zipfile
        rom = ROMS["X1"].read_bytes()
        rom = rom[len(rom) % 32768:]
        record = rom[0x36C82:0x36C8F]
        self.assertEqual(record, bytes.fromhex("B006 8006 C002 9002 3E 3F 2E 0A 00"))
        writes = []
        for index in record[8:-1]:
            offset = 0x36CD0 + 4 * (index - 1)
            writes.append(rom[offset:offset+4].hex())
        self.assertEqual(writes, ["c0001715", "c900027f", "5e1e0006", "6e1e0003"])
        with zipfile.ZipFile(ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel") as archive:
            entities = json.loads(archive.read("entities/entities.json"))
            lock, = [e for e in entities if e["Properties"].get("targetname") == "fortress_blend_lock"]
            props = lock["Properties"]
            self.assertEqual((1536, 992), (props["MinimumX"], props["MaximumY"]))
            output, = lock["Outputs"]
            self.assertEqual(("OnApplyLimits", "$level.crossings", "CallScriptFunction", "EnableFortressBlend"),
                             tuple(output[k] for k in ("output", "target", "input", "parameter")))
            controller, = [e["Properties"] for e in entities if e["ClassName"] == "env_foreground_blend"]
            self.assertTrue(controller["BlendUpperBackground"])
            self.assertFalse(controller["Active"])
            script = archive.read("scripts/Crossings.lua")
            for action in ("StartBlend", "StopBlend"):
                self.assertIn(f'engine.fire_input("fortress_blend", "{action}")'.encode(), script)

    @unittest.skipUnless(ROMS["X1"].is_file(), "Provide the supported X1 ROM.")
    def test_fortress_route_direction_and_speed_from_item_tables(self):
        import zipfile
        rom = ROMS["X1"].read_bytes()
        rom = rom[len(rom) % 32768:]
        def byte(addr):
            return rom[0x30000 + (addr & 0x7fff)]
        def word(addr):
            return int.from_bytes(bytes([byte(addr), byte(addr + 1)]), "little", signed=True)
        for stage, table, count in (("09", 0xE467, 7), ("10", 0xE46E, 3)):
            with zipfile.ZipFile(ROOT / f"XSharp.LevelSandbox/Assets/Levels/X1/{stage}.xlevel") as archive:
                points = [e["Properties"] for e in json.loads(archive.read("entities/entities.json"))
                          if e["ClassName"] == "point_path_platform"]
                script = archive.read("scripts/Crossings.lua")
                for action in ("StartPath", "StopPath"):
                    self.assertIn(f'engine.fire_input("fortress_platforms", "{action}")'.encode(), script)
            self.assertEqual(count, len(points))
            for i, point in enumerate(reversed(points)):
                value = byte(table + i)
                self.assertEqual("fortress_platforms", point["targetname"])
                if stage == "09":
                    j = (value & 0x1c) >> 1
                    center = word(0xDB66 + j)
                    self.assertEqual(center + word(0xDB82 + j), point["origin"]["x"])
                    self.assertEqual(word(0xDB74 + j), point["origin"]["y"])
                    self.assertEqual(byte(0xDB65), point["DeckHalfHeight"])
                    route = point["Route"].split(";")
                    for n in (0, 2):
                        speed, dy, end = route[n].split(",")
                        self.assertEqual(word(0xDB90 + 2 * (n | (value & 1))), float(speed) * 256)
                        self.assertEqual("0", dy)
                        self.assertEqual("x" + str(center + (64 if n else -64)), end)
                        self.assertEqual("0,0,64", route[n+1])
                    self.assertEqual(value & 2, point["StartSegment"])
                else:
                    j = value & 15
                    self.assertEqual(word(0xDBA6 + j), point["origin"]["x"])
                    self.assertEqual(word(0xDBAC + j), point["origin"]["y"])
                    self.assertEqual(byte(0xDBA0 + j), point["StartSegment"] * 2)
                    dx = -1 if value & 128 else 1
                    self.assertEqual(f"0,-1,64;{dx},0,64;0,1,64;{-dx},0,64", point["Route"])

    @unittest.skipUnless(ROMS["X1"].is_file(), "Provide the supported X1 ROM.")
    def test_airport_platform_start_phases_from_item_tables(self):
        import zipfile
        rom = ROMS["X1"].read_bytes()
        rom = rom[len(rom) % 32768:]
        def byte(addr):
            return rom[0x30000 + (addr & 0x7fff)]
        def word(addr):
            return byte(addr) + 256 * byte(addr + 1)
        with zipfile.ZipFile(ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel") as archive:
            points = [e["Properties"] for e in json.loads(archive.read("entities/entities.json"))
                      if e["ClassName"] == "point_path_platform"]
            self.assertIn(b'engine.fire_input("airport_lifts", "StartPath")', archive.read("scripts/Crossings.lua"))
        self.assertEqual(22, len(points))
        for i, point in enumerate(reversed(points[:10])):
            self.assertEqual(word(0xDABF + 2*i), point["origin"]["x"])
            self.assertEqual(word(0xDAD3 + 2*i), point["origin"]["y"])
            self.assertEqual(word(0xDAE7 + 2*i), point["InitialFrames"])
            self.assertEqual(byte(0xDAB5 + i), point["StartSegment"] * 2)
            self.assertEqual(byte(0xDAAD + 1) - 256, point["DeckOffset"])
        for i, point in enumerate(reversed(points[10:])):
            offset = byte(0xDB2F + i)
            self.assertEqual(word(0xDB03 + 2*i), point["origin"]["x"])
            self.assertEqual(word(0xDB19 + 2*i) + offset, point["origin"]["y"])
            self.assertEqual(byte(0xDB3A + i), 2 + point["StartSegment"] * 2)
            self.assertEqual(64 - offset if point["StartSegment"] else 64 + offset, point["InitialFrames"])
        for point in points:
            route = [tuple(map(int, seg.split(","))) for seg in point["Route"].split(";")]
            for axis in (0, 1):
                self.assertEqual(0, sum(step[axis] * step[2] for step in route))

    @unittest.skipUnless(ROMS["X1"].is_file(), "Provide the supported X1 ROM.")
    def test_x1_checkpoint_scroll_programs(self):
        import zipfile
        data = ROMS["X1"].read_bytes()
        data = data[len(data) % 32768:]
        # Default follow state before processing the checkpoint's byte program.
        self.assertEqual(data[0x6612:0x6617], bytes.fromhex("A902 8D891E"))
        self.assertEqual(data[0x5F1E:0x5F30], bytes.fromhex("30DF 39DF CADF F0DF 4CE0 8DE0 38DF DDDF E2DF"))
        self.assertEqual(data[0x5F38:0x5F3F], bytes.fromhex("60 20EAE0 20E0E0"))
        self.assertEqual(data[0x5FCA:0x5FDD], bytes.fromhex("AD4D1E 18 650A 8505 AD501E 18 650C 8508 4C3FDF"))
        self.assertEqual(data[0x5FDD:0x5FE2], bytes.fromhex("20E0E0 80F0"))
        self.assertEqual(data[0x60E0:0x60EA], bytes.fromhex("AD4D1E 4A 18 650A 8505 60"))
        checked = {}
        for path in sorted((ROOT / "XSharp.LevelSandbox/Assets/Levels/X1").glob("*.xlevel")):
            with zipfile.ZipFile(path) as package:
                checkpoints = json.loads(package.read("checkpoints/checkpoints.json"))
                entities = json.loads(package.read("entities/entities.json"))
            directory = 0x32780 + int(path.stem) * 2
            start = int.from_bytes(data[directory:directory+2], "little")
            end = int.from_bytes(data[directory+2:directory+4], "little")
            self.assertLessEqual(len(checkpoints), (end - start) // 2, path.name)
            modes = []
            for point in checkpoints:
                record = bytes.fromhex(point["nativeRecord"])
                offset = record[27]
                self.assertEqual([int(point["forceBackground"][axis]) for axis in ("x", "y")],
                                 [int.from_bytes(record[i:i+2], "little", signed=True) for i in (23, 25)])
                self.assertEqual(point["scroll"], offset)
                start = 0x326DE + offset
                pc = 0x28000 + int.from_bytes(data[start:start+2], "little")
                mode = 2
                if data[pc]:
                    self.assertEqual(data[pc:pc+4], bytes.fromhex("0101891E"))
                    self.assertEqual(data[pc+5], 0)
                    mode = data[pc+4]
                modes.append({2: "Half", 4: "Full", 14: "HalfX", 12: "Hold"}[mode])
            if any(mode != "Half" for mode in modes):
                drivers = [e["Properties"]["CheckpointModes"] for e in entities
                           if e["ClassName"] == "env_background_follow"]
                self.assertEqual([",".join(modes)], drivers, path.name)
                checked[path.stem] = len(modes)
        self.assertEqual({"01": 3, "02": 3, "05": 2, "07": 3, "11": 6}, checked)


    @unittest.skipUnless(ROMS["X1"].is_file(), "Provide the supported X1 ROM.")
    def test_x1_fortress_crossing_uses_a_different_subscreen(self):
        import zipfile
        data = ROMS["X1"].read_bytes()
        data = data[len(data) % 32768:]
        self.assertEqual(data[0x36466], 5)
        self.assertEqual(data[0xF98C:0xF98E], bytes.fromhex("24 FC"))
        self.assertEqual(data[0xF9A4:0xF9A6], bytes.fromhex("3B FC"))
        self.assertEqual(data[0xFC24:0xFC3B], bytes.fromhex(
            "E230 A917 8DC000 A915 8DC100 A902 8DC900 A97F 8DCA00 60"))
        self.assertEqual(data[0xFC3B:0xFC47], bytes.fromhex("E230 9CC100 9CCA00 9CC900 60"))
        with zipfile.ZipFile(ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel") as package:
            events = json.loads(package.read("events/native.json"))
            layers = json.loads(package.read("layouts/layouts.json"))
        background = next(layer for layer in layers if layer["name"] == "BackgroundLayout")
        crossings = [(e["x"], e["y"], e["subtype"]) for e in events if e["type"] == 2 and e["id"] == 4]
        self.assertEqual(crossings, [(2816, 624, 11)])
        self.assertEqual(background["width"] * 256, crossings[0][0])

    @unittest.skipUnless(ROMS["X1"].is_file(), "Provide the supported X1 ROM.")
    def test_x1_foreground_blend_crossings(self):
        import zipfile
        data = ROMS["X1"].read_bytes()
        data = data[len(data) % 32768:]
        self.assertEqual(data[0xF978:0xF97C], bytes.fromhex("66 FA 7D FA"))
        self.assertEqual(data[0xF990:0xF994], bytes.fromhex("7D FA 66 FA"))
        self.assertEqual(data[0xFA66:0xFA7D], bytes.fromhex(
            "E230 A913 8DC000 A910 8DC100 A902 8DC900 A94B 8DCA00 60"))
        self.assertEqual(data[0xFA7D:0xFA8E], bytes.fromhex(
            "E230 A917 8DC000 9CC100 9CC900 9CCA00 60"))
        self.assertEqual(data[0x3645C:0x3645E], bytes([5, 5]))
        with zipfile.ZipFile(ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel") as package:
            entities = json.loads(package.read("entities/entities.json"))
        self.assertEqual(sum(e["ClassName"] == "env_foreground_blend" for e in entities), 1)
        self.assertEqual(sorted((int(p["origin"]["x"]), int(p["origin"]["y"]), p["Orientation"],
                                 p["BlendForward"], p["BlendBackward"]) for e in entities
                                if e["ClassName"] == "trigger_foreground_blend" for p in [e["Properties"]]),
                         [(5184, 384, "Vertical", True, False), (6976, 384, "Vertical", False, True)])


    @unittest.skipUnless(all(p.is_file() for p in ROMS.values()), "Provide all supported trilogy ROMs.")
    def test_checkpoint_dispatch_and_exported_markers(self):
        expected = {
            "X1": (0x81FF12, 20, "db85aa45e9b2dcb302a1f000e9f847efcf7372b9a055ddb5945289eac32cc93c"),
            "X2": (0x01FC64, 32, "cfe9ac9103d45709a70bd8f742a46c2c7e9bc2bcd2502096093bf3136960de02"),
            "X3": (0x3DFF1D, 28, "ada5f69e4a660dbd895ac991257f707e467b615ede6efd5807a17ac4679a8046"),
        }
        for game, (address, count, digest) in expected.items():
            rom = ROMS[game].read_bytes()
            start = len(rom) % 32768 + ((address >> 16) & 127) * 32768 + (address & 32767)
            self.assertEqual(digest, hashlib.sha256(rom[start:start + 78]).hexdigest())
            total = 0
            for path, events, entities, _ in event_streams(game):
                markers = [e["Properties"] for e in entities if e["ClassName"] == "trigger_checkpoint"]
                placements = [(int(m["origin"]["x"]), int(m["origin"]["y"]), m["id"]) for m in markers]
                for event in events:
                    if event["type"] == 2 and event["id"] == 0x0B:
                        key = (event["x"], event["y"], event["subtype"] & 63)
                        self.assertEqual(1, placements.count(key), (path, key))
                        total += 1
            self.assertEqual(count, total)

    @unittest.skipUnless(all(p.is_file() for p in ROMS.values()), "Provide all supported trilogy ROMs.")
    def test_splitter_dispatch_precedes_camera_test_and_conditional_rearm(self):
        receipts = json.loads((RECEIPT.parent / "native-spatial-triggers-source.json").read_text())
        for game in receipts["games"]:
            name = game["game"]
            data = ROMS[name].read_bytes()
            if len(data) % 32768 == 512:
                data = data[512:]
            self.assertEqual(game["romSha1"], hashlib.sha1(data).hexdigest().upper())

            def code(address, count):
                start = ((address >> 16) & 127) * 32768 + (address & 32767)
                return data[start:start + count]

            entry = {"X1": 0x83FD7B, "X2": 0x01FD1F, "X3": 0x39BF8D}[name]
            body = code(entry, 22)
            self.assertEqual(0xFC, body[7])  # JSR (dispatch table,X)
            self.assertEqual(0x22, body[10])
            self.assertEqual(bytes.fromhex("90 04 22"), body[14:17])  # BCC past rearm JSL
            bounds = code(int.from_bytes(body[11:14], "little"), 33)
            rearm = code(int.from_bytes(body[17:20], "little"), 28)
            digest = ("8f349d253088565a818685203525fd593573631f57bd854097ba15896c94db8f" if name == "X1"
                      else "b52162a45364ecb793fdbfc88c9f341e566cca55c5d5e72ff3fbdac11580d6eb")
            self.assertEqual(digest, hashlib.sha256(bounds + rearm).hexdigest())

    @unittest.skipUnless(ROMS["X1"].is_file(), "Provide the supported X1 ROM.")
    def test_x1_palette_exception_is_the_pre_stage_dispatch_state(self):
        import csv
        data = ROMS["X1"].read_bytes()
        bank = data[len(data) % 32768:][:32768]

        def check(address, expected):
            code = bytes.fromhex(expected)
            start = address - 0x8000
            self.assertEqual(code, bank[start:start + len(code)])

        check(0x953F, "A6 D2 7C 44 95 50 95 79 95 76 99")
        check(0x9589, "A6 D3 7C 8E 95")
        check(0x95A4, "1B 99")
        check(0x961E, "AD 7A 1F 18 69 0D 8D 7A 1F 20 D7 BA AD 7A 1F 18 69 F3 8D 7A 1F")
        check(0x996D, "A9 04 85 D2 64 D3 64 D4 60")
        check(0x9976, "A6 D3 7C 7B 99 89 99 30 9A 6A 9A")
        with (ROOT / "docs/parity/pause-menus/x1-full-timing.csv").open() as stream:
            row = next(csv.DictReader(stream))
            self.assertEqual(("opening", "4", "4"), (row["transition"], row["d2"], row["d3"]))

    @unittest.skipUnless(ROMS["X3"].is_file(), "Provide the supported X3 ROM.")
    def test_x3_scenery_controller_dispatch_and_transfer_order(self):
        receipt = json.loads(RECEIPT.read_text())["games"][2]
        data = ROMS["X3"].read_bytes()
        data = data[len(data) % 32768:]
        self.assertEqual(receipt["romSha1"], hashlib.sha1(data).hexdigest().upper())
        roots = {h["eventId"]: h.get("entry") for h in receipt["handlers"]}
        placements = [(level["stage"], e["x"], e["y"], roots[e["eventId"]])
                      for level in receipt["levels"] for e in level["placements"]
                      if e["eventId"] in ("0F", "10", "1E")]
        self.assertEqual([(0, 6784, 384, "39BC7B"), (3, 2688, 2688, "04E1E5"),
                          (3, 3968, 2112, "04E1E5")], placements)

        def check(address, hex_string):
            offset = (address >> 16) * 32768 + (address & 32767)
            expected = bytes.fromhex(hex_string)
            self.assertEqual(expected, data[offset:offset + len(expected)])

        # After the X threshold and fade, repeat the producer/DMA handshake three times.
        check(0x39BC88, "22E8D304 98 D025 A9E0 8DCB00 8D3221 A900 8DC900 8D3021 8FA0CD7F A9A6 8DCA00 8D3121")
        check(0x39BCF0, "E603 A503 4A4A 291F C91F 08 8DCB00 8DCC00 8DCD00 28 900D")
        check(0x39BD41, "22DCB100 A94C 8D601F A97F 8503")
        check(0x39BCC3, "DFBC F0BC 15BD 2DBD 53BD 64BD 53BD 64BD 53BD 64BD 80BD")
        check(0x39BCDF, "C220 ADDD09 C9101A E220 9004 E602 E602")
        check(0x39BD37, "A910 8D181F A902 8D191F 22DCB100")
        check(0x39BD53, "AD4000 D00B E602 E602 EE181F 22A5B500")
        check(0x39BD64, "AD5D1F 8904 D014 E602 E602 EE191F AD191F C905 B006 22DCB100")
        check(0x39BD80, "2017BE A50E 8D181F 9C191F A917 8DC100 E602 E602")
        check(0x39BD94, "2040BE C603 08 A503 4A4A 291F 8DCB00 8DCC00 8DCD00")
        check(0x39BE40, "08 C220 AD5D1E 4A 38 E9000A 8DBD00 AD601E 4A 38 E98000 8DBF00")
        check(0x39BE59, "38 ADBD00 E508 3021 C91000 303F C90801 300C 38 ADBD00 E90001")
        # Stage 03 instead requests two direct transfers and scrolls relative to camera motion.
        check(0x04E226, "A909 8DCE00 8D0921 A920 8503 641E")
        check(0x04E25D, "A908 8DCE00 8D0921")
        check(0x04E28B, "AD4000 D012 A902 8D191F 22A5B500")
        check(0x04E2A3, "AD5D1F 8904 D012 E602 E602 EE191F AD191F C904 B004 22A5B500")
        check(0x04E393, "08 C220 E210 AD5D1E 38 ED7A1E 8D0000 ADBD00 38 E90200 18 6D0000 8DBD00")

    @unittest.skipUnless(ROMS["X1"].is_file(), "Provide the X1 ROM.")
    def test_fortress_gates_follow_source_rows_and_camera_edges(self):
        import struct
        import zipfile
        rom = ROMS["X1"].read_bytes()
        rom = rom[len(rom) % 32768:]
        handler = rom[0x3F797:0x3F89D]
        self.assertEqual(hashlib.sha256(handler).hexdigest(),
                         "5fa5f65353893ce3b5ce94a90458472a19537d7551fbf236042b6fec7bda014b")
        rows = []
        for path in (ROOT / "XSharp.LevelSandbox/Assets/Levels/X1").glob("*.xlevel"):
            with zipfile.ZipFile(path) as package:
                events = json.loads(package.read("events/native.json"))
                entities = json.loads(package.read("entities/entities.json"))
            expected = []
            for event in events:
                if event["type"] != 2 or event["id"] != 2:
                    continue
                index = event["subtype"]
                rows.append(index)
                maps = struct.unpack_from("<3H", rom, 0x3641A + 6 * index)
                right = struct.unpack_from("<H", rom, 0x36444 + 2 * index)[0] + 256
                point = struct.unpack_from("b", rom, 0x36452 + index)[0]
                expected.append((event["x"], event["y"], *maps, right, point))
            actual = []
            for entity in entities:
                if entity["ClassName"] == "logic_clear_gate":
                    p = entity["Properties"]
                    actual.append((int(p["origin"]["x"]), int(p["origin"]["y"]), p["TopMap"],
                                   p["MiddleMap"], p["BottomMap"], p["CameraRight"], p["RespawnPoint"]))
            self.assertCountEqual(expected, actual, path)
        self.assertEqual(sorted(rows), list(range(7)))

    @unittest.skipUnless(ROMS["X3"].is_file(), "Provide the X3 ROM.")
    def test_x3_background_crossings_match_both_dispatch_tables(self):
        import struct
        rom = ROMS["X3"].read_bytes()
        rom = rom[len(rom) % 32768:]
        for start, length, sha in (
            (0x1C473, 92, "f5b6683d32269eaef188f58d9676d6958ca8739026486c11431f5287eef757bb"),
            (0x60C6, 259, "a0b1f72d7487a0e247f483e51cd595a651a37b5f0b24c323e888a852d997b3cc"),
            (0x6552, 120, "8a16bd6777b78b383082636d0bea613124dc54936fc2896ce75f473fa7e17463"),
            (0x628E, 20, "7b09473d0e96ba861f833bf2db196f290fcdad5c004f24d7ace52b99c727e04a"),
        ):
            self.assertEqual(sha, hashlib.sha256(rom[start:start + length]).hexdigest())
        modes = {2: "Half", 4: "Full", 12: "Hold", 14: "HalfX", 16: "HalfY"}
        count = 0
        for path, events, entities, checkpoints in event_streams("X3"):
            splits = [e["Properties"] for e in entities if e["ClassName"] == "trigger_background_scroll"]
            sources = [e for e in events if e["type"] == 2 and e["id"] == 4]
            self.assertEqual(len(sources), len(splits), path)
            if not sources:
                continue
            drivers = [e["Properties"] for e in entities if e["ClassName"] == "env_background_follow"]
            self.assertEqual([",".join(modes[int(c["nativeRecord"][-2:], 16)] for c in checkpoints)],
                             [d["CheckpointModes"] for d in drivers])
            for e in sources:
                p, = [s for s in splits if (int(s["origin"]["x"]), int(s["origin"]["y"])) == (e["x"], e["y"])]
                index = e["subtype"]
                self.assertEqual({5: "Vertical", 8: "Horizontal"}[rom[0x35FBE + index]], p["Orientation"])
                for name, table in (("Backward", 0x1F50C), ("Forward", 0x1F566)):
                    ptr, = struct.unpack_from("<H", rom, table + index * 2)
                    code = rom[0x10000 + ptr:0x10000 + ptr + 20]
                    self.assertEqual((0xA9, b"\x8D\xA2\x1E\xA9", b"\x8D\xA4\x1E"),
                                     (code[0], code[3:7], code[9:12]))
                    self.assertEqual((int(p[name + "Offset"]["x"]), int(p[name + "Offset"]["y"])),
                                     (int.from_bytes(code[1:3], "little", signed=True),
                                      int.from_bytes(code[7:9], "little", signed=True)))
                    self.assertEqual("Unchanged" if code[12] == 0x60 else modes[code[15]], p[name + "Mode"])
                count += 1
        self.assertEqual(39, count)

    @unittest.skipUnless(ROMS["X3"].is_file(), "Provide the X3 ROM.")
    def test_x3_intro_hands_camera_to_first_playable_checkpoint(self):
        import zipfile
        rom = ROMS["X3"].read_bytes()
        rom = rom[len(rom) % 32768:]
        self.assertEqual(bytes.fromhex("225CF50260"), rom[0x7609:0x760E])
        self.assertEqual("ef4c1204f524d1a610160ebb3883262b049abbc254044a12d68195b6b18780b2",
                         hashlib.sha256(rom[0x1755C:0x175E2]).hexdigest())
        with zipfile.ZipFile(ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel") as z:
            checkpoints = json.loads(z.read("checkpoints/checkpoints.json"))
            entities = json.loads(z.read("entities/entities.json"))
            events = json.loads(z.read("events/native.json"))
        marker, = [e for e in events if e["type"] == 1 and e["id"] == 0x12]
        pan, = [e["Properties"] for e in entities if e["ClassName"] == "logic_camera_intro"]
        self.assertEqual((marker["x"], marker["y"]), (int(pan["origin"]["x"]), int(pan["origin"]["y"])))
        self.assertEqual((0, 1, 2), (pan["StartPoint"], pan["DestinationPoint"], pan["PixelsPerFrame"]))
        target = checkpoints[pan["DestinationPoint"]]["camera"]
        self.assertEqual((2560, 1024), (int(target["x"]), int(target["y"])))

    def test_unreviewed_rom_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "Unsupported ROM"):
            source.extract(bytes(32768))

    def test_retained_directories_and_known_shared_roots_have_explicit_scope(self):
        data = json.loads(RECEIPT.read_text())
        self.assertIn("no semantic", data["scope"])
        expected = {"X1": ("80F5B0", "83FD7B"), "X2": ("80F838", "01FD1F"), "X3": ("80F6CF", "39BF8D")}
        self.assertEqual(41, sum(len(game["levels"]) for game in data["games"]))
        for game in data["games"]:
            self.assertEqual(expected[game["game"]][0], game["directory"])
            raw = bytes.fromhex(game["directoryBytes"])
            self.assertEqual(70, len(raw)); self.assertEqual(35, len(game["handlers"]))
            self.assertEqual(game["directorySha256"], hashlib.sha256(raw).hexdigest().upper())
            self.assertEqual({expected[game["game"]][1]}, {h["entry"] for h in game["handlers"] if 0x15 <= int(h["eventId"], 16) <= 0x1A})
            self.assertTrue(all(h["semanticReview"] == "pending" for h in game["handlers"]))
        x1 = next(g for g in data["games"] if g["game"] == "X1")
        self.assertEqual("82FB6D", x1["handlers"][15]["entry"])
        x2 = next(g for g in data["games"] if g["game"] == "X2")
        self.assertEqual("04DDB0", x2["handlers"][18]["entry"])

    @unittest.skipUnless(all(p.is_file() for p in ROMS.values()), "Provide all supported trilogy ROMs.")
    def test_supported_roms_and_imported_events_regenerate_the_inventory(self):
        data = json.loads(RECEIPT.read_text())
        for expected in data["games"]:
            game = expected["game"]
            packages = (ROOT / "XSharp.LevelSandbox/Assets/Levels" / game).glob("*.xlevel")
            actual = source.extract(ROMS[game].read_bytes(), packages)
            self.assertEqual(sorted(int(name.split("/")[1]) for name, *_ in event_streams(game)),
                             [row["stage"] for row in actual["levels"]])
            self.assertEqual(expected, actual)

    @unittest.skipUnless(ROMS["X3"].is_file(), "Provide the X3 ROM.")
    def test_shared_stage_cannot_duplicate_an_event_stream_in_the_inventory(self):
        path = ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel"
        with self.assertRaisesRegex(ValueError, "Duplicate.*X3/11"):
            source.extract(ROMS["X3"].read_bytes(), [path, path])


if __name__ == "__main__":
    unittest.main()
