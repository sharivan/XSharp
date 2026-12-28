"""X3 USA propellers and Hotareeca. Player wait, panel admission and the two shot modes."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe

BODY = 0x0D18


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class WaterRoomTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_bg1_propellers_share_a_deferred_six_page_transfer(self):
        p = Probe(self.image, db=6, d=BODY)
        p.put(BODY, 1)
        p.put(BODY + 10, 2, 2)
        p.put(0x1FAE, 4)
        p.put(0x1E5D, 0x0E00, 2)
        p.run(0x0784EB)
        self.assertEqual((2, 0x880A, 0xDB49, 4, 0), (p.byte(BODY + 1), p.word(BODY + 49),
                                                   p.word(BODY + 20), p.byte(BODY + 19), p.byte(0xA4)))
        for visit in range(1, 49):
            p.put(0xA4, 0)
            p.put(0x1F38, 0)
            if visit == 25:
                p.put(0x1E5D, 0x0FFF, 2)
            p.run(0x0784EB)
            page = visit // 4 % 6
            self.assertEqual((4 - visit % 4, page), (p.byte(BODY + 19), p.byte(BODY + 23)))
            if visit == 1 or visit % 4 == 0:
                self.assertEqual((8, 15), (p.byte(0xA4), p.byte(0x1F38)))
                self.assertEqual(bytes([0x80, 0, 0x11, 0xE0, 1, 0, 0x91 + 2 * page, 0x3E]),
                                 bytes(p.byte(0x500 + i) for i in range(8)))
                p.put(0xA4, 0)
                p.run(0x0784EB)
                self.assertEqual((4 - visit % 4, 0), (p.byte(BODY + 19), p.byte(0xA4)))
            else:
                self.assertEqual(0, p.byte(0xA4))
        p.put(0x1E5D, 0x1000, 2)
        p.run(0x0784EB)
        self.assertEqual(4, p.byte(BODY + 1))
        p.run(0x0784EB)
        self.assertEqual(0, p.word(BODY))

    def test_frog_never_reaches_the_object_swap_via_the_lower_approach(self):
        # 48-pixel opening above the ledge at X 4064...4127. Start on the
        # original floor below the propellers, before the room's X 4128 marker.
        from test_x3_frog_motion import foreground, wet_frog
        from test_x3_vehicle_controls import DASH, JUMP, RIGHT, vehicle_visit
        base = foreground(self.image, 4, 4)
        for button, peak, final in ((0, 4049, (4048, 1396, 24)), (JUMP, 4049, (4048, 1396, 24)),
                                    (DASH, 4050, (4050, 1410, 32))):
            with self.subTest(button=button):
                p = wet_frog(base, 4000, 1439)
                positions = []
                for i in range(92):
                    vehicle_visit(p, RIGHT | button, 0 if i else RIGHT | button)
                    positions.append((p.word(0x0CCD), p.word(0x0CD0), p.byte(0x0CCA)))
                self.assertEqual(max(x for x, _, _ in positions), peak)
                self.assertEqual(positions[-1], final)

    def test_room_graphics_are_staged_before_the_first_rise_visit(self):
        # $00:B711 waits eight passes in the paired no-state-edit room capture.
        # Let the original scatter service determine the remaining yields.
        import native_object_programs as objects
        catalogue = objects.catalogue("X3", self.image)
        self.assertEqual("08:8BA2", catalogue["stages"][4]["selectors"][12])
        cpu, visits = objects.probe_set("X3", self.image, catalogue, 4, 12, wait=8)
        self.assertEqual(0, cpu.byte(0x40))
        self.assertEqual([(0, [])] * 8 + [
            (32, [bytes.fromhex("800070000400007f")]),
            (32, [bytes.fromhex("800072000400047f")]),
            (10, [bytes.fromhex("800074400100087f")])], visits)

    def test_swap_rise_and_release_are_independent_from_door_admission(self):
        p = Probe(self.image, db=6, d=BODY)
        for offset, value in ((0x1FAE, 4), (0x1E5D, 4352), (0x1E60, 1280), (BODY + 10, 0x42)):
            p.put(offset, value, 2)
        for offset, value in ((BODY, 1), (0x09FF, 16), (0x1F18, 7), (0x1F5F, 0x42),
                              (0x1FB2, 1), (0x0A08, 1)):
            p.put(offset, value)

        def check(state):
            self.assertEqual(tuple(p.byte(a) for a in (BODY + 2, 0x1F18, 0x1F5F, 0x0A7B, 0x0A08, 0x0A46)), state)

        p.run(0x3DF8A2)
        check((0, 7, 0x42, 0, 1, 0))
        p.put(0x1F18, 8)
        p.run(0x3DF8A2, stop=(0x00B1DC,))
        check((2, 12, 0x43, 0x9E, 0, 0x80))
        # The loader and player have their own dispatchers.
        p.put(0x09DA, 0x1E)
        p.put(0x0A7B, 0)
        p.put(0x40, 1)
        p.run(0x3DF8D6)
        check((2, 12, 0x43, 0, 0, 0x80))
        p.put(0x40, 0)
        p.run(0x3DF8D6, limit=6000)
        for rise in range(73):
            if rise:
                p.run(0x3DF926, limit=6000)
            check((4, 12, 0x43, 0, 0, 0x80) if rise < 72 else (6, 12, 0x43, 0x80, 0, 0))
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), (4480, 1536 - rise * 2))
            self.assertEqual((p.word(BODY + 26), p.word(BODY + 28)),
                             (0, 512) if rise < 72 else (0xFF40, 192))
        self.assertEqual(p.byte(BODY + 57), 30)

        def panel(blocked):
            # Separate direct-page record. Stop at the contact test.
            p.d = 0x0B18
            p.put(p.d + 8, 1450, 2)
            p.put(0x09E0, 1455, 2)
            p.run(0x01E0AE, stop=(0x01E0E1,))
            self.assertEqual(p.pc, 0x01E0F0 if blocked else 0x01E0E1)
            p.d = BODY

        panel(True)
        p.put(0x1F5F, 0xC3)
        p.run(0x3DFBC1, stop=(0x04D5E5,), limit=15000)
        self.assertEqual(p.byte(0x1F5F), 0x42)
        panel(False)

    def test_both_modes_reuse_the_assembly_but_choose_object_row_five(self):
        for mode in (0, 1):
            p = Probe(self.image, db=6, d=BODY, x=0x1318, ix=16)
            p.put(BODY + 0x0B, mode)
            p.put(BODY + 0x16, 0x22)
            p.put(BODY + 0x38, 0x39)
            p.run(0x3DFC91, stop=(0x3DFCA3,))
            self.assertEqual((p.byte(0x132E), p.byte(0x1323), p.byte(0x1329)), (0x22, mode * 2, 0x3B))
            self.assertEqual([p.word(0x0CE5E8 + 2 * i) for i in range(16)], [
                0x4A0D, 0x7BBD, 0x6B39, 0x5AB5, 0x4A31, 0x39AD, 0x2929, 0x1CC5,
                0x22FE, 0x1A39, 0x1174, 0x0CAF, 0x7F45, 0x69E2, 0x4103, 0x18A6])


if __name__ == "__main__":
    unittest.main()
