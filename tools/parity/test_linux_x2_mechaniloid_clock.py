"""Check both CF-0 hook windows and their original controller inputs without a live core."""
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

import linux_x2_mechaniloid_clock as clock


class MechaniloidWindows(unittest.TestCase):
    def setUp(self):
        temporary = TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name) / "sample"

    def test_earlier_dispatch_only_adds_the_approach(self):
        folder = self.folder
        legacy = clock.script(folder, hatch=True)
        extended = clock.script(folder, approach=True)
        self.assertEqual(580, len(clock.APPROACH_SAMPLES))
        self.assertTrue(set(clock.PORT_SAMPLES) < set(clock.APPROACH_SAMPLES))
        self.assertIn("n>=5128 and n<=5420 or n>=6580 and n<=6866", extended)
        self.assertNotIn("client.screenshot(", extended)
        # Earlier passes may enter $CED7 without using the hatch script.
        control = " or pc==0x00CED7 and (field<5388 or field>=6580 and field<6834)"
        self.assertEqual(1, extended.count(control))
        trimmed = extended.replace(control, "").replace("n>=5128", "n>=5388").replace("n>=6580", "n>=6834")
        self.assertEqual(legacy, trimmed)
        self.assertEqual(extended, clock.script(folder, ports=True, hatch=True, approach=True))

    def test_ports_and_base_observers_do_not_pay_for_hatch_snapshots(self):
        base = clock.script(self.folder)
        ports = clock.script(self.folder, ports=True)
        self.assertNotIn("handshake.csv", base)
        self.assertIn("handshake.csv", ports)
        for lua in (base, ports):
            self.assertNotIn("hatch.csv", lua)
            self.assertNotIn("n>=5128", lua)
            self.assertIn("n>=5388", lua)
            self.assertIn("n>=6834", lua)
        self.assertEqual(clock.PORT_LENGTH, len(clock.pads(True)))
        self.assertEqual(clock.pads()[:clock.PORT_LENGTH], clock.pads(True))
