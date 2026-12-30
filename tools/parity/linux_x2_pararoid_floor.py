"""B164/B165. First room after a controlled X2 stage 01, checkpoint 1 entry.

Read a private normal-speed / paused BSNES pair. Actor data is from the
producer. The OBJ list, graphics and palette belong to the next display.
"""
from collections import Counter
from hashlib import sha256
from pathlib import Path
import struct

from annotated_routines import load_game
from linux_movie_audit import playback_checks, require
from linux_x2_pararoid_order import Plane, colors, coverage, fetch_rows, inked
from linux_x2_water import rgb5, u16
from native_obj_order import Submission, project, unpack

FIRST = 1398
LAST = 2269
FRONT = (0x1500, 0x1502, 0x1506, 0x1404, 0x1504, 0x1508, 0x150A)
PARENT = 0x1200
COVERS = (0x1406, 0x150C)
PAIRS = ((0x1504, 0x1508), (0x1506, 0x1404), (0x1404, 0x1508), (0x1404, 0x1504))


RECEIPT = {
    "video": "11afe0840dc06c2e968d0eb16fbb25b9a24e0a6165e2f07338ed88ce714dacb4",
    "WRAM": "b5a7c987515c1c13b7304ef343488fc0760c88ce1873699e6664a3e9562d355b",
    "VRAM": "c86032cf9e814bf99cfcbac0ee66831cde3a68c7618c440800b2ce96123ffed8",
    "OAM": "97127b7fb7b090cd65c1ce479312eb4440dfeb5963ab56cd8bdad1e6b22d108a",
    "CGRAM": "ad790120d99eb8f5b784f3ebbdab26d815c54f5952ee33eeb1d616410dfda0c6",
    "pad.tsv": "45bca5eb17c08c82493c621ab520d92dc3c9697849c74a9d296867d302e2b51b",
    "domains.csv": "1c169e7cf080e2be76bb87827d9642b6128e26829b62b27a683f86834abc0007",
    "events.tsv": "069ed0bad1b795d2a44a0706a0ace8cad23758472b76766e93f81414c97e92ae",
    "state.tsv": "9013991751e26e763477c343688b7c8b36a51d3420d8fb9f7a76d4a61292ada4"
}


def confirm_pair(root):
    """Fast-forward, a changed route or a substituted buffer invalidates the pair."""
    for mode in ("normal", "paused"):
        folder = root/mode
        require(not playback_checks(folder, mode, "X2")["waterboxHashMismatch"], "Bad Waterbox receipt")
        hashes = {key: sha256() for key in RECEIPT}
        for key in ("pad.tsv", "state.tsv", "events.tsv", "domains.csv"):
            hashes[key].update((folder/key).read_bytes())
        for n in range(1, LAST+2):
            hashes["video"].update((folder/f"{n}.png").read_bytes())
            for name, size in (("WRAM", 131072), ("CGRAM", 512), ("OAM", 544), ("VRAM", 65536)):
                if name == "VRAM" and n < 910:
                    continue
                data = (folder/f"{n}-{name}.bin").read_bytes()
                require(len(data) == size, f"{mode} {name} length on {n}")
                hashes[name].update(data)
        for key, h in hashes.items():
            require(h.hexdigest() == RECEIPT[key], f"{mode} {key} changed")


def submissions(w):
    """Only controllers used by the controlled room. A retired cover keeps stale flags."""
    for d in range(0xD18, 0x10D8, 64):
        role = (w[d+10] << 8) | w[d+11]
        if role not in (*FRONT, PARENT, *COVERS):
            continue
        if not (w[d+14] & 128 and w[d+22]) or (role in COVERS and not w[d]):
            continue
        yield Submission(role, w[d+18], u16(w, d+5), u16(w, d+8),
                         w[d+17], w[d+22], w[d+23], w[d+24])


def cells(entry):
    return entry.x, entry.y, entry.tile, entry.attr, entry.side


