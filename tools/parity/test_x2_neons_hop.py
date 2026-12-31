"""Native X2 USA controls for the first live Reploid hop and the stage clock."""
from hashlib import sha256
import importlib.util
import os
from pathlib import Path
from struct import pack
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_neons_life as item
import native_x2_neons_release as release
import native_x2_neons_reploid as actor
import native_x2_neons_second_hop as disk
import native_x2_neons_wall as wall
from native_x2_neons_reploid import R


def sprite_lists(byte, word):
    """Read the $D36D queue heads, fixed followers and player in submission order."""
    def record(address):
        return pack("<HBBBH", address, byte(address + 22), byte(address + 23),
                    byte(address + 17), word(address + 8))

    lists = [[record(word(0x700 + 64 * j + 2 * i)) for i in range(byte(0xE8 + j))] for j in range(6)]
    center = [record(slot) for slot in (0xB08, 0xB28, 0xAE8) if byte(slot) and byte(slot + 14)]
    if byte(0x9E6):
        center.append(record(0x9D8))
    lists.insert(3, center)
    return bytes(map(len, lists)) + b"".join(entry for queue in lists for entry in queue)


class WallTrace(release.Capture):
    """Track command submissions and the floor probe setting without playback."""

    def append(self, pc):
        cpu = self.p
        if pc == 0xD36D:
            cpu.sprites.append(sprite_lists(cpu.byte, cpu.word))
        if 530 <= cpu.display <= cpu.last:
            if pc == 0xCF1A:
                cpu.floor_states[cpu.display] = cpu.byte(0x09D8 + 0x2F)
            if pc == 0x8549 and (self[-1] >> 16 == 8 or self[-1] in (0x01DA7D, 0x01E4B8, 0x01E4F4)):
                cpu.player_calls.append((cpu.display, self[-1], cpu.a & 255))
        super().append(pc)


class ProbeTrace(actor.Trace):
    def append(self, pc):
        if pc == 0x08CB6F:
            self.p.probes.append(tuple(self.p.word(R + 5 + 3 * i) + ((self.p.byte(R + 0x29 + i) + 128) % 256 - 128)
                                       for i in range(2)))
        super().append(pc)


def project(cpu, px):
    cpu.probes = []
    for k in (5, 8):
        cpu.put(R + 0x22 + k - 5, cpu.word(R + k), 2)
    with patch.object(actor, "Trace", ProbeTrace):
        return actor.project(cpu, 700 if px == 812 else 685, 682, px, 788)


def ready(image, px):
    cpu = actor.marker(image)
    for _ in range(17):
        project(cpu, px)
    return cpu


def cell(cpu, x, y):
    page = cpu.byte(0x7EE800 + (x >> 8) + 32 * (y >> 8))
    return 0x7E2800 + 512 * page + 32 * ((y >> 4) & 15) + 2 * ((x >> 4) & 15)


