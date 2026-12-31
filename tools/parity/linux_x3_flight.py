"""Compare X3's opening aircraft, player, partner and weapon displays on BSNESv115+."""
import csv
from hashlib import sha256
from struct import pack, unpack_from

import annotated_routines as asm
from linux_movie_audit import require
from linux_x3_boss_trace import BossTrace

FIRST, LAST = 1720, 2950
SITES = (0x009ABC, 0x04811F, 0x049592, 0x0495EC, 0x049633, 0x07C346, 0x049672,
         0x049685, 0x0496AF, 0x0496D9, 0x0496DC, 0x0496E8, 0x049702, 0x02F5AB,
         0x04976E, 0x04977C, 0x04A407, 0x04A450, 0x03A908, 0x0497AB, 0x03A85C,
         0x03A8C4, 0x03A8F6, 0x03A90B, 0x03A926, 0x03A970, 0x03A984, 0x03A99D,
         0x03A9A7, 0x03BAEE, 0x03A9FF, 0x049752, 0x03BAD0, 0x03BAE6, 0x03BAEA)
TRACE = BossTrace(
    "Flight", FIRST, LAST, SITES,
    setup="",
    visit="   if now>=800 then\n",
    buttons=r"""  joypad.set({Start=n==636 or n==720,Right=false,Left=false,
    B=b(0x1F3F)>=128 and n%6<2,Y=false,A=false,Up=false,Down=false},1)
""",
    check="",
    extra=r"""   if n%8==0 then
    local vr=assert(io.open(out.."vram-"..n..".bin","wb"))
    local vb=memory.read_bytes_as_array(0x8000,32768,"VRAM")
    local j=vb[0]~=nil and 0 or 1
    for p=j,32767+j,256 do vr:write(string.char(table.unpack(vb,p,p+255)))end
    vr:close()
   end
""",
)


def word(row, pos):
    return unpack_from("<H", row, pos)[0]


def pilot_tiles(image, pose):
    """Read only the DMA pages. Dimensions and layering come from live OAM."""
    base = 0x2CE45  # $05:CE45
    pos = base + unpack_from("<H", image, base+pose*2)[0]
    result = bytearray(64*32)
    while image[pos]:
        size, src, bank, dest = unpack_from("<BHBH", image, pos)
        src = bank*32768+(src & 0x7FFF)
        begin = ((dest & 0x7FFF)-0x6000)*2
        require(begin >= 0 and begin+size*16 <= len(result), "Invalid flight DMA")
        result[begin:begin+size*16] = image[src:src+size*16]
        if dest & 0x8000:
            break
        pos += 6
    return result


