"""X3 USA water. CPU requests, channel publication, stage bounds and layer-local color math.

The fixture controls camera and player positions and grants one DMA per worker yield.
Line and color projections are conditional on the recorded mirrors and a supplied
opaque sub-screen pixel. No PPU timing, interrupt delivery or rendering is simulated.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_hdma_tables as hdma
import native_resource_streams as streams
import native_placements as placements
from native_probe import C, M, X, Probe
from test_x3_bank01_pickups import foreground
import test_x3_stage01_checkpoint as checkpoint


SLOT = 0x1D18
PALETTE = 0x1818


def markers(image, stage):
    return placements.decode_directory(image, placements.DIRECTORIES["X3"])[stage][2]


def place(p, slot, event):
    """Write the low-RAM fields a successful allocator would populate."""
    for a, v in ((0, 1), (5, event.x), (8, event.y), (10, event.selector | event.parameter << 8),
                 (12, 0xFA02 + 5 * event.index)):
        p.put(slot + a, v, 2)
    p.put(0x7EFA02 + 5 * event.index, 1)


def positions(p, x, y, px=None, py=None):
    for a, v in ((0x1E5D, x), (0x1E60, y), (0x09DD, x + 128 if px is None else px),
                 (0x09E0, y + 112 if py is None else py)):
        p.put(a, v, 2)


def enter(image, stage=4, event=49, checkpoint=1, *, maps=False):
    p = foreground(image, stage, stage) if maps else Probe(image, db=0)
    p.db = 0
    p.run(0x008016, stop=(0x00807A,), limit=16000)
    if (0x062101, 3) not in p.writes:
        raise ValueError("Expected OBJ base word $6000")
    p.run(0x008590)
    p.run(0x0085C5)
    p.put(0x1FAE, stage)
    p.put(0x1FB5, checkpoint)
    p.run(0x00A1C9, stop=(0x00A212,))
    p.run(0x00A25B, stop=(0x00A277,), limit=4000)
    p.run(0x00B67A, limit=4000)
    e = markers(image, stage)[event]
    if (e.kind, e.selector) != (2, 8):
        raise ValueError("Expected a type 2 window event")
    place(p, SLOT, e)
    positions(p, e.x - 128, e.y - 112)
    return p


def event_pass(p):
    p.d = 0
    p.run(0x00DB5D, limit=5000)
    p.d = 0


def transfer(p):
    """Run the selected worker in slices. Replace the wait with one complete queue visit.

    The request has already set $50,$52. Start with the worker's $A0=$20,
    step up to $B655 and resume at the return PC after invoking the copied
    $7E:2239 consumer. The hardware transfer itself is outside this fixture.
    """
    if (p.word(0x50), p.word(0x52)) != (0x0101, 0xB5CC):
        raise ValueError("Missing worker")
    p.put(0xA0, 0x20)
    p.d = 0
    pc = 0x00B5CC
    jobs = []
    for _ in range(4):
        p.run(pc, stop=(0x00B655, 0x00811B), limit=5000)
        if p.pc == 0x00811B:
            if p.byte(0x50) or p.byte(0x1F5D) & 4:
                raise ValueError("Worker did not retire")
            p.put(0xA0, 0)
            return jobs
        if p.pc != 0x00B655 or p.byte(0xA4) != 8:
            raise ValueError("Expected a single pending job")
        saved = p.a, p.x, p.y, p.p
        p.p |= M | X
        p.x = p.y = 0
        p.run(0x7E2239, stop=(0x7E227F,))
        if p.pc != 0x7E227F or p.byte(0xA4):
            raise ValueError("Transfer queue still active")
        jobs.extend(hdma._queued_dma(p))
        p.a, p.x, p.y, p.p = saved
        pc = 0x00B658
    raise ValueError("Unexpected number of worker yields")


def configure(p):
    jobs = []
    for _ in range(2):
        event_pass(p)
        jobs.extend(transfer(p))
    event_pass(p)
    if (p.word(SLOT + 1), p.byte(0x1F19)) != (0x0602, 3):
        raise ValueError("Window is not ready")
    return jobs


def publish(p):
    """Execute the reset-copied mirror, descriptor and HDMA publication routines in order."""
    p.d = 0
    p.db = 6
    p.run(0x7E20BB)
    writes = [(a & 65535, v) for a, v in p.writes]
    p.run(0x7E2314)
    writes.extend((a & 65535, v) for a, v in p.writes)
    p.db = 6
    return writes


def intervals(p):
    """Read the four-byte endpoint data through the published indirect pointers."""
    result = []
    for ptr in range(0x902, 0x912, 3):
        length = p.byte(ptr)
        if not length:
            return tuple(result)
        source = p.word(ptr + 1)
        if length > 127 or source not in (0x912, 0x914):
            raise ValueError("Unexpected window record")
        result.append((length, p.byte(source), p.byte(source + 1)))
    raise ValueError("Unterminated window list")


def line_span(p):
    """[first,end) interior HDMA runs. At X zero [0,0] is itself inclusive."""
    first = end = cursor = 0
    for length, left, right in intervals(p):
        if right > 0:
            if not end:
                first = cursor
            end = min(cursor + length, 224)
        cursor += length
    return (first, end) if end > first else None


def layer_pixel(image, sx, sy, x, y):
    """Raw BG3 descriptor and nonzero index at a projected screen point before masking."""
    u = (x + sx) & 255
    # Test the one-row offset explicitly. The HDMA counts still refer to display rows.
    v = (y + sy + 1) & 255
    at = 0x2BF800 + 2 * (v // 8 * 32 + u // 8)
    descriptor = int.from_bytes(asm.read(image, at, 2), "little")
    tile = descriptor & 1023
    if descriptor & 0xE000 != 0x2000 or not 1 <= tile <= 5:
        raise ValueError("Expected an unflipped priority BG3 tile")
    b = 0x3EFD80 + tile * 16 + 2 * (v & 7)
    lo, hi = asm.read(image, b, 2)
    bit = 7 - (u & 7)
    pixel = (lo >> bit & 1) + 2 * (hi >> bit & 1)
    if not pixel:
        raise ValueError("Transparent BG3 sample")
    return descriptor, (descriptor >> 10 & 7) * 4 + pixel


def average(a, b):
    """SNES half addition with a real, opaque sub-screen operand, before brightness."""
    return sum(((a >> shift & 31) + (b >> shift & 31)) // 2 << shift for shift in (0, 5, 10))


def room(image):
    """Jump to a cleared Hotareeca room. Enter with a configured water controller and panel #98."""
    p = enter(image, maps=True)
    configure(p)
    # Both OBJ palette setup slices. The intervening HUD tile resource is tested separately.
    p.run(0x00A2AA, stop=(0x00A2BA,), limit=1500)
    p.run(0x00A2BF, stop=(0x00A2CD,), limit=1500)
    p.put(0x7F5E, 0)
    p.d = 0x09D8
    p.run(0x0480C3, limit=5000)
    p.d = 0
    for a in (0x0A55, 0x0A07, 0x0A3C):
        p.put(a, 0)
    positions(p, 4352, 1280, 4560, 1455)
    event_pass(p)
    for a in (0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 4352, 2)
    for a in (0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1280, 2)
    for a, v in ((0x09FA, 4560), (0x09FC, 1455), (0x09D6, 0x8A95), (0x09F8, 0xB404),
                 (0x0A37, 0xFA80), (0x1E80, 96), (0x1E82, 128), (0x1E84, 128), (0x1E86, 128)):
        p.put(a, v, 2)
    for a, v in ((0x1F45, 0), (0x1F4F, 0), (0x1F18, 12), (0x1F1A, 3), (0x09D9, 2),
                 (0x09DA, 0), (0x09F6, 64), (0x09FF, 16), (0x0A03, 4)):
        p.put(a, v)
    p.run(0x00B67A, limit=4000)
    p.d = 0x09D8
    p.run(0x04A63C)
    p.a = 0x50
    p.run(0x04B8F4)
    p.d = 0
    p.put(0xA8, 0x0100, 2)
    place(p, 0x1518, markers(image, 4)[98])
    return p


