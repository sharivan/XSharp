"""B94/B164. Link the stage-01 map transition and the retirement of palette program 1E."""
from collections import Counter
from io import BytesIO
import json
import os
from pathlib import Path
import unittest
from zipfile import ZipFile

import linux_x2_pararoid_order as room
from linux_movie_audit import require
from managed_field_symbols import source_bytes
from test_x2_pararoid_draw_managed import B2

STAGE = "XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel"
INTACT = (243, 19, 20, 246, 243, 21, 22, 246)
BROKEN = tuple(range(23, 31))
TUBE = tuple((x, y) for y in range(79, 111) for x in range(96, 160))
ROWS = (0xAA98, 0xAAD8, 0xAB18, 0xAB58)
SLOT = 0x1858


def read_package():
    with ZipFile(BytesIO(source_bytes(STAGE, revision=B2))) as z:
        maps = json.loads(z.read("tilemaps/ForegroundTilemap.json"))["maps"]
        tiles = json.loads(z.read("tilesets/ForegroundTileset.json"))["tiles"]
        path = "animations/palette-1E.json"
        programs = json.loads(z.read("entities/entities.json"))
        entry, = [e["Properties"] for e in programs if e.get("Properties", {}).get("Program") == path]
        animation = json.loads(z.read(path))
    return ({m["id"]: m["cells"] for m in maps}, {t["id"]: t["data"] for t in tiles}, entry, animation)


def packaged(maps, tiles, layout, x, y):
    """Unpack row-major cells and pixels at an offset within the 64 by 32 pixel rectangle."""
    cell = maps[layout[(y >> 4)*4+(x >> 4)]][(y >> 3) & 1][(x >> 3) & 1]
    dx = (x & 7) ^ (7 if cell["mirrored"] else 0)
    dy = (y & 7) ^ (7 if cell["flipped"] else 0)
    value = tiles[cell["tile"]][dy][dx]
    return bool(cell["upLayer"]), cell["palette"]*16+value if value else 0


def snapshot(vram):
    return tuple(room.u16(vram, row+2*i) for row in ROWS for i in range(8))


def observed(base):
    normal = base/"normal"
    low, domains, state, warnings = room.receipt(normal, "normal")
    for view in room.FLIGHT[1:]:
        other, fields, rows, _ = room.receipt(base/view, view)
        require((low, domains, state) == (other, fields, rows), "Renderer changes the simulation")
    return low, domains


def verify_area(base, low, domains, s, maps, tiles, layout, cycle):
    """Compare packaged indices with the displayed map before applying that display's live palette."""
    w = room.block(low, s)
    oam, cgram, vram = room.decode(base/"normal", s+1, domains[room.START+s+1])
    plane = room.Plane(w, vram, cgram)
    require(plane.offsets[0] == (2816, 257), "Unexpected wall position")
    entries = room.unpack(oam)
    _, _, rejected = room.fetch_rows(entries)
    points, _ = room.coverage(entries, vram, rejected)
    screens = room.views(base, s, room.FLIGHT)
    counts, values = Counter(), {}
    require(plane.palette[71:78] == cycle[0], "Wrong starting frame")
    for x, y in TUBE:
        word, addr = room.scenery(vram, x+2816, y+257, 1)
        require(packaged(maps, tiles, layout, x-96, y-79) == (bool(word & 8192), addr),
                f"Unexpected map index or priority +{s} at {x},{y}")
        layers = plane.layers(x, y)
        hits = points.get((x, y))
        if hits:
            slot, obj = hits[0]
            label, _, expected = room.colors(entries[slot], plane.palette[obj], layers, plane.palette[0])
        else:
            high = {i: bool(w & 8192) for i, (w, _) in layers.items()}
            label = room.mode1_winner(9, None, high)
            def sample(enabled):
                key = room.mode1_winner(9, None, enabled)
                return plane.palette[0] if key == "backdrop" else layers[int(key[2])][1]
            expected = (sample(high), plane.palette[0], sample(high), sample({k:v for k,v in high.items() if k != 1}))
        actual = tuple(room.rgb5(screen[x, y]) for screen in screens)
        require(actual == expected, f"Unexpected picture at +{s}, {x},{y}")
        values[x, y] = actual
        counts["wall"] += bool(addr)
        if 71 <= addr < 78 and cycle[1][addr-71] != cycle[0][addr-71]:
            counts["animated"] += 1
            if label.startswith("BG1"):
                counts["sensitive"] += 1
    return counts, values


