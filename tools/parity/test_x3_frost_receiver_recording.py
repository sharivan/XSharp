"""P02 and P04. Does the charged Frost Shield's retained mode change later contacts?"""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import replay_tasks, TaskProbe, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_receivers import BODY, POINTS, ROTOR, SHIELD, ContactControl


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
# Sample, receiver address and ID, row, HP, impact X and Y, dry timer after the visit.
CONTACTS = (
    (2837, 0x0D58, 0x11, 2, 12, 2150, 1168, 326),
    (2903, 0x0DD8, 0x11, 2, 12, 1975, 1168, 260),
    (2972, 0x1318, 0x03, 3, 12, 2008, 1152, 194),
    (2973, 0x0D98, 0x06, 3, 5, 2012, 1168, 193),
    (3018, 0x0D98, 0x11, 2, 12, 2104, 1157, 148),
    (3139, 0x0D98, 0x11, 2, 12, 1972, 1157, 27),
    (3935, 0x0D58, 0x11, 2, 12, 1929, 1161, 287),
    (4011, 0x0DD8, 0x11, 2, 12, 2106, 1168, 221),
)
# First sample, first retirement, receiver scans, dry timer decrements and projectile scans.
WINDOWS = ((2836, 3166, 894, 328, 327), (3934, 4117, 495, 164, 164))


class ReceiverProbe(TaskProbe):
    reset_mode = block_rotor = zero_response = False

    def __init__(self, image, prior):
        self.counters, self.changes = Counter(), []
        super().__init__(image, prior)
        self.counters.clear()
        self.changes.clear()
        self.control = ContactControl(self.reset_mode, self.block_rotor, self.zero_response)
        probe = self

        class Instructions(list):
            def append(self, pc):
                if pc in POINTS:
                    probe.control.before(probe, pc)
                super().append(pc)

        self.trace = Instructions()

    def run(self, *args, **kwargs):
        super().run(*args, **kwargs)
        for pc in (0x04CB74, 0x04CEDC, 0x04D781, 0x01BCFE, 0x01BC09, 0x04CC0E):
            self.counters[pc] += self.trace.count(pc)

    def _write(self, addr, value, bits):
        pc = self.trace[-1]
        if pc == 0x04CEE0:
            self.changes.append((pc, self.d, self.byte(self.d + 10), self.byte(self.d + 40),
                                 self.byte(self.d + 39), self.x, self.byte(self.x + 48)))
        if pc in (0x04CF60, 0x04EBCD, 0x079C52, 0x04CC35, 0x04EBC6):
            self.changes.append((pc, addr & 0xFFFF, value & ((1 << bits) - 1)))
        super()._write(addr, value, bits)


class ResetMode(ReceiverProbe):
    reset_mode = True


