"""Compose X3's thirteen body-barrier images from pinned ROM OAM and captured PPU tiles.

The capture is a controlled native protocol experiment, produced with
capture_pause_menu.py --probe-armor-body. No screenshot/background pixels are copied.
"""
import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import struct
import zlib

ROM_SHA1 = "B226F7EC59283B05C1E276E2F433893F45027CAC"


def png(width, height, pixels):
    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data) & 0xffffffff)
    raw = b"".join(b"\0" + pixels[y * width * 4:(y + 1) * width * 4] for y in range(height))
    return (b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0)) +
            chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b""))


def compose(rom, capture):
    if hashlib.sha1(rom).hexdigest().upper() != ROM_SHA1:
        raise ValueError("Unsupported X3 ROM revision")
    def read(address, count):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        data = rom[offset:offset + count]
        if len(data) != count:
            raise ValueError("Truncated ROM assembly")
        return data
    table = int.from_bytes(read(0x8D8000 + 101 * 3, 3), "little")
    width, height = 13 * 64, 64
    pixels = bytearray(width * height * 4)
    frames = []
    for image in range(13):
        case = "normal" if image < 9 else "enhanced"
        prefix = f"barrier-{case}-{image + 128}"
        buffers = {domain: (capture / (prefix + "-" + domain + ".bin")).read_bytes()
                   for domain in ("VRAM", "CGRAM", "OAM")}
        vram, cgram = buffers["VRAM"], buffers["CGRAM"]
        if tuple(map(len, buffers.values())) != (65536, 512, 544):
            raise ValueError("Unexpected native PPU buffer lengths")
        address = int.from_bytes(read(table + image * 3, 3), "little")
        count = read(address, 1)[0]
        if count == 0 or count > 32:
            raise ValueError("Invalid barrier OAM assembly")
        assembly = read(address + 1, count * 4)
        expected = []
        for part in range(count):
            flags, x, y, tile = assembly[part * 4:part * 4 + 4]
            expected.append((x if x < 128 else x - 256, y if y < 128 else y - 256,
                             (tile + 0x38) & 255, (flags & 0xC1) | 0x24, bool(flags & 32)))
        oam = buffers["OAM"]
        actual = []
        for index in range(128):
            x, y, tile, flags = oam[index * 4:index * 4 + 4]
            high = (oam[512 + index // 4] >> (index % 4 * 2)) & 3
            if flags & 63 == 0x24 and y < 224:
                actual.append((x | (high & 1) * 256, y, tile, flags, bool(high & 2)))
        origins = []
        for observed in actual:
            dx, dy = observed[0] - expected[0][0], observed[1] - expected[0][1]
            translated = Counter(((x + dx) & 511, (y + dy) & 255, tile, flags, size)
                                 for x, y, tile, flags, size in expected)
            if translated == Counter(actual):
                origins.append([dx, dy])
        if not origins:
            raise ValueError(f"PPU OAM is not aligned to source image {image}")
        # Native effect +18=38 supplies the tile offset, +11/04 selects OBJ
        # palette 2; OBSEL places these 4bpp tiles at byte C000. The PPU dump
        # is one frame after the corresponding source render-queue request.
        for part in reversed(range(count)):
            flags, x, y, tile = assembly[part * 4:part * 4 + 4]
            x = x if x < 128 else x - 256
            y = y if y < 128 else y - 256
            size = 16 if flags & 32 else 8
            if x < -31 or y < -31 or x + size > 33 or y + size > 33:
                raise ValueError("Barrier assembly exceeds its source canvas")
            for py in range(size):
                for px in range(size):
                    sx = size - 1 - px if flags & 64 else px
                    sy = size - 1 - py if flags & 128 else py
                    tile_number = (tile + 0x38 + sx // 8 + sy // 8 * 16) & 255
                    at = 0xC000 + tile_number * 32 + sy % 8 * 2
                    color = sum(((vram[at + plane // 2 * 16 + plane % 2] >> (7 - sx % 8)) & 1) << plane
                                for plane in range(4))
                    if not color:
                        continue
                    value = int.from_bytes(cgram[320 + color * 2:322 + color * 2], "little")
                    rgba = bytes([((value >> shift) & 31) * 255 // 31 for shift in (0, 5, 10)] + [255])
                    at = ((y + 31 + py) * width + image * 64 + x + 31 + px) * 4
                    pixels[at:at + 4] = rgba
        frames.append(dict(image=image, assembly=f"{address:06X}", parts=count, oamOrigin=origins[0],
                           ppuSha256={name: hashlib.sha256(data).hexdigest() for name, data in buffers.items()}))
    encoded = png(width, height, pixels)
    return encoded, dict(schema=1, romSha1=ROM_SHA1, frameSize=64, origin=[31, 31], frames=frames,
                         method="Native OAM assembly with frame-aligned PPU tiles/palette; no screenshot pixels.",
                         pngSha256=hashlib.sha256(encoded).hexdigest())


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--capture", type=Path, required=True)
    parser.add_argument("--output", type=Path, default=Path("XSharp/Assets/Sprites/X/X3BodyBarrier.png"))
    parser.add_argument("--check", action="store_true", help="Verify the packaged image and receipt without modifying either")
    args = parser.parse_args()
    encoded, receipt = compose(args.rom.read_bytes(), args.capture)
    manifest = Path("docs/parity/x3-body-barrier-art.json")
    if args.check:
        if args.output.read_bytes() != encoded or json.loads(manifest.read_text(encoding="utf-8")) != receipt:
            raise ValueError("Packaged X3 barrier art differs from native source buffers")
    else:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_bytes(encoded)
        manifest.write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8")
    print(f"Composed thirteen X3 barrier images ({len(encoded)} bytes).")


if __name__ == "__main__":
    main()
