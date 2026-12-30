"""R46 / B193. Check X3 stage 12 floor samples before and after BG1 priority."""
from collections import Counter, defaultdict
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_layouts as layouts
from native_object_programs import catalogue
from native_placements import decode_directory, DIRECTORIES
from native_obj_order import Submission, ink, mode1_winner, row_budget, unpack
from native_resource_streams import probe
from native_x3_bg_coverage import initial_tiles, occupied
from native_x3_object_order import check_queues, execute, match, read_events, repack, timeline, word
from native_object_pixels import object_page, opaque_points
from test_x3_carrier_order import fixture, visit


STAGE, BODY = 12, 0x0D18
# Signed offset in world X -> alarm visit, angle, segment and endpoint offset.
AIM = {0: (1, 16, 0), -24: (42, 17, -28), -46: (60, 18, -56),
       24: (179, 15, 28), 46: (197, 14, 56)}
# Pose -> all opaque beam points, on floor, masked by queue 2, left on first floor row.
CUT = {6: (88, 54, 44, 10), 7: (134, 79, 67, 12), 8: (186, 107, 93, 14),
       9: (134, 79, 67, 12), 10: (186, 107, 93, 14)}
ROM = os.getenv("XSHARP_TEST_ROM_X3")
PRIVATE = os.getenv("XSHARP_TEST_TRAPPER_FLOOR")


def actors(p):
    group = {}
    for s in range(0x1818, 0x1D18, 32):
        if not p.byte(s) or p.byte(s+10) != 0x2D or not (p.byte(s+14) & 128):
            continue
        role = p.byte(s+3)
        if role == 4 or (role == 2 and p.byte(s+28) == 7):
            if role in group:
                raise ValueError("Duplicate detached role")
            group[role] = Submission(s, p.byte(s+18), p.word(s+5), p.word(s+8), p.byte(s+17),
                                     p.byte(s+22), p.byte(s+23), p.byte(s+24))
    return group


class CaptureIntegrity(unittest.TestCase):
    def test_domain_order_length_and_buffer_binding(self):
        from hashlib import sha256
        from tempfile import TemporaryDirectory
        from unittest.mock import patch
        import linux_x3_trapper_floor as observer

        with TemporaryDirectory() as directory, patch.object(observer, "LAST", observer.FIRST):
            root = Path(directory)
            table = root/"domains.csv"
            first, last = observer.LOG_FROM, observer.FIRST
            header = "frame,"+",".join(observer.DOMAINS)
            hashes = [sha256(key.encode()).hexdigest() for key in observer.DOMAINS]
            for key in observer.DOMAINS[1:4]:
                (root/f"{last}-{key}.bin").write_bytes(key.encode())
            rows = [f"{n},"+",".join(hashes) for n in range(first, last+1)]
            for body, message in ((rows[:-1], "Missing memory"), (rows[::-1], "Invalid memory"),
                                  ([rows[0][:-1], *rows[1:]], "Invalid memory")):
                table.write_text("\n".join([header, *body]), encoding="ascii")
                with self.assertRaisesRegex(ValueError, message):
                    observer.domains(root)
            table.write_text("\n".join([header, *rows]), encoding="ascii")
            self.assertEqual(len(observer.domains(root)), len(rows))
            (root/f"{last}-OAM.bin").write_bytes(b"VRAM")
            with self.assertRaisesRegex(ValueError, "OAM"):
                observer.domains(root)

    def test_reject_mixed_formats_before_comparison(self):
        from tempfile import TemporaryDirectory
        from unittest.mock import patch
        import linux_x3_trapper_floor as observer

        pair = [(b"", b"", {}, full) for full in (True, False)]
        with TemporaryDirectory() as directory, patch.object(observer, "receipt", side_effect=pair):
            with self.assertRaisesRegex(ValueError, "Mixed original and extended"):
                observer.paired(Path(directory))


