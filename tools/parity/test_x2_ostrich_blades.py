"""X2 USA Overdrive Ostrich. Stage-seven checkpoint, two attacks and projectile reuse.

Only the long test runs the stage. The shorter tests state their prepared slots,
contact controls or constrained command inputs. All report actor visits.
"""

from contextlib import contextmanager
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_cx4_bridge import SynchronousMath
from native_cx4_polar import component
import native_layouts as layouts
from native_probe import M, X, Probe
from test_x2_bank01_pickups import foreground
from test_x2_bank07_snail_entry import _RoomLoader
from test_x2_bank08_ostrich_hop import _dispatch
from test_x2_bank29_serges import Sine
from test_x2_boss_victory import BODY, clear_queues
from test_x2_crab_rematch import play, run, start, world
from test_x2_ostrich_volley import PROJECTILES, volley_decision


FIRST = PROJECTILES[0]
COLUMNS = (-112, -60, -8, 44, 96)
FRACTIONS = ((2, 161), (0, 0), (0, 128), (0, 0), (0, 0))


class StageLoader(_RoomLoader):
    def run(self, pc, **kwargs):
        if pc == 0x80F8:
            kwargs["limit"] = 360000
        super().run(pc, **kwargs)


def checkpoint(image):
    """Prepare CP3 before level load. Return before the first normal $D2=4 pass."""
    p = foreground(image, 7)
    p.run(0x801A, stop={0x8047}, limit=4000)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[7]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    # Unmodelled transformation and presentation results.
    for address in range(0x6000, 0x6630):
        p.put(address, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x63D4, 2)
    p.put(0x1FAD, 7)
    p.put(0xD0, 2)
    p.keys, p.requests = [], []
    run(p, 0x972A, limit=50000)
    p.put(0x1FB4, 3)
    start(p)
    return p


@contextmanager
def blade_math(p):
    """Supply only the observed divide result and the launched page-two command.

    The shared stage harness owns the write observer. Replay each single
    projectile's command on the first result read, before the CPU uses it.
    """
    bridge = SynchronousMath(p.image, Sine())
    source = p.byte
    divisions, retired = [], []

    def observe(addr):
        if (addr == 0x13A9 and p.x == 0x1398 and p.trace[-1] == 0xD43F
                and not source(0x1398)):
            retired.append((source(0x09CC), source(0x13A6), source(0x13AF) & 127))
        if addr == 0x064214 and p.trace[-1] == 0x08EF3E:
            (a, lo), (b, hi), (c, divisor) = p.writes[-3:]
            if (a, b, c, divisor) != (0x064204, 0x064205, 0x064206, 48):
                raise AssertionError("Unexpected denominator or writer")
            quotient = (lo + 256 * hi) // divisor
            divisions.append((lo, hi, divisor, quotient))
            p.put(0x4214, quotient, 2)
        if addr == 0x067F86 and p.trace[-1] == 0x08FD2B:
            requests = 0
            for bus, value in p.writes:
                register = p._address(bus)
                if register == 0x7F4F and value == 0x10:
                    bridge.execute(p, value)
                    requests += 1
                elif register is not None and 0x7F40 <= register < 0x8000:
                    bridge.write(register, value)
            if requests != 1:
                raise AssertionError("Expected one primary shot command per pass")
        return source(addr)

    p.byte = observe
    try:
        yield divisions, bridge.calls, retired
    finally:
        del p.byte


def slot(p, d):
    return (p.word(d), 256 * p.word(d + 5) + p.byte(d + 4), 256 * p.word(d + 8) + p.byte(d + 7),
            p.byte(d + 23) & 127, p.byte(d + 19), p.byte(d + 14), p.byte(d + 17), p.byte(d + 2))


def header(p):
    return tuple(p.word(d) for d in PROJECTILES)


def projectile_turn(p):
    p.d = 0
    p.p |= M | X
    clear_queues(p)
    p.run(0xD15A, limit=6500)


