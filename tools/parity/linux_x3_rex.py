"""Observe X3 USA Doppler I $51 on an isolated BSNESv115+ core."""
from linux_movie_audit import require
from linux_x2_water import private
from linux_x3_boss_trace import BossTrace, MODES, OBJ_UPLOADS

FIRST, LAST = 1180, 2460
SITES = (
    0x009ABC, 0x00A1FF, 0x00E5CB, 0x00E5EA, 0x00E5FF, 0x01E0F1, 0x01E137,
    0x01E167, 0x01E182, 0x01E18F, 0x01E22C, 0x39C030, 0x04D0E8, 0x04936E,
    0x3CCA25, 0x3CCB29, 0x3CCB47, 0x3CCB74, 0x01D390, 0x01D3B2, 0x03B077,
    0x03B0DC, 0x03B133, 0x03B176, 0x03B193, 0x03B1A5, 0x3CB4CD,
)
TRACE = BossTrace(
    "Rex", FIRST, LAST, SITES,
    setup=" local applied=false\n",
    visit=r"""   if a==0x9ABC and not applied then
    assert(now==828)
    memory.write_u8(0x1FAE,10,"WRAM")
    memory.write_u8(0x1FAF,1,"WRAM")
    memory.write_u8(0x1FB5,0,"WRAM")
    applied=true
   end
   if applied then
    local function set(addr,v)memory.write_u16_le(addr,v,"WRAM")end
    if a==0xA1FF then
     memory.write_u8(0x1F18,3,"WRAM")
     memory.write_u8(0x1F1A,1,"WRAM")
    elseif a==0xE5CB then
     for _,addr in ipairs({0x1E5D,0x1E7A,0xB5,0x1E66,0x1E68,0x1E6E,0x1E70})do set(addr,2304)end
     for _,addr in ipairs({0x1E60,0x1E7C,0xB7,0x1E6A,0x1E78,0x1E6C,0x1E7E})do set(addr,512)end
     for _,addr in ipairs({0x1E9D,0x1EBA,0xB9})do set(addr,1280)end
     for _,addr in ipairs({0x1EA0,0x1EBC,0xBB})do set(addr,1536)end
     set(0x1EA2,384)
     set(0x1EA4,768)
    elseif a==0xE5EA then
     set(0x09DD,2512)
     set(0x09E0,480)
    elseif a==0xE5FF and now<1230 then
     set(0x1E6A,512)
     set(0x1E78,512)
    end
   end
   if now>=@FIRST@ or a==0xA1FF or a==0xE5CB or a==0xE5EA or a==0x9ABC then
""",
    buttons=r"""  joypad.set({Start=n==636 or n==720,Right=n>=1230 and w(0x1E5D)<2560,Left=false,
    B=n>=1530 and n%6<2,Y=n>=2200 and n%24<3,A=false,Up=false,Down=false},1)
""",
    check=" assert(applied)\n",
    extra=OBJ_UPLOADS,
)
script = TRACE.script
capture = TRACE.capture
compare = TRACE.compare


def completed_visits(sample):
    """Skip only an unfinished pass. Both presentations remain in the display check."""
    for n in range(1448, 2376):
        if sample(n)[0x9CB:0x9CD] != sample(n + 1)[0x9CB:0x9CD]:
            yield n


def first_window(w):
    # Effect slot $1838 is reused by the wall kick after the conversation.
    return w[0x1838] and w[0x1842] == 0x2A and w[0x183E] == 0x48


def actor_clocks(sample):
    """The scene controller precedes positive enemies and the pilot follows them."""
    from hashlib import sha256
    from struct import pack
    digest = sha256()
    visits = 0
    for n in completed_visits(sample):
        w = sample(n)

        def at(a, size=2):
            return int.from_bytes(w[a:a + size], "little")

        def pos(addr):
            return (at(addr + 4, 3), at(addr + 7, 3))

        r, pilot, partner = 0x0D18, 0x1818, 0x0CC8
        timers = (0x0D98, 0x0DD8, 0x0E18)
        counter = at(timers[0] + 52)
        require(all(at(t + 52) == counter for t in timers), f"Writer clocks at {n}")
        require(w[r + 18] == w[pilot + 18] == 6, f"Pilot queue at {n}")
        line = [w[0x9CB], w[0x9CC], at(0x1E5D), at(0x1E60), *pos(0x9D8),
                w[0x1F58], counter, w[r + 1], w[r + 2], w[r + 3], *pos(r),
                int.from_bytes(w[r + 26:r + 28], "little", signed=True),
                w[r + 39] & 127, w[r + 55], w[r + 15], w[r + 19], w[r + 23] & 127]
        if w[partner] and w[partner + 2]:
            require(w[partner + 18] == 0, f"Zero queue at {n}")
            line += [w[partner + 2], *pos(partner), at(partner + 60), w[partner + 15],
                     w[partner + 19], w[partner + 23] & 127]
        if first_window(w):
            line += [w[0x1852], w[0x1853]]
        digest.update(pack(f"<{len(line)}i", *line))
        visits += 1
    return visits, digest.hexdigest()


