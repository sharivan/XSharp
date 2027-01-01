"""P02. Change only the post-camera visits of occupied X3 Frost pieces during recovery."""
from collections import Counter
import unittest

from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_detached_damage import LAST
from native_x3_frost_effect_dispatch import SLOTS, dispatch
from native_x3_frost_fragment_probe import AVAILABLE, FROZEN, MOTION, ROOT, camera_run
from test_x3_catfish_managed_frost_earth import point
from test_x3_frost_effect_dispatch import HOLDS


def active(r):
    return {m: point(r, m) for m in SLOTS if r[m] and r[m + 10] in (54, 55)}


def observed(trial, *, run_held):
    slots = {}
    output = {}
    for t, visit in trial.items():
        if run_held or not visit.late.frozen:
            slots = {}
            for m, _, _, _, _, _, remains, x, y in visit.fragments:
                if remains:
                    if m in slots or m not in SLOTS:
                        raise ValueError(f"Unexpected active fragment at {t}")
                    slots[m] = [x, y]
        output[t] = slots
    return output


def pixels(slots):
    return {m: (x >> 8, y >> 8) for m, (x, y) in slots.items()}


@unittest.skipUnless(AVAILABLE, "Requires X3 USA, private Frost Shield, initial WRAM and enemy metadata")
class FrostFreeze(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, FROST)
        cls.normal = camera_run(MOTION)
        cls.trial = camera_run(FROZEN)
        cls.before = observed(cls.normal, run_held=False)
        cls.after = observed(cls.trial, run_held=True)

    def test_only_three_holds_have_fragments_and_keep_the_last_camera(self):
        self.assertEqual(len(self.trial), 5503)
        shifts = Counter()
        frozen, advanced = [], []
        for t, visit in self.trial.items():
            prior = self.normal[t]
            self.assertEqual((visit.main, visit.held, visit.before, visit.player, visit.late),
                             (prior.main, prior.held, prior.before, prior.player, prior.late), t)
            if visit.late.frozen:
                frozen.append(t)
                self.assertFalse(prior.fragments, t)
                if visit.fragments:
                    advanced.append(t)
                    for m, x, y, existed, _, _, remains, _, _ in visit.fragments:
                        self.assertEqual((x, y), (word(self.scene.sample(t), 0x1E5D) - 1280, 128), t)
                        shifts[existed, remains] += 1
                        if not remains:
                            self.assertEqual((t, m), (351, 0x1878))
        self.assertEqual((len(frozen), shifts), (37, {(1, 1): 69, (1, 0): 1}))
        self.assertEqual(advanced, [t for first, last, _, _ in HOLDS for t in range(first, last + 1)])

    def test_each_dispatch_choice_matches_its_cpu_control_up_to_the_unforced_cursor(self):
        skipped, _ = dispatch(ROOT, suppress=True)
        for t in range(349, 777):
            self.assertEqual(self.before[t], active(skipped[t].ram), t)
            self.assertEqual(self.after[t], active(self.scene.sample(t)), t)
        self.assertEqual([t for t in range(349, 777) if self.before[t] != self.after[t]],
                         [*range(349, 379), *range(721, 777)])

    def test_later_residuals_require_a_separate_slot_and_motion_check(self):
        rows, slots, amount, integer = [], [], [], []
        affected, original = 0, 0
        for t, current in self.after.items():
            expected = active(self.scene.sample(t))
            affected += current != self.before[t]
            original += self.before[t] != expected
            if current != expected:
                rows.append(t)
            if current.keys() != expected.keys():
                slots.append(t)
            if len(current) != len(expected):
                amount.append(t)
            if pixels(current) != pixels(expected):
                integer.append(t)
        self.assertEqual((LAST, affected, original, len(integer)), (5515, 1196, 1212, 83))
        # The fragment-only host omits other effect reservations. The
        # full stage test in test_x3_frost_live_order checks actual slots.
        self.assertEqual(rows, list(range(3191, 3274)))
        self.assertEqual(slots, rows)
        self.assertEqual(amount, [])
        for t in rows:
            # Two reused slots retain different low position bytes in
            # this reduced host. Check both fractions and all other slots.
            expected = active(self.scene.sample(t))
            x, y = expected.pop(0x18D8)
            expected[0x18F8] = [x + 32, y]
            if 0x1918 in expected:
                expected[0x1918][1] += 64
            self.assertEqual(self.after[t], expected, t)
