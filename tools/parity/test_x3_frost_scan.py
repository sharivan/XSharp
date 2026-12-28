"""X3 charged Frost Shield admission, held scan, release and capacity controls.

The timed case uses the actual stage 01 terrain and weapon pass with supplied
charge release. The scan controls seed hostile slots directly, so a normal
enemy attack or its rendering is outside their scope.
"""
from collections import defaultdict
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x3_bank01_pickups import foreground

D, ARM, SHOT = 0x09D8, 0x10D8, 0x1318
SLOTS = range(ARM, SHOT, 64)
SHOTS = range(SHOT, 0x1518, 64)


def frost_player(image, stage, x, y, left, top):
    p = foreground(image, stage, stage)
    p.d = D
    for address, word in ((D, 0x0201), (D + 5, x), (D + 8, y), (0x09FA, x), (0x09FC, y),
                          (0x09D6, 0x8A95), (0x09F8, 0xB404), (0x0A37, 0xFA80),
                          (0x1E5D, left), (0x1E60, top), (0x1FC7, 0x5C00)):
        p.put(address, word, 2)
    for address, value in ((0x1FD1, 4), (0x1F18, 2), (0x09F6, 64), (0x09FF, 16),
                           (0x0A03, 4), (D + 0x67, 1), (D + 0x33, 14)):
        p.put(address, value)
    p.run(0x04823F)
    return p


def charged(image):
    """Use the same flat footing as the Triad test. Supply the charged release."""
    p = frost_player(image, 1, 2495, 1439, 2304, 1280)
    p.put(D + 0x59, 4)
    return p


def tick(p, t, *, walker_only=False):
    p.d = 0
    for address in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
        p.put(address, 0)
    p.put(0x09CB, t)
    p.put(0x09CC, t)
    if walker_only:
        p.run(0x00DB9F, limit=11000)
    else:
        p.run(0x00D98B, stop=(0x00DA08,), limit=14000)


def arm_ready(image):
    p = charged(image)
    for t in range(45):
        tick(p, t)
    if p.word(ARM + 1) != 0x0402 or p.word(ARM + 58) != 359:
        raise AssertionError("Expected the first ordinary dry scan")
    return p


def _point(p, addr):
    return p.word(addr + 5), p.word(addr + 8)


def _slot(p, s, x, y, box, *, flags=1, response=3, actor=3):
    for a, v in ((0, flags), (5, x), (8, y), (10, actor), (14, 1), (32, box)):
        p.put(s + a, v, 2)
    p.put(s + 40, response)


def _fixture(image, *, game="X3", main=False):
    # Two synthetic 6x6 rectangles. X1 indexes a different actor and shot pool.
    actor, shot, db = (0x0E68, 0x1428, 0x86) if game == "X1" else (0x0D18, 0x1318, 6)
    p = Probe(image, db=db, d=actor, p=C | N | V)
    p.put(0x0202, 0x0303, 2)
    _slot(p, actor, 300, 400, 0x0200)
    p.put(actor + 39, 0x87)
    first = actor + 64 if main else shot
    for s in (first, first + 64):
        _slot(p, s, 300, 400, 0x0200)
    return p, first


def rotor_scenario(ready, delta=34, *, clear_descriptor=False):
    """Insert only a body. Observe its rotor and volley through the real walkers.

    delta is the initial body Y minus the shield's integer Y. In the control
    the released slot's hitbox pointer is cleared after visit 53, immediately
    before allocation. The body and projectile records otherwise run unmodified.
    """
    p = deepcopy(ready)
    body = 0x0D18
    x, y = _point(p, ARM)
    for off, value in ((0, 1), (5, x), (8, y + delta), (10, 6)):
        p.put(body + off, value, 2)
    for t in range(45, 56):
        if clear_descriptor and t == 54:
            if p.word(SHOT) or p.word(SHOT + 32) != 0xD14D:
                raise AssertionError("Unexpected slot before the descriptor control")
            p.put(SHOT + 32, 0, 2)
        tick(p, t)
        yield t, p


