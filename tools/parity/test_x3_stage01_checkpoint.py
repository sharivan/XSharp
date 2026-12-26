"""X3 USA stage 01. Approach and restart around the first checkpoint.

Only the approach from the two intermediate doors is continuous. Supply the
earlier position, the enemy's zero HP once and one counter sample per visit.
Use the real cursor table, event passes, terrain, camera, palette and actors.
No resources leave the process. Output queues are assumed drained between
visits. These probes do not model display latency or blend a complete image.
"""
from copy import deepcopy
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_resource_streams as streams
from native_probe import C, Probe
from test_x3_bank01_pickups import foreground


SLOTS = (0x1818, 0x1838, 0x1858)
CLOSED = (15, 31, 47) * 2
OPEN = (0x138, 0x148, 0x148, 0x139, 0x149, 0x149)
FIRST, SECOND = 2552, 2808
EVENTS = (0x01E0F1, 0x01E182, 0x01E1D2, 0x01E217, 0x01E269, 0x01E053,
          0x05B9DB, 0x3CBFBF, 0x3CBFF3, 0x3CC38D, 0x39C030, 0x39C05A,
          0x03F6AD, 0x3DFF59, 0x04BC2D)


def clear_outputs(p):
    """Use separate, empty CPU output queues on every invocation."""
    for a in (0x09D3, *range(0xA1, 0xA3), *range(0xA4, 0xA8), *range(0xE8, 0xEE)):
        p.put(a, 0)


