"""Extract native X3 charged and combined-shot images from observed ROM/OAM draws."""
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
    groups = {}
    for family, sheet, images, variant in (("charged", 158, range(5), 0),
            ("cross-core", 84, range(6, 10), 0), ("cross-ray-palette3", 58, range(2), 1),
            ("cross-ray-palette2", 58, range(2), 3), ("trail", 158, range(12, 16), 0)):
        selected = []
        for image in images:
            weapon = 52 if family == "trail" else 3 if family == "charged" else 31 if family == "cross-core" else 32
            matches = [r for r in rows if int(r["id"]) == weapon and int(r["sheet"]) == sheet and
                       int(r["image"]) == image and int(r["variant"]) == variant and int(r["attributes"]) & 0xC0 == 64]
            if not matches:
                raise ValueError(f"Missing observed {family} image{image}")
            selected.append(matches[0])
        groups[family] = selected
    outputs, frames = {}, []
    for atlas, families in (("X3ChargedBuster.png", ("charged",)),
                           ("X3CrossBuster.png", ("cross-core", "cross-ray-palette3", "cross-ray-palette2")),
                           ("X3BusterTrail.png", ("trail",))):
        selected = [(family, row) for family in families for row in groups[family]]
        width = len(selected) * 64
        pixels = bytearray(width * 64 * 4)
        for index, (family, row) in enumerate(selected):
            indexed, assemblies, hashes = native_pixels(rom, row, capture)
            cgram = (capture / (row["name"] + "-CGRAM.bin")).read_bytes()
            palette = (128 + ((int(row["attributes"]) >> 1) & 7) * 16) * 2
            for (x, y), color in indexed.items():
                if not -31 <= x < 33 or not -31 <= y < 33:
                    raise ValueError("Native sprite exceeds its atlas cell")
                value = int.from_bytes(cgram[palette + color * 2:palette + color * 2 + 2], "little")
                rgba = bytes([((value >> shift) & 31) * 8 for shift in (0, 5, 10)] + [255])
                at = ((y + 31) * width + index * 64 + x + 31) * 4
                pixels[at:at + 4] = rgba
            frames.append(dict(atlas=atlas, index=index, family=family, capture=row,
                assemblies=assemblies, ppuSha256=hashes, opaquePixels=len(indexed)))
        outputs[atlas] = png(width, 64, pixels)
    return outputs, dict(schema=1, romSha1=ROM_SHA1,
        method="Every selected ROM assembly must match a consecutive native OAM draw; RGBA colors from each draw's captured CGRAM/VRAM.",
        pngSha256={name: hashlib.sha256(data).hexdigest() for name, data in outputs.items()}, frames=frames)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--capture", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[2]
    images, receipt = compose(args.rom.read_bytes(), args.capture)
    outputs = {root / "XSharp/Assets/Sprites/X" / name: data for name, data in images.items()}
    outputs[root / "docs/parity/armor-poses/x3-buster-weapon-sprites.json"] = (json.dumps(receipt, indent=2) + "\n").encode()
    for path, data in outputs.items():
        if args.check:
            equal = json.loads(path.read_text(encoding="utf-8")) == json.loads(data) if path.suffix == ".json" else path.read_bytes() == data
            if not equal:
                raise ValueError(f"Stale native sprite output: {path.name}")
        else:
            path.write_bytes(data)
    print("Verified" if args.check else "Wrote", "seventeen native X3 charged/cross-shot/trail images")


if __name__ == "__main__":
    main()