def scene(p, t):
    """Supply Right and a frame counter. Stop just before new camera admissions."""
    for a in (0x09D3, *range(0xA1, 0xA3), *range(0xA4, 0xA8), *range(0xE8, 0xEE)):
        p.put(a, 0)
    p.put(0x09CB, t & 255)
    p.run(0x009C40, stop=(0x009C54,), limit=18000)
    if p.pc != 0x009C54:
        raise ValueError("Expected end of the gameplay pass")


def water_drain(image):
    """Zero-based scene visits with the player at (4560,1455), camera (4352,1280), Right held.

    The scene contains door #98 and controller #49, after the room fight. No enemies
    or new markers are admitted. Poll the relocated display copies once per visit
    and compare the physical query at the player's own integer Y.
    """
    p = room(image)
    rows = []
    for t in range(580):
        scene(p, t)
        steps = tuple(pc for pc in p.trace if pc in (
            0x01E0F1, 0x01E182, 0x01E1D2, 0x01E217, 0x01E269, 0x01E053, 0x00DB7E,
            0x39B7CC, 0x39B7FD, 0x39B861, 0x39B885, 0x39B876, 0x04D1EF, 0x39B821))
        publish(p)
        p.a = p.word(0x09E0)
        p.p &= ~M
        p.run(0x02DF16)
        wet = bool(p.p & C)
        p.p |= M
        rows.append(dict(
            x=p.word(0x09DD), fraction=p.byte(0x09DC), y=p.word(0x09E0),
            state=p.word(0x09DA), pending=p.byte(0x0A7B), door=p.word(0x1518),
            camera=(p.word(0x1E5D), p.word(0x1E60)), lock=p.byte(0x1F25),
            controller=p.word(SLOT), count=p.word(SLOT + 4),
            scroll=(p.word(0xBD), p.word(0xBF)), mask=p.byte(0xC4),
            main_sub=p.word(0xC1), math=p.word(0xC9), wet=wet,
            span=line_span(p) if p.byte(0xC4) else None, steps=steps))
    return rows


