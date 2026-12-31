"""X3 window staging, previous even bounds and the slide between opening and checkpoint."""
import json
import os
import unittest

import native_cx4_windows as w


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "X3 USA required")
class WindowVisits(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = w.asm.load_game("X3")
        cls.expected = json.loads((w.DEST/"windows.json").read_text(encoding="utf-8"))

    def test_laser_samples_height_before_charging_and_keeps_the_backdrop_through_cleanup(self):
        from native_cx4_bridge import cpu

        for start, moved, charging, firing in ((95, 96, 10, 9), (96, 95, 14, 15)):
            with self.subTest(start=start):
                p = cpu("X3", self.image, w.HAZARD)
                for addr, value in ((0x1E5D, 0x700), (0x1E60, 0xA00), (0x09DD, 0x771),
                                    (0x09E0, 0xA00 + start), (0x300, 0x4321)):
                    p.put(addr, value, 2)
                for addr, value in ((w.HAZARD, 65), (w.HAZARD + 10, 45),
                                    (w.PARENT, 1), (w.PARENT + 10, 95), (0x09FF, 63)):
                    p.put(addr, value)
                sounds = []

                def request(probe):
                    sounds.append((t, probe.trace[-2], probe.a & 255))

                with w.Window(self.image).attach(p) as device:
                    for t in range(-2, 328):
                        p.put(0x09CC, t & 255)
                        if t == 1:
                            p.put(0x09E0, 0xA00 + moved, 2)
                        if t >= 0:
                            p.d = w.PARENT
                            p.run(0x059D4C, hooks={0x01802B: request})
                            self.assertEqual(p.byte(0x0D09), charging if t < 61 else firing)
                        p.d = w.HAZARD
                        p.run(0x058B2E, hooks={0x01802B: request}, limit=3000)
                        if t == -2:
                            self.assertIn(0x058B78, p.trace)
                        self.assertEqual(p.word(0x300), 0x7210)
                        self.assertEqual(p.byte(0x1F58), 0 if t < 61 else 1 if t < 327 else 129)
                    self.assertEqual(len(device.commands), 265)
                self.assertEqual(sounds, [(0, 0x059D6E, 0x73), (61, 0x059D90, 0x72)])

    def test_first_odd_copy_preserves_the_unwritten_right_pointer_through_nmi(self):
        rows = w.sweep(self.image)
        self.assertEqual(w.digest_sweep(rows), self.expected["intro"])
        self.assertEqual(rows[0][:11], [1, 181, 255, -1, 896, 1024, 1152, 1120, 239, 271, 0])
        self.assertEqual([r[-4:] for r in rows[:3]], [
            [0xE200, 0, 0xE200, 0], [0xE000, 0xE100, 0xE000, 0xE100],
            [0xE200, 0xE100, 0xE200, 0xE100]])
        self.assertEqual([r[15] for r in rows[:4]], [1, 2, 3, 3])
        self.assertEqual([r[3] for r in rows[95:98]], [-1, 1, 1])
        self.assertEqual({r[12] for r in rows}, {96})

    def test_late_checkpoint_reverses_only_rows_192_through_1(self):
        rows = w.sweep(self.image, checkpoint=True)
        self.assertEqual(w.digest_sweep(rows), self.expected["checkpoint"])
        self.assertEqual(rows[0][:11], [1, 3, 255, -1, 511, 124, 911, 220, 239, 271, 0])
        self.assertEqual([r[-4:] for r in rows[:3]], [
            [0xE200, 0xE300, 0, 0], [0xE000, 0xE100, 0xE000, 0xE100],
            [0xE200, 0xE300, 0xE200, 0xE300]])
        self.assertEqual([r[0] for r in rows if r[11]], list(range(55, 140)))
        self.assertEqual([r[0] for r in rows if r[12]], list(range(66, 129)))

    def test_stage_13_charges_the_previous_even_pair_before_shrinking(self):
        for i, (x, y, armor, start) in enumerate(w.HAZARDS):
            with self.subTest(x=x, y=y, armor=armor, start=start):
                rows = w.hazard(self.image, x, y, armor=armor, start=start)
                expected = self.expected["hazard"][i]
                self.assertEqual((expected["player"], expected["armor"], expected["start"]), ([x, y], armor, start))
                self.assertEqual(dict(player=[x, y], armor=armor, start=start, **w.digest_hazard(rows)), expected)
                self.assertEqual(len(rows), 265-start)
                self.assertEqual(w.changes(rows, 1), [[0, 4], [96-start, 6], [216-start, 8], [264-start, 10]])
                self.assertEqual(rows[0][-2]-rows[-1][-1], (24, 12, 31, 16)[i])
                self.assertEqual([r[2] for r in rows[215-start:218-start]], [48, 48, 47])
                if i == 0:
                    self.assertEqual(rows[240], [240, 8, 24, 0, 240, 35, 107, 38, 106, 40, 106, 40, 39])

    def test_low_byte_interval_endpoints_and_last_unit_dispatch(self):
        p = w.ready_hazard(self.image, 512+36, 768+50)
        p.put(0x7FE032, 35)
        p.put(0x7FE132, 107)
        p.put(0x7FE232, 255)
        p.put(0x7FE332, 0)
        for x in (34, 35, 36, 107, 108):
            for hp in (0, 1, 2, 0xC2):
                for clock, bits in ((0, 0), (7, 0), (8, 0), (8, 4), (16, 4)):
                    p.put(0x09DD, 0x300+x, 2)
                    p.put(0x09FF, hp)
                    p.put(0x09CC, clock)
                    p.put(0x1FD1, bits)
                    p.run(0x058D6E, hooks={0x01802B: w.skip_driver}, stop=(0x04CD6A,))
                    eligible = 35 < x <= 107 and clock % (16 if bits else 8) == 0
                    self.assertEqual(0x058DAE in p.trace, eligible and hp == 1)
                    self.assertEqual(p.byte(0x09FF), 1 if eligible and hp in (2, 0xC2) else hp)

    def test_selector_boundary_and_one_wrapped_origin(self):
        for y, selector in ((95, 9), (96, 15), (255, 15), (256, 9)):
            p = w.ready_hazard(self.image, 512+36, 768+y)
            self.assertEqual((p.byte(0x0D09), p.byte(0x1F58)), (selector, 1))
            with w.Window(self.image).attach(p) as device:
                p.run(0x058B2E, limit=3000)
            self.assertEqual(device.calls[-1].args, (512, 768, 644, 768+(100 if selector == 9 else 116),
                                                     192, 192, 0))


if __name__ == "__main__":
    unittest.main()
