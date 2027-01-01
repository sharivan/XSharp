"""P02. Match the managed spark and dust reservations to four CPU choices."""
import unittest

from native_x3_catfish_scenes import FROST, load_scene
from native_x3_frost_dash_probe import BEGIN, COMBINED, CONTROL, LIMIT, OWNER, REUSE, VISIT, dash_profiles
from native_x3_frost_fragment_probe import AVAILABLE, ROOT
from native_x3_frost_spark_probe import DUST, SPARK, dash_slots, spark_run
from test_x3_catfish_managed_frost_freeze import active
from test_x3_frost_spark_action import LATER, SITE


# All four controls now have the production recovery predicate. OWNER and
# COMBINED additionally force the same removal in the diagnostic host.
VISITS = {CONTROL: False, VISIT: True, OWNER: False, COMBINED: True}


def occupied(record):
    return {m: kind for m, (kind, _) in record.slots.items()}


@unittest.skipUnless(AVAILABLE, "Requires X3 USA, private Frost Shield, initial WRAM and enemy metadata")
class ManagedSpark(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.runs = dash_profiles()
        cls.scene = load_scene(ROOT, FROST)

    def test_retained_movement_predicate_through_the_resumed_update(self):
        for name, trial in self.runs.items():
            visit = VISITS[name]
            for first, resumed in ((349, 358), (763, 768)):
                for t in range(first, resumed + 1):
                    f = trial[t]
                    self.assertEqual((f.frozen, f.held, f.dashing), (t != resumed, t != first, True), (name, t))
            self.assertEqual(trial[349].slots[SITE], (SPARK, 14 if visit else 13))
            self.assertEqual(trial[763].slots[SITE], (SPARK, 2 if visit else 1))
            for t in (350, 764):
                self.assertEqual(SITE in trial[t].slots, not visit, (name, t))
            self.assertNotIn(SITE, trial[358].slots)
            self.assertNotIn(SITE, trial[768].slots)

    def test_three_independent_slot_sets(self):
        for name, visit in VISITS.items():
            spark, dust, ice = [], [], []
            for t in range(BEGIN, LIMIT + 1):
                r = self.scene.sample(t)
                trial = self.runs[name][t]
                self.assertEqual(trial.main, self.runs[CONTROL][t].main, (name, t))
                expected, actual = dash_slots(r), occupied(trial)
                for kind, changes in ((SPARK, spark), (DUST, dust)):
                    if {m for m in expected if expected[m] == kind} != {m for m in actual if actual[m] == kind}:
                        changes.append(t)
                if trial.pieces != active(r):
                    ice.append(t)
            expected = [] if visit else [*range(350, 358), *range(764, 768)]
            self.assertEqual((spark, dust, ice), (expected, [], []), name)

    def test_the_corresponding_cpu_paths_explain_both_early_holds(self):
        for name, visit in VISITS.items():
            rows = spark_run(ROOT, visit=visit, owner=True)
            for t, cpu in rows.items():
                if t <= LIMIT:
                    trial = self.runs[name][t]
                    self.assertEqual(dash_slots(cpu.ram), occupied(trial), (name, t))
                    self.assertEqual(active(cpu.ram), trial.pieces, (name, t))

    def test_late_exit_agrees_despite_shifted_slots_in_the_restricted_host(self):
        rows = spark_run(ROOT, visit=True, owner=True)
        trial = self.runs[COMBINED]
        prior = self.scene.sample(3952)
        self.assertEqual((prior[0x18E2], prior[0x1902]), (2, DUST))
        self.assertEqual(occupied(trial[3952]), {0x1938: DUST})
        for t in range(3962, 3972):
            native = dash_slots(rows[t].ram)
            projected = occupied(trial[t])
            spark = SPARK if t == 3962 else None
            self.assertEqual((native.get(0x18F8), native.get(0x1918)), (DUST, spark), t)
            self.assertEqual((projected.get(0x1938), projected.get(0x1958)), (DUST, spark), t)
            self.assertEqual(sorted(native.values()), sorted(projected.values()), t)

    def test_resumed_action_keeps_the_slot_and_its_fraction_through_reuse(self):
        first, second = self.runs[CONTROL], self.runs[COMBINED]
        # Suppressing the action check on the CPU still diverts this slot
        # to dust. With the actual check, skipping the held effect pass
        # affects only the visible lifetime of the spark in these windows.
        shifted = spark_run(ROOT, visit=False, owner=False)
        self.assertEqual(dash_slots(shifted[779].ram).get(LATER), DUST)
        self.assertIn(SITE, active(shifted[787].ram))
        self.assertNotIn(LATER, active(shifted[787].ram))
        for trial in self.runs.values():
            self.assertNotIn(LATER, trial[779].slots)
            self.assertNotIn(SITE, trial[787].pieces)
            self.assertIn(LATER, trial[787].pieces)
            self.assertEqual(trial[787].pieces[LATER][1] & 255, 64)
            self.assertEqual(trial[847].pieces[LATER][1] & 255, 160)
        for t in range(848, 2059):
            self.assertEqual(self.scene.sample(t)[LATER], 0, t)
            self.assertEqual(self.scene.sample(t)[LATER + 7], 160, t)
        for t in range(2059, REUSE + 1):
            r = self.scene.sample(t)
            self.assertEqual(second[t].pieces, active(r), t)
            self.assertEqual(first[t].main, second[t].main, t)
            self.assertEqual(first[t].pieces, second[t].pieces, t)
        self.assertNotIn(LATER, second[REUSE + 1].pieces)
        self.assertEqual([trial[2059].pieces[LATER][1] & 255 for trial in (first, second)], [160, 160])
