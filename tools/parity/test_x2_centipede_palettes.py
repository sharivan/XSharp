"""B64. Original X2 object task, slot state, CX4 palette selection and a separate art check.

Only summary counts and placement metadata leave the private fixtures.
"""
from collections import Counter
from hashlib import sha256
from io import BytesIO
import json
import os
from pathlib import Path
import subprocess
import sys
from types import SimpleNamespace
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, ROOT
import native_object_programs as objects
from native_probe import M, X
from native_x2_moth_parts import Allocation, game, opening, ordered
from test_x2_bank02_actors import foreground, place, placements, point
from test_x2_scanner_admission import PACKAGE, DIGEST
from test_x2_scanner_route import Resources
from test_x2_slidame_contact import fork

REVISION = "999a448e642383ac27becbd99b747a622864db12"
D = 0x0D18
# k, OBJ selector in this fixture, alarm-independent initial origin, release X
# (strictly greater), last zero-based update, first OBJ 5, installed children.
ROUTES = (
    (34, 5, (1816, 424), 1760, 292, 252, ((292, 2024, 376),)),
    (36, 6, (2120, 328), 2072, 234, 200, ((234, 2216, 328),)),
    (37, 6, (2312, 280), 2320, 111, None, ()),
    (38, 6, (2584, 392), 2408, 173, 0, ((77, 2424, 392), (173, 2376, 392))),
    (39, 6, (2744, 296), 2696, 103, 40, ((103, 2792, 392),)),
    (40, 6, (2648, 296), 2696, 83, None, ()),
    (41, 6, (2968, 296), 2912, 382, None, ()),
    (106, 8, (6568, 1320), 6480, 123, None, ()),
    (107, 8, (6616, 1320), 6656, 124, None, ()),
    (110, 8, (7080, 1464), 7004, 93, None, ()),
)
BLECKERS = (10, 13, 19, 23, 27, 28, 103, 104)
# Number of task polls, then tile/attribute pairs at keys $59 and $5F.
SETS = {
    0: (12, 96, 47, 0, 0), 5: (7, 96, 47, 0, 41), 6: (5, 0, 0, 0, 41),
    8: (9, 32, 45, 0, 41), 12: (9, 32, 45, 0, 41), 13: (10, 96, 47, 0, 0),
}


def load(image, i):
    """The worker runs compressed input to completion. A poll drains the queue."""
    p = foreground(image, 5)
    p.run(0x801A, stop={0x8047}, limit=4000)
    p.run(0x82A7, stop={0x82B4})
    p.put(0x1FAD, 5)
    p.put(0x1F18, i)
    p.put(0x40, 0x101, 2)
    p.put(0x42, 0xAD38, 2)
    loader = Resources(p, lambda _: None)
    p.d, p.s = 0, 0x1FF
    p.p |= M | X
    return p, len(loader.polls)


def center(p, x, y):
    p.put(0x1E5D, x-128, 2)
    p.put(0x1E60, y-112, 2)


def initialize(cpu, event):
    p = fork(cpu)
    p.d = D
    place(p, D, event)
    center(p, event.x, event.y)
    p.put(0x09DD, event.x-80, 2)
    p.put(0x09E0, event.y, 2)
    p.put(0x09FF, 16)
    p.run(0x03A658 if event.selector == 0x37 else 0x2AC807, limit=6000)
    return p


def clear(p):
    for i in range(6):
        p.put(0xE8+i, 0)


def visit(p, alarm, hooks=None):
    d = p.d
    clear(p)
    center(p, *point(p, d))
    p.put(0x1F57, int(alarm))
    p.put(d+34, p.word(d+5), 2)
    p.put(d+36, p.word(d+8), 2)
    p.put(0x09CC, p.byte(0x09CC)+1)
    p.run(0x03A686 if p.byte(d+10) == 0x37 else 0x2AC807, hooks=hooks, limit=10000)


def colors(p, bank):
    return tuple(p.word(0x400+32*bank+2*n) for n in range(1, 16))


def channels(word):
    return tuple(((word >> shift) & 31) << 3 for shift in (0, 5, 10))


def asset(actor, suffix):
    path = f"XSharp.Enemies.X2/Assets/Enemies/{actor}.{suffix}"
    return subprocess.check_output(["git", "show", f"{REVISION}:{path}"], cwd=ROOT)


