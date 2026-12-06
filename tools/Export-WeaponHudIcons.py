"""Regenerate small per-game weapon icon atlases from retained native menu data.

No emulator, ROM, renderer or sound backend is required. The source packages
retain the pinned ROM identity, VRAM, CGRAM and original icon tile tables.
"""
import argparse
import base64
import hashlib
import json
from pathlib import Path
import struct
import zipfile
import zlib

ROOT = Path(__file__).resolve().parents[1]
WEAPONS = {
    "X1": ["buster", "homing_torpedo", "chameleon_sting", "rolling_shield", "fire_wave",
           "storm_tornado", "electric_spark", "boomerang_cutter", "shotgun_ice"],
    "X2": ["crystal_hunter", "bubble_splash", "silk_shot", "spin_wheel", "sonic_slicer",
           "strike_chain", "magnet_mine", "speed_burner", "giga_crush", "item_tracer", "buster"],
    "X3": ["acid_burst", "parasitic_bomb", "triad_thunder", "spinning_blade", "ray_splasher",
           "gravity_well", "frost_shield", "tornado_fang", "hyper_charge", "buster"],
}


def decode(game, encoded):
    with zipfile.ZipFile(encoded) as archive:
        meta = json.loads(archive.read("manifest.json"))
        if meta["Game"] != game:
            raise ValueError("Source game mismatch")
        vram, colors = archive.read("vram.bin"), archive.read("cgram.bin")
        table = base64.b64decode(meta["Tables"]["icon-tiles"])
    if len(vram) != 65536 or len(colors) != 512:
        raise ValueError("Invalid native graphics extent")
    names = WEAPONS[game]
    width = len(names) * 16
    pixels = bytearray(width * 16 * 4)
    icons = []
    for index, name in enumerate(names):
        row = 10 if game == "X3" and name == "buster" else index
        descriptor = (table[row] | 0x1400) if game == "X1" else int.from_bytes(table[row*2:row*2+2], "little")
        if game == "X3":
            descriptor |= 0x2800  # Native selected/bright icon palette.
        for y in range(16):
            for x in range(16):
                word = descriptor + x // 8 + y // 8 * 16
                tx, ty = (7-x%8 if word & 0x4000 else x%8), (7-y%8 if word & 0x8000 else y%8)
                address = (0x2000 + (word & 1023) * 32) & 65535
                color = sum(((vram[(address+(bit//2)*16+ty*2+(bit&1)) & 65535] >> (7-tx)) & 1) << bit for bit in range(4))
                if color:
                    at = (((word >> 10) & 7) * 16 + color) * 2
                    bgr = int.from_bytes(colors[at:at+2], "little")
                    channels = [(bgr >> shift) & 31 for shift in (0,5,10)]
                    rgba = bytes([(c << 3) | (c >> 2) for c in channels] + [255])
                    at = (y*width+index*16+x)*4
                    pixels[at:at+4] = rgba
        icons.append(dict(weapon=name, x=index*16, y=0, width=16, height=16))
    return width, bytes(pixels), dict(schema=1, game=game, sourceRomSha1=meta["RomSha1"], icons=icons)


def png(width, pixels):
    def chunk(name, data):
        return struct.pack(">I", len(data)) + name + data + struct.pack(">I", zlib.crc32(name+data))
    rows = b"".join(b"\0"+pixels[y*width*4:(y+1)*width*4] for y in range(16))
    return b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", width,16,8,6,0,0,0)) + chunk(b"IDAT", zlib.compress(rows,9)) + chunk(b"IEND",b"")


def export(root=ROOT):
    for game in WEAPONS:
        source = root / ("XSharp.Assets."+game) / "Menus/equipment.xmenu"
        width, pixels, metadata = decode(game, source)
        metadata["sourcePackageSha256"] = hashlib.sha256(source.read_bytes()).hexdigest().upper()
        destination = root / ("XSharp.Assets."+game) / "HUD"
        destination.mkdir(exist_ok=True)
        (destination / "WeaponIcons.png").write_bytes(png(width,pixels))
        (destination / "WeaponIcons.json").write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
        print(f"{game}: {len(metadata['icons'])} native weapon/HUD symbols")


if __name__ == "__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root",type=Path,default=ROOT)
    export(parser.parse_args().root)
