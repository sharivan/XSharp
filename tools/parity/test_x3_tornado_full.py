"""P04. Independent post and return checks for the two charged drills."""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

import native_x3_tornado_full as tf


def receipt():
    return json.loads(tf.DEST.with_suffix(".json").read_bytes())


class Tornado(unittest.TestCase):
    def test_closest_ack_and_the_first_changed_poll(self):
        phase = tf.cpu.clk.Phase(1417, 6144143172, False)
        def advance(delta):
            return tf.timing(phase, {0x812E: 334972+delta, 0x8131: 335004+delta})
        self.assertEqual(advance(0), (11884, (0x8103, 112)))
        self.assertEqual(advance(16), (11868, (0x8103, 128)))
        self.assertEqual(advance(18), (11866, (0x8106, 108)))
        self.assertEqual(advance(54), (11830, (0x8103, 112)))
        with self.assertRaises(ValueError):
            tf.timing(phase, {0x812E: 334972, 0x8131: 335012})
        with self.assertRaises(ValueError):
            advance(11706)

    def test_reject_wrong_post_and_charge_windows(self):
        data = receipt()
        self.assertEqual(tf.render(data), tf.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key in ("pending", "inputs", "origin", "images", "lowBytes", "callbacks", "transfers", "payload"):
            with self.assertRaises(ValueError):
                tf.verify(dict(data, **{key: data[key]+1}))
        for i, j, value in ((1, 1, "008103"), (3, 9, 0x210), (7, 11, 0), (12, 8, 11882), (14, 1, "008103")):
            wrong = deepcopy(data)
            wrong["windows"][i][j] = value
            with self.assertRaises(ValueError):
                tf.verify(wrong)
        for key, entry in (("sites", "009C54"), ("vectors", "008106"), ("totals", "pageReads")):
            wrong = deepcopy(data)
            wrong[key][entry] -= 1
            with self.assertRaises(ValueError):
                tf.verify(wrong)
        data["spans"][0][1] += 1
        with self.assertRaises(ValueError):
            tf.verify(data)

    def test_short_display_removes_four_cpu_clocks(self):
        at = {0x812E: 334972, 0x8131: 335004}
        odd = tf.cpu.clk.Phase(1, 0, True)
        self.assertEqual(tf.timing(odd, at), (11880, (0x8103, 116)))


@unittest.skipUnless(all(os.getenv(k) for k in ("XSHARP_TEST_ROM_X3", "XSHARP_TEST_X3_CATFISH_END",
                                                  "XSHARP_TEST_X3_CAPTURES")), "Needs both private playbacks")
class PrivateReplay(unittest.TestCase):
    def test_all_polls_without_stack_inputs(self):
        pair = Path(os.environ["XSHARP_TEST_X3_CATFISH_END"])
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        self.assertEqual(tf.evidence(pair, root), receipt())


if __name__ == "__main__":
    unittest.main()