@unittest.skipUnless(ROM, "Set XSHARP_TEST_ROM_X3")
class TrapFloor(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = image = load_game("X3")
        cls.markers = [e for e in decode_directory(image, DIRECTORIES["X3"])[STAGE][2]
                       if e.kind == 3 and e.selector == 0x3D]
        cls.page = object_page("X3", image, catalogue("X3", image), STAGE, 2, (0xC6,))
        spec = layouts.GAMES["X3"]
        row = layouts.pointer_rows(image, spec)[STAGE]
        cls.fg = layouts.read_layer(layouts.Footprint(image), spec, row, False)
        cls.maps = [cls.fg.map_words(i) for i in range(cls.fg.layout.count)]
        worker, _ = probe("X3", image, 0x7B)
        cls.tiles = initial_tiles(image) + bytes(worker.byte(0x7F0000+i) for i in range(worker.x))

    def test_marker_and_resource_inputs(self):
        self.assertEqual([(e.index, e.x, e.y, e.parameter) for e in self.markers],
                         [(40+i, 1536+128*i, 1352, 0) for i in range(5)])
        self.assertEqual(read(self.image, 0x06F4F9, 6), bytes.fromhex("7b c0 48 00 91 ff"))
        self.assertEqual(len(self.tiles), 512+18624)
        slots = dict(self.page[2])
        self.assertEqual((slots[0x7F82C6], slots[0x7F83C6]), (128, 43))

    def check_pair(self, group, cam):
        flash, beam = group[4], group[2]
        # Exercise the selector independently of the input sequence.
        placed, parts = repack(self.image, (beam, flash), cam)
        self.assertEqual(placed, (flash, beam))
        self.assertEqual([v.entry.priority for v in parts], [0, 0, 2])
        self.assertEqual({v.entry.attr >> 1 & 7 for v in parts}, {5})
        shared = opaque_points(parts, *self.page[:2])
        total = on_floor = blocked = on_edge = end = 0
        for (x, y), seq in shared.items():
            u, v = x+cam[0], y+cam[1]+1
            owners = {a.owner for a, _ in seq}
            if flash.owner in owners:
                end += 1
                self.assertEqual(seq[0][0].owner, flash.owner)
                self.assertGreaterEqual(v, 1473)
            if beam.owner in owners:
                total += 1
            if v < 1472:
                continue
            scene = self.fg.layout.grid[(v//256)*self.fg.layout.width+u//256]
            cell = self.maps[scene][(v//16 % 16)*16+u//16 % 16]
            desc = self.fg.maps[cell][(v//8 % 2)*2+u//8 % 2]
            self.assertEqual((self.fg.materials[cell], desc & 0x2000), (0x3B, 0))
            self.assertTrue(occupied(self.tiles, desc, v & 7) & (128 >> (u & 7)))
            winner = mode1_winner(9, seq[0][0].entry, {1: False})
            if flash.owner in owners:
                self.assertEqual(winner, "BG1L")
            if beam.owner in owners:
                on_floor += 1
                if flash.owner in owners:
                    blocked += 1
                else:
                    self.assertEqual((v, winner), (1472, "OBJ2"))
                    on_edge += 1
        self.assertEqual(end, 496)
        self.assertEqual((total, on_floor, blocked, on_edge), CUT[beam.pose & 127])

    def test_real_detection_and_two_detached_roles(self):
        for event in self.markers:
            # Test all five directions on the first marker and center aim at every marker.
            for dx in (AIM if event.index == 40 else (0,)):
                with self.subTest(event=event.index, dx=dx):
                    alarm, angle, offset = AIM[dx]
                    p = fixture(self.image, event, STAGE, self.page[2], True)
                    p.put(0x1E60, 1280, 2)
                    p.put(0x09DD, event.x+dx, 2)
                    p.put(0x09E0, 1458, 2)
                    freq = Counter()
                    for t in range(alarm+50):
                        enemy = visit(p, t)
                        age = t-alarm
                        self.assertEqual(0x05BE74 in enemy, age == 0)
                        if age == 0:
                            self.assertEqual((p.byte(BODY+53), p.byte(BODY+54)), (angle, 0))
                            self.assertIn(0x01FBF6, p.trace)
                        if age == 8:
                            self.assertIn(0x05BF52, enemy)
                            self.assertIn(0x01FBE8, p.trace)
                            self.assertEqual((p.byte(BODY+53), p.byte(BODY+54)), (16, 8))
                        group = actors(p)
                        self.assertEqual(4 in group, 1 <= age <= 48)
                        self.assertEqual(2 in group, 9 <= age <= 40)
                        for role, a in group.items():
                            self.assertEqual((a.group, a.x, a.bias, p.byte(a.owner+27)),
                                             (155, event.x+offset, 128, angle))
                            self.assertEqual((a.y, a.attr, a.queue),
                                             (1480, 11, 2) if role == 4 else (1472, 43, 4))
                        if 2 in group:
                            pose = group[2].pose & 127
                            if not freq[pose]:
                                self.check_pair(group, (event.x-128, 1280))
                            freq[pose] += 1
                    self.assertEqual(freq, {6: 8, 7: 8, 8: 4, 9: 8, 10: 4})


@unittest.skipUnless(ROM and PRIVATE, "Set XSHARP_TEST_ROM_X3 and XSHARP_TEST_TRAPPER_FLOOR")
class Display(unittest.TestCase):
    def test_clocked_and_paused(self):
        from linux_x3_trapper_floor import FIRST, LAST, LOG_FROM, paired
        root, low, _ = paired(Path(PRIVATE))
        image = load_game("X3")
        events = read_events(root)
        commands, uploads, ports = timeline(events)
        self.assertEqual(len(events), 3131)
        ticks = tuple(range(LOG_FROM, LAST+1))
        self.assertEqual(uploads, ticks)
        self.assertEqual(tuple(c.start for c in commands), ticks)
        sample = {t: low[j*8192:(j+1)*8192] for j, t in enumerate(ticks)}
        total = Counter()
        for c in commands:
            check_queues(c, sample[c.start])
            self.assertEqual((c.trigger, c.returned, c.reserve), (c.start, c.start, 16))
        for t in range(FIRST, LAST+1):
            registers = (0x2100, 0x2102, 0x2103, 0x2105, 0x212C, 0x212D, 0x2130, 0x2131, 0x420C)
            self.assertEqual([ports[t][k] for k in registers], [15, 0, 0, 9, 19, 0, 0, 0, 0])
            c = commands[t-1-LOG_FROM]
            self.assertEqual(c.start, t-1)
            if t in (1549, 1557, 1584, 1592, 1597, 1631):
                self.assertEqual(execute(image, c), c.project(image))
            total.update(self.inspect_frame(image, root, t, c, sample[c.start]))
        self.assertEqual(total, {
            "tested": 48832, "flash": 44496, "covered": 4336, "edge": 683, "other": 85,
            "flash1": 48, "flash2": 48, "beam1": 32, "beam2": 32,
        })

    def inspect_frame(self, image, root, t, command, ram):
        from PIL import Image
        from linux_probe_series import descriptor, lookup
        from linux_x2_water import rgb5
        oam, vram, cgram = [(root/f"{t}-{key}.bin").read_bytes() for key in ("OAM", "VRAM", "CGRAM")]
        self.assertTrue(match(image, command, oam), t)
        with Image.open(root/f"native-{t}.png") as screen:
            rgb = screen.convert("RGB")
        entries = unpack(oam)
        owners = {q.entry.slot: q.owner for q in command.project(image)}
        # Owner identity includes the live effect type and row. Slots are reused on this route.
        expected = {0x18B8: (1549, 1596, "flash1"), 0x18D8: (1584, 1631, "flash2"),
                    0x19B8: (1557, 1588, "beam1"), 0x19D8: (1592, 1623, "beam2")}
        selected = set()
        for a in command.actors:
            s = a.owner
            if s < 0x1818 or a.group != 155 or ram[s+10] != 0x2D:
                continue
            if ram[s+3] == 4 or (ram[s+3] == 2 and ram[s+28] == 7):
                selected.add(s)
        self.assertEqual(selected, {s for s, (lo, hi, _) in expected.items() if lo <= t <= hi}, t)
        counts = Counter(expected[s][2] for s in selected)
        visible = defaultdict(set)
        for e in entries:
            slot = owners.get(e.slot)
            if slot not in selected:
                continue
            self.assertEqual(e.priority, 0 if ram[slot+3] == 4 else 2)
            self.assertEqual(e.attr >> 1 & 7, 5)
            for y in range(e.y, e.y+e.side):
                objects, tiles = row_budget(entries, y)
                self.assertTrue(objects <= 32 and tiles <= 34 and y < 224)
                for x in range(e.x, e.x+e.side):
                    self.assertTrue(0 <= x < 256)
                    if ink(e, vram, x, y):
                        visible[x, y].add(slot)
        for (x, y), shared in visible.items():
            front, color = next((e, index) for e in entries if (index := ink(e, vram, x, y)))
            owner = owners.get(front.slot)
            colors = {"OBJ"+str(front.priority): color}
            planes = {}
            for layer, addr in ((1, 0x1E5D), (2, 0x1E9D)):
                u, v = word(ram, addr)+x, word(ram, addr+3)+y+1
                _, desc = descriptor(vram, layer, u, v)
                if index := lookup(vram, desc, u, v):
                    planes[layer] = bool(desc & 0x2000)
                    colors[f"BG{layer}{'H' if planes[layer] else 'L'}"] = index
            winner = mode1_winner(9, front, planes)
            self.assertEqual(rgb5(rgb.getpixel((x, y))), word(cgram, colors[winner]*2), (t, x, y))
            counts["tested"] += 1
            if y >= 191:
                self.assertIs(planes[1], False)
            if owner in selected and ram[owner+3] == 4:
                self.assertEqual(winner, "BG1L")
                counts["flash"] += 1
            if y >= 191 and any(ram[s+3] == 2 for s in shared):
                if y >= 192:
                    self.assertTrue(owner in selected and ram[owner+3] == 4)
                    self.assertEqual(winner, "BG1L")
                    counts["covered"] += 1
                else:
                    self.assertEqual((y, winner), (191, "OBJ2"))
                    counts["edge" if owner in selected else "other"] += 1
        if t == 1557:
            self.assertEqual(command.camera, (1457, 1280))
            for x, y, want in ((130, 191, [(41, 223)]), (135, 192, [(16, 209), (17, 209), (41, 223)])):
                self.assertIn((x, y), visible)
                self.assertEqual([(e.slot, i) for e in entries if (i := ink(e, vram, x, y))], want)
            self.assertEqual((rgb5(rgb.getpixel((130, 191))), rgb5(rgb.getpixel((135, 192)))), (0x739C, 0x1484))
        return counts


if __name__ == "__main__":
    unittest.main()
