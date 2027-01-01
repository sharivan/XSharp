"""P04. Body and projectile contacts in the X3 Frost Shield recording."""
from collections import defaultdict
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from x3_task_work import CameraTrace, cost


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
# Contact, receiver D, source ID, incoming HP, contact damage, action and vertical speed.
HITS = ((3182, 0x0D58, 6, 22, 2, 0x0206, 0x0253), (3560, 0x13D8, 9, 20, 3, 0x0208, 0xFF40))
PLAYER, PARENT = 0x09D8, 0x10D8
WATCH = {0x04CD74, 0x04CD77, 0x04CE04, 0x04CE0D, 0x04CE26, 0x0390BF,
         0x04B900, 0x04863E, 0x04865F, 0x04AF7F, 0x04AF84, 0x048696,
         0x0481F4, 0x0481FC, 0x04A5E0, 0x04A5E6, 0x01BBF1, 0x01BC02, 0x02D9BB}


class RecoilProbe(TaskProbe):
    def __init__(self, image, prior):
        self.events = []
        super().__init__(image, prior)
        self.events.clear()

    def _write(self, addr, value, bits):
        if self.trace and (pc := self.trace[-1]) in WATCH:
            before = self.byte(addr) if bits == 8 else self.word(addr)
            self.events.append((pc, self.d, addr & 65535, before, value & ((1 << bits) - 1), self.m, self.ix))
        super()._write(addr, value, bits)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the private Frost Shield run and X3 USA")
