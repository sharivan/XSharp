"""B355. Cold-start and isolated X3 diagonal and falling effect regression."""
from collections import Counter
import os
from pathlib import Path
import unittest

import native_x3_aircraft_trails as trails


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
        self.assertTrue(any(q.mixed for q in lives))
        self.assertFalse(any(q.mixed for q in lives if q.label > 255))
        self.assertEqual(review.DEST.read_text(encoding="utf-8"), review.render(self.image, results))


if __name__ == "__main__":
    unittest.main()
