"""X2 USA Crystal Snail attacks and dive tracking probes."""

from contextlib import contextmanager
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import C, V, Z, Probe
from test_x2_bank07_snail_contact import BODY, commands, ready
from test_x2_bank07_snail_entry import body_turn


@contextmanager
def multiply(p):
    """Answer the two specific 8 × 8 product reads. No device timing model."""
    original = p.byte
    products = []

    def read_byte(addr):
        if addr == 0x064216:
            if p.trace[-1] not in (0xCCA3, 0xCCB8) or len(p.writes) < 2:
                raise AssertionError("Unexpected product request")
            (ma, a), (mb, b) = p.writes[-2:]
            if (ma, mb) != (0x064202, 0x064203):
                raise AssertionError("Expected multiplier port pair")
            products.append((a, b))
            p.put(0x4216, a * b, 2)
        return original(addr)

    p.byte = read_byte
    try:
        yield products
    finally:
        del p.byte


def component(index):
    quarter = (0, 99, 195, 284, 361, 425, 472, 501, 512)
    i = index & 15
    return (-1 if index & 16 else 1) * quarter[min(i, 16 - i)]


def _aim(p, heading, dx, up, *, left=False, offset=1, rush=0):
    # Heading is the unmirrored direction in the upper five angular bits.
    p.put(BODY + 57, 0 if left else 64)
    p.put(BODY + 59, (heading * 16 - 24) & 511, 2)
    p.put(BODY + 62, 0x1818, 2)
    p.put(BODY + 53, offset)
    p.put(BODY + 3, 6)
    p.put(BODY + 5, 5500, 2)
    p.put(BODY + 8, 620, 2)
    p.put(0x09DD, 5500 + dx, 2)
    p.put(0x09E0, 620 - up, 2)
    p.put(0x1F55, rush)
    with multiply(p) as products:
        p.run(0x07B90B, stop={0x07BDC6}, limit=1800)
    return products


def _motion(p):
    return (p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 59), p.byte(BODY + 61))


