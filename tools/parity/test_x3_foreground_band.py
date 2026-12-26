"""X3 USA. Stage 04, family 2 #6 and the foreground in front of the player.

The first fixture starts at checkpoint zero and uses only controller inputs
for player movement. It supplies one gameplay pass per visit and free output
queues, releases object workers after the pass, and omits asynchronous tasks.
The door fixture skips the climb and places the player at the next doorway.
All results are CPU observations or explicitly identified projections.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_resource_streams as streams
import native_sprite_assemblies as assemblies
from native_probe import X
from test_x3_stage01_checkpoint import load_stage, ready, scene
from test_x3_water_math import average, event_pass, markers, publish


EVENT = 0x1D28
ROW = 0x7EFA20
SHADOWS = (0xC1, 0xC2, 0xC9, 0xCA)
MASKS = (0x13, 0x10, 2, 0x4B)
OFF = (0x13, 0, 0, 0)
VISITS = (
    0x00DB5D, 0x00DB7E, 0x00F738, 0x39B9D4, 0x39B9DF, 0x39B9FD,
    0x39BA6D, 0x39BA03, 0x00DE3A, 0x00DF75,
    0x01E0F1, 0x01E182, 0x01E1D2, 0x01E217, 0x01E269, 0x01E053,
)


def start(image):
    p = load_stage(image, 0, stage=4)
    p.put(0x7EFFC0, 0x8040, 2)
    p.put(0x7EFFC2, 0x20)
    ready(p)
    # Copy the interrupt code, then establish the ordinary PPU baseline
    # explicitly. We do not run an interrupt between gameplay visits.
    p.run(0x008016, stop=(0x008047,), limit=7500)
    p.run(0x008590)
    p.run(0x0085C5)
    return p


def pad(t, fire=False):
    """JOY1, t=0 at the first $009C40 after READY."""
    buttons = 0x0200 if 453 <= t <= 525 else 0x0100
    for a, b, end in ((82, 85, 114), (135, 137, 168), (217, 219, 248), (281, 283, 308)):
        if a <= t <= end:
            buttons |= 0x0080
        if b <= t <= end:
            buttons |= 0x8000
    if fire and t >= 600 and t % 8 == 0:
        buttons |= 0x4000
    return buttons


def step(p, t, buttons):
    p.put(0xA8, buttons, 2)
    scene(p, t)
    p.put(0x40, 0)
    p.put(0x1F38, 0)


def shadows(p):
    return tuple(p.byte(a) for a in SHADOWS)


def masks(p):
    """Replay only the copied publication routines on a fork of the CPU state."""
    writes = publish(deepcopy(p))
    return tuple((a, b) for a, b in writes if a in (0x2105, 0x212C, 0x212D, 0x2130, 0x2131))


def observe(p, t):
    return dict(
        t=t, x=p.word(0x09DD), sub=p.byte(0x09DC), y=p.word(0x09E0),
        camera=(p.word(0x1E5D), p.word(0x1E60)), hp=p.byte(0x09FF) & 127,
        state=p.word(0x09DA), pending=p.byte(0x0A7B), pose=p.byte(0x09EF) & 127,
        marker=p.byte(0x09E7), attribute=p.byte(0x09E9), event=p.word(EVENT),
        compact=p.byte(ROW), door=p.word(0x1518), restricted=p.byte(0x1F2A),
        shadows=shadows(p), stores=tuple((a & 65535, b) for a, b in p.writes
                                         if a >> 16 == 6 and (a & 65535) in SHADOWS),
        calls=tuple(pc for pc in p.trace if pc in VISITS),
    )


def foreground_band(image, *, fire=False):
    """CP0 through the left strip in the shaft. No editing of actor records.

    Set fire=True for the alternate Shot pulses. Each row describes the end
    of the gameplay pass, before the next NMI. All four masks are in order
    TM, TS, CGWSEL and CGADSUB. The earlier damage flash is retained.
    """
    p = start(image)
    rows = []
    for t in range(935 if fire else 1030):
        step(p, t, pad(t, fire))
        rows.append(observe(p, t))
    return rows


def column(p, x, y):
    """Force one rightward 32-pixel admission without running an event pass."""
    for address, value in ((0x1E5D, x), (0x1E7A, x - 1), (0x1E60, y), (0x1E7C, y)):
        p.put(address, value, 2)
    p.run(0x00DE3A, limit=5000)


def upper(image):
    """Admit the real lower column, then skip to the real column containing #34/35."""
    p = start(image)
    p.put(0x09DD, 1024, 2)
    p.put(0x09E0, 1919, 2)
    column(p, 896, 1792)
    event_pass(p)
    if shadows(p) != MASKS or p.word(EVENT) != 0x0201:
        raise AssertionError("Lower event did not start")
    column(p, 1760, 512)
    if (p.word(0x1522), p.word(0x1552)) != (0x0911, 0x000A):
        raise AssertionError("Incorrect door and panel")
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 1792, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 512, 2)
    for a, v in ((0x09DD, 1991), (0x09E0, 623), (0x09FA, 1991), (0x09FC, 623),
                 (0x09D6, 0x8A95), (0x09F8, 0xB404), (0x0A37, 0xFA80)):
        p.put(a, v, 2)
    for a, v in ((0x1F45, 0), (0x1F4F, 0), (0x1F18, 2), (0x09D9, 2),
                 (0x09DA, 0), (0x09F6, 64), (0x09FF, 16), (0x0A03, 4)):
        p.put(a, v)
    p.d = 0x09D8
    p.run(0x04A63C)
    p.a = 0x50
    p.run(0x04B8F4)
    p.d = 0
    return p


