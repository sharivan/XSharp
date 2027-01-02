"""X1/03 mine carts, including the first cart's two wall contacts.

The scene, metatiles, geometry, rider descriptor and cart routine come
from the USA image. Supply a fixed camera relative to the cart to keep
it admitted. Simulate a stationary player for first contact, then let
$82:D7D0 and $88:982C move the rider. No player dispatch, music or PPU.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from test_x1_bank81_actors import put_fields
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import motion, select

B, P = 0x0E68, 0x0BA8
STAGE = 3
REFERENCE = Path(__file__).resolve().parents[2] / "docs/parity/x1-cart-rail.csv"


def cart(image, index):
    event = placements.decode_directory(image, placements.DIRECTORIES["X1"])[STAGE][2][index]
    if (event.kind, event.selector) != (3, 0x2B):
        raise ValueError("Expected the mine cart")
    p = foreground(image, STAGE)
    p.put(0xB95, layouts.pointer_rows(image, layouts.GAMES["X1"])[STAGE][3], 3)
    put_fields(p, B, {0: 1, 10: event.selector, 11: event.parameter, 14: 129})
    put_fields(p, B, {5: event.x, 8: event.y}, 2)
    put_fields(p, P, {0: 1, 1: 2, 39: 16, 42: 1})
    put_fields(p, P, {5: event.x - 71, 8: event.y - 24, 32: 0xA552}, 2)
    p.put(0xBA6, 0x1234, 2)
    p.put(0xC32, 1)
    return p


def turn(p, t, stop=()):
    select(p, B)
    for address in (0xA3, 0xA5, 0xA6, 0x1F25, *range(0xE8, 0xEE)):
        p.put(address, 0)
    p.put(0xB9C, t)
    x, y = p.word(B + 5), p.word(B + 8)
    p.put(0x1E4D, max(0, x - 128), 2)
    p.put(0x1E50, max(0, y - 100), 2)
    p.put(B + 34, x, 2)
    p.put(B + 36, y, 2)
    p.put(0x0CA1, p.word(P + 5), 2)
    p.put(0x0CA3, p.word(P + 8), 2)
    p.run(0x8897BA, stop=stop, hooks={0x8088A2: lambda _: None}, limit=6500)


def trip(image, index, visits):
    p = cart(image, index)
    yield "visit,x256,y256,vx256,up256,pose,facing,step,substep,contact,riderX,riderY"
    for t in range(1, visits + 1):
        if t == 1:
            turn(p, 0)
        if t == 4:
            p.put(P + 5, p.word(B + 5), 2)
            p.put(P + 8, p.word(B + 8) - 23, 2)
        turn(p, t)
        row = (t, *motion(p, B), p.byte(B + 23) & 1, p.byte(B + 17) >> 6 & 1,
               p.byte(B + 2), p.byte(B + 3), p.byte(B + 43), p.word(P + 5), p.word(P + 8))
        yield ",".join(map(str, row))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class MineCartRail(unittest.TestCase):
    def test_no_rider(self):
        image = asm.load_game("X1")
        for index, x, spawn, resting in ((1, 282, 366, 367), (24, 1774, 2394, 2386), (125, 5847, 1104, 1101)):
            p = cart(image, index)
            for t in range(5):
                turn(p, t)
                self.assertEqual(motion(p, B), (x * 256, (resting if t else spawn) * 256, 0, 0))
                self.assertEqual((p.byte(B + 2), p.byte(B + 43)), (0, 4 if t else 0))

    def test_parked_cart_spikes_reach_player_contact_but_not_the_rider(self):
        image = asm.load_game("X1")
        for dx, dy, hit in ((-38, -4, False), (-37, -4, True), (37, -4, True),
                            (38, -4, False), (36, -18, True), (36, -19, False),
                            (36, 22, True), (36, 23, False), (0, -23, False)):
            p = cart(image, 24)
            for t in range(4):
                turn(p, t)
            p.put(0x0C32, 0)
            p.put(P + 5, p.word(B + 5) + dx, 2)
            p.put(P + 8, p.word(B + 8) + dy, 2)
            turn(p, 4, stop=(0x849D07,))
            self.assertEqual(p.pc == 0x849D07, hit, (dx, dy))
            if hit:
                self.assertEqual(p.byte(B + 38), 2)

    def test_first_trip(self):
        self.assertEqual(list(trip(asm.load_game("X1"), 1, 411)), REFERENCE.read_text().splitlines())

    def test_last_trip(self):
        reference = REFERENCE.with_name("x1-cart-final.csv")
        self.assertEqual(list(trip(asm.load_game("X1"), 125, 547)), reference.read_text().splitlines())
