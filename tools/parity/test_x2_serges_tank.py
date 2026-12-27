"""Optional X2 USA probes for the $61 room and linked actors. Synthetic inputs only."""

from hashlib import sha256
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M, X, Probe
from test_x2_boss_exceptions import BODY, SERGES, FOLLOWER, actor_call, clear_queues, prepare
from test_x2_slidame_defeat import signed


def room(image, camera=2688):
    p = Probe(image, db=6)
    for address, value in [(0x1E5D, camera), (0x1E60, 256), (0x9DD, 2592), (0x9E0, 384)]:
        p.put(address, value, 2)
    p.put(0x1FAD, 10)
    p.put(BODY, 1)
    p.put(BODY + 10, 0x61)
    actor_call(p, BODY, 0x03D114)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SergesTank(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_complete_reservation_order_and_camera_hold(self):
        p = room(self.image, 2687)
        self.assertEqual([(p.word(d + 10), p.word(d + 5), p.word(d + 8)) for d in range(0x1518, 0x15D8, 48)],
                         [(0x17 + 512 * i, 2848 + 32 * i, 384) for i in range(4)])
        for d in range(BODY + 64, FOLLOWER + 64, 64):
            actor_call(p, d)
        self.assertEqual([p.word(d + 10) for d in range(BODY, FOLLOWER + 64, 64)],
                         [0x61] + [0x261] * 4 + [0x461, 0x661, 0x63, 0x263])
        self.assertEqual(p.word(FOLLOWER + 52), SERGES)
        self.assertEqual((SERGES, FOLLOWER), (0xED8, 0xF18))
        self.assertEqual((p.word(BODY + 5), p.byte(BODY + 2)), (3040, 4))
        p.put(0x1E5D, 2688, 2)
        actor_call(p, BODY)
        self.assertEqual((p.word(BODY + 5), p.byte(BODY + 2), p.word(BODY + 53)), (3040, 6, 240))

    def test_approach_gauge_and_first_row_under_fixed_player_y(self):
        p = room(self.image)
        for d in range(BODY + 64, FOLLOWER + 64, 64):
            actor_call(p, d)
        milestones = {
            239: (2920, 128, 0, 0, 2, 343, 0), 240: (2920, 0, 1, 0, 4, 343, 0),
            299: (2920, 0, 1, 0, 4, 343, 0), 300: (2920, 0, 1, 0, 4, 343, 1),
            362: (2920, 0, 1, 0, 4, 343, 32), 364: (2920, 0, 2, 2, 0, 343, 32),
            365: (2920, 0, 2, 2, 6, 343, 32), 366: (2920, 0, 2, 2, 6, 343, 32),
            367: (2920, 0, 2, 2, 6, 345, 32), 381: (2920, 0, 2, 2, 8, 373, 32),
        }
        for t in range(1, 383):
            prepare(p, t)
            p.put(0x09E0, 360, 2)
            actor_call(p, BODY)
            actor_call(p, SERGES)
            actor_call(p, FOLLOWER)
            if t in milestones:
                self.assertEqual((p.word(BODY + 5), p.byte(BODY + 4), p.byte(0x7FCD94), p.byte(SERGES + 1),
                                  p.byte(SERGES + 2), p.word(SERGES + 8), p.byte(SERGES + 39) & 127), milestones[t])
        self.assertEqual((p.byte(0x7FCD95), p.byte(SERGES + 54), p.byte(SERGES + 51)), (2, 120, 59))
        actor_call(p, BODY + 3 * 64)
        self.assertEqual((p.byte(0x7FCD95), p.word(0x1318 + 10)), (255, 0x42B))
        self.assertEqual((p.word(0x1318 + 5), p.word(0x1318 + 8)), (2872, 376))

    def test_support_paths_and_the_strict_release_boundary(self):
        expected = [
            (536, "E0B6FC8F3C033A4BBEA65222FE9DB93098D5A923C54047110AAC6B5982CFC3AD"),
            (552, "BA17C5784B998DF52DE246FF64882C80B148DDFAC03780A7B0B5C12233B73491"),
            (550, "11892EF74C19A10CEDF7B5ACFFE5545A591E2834BE518182DCE46812FE1DB8AD"),
            (541, "3FC6926998D06DB1A6F270D20DFED55AA332C2E685E9983626102107F7BC8857"),
        ]
        for row, (retire, digest) in enumerate(expected):
            p = room(self.image)
            d = 0x1518 + 48 * row
            p.put(d + 7, 80)
            path = sha256()
            for t in range(retire + 1):
                clear_queues(p)
                if t == 128:
                    p.put(0x7FCD94, 2)
                    p.put(0x7FCD9E, 160)
                if t in (524, 525):
                    p.put(0x7FCD90, 2720 + row * 32 + (56 if t == 524 else 55), 2)
                actor_call(p, d, 0x02E0E5)
                if t in (524, 525):
                    self.assertEqual(p.byte(d + 1), 2 if t == 524 else 4)
                if t == retire:
                    self.assertEqual(p.byte(d), 0)
                    break
                self.assertNotEqual(p.byte(d), 0)
                path.update(pack("<iii", p.word(d + 5) * 256 + p.byte(d + 4), p.word(d + 8) * 256 + p.byte(d + 7),
                                 -signed(p.word(d + 28))))
            self.assertEqual(path.hexdigest().upper(), digest)

    def test_receiver_rows(self):
        rows = {
            0x1D: [1, 2, 1, 2, 2, 128, 2, 128, 2, 15, 1, 2, 3, 2, 1, 1, 128, 3, 20, 1,
                   3, 1, 3, 1, 15, 16, 32, 15, 15, 1, 15, 20, 20, 20, 20, 1, 7, 127],
            9: [1, 1, 1, 2, 16, 2, 2, 128, 1, 1, 1, 2, 1, 1, 2, 1, 1, 1, 2, 1,
                5, 1, 2, 1, 1, 1, 1, 1, 1, 2, 3, 2, 2, 1, 5, 1, 7, 127],
            5: [{4: 8, 7: 128, 29: 1}.get(i, 0) for i in range(38)],
            0: [128] * 38,
        }
        for row, expected in rows.items():
            offset = int.from_bytes(read(self.image, 0x06F3A4 + row * 2, 2), "little")
            self.assertEqual(list(read(self.image, 0x06F3A4 + offset, 38)), expected)

    def shot(self, variant):
        p = room(self.image)
        d = 0x1318
        p.put(d, 1)
        p.put(d + 10, 0x2B)
        p.put(d + 11, variant)
        p.put(d + 5, 2872, 2)
        p.put(d + 8, 296, 2)
        return p, d

    def test_three_gun_trajectory_boundaries_without_cx4(self):
        cases = {
            0: {1: (1, 2871, 0, 296, 64, -256, 64),
                34: (1, 2838, 0, 444, 192, -256, -2048),
                35: (1, 2837, 0, 437, 0, -256, -1984)},
            2: {1: (1, 2864, 64, 293, 152, -1984, -616),
                32: (1, 2748, 0, 296, 128, 0, 624),
                62: (1, 2864, 64, 296, 248, 1920, -576),
                63: (0, 2872, 0, 294, 144, 1984, -616)},
            6: {1: (1, 2850, 0, 296, 0, -1536, 0),
                38: (1, 2628, 0, 296, 0, -1536, 0),
                39: (0, 2622, 0, 296, 0, -1536, 0)},
        }
        for variant, rows in cases.items():
            p, d = self.shot(variant)
            for t in range(1, max(rows) + 1):
                prepare(p, t)
                actor_call(p, d, 0x07ED68)
                if t in rows:
                    self.assertEqual((p.byte(d), p.word(d + 5), p.byte(d + 4), p.word(d + 8), p.byte(d + 7),
                                      signed(p.word(d + 26)), -signed(p.word(d + 28))), rows[t], (variant, t))

    def test_splitter_branches_all_advance_even_with_a_full_bank(self):
        for occupied, parity in ((0, 0), (0, 1), (5, 0), (7, 1)):
            p, d = self.shot(8)
            p.put(0x7FCD9D, parity)
            for i in range(1, occupied + 1):
                p.put(d + 64 * i, 1)
            for t in range(1, 45):
                prepare(p, t)
                actor_call(p, d, 0x07ED68)
                if t in (16, 35, 36, 43):
                    self.assertEqual((p.byte(d), p.word(d + 5), p.byte(d + 1)),
                                     (1, 2824, 4 if t < 36 else 6))
            self.assertEqual((p.byte(d), p.byte(0x7FCD9D), p.trace.count(0xDB1C)), (0, parity + 1, 4))
            children = [d + i * 64 for i in range(1, 8) if p.word(d + 10 + i * 64) == 0xA2B]
            expected = list(range(1 - parity, 8, 2))[:7 - occupied]
            self.assertEqual([p.byte(c + 61) for c in children], expected)
            self.assertEqual([(p.word(c + 5), p.word(c + 8)) for c in children], [(2824, 296)] * len(expected))

    def test_small_fragment_selector_palette_and_first_motion(self):
        for selector, pose in ((0x27, 31), (0x2C, 40), (0x2D, 41), (0x2E, 42), (0x30, 43), (0x31, 45)):
            p = room(self.image)
            p.put(BODY + 5, 2816, 2)
            p.put(BODY + 8, 352, 2)
            p.put(BODY + 17, 0x3B if selector == 0x30 else 0x39)
            p.put(0x9D6, 0x1234, 2)
            p.put(0, 2 if selector < 0x30 else 0)
            p.p, p.db, p.d, p.x, p.y = M | X, 6, BODY, 0, selector
            p.run(0x2AD034)
            d = 0x1818
            self.assertEqual((p.word(d + 10), p.byte(d + 17), p.trace.count(0x8CB42)),
                             (0x8037 + selector * 256, 0x39 if selector == 0x31 else 0x3B, 0))
            for tick in range(81 if selector == 0x31 else 3):
                p.p, p.db, p.d, p.x, p.y = M | X, 6, d, 0, 0
                clear_queues(p)
                p.run(0x01F068)
                self.assertEqual(p.trace.count(0x8CB42), 2 if tick == 0 else 0)
                if tick == 0:
                    self.assertEqual((p.byte(d + 22), p.byte(d + 23) & 127), (0x8C, pose))
                    self.assertEqual((signed(p.word(d + 26)), signed(p.word(d + 28)), p.word(d + 30)),
                                     (-384, 1280, 48))
                if tick <= 2:
                    self.assertEqual(p.trace.count(0xD859), tick & 1)
                if tick == 1:
                    self.assertEqual((p.word(d + 5), p.byte(d + 4), p.word(d + 8), p.byte(d + 7)),
                                     (2814, 128, 347, 48))
                if tick in (79, 80):
                    self.assertEqual((bool(p.word(d)), p.word(d + 5), p.byte(d + 4), p.word(d + 8), p.byte(d + 7)),
                                     (tick == 79, 2697, 128, 549, 128))

    def test_hull_integration_carries_its_fraction_but_links_only_read_the_integer(self):
        p = room(self.image, 2687)
        p.put(BODY + 4, 200)
        p.put(BODY + 7, 180)
        p.put(SERGES + 4, 140)
        p.put(SERGES + 7, 130)
        for d in range(BODY + 64, FOLLOWER + 64, 64):
            actor_call(p, d)
        p.put(0x1E5D, 2688, 2)
        for t in range(4):
            prepare(p, t)
            for d in (BODY, SERGES, FOLLOWER):
                actor_call(p, d)
            x = 3040 * 256 + 200 - t * 128
            self.assertEqual((p.word(BODY + 5) * 256 + p.byte(BODY + 4), p.byte(BODY + 7)), (x, 180))
            self.assertEqual((p.word(SERGES + 5), p.byte(SERGES + 4), p.word(SERGES + 8), p.byte(SERGES + 7)),
                             (x // 256 - 8, 140, 343, 130))
            self.assertEqual((p.word(FOLLOWER + 5), p.word(FOLLOWER + 8)), (x // 256 - 8, 343))

    def test_only_top_contact_pins_the_camera_after_the_approach(self):
        from test_x2_slidame_contact import fork, place
        p = room(self.image)
        d = 0x1518
        for t in range(128):
            prepare(p, t)
            p.put(d + 34, p.word(d + 5), 2)
            p.put(d + 36, p.word(d + 8), 2)
            actor_call(p, d, 0x02E0E5)
        self.assertEqual((p.word(d + 5), p.word(d + 8), p.word(0x1E6E)), (2720, 384, 2560))
        p.put(d + 34, 2720, 2)
        p.put(d + 36, 384, 2)
        for x, y, top, px, py in ((2720, 360, False, 2720, 360), (2720, 361, True, 2720, 361),
                                  (2720, 363, True, 2720, 361), (2720, 407, False, 2720, 410),
                                  (2741, 384, False, 2742, 384)):
            q = fork(p)
            place(q, x, y)
            actor_call(q, d, 0x02E0E5)
            self.assertEqual((q.word(0x9DD), q.word(0x9E0)), (px, py))
            self.assertEqual((q.trace.count(0x08CD2E), q.word(0x1E6E), q.word(0x1E70)),
                             (int(top), 2688 if top else 2560, 2688))
