"""X2 USA simultaneous Sole Solar markers, retries and projectile reservations."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_solar_light import (
    BODY, PHASES, SCENE, SMALL, Watch, admit, advance, aim, clear, fork, markers, place, point, solar, stage,
)

LINK, PROJECTILE = BODY+64, 0x1318
EFFECTS = tuple(range(0x1818, 0x1D18, 32))
BULLETS = tuple(range(0x1318, 0x1518, 64))


def pair(image, reverse=False):
    p = stage(image)
    _, controller, _ = markers(image)
    place(p, SMALL, controller)
    left, right = solar(image)[:2]
    if reverse:
        left, right = right, left
    admit(p, left, 968, 824)
    place(p, LINK, right)
    aim(p, 968, 884, 968, 824, 0x0D37)
    advance(p, 0)
    return p


def free(p, slots):
    return sum(not p.word(slot) for slot in slots)


TRIALS = ((39, 7, 0), (0, 7, 0), (1, 7, 0), (2, 7, 0), (3, 7, 0), (3, 7, 1),
          *((4, n, 0) for n in range(5)))
FIELDS = "visit first second frameA frameB commandA commandB effectsFree shotsFree seekers beams".split()


def restrict(p, slots, space):
    for a in slots[:len(slots)-space]:
        if not p.word(a):
            # A nonzero high byte keeps the allocator busy while the low byte is inactive.
            p.put(a+1, 2)
    if free(p, slots) != space:
        raise AssertionError("Requested capacity does not match initial occupancy")


def window(effects):
    return 3 if effects < 2 else 145 if effects == 2 else 256


def one(p, t, full=False):
    """A regular actor pass, optionally including the projectile and later weather passes."""
    calls, fresh = [], []

    def observe(pc):
        if p.d not in (BODY, LINK):
            return
        if pc in (0x07AEB7, 0x07AF94, 0x07B05D, 0x07B12A, 0x00851E):
            calls.append((pc, p.d, p.x, p.a & 255, p.ix, int(bool(p.p & 2))))
        if pc in (0x07B0B2, 0x07B17B):
            fresh.append((p.d, p.x, p.word(p.x+10), *point(p, p.x), p.word(p.x+26), p.word(p.x+55)))

    p.trace = Watch(observe)
    if full:
        tr, _ = advance(p, t)
        p.trace = tr
    else:
        if t == 22:
            p.put(SCENE, 0)
        clear(p, t)
        p.run(0x00D1C1, limit=5000)
        p.trace = p.trace[:]
    request = {d: a for pc, d, _, a, _, _ in calls if pc == 0x00851E}
    row = [t, PHASES[p.word(BODY+2)], PHASES[p.word(LINK+2)], p.byte(BODY+23) & 127,
           p.byte(LINK+23) & 127, request.get(BODY, 0), request.get(LINK, 0),
           free(p, EFFECTS), free(p, BULLETS)]
    for ident in (8, 7):
        row.append(sum(bool(p.byte(a)) and p.byte(a+10) == ident for a in BULLETS))
    return row, calls, fresh


def scenario(p, effects, shots, reverse=0, *, keep=False):
    """Keep full passes for the baseline and the contested last effect in marker order."""
    restrict(p, EFFECTS, effects)
    restrict(p, BULLETS, shots)
    full = effects == 39 or (effects == 3 and not reverse)
    samples, logs, births, states = [], {}, {}, {}
    for t in range(1, window(effects)+1):
        row, calls, fresh = one(p, t, full)
        if p.word(SCENE) != int(t < (21 if full else 22)):
            raise AssertionError("Unexpected light publication")
        samples.append(row)
        if calls:
            logs[t] = calls
        if fresh:
            births[t] = fresh
        if keep and t in (1, 141, 142, 184, 185, 186, 205, 206, 211, 212, 213, 232, 252, 255, 256):
            states[t] = fork(p)
    return samples, logs, births, states


def solar_slots_samples(image):
    initial = (pair(image), pair(image, True))
    return {trial: scenario(fork(initial[trial[2]]), *trial)[0] for trial in TRIALS}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarSlotTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_initial_stems_and_charge_retry_have_distinct_boundaries(self):
        p = pair(self.image)
        self.assertEqual((p.word(SMALL), p.byte(SMALL+10), p.word(PROJECTILE), p.byte(PROJECTILE+10)),
                         (0x0201, 25, 1, 25))
        self.assertEqual((free(p, EFFECTS), free(p, BULLETS)), (39, 7))
        for effects in range(3):
            with self.subTest(effects=effects):
                rows, log, births, s = scenario(fork(p), effects, 7, keep=True)
                self.assertEqual(births, {})
                self.assertEqual([s[1].word(d+51) for d in (BODY, LINK)],
                                 [[0, 0], [0x1CF8, 0], [0x1CD8, 0x1CF8]][effects])
                dest = 0x07AEB7 if effects < 2 else 0x07AF94
                for t in range(1 if effects < 2 else 142, window(effects)+1):
                    failures = [c for c in log[t] if c[-1] == 0]
                    self.assertEqual(failures, [(dest, d, 0x1D18, 1, 16, 0)
                                                for d in ((LINK,) if effects == 1 else (BODY, LINK))])
                self.assertEqual(rows[-1][1:3], [[0, 0], [2, 0], [4, 4]][effects])
                self.assertEqual(rows[-1][7:9], [0, 7])

    def test_same_pass_release_and_order_of_the_two_markers(self):
        rows, logs, births, s = scenario(pair(self.image), 3, 7, keep=True)
        self.assertEqual((s[1].word(BODY+51), s[1].word(LINK+51)), (0x1CB8, 0x1CD8))
        fail = (0x07AF94, LINK, 0x1D18, 1, 16, 0)
        self.assertEqual(logs[142], [(0x07AF94, BODY, 0x1CF8, 0, 16, 1), fail])
        self.assertEqual([t for t, values in logs.items() if fail in values], list(range(142, 185)))
        self.assertEqual(logs[185], [(0x07AF94, LINK, 0x1CF8, 0, 16, 1)])
        for t, a, b in ((142, 0x1CF8, 0), (184, 0x1CF8, 0), (185, 0, 0x1CF8)):
            self.assertEqual((s[t].word(BODY+53), s[t].word(LINK+53)), (a, b))
            self.assertEqual(s[t].word(0x1CF8+10), 0x0010)
        path = [0x07B007, 0x07B00D, 0x07AF94, 0x07AF99, 0x00D008, 0x03EACB]
        self.assertEqual([pc for pc in s[185].trace if pc in path], path)
        self.assertEqual([r[1:3] for r in rows[141:185]], [[5, 4]]*43 + [[6, 5]])
        self.assertEqual(list(births), [212, 232, 249, 252])
        self.assertEqual(births[249], [(LINK, 0x13D8, 7, 1024, 835, 0xFC00, 0)])
        reverse, _, born, _ = scenario(pair(self.image, True), 3, 7, 1)
        self.assertEqual(list(born), [206, 255])
        self.assertEqual([(r[0], *r[5:7]) for r in reverse if any(r[5:7])], [(206, 94, 0), (255, 0, 19)])

        # Slower light and a target on the other side during a blocked opening.
        q = fork(s[184])
        self.assertEqual((q.byte(BODY+60), q.byte(LINK+17) & 64, q.byte(LINK+31)), (252, 0, 0))
        q.put(SCENE, 1)
        q.put(0x09DD, 1100, 2)
        self.assertEqual(one(q, 185)[1], [fail])
        self.assertEqual((q.byte(BODY+60), q.byte(LINK+17) & 64, q.byte(LINK+31)), (255, 64, 1))
        self.assertEqual(one(q, 186)[1], logs[185])
        self.assertEqual((q.word(LINK+53), q.byte(LINK+31)), (0x1CF8, 1))

    def test_projectile_failure_consumes_the_launch_and_shortens_the_burst(self):
        p = pair(self.image)
        for slots in range(5):
            with self.subTest(slots=slots):
                rows, log, births, states = scenario(fork(p), 4, slots, keep=True)
                expected = [206, 212, 232, 252][:slots]
                self.assertEqual(list(births), expected)
                self.assertEqual([r[0] for r in rows if r[5] or r[6]], expected)
                self.assertEqual([births[t][0][1] for t in expected], list(BULLETS[8-slots:]))
                self.assertEqual((rows[205][2], rows[239][2], rows[240][2]), (8, 4, 5))
                self.assertEqual(rows[-1][8:], [0, max(0, slots-1), int(bool(slots))])
                if slots == 0:
                    self.assertEqual(log[206], [(0x07B05D, LINK, 0x1518, 1, 16, 0)])
                    self.assertIn(0x07B0BA, states[206].trace)
                if slots < 4:
                    stop = [212, 212, 232, 252][slots]
                    self.assertEqual(log[stop], [(0x07B12A, BODY, 0x1518, 1, 16, 0)])
                    self.assertIn(0x07B18A, states[stop].trace)
                    self.assertEqual((states[stop].byte(BODY+59), states[stop].byte(BODY+62)),
                                     (1, max(0, slots-1)))
                    self.assertEqual((rows[stop-1][1], rows[stop][1]), (11, 12))

    def test_beam_replaces_only_the_integer_position_of_the_reserved_slot(self):
        _, _, _, states = scenario(pair(self.image), 39, 7, keep=True)
        for index in (1, 2, 4, 7):
            for fx, fy in ((0, 0), (0x41, 0xD6), (255, 255)):
                with self.subTest(slot=index, x=fx, y=fy):
                    p = fork(states[205])
                    slot = BULLETS[index]
                    for address in BULLETS[1:]:
                        p.put(address, int(address != slot), 2)
                    p.put(slot+4, fx)
                    p.put(slot+7, fy)
                    p.put(LINK+4, 0xBA)
                    p.put(LINK+7, 0x6F)
                    # Stop before the projectile dispatcher can integrate.
                    _, _, births = one(p, 206)
                    self.assertEqual([(LINK, slot, 7, 1024, 835, 0xFC00, 0)], births)
                    self.assertEqual((fx, fy), (p.byte(slot+4), p.byte(slot+7)))
                    self.assertEqual(0, p.word(slot+28))

    def test_actual_launch_fields_then_block_at_five_even_with_a_free_slot(self):
        rows, _, births, s = scenario(pair(self.image), 39, 7, keep=True)
        self.assertEqual(births, {
            206: [(LINK, 0x1358, 7, 1024, 835, 0xFC00, 0)],
            212: [(BODY, 0x1398, 0xFF08, 916, 883, 0x0400, BODY)],
            232: [(BODY, 0x13D8, 0xFF08, 916, 883, 0x0400, BODY)],
            252: [(BODY, 0x1418, 0xFF08, 916, 883, 0x0400, BODY)],
        })
        self.assertEqual(rows[-1][8:], [3, 3, 1])
        # Hold the live shots after the third launch. Continue only the actor pass.
        p = fork(s[252])
        starts, blocked, waits = [], [], []
        for t in range(253, 485):
            row, calls, launches = one(p, t)
            if launches:
                starts.append((t, row[9], row[10]))
            if 0x07B18A in p.trace:
                blocked.append((t, p.byte(BODY+62), p.byte(BODY+59), row[8]))
                self.assertNotIn(0x00DB1C, p.trace)
                self.assertFalse(calls)
            if 0x07B199 in p.trace:
                waits.append(t)
            if t == 377:
                self.assertEqual(row[8:], [0, 5, 2])
                p.d = 0x1358
                p.run(0x04CE75)  # Explicitly retire one beam for the positive capacity control.
                self.assertEqual(free(p, BULLETS), 1)
        self.assertEqual(starts, [(305, 3, 2), (356, 4, 2), (376, 5, 2), (404, 5, 2)])
        self.assertEqual(blocked, [(378, 5, 1, 1), (473, 5, 1, 0)])
        self.assertEqual(waits, list(range(474, 483)))
        self.assertEqual(p.word(BODY+2), 0x0808)


if __name__ == "__main__":
    unittest.main()
