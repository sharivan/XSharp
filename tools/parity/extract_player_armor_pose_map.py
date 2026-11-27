"""Match captured native player poses to the existing layered trilogy atlas.

Native OAM must match the labelled ROM assembly before any tile pixels are used.
This is an asset diagnostic, not a behavior or gameplay-parity assertion. A
nonzero mismatch count needs review and is never an automatic runtime mapping.
"""
import argparse
from collections import Counter
import csv
from functools import lru_cache
import hashlib
import json
from pathlib import Path
import re
import runpy

REVISIONS = {"X2": "637079014421563283CDED6AEAA0604597B2E33C",
             "X3": "B226F7EC59283B05C1E276E2F433893F45027CAC"}


def native_pixels(rom, row, capture):
    if int(row["ppu_frame"]) != int(row["cpu_frame"]) + 1:
        raise ValueError("PPU capture must follow its labelled CPU request by one frame")
    def read(address, count):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        result = rom[offset:offset + count]
        if len(result) != count:
            raise ValueError("Truncated ROM assembly")
        return result

    def number(address, count):
        return int.from_bytes(read(address, count), "little")

    buffers = {domain: (capture / f"{row['name']}-{domain}.bin").read_bytes()
               for domain in ("VRAM", "CGRAM", "OAM")}
    if tuple(map(len, buffers.values())) != (65536, 512, 544):
        raise ValueError("Unexpected PPU buffer sizes")
    oam, vram = buffers["OAM"], buffers["VRAM"]
    observed = []
    for i in range(128):
        x, y, tile, flags = oam[i * 4:i * 4 + 4]
        high = (oam[512 + i // 4] >> (i % 4 * 2)) & 3
        observed.append((x | (high & 1) * 256, y, tile, flags, 16 if high & 2 else 8))
    attributes, tile_offset = int(row["attributes"]), int(row["tile_offset"])
    origin = (int(row["x"]) // 256 - int(row["camera_x"]), int(row["y"]) // 256 - int(row["camera_y"]))
    # Upward dash selects sheet33 without upgraded arms, or sheet34 with them.
    # They are alternative complete assemblies, not simultaneous body layers.
    sheets = [int(row["sheet"])]
    expected = []
    receipts = []
    for sheet in sheets:
        table = number(0x8D8000 + sheet * 3, 3)
        address = number(table + int(row["image"]) * 3, 3)
        count = number(address, 1)
        if not 0 < count <= 32:
            raise ValueError("Invalid player assembly size")
        data = read(address + 1, count * 4)
        receipts.append(dict(sheet=sheet, address=f"{address:06X}", bytes=data.hex().upper()))
        for part in range(count):
            flags, x, y, tile = data[part * 4:part * 4 + 4]
            x, y = x if x < 128 else x - 256, y if y < 128 else y - 256
            size = 16 if flags & 32 else 8
            if attributes & 64:
                x = -x - size
            if attributes & 128:
                y = -y - size
            flags = ((flags & 0xC1) ^ (attributes & 0xC0)) | (attributes & 0x3E)
            expected.append((x, y, (tile + tile_offset) & 255, flags, size))
    available = Counter(observed)
    indexed_parts = []
    for x, y, tile, flags, size in expected:
        part = ((origin[0] + x) & 511, (origin[1] + y) & 255, tile, flags, size)
        if available[part] == 0:
            raise ValueError(f"{row['name']}: labelled ROM assembly is absent from captured OAM: {part}")
        available[part] -= 1
        indices = [i for i, entry in enumerate(observed) if entry == part and i not in {p[0] for p in indexed_parts}]
        indexed_parts.append((indices[0], x, y, tile, flags, size))
    pixels = {}
    for _, x, y, tile, flags, size in sorted(indexed_parts, reverse=True):
        for py in range(size):
            for px in range(size):
                sx = size - 1 - px if flags & 64 else px
                sy = size - 1 - py if flags & 128 else py
                tile_number = ((tile | (flags & 1) * 256) + sx // 8 + sy // 8 * 16) & 511
                address = (0xC000 + tile_number * 32 + sy % 8 * 2) & 65535
                color = sum(((vram[(address + plane // 2 * 16 + plane % 2) & 65535] >> (7 - sx % 8)) & 1) << plane
                            for plane in range(4))
                if color:
                    pixels[x + px, y + py] = color
    return pixels, receipts, {domain: hashlib.sha256(value).hexdigest() for domain, value in buffers.items()}


@lru_cache(maxsize=1)
def load_atlas(repo):
    read_png = runpy.run_path(str(repo / "tools/Compare-NativeSpritePixels.py"))["read_png"]
    width, height, pixels = read_png(repo / "XSharp/Assets/Sprites/X/X.png")
    source = (repo / "XSharp/Engine/Entities/Player.cs").read_text(encoding="utf-8-sig")
    palette_source = re.search(r"Color\[\] PALETTE\s*=\s*\[(.*?)\];", source, re.S).group(1)
    palette = [(0, 0, 0, 0)] + [tuple(map(int, item)) for item in re.findall(r"new Color\((\d+), (\d+), (\d+), (\d+)\)", palette_source)]
    colors = {color: index for index, color in reversed(list(enumerate(palette[:16])))}
    return width, height, pixels, colors


def atlas_indices(repo, game, upward):
    width, height, pixels, colors = load_atlas(repo)
    column, top, panel_height = (473, 141, 201) if game == "X2" else (947, 0, 362)
    overlay = (1845 + (2 if upward else 1) * panel_height) - top
    indexed = {}
    for y in range(top, top + panel_height):
        for x in range(column, min(width, column + 473)):
            base = colors.get(pixels[y * width + x], 0)
            armor = colors.get(pixels[(y + overlay) * width + x], 0)
            if armor or base:
                indexed[x, y] = armor or base
    return indexed, (column, top, min(width, column + 473), top + panel_height)


def best_match(native, atlas, bounds):
    if not native:
        raise ValueError("Native pose has no visible tile pixels")
    frequencies = Counter(atlas.values())
    anchors = [point for point, value in native.items() if frequencies[value] != 0]
    if not anchors:
        raise ValueError("Native pose and atlas have no shared palette indices")
    anchor = min(anchors, key=lambda point: frequencies[native[point]])
    color = native[anchor]
    candidates = {(x - anchor[0], y - anchor[1]) for (x, y), value in atlas.items() if value == color}
    left, top = min(p[0] for p in native), min(p[1] for p in native)
    right, bottom = max(p[0] for p in native) + 1, max(p[1] for p in native) + 1
    ranked = []
    for ox, oy in candidates:
        if ox + left < bounds[0] or oy + top < bounds[1] or ox + right > bounds[2] or oy + bottom > bounds[3]:
            continue
        mismatches = sum(native.get((x, y), 0) != atlas.get((ox + x, oy + y), 0)
                         for y in range(top, bottom) for x in range(left, right))
        ranked.append((mismatches, ox, oy))
    if not ranked:
        raise ValueError("No bounded atlas candidate")
    ranked.sort()
    errors, ox, oy = ranked[0]
    return dict(mismatchedPixels=errors, exactCandidates=sum(item[0] == 0 for item in ranked),
                origin=[ox, oy], sourceBox=[ox + left, oy + top, right - left, bottom - top], opaquePixels=len(native))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--capture", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    repo = Path(__file__).resolve().parents[2]
    rom = args.rom.read_bytes()
    sha1 = hashlib.sha1(rom).hexdigest().upper()
    game = next((game for game, expected in REVISIONS.items() if sha1 == expected), None)
    if game is None:
        raise ValueError("Unsupported source ROM revision")
    rows = list(csv.DictReader((args.capture / "player-armor-poses.csv").open()))
    atlas_cache = {}
    results = []
    for row in rows:
        native, assemblies, hashes = native_pixels(rom, row, args.capture)
        upward = int(row["sheet"]) in (0x33, 0x34)
        if upward not in atlas_cache:
            atlas_cache[upward] = atlas_indices(repo, game, upward)
        match = best_match(native, *atlas_cache[upward])
        results.append(dict(capture=row, assemblies=assemblies, ppuSha256=hashes, **match))
        print(row["name"], "mismatches", match["mismatchedPixels"], "origin", match["origin"])
    args.output.write_text(json.dumps(dict(schema=1, game=game, romSha1=sha1,
        method="ROM assembly validated against captured OAM; indexed tile comparison with the existing layered atlas.",
        frames=results), indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
