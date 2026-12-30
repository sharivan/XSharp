"""X2 USA Pararoid S-38 chassis probes."""

from copy import deepcopy
import csv
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from native_probe import M, X, Probe
from native_placements import DIRECTORIES, decode_directory
from test_x2_bank01_pickups import foreground


BODY, JUNK, FIELD = 0x0D18, 0x0D58, 0x1818


@lru_cache(maxsize=1)
def stage(image):
    markers = decode_directory(image, DIRECTORIES["X2"])[1][2]
    actual = tuple((markers[i].address, markers[i].kind, markers[i].selector, markers[i].parameter)
                   for i in (62, 113, 118))
    if actual != ((0x29D7FB, 3, 18, 0), (0x29D972, 1, 27, 3), (0x29D998, 3, 18, 1)):
        raise ValueError("Unexpected stage one placements")
    return foreground(image, 1), markers


def chassis(image, second):
    terrain, markers = stage(image)
    p = deepcopy(terrain)
    event = markers[118 if second else 62]
    p.put(BODY, 1)
    p.put(BODY + 10, event.selector)
    p.put(BODY + 5, event.x + (32 if second else 0), 2)
    p.put(BODY + 8, event.y + (144 if second else 0), 2)
    p.put(BODY + 60, JUNK, 2)
    p.put(JUNK, 1)
    p.put(JUNK + 10, 0x14)
    p.put(JUNK + 11, event.parameter * 2)
    p.put(JUNK + 51, BODY, 2)
    p.put(0x1E5D, 3840 if second else 2816, 2)
    p.put(0x1E60, 1792 if second else 256, 2)
    p.d = JUNK
    p.run(0x00D211, limit=3000)
    p.put(JUNK + 14, 1)  # Parent activation.
    return p


def init_field(p, image):
    event = stage(image)[1][113]
    p.d = FIELD
    p.p |= M | X
    p.x = p.y = 0
    p.put(FIELD, 1)
    p.put(FIELD + 10, event.selector)
    p.put(FIELD + 11, event.parameter)
    p.put(FIELD + 5, event.x, 2)
    p.put(FIELD + 8, event.y, 2)
    p.put(0x09E0, event.y, 2)  # Hold Y inside the owner's vertical band.
    p.put(0x09D6, 0x3141, 2)  # Independent particle stream.
    p.run(0x29CFDD)


def visit(p, draw):
    p.d = JUNK
    p.p |= M | X
    p.x = p.y = 0
    p.put(0x09D3, 0)
    p.run(0x00D211, hooks={0x08CB42: draw}, limit=3000)


def sample(p):
    return (p.word(JUNK + 5) * 256 + p.byte(JUNK + 4), p.word(JUNK + 8) * 256 + p.byte(JUNK + 7),
            p.word(JUNK + 26), p.word(JUNK + 28), p.byte(JUNK + 2), p.byte(JUNK + 3),
            p.byte(JUNK + 39), p.byte(JUNK + 55), p.byte(JUNK + 17) >> 6 & 1)


def fixture(second):
    name = "pararoid-s38-" + ("second-" if second else "") + "junk.csv"
    with (ROOT / "XSharp.Tests/Fixtures/Enemies" / name).open(newline="") as stream:
        rows = csv.reader(stream)
        next(rows)
        for line in rows:
            yield tuple(map(int, line))


def chassis_samples(image, second=True, fixed=False):
    """Yield frame, X/Y in Q8, VX/up words, phase, action, step, pose, right,
    command, global and player gravity, action draw count and landing request.

    Align a full 600-update neutral phase to the observed start of mode 2.
    Advance the owner after each sample even during the nine chassis holds.
    fixed removes only that field pass and leaves global mode zero throughout.
    """
    p = chassis(image, second)
    for i, row in enumerate(fixture(second)):
        frame, tick, player_x, x, y = row[:5]
        if not i:
            p.put(JUNK + 4, x & 255)  # Fractions retained on this particular initial slot.
            p.put(JUNK + 7, y & 255)
            p.put(JUNK + 39, row[9])  # Residue until emergence initializes the shake word.
        p.put(0x09CC, tick)
        p.put(0x09DD, player_x, 2)
        draws = 0

        def draw(cpu):
            nonlocal draws
            cpu.a = row[12]
            draws += 1

        command = shake = 0
        if not second or row[14]:
            visit(p, draw)
            command = p.byte(0x09A2) if p.byte(0x09D3) else 0
            shake = int(0x08DFB2 in p.trace)
        gravity = p.byte(0x06C3CF + p.byte(0x1F53))
        yield (frame, *sample(p), command, gravity, p.byte(0x09F6), draws, shake)
        if second and not fixed and frame >= 18568:
            if frame == 18568:
                init_field(p, image)
                p.put(FIELD + 3, 2)
                p.put(FIELD + 26, 1, 2)
            p.d = FIELD
            p.p |= M | X
            p.x = p.y = 0
            p.run(0x29CFDD, limit=3000)


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


