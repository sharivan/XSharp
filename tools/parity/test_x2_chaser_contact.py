"""B242 and B243, both X2 stage-seven placements, vehicle followed by player."""
import hashlib
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from native_cx4_bridge import SynchronousMath, cpu
from native_cx4_segments import data_rom
import native_x2_ride_chaser_gear as n
from test_x2_bank02_vehicle import dispatch, VEHICLE as V


class SurfaceMath(SynchronousMath):
    """Only the page-two math used by event 55. No timing or DMA simulation."""
    def __init__(self, host, image, firmware):
        super().__init__(image, firmware)
        self.host = host

    def write(self, address, value):
        super().write(address, value)
        # $05:8B6D copies the product back into general purpose registers.
        # Probe normally logs device writes without feeding them back.
        if 0x7F80 <= address < 0x7FB0:
            self.host.put(address, value)

    def execute(self, p, pc):
        if self.page != 2 or pc not in (0x13, 0x25, 5) or len(self.pages) != 2:
            raise ValueError("Unexpected segmented surface command")
        # The last multiplication uses the result of the preceding division.
        reuse = pc == 0x25 and self.calls and self.calls[-1] == 5
        if not set(range(0x7F83 if reuse else 0x7F80, 0x7F86)) <= self.loaded:
            raise ValueError("Missing surface input")
        d = self.core
        d.run(0x200 | pc, limit=5000)
        if d.pending is not None or d.stack or d.bus:
            raise ValueError("Unexpected segmented surface I/O or return")
        for i, value in enumerate(d.gpr):
            p.put(0x7F80 + 3*i, value, 3)
        self.calls.append(pc)
        self.loaded.clear()
        self.pages.clear()


