"""P02. X3 consecutive posts and controls for interrupt ownership."""
from collections import Counter
import csv
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_frost_post import FrostPost, POLL, WAIT


WORK = Path(__file__).resolve().parents[2] / "docs/parity/native-x3-frost-post/work.csv"
BLOCKS = ((0xD98B, 0xD98F), (0xD9A1, 0xD9A4), (0xD9AE, 0xD9B1), (0xD9BB, 0xD9BE),
          (0xD9C8, 0xD9CB), (0xD9D5, 0xD9D8), (0xDA01, 0xDA05), (0xDA0D, 0xDA16),
          (0xDA20, 0xDA23), (0xDA2D, 0xDA30))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3") and os.environ.get("XSHARP_TEST_X3_CAPTURES"),
                     "Requires X3 USA and private scene observations")
class FrostPosts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        path = Path(os.environ["XSHARP_TEST_X3_CAPTURES"]) / "Frost Shield" / "scene-memory.bin"
        cls.samples = path.read_bytes()
        if sha256(cls.samples).hexdigest() != "685901fc2dd07054a381fdee2260039c13ee5246defdca05a6296598fa93ac5c":
            raise ValueError("Expected the registered Frost Shield observations")
        with WORK.open(newline="") as stream:
            cls.rows = {int(row["sample"]): row for row in csv.DictReader(stream)}

    def sample(self, t):
        return self.samples[t * 8192:(t + 1) * 8192]

    def compare(self, p, t):
        actual, original = p.low(), self.sample(t)
        if actual != original:
            first = next(i for i, (a, b) in enumerate(zip(actual, original, strict=True)) if a != b)
            self.fail(f"First low-WRAM difference at sample {t}, offset ${first:04X}")

    def task(self, p, t, buttons):
        expected = self.rows[t].copy()
        self.assertEqual(int(expected.pop("sample")), t)
        work = p.normal(buttons, int(expected.pop("pc"), 16))
        self.assertEqual(len(work.transfers), int(expected.pop("transfers")), t)
        self.assertEqual({k: getattr(work, k) for k in expected}, {k: int(v) for k, v in expected.items()}, t)
        return work

    def test_first_hold_from_one_earlier_state(self):
        p = FrostPost(self.image, self.sample(718))
        observed_x = []
        for t in (*range(719, 734), 735):
            work = self.task(p, t, 0x4100)
            if t in (722, 733):
                marks = p.trace.start
                expected = {
                    722: (20522, 54386, 5672, 14886, 7748, 20014, 16790, 64756, 38814, 3254),
                    733: (30158, 55042, 5672, 12658, 21908, 22464, 16790, 64756, 38902, 3254),
                }
                self.assertEqual(tuple(marks[end] - marks[start] for start, end in BLOCKS), expected[t])
                self.assertIn(0x01D6CC if t == 722 else 0x01D709, marks)
                self.assertEqual(work.tail, 45384 if t == 722 else 46526)
            if t == 733:
                self.compare(p, 733)
                observed_x.append(p.word(0x111C) + (p.byte(0x111E) << 16))
                p.finish(0x038DF0, 0x4100)
                self.compare(p, 734)
            else:
                p.finish()
                self.compare(p, t)
            if t >= 732:
                observed_x.append(p.word(0x111C) + (p.byte(0x111E) << 16))
        self.assertEqual(observed_x, [491552, 492592, 492592, 493632])

    def test_two_distinct_interruptions_without_reloading(self):
        p = FrostPost(self.image, self.sample(784))
        for t in (785, 786):
            self.task(p, t, 0x4180)
            p.finish()
            self.compare(p, t)
        p.resume(0x4180, 0x8106)
        p.run(0x9987, stop=(0x038FDF,), limit=65000)
        self.assertEqual((p.x, p.s), (0x10D8, 0x131))
        self.compare(p, 787)
        p.interrupt(0x038FDF, 0x4180)
        p.run(0x038FDF, stop=(WAIT,), limit=35000)
        self.compare(p, 788)
        self.task(p, 789, 0x4180)
        self.compare(p, 789)
        p.finish(0x038DF0, 0x4180)
        self.compare(p, 790)

    def test_saved_stack_can_advance(self):
        p = FrostPost(self.image, self.sample(824))
        for t in range(825, 831):
            self.task(p, t, 0x4100 if t <= 826 else 0x4180)
            if t == 827:
                p.run(POLL, stop=(0x817F,))
                self.compare(p, t)
                p.run(0x817F, stop=(0x8131,))
            else:
                p.finish()
                self.compare(p, t)

    def test_saved_stack_can_hold_and_preserve_the_shield_timer(self):
        for t0, first, second, timers in ((2908, 0x0280, 0x0280, [255, 254, 254, 253]),
                                          (4009, 0x0180, 0x0100, [222, 221, 221, 220])):
            p = FrostPost(self.image, self.sample(t0 - 1))
            values = []
            for delta in (0, 1, 2, 4, 5):
                t = t0 + delta
                self.task(p, t, first if delta <= 2 else second)
                if delta == 2:
                    p.run(POLL, stop=(0x817F,))
                    self.compare(p, t)
                    values.append(p.byte(0x1112))
                    p.finish(0x817F, second)
                    self.compare(p, t + 1)
                    self.assertEqual((p.word(0xAA), p.word(0xA8)), (first, second))
                else:
                    p.finish()
                    self.compare(p, t)
                if 1 <= delta <= 4:
                    values.append(p.byte(0x1112))
            self.assertEqual(values, timers)

    def test_hidden_work_preserves_visible_submission_counts(self):
        modes = [int.from_bytes(self.sample(i)[0x1F22:0x1F24], "little") for i in range(5516)]
        self.assertEqual(Counter(modes), {0: 5207, 0x0600: 87, 0x0400: 222})
        self.assertEqual(set(modes[90:997]), {0})
        for inactive, selectors, prefix, meters in (
            ((), 0, 278306, 14326),
            ((), 0x0202, 278306, 1250),
            ((0x1818, 0x1838), 0, 275966, 14326),
            ((0x0D18,), 0, 273860, 14326),
            ((0x0D18, 0x1818, 0x1838), 0, 271520, 14326),
        ):
            with self.subTest(inactive=inactive, selectors=selectors):
                p = FrostPost(self.image, self.sample(732))
                for slot in inactive:
                    p.put(slot, 0)
                p.put(0x1F22, selectors, 2)
                work = p.normal(0x4100)
                self.assertEqual((work.prefix, work.meters), (prefix, meters))
                self.assertEqual((work.submissions, work.components, work.device), (14, 63, 8899))
                self.assertEqual((p.word(0x09D6), p.word(0x1E5D)), (0x37E0, 1760))


if __name__ == "__main__":
    unittest.main()
