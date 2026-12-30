"""P04. A single receiver-table offset on the last detached Frost Shield contact."""
import os
import unittest

from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_detached_damage import BODY, FIRST, HELD, ICE, ITEM, LAST, SELECT, outcome


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the private Frost Shield run and X3 USA")
class DetachedImpact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, FROST)
        cls.natural, cls.plain = outcome(ROOT, change_column=False)
        cls.selected, cls.shifted = outcome(ROOT, change_column=True)

    def test_contact_uses_the_child_id_in_both_runs(self):
        self.assertEqual((len(self.plain), len(self.shifted)), (4, LAST - FIRST + 1))
        for events, rows, index, damage, remainder, flags in (
                (self.natural, self.plain, 0xD9, 9, 3, 0x25),
                (self.selected, self.shifted, 0xCE, 15, 0xFD, 0xA4)):
            states = {e.pc: e for e in events}
            tail = [0x04CF42, 0x04CF44, 0x04CF4E] if damage == 9 else [0x04CF60]
            self.assertEqual([e.pc for e in events], [0x04CEE9, SELECT, 0x04CF11, 0x04CF40, *tail])
            self.assertEqual(states[0x04CEE9].data, 0x21)
            self.assertEqual((states[SELECT].data, states[SELECT].offset, states[SELECT].status), (0xD9, index, 4))
            loaded, result = states[0x04CF11], states[0x04CF40]
            self.assertEqual((loaded.data, loaded.status, loaded.column, loaded.hp), (damage, 0x24, 33, 12))
            self.assertEqual((result.data, result.status, result.column, result.hp), (remainder, flags, 33, 12))
            for r in rows[:4]:
                self.assertEqual((r[0x1F2F], word(r, 0x1F30), word(r, ICE + 10)), (33, ICE, 0x8021))
                self.assertEqual((word(r, ICE + 51), word(r, ICE + 53)), (1933, 1176))
                self.assertEqual((word(r, ICE + 1), word(r, ICE + 58)), (10, 125))

    def test_lock_effect_count_and_the_first_health_slot(self):
        for rows, hp, mode, lock, count, rng in (
                (self.plain, 3, 2, 8, 3, (0x18CD, 0xC64C, 0x529E, 0xF795)),
                (self.shifted, 0, 4, 1, 7, (0x9786, 0x9B07, 0xD1D8, 0x754D))):
            self.assertEqual((rows[0][BODY + 39], rows[0][BODY + 1]), (128 + hp, mode))
            self.assertEqual(rows[0][ITEM], 0)
            for i, r in enumerate(rows[:4]):
                self.assertEqual((r[ICE + 48], r[0x0A82], word(r, 0x09D6)), (lock, count, rng[i]))
            self.assertEqual((rows[1][BODY], rows[1][ITEM]), (1, 0) if hp else (0, 1))
            if not hp:
                self.assertEqual((rows[1][ITEM + 10], rows[1][ITEM + 11]), (2, 2))

    def test_effect_gate_releases_the_shields_and_charge_later(self):
        counts, original_counts, rng, items, occupancy, changes = [], [], [], [], [], {}
        for t, r in enumerate(self.shifted, FIRST):
            original = self.scene.sample(t)
            if word(r, 0x09D6) != word(original, 0x09D6):
                rng.append(t)
            if r[ITEM]:
                items.append(t)
                self.assertEqual((r[ITEM + 10], r[ITEM + 11]), (2, 2), t)
            for states, observation in ((counts, r), (original_counts, original)):
                n = sum(observation[m] != 0 and observation[m + 10] == 55 for m in range(0x1818, 0x1D18, 32))
                self.assertEqual(n, observation[0x0A82], t)
                if not states or n != states[-1][1]:
                    states.append((t, n))
            if r[HELD] and not original[HELD]:
                occupancy.append(t)
            for address in range(0x09D8, 0x0A98):
                if r[address] != original[address]:
                    changes.setdefault(address, []).append(t)
        self.assertEqual(rng, list(range(FIRST, LAST + 1)))
        self.assertEqual(items, list(range(5033, 5130)))
        self.assertEqual(original_counts, [(5032, 3), (5043, 1), (5055, 0), (5385, 4),
                                   (5447, 3), (5451, 2), (5454, 1), (5461, 0)])
        self.assertEqual(counts, [(5032, 7), (5043, 5), (5055, 4), (5086, 2), (5094, 1), (5106, 0),
                                  (5385, 4), (5443, 3), (5447, 2), (5450, 1), (5469, 0)])
        self.assertEqual(occupancy, [*range(5057, 5108), *range(5463, 5471)])
        self.assertEqual({k: len(v) for k, v in changes.items()}, {
            0x0A82: 93, 0x0A0D: 59, 0x0A55: 59, 0x0A2F: 414, 0x0A30: 209, 0x0A32: 165,
            0x0A33: 153, 0x0A5A: 381, 0x0A7D: 51, 0x0A66: 87, 0x0A67: 87})
        self.assertEqual(changes[0x0A2F], list(range(5058, 5472)))
        for read, first, second, charge, final in (
                (self.scene.sample, 5057, 5463, 201, 0x387B),
                (lambda t: self.shifted[t - FIRST], 5108, 5471, 184, 0xA69B)):
            for end, slots in ((first, (HELD, ICE)), (second, (HELD,))):
                for slot in slots:
                    self.assertEqual([word(read(end + i), slot + 1) for i in (-2, -1, 0)], [10, 266, 0])
            self.assertEqual([read(first + i)[0x0A2F] for i in (0, 1, 2)], [201, 0, 1])
            self.assertEqual((read(5294)[0x0A2F], word(read(LAST), 0x09D6)), (charge, final))

    def test_surviving_enemy_changes_the_next_body_reservation(self):
        def body_for(r):
            return [s for s in (BODY, BODY + 64) if r[s] and r[s + 10] == 6]

        for t in range(5059, 5108):
            self.assertEqual(body_for(self.scene.sample(t)), [BODY + 64])
            self.assertEqual(body_for(self.shifted[t - FIRST]), [BODY])
        self.assertEqual([self.scene.sample(t)[BODY] for t in (5120, 5121)], [1, 0])
        self.assertEqual([self.shifted[t - FIRST][ITEM + 1] for t in (5128, 5129, 5130)], [2, 4, 0])
