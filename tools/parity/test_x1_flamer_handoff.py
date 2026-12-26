"""Event-created Flamer carriers and same-sweep body and link initialization in US X1."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_crossing_platforms import asm, enter_group, ITEM_PASS

BODY = 0x0E68
FIRST = BODY + 64
ENEMIES = tuple(range(BODY, 0x1228, 64))
CARRIER = 0x1838


def sweep(p):
    """Follow the two passes from their live hold checks, ending before the unrelated pool."""
    p.run(0x80D25A, stop={0x80D274}, limit=6500)


def waiting(image, visits):
    p = enter_group(image, 0x0F)
    p.put(0x1E4D, 1648, 2)
    p.put(0x1E50, 640, 2)
    for _ in range(visits):
        sweep(p)
    return p


def reveal(image, *, camera=1728, player=(1900, 695), seed_y=0):
    p = waiting(image, 10)
    p.put(BODY + 8, seed_y, 2)
    p.put(0x0BAD, player[0], 2)
    p.put(0x0BB0, player[1], 2)
    p.put(0x1E4D, camera, 2)
    sweep(p)
    return p


def chain_sample(p):
    links = [[p.byte(d + 11), p.byte(d + 1), p.byte(d + 0x3B), p.byte(d + 0x3C),
              p.word(d + 5), p.word(d + 8)]
             for d in ENEMIES[1:] if p.byte(d) and p.byte(d + 10) == 0x38]
    body = [p.byte(BODY + 1), p.byte(BODY + 0x3B), p.word(BODY + 5), p.word(BODY + 8)]
    history = [p.word(BODY + off) for off in (0x33, 0x35, 0x37, 0x39)]
    return dict(body=body + history, links=links, carrier=[p.word(CARRIER + 5), p.word(CARRIER + 8)])


def chain_trace(image, *, player=(1900, 695), seed_y=0, last=94):
    p = reveal(image, player=player, seed_y=seed_y)
    result = [chain_sample(p)]
    for _ in range(last):
        sweep(p)
        result.append(chain_sample(p))
    return result


def owner_probe(image, offset, value):
    """Synthetic single-link boundary. Change one field after part one's initialization."""
    p = reveal(image)
    for _ in range(4):
        sweep(p)
    p.put(BODY + offset, value)
    p.d = FIRST
    p.run(0x83DF7F, limit=1200)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 USA image")
class FlamerCarrierTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_outside_counter_first_admission_and_saturation(self):
        for count, value, expected in ((9, 9, 0), (10, 10, 1), (130, 128, 1)):
            p = waiting(self.image, count)
            self.assertEqual(p.byte(CARRIER + 31), value)
            self.assertFalse(p.byte(BODY))
            # 1968 - 1648 = 320 is out. A one-pixel change admits only that lift.
            p.put(0x1E4D, 1649, 2)
            sweep(p)
            self.assertEqual(p.byte(CARRIER + 31), 0)
            self.assertEqual((p.trace.count(0x84A1D0), p.trace.count(0x828321)), (expected, expected))
            self.assertEqual(p.byte(BODY), expected)
            if expected:
                self.assertEqual((p.byte(BODY + 10), p.byte(BODY + 11), p.word(BODY + 12)),
                                 (0x38, 0x80, CARRIER))

    def test_link_veto_and_exhaustion_consume_the_pending_attempt(self):
        for count, ident, allocations in ((1, 0x38, 0), (15, 0x22, 1)):
            p = waiting(self.image, 10)
            for d in ENEMIES[:count]:
                p.put(d, 1)
                p.put(d + 10, ident)
                p.put(d + 11, 2)
            # Stop at the end of the item pass. The unrelated enemy occupants are synthetic.
            p.put(0x1E4D, 1649, 2)
            p.run(ITEM_PASS, limit=5000)
            self.assertEqual((p.trace.count(0x84A1D0), p.trace.count(0x828321)), (1, allocations))
            self.assertEqual(p.byte(CARRIER + 31), 0)
            self.assertFalse(any(p.byte(d + 11) == 0x80 for d in ENEMIES))
            for d in ENEMIES:
                p.put(d, 0, 2)
            p.run(ITEM_PASS, limit=5000)
            self.assertNotIn(0x84A1D0, p.trace)
            self.assertFalse(p.byte(BODY))

    def test_one_pixel_can_change_which_carrier_wins(self):
        for camera, owner, body_x, body_y, calls in ((1728, 0x1838, 1968, 698, 1),
                                                    (1729, 0x1808, 2048, 760, 2)):
            p = reveal(self.image, camera=camera, seed_y=837)
            self.assertEqual((p.trace.count(0x84A1D0), p.trace.count(0x828321)), (calls, 1))
            self.assertLess(p.trace.index(0x83F169), p.trace.index(0x83DF94))
            self.assertNotIn(0x83E08A, p.trace)
            self.assertEqual(p.word(BODY + 12), owner)
            self.assertEqual(chain_sample(p)["body"], [2, 3, 0, 837, 837, 837, 837, 837])
            sweep(p)
            self.assertEqual(chain_sample(p)["body"], [2, 2, body_x, body_y, body_y, 837, 837, 837])

    def test_shot_checks_the_previous_body_position_before_following(self):
        for x, y, age in ((1873, 727, 4), (1872, 727, None), (1873, 664, 5), (2063, 727, 4), (2064, 727, None)):
            rows = chain_trace(self.image, player=(x, y), last=5)
            self.assertEqual((rows[3]["body"][3], rows[4]["body"][3]), (696, 695))
            self.assertEqual(next((i for i, row in enumerate(rows) if row["links"]), None), age)

    def test_four_links_extension_hold_and_terminal_marker(self):
        rows = chain_trace(self.image)
        transitions = []
        previous = []
        for i, row in enumerate(rows):
            state = [part[1] for part in row["links"]]
            if state != previous:
                transitions.append((i, state))
                previous = state
        self.assertEqual(transitions, [(4, [6]), (5, [8, 6]), (21, [8, 8, 6]), (37, [8, 8, 8, 6]),
                                       (53, [8] * 4), (83, [10] * 4), (94, [])])
        self.assertEqual(rows[4]["links"], [[1, 6, 1, 15, 0, 0]])
        self.assertEqual(rows[53]["body"], [4, 31, 1968, 646, 646, 647, 648, 649])
        self.assertEqual([row[4:] for row in rows[53]["links"]],
                         [[1944, 643], [1928, 644], [1912, 645], [1896, 646]])
        self.assertEqual([row["body"][:2] for row in rows[83:85]], [[4, 1], [2, 60]])
        self.assertEqual([link[5] for link in rows[56]["links"]], [642, 642, 642, 643])
        self.assertEqual([link[5] for link in rows[57]["links"]], [642] * 4)

    def test_successor_is_requested_before_owner_validation_and_health_is_not_an_input(self):
        for offset, value, phase in ((0x27, 0, 8), (0, 0, 10), (10, 0x25, 10), (1, 0, 10), (11, 1, 10)):
            p = owner_probe(self.image, offset, value)
            self.assertLess(p.trace.index(0x83E0F9), p.trace.index(0x83E13B))
            self.assertEqual((p.byte(FIRST + 1), p.byte(FIRST + 64), p.byte(FIRST + 75)), (phase, 1, 2))
            self.assertEqual((p.word(FIRST + 76), p.byte(FIRST + 64 + 0x3C)), (BODY, 16))
            # The later slot still needs to pass its separate initialization check.
            self.assertEqual(0x83E155 in p.trace, phase == 10)


if __name__ == "__main__":
    unittest.main()