def door_band(image):
    """From X=1991 Y=623 with camera (1792,512) and the band live. Hold Right."""
    p = upper(image)
    rows = []
    for t in range(330):
        step(p, t, 0x0100)
        rows.append(observe(p, t))
    return rows


def point_index(read, x, y):
    """4bpp point only. Keep all staging data private to this probe."""
    return sum(((read(2 * y + offset) >> (7 - x)) & 1) << plane
               for plane, offset in enumerate((0, 1, 16, 17)))


def foreground_point(layer, resource, x, y):
    """Resolve the selected 16x16 map and 8x8 cell at a world coordinate."""
    scene_index = y // 256 * layer.layout.width + x // 256
    screen = layer.layout.grid[scene_index]
    map_id = layer.map_words(screen)[(y % 256) // 16 * 16 + (x % 256) // 16]
    descriptor = layer.maps[map_id][(y % 16) // 8 * 2 + (x % 16) // 8]
    # Stage 04 worker $10 starts at word $1100. BG1 tile zero uses $1000.
    base = 0x7F0000 + ((descriptor & 1023) - 16) * 32
    if not 0x7F0000 <= base < 0x7F7C00:
        raise ValueError("Cell outside resource $10")
    dx = (x & 7) ^ (7 if descriptor & 0x4000 else 0)
    dy = (y & 7) ^ (7 if descriptor & 0x8000 else 0)
    k = point_index(lambda a: resource.byte(base + a), dx, dy)
    return map_id, descriptor, ((descriptor >> 10) & 7) * 16 + k


def player_point(image, record, source, u, v):
    """Inspect visible X parts from the preceding gameplay visit.

    This case has a right-facing actor and no name-select or size changes.
    Test X only, independently of the ordering of other OAM entries.
    """
    x, y, attr, flip, pointer = record
    if (attr, flip) != (0x22, 0x40):
        raise ValueError("Unexpected X orientation")
    for i, (dx, dy, tile, flags, size) in enumerate(assemblies.parts("X3", image, pointer)):
        left, top = x - 1536 - dx - size, y - 2048 + dy
        if not (left <= u < left + size and top <= v < top + size):
            continue
        tx = (u - left) ^ (size - 1 if (flags ^ flip) & 64 else 0)
        ty = (v - top) ^ (size - 1 if flags & 128 else 0)
        tile += (ty // 8) * 16 + tx // 8
        base = source + 32 * tile
        k = point_index(lambda n: asm.read(image, base + n, 1)[0], tx & 7, ty & 7)
        if k:
            return i, 128 + (((attr | flags) >> 1) & 7) * 16 + k
    return None, None


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class ForegroundBandTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_column_visibility_capacity_release_and_reentry(self):
        records = markers(self.image, 4)
        event = records[6]
        self.assertEqual((event.address, event.column, event.kind, event.selector,
                          event.parameter, event.x, event.y), (0x3CDCBF, 36, 2, 8, 128, 1152, 1920))
        p = start(self.image)
        self.assertEqual((p.word(0x7EF848), p.byte(ROW), p.word(ROW + 1), p.word(ROW + 3)),
                         (0xFA1B, 0, 1920, 0xDCBF))
        p.put(0x09DD, 1024, 2)
        p.put(0x09E0, 1919, 2)
        self.assertEqual(masks(p), ((0x2105, 9), (0x2130, 0), (0x2131, 0),
                                    (0x212C, 0x17), (0x212D, 0)))
        for y in (1664, 1665, 1952, 1953):
            q = deepcopy(p)
            column(q, 896, y)
            self.assertEqual(q.byte(ROW), int(1665 <= y <= 1952))
        # Fifteen positive but nonzero occupied headers. No fake actors are run.
        q = deepcopy(p)
        for a in range(0x1D18, 0x1E08, 16):
            q.put(a, 0x0100, 2)
        column(q, 896, 1792)
        self.assertEqual((q.word(0x1E08), q.word(0x1E12), q.word(0x1E14)), (1, 0x0100, 0xFA1B))
        self.assertEqual([q.byte(ROW + i) for i in (-5, 0, 5)], [1, 0, 0])
        q.put(0x1D18, 0, 2)
        column(q, 897, 1792)
        self.assertEqual((q.word(0x1D18), q.byte(ROW)), (0, 0))

        column(p, 896, 1792)
        self.assertEqual([tuple(p.word(slot + i) for i in (0, 5, 8, 10, 12))
                          for slot in (0x1D18, EVENT, 0x1D38)],
                         [(1, 1152, 1920, 0x0100, 0xFA1B), (1, 1152, 1920, 0x8008, 0xFA20),
                          (1, 1152, 1920, 0, 0xFA25)])
        self.assertEqual([p.byte(ROW + i) for i in (-5, 0, 5)], [1, 1, 1])
        event_pass(p)
        self.assertEqual((p.word(EVENT), shadows(p)), (0x0201, MASKS))
        for x in (1023, 2032):
            q = deepcopy(p)
            q.put(0x09DD, x, 2)
            q.put(0x09DC, 255 if x < 1024 else 0)
            event_pass(q)
            self.assertEqual((q.byte(ROW), shadows(q)), (0, OFF))
            self.assertEqual([q.word(EVENT + i) for i in (0, 2, 10, 12, 14)],
                             [0, 0, 0x8008, 0xFA20, 0])
            self.assertEqual(masks(q), ((0x2105, 9), (0x2130, 0), (0x2131, 0),
                                        (0x212C, 0x13), (0x212D, 0)))
            q.put(0x09DD, 1024, 2)
            column(q, 897, 1792)
            event_pass(q)
            self.assertEqual((q.byte(ROW), shadows(q)), (0, OFF))
            column(q, 896, 1792)
            self.assertEqual((q.word(EVENT), q.byte(ROW), shadows(q)), (1, 1, OFF))
            event_pass(q)
            self.assertEqual((q.word(EVENT), shadows(q)), (0x0201, MASKS))

    def test_door_restricts_the_sweep_across_the_high_edge(self):
        records = markers(self.image, 4)
        self.assertEqual([(ev.address, ev.kind, ev.selector, ev.parameter, ev.x, ev.y)
                          for ev in records[34:36]],
                         [(0x3CDD8C, 0, 0x11, 9, 2040, 615), (0x3CDD93, 0, 10, 0, 2016, 616)])
        rows = door_band(self.image)
        self.assertEqual([(t, rows[t]["x"], rows[t]["sub"], rows[t]["camera"][0],
                           rows[t]["door"], rows[t]["pending"]) for t in (23, 24, 139, 140, 234, 327)],
                         [(23, 2019, 248, 1792, 0x0201, 0), (24, 2021, 112, 1792, 0x04FF, 0x98),
                          (139, 2031, 220, 1848, 0x06FF, 0), (140, 2032, 80, 1850, 0x06FF, 0),
                          (234, 2074, 232, 2048, 0x08FF, 0x9E), (327, 2074, 232, 2048, 0, 0x80)])
        self.assertEqual([r["t"] for r in rows if r["restricted"]], list(range(24, 327)))
        for r in rows[24:327]:
            self.assertIn(0x00DB7E, r["calls"])
            self.assertNotIn(0x39B9FD, r["calls"])
            self.assertEqual((r["event"], r["compact"], r["shadows"], r["stores"]),
                             (0x0201, 1, MASKS, ()))
        self.assertEqual(rows[327]["calls"], (0x01E217, 0x01E269, 0x01E053, 0x00DB5D, 0x00F738,
                                               0x39B9D4, 0x39B9FD, 0x39BA6D, 0x39BA03, 0x00DE3A))
        self.assertEqual([(r["t"], r["stores"]) for r in rows if r["stores"]],
                         [(327, tuple(zip(SHADOWS, OFF)))])
        for r in rows[327:]:
            self.assertEqual((r["event"], r["compact"], r["shadows"]), (0, 0, OFF))
        self.assertEqual((rows[327]["y"], rows[328]["state"]), (687, 0x0200))


    def test_cp0_then_admission_then_overlap_and_animation(self):
        p = start(self.image)
        rows = []
        colors = {}
        for t in range(935):
            step(p, t, pad(t, True))
            rows.append(observe(p, t))
            if t == 335:
                self.assertEqual(masks(p), ((0x2105, 9), (0x2130, 2), (0x2131, 0x4B),
                                            (0x212C, 0x13), (0x212D, 0x10)))
            if t in (919, 920, 921, 923):
                self.assertEqual((p.word(0x1858), p.word(0x1862), p.byte(0x1867), p.byte(0x1870)),
                                 (0x0481, 0x0233, 0xE2, 15))
                self.assertEqual((p.byte(0x186B), p.word(0x186C)),
                                 {919: (2, 0x83B9), 920: (1, 0x83B9),
                                  921: (6, 0x83BC), 923: (4, 0x83BC)}[t])
                colors[t] = {i: p.word(0x300 + 2 * i) for i in (0x71, 0x72, 0x73, 0x76, 0x78, 9, 0x97, 0x99)}
            if t in (919, 920):
                self.assertEqual((p.word(0x0501), p.word(0x0503), p.word(0x0505), p.byte(0x0507)),
                                 (0x6000, 0x0200, 0xA4A0 if t == 919 else 0xCD00, 0x2D))
                q = deepcopy(p)
                q.put(0x6620, 0)
                q.p &= ~X
                q.run(0x038FE2)
                output = {a - 0x066220: b for a, b in q.writes if 0x066220 <= a <= 0x066229}
                record = (output[0] | output[1] << 8, output[2] | output[3] << 8,
                          output[4] | output[5] << 8, output[6],
                          output[7] | output[8] << 8 | output[9] << 16)
                if t == 919:
                    self.assertEqual(record, (1668, 2191, 0x22, 0x40, 0x0DBAA2))
                    old_record = record
                    source = p.word(0x0505) | (p.byte(0x0507) << 16)
                else:
                    self.assertEqual(record, (1670, 2191, 0x22, 0x40, 0x0DBBD4))

        self.assertEqual([(rows[t]["x"], rows[t]["sub"], rows[t]["y"], rows[t]["camera"], rows[t]["hp"])
                          for t in (0, 334, 335, 452, 525, 916, 920, 923)],
                         [(384, 0, 1792, (256, 1792), 16), (1025, 65, 1919, (897, 1792), 8),
                          (1026, 185, 1919, (898, 1792), 8), (1195, 161, 2032, (1024, 1866), 8),
                          (1089, 225, 2145, (1024, 2017), 8), (1664, 41, 2191, (1536, 2048), 8),
                          (1670, 9, 2191, (1536, 2048), 8), (1672, 249, 2192, (1536, 2048), 8)])
        self.assertFalse(any(r["compact"] for r in rows[:334]))
        self.assertEqual(rows[334]["calls"], (0x00DB5D, 0x00DE3A, 0x00DF75, 0x00DF75, 0x00DF75))
        self.assertEqual((rows[334]["event"], rows[334]["compact"], rows[334]["shadows"]),
                         (1, 1, (0x17, 0, 0, 0)))
        self.assertEqual(rows[335]["calls"], (0x00DB5D, 0x00F738, 0x39B9D4, 0x39B9DF, 0x39BA6D, 0x00DE3A))
        self.assertEqual(rows[336]["calls"], (0x00DB5D, 0x00F738, 0x39B9D4, 0x39B9FD, 0x39BA6D, 0x00DE3A))
        self.assertEqual([(r["t"], r["stores"]) for r in rows if r["stores"]],
                         [(335, tuple(zip(SHADOWS, MASKS)))])
        self.assertEqual({(r["event"], r["compact"], r["shadows"]) for r in rows[335:]},
                         {(0x0201, 1, MASKS)})
        self.assertEqual([(rows[t]["pose"], rows[t]["marker"], rows[t]["attribute"])
                          for t in (916, 920, 923)], [(11, 8, 0x62), (22, 0x89, 0x62), (34, 0, 0x62)])
        self.assertEqual([(c[0x71], c[0x72], c[0x73]) for c in colors.values()],
                         [(0x1D8B, 0x1DAC, 0x19CE)] * 2 + [(0x1D69, 0x1D8B, 0x1DAC)] * 2)
        self.check_points(colors[919], old_record, source)

    def check_points(self, colors, record, player_source):
        # Project four points using BG1 scroll and the one-line vertical offset.
        # Match each point with X alone, using the CPU record for t919.
        # No Cx4 or image output. An independent PPU check can verify priority.
        spec = layouts.GAMES["X3"]
        stage = layouts.pointer_rows(self.image, spec)[4]
        fg = layouts.read_layer(layouts.Footprint(self.image), spec, stage, False)
        self.assertEqual(int.from_bytes(asm.read(self.image, 0x06F3CF, 2), "little"), 0xF4C9)
        source = asm.read(self.image, 0x06F4C9, 6)
        self.assertEqual((source[0], int.from_bytes(source[1:3], "little"),
                          int.from_bytes(source[3:5], "little") & 0x7FFF, source[5]), (16, 0x7C00, 0x1100, 255))
        resource, _ = streams.probe("X3", self.image, 0x10)
        for u, v, descriptor, bg, part, obj, plain, result in (
                (131, 137, 0x7EB9, 0x76, 5, 0x99, 0x0905, 0x24E4),
                (135, 131, 0x7EA9, 0x72, 9, 0x99, 0x1DAC, 0x2D28),
                (138, 130, 0x7EA8, 0x78, 9, 0x97, 0x1947, 0x49A3),
                (128, 142, 0x7EB9, 0x71, None, None, 0x1D8B, 0x1D8B)):
            actual = foreground_point(fg, resource, 1536 + u, 2048 + v + 1)
            self.assertEqual(actual, (0x4F, descriptor, bg))
            self.assertEqual(player_point(self.image, record, player_source, u, v), (part, obj))
            self.assertEqual(colors[bg], plain)
            self.assertEqual(average(plain, colors[obj]) if obj else plain, result)
        self.assertEqual((colors[0x97], colors[0x99]), (0x7E00, 0x40C4))


if __name__ == "__main__":
    unittest.main()
