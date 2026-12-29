"""B107. X2 USA stage zero first arrival, marker retries and partner timing.

Use the CPU through the real stage and player gates. Inputs to the reset
comparisons are a controlled death, one remaining wait, available lives
and camera samples at the two markers. No interrupt or video output.
"""

from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
import native_placements as placements
from native_probe import Probe
from test_x2_bank01_pickups import foreground
from test_x2_crab_rematch import drain, play, run, world
from test_x2_intro_effects import BIKE, PLAYER, SMALL
from test_x2_solar_descent import cross


PARTNER, LINK = 0x1858, 0x1918
POINTS = ((128, 384, 0, 512), (4288, 512, 4160, 512), (7304, 0, 7168, 0))


def entry(image):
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
    p.put(0x1FB4, 2)  # A stale checkpoint on a new stage load.
    run(p, 0x972A, limit=50000)
    if 0x976C not in p.trace or p.byte(0x1FB4) != 0:
        raise AssertionError("Fresh stage initialization did not clear the checkpoint")
    return p


def ready(p, *, first=False):
    """As in the capture test, drain presentation queues through Ready."""
    run(p, stop={0x97E3})
    if (0xDB74 in p.trace) != first:
        raise AssertionError("Unexpected event directory initialization")
    run(p, 0x9D67, stop={0x815F}, limit=80000)
    run(p, 0x97E6)
    steps = []
    for _ in range(180):
        drain(p)
        run(p, stop={0x8465})
        p.put(0xB4, 15)
        steps.append((*world(p), p.word(0x1E66), 0x987A in p.trace, 0xE0CC in p.trace))
        if p.byte(0xD2) == 4:
            return steps
    raise AssertionError("Ready never released the stage task")


def pair(p):
    return [(d, p.byte(d + 11), p.word(d + 5), p.word(d + 8))
            for d in range(SMALL, 0x1D18, 32) if p.byte(d) and p.byte(d + 10) == 0x14]


