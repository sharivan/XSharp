"""X2 USA Sole Solar launch, player contact, terrain, range and shot expiry."""

from typing import NamedTuple
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_solar_light import BODY, SCENE, Watch, admit, clear, fork, point, solar, stage
from test_x2_croaker_hop import coordinate, signed
from test_x2_bank08_charge_switch import PLAYER, arm

SHOT = 0x1318
WEAPON = 0x10D8
TRIALS = (tuple((8, left, 0, mode) for left in (0, 1) for mode in (0, 1))
          + ((8, 0, 1, 1), (8, 0, 2, 1))
          + tuple((7, left, light, mode) for left in (0, 1) for light in (0, 1) for mode in (0, 1, 2)))
FIELDS = "age tick x256 y256 vx256 vy256 frame power hp active heading".split()
# X2SoleSolarSeekerFlightTests uses the same signed little-endian
# movement, frame, player HP and submission stream for all six trials.
SEEKER_DIGESTS = {
    (0, 0, 0): "510937B299A69CA2E1FBE02B48F79D36A7F4F16CA454212AD308B43860B927F1",
    (0, 0, 1): "0F6965621C65AB60B5A2F7E227955AEAF0475E1AEE2C46A86EE6E548D56B20E0",
    (1, 0, 0): "422837531EA8A87B86D56AD951F511A2B84C534822C5F7505AB6FBE0666725DF",
    (1, 0, 1): "3159CDB0FFFF3321C35E02C86A6719F280F6FDFE274AE15293F17E17498BFEB6",
    (0, 1, 1): "42FE6A9434E0BA6A83B9245B5BE48726F482066E7E078FEBB2E59BE57E00E761",
    (0, 2, 1): "54D9B6E16B2DD54C1B3FF18BD91D1AE6AF2325F82CA36FF17F6F26CD60464AE5",
}


def birth(kind, light):
    return ((212, 255, 425) if kind == 8 else (206, 249))[light]


def launch(prefix, event, left, light):
    """Use the real actor and the first reservation. Keep the target outside the rider span."""
    p = fork(prefix)
    kind = 8 if event.parameter else 7
    admit(p, event, event.x + (-64 if left else 64), event.y - (80 if kind == 8 else 64))
    p.put(SCENE, light)
    end = birth(kind, light)
    for t in range(end+1):
        clear(p, t)
        p.run(0x00D1C1, limit=5000)
        if bool(p.byte(SHOT)) != (t == end):
            raise AssertionError("Unexpected timing of the initial projectile")
    if p.word(SHOT) != 1 or p.byte(SHOT+10) != kind:
        raise AssertionError("Failed to reserve the first projectile")
    return p


def visit(p, t, capture=None):
    clear(p, t)
    for a in (0xE8, 0xEB, 0xEC, 0xED):
        p.put(a, 0)
    if capture is not None:
        p.trace = Watch(capture)
    p.run(0x00D15A, limit=5000)
    p.trace = p.trace[:]


class ProbeSample(NamedTuple):
    terrain: list
    raw_heading: int
    remaining: int
    flags: int
    seeker_count: int
    beam_count: int
    route: tuple