def compare(base):
    low, domains = observed(base)
    maps, tiles, entity, program = read_package()
    require(entity["origin"] == {"x":"2816","y":"384"} and entity["SpawnOnCameraColumn"]
            and program["FirstColor"] == 71 and program["LoopFrame"] == 0 and
            [r["Duration"] for r in program["Frames"]] == [8, 8], "Program changed")
    cycle = tuple(tuple(r["Colors"]) for r in program["Frames"])
    normal = base/"normal"
    maps_seen, colors_seen = Counter(), Counter()
    before, after = (room.decode(normal, s+1, domains[room.START+s+1])[2] for s in (283, 284))
    changed = [i for i in range(0xA000, 0xB000, 2) if room.u16(before, i) != room.u16(after, i)]
    require(changed == [row+i for row in ROWS for i in range(2, 14, 2)], "Unexpected BG1 changes")
    for s in range(66, 728):
        w = room.block(low, s)
        _, cgram, vram = room.decode(normal, s+1, domains[room.START+s+1])
        tile_state = snapshot(vram)
        require(tile_state == snapshot(before if s < 284 else after), f"Replacement at +{s}")
        maps_seen[tile_state] += 1
        index = (s-69)//8 % 2 if s < 284 else 0
        colors = tuple(room.u16(cgram, i) for i in range(142, 156, 2))
        require(w[0x38E:0x39C] == cgram[142:156] and colors == cycle[index], f"Program state at +{s}")
        colors_seen[index] += 1
        if s < 284:
            require(room.u16(w, SLOT) == 0x0481 and room.u16(w, SLOT+10) == 0x1E33 and
                    w[SLOT+19] == 8-(s-69) % 8 and room.u16(w, SLOT+20) == 0x8112+3*index,
                    f"Program clock at +{s}")
        elif s < 405:
            require(room.u16(w, SLOT) == 0 and w[SLOT+19] == 2 and room.u16(w, SLOT+10) == 0x1E33
                    and room.u16(w, SLOT+20) == 0x8112,
                    f"Expected a vacant slot with stale bytes at +{s}")
        elif s == 405:
            require(room.u16(w, SLOT) and w[SLOT+10] == 0x2B, "Unexpected slot reuse")
    stats, samples = {}, {}
    for s in (283, 284, 285):
        stats[s], samples[s] = verify_area(base, low, domains, s, maps, tiles, INTACT if s < 284 else BROKEN, cycle)
    changes = tuple(sum(samples[283][p][i] != samples[284][p][i] for p in TUBE) for i in range(4))
    return list(maps_seen.values()), colors_seen, stats, changes



class TileCoordinates(unittest.TestCase):
    def test_cell_addressing_uses_both_flips_and_keeps_palette_zero_transparent(self):
        tiles = {5: [[0]*8 for _ in range(8)]}
        tiles[5][6][4] = 12
        rows = [[None, None], [None, dict(tile=5, palette=4, mirrored=True, flipped=True, upLayer=True)]]
        maps = {22: rows}
        self.assertEqual(packaged(maps, tiles, INTACT, 32+8+3, 16+8+1), (True, 76))
        self.assertEqual(packaged(maps, tiles, INTACT, 32+8+1, 16+8+3), (True, 0))


@unittest.skipUnless(os.getenv("XSHARP_TEST_PARAROID_DISPLAY"), "Requires the four first-room trials")
class Display(unittest.TestCase):
    def test_glass_tile_map_palette_and_display(self):
        states, colors, stats, changes = compare(Path(os.environ["XSHARP_TEST_PARAROID_DISPLAY"]))
        self.assertEqual(states, [218, 444])
        self.assertEqual(colors, {0: 555, 1: 107})
        self.assertEqual(changes, (1403, 365, 1401, 365))
        self.assertEqual(stats[283], dict(wall=1536, animated=1366, sensitive=1252))
        self.assertEqual(stats[284], dict(wall=458, animated=356, sensitive=350))
        self.assertEqual(stats[285], dict(wall=458, animated=356, sensitive=322))


if __name__ == "__main__":
    unittest.main()
