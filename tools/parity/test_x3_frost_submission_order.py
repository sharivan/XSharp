"""P02. Gameplay OBJ groups, address order and delayed rotor dispatch."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_schedule import FROST_VECTORS


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class Submissions(list):
    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu
        self.groups = ()
        self.packed = []
        self.claims = []
        self.rotor_y = []

    def append(self, pc):
        super().append(pc)
        if pc in (0x079D33, 0x07B93D):
            self.claims.append((self.cpu.d, self.cpu.x, self.cpu.a & 255))
        if (pc == 0x02D636 and self.cpu.d == 0x1318) or (pc == 0x038F70 and self.cpu.x == 0x1318):
            self.rotor_y.append((pc, word(self.cpu.low(), 0x1320)))
        if pc == 0x038DAE:
            self.memory = self.cpu.low()
            self.groups = tuple(tuple(word(self.memory, 0x700 + 64 * group + 2 * n)
                                      for n in range(self.memory[0xE8 + group])) for group in range(6))
        if pc == 0x038F70:
            self.packed.append(self.cpu.x)


def observe(image, prior):
    probe = TaskProbe(image, prior)
    probe.trace = Submissions(probe)
    return probe


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class FrostOrder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)

    def submit(self, sample):
        (_, cpu), = replay_tasks(self.image, self.scene, sample, sample, FROST_VECTORS, prepare=observe)
        trace = cpu.trace
        self.assertEqual(len(trace.groups), 6)
        self.assertEqual((word(trace.memory, 0xE4), trace.memory[0xE6]), (16, 4))
        expected = []
        for group, selector in zip(trace.groups, (0xFF, 0, 2, 4, 6, 8), strict=True):
            if selector == 4:
                expected.extend((0xB28, 0xAE8, 0x9D8))
            for slot in group:
                self.assertEqual(trace.memory[slot + 18], selector)
                self.assertEqual((trace.memory[slot + 17] >> 4) & 3, 2)
                expected.append(slot)
        self.assertEqual(trace.packed, expected)
        return trace

    def test_recovery_exit_checks_then_reanchors_the_rotor_before_packing(self):
        for frame, old, new in ((358, 1077, 1078), (3971, 1064, 1063), (4368, 1075, 1074)):
            with self.subTest(frame=frame):
                trace = self.submit(frame)
                self.assertEqual(trace.rotor_y, [(0x02D636, old), (0x038F70, new)])
                self.assertLess(trace.index(0x079BE3), trace.index(0x038DAE))
                self.assertEqual(word(trace.memory, 0xD98 + 8), new)

    def test_the_lethal_receiver_scan_skips_submission_before_breakup(self):
        for frame, slot in ((2033, 0xD98), (2043, 0x1358), (2058, 0xD58),
                            (2973, 0xD98), (3191, 0xD58), (4375, 0x1358)):
            with self.subTest(frame=frame):
                trace = self.submit(frame)
                self.assertIn(0x04D784, trace)
                self.assertEqual(trace.memory[slot:slot+3], bytes((1, 4, 0)))
                self.assertNotIn(slot, trace.packed)

    def test_same_plane_requires_both_queue_and_dispatch_order(self):
        self.assertEqual(self.submit(119).groups[1:3], ((0x1858,), (0x1878,)))
        self.assertEqual(self.submit(120).groups[1], (0x1858, 0x1898))
        self.assertEqual(self.submit(292).groups[1:5], (
            (0x10D8, 0x1518, 0x1858, 0x1898, 0x1958), (),
            (0x1358, 0x1398, 0x0D98), (0x1318, 0x18D8, 0x1918)))
        self.assertEqual(self.submit(336).groups[2], (0x1978,))
        self.assertEqual(self.submit(583).groups[1], (0x10D8, 0x1118, 0x1858))
        for t, active in ((722, 0x1858), (733, 0x1878)):
            groups = self.submit(t).groups
            self.assertEqual(groups[1], (0x10D8, 0x1118, 0x1518, active, active + 64, 0x1958))
            self.assertEqual(groups[2], (0xB48,))
            self.assertEqual(groups[3], (0xD98,))
            self.assertEqual(groups[4], (0x1318, active + 128, active + 192))

    def test_ring_clipping_and_animation_restart_use_separate_paths(self):
        for t, draw, restart, visible in ((5118, True, False, True), (5119, False, True, False),
                                          (5120, True, False, False)):
            trace = self.submit(t)
            self.assertEqual(0x04F17F in trace, draw)
            self.assertEqual(0x04F184 in trace, restart)
            self.assertEqual(0x1358 in trace.groups[3], visible)
            self.assertEqual(bool(trace.memory[0x1358 + 14] & 128), visible)

    def test_body_address_orders_simultaneous_projectile_claims(self):
        self.assertEqual(self.submit(4159).claims, [(0xD98, 0x1398, 4), (0xD98, 0x13D8, 4)])
        self.assertEqual(self.submit(4160).claims, [
            (0xD58, 0x1418, 4), (0xD58, 0x1458, 4),
            (0xDD8, 0x1498, 9), (0xDD8, 0x14D8, 9)])
        self.assertEqual(self.submit(4232).claims, [(0xD58, 0x1418, 4), (0xD58, 0x1458, 4)])

    def test_earth_commander_and_rotor_submit_debris_to_the_same_list(self):
        for sample, caller, first, images in ((2034, 0x079B6A, 0x18D8, (25, 25, 26, 26)),
                                              (2044, 0x04EBDA, 0x1978, (25, 26))):
            trace = self.submit(sample)
            self.assertLess(trace.index(caller), trace.index(0x02D9E5, trace.index(caller)))
            for i, image in enumerate(images):
                slot = first + 32*i
                self.assertEqual((trace.memory[slot+10], trace.memory[slot+18],
                                  trace.memory[slot+23] & 127), (0x2B, 2, image))
                self.assertNotIn(slot, trace.packed)
        for t, slots in ((2035, (0x18D8, 0x1918)), (2036, (0x18F8, 0x1938)),
                         (2045, (0x18D8, 0x1918, 0x1998)), (2046, (0x18F8, 0x1938, 0x1978))):
            self.assertEqual(self.submit(t).groups[2], slots)

    def test_initialization_precedes_the_first_submission(self):
        for t in (242, 691):
            self.assertNotIn(0xD58, self.submit(t).packed)
            self.assertIn(0xD58, self.submit(t + 1).packed)
        for t in (264, 712):
            first = self.submit(t)
            self.assertNotIn(0xD98, first.packed)
            self.assertNotIn(0x1318, first.packed)
            setup = self.submit(t + 1)
            self.assertIn(0xD98, setup.packed)
            self.assertNotIn(0x1318, setup.packed)
            rotor = self.submit(t + 2)
            self.assertIn(0x1318, rotor.packed)
            self.assertEqual(rotor.memory[0x1318 + 23] & 127, 4)

    def test_the_detached_ice_trail_resets_the_selector_and_follows_lower_effect_slots(self):
        slot = 0x18D8
        start = self.submit(5024)
        self.assertIn(0x02F299, start)
        self.assertNotIn(slot, start.packed)
        for previous in (2, 6, 255):
            cpu = observe(self.image, self.scene.sample(5023))
            pc = cpu.admit(self.scene.pad(5024), word(self.scene.sample(5024), 0x2FD))
            cpu.put(slot + 18, previous)
            cpu.step(pc, FROST_VECTORS.get(5025))
            self.assertEqual(cpu.byte(slot + 18), 0)
            self.assertNotIn(slot, cpu.trace.packed)
        for t in range(5025, 5031):
            queue = self.submit(t).groups[1]
            self.assertEqual((queue[0], queue[-1]), (0x1118, slot))
            self.assertTrue(all(0x1818 <= item < slot for item in queue[1:-1]))
        self.assertNotIn(slot, self.submit(5031).packed)

    def test_released_dust_cannot_split_an_earlier_weapon_submission(self):
        self.assertEqual(self.submit(572).groups[1], (0x1858, 0x1878, 0x18D8))
        self.assertEqual(self.submit(573).groups[1], (0x10D8, 0x1858, 0x1878, 0x18D8))

    def test_charged_pass_follows_the_pickup_and_intact_shell_uses_the_earlier_list(self):
        self.assertEqual(self.submit(2839).groups[1][:2], (0x1518, 0x10D8))
        self.assertEqual(self.submit(3166).groups[1], (0x1518, 0x1118, 0x18D8, 0x18F8))
        for t, slots in ((5034, (0x1918,)), (5035, (0x18B8, 0x18F8, 0x1938))):
            trace = self.submit(t)
            self.assertEqual(trace.groups[2], slots)
            self.assertEqual(trace.groups[4], (0xD58,))
            for slot in slots:
                self.assertIn(trace.memory[slot + 23] & 127, range(13, 17))