def dive_samples(image, *, vertical=True):
    """One normal stage-six boss slot with controlled player positions.

    Set the rush latch for the idle reaction and clear it before the first
    rise visit. Hold a directly vertical target for 192 aim visits and move
    the player 30 px left. The alternate case holds the original target and
    uses a longer rise. Player physics and the trail effects do not advance.
    """
    p = ready(image)
    p.put(0x09DD, 5400, 2)
    p.put(0x09E0, 687, 2)
    p.put(0x09D6, 1 if vertical else 31, 2)
    p.put(0x1F55, 8)
    rows = []
    for t in range(443 if vertical else 293):
        if t == 2:
            p.put(0x1F55, 0)
        if vertical and t == 131:
            p.put(0x09DD, 5584, 2)
            p.put(0x09E0, 565, 2)
        if vertical and t == 323:
            p.put(0x09DD, 5554, 2)
        with multiply(p) as products:
            body_turn(p, t)
        rows.append(dict(t=t, action=p.byte(BODY + 2), phase=p.byte(BODY + 3),
                         timer=p.byte(BODY + 51), rate=p.word(BODY + 62),
                         heading=p.byte(BODY + 52), offset=p.byte(BODY + 53),
                         motion=_motion(p), vx=p.word(BODY + 26), up=p.word(BODY + 28),
                         terrain=p.byte(BODY + 43), flight=p.byte(BODY + 47),
                         trace_aim=0x07B90B in p.trace, terrain_call=0x08CD5E in p.trace,
                         cues=commands(p), copies=p.copies, products=products,
                         draws=p.trace.count(0x08CB42)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07SnailDive(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_distance_trials_keep_original_d_and_flags_and_stop_before_equal_squares(self):
        for dx, dy, major, minor, shifts, result in (
                (0, 0, 0, 0, 0, 0), (1, -1, 1, 1, 0, 1), (-3, 4, 4, 3, 0, 4),
                (4, -3, 4, 3, 0, 4), (3, 3, 3, 3, 0, 4), (80, 0, 80, 0, 0, 80),
                (-184, 137, 184, 137, 0, 229), (196, -134, 196, 134, 0, 237),
                # Directed beyond-room inputs exercise the two different wraps.
                (200, 160, 200, 160, 0, 200), (255, 0, 255, 0, 0, 361),
                (256, 3, 128, 1, 1, 256), (480, -128, 240, 64, 1, 496),
                (1019, 3, 254, 0, 2, 1016)):
            with self.subTest(dx=dx, dy=dy):
                p = self.probe(BODY, m=16, p=C | Z | V)
                status = p.p
                for at, coordinate in enumerate((5500, 620, 5500 + dx, 620 + dy)):
                    p.put(2 * at, coordinate, 2)
                with multiply(p) as products:
                    p.run(0xCC51, limit=1600)
                self.assertEqual((status, BODY, 6, 0x1FF), (p.p, p.d, p.db, p.s))
                self.assertEqual([(major, major), (minor, minor)], products)
                self.assertEqual((result, minor, major * major, (major * major + minor * minor) & 65535, shifts),
                                 tuple(p.word(a) for a in range(0, 10, 2)))

    def test_all_doubled_vector_pairs_and_the_offset_bypass(self):
        for i in range(32):
            with self.subTest(index=i):
                p = self.probe(BODY)
                dx, up = component(i) // 4, component(i + 8) // 4
                products = _aim(p, i, dx, up)
                self.assertEqual([(v, v) for v in sorted([abs(dx), abs(up)], reverse=True)], products)
                self.assertEqual((8, i), (p.byte(BODY + 3), p.byte(BODY + 52)))
                self.assertEqual((component(i) * 2 & 65535, component(i + 8) * 2 & 65535),
                                 (p.word(BODY + 26), p.word(BODY + 28)))
                self.assertIn(p.word(0), (127, 128))
                self.assertEqual(p.word(0) >> 2, p.byte(BODY + 51))
        for heading, dx, up, offset, rush, launch in (
                (8, 80, 0, 0, 0, False), (8, 80, 0, 0, 8, True),
                (11, 80, 0, 0, 0, True), (11, 80, 0, 1, 0, False),
                (2, -25, 125, 0, 0, True), (31, -25, 125, 3, 0, True)):
            p = self.probe(BODY)
            products = _aim(p, heading, dx, up, offset=offset, rush=rush)
            self.assertEqual((launch, 8 if launch else 6), (bool(products), p.byte(BODY + 3)))
        p = self.probe(BODY)
        self.assertFalse(_aim(p, 0, 0, 48, left=True))
        self.assertEqual((32, 0), (p.byte(BODY + 52), p.byte(0)))
        self.assertTrue(_aim(p, 0, 0, 48))
        self.assertEqual((0, 12), (p.byte(BODY + 52), p.byte(BODY + 51)))

    def test_vertical_target_outlasts_one_full_left_facing_angular_cycle(self):
        r = dive_samples(self.image)
        self.assertEqual([31, 130, 370], [row["t"] for row in r if row["draws"]])
        self.assertEqual([48, 49, 54, 70, 130, 356, 370, 371, 372, 393, 394, 429, 442],
                         [t for t in range(48, 443)
                          if (r[t]["action"], r[t]["phase"]) != (r[t-1]["action"], r[t-1]["phase"])])
        self.assertEqual((8, 10, 1, 0), tuple(r[49][k] for k in ("action", "phase", "flight", "timer")))
        self.assertEqual((60, 0x2020), (r[70]["timer"], r[70]["rate"]))
        self.assertEqual((0x1818, 1, (5584, 613, 284, 0)),
                         (r[130]["rate"], r[130]["offset"], r[130]["motion"]))
        self.assertTrue(all(q["trace_aim"] and q["phase"] == 6 and q["flight"] and q["terrain_call"]
                            for q in r[131:323]))
        self.assertEqual(set(range(1, 33)), {q["heading"] for q in r[131:323]})
        self.assertEqual(r[130]["motion"], r[322]["motion"])
        self.assertEqual([[3], [4], [5]] * 64, [q["copies"] for q in r[131:323]])
        self.assertEqual([356], [q["t"] for q in r if q["products"]])
        self.assertEqual(([(48, 48), (30, 30)], 30, 14, 65536 - 390, 944),
                         tuple(r[356][k] for k in ("products", "heading", "timer", "vx", "up")))
        self.assertEqual((10, 0, 0, 1, (5562, 561, 20, 1)),
                         tuple(r[370][k] for k in ("action", "phase", "timer", "flight", "motion")))
        self.assertEqual((4, 0, [9]), (r[428]["terrain"], r[428]["flight"], r[429]["cues"]))
        self.assertEqual(0, r[442]["action"])

    def test_a_side_contact_leaves_the_previous_timer_and_still_integrates(self):
        r = dive_samples(self.image, vertical=False)
        self.assertEqual([31, 160, 230], [q["t"] for q in r if q["draws"]])
        self.assertEqual((8, 550), (r[64]["terrain"], r[64]["motion"][1]))
        self.assertEqual(([(184, 184), (137, 137)], 57, 21, 65536 - 850, 65536 - 568),
                         tuple(r[176][k] for k in ("products", "timer", "heading", "vx", "up")))
        self.assertEqual((2, 4, (5410, 667, 164, 1)), tuple(r[229][k] for k in ("terrain", "timer", "motion")))
        self.assertEqual((10, 4, (5410, 670, 164, 1)), tuple(r[230][k] for k in ("action", "timer", "motion")))
        self.assertEqual((2, 32, 0), tuple(r[231][k] for k in ("phase", "rate", "up")))
        self.assertEqual((4, 4), (r[246]["phase"], r[246]["motion"][2]))
        self.assertEqual([9], r[279]["cues"])
        self.assertEqual((0, 681), (r[292]["action"], r[292]["motion"][1]))

    def test_health_masks_and_second_attempt_do_not_skip_the_last_movement(self):
        for health in (1, 7, 8, 15, 16, 23, 24, 31, 32):
            for seed in (0, 1, 2, 4, 8, 16):
                p = self.probe(BODY)
                for off, value in ((2, 8), (3, 8), (39, health), (51, 1), (62, 24), (63, 24)):
                    p.put(BODY + off, value)
                p.put(BODY + 5, 5500, 2)
                p.put(BODY + 26, 1024, 2)
                p.put(0x09D6, seed, 2)
                p.put(0x09CC, 1)
                p.run(0x07B990)
                retry = (seed & (15 >> (health >> 3))) != 0
                self.assertEqual((1, 1, 24, 5504, 0x0208 if retry else 10), (
                    p.trace.count(0x08CB42), p.byte(BODY + 11), p.word(BODY + 62),
                    p.word(BODY + 5), p.word(BODY + 2)))
        for timer, flags, advance in ((0, 0, 255), (2, 0, 1), (1, 0, 0), (2, 1, 2), (2, 8, 2)):
            p = self.probe(BODY)
            p.put(BODY + 2, 0x0808, 2)
            p.put(BODY + 11, 1)
            p.put(BODY + 26, 1024, 2)
            p.put(BODY + 43, flags)
            p.put(BODY + 51, timer)
            p.put(BODY + 62, 0x1818, 2)
            p.put(0x09CC, 1)
            p.run(0x07B990)
            self.assertNotIn(0x08CB42, p.trace)
            self.assertEqual((4, advance, 0x1818), (p.word(BODY + 5), p.byte(BODY + 51), p.word(BODY + 62)))
            self.assertEqual(10 if flags or not advance else 0x0808, p.word(BODY + 2))

    def test_open_alignment_window_and_floor_choose_the_initial_program(self):
        for angle in (0, 31, 32, 479, 480, 511):
            for floor in (0, 4):
                p = self.probe(BODY)
                p.put(BODY + 2, 0x020A, 2)
                p.put(BODY + 43, floor)
                p.put(BODY + 58, 64)
                p.put(BODY + 59, angle, 2)
                p.put(BODY + 62, 32, 2)
                entries = []
                p.run(0x07B9D7, stop={0x07BDC6}, hooks={0x08C690: lambda q: entries.append(q.a & 255)})
                aligned = angle < 32 or angle >= 480
                self.assertEqual(aligned, 0x07BA03 in p.trace)
                self.assertEqual((4, 0) if aligned else (2, 64), (p.byte(BODY + 3), p.byte(BODY + 58)))
                self.assertEqual(([8] if floor else [8, 9]) if aligned else [], entries)


if __name__ == "__main__":
    unittest.main()