class ChangedPath:
    """Use the original controller and interrupt inputs, compare the changed outputs explicitly."""

    def __init__(self, scene):
        self.scene = scene
        self.pad = scene.pad
        self.sample = scene.sample

    def __len__(self):
        return len(self.scene)

    def check(self, p, t):
        # This path cannot use the normal unmodified reference assertion.
        pass


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private X3 Frost Shield and ROM")
class RecordedReceivers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)
        cls.vectors = vectors(FROST)

    def test_prior_attachment_and_both_exit_signatures(self):
        for t, dx, dy in ((2970, 28, -3), (2971, 22, -7)):
            state = self.scene.sample(t)
            self.assertEqual(tuple(state[ROTOR + i] for i in (0, 1, 10, 14, 39, 40, 48)),
                             (1, 2, 3, 129, 12, 3, 0))
            self.assertEqual(tuple(word(state, ROTOR + i) - word(state, SHIELD + i)
                                   for i in (5, 8)), (dx, dy))
        # A timer expiry emits a detached child. The lost attachment leaves none.
        for t, timer, lock, child in ((3166, 180, 180, 1), (4117, 125, 0, 0)):
            prior, state = self.scene.sample(t - 1), self.scene.sample(t)
            self.assertEqual((word(prior, SHIELD + 1), word(prior, SHIELD + 58)),
                             (0x0406, 1 if child else 126))
            self.assertEqual((word(state, SHIELD + 1), word(state, SHIELD + 58),
                              state[SHIELD + 48], state[SHIELD + 64]), (10, timer, lock, child))
            if child:
                self.assertEqual((state[SHIELD + 74], word(state, SHIELD + 65)), (0x21, 0x0C02))

    def test_direct_rotor_damage_precedes_body_and_late_scan(self):
        for blocked, zero in ((False, False), (True, False), (True, True)):
            class Rotor(ReceiverProbe):
                block_rotor = blocked
                zero_response = zero

            path = ChangedPath(self.scene) if blocked else self.scene
            clears, active, body, pairs, modes = [], [], [], [], []
            for t, p in replay_tasks(self.image, path, 2972, 2975, self.vectors, prepare=Rotor):
                if t == 2972:
                    order = [(pc, a, v) for pc, a, v, *_ in p.changes
                             if pc in (0x04CF60, 0x04EBCD, 0x079C52, 0x04CC35)]
                    want = [] if blocked else [(0x04CF60, SHIELD + 1, 6), (0x04EBCD, ROTOR + 1, 4),
                                               (0x079C52, BODY + 2, 4)]
                    if not zero:
                        want.append((0x04CC35, ROTOR, 0))
                    self.assertEqual(order, want)
                    self.assertEqual(p.control.encounters, 1)
                    self.assertEqual(p.byte(ROTOR + 39), 12 if blocked else 128)
                    self.assertEqual(p.byte(BODY + 38), 2 if blocked else 3)
                clears.extend((t, a) for pc, a, *_ in p.changes if pc == 0x04CC35)
                active.append(p.byte(ROTOR))
                modes.append(p.word(ROTOR + 1))
                body.append(p.word(BODY + 1))
                pairs.append(tuple(p.byte(a) for a in (0x1418, 0x1458)))
                p.changes.clear()
            self.assertEqual(active, [1, 1, 1, 0] if zero else [0] * 4)
            self.assertEqual(modes, [2, 2, 0x404, 0] if zero else [0] * 4)
            self.assertEqual(body, [0x202 if blocked else 0x402, 4, 0x404, 0])
            self.assertEqual(pairs, [(0, 0)] * 4 if blocked else [(1, 1), (1, 0), (0, 0), (0, 0)])
            want = [] if zero else [(2972, ROTOR)]
            if not blocked:
                want += [(2973, 0x1458), (2974, 0x1418)]
            self.assertEqual(clears, want)

    def test_mode_alone_preserves_all_eight_contacts_and_the_two_exits(self):
        for probe in (ReceiverProbe, ResetMode):
            scene = self.scene if not probe.reset_mode else ChangedPath(self.scene)
            contacts, altered, entries = [], [], []
            for start, retire, scans, decrements, projectile_scans in WINDOWS:
                for t, p in replay_tasks(self.image, scene, start, retire + 1, self.vectors, prepare=probe):
                    prior = self.scene.sample(t)
                    if probe.reset_mode:
                        actual = p.low()
                        if start < t < retire:
                            self.assertEqual((prior[SHIELD + 1], actual[SHIELD + 1]), (6, 2), t)
                            altered.append(t)
                            self.assertEqual(actual[:SHIELD + 1], prior[:SHIELD + 1], t)
                            self.assertEqual(actual[SHIELD + 2:], prior[SHIELD + 2:], t)
                        else:
                            self.assertEqual(actual, prior, t)
                    for pc, *info in p.changes:
                        if pc == 0x04CEE0:
                            receiver, actor, row, hp, candidate, lock = info
                            self.assertEqual((candidate, lock), (SHIELD, 0), t)
                            self.assertIn((0x04CF60, SHIELD + 1, 6), p.changes, t)
                            contacts.append((t, receiver, actor, row, hp, p.word(SHIELD + 51),
                                             p.word(SHIELD + 53), p.word(SHIELD + 58)))
                    p.changes.clear()
                    if t == retire + 1:
                        counts = p.counters
                        self.assertEqual((counts[0x04CB74], counts[0x01BC09], counts[0x04CC0E]),
                                         (scans, decrements, projectile_scans))
                        self.assertEqual(counts[0x04CEDC], counts[0x04D781])
                        self.assertEqual(p.control.encounters, int(start == 2836))
                        self.assertEqual(p.control.returns, counts[0x01BCFE])
                        entries.append(counts[0x01BCFE])
            self.assertEqual(tuple(contacts), CONTACTS)
            self.assertEqual(altered, list(range(2837, 3166)) + list(range(3935, 4117)) if probe.reset_mode else [])
            self.assertEqual(entries, [6, 2] if probe.reset_mode else [327, 163])


if __name__ == "__main__":
    unittest.main()
