"""P04. X3 USA charged drill at the Crablaster collision boundary."""
from copy import deepcopy
from functools import cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_placements import DIRECTORIES, decode_directory
from native_x3_frost_post import catfish
from test_x3_bank01_successors import PLAYER, W, _quick_fang
from test_x3_crablaster_drill import BODY, body, run


def markers(image):
    stage = decode_directory(image, DIRECTORIES["X3"])[5][-1]
    selected = [row for row in stage if row.kind == 3 and row.selector == 17 and 992 <= row.y < 1280
                and 1280 <= row.x < 2432]
    if [(m.address, m.x, m.y, m.parameter) for m in selected] != [
            (0x3CE232, 1952, 1168, 0), (0x3CE24A, 2128, 1168, 0)]:
        raise ValueError("Unexpected Catfish placement")
    return selected


def visit(p, t, x):
    for a in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
        p.put(a, 0)
    p.put(0x09CB, t)
    p.put(0x09CC, t)
    p.put(PLAYER + 5, x, 2)
    p.d = 0
    p.trace = []
    p.run(0x00D9CB, stop=(0x00D9F7,), limit=12000)
    return body(p)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class ChargedReceiver(unittest.TestCase):
    @staticmethod
    @cache
    def prepared():
        image = asm.load_game("X3")
        first, _ = markers(image)
        p = _quick_fang(image)
        p._ram.update(catfish(image))
        for a, v in ((0x1E5D, 1880), (0x1E60, 1024), (PLAYER + 5, 2016), (PLAYER + 8, 1167),
                     (BODY + 5, first.x), (BODY + 8, first.y), (PLAYER + 2, 0x0114)):
            p.put(a, v, 2)
        for a, v in ((PLAYER + 17, 0), (PLAYER + 23, 0xBB), (BODY, 1), (BODY + 10, 17),
                     (0x1F1E, 0), (0x1F18, 5)):
            p.put(a, v)
        run(p, BODY, 0x07B68F)
        visit(p, 0, 2016)
        return p

    def test_body_precedes_the_charged_weapon_pool(self):
        p = deepcopy(self.prepared())
        self.assertEqual((p.word(W + 5), p.word(W + 8)), (1982, 1169))
        self.assertEqual(visit(p, 1, 2012), (2, 4, 12, 0, 46, 0))
        self.assertEqual((p.word(W + 5), p.word(W + 8)), (1978, 1169))
        self.assertEqual(visit(p, 2, 2012), (10, 4, 134, 16, 45, 0))
        route = (0x00D9D5, 0x07B68F, 0x07B72D, 0x00D9D8, 0x00D9E7, 0x01BE58, 0x01BEB4, 0x00D9F4)
        self.assertEqual([pc for pc in p.trace if pc in route], list(route))
        for t in range(3, 19):
            self.assertEqual(visit(p, t, 2012), (10 if t < 18 else 2, 4, 6, 18 - t, 45, 0))
            self.assertIn(0x07B6F2, p.trace)
        self.assertEqual(visit(p, 19, 2012), (4, 0, 128, 0, 44, 0))
        self.assertIn(0x07B74F, p.trace)
        visit(p, 20, 2012)
        self.assertEqual((p.word(BODY), p.word(W)), (0, 0x0201))

    def test_old_coordinate_decides_the_first_hit(self):
        for x in (1978, 1979, 1980, 1982):
            for fraction in (0, 255):
                with self.subTest(x=x, fraction=fraction):
                    p = deepcopy(self.prepared())
                    p.put(W + 5, x, 2)
                    p.put(W + 4, fraction)
                    p.put(BODY + 4, 255 - fraction)
                    state = visit(p, 1, 2012)
                    self.assertEqual(state[2:4], (134, 16) if x <= 1979 else (12, 0))
                    self.assertEqual(p.word(W + 5), 1978)

    def test_pass_gates_and_signed_occupancy(self):
        for gate in (0x1F25, 0x1F27, 0x1F35):
            for signed in (False, True):
                with self.subTest(gate=gate, signed=signed):
                    p = deepcopy(self.prepared())
                    p.put(W + 5, 1978, 2)
                    p.put(BODY, 129 if signed else 1)
                    p.put(W, 129 if signed else 1)
                    p.put(gate, int(gate != 0x1F35))
                    state = visit(p, 1, 2016)
                    receiver = gate != 0x1F27 or signed
                    weapon = gate != 0x1F35 and (gate != 0x1F25 or signed)
                    self.assertEqual(0x07B68F in p.trace, receiver)
                    self.assertEqual(0x01BE58 in p.trace, weapon)
                    self.assertEqual(state[2:4], (134, 16) if receiver else (12, 0))
                    self.assertEqual(p.word(W + 5), 1982 if weapon else 1978)