def read_cells(p, x):
    """Door map IDs under the original layout. Read left then right, top to bottom."""
    def cell(u, v):
        scene = p.byte(0x7EE800 + 32 * (v // 256) + u // 256)
        return p.word(0x7E2800 + 512 * scene + 32 * ((v & 255) // 16) + 2 * ((u & 255) // 16))
    return tuple(cell(x + i, 1431 + j) for i in (0, 16) for j in (-16, 0, 16))


def load_stage(image, checkpoint, *, stage=1):
    """Run the selector, palette, camera, marker and eight entry sweeps in setup order."""
    p = foreground(image, stage, stage)
    spec = layouts.GAMES["X3"]
    row = layouts.pointer_rows(image, spec)[stage]
    bg = layouts.read_layer(layouts.Footprint(image), spec, row, True, descriptors=False)
    for i, scene in enumerate(bg.layout.grid):
        y, x = divmod(i, bg.layout.width)
        p.put(0x7EEC00 + y * 32 + x, scene)
    for i, value in enumerate(bg.expanded()):
        p.put(0x7EA600 + i, value)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FB5, checkpoint)
    p.run(0x00A1C9, stop=(0x00A212,))
    p.run(0x00A25B, stop=(0x00A277,), limit=4000)
    p.run(0x00E552, limit=4000)
    p.run(0x00A2E6, stop=(0x00A2F2,), limit=40000)
    p.run(0x009B44)
    for _ in range(8):
        p.run(0x009B5C, limit=4000)
        if p.trace.count(0x00DED3) != 10:
            raise ValueError("Expected ten columns at each downward camera step")
    p.run(0x009B5C, stop=(0x009B7C,))
    if p.pc != 0x009B7C:
        raise ValueError("Expected camera entry sweeps to finish")
    p.run(0x00D8BF, limit=1800)
    p.put(0x7F5E, 0)
    p.run(0x009B7C, stop=(0x009B9E,), limit=20000)
    return p


def ready(p):
    """No fade or hardware time. Omit the repeated display packer after the passes."""
    p.run(0x009BA1, stop=(0x009C06,), limit=20000)
    for visit in range(1, 165):
        clear_outputs(p)
        p.run(0x009BA1, stop=(0x009C16,), limit=20000)
        if not p.byte(0x1CF8):
            if visit != 164:
                raise ValueError("Unexpected READY duration")
            return
    raise ValueError("READY slot still occupied")


def lead_in(p):
    """Jump from the introduction to the pre-door camera. Keep the palette histories."""
    # Retire the starting camera record, then admit #36..38 through ordinary scans.
    p.d = 0x1D18
    p.run(0x02D917)
    p.d = 0
    for x in (2240, 2272):
        for a, v in ((0x1E5D, x), (0x1E7A, x - 1), (0x1E60, 1280), (0x1E7C, 1280)):
            p.put(a, v, 2)
        p.run(0x00DE3A, limit=5000)
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 2304, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1280, 2)
    for a, v in ((0x09DD, 2495), (0x09E0, 1439), (0x09FA, 2495), (0x09FC, 1439),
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
    p.put(0xA8, 0x0100, 2)


def scene(p, t):
    clear_outputs(p)
    p.put(0x09CB, t & 255)
    p.run(0x009C40, stop=(0x009C57,), limit=40000)
    if p.pc != 0x009C57:
        raise ValueError("Expected mapped input, gameplay and movement scan")


def sample(p):
    """Palette hash excludes the universal row. It covers bytes $0320..03FF in order."""
    return dict(
        x=p.word(0x09DD), sub=p.byte(0x09DC), y=p.word(0x09E0),
        state=p.word(0x09DA), pending=p.byte(0x0A7B), image=p.byte(0x09EF) & 127,
        marker=p.byte(0x09E7), health=p.byte(0x09FF), contact=p.byte(0x0A36),
        velocity=(p.word(0x09F2), p.word(0x09F4)), room_lock=p.byte(0x1F5F) & 1,
        camera=tuple(p.word(a) for a in (0x1E5D, 0x1E60, 0x1E9D, 0x1EA0)),
        resources=tuple(p.byte(a) for a in (0x1F18, 0x1F19, 0x1F1A, 0x1F1B)),
        checkpoint=p.byte(0x1FB5), door_bit=p.byte(0x1F5D) & 128,
        doors=tuple((p.word(a + 26), p.byte(a + 1), p.byte(a + 23) & 127, p.byte(a + 15))
                    for a in range(0x1518, 0x1818, 48) if p.byte(a) and p.byte(a + 10) == 17),
        programs=tuple((p.byte(a + 11), p.byte(a + 1), p.word(a + 20), p.byte(a + 19))
                       for a in range(0x1818, 0x1D18, 32) if p.byte(a) and p.byte(a + 10) == 51),
        colors=tuple(p.word(a) for a in (0x338, 0x382, 0x3D8, 0x3DC)),
        palette=sha256(bytes(p.byte(a) for a in range(0x320, 0x400))).hexdigest(),
        markers=tuple(p.byte(0x7EFA02 + i * 5) for i in (38, 42, 49)),
        first=read_cells(p, FIRST), second=read_cells(p, SECOND))


def stage01_checkpoint(image):
    """Return the two controlled routes. Keys are zero-based gameplay visits after setup.

    Passage starts at (2495,1439), with the camera locked to (2304,1280).
    Hold Right throughout. Clear the active $4F's HP immediately before t990.
    Restart starts with checkpoint one. Hold Right from t40. No player death
    or transition between the two runs is simulated.
    """
    result = {}
    for route in ("restart", "passage"):
        restart = route == "restart"
        p = load_stage(image, int(restart))
        ready(p)
        if not restart:
            lead_in(p)
        captures, calls = {}, {pc: [] for pc in EVENTS}
        for t in range(145 if restart else 1694):
            if restart and t == 40:
                p.put(0xA8, 0x100, 2)
            if not restart and t == 990:
                if (p.word(0x0D58), p.byte(0x0D62), p.byte(0x0D7F)) != (0x201, 0x4F, 18):
                    raise ValueError("Expected the room actor in combat before the supplied defeat")
                p.put(0x0D7F, 0)
            scene(p, t)
            hits = set(p.trace).intersection(EVENTS)
            for pc in hits:
                calls[pc].append(t)
            if hits or t in (0, 1, 20, 21, 22, 29, 30, 39, 40, 321, 905, 906, 907, 937, 1230, 1535) or (
                    2939 <= p.word(0x09DD) <= 2949 or 3070 <= p.word(0x09DD) <= 3075):
                captures[t] = sample(p)
        result[route] = (captures, calls)
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Stage01CheckpointTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_camera_columns_and_rows_admit_three_palette_programs_together(self):
        initial = Probe(self.image, db=6)
        initial.put(0x1FAE, 1)
        initial.run(0x00DD75, limit=40000)
        # Three programs plus one other record in the same column at Y=$0480.
        for x, old_x, y, old_y, admit in (
            (127, 126, 1024, 1024, False), (128, 127, 896, 896, False),
            (128, 127, 897, 897, True), (128, 127, 1184, 1184, True),
            (128, 127, 1185, 1185, False), (415, 416, 1024, 1024, True),
            (416, 417, 1024, 1024, False), (384, 385, 1024, 1024, False),
            (256, 256, 880, 879, False), (256, 256, 881, 880, True),
            (256, 256, 912, 911, True), (256, 256, 913, 912, False),
            (256, 256, 1152, 1153, False), (256, 256, 1153, 1154, True),
            (256, 256, 1184, 1185, True), (256, 256, 1185, 1186, False),
        ):
            with self.subTest(x=x, old_x=old_x, y=y, old_y=old_y):
                p = deepcopy(initial)
                for a, v in ((0x1E5D, x), (0x1E7A, old_x), (0x1E60, y), (0x1E7C, old_y)):
                    p.put(a, v, 2)
                p.run(0x00DE3A, limit=4000)
                self.assertEqual(p.trace.count(0x00DF75), 4 if admit else 0)
                self.assertEqual(tuple(p.word(a + 10) for a in SLOTS),
                                 (0x0333, 0x0433, 0x0533) if admit else (0, 0, 0))

    def test_restart_tracks_the_initial_eight_background_steps_before_control(self):
        p = load_stage(self.image, 1)
        self.assertEqual(sample(p)["camera"], (2816, 1280, 1024, 512))
        self.assertEqual(p.word(0x338), 0x0D90)
        p.run(0x009BA1, stop=(0x009C06,), limit=20000)
        for visit in range(10):
            if visit:
                clear_outputs(p)
                p.run(0x009BA1, stop=(0x009C16,), limit=20000)
            self.assertEqual(sample(p)["camera"],
                             (2816, 1280, max(896, 1024 - 16 * visit), min(608, 512 + 16 * visit)))
            self.assertEqual(p.word(0x338), 0x0D90)

    def test_running_gate_uses_player_and_reactivates_frozen_slots(self):
        p = load_stage(self.image, 0)
        self.assertEqual((p.word(0x09DD), p.word(0x09E0)), (384, 1024))
        self.assertEqual(tuple(p.word(a) for a in SLOTS), (1,) * 3)
        p.run(0x00DB07, limit=4500)
        self.assertEqual(tuple(p.word(a) for a in SLOTS), (0x281,) * 3)
        self.assertNotIn(0x04BC80, p.trace)
        # Hold camera outside, test the player bounds and status independently.
        for x, y, hp, lock, allowed in (
            (255, 256, 1, 0, False), (256, 256, 1, 0, True),
            (2942, 1534, 1, 0, True), (2943, 1534, 1, 0, False),
            (256, 255, 1, 0, False), (256, 1535, 1, 0, False),
            (384, 1024, 0x80, 0, False), (384, 1024, 0x81, 0x80, False),
            (384, 1024, 0x81, 1, True),
        ):
            with self.subTest(x=x, y=y, hp=hp, lock=lock):
                q = deepcopy(p)
                q.put(0x1E5D, 3100, 2)
                q.put(0x1E60, 1800, 2)
                q.put(0x09DD, x, 2)
                q.put(0x09E0, y, 2)
                q.put(0x09FF, hp)
                q.put(0x1F5F, lock)
                for a in SLOTS:
                    q.d = a
                    q.run(0x02FEEF)
                    self.assertEqual((q.m, q.ix, bool(q.p & C)), (8, 8, allowed))
                q.d = 0
                q.run(0x00DB07, limit=4500)
                self.assertEqual(q.trace.count(0x04BC80), 23 if allowed else 0)
                self.assertEqual(tuple(q.byte(a + 1) for a in SLOTS), (4 if allowed else 2,) * 3)

        p.put(0x1F2C, 1)
        p.d = 0
        p.run(0x00DB07, limit=4500)
        expected = ((3, 4, 0x8190, 16), (4, 4, 0x81A1, 16), (5, 4, 0x81BE, 16))
        self.assertEqual(sample(p)["programs"], expected)
        self.assertEqual(tuple((p.byte(a + 15), p.byte(a + 24)) for a in SLOTS),
                         ((0x38, 4), (0x82, 15), (0xD8, 4)))
        self.assertEqual(p.byte(0xA1), 5)
        p.d = 0
        p.run(0x00DB07, limit=4500)
        self.assertEqual(sample(p)["programs"], expected)
        p.put(0x1F2C, 0)
        for _ in range(15):
            p.d = 0
            p.run(0x00DB07, limit=4500)
        p.put(0x09DD, 2943, 2)
        for _ in range(2):
            p.d = 0
            p.run(0x00DB2C, limit=4500)
            self.assertEqual(tuple(p.byte(a + 19) for a in SLOTS), (1,) * 3)
            self.assertEqual(p.byte(0xA1), 5)
        p.d = 0
        p.put(0x09DD, 2942, 2)
        p.run(0x00DB2C, limit=4500)
        self.assertEqual(sample(p)["programs"],
                         tuple((i, state, ptr + 3, duration) for i, state, ptr, duration in expected))
        self.assertEqual(p.byte(0xA1), 8)

    def test_checkpoint_is_strictly_past_2944_even_with_a_fraction(self):
        for previous in (0, 1):
            p = Probe(self.image, db=6, d=0x1D18)
            for a, v in ((0x1D18, 1), (0x1D22, 0x010B), (0x1D1D, 2944), (0x1D20, 1408),
                         (0x1E5D, 2816), (0x1E60, 1280), (0x09DD, 2944)):
                p.put(a, v, 2)
            p.put(0x09DC, 255)
            p.put(0x1FB5, previous)
            p.run(0x3DFF1D)
            self.assertEqual((p.byte(0x1FB5), p.word(0x1D18)), (previous, 0 if previous else 0x101))
            self.assertNotIn(0x3DFF59, p.trace)
            self.assertEqual(0x3DFF2E in p.trace, bool(previous))
            if not previous:
                p.put(0x09DC, 0)
                p.put(0x09DD, 2945, 2)
                p.run(0x3DFF1D)
                self.assertIn(0x3DFF59, p.trace)
                self.assertEqual((p.byte(0x1FB5), p.word(0x1D18)), (1, 0))

    def test_doors_then_palette_then_checkpoint_compared_to_restart(self):
        routes = stage01_checkpoint(self.image)
        restart, direct = routes["restart"]
        passage, calls = routes["passage"]
        self.assertEqual({pc: times for pc, times in direct.items() if times}, {0x39C05A: [86]})
        self.assertEqual(calls, {
            0x01E0F1: [30, 1231], 0x01E182: [122, 1323], 0x01E1D2: [240, 1441],
            0x01E217: [333, 1534], 0x01E269: [333, 1534], 0x01E053: [333, 1534],
            0x05B9DB: [333], 0x3CBFBF: [635], 0x3CBFF3: [990], 0x3CC38D: [1230],
            0x39C030: [15, 1561], 0x39C05A: [960, 1605], 0x03F6AD: [1534],
            0x3DFF59: [1606], 0x04BC2D: [1692],
        })
        for home, name, start, pos in ((FIRST, "first", 30, (2534, 64)),
                                       (SECOND, "second", 1231, (2793, 134))):
            first = passage[start]
            self.assertEqual((first["x"], first["sub"]), pos)
            for dt, phase, frame, marker, request in (
                (0, 4, 0, 0, 0x98), (92, 6, 9, 128, 0x9C), (210, 8, 9, 0, 0x9E)
            ):
                s = passage[start + dt]
                self.assertIn((home, phase, frame, marker), s["doors"])
                self.assertEqual((s["pending"], s[name], s["door_bit"]), (request, OPEN, 128))
            retired = passage[start + 303]
            self.assertEqual(retired[name], CLOSED)
            self.assertNotIn(home, [door[0] for door in retired["doors"]])
        self.assertEqual(passage[333]["doors"], ((SECOND, 2, 0, 0),))
        self.assertEqual(passage[1230]["second"], CLOSED)
        self.assertEqual((passage[990]["room_lock"], passage[1230]["room_lock"]), (1, 0))
        # A real reaction during this route accounts for the delay before reaching the next door.
        self.assertEqual([passage[t]["health"] for t in (905, 906, 907)], [16, 0x8D, 0x8D])
        for t, x, state, velocity, marker in (
            (906, 2676, 0x204, (0x178, 0), 2), (907, 2676, 0x20E, (0xFF76, 0x200), 0),
            (937, 2661, 0, (0xFF76, 0xFFC0), 128),
        ):
            s = passage[t]
            self.assertEqual((s["x"], s["state"], s["velocity"], s["marker"]),
                             (x, state, velocity, marker))
        self.assertEqual(passage[1534]["camera"], (2816, 1280, 768, 640))
        self.assertEqual(passage[1561]["resources"], (5, 0, 1, 3))

        camera = (2816, 1280, 896, 608)
        before = "33187bea662df9e4de9bad56cde6653c30189c9377022a6ff1625b18d2d75cb7"
        after = "dc787c08c8a91d6817744b4a3e84514797e3952406b10131478dd2d2faa19ba4"
        old_colors = (0x04CA, 0x0D2D, 0x04CA, 0x0D90)
        new_colors = (0x0D90, 0x4630, 0x3E10, 0x1D08)
        self.assertEqual(passage[1561]["camera"], camera)
        for t, x, fraction, image, marker, selected, saved in (
            (1603, 2942, 14, 7, 4, 1, 0), (1604, 2943, 134, 7, 4, 1, 0),
            (1605, 2944, 254, 7, 4, 2, 0), (1606, 2946, 118, 8, 5, 2, 1)
        ):
            s = passage[t]
            self.assertEqual((s["x"], s["sub"], s["y"], s["state"], s["image"], s["marker"]),
                             (x, fraction, 1439, 0x204, image, marker))
            self.assertEqual((s["checkpoint"], s["resources"]), (saved, (5, 0, selected, 3)))
            self.assertEqual((s["palette"], s["colors"]),
                             (after, new_colors) if selected == 2 else (before, old_colors))
            self.assertEqual(s["programs"][:3],
                             ((3, 4, 0x8196, 10), (4, 4, 0x81B3, 10), (5, 4, 0x81C4, 10)))
            # Phase two has not initialized its cursor or delay and can retain reused slot bytes.
            self.assertEqual(s["programs"][3][:2], (6, 2))
            self.assertEqual((s["first"], s["second"], s["doors"], s["door_bit"]),
                             (CLOSED, CLOSED, (), 0))
            self.assertEqual(s["markers"], (1, 1, 1 - saved))
            if t < 1606:
                self.assertEqual(s["camera"], camera)
        self.assertEqual((passage[1691]["x"], passage[1692]["x"]), (3071, 3072))
        self.assertEqual(passage[1691]["programs"][3][:2], (6, 2))
        self.assertEqual(passage[1692]["programs"][3], (6, 4, 0x81F1, 16))

        self.assertEqual((restart[0]["x"], restart[0]["y"], restart[0]["camera"]),
                         (2880, 1280, camera))
        for t, y, state, image, marker in (
            (1, 1280, 0x222, 60, 128), (20, 1432, 0x222, 60, 128), (21, 1439, 0x222, 60, 128),
            (22, 1439, 0x422, 61, 0), (29, 1439, 0x422, 0, 128), (30, 1439, 0, 0, 128),
        ):
            s = restart[t]
            self.assertEqual((s["y"], s["state"], s["image"], s["marker"]), (y, state, image, marker))
        self.assertEqual([(restart[t]["x"], restart[t]["sub"]) for t in (85, 86, 87)],
                         [(2942, 192), (2944, 56), (2945, 176)])
        for s in restart.values():
            self.assertEqual((s["checkpoint"], s["resources"]), (1, (5, 0, 2, 3)))
            self.assertEqual((s["first"], s["second"], s["doors"], s["door_bit"]),
                             (CLOSED, CLOSED, ((SECOND, 2, 0, 0),), 0))
            self.assertEqual(s["markers"], (0, 1, 0))
            self.assertEqual(s["programs"], ((6, 2, 0, 0),))
            self.assertEqual((s["palette"], s["colors"]), (after, new_colors))

    def test_layer_samples_select_the_affected_palette_entries(self):
        # Palette and nonzero pixel indices only. No inference about OBJ coverage or scanline time.
        self.assertEqual(asm.read(self.image, 0x06F4B7, 6), bytes.fromhex("27 00 7e 00 91 ff"))
        p, _ = streams.probe("X3", self.image, 0x27)
        spec = layouts.GAMES["X3"]
        row = layouts.pointer_rows(self.image, spec)[1]
        for back, x, y, expected in (
            (False, 2816 + 95, 1280 + 124, (0x0CC, 0x269D, 0x1C)),
            (True, 896 + 88, 608 + 36, (0x3A5, 0x1365, 0x41)),
        ):
            layer = layouts.read_layer(layouts.Footprint(self.image), spec, row, back)
            scene_id = layer.layout.grid[y // 256 * layer.layout.width + x // 256]
            map_id = layer.map_words(scene_id)[(y & 255) // 16 * 16 + (x & 255) // 16]
            descriptor = layer.maps[map_id][(y // 8 & 1) * 2 + (x // 8 & 1)]
            self.assertEqual(descriptor & 0xC000, 0)
            tile = descriptor & 1023
            self.assertTrue(16 <= tile < 1024)
            # The job starts at word $1100, tile 16 relative to word $1000.
            b = 0x7F0000 + (tile - 16) * 32 + (y & 7) * 2
            sample_bit = 7 - (x & 7)
            pixel = sum(((p.byte(b + off) >> sample_bit) & 1) << i
                        for i, off in enumerate((0, 1, 16, 17)))
            self.assertNotEqual(pixel, 0)
            self.assertEqual((map_id, descriptor, (descriptor >> 10 & 7) * 16 + pixel), expected)


if __name__ == "__main__":
    unittest.main()
