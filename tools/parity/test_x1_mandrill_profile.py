"""B321–323 regression checks for the two native rooms and compiled host controls."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_mandrill_profile as m

BUILD = os.environ.get("XSHARP_TEST_MANDRILL_BUILD")
DIGEST = "d6f0fdf62e38a0309b61391eabf06c1e3a1ea688572e936b747b5439f8aa3646"


class Scope(unittest.TestCase):
    def test_report_provenance(self):
        text = m.PAGE.read_text(encoding="utf-8")
        for marker in (DIGEST, m.host.BUILD, m.host.REVISION, "449a00631208fbcc8d58209e66d0d488674b7fb1"):
            self.assertIn(marker, text)
        self.assertEqual(len(set(m.host.SOURCES)), 49)

    def test_plane_switch_and_clamp(self):
        for mask, expected in ((0xAF, [0, 128, 0]), (0x9F, [0, 0, 128]), (0, [128] * 3)):
            sample = m.Intro(mask, 31, 14, True)
            self.assertEqual([m.subtract(sample, bit, 16) for bit in (1, 16, 32)], expected)
        self.assertEqual(m.subtract(m.Intro(0x9F, 30, 13, True), 16, 31), 8)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1")
class MandrillProfile(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = m.asm.load_game("X1")
        cls.rooms = {stage: m.room(cls.image, stage) for stage in m.STAGES}
        if BUILD:
            cls.lines = m.host.commands(BUILD, cls.rooms)
            cls.observed = m.compare(cls.rooms, cls.lines)

    def test_entrance_edges(self):
        for r in self.rooms.values():
            self.assertEqual(len(r.entrance), 211)
            self.assertEqual([r.entrance[t] for t in (59, 60, 61, 179, 180, 181, 211, 212)], [
                m.Intro(0xAF, 31, -1, False), m.Intro(0xAF, 31, 14, False),
                m.Intro(0xAF, 31, 14, True), m.Intro(0xAF, 31, 15, True),
                m.Intro(0x9F, 31, 13, True), m.Intro(0x9F, 30, 13, True),
                m.Intro(0x9F, 0, 13, True), m.Intro(0, 0, 13, True)])

    def test_room_materials_and_both_turns(self):
        for stage, result in self.rooms.items():
            self.assertEqual(len(result.terrain), 54)
            self.assertEqual([(x, y) for x, y, v in result.terrain if v == 0x3D],
                             [(0, y) for y in ((80, 96, 112) if stage == 6 else (144, 160, 176))])
            self.assertEqual(sum(v == 0x3B for _, _, v in result.terrain), 51)
            self.assertEqual(len(result.sparks), 240)
            self.assertEqual(result.sparks[441, 0], result.sparks[441, 1])
            self.assertEqual(result.sparks[455, 1], m.Spark(True, 234, 186, 26))
            self.assertEqual(result.sparks[482, 0], m.Spark(True, 21, 186, 26))
            for index, expected in ((0, [482, 524]), (1, [455, 497, 551])):
                self.assertEqual([t for t in range(442, 561)
                                  if result.sparks[t, index].vertical != result.sparks[t - 1, index].vertical],
                                 expected)

    def test_native_lethal_and_survivor(self):
        for result in self.rooms.values():
            self.assertEqual(result.defeat[2, 0], 22)
            self.assertEqual([result.defeat[1, u] for u in range(0, 17, 2)], [3, 4, 5, 6, 5, 6, 5, 6, 5])
            self.assertEqual({result.defeat[1, u] for u in range(16, 375)}, {5})

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MANDRILL_BUILD")
    def test_cpu_fade_samples(self):
        self.assertEqual(len(self.observed.ramps), 844)
        for stage in self.rooms:
            for profile in (0, 1):
                self.assertEqual(self.observed.ramps[stage, profile, 60], bytes([255] * 32))
                self.assertEqual(self.observed.ramps[stage, profile, 211], bytes(range(0, 256, 8)))
                self.assertEqual([m.changes(self.rooms, self.observed, stage, profile, bit)
                                  for bit in (1, 16, 32)], [6688, 6687, 6685])

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MANDRILL_BUILD")
    def test_cross_physics_and_visibility(self):
        holds = self.observed.holds
        self.assertEqual(len(holds), 3004)
        for stage in self.rooms:
            for profile in (0, 1):
                self.assertEqual(holds[stage, profile, 3, 0], (22, True))
                for u in range(375):
                    self.assertEqual(holds[stage, profile, 4, u], holds[stage, 1 - profile, 1, u])
                    self.assertEqual(holds[stage, 0, 1, u], (3, True))
                self.assertEqual(holds[stage, 1, 1, 2], (4, True))
                self.assertEqual(holds[stage, 1, 1, 373], (5, True))
                self.assertEqual(holds[stage, 1, 1, 374], (5, False))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MANDRILL_BUILD")
    def test_reject_altered_binding_or_clock(self):
        for prefix, old, new in (("6 0 2 482 0 ", "SparkMandrill", "SparkMandrill.Ice"),
                                 ("11 1 1 374 ", "False 60", "True 60"),
                                 ("6 0 0 60 ", "True 14", "False 14")):
            altered = self.lines.copy()
            i = next(i for i, row in enumerate(altered) if row.startswith(prefix))
            altered[i] = altered[i].replace(old, new)
            with self.assertRaises(ValueError):
                m.compare(self.rooms, altered)

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MANDRILL_BUILD")
    def test_regeneration(self):
        self.assertEqual(len(self.lines), 4832)
        self.assertEqual(self.observed.digest, DIGEST)
        self.assertEqual(m.render(self.image, self.rooms, self.observed), m.PAGE.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
