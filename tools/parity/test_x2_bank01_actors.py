"""X2 USA Pararoid S-38 defeat and exit debris probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


ACTOR = 0x0D18


def defeat_actor(image, seed):
    p = Probe(image, db=6, d=ACTOR)
    p.put(ACTOR, 1)
    p.put(ACTOR + 1, 4)
    p.put(ACTOR + 10, 0x12)
    for address, value in ((ACTOR + 5, 4000), (ACTOR + 8, 1888), (0x09DD, 3980), (0x09E0, 1900),
                           (0x1E5D, 3900), (0x1E60, 1800), (0x9D6, seed), (0x1E6E, 3900),
                           (0x1E70, 3900), (0x1E78, 1800), (0x1E7E, 1800),
                           (0x7FCDB1, 4600), (0x7FCDB3, 1420), (0x7FCDB5, 2020)):
        p.put(address, value, 2)
    return p


def pararoid_defeat_samples(image, first_tick=0, *, full_effect_pool=False):
    """One dispatch per visit, beginning one update after a lethal hit."""
    p = defeat_actor(image, 0x1234)
    if full_effect_pool:
        for slot in range(0x1818, 0x1D18, 32):
            p.put(slot, 1)
    rows = []
    for i in range(180):
        tick = (first_tick + i) & 255
        p.put(0x9CC, tick)
        for address in (0xE9, 0xEA, 0xA4, 0x9D3):
            p.put(address, 0)
        old = p.word(0x9D6)
        p.run(0xD211, limit=2500)
        rows.append(dict(visit=i + 1, tick=tick, before=old, seed=p.word(0x9D6),
                         draws=p.trace.count(0x08CB42), drop=p.trace.count(0x08DFF5),
                         remaining=p.byte(ACTOR + 0x2C), occupied=p.byte(ACTOR),
                         submit=int(0xD859 in p.trace), command=p.byte(0x9A2) if p.byte(0x9D3) else 0,
                         item=p.byte(0x1522), subtype=p.byte(0x1523),
                         itemX=p.word(0x151D), itemY=p.word(0x1520),
                         bounds=tuple(p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E))))
    return rows


def next_seed(seed):
    high = (3 * seed >> 8) & 255
    return high << 8 | (high + seed) & 255


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank01Actors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_c9b1_final_item_draw_follows_three_bounds_restores(self):
        for first_tick in (0, 13):
            rows = pararoid_defeat_samples(self.image, first_tick)
            seed = 0x1234
            for r in rows:
                gate = r["tick"] % 16 == 0
                last = r["visit"] == 180
                self.assertEqual((r["remaining"], r["occupied"]), (180 - r["visit"], int(not last)))
                self.assertEqual((r["before"], r["draws"], r["drop"]), (seed, 3 * gate + last, int(last)))
                self.assertEqual(r["submit"], int(not last and not r["tick"] & 1))
                self.assertEqual(r["bounds"], (3900, 4600, 1420, 2020) if last else (3900, 3900, 1800, 1800))
                self.assertEqual(r["command"], (0x23, 0x26)[next_seed(seed) & 1] if gate else 0)
                for _ in range(3 * gate + last):
                    seed = next_seed(seed)
                self.assertEqual(r["seed"], seed)
                self.assertEqual((r["item"], r["subtype"], r["itemX"], r["itemY"]),
                                 (4, 0, 4000, 1888) if last else (0, 0, 0, 0))
            self.assertEqual((sum(r["draws"] for r in rows), seed), (37, 0x54FF))
            self.assertEqual(rows[-1]["before"], 0xC4AB if first_tick else 0xC6AB)
        p = defeat_actor(self.image, 0xC6AB)
        p.put(ACTOR + 2, 2)
        p.put(ACTOR + 0x2C, 1)
        p.put(0x9CC, 179)
        p.run(0xD211)
        order = [0x01C9B1, 0x01C9BB, 0x01C9C2, 0x01C9C9, 0x08DFF5, 0x08CB42, 0xDA7D, 0xDB5C, 0x08D79A]
        self.assertEqual([pc for pc in p.trace if pc in order], order)
        self.assertEqual((span(p, ACTOR, 4), p.word(ACTOR + 14)), (bytes(4), 0))
        self.assertEqual((p.d, p.db, p.m, p.ix), (ACTOR, 6, 8, 8))

    def test_c9b1_all_row_one_intervals_and_failed_allocation(self):
        # With seed low byte zero, these 256 high bytes visit every draw exactly once.
        found = set()
        for high in range(256):
            p = defeat_actor(self.image, high << 8)
            p.put(ACTOR + 0x2C, 1)
            p.put(0x1523, 0x7E)
            p.run(0x01C9B1)
            value = next_seed(high << 8) & 255
            found.add(value)
            item, subtype = ((2, 2) if value < 60 else (2, 0) if value < 145 else (1, 1) if value < 195
                             else (1, 0) if value < 240 else (4, 0x7E))
            self.assertEqual((p.byte(0x1518), p.byte(0x1522), p.byte(0x1523)), (1, item, subtype), value)
            self.assertEqual((p.word(0x151D), p.word(0x1520)), (4000, 1888))
        self.assertEqual(len(found), 256)
        p = defeat_actor(self.image, 0xC6AB)
        p.put(ACTOR + 0x2C, 1)
        for addr in range(0x1518, 0x1818, 48):
            p.put(addr, 1)
        p.run(0x01C9B1)
        self.assertEqual((p.word(0x9D6), p.byte(ACTOR), p.word(0x1E70)), (0x54FF, 0, 4600))
        self.assertFalse(any(0x1518 <= addr & 0xFFFF < 0x1818 for addr, _ in p.writes))
        p.put(ACTOR, 1)
        p.put(ACTOR + 0x2C, 0)
        p.run(0x01C9B1)
        self.assertEqual((p.byte(ACTOR + 0x2C), p.byte(ACTOR), p.word(0x9D6)), (255, 1, 0x54FF))

    def test_c5ff_three_exit_debris_attempts_precede_motion_and_delay_draw(self):
        horizontal = (-292, -170, -170, -134, 134, 170, 170, 292)
        upward = (918, 1176, 1176, 1386, 1386, 918, 918, 918)
        offset = (-12, -6, -6, -2, 2, 6, 6, 12)
        subtype = (5, 4, 4, 4, 4, 4, 3, 3)
        seen = [set(), set(), set()]
        fetched = set()
        readers = {0x01C9F4: ("LDA", 0, 16), 0x01C9FA: ("LDA", 2, 16),
                   0x01CA03: ("ADC", 4, 16), 0x01CA17: ("ORA", 6, 8)}
        for free in range(4):
            for seed in (*range(8), 0x1234, 0xD8AB):
                for cam_y in (185, 186):
                    p = self.probe(ACTOR)
                    p.put(0x7F8312, 0x29)
                    p.put(0x1E60, cam_y, 2)
                    p.put(0x09D6, seed, 2)
                    p.put(ACTOR + 4, (3000 << 8) | 123, 3)
                    p.put(ACTOR + 7, (440 << 8) | 64, 3)
                    p.put(ACTOR + 26, 257, 2)
                    p.put(ACTOR + 28, 0xFE00, 2)
                    for i in range(40):
                        slot = 0x1818 + i * 32
                        p.put(slot, int(i >= free))
                        p.put(slot + 4, 51)
                        p.put(slot + 7, 72)
                    data, visits = p._data, []

                    def inspect(name, mode, arg, pc):
                        if pc in readers:
                            operation, field, width = readers[pc]
                            self.assertEqual((name, mode, p.m, p.ix, p.db), (operation, "wy", width, 16, 6))
                            self.assertIn(p.y, range(0, 64, 8))
                            base = p._effective(mode, arg)
                            self.assertEqual(base, 0x06C437 + p.y + field)
                            fetched.update(range(base, base + width // 8))
                            visits.append((pc, p.y))
                        return data(name, mode, arg, pc)

                    p._data = inspect
                    p.run(0x01C5F2, limit=2000)
                    self.assertEqual(len(visits), 4 * free)
                    self.assertEqual((p.trace.count(0x01C9D9), p.trace.count(0xDA97)), (3, 3))
                    self.assertEqual((p.word(ACTOR + 26), p.word(ACTOR + 5), p.word(ACTOR + 8)), (0, 3000, 442))
                    self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, ACTOR))
                    current = seed
                    for i in range(free):
                        slot = 0x1818 + i * 32
                        first = next_seed(current)
                        current = next_seed(first)
                        j, k = first & 7, current & 7
                        self.assertEqual(visits[4*i:4*i+4], [(site, j * 8) for site in readers])
                        seen[0].add(j)
                        seen[1].add(k)
                        self.assertEqual((p.byte(slot), p.byte(slot + 10), p.byte(slot + 11)), (1, 43, subtype[k]))
                        self.assertEqual((p.word(slot + 26), p.word(slot + 28), p.word(slot + 30)),
                                         (horizontal[j] & 0xFFFF, upward[j], 64))
                        self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (3000 + offset[j], 440))
                        self.assertEqual((p.byte(slot + 4), p.byte(slot + 7)), (51, 72))
                        self.assertEqual(p.byte(slot + 17), 0x69 if j < 4 else 0x29)
                    after = cam_y == 185
                    self.assertEqual(p.trace.count(0x08CB42), 2 * free + after)
                    if after:
                        current = next_seed(current)
                        seen[2].add((current & 6) >> 1)
                    delay = (32, 64, 64, 128)[(current & 6) >> 1] if after else 0
                    self.assertEqual((p.byte(ACTOR + 3), p.word(ACTOR + 54)), (4 if after else 2, delay))
                    self.assertEqual(p.word(0x09D6), current)
        self.assertEqual(seen, [set(range(8)), set(range(8)), set(range(4))])
        self.assertEqual(fetched, {0x06C437 + i * 8 + field for i in range(8) for field in range(7)})

    def test_ca3a_selective_release_and_ca6b_staging_boundaries(self):
        p = self.probe(ACTOR)
        for i in range(40):
            s = 0x1818 + 32 * i
            p.put(s, (0x1101, 1, 1, 0, 0x100)[i % 5], 2)
            p.put(s + 10, (0x1E33, 0x1D33, 0x1E32, 0x1E33, 0x1E33)[i % 5], 2)
            p.put(s + 12, 0xAF)
        p.put(0x1D18, 1)
        p.put(0x1D22, 0x1E33, 2)
        p.put(0xA1, 255)
        p.run(0x01C8B1, stop={0x01C8B7})
        self.assertLess(p.trace.index(0x01CA3A), p.trace.index(0x01CA6B))
        self.assertEqual(p.trace.count(0x01CA3F), 40)
        for i in range(40):
            s = 0x1818 + 32 * i
            self.assertEqual((p.word(s), p.byte(s + 12)), ((0, 1, 1, 0, 0)[i % 5], 0xAF))
        self.assertEqual(p.byte(0x1D18), 1)
        addresses = [a & 0xFFFF for a, _ in p.writes if 0x03DF <= a & 0xFFFF <= 0x0400]
        self.assertEqual(addresses, list(range(0x03E0, 0x0400)))
        self.assertEqual((p.word(ACTOR + 0x39), p.byte(ACTOR + 0x3B)), (0xD040, 5))
        self.assertEqual((p.byte(0xA1), p.word(0), p.x, p.y, p.m, p.ix), (0, 0, 32, 32, 8, 8))


if __name__ == "__main__":
    unittest.main()
