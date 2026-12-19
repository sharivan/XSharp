"""Compare generated camera edge properties with the pinned native lock tables."""
import hashlib
import json
from pathlib import Path
import unittest
import zipfile

ROOT = Path(__file__).resolve().parents[2]
PROFILES = [
    ("X1", "ShittyDash.mmx", 0x86E4E2, 0x86ECD0, 0),
    ("X2", "BestGame.mmx", 0x82EBE9, 0x82FAE4, 16),
    ("X3", "ZeroIsJegue.mmx", 0x83DE43, 0x83F2CC, 16),
]


class NativeCameraLimitsTests(unittest.TestCase):
    def test_generated_edges_keep_the_native_register_identity_for_all_available_maps(self):
        receipt = json.loads((ROOT / "docs/levels/native-event-handlers-source.json").read_text())
        checked = 0
        for game, name, directory, locks, shift in PROFILES:
            path = ROOT / "XSharp/Assets/ROMs" / name
            if not path.exists():
                continue
            rom = path.read_bytes()
            rom = rom[len(rom) % 32768:]
            source = next(g for g in receipt["games"] if g["game"] == game)
            self.assertEqual(source["romSha1"], hashlib.sha1(rom).hexdigest().upper())

            def read(address, length):
                offset = ((address >> 16) & 127)*32768 + (address & 32767)
                return rom[offset:offset+length]

            def word(address):
                return int.from_bytes(read(address, 2), "little")

            count = 0
            blends = 0
            for level in source["levels"]:
                package = ROOT / f"XSharp.LevelSandbox/Assets/Levels/{game}/{level['stage']:02}.xlevel"
                with zipfile.ZipFile(package) as archive:
                    entities = json.loads(archive.read("entities/entities.json"))
                actual = [e for e in entities if e["ClassName"] == "trigger_camera_lock"]
                table = (directory & 0xFF0000) | word(directory + level["stage"]*2)
                for event in level["placements"]:
                    if event["eventId"] != "00":
                        continue
                    parameter = int(event["sourceParameter"], 16)
                    record = (directory & 0xFF0000) | word(table + parameter*2)
                    right, left, bottom, top = [word(record+i) for i in (0, 2, 4, 6)]
                    expected = {}
                    extra = []
                    cursor = record + 8
                    while read(cursor, 1)[0]:
                        selector = read(cursor, 1)[0]
                        cursor += 1
                        register = word(locks + (selector-1)*4) - shift
                        value = word(locks + (selector-1)*4 + 2)
                        edge = {0x1E5E: ("MinimumX", 0), 0x1E60: ("MaximumX", 256),
                                0x1E68: ("MinimumY", 0), 0x1E6E: ("MaximumY", 224)}.get(register)
                        if edge:
                            expected[edge[0]] = value + edge[1]
                        else:
                            extra.append((register + shift, value))
                    if extra:
                        self.assertEqual(("X1", [(0xC0, 0x1517), (0xC9, 0x7F02)]), (game, extra))
                        blends += 1
                    for index, entity in enumerate(actual):
                        props = entity["Properties"]
                        box = props.get("boundingBox", props.get("boudingBox"))
                        origin, mins, maxs = box["origin"], box["mins"], box["maxs"]
                        if (float(origin["x"])+float(mins["x"]), float(origin["y"])+float(mins["y"]),
                            float(origin["x"])+float(maxs["x"]), float(origin["y"])+float(maxs["y"])) == (left, top, right, bottom):
                            edges = {key: props[key] for key in
                                     ("MinimumX", "MaximumX", "MinimumY", "MaximumY") if key in props}
                            blend = any(o["output"] == "OnApplyLimits" and o["input"] == "CallScriptFunction"
                                        and o["target"] == "$level.crossings" and o["parameter"] == "EnableFortressBlend"
                                        for o in entity.get("Outputs", []))
                            if edges == expected and props.get("extensions") == [] and blend == bool(extra):
                                actual.pop(index)
                                break
                    else:
                        self.fail((game, level["stage"], parameter, expected, extra))
                    count += 1
                self.assertEqual([], actual, (game, level["stage"]))
            self.assertEqual({"X1": (165, 1), "X2": (312, 0), "X3": (405, 0)}[game], (count, blends))
            checked += count
        if not checked:
            self.skipTest("Pinned original ROMs are unavailable")
        self.assertGreater(checked, 0)


if __name__ == "__main__":
    unittest.main()
