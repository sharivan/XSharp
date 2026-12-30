"""B65. Keep command production, physical activation and recovery separate."""
import copy
import json
import os
import unittest

import native_x2_strike_commands as study


class PublicCommands(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads(study.DEST.with_suffix(".json").read_bytes())
        cls.gates = {row[0]: row[1:] for row in cls.data["gates"]}

    def test_receipt_regenerates_page_and_records_all_cases(self):
        self.assertEqual(study.DEST.with_suffix(".md").read_text(encoding="utf-8"), study.render(self.data))
        self.assertEqual(self.data["admissions"], 60)
        self.assertEqual(list(self.gates), list(study.MODES))
        self.assertEqual(len(self.data["listing"]), 12)
        self.assertEqual([line[:7] for line in self.data["listing"]],
                         [study.asm.label(pc) for pc, _, _ in study.SITES])

    def test_charged_command_precedes_late_lock(self):
        self.assertEqual(self.gates["open"], ["slot 0", "slot 0 $47"] * 2)
        self.assertEqual(self.gates["late lock"], ["no activation", "no activation $47"] * 2)
        self.assertEqual(self.gates["bit 6"], ["slot 0 $03", "slot 0 $47 $03"] * 2)
        self.assertEqual(self.gates["late pass"], ["slot 0 subtype 1", "slot 0 subtype 1 $47"] * 2)
        self.assertEqual(self.gates["edge-off"], ["early exit", "slot 0 $47", "slot 0", "slot 0 $47"])

    def test_limits_and_one_remaining_slot(self):
        for mode in ("count-2", "9 slots", "pending", "lock", "low $00", "low $FF"):
            self.assertEqual(self.gates[mode], ["early exit"] * 4, mode)
        for mode in ("count-1", "busy"):
            self.assertEqual(self.gates[mode], ["slot 0", "early exit"] * 2, mode)
        self.assertEqual(self.gates["8 slots"], ["slot 8", "slot 8 $47"] * 2)
        self.assertEqual(self.gates["one unit"], self.gates["open"])

    def test_wrapped_queue_keeps_hit_commands_distinct(self):
        self.assertEqual(self.data["routes"], [
            [1888, 0, 24, [0, 7], ["$0046", "$E323"]],
            [1888, 1, 24, [-1, 15, 16, 17, 18], ["$0047", "$E320", "$E320", "$E320", "$E323"]],
            [1923, 0, 36, [0, 16], ["$0046", "$D223"]],
            [1923, 1, 36, [-1, 20, 21, 22, 23], ["$0047", "$D220", "$D220", "$D220", "$D223"]],
        ])


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Needs the X2 USA image")
class NativeCommands(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.gates, cls.routes = study.collect()

    def test_every_cpu_gate_ring_pair_and_retry(self):
        data = study.receipt(self.gates, self.routes)
        data["listing"] = study.listing(study.receivers.StrikeReceivers.image)
        self.assertEqual(data, json.loads(study.DEST.with_suffix(".json").read_bytes()))

    def test_mutations_cannot_pass_as_equivalent(self):
        for changed in ("command", "activation", "refund", "order"):
            with self.subTest(changed=changed):
                gates, routes = copy.deepcopy((self.gates, self.routes))
                if changed == "command":
                    gates[study.FALL, True, "open"]["pairs"] = [0x46]
                elif changed == "activation":
                    gates[study.DIRECT, True, "late lock"]["armed"] = [study.W]
                elif changed == "refund":
                    route = routes[1888, False]
                    row = route["samples"][0]
                    route["samples"][0] = (*row[:5], (True, 128, 128, 1, []), row[6])
                else:
                    routes[1923, True]["calls"].reverse()
                with self.assertRaises(AssertionError):
                    study.validate(gates, routes)


if __name__ == "__main__":
    unittest.main()
