"""B96–B98. Primary X2 USA Pararoid route, clipping control, receiver forks and defeat."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_x2_moth_finish as finish


def receipt():
    return json.loads(finish.DEST.with_suffix(".json").read_bytes())


def leaves(value):
    """Visit every number and missing count, including the separate shot and timing controls."""
    if isinstance(value, (list, dict)):
        for k in (value if isinstance(value, dict) else range(len(value))):
            child = value[k]
            if isinstance(child, (list, dict)):
                yield from leaves(child)
            else:
                yield value, k


class Report(unittest.TestCase):
    def test_public_page_and_all_reported_fields(self):
        data = receipt()
        self.assertEqual(finish.render(data), finish.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for section, value in data.items():
            for node, k in leaves(value):
                old = node[k]
                node[k] = 0 if old is None else old+1
                with self.subTest(section=section, field=k), self.assertRaises(ValueError):
                    finish.verify(data)
                node[k] = old
        finish.verify(data)

    def test_controls_are_pulses_on_distinct_input_bits(self):
        held = {i: finish.keys(i) for i in range(426, 1148)}
        active = lambda mask: [i for i, pad in held.items() if pad & mask]
        self.assertEqual(active(0x100), [*range(535, 588), *range(907, 940)])
        self.assertEqual(active(0x200), list(range(821, 883)))
        self.assertEqual(active(0x4000), [*range(589, 644, 2), *range(937, 964, 2)])
        self.assertEqual(active(0x8000), list(range(947, 964)))
        self.assertFalse(active(0x3CFF))

    def test_no_fire_preserves_contact_damage_and_stops_defeat(self):
        data = receipt()["controls"]
        shot, no_shot = data["final"], data["noFire"]
        self.assertEqual([row[:3] for row in shot], [[959, 4, 128], [960, 4, 128]])
        self.assertEqual([row[:3] for row in no_shot], [[959, 2, 3], [960, 2, 3]])
        self.assertEqual([row[3:] for row in shot], [row[3:] for row in no_shot])
        self.assertEqual(shot[0][-1][0], [0x08D9E9, 0x08D9EC, 28, 27, 0xD18])

    def test_handoff_fall_and_blink_are_independent(self):
        data = receipt()
        self.assertEqual([r[0] for r in data["events"]], [807, 937, 938])
        self.assertEqual([r[0] for r in data["blasts"]], list(range(965, 1126, 16)))
        counts = {i: rest for i, *rest in data["samples"]}
        self.assertEqual(counts[1066], [234, 7, 0, None, None])
        self.assertEqual(counts[1067], [None, None, None, 16, None])
        self.assertEqual(counts[1139], [None, None, None, None, 4])
        self.assertEqual(counts[1147], [None]*5)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Supply private X2 USA image and reference directory")
class Fight(unittest.TestCase):
    def test_complete_private_route_and_its_controller_forks(self):
        data = finish.evidence(load_game("X2"), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        self.assertEqual(data, receipt())


if __name__ == "__main__":
    unittest.main()
