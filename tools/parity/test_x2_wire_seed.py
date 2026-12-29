"""P04 and B90. Wire Sponge initial clock, owner and repeated admission controls."""

from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

import native_x2_wire_seed as wire


def receipt():
    return json.loads(wire.DEST.with_suffix(".json").read_bytes())


def page_for(ret):
    page = bytearray(wire.rx.PAGE)
    for index, relative in ((0xEE8, ret), (0xF18, 0x33DE5), (0xF28, 0x11EB17)):
        page[index:index+8] = (wire.rx.HOST+relative).to_bytes(8, "little")
    return page


class WireSeed(unittest.TestCase):
    def test_displacement_read_half_and_debt(self):
        pc_mar = (0x8105, 0x8104)
        for name, ret, debt, first in ((wire.BASIC, 0x10EE17, 4, (0x8103, 132)),
                                       (wire.GAP, 0x10E977, 2, (0x8100, 106))):
            page = page_for(ret)
            self.assertEqual(wire.pending(name, pc_mar, debt, page), first)
            for pair, time, saved in ((pc_mar, 6-debt, page), ((0x8104, 0x8103), debt, page),
                                      (pc_mar, debt, page_for(ret+1)), (pc_mar, debt, page[1:])):
                with self.subTest(name=name, pair=pair, debt=time), self.assertRaises(ValueError):
                    wire.pending(name, pair, time, saved)

    def test_refresh_writer_and_first_changed_stack_byte(self):
        for name, case in receipt().items():
            before, after = (part["rows"][0] for part in case["control"]["cases"])
            retries = sum(after[6:])-sum(before[6:])
            self.assertEqual(after[4]-before[4], 538)
            self.assertEqual(after[2]-before[2], 538+78*retries)
            self.assertEqual(after[2]-before[2], -8 if name == wire.BASIC else 1318)
            self.assertEqual([r[0] for r in case["control"]["cases"][1]["rows"] if r[3]][0],
                             6 if name == wire.BASIC else 2)

    def test_four_reservations_and_delayed_publication(self):
        data = receipt()
        basic = data[wire.BASIC]["observed"]
        self.assertEqual(basic["initialized"], 542)
        self.assertEqual([r[7] for r in basic["orbs"]], [0, 64, 64, 3])
        self.assertEqual([r[0] for r in basic["regions"][1::2]], [r[0]+1 for r in basic["orbs"]])
        self.assertEqual([r[0] for r in basic["applied"][1::2]], [r[0]+2 for r in basic["orbs"]])
        self.assertEqual(basic["applied"][2][:2], [2008, 1])
        self.assertEqual(data[wire.GAP]["observed"]["orbs"], [])
        self.assertEqual(sum(row["observed"]["visits"] for row in data.values()), 11020)

    def test_report_and_changed_evidence(self):
        data = receipt()
        self.assertEqual(wire.render(data), wire.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in ((wire.BASIC, "start", 2), (wire.GAP, "observed", "holds", 0),
                     (wire.BASIC, "observed", "orbs", 3, 8), (wire.BASIC, "observed", "applied", 2, 0),
                     (wire.GAP, "control", "initial", 1), (wire.BASIC, "control", "cases", 0, "rows", 0, 6),
                     (wire.GAP, "control", "cases", 1, "rows", 1, 3, 0),
                     (wire.BASIC, "control", "cases", 1, "counts", "07FD27")):
            changed = deepcopy(data)
            node = changed
            for key in path[:-1]:
                node = node[key]
            node[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                wire.verify(changed)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Requires the private X2 USA image and both Wire Sponge recordings")
class WireSeedRuns(unittest.TestCase):
    def test_first_eight_inputs_and_all_observed_weather_states(self):
        data = wire.evidence(wire.moth.asm.load_game("X2"), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        self.assertEqual(data, receipt())


if __name__ == "__main__":
    unittest.main()
