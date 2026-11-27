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


def native_pixels(rom, row, capture, include_player_parts=False, x1=False):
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
    # Upward dash uses alternative base sheets33/34. Equipment overlays have
    # their own assemblies (35/36/37), rather than being part of that body.
    sheets = [int(row["sheet"])]
    if include_player_parts:
        armor = int(row["armor"]) & 15
        upward = sheets[0] in (0x33, 0x34)
        # Both pinned games use 5D/5E/5F for arm/body/boot draws. X3's
        # upward family uses 35/36/37. Each must validate against its own
        # consecutive native OAM draw, including its original priority.
        sheets += [sheet for sheet, bit in zip((0x35, 0x36, 0x37) if upward else (0x5D, 0x5E, 0x5F), (2, 4, 8)) if armor & bit]
    expected = []
    receipts = []
    indexed_parts = []
    for sheet in sheets:
        expected = []
        table = number(0x8D8000 + sheet * 3, 3)
        address = number(table + int(row["image"]) * 3, 3)
        count = number(address, 1)
        if not 0 < count <= 32:
            raise ValueError("Invalid player assembly size")
        data = read(address + 1, count * 4)
        receipts.append(dict(sheet=sheet, address=f"{address:06X}", bytes=data.hex().upper()))
        for part in range(count):
            raw = data[part * 4:part * 4 + 4]
            x, y, tile, flags = raw if x1 else (raw[1], raw[2], raw[3], raw[0])
            x, y = x if x < 128 else x - 256, y if y < 128 else y - 256
            size = 16 if flags & 32 else 8
            if attributes & 64:
                x = -x - size
            if attributes & 128:
                y = -y - size
            flags = ((flags & 0xC1) ^ (attributes & 0xC0)) | (attributes & 0x3E)
            expected.append((x, y, (tile + tile_offset) & 255, flags, size))
        translated = [((origin[0] + x) & 511, (origin[1] + y) & 255, tile, flags, size)
                      for x, y, tile, flags, size in expected]
        starts = [index for index in range(129 - len(expected)) if observed[index:index + len(expected)] == translated]
        if not starts:
            raise ValueError(f"{row['name']}: labelled ROM assembly is absent from captured OAM as a consecutive draw (sheet {sheet:02X})")
        # A dash afterimage may duplicate body parts. Select the last complete
        # draw, not a union of pieces from several ghost actors.
        start = starts[-1]
        receipts[-1]["oamBodyStarts"] = starts
        indexed_parts += [(start + index, *part) for index, part in enumerate(expected)]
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


def player_palette(cgram):
    if len(cgram) != 512:
        raise ValueError("Expected a complete native CGRAM snapshot")
    colors = {}
    for index in range(1, 16):
        value = int.from_bytes(cgram[288 + index * 2:290 + index * 2], "little")
        colors[tuple(((value >> shift) & 31) * 8 for shift in (0, 5, 10)) + (255,)] = index
    return colors


def atlas_indices(repo, game, upward, native_colors=None, armor_mask=None):
    width, height, pixels, colors = load_atlas(repo)
    if native_colors is not None:
        colors = native_colors
    column, top, panel_height = (473, 141, 201) if game == "X2" else (947, 0, 362)
    armor_mask = (8 if upward else 2) if armor_mask is None else armor_mask
    overlay_rows = [1845 + layer * panel_height - top for layer, bit in enumerate((1, 2, 8, 4)) if armor_mask & bit]
    indexed = {}
    for y in range(top, top + panel_height):
        for x in range(column, min(width, column + 473)):
            base = colors.get(pixels[y * width + x], 0)
            for offset in overlay_rows:
                base = colors.get(pixels[(y + offset) * width + x], 0) or base
            if base:
                indexed[x, y] = base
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
    parser.add_argument("--include-player-parts", action="store_true", help="Validate and include the ROM arm/body/boot assemblies selected by the equipment")
    args = parser.parse_args()
    repo = Path(__file__).resolve().parents[2]
    rom = args.rom.read_bytes()
    sha1 = hashlib.sha1(rom).hexdigest().upper()
    game = next((game for game, expected in REVISIONS.items() if sha1 == expected), None)
    if game is None:
        raise ValueError("Unsupported source ROM revision")
    rows = list(csv.DictReader((args.capture / "player-armor-poses.csv").open()))
    atlas_cache = {}
    normal_cgram = (args.capture / "before-CGRAM.bin").read_bytes()
    normal_colors = player_palette(normal_cgram)
    results = []
    for row in rows:
        native, assemblies, hashes = native_pixels(rom, row, args.capture, args.include_player_parts)
        upward = int(row["sheet"]) in (0x33, 0x34)
        armor = int(row["armor"]) & 15
        if armor not in atlas_cache:
            ready_palette = args.capture / f"armor-ready-{armor}-CGRAM.bin"
            colors = player_palette(ready_palette.read_bytes()) if ready_palette.exists() else normal_colors
            atlas_cache[armor] = atlas_indices(repo, game, upward, colors, armor)
        match = best_match(native, *atlas_cache[armor])
        results.append(dict(capture=row, assemblies=assemblies, ppuSha256=hashes, **match))
        print(row["name"], "mismatches", match["mismatchedPixels"], "origin", match["origin"])
    args.output.write_text(json.dumps(dict(schema=1, game=game, romSha1=sha1,
        method="ROM body assembly validated against captured OAM; indexed tile comparison with the existing layered atlas.",
        includeObservedPlayerParts=args.include_player_parts,
        normalPaletteSha256=hashlib.sha256(normal_cgram).hexdigest(),
        frames=results), indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
