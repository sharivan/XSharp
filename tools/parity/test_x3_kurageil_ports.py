"""X3 stage 11. Exercise all seven game-side port calls and the copied NMI reader."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_kurageil_ports as ports


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class KurageilPorts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = ports.asm.load_game("X3")
        cls.actor, cls.base = ports.ready(cls.image), ports.idle(cls.image)
        cls.report = json.loads((ports.DEST/"ports.json").read_bytes())

    def run_case(self, role, end):
        case = ports.action(deepcopy(self.actor), self.base, role, end)
        self.assertEqual(self.report["trials"][f"{role}-{end}"], case)
        self.assertEqual(case["centerX"], 4608)
        return case

    def test_upper_shots_point_inward_and_lower_claws_leave_the_body(self):
        # $3C:BD19 and $3C:BD2F select the same half of both tables.
        # The lower pair uses its own, outward-facing table at $3C:BD91.
        expected = {
            1: [(-25, -34, 3), (-17, -34, 14), (-21, -27, 24)],
            2: [(25, -34, 14), (17, -34, 3), (21, -26, 24)],
            4: [(-92, 12, 0)],
            5: [(94, 12, 0)],
        }
        for role, shots in expected.items():
            with self.subTest(role=role):
                p = deepcopy(self.actor)
                port = ports.BODY + role * 64
                dx, dy = ports.ROLE[role]
                p.put(0x09DD, p.word(ports.BODY + 5) + dx, 2)
                p.put(0x09E0, p.word(ports.BODY + 8) + dy, 2)
                launch = 165 if role < 3 else 171
                for t in range(ports.CHOICE, launch + 1):
                    ports.visit(p, t)
                    if p.byte(0xA5):
                        packet = ports.inspect_queue(p, role, ports.OPEN[role], False)
                        ports.consume(p, packet, self.base.copy())
                    if t < launch:
                        self.assertEqual(0, p.byte(0x1318))
                self.assertEqual(role in (2, 5), bool(p.byte(port + 17) & 64))
                for i, (x, y, sector) in enumerate(shots):
                    a = 0x1318 + 64 * i
                    self.assertEqual((1, 0x1A, 2 if role < 3 else 4, port),
                                     (p.byte(a), p.byte(a + 10), p.byte(a + 11), p.word(a + 62)))
                    self.assertEqual((x, y, sector), (p.word(a + 5) - p.word(ports.BODY + 5),
                                                     p.word(a + 8) - p.word(ports.BODY + 8),
                                                     p.byte(a + 0x34)))

    def test_normal_closures(self):
        for role, opening in enumerate([0, 1, 4, 2, 3], 1):
            with self.subTest(role=role):
                case = self.run_case(role, "normal")
                first, last = case["requests"]
                self.assertEqual([x["request"]["selector"] for x in (first, last)], [opening, opening+5])
                self.assertEqual(first["visit"], 98)
                self.assertEqual([r[0] for r in case["steps"]], [98, 165, 213, 325, 392] if role < 3
                                 else [98, 129, 305, 386, 417] if role == 3 else [98, 221, 258])
                self.assertEqual([r[1] for r in case["steps"]], [2, 4, 6, 8, 0] if role < 4 else [2, 4, 0])
                self.assertEqual(case["steps"][-1][2:], [0, 2])
                self.assertEqual(first["modifiedWords"], 19 if role < 3 else 30)
                self.assertEqual(first["pageHistory"][-1], last["pageHistory"][0])
                self.assertEqual(first["pageHistory"][0], last["pageHistory"][-1])
                self.assertEqual(last["againstIdle"], 0)

    def test_hit_on_choice_bypasses_opening(self):
        for role, cleanup in enumerate([5, 6, 9, 7, 6], 1):
            with self.subTest(role=role):
                case = self.run_case(role, "at")
                request, = case["requests"]
                self.assertEqual(case["steps"], [[98, 0, role, 4]])
                self.assertEqual(request["request"]["selector"], cleanup)
                self.assertEqual(len(set(request["pageHistory"])), 1)
                self.assertEqual(request["againstIdle"], 0)

    def test_hit_after_the_opening_transfer(self):
        for role, cleanup in enumerate([5, 6, 9, 7, 6], 1):
            for t, label in ((99, "next"), (100, "after")):
                with self.subTest(role=role, hit=t):
                    case = self.run_case(role, label)
                    start, end = case["requests"]
                    self.assertEqual(case["steps"], [[98, 2, role, 2], [t, 0, role, 4]])
                    self.assertEqual(end["request"]["selector"], cleanup)
                    self.assertEqual(end["againstIdle"], 30 if role == 5 else 0)
                    self.assertEqual(end["modifiedWords"], 0 if role == 5 else start["againstIdle"])
                    self.assertEqual(end["pageHistory"][0], start["pageHistory"][-1])
                    self.assertEqual(len(set(end["pageHistory"])) == 1, role == 5)

    def test_directory_and_contiguous_source_ranges(self):
        data = ports.summarize(self.image, self.report["trials"])
        self.assertEqual(data, self.report)
        self.assertEqual([r["length"] for r in data["ranges"]], [5, 20] + [57, 57, 87, 87, 80] * 2)
        ports.asm.verify(ports.documents(data), ports.DEST, False)


if __name__ == "__main__":
    unittest.main()