def packet(p):
    """Consume only the current priority queues in an independent command builder."""
    q = game.cx.Ready(p.image)
    q._ram.update({a: v for a, v in p._ram.items() if 0x7E0000 <= a < 0x7E2000})
    slots = ordered(bytes(q.byte(i) for i in range(8192)), opening.requests(q))
    if slots != (p.d,):
        raise AssertionError((p.d, slots))
    q.run(0xD25A, stop=(0xD29D,), limit=12000)
    parts, ticks = game.command_cost(q)
    packet = Allocation(q.image, None)
    counts, = packet.measure(q, SimpleNamespace(count=1, parts=parts, ticks=ticks), slots)
    start = q.word(0x6627)
    banks = Counter(packet.data[j+3] >> 1 & 7 for j in range(start, packet.cursor, 4))
    return counts, (q.byte(0x6224), q.byte(0x6225)), banks


class Metadata(unittest.TestCase):
    def test_authored_blocks_and_both_object_tile_axes(self):
        self.assertEqual(sha256(PACKAGE.read_bytes()).hexdigest(), DIGEST)
        with ZipFile(PACKAGE) as archive:
            native = json.loads(archive.read("events/native.json"))
            authored = json.loads(archive.read("entities/entities.json"))
        positions = [(x["index"], x["id"], x["subtype"], x["x"], x["y"]) for x in native
                     if x["type"] == 3 and x["id"] in (0x37, 0x39)]
        placed = [(p["id"], p["subid"], int(p["origin"]["x"]), int(p["origin"]["y"]))
                  for x in authored if x["ClassName"] == "original_object"
                  and (p := x["Properties"])["id"] in (0x37, 0x39)]
        self.assertEqual(placed, [r[1:] for r in positions])
        self.assertEqual([r[0] for r in positions if r[1] == 0x37], list(BLECKERS))
        self.assertEqual([r[0] for r in positions if r[1] == 0x39], [r[0] for r in ROUTES])
        self.assertEqual([r[2:] for r in positions if r[0] in (38, 39, 40, 103, 104)],
                         [(3, 2424, 392), (5, 2648, 296), (4, 2648, 296), (0, 6320, 1328), (0, 6382, 1328)])
        triggers = [(int(p["origin"]["x"]), int(p["origin"]["y"]), p["orientation"], p["forward"], p["backward"])
                    for x in authored if x["ClassName"] == "trigger_change_dynamic_property"
                    and (p := x["Properties"])["prop"] == "objectTile"]
        self.assertEqual(triggers, [(x["x"], x["y"], "vertical" if x["id"] == 21 else "horizontal",
                                     x["subtype"] & 15, x["subtype"] >> 4)
                                    for x in native if x["type"] == 2 and x["id"] in (21, 24)])
        self.assertIn((1640, 288, "horizontal", 5, 13), triggers)
        self.assertIn((5952, 1472, "vertical", 8, 2), triggers)
        self.assertNotIn(12, {v for row in triggers for v in row[-2:]})

    def test_routes_and_receivers(self):
        self.assertEqual(len(BLECKERS), 8)
        self.assertEqual([i for i, *_, first, _ in ROUTES if first is not None], [34, 36, 38, 39])
        self.assertEqual(sum(len(row[-1]) for row in ROUTES), 5)
        self.assertEqual(channels(0x7C1F), (248, 0, 248))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the private X2 USA image")
