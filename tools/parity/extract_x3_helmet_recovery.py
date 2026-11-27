"""Compose X3 helmet-chip recovery flash from ROM assemblies and observed PPU draws."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
from extract_player_armor_pose_map import native_pixels
from extract_x3_barrier import png, ROM_SHA1


def extract(rom, capture):
    if hashlib.sha1(rom).hexdigest().upper() != ROM_SHA1:
        raise ValueError("Unsupported X3 revision")
    rows = list(csv.DictReader((capture / "head-recovery-poses.csv").open()))
    width = 21 * 64
    pixels = bytearray(width * 64 * 4)
    frames = []
    # Native initialization selects image0 but returns without submitting it.
    for image in range(1, 22):
        row = next(r for r in rows if int(r["sheet"]) == 100 and int(r["image"]) == image)
        # Small effects store integer coordinates (+05/+08); the shared OAM
        # matcher accepts the weapon adapter's fixed-point coordinate columns.
        native_row = dict(row, x=str(int(row["x"]) * 256), y=str(int(row["y"]) * 256))
        indexed, assemblies, hashes = native_pixels(rom, native_row, capture)
        cgram = (capture / (row["name"] + "-CGRAM.bin")).read_bytes()
        palette = (128 + ((int(row["attributes"]) >> 1) & 7) * 16) * 2
        for (x, y), color in indexed.items():
            if not -31 <= x < 33 or not -31 <= y < 33:
                raise ValueError("Flash exceeds atlas cell")
            v = int.from_bytes(cgram[palette + color * 2:palette + color * 2 + 2], "little")
            at = ((y + 31) * width + (image - 1) * 64 + x + 31) * 4
            pixels[at:at + 4] = bytes([((v >> shift) & 31) * 8 for shift in (0, 5, 10)] + [255])
        frames.append(dict(image=image, index=image-1, capture=row, assemblies=assemblies,
                           ppuSha256=hashes, opaquePixels=len(indexed)))
    data = png(width, 64, pixels)
    return data, dict(schema=1, romSha1=ROM_SHA1,
        method="ROM assembly must match consecutive native OAM; colors/tiles from captured CGRAM/VRAM. Undrawn initialization image0 omitted.",
        pngSha256=hashlib.sha256(data).hexdigest(), frames=frames)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--rom", type=Path, required=True); p.add_argument("--capture", type=Path, required=True)
    p.add_argument("--check", action="store_true"); args = p.parse_args()
    root = Path(__file__).resolve().parents[2]
    data, receipt = extract(args.rom.read_bytes(), args.capture)
    for path, content in {
        root / "XSharp/Assets/Sprites/X/X3HelmetRecovery.png": data,
        root / "docs/parity/armor-poses/x3-helmet-recovery-sprites.json": (json.dumps(receipt, indent=2) + "\n").encode()
    }.items():
        if args.check:
            equal = json.loads(path.read_bytes()) == json.loads(content) if path.suffix == ".json" else path.read_bytes() == content
            if not equal: raise ValueError("Stale output: " + str(path))
        else: path.write_bytes(content)
    print("Verified" if args.check else "Extracted", "21 X3 helmet recovery images")


if __name__ == "__main__":
    main()