def verify_actors(root, sample):
    """Match the OAM submissions to their display, including overlaps with the message."""
    from collections import Counter
    from functools import lru_cache
    from hashlib import sha256
    from struct import pack_into, unpack_from
    from PIL import Image
    from linux_x3_flight import indices, rgb
    from linux_x3_tunnel import object_bounds, object_cutoffs

    @lru_cache(maxsize=1024)
    def opaque(size, flip, upper, lower):
        # Pack the two tile rows at their hardware stride for the existing decoder.
        tiles = upper.ljust(16 * 32, b"\x00") + lower
        return indices(tiles, [(0, 0, 0, flip, size)])

    obj = (root / "obj.bin").read_bytes()
    require(len(obj) == (LAST - FIRST + 1) * 16384, "Truncated OBJ capture")
    coverage = Counter()
    indexed, colors = sha256(), sha256()
    visits = 0
    complete = set(completed_visits(sample))
    for n in range(1448, 2376):
        current, display = sample(n), sample(n + 1)
        page = (n + 1 - FIRST) * 16384
        oam = display[8704:]
        cutoffs = object_cutoffs(oam)
        palette = unpack_from("<128H", display, 8448)
        rgb555 = [rgb(c) for c in palette]
        bgra = [0xFF000000 | (c & 31) << 19 | ((c >> 5) & 31) << 11 |
                ((c >> 10) & 31) << 3 for c in palette]
        visible, actors = {}, {}
        for slot in range(128):
            x, y, size = object_bounds(oam, slot)
            if y > 240:
                y -= 256
            if not (-size < x < 256 and -size < y < 224):
                continue
            tile, attr = oam[4 * slot + 2:4 * slot + 4]
            tile += (attr & 1) << 8
            row = (attr >> 1) & 7
            actor = None
            if 256 <= tile < 471 and row in (0, 1, 4, 5):
                actor = "pilot" if row & 1 else "body"
            elif 48 <= tile < 112 and row == 6:
                actor = "partner"

            def strip(t):
                a = page + t * 32
                if size == 8:
                    return obj[a:a + 32]
                b = page + ((t & ~15) | ((t + 1) & 15)) * 32
                return obj[a:a + 32] + obj[b:b + 32]

            lower = strip((tile & 256) | ((tile + 16) & 255)) if size == 16 else b""
            for (u, v), ink in opaque(size, attr & 192, strip(tile), lower).items():
                px, py = at = x + u, y + v
                if 0 <= px < 256 and 0 <= py < 224:
                    color = row * 16 + ink
                    if actor:
                        actors.setdefault(at, (actor, ink, bgra[color]))
                    if px < cutoffs.get((slot, py), 256):
                        visible.setdefault(at, (actor, rgb555[color]))

        w, h = current[0x1852:0x1854] if first_window(current) else (0, 0)
        plane = bytearray(256 * 224)
        rgba = bytearray(4 * len(plane))
        with Image.open(root / f"native-{n+1}.png") as pic:
            image = pic.convert("RGB")
        pixels = image.load()
        for at, (actor, ink, color) in actors.items():
            x, y = at
            offset = y * 256 + x
            plane[offset] = ink
            pack_into("<I", rgba, 4 * offset, color)
            owner, expected = visible[at]
            if 128 - w <= x <= 128 + w and 80 - h <= y < 80 + h:
                expected = (0, 0, 0)
                coverage["message"] += 1
            else:
                coverage[actor if actor == owner else "covered"] += 1
            if pixels[at] != expected:
                raise ValueError(f"{actor} pixel {at} at display {n+1}")
        # The timer patch splits a single dispatch over two presentations.
        # Keep both displays above. Hash the finished dispatch once.
        if n in complete:
            visits += 1
            indexed.update(plane)
            colors.update(rgba)
    return dict(visits=visits, pixels=dict(coverage), indices=indexed.hexdigest(),
                bgra=colors.hexdigest(), obj=sha256(obj).hexdigest())


