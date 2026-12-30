"""X2 USA. Follow the opening player's effects through the Cannon Driver capture.

Use the existing stage loader and CPU probes. Resource completion, brightness,
task waits, queues and the player's protection follow explicit fixtures.
No timing relative to interrupts or rendered output is inferred.
"""

from collections import Counter
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from audit_research_symbols import ROOT
import native_layouts as layouts
import native_object_programs as programs
from native_probe import Probe
from test_x2_bank01_pickups import foreground
from test_x2_crab_rematch import drain, play, run, world


PLAYER = 0x09D8
BODY = 0x0D18
SMALL = 0x1818
BIKE = 0x1838
FOLLOWS = (0x1918, 0x1938)
LANDING = 0x1C38
CAPTURES = ROOT / "docs/enemies/native/captures"


def captured(name):
    with (CAPTURES / f"cannon-driver-intro-{name}.csv").open(encoding="utf-8", newline="") as f:
        rows = csv.reader(f)
        next(rows)
        return [tuple(map(int, row)) for row in rows]


def opening(image):
    """Supply the foreground and stage-zero entry, then run through Ready.

    As in the rematch probe, split the loader at its tail wait. Complete the
    presentation queues on every Ready visit too. Otherwise the outstanding
    $A6 word can carry requests into the event directory at $7E:F800.
    """
    p = foreground(image, 0)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[0]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    p.put(0xD0, 2)
    p.keys, p.requests = [], []
    run(p, 0x972A, limit=50000)
    run(p, stop={0x97E3})
    run(p, 0x9D67, stop={0x815F}, limit=80000)
    run(p, 0x97E6)
    for _ in range(180):
        drain(p)
        run(p, stop={0x8465})
        p.put(0xB4, 15)
        if p.byte(0xD2) == 4:
            return p
    raise AssertionError("Stage zero did not reach the first gameplay visit")


def position(p, d):
    return tuple(p.byte(d + k) + 256 * p.word(d + k + 1) for k in (4, 7))


def actor_row(p, frame, d):
    # The capture stores the velocity words unsigned, including negative upward speeds.
    return (frame, d, p.byte(d + 1), p.byte(d + 2), p.byte(d + 61), *position(p, d),
            p.word(d + 26), p.word(d + 28), p.byte(d + 30), p.byte(d + 39), p.byte(d + 31),
            p.byte(d + 59), p.byte(d + 60), p.word(d + 20), p.byte(d + 19), p.byte(d + 23),
            p.byte(d + 15), p.byte(d + 17), p.byte(0x09CC), p.byte(0x1F53))


