"""B239. Shoulder edges, player colors and weapon meter while riding in X1 and X2."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import test_x1_ride_boarding as x1
import test_x2_bank03_rabbit as x2
from annotated_routines import load_game


# R, hold, release, R again, add L, release, L from the Buster.
PAD = (0, 16, 16, 0, 16, 48, 0, 32)
SELECTOR = (0, 2, 2, 2, 4, 0, 0, 16)


def meter(p, routine):
    # Call the OAM writer with the normal 8-bit accumulator and 16-bit
    # indexes. Keep its temporary storage out of the next player visit.
    q = deepcopy(p)
    q.d = 0
    q.p = (q.p | 0x20) & ~0x10
    q.run(routine, limit=1500)
    return q


class MountedWeapons(unittest.TestCase):
    def check_meter_art(self, game, image):
        import native_resource_streams as resources
        import native_stage_jobs as jobs

        jobs_by_id = jobs.catalogue(game, image)
        job = jobs_by_id["lists"][jobs_by_id["slots"][0]]
        self.assertEqual((job["resource"], job["transfers"][0]["destinationWord"]), ("0A", "6800"))
        worker = resources.probe(game, image, 10, base=0)[0]
        # OBJ names $80 and $82 share the outer columns and the gap.
        # Sample both sides of the central white highlight on all eight bars.
        for y in range(16):
            for x in (5, 6, 7, 8, 9, 10):
                for tile in (0, 2):
                    pos = 0x7F0000 + 32 * (tile + x//8 + (y//8)*16) + 2 * (y % 8)
                    value = sum((worker.byte(pos + d) >> (7 - x % 8) & 1) << k
                                for k, d in enumerate((0, 1, 16, 17)))
                    self.assertEqual(value, 15 if tile or y % 2 else 1 if x in (7, 8) else 11)

    def check_cap(self, p, destination):
        # The two rows are scheduled by the weapon handler. The left
        # corner uses the lighter gray, unlike Strike Chain in X2.
        rows = {p.word(a): p.word(a+4) | (p.byte(a+6) << 16) for a in range(0x501, 0x561, 8)}
        for x, y, expected in ((4, 0, 13), (2, 13, 13), (13, 13, 14)):
            pos = rows[destination + (y//8)*256] + 32 * (x//8) + 2 * (y % 8)
            value = sum((p.byte(pos + d) >> (7 - x % 8) & 1) << k for k, d in enumerate((0, 1, 16, 17)))
            self.assertEqual(value, expected)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
    def test_x1_all_meter_colors_while_riding(self):
        image = load_game("X1")
        self.check_meter_art("X1", image)
        _, _, forks, _ = x1.boarding_trace(image, save=(162,))
        p = forks[162]
        fills = (0x52F1, 0x03D6, 0x621F, 0x39FF, 0x7699, 0x2FFC, 0x66D4, 0x6F91)
        p.put(0x1F12, 4)
        for selector in range(2, 18, 2):
            p.put(0x1F86 + selector, 0x5C)
        for tick, held in enumerate((16, 0) * len(fills)):
            x1._begin(p, 162 + tick, held)
            x1._player(p, 162 + tick)
            p.run(0x8199C9, limit=9000)
            if held:
                self.assertEqual(p.byte(x1.P + 0x33), tick + 2)
                self.assertEqual(p.word(x1.P + 2), 0x12C)
                q = meter(p, 0x80D90B)
                self.assertEqual((q.word(0x71E), q.word(0x722)), (0x3620, 0x3680))
                self.assertEqual([q.word(0x460 + 2*j) for j in (1, 11, 13, 14, 15)],
                                 [0x7FFF, fills[tick//2], 0x6318, 0x4631, 0x0C63])
                self.check_cap(p, 0x6200)
            x1._world(p, 162 + tick)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
    def test_x3_meter_color_and_hyper_charge_bank(self):
        from native_probe import Probe
        from native_defeat_ink import ROWS

        image = load_game("X3")
        self.check_meter_art("X3", image)
        for selector, fill in enumerate((0x620C, 0x4388, 0x2108, 0x129C, 0x0318, 0x608C, 0x039C, 0x011C, 0x031F), 1):
            p = Probe(image, d=0x9D8, db=6)
            p.put(0xA0B, 2 * selector - 2)
            p.put(0xA12, 16)
            p.put(0x1FBA + 2 * selector, 0x5C)
            p.run(0x04804B, stop=(0x048056,), limit=8000)
            self.assertEqual(p.byte(0xA0B), 2 * selector)
            q = meter(p, 0x03919F)
            values = dict(q.writes)
            attr = 0x34 if selector == 9 else 0x36
            self.assertEqual([values[0x06601C + i] for i in (2, 3, 6, 7)], [0xAC, attr, 0x80, attr])
            self.check_cap(p, 0x6AC0)
            if selector == 9:
                # Hyper Charge uses the common OBJ2 bank, even during the white flash.
                for base in ROWS["X3"]:
                    self.assertEqual([q.word(base + 2*j) for j in (1, 11, 13, 14, 15)],
                                     [0x7FFF, fill, 0x6318, 0x4631, 0x0C63])
            else:
                self.assertEqual([q.word(0x460 + 2*j) for j in (1, 11, 13, 14, 15)],
                                 [0x739C, fill, 0x5294 if selector == 3 else 0x6318,
                                  0x318C if selector == 3 else 0x4210, 0x1080 if selector == 8 else 0x1084])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
    def test_x1_ride_armor(self):
        _, _, forks, _ = x1.boarding_trace(load_game("X1"), save=(162,))
        p = forks[162]
        p.put(0x1F12, 4)
        for weapon in (2, 4, 16):
            p.put(0x1F86 + weapon, 0x5C)
        for t, (held, selected) in enumerate(zip(PAD, SELECTOR, strict=True), 162):
            x1._begin(p, t, held)
            x1._player(p, t)
            # The boarding probe stops before the SRAM echo. Continue at
            # the shoulder handler called immediately after that check.
            p.run(0x8199C9, limit=9000)
            self.assertEqual((p.word(x1.V+2), p.word(x1.P+2)), (0x102, 0x12C))
            self.assertEqual(p.byte(x1.P+0x33), selected)
            self.assertEqual(p.byte(0x1F12), 0 if selected else 4)
            self.assertEqual(p.word(0x432), {0: 0x40C4, 2: 0x2168, 4: 0x1541, 16: 0x79C7}[selected])
            q = meter(p, 0x80D90B)
            self.assertEqual(q.pc, 0x80DA0F if selected else 0x80DA23)
            self.assertEqual(q.byte(0x71D), 80 if selected else 224)
            if selected:
                self.assertEqual((q.byte(0x71C), q.word(0x71E)), (24, 0x3620))
                self.assertEqual(p.word(0x476), {2: 0x52F1, 4: 0x03D6, 16: 0x6F91}[selected])
            x1._world(p, t)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
    def test_x1_all_ride_armor_selectors_including_depleted_shield(self):
        _, _, forks, _ = x1.boarding_trace(load_game("X1"), save=(162,))
        pilot = (0x40C4, 0x2168, 0x1541, 0x209A, 0x0074, 0x3CCE, 0x014F, 0x2908, 0x79C7)
        fills = (0x6E9F, 0x52F1, 0x03D6, 0x621F, 0x39FF, 0x7699, 0x2FFC, 0x66D4, 0x6F91)
        for shoulder, step in ((16, 1), (32, -1)):
            p = deepcopy(forks[162])
            p.put(0x1F12, 4)
            for i in range(1, 9):
                p.put(0x1F86 + 2*i, 0x40 if i == 3 else 0x4E)
            for tick, held in enumerate((shoulder, 0) * 9):
                x1._begin(p, 162 + tick, held)
                x1._player(p, 162 + tick)
                p.run(0x8199C9, limit=9000)
                i = (step * (tick // 2 + 1)) % 9
                self.assertEqual((p.word(x1.V + 2), p.word(x1.P + 2)), (0x102, 0x12C))
                self.assertEqual(p.byte(x1.P + 0x33), 2*i)
                self.assertEqual((p.word(0x432), p.word(0x476)), (pilot[i], fills[i]))
                q = meter(p, 0x80D90B)
                if i:
                    base = [0x5018, 0x3620]
                    middle = ([0x4018, 0x3682, 0x3018, 0x3682, 0x2018, 0x3682] if i == 3 else
                              [0x4018, 0x3680, 0x3418, 0x3680, 0x2418, 0x3682])
                    expected = base + middle + [0x1818, 0x3682, 0x0818, 0x3684]
                else:
                    expected = [0xE000, 0] * 6
                self.assertEqual([q.word(a) for a in range(0x71C, 0x734, 2)], expected)
                x1._world(p, 162 + tick)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_rabbit(self):
        for helmet in (False, True):
            with self.subTest(helmet=helmet):
                self._rabbit(helmet)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_rabbit_all_equipped_slots_in_both_directions(self):
        # The empty Giga Crush still occupies a position between Speed
        # Burner and Item Tracer. Both armor actions use X's usual colors.
        pilot = (0x40C4, 0x59A5, 0x01B1, 0x00F6, 0x1DC4, 0x28E8, 0x5CEF, 0x2908, 0x0452, 0x40C4, 0x40C4)
        fills = (0, 0x404D, 0x4157, 0x479C, 0x08F7, 0x08F7, 0x5E3D, 0x12FC, 0x08FC, 0x137F, 0x08F7)
        image = load_game("X2")
        for button, stride in ((16, 1), (32, -1)):
            p = x2.mounted(image)
            p.put(0x1FD0, 15)
            p.put(0x1F23, 4)
            for selector in range(2, 21, 2):
                p.put(0x1FB9 + selector, {18: 0x40, 20: 0x5C}.get(selector, 0x4E))
            for tick, held in enumerate((button, 0) * 11):
                p.d = 0
                x2.step(p, 65 + tick, held, held)
                p.run(0xCE9F, stop={0xCEA8}, limit=11000)
                index = ((tick // 2 + 1) * stride) % 11
                self.assertEqual((p.word(0xA09), p.byte(0xA0B), p.word(0x432)), (0x9B46, 2 * index, pilot[index]))
                q = meter(p, 0xD5D1)
                if not index:
                    self.assertNotIn(0xD5FA, q.trace)
                    continue
                self.assertEqual(p.word(0x476), fills[index])
                entries = dict(q.writes)
                tiles = tuple(entries[0x06601E + 4 * i] for i in range(7 if index == 10 else 6))
                self.assertEqual(tiles, {
                    9: (0x28, 0x82, 0x82, 0x82, 0x82, 0x84),
                    10: (0x28, 0x80, 0x80, 0x80, 0x80, 0x82, 0x84),
                }.get(index, (0x28, 0x80, 0x80, 0x82, 0x82, 0x84)))

    def _rabbit(self, helmet):
        p = x2.mounted(load_game("X2"))
        if helmet:
            p.put(0x1FD0, 1)
            p.put(0x1FB9 + 20, 0x5C)  # Item Tracer becomes the last choice.
        p.put(0x1F23, 4)
        for weapon in (2, 4, 16):
            p.put(0x1FB9 + weapon, 0x5C)
        last = 0
        order = (*SELECTOR[:-1], 20) if helmet else SELECTOR
        for t, (held, selected) in enumerate(zip(PAD, order, strict=True), 65):
            p.d = 0
            x2.step(p, t, held, held & ~last)
            p.run(0xCE9F, stop={0xCEA8}, limit=11000)
            self.assertIn(0x08BECC, p.trace)
            self.assertEqual((p.byte(x2.ARMOR+16) & 64, p.word(0xA09)), (64, 0x9B46))
            self.assertEqual(p.byte(0xA0B), selected)
            self.assertEqual(p.byte(0x1F23), 0 if selected else 4)
            self.assertEqual(p.word(0x432), {0: 0x40C4, 2: 0x59A5, 4: 0x01B1, 16: 0x0452, 20: 0x40C4}[selected])
            q = meter(p, 0xD5D1)
            self.assertEqual(q.pc, 0xD6D0 if selected else 0xD6E4)
            self.assertEqual(q.trace.count(0xD5FA), 9 if selected else 0)
            if selected:
                writes = dict(q.writes)
                self.assertEqual(bytes(writes[0x06601C+j] for j in range(4)), bytes((24, 80, 0x28, 0x36)))
                self.assertEqual(p.word(0x476), {2: 0x404D, 4: 0x4157, 16: 0x08FC, 20: 0x08F7}[selected])
            last = held


if __name__ == "__main__":
    unittest.main()
