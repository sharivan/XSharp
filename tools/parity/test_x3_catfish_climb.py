"""P04. Window geometry, HDMA ordering, and held versus worker posts in Catfish."""
from copy import deepcopy
import json
import os
from pathlib import Path
from types import SimpleNamespace
import unittest

import native_x3_catfish_climb as ac
from native_probe import Probe


def receipt():
    return json.loads(ac.DEST.with_suffix(".json").read_bytes())


def pair(width, height):
    a, b = ac.window.boundaries(width, height)
    shadow = bytearray(8192)
    shadow[0x1858:0x185A] = bytes((1, 1))
    shadow[0x185C:0x185E] = bytes((128, 80))
    shadow[0x1862] = 0x2A
    shadow[0x1872:0x1874] = bytes((width, height))
    shadow[0x8D1] = shadow[0x8D8] = 1
    shadow[0x8D4:0x8D6] = (0x902).to_bytes(2, "little")
    shadow[0x8DB:0x8DD] = (0x902+len(a)).to_bytes(2, "little")
    shadow[0x952:0x952+len(a+b)] = a+b
    active = shadow.copy()
    active[0x902:0x952] = shadow[0x952:0x9A2]
    return shadow, active


def requests(row, odd=False):
    ram = SimpleNamespace(word=lambda n: ac.word(row, n), byte=row.__getitem__)
    return list(ac.window.requests(ram, ac.cpu.clk.Phase(1, 0, odd)))


class Dialogue(unittest.TestCase):
    def test_shadow_copy_and_deferred_pointer(self):
        a, current = pair(16, 16)
        b, following = pair(17, 17)
        self.assertEqual((ac.word(a, 0x8DB), ac.word(b, 0x8DB)), (0x90B, 0x909))
        self.assertEqual(ac.window.verify_lists(a, current), (False, False))
        current[0x952:0x9A2] = b[0x952:0x9A2]
        current[0x8DB] = b[0x8DB]
        self.assertEqual(ac.window.verify_lists(a, current), (True, True))
        for other in (following, a):
            with self.assertRaises(ValueError):
                ac.window.verify_lists(a, other)
        current[0x951] = 1
        with self.assertRaises(ValueError):
            ac.window.verify_lists(a, current)

    def test_zero_is_a_terminator_and_long_counts_split(self):
        for width, h, count, starts in ((0, 0, 81, 1), (1, 1, 225, 4), (16, 16, 225, 4),
                                        (17, 17, 225, 3), (88, 48, 225, 3), (40, 0, 81, 1)):
            _, row = pair(width, h)
            for odd in (False, True):
                stream = requests(row, odd)
                self.assertEqual(len(stream), count)
                self.assertEqual(stream[0][1], 24)
                self.assertEqual(sum(cost == 40 for _, cost in stream), starts)
                self.assertEqual(stream[1], (37*1324+1064-4*odd, 40))
                self.assertTrue(all(b[0]-a[0] == 1324 for a, b in zip(stream[1:], stream[2:])))
            row[0x902] |= 128
            with self.assertRaises(ValueError):
                requests(row)
        for width, height in ((89, 0), (0, 49), (-1, 1), (4, -1)):
            with self.assertRaises(ValueError):
                ac.window.boundaries(width, height)

    def test_descriptor_and_call_cycle_controls(self):
        for second in (9, 11):
            ports = {0x4370+i: v for i, v in enumerate((0, 0x26, 2, 9, 0))}
            ports.update({0x4360+i: v for i, v in enumerate((0, 0x27, second, 9, 0))})
            self.assertEqual(ac.window.source(ports), 0x900+second)
            for key in ports:
                with self.assertRaises(ValueError):
                    ac.window.source({**ports, key: ports[key] ^ 1})
        call = SimpleNamespace(raw=bytes([0x20, 0, 0]), mnemonic="JSR")
        correct = ac.window.cycles(call, 46, None)
        early = ac.early_idle(call, 46, None)
        self.assertEqual(correct, (8, 8, 8, 6, 8, 8))
        self.assertEqual(sum(correct), sum(early))
        self.assertNotEqual(correct, early)
        with self.assertRaises(ValueError):
            ac.window.cycles(call, 62, None)

    def test_replay_evidence_and_changed_admissions(self):
        data = receipt()
        self.assertEqual(ac.render(data), ac.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key in ("callbacks", "inputs", "images", "lowBytes", "pending", "transfers", "payload",
                    "dmaClocks", "earlyTable"):
            with self.assertRaises(ValueError):
                ac.verify(dict(data, **{key: data[key]+1}))
        for key, i, field, value in (("held", 0, "waits", 1), ("held", 1, "player", 1),
                                     ("held", 2, "atH0", 0), ("held", 4, "saved", "038F69"),
                                     ("held", 6, "entry", 118), ("workers", 2, "status", 0xA5),
                                     ("workers", 0, "atVector", 255), ("windows", 1, 2, 0x90B),
                                     ("detail", 0, 6, -2), ("phases", 5, 6, 87)):
            wrong = deepcopy(data)
            wrong[key][i][field] = value
            with self.assertRaises(ValueError):
                ac.verify(wrong)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Needs X3 USA")
class NativeLists(unittest.TestCase):
    def test_all_default_extent_pairs(self):
        p = Probe(ac.cpu.fp.asm.load_game("X3"), db=6, d=0x1858)
        p.put(p.d+4, 128)
        p.put(p.d+5, 80)
        for width in range(89):
            for height in range(49):
                p.put(p.d+26, width)
                p.put(p.d+27, height)
                p.run(0x02FBDD, limit=160)
                self.assertEqual((p.m, p.ix, p.d, p.s, p.db), (8, 8, 0x1858, 0x1FF, 6))
                a, b = ac.window.boundaries(width, height)
                self.assertEqual(p.word(0x8DB), 0x902+len(a))
                self.assertEqual(bytes(p.byte(0x952+j) for j in range(len(a+b))), a+b, (width, height))


@unittest.skipUnless(all(os.getenv(k) for k in ("XSHARP_TEST_X3_CAPTURES", "XSHARP_TEST_ROM_X3",
                                                  "XSHARP_TEST_X3_CATFISH_END", "XSHARP_TEST_X3_CATFISH_DETAIL")),
                     "Needs the complete private pair and five-field detail run")
class PrivateReplay(unittest.TestCase):
    def test_continuous_prediction_and_early_idle_control(self):
        pair = Path(os.environ["XSHARP_TEST_X3_CATFISH_END"])
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        folder = Path(os.environ["XSHARP_TEST_X3_CATFISH_DETAIL"])
        self.assertEqual(ac.evidence(pair, root, folder), receipt())


if __name__ == "__main__":
    unittest.main()
