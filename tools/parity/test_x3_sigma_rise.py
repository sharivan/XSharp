"""X3 USA. The $20 event's two $2E requests and the $60 wait handoff.

Run the actor entries, then test a fixed camera and explicit contact.
The CPU receives floor state as input. No map traversal or PPU timing.
"""
from hashlib import sha256
import os
from struct import unpack
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from native_resource_streams import probe as decompress
from test_x3_boss_defeat import player_visit
import test_x3_camera_follow as camera
from test_x3_sigma_pursuit import pursuit, visit


FIRST, SECOND = 0x0D18, 0x0D58
SWEEP_HOOKS = dict.fromkeys((0xDA3B, 0x048000, 0x04B58A, 0xDD27, 0xE0C6, 0xB87B), lambda _: None)


def request(image, free=2):
    p = Probe(image, d=0x1D18, db=6)
    for a, v in ((0x1E5D, 1792), (0x1E60, 2560), (0x1E66, 1792), (0x1E6A, 2560),
                 (0x09DD, 1856), (0x09E0, 2743), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    p.put(0x09FF, 16)
    for d in range(FIRST + free*64, 0x10D8, 64):
        p.put(d + 1, 2)
    p.run(0x39C1A1)
    return p


def actor(p, slot):
    p.d = slot
    p.run(0x07F71E, limit=2000)
    return (p.byte(slot + 1), p.word(slot + 5), p.word(slot + 8), p.word(slot + 52))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class SigmaRise(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_event_replaces_both_bg2_pages_with_the_high_priority_surface(self):
        p = Probe(self.image, d=0x1D18, db=6)
        p.put(0x1D18, 1)
        p.put(0x1D22, 0x20)
        p.run(0x39C0CB, limit=3000)
        self.assertIn((0x062108, 0x5A), p.writes)
        self.assertEqual(p.byte(0x1E99), 12)
        self.assertEqual((p.byte(0xF2), p.byte(0xC1), p.byte(0xC2)), (0x90, 0x13, 0x13))
        self.assertEqual((p.byte(0x1D19), p.byte(0x1D1B), p.byte(FIRST+10)), (2, 248, 0x2E))

        # Inspect the requests with a stable selector, then run the
        # resource worker independently. No NMI or DMA time is inferred.
        def staged(selector, record):
            pointer = 0x060000 | p.word(0x06F3C3 + selector)
            index, length, target = p.byte(pointer), p.word(pointer+1), p.word(pointer+3)
            self.assertEqual((index, length, target, p.byte(pointer+5)), (*record, 0xFF))
            worker, _ = decompress("X3", self.image, index)
            self.assertEqual(worker.x, length)
            return bytes(worker.byte(0x7F0000+j) for j in range(length))

        graphics = staged(4+2*13, (0x7C, 0x4D40, 0x9100))
        pages = staged(p.byte(0xF2), (0x75, 4096, 0xD800))
        cells = unpack("<2048H", pages)
        self.assertEqual(cells[:53*32], (0,) * (52*32) + (0x2000,) * 32)
        self.assertEqual({word >> 10 for word in cells[53*32:]}, {0x0F})
        self.assertEqual({word & 1023 for word in cells[53*32:]}, set(range(0x11E, 0x12B)))
        body = graphics[(0x11E-16)*32:(0x12B-16)*32] + pages
        self.assertEqual(sha256(body).hexdigest().upper(),
                         "0376D382D32522CD5DCEA28E32D09986DE0FF9741C1E35C7BF5C3CF451FD1A26")

    def test_two_separate_word_allocations_and_no_retry_from_running_body(self):
        p = request(self.image, free=0)
        self.assertEqual((p.word(FIRST), p.byte(FIRST + 10)), (0x0200, 0))
        p = request(self.image, free=1)
        self.assertEqual((p.word(FIRST), p.word(FIRST + 10)), (1, 0x002E))
        self.assertEqual(actor(p, FIRST), (2, 1920, 3004, 248))
        self.assertEqual(p.word(SECOND), 0x0200)
        p.put(SECOND, 0, 2)
        self.assertEqual(actor(p, FIRST), (2, 1920, 3003, 247))
        self.assertEqual(p.word(SECOND), 0)
        p = request(self.image)
        self.assertEqual(actor(p, FIRST), (2, 1920, 3004, 248))
        self.assertEqual((p.word(SECOND), p.word(SECOND + 10)), (1, 0x012E))
        self.assertEqual(actor(p, SECOND), (2, 1920, 2800, 0))
        self.assertEqual((p.word(FIRST+32), p.word(SECOND+32)), (0xC459, 0xC459))

    def test_previous_height_is_used_on_the_last_decrement_then_effective_bounds_take_over(self):
        p = request(self.image)
        actor(p, FIRST)
        actor(p, SECOND)
        for i in range(1, 249):
            p.put(0x1E6A, 2560-i, 2)
            p.put(0x1E66, 1792+i, 2)
            self.assertEqual(actor(p, FIRST), (2, 1920+i, 3004-i, 248-i))
        self.assertEqual(actor(p, FIRST), (2, 2168, 2508, 0))
        self.assertEqual(actor(p, SECOND), (2, 2168, 2552, 0))
        p.put(0x09DD, 2303, 2)
        self.assertEqual([actor(p, d)[0] for d in (FIRST, SECOND)], [2, 2])
        p.put(0x09DD, 2304, 2)
        self.assertEqual([actor(p, d)[0] for d in (FIRST, SECOND)], [4, 4])
        for d in (FIRST, SECOND):
            actor(p, d)
            self.assertEqual(p.word(d), 0)

    def test_body_scans_before_submission_and_uses_the_current_player_rectangle(self):
        for receiver, low, high in ((0xB404, -29, 31), (0xB418, -29, 19)):
            for x, y, hit in ((0, low-1, False), (0, low, True), (0, high, True), (0, high+1, False),
                              (-135, 0, False), (-134, 0, True), (134, 0, True), (135, 0, False)):
                with self.subTest(receiver=receiver, x=x, y=y):
                    p = request(self.image)
                    actor(p, FIRST)
                    p.put(FIRST+52, 0, 2)
                    p.put(0x09F8, receiver, 2)
                    p.put(0x09DD, 1920+x, 2)
                    p.put(0x09E0, 2756+y, 2)
                    actor(p, FIRST)
                    self.assertEqual((p.byte(FIRST+14), p.byte(0x09FF)), (0x81, 16))
                    actor(p, FIRST)
                    self.assertEqual(p.byte(0x09FF), 0x8F if hit else 16)

    def test_auxiliary_uses_the_old_position_and_transfers_both_axes_only_to_the_rider(self):
        for x, y, movement in (
            (0, -30, (0, 0, 0)), (0, -29, (5, -2, 4)), (0, -28, (5, -3, 4)),
            (0, -23, (5, -4, 4)), (0, -22, (-6, 0, 1)), (-133, 0, (-1, 0, 1)),
            (133, 0, (1, 0, 2)), (134, 0, (0, 0, 2)), (135, 0, (0, 0, 0)),
            (0, 24, (-6, 0, 1)), (0, 25, (0, 3, 8)), (0, 31, (0, 1, 8)), (0, 32, (0, 0, 0))
        ):
            with self.subTest(x=x, y=y):
                p = request(self.image)
                actor(p, FIRST)
                actor(p, SECOND)
                p.put(0x09DD, 1920+x, 2)
                p.put(0x09E0, 2800+y, 2)
                p.put(SECOND+34, 1920, 2)
                p.put(SECOND+36, 2800, 2)
                p.put(0x1E66, 1797, 2)
                p.put(0x1E6A, 2558, 2)
                self.assertEqual(actor(p, SECOND), (2, 1925, 2798, 0))
                self.assertEqual((p.word(0x09DD)-1920-x, p.word(0x09E0)-2800-y, p.byte(0x0A04)), movement)
                self.assertEqual((p.byte(SECOND+14), p.byte(0x09FF)), (0, 16))

    def test_a_reused_lower_slot_gets_its_first_rectangle_on_the_following_sweep(self):
        p = Probe(self.image, d=0, db=6)
        p.put(0x1D18, 1)
        p.put(0x1D22, 0x20)
        p.put(0x1E6A, 2560, 2)
        p.put(0x1E6C, 2560, 2)
        p.put(0x1E60, 2560, 2)
        p.put(FIRST, 0x0100, 2)
        p.run(0xD957, hooks=SWEEP_HOOKS, limit=5000)
        self.assertEqual(p.word(SECOND), 1)
        p.put(FIRST, 0, 2)
        for visits, header, pointer in ((1, 1, 0), (2, 0x0201, 0xC459)):
            p.run(0xD957, hooks=SWEEP_HOOKS, limit=5000)
            self.assertEqual(p.trace.count(0x07F71E), visits)
            self.assertEqual((p.word(FIRST), p.word(FIRST+8), p.word(FIRST+32)), (header, 2800, pointer))

    def test_standard_sweep_visits_the_bands_then_the_camera_then_the_event(self):
        # Keep the normal record scans, bounds and camera dispatch.
        # Omit player motion, unrelated jobs and map transfers. Move X
        # clear after the measured hit so the climb can finish.
        p = Probe(self.image, d=0, db=6)
        for address, value in (
            (0x09DD, 1856), (0x09E0, 2735), (0x09F8, 0xB404), (0x09FF, 16),
            (0x1D18, 1), (0x1D22, 0x20), (0x1E5D, 1792), (0x1E60, 2560),
            (0x1E66, 1792), (0x1E68, 1792), (0x1E6A, 2560), (0x1E6C, 2560)
        ):
            p.put(address, value, 2)
        for i in range(1274):
            if i >= 275:
                p.put(0x09E0, p.word(0x1E6A)+128, 2)
            p.run(0xD957, hooks=SWEEP_HOOKS, limit=5000)
            if i == 1:
                self.assertEqual(p.trace.count(0x07F71E), 2)
                self.assertLess(p.trace.index(0x07F71E), p.trace.index(0xDFC6))
                self.assertLess(p.trace.index(0xDFC6), p.trace.index(0x39C0CB))
            camera = 2560 - min(1024, max(0, i-249))
            limit = 2560 - min(1024, max(0, i-248))
            self.assertEqual((p.word(0x1E60), p.word(0x1E6A), p.word(0x1E78)), (camera, limit, limit), i)
            self.assertEqual((p.word(0x1EA0), p.byte(0x09FF)), (min(247, i), 16 if i < 241 else 0x8F), i)
            if i > 0:
                self.assertEqual((p.word(FIRST+8), p.word(SECOND+8)),
                                 (camera + 196 + max(0, 249-i), camera + 240), i)
        self.assertEqual((p.byte(0x1D1A), p.word(0x1E6C), p.word(0x1E7E)), (4, 1536, 1536))

    def test_corridor_scroll_is_latched_before_the_exit_check_and_retired_one_scan_later(self):
        event = 0x1D18
        hooks = SWEEP_HOOKS.copy()
        del hooks[0xE0C6]  # Keep the secondary scroll writes.
        for x in (2297, 2303, 2304, 2305):
            with self.subTest(x=x):
                p = camera.fixture(self.image, camera=(2175, 1536), limits=(1792, 2560, 1536, 1536))
                p.d = 0
                camera.put(p, camera.PLAYER, (x, 1695))
                camera.put(p, camera.HISTORY, (2303, 1695))
                for address, value in (
                    (0x09F8, 0xB404), (0x09FF, 16), (0x1FAE, 13), (0x1E99, 12),
                    (event, 0x0201), (event + 2, 4), (event + 10, 0x20),
                    (0x1E9D, 2175), (0x1EA0, 247)
                ):
                    p.put(address, value, 2)

                p.run(0xD957, hooks=hooks, limit=10000)
                self.assertLess(p.trace.index(0xDFC6), p.trace.index(0xE0C6))
                self.assertLess(p.trace.index(0xE0C6), p.trace.index(0x39C176))
                self.assertEqual(camera.words(p, (0xB9, 0xBB)), (2175, 247))
                self.assertEqual(camera.words(p, (0x1E7A, 0x1E5D, 0x1E9D, 0x1EA0)),
                                 (2175, x - 128, x - 128, 247))
                self.assertEqual(0x39C18A in p.trace, x >= 2304)
                self.assertEqual(p.word(event), 0x0401 if x >= 2304 else 0x0201)

                self.assertNotIn((0x062108, 0x59), p.writes)

                p.d = 0
                p.run(0xD957, hooks=hooks, limit=10000)
                self.assertIn(0x39C0CB, p.trace)
                self.assertEqual(camera.words(p, (0xB9, 0xBB)), (x - 128, 247))
                self.assertEqual((0x062108, 0x59) in p.writes, x >= 2304)
                self.assertEqual(p.word(event), 0 if x >= 2304 else 0x0201)
                self.assertEqual(camera.words(p, (0x1E9D, 0x1EA0)), (x - 128, 247))

    def test_wait_persists_until_a_separate_surface_hit_then_recoil_consumes_it(self):
        for grounded in (True, False):
            p = pursuit(self.image)
            for a, v in ((0x09D8, 0x0201), (0x09D6, 0x8A95), (0x0A37, 0xFA80), (0x09F2, 0x0100)):
                p.put(a, v, 2)
            for a, v in ((0x09F6, 64), (0xD2, 4), (0x1FB2, 1)):
                p.put(a, v)
            self.assertEqual(visit(p, 16, (1920, 1992))[-1], 1)
            for _ in range(4):
                self.assertEqual(player_visit(p, grounded=grounded), 0x041E if grounded else 0x021E)
            self.assertEqual((p.byte(0x09FF), p.byte(0x0A46), p.word(0x09F4)),
                             (16, 128, 0 if grounded else 0xFF40))
            # The running surface is already visible (+0E). Put X on
            # it in both cases and execute the real $04:CB31 scan.
            for k, v in ((0, 0x0201), (10, 0x002E), (14, 1), (17, 0x30), (32, 0xC459), (38, 0x0101)):
                p.put(SECOND + k, v, 2)
            p.put(0x1E66, 1792, 2)
            p.put(0x1E6A, 1992-196, 2)
            actor(p, SECOND)
            self.assertIn(0x04CD6A, p.trace)
            self.assertEqual((p.byte(0x09FF), p.byte(0x0A46), p.byte(0x0A7B)), (0x8F, 128, 0x8E))
            self.assertEqual(player_visit(p, grounded=grounded), 0x020E)
            self.assertEqual((p.byte(0x0A46), p.word(0x09F4)), (0, 0x0200))


if __name__ == "__main__":
    unittest.main()
