"""B275/B407/B409. Verify the linked assembly, upper encounter and palette clocks."""
import os
import unittest

import managed_x2_sigma_descent as host


class Alignment(unittest.TestCase):
    def test_reference_positions_and_digest(self):
        motion = [host.coordinates(i) for i in range(442)]
        self.assertEqual(motion[0:53:13], [(2051, 1923), (2126, 1998), (2200, 2072),
                                          (2275, 2147), (2350, 2222)])
        self.assertEqual(motion[199:201], [(3195, 3067), (3201, 3073)])
        self.assertEqual(host.vertical(motion), host.MATCH)

    def test_mask_projections_distinguish_setup_and_retirement(self):
        self.assertEqual([(n, up, delayed) for n in range(16)
                          for _, up, delayed in [host.eligible(0, n)] if up != delayed],
                         [(0, [0, 16, 32, 48], [16, 32, 48]), (5, [11, 27, 43], [11, 27, 43, 59])])
        self.assertEqual(host.eligible(0, 3), (list(range(5, 62, 8)), [13, 29, 45], [13, 29, 45]))


@unittest.skipUnless(os.getenv(host.BUILD) and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Needs the private X2 USA ROM and .NET 9 build at " + host.drop.HOST)
class CompiledRoute(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = host.drop.asm.load_game("X2")
        cls.data = host.trace(os.environ[host.BUILD])
        cls.rows, cls.shaft = host.comparison(cls.image, cls.data)
        cls.floor, cls.starts = host.floor(cls.data)

    def test_draw_list_windows(self):
        orders = self.data["order"]
        self.assertEqual(len(orders), 738)
        self.assertEqual(sum(r["zero"]["xy"] == [3760, 441] for r in orders), 312)
        self.assertTrue(all(r["zero"]["Priority"] < r["sigma"]["Priority"] for r in orders))
        self.assertEqual({(r["zero"]["ReleasedQueue"], r["sigma"]["ReleasedQueue"]) for r in orders},
                         {(None, None)})

    def test_lower_band_has_no_children(self):
        low, high, delayed = host.eligible(2014, self.floor[2014]["clock"])
        self.assertEqual(low, [2019, 2027, 2035, 2043, 2051, 2059, 2067, 2075])
        self.assertEqual([start for start, *_ in self.starts], high)
        self.assertEqual(high, delayed)
        self.assertTrue(all(e["xy"][1] < 480 for r in self.floor.values() for e in r["sparks"]))

    def test_auxiliary_and_explosion_ownership(self):
        self.assertEqual([i for i, r in self.floor.items() if any(a["owned"] for a in r["aux"])],
                         list(range(2014, 2074)))
        self.assertEqual([i for i, r in self.floor.items() for e in r["sparks"] if e["MarkedToRemove"]],
                         [2049, 2065, 2081])
        self.assertEqual(sum(e["owned"] for r in self.floor.values() for e in r["sparks"]), 66)

    def test_arrival_and_landing(self):
        self.assertEqual({r["state"] for i, r in self.rows.items() if 320 <= i < 595}, {"Descent"})
        self.assertEqual([i for i in range(342, 596) if self.rows[i]["Landed"]], [595])
        self.assertEqual(self.rows[595]["xy"], [3705, 3503])
        self.assertEqual(self.rows[783]["xy"], [3633, 3503])

    def test_shaft_stays_at_first_step(self):
        self.assertEqual([b["sum"] for b in self.shaft], [201, 155, 128, 92, 75])
        self.assertEqual({r["bg"][2]["hash"] for r in self.rows.values()}, {self.shaft[0]["hash"]})
        mismatch = [k for k in range(442)
                    if self.rows[342+k]["bg"][2]["hash"] != self.shaft[min(4, k//13)]["hash"]]
        self.assertEqual(mismatch, list(range(13, 442)))

    def test_paired_boss_bands_keep_their_own_clock(self):
        self.assertEqual([[b["sum"] for b in self.rows[d]["bg"]] for d in range(723, 784, 15)],
                         [[75, 75, 201], [275, 122, 201], [365, 182, 201], [476, 234, 201], [610, 304, 201]])
        self.assertEqual([self.rows[i]["bg"][0]["firstWord"] for i in (320, 341, 342, 722, 723)],
                         [0x1400, 0x1400, 0, 0, 0x1400])

    def test_report(self):
        self.assertEqual(host.render(self.image, self.data), host.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