def release(p, single=False):
    p.d = BODY
    p.p |= M | X
    p.run(0x08F55A if single else 0x08F594, limit=1500)


def reuse_samples(image, *, clean=False, visits=16):
    """Short reproduction of t1108. Supply only integer origins and the measured slot residues."""
    p = Probe(image, db=6, d=BODY)
    p.put(BODY + 5, 5953, 2)
    p.put(BODY + 8, 833, 2)
    p.put(BODY + 17, 0x29)
    for a, value in ((0x09DD, 5944), (0x09E0, 939), (0x1E5D, 5880), (0x1E60, 792)):
        p.put(a, value, 2)
    if not clean:
        for d, (fx, fy) in zip(PROJECTILES, FRACTIONS):
            p.put(d + 4, fx)
            p.put(d + 7, fy)
    release(p)
    rows = []
    for _ in range(visits):
        projectile_turn(p)
        rows.append(tuple(slot(p, d) for d in PROJECTILES[:5]))
    return rows


def emitted(image, *, right=True, single=True):
    """Stand at (5128,600) facing either direction and request a real slot."""
    p = Probe(image, db=6, d=BODY)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    for a, n in ((0x1E5D, 5000), (0x1E60, 500), (BODY + 5, 5128), (BODY + 8, 600),
                 (0x09DD, 5128), (0x09E0, 500)):
        p.put(a, n, 2)
    p.put(BODY + 17, 0x69 if right else 0x29)
    release(p, single)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2OstrichBlades(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_neutral_checkpoint_three_reuses_the_single_and_the_impacted_volley_slot(self):
        p = checkpoint(self.image)
        self.assertEqual(world(p), (6120, 792, 6056, 792))
        self.assertEqual(p.byte(0x1FB4), 3)
        for _ in range(26):
            play(p)
        self.assertEqual((p.word(BODY + 10), p.word(0x40), p.word(0x42)), (0x35, 0x0101, 0xAD38))
        loader = StageLoader(p, lambda _: play(p))
        self.assertEqual((len(loader.polls), p.byte(0x40), p.byte(0x09CC)), (14, 0, 39))
        choices, releases, visits, hp, slots, motion = [], [], [], [], {}, []
        with blade_math(p) as (divisions, commands, retired):
            for t in range(39, 1173):
                play(p)
                self.assertEqual((p.byte(0x09CC), p.byte(0xD2)), ((t + 1) & 255, 4), t)
                if t == 483:
                    self.assertIn(0x08E91A, p.trace)
                if 0x08EA6D in p.trace:
                    choices.append((t, p.word(BODY + 2), p.word(0x09D6), *world(p)))
                if 0x08F594 in p.trace or 0x08F55A in p.trace:
                    releases.append((t, p.trace.count(0xDB1C), header(p)))
                if 0x08FB06 in p.trace:
                    visits.append((t, p.trace.count(0x08FB06)))
                if 0x08FD0D in p.trace:
                    motion.append((t, p.byte(FIRST + 2), p.word(FIRST + 55), p.word(FIRST + 57)))
                if not hp or (p.byte(0x09FF) & 127) != hp[-1][1]:
                    hp.append((t, p.byte(0x09FF) & 127))
                if t in (802, 803, 812, 842, 852, 859, 974, 975, 981, 1011, 1108, 1172) or 1109 <= t <= 1124:
                    slots[t] = tuple(slot(p, d) for d in PROJECTILES[:5])
                if t == 842:
                    self.assertIn(0x08FCFA, p.trace)
                if t == 1108:
                    self.assertLess(p.trace.index(0xD15A), p.trace.index(0x08F594))
        self.assertEqual(choices, [(694, 10, 23022, 5944, 939, 5880, 792),
                                   (911, 8, 11192, 5960, 945, 5880, 792),
                                   (1018, 10, 30062, 5944, 939, 5880, 792)])
        self.assertEqual(divisions, [(0, 89, 48, 474), (0, 22, 48, 117)])
        self.assertEqual(releases, [(802, 5, (1,) * 5 + (0,) * 3), (974, 1, (1,) + (0,) * 7),
                                    (1108, 5, (1,) * 5 + (0,) * 3)])
        self.assertEqual(visits, [(t, 5 if t <= 852 else 4) for t in range(803, 860)] +
                         [(t, 1) for t in range(975, 1012)] + [(t, 5) for t in range(1109, 1173)])
        self.assertEqual([v for t, v in hp], [16, 12, 10, 6, 2])
        self.assertIn((842, 10), hp)
        self.assertEqual({s[:3] for s in slots[802]}, {(1, 5912 * 256, 785 * 256)})
        self.assertEqual({s[:5] for s in slots[803]}, {(513, 5912 * 256, 785 * 256, 9, 4)})
        self.assertEqual([s[:3] for s in slots[812]],
                         [(1025, (5944 + dx) * 256, 726 * 256 + 128) for dx in COLUMNS])
        self.assertEqual(slots[842][2][:3], (1537, 5936 * 256, 921 * 256 + 128))
        self.assertEqual(slots[852][2][:3], (0, 5936 * 256, 921 * 256 + 128))
        self.assertEqual((slots[852][2][5], slots[1108][2][5]), (129, 129))
        self.assertEqual(retired, [(85, 129, 20)])
        self.assertEqual({s[0] for s in slots[859]}, {0})
        self.assertEqual(slots[974][0][:3], (1, 5940 * 256, 875 * 256))
        self.assertEqual(slots[975][0][:5], (513, 5940 * 256, 875 * 256, 6, 2))
        self.assertEqual(slots[981][0][:5], (1025, 5940 * 256, 875 * 256, 0, 1))
        self.assertEqual((motion[0], motion[-1], len(commands)), ((982, 0, 208, 1280), (1011, 0, 218, 1309), 30))
        self.assertEqual([call.args for call in commands], [(angle, 640 if t == 982 else 1280 + t - 983)
                         for t, _, angle, _ in motion])
        self.assertEqual(slots[1011][0][:3], (0, 5815 * 256 + 2, 954 * 256 + 161))
        self.assertEqual([s[:3] for s in slots[1108]],
                         [(1, 5950 * 256 + fx, 821 * 256 + fy) for fx, fy in FRACTIONS])
        short = reuse_samples(self.image)
        for dt, sample in enumerate(short, 1):
            self.assertEqual([s[:5] for s in slots[1108 + dt]], [s[:5] for s in sample], dt)
        self.assertEqual([s[2] // 256 for s in slots[1124]], [724, 723, 724, 723, 723])
        self.assertEqual([s[:3] for s in slots[1172]],
                         [(0, (5944 + dx) * 256 + fx, 1035 * 256 + 128 + fy)
                          for dx, (fx, fy) in zip(COLUMNS, FRACTIONS)])

    def test_dispatch_offsets_and_signed_placement_words(self):
        for table, offsets in ((0x08EDD0, (0xEDDE, 0xEE0F, 0xEE27, 0xEE39, 0xEE56, 0xEE79, 0xEE9B)),
                               (0x08FB20, (0xFB26, 0xFB82, 0xFB95)),
                               (0x08FBB5, (0xFBBF, 0xFBCF, 0xFBF2, 0xFC0C, 0xFC2E)),
                               (0x08FC43, (0xFC4B, 0xFC94, 0xFCD5, 0xFD04)), (0x06E0C2, COLUMNS)):
            self.assertEqual(tuple(int.from_bytes(read(self.image, table + i * 2, 2), "little",
                                                 signed=table == 0x06E0C2) for i in range(len(offsets))), offsets)

    def test_single_body_turn_release_marker_and_floor_rest(self):
        for ahead in (False, True):
            p = volley_decision(self.image)
            p.put(0x09D6, 8, 2)
            p.put(0x09DD, 6184 + (80 if ahead else -80), 2)
            drift = 0 if ahead else 18
            transitions, shot, dust = [], [], []
            for t in range(94 + drift):
                row = _dispatch(p, t + 256)
                b = row["after"]
                if b["phase"] != row["before"]["phase"]:
                    transitions.append((t, b["phase"], b["vy"], p.byte(BODY + 19)))
                if 0x08F55A in p.trace:
                    shot.append((t, b["right"], b["vy"], slot(p, FIRST)[:3]))
                if 0x08F503 in p.trace:
                    dust.append(t)
                    self.assertEqual(len(row["draws"]), int(t % 8 == 0))
                if t == 0:
                    self.assertEqual((row["draws"], b["action"]), ((8,), 8))
            self.assertEqual(transitions, ([(1, 4, 1280, 6)] if ahead else [(1, 2, 1280, 6), (20, 4, 1280, 5)]) +
                             [(t + drift, phase, vy, left) for t, phase, vy, left in
                              ((25, 6, 1280, 15), (34, 8, 704, 10), (60, 10, -960, 15),
                               (69, 12, -1536, 7), (93, 0, -1536, 1))])
            self.assertEqual(shot, [(45 + drift, ahead, 0, (1, 256 * (6210 if ahead else 6158), 855 * 256))])
            self.assertEqual(dust, list(range(70 + drift, 94 + drift)))
            self.assertEqual(p.word(BODY + 2), 0)

    def test_five_requests_scan_the_whole_header_even_on_failure(self):
        for count in range(7):
            free = set(PROJECTILES[1:1 + count])
            p = Probe(self.image, db=6, d=BODY)
            for d in PROJECTILES:
                p.put(d, 0 if d in free else 0x0100, 2)
                p.put(d + 2, 0xA55A, 2)
                p.put(d + 4, 161)
                p.put(d + 7, 23)
            release(p)
            admitted = sorted(free)[:5]
            self.assertEqual((p.trace.count(0xDB1C), p.trace.count(0x08F59D), p.byte(0), p.ix),
                             (5, len(admitted), 80, 8))
            for d in PROJECTILES:
                self.assertEqual((p.byte(d + 4), p.byte(d + 7)), (161, 23))
                if d in admitted:
                    self.assertEqual((p.word(d), p.word(d + 10), p.word(d + 2)),
                                     (1, 0x0217 + 4096 * admitted.index(d), 0xA500))
                else:
                    self.assertEqual((p.word(d), p.word(d + 2)), (0 if d in free else 0x100, 0xA55A))

    def test_short_reuse_control_fractions_survive_the_column_write(self):
        for clean in (True, False):
            rows = reuse_samples(self.image, clean=clean)
            for t, row in enumerate(rows, 1):
                for i, (state, x, y, frame, remaining, *_) in enumerate(row):
                    fx, fy = (0, 0) if clean else FRACTIONS[i]
                    self.assertEqual((state, frame, remaining),
                                     (513 if t < 16 else 1025, 9 + (t - 1) // 4, 4 - (t - 1) % 4))
                    self.assertEqual(x, 256 * (5950 if t < 16 else 5944 + COLUMNS[i]) + fx)
                    self.assertEqual(y, 256 * 821 + fy - 1664 * (t - 1))

    def test_rising_and_falling_contacts_precede_both_height_tests(self):
        for rising in (True, False):
            for contact in (0, 1, 128):
                # Supply the return class only. The long route exercises real falling contact.
                p = emitted(self.image, single=False)
                projectile_turn(p)
                p.d = FIRST
                p.put(FIRST + 1, 2 if rising else 4)
                p.put(FIRST + 28, 1664 if rising else -1664, 2)
                p.put(FIRST + 8, 443 if rising else 733, 2)
                p.put(FIRST + 7, 0 if rising else 128)
                p.run(0x08FC2F, hooks={0x08D752: lambda c: setattr(c, "a", c._nz(contact, 8))})
                self.assertEqual(p.word(FIRST + 8), 436 if rising else 740)
                self.assertEqual(p.word(FIRST), 1537 if contact == 1 else (1025 if rising else 0))
                if contact == 1:
                    self.assertEqual(slot(p, FIRST)[3:5], (15, 1))
                    self.assertNotIn(0x08FCA0 if rising else 0x08FCE1, p.trace)
                    for t in range(1, 11):
                        p.run(0x08FC2F)
                        self.assertEqual(p.byte(FIRST), int(t < 10))

    def test_single_flight_command_and_asymmetric_steering(self):
        for right in (False, True):
            p = emitted(self.image, right=right)
            with SynchronousMath(self.image, Sine()).attach(p) as bridge:
                for t in range(1, 52):
                    # Keep the camera centered to isolate the steering table.
                    x, y = p.word(FIRST + 5), p.word(FIRST + 8)
                    p.put(0x1E5D, x - 128, 2)
                    p.put(0x09DD, x, 2)
                    p.put(0x09E0, y, 2)
                    previous = slot(p, FIRST)
                    projectile_turn(p)
                    current = slot(p, FIRST)
                    if t < 8:
                        self.assertEqual(previous[1:3], current[1:3])
                        self.assertEqual(current[0], 513 if t < 7 else 1025)
                        continue
                    theta = ((48 if right else 208) + (-2 if right else 2) *
                             (min(t - 8, 24) + max(0, t - 33))) & 65535
                    if not right:
                        theta = min(288, theta)
                    speed = 640 if t == 8 else 1280 + (t - 9)
                    command = bridge.calls[-1]
                    self.assertEqual((command.page, command.pc, command.args), (2, 16, (theta, speed)))
                    self.assertEqual((current[1] - previous[1], current[2] - previous[2]),
                                     (component(theta + 128, speed), component(theta, speed)))
                    self.assertEqual(current[-1], 2 if t < 32 else 4 if t == 32 else
                                     8 if not right and t >= 49 else 6)
                    if t == 49:
                        self.assertEqual(p.word(FIRST + 55), 0xFFE0 if right else 0x0120)
                        self.assertEqual(p.word(FIRST + 59), 0x01E0 if right else 0x0120)
                self.assertEqual(len(bridge.calls), 44)

    def test_steering_checks_previous_integer_height_and_strict_horizontal_distance(self):
        p = Probe(self.image, db=6, d=FIRST)
        p.put(FIRST + 8, 800, 2)
        p.put(FIRST + 7, 255)
        p.put(FIRST + 5, 5128, 2)
        for dy in (-1, 0, 1):
            p.put(0x09E0, 800 + dy, 2)
            p.put(FIRST + 2, 0)
            p.run(0x08FBBF)
            self.assertEqual(p.byte(FIRST + 2), 2 if dy <= 0 else 0)
        for dx in (-33, -32, -31, 0, 31, 32, 33):
            p.put(0x09DD, 5128 + dx, 2)
            p.put(FIRST + 2, 4)
            p.run(0x08FBF2)
            self.assertEqual(p.byte(FIRST + 2), 6 if abs(dx) < 32 else 4)

    def test_magnitude_threshold_is_signed_and_applies_after_projection(self):
        p = emitted(self.image)
        p.d = FIRST
        for speed, after in ((0x2FE, 0x500), (0x2FF, 0x300), (0x300, 0x301),
                             (0x82FE, 0x82FF), (0x82FF, 0x500), (0xFFFF, 0x500)):
            p.put(FIRST + 55, 48, 2)
            p.put(FIRST + 57, speed, 2)
            with SynchronousMath(self.image, Sine()).attach(p) as bridge:
                p.run(0x08FD0D)
                self.assertEqual(bridge.calls[-1].args, (48, speed))
            self.assertEqual((p.m, p.ix, p.word(FIRST + 57)), (8, 8, after))


if __name__ == "__main__":
    unittest.main()