def limb_samples(image, reject=False):
    """Rebuild the end of the first room long jump and the two later limb visits.

    Seed displacement from 3659 and the last four integer history samples.
    Restrict the enemy pass to the chassis and freshly initialized $15/06 and
    $15/08 children. reject changes only bit 2 of the draw returned on 3664.
    Rows contain frame, both (header, X, Y in Q8, up word), contact and draw calls.
    """
    p = chassis(image, False)
    limbs = p.word(0x7FCDA7), p.word(0x7FCDA9)
    for slot in range(BODY, 0x10D8, 64):
        if slot not in (JUNK, *limbs):
            p.put(slot, 0)
    rows = {r[0]: r for r in fixture(False)}
    row = rows[3659]
    p.put(JUNK + 2, 0x0606, 2)
    p.put(JUNK + 4, row[3], 3)
    p.put(JUNK + 7, row[4], 3)
    p.put(JUNK + 26, row[5] & 65535, 2)
    p.put(JUNK + 28, row[6] & 65535, 2)
    p.put(JUNK + 31, 64)
    p.put(JUNK + 39, 8)
    p.put(JUNK + 55, 0x0808, 2)
    p.put(JUNK + 53, 0x0200, 2)  # Third action in the sequence chosen on 3344.
    for age in range(4):
        adr = 0x7FCD91 + ((p.byte(0x7FCD90) - 4 * age) & 15)
        p.put(adr, rows[3659 - age][3] >> 8, 2)
        p.put(adr + 2, rows[3659 - age][4] >> 8, 2)

    def limb(slot):
        return (p.word(slot), p.word(slot + 5), p.word(slot + 8) * 256 + p.byte(slot + 7), p.word(slot + 28))

    for frame in range(3660, 3699):
        row = rows[frame]

        def draw(cpu):
            if frame != 3664 or row[12] != 46288:
                raise ValueError("Unexpected first-room release draw")
            cpu.a = row[12] | (4 if reject else 0)

        p.put(0x09DD, row[2], 2)
        p.put(0x09CC, row[1])
        for k in (0xA4, 0xE9, 0xEA, 0x09D3):
            p.put(k, 0)
        p.run(0x00D1C1, hooks={0x08CB42: draw}, limit=12000)
        if sample(p) != (*row[3:5], row[5] & 65535, row[6] & 65535, *row[7:12]):
            raise ValueError(f"Chassis divergence at {frame}")
        yield (frame, *map(limb, limbs), p.trace.count(0x08D752), p.trace.count(0x00D859))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04Pararoid(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_both_recorded_routes_with_native_terrain_and_later_field_pass(self):
        for second in (False, True):
            count = held = 0
            draws = []
            shakes = []
            high = []
            for sample_row, row in zip(chassis_samples(self.image, second), fixture(second), strict=True):
                frame = row[0]
                self.assertEqual(sample_row[:10], (frame, *row[3:5], row[5] & 65535, row[6] & 65535,
                                                  *row[7:12]))
                self.assertEqual(sample_row[11 if second else 10], row[13], frame)
                count += 1
                held += int(second and not row[14])
                if sample_row[13]:
                    self.assertEqual(sample_row[13], 1)
                    draws.append(frame)
                if sample_row[14]:
                    self.assertEqual(sample_row[10], 0x32)
                    shakes.append(frame)
                if sample_row[11] == 128:
                    high.append(frame)
                if frame == 19211:
                    self.assertEqual((row[2], *sample_row[11:13]), (4070, 128, 64))
            if second:
                self.assertEqual((count, held), (1250, 9))
                self.assertEqual(draws, [18765, 18807, 19127, 19193, 19305, 19408])
                self.assertEqual(shakes, [18865, 18988, 19126, 19230, 19342, 19445, 19568])
                self.assertEqual(high, list(range(19170, 19470)))
            else:
                self.assertEqual((count, held), (1336, 0))
                self.assertEqual(draws, [2800, 2874, 2940, 2982, 3106, 3344, 3664, 3730, 3854])
                self.assertEqual(shakes, [2873, 3040, 3155, 3278, 3402, 3525, 3663, 3788])
                self.assertFalse(high)

    def test_second_room_without_field_diverges_on_short_jump_not_during_wait(self):
        different = []
        draws = []
        for got, row in zip(chassis_samples(self.image, fixed=True), fixture(True), strict=True):
            self.assertEqual(got[11], 64)
            if got[1:10] != row[3:12]:
                different.append(got[0])
            if got[13]:
                draws.append(got[0])
            if got[0] == 19211:
                self.assertEqual(got[1:10], (1039168, 496056, 0, 1248, 6, 4, 4, 6, 1))
                self.assertEqual(row[3:12], (1039168, 496120, 0, 1184, 6, 4, 4, 6, 1))
        self.assertEqual(different, list(range(19211, 19647)))
        self.assertEqual(draws, [18765, 18807, 19127, 19193, 19326, 19450])

    def test_wake_uses_the_linked_part_only_after_the_parent_signal(self):
        for second in (False, True):
            p = chassis(self.image, second)
            child = p.word(0x7FCDA3)
            self.assertEqual((child, p.word(child + 10)), (0x0E58, 0x0414))
            p.put(JUNK + 14, 0x80)
            p.run(0x00D211)
            self.assertEqual((p.byte(JUNK + 2), p.byte(child + 40), p.ix), (0, 0, 8))
            p.put(JUNK + 14, 1)
            p.run(0x00D211)
            self.assertEqual((p.byte(JUNK + 2), p.byte(child + 40), p.ix), (2, 3, 16))
            self.assertEqual(p.byte(JUNK + 24), 60)

    def test_script_bands_across_both_sides_and_all_rng_residues(self):
        starts = (
            (0, 0, 7, 7, 7, 13, 13, 17),
            (0, 4, 7, 15, 15, 9, 13, 17),
            (0, 0, 4, 15, 9, 11, 11, 17),
        )
        actions = (4, 4, 6, 2, 8, 10, 2, 4, 2, 6, 2, 8, 2, 10, 2, 12, 2, 14, 2)
        for distance in (-104, -103, -48, -47, 0, 47, 48, 103, 104):
            band = int(abs(distance) >= 48) + int(abs(distance) >= 104)
            for seed, first in enumerate(starts[band]):
                p = self.probe(JUNK)
                p.put(JUNK + 3, 2 if seed & 1 else 0)
                p.put(JUNK + 5, 4000, 2)
                p.put(JUNK + 17, 0xFF)
                p.put(JUNK + 39, 0xAA)
                p.put(JUNK + 54, 0x55)
                p.put(0x09DD, 4000 + distance, 2)
                p.put(0x09D6, seed, 2)
                p.put(JUNK + 51, BODY, 2)
                p.run(0x0485C9)
                self.assertEqual(p.trace.count(0x08CB42), 1)
                self.assertEqual(p.byte(JUNK + 17), 0xFF if distance >= 0 else 0xBF)
                self.assertEqual((p.byte(JUNK + 53), p.byte(JUNK + 54), p.byte(JUNK + 39)), (first, 0, 0))
                for index in range(first, len(actions)):
                    self.assertEqual(p.byte(JUNK + 3), actions[index])
                    if actions[index] == 2:
                        break
                    p.run(0x048948)
                    self.assertEqual(p.byte(JUNK + 54), index - first + 1)

    def test_track_back_and_short_jump_launch_velocities(self):
        for distance in (-100, -54, -53, -1, 0, 53, 54, 100):
            for action in (4, 8, 10):
                for right in (True, False):
                    p = self.probe(JUNK)
                    p.put(JUNK + 3, action)
                    p.put(JUNK + 5, 4000, 2)
                    p.put(JUNK + 17, 64 if right else 0)
                    p.put(JUNK + 51, BODY, 2)
                    p.put(0x09DD, 4000 + distance, 2)
                    p.run(0x0485C9)
                    sign = 1 if right else -1
                    vx = {4: 140 * sign, 8: (distance + (54 if distance < 0 else -54)) * 8,
                          10: -320 * sign}[action]
                    self.assertEqual((p.word(JUNK + 26), p.word(JUNK + 28)),
                                     (vx & 65535, 1024 if action == 8 else 1312))
                    self.assertEqual((p.byte(JUNK + 39), p.byte(JUNK + 24), p.byte(JUNK + 47)), (2, 16, 1))
                    self.assertEqual(p.byte(JUNK + 55), 2 if action == 4 else 0)

    def test_interleaved_limb_release_and_retirement_with_first_room_history(self):
        for reject in (False, True):
            for frame, six, eight, contacts, draws in limb_samples(self.image, reject):
                self.assertEqual(six, eight)
                n = frame - 3663
                if n <= 0 or reject:
                    self.assertEqual((six[0], contacts, draws), (0x0201, 4, 2))
                    if n >= 0:
                        self.assertEqual(six[2], (398 if n == 0 else 404 if n == 1 else 406) * 256)
                elif n <= 34:
                    self.assertEqual(six, (0x0401 if n < 34 else 0, 2852, 398 * 256 + 32 * n * (n + 1),
                                           -64 * n & 65535))
                    # The two common tails still attempt contact after the two header clears on n=34.
                    self.assertEqual((contacts, draws), (2, 2 * (n & 1)))
                else:
                    self.assertEqual((six[0], contacts, draws), (0, 0, 0))

    def test_reaction_falls_through_in_priority_order_and_reuses_unguarded_partner(self):
        base = chassis(self.image, True)
        one, two, six, eight, four = (base.word(x) for x in (0x7FCDA1, 0x7FCDA5, 0x7FCDA7, 0x7FCDA9, 0x7FCDAB))
        self.assertEqual((one, two, six, eight, four), (0x0D98, 0x0DD8, 0x0E18, 0x0ED8, 0x0E98))
        for draw in range(16):
            for mask in range(8):
                p = self.probe(JUNK)
                for adr in (0x7FCDA1, 0x7FCDA5, 0x7FCDA7, 0x7FCDA9, 0x7FCDAB):
                    p.put(adr, base.word(adr), 2)
                p.put(six + 10, base.byte(six + 10))
                for i, slot in enumerate((one, two, six)):
                    p.put(slot, int(bool(mask & (1 << i))), 2)
                p.put(four, 0, 2)
                p.put(eight, 0, 2)
                p.put(JUNK + 39, 10)
                p.put(0x09D6, draw, 2)
                p.run(0x048821)
                if draw < 2 and not mask & 4 and mask & 2:
                    expected = (two, four)
                elif draw < 3 and mask & 4:
                    expected = (six, eight)
                elif draw < 4 and mask & 1:
                    expected = (one,)
                else:
                    expected = ()
                written = [addr & 65535 for addr, value in p.writes if value == 4 and addr & 65535 >= one]
                self.assertEqual(written, [slot + 1 for slot in expected])
                self.assertEqual((p.byte(JUNK + 39), p.ix, p.m), (12, 8, 8))
                self.assertEqual(p.trace.count(0x08CB42), 1)
        base.put(six + 10, 0x19)
        base.put(two, 0, 2)
        base.run(0x048821)
        self.assertEqual((base.word(two + 1), base.word(four + 1)), (4, 4))

    def test_apex_acceleration_survives_later_field_mode_change(self):
        for right in (False, True):
            for old, first in enumerate((64, 32, 128)):
                for new, second in enumerate((64, 32, 128)):
                    p = self.probe(JUNK)
                    p.put(JUNK + 3, 6)
                    p.put(JUNK + 39, 6)
                    p.put(JUNK + 24, 1)
                    p.put(JUNK + 5, 4000, 2)
                    p.put(JUNK + 8, 1888, 2)
                    p.put(JUNK + 51, BODY, 2)
                    p.put(0x09DD, 4000 if right else 3999, 2)
                    p.put(0x1F53, old)
                    p.run(0x0485C9)
                    self.assertEqual(p.word(JUNK + 30), 257 * first)
                    p.put(0x1F53, new)
                    p.run(0x0485C9)
                    self.assertEqual(p.word(JUNK + 30), second + first * 256)
                    vx = (2 if right else -2) * first
                    self.assertEqual(sample(p)[:4], (4000 * 256 + vx, 1888 * 256 - first + second,
                                                     vx & 65535, (first - second) & 65535))

    def test_landing_preempts_side_hit_and_commits_shake_before_command(self):
        for contacts in range(16):
            p = self.probe(JUNK)
            p.put(JUNK + 39, 6)
            p.put(JUNK + 26, 140, 2)
            p.put(JUNK + 28, 0xFFFF, 2)
            p.put(JUNK + 30, 64)
            p.put(0x1E88, 0x81)
            p.put(0x1E95, 99)
            p.run(0x0487CB, hooks={0x08CD5E: lambda cpu: cpu.put(JUNK + 43, contacts)})
            self.assertEqual((p.pc, p.m, p.ix, p.byte(JUNK + 47)), (0x048810, 8, 8, 255))
            if contacts & 4:
                self.assertLess(p.trace.index(0x08DFB2), p.trace.index(0x00851E))
                self.assertEqual((p.byte(JUNK + 39), p.byte(JUNK + 24), p.word(JUNK + 26)), (8, 64, 140))
                self.assertEqual(tuple(p.byte(k) for k in (0x1E88, 0x1E8A, 0x1E93, 0x1E8F, 0x1E91, 0x1E95)),
                                 (0x83, 32, 2, 1, 1, 0))
                self.assertEqual((p.byte(0x09A2), p.byte(0x09D3)), (0x32, 2))
            else:
                self.assertEqual((p.byte(JUNK + 39), p.byte(JUNK + 24), p.byte(0x09D3)), (6, 0, 0))
                self.assertEqual(p.word(JUNK + 26), 0 if contacts & 3 else 140)

    def test_landing_scroll_includes_the_contact_tick_and_restarts_at_the_next_impact(self):
        for origin in (256, 1792):
            p = self.probe(JUNK)
            for length in (9, 32):
                p.d = JUNK
                p.p |= M | X
                p.put(JUNK + 39, 6)
                p.put(JUNK + 28, 0xFFFF, 2)
                p.put(JUNK + 30, 64)
                p.run(0x0487CB, hooks={0x08CD5E: lambda cpu: cpu.put(JUNK + 43, 4)})
                p.d = 0x1E58
                for t in range(length):
                    self.assertTrue(p.byte(0x1E88) & 2)
                    p.put(0x1E60, origin, 2)
                    p.run(0x00E135)
                    self.assertEqual(p.word(0x1E60), origin + (2 if t % 2 and t < 31 else 0))
                    self.assertEqual(p.byte(0x1E8A), 31 - t)
            self.assertEqual(p.byte(0x1E88) & 2, 0)

    def test_wait_action_counts_immediate_visit_and_accepts_exit_request(self):
        for request in (0, 1, 5):
            p = self.probe(JUNK)
            p.put(JUNK + 1, 0x0E0602, 3)
            p.put(JUNK + 53, 17)
            p.put(JUNK + 51, BODY, 2)
            for n in range(1, 41):
                p.run(0x0485C9)
                self.assertEqual((p.byte(JUNK + 39), p.byte(JUNK + 24)), (2 if n < 40 else 4, 40 - n))
            p.put(JUNK + 57, request)
            p.run(0x0485C9)
            self.assertEqual(p.byte(JUNK + 57), request)
            self.assertEqual((p.byte(JUNK + 3), p.byte(JUNK + 39)), (2, 0))
            self.assertEqual(p.word(JUNK + 1), 4 if request == 1 else 0x0602)


if __name__ == "__main__":
    unittest.main()