MOVIE = Path(os.environ.get("XSHARP_TEST_MOVIES", "")) / "Moth Stage (begin with neons).bk2"


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class ReploidHop(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = actor.asm.load_game("X2")

    def test_both_headings_through_the_apex_and_first_landing(self):
        for px, x, edge, costs in (
            (812, 645, 650, [25656, 25656, 25656, 25656, 26338, 25656, 25722, 27316, 27334, 27258, 27940, 27258, 22444]),
            (575, 642, 637, [25710, 25710, 25710, 25710, 26392, 25710, 25776, 27370, 27388, 27312, 27994, 27312, 27312]),
        ):
            with self.subTest(px=px):
                cpu = ready(self.image, px)
                self.assertEqual(project(cpu, px), costs[0])
                self.assertEqual(cpu.probes, [(edge, 925), (edge, 913), (edge, 937), (x, 909), (x-5, 909), (x+5, 909)])
                self.assertEqual([project(cpu, px) for _ in range(12)], costs[1:])
                self.assertEqual(cpu.byte(R + 3), 12 if px == 812 else 10)

    def test_one_solid_cell_changes_the_axes_and_preserves_fractions(self):
        for px, edge, row, clocks, contact, x, y in (
            (812, 650, 925, 19274, 1, 634, 925), (812, 650, 937, 26036, 1, 634, 925),
            (575, 637, 925, 19286, 2, 645, 925), (575, 637, 937, 26132, 2, 645, 925),
            (812, 645, 909, 19264, 8, 645, 928), (575, 645, 909, 19366, 8, 642, 928),
        ):
            with self.subTest(px=px, row=row):
                cpu = ready(self.image, px)
                self.assertEqual(actor.material(cpu, 663, 944), 0x3B)
                cpu.put(cell(cpu, edge, row), cpu.word(cell(cpu, 663, 944)), 2)
                self.assertEqual(project(cpu, px), clocks)
                self.assertEqual((cpu.byte(R + 43), cpu.word(R + 5), cpu.word(R + 8)), (contact, x, y))
                self.assertEqual((cpu.byte(R + 4), cpu.byte(R + 7)), (128, 192))
                self.assertEqual((cpu.word(R + 26), cpu.word(R + 28)), (0, 448))

    def test_landing_marker_controls_the_wait_and_reuses_facing(self):
        cpu = ready(self.image, 812)
        for _ in range(13):
            project(cpu, 812)
        self.assertEqual(actor.snap(cpu)[1:5], [12, 64, 384, (-320) & 65535])
        self.assertEqual([project(cpu, 812) for _ in range(14)], ([3058] * 6 + [3632]) * 2)
        self.assertEqual(actor.snap(cpu)[5:8], [0xADDC, 1, 128])
        for hop in (0, 5, 10):
            for wait in (0, 1, 120):
                for facing in (0, 64):
                    with self.subTest(hop=hop, wait=wait, facing=facing):
                        trial = actor.fork(cpu)
                        trial.put(R + 17, trial.byte(R + 17) & ~64 | facing)
                        trial.put(R + 0x33, wait)
                        trial.put(R + 0x35, hop)
                        cost = project(trial, 812)
                        step = 12 if wait else 6 if hop == 10 else 8
                        self.assertEqual(cost, 3836 if wait else 3912 if hop == 10 else 4986 if facing else 4878)
                        output = actor.snap(trial)
                        self.assertEqual(output[1:3], [step, facing])
                        self.assertEqual(output[8:10], [hop + (5 if step == 8 else 0), max(0, wait - 1)])
                        vx = (768 if hop == 5 else 384) * (1 if facing else -1)
                        self.assertEqual(output[3:5], [vx & 65535, 896 if hop == 5 else 512]
                                         if step == 8 else [384, (-320) & 65535])

    def test_floor_first_on_fast_falling_reploids(self):
        start = actor.marker(self.image)
        for i, value in ((3, 2), (7, 128), (15, 0), (19, 4), (23, 129)):
            start.put(R + i, value)
        for i, value in ((5, 929), (8, 923), (20, 0xADA9)):
            start.put(R + i, value, 2)
        for speed in (1408, 1472, 1536, 1600, 1664, 2048, 4096):
            with self.subTest(speed=speed):
                cpu = actor.fork(start)
                cpu.put(R + 28, -speed & 65535, 2)
                self.assertEqual(actor.project(cpu, 690, 665, 818, 790), 17186)
                y = 923 * 256 + 128 + speed + 64
                self.assertEqual(cpu.word(R + 8) * 256 + cpu.byte(R + 7), y)
                self.assertEqual(cpu.word(R + 28), (-speed - 64) & 65535)
                self.assertEqual(actor.project(cpu, 690, 665, 818, 790), 10578)
                self.assertEqual((cpu.word(R + 8), cpu.byte(R + 7), cpu.word(R + 28)), (927, y & 255, 0))
                self.assertEqual((cpu.byte(R + 3), cpu.word(R + 20), cpu.byte(R + 43)), (4, 0xADBA, 4))

    def test_second_shot_does_not_prevent_wall_contact_or_kick(self):
        for slide, jump, contact, clocks, mode in (
            (False, False, 0, 16548, 8), (False, False, 1, 16904, 18),
            (False, True, 0, 21412, 16), (False, True, 1, 21412, 16),
            (True, True, 0, 14154, 16), (True, True, 1, 14154, 16),
        ):
            for parts in (1, 2):
                with self.subTest(slide=slide, jump=jump, contact=contact, parts=parts):
                    values = wall.synth(self.image, contact=contact, jump=jump, parts=parts, slide=slide)
                    self.assertEqual(values[:5], [clocks, mode, 2 if mode == 8 else 0,
                                                  153 if jump else 154, 192 if jump else 193])
                    self.assertEqual((values[6], values[9]), (64 if jump else 0, 9))

    def test_resume_charge_prior_to_a_wall_kick(self):
        empty = wall.dash.empty_queues
        for count, timer, selector, expected, countdown, next_selector in (
            (9, 0, 6, 22332, 0, 6), (18, 0, 6, 22332, 0, 6), (19, 0, 6, 23598, 4, 0),
            (20, 4, 0, 22392, 3, 0), (23, 1, 0, 27894, 2, 2), (27, 1, 2, 27892, 2, 0),
            (78, 2, 2, 22392, 1, 2), (79, 1, 2, 28008, 2, 0), (80, 2, 0, 22392, 1, 0),
            (81, 1, 0, 27894, 2, 2), (137, 1, 2, 27892, 2, 0), (138, 2, 0, 22392, 1, 0),
        ):
            cpu = None

            def seed_charge(p):
                nonlocal cpu
                empty(p)
                cpu = p
                phase = 2 if count < 20 else 4 if count < 80 else 6
                level = 0 if count < 20 else 4 if count < 80 else 2
                for offset, value in ((0x57, count), (0x58, phase), (0x5A, timer), (0x5B, level),
                                      (0x82, selector), (0xA5, 10 if count < 20 else 11)):
                    p.put(wall.P + offset, value)

            with self.subTest(count=count), patch.object(wall.dash, "empty_queues", seed_charge):
                self.assertEqual(wall.synth(self.image, parts=0)[:3], [expected, 16, 0])
                values = [cpu.byte(wall.P + k) for k in (0x57, 0x58, 0x5A, 0x5B, 0x82, 0xA5)]
                self.assertEqual(values, [count + 1, 2 if count < 19 else 4 if count < 79 else 6, countdown,
                                          0 if count < 19 else 4 if count < 79 else 2, next_selector,
                                          10 if count < 19 else 11])
                self.assertEqual(cpu.byte(0x0B48 + 10), int(count == 19))

    def test_camera_exit_schedules_the_placement_release_on_the_next_call(self):
        cpu = ready(self.image, 812)
        for _ in range(13):
            project(cpu, 812)
        for cx, cy, clocks, outside in (
            (680, 640, 3222, False), (680, 639, 3078, True), (680, 636, 3078, True),
            (727, 639, 3078, True), (728, 639, 2930, True),
            (680, 991, 3222, False), (680, 992, 3078, True),
        ):
            with self.subTest(cx=cx, cy=cy):
                trial = actor.fork(cpu)
                self.assertEqual(actor.project(trial, cx, cy, 812, 788), clocks)
                self.assertEqual((trial.byte(R + 1), trial.byte(R + 14), trial.byte(0x7EFA16)),
                                 (4 if outside else 2, 0, 1))
                self.assertEqual(actor.project(trial, cx, cy, 812, 788), 742 if outside else 3222)
                self.assertEqual((trial.byte(R + 1), trial.byte(0x7EFA16)), (0, 0) if outside else (2, 1))

    def test_disk_boy_and_shield_use_separate_release_paths(self):
        for cx, cy, expected in (
            (400, 574, 640), (400, 580, 640), (401, 580, 0), (784, 931, 0), (785, 931, 640),
            (686, 579, 788), (686, 580, 0), (686, 931, 0), (686, 932, 788),
        ):
            for linked in (False, True):
                with self.subTest(cx=cx, cy=cy, linked=linked):
                    cpu = disk.Probe(self.image, d=disk.D, db=6)
                    cpu.put(0x7EFA1B, 1)
                    for i, value in ((0, 1), (1, 2), (2, 6), (3, 4), (7, 143), (10, 0x49), (15, 128), (30, 64)):
                        cpu.put(disk.D + i, value)
                    for i, value in ((5, 720), (8, 867), (12, 0xFA1B if linked else 0), (28, 65536 - 825)):
                        cpu.put(disk.D + i, value, 2)
                    cpu.put(0x1E5D, cx, 2)
                    cpu.put(0x1E60, cy, 2)
                    first = disk.cleanup(cpu)
                    if not expected:
                        # The shorter draw window rejects X first at 401 and 784.
                        active = 3430 if cx == 686 else 3266
                        self.assertEqual(first, [active, 1, 2, 6, 4, 1, 8, -889])
                        continue
                    self.assertEqual(first, [expected, 1, 4, 6, 4, 1, 143, -825])
                    self.assertEqual(disk.cleanup(cpu), [666 if linked else 518, 0, 0, 0, 0, int(not linked), 143, -825])
        self.assertEqual(disk.guard.link(self.image, mode=4)[:5], [676, 1, 4, 2, 2])
        self.assertEqual(disk.guard.link(self.image, mode=0, active=0, retiring=True)[:5], [414, 0, 0, 0, 0])

    def test_extra_life_uses_the_current_player_box_and_skips_the_last_animation(self):
        cpu = item.start(self.image)
        for _ in range(3):
            item.call(cpu, item.LIFE)
        for lives, expected in ((2, 13732), (9, 13126)):
            trial = item.ex.fork(cpu)
            self.assertEqual(item.collect(trial, (839, 674, lives, 26))[4], expected)
            self.assertEqual(item.call(trial, item.LIFE), 792)
        for _ in range(2):
            item.call(cpu, item.LIFE)
        for descriptor, y, expected, acquired in (
            (0xA153, 662, 11916, False), (0xA153, 663, 12360, True), (0xA153, 709, 12414, True),
            (0xA153, 710, 11970, False), (0xB045, 697, 12396, True), (0xB045, 698, 11952, False)
        ):
            with self.subTest(descriptor=descriptor, y=y):
                trial = item.ex.fork(cpu)
                trial.put(0x09F8, descriptor, 2)
                result = item.collect(trial, (839, y, 2, 26))
                self.assertEqual((result[4], result[6], result[12], result[-1]),
                                 (expected, 4 if acquired else 2, 3 if acquired else 2, int(acquired)))
                if acquired:
                    self.assertEqual(trial.byte(item.K + 19), cpu.byte(item.K + 19))

    def test_heart_grant_edges_and_retirement(self):
        # Reset through the extra life and reuse all other bytes, including +7.
        q = item.start(self.image)
        for _ in range(5):
            item.call(q, item.LIFE)
        item.collect(q, item.CONTACT[2])
        item.call(q, item.LIFE)
        q.put(item.K, 1)
        for key, value in ((5, 1008), (8, 597), (10, 0x010B), (12, 0xFA4D)):
            q.put(item.K + key, value, 2)
        q.put(0x7EFA4D, 1)
        q.put(0x1E5D, 738, 2)
        item.inputs(q, 869, 668, 3, 26)
        q.put(0x1FD3, 0xB6)

        duplicate = item.ex.fork(q)
        duplicate.put(0x1FD3, 0xB7)
        self.assertEqual(item.call(duplicate, item.HEART), 492)
        self.assertEqual((duplicate.byte(item.K), duplicate.byte(0x7EFA4D)), (0, 1))

        for x, y, cost in ((688, 571, 1008), (689, 571, 1328), (1072, 571, 1328), (1073, 571, 1008),
                           (738, 309, 1156), (738, 310, 1328), (738, 661, 1328), (738, 662, 1156)):
            with self.subTest(camera=(x, y)):
                off = item.ex.fork(q)
                off.put(0x1E5D, x, 2)
                off.put(0x1E60, y, 2)
                self.assertEqual(item.call(off, item.HEART), 2640 if x == 738 else 2476)
                self.assertEqual(item.call(off, item.HEART), cost)
                self.assertEqual(off.byte(0x7EFA4D), int(cost == 1328))

        self.assertEqual([item.call(q, item.HEART) for _ in range(4)], [3024, 1328, 3466, 12460])
        self.assertEqual([q.byte(item.K + k) for k in (2, 7, 17, 19, 22, 24, 43)], [4, 74, 40, 10, 56, 112, 4])
        for x, y, cost, hit in ((995, 591, 11008, False), (996, 591, 13426, True),
                                (1020, 591, 13480, True), (1021, 591, 11062, False),
                                (996, 577, 11750, False), (996, 578, 13426, True),
                                (996, 622, 13480, True), (996, 623, 11804, False)):
            with self.subTest(contact=(x, y)):
                test = item.ex.fork(q)
                item.inputs(test, x, y, 3, 26)
                test.put(0x1FD1, 26)
                self.assertEqual(item.call(test, item.HEART), cost)
                self.assertEqual(test.byte(0x1FD3), 0xB7 if hit else 0xB6)
                self.assertEqual([test.byte(k) for k in range(0x1F25, 0x1F2C)], [int(hit)] * 7)
                self.assertEqual(0x8549 in test.trace, hit)

        item.inputs(q, 996, 591, 3, 26)
        q.put(0x1FD1, 32)
        self.assertEqual(item.call(q, item.HEART), 11902)
        self.assertEqual((q.byte(0x1FD3), q.byte(0x1F4F), q.byte(0x1F2B)), (0xB7, 6, 0))
        self.assertNotIn(0x8549, q.trace)
        self.assertEqual(item.call(q, item.HEART), 446)
        self.assertEqual((q.byte(item.K), q.byte(0x1F4F), q.byte(0x7EFA4D)), (0, 0, 1))

    def test_held_heart_capacity_and_hud_flag_controls(self):
        # $E52C touches only seven CPU-owned bytes. Deliberately seed
        # different contents across these entries so XOR and restore differ.
        q = item.start(self.image)
        q.put(item.K, 0x81)
        q.put(item.K + 1, 2)
        q.put(item.K + 2, 6)
        q.put(item.K + 3, 4)
        q.put(item.K + 10, 0x010B, 2)
        q.put(item.K + 38, 1)
        q.put(0x1F4F, 6)
        q.put(0x1FD3, 0xB7)
        flags = list(range(0x066003, 0x06601C, 4))
        for hp, cap, remaining, cost, step in (
            (26, 26, 2, 3302, 4), (26, 26, 1, 3342, 6),
            (26, 31, 2, 3358, 6), (26, 31, 1, 3398, 6),
            (0, 26, 2, 2414, 6), (128, 26, 1, 2414, 6)
        ):
            with self.subTest(health=hp, capacity=cap, remaining=remaining):
                trial = item.ex.fork(q)
                for addr, value in zip(flags, range(7)):
                    trial.put(addr, value)
                trial.put(0x09FF, hp)
                trial.put(0x1FD1, cap)
                trial.put(item.K + 39, remaining)
                self.assertEqual(item.call(trial, item.HEART), cost)
                self.assertEqual(trial.byte(item.K + 3), step)
                self.assertEqual([(addr, v) for addr, v in trial.writes if addr in flags],
                                 [(flags[i], i ^ 4) for i in reversed(range(7))])
                self.assertEqual(trial.byte(0x09FF), (hp + 1) | 128 if hp & 127 else hp)
                self.assertEqual(trial.byte(0x1FD1), min(cap + int(bool(hp & 127)), 32))
                if step == 6:
                    trial.writes.clear()
                    self.assertEqual(item.call(trial, item.HEART), 2756)
                    self.assertEqual([(addr, v) for addr, v in trial.writes if addr in flags],
                                     [(addr, 0x34) for addr in reversed(flags)])
                    self.assertEqual((trial.byte(0x1F2B), trial.byte(0x1F4F)), (0, 6))

    def check_heart_dispatches(self, rows):
        # Alternate the live direction and timer on independent copies.
        # Stop immediately after $CEA8, before the second terrain correction.
        player = 0x09D8
        samples = {r.phase.display: r.low for r in rows if r.phase.display in (686, 687, 775)}
        scene = item.foreground(self.image, 1)
        item.preload(scene)

        def dispatch(t, held, flags, timer, direct=False):
            q = item.ex.fork(scene)
            q._ram.update(enumerate(samples[t - 1], 0x7E0000))
            q.s, q.db, q.d = 0x136, 6, 0
            q._status(0x36)
            old = q.word(player + 0x36)
            for key, value in ((0x36, held), (0x38, old), (0x3A, held & ~old)):
                q.put(player + key, value, 2)
            for key, value in ((0x11, flags), (0x69, flags & 64), (0x5A, timer), (0x82, 0 if t == 776 else 2)):
                q.put(player + key, value)
            if direct:
                for key, value in ((2, 8), (3, 2), (0xA3, 0), (0xA5, 11)):
                    q.put(player + key, value)
            q.trace = item.dash.Trace(q)
            q.run(0xCE75, stop=(0xCEA4,))
            self.assertEqual(q.trace.elapsed, 596 if t == 776 else 458)
            q.run(0xCEA4, stop=(0xCEA8,), limit=4000)
            return q.trace.elapsed, item.dash.span(q, player)

        for t, held, timer, expected in ((687, 0x4100, 1, 15038), (687, 0x4000, 2, 9538),
                                         (688, 0x4200, 2, 9180), (688, 0x4400, 2, 9150),
                                         (688, 0x4000, 1, 14564), (688, 0, 2, 9064)):
            cost, player_bytes = dispatch(t, held, 98, timer)
            self.assertEqual(cost, expected)
            self.assertEqual(player_bytes[4:10], samples[t - 1][player + 4:player + 10])
            self.assertEqual(player_bytes[0x57], 133)
        for held, flags, expected in ((0x4000, 98, 14078), (0x4000, 34, 14088),
                                      (0x4100, 98, 14472), (0x4100, 34, 14396),
                                      (0x4200, 98, 14372), (0x4200, 34, 14468)):
            for timer in (1, 2):
                with self.subTest(held=held, flags=flags, timer=timer):
                    cost, body = dispatch(776, held, flags, timer)
                    ordinary, reference = dispatch(776, held, flags, timer, direct=True)
                    self.assertEqual(body, reference)
                    self.assertEqual(cost, expected + (5502 if timer == 1 else 0))
                    self.assertEqual(cost - ordinary, 304)

    def test_dash_spark_copies_integers_after_terrain_and_only_subtype_zero_follows(self):
        scene = item.foreground(self.image, 1)
        item.preload(scene)
        for subtype in (0, 1, 2):
            q = item.ex.fork(scene)
            q.s, q.db, q.d = 0x136, 6, 0x1878
            q.trace = item.dash.Trace(q)
            q.put(q.d + 11, subtype)
            q.put(q.d + 4, 0xA5)
            q.put(q.d + 7, 0xCA)
            for start, stop, x, y in ((0x01EB25, 0x01EB31, 110, 127), (0x01EB40, 0x01EB52, 121, 119)):
                q.put(0x09DD, x, 2)
                q.put(0x09E0, y, 2)
                q._status(0x36)
                q.run(start, stop=(stop,), limit=12)
                self.assertEqual(q.pc, stop)
                self.assertEqual((q.word(q.d + 5), q.word(q.d + 8)), (x, y) if not subtype else (110, 127))
                self.assertEqual((q.byte(q.d + 4), q.byte(q.d + 7)), (0xA5, 0xCA))

    def test_owner_sheet_tile_page_and_obj_priority_follow_the_loaded_resource(self):
        scene = item.foreground(self.image, 1)
        item.preload(scene)
        for actor_id, sheet, page, attributes in ((0x11, 0x0D, 0, 0x2B), (0x49, 0x7D, 0x70, 0x2F)):
            q = item.ex.fork(scene)
            q.s, q.db, q.d = 0x136, 6, 0xD18
            q._status(0x36)
            q.trace = item.dash.Trace(q)
            q.put(q.d + 10, actor_id)
            q.run(0xDA22, stop=(0xDA44,), limit=16)
            self.assertEqual(q.pc, 0xDA44)
            self.assertEqual((q.byte(q.d + 22), q.byte(q.d + 24), q.byte(q.d + 17)), (sheet, page, attributes))

    def check_sprite_lists(self, rows):
        # At 483 the scanner spills to 484. Iterate admissions in order,
        # independently of the display containing the $D36D call.
        self.assertEqual(sha256(b"".join(rows)).hexdigest(),
                         "c2cecce1e181a6c9d033a207b0394b670fc005b81e0c5f755e2b9785589e793d")
        index = 0
        for visits, count, digest in (
            (69, 255, "8d4c5c1a164b277e69295fc3105b94cc69ca24dbc7798a5c3ad85402d0a76bf2"),
            (170, 1257, "7192756b998376a9373c8bcca3d352b4df3009859a8923e1a4cbc7699b59c8fe"),
            (48, 449, "270005118760ac296d9dd6cef3965928ca9b17635053b8b334251d14abf8070f"),
            (14, 156, "dff8337c1ada2aeef1ae21b125a38cdbac4be6c4ddafc128b093741c424bdf60"),
            (426, 2480, "36d83835b967156c209cc95e8745d4a3956b123ce274f13905977f6b6368ce7b"),
        ):
            section = rows[index:index + visits]
            self.assertEqual(len(section), visits)
            self.assertEqual(sum(sum(row[:7]) for row in section), count)
            # CX4 uses the low seven frame bits. Keep the full byte in
            # the independent CPU/BizHawk comparison above.
            queue = sha256()
            for row in section:
                logical = bytearray(row)
                for offset in range(7 + 3, len(row), 7):
                    logical[offset] &= 127
                queue.update(logical)
            self.assertEqual(queue.hexdigest(), digest)
            index += visits
        self.assertEqual(index, len(rows))

    def check_neons_window(self, observations):
        # Do not synthesize an arrival for the skipped camera call. The
        # original final seven-site digest for 686 is also checked below.
        clocks, states = sha256(), sha256()
        visits = 0
        for t, low, schedule in observations:
            if t < release.ex.FIRST:
                continue
            held = 686 <= t < 775
            points = [pc for pc in release.ex.POINTS if pc != 0xCF26 or not held]
            observed = [(pc, stamp) for pc, stamp, *_ in schedule if pc in release.ex.POINTS]
            self.assertEqual([pc for pc, _ in observed], points, t)
            visits += len(observed)
            clocks.update(pack(f"<{len(points)}Q", *(stamp for _, stamp in observed)))
            states.update(release.ex.state(low))
            if t < 686:
                continue
            self.assertEqual(low[0x1F25:0x1F2C], bytes([int(held)]) * 7)
            self.assertEqual(low[0x1F4F], 6 if t < 776 else 0)
            self.assertEqual(low[0x1FD3], 0xB7)
            health = 26 + int(t >= 770) + int(t >= 774)
            self.assertEqual((low[0x9FF], low[0x1FD1]), (health, health))
            if t < 776:
                self.assertEqual(int.from_bytes(low[0x9DF:0x9E2], "little"), 151372)
                self.assertEqual(low[0x9D8 + 0x57], 133)
            if t == 776:
                self.assertEqual(visits, 2191)
                self.assertEqual(clocks.hexdigest(), "20a23ebe99799ccf3dc89901d07d99d5253730b16c99c121e7cfad9d44e69ca4")
                self.assertEqual(states.hexdigest(), "642f5a6732a97d18a8f48e46eec079a123c5a93473325ba7d8ae3e2cc005c934")
            if t >= 777:
                p = 0x09D8
                stock = int(t >= 782) + int(t >= 842)
                self.assertEqual(low[p + 0x8E:p + 0x90], bytes([stock, stock]))
                self.assertEqual((low[p + 0x57], low[p + 0x58]), (min(200, t - 642), 6 + 2 * stock))
                self.assertEqual(low[0x1838 + 12:0x1838 + 14], pack("<H", 0xFA25))
        self.assertEqual(visits, 3319)
        self.assertEqual(clocks.hexdigest(), "998046edf129a7ca8a4c484c084263a4cc98b57dd122dc0ab3d454398e52ec5c")
        self.assertEqual(states.hexdigest(), "3ccdb77b9b681861f720a1cc51c600a1377d584e69aadd9b385885bbe001dcdf")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_TASKS") and
                         Path(os.environ["XSHARP_TEST_X2_TASKS"], MOVIE.stem, "lists.bin").is_file(),
                         "Needs private Neons $D36D snapshots")
    def test_neons_live_sprite_lists(self):
        import x2_stage_task_clock as observer
        folder = Path(os.environ["XSHARP_TEST_X2_TASKS"], MOVIE.stem)
        entries = []
        with (folder / "lists.bin").open("rb") as source:
            for t, pc, *_ in observer.read_events(folder / "tasks.csv", 917):
                if pc != 0xD36D:
                    continue
                low = source.read(8192)
                self.assertEqual(len(low), 8192)
                if t >= 189:
                    entries.append(sprite_lists(low.__getitem__, lambda a: int.from_bytes(low[a:a+2], "little")))
            self.assertEqual(source.read(1), b"")
        self.check_sprite_lists(entries)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_TASKS"), "Needs the private Neons task observations")
    def test_neons_live_window(self):
        import x2_stage_task_clock as observer
        folder = Path(os.environ["XSHARP_TEST_X2_TASKS"], MOVIE.stem)
        memory = (folder / "scene-memory.bin").read_bytes()
        self.assertEqual(len(memory), 918 * 8192)
        events = {t: [] for t in range(release.ex.FIRST, 918)}
        timing = [(t, pc, stamp) for t, pc, stamp, *_ in observer.read_events(folder / "tasks.csv", 917)]
        # An interrupted task can finish during the next display, so
        # check admission counts and the ordered stream across both.
        for first, last, sites, calls, digest in (
            (189, 475, (0xCF49, 0xD25A, 0x812B), 287, "2bba1eaa77e6cf3bd752fc5654b9babc195f14f38d3eb2a05e89e99e90076ca0"),
            (476, 491, (0xCE75, 0xCF49, 0xDC50, 0xD25A, 0x812B), 14, "a012fd99f164fab091cc90d5ee01ef493366766a311396bb1ce05bf3201c98bd")
        ):
            visits = [(pc, stamp) for t, pc, stamp in timing if first <= t <= last and pc in sites]
            self.assertEqual([pc for pc, _ in visits], list(sites) * calls)
            self.assertEqual(sha256(b"".join(pack("<Q", t) for _, t in visits)).hexdigest(), digest)
        self.assertEqual({484, 491}, set(range(189, 918)) - {t for t, pc, _ in timing if pc == 0xCEA4})
        for t, pc, stamp in timing:
            if t in events and pc in release.ex.POINTS:
                events[t].append((pc, stamp))
        self.check_neons_window((t, memory[t * 8192:(t + 1) * 8192], visits) for t, visits in events.items())

    def check_landing_controls(self, rows):
        # Independent $CE75..CEA8 calls on the same scene. Reverse the
        # facing before each call and vary the pad edge or prior contact.
        p = 0x09D8
        samples = {r.phase.display: r.low for r in rows if r.phase.display in (776, 777, 778, 779, 810, 872)}
        scene = item.foreground(self.image, 1)
        item.preload(scene)

        def visit(t, facing, held, patches=()):
            q = item.ex.fork(scene)
            q._ram.update(enumerate(samples[t - 1], 0x7E0000))
            q.s, q.db, q.d = 0x136, 6, 0
            q._status(0x36)
            for offset, value in ((0x11, facing | 34), (0x69, facing), *patches):
                q.put(p + offset, value)
            old = q.word(p + 0x36)
            for offset, value in ((0x36, held), (0x38, old), (0x3A, held & ~old)):
                q.put(p + offset, value, 2)
            q.trace = item.dash.Trace(q)
            q.run(0xCE75, stop=(0xCEA4,))
            q.run(0xCEA4, stop=(0xCEA8,), limit=4000)
            return q

        for facing, forward in ((64, 0x100), (0, 0x200)):
            for i, (idle, walking) in enumerate(zip((23944, 11550, 21722, 11162), (27736, 19440, 24940, 11364))):
                q = visit(777 + i, facing, 0x4000)
                self.assertEqual(q.trace.elapsed, idle + (0 if facing else 20))
                self.assertEqual((q.word(p + 2), q.byte(p + 78)), (0x20A if i < 3 else 0, 3 - i))
                q = visit(777 + i, facing, 0x4000 | forward)
                self.assertEqual(q.trace.elapsed, walking + (0 if facing else 46 if i < 3 else 20))
                self.assertEqual((q.word(p + 2), q.byte(p + 78)), (0x204 if i < 3 else 0, 3 - i))

            times = (38300, 38502, 37454) if facing else (38466, 37614, 38668)
            for dpad, expected in zip((0, 0x100, 0x200), times):
                q = visit(811, facing, 0x4080 | dpad)
                opposite = dpad != 0 and dpad != forward
                self.assertEqual(q.trace.elapsed, expected)
                self.assertEqual((q.word(p + 2), q.byte(p + 0x52)), (0x20, 32) if opposite else (0x114, 31))
                self.assertEqual(0x08C30D in q.trace, opposite)
                # $BB49 reaches $D60C two CMP / BEQ pairs sooner from rest.
                walk = visit(811, facing, 0x4080 | dpad, ((2, 4),))
                self.assertEqual(walk.trace.start[0x08D60C] - q.trace.start[0x08D60C], 64)
                self.assertEqual(walk.trace.elapsed, expected + 64)

            for floor in (False, True):
                for direction in (0, forward):
                    patches = ((0x2B, 4 if floor else 0), (0x2E, 59 if floor else 0),
                               (0x1A, 120 if facing else 136), (0x1B, 1 if facing else 254),
                               (0x37, 0x40 | (direction >> 8)))
                    q = visit(873, facing, 0x4000 | direction, patches)
                    if not floor:
                        self.assertEqual((q.word(p + 2), q.byte(p + 0x2F)), (8, 8))
                        self.assertEqual(q.trace.elapsed, 16570 if facing else 16580)
                    elif not direction:
                        self.assertEqual((q.word(p + 2), q.byte(p + 79)), (0, 10))
                        self.assertEqual(q.trace.elapsed, 16940 if facing else 16950)
                    else:
                        self.assertEqual(q.word(p + 2), 0x204)
                        self.assertEqual(q.trace.elapsed, 22366 if facing else 22370)

    @unittest.skipUnless(MOVIE.is_file() and importlib.util.find_spec("compression"), "Needs the private BK2 and Python 3.14")
    def test_neons_prefix_is_inside_the_verified_release_stream(self):
        route = release.route
        self.assertEqual(route.full.live.digest(MOVIE).upper(), route.full.live.reference("MN")["movie_sha256"].upper())
        cpu, phase, pc, offset, pads = route.start(self.image, MOVIE, "MN")
        cpu.last = route.FIRST + len(pads) - 1
        self.assertEqual(cpu.last, 917)
        cpu.visits = {}
        cpu.floor_states = {}
        cpu.player_calls = []
        cpu.sprites = []
        cpu.trace = WallTrace(cpu, None)
        rows = list(route.game.advance(cpu, phase, pc, offset, pads))
        through_miss = [row for row in rows if row.phase.display <= 685]
        self.assertEqual(release.digest_rows(through_miss), release.read()["dispatch"])
        self.assertEqual(item.dispatch(rows[:len(through_miss) + 1]), item.read()["dispatch"])
        self.check_neons_window((r.phase.display, r.low, r.schedule) for r in rows)
        self.check_sprite_lists(cpu.sprites)
        self.check_heart_dispatches(rows)
        self.check_landing_controls(rows)
        self.assertEqual(cpu.floor_states, {t: 0 if 536 <= t < 558 or 583 <= t < 607 or 617 <= t < 644
                                            or 660 <= t < 678 or 777 <= t < 820 or 844 <= t else 8
                                            for t in range(530, cpu.last + 1) if not 686 <= t < 775})
        self.assertEqual(cpu.player_calls, [(537, 0x089BB5, 0x12), (540, 0x089AA3, 8),
                                            (562, 0x089AA3, 8), (573, 0x08BC4E, 2),
                                            (584, 0x089BB5, 0x12), (590, 0x089AA3, 8),
                                            (613, 0x01DA7D, 0x1A), (617, 0x08998F, 9), (621, 0x089C81, 10),
                                            (645, 0x08983B, 8), (661, 0x089BB5, 0x12), (664, 0x089AA3, 8),
                                            (686, 0x01E4B8, 0x19), (770, 0x01E4F4, 0x15), (774, 0x01E4F4, 0x15),
                                            (777, 0x08998F, 9), (811, 0x089C81, 10), (844, 0x08998F, 9)])
        digests = release.ex.digests(through_miss)
        for display, expected in disk.read()["dispatch"].items():
            self.assertEqual(digests[display], expected)
        for row in rows:
            if 612 <= row.phase.display <= 623:
                self.assertEqual(row.low[0x1FB3], 2 if row.phase.display == 612 else 3)
                self.assertEqual([row.low[item.K + k] for k in (7, 28, 29, 43)], [220, 146, 255, 4])
            if 627 <= row.phase.display <= 685:
                self.assertEqual([row.low[item.K + k] for k in (2, 7, 17, 22, 24, 28, 29, 43)],
                                 [4, 74, 40, 56, 112, 201, 255, 4])
            if row.phase.display == 685:
                self.assertEqual(row.low[item.K + 19], 7)
            if row.phase.display in (595, 596):
                self.assertEqual(int.from_bytes(row.low[0x1E70:0x1E72], "little"),
                                 2048 if row.phase.display == 595 else 768)
        self.assertEqual(digests["535"], [
            "2b3ac1aeba4608ee22d0de9ec62c6b6e2002e50552ac7b74eb96800852782c7d",
            "b89eacd229f2729c1aad22f010f3bf4d40398a0c3a5976a53caf7543769d4571"
        ])
        self.assertEqual(digests["544"], [
            "a31a61e5f236b166a22c5df1643eb256a1afcbeb3410a70089ceb07732c26f1f",
            "403deee82ec412ba2f8e44441d3789158bdd59349a49b1697aa7e9ec32ba3aa3"
        ])


if __name__ == "__main__":
    unittest.main()
