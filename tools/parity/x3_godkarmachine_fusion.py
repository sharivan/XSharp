"""Independent BSNESv115+ measurements for the Doppler I room introduction.

Input data stays in the private capture pair. The managed tests replay the
same controller inputs and compare the resulting digests without a ROM.
"""
import csv
from functools import lru_cache
from hashlib import sha256
from struct import pack, pack_into, unpack_from

from linux_movie_audit import require
from linux_x3_tunnel import object_bounds, tile_pixel


def entry_digests(root, first):
    from PIL import Image, ImageDraw

    low = (root / "low.bin").read_bytes()
    with (root / "samples.csv").open() as source:
        samples = list(csv.DictReader(source))
    pages = {}
    with (root / "vram.bin").open("rb") as source:
        for sample in samples:
            key = sample["VRAM"]
            if key not in pages:
                data = source.read(65536)
                require(len(data) == 65536 and sha256(data).hexdigest().upper() == key, "Wrong VRAM page")
                pages[key] = data
        require(not source.read(1), "Extra VRAM page")

    def row(n):
        offset = (n - first) * 9248
        return memoryview(low)[offset:offset + 9248]

    @lru_cache(maxsize=128)
    def officers(tiles, sprites):
        # Each OBJ row can wrap horizontally on its 16-tile page.
        # The first nontransparent submission wins.
        pixels = {}
        for x, y, size, number, attr in sprites:
            for dy in range(size):
                v = size - 1 - dy if attr & 128 else dy
                for dx in range(size):
                    u = size - 1 - dx if attr & 64 else dx
                    if not (0 <= x + dx < 256 and 0 <= y + dy < 224):
                        continue
                    tile = ((number + 16 * (v // 8)) & 240) | ((number + u // 8) & 15)
                    ink = tile_pixel(tiles, 0, tile, u & 7, v & 7, 4)
                    if ink:
                        pixels.setdefault((y + dy) * 256 + x + dx, ((attr >> 1) & 7) * 16 + ink)
        return pixels

    def officer_sample(t):
        data = row(t)
        oam = data[8704:]
        layout = []
        for slot in range(128):
            x, y, size = object_bounds(oam, slot)
            if y > 240:
                y -= 256
            number, attr = oam[slot * 4 + 2:slot * 4 + 4]
            if (-size < x < 256 and -size < y < 224 and attr & 1 and number < 240
                    and (attr >> 1 & 7) in (6, 7)):
                layout.append((x, y, size, number, attr))
        page = pages[samples[t - first]["VRAM"]]
        pixels = officers(page[0xE000:], tuple(layout))
        cgram = unpack_from("<128H", data, 8448)
        colors = [0xFF000000 | (v & 31) << 19 | (v >> 5 & 31) << 11 | (v >> 10 & 31) << 3
                  for v in cgram]
        indices = bytearray(256 * 224)
        bgra = bytearray(4 * len(indices))
        for i, index in pixels.items():
            indices[i] = index & 15
            pack_into("<I", bgra, i * 4, colors[index])
        return indices, bgra, len(pixels)

    def scene(n):
        # Use one physical presentation for every controller visit.
        # OAM/CGRAM are buffered, $2126/7 change on the visible scan.
        tick = n + 1
        window = 2212 <= tick <= 2276
        with Image.open(root / f"native-{tick}.png") as image:
            data = image.convert("RGB").point([v >> 3 for v in range(256)] * 3)
        pen = ImageDraw.Draw(data)
        # OAM extents of X and the two gauges. These don't belong to
        # either background or to the boss. Do not mask either officer.
        for box in ((9, 44, 22, 95), (13, 157, 42, 190), (233, 12, 246, 95)):
            pen.rectangle(box, 0)
        if window:
            # The first live edge settles by line 13. The engine draws
            # one rectangle for the whole update and has no raster beam.
            pen.rectangle((0, 0, 255, 12), 0)
        return data.tobytes()

    player = sha256()
    parts = sha256()
    room = sha256()
    count = 0
    for n in range(1230, 2679):
        w = row(n)

        def word(p):
            return unpack_from("<H", w, p)[0]

        def coordinate(p):
            return int.from_bytes(w[p:p + 3], "little")

        player.update(pack("<10i", word(0x1E5D), word(0x1E60), w[0x9CB], w[0x9CC],
                           coordinate(0x9DC), coordinate(0x9DF), word(0x9F2), word(0x9F4),
                           w[0x1F5F] >> 7, w[0x1579] if n < 1554 else 0))
        if 2181 <= n <= 2550:
            for slot in (0x1818, 0x1838, 0x1858):
                require(w[slot + 10] == 0x33 and w[slot + 19] == (4 if n < 2550 else 3),
                        f"Palette clock at {slot:04X} on {n}")
        if n >= 2182:
            require(bool(w[0x1F5F] & 128) == (n < 2550), f"Palette hold at {n}")
            require(word(0xBB) == 1792 - min(256, 16 * max(0, n - 2295)), f"BG2 shadow at {n}")
        if 1574 <= n <= 2276:
            for base in (0xD58, 0xD98):
                parts.update(pack("<5i", word(base + 5), word(base + 8), word(base + 26),
                                  word(base + 28), w[base + 23] & 127))
            indices, bgra, pixels = officer_sample(n + 1)
            parts.update(indices)
            parts.update(bgra)
            count += pixels
        if n >= 2182:
            room.update(scene(n))
    # $07:8B1D snapshots the colors before this visit's $33 pass.
    require(row(1572)[0x322:0x400] == row(2542)[0x2022:0x2100], "Room palette backup changed")
    officers.cache_clear()
    return dict(player=player.hexdigest().upper(), officers=parts.hexdigest().upper(),
                room=room.hexdigest().upper(), pixels=count, pages=len(pages))