def check_overlays(root, sample, obj):
    from hashlib import sha256
    from struct import unpack_from
    from x3_doppler_windows import panel_image, window_image

    panel, dialogue = sha256(), sha256()
    pixels = visits = glyphs = opaque = 0
    for n in range(1366, 1448):
        data = sample(n)
        x = unpack_from("<H", data, 0x151D)[0] - unpack_from("<H", data, 0x1E5D)[0] - 8
        y = unpack_from("<H", data, 0x1520)[0] - unpack_from("<H", data, 0x1E60)[0] - 24
        require((x, y) == (0, 31), f"Door placement at {n}")
        start = (n + 1 - FIRST) * 16384 + 8192
        image, count = panel_image(sample(n + 1), obj[start:start + 8192], x, y)
        if n < 1382:
            require(count == (0 if n == 1366 else 96), f"Door edges at {n}")
        panel.update(image)
        pixels += count
    for n in completed_visits(sample):
        data = sample(n)
        if not first_window(data):
            continue
        w, h = data[0x1852:0x1854]
        if not (w and h):
            continue
        image, ink = window_image(root, n + 1)
        area = (2 * w + 1) * (2 * h)
        require(sum(image[3::4]) == area, f"Message window area at {n}")
        dialogue.update(image)
        opaque += area
        glyphs += ink
        visits += 1
    return dict(panel=panel.hexdigest().upper(), pixels=pixels, visits=visits,
                dialogue=dialogue.hexdigest().upper(), glyphs=glyphs, opaque=opaque)


def check_room(root):
    """Check the item, player and two enemy records on their own visits."""
    data = (root / "low.bin").read_bytes()
    size = 8192 + 512 + 544
    require(len(data) == size * (LAST - FIRST + 1), "Missing memory record")

    def sample(n):
        return memoryview(data)[(n - FIRST) * size:(n - FIRST + 1) * size]

    for n, mode, action, request, x, sub, speed, left in (
            (1246, 2, 4, 0, 2532, 40, 376, 2304),
            (1247, 4, 4, 0x98, 2533, 160, 376, 2304),
            (1248, 6, 24, 0x9C, 2533, 160, 116, 2304),
            (1249, 6, 28, 0, 2534, 20, 116, 2306),
            (1250, 6, 28, 0, 2534, 136, 116, 2309),
            (1365, 6, 28, 0, 2586, 164, 116, 2560),
            (1366, 8, 28, 0x9E, 2587, 24, 116, 2560),
            (1367, 8, 30, 0, 2587, 24, 0, 2560),
            (1447, 8, 30, 0, 2587, 24, 0, 2560),
            (1448, 0, 30, 0x9E, 2587, 24, 376, 2560)):
        row = sample(n)

        def word(addr):
            return int.from_bytes(row[addr:addr + 2], "little")

        actual = (row[0x1519], row[0x9DA], row[0xA7B], word(0x9DD), row[0x9DC], word(0x9F2), word(0x1E5D))
        require(actual == (mode, action, request, x, sub, speed, left), f"Crossing at {n}: {actual}")

    n = 1366
    for image, duration in ((8, 16), (7, 4), (6, 4), (4, 2), (5, 4), (4, 2), (0, 16), (1, 4),
                            (2, 4), (3, 4), (0, 4), (1, 4), (2, 4), (3, 4), (4, 2), (5, 4)):
        for _ in range(duration):
            require(sample(n)[0x1519] == 8 and sample(n)[0x152F] & 127 == image, f"Closing image at {n}")
            n += 1
    require(n == 1448 and sample(n)[0xD1A] == 2 and sample(n)[0xD2B] == 8, "Late actor handoff")
    for n, step, image in ((1770, 2, 60), (1786, 4, 61), (1794, 6, 0), (2226, 8, 0),
                           (2227, 10, 3), (2293, 12, 8)):
        row = sample(n)
        require(row[0xCCA] == step and row[0xCDF] & 127 == image, f"Partner state at {n}")
    for n in range(2314, 2377):
        row = sample(n)
        flash = n == 2315 or (2315 < n < 2375 and n % 4 < 2)
        require(row[0xD4F] == (max(0, 2375 - n) if n >= 2315 else 0), f"Damage timer at {n}")
        require((row[0xD29] & 14, row[0x1829] & 14) == ((0, 2) if flash else (8, 10)),
                f"Pilot selector at {n}")
    require(sample(1794)[0x1F38] == 0x21 and not sample(1795)[0x1F38], "Message transfer")
    result = {"admission": 1247, "closing": 1366, "start": 1448, "first_message": 1794,
              "damage": 2315, "clocks": actor_clocks(sample)}
    # Older pairs predate the OBJ bank capture.
    if (root / "obj.bin").is_file():
        result["actors"] = verify_actors(root, sample)
        result["overlays"] = check_overlays(root, sample, (root / "obj.bin").read_bytes())
    return result


if __name__ == "__main__":
    TRACE.main(__doc__, check_room)
