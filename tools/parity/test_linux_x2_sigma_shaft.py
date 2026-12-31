"""B275. Check visit accounting independently of the private video controls."""
import os
from pathlib import Path
import unittest

import linux_x2_sigma_shaft as shaft


class Displays(unittest.TestCase):
    def test_freeze_has_a_distinct_picture_for_each_display(self):
        self.assertEqual([shaft.visit(i) for i in range(795, 829)], [795] + [796] * 32 + [797])
        self.assertEqual(shaft.visit(841), 810)
        self.assertEqual(shaft.visit(1015), 984)
        for bad in (-1, 1016, False, 4.5):
            with self.assertRaises(ValueError):
                shaft.visit(bad)

    def test_cold_start_observers_vary_only_the_pause_gate(self):
        base = Path("/x2_test")
        normal = shaft.render(base, False)
        paused = shaft.render(base, True)
        self.assertEqual(normal.replace("local step=false", "local step=true"), paused)
        self.assertIn('native-"..emu.framecount()', normal)
        self.assertIn('if step then client.pause()', paused)
        self.assertNotIn("STEP_FLAG", paused)
        with self.assertRaises(ValueError):
            shaft.render(Path("/bad]]"), True)

    def test_reject_duplicate_missing_and_reordered_displays(self):
        records = [[str(shaft.FIRST + i), str(2240 + d), str(d), '0', '0', '0', '3584', '272',
                    str((251 + d) & 255)] + ["00" * 32] * 5
                   for i in range(1016) for d in (shaft.visit(i),)]
        self.assertIs(shaft.validate(records), records)
        for bad in (records[:-1], records[:797] + records[796:1015],
                    records[:6] + [records[7], records[6]] + records[8:]):
            with self.assertRaises(ValueError):
                shaft.validate(bad)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X2_SHAFT_VIDEO"), "Requires the private pair of X2 runs")
    def test_every_frame_and_memory_domain(self):
        root = Path(os.environ["XSHARP_TEST_X2_SHAFT_VIDEO"])
        block, _ = shaft.compare((root/"normal").resolve(), (root/"paused").resolve())
        self.assertEqual(len(block), 1016 * 32)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the X2 USA ROM")
    def test_neutral_crossing_preserves_the_short_walk_through_zero(self):
        import native_x2_sigma_descent as route
        image = route.asm.load_game("X2")
        p = route.initial(image)
        for address, value, size in ((0x09DC, 3592 * 256, 3), (0x09FA, 3592, 2), (0x09E0, 447, 2),
                                     (0x09FC, 447, 2), (0x09CC, 109, 1)):
            p.put(address, value, size)

        def step(probe, right=True):
            probe.put(0xA1, 0)
            probe.put(0xA2, 0)
            route.play(probe, 256 if right else 0)

        def position(probe):
            return probe.word(0x09DD) * 256 + probe.byte(0x09DC)

        front, messages, released = 0, None, False

        def align(*_):
            nonlocal front, messages, released
            front += 1
            step(p, front <= 42)
            if front == 42:
                self.assertEqual((position(p), p.word(0x09DA), p.byte(0xA27)), (934112, 0x0204, 0))
            elif front == 43:
                self.assertEqual((position(p), p.word(0x09DA), p.byte(0xA27)), (934112, 0, 10))
            if 0xEA07 in p.trace:
                self.assertFalse(messages)
                selector = next(p.byte(a + 6) for a in route.SMALL if p.byte(a) and p.byte(a + 10) == 0x2A)
                messages = route.text_states(image, selector, front, 1)
            if messages:
                for addr, value in zip((0x60, 0x1F50, 0x1F51), messages.popleft()):
                    p.put(addr, value)
            released = 0x29C3D8 in p.trace

        while not released and front < 3000:
            if p.byte(0x40):
                route.Resources(p, align)
            else:
                align()
        self.assertTrue(released)
        self.assertEqual((position(p), p.word(0x09DA), p.byte(0xA27)), (929976, 0x083A, 10))
        # Vary only the retained walk counter. Decrement precedes the branch at $08:9717.
        for timer in range(11):
            q = route.fork(p)
            q.put(0xA27, timer)
            step(q)
            resume = timer > 1
            self.assertEqual((q.byte(0xA27), 0x089717 in q.trace, q.word(0x09DA), position(q)),
                             (max(timer - 1, 0), resume, 4 if resume else 2, 929976))
            step(q)
            self.assertEqual((q.word(0x09DA), position(q)), (0x0204, 930352) if resume else (0x0202, 930232))

        def sample():
            return b"".join(bytes(p.byte(i) for i in range(a, a + n)) for a, n in shaft.MOTION)

        motion = bytearray(sample())
        d, jobs = 0, []

        # Each completed pair restores four units of one fixed-color channel.
        arrivals = (816, 835, 852, 868, 883, 897, 911, 924, 936, 948, 959, 970, 981)
        fixed = bytearray([0, 144, 16, 16, 16])

        def descend(*_):
            nonlocal d
            d += 1
            step(p, d <= 52)
            motion.extend(sample())
            if d == 50:
                self.assertEqual((p.word(0x09DA), position(p)), (8, 948024))
            if d == 52:
                self.assertEqual((p.word(0x09DA), position(p)), (0x0208, 948776))
            if d in arrivals:
                if d == arrivals[-1]:
                    fixed[1] = 16
                else:
                    fixed[4 - arrivals.index(d) % 3] -= 4
                self.assertEqual(p.trace.count(0x2AEC3F), 2)
            if d == 984:
                # The next request targets the backdrop. Its NMI is after the last displayed image.
                fixed[:] = (0x80, 0xA0, 0x3F, 0x5F, 0x9F)
            if d >= 796:
                self.assertEqual(bytes(p.byte(a) for a in range(0xC9, 0xCE)), fixed, d)

        while d < 984:
            if p.byte(0x40):
                jobs.append((d, p.word(0x42)))
                route.Resources(p, descend)
            else:
                descend()
        self.assertEqual(jobs, [(316, 0xAD38), (463, 0xAD38)])
        self.assertEqual(shaft.sha256(motion).hexdigest(), shaft.MOTION_SHA256)