class Recoil(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image, cls.scene = asm.load_game("X3"), load_scene(ROOT, FROST)
        cls.events = defaultdict(list)
        for t, *_ in HITS:
            # Independent windows. Each starts at the preceding scheduler wait.
            for start, end in ((t, t + 2), (t + 30, t + 33), (t + 90, t + 91)):
                for i, p in replay_tasks(image, cls.scene, start, end, vectors(FROST), prepare=RecoilProbe):
                    cls.events[i].extend(p.events)
                    p.events.clear()

    def test_contact_work_separates_the_pair_and_latches_protection_for_later_attackers(self):
        def observe(image, prior):
            cpu = TaskProbe(image, prior)
            cpu.trace = CameraTrace(cpu)
            return cpu

        image = asm.load_game("X3")
        for t, _, family, *_ in HITS:
            with self.subTest(t=t):
                (_, cpu), = replay_tasks(image, self.scene, t, t, vectors(FROST), prepare=observe)
                trace = cpu.trace
                end = trace.index(0x04CE3B) + 1
                start = max(i for i in range(end) if trace[i] == 0x04CB46)
                (a, b), = [(a, b) for a, b, *_ in trace.collisions.calls if start < a < b < end]

                def cycles(first, last):
                    return sum(cost(*trace.operations[i], trace[i + 1]) for i in range(first, last))

                self.assertEqual(3136 if family == 6 else 3082, cycles(a, b))
                self.assertEqual(2130, cycles(start, a) + cycles(b, end))
                self.assertLess(b, trace.index(0x04CD74))
                later = trace[end:trace.index(0x00DA3A, end)]
                self.assertEqual(0 if family == 6 else 3, later.count(0x04CB46))
                self.assertEqual(later.count(0x04CB46), later.count(0x04CB59))

    def test_body_and_shot_mark_hp_immediately_and_leave_the_old_action(self):
        for t, source, kind, hp, damage, action, speed in HITS:
            prior, r = self.scene.sample(t - 1), self.scene.sample(t)
            self.assertEqual((prior[source + 10], prior[source + 38], prior[0x09FF]), (kind, damage, hp))
            after = hp - damage
            self.assertEqual([e for e in self.events[t] if e[1] == source], [
                (0x04CD74, source, 0x0A08, 0, 1, 8, 16),
                (0x04CD77, source, 0x0A62, 0, 1, 8, 16),
                (0x04CE04, source, 0x09FF, hp, after, 8, 16),
                (0x04CE0D, source, 0x0A7B, 0, 0x8E, 8, 16),
                (0x04CE26, source, 0x09FF, after, after | 128, 8, 16)])
            self.assertEqual((word(r, 0x09DA), word(r, 0x09F2), word(r, 0x09F4)), (action, 0, speed))
            self.assertEqual((r[0x09FF], r[0x0A7B], r[0x0A08], r[0x0A62]), (after, 0x8E, 1, 1))
            self.assertIn((0x0390BF, 0, 0x09FF, after | 128, after, 8, 16), self.events[t])

    def test_next_visit_applies_the_same_impulse_and_both_protection_boundaries(self):
        for t, *_ in HITS:
            r, recoil = self.scene.sample(t + 1), self.events[t + 1]
            self.assertEqual((word(r, 0x09DA), r[0x0A7B], r[0x0A08]), (0x020E, 0, 8))
            self.assertEqual((word(r, 0x09F2), word(r, 0x09F4)), (0xFF76, 0x0200))
            self.assertEqual([e[0] for e in recoil if e[1] == PLAYER],
                             [0x04B900, 0x04863E, 0x04865F, 0x04AF7F, 0x04AF84])
            self.assertEqual(word(self.scene.sample(t + 2), 0x09F4), 0x01C0)
            self.assertEqual([self.scene.sample(i)[0x09DA] for i in range(t + 1, t + 31)], [14] * 30)
            end = t + 31
            self.assertEqual(word(self.scene.sample(end), 0x09DA), 0 if t == 3182 else 0x0208)
            self.assertIn((0x048696, PLAYER, 0x0A43, 0, 60, 8, 8), self.events[end])
            self.assertEqual([self.scene.sample(i)[0x0A43] for i in range(end, end + 61)], list(range(60, -1, -1)))
            for i, before in ((end + 1, 60), (end + 59, 2), (end + 60, 1)):
                self.assertIn((0x0481F4, PLAYER, 0x0A43, before, before - 1, 8, 8), self.events[i])
            self.assertIn((0x0481FC, PLAYER, 0x0A08, 8, 0, 8, 8), self.events[t + 91])

    def test_late_shield_refreshes_the_firing_timer_after_the_second_hit(self):
        def timer(t):
            return [(pc, d, a, b) for pc, d, addr, a, b, _, _ in self.events[t] if addr == 0x0A28]

        self.assertEqual(timer(3183), [(0x04865F, PLAYER, 255, 0)])
        self.assertEqual(timer(3560), [(0x04A5E0, PLAYER, 18, 17), (0x01BBF1, PARENT, 17, 18)])
        self.assertEqual(timer(3561), [(0x04865F, PLAYER, 18, 0), (0x01BBF1, PARENT, 0, 1)])
        self.assertEqual([e[0] for e in self.events[3561] if e[1] == PARENT],
                         [0x01BBF1, *([0x02D9BB] * 4), 0x01BC02])
        r = self.scene.sample(3561)
        self.assertEqual((word(r, PARENT + 1), word(r, PARENT + 58), r[0x0A82]), (10, 350, 4))
        self.assertEqual([self.scene.sample(t)[0x0A28] for t in range(3561, 3592)], [1] * 31)
        self.assertEqual(timer(3592), [(0x04A5E0, PLAYER, 1, 0)])

    def test_rebinding_the_same_image_at_timer_underflow_sets_both_armor_requests(self):
        image = asm.load_game("X3")
        for t, incoming, script, cell, ticks in ((3215, 0, 0xCEBD, 0, 80), (3592, 1, 0xCF24, 25, 3)):
            before, after = self.scene.sample(t - 1), self.scene.sample(t)
            self.assertEqual(before[PLAYER + 0x50], incoming)
            self.assertEqual(word(before, PLAYER + 20), script)
            self.assertEqual(before[PLAYER + 23], cell)
            for timer in (0, 1):
                cpu = TaskProbe(image, before)
                pc = cpu.admit(self.scene.pad(t), word(after, 0x2FD))
                cpu.put(PLAYER + 0x50, timer)
                cpu.step(pc, vectors(FROST).get(t + 1))
                if timer == incoming:
                    self.scene.check(cpu, t)
                prefix = cpu.trace[:cpu.trace.index(0x048090)]
                self.assertEqual(0x04B8F6 in prefix, timer == 0)
                self.assertEqual(0x04B9AD in prefix, timer == 0)
                self.assertEqual(cpu.word(PLAYER + 20), script)
                self.assertEqual(cpu.byte(PLAYER + 19), ticks - (timer if cell == 0 else 0))
                raw = cell | (128 if timer == 0 else 0)
                self.assertEqual([cpu.byte(slot + 23) for slot in (PLAYER, 0x0AE8, 0x0B28)], [raw] * 3)

    def test_neutral_fall_binds_before_the_arm_selector_expires(self):
        for t, action, image, ticks, remaining, selector in (
                (3590, 0x020E, 51, 4, 1, 0),
                (3591, 0x0208, 25, 4, 1, 0),
                (3592, 0x0208, 25, 3, 0, 0),
                (3593, 0x020A, 28, 2, 255, 80)):
            r = self.scene.sample(t)
            self.assertEqual((word(r, PLAYER + 2), r[PLAYER + 23] & 127, r[PLAYER + 19],
                              r[PLAYER + 0x50], r[PLAYER + 0x6F]), (action, image, ticks, remaining, selector))
        self.assertIn((0x04A5E6, PLAYER, PLAYER + 0x6F, 0, 80, 8, 8), self.events[3593])