def surface(image, firmware, angle, x, y):
    actor = 0x0D18
    p = cpu("X2", image, actor)
    p.put(actor+5, 2360, 2)
    p.put(actor+8, 5096, 2)
    p.put(actor+51, angle, 2)
    p.put(actor+60, 13)
    for i in range(13):
        p.put(0x7FD400+2*i, 0x1818+32*i, 2)
    p.put(V, 0x0201, 2)
    p.put(V+5, x, 2)
    p.put(V+8, y, 2)
    link = SurfaceMath(p, image, firmware)
    with link.attach(p):
        p.run(0x058AD4, limit=12000)
        p.run(0x0589EC, limit=12000)
    parts = tuple(p.word(0x1818+32*i+offset) for i in range(13) for offset in (5, 8))
    return parts, p.word(V+8), p.byte(V+44), link.calls


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
class ChaserContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.stage = n.Stage(load_game("X2"), None)  # No crest division before the turn.

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_RUN"), "Requires paired --chaser observations")
    def test_checkpoint_one_through_both_crash_roaders_and_segmented_surface(self):
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_RUN"])
        data = (root / "normal/probe.csv").read_bytes()
        self.assertEqual(data, (root / "paused/probe.csv").read_bytes())
        rows = data.splitlines()
        self.assertEqual(rows[0], b"901,945")
        log = {v[0]: v for line in rows[1:] if (v := tuple(map(int, line.split(b","))))}
        self.assertEqual(log[1420][22:24], (200, 14352))
        self.assertEqual([n for n in range(1421, 2021) if log[n][22] == log[n-1][22]],
                         [1976, 1986, 1991, 1995, 2003])
        for n in range(1421, 2021):
            row = log[n]
            self.assertEqual(row[3], 16)
            self.assertEqual(row[6] == 44, 1569 <= n <= 2019)
            if n >= 1487:
                self.assertEqual(row[24] & 127, 10 if n < 1726 else 8 if n < 1911 else 6, n)
        for n, hull, x, y, body in ((1726, 8, 1377, 5512, (1398, 5509)),
                                    (1911, 6, 2013, 5204, (2034, 5191))):
            row = log[n]
            self.assertEqual(row[17:19], (x, y))
            self.assertEqual(row[24:26], (hull | 128, 121))
            self.assertEqual(row[36:39], body + (0x65,))
            self.assertEqual(log[n+1][24:26], (hull, 120))

        # $05:8AB6 changes the vehicle word after the player pass.
        row = log[2018]
        self.assertEqual(row[36:39], (2360, 5096, 0x48))
        self.assertEqual(row[8:10], (2369, 5058))
        self.assertEqual(row[17:19], (2369, 5049))
        self.assertEqual(row[31], 1)
        self.assertEqual(row[45:47], (416, 13))
        self.assertEqual(log[2024][45:47], (422, 13))
        self.assertEqual(log[2019][14:19], (4, 0, 1, 2373, 5051))
        self.assertEqual(log[2020][8:10], (2377, 5032))
        self.assertEqual(log[2082][13], 0)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CHASER_RUN") and os.environ.get("XSHARP_TEST_CX4"),
                         "Requires --chaser and CX4")
    def test_all_thirteen_segment_centers_before_and_after_impact(self):
        firmware = data_rom(os.environ["XSHARP_TEST_CX4"])
        root = Path(os.environ["XSHARP_TEST_X2_CHASER_RUN"])
        rows = (root / "normal/probe.csv").read_bytes().splitlines()[1:]
        for frame, angle in ((1969, 416), (2018, 416), (2024, 422)):
            row = tuple(map(int, rows[frame-1001].split(b",")))
            self.assertEqual((row[0], row[45], row[46]), (frame, angle, 13))
            parts, height, contact, _ = surface(self.stage.image, firmware, angle, 2369, 5058)
            self.assertEqual(row[-26:], parts)
            if frame == 2018:
                self.assertEqual((height, contact), (row[18], row[31]))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CX4"), "Set XSHARP_TEST_CX4")
    def test_secondary_surface_threshold_and_vertical_window(self):
        firmware = data_rom(os.environ["XSHARP_TEST_CX4"])
        for angle, snapped in ((416, 5049), (446, 5061), (448, 5062), (484, 5067)):
            for offset in (-6, -5, 18, 19):
                y = snapped + offset
                _, height, contact, calls = surface(self.stage.image, firmware, angle, 2369, y)
                self.assertEqual(calls, [0x13, 0x25, 0x25, 0x25, 5, 0x25])
                accepted = -5 <= offset < 19
                self.assertEqual(height, snapped if accepted else y)
                self.assertEqual(contact, (1 if angle < 448 else 4) if accepted else 0)

    def test_startup_contact_cues_and_break(self):
        for index in (15, 68):
            p = self.stage.start(index, 0)
            for t in range(24):
                cues = []
                p.trace = n.Watch(lambda pc: cues.append(p.a & 255) if pc == 0x8549 else None)
                dispatch(p, t, 0x200 if t >= 21 else 0, 0x200 if t == 21 else 0)
                self.assertEqual(cues, {2: [0x75, 3], 23: [0x75]}.get(t, []))
                p.trace = []
                if t < 2:
                    continue
                p.d = 0
                p.run(0xCE9F, stop={0xCEAB}, limit=15000)
                p.d = 0
                p.run(0xCF80, limit=4000)
                p.d = 0
                if t in (19, 20):
                    # Without the player dispatch $0A62 is zero and this probe hits X instead.
                    self.assertEqual(p.byte(0xA62), 0x80)
                    self.assertEqual(p.byte(V+48), 34 if t == 19 else 0)
                    for damage in (2, 10, 12):
                        self.check_hit(n.fork(p), t, damage)

    def test_vehicle_hit_smoke_before_and_after_motion_and_full_pool(self):
        p = self.stage.start(15, 0)
        for tick in range(21):
            dispatch(p, tick)
            if tick >= 2:
                p.d = 0
                p.run(0xCE9F, stop={0xCEAB}, limit=15000)
                p.d = 0
                p.run(0xCF80, limit=4000)
                p.d = 0
        p.d = 0x1428
        for offset, value in ((39, 1), (14, 1), (38, 2), (5, p.word(V+5)), (8, p.word(V+8)), (32, 0xB2F8)):
            p.put(p.d+offset, value, 2 if offset in (5, 8, 32) else 1)
        p.run(0x08D752)
        p.d = 0
        denied = n.fork(p)
        slots = range(0x1818, 0x1D18, 32)
        for slot in slots:
            denied.put(slot, 1)
        dispatch(denied, 21)
        self.assertIn(0x02A7C1, denied.trace)
        self.assertNotIn(0x08CB42, denied.trace)
        for tick in range(21, 45):
            origin = p.word(V+5), p.word(V+8)
            vacant = [slot for slot in slots if not p.word(slot)]
            dispatch(p, tick)
            emit = tick == 21 or tick <= 40 and tick % 2 == 0
            self.assertEqual(p.trace.count(0x08CB42), 2 if emit else 0)
            if not emit:
                continue
            rolls = [value & 31 for addr, value in p.writes if p._address(addr) == 0x7E09D6]
            self.assertEqual(len(rolls), 2)
            if tick != 21:
                origin = p.word(V+5), p.word(V+8)
            smoke, = [slot for slot in vacant if p.byte(slot) and p.word(slot+10) == 0x31]
            self.assertEqual((p.word(smoke+5), p.word(smoke+8)),
                             (origin[0]+rolls[0]-16, origin[1]+rolls[1]-16))

    def check_hit(self, p, tick, damage):
        slot = 0x1428
        p.d = slot
        p.put(slot+0x27, 1)
        p.put(slot+0x0E, 1)
        p.put(slot+0x26, damage)
        p.put(slot+5, p.word(V+5), 2)
        p.put(slot+8, p.word(V+8), 2)
        p.put(slot+0x20, 0xB2F8, 2)
        p.run(0x08D752)
        self.assertEqual(p.byte(0x9FF), 16)
        if tick == 19:
            self.assertNotIn(0x08DA72, p.trace)
            self.assertEqual(p.byte(V+39), 10)
            return
        self.assertIn(0x08DA72, p.trace)
        hp = max(0, 10-damage)
        self.assertEqual((p.byte(V+38), p.byte(V+39), p.byte(V+48)), (121, hp | 128, 1))
        p.run(0x08D752)
        self.assertNotIn(0x08DA72, p.trace)
        p.d = 0
        p.put(0x7F8323, 0x7E)
        dispatch(p, 21)
        self.assertEqual(p.byte(V+17), 0x70)
        self.assertEqual((p.byte(V+38), p.byte(V+39)), (120 if hp else 0, hp))
        self.assertEqual((p.byte(V+62), p.byte(V+63)), (0, 0) if hp else (29, 30))
        dispatch(p, 22)
        self.assertEqual(p.byte(V+17), 0x7E)

    def test_aclanda_damage_uses_the_projectile_dispatch_and_moved_box(self):
        slot = 0x1318
        for index in (15, 68):
            initial = self.stage.start(index, 0)
            for t in range(21):
                dispatch(initial, t)
                if t >= 2:
                    initial.d = 0
                    initial.run(0xCE9F, stop={0xCEAB}, limit=15000)
                    initial.d = 0
                    initial.run(0xCF80, limit=4000)
                    initial.d = 0
            self.assertEqual(initial.byte(0xA62), 0x80)
            for kind, first, damage, rx, ry in ((0, 39, 3, 16, 12), (2, 35, 3, 29, 27), (4, 2, 2, 14, 12)):
                with self.subTest(index=index, kind=kind):
                    p = n.fork(initial)
                    p.d = slot
                    p.put(slot, 1)
                    p.put(slot + 10, 0x29)
                    p.put(slot + 11, kind)
                    p.put(slot + 0x38, 0xD18, 2)
                    p.put(0xD18 + 0x27, 8)  # live parent during the charge
                    for visit in range(1, first + 1):
                        # Isolate the receiver by supplying the same overlap
                        # before each projectile visit, without altering its script.
                        for off in (5, 8):
                            p.put(slot + off, p.word(V + off), 2)
                        before = n.fork(p)
                        p.run(0xD1AA, limit=10000)
                        self.assertIn(0x29CA69, p.trace)
                        self.assertEqual(0x08D752 in p.trace, kind == 4 or visit == first)
                        self.assertEqual(0x08DA72 in p.trace, visit == first)
                        self.assertEqual(p.byte(V + 39), (10 - damage) | 128 if visit == first else 10)
                        self.assertEqual(p.byte(0x9FF), 16)
                    # One visit between the draw and retirement bounds,
                    # then two over the hull. The previous draw controls D752.
                    back = n.fork(before)
                    for t in range(3):
                        back.put(slot + 5, back.word(V + 5), 2)
                        back.put(slot + 8, back.word(0x1E60) - 32 if t == 0 else back.word(V + 8), 2)
                        back.run(0xD1AA, limit=10000)
                        self.assertIn(0x08D752, back.trace)
                        self.assertEqual(0x08DA72 in back.trace, t == 2)
                        self.assertEqual(back.byte(V + 39), (10 - damage) | 128 if t == 2 else 10)
                    for off, radius in ((5, rx), (8, ry)):
                        delta = p.word(slot + off) - p.word(V + off)
                        for sign in (-1, 1):
                            for outside in (0, 1):
                                edge = n.fork(before)
                                edge.put(slot + off, edge.word(V + off) + sign * (radius + outside) - delta, 2)
                                edge.run(0xD1AA, limit=10000)
                                self.assertEqual(0x08DA72 in edge.trace, not outside)

    def test_motor_starts_on_the_next_ground_clock_after_startup(self):
        for index in (15, 68):
            for held, motor in ((0, 0x76), (0x80, 0x77)):
                p = self.stage.start(index, 0)
                cues = []
                p.trace = n.Watch(lambda pc: cues.append((tick, pc, p.a & 255))
                                  if pc in (0x851E, 0x8549) else None)
                for tick in range(33):
                    dispatch(p, tick, held if tick >= 21 else 0)
                self.assertEqual(cues, [(2, 0x8549, 0x75), (2, 0x8549, 3), (32, 0x851E, motor)])

    def test_hull_and_flash_pairs(self):
        def rgb(offset):
            color = int.from_bytes(self.stage.image[offset:offset+2], "little")
            return bytes(((color >> shift) & 31) * 8 for shift in (0, 5, 10))

        pairs = sorted(rgb(0x2B500+i) + rgb(0x2B240+i) for i in range(2, 32, 2))
        self.assertEqual(hashlib.sha256(b"".join(pairs)).hexdigest().upper(),
                         "DBE1BA977E47DD42623327F494264E6A9C28BC8A702FDE0871D66C6568D98CA1")

    def test_warning_countdown(self):
        p = Probe(self.stage.image, db=6, d=V)
        p.put(V+1, 2)
        p.put(V+62, 30)
        p.put(V+63, 30)
        pulses = []
        for tick in range(1, 495):
            p.put(V+17, 0x7E)  # Phase two restores the hull attributes at $02:A07D.
            p.run(0x02A810)
            if 0x02A81A in p.trace:
                pulses.append(tick)
            self.assertEqual(p.byte(V+17), 0x70 if 0x02A81A in p.trace else 0x7E)
            self.assertEqual(p.byte(V+1), 2 if tick < 494 else 4)
            if tick == 30:
                self.assertEqual((p.byte(V+62), p.byte(V+63)), (30, 29))
        self.assertEqual([30, 60, 89, 117, 144, 170, 195, 219, 242, 264, 285, 305, 324,
                          342, 359, 375, 390, 404, 417, 429, 440, 450, 459, 467, 474,
                          480, 485, 489, 492, 494], pulses)


if __name__ == "__main__":
    unittest.main()
