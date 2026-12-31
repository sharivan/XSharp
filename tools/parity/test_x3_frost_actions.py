"""Verify the two indexed dispatches and disjoint charges for X3 P02."""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

import native_x3_frost_actions as study


def saved():
    return json.loads(study.DEST.with_suffix(".json").read_bytes())


class Stored(unittest.TestCase):
    def test_partition_and_document(self):
        data = saved()
        study.fp.asm.verify(study.documents(data), study.DEST.parent)
        self.assertEqual(sum(data["totals"][:6]), 38343596)
        self.assertEqual(sum(data["totals"][9:])+38343596, 120436064)
        self.assertEqual(len(data["groups"]), 13)

    def test_control_points(self):
        data = saved()
        visits = {r[0]: r for r in data["examples"]}
        row = visits[733]
        self.assertEqual(sum(row[10:16])+sum(row[22:]), 30096)
        self.assertEqual(row[10]+row[12]+row[15], 5510)
        self.assertEqual(row[23]+5510+row[24]-230-3126, 8824)
        self.assertEqual(visits[828][12]-visits[789][12], 64)
        self.assertEqual(visits[3187][12]-visits[3565][12], 174)
        self.assertEqual(visits[350][1:5], [20, 1, 24, 0])
        self.assertEqual(visits[1120][1:7], [0, 2, 74, 0, 74, 2])

    def test_reject_double_count_and_wrong_call_boundary(self):
        data = saved()
        for name, at in (("groups", (0, 6)), ("services", (1, 2)), ("cleanup", (1, 1))):
            bad = deepcopy(data)
            bad[name][at[0]][at[1]] += 1
            with self.assertRaises(ValueError, msg=name):
                study.verify(bad)
        bad = deepcopy(data)
        bad["calls"][1][1][0][-1] += 6102
        with self.assertRaises(ValueError):
            study.verify(bad)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Private X3 USA ROM")
class Original(unittest.TestCase):
    def test_unscaled_pointer_offsets(self):
        image = study.fp.asm.load_game("X3")
        study.verify(saved(), image)
        for index in (1, 3, -2, 256):
            with self.assertRaises(ValueError):
                study.pointer(image, 0x04824B, index)
        self.assertEqual(study.pointer(image, 0x04824B, 4), 0x0483E3)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_CAPTURES"), "Private P02 observations")
    def test_reenter_examples_from_scheduler_waits(self):
        from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
        from native_x3_catfish_scenes import FROST, load_scene
        from native_x3_frost_residual import ENTRY, NEXT, origin
        image = study.fp.asm.load_game("X3")
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        scene = load_scene(root, FROST)
        interrupts = vectors(FROST)
        steps, outer = [], []

        class Timed(study.fp.Trace):
            inside = False

            def append(self, pc):
                if pc == ENTRY:
                    self.inside = True
                if not self.inside:
                    list.append(self, pc)
                    return
                if pc in (ENTRY, 0x04804B, study.BEGIN, study.END, NEXT):
                    outer.append((pc, self.elapsed))
                study.observe(self, pc, steps)
                if pc == NEXT:
                    self.inside = False
                    list.append(self, pc)
                else:
                    super().append(pc)

        def prepare(image, prior):
            if start == 1:
                state = origin.rx.read_state(root/FROST/"source.bk2", "P02")
                p, _, _ = origin.restore(image, state)
                self.assertEqual(p.low(), prior)
            else:
                p = TaskProbe(image, prior)
            p.trace = Timed(p)
            return p

        for expected in saved()["examples"]:
            i = expected[0]
            start = 1 if i == 13 else i
            while start in interrupts:
                start -= 1
            steps.clear()
            outer.clear()
            for t, p in replay_tasks(image, scene, start, i, interrupts, prepare=prepare):
                if t < i:
                    steps.clear()
                    outer.clear()
            row, _ = study.split(image, i, steps)
            self.assertEqual([pc for pc, _ in outer], [ENTRY, 0x04804B, study.BEGIN, study.END, NEXT])
            a, b, c, d, e = [t for pc, t in outer]
            self.assertEqual(row+[b-a, c-b, e-d], expected)
            if i == 733:
                with self.assertRaises(ValueError):
                    study.split(image, i, steps[:1]+steps[2:])


if __name__ == "__main__":
    unittest.main()