def queued(p, lo):
    """Read only the slot addresses actually submitted, before any queue reuse."""
    return [v | high << 8 for (a, v), (b, high) in zip(p.writes, p.writes[1:])
            if lo <= (a & 65535) < lo + 64 and not a & 1 and b == a + 1]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2IntroArrival(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.first = entry(cls.image)
        cls.ready = ready(cls.first, first=True)

    def test_b107_opening_drift_precedes_both_actors(self):
        with ZipFile(placements.LEVELS / "X2/00.xlevel") as z:
            points = json.loads(z.read("checkpoints/checkpoints.json"))
        self.assertEqual([c["id"] for c in points], [0, 1, 2])
        for checkpoint, row in enumerate(points):
            self.assertEqual(tuple(int(row[k][axis]) for k in ("spawn", "camera") for axis in ("x", "y")),
                             POINTS[checkpoint])
        self.assertEqual(len(self.ready), 174)
        self.assertEqual(self.ready[8][:4], POINTS[0])
        self.assertTrue(self.ready[9][5])
        for k, state in enumerate(self.ready[10:], 1):
            camera = 4 * (k - 1)
            self.assertEqual(state, (max(128, camera + 8), 384, camera, 512, 4 * k, False, k >= 32), k)
        p = deepcopy(self.first)
        play(p)
        self.assertIn(0x089556, p.trace)
        self.assertEqual((world(p), p.word(PLAYER + 2), p.byte(0x1F4F), pair(p)), ((664, 384, 656, 512), 90, 90, []))
        play(p)
        self.assertEqual((world(p), p.word(PLAYER + 2), p.word(PLAYER + 26)), ((668, 659, 660, 512), 0x025A, 0x0600))
        self.assertEqual(pair(p), [(BIKE, 0, 668, 659), (PARTNER, 1, 612, 649)])
        self.assertEqual([a for a in p.trace if a in (0x08AA6E, 0x08AA82, 0x2AF5E3, 0x2AF732)],
                         [0x08AA6E, 0x08AA82, 0x2AF5E3, 0x2AF5E3, 0x2AF732])
        self.assertIn(BIKE, queued(p, 0x7C0))
        self.assertNotIn(PARTNER, queued(p, 0x840))

    def test_b107_checkpoint_markers_survive_life_reset_and_zero_repeats_the_ride(self):
        events = placements.decode_directory(self.image, placements.DIRECTORIES["X2"])[0][2]
        prefix = deepcopy(self.first)
        for _ in range(5):
            play(prefix)
        self.assertGreaterEqual(len(pair(prefix)), 2)
        for cp, row, at, threshold in ((0, None, None, None), (1, 6, 0x29D422, 4192), (2, 63, 0x29D5D5, 7232)):
            p = deepcopy(prefix)
            if cp:
                event = events[row]
                self.assertEqual((event.address, event.kind, event.selector, event.parameter, event.x),
                                 (at, 2, 11, cp, threshold))
                cross(p, event)
                for x in (threshold - 1, threshold, threshold + 1):
                    p.put(0x09DD, x, 2)
                    p.d = 0
                    p.run(0xCF3C, stop={0xCF49}, limit=15000)
                    self.assertEqual(0x01FCA0 in p.trace, x > threshold)
                    self.assertEqual(p.byte(0x1FB4), cp if x > threshold else 0)
                p.d = 0
            p.put(0x09FF, 0)
            p.put(0x1FB3, 3)
            p.put(0x1F53, 4)
            run(p, 0x990E)
            self.assertEqual((p.byte(0xD2), p.byte(0xD6)), (6, 240))
            p.put(0xD6, 1)
            run(p, stop={0x86CD}, limit=50000)
            self.assertEqual((p.pc, p.byte(0x1FB3), p.byte(0x1FB4), p.byte(0x1FB5)), (0x86CD, 2, cp, 1))
            self.assertEqual((p.trace.count(0xDA65), p.byte(0x1F53), p.byte(0x09CC), pair(p)), (2767, 0, 5, []))
            steps = ready(p)
            self.assertEqual(len(steps), 174)
            self.assertEqual(steps[8][:4], POINTS[cp])
            self.assertEqual(steps[9][5], cp == 0)
            if cp:
                self.assertTrue(all(step[:4] == POINTS[cp] and not step[6] for step in steps[8:]))
            else:
                self.assertEqual(steps, self.ready)
            play(p)
            self.assertEqual((p.word(PLAYER + 2), pair(p)), (0x22 if cp else 0x5A, []))
            play(p)
            self.assertEqual(p.word(PLAYER + 2), 0x0222 if cp else 0x025A)
            self.assertEqual(pair(p), [] if cp else [(BIKE, 0, 668, 659), (PARTNER, 1, 612, 649)])

    def test_b107_stage_and_checkpoint_are_both_required_at_player_setup(self):
        for stage, cp in ((0, 0), (0, 1), (0, 2), (0, 3), (0, 4), (0, 5), (1, 0), (4, 0)):
            p = Probe(self.image, db=6, d=PLAYER)
            p.put(PLAYER + 2, 0x22)
            p.put(0x1FAD, stage)
            p.put(0x1FB4, cp)
            p.run(0x08954C, stop={0x089573, 0x08BA86})
            self.assertEqual(p.byte(0x1F4F), 90 if (stage, cp) == (0, 0) else 0)
            self.assertEqual(p.pc, 0x08BA86 if cp in (4, 5) else 0x089573)
            self.assertEqual(p.byte(PLAYER + 2), 90 if (stage, cp) == (0, 0) else 98 if cp == 3 else 34)

    def test_b107_partner_first_submission_crossing_and_retirement(self):
        p = deepcopy(self.first)
        seen, linked, burst, requests = [], [], [], []
        for t in range(1, 390):
            if t > 201:
                p.put(0x0A43, 60)  # Same protection as the Cannon Driver capture.
            play(p)
            if PARTNER in queued(p, 0x840):
                seen.append(t)
            if LINK in queued(p, 0x7C0) and p.word(LINK + 10) == 0x0214:
                linked.append(t)
            if 0x08E0F3 in p.trace:
                requests.append(t)
            self.assertEqual(0x2AF808 in p.trace, 272 <= t <= 356 and t % 4 == 0)
            if t < 2 or t == 389:
                self.assertEqual(p.word(PARTNER), 0)
                continue
            x, y, camera, _ = world(p)
            px, py = p.word(PARTNER + 5), p.word(PARTNER + 8)
            if t <= 147:
                self.assertEqual((px, py), (camera - 48, y - 10))
            else:
                step = min(t, 267) - 147
                slow = max(min(t, 357) - 267, 0) + max(min(t, 387) - 358, 0)
                self.assertEqual((px, py), (1362 + 8 * step + 5 * slow, 648))
            if t in (146, 147):
                self.assertEqual((x, p.byte(PARTNER + 2)), (1532, 0) if t == 146 else (1538, 2))
            if 256 <= t <= 291:
                self.assertEqual((p.word(LINK + 10), p.word(LINK + 12), p.word(LINK + 8)), (0x0214, PARTNER, 648))
                self.assertEqual(p.word(LINK + 5), 2364 - 4 * (t - 256 - int(t >= 269)))
            if t == 256:
                self.assertLess(p.trace.index(0x2AF781), p.trace.index(0x2AF931))
                self.assertEqual((p.word(PARTNER + 12), px), (LINK, 2234))
            if t == 268:
                self.assertEqual((p.word(PARTNER + 12), p.word(PARTNER + 26)), (0x0C0C, 0x0500))
                self.assertIn(0x2AF7A3, p.trace)
            if t == 291:
                self.assertEqual(p.byte(LINK + 1), 4)
            if t == 292:
                self.assertEqual(p.word(LINK), 0)
            if 358 <= t <= 388:
                self.assertEqual((p.byte(PARTNER + 2), p.byte(PARTNER + 12)), (8, 388 - t))
                if 0x2AF855 in p.trace:
                    burst.append((t, p.trace.count(0x2AF860)))
            self.assertEqual(p.byte(PARTNER + 1), 4 if t == 388 else 2)
        self.assertEqual(seen, list(range(155, 389)))
        self.assertEqual(linked, list(range(258, 290)))
        self.assertEqual(requests, [268])
        self.assertEqual(burst, [(388, 1)])

    def test_b107_empty_one_and_two_available_slots(self):
        for free in range(3):
            p = Probe(self.image, d=PLAYER, db=6)
            p.put(0, 0x0100, 2)
            p.put(0x1E5D, 656, 2)
            p.put(0x1E60, 512, 2)
            for d in range(SMALL + 32 * free, 0x1D18, 32):
                p.put(d + 1, 1)
            p.run(0x08AA63, limit=2000)
            self.assertEqual((world(p), p.word(PLAYER + 28)), ((624, 659, 656, 512), 256))
            self.assertEqual(p.trace.count(0xDA97), 2 if free else 1)
            self.assertEqual(pair(p), [(SMALL, 0, 0, 0), (SMALL + 32, 1, 0, 0)][:free])
            self.assertEqual((p.m, p.ix), (8, 8))

    def test_b107_other_parameters_and_all_four_passing_speeds(self):
        # Direct controls for the shared initializer. Four and five have
        # different live handlers from the ordinary checkpoint-zero pair.
        for parameter in (0, 1, 4, 5):
            p = Probe(self.image, d=SMALL, db=6)
            p.put(SMALL, 1)
            p.put(SMALL + 10, parameter << 8 | 20, 2)
            p.put(0x1E5D, 656, 2)
            p.put(PLAYER + 5, 668, 2)
            p.put(PLAYER + 8, 659, 2)
            p.put(0x1F53, 4)
            p.run(0x2AF5C1)
            self.assertEqual(p.byte(0x1F53), 0)
            self.assertEqual((p.byte(SMALL + 18), p.byte(SMALL + 22)), (8, 39) if parameter & 1 else (4, 34))
            self.assertEqual(pair(p)[0][2:], (608, 649) if parameter & 1 else (668, 659))
        for variant in range(4):
            p = Probe(self.image, d=SMALL, db=6)
            p.put(SMALL, 1)
            p.put(SMALL + 10, 0x0314, 2)
            p.put(0x09D6, variant, 2)
            p.run(0x2AF5C1)
            self.assertEqual((p.byte(SMALL + 16), p.byte(SMALL + 18)), (variant, (6, 4, 4, 2)[variant]))
            self.assertEqual((p.word(SMALL + 26), p.word(SMALL + 5)),
                             (65536 - 1024 * (variant + 1), 304 - 4 * (variant + 1)))
            self.assertEqual(0x2AF9F7 in p.trace, variant == 3)

    def test_b107_terminal_burst_uses_the_draw_as_its_loop_counter(self):
        for seed in range(8):
            p = Probe(self.image, d=SMALL, db=6)
            p.put(SMALL, 0x0201, 2)
            p.put(SMALL + 2, 8)
            p.put(SMALL + 10, 0x0114, 2)
            p.put(SMALL + 12, 1)
            p.put(0x09D6, seed, 2)
            # Four available slots. Zero stops after one, nonzero reaches
            # the allocation failure in each of these controlled examples.
            for d in range(SMALL + 160, 0x1D18, 32):
                p.put(d + 1, 1)
            p.run(0x2AF5C1, limit=6000)
            self.assertEqual(p.byte(SMALL + 1), 4)
            self.assertEqual((p.trace.count(0x2AF860), p.trace.count(0x2AF855)), (4, 5) if seed else (1, 1))
            self.assertEqual(p.byte(SMALL + 42), 0x2B)
            self.assertEqual(p.byte(SMALL + 43), (26, 26, 27, 27, 28, 29, 30, 31)[seed])

    def test_b107_new_stage_override_and_retry_exceptions(self):
        for override in (0, 1, 255):
            p = Probe(self.image, db=6)
            p.put(0x1FB4, 2)
            p.put(0x1FB2, override)
            p.run(0x976C, stop={0x9779})
            self.assertEqual(p.byte(0x1FB4), 3 if override else 0)
        p = Probe(self.image, db=6)
        p.put(0x1FB4, 2)
        p.run(0x99AA)
        self.assertEqual((p.byte(0xD1), p.byte(0x1FB4)), (10, 2))
        p.put(0x1FAD, 12)
        p.run(0x99BD, stop={0x99C9})
        self.assertEqual(p.byte(0x1FB4), 1)

    def test_b107_missed_link_keeps_old_pointer_and_can_still_change_action(self):
        p = Probe(self.image, db=6, d=PARTNER)
        p.put(PARTNER, 0x0201, 2)
        p.put(PARTNER + 2, 2)
        p.put(PARTNER + 5, 1032, 2)
        p.put(PARTNER + 12, LINK, 2)
        p.put(PARTNER + 26, 0x0800, 2)
        p.put(PLAYER + 5, 1000, 2)
        for d in range(SMALL, 0x1D18, 32):
            if d != PARTNER:
                p.put(d + 1, 1)
        p.run(0x2AF759)
        self.assertNotIn(0xDA97, p.trace)
        self.assertEqual((p.word(PARTNER + 5), p.byte(PARTNER + 2)), (1040, 2))
        p.run(0x2AF759, limit=2000)
        self.assertIn(0xDA97, p.trace)
        self.assertNotIn(0x2AF781, p.trace)
        self.assertEqual((p.word(PARTNER + 12), p.byte(PARTNER + 2)), (LINK, 4))
        # The header at LINK is still $0100. Only its X participates.
        p.put(LINK + 5, p.word(PARTNER + 5), 2)
        p.run(0x2AF792)
        self.assertEqual(p.byte(PARTNER + 2), 4)
        p.run(0x2AF792, limit=2500)
        self.assertEqual((p.word(PARTNER + 12), p.byte(PARTNER + 2)), (0x0C0C, 6))


if __name__ == "__main__":
    unittest.main()
