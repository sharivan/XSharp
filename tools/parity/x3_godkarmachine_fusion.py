"""Independent BSNESv115+ measurements for the Doppler I room introduction.

Input data stays in the private capture pair. The managed tests replay the
same controller inputs and compare the resulting digests without a ROM.
"""
import csv
from hashlib import sha256
from struct import pack, pack_into, unpack_from

from linux_movie_audit import require
from x3_doppler_windows import object_plane, objects, panel_image, window_image


def entry_digests(root, first):
    from PIL import Image, ImageChops, ImageDraw
    from linux_x3_tunnel import object_bounds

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

    def page(t):
        return pages[samples[t - first]["VRAM"]][0xE000:]

    def wait_plane(t):
        data = row(t)
        oam = data[8704:]
        layout = []
        for slot in range(128):
            number, attr = oam[slot * 4 + 2:slot * 4 + 4]
            if (attr & 15) != 2:
                continue
            x, y, side = object_bounds(oam, slot)
            if -side < x < 256 and -side < y < 224:
                layout.append((x, y, side, number, attr))
        tiles = pages[samples[t - first]["VRAM"]][0xC000:0xE000]
        pixels = object_plane(tiles, tuple(layout))
        require(len(pixels) == 525, f"Wait sprite coverage on {t}: {len(pixels)}")
        cgram = unpack_from("<128H", data, 8448)
        bgra = bytearray(256 * 224 * 4)
        for i, value in pixels.items():
            v = cgram[value]
            pack_into("<I", bgra, 4 * i, 0xFF000000 | (v & 31) << 19 | (v >> 5 & 31) << 11 | (v >> 10 & 31) << 3)
        return bgra

    def officer_sample(t):
        pixels, cgram = objects(row(t), page(t))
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
        active = 2212 <= tick <= 2276
        with Image.open(root / f"native-{tick}.png") as image:
            data = image.convert("RGB").point([v >> 3 for v in range(256)] * 3)
        pen = ImageDraw.Draw(data)
        # OAM extents of X and the two gauges. These don't belong to
        # either background or to the boss. Do not mask either officer.
        for box in ((9, 44, 22, 95), (13, 157, 42, 190), (233, 12, 246, 95)):
            pen.rectangle(box, 0)
        raw.update(data.tobytes())
        if not active:
            return data.tobytes(), 0

        # Keep the old single-width projection as a separate diagnostic.
        # The packaged test now uses the raw video digest above. The
        # difference proves the reference still exercises the live writes.
        left, right = row(tick)[0xD4D:0xD4F]
        top = data.crop((0, 0, 256, 13))
        pen.rectangle((left, 0, right, 12), (31, 31, 31))
        pen.rectangle((233, 12, 246, 95), 0)
        delta = ImageChops.difference(data.crop((0, 0, 256, 13)), top)
        changed = sum(count for count, color in delta.getcolors(256 * 13) if color != (0, 0, 0))
        require(changed > 0, f"No scanline change at {tick}")
        return data.tobytes(), changed

    door, window = sha256(), sha256()
    panel_pixels = glyph_pixels = 0
    player = sha256()
    wait = bytearray()
    wait_pixels = sha256()
    parts = sha256()
    raw, room = sha256(), sha256()
    count = scanline_pixels = 0
    for n in range(1230, 2679):
        w = row(n)

        def word(p):
            return unpack_from("<H", w, p)[0]

        def coordinate(p):
            return int.from_bytes(w[p:p + 3], "little")

        player.update(pack("<10i", word(0x1E5D), word(0x1E60), w[0x9CB], w[0x9CC],
                           coordinate(0x9DC), coordinate(0x9DF), word(0x9F2), word(0x9F4),
                           w[0x1F5F] >> 7, w[0x1579] if n < 1554 else 0))
        if n >= 1555:
            # Player $04:B90F runs before the text job. Bit's visible ID
            # also satisfies the selector for X's open-mouth animation.
            previous = row(n - 1)
            speaking = previous[0x60] and not previous[0x1F51] and previous[0x1F50] == 2
            require(w[0xA85] == (0x87 if speaking else 0x50), f"Wait selector on {n}")
            wait.append(w[0x9EF] & 127)
            wait_pixels.update(wait_plane(n + 1))
        if n < 1554 and w[0x1579] in (4, 8):
            x, y = word(0x157D) - word(0x1E5D) - 8, word(0x1580) - word(0x1E60) - 24
            image, pixels = panel_image(row(n + 1), page(n + 1), x, y)
            door.update(pack("<3i", w[0x1579], x, y))
            door.update(image)
            panel_pixels += pixels
        if 1606 <= n < 2182:
            image, pixels = window_image(root, n + 1)
            window.update(image)
            glyph_pixels += pixels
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
            image, changed = scene(n)
            room.update(image)
            scanline_pixels += changed
    # $07:8B1D snapshots the colors before this visit's $33 pass.
    require(row(1572)[0x322:0x400] == row(2542)[0x2022:0x2100], "Room palette backup changed")
    object_plane.cache_clear()
    return dict(player=player.hexdigest().upper(), officers=parts.hexdigest().upper(),
                wait=sha256(wait).hexdigest().upper(), talk=wait.count(99),
                wait_pixels=wait_pixels.hexdigest().upper(),
                door=door.hexdigest().upper(), panel_pixels=panel_pixels,
                window=window.hexdigest().upper(), glyph_pixels=glyph_pixels,
                raw=raw.hexdigest().upper(), scanline_pixels=scanline_pixels,
                room=room.hexdigest().upper(), pixels=count, pages=len(pages))