def identify(packed, projected):
    """Associate only unambiguous, complete contiguous actor runs, in either facing."""
    owners = {}
    for role, items in projected:
        if not items:
            continue
        starts = [i for i in range(len(packed)-len(items)+1) if packed[i:i+len(items)] == items]
        require(len(starts) == 1, f"Ambiguous or missing OBJ cells for {role:04X}")
        for i in range(starts[0], starts[0]+len(items)):
            require(i not in owners, "Reused OBJ cell")
            owners[i] = role
    order = tuple(dict.fromkeys(owners[i] for i in sorted(owners) if owners[i] in FRONT))
    require(order == FRONT, f"Unexpected front-to-back order {order}")
    return owners


def projection(entries, vram, owners, origin):
    """Seven submitted pieces before fetch, scenery, covers or other actors."""
    x0, y0 = origin
    image = bytearray(128*128)
    for slot in sorted(owners, reverse=True):
        if owners[slot] not in FRONT:
            continue
        for x, y, _, c in inked(entries[slot], vram):
            u, v = x-x0+64, y-y0+64
            require(0 <= u < 128 and 0 <= v < 128, "Unexpected object extent")
            image[v*128+u] = c & 15
    return struct.pack("<ii", x0, y0) + image


def check_chest(w, n, entries, owners, points, plane):
    # $14/04 occupies $0E58 throughout this encounter. +$27 carries
    # both the remaining HP and the one-update hit latch.
    hits = (1976, 1998, 2019)
    hp = 30 - 3 * sum(at <= n for at in hits)
    flash = n in hits
    require(w[0xE62:0xE64] == b"\x14\x04" and w[0xE7F] == hp + 128 * flash,
            f"Center hit at {n}")
    require(w[0xE69] == (0x20 if flash else 0x28), f"Center attributes at {n}")
    for slot, role in owners.items():
        if role in FRONT:
            row = 0 if flash and role == 0x1404 else 4
            require((entries[slot].attr >> 1) & 7 == row, f"OBJ palette at {n}, slot {slot}")
    if flash:
        require(plane.palette[129:144] == tuple(range(0x7FFF, 0x7FF0, -1)), f"Hit colors at {n}")
    if n == 1998:
        require(points[221, 174] == [(44, 207), (52, 143)] and plane.palette[207] == 0x1484,
                "Same-ink overlap lost the arm or chest row")


def check_glass(w, image, camera, entries, vram, plane, sheet):
    """Type $37 uses the parasite's sheet and facing before the palette slot retires."""
    counts = Counter()
    available = Counter(map(cells, entries))
    for s in range(0x1818, 0x1D18, 32):
        if not w[s] or w[s+10] != 0x37:
            continue
        pose = w[s+23] & 127
        require(pose in (53, 55, 56) and w[s+22] == 12 and w[s+17] == 0x6D, "Glass art")
        counts["poses"] += 1
        if not w[s+14] & 128:
            continue
        counts["submitted"] += 1
        item = Submission(s, w[s+18], u16(w, s+5), u16(w, s+8),
                          w[s+17], w[s+22], w[s+23], w[s+24])
        result = list(project("X2", image, [item], camera, 0))
        if not result:
            counts["outside"] += 1
            continue
        cell = result[0].entry
        available[cells(cell)] -= 1
        require(len(result) == 1 and available[cells(cell)] >= 0, "Missing glass submission")
        # Eight columns of 38 by 53. The facing bit mirrors the source cell.
        u, v = pose % 8 * 38, pose // 8 * 53
        inks = {(x, y): plane.palette[index] for x, y, _, index in inked(cell, vram)}
        for y in range(cell.side):
            for x in range(cell.side):
                point = (cell.x+x, (cell.y+y) & 255)
                if not (0 <= point[0] < 256 and point[1] < 224):
                    continue
                pixel = sheet.getpixel((u+cell.side-1-x, v+y))
                require((rgb5(pixel[:3]) if pixel[3] else None) == inks.get(point), "Glass texel")
        counts["pixels"] += len(inks)
    return counts


