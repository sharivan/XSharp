"""P04. X2 Moth cell replacement, fragment lifetime and clocks between two recordings."""

import json
import os
from pathlib import Path
import unittest

import native_x2_moth_passage as m


def receipt():
    return json.loads(m.DEST.with_suffix(".json").read_bytes())


class PassageTests(unittest.TestCase):
    def test_only_one_alternating_field_count_reaches_the_second_start(self):
        phase = m.reach.moth.vblank_phase
        start, goal = phase(1, 2513304612), phase(1, 2892112572)
        self.assertEqual(m.duration(start, 967, goal), 93)
        self.assertEqual(m.duration(start, 1060, goal), 0)
        self.assertEqual([start.at(d).origin for d in (968, 1060, 1061)],
                         [2858877536, 2891755208, 2892112572])
        for target in (type(goal)(1, goal.origin, True), type(goal)(1, goal.origin+2, False),
                       start.at(965)):
            with self.assertRaises(ValueError):
                m.duration(start, 967, target)

    def test_two_independent_random_pairs_for_each_allocated_child(self):
        self.assertEqual(m.advance_rng(0xA713), 0xF508)
        self.assertEqual(m.advance_rng(0xF508), 0xDFE7)
        data = receipt()
        children = m.check_children(data)
        self.assertEqual([len(p["children"]) for p in data["parents"]], [4, 4, 4, 4, 4, 4, 4, 0, 1, 0])
        self.assertEqual([len(p["free"]) for p in data["parents"]], [4, 4, 4, 4, 4, 4, 4, 1, 2, 1])
        self.assertEqual([(c["slot"], c["select"], c["speed"]) for c in children[:2]],
                         [(0x1898, 59, 75), (0x18F8, 61, 77)])
        self.assertEqual(sum(c["requests"] for c in children), 1028)
        children[1]["speed"] = children[0]["speed"]
        with self.assertRaisesRegex(ValueError, "Reused draw"):
            m.check_children(data)

    def test_unsigned_reflection_preserves_the_fraction(self):
        def step(y, fraction, upward, limit):
            if limit and y > limit:
                y = limit
                upward = (-upward & 65535) >> 1
            velocity = upward-48
            return [*divmod(m.position(y, fraction)-m.signed(velocity), 256), velocity]

        data = receipt()
        self.assertEqual(step(920, 8, 1408, 792), data["reuse"]["original"][3][7:])
        self.assertEqual(step(920, 8, 1408, 0), data["reuse"]["cleared"][3][7:])
        self.assertEqual(step(936, 0, 1024, 792), [666, 48, 32208])
        self.assertEqual([(c["spawn"], c["release"]) for p in data["parents"] for c in p["children"]
                          if c["slot"] == 0x1978][:1], [(291, 295)])
        self.assertEqual(data["reuse"]["timing"][4][2:4], [0x8103, 0x8100])

    def test_receipt_and_broken_dependencies(self):
        data = receipt()
        self.assertEqual(m.render(data), m.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("parents", 1, "slot"), ("parents", 6, "free", 3), ("parents", 7, "free", 0),
                     ("parents", 2, "queue", 0), ("parents", 0, "address"), ("parents", 8, "attack", 3),
                     ("parents", 4, "children", 3, "vx"), ("parents", 0, "children", 1, "requests"),
                     ("parents", 1, "children", 1, "key"), ("parents", 2, "children", 1, "release"),
                     ("rng", "callers", "0098FB"), ("coverage", "peak", 1), ("motion", "01F0FB"),
                     ("trail", "18F8", 1, 3), ("trail", "1978", 7, 5), ("trail", "1898", 11, 3),
                     ("clamps", 1, 1), ("reuse", "first", "changed", 0), ("reuse", "timing", 3, 4),
                     ("reuse", "cleared", 3, 8), ("magnet", "ordinal"), ("magnet", "cases", 1, 1),
                     ("gap", "candidate"), ("gap", "controls", 1, 1), ("gap", "expected", 0),
                     ("gap", "foregroundDifferences"), ("gap", "contact", "handoff", 2, 4)):
            bad = receipt()
            target = bad
            for key in path[:-1]:
                target = target[key]
            target[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                m.verify(bad)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the pinned X2 USA image")
class RequestControl(unittest.TestCase):
    def test_hold_every_other_slot_and_cross_the_two_seeds(self):
        image = m.reach.moth.asm.load_game("X2")
        low = bytearray(8192)
        for slot in m.FRAGMENTS:
            if slot < 0x1978 and slot != m.SLOT:
                low[slot] = 1
        low[0x18B8+10] = 0x1B
        low[0x09DD:0x09DF] = (1392).to_bytes(2, "little")
        cases = [m.request(image, low, seed, occupied)
                 for occupied in (False, True) for seed in (0xB69B, 0x9F86)]
        self.assertEqual(cases, receipt()["magnet"]["cases"])
        self.assertEqual([r[1] for r in cases], [0x18F8, 0x18F8, 0x1978, 0x1978])
        self.assertEqual([r[0] for r in cases], [31, 5, 31, 5])


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR"), "Requires the pinned Moth recording")
class ObservedSlots(unittest.TestCase):
    def test_parents_and_children_by_low_wram_only(self):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        data = receipt()
        memory = list(m.slope.frames(root, m.slope.references()[m.slope.REACH]))
        self.assertEqual(m.observed(memory, data["parents"]), data["coverage"])
        self.assertEqual(m.trail(memory), data["trail"])
        for i, address in ((233, 0x0D19), (284, 0x18F8+11)):
            before = memory[i]
            memory[i] = bytearray(before)
            memory[i][address] ^= 1
            with self.assertRaises(ValueError):
                m.observed(memory, data["parents"])
            memory[i] = before


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the pinned X2 USA image and both Moth recordings")
class PrivatePlayback(unittest.TestCase):
    def test_approach_then_neutral_hypothesis_then_capsule_inputs(self):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        self.assertEqual(m.evidence(m.reach.moth.asm.load_game("X2"), root), receipt())


if __name__ == "__main__":
    unittest.main()
