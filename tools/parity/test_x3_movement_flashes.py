"""X3 movement flashes projected from player actions and available effect slots."""

from dataclasses import dataclass
import hashlib
import json
import os
from pathlib import Path
import struct
import unittest


ROOT = Path(__file__).resolve().parents[2] / "docs/parity/x23-movies"
FRAME = 8192
SLOTS = range(0x1818, 0x1D18, 32)
PLAYER = 0x9D8
TASK = 0x9CB
WORD = struct.Struct("<H")


def request(previous, ram):
    """$04:8873 on kick entry, or $04:8AA8 after movement on the marked dash cell."""
    action = ram[PLAYER + 2]
    if action == 0x10 and ram[PLAYER + 3] == 2 and WORD.unpack_from(previous, PLAYER + 2)[0] == 0x10:
        return "kick"
    if action == previous[PLAYER + 2] == 0x14 and previous[PLAYER + 15] & 0x40 and not ram[PLAYER + 0xB6]:
        return "ground"
    return None


def first_slot(previous, ram):
    # Ground dust ($04:8A5D) can reserve the first vacant record before
    # the spark request. Effects retiring later in this pass are not free.
    for slot in SLOTS:
        if not previous[slot] and not (ram[slot] and ram[slot + 10] == 0x31):
            return slot
    return None


@dataclass
class Flash:
    kind: str
    slot: int
    position: bytes
    facing: int
    age: int = 0

    @classmethod
    def start(cls, kind, slot, previous, ram):
        x = WORD.unpack_from(ram, PLAYER + 5)[0]
        y = WORD.unpack_from(ram, PLAYER + 8)[0]
        facing = previous[PLAYER + (0x4F if kind == "kick" else 0x69)] & 0x40
        if kind == "kick":
            x += 14 if facing else -14
            y += (18, 0, -16)[previous[PLAYER + 0x81]]
        position = struct.pack("<BHBH", previous[slot + 4], x, previous[slot + 7], y)
        return cls(kind, slot, position, facing)

    def expected(self):
        age = self.age
        if self.kind == "kick":
            sheet, image, attr = 0x17, 0, 0x24
            cursor, remaining = 0xAA1B if age < 2 else 0xAA1E, 1 if age == 1 else 2
            terminal = age == 2
        else:
            sheet, image, attr = 0x60, 5 if age < 4 else 4 + age // 2, 0x22
            cursor = 0xDA26 + 3 * (image - 5)
            remaining = 4 - age if age < 4 else 2 - age % 2
            terminal = age == 14
        return (self.slot, self.position, self.facing | attr, 0x81 if age else 0, 0x80 if terminal else 0,
                remaining, cursor, sheet, 0x80 | image)


def recorded(ram):
    result = []
    for slot in SLOTS:
        if not ram[slot]:
            continue
        effect = WORD.unpack_from(ram, slot + 10)[0]
        cursor = WORD.unpack_from(ram, slot + 20)[0]
        if effect == 0x010B or (effect == 0x10 and cursor in (0xAA1B, 0xAA1E)):
            result.append((slot, bytes(ram[slot + 4:slot + 10]), ram[slot + 17], ram[slot + 14],
                           ram[slot + 15], ram[slot + 19], cursor, ram[slot + 22], ram[slot + 23]))
    return result


class X3MovementFlashTests(unittest.TestCase):
    def test_dash_marker_and_capacity(self):
        previous, ram = bytearray(FRAME), bytearray(FRAME)
        previous[PLAYER + 2] = ram[PLAYER + 2] = 0x14
        self.assertIsNone(request(previous, ram))
        previous[PLAYER + 15] = 0x42
        self.assertEqual("ground", request(previous, ram))
        ram[PLAYER + 2] = 6
        self.assertIsNone(request(previous, ram))
        previous[SLOTS[0]] = 1
        ram[SLOTS[1]], ram[SLOTS[1] + 10] = 1, 0x31
        self.assertEqual(SLOTS[2], first_slot(previous, ram))
        for slot in SLOTS[2:]:
            previous[slot] = 1
        self.assertIsNone(first_slot(previous, ram))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X3_CAPTURES"), "private X3 captures")
    def test_launch_and_stationary_script(self):
        captures = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        manifest = json.loads((ROOT / "movies.json").read_text(encoding="utf-8"))
        births, occupied = {"kick": 0, "ground": 0}, {"kick": 0, "ground": 0}
        left = held = 0
        for entry in manifest:
            if entry["game"] != "x3":
                continue
            name = Path(entry["movie"]).stem
            data = memoryview((captures / name / "scene-memory.bin").read_bytes())
            self.assertEqual(entry["scene_sha256"], hashlib.sha256(data).hexdigest().upper())
            active = None
            previous = data[:FRAME]
            self.assertEqual([], recorded(previous), name)
            for offset in range(FRAME, len(data), FRAME):
                ram = data[offset:offset + FRAME]
                where = f"{name} at {offset // FRAME}"
                if previous[TASK] == ram[TASK]:
                    held += active is not None
                else:
                    if active:
                        active.age += 1
                        if active.kind == "kick" and active.age > 2 or active.kind == "ground" and (
                                active.age > 14 or ram[PLAYER + 2] != 0x14):
                            active = None
                    kind = request(previous, ram)
                    if kind:
                        slot = first_slot(previous, ram)
                        if slot is not None:
                            self.assertIsNone(active, where)
                            active = Flash.start(kind, slot, previous, ram)
                            births[kind] += 1
                            left += kind == "ground" and not active.facing
                self.assertEqual([active.expected()] if active else [], recorded(ram), where)
                if active:
                    occupied[active.kind] += 1
                previous = ram
        self.assertEqual({"kick": 35, "ground": 66}, births)
        self.assertEqual({"kick": 105, "ground": 802}, occupied)
        self.assertEqual((25, 2), (left, held))


if __name__ == "__main__":
    unittest.main()