def check_dust(w, image, camera, entries, vram, plane, sheet):
    """Compare the existing six poses before OBJ arbitration and row limits."""
    counts = Counter()
    available = None
    for s in range(0x1818, 0x1D18, 32):
        if not w[s] or w[s+10] != 0x16:
            continue
        if available is None:
            available = Counter(map(cells, entries))
        item = Submission(s, w[s+18], u16(w, s+5), u16(w, s+8),
                          w[s+17], w[s+22], w[s+23], w[s+24])
        pose = w[s+23] & 127
        require(41 <= pose <= 46 and w[s+22] == 0x14 and w[s+17] == 0x29, "Dust art")
        require(item.y - camera[1] == 192 and w[s+14] == 0x81, "Dust anchor")
        counts["poses"] += 1
        counts["starts"] += int(pose in (41, 44) and w[s+19] == 7)
        projected, = project("X2", image, [item], camera, 0)
        cell = projected.entry
        available[cells(cell)] -= 1
        require(available[cells(cell)] >= 0, "Missing dust submission")
        # The sheet has eight columns of 48 by 55. The 16px poses
        # have transparent lower rows beneath the opaque floor.
        u, v = pose % 8 * 48, pose // 8 * 55
        exposed = []
        for x, y, _, index in inked(cell, vram):
            if not (0 <= x < 256 and 0 <= y < 224):
                continue
            pixel = sheet.getpixel((u+x-cell.x, v+y-cell.y))
            obj = plane.palette[index]
            win = colors(cell, obj, plane.layers(x, y), plane.palette[0])[0]
            if not pixel[3]:
                require(win == "BG1H", "An omitted texel extends above the floor")
                counts["covered"] += 1
            else:
                require(rgb5(pixel[:3]) == obj, "Wrong dust color")
                counts[win] += 1
                if win == "OBJ2":
                    exposed.append(y)
        # Independent of earlier objects on that scanline. The stage test
        # measures these three quantities on each actual foreground pass.
        shapes = ((21, 186, 190), (32, 185, 190), (14, 185, 190),
                  (1, 190, 190), (3, 188, 190), (1, 188, 188))
        require(exposed and (len(exposed), min(exposed), max(exposed)) == shapes[pose-41],
                "Dust crossing the foreground")
    return counts


def observe(folder, image, n, *, dust=None, glass=None):
    from PIL import Image
    w = (folder/f"{n}-WRAM.bin").read_bytes()
    camera = u16(w, 0x1E5D), u16(w, 0x1E60)
    frame = n + 1
    entries = unpack((folder/f"{frame}-OAM.bin").read_bytes())
    vram = (folder/f"{frame}-VRAM.bin").read_bytes()
    plane = Plane(w, vram, (folder/f"{frame}-CGRAM.bin").read_bytes())
    if glass is not None and 1656 <= n <= 1740:
        sheet, counts = glass
        counts.update(check_glass(w, image, camera, entries, vram, plane, sheet))
    actors = list(submissions(w))
    projected = [(s.owner, tuple(cells(p.entry) for p in project("X2", image, [s], camera, 0)))
                 for s in actors]
    owners = identify(tuple(map(cells, entries)), projected)
    objects, columns, rejected = fetch_rows(entries)
    points, cut = coverage(entries, vram, rejected)
    if n >= 1776:
        check_chest(w, n, entries, owners, points, plane)
        if dust is not None:
            sheet, stats = dust
            stats.update(check_dust(w, image, camera, entries, vram, plane, sheet))
    result = Counter(assigned=len(owners), overflow=bool(rejected), cut=sum(map(len, cut.values())))
    witnesses = {}
    with Image.open(folder/f"{frame}.png") as screen:
        require(screen.mode == "RGB" and screen.size == (256, 224), "Unexpected display")
        pixels = screen.load()
        for (x, y), stack in points.items():
            slot, address = stack[0]
            role = owners.get(slot)
            if role is None:
                continue
            obj = plane.palette[address]
            winner, _, predicted = colors(entries[slot], obj, plane.layers(x, y), plane.palette[0])
            require(rgb5(pixels[x, y]) == predicted[0], f"RGB555 differs on display {frame} at {(x,y)}")
            result[winner] += 1
            if not winner.startswith("OBJ"):
                continue
            if role == PARENT:
                result["parent"] += 1
            # Compare the first retained pixel for each role, including
            # overlaps inside one metasprite. Equal inks cannot prove order.
            seen = set()
            for j, color in stack[1:]:
                other = owners.get(j)
                if (role, other) not in PAIRS or other in seen:
                    continue
                seen.add(other)
                if plane.palette[color] != obj:
                    pair = f"{role:04X}>{other:04X}"
                    result[pair] += 1
                    witnesses.setdefault(pair, (x, y, slot, j))
    center, = (s for s in actors if s.owner == 0x1404)
    origin = center.x-camera[0], center.y-camera[1]
    return result, witnesses, objects, columns, projection(entries, vram, owners, origin)