def controller(visit):
    # MMX2_CannonDriver_IntroCapture.lua waits for player initialization
    # (visit 1) and advances 200 more times before observation number 1.
    sample = visit - 201
    return 0x4000 if sample >= 700 and sample % 70 < 45 else 0


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2IntroEffects(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_opening_trail_links_and_release_through_last_captured_body(self):
        p = opening(self.image)
        self.assertEqual((660, 384, 652, 512), world(p))
        self.assertEqual((0, 0, 0), (p.byte(0x1FAD), p.byte(0x1FB4), p.byte(0x09CC)))
        # Anchor this CPU visit counter only once, at the first two writes.
        # The reference frame is never supplied to the native state.
        source = captured("scene-publisher")
        base = source[0][0] - 2
        self.assertEqual((1175, 3), (base, len(source)))
        actors = captured("actors")
        contexts = captured("contexts")
        self.assertEqual((617, 440), (len(actors), len(contexts)))
        publications, samples, inputs, transitions, births, clears, rows = [], [], [], [], [], [], []
        fractions = Counter()
        advances = 0
        native_write = p._write

        def observe(address, value, bits):
            pc = p.trace[-1]
            if pc in (0x2AF5E3, 0x2AF6B8):
                d = p.d
                self.assertEqual((0x1F53, 8), (address & 65535, bits))
                publications.append((frame, pc, d, p.byte(d + 10), p.byte(d + 11),
                                     p.byte(d + 1), p.byte(d + 2), p.byte(d + 3),
                                     p.byte(0x1F53), value & 255, *position(p, d),
                                     p.word(d + 26), p.word(d + 28), *world(p)))
            if pc == 0x08AA5D:
                births.append(visit)
                fractions[p.byte(p.x + 4), p.byte(p.x + 7)] += 1
            native_write(address, value, bits)

        for visit in range(1, 1165):
            frame = base + visit
            before = p.byte(0x1F53)
            previous = p.word(PLAYER + 2)
            if visit > 201:
                p.put(0x0A43, 60)  # Same protection as the original capture.
            if visit <= 572:
                p._write = observe
            try:
                play(p, controller(visit))
            finally:
                p._write = native_write
            if previous != p.word(PLAYER + 2) and visit <= 692:
                transitions.append((visit, p.byte(PLAYER + 2), p.byte(PLAYER + 3)))
            advances += p.trace.count(0x03EB8C)
            clears.extend([visit] * p.trace.count(0x03EB88))
            if 0x01EABF in p.trace:
                rows.append((visit, p.byte(LANDING + 12), p.byte(LANDING + 14),
                             p.byte(LANDING + 15), p.word(LANDING), 0x01EB05 in p.trace))
            if 0x038D9C in p.trace:
                inputs.append((frame, BODY, p.byte(0x09CC), before))
            for d in range(BODY, 0x10D9, 64):
                if p.byte(d) and p.word(d + 10) == 12:
                    self.assertLess(len(samples), len(actors))
                    row = actor_row(p, frame, d)
                    self.assertEqual(actors[len(samples)], row)
                    samples.append(row)
            if visit in (4, 9, 10, 12):
                expected = {4: (648, 0, 257), 9: (675, 128, 257),
                            10: (675, 128, 0), 12: (696, 128, 257)}
                self.assertEqual(expected[visit], (p.word(0x18BD), p.byte(0x18BC), p.word(0x18B8)))
            if visit == 456:
                self.assertEqual((3392, 4, 6), (p.word(PLAYER + 5), p.byte(PLAYER + 3), p.byte(BIKE + 2)))
                self.assertEqual((2, 0), (p.trace.count(0x2AF661), p.trace.count(0x03EB58)))
                for d in FOLLOWS:
                    self.assertEqual((257, 8, 16, BIKE, 0), (p.word(d), p.byte(d + 2), p.word(d + 10),
                                                              p.word(d + 12), p.byte(d + 14)))
            if visit == 496:
                # Supply only the two resource bytes from the requested task.
                self.assertEqual((1, 0x0B, 7), (p.byte(0x1F18), *read(self.image, 0x06A363, 2)))
                task, _ = programs.probe_set("X2", self.image, programs.catalogue("X2", self.image), 0, 1)
                self.assertEqual((0, 0x29), (task.byte(0x7F8207), task.byte(0x7F8307)))
                for address in (0x7F8207, 0x7F8307):
                    p.put(address, task.byte(address))
            if 528 <= visit <= 556:
                self.assertEqual((3748 + 12 * (visit - 528), 658), (p.word(BIKE + 5), p.word(BIKE + 8)))
            if visit == 556:
                sequence = (0x038DC5, 0x2AF6B8, 0x2AF716, 0x03EB58, 0x03EB7C, 0x03EB80)
                self.assertEqual(sequence + sequence[3:], tuple(a for a in p.trace if a in sequence))
                self.assertEqual((4, 2, 4), (p.byte(BIKE + 1), p.byte(BODY + 61), p.byte(0x1F53)))
                for d, fraction in zip(FOLLOWS, (128, 0)):
                    self.assertEqual((4084 * 256 + fraction, 658 * 256), position(p, d))
            if visit == 557:
                self.assertEqual((4, 2), (p.byte(BODY + 61), p.trace.count(0x03EB61)))
                self.assertTrue(all(p.word(d) == 0 for d in (BIKE, *FOLLOWS)))
            if visit == 558:
                self.assertTrue(all(p.word(d) == 257 and p.byte(d + 10) == 0x2B for d in (BIKE, *FOLLOWS)))
            if visit == 572:
                self.assertLess(p.trace.index(0x08A9A9), p.trace.index(0x01EABF))
                self.assertEqual((120, 4064, 624), (p.byte(PLAYER + 139), p.word(LANDING + 5), p.word(LANDING + 8)))
        self.assertEqual(source, publications)
        self.assertEqual(contexts, inputs)
        self.assertEqual(actors, samples)
        self.assertEqual(0, p.byte(BODY))
        self.assertEqual([(1, 90, 0), (2, 90, 2), (77, 90, 4), (458, 90, 12), (529, 90, 6),
                          (552, 90, 8), (572, 90, 10), (692, 0, 0)], transitions)
        self.assertEqual(list(range(4, 529, 4)), births)
        self.assertEqual({(0, 0): 49, (128, 0): 46, (0, 240): 19, (128, 240): 18}, fractions)
        self.assertEqual((660, [v + 6 for v in births]), (advances, clears))
        self.assertEqual(list(range(572, 736)), [v[0] for v in rows])
        self.assertEqual(list(range(32, -1, -1)), [v[1] for v in rows[:33]])
        self.assertEqual(list(range(605, 735)), [v[0] for v in rows if v[-1]])
        self.assertEqual([(734, 0, 129, 128, 257, True), (735, 0, 0, 0, 0, False)], rows[-2:])

    def test_periodic_gate_and_allocator_preserve_untouched_fields(self):
        for tick, full in ((0, False), (1, False), (2, False), (3, False), (252, False), (252, True)):
            with self.subTest(tick=tick, full=full):
                p = Probe(self.image, d=PLAYER, db=6)
                p.put(0x09CC, tick)
                p.put(PLAYER + 5, 12, 2)
                p.put(PLAYER + 8, 65534, 2)
                p.put(PLAYER + 26, 0x40, 2)
                p.put(PLAYER + 0x69, 0x46)
                # A nonzero high byte alone prevents allocation.
                for a in range(SMALL, 0x1D18, 32):
                    if full or a != SMALL + 32:
                        p.put(a + 1, 1)
                d = SMALL + 32
                p.put(d + 4, 0xC0)
                p.put(d + 7, 0xF0)
                p.put(d + 28, 0x1234, 2)
                p.run(0x08AA1E, limit=1500)
                self.assertEqual((PLAYER, 6, 8, 8, 0x1FF), (p.d, p.db, p.m, p.ix, p.s))
                self.assertEqual(0 if tick & 3 else 40 if full else 2, p.trace.count(0xDA9C))
                if full or tick & 3:
                    self.assertFalse(any(SMALL <= a & 65535 < 0x1D18 for a, _ in p.writes))
                    continue
                self.assertEqual((1, 10, 0x610, 0x66), (p.word(d), p.byte(d + 2), p.word(d + 10), p.byte(d + 17)))
                self.assertEqual((0xFFECC0, 5 * 256 + 240), position(p, d))
                self.assertEqual((0xFFC0, 0x1234), (p.word(d + 26), p.word(d + 28)))

    def test_restricted_pass_resubmits_the_last_marker_without_moving(self):
        for velocity in (0x600, 0x500, 0x40):
            p = Probe(self.image, d=PLAYER, db=6)
            p.put(PLAYER + 5, 96, 2)
            p.put(PLAYER + 8, 80, 2)
            p.put(PLAYER + 26, velocity, 2)
            p.put(SMALL + 4, 0x80)
            p.put(SMALL + 7, 0xF0)
            p.put(SMALL + 28, 0x5A5A, 2)
            p.run(0x08AA1E)
            p.run(0xD02D)
            self.assertEqual((1, 0x610), (p.word(SMALL), p.word(SMALL + 10)))
            self.assertTrue({0x03EAC3, 0xD859}.isdisjoint(p.trace))
            for age, pose in enumerate((128, 129, 130, 135, 136, 137)):
                p.run(0xD008, limit=1500)
                self.assertEqual((257, 16, 36, pose, 0xB58A + 3 * age),
                                 (p.word(SMALL), p.word(SMALL + 10), p.byte(SMALL + 22),
                                  p.byte(SMALL + 23), p.word(SMALL + 20)))
                self.assertEqual((64 * 256 + 128 + age * (velocity - 128), 87 * 256 + 240), position(p, SMALL))
                self.assertEqual(128 if age == 5 else 0, p.byte(SMALL + 15))
                self.assertEqual(age, p.byte(0xE9))
                if age:
                    route = (0x03EB84, 0xD9E3, 0x08C673, 0xD859)
                    self.assertEqual(route, tuple(a for a in p.trace if a in route))
                    self.assertEqual(SMALL, p.word(0x740 + (age - 1) * 2))
                else:
                    self.assertTrue({0x03EB84, 0xD9E3, 0xD859}.isdisjoint(p.trace))
            last = position(p, SMALL)
            p.run(0xD02D)
            self.assertIn(0xD859, p.trace)
            self.assertNotIn(0x03EAC3, p.trace)
            self.assertEqual((6, 128, last), (p.byte(0xE9), p.byte(SMALL + 15), position(p, SMALL)))
            p.run(0xD008)
            self.assertIn(0x03EB88, p.trace)
            self.assertTrue({0xD859, 0xD9E3, 0x08C673}.isdisjoint(p.trace))
            self.assertEqual((0, 0, 0, last), (p.word(SMALL), p.word(SMALL + 2),
                                               p.word(SMALL + 14), position(p, SMALL)))

    def test_follower_checks_full_header_and_only_the_low_id(self):
        for header, kind, follows in ((0, 20, False), (1, 19, False), (1, 21, False),
                                      (256, 20, True), (1, 0xF014, True), (0x401, 20, True)):
            with self.subTest(header=header, kind=kind):
                p = Probe(self.image, d=SMALL, db=6)
                p.put(SMALL, 257, 2)
                p.put(SMALL + 2, 8)
                p.put(SMALL + 4, 0x35)
                p.put(SMALL + 7, 0x5D)
                p.put(SMALL + 10, 16)
                p.put(SMALL + 12, BIKE, 2)
                p.put(SMALL + 15, 0x80)
                p.put(SMALL + 19, 8)
                p.put(BIKE, header, 2)
                p.put(BIKE + 10, kind, 2)
                p.put(BIKE + 5, 62, 2)
                p.put(BIKE + 8, 22, 2)
                p.run(0x03EAC3)
                self.assertEqual((SMALL, 6, 8, 8 if follows else 16), (p.d, p.db, p.m, p.ix))
                self.assertEqual(BIKE, p.word(SMALL + 12))
                if follows:
                    self.assertLess(p.trace.index(0xD859), p.trace.index(0x08C673))
                    self.assertEqual((62 * 256 + 0x35, 22 * 256 + 0x5D), position(p, SMALL))
                    self.assertEqual((257, 0x8081, 7), (p.word(SMALL), p.word(SMALL + 14), p.byte(SMALL + 19)))
                else:
                    self.assertEqual((0x35, 0x5D), position(p, SMALL))
                    self.assertEqual((0, 0, 8), (p.word(SMALL), p.word(SMALL + 14), p.byte(SMALL + 19)))
                    self.assertEqual(BIKE, p.x)
                    self.assertTrue({0xD859, 0x08C673}.isdisjoint(p.trace))

    def test_first_bike_crossing_keeps_a_partial_pair_and_never_retries(self):
        for count in (0, 1, 2):
            p = Probe(self.image, d=BIKE, db=6)
            for a in range(SMALL, 0x1D18, 32):
                p.put(a, 1)
            p.put(BIKE + 1, 2)
            p.put(BIKE + 10, 20)
            p.put(BIKE + 22, 0x22)
            for a in FOLLOWS[:count]:
                p.put(a, 0)
            p.put(PLAYER + 5, 0xD3F, 2)
            p.run(0x2AF626)
            self.assertEqual(0, p.byte(BIKE + 2))
            self.assertNotIn(0xDA97, p.trace)
            p.put(PLAYER + 5, 0xD40, 2)
            p.run(0x2AF626, limit=2000)
            self.assertEqual((6, 8, 8), (p.byte(BIKE + 2), p.m, p.ix))
            self.assertEqual(count, p.trace.count(0x2AF661))
            for i, a in enumerate(FOLLOWS[:count]):
                self.assertEqual((1, 8, 16, 8 - i, BIKE), (p.word(a), p.byte(a + 2), p.byte(a + 10),
                                                           p.byte(a + 11), p.word(a + 12)))
            p.put(SMALL, 0)
            p.run(0x2AF626)
            self.assertNotIn(0xDA97, p.trace)
            self.assertEqual(0, p.word(SMALL))

    def test_intermittent_request_can_take_the_last_slot_before_landing(self):
        for free, timer, x, expected in ((0, 2, 0xF00, 0), (1, 1, 0xEFF, 0x314),
                                          (1, 2, 0xEFF, 0x10A), (1, 1, 0xF00, 0x10A)):
            p = Probe(self.image, d=PLAYER, db=6)
            for slot in range(SMALL + free * 32, 0x1D18, 32):
                p.put(slot, 1)
            p.put(PLAYER + 3, 8)
            p.put(PLAYER + 43, 4)
            p.put(PLAYER + 78, timer)
            p.put(PLAYER + 5, x, 2)
            p.run(0x08A89D, limit=2000)
            self.assertEqual((10, 120, expected, 8, 8), (p.byte(PLAYER + 3), p.byte(PLAYER + 139),
                                                          p.word(SMALL + 10), p.m, p.ix))
            self.assertEqual(0x08A9A9 in p.trace, expected == 0x10A)
            p.put(SMALL, 0, 2)
            p.run(0x08A89D)
            self.assertEqual(119, p.byte(PLAYER + 139))
            self.assertNotIn(0x08A99E, p.trace)


if __name__ == "__main__":
    unittest.main()