def raster_window(root, first):
    """Read the previous-width height at both expanding edges of the display."""
    from PIL import Image

    low = (root / "low.bin").read_bytes()

    def row(tick):
        offset = (tick - first) * 9248
        return memoryview(low)[offset:offset+9248]

    with (root / "calls.csv").open() as source:
        calls = {(int(r["n"]), int(r["pc"])): int(r["clock"])
                 for r in csv.DictReader(source) if int(r["d"]) == 0xD18}
    setup, = [n for n, pc in calls if pc == 0x078C2A]
    require(first <= setup - 1 and len(row(setup + 64)) == 9248, "Truncated raster trace")
    records = bytearray()
    for tick in range(setup, setup + 65):
        left, right = row(tick)[0xD4D:0xD4F]
        prior = row(tick - 1)
        old_left, old_right = prior[0xD4D:0xD4F]
        dispatch = calls[tick, 0x078AA3]
        if tick == setup:
            require(left == right == 176 and
                    dispatch < calls[tick, 0x078C11] < calls[tick, 0x078C14] < calls[tick, 0x078C2A],
                    "Expected one column before window enable")
            columns = [left]
        else:
            require(left < old_left and right >= old_right and dispatch < calls[tick, 0x078C6D],
                    f"Left register at {tick}")
            if old_right < 255:
                require(right > old_right and dispatch < calls[tick, 0x078C5B] < calls[tick, 0x078C6D],
                        f"Right register at {tick}")
            columns = [*range(left, old_left), *range(old_right + 1, right + 1)]
        with Image.open(root / f"native-{tick}.png") as frame:
            image = frame.convert("RGB")
        # BG and OBJ samples are buffered. The current $2126/7 writes
        # appear in the visible scan after the initial rows of old color.
        split = None
        for x in columns:
            height = 12 if 233 <= x <= 246 else 32  # Exclude the gauge.
            white = [min(image.getpixel((x, y))) >= 248 for y in range(height)]
            count = white.count(False)
            require(0 < count < height and white == sorted(white), f"Split at {tick}, x={x}")
            if split is None:
                split = count
            require(split == count, f"Different register rows at {tick}")
        records.extend((prior[0x9EF] & 127, prior[0x9EB], left, right, split))
    return setup, sha256(records).hexdigest().upper()