def shots(w):
    # One count byte and a sequence of little-endian address, X, Y,
    # X fraction and routine bytes in controller order.
    live = [s for s in range(0x10D8, 0x1318, 64) if w[s]]
    return bytes([len(live)]) + b"".join(struct.pack("<HHHBB", s, u16(w, s+5), u16(w, s+8),
                                                     w[s+4], w[s+1]) for s in live)


def shot_trace(folder, start, end):
    digest = sha256()
    for n in range(start, end + 1):
        digest.update(shots((folder/f"{n}-WRAM.bin").read_bytes()))
    return digest.hexdigest().upper()


def small_records(w):
    """Active effects in $00:D008 order, including hidden visits and retained fraction bytes."""
    live = [s for s in range(0x1818, 0x1D18, 32) if w[s] and w[s+10] in (0x16, 0x2B, 0x37)]
    yield struct.pack("<HB", u16(w, 0x9D6), len(live))
    for s in live:
        yield struct.pack("<HBiiBBBB", s, w[s+10], int.from_bytes(w[s+4:s+7], "little"),
                          int.from_bytes(w[s+7:s+10], "little"), w[s+23] & 127,
                          int(bool(w[s+14] & 128)), int(bool(w[s+17] & 64)), w[s+18])


def opening_trace(folder):
    """$00:9868 through the second stationary player visit."""
    digest = sha256()
    for n in range(1079, 1246):
        w = (folder/f"{n}-WRAM.bin").read_bytes()
        require(w[0xD0:0xD4] == (b"\x02\x04\x02\x01" if n <= 1242 else b"\x02\x04\x04\0"),
                f"Unexpected opening task at {n}")
        require(w[0x1CF8] == int(n <= 1242), f"Unexpected READY lifetime at {n}")
        row = w[0x1CF8:0x1D18]
        require(w[0x9CC] == 33 + max(0, n - 1243), f"Unexpected logic clock at {n}")
        digest.update(bytes((w[0xB4],)))
        digest.update(w[0x9D6:0x9D8])
        digest.update(struct.pack("<HBBBB", u16(row, 20), row[19], row[12], row[23] & 127,
                                  int(bool(row[14] & 128))) if row[0] else bytes(6))
        digest.update(bytes((w[0x182B],)))
        digest.update(w[0x38E:0x39C])
    return digest.hexdigest().upper()


