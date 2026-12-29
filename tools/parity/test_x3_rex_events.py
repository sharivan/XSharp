"""REX-2000 ($51) and its three timed $3E records, X3 USA.

Run with --complete to follow an uninterrupted enemy-only history through
the timeout. Camera and player inputs are supplied. Only the normal enemy
sweep runs after admission. Projectile allocations accumulate until full.
Commands are identified at the CPU ring, without audio or device output.
"""
from copy import deepcopy
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_placements import DIRECTORIES, decode_directory
from native_probe import C, N, V, Z, Probe


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")
BODY = 0x0D18
COMPANION = BODY + 64
TIMERS = (0x0D98, 0x0DD8, 0x0E18)


def marker(image, reserve_first=False):
    """Move right across the column containing event 45 in stage $0A."""
    event = decode_directory(image, DIRECTORIES["X3"])[10][2][45]
    if (event.address, event.column, event.kind, event.selector, event.parameter,
            event.x, event.y, event.flags) != (0x3CF34A, 84, 3, 0x51, 0, 2688, 672, 4):
        raise AssertionError(event)
    p = Probe(image, db=6)
    p.put(0x1FAE, 10)
    p.run(0x00DD75, limit=55000)
    for a, v in ((0x1E5D, 2432), (0x1E7A, 2431), (0x1E60, 512), (0x1E7C, 512),
                 (0x09D8, 0x0201), (0x09DD, 2576), (0x09E0, 671), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    for a, v in ((0x4210, 0x82), (0x09FF, 32), (0x1FD2, 32), (0x0A03, 4)):
        p.put(a, v)
    if reserve_first:
        p.put(BODY + 1, 1)
    p.run(0x00DE3A, limit=4400)
    at = COMPANION if reserve_first else BODY
    if any(pc not in p.trace for pc in (0x00DED3, 0x02D8A7)) or 0x3CCA25 in p.trace:
        raise AssertionError("Expected admission before the enemy sweep")
    if [p.word(at + k) for k in (0, 5, 8, 10, 12)] != [1, 2688, 672, 0x51, 0xFAE3]:
        raise AssertionError("Unexpected marker fields")
    return p


def sweep(p, t, x=2576):
    """Scroll one pixel per visit through t224. Keep X clear except in the fork."""
    if t:
        p.put(0x1E7A, p.word(0x1E5D), 2)
    p.put(0x1E5D, min(2656, 2432 + t), 2)
    p.put(0x09DD, x, 2)
    p.run(0x00DCC0, limit=24000)
    if (p.pc, p.m, p.ix, p.db) != (0x00DCE1, 8, 8, 6):
        raise AssertionError(f"Incomplete enemy sweep at t{t}")


def written(p, address):
    return [v for a, v in p.writes if a & 0xFFFF == address]


def commands(p):
    return [v for a, v in p.writes if 0x0609A2 <= a <= 0x0609C0 and a % 2 == 0]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class RexEvents(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_marker_cache_and_command_ring_wrap(self):
        # Direct JSR target, all four masks and all other marker bits set.
        # The $30 combination is a synthetic case for bit priority.
        for old in (0, 0x10, 0x20, 0x30):
            for masked in (0, 0x10, 0x20, 0x30):
                p = Probe(self.image, d=BODY, db=6, a=0xF500, x=0x67, y=0x2D, p=V)
                p.put(BODY + 0x36, old)
                p.put(BODY + 15, 0xCF | masked)
                p.put(0x09D3, 30)
                p.run(0x3CCD75)
                send = old != masked and masked != 0
                self.assertEqual(commands(p), [0x32 if masked == 0x20 else 0x33] if send else [])
                self.assertEqual(0x3CCD85 in p.trace, send and masked == 0x20)
                self.assertEqual(0x3CCD89 in p.trace, send and masked != 0x20)
                self.assertEqual(written(p, 0x09C1), [0] if send else [])
                self.assertEqual(written(p, 0x09D3), [0] if send else [])
                self.assertEqual(written(p, BODY + 0x36), [masked] if old != masked else [])
                self.assertEqual((p.a, p.x, p.y, p.m, p.ix, p.d, p.db),
                                 (0xF500 | masked, 0x67, 0x2D, 8, 8, BODY, 6))
                flags = V | (C if masked >= old else 0) | (Z if old == masked or not masked else 0)
                self.assertEqual(p.p & (V | N | C | Z), flags)

    def test_room_capacity_controls_timer_creation_and_initial_publication(self):
        first = marker(self.image)
        for free in range(5):
            p = deepcopy(first)
            # A nonzero high byte reserves the record without dispatching it.
            for a in range(COMPANION + free * 64, 0x10D8, 64):
                p.put(a + 1, 1)
            sweep(p, 0)
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 26)),
                             (2720, 672, 0xFF80))
            self.assertEqual((p.byte(BODY + 39), p.byte(0x1F57), p.byte(0x0A7B)), (32, 2, 0x9E))
            self.assertEqual(p.trace.count(0x3CCE35), 1)
            self.assertEqual(p.trace.count(0x3CB4D2), 3 if free else 0)
            self.assertEqual(p.trace.count(0x3CB3C5), max(0, free - 1))
            self.assertEqual(written(p, 0x1F58), [9] * max(0, free - 1))
            self.assertEqual(p.byte(0x1F58), 9 if free >= 2 else 0)
            if free:
                self.assertEqual((p.word(COMPANION + 10), p.byte(COMPANION + 39)), (0x3E, 48))
            for i, a in enumerate(TIMERS[:max(0, free - 1)], 1):
                self.assertEqual([p.word(a + k) for k in (0, 2, 5, 8, 10, 52, 62)],
                                 [0x0201, 2, 2496 + i * 160, 552, 0x3E | i << 8, 300, COMPANION])
            if free >= 2:
                self.assertEqual(p.word(COMPANION + 62), TIMERS[free - 2])
            for a in range(COMPANION + free * 64, 0x10D8, 64):
                p.put(a + 1, 0)
            sweep(p, 1)
            self.assertNotIn(0x3CCE35, p.trace)
            self.assertNotIn(0x3CB4D2, p.trace)
            self.assertEqual(p.trace.count(0x3CB482), max(0, free - 1))

        # Allow an earlier slot only between marker admission and the body scan.
        # The parent waits one visit, then its three later children run in order.
        p = marker(self.image, reserve_first=True)
        p.put(BODY + 1, 0)
        sweep(p, 0)
        self.assertEqual((p.word(BODY), p.word(BODY + 10), p.word(COMPANION + 10)), (1, 0x3E, 0x51))
        self.assertNotIn(0x3CB369, p.trace)
        self.assertEqual(p.byte(0x1F58), 0)
        sweep(p, 1)
        self.assertLess(p.trace.index(0x3CB369), p.trace.index(0x3CCA25))
        self.assertLess(p.trace.index(0x3CCA25), p.trace.index(0x3CB3C5))
        self.assertEqual(written(p, 0x1F58), [9, 9, 9])

    def test_approach_commands_and_handoff_then_shortened_timer_controls(self):
        p = marker(self.image)
        posted = {}
        for t in range(108):
            before = p.byte(BODY + 15)
            sweep(p, t)
            if commands(p):
                posted[t] = (before, commands(p))
            if 1 <= t <= 107:
                self.assertEqual(p.word(BODY + 5) * 256 + p.byte(BODY + 4), 2720 * 256 - 128 * t)
                self.assertLess(p.trace.index(0x3CCD75), p.trace.index(0x3CCAD4))
                self.assertEqual(p.byte(BODY + 0x36), before & 0x30)
            if t in (0, 40, 64):
                self.assertEqual((p.byte(BODY + 15), p.byte(BODY + 19)), (0x25 if t == 40 else 0x10, 8))
            self.assertEqual(p.word(BODY + 2), 4 if t == 107 else 2)
        self.assertEqual(posted, {41: (0x25, [0x32]), 65: (0x10, [0x33]), 105: (0x25, [0x32])})
        self.assertEqual((p.word(0x1E5D), p.word(BODY + 5)), (2539, 2666))
        alternate = deepcopy(p)
        alternate.put(0x1FB2, 0x40)
        sweep(alternate, 108)
        self.assertIn(0x04D1EF, alternate.trace)
        self.assertNotIn(0x04DC97, alternate.trace)
        self.assertEqual((alternate.word(0x0CD4), alternate.byte(0x1F54)), (0, 2))
        sweep(p, 108)
        self.assertIn(0x04DC97, p.trace)
        self.assertEqual((p.word(0x0CD4), p.byte(0x1F54)), (BODY, 2))
        sweep(p, 109)
        self.assertEqual((p.word(BODY + 2), p.word(0x1E70)), (0x0200, 2656))

        # Shortened expiry tests. The complete run below reaches the same
        # decision without setting either countdown or publication byte.
        p.put(0x1F58, 4)
        for a in TIMERS:
            p.put(a + 0x36, 4)
        for t in (110, 111):
            for a in TIMERS:
                p.put(a + 0x34, 1, 2)
            sweep(p, t)
            self.assertEqual(0x3CCB44 in p.trace, t == 110)
            self.assertEqual(0x3CCB9C in p.trace, t == 110)
            self.assertIn(0x3CCB47, p.trace)
            self.assertNotIn(0x3CCB74, p.trace)
            self.assertLess(p.trace.index(0x3CCB47), p.trace.index(0x3CB4B9))
            self.assertEqual(written(p, 0x1F58), [113 - t] * 3)
            self.assertEqual(commands(p), [0x49] * 3)
            self.assertEqual((p.word(BODY + 5), p.byte(BODY + 19)), (2667, 6))
        sweep(p, 112)
        self.assertIn(0x3CCB74, p.trace)
        self.assertEqual((p.word(BODY), p.byte(BODY + 39), p.byte(0x1F54)), (0x0401, 32, 4))

    def test_isolated_unsigned_equality_and_one_attempt_on_a_full_pool(self):
        # Direct substate call. No prior solid correction in this control.
        for x in (2847, 2848, 2849):
            p = Probe(self.image, db=6, d=BODY)
            p.put(BODY + 5, 2848, 2)
            p.put(BODY + 22, 0x86)
            p.put(BODY + 15, 0x80)
            p.put(BODY + 60, 1)
            p.put(0x09DD, x, 2)
            p.run(0x3CCC19)
            self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 57)), (2, 120) if x < 2848 else (10, 4))
            self.assertEqual(p.byte(BODY + 60), 0)
        for full in (False, True):
            p = Probe(self.image, db=6, d=BODY)
            p.put(BODY + 15, 0x40)
            for at in range(0x1318, 0x1518 if full else 0x14D8, 64):
                p.put(at + 1, 1)
            p.run(0x3CCC19)
            self.assertEqual(commands(p), [0x51])
            self.assertEqual(p.byte(BODY + 60), 1)
            self.assertEqual(0x3CCE13 in p.trace, not full)
            self.assertEqual(p.byte(0x14D8), int(not full))
            if not full:
                self.assertEqual((p.byte(0x14E2), p.word(0x150E), p.byte(0x1512)), (0x29, BODY, 2))
            p.put(0x1319, 0)
            p.run(0x3CCC19)
            self.assertEqual(commands(p), [])
            self.assertNotIn(0x02D8DE, p.trace)
            self.assertEqual(p.byte(0x1318), 0)

    def test_gate_destruction_and_quiet_retirement(self):
        initial = marker(self.image)
        sweep(initial, 0)
        for quiet in (False, True):
            p = deepcopy(initial)
            p.put(0x1E5D, 0x0B60, 2)
            p.put(BODY, 0, 2)
            p.put(COMPANION + 1, 4)
            p.put(COMPANION + 2, 4 if quiet else 0)
            p.run(0x00DCC0, limit=20000)
            self.assertEqual(p.byte(COMPANION), 0)
            count = 0 if quiet else 4
            self.assertEqual(p.trace.count(0x02D96D), count)
            self.assertEqual(p.trace.count(0x04D6AE), count)
            self.assertEqual(commands(p), [0x23] * count)
            # The body's older $29 occupies $1818 in both cases.
            slots = range(0x1838, 0x1938, 32)
            self.assertEqual([p.word(a + 10) for a in slots if p.byte(a)],
                             [] if quiet else [0x12B, 0x22B, 0x32B, 0x42B] + [0x502] * 4)
            p.run(0x00DB07, limit=20000)
            if not quiet:
                self.assertEqual([p.byte(a + 23) & 127 for a in slots],
                                 [3, 4, 5, 6, 5, 5, 5, 5])
                self.assertEqual([(p.word(a + 5), p.word(a + 8)) for a in slots[4:]],
                                 [(3008, 664), (3040, 676), (3004, 688), (3048, 696)])

    def test_projectile_flight_and_steering_budget(self):
        shot = 0x1318
        for guided in (False, True):
            p = Probe(self.image, d=BODY, db=6)
            for addr, value in ((BODY, 0x0201), (BODY + 5, 2848), (BODY + 8, 672),
                                (0x1E5D, 2656), (0x1E60, 512), (0x09DD, 2576),
                                (0x09E0, 671), (0x09F8, 0xB404)):
                p.put(addr, value, 2)
            for addr, value in ((BODY + 22, 0x86), (BODY + 56, 0x29), (0x1F54, 2),
                                (0x09FF, 32), (0x1FD2, 32), (0x4210, 0x82)):
                p.put(addr, value)
            p.run(0x3CCE01 if guided else 0x3CCDE4)
            self.assertEqual((p.word(shot), p.byte(shot + 58), p.word(shot + 54)),
                             (1, 2 if guided else 0, BODY))
            self.assertEqual(p.byte(0x1822), 0 if guided else 0x10)
            fields = (1, 4, 5, 6, 7, 8, 9, 15, 19, 23, 26, 27, 28, 29, 56, 57, 59)
            output = bytearray()
            visits = 244 if guided else 27
            for t in range(visits + 1):
                p.d = shot
                p.put(0x09CC, t & 255)
                p.run(0x08B5F2, limit=6000)
                self.assertEqual(0x02E1B6 in p.trace, guided and t > 0 and t % 8 == 0)
                if guided and t == 8:
                    self.assertEqual((p.word(0x181D), p.word(0x1820)), (2878, 633))
                self.assertEqual(bool(p.byte(shot)), t < visits)
                if t < visits:
                    output.extend(p.byte(shot + i) for i in fields)
            self.assertEqual(0x04D6E0 in p.trace, guided)
            expected = ("297d82fa294c85cc847d8d75732b9fc85bd7e61580ec8f0a0675f90730cdea4c"
                        if guided else "0a5add39c74b0efe9f102812547980288247630f796d438f41989c12f8c77c54")
            self.assertEqual(sha256(output).hexdigest(), expected)

    @staticmethod
    def body_sample(p):
        # RexControlTests reads the same body fields while it owns
        # the slot. Include launch attempts even on allocation failure.
        fields = (1, 2, 3, 4, 5, 6, 8, 9, 15, 19, 20, 21, 23, 26, 27, 54, 55, 57, 59, 60)
        sample = bytearray(p.byte(BODY + i) for i in fields)
        sample[12] &= 0x7F  # Image number only.
        sample.append(int(0x02D8DE in p.trace))
        for timer in TIMERS:
            sample.extend(p.byte(timer + i) for i in (5, 6, 8, 9, 52, 53, 54))
        sample.append(p.byte(0x1F58))
        return sample

    if COMPLETE:
        def test_enemy_only_path_to_last_body_visit_and_attack_choices(self):
            p = marker(self.image)
            p.put(0x1E6E, 0x0900, 2)
            p.put(0x1E70, 0x0A60, 2)
            timer_updates, attempts, admitted = [], [], []
            digest = sha256()
            for t in range(2223):
                sweep(p, t)
                if t < 2222:
                    digest.update(self.body_sample(p))
                if t == 1200:
                    self.assertEqual(digest.hexdigest(),
                                     "b962a6aae30fbb1ca202d95a0174d11850a64019849eef9fb70b2352e1ee11a7")
                writes = written(p, 0x1F58)
                if writes:
                    timer_updates.append((t, writes))
                self.assertEqual(p.byte(0x1F58), 9 - t // 300)
                if t and not t % 300:
                    self.assertEqual(commands(p), [0x49] * 3)
                    self.assertLess(p.trace.index(0x3CCB47), p.trace.index(0x3CB4B9))
                    self.assertEqual([p.word(a + 0x34) for a in TIMERS], [300] * 3)
                if t <= 664 and 0x02D8DE in p.trace:
                    attempts.append(t)
                    if 0x3CCE13 in p.trace:
                        admitted.append(t)
                if t == 483:
                    self.assertEqual((p.word(BODY + 5), p.byte(BODY + 15)), (2848, 0x80))
                    # Direct equality would pick four cycles. With normal
                    # solids and Y=671 the centered sample is pushed left.
                    for requested, resolved, timer in ((2847, 2841, 120), (2848, 2842, 120),
                                                        (2849, 2855, 4), (2952, 2952, 4)):
                        q = deepcopy(p)
                        sweep(q, 484, requested)
                        self.assertLess(q.trace.index(0x3CCB37), q.trace.index(0x3CCC34))
                        self.assertEqual((q.word(0x09DD), q.byte(BODY + 57)), (resolved, timer))
                    # Continue the last right-side case. Only the initial
                    # branch sample changes, then return to x=2576.
                    shots = []
                    for tick in range(485, 549):
                        sweep(q, tick)
                        if 0x3CCCD4 in q.trace:
                            self.assertIn(0x3CCE13, q.trace)
                            shots.append((tick, q.byte(BODY + 57)))
                    self.assertEqual(shots, [(496, 4), (512, 3), (528, 2), (544, 1)])
                    self.assertEqual(q.word(BODY + 2), 0)
                if t in (484, 508, 628, 652, 664):
                    self.assertEqual((p.word(BODY + 2), p.byte(BODY + 57)),
                                     {484: (0x0202, 120), 508: (0x0402, 120), 628: (0x0602, 0),
                                      652: (0x0802, 0), 664: (0, 0)}[t])
                if t == 660:
                    self.assertIn(0x02D8F5, p.trace)
                    self.assertNotIn(0x3CCE13, p.trace)
                    self.assertEqual((p.byte(BODY + 60), commands(p)), (1, [0x51]))
                if 1800 <= t <= 2100:
                    self.assertEqual(0x3CCB44 in p.trace, t == 1800)
                    self.assertEqual(0x3CCB9C in p.trace, t == 1800)
                    self.assertIn(0x3CCB47, p.trace)
                    self.assertNotIn(0x3CCB74, p.trace)
                    self.assertEqual((p.word(BODY + 5), p.byte(BODY + 15), p.byte(BODY + 19)),
                                     (2794, 0x25, 4))
                if t == 2101:
                    self.assertIn(0x3CCB74, p.trace)
                    self.assertEqual((p.word(BODY), p.byte(BODY + 39)), (0x0401, 32))
                if 2102 <= t < 2222:
                    self.assertEqual((p.byte(BODY + 59), p.byte(BODY + 57)), (2, 2222 - t))
            self.assertEqual(digest.hexdigest(),
                             "e56a1a2cd02cddfa45fd4390d07ba1694f66c53879e25d7364c49ff97515ba0c")
            self.assertEqual(timer_updates, [(300 * i, [9 - i] * 3) for i in range(8)])
            self.assertEqual(attempts, [480, *range(516, 613, 16), 660])
            self.assertEqual(admitted, attempts[:-1])
            self.assertIn(0x3CCD5E, p.trace)
            self.assertEqual((p.word(BODY), p.word(0x1E6E), p.word(0x1E70)), (0, 0x0900, 0x0B60))
            self.assertEqual([p.word(a) for a in (COMPANION, *TIMERS)], [0x0201] * 4)


if __name__ == "__main__":
    unittest.main()
