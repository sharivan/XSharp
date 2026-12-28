"""Regenerate small per-game weapon icon atlases from retained native gameplay HUD captures.

No emulator, ROM, renderer or sound backend is required. The source packages
retain the pinned ROM identity, native core, selector and unscaled pixels.
"""
import argparse
import base64
import hashlib
import json
from pathlib import Path
import struct

# The atlas check includes the DEFLATE stream. Classic zlib and newer
# zlib-ng versions choose a different final match for the same X1 pixels.
# Keep the standalone exporter usable on hosts with bundled zlib-ng.
try:
    from zlib_ng import zlib_ng as zlib
except ModuleNotFoundError:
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


def decode(game, source):
    meta = json.loads(Path(source).read_text(encoding="utf-8"))
    if meta["game"] != game:
        raise ValueError("Source game mismatch")
    if meta["schema"] != 1 or (meta["width"],meta["height"]) != (12,11):
        raise ValueError("Invalid gameplay HUD extent")
    if [entry["weapon"] for entry in meta["entries"]] != WEAPONS[game]:
        raise ValueError("Unexpected native gameplay weapon order")
    width = len(meta["entries"]) * 12
    pixels = bytearray(width * 11 * 4)
    icons = []
    for index, entry in enumerate(meta["entries"]):
        rgba = base64.b64decode(entry["rgba"],validate=True)
        if len(rgba) != 12*11*4 or any(rgba[at] != 255 for at in range(3,len(rgba),4)):
            raise ValueError("Opaque native lower-cap pixels required")
        for y in range(11):
            pixels[(y*width+index*12)*4:(y*width+index*12+12)*4] = rgba[y*48:(y+1)*48]
        icons.append(dict(weapon=entry["weapon"],x=index*12,y=0,width=12,height=11))
    return width, bytes(pixels), dict(schema=2,game=game,sourceRomSha1=meta["romSha1"],
                                    sourceCore=meta["core"],icons=icons)


def png(width, pixels):
    def chunk(name, data):
        return struct.pack(">I", len(data)) + name + data + struct.pack(">I", zlib.crc32(name+data))
    rows = b"".join(b"\0"+pixels[y*width*4:(y+1)*width*4] for y in range(11))
    return b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", width,11,8,6,0,0,0)) + chunk(b"IDAT", zlib.compress(rows,9)) + chunk(b"IEND",b"")


def export(root=ROOT):
    for game in WEAPONS:
        source = root / "EnemyExtractor/Data/WeaponHud" / (game+".json")
        width, pixels, metadata = decode(game, source)
        # The original packet digests cover the CRLF exports. Git stores
        # LF in the index and may convert on checkout. Keep every other byte.
        packet = source.read_bytes().replace(b"\r\n", b"\n").replace(b"\n", b"\r\n")
        metadata["sourcePacketSha256"] = hashlib.sha256(packet).hexdigest().upper()
        destination = root / ("XSharp.Assets."+game) / "HUD"
        destination.mkdir(exist_ok=True)
        (destination / "WeaponIcons.png").write_bytes(png(width,pixels))
        (destination / "WeaponIcons.json").write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
        print(f"{game}: {len(metadata['icons'])} native weapon/HUD symbols")


if __name__ == "__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root",type=Path,default=ROOT)
    export(parser.parse_args().root)
