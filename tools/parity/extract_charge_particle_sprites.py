"""Compose X1/X2/X3 charge particle images from validated ROM/OAM/PPU data."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
from extract_player_armor_pose_map import native_pixels, REVISIONS
from extract_x3_barrier import png

REVISIONS = {**REVISIONS, "X1": "449A00631208FBCC8D58209E66D0D488674B7FB1"}


def compose(rom, capture, game):
    if game not in REVISIONS or hashlib.sha1(rom).hexdigest().upper() != REVISIONS[game]:
        raise ValueError("Unsupported charge particle ROM revision")
    rows = list(csv.DictReader((capture / "charge-particle-poses.csv").open()))
    def read(address, count):
        if address & 65535 < 32768: raise ValueError("Charge metadata is outside a LoROM source window")
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        data = rom[offset:offset + count]
        if len(data) != count: raise ValueError("Truncated charge animation metadata")
        return data
    def number(address, count): return int.from_bytes(read(address, count), "little")
    animation_table = {"X1":0xAFA000,"X2":0x2FA000,"X3":0x3F8000}[game]
    scripts = []
    for sheet in (111, 112, 113):
        table = number(animation_table + sheet * 3, 3)
        address = (table & 0xFF0000) | ((table + number(table, 2)) & 65535)
        data = read(address, 22 * 3 + 2)
        expected = b"".join(bytes([1, 128 if image == 21 else 0, image]) for image in range(22))
        if data[:66] != expected or int.from_bytes(data[66:], "little", signed=True) != -66:
            raise ValueError("The native particle clock is not the reviewed 22-image loop")
        scripts.append(dict(sheet=sheet, address=f"{address:06X}", bytes=data.hex().upper()))
    width, height = 22 * 64, 3 * 64
    rgba = bytearray(width * height * 4)
    frames = []
    for stage in range(1, 4):
        for image in range(22):
            candidates = [row for row in rows if int(row["sheet"]) == 110 + stage and int(row["image"]) == image]
            if len(candidates) != 1:
                raise ValueError(f"Missing or ambiguous observed particle image {stage}/{image}")
            row = candidates[0]
            if int(row["attributes"]) & 0xC0 != 0x40:
                raise ValueError("Expected the canonical right-facing particle reference")
            indexed, assemblies, hashes = native_pixels(rom, row, capture, x1=game=="X1")
            cgram = (capture / (row["name"] + "-CGRAM.bin")).read_bytes()
            palette = (128 + (int(row["attributes"]) >> 1 & 7) * 16) * 2
            for (x, y), color in indexed.items():
                if not -31 <= x < 33 or not -31 <= y < 33:
                    raise ValueError("Particle pixels exceed their native pivot cell")
                word = int.from_bytes(cgram[palette + color * 2:palette + color * 2 + 2], "little")
                pixel = bytes([((word >> shift) & 31) * 8 for shift in (0, 5, 10)] + [255])
                at = (((stage - 1) * 64 + y + 31) * width + image * 64 + x + 31) * 4
                rgba[at:at + 4] = pixel
            frames.append(dict(stage=stage, image=image, capture=row, assemblies=assemblies, ppuSha256=hashes,
                opaquePixels=len(indexed), paletteBytes=cgram[palette:palette + 32].hex().upper()))
    start, end = {"X1":(0x81A1B5,0x81A21E),"X2":(0x2AC16B,0x2AC1E2),"X3":(0x0184C1,0x018578)}[game]
    offset = ((start >> 16) & 127) * 32768 + (start & 32767)
    source = rom[offset:offset + end - start]
    image = png(width, height, rgba)
    trace = (capture / "charge-particles.csv").read_bytes()
    return image, dict(schema=1, game=game, romSha1=REVISIONS[game], pngSha256=hashlib.sha256(image).hexdigest(),
        method="Each of 66 images validated against a consecutive original OAM assembly, colored from its captured CGRAM palette.",
        controller=dict(address=f"{start:06X}", bytes=source.hex().upper(), sha256=hashlib.sha256(source).hexdigest()),
        animations=scripts, traceSha256=hashlib.sha256(trace).hexdigest(), frames=frames)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--capture", type=Path, required=True)
    parser.add_argument("--game", choices=list(REVISIONS), required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[2]
    image, receipt = compose(args.rom.read_bytes(), args.capture, args.game)
    outputs = {root / f"XSharp/Assets/Sprites/X/{args.game}ChargeParticles.png": image,
               root / f"docs/parity/armor-poses/{args.game.lower()}-charge-particles.json": (json.dumps(receipt, indent=2) + "\n").encode()}
    for path, data in outputs.items():
        if args.check:
            equal = json.loads(path.read_text(encoding="utf-8")) == json.loads(data) if path.suffix == ".json" else path.read_bytes() == data
            if not equal: raise ValueError(f"Stale native particle output: {path.name}")
        else: path.write_bytes(data)
    print("Verified" if args.check else "Wrote", args.game, "66 native particle frames")


if __name__ == "__main__":
    main()