def water_entrance(image):
    """Run CP1 to the shaft without warping the player. Controller timing is an explicit input.

    Hold Right, plus B from t62..97. Keep the ongoing object worker busy through t126.
    Grant it completion then and drain any additional object request after each scene
    pass. Grant each secondary worker all its ordered DMA visits before the next pass.
    """
    p = checkpoint.load_stage(image, 1, stage=4)
    p.put(0x7EFFC0, 0x8040, 2)
    p.put(0x7EFFC2, 0x20)
    checkpoint.ready(p)
    rows = []
    for t in range(247):
        p.put(0xA8, 0x0100 | (0x8000 if 62 <= t < 98 else 0), 2)
        checkpoint.scene(p, t)
        hits = tuple(a for a in p.trace if a in (0x39B6C4, 0x39B7A4, 0x39B7C7, 0x39B7CC, 0x39B885))
        if t == 125:
            # Load the copied interrupt routines before the first worker grant.
            p.run(0x008016, stop=(0x008047,), limit=7000)
        jobs = []
        if t >= 126:
            p.put(0x1F38, 0)
            p.put(0xA4, 0)
            if p.byte(0x50):
                jobs = transfer(p)
            p.put(0x40, 0)
        if t >= 130:
            publish(p)
        rows.append(dict(
            x=p.word(0x09DD), y=p.word(0x09E0), state=p.word(0x09DA),
            camera=(p.word(0x1E5D), p.word(0x1E60)), hits=hits, requests=len(jobs),
            slots=tuple((a, p.word(a + 1), p.word(a + 12)) for a in range(0x1D18, 0x1E18, 16)
                        if p.byte(a) and p.byte(a + 10) == 8),
            scroll=(p.word(0xBD), p.word(0xBF)),
            span=line_span(p) if t >= 130 and p.byte(0xC4) else None))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3WaterMathTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_real_checkpoint_one_jump_admits_the_marker_before_the_first_visible_interval(self):
        r = water_entrance(self.image)
        self.assertEqual((r[0]["x"], r[0]["y"], r[30]["y"]), (2432, 512, 687))
        self.assertEqual([(r[t]["x"], r[t]["y"]) for t in (70, 80, 100)],
                         [(2481, 650), (2496, 633), (2525, 655)])
        self.assertEqual((r[123]["camera"], r[123]["slots"]), ((2431, 512), ()))
        self.assertEqual((r[124]["camera"], r[124]["hits"]), ((2432, 512), ()))
        for t, state in enumerate((0, 2, 2, 0x0202, 0x0402, 0x0602, 0x0602), 124):
            self.assertEqual(r[t]["slots"], ((0x1D78, state, 0xFAF7),))
        self.assertEqual([(i, s["requests"]) for i, s in enumerate(r) if s["requests"]],
                         [(127, 1), (128, 2)])
        self.assertEqual(r[130]["hits"], (0x39B6C4, 0x39B7CC, 0x39B885))
        self.assertFalse(any(s["span"] for s in r[:199]))
        self.assertEqual((r[198]["camera"], r[199]["camera"]), ((2555, 733), (2557, 740)))
        self.assertEqual(r[199]["span"], (220, 224))
        self.assertEqual((r[245]["x"], r[245]["y"], r[245]["state"]), (2681, 960, 0x0212))
        self.assertEqual((r[245]["camera"], r[245]["scroll"], r[245]["span"]),
                         ((2560, 832), (2560, 0xFF80), (128, 224)))

    def test_door_end_arms_release_on_the_same_pass_as_the_panel_retires(self):
        r = water_drain(self.image)
        for t, phase, command, state in (
            (18, 4, 0x98, 0x0204), (110, 6, 0x9C, 0x0018), (228, 8, 0x9E, 0x001C)
        ):
            self.assertEqual((r[t]["door"], r[t]["pending"], r[t]["state"]),
                             (phase * 256 + 255, command, state))
        self.assertEqual((r[18]["x"], r[18]["fraction"]), (4581, 160))
        self.assertEqual(r[228]["camera"], (4608, 1280))
        for t in range(18, 321):
            self.assertIn(0x00DB7E, r[t]["steps"])
            self.assertNotIn(0x39B7CC, r[t]["steps"])
            self.assertEqual((r[t]["controller"], r[t]["span"], r[t]["scroll"]),
                             (0x0241, (0, 224), (4352, 0xFF10)))
        self.assertEqual(r[321]["steps"], (0x01E217, 0x01E269, 0x01E053, 0x39B7CC, 0x39B7FD))
        self.assertEqual(r[321]["scroll"], (4608, 0xFF10))
        for dt in range(256):
            s = r[321 + dt]
            self.assertEqual((s["door"], s["x"], s["fraction"], s["y"], s["state"]),
                             (0, 4635, 24, 1455, 0x041E))
            self.assertEqual(s["count"], 1280 + dt)
            self.assertEqual(s["span"], (dt, 224) if dt < 224 else None)
            self.assertEqual(s["scroll"][1], (-min(dt, 223) & 65535) if dt else 0xFF10)
            self.assertEqual(0x39B885 in s["steps"], 224 <= dt <= 254)
            self.assertEqual(0x39B861 in s["steps"], bool(dt))
            if dt < 255:
                self.assertEqual((s["lock"], s["controller"], s["mask"], s["pending"], s["wet"]),
                                 (1, 0x0441, 0x80, 0, True))
                self.assertEqual((s["main_sub"], s["math"]), (0x1317, 0x7F02))
        self.assertEqual(r[576]["steps"], (0x39B861, 0x39B876, 0x04D1EF, 0x39B821))
        self.assertEqual(tuple(r[576][k] for k in ("lock", "controller", "mask", "pending",
                                                  "wet", "main_sub", "math")),
                         (0, 0, 0, 128, False, 0x13, 0))
        self.assertEqual((r[577]["state"], r[577]["pending"], r[578]["x"], r[579]["x"]),
                         (0x0200, 0, 4635, 4636))

    def test_marker_inventory_worker_transfers_and_published_channel(self):
        directory = placements.decode_directory(self.image, placements.DIRECTORIES["X3"])
        windows = [(stage, e.index, e.selector, e.parameter) for stage, (_, _, events) in enumerate(directory)
                   for e in events if e.kind == 2 and e.selector in (7, 8)]
        self.assertEqual(windows, [(4, 6, 8, 128), (4, 49, 8, 0), (10, 126, 8, 3),
                                   (11, 22, 8, 1), (11, 83, 8, 2)])
        jobs = [(128, 0, 96, 0x3EFD80), (128, 0x800, 1024, 0x2BF800),
                (128, 0xA00, 1024, 0x2BFC00)]
        for stage, marker, cp, x, y, span, endpoints, colors in (
            (4, 49, 1, 2592, 832, (128, 224), (0, 255), (0x28C2, 0x1840, 0x1840, 0x1840)),
            (10, 126, 0, 5536, 1650, (46, 141), (96, 255), (0x1CE2, 0x2DA7, 0x426C, 0x2DA7)),
            (11, 22, 0, 1536, 2064, (32, 224), (0, 255), (0x38C2, 0x2840, 0x2840, 0x2840)),
            (11, 83, 0, 4128, 448, (64, 224), (224, 255), (0x38C2, 0x2840, 0x2840, 0x2840)),
        ):
            with self.subTest(stage=stage, marker=marker):
                p = enter(self.image, stage, marker, cp)
                self.assertEqual(configure(p), jobs)
                positions(p, x, y)
                event_pass(p)
                self.assertEqual(p.byte(0x1F53) & 1, int(stage != 10))
                self.assertEqual(p.word(SLOT), 0 if stage == 10 else 0x0241)
                self.assertEqual(p.byte(0x7EFA02 + 5 * marker), 1)
                self.assertEqual(tuple(p.word(0x300 + 2 * i) for i in (9, 10, 11, 14)), colors)
                writes = publish(p)
                for port, data in ((0x2105, 9), (0x2109, 8), (0x210C, 0), (0x2124, 3),
                                   (0x2130, 2), (0x2131, 127), (0x212C, 23), (0x212D, 19)):
                    self.assertIn((port, data), writes)
                self.assertEqual([v for a, v in writes if a == 0x420C], [0, 128])
                self.assertEqual([(a, v) for a, v in writes if 0x4310 <= a < 0x4380], [
                    (0x4370, 0x41), (0x4371, 0x26), (0x4372, 2),
                    (0x4373, 9), (0x4374, 0), (0x4377, 0)])
                self.assertEqual(p.byte(0x1FA9), 4)
                self.assertEqual(tuple(p.byte(0x902 + i) for i in range(80)),
                                 tuple(p.byte(0x952 + i) for i in range(80)))
                self.assertEqual((p.byte(0x914), p.byte(0x915)), endpoints)
                self.assertEqual(line_span(p), span)

    def test_busy_flags_delay_requests_and_the_first_built_table(self):
        p = enter(self.image)
        p.put(0x40, 1)
        event_pass(p)
        self.assertEqual((p.word(SLOT + 1), p.byte(0x1F19), p.byte(0x50)), (2, 0, 0))
        self.assertEqual((p.word(0xC1), p.word(0xC9), p.byte(0x8D1)), (0x1313, 0x7F02, 1))
        self.assertEqual([(a & 65535, v) for a, v in p.writes if 0x2123 <= a & 65535 <= 0x2132],
                         [(0x2132, 224), (0x2126, 1), (0x2127, 0), (0x2124, 3),
                          (0x2130, 2), (0x2131, 127), (0x212E, 4)])
        p.put(0x40, 0)
        event_pass(p)
        for i in (1, 2):
            for _ in range(2):
                event_pass(p)
                self.assertEqual((p.byte(SLOT + 2), p.byte(0x1F19), p.byte(0x1F5D) & 4),
                                 (2 * i, i, 4))
                self.assertNotIn(0x39B89F, p.trace)
            self.assertEqual(len(transfer(p)), i)
            event_pass(p)
        self.assertEqual((p.byte(SLOT + 2), p.byte(0x1F19), p.byte(0x1F5D) & 4), (6, 3, 0))
        self.assertEqual(p.byte(0xC1), 0x13)
        event_pass(p)
        self.assertIn(0x39B89F, p.trace)
        self.assertEqual(p.byte(0xC1), 0x17)

    def test_vertical_and_horizontal_clips_precede_the_scanline_projection(self):
        p = enter(self.image)
        configure(p)
        for y, vofs, visible in (
            (736, 0, None), (737, -223, (223, 224)), (831, -129, (129, 224)),
            (832, -128, (128, 224)), (833, -127, (127, 224)), (959, -1, (1, 224)),
            (960, 0, (0, 224)), (975, 15, (0, 224)), (976, -240, (0, 224)),
            (1280, -240, (0, 224)), (1311, -240, (0, 224)), (1312, -240, (0, 223)),
            (1534, -240, (0, 1)), (1535, -240, None),
        ):
            with self.subTest(y=y):
                positions(p, 2592, y)
                event_pass(p)
                writes = publish(p)
                self.assertEqual([v for a, v in writes if a == 0x2112],
                                 [vofs & 255, vofs >> 8 & 255])
                self.assertEqual(line_span(p), visible)
                if y == 832:
                    self.assertEqual(intervals(p), ((127, 0, 0), (1, 0, 0), (127, 0, 255),
                                                    (113, 0, 255), (1, 0, 0)))
                if visible is None:
                    self.assertEqual(intervals(p), ((1, 0, 0),))
        for x, left in ((2240, None), (2241, 255), (2464, 32), (2495, 1), (2496, 0), (4607, 0)):
            positions(p, x, 800)
            event_pass(p)
            publish(p)
            if left is None:
                self.assertIsNone(line_span(p))
            else:
                self.assertEqual(line_span(p), (160, 224))
                self.assertEqual((p.byte(0x914), p.byte(0x915)), (left, 255))

    def test_low_route_suspension_uses_both_thresholds_and_aliases_the_next_record(self):
        p = enter(self.image)
        configure(p)
        positions(p, 4095, 832, 4200, 703)
        event_pass(p)
        self.assertIn(0x39B7CC, p.trace)
        positions(p, 4096, 832, 4200, 703)
        # This routine intentionally discards its own JSR return with a word PLA.
        # Stop before the outer RTL and check both that word and restored stack depth.
        p.d = SLOT
        stack = p.s
        for first in (True, False):
            p.p |= X | M
            p.run(0x39B6C4, stop=(0x39BAB4,))
            self.assertEqual((p.pc, p.s, p.a, p.m, p.ix), (0x39BAB4, stack, 0xB6CD, 16, 8))
            self.assertEqual(0x39B84F in p.trace, first)
            self.assertEqual((p.word(SLOT), p.byte(SLOT + 16 + 14), p.byte(0x08D1)), (65, 1, 0))
            self.assertEqual((p.byte(0x1F53) & 1, p.word(0xC1), p.word(0xC9)), (0, 0x1317, 0x7F02))
        p.put(0x31C, 0x7777, 2)
        p.put(0x31E, 0x5555, 2)
        positions(p, 4096, 832, 4200, 704)
        event_pass(p)
        self.assertIn(0x39BABB, p.trace)
        self.assertEqual((p.word(0x31C), p.word(0x31E)), (0x1840, 0x1840))
        self.assertEqual((p.word(SLOT), p.byte(SLOT + 30), p.byte(0x1F53) & 1), (0x0241, 0, 1))
        self.assertEqual((p.word(0xC1), p.byte(0x1F19), p.byte(0x1F5D) & 4), (0x1313, 1, 4))

    def test_earlier_stage_04_band_is_foreground_and_obj_only(self):
        for start in (1023, 1024, 2031, 2032):
            p = enter(self.image, 4, 6, 0)
            positions(p, 896, 1808, start)
            event_pass(p)
            enabled = 1024 <= start < 2032
            self.assertEqual((p.word(0xC1), p.word(0xC9)),
                             (0x1013, 0x4B02) if enabled else (0x13, 0))
            self.assertEqual((p.byte(0x08D1), p.byte(0x1F53) & 1), (0, 0))
            if enabled:
                positions(p, 1024, 1808, 2032)
                event_pass(p)
                self.assertEqual((p.word(SLOT), p.word(0xC1), p.word(0xC9)), (0, 0x13, 0))

    def test_program_22_animates_only_the_edge_and_the_physical_query_is_separate(self):
        p = enter(self.image)
        configure(p)
        positions(p, 2592, 832, 2700, 960)
        event_pass(p)
        publish(p)
        self.assertEqual(line_span(p), (128, 224))
        # At index 127 the source row would already be zero. WH0=WH1=0 still clips x>0.
        for x, y, descriptor, index in (
            (1, 127, 0x2802, 10), (1, 128, 0x2802, 10), (3, 128, 0x2802, 11),
            (21, 128, 0x2804, 9), (1, 135, 0x2C01, 14),
        ):
            self.assertEqual(layer_pixel(self.image, p.word(0xBD), p.word(0xBF), x, y),
                             (descriptor, index))
        self.assertEqual([sum(p.word(0x2BF800 + 2 * n) == d for n in range(1024))
                          for d in (0x2802, 0x2803, 0x2804, 0x2805, 0x2C01)], [8, 8, 8, 8, 992])
        place(p, PALETTE, markers(self.image, 4)[52])
        writes = []
        for t in range(58):
            p.d = 0
            p.run(0x00DB07, limit=2500)
            if 0x04BC80 in p.trace:
                self.assertEqual(p.trace.count(0x04BC80), 3)
                writes.append((t, p.word(PALETTE + 20), p.byte(PALETTE + 19),
                               *(p.word(0x300 + 2 * i) for i in (9, 10, 11))))
            self.assertEqual(p.word(0x31C), 0x1840)
        self.assertEqual(writes, [
            (1, 0x8438, 14, 0x28C2, 0x1840, 0x1840), (15, 0x843B, 14, 0x3482, 0x1840, 0x2882),
            (29, 0x843E, 14, 0x1840, 0x1840, 0x28C2), (43, 0x8441, 14, 0x2882, 0x1840, 0x3482),
            (57, 0x8438, 14, 0x28C2, 0x1840, 0x1840)])
        p.d = 0
        p.p &= ~M
        for stage, camera, line in ((4, 2592, 960), (11, 4095, 2096), (11, 4096, 512)):
            p.put(0x1FAE, stage)
            p.put(0x1E5D, camera, 2)
            for y in range(line - 1, line + 2):
                p.a = y
                p.run(0x02DF16)
                self.assertEqual((p.word(0), bool(p.p & C)), (line, y >= line))
        p.put(0x1FAE, 10)
        p.a = 1790
        p.run(0x02DF16)
        self.assertFalse(p.p & C)

    def test_opaque_world_and_meter_samples_as_the_second_operand(self):
        p = room(self.image)
        for t in range(19):
            scene(p, t)
            if t == 16:
                self.assertEqual((p.word(0x501), p.word(0x503), p.word(0x505), p.byte(0x507)),
                                 (0x6000, 480, 0x9260, 0x2D))
        self.assertEqual((p.byte(0x09E9), p.byte(0x09EF)), (0x62, 7))
        p.put(0x6620, 0)
        p.p &= ~X
        p.run(0x038FE2)
        packed = {a & 65535: v for a, v in p.writes if 0x066220 <= a < 0x066230}
        self.assertEqual((packed[0x6224], packed[0x6226]), (0x22, 0x40))
        layout = sum(packed[0x6227 + i] << (8 * i) for i in range(3))
        self.assertEqual((layout, p.byte(layout + 4)), (0x0DB9FD, 6))
        # One nonzero local point (0,2) in the first tile before horizontal reflection.
        obj = 0x2D9260 + 6 * 32 + 4
        sample = sum((p.byte(obj + j) >> 7 & 1) << k for k, j in enumerate((0, 1, 16, 17)))
        self.assertEqual((sample, p.word(0x420 + 2 * sample)), (9, 0x40C4))

        p.put(0x1F22, 0)
        p.run(0x038FED)
        meter = {a & 65535: v for a, v in p.writes if 0x066000 <= a < 0x066040}
        self.assertEqual(tuple(meter[0x6004 + j] for j in range(4)), (8, 64, 0x80, 0x34))
        self.assertEqual(asm.read(self.image, 0x06F4A5, 6), bytes.fromhex("0a 00 10 00 e8 ff"))
        hud, _ = streams.probe("X3", self.image, 10)
        # Tile $80 starts at word $6800. Test local (1,0) of the first full-meter piece.
        sample = sum((hud.byte(0x7F0000 + j) >> 6 & 1) << k for k, j in enumerate((0, 1, 16, 17)))
        self.assertEqual((sample, p.word(0x440 + 2 * sample)), (15, 0x0C63))
        p.p |= X | M
        p.x = p.y = 0
        publish(p)
        self.assertEqual((line_span(p), p.word(0xC1), p.word(0xC9)), ((0, 224), 0x1317, 0x7F02))
        self.assertEqual(layer_pixel(self.image, p.word(0xBD), p.word(0xBF), 9, 64), (0x2C01, 14))
        water = p.word(0x31C)
        # Both samples come from OBJ palettes below four. Here priority BG3 is main.
        self.assertEqual((water, average(water, p.word(0x432)), average(water, p.word(0x45E))),
                         (0x1840, 0x2C82, 0x1041))


if __name__ == "__main__":
    unittest.main()