def flight(initial, trial):
    """Age 1 runs setup. Ages 2 onward advance the projectile pool in isolation."""
    kind, _, light, mode = trial
    p = fork(initial)
    p.put(0x1F1D, int(mode != 0))
    rows, samples, reads, state = [], [], [], {}

    def observe(pc):
        if p.d != SHOT:
            return
        if pc in (0x02D8C7, 0x02D8CD, 0x04CE26, 0x04CE2F, 0x04CE3A):
            reads.append((age, pc, p.x, p.db, p.m, p.ix))
        if pc == 0x02D8DD:
            terrain.append((*point(p, SHOT), p.a & 255))

    for age in range(1, 202 if kind == 8 else 98):
        if mode == 2:
            p.put(0x1E5D, p.word(SHOT+5)-128, 2)
        terrain = []
        t = birth(kind, light)+age
        visit(p, t, observe)
        active = int(p.byte(SHOT+1) == 2)
        rows.append([age, t, coordinate(p, SHOT, 5), coordinate(p, SHOT, 8), signed(p.word(SHOT+26)),
                     -signed(p.word(SHOT+28)), p.byte(SHOT+23) & 127, p.byte(SHOT+38),
                     p.byte(PLAYER+39) & 127, active, p.word(SHOT+57) & 0x1FFF if kind == 8 else -1])
        samples.append(ProbeSample(terrain, p.word(SHOT+57), p.byte(SHOT+61 if kind == 8 else SHOT+55),
                        p.byte(SHOT+14), p.byte(0xEA), p.byte(0xEC), tuple(
                            pc for pc in p.trace if pc in (0x02D88D, 0x02D8E1, 0x02D8F5, 0x02D905, 0x02D90C,
                                                         0x04CE52, 0x04CE56, 0x04CE61, 0x04CE70, 0x04CE74,
                                                         0x04CE75, 0x08D963, 0x00D859, 0x00DB67))))
        if age <= 3 or not active:
            state[age] = fork(p)
        if not active:
            if kind == 8:
                visit(p, t+1)
                state[age+1] = fork(p)
            break
    return rows, samples, reads, state


def solar_flight_runs(image):
    prefix = stage(image)
    events = solar(image)[:2]
    starts = {}
    for trial in TRIALS:
        kind, left, light, _ = trial
        if trial[:3] not in starts:
            starts[trial[:3]] = launch(prefix, events[int(kind == 7)], left, light)
        yield trial, flight(starts[trial[:3]], trial)


def solar_flight_samples(image):
    return {trial: run[0] for trial, run in solar_flight_runs(image)}


def counterfire(p, image, source, request):
    """Prepare one left-facing request for age 3. Let the weapon code write the ID and origin."""
    control = arm(image, 0)
    for off in (0, 1, 39, 43, 55, 105, 32, 33, 92, 93, 95, 96):
        p.put(PLAYER+off, control.byte(PLAYER+off))
    p.put(PLAYER+17, 0)
    p.put(PLAYER+30, 0)
    p.put(PLAYER+51, source)
    p.put(PLAYER+103, 2 if source else 3)
    if source:
        p.put(0x1FB8+source, 0xDC00, 2)
    p.put(PLAYER+89, request)


