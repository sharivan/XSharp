import hashlib
import io
import json
import os
from pathlib import Path
import tempfile
import unittest
from unittest import mock
import zipfile
import regenerate_levels as tool


# Independent snapshots of the three LoROM dispatch tables.
MUSIC_TABLES = {
    "X1": (0x308B0, bytes.fromhex("11 13 12 14 15 19 18 16 17 1A 1B 1C 1D")),
    "X2": (0x3083A, bytes.fromhex("19 12 14 15 16 13 1F 17 18 29 29 22 2C")),
    "X3": (0x3090B, bytes.fromhex("12 13 14 15 16 2B 18 1F 19 2C 17 17 29 1B 17")),
}


class RegenerationTests(unittest.TestCase):
    def test_titled_outputs_match_catalog_and_retain_unselected_paths(self):
        labels = json.loads(tool.CONFIG.read_text(encoding="utf-8"))["stageNames"]
        expected = {
            "X1/08": "X1/08_Snow_Mountain_Stage_(Chill_Penguin).xlevel",
            "X2/12": "X2/12_X-Hunter_Stage_4_-_Boss_Rush.xlevel",
            "X3/11": "X3/11_Doppler_Stage_2_-_Vile_destroyed_(Volt_Kurageil).xlevel",
            "X3/12": "X3/12_Doppler_Stage_3_(Dr._Doppler).xlevel",
        }
        catalog = {"schema": 1, "levels": [{"id": name, "asset": name + ".xlevel"} for name in labels]}
        refreshed = tool.refresh_catalog(catalog, dict.fromkeys(expected, "new"), labels)
        for entry in refreshed["levels"]:
            self.assertEqual(expected.get(entry["id"], entry["id"] + ".xlevel"), entry["asset"])
        self.assertEqual("X1/08.xlevel", next(row["asset"] for row in catalog["levels"] if row["id"] == "X1/08"))

    def test_stage_file_stems_are_unique_and_reject_unsafe_labels(self):
        labels = json.loads(tool.CONFIG.read_text(encoding="utf-8"))["stageNames"]
        paths = set()
        for identity in labels:
            game, stage = identity.split("/")
            stem = tool.stage_file_stem(identity, labels)
            self.assertTrue(stem.startswith(stage + "_"))
            self.assertNotIn(" ", stem)
            self.assertEqual(identity != "X2/12", stem.endswith(")"))
            paths.add(f"{game}/{stem}".casefold())
        self.assertEqual(40, len(paths))
        for title in ("", "A:B", "A/../B", "A\\B", "A\nB"):
            with self.subTest(title=title), self.assertRaises(ValueError):
                tool.stage_file_stem("X1/01", {"X1/01": {"title": title}})
        with self.assertRaises(ValueError):
            tool.stage_file_stem("X1/01", {"X1/01": {"title": "Stage", "boss": "Bad?Boss"}})

    def test_doppler_ii_uses_the_right_encounter_and_final_door_after_regeneration(self):
        root = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3"
        for stage, event_id, door_x in [(11, 0x4A, 4344), (14, 0x63, 4856)]:
            with self.subTest(stage=stage), zipfile.ZipFile(root / "11.xlevel") as archive:
                entries = {name: archive.read(name) for name in archive.namelist()}
                tool.validate_identity(entries, "X3", 11)
                source = json.loads(entries["events/vile-alive.json"])
                entities = source["entities"] if stage == 14 else json.loads(entries["entities/entities.json"])

                def validate():
                    entries["events/vile-alive.json" if stage == 14 else "entities/entities.json"] = json.dumps(
                        source if stage == 14 else entities)
                    tool.validate_identity(entries, "X3", 11)

                door = next(e["Properties"] for e in entities if e["ClassName"] == "boss_door"
                            and int(e["Properties"]["origin"]["x"]) == door_x)
                door["secondDoor"] = False
                with self.assertRaisesRegex(ValueError, "Doppler II"):
                    validate()
                door["secondDoor"] = True
                event = next(e["Properties"] for e in entities if e["ClassName"] == "original_object"
                             and e["Properties"]["id"] == event_id)
                event["id"] = 0x49  # Vile's separate fortress encounter
                with self.assertRaisesRegex(ValueError, "Doppler II"):
                    validate()

    def test_x2_rabbit_markers_and_pilots_match_all_thirteen_exported_stages(self):
        root = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X2"
        placements = []
        for stage in range(13):
            with self.subTest(stage=stage), zipfile.ZipFile(root / f"{stage:02}.xlevel") as archive:
                events = json.loads(archive.read("events/native.json"))
                entities = json.loads(archive.read("entities/entities.json"))
                tool.validate_x2_ride_armor(events, entities)
                placements.extend((stage, e["index"], e["subtype"], e["x"], e["y"])
                                  for e in events if e["type"] == 3 and e["id"] == 0x2F)
        self.assertEqual([
            (6, 11, 1, 1088, 872), (8, 13, 0, 592, 1871), (8, 24, 1, 800, 1696),
            (8, 25, 128, 800, 1888), (8, 31, 128, 1104, 1920), (8, 43, 128, 1296, 1920)
        ], placements)

    def test_x2_rabbit_regeneration_uses_named_actors_and_keeps_the_approach_marker(self):
        native = [dict(type=3, id=0x2F, subtype=subtype, x=800, y=y)
                  for subtype, y in [(0, 1600), (1, 1696), (128, 1888)]]
        entities = [
            dict(ClassName="enemy_rideroid_g", Properties=dict(origin=dict(x="800", y="1600"), StartsMounted=False)),
            dict(ClassName="vehicle_rabbit_ride_armor", Properties=dict(origin=dict(x="800", y="1696"), OffsetFromApproach=True)),
            dict(ClassName="enemy_rideroid_g", Properties=dict(origin=dict(x="800", y="1888"), StartsMounted=True)),
        ]
        legacy = [dict(ClassName="original_object", Properties=dict(origin=dict(x=e["x"], y=e["y"]),
                                                                     id=e["id"], subid=e["subtype"])) for e in native]
        tool.validate_x2_ride_armor(native, legacy)
        tool.validate_x2_ride_armor(native, entities, require_named=True)
        for invalid in [legacy, entities[:-1], entities + [entities[1]], entities[::-1]]:
            with self.assertRaisesRegex(ValueError, "X2 Ride Armor"):
                tool.validate_x2_ride_armor(native, invalid, require_named=True)
        for index, changes in [(0, {"StartsMounted": True}), (1, {"OffsetFromApproach": False}),
                               (1, {"origin": {"x": 832, "y": 1680}}), (1, {"subid": 1}),
                               (2, {"StartsMounted": 1})]:
            bad = json.loads(json.dumps(entities))
            bad[index]["Properties"].update(changes)
            with self.assertRaisesRegex(ValueError, "X2 Ride Armor"):
                tool.validate_x2_ride_armor(native, bad, require_named=True)

    def test_x3_ride_armor_stations_keep_camera_events_separate_from_decks(self):
        root = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3"
        placements = []
        for path in sorted(root.glob("*.xlevel")):
            with zipfile.ZipFile(path) as archive:
                events = json.loads(archive.read("events/native.json"))
                entities = json.loads(archive.read("entities/entities.json"))
                if path.stem == "11":
                    route = json.loads(archive.read("events/vile-alive.json"))
                    events.extend(route["events"])
                    entities.extend(route["entities"])
            native = [(e["x"], e["y"]) for e in events if e["type"] == 3 and e["id"] == 0x2F]
            stations = [e["Properties"] for e in entities if e["ClassName"] == "func_ride_armor_station"]
            self.assertEqual(len(native), len(stations), path)
            for anchor, station in zip(native, stations):
                self.assertNotIn("subid", station)
                self.assertEqual(anchor, (int(station["origin"]["x"]), int(station["origin"]["y"])))
                self.assertTrue(station["SpawnOnNear"] and station["SpawnOnCameraColumn"])
                center = station["StationCenter"]
                placements.append((path.stem, int(center["x"]), int(center["y"]), station["SelectorOffsetX"]))
        self.assertEqual([
            ("01", 1712, 432, -88), ("02", 1360, 656, 56), ("03", 4784, 1168, -88),
            ("04", 2992, 624, -88), ("05", 2896, 896, 56), ("06", 352, 896, 56),
            ("08", 3136, 624, 56), ("10", 4016, 400, -88), ("11", 1712, 1392, -88),
            ("11", 1712, 1392, -88)], placements)

    def test_x3_ride_armor_modules_are_authored_at_the_native_item_events(self):
        root = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3"
        placements = []
        for path in sorted(root.glob("*.xlevel")):
            with zipfile.ZipFile(path) as archive:
                events = json.loads(archive.read("events/native.json"))
                entities = json.loads(archive.read("entities/entities.json"))
            native = [(e["subtype"], e["x"], e["y"]) for e in events if e["type"] == 0 and e["id"] == 0x17]
            modules = [e["Properties"] for e in entities if e["ClassName"] == "item_ride_armor_module"]
            self.assertEqual(len(native), len(modules), path)
            for (bit, x, y), module in zip(native, modules):
                self.assertNotIn("subid", module)
                self.assertEqual((x, y), (int(module["origin"]["x"]), int(module["origin"]["y"])))
                self.assertTrue(module["SpawnOnNear"] and module["Respawnable"])
                placements.append((path.stem, bit, module["Model"], x, y))
        self.assertEqual([("03", 8, "Frog", 2624, 2516), ("04", 2, "Kangaroo", 2864, 852),
                          ("06", 4, "Hawk", 976, 1188)], placements)

    def test_x3_module_dispatch_hitbox_pickup_and_pose_scripts(self):
        path = os.environ.get("XSHARP_TEST_ROM_X3")
        if not path:
            self.skipTest("X3 ROM not configured")
        rom = Path(path).read_bytes()[-0x200000:]
        self.assertEqual("B226F7EC59283B05C1E276E2F433893F45027CAC", hashlib.sha1(rom).hexdigest().upper())

        def read(address, length):
            pc = (address >> 16) * 32768 + (address & 32767)
            return rom[pc:pc + length]

        for address, pattern in ((0x00F49B + 2 * 0x17, "1df5"), (0x00F51D, "22f5f001"),
                                 (0x01F101, "a50b2cd71f"), (0x06D8A2, "00000808"),
                                 (0x01F18B, "a937851e"), (0x01F23D, "a50b0cd71f"),
                                 (0x01F268, "a919222b8001a9108526"),
                                 (0x01F273, "c626d004a9048503")):
            self.assertEqual(bytes.fromhex(pattern), read(address, len(pattern) // 2), hex(address))
        scripts = int.from_bytes(read(0x3F8000 + 3 * 0x3E, 3), "little")
        for selector in range(5, 8):
            offset = int.from_bytes(read(scripts + selector * 2, 2), "little")
            code = read(scripts + offset, 20)
            self.assertEqual([2] * 6, list(code[:18:3]))
            self.assertEqual([4 * (selector - 4) + i for i in (1, 0, 2, 3, 2, 0)], list(code[2:18:3]))
            self.assertEqual(0x80, code[16])
            self.assertEqual(-18, int.from_bytes(code[18:], "little", signed=True))

    def test_original_stage_music_tables(self):
        profiles = json.loads(tool.CONFIG.read_text(encoding="utf-8"))["games"]
        for game, (offset, commands) in MUSIC_TABLES.items():
            with self.subTest(game=game):
                path = os.environ.get("XSHARP_TEST_ROM_" + game)
                if not path:
                    self.skipTest("Source image not configured for " + game)
                image = Path(path).read_bytes()
                if len(image) % 32768 == 512:
                    image = image[512:]
                self.assertEqual(hashlib.sha1(image).hexdigest().upper(), profiles[game]["sha1"])
                self.assertEqual(image[offset:offset + profiles[game].get("eventStreams", profiles[game]["stages"])], commands)

    def test_editable_stage_music_matches_packages(self):
        root = tool.ROOT / "XSharp.LevelSandbox/Assets"
        if not (root / "LevelSources").is_dir():
            self.skipTest("Generated editable projects unavailable")
        catalog = json.loads((root / "Levels/catalog.json").read_text(encoding="utf-8"))
        for row in catalog["levels"]:
            with self.subTest(stage=row["id"]):
                project = root / "LevelSources" / row["id"] / f"{row['stage']:02}.xproject"
                if not project.is_file():
                    self.skipTest("Missing editable project " + row["id"])
                metadata = json.loads(project.read_text(encoding="utf-8-sig"))["metadata"]
                with zipfile.ZipFile(root / "Levels" / row["asset"]) as archive:
                    self.assertEqual(metadata["music"], json.loads(archive.read("level.json"))["music"])

    def assert_penguin_ost(self, original, installed):
        # The authored track is a plain ID3v2.4 with one cover. Compare every
        # other byte, including the frame headers, padding and MPEG audio.
        def size(data):
            self.assertEqual(len(data), 4)
            self.assertLess(max(data), 128)
            return sum(value << (7 * i) for i, value in enumerate(reversed(data)))

        self.assertEqual(original[:6], b"ID3\x04\0\0")
        self.assertEqual(installed[:6], original[:6])
        end = 10 + size(original[6:10])
        self.assertLess(end, len(original))
        cursor = 10
        pictures = []
        while cursor < end and original[cursor]:
            following = cursor + 10 + size(original[cursor + 4:cursor + 8])
            self.assertLessEqual(following, end)
            if original[cursor:cursor + 4] == b"APIC":
                pictures.append((cursor, following))
            cursor = following
        self.assertEqual(len(pictures), 1)
        start, stop = pictures[0]
        self.assertEqual(size(installed[6:10]), end - 10 - (stop - start))
        expected = original[10:start] + original[stop:]
        self.assertEqual(hashlib.sha256(installed[10:]).digest(), hashlib.sha256(expected).digest())

    def test_penguin_ost_rejects_lost_text_and_modified_audio(self):
        prefix = b"ID3\x04\0\0\0\0\0"
        text = b"TIT2\0\0\0\x02\0\0\x03X"
        art = b"APIC\0\0\0\x01\0\0!"
        original = prefix + bytes([len(text + art)]) + text + art + b"audio"
        installed = prefix + bytes([len(text)]) + text + b"audio"
        self.assert_penguin_ost(original, installed)
        for bad in (original, installed[:-1], installed.replace(b"X", b"Y"), installed.replace(b"audio", b"Audio")):
            with self.assertRaises(AssertionError):
                self.assert_penguin_ost(original, bad)

    def test_sandbox_distribution_resolves_every_stage_track(self):
        host = os.environ.get("XSHARP_TEST_GRAPHICS_HOST")
        if not host:
            self.skipTest("Set XSHARP_TEST_GRAPHICS_HOST to a built Sandbox")
        assets = Path(host) / "Assets"
        levels = assets / "Levels"
        source = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/catalog.json"
        catalog = json.loads((levels / "catalog.json").read_text(encoding="utf-8"))
        self.assertEqual(catalog, json.loads(source.read_text(encoding="utf-8")))
        banks = {}
        for row in catalog["levels"]:
            with self.subTest(stage=row["id"]):
                package = levels / row["asset"]
                self.assertEqual(hashlib.sha256(package.read_bytes()).hexdigest().upper(), row["sha256"])
                with zipfile.ZipFile(package) as archive:
                    music = json.loads(archive.read("level.json"))["music"]
                if row["id"] == "X1/08":
                    original = tool.ROOT / "XSharp/Assets/Sounds" / music["file"]
                    self.assertTrue(original.stat().st_size)
                    installed = assets / "Sounds" / music["file"]
                    self.assert_penguin_ost(original.read_bytes(), installed.read_bytes())
                    continue
                game = row["game"]
                bank = assets / "Sounds/Native" / game / "Music"
                if game not in banks:
                    banks[game] = json.loads((bank / "manifest.json").read_text(encoding="utf-8-sig"))
                self.assertEqual(banks[game]["romSha1"].upper(), row["sourceSha1"])
                commands = [music["nativeCommand"]]
                if row["id"] == "X2/05":
                    commands.append(0x2B)  # Alternate campaign route also precached by JsonLevelLoader.
                for command in commands:
                    with self.subTest(command=command):
                        tracks = [e for e in banks[game]["entries"] if e["id"] == command]
                        self.assertEqual(len(tracks), 1)
                        track = tracks[0]
                        self.assertTrue(track["file"] and track["loop"])
                        self.assertGreaterEqual(track["loop"]["startFrame"], 0)
                        self.assertLess(track["loop"]["startFrame"], track["loop"]["endFrameExclusive"])
                        self.assertEqual(track["loop"]["endFrameExclusive"], track["audioFrames"])
                        digest = hashlib.sha256((bank / track["file"]).read_bytes()).hexdigest()
                        self.assertEqual(digest, track["sha256"].lower())

    def test_stage_catalog_and_regenerated_music_from_command_tables(self):
        # A fresh checkout contains the packages and dispatch metadata.
        # Rebuild the selection without decoding or installing audio.
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            for game, (_, commands) in MUSIC_TABLES.items():
                bank = root / "XSharp/Assets/Sounds/Native" / game / "Music"
                bank.mkdir(parents=True)
                entries = [{"id": cmd, "file": f"{game.lower()}-music-{cmd:02X}.flac", "loop": True}
                           for cmd in sorted(set(commands))]
                (bank / "manifest.json").write_text(json.dumps({"entries": entries}), encoding="utf-8")
            self.check_stage_catalog_and_music(root)

    def test_installed_stage_catalog_and_regenerated_music(self):
        native = tool.ROOT / "XSharp/Assets/Sounds/Native"
        if not any((native / game / "Music/manifest.json").exists() for game in MUSIC_TABLES):
            self.skipTest("Install the native music manifests to check the local banks")
        self.check_stage_catalog_and_music(tool.ROOT)

    def test_stage_selection_rejects_absent_or_unlooped_music(self):
        offset, commands = MUSIC_TABLES["X2"]
        with tempfile.TemporaryDirectory() as directory, mock.patch.object(tool, "ROOT", Path(directory)):
            bank = tool.ROOT / "XSharp/Assets/Sounds/Native/X2/Music"
            bank.mkdir(parents=True)
            for entry in ({"id": 0, "file": "other.flac", "loop": True},
                          {"id": commands[8], "file": "", "loop": True},
                          {"id": commands[8], "file": "track.flac", "loop": None}):
                with self.subTest(entry=entry):
                    (bank / "manifest.json").write_text(json.dumps({"entries": [entry]}), encoding="utf-8")
                    entries = {"level.json": b"{}"}
                    with self.assertRaisesRegex(ValueError, "Missing stage music for X2/08 command 18"):
                        tool.apply_stage_music(entries, "X2", 8, bytes(offset) + commands)
                    self.assertEqual(entries, {"level.json": b"{}"})

    def check_stage_catalog_and_music(self, audio_root):
        root = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels"
        catalog = json.loads((root / "catalog.json").read_text(encoding="utf-8"))
        names = json.loads(tool.CONFIG.read_text(encoding="utf-8"))["stageNames"]
        self.assertEqual(len(catalog["levels"]), 40)
        self.assertEqual({row["id"] for row in catalog["levels"]}, set(names))
        for row in catalog["levels"]:
            game, stage = row["game"], row["stage"]
            with self.subTest(stage=row["id"]):
                self.assertEqual(row["id"], f"{game}/{stage:02}")
                self.assertTrue(row["title"].strip())
                self.assertEqual(row["title"], names[row["id"]]["title"])
                self.assertEqual(row.get("alternate"), names[row["id"]].get("alternate"))
                if row["id"] == "X2/12":
                    self.assertNotIn("boss", row)
                    self.assertNotIn("boss", names[row["id"]])
                else:
                    self.assertTrue(row["boss"].strip())
                    self.assertEqual(row["boss"], names[row["id"]]["boss"])
                package = root / row["asset"]
                self.assertEqual(hashlib.sha256(package.read_bytes()).hexdigest().upper(), row["sha256"])
                with zipfile.ZipFile(package) as archive:
                    music = json.loads(archive.read("level.json"))["music"]
                offset, commands = MUSIC_TABLES[game]
                if row["id"] == "X1/08":
                    self.assertEqual(music, {"name": "Chill Penguin", "file": "OST/X1/12 - Chill Penguin.mp3",
                                             "stopTime": 83, "loopTime": 50.152})
                    entries = {"level.json": json.dumps({"music": music}).encode()}
                else:
                    self.assertEqual(music["nativeCommand"], commands[stage])
                    self.assertEqual(music["file"], f"Native/{game}/Music/{game.lower()}-music-{commands[stage]:02X}.flac")
                    entries = {"level.json": b"{}"}
                with mock.patch.object(tool, "ROOT", audio_root):
                    tool.apply_stage_music(entries, game, stage, bytes(offset) + commands)
                self.assertEqual(json.loads(entries["level.json"])["music"], music)

    def test_stage_without_principal_boss_clears_stale_catalog_boss(self):
        catalog = {"schema": 1, "levels": [{"id": "X2/12", "boss": "Maverick Rematches"}]}
        labels = {"X2/12": {"title": "X-Hunter Stage 4 - Boss Rush"}}
        result = tool.refresh_catalog(catalog, {"X2/12": "hash"}, labels)
        self.assertNotIn("boss", result["levels"][0])

    def test_regenerate_stage_labels_for_selected_rows_only(self):
        catalog = {"schema": 1, "levels": [{"id": "X1/08"}, {"id": "X2/08"}]}
        labels = {"X1/08": {"title": "Snow Mountain Stage", "boss": "Chill Penguin"}}
        result = tool.refresh_catalog(catalog, {"X1/08": "hash"}, labels)
        self.assertEqual(result["levels"][0], {"id": "X1/08", "sha256": "hash", **labels["X1/08"]})
        self.assertEqual(result["levels"][1], {"id": "X2/08"})

    @staticmethod
    def add_variants(entries, game, stage):
        if (game, stage) in tool.FOREGROUND_VARIANTS:
            with zipfile.ZipFile(tool.ROOT / f"XSharp.LevelSandbox/Assets/Levels/{game}/{stage:02}.xlevel") as archive:
                entries["layouts/variants.json"] = archive.read("layouts/variants.json")

    def test_x1_camera_placement_uses_the_record_marker_and_requires_the_offset(self):
        native = [{"type": 2, "id": 0, "x": 4704, "y": 144}]
        properties = {"boundingBox": {"origin": {"x": 4600, "y": 128}}}
        entities = [{"ClassName": "trigger_camera_lock", "Properties": properties}]
        with self.assertRaisesRegex(ValueError, "X1/10.*CameraEntryOffset"):
            tool.validate_marker_order(native, entities, "X1", 10)
        properties["CameraEntryOffset"] = {"x": 104, "y": 16}
        tool.validate_marker_order(native, entities, "X1", 10)
        properties["CameraEntryOffset"]["x"] += 1
        with self.assertRaisesRegex(ValueError, "X1/10.*marker order"):
            tool.validate_marker_order(native, entities, "X1", 10)

    def test_unresolved_map_words_survive_editable_compilation_without_narrowing(self):
        path = "layouts/unresolved-map-words.json"
        source = {"entities/entities.json": b"[]", path: b'[{"word":1278,"x":1760,"y":2032}]'}
        for replacement in (None, b'[{"word":254,"x":1760,"y":2032}]', source[path]):
            with self.subTest(replacement=replacement), io.BytesIO() as buffer:
                with zipfile.ZipFile(buffer, "w") as archive:
                    archive.writestr("entities/entities.json", b"[]")
                    if replacement is not None:
                        archive.writestr(path, replacement)
                with zipfile.ZipFile(buffer) as compiled:
                    if replacement == source[path]:
                        tool.validate_editable_roundtrip(source, compiled, "X2/09")
                    else:
                        with self.assertRaisesRegex(ValueError, "unresolved-map-words"):
                            tool.validate_editable_roundtrip(source, compiled, "X2/09")

    def test_foreground_variants_must_survive_conversion(self):
        root = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels"
        for game, stage in tool.FOREGROUND_VARIANTS:
            with zipfile.ZipFile(root / game / f"{stage:02}.xlevel") as archive:
                entries = {name: archive.read(name) for name in archive.namelist()}
            tool.validate_identity(entries, game, stage)
            path = "layouts/variants.json"
            variants = json.loads(entries.pop(path))
            with self.assertRaisesRegex(ValueError, "foreground variant"):
                tool.validate_identity(entries, game, stage)
            if "original" in variants[0]:
                variants[0]["original"]["grid"][0] += 1
            else:
                variants[0]["changes"][0]["to"] += 1
            entries[path] = json.dumps(variants).encode()
            with self.assertRaisesRegex(ValueError, "foreground variant"):
                tool.validate_identity(entries, game, stage)

    def test_axemax_requires_native_column_policy_and_semantic_class(self):
        entries={"level.json":b'{"game":"X1","stageId":8,"id":"X1/08"}',"events/native.json":b'[{"type":3,"id":11,"subtype":0,"x":469,"y":1160}]',"entities/entities.json":b'[]'}
        with self.assertRaisesRegex(ValueError,"Axe Max"):tool.validate_identity(entries,"X1",8)
        props={"origin":{"x":"469","y":"1160"},"SpawnOnNear":True,"SpawnOnCameraColumn":True,"Respawnable":True}
        def write():entries["entities/entities.json"]=json.dumps([{"ClassName":"enemy_axe_max","Properties":props}]).encode()
        write();tool.validate_identity(entries,"X1",8)
        props['SpawnOnCameraColumn']=False;write()
        with self.assertRaisesRegex(ValueError,"Axe Max"):tool.validate_identity(entries,"X1",8)
        props['SpawnOnCameraColumn']=True;props['subid']=0;write()
        with self.assertRaisesRegex(ValueError,"native fields"):tool.validate_identity(entries,"X1",8)

    def test_raybit_requires_semantic_column_activation_and_native_reentry(self):
        entries={"level.json":b'{"game":"X1","stageId":8,"id":"X1/08"}',
                 "events/native.json":b'[{"type":3,"id":81,"subtype":0,"x":347,"y":1173}]',
                 "entities/entities.json":b'[]'}
        with self.assertRaisesRegex(ValueError,"Ray Bit"):
            tool.validate_identity(entries,"X1",8)
        props={"origin":{"x":"347","y":"1173"},"SpawnOnNear":True,"SpawnOnCameraColumn":True,"Respawnable":True}
        def write():entries["entities/entities.json"]=json.dumps([{"ClassName":"enemy_raybit","Properties":props}]).encode()
        write();tool.validate_identity(entries,"X1",8)
        for name in ("SpawnOnNear","SpawnOnCameraColumn","Respawnable"):
            props[name]=False;write()
            with self.assertRaisesRegex(ValueError,"Ray Bit"):tool.validate_identity(entries,"X1",8)
            props[name]=True
        props["subid"]=0;write()
        with self.assertRaisesRegex(ValueError,"native fields"):tool.validate_identity(entries,"X1",8)

    def test_dynamic_splitters_keep_both_directions_axis_property_and_multiplicity(self):
        for selector in range(0x15, 0x1B):
            native = dict(type=2, id=selector, subtype=0xA3, x=48, y=96)
            props = dict(origin=dict(x="48", y="96"), prop=["objectTile", "backgroundTile", "palette"][selector % 3],
                         orientation="vertical" if selector < 0x18 else "horizontal", forward=3, backward=10)
            entries = {"level.json": b'{"game":"X3","stageId":1,"id":"X3/01"}',
                       "events/native.json": json.dumps([native, native]).encode()}
            def validate(properties):
                entries["entities/entities.json"] = json.dumps([
                    dict(ClassName="trigger_change_dynamic_property", Properties=p) for p in properties]).encode()
                tool.validate_identity(entries, "X3", 1)
            validate([props, props])
            for bad in ([], [dict(props, backward=3, forward=10)], [dict(props, orientation="invalid")],
                        [dict(props, prop="invalid")], [dict(props, origin=dict(x=49, y=96))]):
                with self.assertRaisesRegex(ValueError, "Dynamic splitter"):
                    validate([props] + bad)

    def test_gator_sunset_requires_correct_phase_and_initial_wait(self):
        props = dict(origin=dict(x=3712, y=1392), Program="animations/gator-sunset.json", StartFrame=4, InitialDelay=4800)
        entities = [dict(ClassName="env_palette_animation", Properties=props),
                    dict(ClassName="env_shake", Properties={}), dict(ClassName="env_background_scroll", Properties={})]
        entries = {"level.json": b'{"game":"X2","stageId":8,"id":"X2/08"}',
                   "events/native.json": b'[{"type":2,"id":18,"subtype":8,"x":3712,"y":1392}]',
                   props["Program"]: b'{}'}
        def validate():
            entries["entities/entities.json"] = json.dumps(entities).encode()
            tool.validate_identity(entries, "X2", 8)
        validate()
        for field in ("StartFrame", "InitialDelay"):
            props[field] -= 1
            with self.assertRaisesRegex(ValueError, "Gator sunset"):
                validate()
            props[field] += 1

    @staticmethod
    def required_camera_markers(game, stage):
        # Keep required entrances intact while varying a single unrelated event.
        ids = {("X1", 5): (3,), ("X1", 6): (13,), ("X1", 7): (30,), ("X2", 2): (12,), ("X2", 7): (14, 15)}
        if (game, stage) not in ids:
            return [], []
        package = tool.stage_events(tool.ROOT / f"XSharp.LevelSandbox/Assets/Levels/{game}/{stage:02}.xlevel")
        events = [e for e in json.loads(package["events/native.json"])
                  if e["type"] == 2 and e["id"] in ids[game, stage]]
        entities = [e for e in json.loads(package["entities/entities.json"])
                    if e["ClassName"] in ("env_background_follow", "env_background_transition", "logic_slide_cannon_spawner")]
        return events, entities

    def test_stage07_palette_is_required_in_addition_to_small33_programs(self):
        events, entities = self.required_camera_markers("X2", 7)
        events.append(dict(type=1, id=50, subtype=0, x=2432, y=4992))
        entries = {"level.json": b'{"game":"X2","stageId":7,"id":"X2/07"}',
                   "events/native.json": json.dumps(events).encode(),
                   "entities/entities.json": json.dumps(entities).encode()}
        with self.assertRaisesRegex(ValueError, "Palette animation placements"):
            tool.validate_identity(entries, "X2", 7)
        entities.append(dict(ClassName="env_palette_animation",
                             Properties=dict(origin=dict(x=2432, y=4992), Program="animations/palette-21.json")))
        entries["entities/entities.json"] = json.dumps(entities).encode()
        with self.assertRaisesRegex(ValueError, r"Missing extracted palette animation program: animations/palette-21\.json"):
            tool.validate_identity(entries, "X2", 7)
        entries["animations/palette-21.json"] = b'{}'
        tool.validate_identity(entries, "X2", 7)

    def test_x3_palette_gates_at_selector_boundaries(self):
        with zipfile.ZipFile(tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/02.xlevel") as package:
            variants = package.read("layouts/variants.json")
        for selector in [0x10, 0x11, 0x1F, 0x20, 0x57, 0x58]:
            path = f"animations/palette-{selector:02X}.json"
            props = dict(origin=dict(x=16, y=32), Program=path, StartEnabled=True)
            if selector == 0x10:
                props["ExcludedWeapon"] = "triad_thunder"
            if selector in (0x11, 0x1F, 0x58):
                props["RequiredWeapon"] = "triad_thunder"
            entries = {"level.json": b'{"game":"X3","stageId":2,"id":"X3/02"}',
                       "layouts/variants.json": variants,
                       "events/native.json": json.dumps([dict(type=1, id=51, subtype=selector, x=16, y=32)]).encode(),
                       path: b"{}"}
            def validate():
                entries["entities/entities.json"] = json.dumps(
                    [dict(ClassName="env_palette_animation", Properties=props)]).encode()
                tool.validate_identity(entries, "X3", 2)
            validate()
            props["RequiredWeapon"] = "unrelated"
            with self.assertRaisesRegex(ValueError, "Triad Thunder"):
                validate()

    def test_x1_progress_palette_requires_both_the_weapon_and_the_resource(self):
        for stage, selector, alternate, weapon in [(4, 4, 14, "shotgun_ice"), (6, 12, 26, "storm_tornado")]:
            path = f"animations/palette-{selector:02X}.json"
            variant = f"animations/palette-{alternate:02X}.json"
            props = dict(origin=dict(x=16, y=32), Program=path, GateByCamera=False, HorizontalOnly=True,
                         AlternateProgram=variant, AlternateWeapon=weapon)
            events, entities = self.required_camera_markers("X1", stage)
            events.append(dict(type=1, id=51, subtype=selector, x=16, y=32))
            entries = {"level.json": json.dumps(dict(game="X1", stageId=stage, id=f"X1/{stage:02}")).encode(),
                       "events/native.json": json.dumps(events).encode(),
                       path: b"{}"}
            self.add_variants(entries, "X1", stage)
            def validate():
                entries["entities/entities.json"] = json.dumps(
                    entities + [dict(ClassName="env_palette_animation", Properties=props)]).encode()
                tool.validate_identity(entries, "X1", stage)
            with self.assertRaisesRegex(ValueError, "progress palette"):
                validate()
            entries[variant] = b"{}"
            validate()
            props["AlternateWeapon"] = "unrelated"
            with self.assertRaisesRegex(ValueError, "progress palette"):
                validate()

    def test_x1_palette_uses_player_x_even_at_a_camera_lock(self):
        entries = {"level.json": b'{"game":"X1","stageId":3,"id":"X1/03"}',
                   "events/native.json": b'[{"type":1,"id":51,"subtype":3,"x":4096,"y":2464}]',
                   "animations/palette-03.json": b'{}'}
        for camera, horizontal in [(True, True), (False, False), (False, True)]:
            props = dict(origin=dict(x=4096, y=2464), Program="animations/palette-03.json",
                         GateByCamera=camera, HorizontalOnly=horizontal)
            entries["entities/entities.json"] = json.dumps(
                [dict(ClassName="env_palette_animation", Properties=props)]).encode()
            if camera or not horizontal:
                with self.assertRaisesRegex(ValueError, "player X"):
                    tool.validate_identity(entries, "X1", 3)
            else:
                tool.validate_identity(entries, "X1", 3)

    def test_palette_programs_and_placements_are_mandatory_and_semantic(self):
        entries={"level.json":b'{"game":"X2","stageId":0,"id":"X2/00"}',
                 "events/native.json":b'[{"type":1,"id":51,"subtype":34,"x":128,"y":512}]',
                 "entities/entities.json":b'[]'}
        with self.assertRaisesRegex(ValueError,"Palette animation placements"):
            tool.validate_identity(entries,"X2",0)
        entries["entities/entities.json"]=b'[{"ClassName":"env_palette_animation","Properties":{"origin":{"x":128,"y":512},"Program":"animations/palette-22.json"}}]'
        with self.assertRaisesRegex(ValueError,"Missing extracted palette"):
            tool.validate_identity(entries,"X2",0)
        entries["animations/palette-22.json"]=b'{}'
        tool.validate_identity(entries,"X2",0)

    def test_sea_attacker_emitters_must_match_native_positions_and_named_meanings(self):
        entries={"level.json":b'{"game":"X1","stageId":1,"id":"X1/01"}',
                 "events/native.json":b'[{"type":2,"id":15,"subtype":1,"x":1775,"y":677}]'}
        props={"origin":{"x":"1775","y":"677"},"ExtendedRise":True}
        def write():entries["entities/entities.json"]=json.dumps([{"ClassName":"logic_sea_attacker_spawner","Properties":props}]).encode()
        write();tool.validate_identity(entries,"X1",1)
        props["ExtendedRise"]=False;write()
        with self.assertRaisesRegex(ValueError,"Sea Attacker"):tool.validate_identity(entries,"X1",1)
        props["ExtendedRise"]=True;props["subid"]=1;write()
        with self.assertRaisesRegex(ValueError,"native fields"):tool.validate_identity(entries,"X1",1)
        entries["entities/entities.json"]=b'[]'
        with self.assertRaisesRegex(ValueError,"Sea Attacker"):tool.validate_identity(entries,"X1",1)

    def test_x2_breakable_hook_is_idempotent_and_preserves_unreviewed_actors(self):
        catalog=json.loads((tool.ROOT/"tools/levels/x2-breakables.json").read_text())
        entries={"level.json":json.dumps({"game":"X2","stageId":3,"id":"X2/03","sourceSha1":catalog["sourceSha1"]}).encode(),
                 "entities/entities.json":json.dumps([
                     {"ClassName":"original_object","Properties":{"origin":{"x":"696","y":"376"},"id":100,"subid":36}},
                     {"ClassName":"original_object","Properties":{"origin":{"x":"900","y":"376"},"id":101,"subid":0}}]).encode()}
        config={"hooks":{"X2/*":["x2_breakables.py"]}}
        tool.apply_hooks(entries,"X2/03",config);expected=dict(entries)
        tool.apply_hooks(entries,"X2/03",config);self.assertEqual(expected,entries)
        rows=json.loads(entries["entities/entities.json"])
        self.assertEqual("func_breakable",rows[0]["ClassName"])
        self.assertNotIn("subid",rows[0]["Properties"])
        self.assertEqual("Reflect",rows[0]["Properties"]["RejectedWeapons"])
        self.assertEqual("original_object",rows[1]["ClassName"])

    def test_large_breakable_hook_uses_material_specific_recipe_after_direct_export(self):
        catalog=json.loads((tool.ROOT/"tools/levels/x2-breakables.json").read_text())
        entries={"level.json":json.dumps({"game":"X2","stageId":7,"sourceSha1":catalog["sourceSha1"]}).encode(),
                 "events/native.json":b'[{"type":3,"id":102,"subtype":30,"x":6959,"y":4831}]',
                 "entities/entities.json":b'[{"ClassName":"func_breakable","Properties":{"origin":{"x":6959,"y":4831}}}]'}
        config={"hooks":{"X2/*":["x2_breakables.py"]}}
        tool.apply_hooks(entries,"X2/07",config);expected=dict(entries)
        tool.apply_hooks(entries,"X2/07",config);self.assertEqual(expected,entries)
        props=json.loads(entries["entities/entities.json"])[0]["Properties"]
        self.assertEqual("0,0,14;0,16,14;16,0,14;16,16,14",props["MapReplacements"])
        self.assertEqual(-17,props["Bounds"]["mins"]["x"])

    def entries(self):
        return {"level.json": json.dumps({"game": "X1", "stageId": 8, "id": "X1/08"}).encode(),
                "entities/entities.json": b'[{"ClassName":"enemy_gunvolt","Properties":{"KillOnOffscreen":true,"SpawnOnlyOnDirection":"RIGHT, BOTH_VERTICAL"}}]'}

    def test_catalog_refresh_changes_only_selected_hashes(self):
        source = {"schema": 1, "levels": [{"id": "X2/01", "sha256": "old", "asset": "01.xlevel"},
                                           {"id": "X1/08", "sha256": "preserve"}]}
        updated = tool.refresh_catalog(source, {"X2/01": "new"})
        self.assertEqual("new", updated["levels"][0]["sha256"])
        self.assertEqual(source["levels"][1], updated["levels"][1])
        self.assertEqual("old", source["levels"][0]["sha256"])
        self.assertEqual(updated, tool.refresh_catalog(updated, {"X2/01": "new"}))

    def test_catalog_refresh_rejects_missing_level(self):
        with self.assertRaises(ValueError):
            tool.refresh_catalog({"schema": 1, "levels": []}, {"X2/01": "new"})

    def test_wrong_identity_is_rejected(self):
        with self.assertRaises(ValueError):
            tool.validate_identity(self.entries(), "X2", 8)

    def test_chameleon_capsule_hook_is_idempotent_and_uses_retained_stage_binding(self):
        entries = {"level.json": b'{"game":"X1","stageId":2,"id":"X1/02"}',
                   "entities/entities.json": b'[]', "events/native.json": b'[]'}
        config = json.loads(tool.CONFIG.read_text())
        self.add_variants(entries, "X1", 2)
        tool.apply_hooks(entries, "X1/02", config); expected = dict(entries)
        tool.apply_hooks(entries, "X1/02", config)
        self.assertEqual(expected, entries)
        tool.validate_identity(entries, "X1", 2)
        entity, = json.loads(entries["entities/entities.json"])
        self.assertEqual("Body", entity["Properties"]["Part"])

    def test_ordinary_x1_capsules_keep_source_bindings_and_reject_stale_or_packed_properties(self):
        receipt = json.loads((tool.ROOT / "docs/parity/x1-capsule-world-source.json").read_text())
        for source in receipt["stages"]:
            stage = source["stage"]
            events, entities = self.required_camera_markers("X1", stage)
            events.append(dict(type=3, id=77))
            entries = {"level.json": json.dumps({"game": "X1", "stageId": stage, "id": f"X1/{stage:02}"}).encode(),
                       "events/native.json": json.dumps(events).encode()}
            properties = {"Sequence": source["part"], "origin": {"x": source["x"], "y": source["y"]},
                          "CameraTarget": {"x": source["cameraX"], "y": source["cameraY"]} if source["cameraX"] else None}
            def write():
                entries["entities/entities.json"] = json.dumps(entities + [{"ClassName": "func_capsule_x1", "Properties": properties}]).encode()
            self.add_variants(entries, "X1", stage)
            write(); tool.validate_identity(entries, "X1", stage)
            properties["origin"]["x"] += 1; write()
            with self.assertRaises(ValueError): tool.validate_identity(entries, "X1", stage)
            properties["origin"]["x"] -= 1
            properties["subid"] = 0; write()
            with self.assertRaises(ValueError): tool.validate_identity(entries, "X1", stage)
            entries["entities/entities.json"] = json.dumps(entities).encode()
            with self.assertRaises(ValueError): tool.validate_identity(entries, "X1", stage)

    def test_x2_capsules_keep_reward_camera_and_rising_minimum(self):
        receipt = json.loads((tool.ROOT / "docs/parity/x2-capsule-world-source.json").read_text())
        for source in receipt["stages"]:
            stage = source["stage"]
            events, entities = self.required_camera_markers("X2", stage)
            events.append(dict(type=3, id=77, subtype=0, x=0, y=0))
            entries = {"level.json": json.dumps({"game": "X2", "stageId": stage, "id": f"X2/{stage:02}"}).encode(),
                       "events/native.json": json.dumps(events).encode()}
            properties = {"Game": "X2", "Part": source["part"],
                          "origin": {"x": source["x"], "y": source["y"]},
                          "CameraTarget": {"x": source["cameraX"], "y": source["cameraY"]},
                          "InitialCameraMinimumX": source["initialCameraMinimumX"]}
            def write():
                entries["entities/entities.json"] = json.dumps(entities + [{"ClassName": "func_capsule", "Properties": properties}]).encode()
            write(); tool.validate_identity(entries, "X2", stage)
            properties["InitialCameraMinimumX"] = 0; write()
            with self.assertRaises(ValueError): tool.validate_identity(entries, "X2", stage)
            properties["InitialCameraMinimumX"] = source["initialCameraMinimumX"]
            properties["subid"] = 0; write()
            with self.assertRaises(ValueError): tool.validate_identity(entries, "X2", stage)
            entries["entities/entities.json"] = json.dumps(entities).encode()
            with self.assertRaises(ValueError): tool.validate_identity(entries, "X2", stage)

    def test_semantic_placements_are_accepted(self):
        tool.validate_identity(self.entries(), "X1", 8)

    def test_configured_penguin_capsule_requires_the_strict_player_gate(self):
        source = next(s for s in json.loads((tool.ROOT / "docs/parity/x1-capsule-world-source.json").read_text())["stages"] if s["stage"] == 8)
        properties = {"Game": "X1", "Part": "Legs", "RequireStrictX1Dash": True,
                      "origin": {"x": source["x"], "y": source["y"]},
                      "CameraTarget": {"x": source["cameraX"], "y": source["cameraY"]}}
        entries = {"level.json": b'{"game":"X1","stageId":8,"id":"X1/08"}',
                   "events/native.json": b'[{"type":3,"id":77}]'}
        def write():
            entries["entities/entities.json"] = json.dumps([{"ClassName": "func_capsule", "Properties": properties}]).encode()
        write(); tool.validate_identity(entries, "X1", 8)
        del properties["RequireStrictX1Dash"]; write()
        with self.assertRaisesRegex(ValueError, "strict-player"):
            tool.validate_identity(entries, "X1", 8)

    def test_packed_native_fields_are_rejected_for_reviewed_actors(self):
        for key in ("id", "subid", "Subtype"):
            entries = self.entries()
            entries["entities/entities.json"] = json.dumps([{"ClassName": "enemy_aclanda", "Properties": {key: 64}}]).encode()
            with self.assertRaises(ValueError):
                tool.validate_identity(entries, "X1", 8)

    def test_semantic_placement_must_match_native_origin_and_flag(self):
        entries = self.entries()
        entries["events/native.json"] = b'[{"type":3,"id":41,"subtype":128,"x":100,"y":200}]'
        entries["entities/entities.json"] = b'[{"ClassName":"enemy_gunvolt","Properties":{"KillOnOffscreen":false,"SpawnOnlyOnDirection":"BOTH","origin":{"x":"100","y":"200"}}}]'
        tool.validate_identity(entries, "X1", 8)
        entries["entities/entities.json"] = entries["entities/entities.json"].replace(b'false', b'true')
        with self.assertRaises(ValueError):
            tool.validate_identity(entries, "X1", 8)

    def test_approach_gate_must_match_the_native_flag(self):
        entries = self.entries()
        entries["events/native.json"] = b'[{"type":3,"id":41,"subtype":0,"x":100,"y":200}]'
        entries["entities/entities.json"] = b'[{"ClassName":"enemy_gunvolt","Properties":{"KillOnOffscreen":true,"SpawnOnlyOnDirection":"BOTH","origin":{"x":"100","y":"200"}}}]'
        with self.assertRaisesRegex(ValueError, "approach gate"):
            tool.validate_identity(entries, "X1", 8)

    def test_x3_capsules_require_semantic_reward_position_and_camera(self):
        entries = {"level.json": b'{"game":"X3","stageId":1,"id":"X3/01"}',
                   "events/native.json": b'[{"type":3,"id":77,"subtype":0,"x":2496,"y":626}]'}
        props = {"Sequence": "HelmetChip", "origin": {"x": 2496, "y": 626}, "CameraTarget": {"x": 2304, "y": 512}}
        def write():
            entries["entities/entities.json"] = json.dumps([{"ClassName": "func_capsule_x3", "Properties": props}]).encode()
        write(); tool.validate_identity(entries, "X3", 1)
        for key, replacement in [("Sequence", "Legs"), ("origin", {"x": 1, "y": 2}), ("CameraTarget", None)]:
            previous = props[key]; props[key] = replacement; write()
            with self.assertRaises(ValueError): tool.validate_identity(entries, "X3", 1)
            props[key] = previous
        props["subid"] = 0; write()
        with self.assertRaises(ValueError): tool.validate_identity(entries, "X3", 1)
        entries["entities/entities.json"] = b'[]'
        with self.assertRaises(ValueError): tool.validate_identity(entries, "X3", 1)

    def test_penguin_hook_loads_authored_source_without_existing_package_and_is_idempotent(self):
        entries = self.entries()
        config = json.loads(tool.CONFIG.read_text())
        tool.apply_hooks(entries, "X1/08", config)
        expected = dict(entries)
        tool.apply_hooks(entries, "X1/08", config)
        self.assertEqual(expected, entries)
        self.assertEqual((tool.ROOT / "Examples/ChillPenguin/ChillPenguin.assets/scripts/Penguin.lua").read_bytes(), entries["scripts/Penguin.lua"])
        scripts = [e for e in json.loads(entries["entities/entities.json"]) if e["ClassName"] == "logic_script"]
        self.assertEqual(1, len(scripts))
        self.assertEqual("$penguin.level", scripts[0]["Properties"]["targetname"])
        self.assertEqual("Chill Penguin", json.loads(entries["level.json"])["music"]["name"])

    def test_hyper_chip_has_its_own_regenerable_semantic_sequence(self):
        entries = {"level.json": json.dumps({"game": "X3", "stageId": 10, "id": "X3/10"}).encode(),
                   "events/native.json": b'[{"type":3,"id":77}]'}
        properties = {"Sequence": "HyperChip", "origin": {"x": 3632, "y": 1682}, "CameraTarget": {"x": 3584, "y": 1536}}
        def write():
            entries["entities/entities.json"] = json.dumps([{"ClassName": "func_capsule_x3", "Properties": properties}]).encode()
        self.add_variants(entries, "X3", 10)
        write(); tool.validate_identity(entries, "X3", 10)
        properties["Sequence"] = "ArmsChip"; write()
        with self.assertRaises(ValueError): tool.validate_identity(entries, "X3", 10)

    def test_unconfigured_level_has_no_script_injection(self):
        entries = self.entries()
        expected = dict(entries)
        tool.apply_hooks(entries, "X2/02", json.loads(tool.CONFIG.read_text()))
        self.assertEqual(expected, entries)

    def test_hook_path_must_stay_in_versioned_directory(self):
        with self.assertRaises(ValueError):
            tool.apply_hooks(self.entries(), "X1/08", {"hooks": {"X1/08": ["../../outside.py"]}})

    def test_package_and_nested_snapshot_dates_and_order_are_reproducible(self):
        def nested(year):
            buffer = io.BytesIO()
            with zipfile.ZipFile(buffer, "w") as archive:
                archive.writestr(zipfile.ZipInfo("tiles.json", (year, 1, 1, 0, 0, 0)), b"[]")
            return buffer.getvalue()
        a, b = io.BytesIO(), io.BytesIO()
        tool.write_package(a, {"b": b"2", "snapshot.xlevel": nested(2025), "a": b"1"})
        tool.write_package(b, {"a": b"1", "snapshot.xlevel": nested(2026), "b": b"2"})
        self.assertEqual(a.getvalue(), b.getvalue())

    def test_build_and_import_use_the_selected_configuration(self):
        for config, args in [("Debug", []), ("Release", ["--configuration", "Release"])]:
            with self.subTest(config=config), tempfile.TemporaryDirectory() as temporary:
                root = Path(temporary)
                (root / "rom").write_bytes(b"test")
                settings = root / "config.json"
                settings.write_text(json.dumps({"games": {"X1": {"rom": "rom", "stages": 1,
                    "sha1": hashlib.sha1(b"test").hexdigest().upper()}}}))
                path = root / "ROMExporter" / "bin" / config / "net9.0" / "ROMExporter.dll"
                path.parent.mkdir(parents=True)
                path.touch()
                for skip in (False, True):
                    command = ["regenerate", "--rom-root", str(root), "--output", str(root / "out"), *args]
                    if skip:
                        command.append("--no-build")
                    calls = []

                    def run(arguments):
                        calls.append(arguments)
                        if "--rom" in arguments:
                            raise RuntimeError("end of command check")

                    with mock.patch.object(tool, "CONFIG", settings), mock.patch.object(tool, "ROOT", root), \
                            mock.patch.object(tool, "run", side_effect=run), mock.patch("sys.argv", command):
                        with self.assertRaisesRegex(RuntimeError, "end of command check"):
                            tool.main()
                    self.assertEqual(len(calls), 1 if skip else 2)
                    if not skip:
                        self.assertEqual(calls[0][:2], ["dotnet", "build"])
                        self.assertEqual(calls[0][calls[0].index("--configuration") + 1], config)
                    self.assertEqual(calls[-1][:2], ["dotnet", str(path)])

    def test_failed_later_extraction_does_not_replace_earlier_destination(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            (root / "rom").write_bytes(b"test")
            config = root / "config.json"
            config.write_text(json.dumps({"games": {"X1": {"rom": "rom", "sha1": tool.hashlib.sha1(b"test").hexdigest().upper(), "stages": 2}}}))
            output = root / "output"
            target = output / "X1/00.xlevel"
            target.parent.mkdir(parents=True)
            target.write_bytes(b"existing")
            metadata = b'{"game":"X1","stageId":0,"id":"X1/00","music":{"file":"test.mp3"}}'
            entries = {"level.json": metadata, "entities/entities.json": b"[]", "resources/index.json": b'[{"path":null}]'}
            def run(command):
                if "--rom" not in command:
                    if "editable" in command:
                        target = Path(command[command.index("--output") + 1])
                        target.parent.mkdir(parents=True)
                        target.write_text("{}")
                    if "--project" in command:
                        tool.write_package(command[command.index("--output") + 1], entries)
                    return
                stage = int(command[command.index("--stage") + 1])
                if stage == 1:
                    raise RuntimeError("Synthetic extraction failure")
                tool.write_package(command[command.index("--output") + 1], entries)
            with mock.patch.object(tool, "CONFIG", config), mock.patch.object(tool, "ROOT", root), mock.patch.object(tool, "run", side_effect=run), \
                 mock.patch("sys.argv", ["regenerate", "--rom-root", str(root), "--output", str(output), "--no-build"]):
                with self.assertRaisesRegex(RuntimeError, "Synthetic"):
                    tool.main()
            self.assertEqual(b"existing", target.read_bytes())
            self.assertFalse((output / "X1/01.xlevel").exists())
            self.assertFalse((root / "LevelSources").exists())


if __name__ == "__main__":
    unittest.main()
