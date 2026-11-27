"""Extract X1 arm-wave art from labelled, ROM-validated OAM and PPU captures."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
from extract_player_armor_pose_map import native_pixels
from extract_x3_barrier import png

ROM_SHA1 = "449A00631208FBCC8D58209E66D0D488674B7FB1"
IMAGES = (12, 13, 14, 15, 19, 20)


def compose(rom, capture):
    if hashlib.sha1(rom).hexdigest().upper() != ROM_SHA1:
        raise ValueError("Unsupported X1 ROM revision")
    rows = list(csv.DictReader((capture / "x1-arm-poses.csv").open()))
    width = len(IMAGES) * 32
    pixels = bytearray(width * 32 * 4)
    frames = []
    for image in IMAGES:
        for right in (False, True):
            row = next(r for r in rows if int(r["image"]) == image and bool(int(r["attributes"]) & 64) == right)
            indexed, assemblies, hashes = native_pixels(rom, row, capture, x1=True)
            cgram = (capture / (row["name"] + "-CGRAM.bin")).read_bytes()
            palette = (128 + ((int(row["attributes"]) >> 1) & 7) * 16) * 2
            if right:
                for (x, y), color in indexed.items():
                    if not -15 <= x < 17 or not -15 <= y < 17:
                        raise ValueError("Native sprite exceeds its atlas cell")
                    value = int.from_bytes(cgram[palette + color * 2:palette + color * 2 + 2], "little")
                    rgba = bytes([((value >> shift) & 31) * 8 for shift in (0, 5, 10)] + [255])
                    at = ((y + 15) * width + IMAGES.index(image) * 32 + x + 15) * 4
                    pixels[at:at + 4] = rgba
            frames.append(dict(image=image, capture=row, assemblies=assemblies, ppuSha256=hashes, opaquePixels=len(indexed)))
    image = png(width, 32, pixels)
    return image, dict(schema=1, romSha1=ROM_SHA1, pngSha256=hashlib.sha256(image).hexdigest(),
        method="X1 x/y/tile/flags assemblies validated as consecutive OAM draws in both directions; right-facing RGBA atlas from captured CGRAM/VRAM.",
        images=IMAGES, frames=frames, trailController="81A163..81A1B4",
        trailTableAddress="86BDCF", trailTableBytes="050506070810181C",
        trailHistoryOffsets=[8, 16, 24, 28], historyWord4000="render queue class, not vertical mirroring")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--capture", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[2]
    image, receipt = compose(args.rom.read_bytes(), args.capture)
    outputs = {root / "XSharp/Assets/Sprites/X/X1ArmBuster.png": image,
               root / "docs/parity/armor-poses/x1-arm-weapon-sprites.json": (json.dumps(receipt, indent=2) + "\n").encode()}
    for path, data in outputs.items():
        if args.check:
            equal = json.loads(path.read_text(encoding="utf-8")) == json.loads(data) if path.suffix == ".json" else path.read_bytes() == data
            if not equal:
                raise ValueError(f"Stale native sprite output: {path.name}")
        else:
            path.write_bytes(data)
    print("Verified" if args.check else "Wrote", "six native X1 arm weapon sprites, twelve OAM observations")


if __name__ == "__main__":
    main()
