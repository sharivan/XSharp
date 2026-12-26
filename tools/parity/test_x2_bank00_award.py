"""X2 USA weapon award probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_object_programs as obj
from native_probe import Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank00Award(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.report = obj.catalogue("X2", cls.image)

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def load_award(self, stage, mask):
        p = self.probe()
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0x6620, 0)
        p.put(0x1FAD, stage)
        p.put(0x1FD0, mask)
        p.put(0x1F18, 4)
        p.put(0xA9, 0xD0)  # Nonzero input cannot skip state zero.
        p.put(0x7F83A1, 0x55)
        p.put(0x7F82A1, 0x66)
        events = []
        waits = 0

        def wait(c):
            nonlocal waits
            events.append((c.trace[-1], c.byte(0x40)))
            if c.trace[-1] != 0xA865:
                return
            self.assertEqual((c.word(0x40), c.word(0x42)), (0x0101, 0xAD38))
            self.assertEqual((c.byte(0x1FAD), c.byte(0x1F18), c.byte(0xD4E)), (14, 0, stage))
            waits += 1
            if waits == 2:
                # A separate task probe supplies its real metadata. This is an
                # imposed completion boundary, not its actual scheduling cost.
                task, publications = obj.probe_set("X2", self.image, self.report, 14, 0)
                self.assertEqual((task.byte(0x7F83A1), task.byte(0x7F82A1)), (41, 0))
                self.assertEqual([int.from_bytes(row[3:5], "little") for _, rows in publications for row in rows],
                                 [1024] * 4 + [640])
                for address in (0x7F83A1, 0x7F82A1, 0x40):
                    c.put(address, task.byte(address))

        hooks = {
            0x86CD: lambda c: None,
            0xAFB6: lambda c: events.append((c.trace[-1], c.y)),
            0x815F: wait,
            0x8457: lambda c: events.append((c.trace[-1], c.a & 255)),
        }
        p.run(0xA7AC, stop={0xA7CB}, hooks=hooks, limit=23000)
        self.assertEqual(events, [(0xA81F, 32), (0xA822, 0), (0xA827, 88), (0xA82A, 0),
                                  (0xA82F, 52), (0xA832, 0), (0xA865, 1), (0xA865, 1), (0xA87E, 40)])
        p.put(0xA9, 0)
        return p

    def test_a825_resource_link_poll_and_cx4_request_before_actor_binding(self):
        listing = self.report["stages"][14]
        self.assertEqual(listing["selectors"], ["2A:BFC4"])
        row, = next(v for v in self.report["loadSets"] if v["address"] == "2A:BFC4")["records"]
        self.assertEqual((row["resource"], row["destinationWord"], row["paletteOffset"], row["adjustment"]),
                         ("A1", "1000", "017E", 64))
        p = self.load_award(3, 15)
        self.assertEqual([pc for pc in p.trace if pc in (0x018011, 0x018000, 0x7E2686)],
                         [0x018011, 0x018000, 0x018000, 0x7E2686])
        self.assertEqual([(addr, value) for addr, value in p.writes if 0x7F40 <= addr & 65535 <= 0x7F4F],
                         [(0x7F4D, 2), (0x7F4E, 0), (0x7F48, 0), (0x067F4C, 1)])
        self.assertEqual((p.word(0xD18), p.word(0xD1D), p.word(0xD20), p.word(0xD29)), (0x201, 128, 128, 0x629))
        self.assertEqual((p.byte(0xD2E), p.byte(0xD30), p.word(0xD2C)), (0x9D, 0, 0xD4EC))
        self.assertEqual((p.byte(0x1FAD), p.byte(0xD4E), p.d), (14, 3, 0xD18))

    def test_a896_all_armor_masks_in_native_order(self):
        for mask in range(16):
            p = self.probe(0xD18)
            p.put(0x1FD0, 0xF0 | mask)
            p.put(0xD1D, 128, 2)
            p.put(0xD20, 127, 2)
            p.put(0x7F82A1, 0x21)
            p.put(0x7F83A1, 0x29)
            p.run(0xA896)
            parts = [part for part in range(4) if mask & 1 << part]
            self.assertEqual(p.trace.count(0xABD6), len(parts))
            self.assertEqual((p.m, p.ix, p.word(0xD4C), p.byte(0xD19)), (8, 16 if mask else 8, 16, 2))
            for k, part in enumerate(parts):
                d = 0x1818 + 32 * k
                self.assertEqual((p.word(d), p.word(d + 2), p.word(d + 10), p.word(d + 12)),
                                 (1, 0x16, 0x2E10 + 256 * part, 0xD18))
                self.assertEqual((p.word(d + 5), p.word(d + 8), p.byte(d + 0x11), p.byte(d + 0x18)),
                                 (128, 127, 0x3B, 0x21))
            self.assertEqual(p.word(0x1818 + 32 * len(parts)), 0)
            p.run(0xA7CB, stop={0xA7CF})
            self.assertEqual((p.m, p.ix), (8, 8))
            p.run(0xD008, limit=2000)
            for k, part in enumerate(parts):
                d = 0x1818 + 32 * k
                self.assertEqual((p.byte(d + 11), p.byte(d + 0x16), p.byte(d + 0x12)), (0, 0x9D, 4))
                self.assertEqual(p.word(d + 0x14), (0xD4F1, 0xD4F6, 0xD500, 0xD4FB)[part])
            p.put(0xD1D, 144, 2)
            p.put(0xD20, 125, 2)
            p.run(0xD008, limit=2000)
            self.assertEqual(p.trace.count(0x03EC25), len(parts))
            for k in range(len(parts)):
                d = 0x1818 + 32 * k
                self.assertEqual((p.word(d + 5), p.word(d + 8)), (144, 125))
            if parts:
                p.put(0x181B, 1)
                p.run(0xD008, limit=2000)
                self.assertEqual(p.word(0x1818), 0)
                self.assertIn(0x03EC41, p.trace)

    def publish_controls(self, p, components, full):
        io = self.probe()
        io.run(0x801A, stop={0x8047}, limit=4000)
        for addr in (0xA1, 0xA2, 0xC5, 0xC6, 0xC8, 0xC9, 0xCA, 0xCB, 0xCC, 0xCD):
            io.put(addr, p.byte(addr))
        io.run(0x7E2043, stop={0x7E213D})
        self.assertEqual(0x7E2093 in io.trace, full)
        self.assertEqual([v for k, v in io.writes if k & 65535 == 0x2132],
                         [x | mask for x, mask in zip(components, (32, 64, 128))])
        self.assertEqual([v for k, v in io.writes if k & 65535 == 0x2125], [p.byte(0xC8)])
        self.assertEqual(io.byte(0xA1), 0)

    def test_a8e8_eight_saved_stage_palette_pairs_and_window_positions(self):
        for stage, offset in enumerate((0x1720, 0x1740, 0x16C0, 0x16E0, 0x1680, 0x1700, 0x16A0, 0x1760), 1):
            p = self.probe(0xD18)
            p.put(0x1FAD, 14)
            p.put(0xD4E, stage)
            p.put(0xD4F, 0xB2)
            p.put(0x09CC, 1)  # Isolate palette changes from the even-visit producer.
            p.put(0xD19, 2)
            p.put(0xD20, 128, 2)
            p.put(0x47F, 0x61)
            p.put(0x4C0, 0x62)
            for b in range(16):
                p.run(0xA7C6, stop={0xA7CB})
                self.assertEqual((p.byte(0xB4), p.byte(0xD4D), p.byte(0xD19)), (b, b + 1, 2))
            first = 0x05B100 + offset
            second = first + 0x342E
            components = bytes((p.word(first + 12) >> shift) & 31 for shift in (0, 5, 10))
            p.run(0xA7C6, stop={0xA7CB})
            self.assertEqual(span(p, 0xCB, 3), components)
            self.assertEqual(span(p, 0xC8, 3), bytes([0x30, 0x10, 0x30]))
            self.assertEqual((p.byte(0xD4D), p.byte(0xD19)), (0, 4))
            self.publish_controls(p, components, False)
            p.put(0xA1, 0xFF if stage == 8 else 0)
            for index in range(65):
                p.run(0xA7C6, stop={0xA7CB})
                edges = [(k & 65535, v) for k, v in p.writes if k & 65535 in (0x2126, 0x2127)]
                self.assertEqual(edges[:2], [(0x2127, 255 - 2 * index), (0x2126, 2 * index)])
                self.assertEqual(p.word(0xD20), 127 - index)
                self.assertEqual(p.byte(0xD19), 4 if index < 64 else 6)
                self.assertEqual(edges[2:], [] if index < 64 else [(0x2126, 0), (0x2127, 255)])
            self.assertEqual((span(p, 0x480, 32), span(p, 0x4A0, 32)),
                             (read(self.image, first, 32), read(self.image, second, 32)))
            self.assertEqual((p.byte(0x47F), p.byte(0x4C0)), (0x61, 0x62))
            self.assertEqual((p.byte(0xA1), p.byte(0xD52), p.byte(0xD4D)), (0 if stage == 8 else 1, 1, 31))
            self.assertEqual(span(p, 0xC8, 6), bytes([0, 0, 63, 31, 31, 31]))
            self.publish_controls(p, [31] * 3, stage != 8)
            self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, 0xD18))

    def test_a985_odd_counter_enters_copy_without_moving(self):
        p = self.probe(0xD18)
        p.put(0xD4D, 0x7F)
        p.put(0xD4E, 1)
        p.put(0xD20, 128)
        p.run(0xA963, stop={0xA985})
        self.assertEqual((p.byte(0xD4D), p.word(0xD20)), (0x81, 128))
        p.run(0xA985)
        self.assertEqual(p.byte(0xD19), 6)

    def test_aa28_arms_decide_the_first_of_two_effects(self):
        for mask in (0, 2, 4, 15):
            p = self.probe(0xD18)
            p.put(0x1FD0, mask)
            p.put(0xD19, 0xFE08, 2)
            p.put(0xD1D, 128, 2)
            p.put(0xD20, 63, 2)
            p.put(0x9DD, 130, 2)
            p.run(0xA7C6, stop={0xA7CB})
            self.assertEqual(p.word(0xD19), 10)
            for turn, choice in ((1, 0x33 if mask & 2 else 0x32), (2, 0x34)):
                p.run(0xA7C6, stop={0xA7CB})
                d = 0x1818 + 32 * (turn - 1)
                self.assertEqual((p.word(d), p.word(d + 2), p.word(d + 10), p.byte(d + 17)),
                                 (1, 0, 16 + 256 * choice, 0x3D))
                self.assertEqual((p.word(d + 5), p.word(d + 8), p.byte(0xD1A)), (128, 63, 2 * turn))
            self.assertEqual((p.byte(0xD4C), p.word(0x9A2)), (30, 0xFF1D))
            for remaining in range(29, -1, -1):
                p.run(0xA7C6, stop={0xA7CB})
                self.assertEqual((p.byte(0xD4C), p.word(0xD19)), (remaining, 0x040A if remaining else 12))

    def test_aa5c_and_abd6_continue_past_the_full_effect_pool(self):
        for entry in (0xAA5C, 0xABD6):
            p = self.probe(0xD18, a=0x34)
            p.put(0xD1D, 128)
            p.put(0xD20, 63)
            p.put(0xD4D, 2)
            p.put(0xD30, 11)
            for d in range(0x1818, 0x1D18, 32):
                p.put(d, 0x0100, 2)  # The allocator examines both header bytes.
            for at in (0x1D17, 0x1D18, 0x1D28, 0x1D30, 0x1D31):
                p.put(at, 0x72)
            p.run(entry, limit=1000)
            self.assertIn(0xDAB0, p.trace)
            self.assertEqual((p.byte(0x1D17), p.byte(0x1D18), p.byte(0x1D31)), (0x72, 0x73, 0x72))
            self.assertEqual((p.word(0x1D1D), p.word(0x1D20)), (128, 63))
            self.assertEqual((p.word(0x1D22), p.word(0x1D1A), p.word(0x1D24), p.byte(0x1D29), p.byte(0x1D30), p.ix),
                             (0x3410, 0, 0, 0x3D, 0, 8) if entry == 0xAA5C else (0x3010, 22, 0xD18, 0x3B, 11, 16))

    def test_aa16_timeline_reaches_player_phase_on_visit_149(self):
        p = self.load_award(3, 15)
        p.put(0x7F86, 0, 2)
        p.put(0x7F89, 0, 2)
        phases = []
        counts = []
        for visit in range(1, 150):
            p.run(0xA7CB if visit == 1 else 0xA7AC, stop={0xA7EC}, hooks={0x815F: lambda c: None}, limit=9000)
            self.assertEqual((p.byte(0x9CC), p.d, p.db, p.m, p.ix), (visit, 0, 6, 8, 8))
            self.assertEqual(p.trace.count(0x03EC25), 0 if visit == 1 else 4)
            self.assertEqual(p.word(0xD20), max(63, min(128, 146 - visit)))
            state = p.word(0xD19)
            if not phases or state != phases[-1][1]:
                phases.append((visit, state))
            if 84 <= visit <= 115:
                self.assertEqual(span(p, 0xCB, 3), bytes([115 - visit]) * 3)
            if visit in (83, 118, 119, 125, 126, 128, 129, 149):
                count = sum(bool(p.byte(d)) for d in range(0x1818, 0x1D18, 32))
                counts.append((visit, count))
            self.assertNotIn(0xDAB0, p.trace)
        self.assertEqual(phases, [(1, 2), (18, 4), (83, 6), (116, 8), (117, 10), (118, 0x20A),
                                  (119, 0x40A), (149, 12)])
        self.assertEqual(counts, [(83, 20), (118, 21), (119, 22), (125, 22), (126, 21), (128, 21),
                                  (129, 20), (149, 20)])


if __name__ == "__main__":
    unittest.main()
