"""X2 wide and narrow device calls with two alternating WRAM destinations."""
import os
import unittest

from test_x2_bank03_sea_canthller import beam, PART
import native_cx4_windows as w


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "X2 USA required")
class SeaWindows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = w.asm.load_game("X2")

    def test_wide_and_narrow_angles_and_the_full_226_byte_moves(self):
        p = beam(self.image)
        p.put(0x1E5D, 300, 2)
        p.put(0x1E60, 300, 2)
        for addr in (0x7FE000, 0x7FE100, 0x7FE200, 0x7FE300):
            p.put(addr+226, 0xBE)
        with w.Window(self.image).attach(p) as device:
            previous = [[(0, 0)]*226 for _ in range(2)]
            for i, angle in enumerate((31, 32, 64, 96, 111, 112, 127, 128, 129, 144, 160, 192, 224)):
                for narrow, site in enumerate((0x0395C5, 0x0395E9)):
                    parity = (i+narrow) & 1
                    p.put(0x09CC, parity)
                    p.put(PART+31, angle)
                    p.run(site)
                    self.assertIn(0x03963A, p.trace)
                    call = device.calls[-1]
                    center = (angle-128) & 255
                    pair = (center, center, 256) if narrow else ((center-16) & 65535, center+16, 0)
                    self.assertEqual((call.pc, call.args), (0x22, (300, 300, 423, 424, *pair)))
                    samples = device.commands[-1]
                    previous[parity] = samples[:226]
                    if angle == 128:
                        self.assertEqual(samples[124:127], [(255, 0)]+(
                            [(123, 124), (123, 124)] if narrow else [(122, 123), (122, 123)]))
                    p.run(0x039671)
                    for bank in range(2):
                        base = 0x7FE000+512*bank
                        self.assertEqual([w.pair(p, base, j) for j in range(226)], previous[bank])
                        self.assertEqual(w.pair(p, base, 226), (0xBE, 0xBE))
        self.assertEqual(len(device.calls), 26)

    def test_incomplete_or_stale_port_input_stops_before_calculation(self):
        p = beam(self.image)
        d = w.Window(self.image)
        d.write(0x7F4D, 2)
        d.write(0x7F4E, 0)
        for i in range(20):
            d.write(0x7F80+i, 0)
        with self.assertRaisesRegex(ValueError, "Missing window inputs"):
            d.execute(p, 0x22)
        d.write(0x7F94, 0)
        d.execute(p, 0x22)
        with self.assertRaisesRegex(ValueError, "Missing window inputs"):
            d.execute(p, 0x22)
        self.assertEqual(len(d.commands), 1)


if __name__ == "__main__":
    unittest.main()
