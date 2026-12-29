"""P04. Private X3 USA Catfish observations, with independent P1 inputs.

The archive is only opened after matching its digest. Nothing writes to the
private captures. Observation zero precedes the first supplied input.
"""
from dataclasses import dataclass
from hashlib import sha256
import io
from pathlib import Path
from zipfile import ZipFile


SIZE = 8192
BEGIN = "Catfish Stage (begin)"
CLIMB = "Catfish Stage (climbing to body armor)"
HEART = "Catfish Stage (heart tank)"
NEONS = "Catfish Stage (neons to heart tank)"
FROST = "Frost Shield"
TORNADO = "Tornado Fang"
# Number of observations, low-WRAM SHA-256, input archive SHA-256.
SCENES = {
    BEGIN: (1355, "7bdfe0954ef5b120654354f0af9c45d123d761742efce3fe94664966c0d194ab",
            "82f2a504c0f3f5857042bab3b8760d0a5d716940773e90afa0fed1997bfa1871"),
    CLIMB: (1364, "8cdc4c7d5eb87e242f32628e42290283900e7d37c261e7ba64a7dc842fafbcdb",
            "c1bbd12a24a9358a47caf0cc04a63eb63f93cce5d0caebbf18477efaa48f5b9a"),
    HEART: (482, "1287db69ca97760a820b49a9ceaa895ef07670c69d87d690e1398e6c5b8c5d62",
            "db12b9814498b394ee71602b56e59ced531697e8b23489ef496a8faff85b71de"),
    NEONS: (702, "19ad540e9f2f1e0bca3e0006d7050a4f4b5a33855bc536281973aa3a42b5f636",
            "931bfd02446d98ffe459958b1d9695802ca5b7f9514eec58163419e7ae38be88"),
    FROST: (5516, "685901fc2dd07054a381fdee2260039c13ee5246defdca05a6296598fa93ac5c",
            "c27e5e86da25dfaa072368f04ffc2fa726844b8b5b878f1a61a3c78e7611f71c"),
    TORNADO: (2036, "2daf55675739638ac12762e83ff28794c4a9173baa2cab07cd8e3faecd4157d4",
              "3ca0bbe55d844f1bca5c9f328c78258362b48a656b5d0d848ce0784a64ed822f"),
}
KEY = "LogKey:#Reset|Power|#P1 Up|P1 Down|P1 Left|P1 Right|P1 Select|P1 Start|P1 Y|P1 B|P1 X|P1 A|P1 L|P1 R|"
BITS = (0x0800, 0x0400, 0x0200, 0x0100, 0x2000, 0x1000, 0x4000, 0x8000, 0x0040, 0x0080, 0x0020, 0x0010)


def word(row, offset):
    return int.from_bytes(row[offset:offset + 2], "little")


def buttons(row):
    if not row.startswith("|..|") or not row.endswith("|"):
        raise ValueError("Expected a single pad with no system commands")
    return sum(value for value, key in zip(BITS, row[4:-1], strict=True) if key != ".")


@dataclass(frozen=True)
class Scene:
    name: str
    memory: bytes
    controls: tuple

    def __len__(self):
        return len(self.memory) // SIZE

    def sample(self, t):
        if not 0 <= t < len(self):
            raise IndexError(t)
        return self.memory[t * SIZE:(t + 1) * SIZE]

    def pad(self, t):
        if not 1 <= t < len(self):
            raise IndexError(t)
        return self.controls[t - 1]

    def check(self, p, t):
        actual, expected = p.low(), self.sample(t)
        if actual != expected:
            first = next(i for i, (a, b) in enumerate(zip(actual, expected, strict=True)) if a != b)
            raise AssertionError(f"{self.name} sample {t}, first low-WRAM difference at ${first:04X}")


def load_scene(root, name):
    count, memory_hash, archive_hash = SCENES[name]
    folder = Path(root) / name
    memory = (folder / "scene-memory.bin").read_bytes()
    if len(memory) != count * SIZE or sha256(memory).hexdigest() != memory_hash:
        raise ValueError(f"Unexpected scene observations for {name}")
    source = (folder / "source.bk2").read_bytes()
    if sha256(source).hexdigest() != archive_hash:
        raise ValueError(f"Unexpected input archive for {name}")
    with ZipFile(io.BytesIO(source)) as archive:
        log = archive.read("Input Log.txt").decode("utf-8-sig").splitlines()
    if len(log) != count + 2 or log[:2] != ["[Input]", KEY] or log[-1] != "[/Input]":
        raise ValueError(f"Unexpected input layout for {name}")
    return Scene(name, memory, tuple(map(buttons, log[2:-1])))
