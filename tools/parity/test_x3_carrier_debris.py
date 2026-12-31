"""B355. Verify touchdown effects separately from the periodic carrier bursts."""
import os
from pathlib import Path
import unittest

import native_x3_carrier_debris as debris


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CarrierDebris(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = debris.asm.load_game("X3")
        cls.result = debris.replay(cls.image)

    def test_partial_allocation_terminates_before_any_draw(self):
        # Inaccessible slots have a zero low activity byte and a nonzero high byte.
        for capacity in range(17):
            free = debris.SLOTS[1::2][:capacity]
            p = debris.fixture(self.image, holes=free)
            debris.touchdown(p)
            won = min(15, capacity)
            self.assertEqual((p.trace.count(0x02D859), p.trace.count(0x02D8C1), p.word(0x09D6)),
                             (min(15, capacity+1), won, 0xF454))
            self.assertEqual([s for s in debris.SLOTS if p.byte(s)], list(free[:won]))
            self.assertEqual([p.byte(s+11) for s in free[:won]], list(range(2, 2+won)))
            self.assertIn(0x07C401, p.trace)
            self.assertEqual(0x02DA18 in p.trace, capacity < 15)
            self.assertFalse(debris.visit(p))
            self.assertEqual(p.trace.count(debris.DRAW), won*2)
            expected = 0xF454
            for _ in range(won*2):
                expected = debris.seed(expected)
            self.assertEqual(p.word(0x09D6), expected)

    def test_slot_parity_controls_blink_even_with_nonconsecutive_holes(self):
        for free in (debris.SLOTS[1:9:2], debris.SLOTS[:8:2], debris.SLOTS[18:24]):
            p = debris.fixture(self.image, holes=free)
            debris.touchdown(p)
            p.put(0x1E5D, 2560, 2)
            p.put(0x1E60, 1024, 2)
            self.assertEqual(debris.visit(p), ())
            for age in range(1, 5):
                self.assertEqual(debris.visit(p), tuple(s for s in free if bool((s-0x1818) & 32) != bool(age & 1)))

    def test_random_tables_and_animation_pointers(self):
        self.assertEqual(debris.speeds(self.image, 0x06DAE6), (-512, -256, 128, 384, -640, -384, 256, 512))
        self.assertEqual(debris.speeds(self.image, 0x06DAF6), (768, 1024, 1408, 640, 896, 1152, 1280, 512))
        for j, f in enumerate(self.result[0]):
            self.assertEqual(f.script, 0x3F9B8E+5*j)
            self.assertEqual(debris.asm.read(self.image, f.script, 5), bytes((16, 128, 9+j, 253, 255)))

    def test_queue_at_capacity_does_not_clear_visibility(self):
        p = debris.fixture(self.image, holes=debris.SLOTS[:1])
        debris.touchdown(p)
        p.put(0x1E5D, 2560, 2)
        p.put(0x1E60, 1024, 2)
        self.assertEqual(debris.visit(p), ())
        p.put(0xEB, 32)
        p.put(0x7C0, 0x1234, 2)
        p.run(0x00DB07, limit=2000)
        self.assertEqual((p.byte(0xEB), p.word(0x7C0), p.byte(0x1818+14)), (32, 0x1234, 0x81))

    def test_reused_record_copies_integer_only_and_preserves_its_private_bound(self):
        s = debris.SLOTS[0]
        p = debris.fixture(self.image, holes=(s,))
        p.put(s+4, 0xC2)
        p.put(s+7, 0x56)
        p.put(s+12, 1173, 2)
        p.put(12, 0xFFFF, 2)
        debris.touchdown(p)
        self.assertEqual((p.byte(s+4), p.word(s+5), p.byte(s+7), p.word(s+8)), (0xC2, 2690, 0x56, 1174))
        self.assertEqual((p.word(12), p.word(s+12)), (0, 1173))
        p.put(0x1E5D, 2560, 2)
        p.put(0x1E60, 1024, 2)
        debris.visit(p)
        debris.visit(p)
        self.assertIn(0x02FDB5, p.trace)
        self.assertEqual((p.word(s+12), p.word(s+28)), (0, 0x7D40-48))

    def test_exact_acceptance_and_retirement(self):
        fragments, commands, stats = self.result
        self.assertEqual(stats, {"live": 1027, "attempts": 506})
        self.assertEqual(sum(f.entries for f in fragments), 468)
        self.assertEqual(debris.fingerprint(commands), debris.COMMAND_SHA)
        self.assertEqual([len(commands[t]) for t in range(2357, 2361)], [0, 7, 8, 7])
        self.assertEqual([f.released for f in fragments],
                         [2435, 2431, 2427, 2419, 2435, 2431, 2412, 2427, 2423, 2427, 2419, 2427, 2427, 2415, 2427])

    def test_public_report(self):
        import x3_carrier_debris_review as review
        self.assertEqual(review.DEST.read_text(encoding="utf-8"), review.render(self.image, self.result))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_AIRCRAFT") and all(
        (Path(os.getenv("XSHARP_TEST_X3_AIRCRAFT", ""))/run/"events.csv").is_file()
        for run in ("normal", "held", "trails")), "Requires all three private cold starts")
    def test_all_recorded_commands_and_live_wram(self):
        actual = debris.verify(os.environ["XSHARP_TEST_X3_AIRCRAFT"], self.image)
        self.assertEqual(self.result[:2], actual[:2])
        self.assertEqual(actual[2], {"records": 2610, **self.result[2]})


if __name__ == "__main__":
    unittest.main()
