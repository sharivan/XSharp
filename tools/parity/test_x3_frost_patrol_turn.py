"""P04. Controlled X3 Crablaster stride signs and the Frost Shield return hit."""
from collections import defaultdict
import os
import unittest

import annotated_routines as asm
from native_probe import Z
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from test_x3_crablaster_stride import BODY, SIGN, STORE
from test_x3_frost_arc_return import Alternate


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
SHOT = 0x10D8
ITEM = 0x1518
PROBE_SIGN = 0x07B908
LETHAL, BURST = 0x07B74F, 0x07B7CB
SPARKS = (0x13D8, 0x1418)


class Patrol(TaskProbe):
    invert = False
    offset = 0

    def __init__(self, image, prior):
        super().__init__(image, prior)
        self.events = []
        if self.offset:
            self.put(BODY + 5, self.word(BODY + 5) + self.offset, 2)
        p = self

        class Watch(list):
            def append(self, pc):
                if pc in (SIGN, PROBE_SIGN, STORE, LETHAL, BURST) and p.d == BODY:
                    p.events.append((pc, p.m, p.ix, p.x, p.p & Z, p.byte(BODY + 17), p.word(BODY + 5)))
                    # Change only the two sign decisions. Do not mirror the actor
                    # or write to its script, position, terrain or contact fields.
                    if p.invert and pc in (SIGN, PROBE_SIGN):
                        p.p ^= Z
                super().append(pc)

        self.trace = Watch()


class Reversed(Patrol):
    invert = True


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private Frost Shield and X3 USA")
class FrostTurn(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = asm.load_game("X3")
        cls.recording = load_scene(ROOT, FROST)
        cls.events = defaultdict(list)
        cls.changed = {}
        timeline = vectors(FROST)
        if set(timeline) & set(range(1120, 1418)):
            raise ValueError("Expected scheduler waits between the two casts")
        for t, p in replay_tasks(image, Alternate(cls.recording), 1120, 1416, timeline, prepare=Reversed):
            cls.changed[t] = p.low()
            for pc, *fields in p.events:
                cls.events[pc].append((t, *fields))
            p.events.clear()

        # Repeat the closing contact from the recording with its original
        # terrain offsets. Transfer only the measured integer X displacement.
        advance = sum(row[3] for row in cls.events[SIGN])

        class Forward(Patrol):
            offset = 2 * advance

        cls.short = {}
        cls.visits = defaultdict(list)
        for label, scene, probe in (("reference", cls.recording, Patrol),
                                    ("shifted", Alternate(cls.recording), Forward)):
            for t, p in replay_tasks(image, scene, 1395, 1416, timeline, prepare=probe):
                if label == "shifted":
                    cls.short[t] = p.low()
                for pc, *_ in p.events:
                    cls.visits[label, pc].append(t)
                p.events.clear()

    def test_displacements_mirror_without_a_facing_change(self):
        times = [1120 + 49 * i + j for i in range(6) for j in (0, 5)]
        self.assertEqual(self.events[SIGN], [
            (t, 16, 8, 2, 0, 0x6D, 2128 + 2 * i) for i, t in enumerate(times)
        ])
        self.assertEqual([row[0] for row in self.events[STORE]], times)
        self.assertEqual(self.events[PROBE_SIGN], [
            (1149 + 49 * i, 8, 8, 24, 0, 0x6D, 2132 + 4 * i) for i in range(5)
        ])
        for t, r in self.changed.items():
            prior = self.recording.sample(t)
            if t >= 1149:
                self.assertEqual((r[BODY + 41], prior[BODY + 41]), (24, 232), t)
            if t < 1395:
                distance = sum(a <= t for a in times) * 2
                self.assertEqual((word(r, BODY + 5), word(prior, BODY + 5)), (2128 + distance, 2128 - distance), t)
                self.assertEqual((r[BODY + 4], r[BODY + 17]), (206, prior[BODY + 17]), t)
                self.assertEqual(r[BODY + 1:BODY + 4], prior[BODY + 1:BODY + 4], t)
                self.assertEqual(r[SHOT:0x1318], prior[SHOT:0x1318], t)
            differences = [(a, r[a], prior[a]) for a in range(0x09D8, 0x0A98) if r[a] != prior[a]]
            self.assertEqual(differences, [(0x0A82, 4, 0)] if 1396 <= t <= 1414 else [], t)

    def test_repeating_from_the_last_wait_needs_only_the_actor_x_word(self):
        for t, short in self.short.items():
            long = self.changed[t]
            for lo, hi in ((0x09D6, 0x0A98), (BODY, BODY + 41), (BODY + 42, BODY + 64),
                           (SHOT, 0x1318), (0x1318, 0x1518), (ITEM, ITEM + 48)):
                self.assertEqual(short[lo:hi], long[lo:hi], (t, lo))

    def test_spark_pair_and_lethal_response(self):
        self.assertEqual(self.visits, {
            ("reference", LETHAL): [1414], ("reference", BURST): [1415],
            ("shifted", LETHAL): [1395], ("shifted", BURST): [1396],
        })
        self.assertEqual([row[0] for row in self.events[LETHAL]], [1395])
        self.assertEqual([row[0] for row in self.events[BURST]], [1396])
        for sample, x, t in ((self.recording.sample, 2104, 1414), (self.changed.__getitem__, 2152, 1395)):
            launch = sample(1395)
            self.assertEqual([(launch[m + 10], launch[m + 1], word(launch, m + 5)) for m in SPARKS],
                             [(9, 0, x - 16), (9, 0, x + 16)])
            r = sample(t)
            self.assertEqual((r[BODY + 1], r[BODY + 2], r[BODY + 39], r[SHOT + 1]), (4, 0, 128, 6))
            self.assertEqual(sample(t + 1)[BODY], 0)

    def test_drop_and_rng_intervals(self):
        for sample, t, variant in ((self.recording.sample, 1415, 0), (self.changed.__getitem__, 1396, 2)):
            r = sample(t)
            self.assertFalse(sample(t - 1)[ITEM])
            self.assertEqual((r[ITEM], r[ITEM + 1], r[ITEM + 10], r[ITEM + 11]), (1, 0, 2, variant))
        mismatch = [t for t, r in self.changed.items()
                    if word(r, 0x09D6) != word(self.recording.sample(t), 0x09D6)]
        self.assertEqual(mismatch, list(range(1396, 1415)))


if __name__ == "__main__":
    unittest.main()
