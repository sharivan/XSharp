"""P04. Stag Final Climb task preemptions and B61 collision order."""

from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

import native_x2_stag as stag


def receipt():
    return json.loads(stag.DEST.with_suffix(".json").read_bytes())


class StagChecks(unittest.TestCase):
    def test_held_pack_and_task_scan_final_cycles(self):
        for opcode in (("CMP", "d", 24), ("CMP", "m", 16)):
            self.assertEqual(stag.StagTrace.final_cycle(*opcode), (8, False))
        self.assertEqual(stag.StagTrace.final_cycle("ASL", "a", 14), (6, True))
        sta = 346864
        start = sta+32-stag.game.hold.WINDOW
        self.assertEqual((start, start+8, start+14+2, start+14+2+94), (8, 16, 24, 118))

    def test_which_interrupts_keep_an_admission(self):
        data = receipt()
        self.assertEqual([h["display"] for h in data["holds"]], list(stag.DETAIL))
        self.assertEqual(sum(h["command"][0] == h["display"] for h in data["holds"]), 6)
        self.assertEqual([h["display"] for h in data["holds"] if h["resume"] == 0xD2AA], [2041, 2616])
        self.assertEqual({p[0] for p in data["resumed"]} | set(stag.DETAIL), {p[0]+1 for p in data["edges"]})
        self.assertFalse({p[0] for p in data["resumed"]} & set(stag.DETAIL))
        self.assertEqual(data["players"][1][3:], data["players"][2][3:])
        self.assertEqual(data["players"][4][3:], data["players"][5][3:])

    def test_wait_loop_stack_guard(self):
        seed = stag.seed
        page = bytearray(seed.rx.PAGE)
        for index, address in ((0xED8, 0x10EBB8), (0xF28, 0x11EB17)):
            page[index:index+8] = (seed.rx.HOST+address).to_bytes(8, "little")
        seed.verify_stack(page, ((0xED8, 0x10EBB8),))
        for index in (0xED8, 0xF28):
            broken = bytearray(page)
            broken[index] ^= 1
            with self.assertRaises(ValueError):
                seed.verify_stack(broken, ((0xED8, 0x10EBB8),))
        with self.assertRaises(ValueError):
            seed.verify_stack(page[1:], ())

    def test_report_and_damaged_controls(self):
        data = receipt()
        self.assertEqual(stag.render(data), stag.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("bytes",), ("origin",), ("sites", "7E2000"), ("sites", "00CEA4"),
                     ("holds", 0, "end"), ("holds", 5, "vector"), ("holds", 8, "command", 6),
                     ("edges", 0, 3), ("edges", 2, 5), ("resumed", 0, 3), ("carries", 1, 2),
                     ("health", 1, 2), ("dispatch", 3, 2), ("players", 1, 3), ("historical", 0, 3, 1),
                     ("controls", 1, 4), ("descent", 0, "states", 1, 3), ("descent", 1, "changes", 0, 4),
                     ("descent", 1, "states", 6, 7), ("observed", 1, 8), ("passage", 0, "checks", 0, 3),
                     ("passage", 1, "checks", 1, 6), ("passage", 4, "checks", 0, 4),
                     ("passage", 5, "states", 1, 3, 9), ("contacts", 3, "events", 0, 4)):
            damaged = deepcopy(data)
            node = damaged
            for key in path[:-1]:
                node = node[key]
            node[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                stag.verify(damaged)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the private X2 USA image and Stag recording")
class StagPlayback(unittest.TestCase):
    def test_all_3488_states_from_the_archive(self):
        data = stag.evidence(stag.moth.asm.load_game("X2"), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        self.assertEqual(data, receipt())


if __name__ == "__main__":
    unittest.main()