def counter_visit(p, age):
    reads, results = [], []

    def observe(pc):
        if pc == 0x08DAD4:
            reads.append((p.d, p.x, p.byte(p.d+40), p.byte(p.x+10), (p.db << 16) + 0xF3A4 + p.y,
                          p.byte(p.d+39), p.m, p.ix))
        if pc == 0x02D8ED:
            results.append(p.a & 255)

    clear(p, 212+age)
    request = []
    if age == 3:
        p.d = PLAYER
        p.run(0x08B711, limit=5000)
        request = p.trace[:]
        if 0x08B737 not in request or not p.byte(WEAPON):
            raise AssertionError("Player did not allocate a weapon")
    p.trace = Watch(observe)
    p.run(0x00CEAB, stop={0x00CF10}, limit=16000)
    p.trace = request + p.trace
    return reads, results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarFlightTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_both_axes_and_the_first_outside_pixel_against_the_standing_player(self):
        prefix = stage(self.image)
        events = solar(self.image)
        for kind, light, box, width, top, bottom in (
            (7, 0, 0xDEA2, 26, -18, 20),
            (7, 1, 0xDE98, 17, -17, 19),
            (8, 0, 0xDEAC, 12, -19, 21),
        ):
            for left in (0, 1):
                p = launch(prefix, events[int(kind == 7)], left, light)
                start = birth(kind, light)
                visit(p, start+1)
                visit(p, start+2)
                self.assertEqual((0xA153, box), (p.word(PLAYER+32), p.word(SHOT+32)))
                # Predict the age-three integer center without moving X or the source.
                reference = fork(p)
                visit(reference, start+3)
                x, y = point(reference, SHOT)
                for dx, dy, hits in (
                    (-width-1, 0, False), (-width, 0, True), (width, 0, True), (width+1, 0, False),
                    (0, top-1, False), (0, top, True), (0, bottom, True), (0, bottom+1, False),
                ):
                    with self.subTest(kind=kind, light=light, left=left, dx=dx, dy=dy):
                        control = fork(p)
                        control.put(PLAYER+5, x+dx, 2)
                        control.put(PLAYER+8, y+dy, 2)
                        control.put(0x1F1D, 0)
                        visit(control, start+3)
                        self.assertEqual(hits, control.byte(PLAYER+39) != p.byte(PLAYER+39))
                        self.assertEqual(hits, 0x08D963 in control.trace)

    def test_beam_can_still_hit_while_blinking_and_on_the_last_visit(self):
        prefix = stage(self.image)
        event = solar(self.image)[1]
        for light in (0, 1):
            for left in (0, 1):
                p = launch(prefix, event, left, light)
                p.put(0x1F1D, 1)
                for age in range(1, 98):
                    p.put(0x1E5D, p.word(SHOT+5)-128, 2)
                    t = birth(7, light)+age
                    if age in (82, 83, 84, 85, 96, 97):
                        with self.subTest(light=light, left=left, age=age):
                            # Reset the player only on this branch. Earlier hits
                            # must not make X invulnerable for the next sample.
                            hit = fork(p)
                            hit.put(PLAYER+5, p.word(SHOT+5)+(-4 if left else 4), 2)
                            hit.put(PLAYER+8, p.word(SHOT+8), 2)
                            hit.put(0x1F1D, 0)
                            visit(hit, t)
                            self.assertIn(0x08D963, hit.trace)
                            self.assertEqual(13 if light else 11, hit.byte(PLAYER+39) & 127)
                            self.assertEqual(0 if age == 97 else 1 if t % 2 else 129, hit.byte(SHOT+14))
                            self.assertEqual(age < 97 and t % 2 == 0, 0x00D859 in hit.trace)
                    visit(p, t)

    def test_age_one_setup_then_terrain_contact_visibility_and_retirement(self):
        for trial, run in solar_flight_runs(self.image):
            with self.subTest(trial=trial):
                if trial[0] == 8:
                    self._seeker(trial, *run)
                else:
                    self._beam(trial, *run)

    def _seeker(self, trial, rows, samples, reads, state):
        _, left, light, mode = trial
        data = b"".join(struct.pack("<7i", *r[2:7], r[8], int(bool(r[9] and s.flags & 128)))
                        for r, s in zip(rows, samples, strict=True))
        self.assertEqual(hashlib.sha256(data).hexdigest().upper(), SEEKER_DIGESTS[left, light, mode])
        setup = state[1]
        self.assertEqual((setup.word(SHOT+32), setup.word(SHOT+55), setup.byte(SHOT+61)), (0xDEAC, BODY, 200))
        self.assertEqual((setup.byte(SHOT+11), rows[0][10], rows[0][4], rows[0][6]),
                         (8, 0x1800, -1024, 26) if left else (255, 0x0800, 1024, 32))
        self.assertEqual(0x02D839 in setup.trace, bool(left))
        self.assertEqual(rows[1][4], -384 if left else 384)
        self.assertEqual([r[0] for r, s in zip(rows, samples) if 0x02D88D in s.route],
                         [r[0] for r in rows[1:] if not (r[1] & 3)])
        expected = [(r[0], pc, (r[10] >> 8)*4, 6, 16, 8)
                    for r in rows[1:] for pc in (0x02D8C7, 0x02D8CD)]
        self.assertEqual(reads, expected)
        for r, s in zip(rows[1:], samples[1:]):
            offset = 4*(r[10] >> 8)
            self.assertEqual(r[4:6], [signed(setup.word(0x06F224+offset)), -signed(setup.word(0x06F226+offset))])
            self.assertEqual(s.terrain[0][:2], tuple(a//256 for a in rows[r[0]-2][2:4]))
        n = len(rows)
        self.assertEqual(n, 29 if not mode else 72 if left else 201)
        self.assertEqual([r[9] for r in rows], [1]*(n-1)+[0])
        self.assertEqual([r[7] for r in rows], [2]*n)
        self.assertEqual([r[8] for r in rows], [16]*(n-1)+[16 if mode else 14])
        last = samples[-1]
        if not mode:
            self.assertEqual((last.remaining, last.route), (173, (0x02D8E1, 0x02D8F5, 0x08D963, 0x02D90C)))
        elif left:
            self.assertEqual((last.terrain, last.remaining, last.route), ([(799, 897, 59)], 130, (0x02D88D, 0x02D90C)))
            self.assertEqual(rows[-1][2:4], rows[-2][2:4])
        else:
            self.assertEqual({i[2] for i in reads}, set(range(0, 128, 4)))
            self.assertEqual([s.remaining for s in samples], list(range(200, -1, -1)))
            self.assertEqual((last.seeker_count, last.route[-3:]), (1, (0x00D859, 0x02D905, 0x02D90C)))
            if light == 0:
                self.assertEqual((samples[75].raw_heading, rows[75][10]), (0xFFC0, 0x1FC0))
        self.assertEqual((state[n].word(SHOT), state[n].byte(BODY+62)), (0x0401, 1))
        self.assertEqual((state[n+1].word(SHOT), state[n+1].byte(BODY+62)), (0, 0))
        self.assertIn(0x02D91B, state[n+1].trace)

    def _beam(self, trial, rows, samples, reads, state):
        _, left, light, mode = trial
        sign = -1 if left else 1
        setup = state[1]
        self.assertEqual(reads, [(1, pc, 2*light, 6, 16 if pc == 0x04CE3A else 8, 8)
                                 for pc in (0x04CE26, 0x04CE2F, 0x04CE3A)])
        self.assertEqual((setup.word(SHOT+32), setup.byte(SHOT+39), setup.byte(SHOT+55)),
                         (0xDE98 if light else 0xDEA2, 255, 96))
        power = 3 if light else 5
        self.assertEqual({r[7] for r in rows}, {power})
        # Assembly $15. Script 8 retains 18. Script 9 orders 19,21,20,22
        # with distinct durations and jumps back from $2F:B10B.
        cycle = [18] if light else [19]*4 + [21] + [20]*4 + [22]
        self.assertEqual([cycle[i % len(cycle)] for i in range(len(rows))], [row[6] for row in rows])
        self.assertEqual([r[0] for r, s in zip(rows, samples) if 0x08D963 in s.route],
                         [] if mode else [11 if light else 9])
        n = 97 if mode == 2 else 48 + left
        self.assertEqual(len(rows), n)
        self.assertEqual([r[9] for r in rows], [1]*(n-1)+[0])
        self.assertEqual(rows[-1][8], 16 if mode else 16-power)
        self.assertEqual((state[n].word(SHOT), state[n].byte(SHOT+55)), (0, 0 if mode == 2 else 50-left))
        moves = n-1 if mode == 2 else n-2
        self.assertEqual([r[2]//256 for r in rows],
                         [1032 + sign*(8+4*min(k, moves)) for k in range(n)])
        if mode != 2:
            self.assertEqual(samples[-1].route, (0x04CE75, 0x00DB67))
            return
        self.assertEqual([s.remaining for s in samples], list(range(96, -1, -1)))
        for r, s in zip(rows[1:-1], samples[1:-1]):
            skip = s.remaining < 16 and bool(r[1] & 1)
            self.assertEqual((s.flags, s.beam_count), (1, 0) if skip else (129, 1))
            self.assertEqual(s.route, (0x04CE52, 0x04CE56, 0x04CE61)
                             + ((0x04CE74,) if skip else (0x04CE70, 0x00D859)))
        self.assertEqual(samples[-1].route, (0x04CE52, 0x04CE56, 0x04CE61, 0x04CE75, 0x00DB67))

    def test_seeker_range_test_is_after_movement_and_skips_the_effect(self):
        p = launch(stage(self.image), solar(self.image)[0], False, 0)
        visit(p, 213)
        self.assertEqual(point(p, SHOT), (916, 883))
        for dx, dy in [(x, 0) for x in (-65, -64, 319, 320)] + [(0, y) for y in (-65, -64, 287, 288)]:
            q = fork(p)
            q.put(0x1E5D, 917-dx, 2)
            q.put(0x1E60, 883-dy, 2)
            visit(q, 214)
            inside = -64 <= dx < 320 and -64 <= dy < 288
            self.assertEqual(point(q, SHOT), (917, 883))
            self.assertEqual((q.byte(SHOT+1), q.byte(SHOT+61)), (2, 199) if inside else (4, 200))
            self.assertEqual(0x02D910 in q.trace, not inside)
            self.assertNotIn(0x02D90C, q.trace)
            if not inside:
                # Deliberately replace the owner before the deferred free.
                q.put(BODY+10, 0x17)
                q.put(BODY+62, 0)
                visit(q, 215)
                self.assertEqual((q.byte(BODY+10), q.byte(BODY+62), q.word(SHOT)), (0x17, 255, 0))

    def test_buster_controls_and_one_charged_chain_across_two_seekers_and_the_body(self):
        start = launch(stage(self.image), solar(self.image)[0], False, 0)
        for request, weapon, hit, damage in ((2, 1, 13, 5), (4, 3, 12, 8)):
            p = fork(start)
            counterfire(p, self.image, 0, request)
            records = []
            for age in range(1, 16):
                reads, results = counter_visit(p, age)
                records.extend((age, *r) for r in reads)
                if age == hit:
                    self.assertEqual((results, p.word(SHOT), p.byte(BODY+62)), ([255], 0x0401, 1))
                if age == hit+1:
                    self.assertEqual((p.word(SHOT), p.byte(BODY+62)), (0, 0))
            self.assertEqual(records[0], (hit, SHOT, WEAPON, 3, weapon, 0x06F4C8+weapon, 2, 8, 16))
            self.assertEqual(p.byte(records[0][5]), damage)
            self.assertEqual([r[:2] for r in records[1:]], [(14, BODY)] if request == 4 else [])
        p = fork(start)
        counterfire(p, self.image, 12, 4)
        records, states = [], {}
        for age in range(1, 38):
            reads, results = counter_visit(p, age)
            records.extend((age, *r) for r in reads)
            # $1F35 changes during initialization. The first pass creates
            # the chain and the late one visits it after the receivers.
            self.assertEqual(p.byte(0x1F35), 0 if age < 3 else 255)
            sequence = [pc for pc in p.trace if pc in (0x00D0F0, 0x00D15A, 0x00CFA1, 0x00D1C1)]
            visits = ([0x00D0F0] if age == 3 else []) + [0x00D15A, 0x00CFA1, 0x00D1C1]
            self.assertEqual(sequence, visits + ([0x00D0F0] if age >= 3 else []))
            if age in (18, 23):
                self.assertEqual((results, p.byte(SHOT+39)), ([1], 129))
                self.assertIn(0x02D8F3, p.trace)
            if age in (19, 24):
                self.assertEqual((results, p.byte(SHOT+39)), ([255], 128))
            if age in (19, 20, 21, 24, 25):
                states[age] = fork(p)
        self.assertEqual([(r[0], r[1], r[6]) for r in records],
                         [(18, SHOT, 2), (19, SHOT, 1), (23, SHOT, 2), (24, SHOT, 1)]
                         + [(t, BODY, hp) for t, hp in zip((24, 25, 26, 27, 28, 29, 36, 37), range(8, 0, -1))])
        self.assertEqual({(*r[2:6], *r[7:]) for r in records}, {(WEAPON, 3, 21, 0x06F4DD, 8, 16)})
        self.assertEqual(p.byte(0x06F4DD), 1)
        order = (0x02D91B, 0x00DB67, 0x07B126, 0x07B147, 0x07B183)
        self.assertEqual([pc for pc in states[20].trace if pc in order], list(order))
        self.assertEqual([(s.word(SHOT), s.byte(BODY+62)) for s in states.values()],
                         [(0x0401, 1), (1, 1), (0x0201, 1), (0x0401, 1), (0, 0)])
        self.assertEqual([point(states[t], SHOT) for t in (19, 20, 21)], [(942, 880), (916, 883), (916, 883)])
        self.assertEqual([(states[t].byte(SHOT+4), states[t].byte(SHOT+7)) for t in (19, 20, 21)], [(160, 24)]*3)
        self.assertEqual((p.byte(BODY+39), p.byte(BODY+1), p.byte(BODY+2)), (128, 4, 0))


if __name__ == "__main__":
    unittest.main()