def rotor_contact(image):
    """Controller comparison at the first or second scan after installation.

    The center of $D14D is twelve pixels above the rotor. Its rectangle
    remains in WRAM after a clear. Keep the observed response separate
    from the damage byte.
    """
    ready = arm_ready(image)
    for delta in (33, 34, 35):
        for t, p in rotor_scenario(ready, delta):
            if t == 46:
                x, y = _point(p, ARM)
                sx, sy = _point(p, SHOT)
                yield [delta, sx - x, sy - y, p.byte(SHOT + 38), p.byte(SHOT + 40),
                       int(p.byte(SHOT) == 0)]
                break


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class SlotScans(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_previous_visibility_and_inhibition_gate_both_scans(self):
        for entry in (0x04CBC4, 0x04CC0E):
            for visible, disabled, hp in ((0, 0, 0x87), (1, 1, 0x87), (1, 0, 0x80)):
                p, first = _fixture(self.image, main=entry == 0x04CBC4)
                p.put(p.d + 14, visible)
                p.put(p.d + 48, disabled)
                p.put(p.d + 39, hp)
                p.run(entry)
                self.assertEqual((p.m, p.ix), (8, 8))
                if entry == 0x04CBC4:
                    self.assertEqual((p.byte(p.d + 39), p.byte(first), p.p & Z), (hp & 127, 1, Z))
                    self.assertNotIn(0x04CC5C, p.trace)
                else:
                    self.assertEqual(p.byte(p.d + 39), hp)
                    self.assertEqual(p.byte(first), int(not visible or disabled))
                    self.assertEqual(p.a & 255, int(visible and not disabled))

    def test_main_actor_scan_self_rejection_first_and_last_match(self):
        p, first = _fixture(self.image, main=True)
        p.put(first + 48, 1)
        p.put(first + 64 + 5, 310, 2)
        _slot(p, 0x1098, 306, 400, 0x0200, flags=0x41, actor=0xA5)
        p.run(0x04CBC4)
        self.assertEqual(p.trace.count(0x04CC5C), 2)
        self.assertEqual((p.word(0), p.x, p.a & 255, p.p & (Z | N | C)), (0x1098, 0x98, 0xA5, C | N))
        self.assertEqual(p.byte(p.d + 39), 7)
        p.put(0x1098 + 5, 307, 2)
        p.run(0x04CBC4)
        self.assertEqual((p.x, p.p & Z), (0xD8, Z))
        self.assertEqual(p.trace.count(0x04CBE1), 15)
        p.put(first + 48, 0)
        p.put(first + 10, 0)
        p.run(0x04CBC4)
        # ID zero can report Z just like a miss. Only a hit stores X in scratch.
        self.assertEqual((p.word(0), p.p & Z, p.pc), (first, Z, 0x04CBFE))
        self.assertNotIn((0x04CBC4).to_bytes(3, "little"), self.image)
        self.assertNotIn((0x84CBC4).to_bytes(3, "little"), self.image)
        self.assertNotIn(b"\xC4\xCB", asm.read(self.image, 0x048000, 0x8000))

    def test_destructive_response_clears_four_words_and_returns_one(self):
        for response in (1, 3, 12, 14, 255):
            p, first = _fixture(self.image)
            p.put(first + 40, response)
            for i in (1, 2, 3, 14, 15, 44, 45):
                p.put(first + i, 0xA5)
            p.put(first + 48, 1)  # projectile-local receiver lock does not gate the shield
            p.run(0x04CC0E)
            self.assertEqual((p.pc, p.a & 255, p.x, p.p & (N | Z | C)),
                             (0x04CC45, 1, first & 255, C if response > 13 else 0))
            self.assertEqual([(a & 65535, v) for a, v in p.writes if first <= a & 65535 < first + 128],
                             [(first + i, 0) for i in (0, 1, 2, 3, 14, 15, 44, 45)])
            self.assertEqual((p.word(first + 32), p.byte(first + 40), p.byte(first + 48)), (0x200, response, 1))

    def test_skipped_slots_zero_stop_and_last_slot_beyond_seven_misses(self):
        p, first = _fixture(self.image)
        p.put(first + 40, 0)
        p.run(0x04CC0E)
        self.assertEqual((p.pc, p.a & 255, p.p & (C | N | Z)), (0x04CC48, 0, C | N | Z))
        self.assertEqual((p.byte(first), p.byte(first + 64)), (1, 1))
        p.put(first, 0x41)
        p.put(first + 64 + 40, 13)
        _slot(p, SHOTS[2], 307, 400, 0x200)
        _slot(p, SHOTS[3], 300, 400, 0)
        _slot(p, SHOTS[-1], 300, 400, 0x200, flags=0x80)
        p.run(0x04CC0E)
        self.assertEqual((p.trace.count(0x04CC5C), p.byte(SHOTS[-1]), p.x), (4, 0, 0xD8))
        self.assertEqual((p.byte(first), p.byte(first + 64)), (0x41, 1))
        p.run(0x04CC0E)
        self.assertEqual((p.pc, p.p & (N | Z), p.a & 255, p.x), (0x04CC5B, Z, 0, 0x18))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires X1 and X2 USA")
    def test_x3_adds_two_projectile_exclusions_to_the_prior_scans(self):
        for game, body, shot in (("X1", 0x849B7E, 0x849BC8), ("X2", 0x08D7D5, 0x08D81F),
                                 ("X3", 0x04CBC4, 0x04CC0E)):
            image = asm.load_game(game)
            p, first = _fixture(image, game=game, main=True)
            p.run(body)
            self.assertEqual((p.word(0), p.a & 255, p.byte(p.d + 39)), (first, 3, 7))
            for flag, response in ((0x41, 3), (1, 13), (1, 0)):
                p, first = _fixture(image, game=game)
                p.put(first, flag)
                p.put(first + 40, response)
                p.run(shot)
                if response == 0:
                    self.assertEqual((p.byte(first), p.byte(first + 64), p.p & (N | Z)), (1, 1, N | Z))
                else:
                    self.assertEqual((p.byte(first), p.byte(first + 64)), (flag, 0) if game == "X3" else (0, 1))

    def test_recorded_projectile_centers_match_all_nine_independent_scans(self):
        # The CSV contains center offsets, not the raw shot positions or
        # flip bytes. Use unflipped descriptors and invert their offsets.
        boxes = {(12, 4): 0xD14D, (12, 6): 0xD17D, (12, 12): 0xD173, (8, 8): 0xD1F9}
        scans = defaultdict(list)
        with (asm.ROOT / "docs/parity/x23-movies/shield-scan.csv").open(newline="", encoding="utf-8") as f:
            for record in csv.reader(f):
                if record[0] != "frame":
                    scans[int(record[0])].append(tuple(map(int, record[1:])))
        self.assertEqual((len(scans), sum(map(len, scans.values()))), (9, 29))
        cleared = []
        for frame, rows in scans.items():
            p = Probe(self.image, db=6, d=ARM)
            _slot(p, ARM, 500, 300, 0xBACA, actor=0x16)
            p.put(ARM + 17, rows[0][0] << 6)
            for right, index, actor, value, excluded, dx, dy, w, h, removed in rows:
                desc = boxes[w, h]
                x, y, width, height = asm.read(self.image, 0x060000 | desc, 4)
                self.assertEqual((width, height, right), (w, h, rows[0][0]))
                sx = 500 + dx - ((x ^ 128) - 128)
                sy = 300 + dy - ((y ^ 128) - 128)
                _slot(p, SHOTS[index], sx, sy, desc, flags=1 | excluded << 6, response=value, actor=actor)
            p.run(0x04CC0E)
            for row in rows:
                index = row[1]
                self.assertEqual(int(p.byte(SHOTS[index]) == 0), row[-1], (frame, index))
                if row[-1]:
                    cleared.append((frame, index))
        self.assertEqual(cleared, [(2972, 0), (2973, 5), (3137, 4)])


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class ChargedScans(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.ready = arm_ready(cls.image)

    def test_turn_consumes_the_previous_arm_edge_before_refresh(self):
        p = deepcopy(self.ready)
        p.put(0x09E9, 64)
        for s in SHOTS[:2]:
            _slot(p, s, 2460, 1460, 0xD1F9)  # dx=-21, dy=+25, left-facing corner
        tick(p, 45, walker_only=True)
        self.assertLess(p.trace.index(0x04CC35), p.trace.index(0x018C24))
        self.assertEqual((_point(p, ARM), p.byte(SHOT), p.byte(SHOT + 64)), ((2509, 1435), 0, 1))
        tick(p, 46, walker_only=True)
        self.assertEqual((p.trace.count(0x04CC35), p.byte(SHOT + 64)), (0, 1))

    def test_missing_socket_scan_and_expiry_priority(self):
        for timer in (0, 1, 2, 257):
            p = deepcopy(self.ready)
            p.put(ARM + 58, timer, 2)
            p.put(0x09EF, 23)  # no gun socket
            _slot(p, SHOT, 2481, 1435, 0xD1F9)
            tick(p, 45, walker_only=True)
            self.assertEqual((p.word(ARM + 1), p.byte(0x0A82)), (10, 4))
            self.assertEqual(p.trace.count(0x018C24), int(timer != 1))
            self.assertEqual(p.trace.count(0x04CC0E), int(timer != 1))
            self.assertEqual(p.byte(SHOT), int(timer == 1))
            self.assertEqual(p.byte(0x0A28), 0 if timer == 1 else 17)
            self.assertEqual(p.word(ARM + 58), 180 if timer == 1 else (timer - 1) & 65535)
            self.assertEqual(p.word(ARM + 74), 0x8021 if timer == 1 else 0)
        p = charged(self.image)
        tick(p, 0)
        p.put(0x09EF, 23)
        tick(p, 1, walker_only=True)
        self.assertEqual((p.word(ARM + 1), p.byte(0x0A82)), (10, 0))
        self.assertNotIn(0x01BD9E, p.trace)

    def test_capacity_child_order_and_shared_fragment_gate(self):
        for before, full, free in ((False, False, 4), (True, False, 4), (False, True, 0),
                                   (False, True, 2), (False, False, 0)):
            p = deepcopy(self.ready)
            parent, child = (ARM + 64, ARM) if before else (ARM, ARM + 64)
            if before:
                # Seed the same armed record in the second slot, leaving slot zero available.
                for i in range(64):
                    p.put(parent + i, p.byte(ARM + i))
                    p.put(ARM + i, 0)
            p.put(parent + 58, 1, 2)
            if full:
                # The allocator tests the entire first word. The walker tests only byte zero.
                for s in SLOTS[1:]:
                    p.put(s + 1, 2)
            for s in range(0x1818 + free * 32, 0x1D18, 32):
                p.put(s, 1)
            tick(p, 45, walker_only=True)
            self.assertEqual((p.trace.count(0x02D9A8), p.byte(0x0A82)), (4, free))
            self.assertLess(p.trace.index(0x01BD9E), p.trace.index(0x01BD43))
            self.assertEqual((p.byte(parent + 48), p.word(parent + 1)), (180, 10))
            if full:
                self.assertEqual((p.word(child + 10), p.byte(0x1F35)), (0, 1))
                self.assertEqual(p.trace.count(0x02D8C9), 9)
                self.assertNotIn(0x01BB25, p.trace)
                p.put(child + 1, 0)
            else:
                self.assertEqual((p.word(child + 10), _point(p, child)), (0x8021, _point(p, parent)))
                self.assertEqual(p.word(child + 1), 0 if before else 0x0C02)
                self.assertEqual(p.byte(0x1F35), 1 if before else 2)
            tick(p, 46, walker_only=True)
            self.assertNotIn(0x01BD43, p.trace)
            self.assertEqual(p.byte(parent + 2), int(free == 0))
            if full:
                self.assertEqual(p.byte(child), 0)
            else:
                self.assertEqual((p.word(child + 1), p.byte(child + 58)), (0x0C02, 180 if before else 179))
                self.assertEqual(p.byte(0x1F35), 2)

    def test_detached_timeout_and_receiver_contact_reach_distinct_inhibitors(self):
        child = ARM + 64
        for contact in (False, True):
            p = deepcopy(self.ready)
            p.put(ARM + 58, 1, 2)
            tick(p, 45, walker_only=True)
            if contact:
                p.put(child + 1, 6)
            else:
                p.put(child + 28, 0xF700, 2)
                p.put(child + 58, 1)
            tick(p, 46, walker_only=True)
            self.assertEqual((p.word(child + 1), p.byte(0x0A82)), (10, 8))
            self.assertEqual(p.byte(child + 48), 1 if contact else 10)
            self.assertEqual(p.byte(child + 58), 180 if contact else 0)
            self.assertEqual(p.word(child + 28), 768 if contact else 0xF800)
            self.assertNotIn(0x02D6F8, p.trace)

    def test_admitted_rotor_center_and_stale_descriptor_on_slot_reuse(self):
        # The body moves in the same pass. A center difference of 21 is
        # contact. Starting one pixel farther delays removal one visit.
        for delta, removed in ((33, 46), (34, 46), (35, 47)):
            for clear in (False, True):
                for t, p in rotor_scenario(self.ready, delta, clear_descriptor=clear):
                    if t == 45:
                        self.assertEqual((p.word(SHOT + 10), p.word(SHOT + 32)), (3, 0))
                        self.assertEqual((p.word(0x0D54), p.word(SHOT + 62)), (SHOT, 0x0D18))
                        self.assertNotIn(0x04EB26, p.trace)
                    if t == 46:
                        order = [p.trace.index(at) for at in
                                 (0x00DC59, 0x04EB3A, 0x07995D, 0x079BE3, 0x00DB9F, 0x04CC0E)]
                        self.assertEqual(order, sorted(order))
                        self.assertEqual((p.byte(SHOT + 38), p.byte(SHOT + 40)), (0, 3))
                        self.assertEqual(_point(p, SHOT), (2481, 1434 + delta))
                    if t <= 53:
                        self.assertEqual(p.byte(SHOT), int(t < removed))
                        self.assertEqual(p.trace.count(0x04CC35), int(t == removed))
                    if t == removed + 1:
                        self.assertIn(0x079BE3, p.trace)
                        self.assertEqual(_point(p, SHOT), _point(p, 0x0D18))
                        self.assertEqual(p.word(SHOT + 32), 0xD14D)
                    if t == 54:
                        self.assertEqual(p.trace.count(0x02D8DE), 2)
                        self.assertNotIn(0x04EC1E, p.trace)
                        self.assertEqual((p.word(SHOT + 10), p.word(SHOT + 74)), (4, 0x104))
                        self.assertEqual((p.word(SHOT + 32), p.word(SHOT + 96)), (0 if clear else 0xD14D, 0))
                        self.assertEqual((p.byte(SHOT), p.byte(SHOT + 64)), (int(clear), 1))
                    if t == 55:
                        self.assertEqual(p.trace.count(0x04EC1E), 2 if clear else 1)
                        self.assertEqual(p.word(SHOT + 96), 0xD17D)

    def test_body_contact_reenters_the_dry_scan_after_the_body_retires(self):
        for t, p in rotor_scenario(self.ready, 12):
            if t == 47:
                self.assertEqual(p.word(ARM + 1), 0x0406)
            if t >= 49:
                self.assertEqual(p.byte(0x0D18), 0)
                self.assertEqual((p.word(ARM + 1), p.word(ARM + 58)), (0x0406, 403 - t))
                self.assertEqual((p.trace.count(0x01BCFE), p.trace.count(0x04CC0E)), (1, 1))

    def test_ordinary_dry_pass_from_charge_release_through_both_retirements(self):
        # Hold the camera fixed by omitting $00:DA08..15. Supply both
        # clock bytes and run the small-effect walkers after each pass.
        p = charged(self.image)
        child = ARM + 64
        changes = []
        trails = []
        for t in range(512):
            tick(p, t)
            if t == 0:
                self.assertEqual(p.trace.count(0x01BAC8), 2)
                self.assertEqual((p.word(ARM + 10), p.word(0x1FC7) & 0x3FFF), (0x16, 0x1900))
                self.assertEqual((p.word(ARM + 1), _point(p, ARM)), (2, (2481, 1435)))
            if t < 403:
                self.assertEqual(p.word(ARM + 1), 2 if t < 10 else 0x0202 if t < 43 else 0x0402)
                self.assertEqual(p.word(ARM + 58), min(360, 403 - t))
                self.assertEqual(p.word(ARM + 32), 0 if t < 10 else 0xBACA)
                self.assertEqual(p.trace.count(0x04CC0E), int(t >= 44))
                self.assertEqual(p.trace.count(0x00DB9F), 2 if t == 0 else 1)
            if t == 403:
                self.assertNotIn(0x04CC0E, p.trace)
                self.assertEqual((p.word(child + 10), p.word(child + 1), p.byte(child + 58)), (0x8021, 0x0C02, 180))
                self.assertLess(p.trace.index(0x01BD43), p.trace.index(0x01BB25))
                self.assertEqual((p.byte(0x0A82), p.byte(0x0A28)), (4, 0))
            if 403 <= t <= 479:
                self.assertEqual(p.word(ARM + 1), 10 if t <= 477 else 0x010A if t == 478 else 0)
            if 403 <= t <= 508:
                self.assertEqual(p.byte(child + 58), 583 - t)
                self.assertEqual(p.word(child + 32), 0xBAD8)
                if 0x01BD65 in p.trace:
                    trails.append(t)
            if t in (508, 509, 510, 511):
                self.assertEqual(p.word(child + 1), (0x0C02, 10, 0x010A, 0)[t - 508])
                self.assertEqual(p.word(child + 5), 2272 if t == 508 else 2269)
            expected = int(t < 479) + int(403 <= t < 511)
            self.assertEqual([p.byte(a) for a in (0x0A0D, 0x0A55, 0x1F35)], [expected] * 3)
            count = p.byte(0x0A82)
            p.run(0x00DA16, stop=(0x00DA30,), limit=11000)
            if p.byte(0x0A82) != count:
                changes.append((t, p.byte(0x0A82)))
        self.assertEqual(changes, [(454, 3), (461, 2), (472, 1), (477, 0)])
        self.assertEqual(trails, list(range(456, 505, 8)))


if __name__ == "__main__":
    unittest.main()