def effect_trace(folder):
    ready = (folder/"1243-WRAM.bin").read_bytes()
    require((u16(ready, 0x9D6), ready[0x9CC]) == (0xC236, 33), "Checkpoint counters")
    for n in range(1081, 1656):
        w = (folder/f"{n}-WRAM.bin").read_bytes()
        ticks = n-1081
        expected = (0x8112 if ticks % 16 < 8 else 0x8115, 8-ticks % 8)
        require((u16(w, 0x182C), w[0x182B]) == expected, "Glass timer before retirement")
    digest, retained = sha256(), None
    for n in range(1277, LAST+1):
        w = (folder/f"{n}-WRAM.bin").read_bytes()
        if 1390 <= n <= 1437:
            require(u16(w, 0x1E5D) == 2722 + 2*(n-1390), "Actor lock did not advance")
        if n == 1655:
            require(w[0x1818] and u16(w, 0x1822) == 0x1E33 and u16(w, 0x182C) == 0x8115,
                    "Active glass program")
            retained = w[0x38E:0x39C]
        if 1656 <= n <= 1775:
            require(u16(w, 0x1818) == 0 and w[0x38E:0x39C] == retained, "Glass retirement")
        for record in small_records(w):
            digest.update(record)
    return digest.hexdigest().upper()


def verify(root):
    from PIL import Image
    confirm_pair(root)
    assets = Path(__file__).resolve().parents[2]/"XSharp.Enemies.X2"/"Assets"/"Enemies"
    with Image.open(assets/"PararoidS38Part.png") as atlas:
        sheet = atlas.convert("RGBA")
    with Image.open(assets/"PararoidS38.png") as atlas:
        shards = atlas.convert("RGBA")
    dust, glass = Counter(), Counter()
    image = load_game("X2")
    totals, first, maxima = Counter(), {}, (0, 0)
    parent, trace, player = {}, sha256(), sha256()
    stage, relative, scroll = sha256(), sha256(), []
    for n in range(FIRST, LAST+1):
        values, witnesses, objects, columns, parts = observe(
            root/"normal", image, n, dust=(sheet, dust), glass=(shards, glass))
        totals.update(values)
        maxima = max(objects, maxima[0]), max(columns, maxima[1])
        for pair, item in witnesses.items():
            first.setdefault(pair, (n, *item))
        if n in (1438, 1715, 1716, 1717, 1774, 1775, 1776, 1781, 1788):
            parent[n] = values["parent"]
        if n >= 1776:
            trace.update(parts)
            w = (root/"normal"/f"{n}-WRAM.bin").read_bytes()
            player.update(struct.pack("<iii", u16(w, 0x9DD)-u16(w, 0x1E5D),
                                      u16(w, 0x9E0)-u16(w, 0x1E60), w[0x9FF] & 127))
            # Keep submitted screen positions and motion relative to the
            # first camera position separate. The landing shakes the room.
            camera = u16(w, 0x1E5D), u16(w, 0x1E60)
            if n == 1776:
                base = camera
                require(base == (2816, 256), "Unexpected camera at release")
            if camera != base:
                scroll.append((n, *camera))
            if 2152 <= n <= 2183:
                require(u16(w, 0xB7) == camera[1] and u16(w, 0xBB) == u16(w, 0x1EA0) == camera[1]//2,
                        f"Impact layers at {n}")
            x, y = struct.unpack("<ii", parts[:8])
            stage.update(struct.pack("<ii", x+camera[0]-base[0], y+camera[1]-base[1]) + parts[8:])
            relative.update(struct.pack("<iii", u16(w, 0x9DD)-base[0], u16(w, 0x9E0)-base[1], w[0x9FF] & 127))
            if n == 2259:
                require(witnesses["1506>1404"] == (156, 101, 32, 40), "Near arm witness changed")
            if n == 2039:
                require(u16(w, 0x9D6) == 0x8D7B, "Unexpected initial attack seed")
    return dict(totals=totals, first=first, maximum=maxima, parent=parent, dust=dust,
                glass=glass, opening=opening_trace(root/"normal"), effects=effect_trace(root/"normal"),
                approach=shot_trace(root/"normal", 1277, 1445), combat=shot_trace(root/"normal", 1776, LAST),
                assembly=trace.hexdigest().upper(), player=player.hexdigest().upper(),
                stage=stage.hexdigest().upper(), relative=relative.hexdigest().upper(), scroll=scroll)