def objects(oam):
    for i in range(128):
        x, y, tile, attrs = oam[4*i:4*i+4]
        flags = oam[512+i//4] >> (2*(i % 4))
        x -= (flags & 1) << 8
        size = 16 if flags & 2 else 8
        if y > 240:
            y -= 256
        if -size < x < 256 and -size < y < 224:
            yield (attrs >> 1) & 7, x, y, tile+((attrs & 1) << 8), attrs, size


def indices(tiles, parts):
    """Build index coordinates relative to X. Lower OAM addresses win overlaps."""
    pixels = {}
    for ox, oy, first, attr, size in parts:
        for y in range(size):
            v = size-1-y if attr & 128 else y
            for x in range(size):
                u = size-1-x if attr & 64 else x
                tile = first + 16*(v//8) + u//8
                address = tile*32 + (v % 8)*2
                index = sum(((tiles[address+j] >> (7-u%8)) & 1) << k
                            for k, j in enumerate((0, 1, 16, 17)))
                if index:
                    pixels.setdefault((ox+x, oy+y), index)
    return pixels


def frame_hash(poses):
    digest = sha256()
    for pose in sorted(poses):
        parts, pixels, _ = poses[pose]
        left = min(x for x, *_ in parts)
        top = min(y for _, y, *_ in parts)
        right = max(x + size for x, _, _, _, size in parts)
        bottom = max(y + size for _, y, _, _, size in parts)
        digest.update(pack("<4i", left, top, right-left, bottom-top))
        digest.update(bytes(pixels.get((x, y), 0) for y in range(top, bottom) for x in range(left, right)))
    return digest.hexdigest()


def rgb(value):
    return tuple((c << 3) | (c >> 2) for c in (value & 31, (value >> 5) & 31, (value >> 10) & 31))


def check_pilot(root, sample, image):
    from PIL import Image

    poses = {}
    compared = masked = 0
    palette = image[0x62400:0x62420]
    colors = [rgb(value) for value in unpack_from("<16H", palette)]
    # $1E5D/$1E60 are the camera registers after actor motion. The next
    # display has that update's OAM, colors and video. Count any earlier
    # sprite rectangle as a potential occluder, even on a transparent dot.
    for n in range(1970, LAST+1):
        cpu, display = sample(n-1), sample(n)
        x = word(cpu, 0x9DD) - word(cpu, 0x1E5D)
        y = word(cpu, 0x9E0) - word(cpu, 0x1E60)
        pose = cpu[0x9EF] & 127
        require(display[8192+32*9:8192+32*10] == palette, f"X colors {n}")
        parts, before = [], []
        for row, u, v, tile, attr, size in objects(display[8704:]):
            if row == 1:
                parts.append((u-x, v-y, tile, attr, size))
            elif not parts:
                before.append((u, v, size))
        if pose not in poses:
            tiles = pilot_tiles(image, pose)
            poses[pose] = (parts, indices(tiles, parts), tiles)
        layout, pixels, tiles = poses[pose]
        require(parts and parts == layout, f"Pilot assembly {n}")
        if n % 8 == 0:
            vram = (root / f"vram-{n}.bin").read_bytes()
            for _, _, start, _, size in parts:
                for i in ((0, 1, 16, 17) if size == 16 else (0,)):
                    pos = (start+i)*32
                    require(vram[16384+pos:16416+pos] == tiles[pos:pos+32], f"Pilot tiles {n}")
        with Image.open(root / f"native-{n}.png") as pic:
            screen = pic.convert("RGB")
        for (u, v), idx in pixels.items():
            px, py = x+u, y+v
            if any(xx <= px < xx+s and yy <= py < yy+s for xx, yy, s in before):
                masked += 1
                continue
            require(screen.getpixel((px, py)) == colors[idx], f"Pilot RGB at {n} {px},{py}")
            compared += 1
    return dict(images=frame_hash(poses), compared=compared, masked=masked)


def check_impacts(sample):
    updates = 0
    for n in range(2097, 2235):
        row = sample(n)
        flashes = [row[d:d+32] for d in range(0x1818, 0x1D18, 32)
                   if row[d] and word(row, d+10) == 0x0109]
        shot, tick = divmod(n-2099, 8)
        if 0 <= shot < 13 and tick < 7:
            require(len(flashes) == 1, f"Missing or duplicate flash at {n}")
            effect, = flashes
            require((word(effect, 5), word(effect, 8)) == (2452+16*shot, 366), f"Contact at {n}")
            require((effect[22], effect[23], effect[15]) ==
                    (23, 0x80 if tick < 4 else 0x81 if tick < 6 else 0x82, 128 if tick == 6 else 0),
                    f"Impact image at {n}")
            updates += 1
        else:
            require(not flashes, f"Unexpected pellet flash at {n}")
    return updates


def check_partner(root, sample, image):
    from PIL import Image

    for n in range(2198, 2222):
        display = sample(n)
        require(display[8192+32*14:8192+32*16] == image[0x63580:0x635C0], f"Slash colors {n}")
        require(any(row == 7 and attr >> 4 & 3 == 3 for row, _, _, _, attr, _ in objects(display[8704:])),
                f"Missing saber {n}")

    for n, state in ((2414, 2), (2415, 2), (2416, 4), (2417, 0), (2506, 2), (2784, 4), (2834, 6)):
        require(sample(n)[0x181A] == state, f"Dialogue window {n}")
    require([word(sample(n), 0xA4) for n in range(2414, 2417)] == [8, 8, 0], "Font grant")
    # $87 has two cells. The $03:BAD1 path can hold the first one
    # halfway through a delay. It always lets the second one finish.
    remaining, pose = 8, 0
    opened = []
    # The four changed points are relative to the partner's anchor.
    points = ((-2, -4), (-1, -4), (0, -3), (-1, -3))
    palette = unpack_from("<16H", image, 0x63580)
    for n in range(2415, 2835):
        old, row, display = sample(n-1), sample(n), sample(n+1)
        if pose or (old[0x1F50] == 1 and old[0x1F51] == 0):
            remaining -= 1
            if not remaining:
                pose = 0 if pose == 99 else 99
                remaining = 8
                if pose:
                    opened.append(n)
        require((row[0xCDF], row[0xCDB], row[0xCD7]) == (128+pose, remaining, 128 if pose else 0),
                f"Speech cell {n}")
        x, y = word(row, 0xCCD)-word(row, 0x1E5D), word(row, 0xCD0)-word(row, 0x1E60)
        require(display[8192+32*14:8192+32*15] == image[0x63580:0x635A0], f"Partner colors {n}")
        with Image.open(root / f"native-{n+1}.png") as pic:
            screen = pic.convert("RGB")
        for (dx, dy), index in zip(points, (10, 8, 7, 8) if pose else (11, 11, 11, 10)):
            require(screen.getpixel((x+dx, y+dy)) == rgb(palette[index]), f"Partner face {n}")
    return opened


def effect_records(data):
    rows = []
    for i in range(0x1818, 0x1D18, 32):
        b = data[i:i+32]
        if not b[0]:
            continue
        kind = int.from_bytes(b[10:12], 'little')
        if (kind, b[22]) not in ((16, 0xA8), (0x0502, 8)):
            continue
        x, y = (int.from_bytes(b[j:j+3], 'little') for j in (4, 7))
        vx, vy = (int.from_bytes(b[j:j+2], 'little', signed=True) for j in (26, 28))
        pose = b[23] & 127
        if kind != 16:
            # $01:F31C leaves old speeds in place. No integrator reads them.
            vx = vy = 0
        rows.append((kind, x, y, pose, vx, -vy, b[14], b[18], b[17] >> 1 & 7, b[17] >> 4 & 3))
    return sorted(rows)


def effect_fingerprint(samples):
    """Match X3IntroStageTests. Keep all updates, including empty ones.
    The effect list is independent of slot order. Retained velocity words
    have no meaning for the stationary child.
    """
    actors = sha256()
    seeds = sha256()
    shown = [0, 0]
    for t, data in samples:
        rows = effect_records(data)
        actors.update(pack("<i", len(rows)))
        for row in rows:
            actors.update(pack("<10i", *row))
            if row[6]:
                shown[row[0] != 16] += 1
        # At 1138 the carrier hits the floor and issues a separate burst.
        if t <= 1137:
            seeds.update(pack("<i", word(data, 0x09D6)))
    return dict(visible=shown, actors=actors.hexdigest(), seeds=seeds.hexdigest())


def check_trails(root, sample, image):
    """Recover the five diagonal poses from the uploaded $CB tiles.
    Compare the actual sprite descriptors before any BG color operation.
    """
    from collections import Counter
    from native_sprite_assemblies import TABLES, parts, pointer

    palette = asm.read(image, 0x0CF0C8, 32)
    tiles = (root / f"vram-{FIRST}.bin").read_bytes()[0x7E00:0x7FC0]
    table = pointer(image, TABLES["X3"].root + 3*0xA8)
    poses = {}
    for pose in range(4, 9):
        layout = list(parts("X3", image, pointer(image, table + 3*pose)))
        poses[pose] = layout, indices(tiles, layout), tiles
    submitted, dropped = 0, []
    for n in range(FIRST + 1, 2250):
        cpu, display = sample(n - 1), sample(n)
        require(display[8192+32*13:8192+32*14] == palette, f"Trail palette at {n}")
        if n % 8 == 0:
            vram = (root / f"vram-{n}.bin").read_bytes()
            require(vram[0x7E80:0x7FC0] == tiles[128:], f"Trail tiles at {n}")
        visible = Counter((x, y, tile - 0x1F0, flags & 0xC0, size)
                          for row, x, y, tile, flags, size in objects(display[8704:])
                          if row == 5 and 0x1F4 <= tile < 0x1FE)
        predicted = Counter()
        for kind, x, y, pose, _, _, shown, *_ in effect_records(cpu):
            if kind != 16 or not shown:
                continue
            dx = (x >> 8) - word(cpu, 0x1E5D)
            dy = (y >> 8) - word(cpu, 0x1E60)
            for u, v, tile, flags, size in poses[pose][0]:
                if -size < dx+u < 256 and -size < dy+v < 224:
                    predicted[dx+u, dy+v, tile, flags & 0xC0, size] += 1
        require(not visible - predicted, f"Unexpected displayed trail at {n}")
        submitted += sum(visible.values())
        dropped.extend((n, *entry) for entry in (predicted - visible).elements())
    return dict(tiles=frame_hash(poses), pieces=submitted, absent=dropped,
                palette=sha256(palette).hexdigest())


def check_room(root):
    data = (root / "low.bin").read_bytes()
    require(len(data) == (LAST-FIRST+1)*9248, "Incomplete flight capture")
    with (root / "calls.csv").open() as events:
        calls = [(int(r["n"]), int(r["pc"])) for r in csv.DictReader(events)]
    for site, expected in ((0x04811F, [1219]), (0x04A450, list(range(2098, 2203, 8))),
                           (0x03A9A7, [2414]), (0x03BAEE, [2835])):
        require([n for n, pc in calls if pc == site] == expected, f"Flight pass {site:X}")

    def sample(n):
        return data[(n-FIRST)*9248:(n-FIRST+1)*9248]

    image = asm.load_game("X3")
    # $04:811F received the first gameplay visit at 1219.
    effects = effect_fingerprint((n - 1219, sample(n)) for n in range(FIRST, 2380))
    return dict(flash=check_impacts(sample), opens=check_partner(root, sample, image),
                effects=effects, trails=check_trails(root, sample, image), **check_pilot(root, sample, image))


if __name__ == "__main__":
    TRACE.main(__doc__, check_room)
