"""B355. Cold-start and isolated X3 diagonal and falling effect regression."""
from collections import Counter
import os
from pathlib import Path
import unittest

import native_x3_aircraft_trails as trails


class DisplayOrder(unittest.TestCase):
    def encounter(self, slots, foreground=False, background=False, scroll=(0, 0), override=None):
        # One opaque sample in each of the first two OBJs. The other
        # tiles are transparent but still count towards the fetch budget.
        vram, colors, oam = bytearray(65536), bytearray(512), bytearray(544)
        oam[1:512:4] = bytes([240])*128
        colors[2:4] = b"\x1f\0"
        colors[2*161:2*162] = b"\xe0\x03"
        colors[2*162:2*163] = b"\0\x7c"
        vram[0xC000] = 128
        vram[0xC021] = 128
        for j, (x, tile, size) in enumerate(slots):
            oam[j*4:4*j+4] = bytes([x, 0, tile, 0x24])
            if size == 16:
                oam[512+j//4] |= 2 << ((j%4)*2)
        for plane, enabled in enumerate((foreground, background)):
            if enabled:
                address = 0xA000 + plane*4096 + 2048*(scroll[plane]//256) + 2*(scroll[plane] % 256//8)
                vram[address:address+2] = bytes([1, 32])
                vram[0x2022] = 128
        owners = {i: trails.Life(0x0317, 1, 0x1818+i*32, 0, 0) for i in range(len(slots))}

        def sample(x, y):
            self.assertEqual((0, 0), (x, y))
            return override if override is not None else 31 if foreground or background else 0x7c00

        trails.check_display(2, owners, vram, oam, colors, (scroll[0], 0, scroll[1], 0), None, sample)
        return list(owners.values())

    def test_high_background_hides_first_opaque_object(self):
        for kwargs in (dict(foreground=True), dict(background=True), dict(foreground=True, scroll=(264, 0))):
            with self.subTest(**kwargs):
                seen = self.encounter([(0, 0, 8), (0, 1, 8)], **kwargs)
                self.assertEqual([1, 0], [s.covered for s in seen])
                self.assertEqual([0, 1], [s.masked for s in seen])
                self.assertEqual([0, 0], [s.pixels for s in seen])

    def test_fetch_drops_earliest_tile_before_resolving_opaque_overlap(self):
        slots = [(0, 0, 8), (0, 1, 8)]+[(32, 4, 16)]*16
        before = self.encounter(slots, override=0x03e0)
        self.assertEqual([1, 0], [s.pixels for s in before[:2]])
        seen = self.encounter(slots+[(48, 4, 8)])
        self.assertEqual([0, 1], [s.pixels for s in seen[:2]])
        self.assertEqual(1, sum(s.exposed for s in seen))
        self.assertEqual(1, seen[0].cut)

    def test_dropped_opaque_tile_leaves_the_background_visible(self):
        # The 34 transparent tiles occupy the whole fetch budget.
        slots = [(0, 0, 8)]+[(32, 4, 16)]*17
        with self.assertRaisesRegex(ValueError, "backdrop"):
            self.encounter(slots, override=0x03e0)
        self.assertEqual(1, self.encounter(slots, override=0)[0].cut)

    def test_foreground_color_is_checked_even_when_it_covers_the_object(self):
        with self.assertRaisesRegex(ValueError, "BG1H"):
            self.encounter([(0, 0, 8)], foreground=True, override=0x03e0)


def paused_output():
    root = Path(os.getenv("XSHARP_TEST_X3_AIRCRAFT", ""))
    return Path(os.getenv("XSHARP_TEST_X3_AIRCRAFT_PAUSED") or root/"paused")


class TrailObserver(unittest.TestCase):
    def test_only_original_input_and_read_only_data(self):
        import tempfile
        with tempfile.TemporaryDirectory() as directory:
            code = trails.capture.script(Path(directory))
            for token in ("memory.write", "savestate", "movie.load(", "@", "A=n>="):
                self.assertNotIn(token, code)
            for token in ("Start=n==636 or n==720", "for n=1,2418 do", "cfg.FrameSkip==0",
                          "0x2111,0x2112", "0x7fd20", "0x4d6fb", "0x7c42e", "0x2f414"):
                self.assertIn(token, code)
            self.assertEqual(1, code.count("emu.frameadvance()"))

    def test_pause_keeps_all_commands_and_observers(self):
        import tempfile
        with tempfile.TemporaryDirectory() as directory:
            folder = Path(directory)
            normal = trails.capture.script(folder)
            paused = trails.capture.script(folder, paused=True)
            self.assertIn("emu.frameadvance()\n  client.pause()\n  assert(emu.framecount()==n and client.ispaused())", paused)
            def unchanged(source):
                return [s for s in source.splitlines() if s.strip() not in ("client.pause()", "client.unpause()")
                        and "assert(emu.framecount()==n and" not in s]
            self.assertEqual(unchanged(normal), unchanged(paused))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_AIRCRAFT") and
                         (paused_output() / "trails.csv").is_file(),
                         "Requires the paired trail observer")
    def test_every_display_has_the_same_paused_capture(self):
        root = Path(os.environ["XSHARP_TEST_X3_AIRCRAFT"])
        self.assertEqual(2419, trails.capture.compare_paused(root / "trails", paused_output()))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class Effects(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = trails.asm.load_game("X3")

    def fixture(self, key, divider, seed=0x80C3, busy=(), x=128, y=100):
        mem = bytearray(8192)
        d = 0xD18 if key else 0x9D8
        mem[d+56] = (key >> 8)*8
        mem[0x09E9] = 0x62
        r = dict(site=trails.BURST if key else trails.DIAGONAL, d=d, wx=x, wy=y, rng=seed,
                 logic=divider, divider=divider, camx=0, camy=0, p=52, a=0, x=0, y=0,
                 caller=0x07C42E if key == 0x0317 else 0x07BC2C)
        p = trails.spawn(self.image, r, busy, mem)
        p.put(0x7F82CB, 240)
        p.put(0x7F83CB, 43)
        return p, mem

    def test_vertical_rejection_and_reservation_are_different(self):
        from native_obj_order import Submission
        from native_x3_object_order import Command
        from dataclasses import replace

        def trail(owner, y):
            return Submission(owner, 4, 75, y, 0x2B, 0xA8, 0x84, 240)

        # Off-screen Y is rejected before counting slots. Both remaining
        # effects are in bounds, but only the first fits after reservation.
        actors = (trail(0x1818, 235), trail(0x1838, 120), trail(0x1898, 130))
        c = Command(7, 0, (0, 0), 127, actors, (16,)*3, 7, 7)
        owners = {a.owner for a in actors}
        self.assertEqual([(8, 127, 2, 1, 0x1898, 71, 126)],
                         trails.omitted_parts(8, self.image, c, c.project(self.image), owners))
        d = replace(c, reserve=126)
        self.assertEqual([], trails.omitted_parts(8, self.image, d, d.project(self.image), owners))

    def test_two_independent_gates(self):
        for clock in range(16):
            a, _ = self.fixture(0, clock)
            b, _ = self.fixture(0x0314, clock)
            self.assertEqual((a.byte(0x1818), b.byte(0x1818)), (clock % 8 == 0, clock % 4 == 0))
            self.assertEqual((a.trace.count(0x04BE35), b.trace.count(0x04BE35)),
                             (2*(clock % 8 == 0), 2*(clock % 4 == 0)+(clock == 0)))
            self.assertEqual(b.trace.count(0x018000), clock == 0)

    def test_plane_and_carrier_biases_at_matching_origins(self):
        for key, ordinary, command in ((0x0114, (118, 96), (124, 116)), (0x0214, (118, 96), (124, 116)),
                                       (0x0314, (102, 80), (108, 100)), (0x0317, (134, 111), (140, 115))):
            for clock, expected in ((4, ordinary), (0, command)):
                p, _ = self.fixture(key, clock)
                self.assertEqual((p.word(0x181D), p.word(0x1820)), expected)
                self.assertEqual((p.word(0x1822), p.byte(0x182E)), (0x0502, 8))

    def test_full_pool_consumption_differs(self):
        for key, clock, draws in ((0, 0, 1), (0x0114, 0, 3), (0x0317, 4, 2)):
            p, _ = self.fixture(key, clock, busy=trails.SLOTS)
            self.assertEqual(p.trace.count(0x04BE35), draws)
            self.assertNotIn(0x02D8C1, p.trace)
            self.assertTrue(all(p.byte(s) == 1 and not p.word(s+10) for s in trails.SLOTS))

    def test_secondary_consumes_22_submissions_before_release(self):
        p, low = self.fixture(0x0317, 4)
        poses = []
        for _ in range(22):
            self.assertEqual(trails.visit(p, 0x1818, low), 0)
            poses.append(p.byte(0x182F) & 127)
            self.assertEqual((p.word(0x181D), p.word(0x1820), p.byte(0x1829)), (134, 111, 36))
        self.assertEqual(poses, [5]+[6]*2+[5]*3+[7]*3+[8]*3+[9]*3+[10]*3+[11]*2+[13]*2)
        self.assertIsNone(trails.visit(p, 0x1818, low))
        self.assertEqual(p.byte(0x1818), 0)

    def test_cull_on_loss_of_visibility(self):
        for y, inside in ((244, True), (245, False), (-43, True), (-44, False)):
            p, low = self.fixture(0x0317, 4, y=y)
            self.assertEqual(trails.visit(p, 0x1818, low), 0 if inside else None)
            self.assertEqual(p.byte(0x1818), 1)
            trails.visit(p, 0x1818, low)
            self.assertEqual(p.byte(0x1818), int(inside))

    def test_two_falling_producers_share_a_frame(self):
        # Earlier occupied records leave two holes at $1838 and $18F8.
        busy = [s for s in trails.SLOTS if s < 0x18F8 and s != 0x1838]
        first, _ = self.fixture(0x0314, 184, seed=0x9522, busy=busy, x=1403, y=559)
        self.assertEqual((first.word(0x183D), first.word(0x1840), first.word(0x09D6)),
                         (1405, 560, 0x3F20))
        second, _ = self.fixture(0x0114, 184, seed=first.word(0x09D6), busy=busy+[0x1838], x=1675, y=432)
        self.assertEqual((second.word(0x18FD), second.word(0x1900), second.word(0x09D6)),
                         (1689, 439, 0x3916))

    def test_diagonal_can_stay_alive_while_outside_the_queue(self):
        p, low = self.fixture(0, 0)
        s = 0x1818
        self.assertEqual((p.word(s+10), p.word(s+5), p.word(s+8)), (0x2710, 75, 65520))
        self.assertIsNone(trails.visit(p, s, low))
        self.assertEqual((p.word(s+10), p.word(s+5), p.word(s+8)), (0x10, 75, 65520))
        self.assertEqual(trails.visit(p, s, low), 8)
        self.assertEqual((p.word(s+5), p.word(s+8)), (81, 65526))
        low[0x1E5D] = 126
        self.assertIsNone(trails.visit(p, s, low))
        self.assertEqual((p.byte(s), p.word(s+5)), (1, 87))
        low[0x1E5D] = 152
        self.assertIsNone(trails.visit(p, s, low))
        self.assertEqual((p.byte(s), p.word(s+5)), (0, 87))

    def test_published_geometry(self):
        import x3_aircraft_trails_review as review
        self.assertTrue(review.DEST.read_text(encoding="utf-8").startswith(review.static(self.image)))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_AIRCRAFT") and
                         (Path(os.getenv("XSHARP_TEST_X3_AIRCRAFT", ""))/"trails/trails.csv").is_file(),
                         "Requires the two private X3 neutral cold starts")
    def test_every_allocation_lifetime_queue_and_display(self):
        import x3_aircraft_trails_review as review
        base = Path(os.environ["XSHARP_TEST_X3_AIRCRAFT"])
        results = trails.collect(base, self.image)
        lives, counts, times, proof = results
        self.assertEqual(proof["frames"], 2419)
        # Reservation of the first sixteen slots exhausts the 128 OBJ list.
        # The last part belongs to the diagonal on both occasions.
        self.assertEqual(proof["omitted"], [
            (2215, 16, 113, 112, 0x1898, 71, 116),
            (2223, 16, 117, 116, 0x1898, 135, 173),
        ])
        self.assertEqual(trails.flight.spans(times[0]), ((1220, 1220), (1281, 1745), (1806, 2209)))
        self.assertEqual([len(times[key]) for key in review.SOURCES], [77, 45, 65, 147])
        self.assertEqual([counts[key, "command"] for key in review.SOURCES], [5, 3, 4, 10])
        self.assertEqual(counts[0x0317, "reuse"], 1)
        self.assertEqual([sum(q.label == key for q in lives) for key in review.DIGITS+review.SOURCES],
                         [15, 27, 30, 14, 22, 19, 11, 16, 37])
        self.assertEqual(sum(1+q.last-q.start for q in lives), 4591)
        self.assertEqual([(q.owner, q.x, q.y, q.submissions) for q in lives if q.start == 1658],
                         [(0x1838, 1405, 560, 0), (0x18F8, 1689, 439, 22)])
        self.assertEqual(Counter(q.first-q.start for q in lives if q.first and q.label < 256),
                         {2: 65, 3: 8, 4: 1, 5: 4, 6: 2})
        self.assertEqual(Counter(q.submissions for q in lives if q.label > 255),
                         {22: 75, 0: 4, 10: 1, 4: 1, 14: 1, 3: 1})
        self.assertEqual([sum(q.submissions for q in lives if q.label in keys)
                          for keys in (review.DIGITS, review.SOURCES)], [2219, 1681])
        fields = ("pieces", "exposed", "pixels", "mixed", "covered", "masked", "cut")
        self.assertEqual([tuple(sum(getattr(q, k) for q in lives if q.label in keys) for k in fields)
                          for keys in (review.DIGITS, review.SOURCES)],
                         [(3644, 1734, 57209, 6793, 44, 4116, 0), (6411, 1531, 623848, 0, 0, 67783, 0)])
        self.assertEqual(proof["fetch"], [
            (2360, 133, 150, 22, "OBJ2", 23), (2360, 134, 150, 22, "OBJ2", 23),
            (2360, 135, 150, 22, "BG2L", None),
            (2360, 137, 150, 22, "OBJ2", 62), (2360, 138, 150, 22, "OBJ2", 62),
            (2360, 139, 150, 22, "OBJ2", 62), (2360, 143, 151, 17, "OBJ2", 63),
            (2360, 143, 152, 17, "OBJ2", 63),
        ])
        self.assertEqual(review.DEST.read_text(encoding="utf-8"), review.render(self.image, results))


if __name__ == "__main__":
    unittest.main()