class Palettes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = image = load_game("X2")
        cls.entries = placements.decode_directory(image, placements.DIRECTORIES["X2"])[5][2]
        cls.sources = {i: load(image, i) for i in SETS}

    def test_loaded_sets_and_distinct_color_entries(self):
        data = objects.catalogue("X2", self.image)
        for i, (cpu, polls) in self.sources.items():
            with self.subTest(selector=i):
                copy, _ = objects.probe_set("X2", self.image, data, 5, i)
                addresses = (0x7F8259, 0x7F8359, 0x7F825F, 0x7F835F)
                self.assertEqual((polls, *(cpu.byte(a) for a in addresses)), SETS[i])
                for a in (*addresses, *range(0x480, 0x500)):
                    self.assertEqual(cpu.byte(a), copy.byte(a), (i, hex(a)))
                if cpu.byte(0x7F8359):
                    self.assertEqual(colors(cpu, cpu.byte(0x7F8359) >> 1 & 7), colors(self.sources[0][0], 7))
                if cpu.byte(0x7F835F):
                    for bank in (4, 5):
                        self.assertEqual(colors(cpu, bank), colors(self.sources[5][0], bank))
                    self.assertEqual([j for j, pair in enumerate(zip(colors(cpu, 4), colors(cpu, 5)), 1)
                                      if pair[0] != pair[1]], [2, 3, 4, 5])

    def check_packet(self, p, expected, pieces=None):
        (d, attempted, done), record, banks = packet(p)
        self.assertEqual(d, p.d)
        self.assertEqual(record, (p.byte(d+17) & 63, p.byte(d+24)))
        self.assertEqual(attempted, done)
        self.assertGreater(done, 0)
        self.assertEqual(banks, {expected: done})
        if pieces is not None:
            self.assertEqual(done, pieces)

    def test_blecker_latch_alarm_launch_flash_and_recovery(self):
        for i in BLECKERS:
            e = self.entries[i]
            self.assertEqual((e.selector, e.parameter), (0x37, 0))
            for key in ((8,) if i >= 100 else (0, 5, 13)):
                with self.subTest(marker=i, selector=key):
                    p = initialize(self.sources[key][0], e)
                    attr = 45 if key == 8 else 47
                    self.assertEqual((p.byte(D+17), p.byte(D+51)), (attr, attr))
                    # Later metadata changes cannot rewrite the latched bits.
                    p.put(0x7F8359, 47 if key == 8 else 45)
                    for alarm, phase, sub in ((0, 0, 0), (1, 0, 1), (0, 2, 0)):
                        visit(p, alarm)
                        self.assertEqual((p.byte(D+2), p.byte(D+3), p.byte(D+17)), (phase, sub, attr))
                        self.check_packet(p, attr >> 1 & 7, 14)

                    def nonlethal(c):
                        # Isolate the positive return from the weapon check.
                        c.a = 1
                        c.p &= ~0x82

                    visit(p, 0, {0x08D79A: nonlethal})
                    self.assertIn(0x03A6A7, p.trace)
                    self.assertEqual((p.byte(D+17), p.byte(D+51)), (attr & 0xF1, attr))
                    self.check_packet(p, 0)
                    visit(p, 0)
                    self.assertEqual(p.byte(D+17), attr)
                    self.check_packet(p, attr >> 1 & 7)


    def test_completed_assembly_leaves_the_marker_consumed_and_the_last_receiver_visible(self):
        p = initialize(self.sources[5][0], self.entries[34])
        # Supply a placement entry as in the camera scanner. $00:DB4B
        # would clear its first byte. $00:DB5C must leave that byte set.
        p.put(D + 12, 0xFB00, 2)
        p.put(0x7EFB00, 1)
        p.put(0x09DD, 1761, 2)
        p.put(0x09E0, 40, 2)
        for tick in range(294):
            visit(p, False)
            self.assertEqual(p.byte(0x7EFB00), 1)
            self.assertEqual(0x00DB5C in p.trace, tick == 293)
        self.assertEqual(p.word(D), 0)
        p.d = D + 64
        for tick in range(3):
            visit(p, False)
            self.assertEqual(point(p, p.d), (2024, 376))
            self.assertEqual(p.byte(p.d + 17), 0x2B)
            self.assertIn(0x00D859, p.trace)
            self.check_packet(p, 5, 18)
        normal, breakable = (colors(p, row) for row in (4, 5))
        self.assertEqual([(i + 1, b) for i, (a, b) in enumerate(zip(normal, breakable)) if a != b],
                         [(2, 0x66F7), (3, 0x5A33), (4, 0x4D6F), (5, 0x40AC)])

    def test_installer_routes_and_all_installed_children(self):
        for i, key, origin, gate, last, first, receivers in ROUTES:
            with self.subTest(marker=i):
                e = self.entries[i]
                self.assertEqual(e.selector, 0x39)
                p = initialize(self.sources[key][0], e)
                self.assertEqual(point(p, D), origin)
                self.assertEqual(p.word(0x06D16E + 2*e.parameter), gate)
                self.assertEqual(p.byte(D+17), 43 if first == 0 else 41)
                if i == 38:
                    # The route moved 160 pixels from the marker. The original
                    # camera centered on the marker does not admit it here.
                    self.assertEqual(opening.requests(p), ())
                p.put(0x09DD, gate, 2)
                p.put(0x09E0, 40, 2)
                waiting = fork(p)
                for alarm in (0, 1):
                    visit(waiting, alarm)
                    self.assertEqual(waiting.byte(D+2), 0)
                    self.check_packet(waiting, 5 if first == 0 else 4, 18)

                p.put(0x09DD, gate+1, 2)
                seen, placed, overrides = set(), [], []
                for tick in range(last+1):
                    visit(p, tick % 3 == 0)
                    self.assertEqual(p.byte(D+1), 2 if tick < last else 4, (i, tick))
                    if 0x2ACA99 in p.trace:
                        overrides.append(tick)
                    if tick < last:
                        bank = 5 if first is not None and tick >= first else 4
                        self.assertEqual((p.byte(D+54), p.byte(D+17)), (bank-4, 33+bank*2), (i, tick))
                        pose = p.byte(D+23) & 127
                        if (bank, pose) not in seen and opening.requests(p):
                            self.check_packet(p, bank)
                            seen.add((bank, pose))
                    if 0x2ACAF9 in p.trace:
                        child, = [d for d in range(D+64, 0x10D8, 64)
                                  if p.word(d) == 1 and p.word(d+10) == 0x8039]
                        p.d = child
                        clear(p)
                        center(p, *point(p, child))
                        p.run(0x2AC807, limit=4000)
                        self.assertIn(0x2AC9D8, p.trace)
                        self.assertEqual(p.byte(child+17), 43)
                        placed.append((tick, *point(p, child)))
                        self.check_packet(p, 5, 18)
                        p.d = D
                self.assertEqual(tuple(placed), receivers)
                self.assertEqual(overrides, [77] if i == 38 else [first] if first is not None else [])
                for bank in ({4} if first is None else {5} if first == 0 else {4, 5}):
                    self.assertEqual({pose for k, pose in seen if k == bank}, {0, 3, 4, 5, 6, 7})

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_BLOCK_ART") == "1", "Requires reference Git object and Pillow")
    def test_opaque_source_colors_against_both_native_banks(self):
        from PIL import Image

        cpu = self.sources[5][0]
        for name, normal, count in (("Blecker", 7, 18), ("Installer", 4, 11)):
            art = json.loads(asset(name, "json"))
            rgb = [tuple(c[:3]) for c in art["Palette"][1:]]
            self.assertEqual(rgb, list(map(channels, colors(cpu, normal))))
            self.assertEqual(len(art["Frames"]), count)
            with Image.open(BytesIO(asset(name, "png"))) as source:
                image = source.convert("RGBA")
            lookup = set(map(channels, colors(cpu, 5)))
            results = []
            for frame in art["Frames"]:
                x, y, w, h = (frame[f] for f in ("Left", "Top", "Width", "Height"))
                used = Counter(image.getpixel((x+u, y+v)) for u in range(w) for v in range(h))
                opaque = {c[:3]: n for c, n in used.items() if c[3]}
                self.assertLessEqual(set(opaque), set(rgb))
                results.append((sum(opaque.values()), sum(n for c, n in opaque.items() if c not in lookup)))
                if name == "Installer" and len(results) == 1:
                    # Count only unique lookups. There is no inference from the transparent entry.
                    changed = [rgb.index(c) for c in opaque if c not in lookup]
                    self.assertEqual(sorted(changed), [1, 2, 3, 4])
                    for j in changed:
                        self.assertEqual(rgb.count(rgb[j]), 1)
                        self.assertLessEqual(max(rgb[j])-min(rgb[j]), 8)
                    target = list(map(channels, colors(cpu, 5)))
                    self.assertEqual(sum(opaque[rgb[j]] for j in changed
                                         if min(target[j][0], target[j][2]) > target[j][1]), 1088)
            if name == "Installer":
                self.assertEqual(results, [(2268, 1356), (64, 56), (64, 56), (2269, 1135), (2271, 658),
                                           (2270, 396), (2271, 668), (2269, 1151), (212, 151), (395, 224),
                                           (616, 295)])


if __name__ == "__main__":
    unittest.main()
