"""Retain X3 Hornet checkpoint bytes, reviewed spawn code and imported collision cells."""
import argparse
import hashlib
import json
import zipfile
from pathlib import Path

SHA1 = "B226F7EC59283B05C1E276E2F433893F45027CAC"


def extract(rom, package):
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X3 ROM revision")
    def read(a, n):
        p = ((a >> 16) & 127) * 32768 + (a & 32767)
        return rom[p:p + n]
    def word(a): return int.from_bytes(read(a, 2), "little")
    base = 0x86A8E4
    address = base + word(base + word(base + 2))
    record = read(address, 32)
    with zipfile.ZipFile(package) as archive:
        def load(name): return json.loads(archive.read(name).decode("utf-8-sig"))
        level = load("level.json")
        if level["game"] != "X3" or level["stageId"] != 1 or level["sourceSha1"] != SHA1:
            raise ValueError("Expected the pinned imported Hornet stage")
        checkpoint = load("checkpoints/checkpoints.json")[0]
        if checkpoint["nativeRecord"] != record.hex().upper():
            raise ValueError("Imported checkpoint differs from original ROM")
        layout = next(item for item in load("layouts/layouts.json") if item["name"] == "ForegroundLayout")
        scenes, blocks = load("scenes/scenes.json"), load("blocks/blocks.json")
        maps = load("tilemaps/ForegroundTilemap.json")["maps"]
        cells = []
        for y in range(1024, 1280, 16):
            for x in range(352, 416, 16):
                scene = scenes[layout["scenes"][y // 256][x // 256]]
                block = blocks[scene["blocks"][y // 32 % 8][x // 32 % 8]]
                collision = maps[block["maps"][y // 16 % 2][x // 16 % 2]]["collision"]
                cells.append([x - 256, y - 1024, collision])
    spans = [(0x049216, 0x04922D, "Teleport descent decrements +64 and clears it on landed transition."),
        (0x04B58A, 0x04B5AD, "Player vertical collision and camera-bottom clamp are bypassed while +64 is nonzero."),
        (0x04C0F7, 0x04C117, "Vertical collision entry and swept geometry dispatch called by B58A.")]
    return dict(romSha1=SHA1, stage=1, checkpoint=0, checkpointAddress=f"{address:06X}",
        nativeRecord=record.hex().upper(), spawn=[128, 0], cameraOffset=[256, 1024], delay=record[29], cells=cells,
        source=[dict(address=f"{a:06X}", bytes=read(a, b-a).hex().upper(), interpretation=note) for a,b,note in spans])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--package", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    data = extract(args.rom.read_bytes(), args.package)
    path = Path(__file__).resolve().parents[2] / "XSharp.Tests/Fixtures/Armor/x3-hornet-spawn.json"
    if args.check:
        if json.loads(path.read_text(encoding="utf-8")) != data: raise ValueError("Stale X3 Hornet spawn reference")
    else: path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    print("Verified" if args.check else "Extracted", "X3 Hornet spawn reference")


if __name__ == "__main__": main()
