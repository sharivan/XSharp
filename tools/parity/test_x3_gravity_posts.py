"""P04. Audit every selector $37 enemy slot in the six X3 Catfish movies."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scenes import CLIMB, FROST, SCENES, TORNADO, load_scene, word
from test_x3_gravity_deck import SLOT, deck, visit


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
START = {CLIMB: 650, FROST: 0, TORNADO: 0}


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class DeckHistory(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_every_enemy_slot_and_the_two_initial_script_phases(self):
        counts = Counter()
        for name in SCENES:
            scene = load_scene(ROOT, name)
            for t in range(len(scene)):
                row = scene.sample(t)
                owners = [s for s in range(SLOT, 0x10D8, 64) if row[s] and row[s + 10] == 0x37]
                self.assertEqual(owners, [SLOT] if name in START and t >= START[name] else [], (name, t))
                if owners:
                    counts[name] += 1
                    self.assertEqual((row[SLOT + 11], word(row, SLOT + 12)), (0, 0xFA34))
                    self.assertEqual((row[SLOT + 4], word(row, SLOT + 5), row[SLOT + 7], word(row, SLOT + 8)),
                                     (0, 1080, 0, 896))
                    self.assertEqual((word(row, SLOT + 26), word(row, SLOT + 28)), (0, 0))
                    self.assertEqual(word(row, SLOT), 1 if name == CLIMB and t == 650 else 0x0201)
            if name in (FROST, TORNADO):
                row = scene.sample(0)
                phase = (word(row, SLOT + 0x14), row[SLOT + 0x13])
                self.assertEqual(phase, (0xA063, 2) if name == FROST else (0xA084, 3))
        self.assertEqual(counts, {CLIMB: 714, FROST: 5516, TORNADO: 2036})

    def test_one_seed_per_occupied_span_retains_every_slot_byte(self):
        counts = {}
        for name, start in START.items():
            with self.subTest(name=name):
                scene = load_scene(ROOT, name)
                p = deck(self.image)
                # Preserve inherited bytes even when the allocator has just
                # installed a new owner in a formerly occupied slot.
                previous = scene.sample(start)
                for address in range(SLOT, SLOT + 64):
                    p.put(address, previous[address])
                calls = Counter()
                submitted = []
                for t in range(start + 1, len(scene)):
                    current = scene.sample(t)
                    advance = (current[0x09CC] - previous[0x09CC]) & 255
                    self.assertIn(advance, (0, 1))
                    if advance:
                        p.put(0x09CB, current[0x09CB])
                        p.put(0x09CC, current[0x09CC])
                        for address in (0x09DD, 0x09E0, 0x09DA):
                            p.put(address, word(current, address), 2)
                        p.put(0x0A04, 0)  # Clear prior support before the isolated enemy pass.
                        # The enemy dispatcher precedes the camera pass.
                        visit(p, word(previous, 0x1E5D), word(previous, 0x1E60), current[0x1F27])
                        if 0x01CBBB in p.trace:
                            calls["init"] += 1
                        elif 0x01CC5A in p.trace:
                            calls["normal"] += 1
                            supported = name == CLIMB and 769 <= t <= 779
                            self.assertEqual(0x01CC7C in p.trace, supported, t)
                            self.assertEqual(bool(p.byte(0x0A04) & 4), supported, t)
                        else:
                            self.assertIn(0x00D9D0, p.trace)
                            calls["restricted"] += 1
                    else:
                        calls["both" if current[0x09CB] == previous[0x09CB] else "actors"] += 1
                    actual = bytes(p.byte(a) for a in range(SLOT, SLOT + 64))
                    self.assertEqual(actual, current[SLOT:SLOT + 64], (name, t))
                    if actual[0x0E] & 0x80:
                        submitted.append(t)
                    previous = current
                self.assertEqual(submitted, list(range(652, 839)) if name == CLIMB else [])
                counts[name] = calls
        self.assertEqual(counts, {
            CLIMB: {"init": 1, "normal": 712},
            FROST: {"normal": 5445, "restricted": 37, "both": 21, "actors": 12},
            TORNADO: {"normal": 2035},
        })


if __name__ == "__main__":
    unittest.main()
