"""Check native X1 contact decisions without requiring the engine to stay divergent."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_player_contacts as contacts


class PlayerContacts(unittest.TestCase):
    def setUp(self):
        self.baseline = dict(samples=[[7, 13]]*481, accepted=[[0, 0], [2, 1]])

    def test_compaction_respects_order_and_rejects_bad_coordinates(self):
        self.baseline["samples"][3] = [7, 14]
        encoded = contacts.compact(self.baseline)
        self.assertEqual([p["count"] for p in encoded["poses"]], [3, 1, 477])
        self.assertEqual(contacts.expand(encoded), self.baseline)
        encoded["poses"][0]["count"] = 0
        with self.assertRaises(ValueError):
            contacts.expand(encoded)
        for value in ([16, 1], [2, -24], [0, 0], [True, 1], [1.5, 2], [1]):
            with self.subTest(value=value), self.assertRaises(ValueError):
                contacts.compact(dict(self.baseline, accepted=self.baseline["accepted"]+[value]))

    def test_fixed_pose_and_hit_can_match_and_new_mismatches_are_located(self):
        actual = deepcopy(self.baseline)
        d = contacts.compare(self.baseline, actual)
        self.assertEqual((d["firstPose"], d["differentPoses"], d["commonHits"]), (None, 0, 2))
        self.assertEqual((d["nativeOnly"], d["managedOnly"]), (0, 0))
        actual["samples"][-1] = [7, 14]
        actual["accepted"] = [[0, 0], [0, 1], [0, 2]]
        d = contacts.compare(self.baseline, actual)
        self.assertEqual((d["firstPose"], d["differentPoses"], d["commonHits"]), (481, 1, 1))
        self.assertEqual((d["nativeOnly"], d["managedOnly"]), (1, 2))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set X1 USA v1.0")
    def test_all_holds_and_both_axes_execute_the_real_predicate(self):
        d = contacts.recorded(contacts.asm.load_game("X1"))
        contacts.asm.verify(contacts.documents(d), contacts.DEST)
        self.assertEqual(set(d["inputs"]), set(contacts.FILES))
        self.assertEqual(d["native"]["poses"], [dict(count=481, position=[32785, 37097])])
        expected = [[x, y] for y in range(-22, 23) for x in range(-14, 15)]
        self.assertEqual(contacts.expand(d["native"])["accepted"], expected)
        self.assertEqual(d["native"]["hits"], 1305)


if __name__ == "__main__":
    unittest.main()
