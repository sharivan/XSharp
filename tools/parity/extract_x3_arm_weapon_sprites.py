"""Compose observed X3 fusion/orbiter sprites from ROM-validated OAM/PPU data.

The flying core intentionally has no draw in its native controller. Retained
slot image bytes are not artwork. Reflection/contact effects are separate work.
"""
import argparse
import csv
import hashlib
import json
from pathlib import Path
from extract_player_armor_pose_map import native_pixels
from extract_x3_barrier import png, ROM_SHA1


def compose(rom, capture):
    if hashlib.sha1(rom).hexdigest().upper() != ROM_SHA1:
        raise ValueError("Unsupported X3 ROM revision")
    rows = list(csv.DictReader((capture / "arm-weapon-poses.csv").open()))
    selected = []
    for image in range(6):
        selected.append(next(row for row in rows if int(row["sheet"]) == 84 and int(row["image"]) == image))
    for variant in range(1, 4):
        selected.append(next(row for row in rows if int(row["sheet"]) == 58 and int(row["image"]) == 7 and int(row["variant"]) == variant))
    width, height = 9 * 64, 64
    pixels = bytearray(width * height * 4)
    frames = []
    for index, row in enumerate(selected):
        indexed, assemblies, hashes = native_pixels(rom, row, capture)
        if int(row["attributes"]) & 0xC0 != 0x40:
            raise ValueError("This atlas expects the observed right-facing source draws")
        cgram = (capture / (row["name"] + "-CGRAM.bin")).read_bytes()
        palette = (128 + ((int(row["attributes"]) >> 1) & 7) * 16) * 2
        for (x, y), color in indexed.items():
            if not -31 <= x < 33 or not -31 <= y < 33:
                raise ValueError("Native sprite exceeds its atlas cell")
            value = int.from_bytes(cgram[palette + color * 2:palette + color * 2 + 2], "little")
            rgba = bytes([((value >> shift) & 31) * 8 for shift in (0, 5, 10)] + [255])
            at = ((y + 31) * width + index * 64 + x + 31) * 4
            pixels[at:at + 4] = rgba
        frames.append(dict(index=index, capture=row, assemblies=assemblies, ppuSha256=hashes, opaquePixels=len(indexed)))
    image = png(width, height, pixels)
    normal_cgram = (capture / "before-CGRAM.bin").read_bytes()
    if len(normal_cgram) != 512:
        raise ValueError("Expected a complete native normal-palette capture")
    palette_offset = 12 * 32768 + (0xA5A0 & 32767)
    return image, dict(schema=1, romSha1=ROM_SHA1, pngSha256=hashlib.sha256(image).hexdigest(),
        method="Consecutive native OAM blocks validated against ROM assemblies; RGBA colors from each draw's own CGRAM palette.",
        flyingCoreVisible=False, normalPlayerPaletteBytes=normal_cgram[288:320].hex().upper(),
        normalPlayerPaletteCgramSha256=hashlib.sha256(normal_cgram).hexdigest(),
        maxChargePaletteAddress="8CA5A0", maxChargePaletteBytes=rom[palette_offset:palette_offset + 32].hex().upper(), frames=frames)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--capture", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[2]
    image, receipt = compose(args.rom.read_bytes(), args.capture)
    outputs = {root / "XSharp/Assets/Sprites/X/X3ArmBuster.png": image,
               root / "docs/parity/armor-poses/x3-arm-weapon-sprites.json": (json.dumps(receipt, indent=2) + "\n").encode()}
    for path, data in outputs.items():
        if args.check:
            equal = json.loads(path.read_text(encoding="utf-8")) == json.loads(data) if path.suffix == ".json" else path.read_bytes() == data
            if not equal:
                raise ValueError(f"Stale native sprite output: {path.name}")
        else:
            path.write_bytes(data)
    print("Verified" if args.check else "Wrote", "nine native X3 arm weapon sprites")


if __name__ == "__main__":
    main()
