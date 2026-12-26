"""X3 USA player requests after boarding, a supplied dialogue end and capsule release.

Run the controller mapper through the scene pass with the original foreground.
The event records, camera, acquisition state and depleted output queues are
fixtures. No emulation of interrupts, rendering, audio or earlier mission play.
"""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import C, Probe
from test_x3_bank01_03_hud import foreground
from test_x3_vehicle_controls import boarded, JUMP


PLAYER, BODY, EVENT = 0x09D8, 0x0D18, 0x1818
CUSTOM = (4, 32, 64, 128, 8, 1)


def waiting(image, stage, x, y, left, top):
    """Seed a waiting player, fractional position, scroll bounds and empty actor pools."""
    p = foreground(image, stage)
    for a, v in ((0x1E5D, left), (0x1E60, top), (0x1E66, left), (0x1E68, left),
                 (0x1E6C, top), (0x09D6, 0x8A95), (0x09DD, x), (0x09E0, y),
                 (0x09FA, x), (0x09FC, y), (0x09F8, 0xB404), (0x0A37, 0xFA80)):
        p.put(a, v, 2)
    for a, v in ((0x1F18, 9), (0x09D9, 2), (0x09F6, 64), (0x0A03, 4), (0x09FF, 16),
                 (0x09DC, 0x77), (0x09DF, 0x45)):
        p.put(a, v)
    p.d = PLAYER
    p.run(0x04A63C)
    p.a = 0x50
    p.run(0x04B8F4)
    p.put(PLAYER + 2, 0x041E, 2)
    p.d = 0
    return p


def scene(p, *, mapped=False):
    """Treat previous output lists as consumed. Preserve joypad and actor histories."""
    for a in (0x09D3, 0xA4, *range(0xE8, 0xEE)):
        p.put(a, 0)
    if mapped:
        p.run(0x00D957, limit=20000)
    else:
        p.run(0x009C40, stop=(0x009C54,), limit=20000)
        if p.pc != 0x009C54 or p.trace.index(0x00E49E) >= p.trace.index(0x00D957):
            raise ValueError("Expected the mapper before the scene pass")


def dialogue_end(image, equipment=0):
    """Stage 00 placement 99. Supply event state 02 at the positive dialogue return."""
    e = placements.decode_directory(image, placements.DIRECTORIES["X3"])[0][2][99]
    if (e.address, e.kind, e.selector, e.parameter, e.x, e.y, e.flags) != (
            0x3CD154, 1, 0x19, 0, 7104, 685, 4):
        raise ValueError(e)
    p = waiting(image, 0, 6976, 687, 6912, 512)
    p.put(0x0A46, 0x80)
    p.put(0x1FD1, equipment)
    p.d = EVENT
    for a, v in ((0, 0x0201), (2, 2), (5, e.x), (8, e.y), (10, e.selector),
                 (11, e.parameter), (0x11, 0x39), (0x16, 0x9F), (0x1F, 0x53)):
        p.put(EVENT + a, v, 2 if a < 10 else 1)
    p.a = 0
    p.run(0x04B967)
    p.d = 0
    return p


def departure_run(image, equipment=0):
    """Return visits 0..32 as (action, step, integer+fraction Y in subpixels,
    image, duration, marker, transition byte). Visit 0 posts the request
    after the player. Camera top 512 and initial Y 687 + 69/256 are supplied.
    """
    p = dialogue_end(image, equipment)
    rows = []
    for t in range(33):
        scene(p)
        if t == 0 and (p.trace.index(0x048241) >= p.trace.index(0x08D77D)
                       or 0x04D2D6 not in p.trace or p.byte(0x0A7B) != 0xB4):
            raise ValueError("Expected event 19 to post B4 after the player task")
        if t == 1 and (p.trace.index(0x04823A) >= p.trace.index(0x04A09E)
                       or 0x04A0A9 not in p.trace or p.byte(0x0A7B)):
            raise ValueError("Expected consumption on the next player task")
        if t and (p.byte(0x09EE), p.byte(0x0A85)) != (
                0x18 if equipment & 1 else 0, 0x7F if t < 9 else 0x7D):
            raise ValueError("Unexpected family or sequence")
        if (0x04A0C3 in p.trace) != (t == 9) or (0x04A0ED in p.trace) != (t >= 10):
            raise ValueError("Expected command once, displacement starting one pass later")
        if t >= 9:
            if (p.word(0x09F2), p.word(0x09F4), p.byte(0x0A3C), p.byte(0x0A08)) != (0, 2726, 4, 4):
                raise ValueError("Unexpected departure speed or collision gates")
            if tuple(p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)) != (6912, 6912, 512, 512):
                raise ValueError("Expected requested camera limits at supplied camera position")
            if 0x04B597 in p.trace:
                raise ValueError("Late vertical correction reached while +64 is set")
        rows.append((p.byte(0x09DA), p.byte(0x09DB), 256 * p.word(0x09E0) + p.byte(0x09DF),
                     p.byte(0x09EF) & 127, p.byte(0x09EB), p.byte(0x09E7), p.byte(0x1F36)))
    return rows


def capsule_exit(image):
    """Inject stage 6 phase $0A with one visit left, after reward delivery."""
    p = waiting(image, 6, 1344, 1933, 1280, 1792)
    x, y = (int.from_bytes(asm.read(image, 0x06CCBE + 6 * 4 + i, 2), "little") for i in (0, 2))
    if (x, y) != (1344, 1922):
        raise ValueError("Unexpected capsule position")
    for a, v in ((BODY, 0x0201), (BODY + 2, 0x0A08), (BODY + 5, x), (BODY + 8, y)):
        p.put(a, v, 2)
    for a, v in ((BODY + 10, 0x4D), (BODY + 15, 0x88), (BODY + 16, 0x88),
                 (BODY + 17, 0x3F), (BODY + 18, 2), (BODY + 0x34, 1), (BODY + 0x30, 2),
                 (BODY + 0x27, 1), (0x0A08, 8), (0x1F45, 1), (0x1F63, 1), (0x1F4F, 1),
                 (0x1F18, 0x12)):
        p.put(a, v)
    for i, binding in enumerate(CUSTOM):
        p.put(0x7EFFC0 + i, binding)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3PlayerRequestTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_three_request_writers_discard_a_stale_step_then_wait_while_player_is_locked(self):
        for writer, request in ((0x03A149, 0xAC), (0x04D2D6, 0xB4), (0x04D217, 0xB8)):
            p = Probe(self.image, d=0x0CC8, db=6)
            p.put(0x0A7D, 0xD5)
            p.put(0x0A7E, 0x33)
            if writer == 0x03A149:
                p.run(writer, stop=(0x03A158,))
            else:
                p.run(writer)
            self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D)), (request, 0x55))
            p.d = PLAYER
            for action in (0x0C, 0x58, 0x1E):
                with self.subTest(writer=writer, action=action):
                    p.put(PLAYER + 2, 0x0400 | action, 2)
                    p.run(0x048213, stop=(0x04823C,))
                    allowed = action == 0x1E
                    self.assertEqual((p.word(PLAYER + 2), p.byte(0x0A7B)),
                                     (request & 127, 0) if allowed else (0x0400 | action, request))
                    self.assertEqual((0x04822B in p.trace, 0x04823A in p.trace), (allowed, allowed))
                    self.assertNotIn(0x048238, p.trace)
                    self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, PLAYER))

    def test_mounted_pilot_initializes_and_advances_on_matching_vehicle_visits(self):
        p = boarded(self.image, 1)
        # The setup omitted the player visits. Resume regular order with AC still pending.
        self.assertEqual((p.byte(0x0A7B), p.byte(0x09EE)), (0xAC, 0x6A))
        p.put(0x09D9, 2)
        p.put(0x1F24, 0)
        for t in range(1, 14):
            with self.subTest(t=t):
                for address in (0x0A0E, 0x0A12):
                    p.put(address, JUMP if t == 4 else 0, 2)
                if t in (1, 5):
                    p.put(0x0A84, 4)
                    p.put(0x0A96, 0x43)
                scene(p, mapped=True)
                if t in (1, 5):
                    self.assertLess(p.trace.index(0x03A26E), p.trace.index(0x04A009))
                    self.assertLess(p.trace.index(0x04A017), p.trace.index(0x04A01A))
                else:
                    self.assertNotIn(0x04A017, p.trace)
                self.assertEqual((p.word(0x09DA), p.byte(0x0A7B), p.byte(0x0A84), p.byte(0x0A96)),
                                 (0x012C, 0, 0, 0))
                self.assertEqual((p.byte(0x0A53), p.byte(0x0A85)), (0, 0) if t < 5 else (3, 3))
                self.assertEqual(p.byte(0x09EB), (0xFF - t if t < 5 else
                                                   (3, 2, 1, 4, 3, 2, 1, 48, 47)[t - 5]))
                self.assertEqual(p.byte(0x09EF) & 127, 0 if t < 8 else 16 if t < 12 else 18)
                self.assertEqual(p.byte(0x09E7), 128 if t < 5 else 0 if t < 12 else 129)
                self.assertEqual(p.word(0x0CCA), 0x0102 if t < 4 else 8 if t == 4 else
                                 0x0208 if t < 13 else 0x0408)
                self.assertEqual((p.word(0x09DD), p.word(0x09E0)), (p.word(0x0CCD), p.word(0x0CD0)))
                self.assertEqual(p.word(0x09E0), 1439 if t < 13 else 1433)

    def test_dialogue_departure_steps_and_terminal_byte(self):
        y = 687 * 256 + 69
        for equipment in (0, 1):
            rows = departure_run(self.image, equipment)
            self.assertEqual(rows[0], (0x1E, 4, y, 0, 79, 0, 0))
            self.assertEqual(rows[1:9], [
                (0x34, 2, y, image, duration, 128 if t == 8 else 0, 0)
                for t, (image, duration) in enumerate(zip((62, 63, 64, 65, 66, 61, 61, 61),
                                                         (1, 1, 1, 1, 1, 2, 1, 255)), 1)])
            self.assertEqual(rows[9:32], [
                (0x34, 4, y - 2726 * i, 60, 254, 128, 0) for i in range(23)])
            self.assertEqual(rows[32], (0x18, 0, 442 * 256 + 91, 60, 254, 128, 255))

    def test_departure_after_integration_uses_both_integer_bounds_and_old_bit_five(self):
        # One subpixel upwards crosses the low integer boundary only at fraction zero.
        for dx, dy, fraction, outside in ((-65, 0, 1, True), (-64, 0, 1, False),
                                           (319, 0, 1, False), (320, 0, 1, True),
                                           (0, -64, 0, True), (0, -64, 1, False),
                                           (0, 288, 0, False), (0, 288, 1, True)):
            for mask in (0x82, 0xA2):
                with self.subTest(dx=dx, dy=dy, fraction=fraction, mask=mask):
                    p = Probe(self.image, d=PLAYER, db=6)
                    for a, v in ((0x1E5D, 1024), (0x1E60, 1024), (PLAYER + 2, 0x0434),
                                 (PLAYER + 5, 1024 + dx), (PLAYER + 8, 1024 + dy), (PLAYER + 28, 1)):
                        p.put(a, v, 2)
                    p.put(PLAYER + 7, fraction)
                    p.put(0x1F36, 0x5A)
                    p.put(0x1F5F, mask)
                    p.run(0x04A09E)
                    self.assertEqual(bool(p.p & C), outside)
                    self.assertEqual(p.word(PLAYER + 2), 0x18 if outside else 0x0434)
                    self.assertEqual(p.byte(0x1F5F), 0x82 if outside else mask)
                    self.assertEqual(p.byte(0x1F36), 0xFF if outside and mask == 0x82 else 0x5A)
                    self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, PLAYER, 6))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires X1 and X2 for the departure comparison")
    def test_departure_velocities_share_a_literal_but_camera_and_selector_operands_differ(self):
        x1, x2 = asm.load_game("X1"), asm.load_game("X2")
        common = asm.read(self.image, 0x04A0C7, 29)
        self.assertEqual(asm.read(x1, 0x819205, 9), common[:9])
        self.assertEqual(asm.read(x2, 0x08B5DB, 29), common)
        self.assertEqual([asm.read(image, pc, 1)[0] for image, pc in
                          ((x1, 0x819223), (x2, 0x08B5F9), (self.image, 0x04A0E5))], [0x47, 0x6F, 0x7D])
        self.assertEqual([asm.read(image, pc, 1)[0] for image, pc in
                          ((x1, 0x81920F), (x2, 0x08B5E5), (self.image, 0x04A0D1))], [0x4D, 0x5D, 0x5D])

    def test_capsule_celebration_child_and_walkout_in_scheduler_order(self):
        p = capsule_exit(self.image)
        defaults = tuple(asm.read(self.image, 0x06E0E3, 6))
        for t in range(126):
            scene(p)
            with self.subTest(t=t):
                if t == 0:
                    self.assertLess(p.trace.index(0x048241), p.trace.index(0x13C3CA))
                    self.assertIn(0x04D217, p.trace)
                    self.assertEqual((p.word(0x09DA), p.byte(0x0A7B)), (0x041E, 0xB8))
                if 1 <= t <= 58:
                    self.assertEqual((p.word(0x09DA), p.byte(0x0A85), p.byte(0x09EF) & 127),
                                     (0x0138, 0x84, 0x50))
                    self.assertEqual(p.byte(0x09E7), 1 if t == 9 else 128 if t == 58 else 0)
                    self.assertEqual(p.byte(0x09EB), 9 - t if t <= 8 else 1 if t == 9 else
                                     58 - t if t < 58 else 32)
                self.assertEqual(0x04A11D in p.trace, t == 10)
                self.assertEqual(0x04B127 in p.trace, t == 10)
                self.assertEqual(0x02D636 in p.trace, 11 <= t <= 18)
                self.assertEqual(0x02D928 in p.trace, t == 19)
                if t == 10:
                    self.assertLess(p.trace.index(0x04A11D), p.trace.index(0x04B127))
                    self.assertLess(p.trace.index(0x04B127), p.trace.index(0x02F263))
                    self.assertEqual([(a, v) for a, v in p.writes if (a & 65535) == EVENT + 11],
                                     [(0x061823, 0x22), (0x001823, 0)])
                    self.assertEqual((p.byte(0x7F839B), p.byte(0x7F829B)), (0x30, 0x10))
                    self.assertEqual((p.word(EVENT + 5), p.word(EVENT + 8)), (1344, 1933))
                    self.assertEqual((p.byte(EVENT + 4), p.byte(EVENT + 7)), (0, 0))
                if 10 <= t <= 18:
                    self.assertEqual((p.word(EVENT), p.word(EVENT + 10), p.byte(EVENT + 0x16)),
                                     (0x0101, 0x10, 0xA3))
                    self.assertEqual(p.byte(EVENT + 0x17) & 127, min(3, (t - 10) // 2))
                    self.assertEqual(p.byte(EVENT + 0x0F), 128 if t == 18 else 0)
                    self.assertEqual(p.byte(EVENT + 0x13), 2 - t % 2)
                else:
                    self.assertEqual(p.word(EVENT), 0)
                if t == 59:
                    self.assertIn(0x04A6EA, p.trace)
                    self.assertEqual(p.word(0x09DA), 0)
                self.assertEqual(p.byte(BODY + 3), 0x0C if t < 60 else 0x0E if t < 125 else 0x10)
                self.assertEqual(p.byte(BODY + 0x34), max(0, 60 - t))
                self.assertEqual(tuple(p.byte(0x7EFFC0 + i) for i in range(6)),
                                 defaults if 60 <= t < 125 else CUSTOM)
                if t == 60:
                    self.assertEqual((p.byte(0x0A08), p.word(BODY + 0x3C)), (0, 0x0100))
                    self.assertEqual(tuple(p.byte(0x7FF008 + i) for i in range(6)), CUSTOM)
                if 61 <= t < 125:
                    self.assertIn(0x13C443, p.trace)
                    self.assertEqual(p.byte(BODY + 0x3C), 3 if t < 77 else 6 if t < 109 else 9)
                    self.assertEqual(p.byte(BODY + 0x3D), (77 if t < 77 else 109 if t < 109 else 125) - t)
                self.assertEqual(p.word(0x00A8), 0x100 if 77 <= t < 109 else 0)
                self.assertEqual(p.word(0x00AC), 0x100 if t == 77 else 0)
                self.assertEqual(p.word(0x0A0E), 0x100 if 78 <= t < 110 else 0)
                self.assertEqual(p.word(0x0A12), 0x100 if t == 78 else 0)
                if t in (78, 79, 109, 125):
                    self.assertEqual((p.word(0x09DD), p.byte(0x09DC)), {
                        78: (1344, 119), 79: (1345, 119), 109: (1385, 47), 125: (1385, 47)}[t])
                if t == 125:
                    self.assertLess(p.trace.index(0x13C5F3), p.trace.index(0x13C425))
                    self.assertEqual(tuple(p.byte(a) for a in (0x1F63, 0x1F45, 0x1F4F, 0x1FFF)),
                                     (0, 0, 0, 0x30))

    def test_crystal_failure_does_not_retry_and_restricted_pass_delays_initialization(self):
        seed = capsule_exit(self.image)
        for _ in range(10):
            scene(seed)
        self.assertEqual(seed.byte(0x09E7), 1)
        for case in ("last", "full", "restricted", "negative"):
            with self.subTest(case=case):
                p = deepcopy(seed)
                if case in ("last", "full"):
                    # High-byte-only occupancy fails the allocator's word test.
                    # No artificial actors run in the dispatcher's low-byte scan.
                    for slot in range(EVENT, 0x1CF8 if case == "last" else 0x1D18, 32):
                        p.put(slot + 1, 1)
                if case == "restricted":
                    p.put(0x1F29, 1)
                if case == "negative":
                    p.put(0x09E7, 0x81)
                scene(p)
                if case == "negative":
                    self.assertIn(0x04A6EA, p.trace)
                    self.assertNotIn(0x04A11D, p.trace)
                    self.assertEqual((p.word(0x09DA), p.byte(0x09EB)), (0, 1))
                    continue
                self.assertIn(0x04A11D, p.trace)
                self.assertIn(0x04B131, p.trace)
                self.assertEqual((p.byte(0x09E7), p.byte(0x09EB)), (0, 48))
                if case == "last":
                    self.assertEqual((p.word(0x1CF8), p.word(0x1D02)), (0x101, 0x10))
                    self.assertEqual(p.trace.count(0x02F263), 1)
                elif case == "full":
                    self.assertNotIn(0x04B133, p.trace)
                    self.assertIn(0x04B15F, p.trace)
                    self.assertEqual((p.byte(0x7F839B), p.byte(0x7F829B)), (0, 0))
                    p.put(EVENT + 1, 0)
                    for _ in range(49):
                        scene(p)
                        self.assertNotIn(0x04B127, p.trace)
                        self.assertNotIn(0x04A11D, p.trace)
                        self.assertEqual(p.word(EVENT), 0)
                    self.assertEqual(p.word(0x09DA), 0)
                else:
                    self.assertIn(0x00DB2C, p.trace)
                    self.assertNotIn(0x02F263, p.trace)
                    self.assertEqual((p.word(EVENT), p.word(EVENT + 10)), (1, 0x2210))
                    p.put(0x1F29, 0)
                    scene(p)
                    self.assertIn(0x02F263, p.trace)
                    self.assertNotIn(0x02D636, p.trace)
                    self.assertEqual((p.word(EVENT), p.word(EVENT + 10)), (0x101, 0x10))

    def test_walkout_callbacks_request_a_shield_even_when_no_small_slot_is_free(self):
        # These forks isolate the last script callback. Airborne armor and
        # an eventual retry on a later player pass are not supplied here.
        for stage, pending, allocated in ((5, 0x80, 0x40), (6, 0x20, 0x10)):
            for occupied in (0, 11, 12):
                with self.subTest(stage=stage, occupied=occupied):
                    p = Probe(self.image, d=BODY, db=6)
                    p.put(0x1FAE, stage)
                    for slot in range(occupied):
                        p.put(0x0B48 + 32 * slot + 1, 1)
                    p.run(0x13C420)
                    self.assertLess(p.trace.index(0x0487F6), p.trace.index(0x02D873))
                    self.assertLess(p.trace.index(0x02D873), p.trace.index(0x13C425))
                    self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, BODY, 6))
                    if occupied == 12:
                        self.assertNotIn(0x048826, p.trace)
                        self.assertEqual(p.byte(0x1FFF), pending)
                        p.put(0x0B49, 0)
                        p.run(0x0487F6)
                    slot = 0x0B48 if occupied != 11 else 0x0CA8
                    self.assertEqual((p.word(slot), p.byte(slot + 10), p.byte(0x1FFF)),
                                     (0xFF, 4, pending | allocated))
                    p.run(0x0487F6)
                    self.assertIn(0x04881B, p.trace)
                    self.assertNotIn(0x02D873, p.trace)
                    self.assertEqual((p.byte(0x1FFF), p.word(slot)), (allocated, 0xFF))

    def test_walkout_dispatch_matches_all_nine_receipts_with_default_controls(self):
        # Check the original interpreter against the existing extraction.
        receipt = asm.ROOT / "docs/parity/x3-capsule-overlay-source.json"
        scripts = json.loads(receipt.read_text(encoding="utf-8"))["walkouts"]
        durations = {1: 64, 2: 248, 3: 208, 4: 272, 5: 80, 6: 64, 7: 96, 8: 410, 10: 64}
        self.assertEqual([row["stage"] for row in scripts], list(durations))
        for row in scripts:
            stage = row["stage"]
            with self.subTest(stage=stage):
                p = Probe(self.image, d=BODY, db=6)
                p.put(0x1FAE, stage)
                p.put(BODY + 3, 12)
                p.put(BODY + 0x34, 1)
                for i, mask in enumerate(CUSTOM):
                    p.put(0x7EFFC0 + i, mask)
                for a in (0x1F63, 0x1F45, 0x1F4F):
                    p.put(a, 1)
                p.run(0x13C261)
                self.assertEqual((p.byte(BODY + 3), p.word(BODY + 0x3C)), (14, 0x0100))
                base = 0x06CD09
                start = base + asm.read(self.image, base + stage, 1)[0]
                last = start + 3 * len(row["entries"])
                self.assertEqual(asm.read(self.image, last, 1)[0], 0xFF)
                prior = ticks = 0
                for i, entry in enumerate(row["entries"]):
                    duration, held = entry["duration"], entry["nativeHeld"]
                    address = start + 3 * i
                    self.assertEqual(int(entry["address"], 16) & 0x7FFFFF, address)
                    raw = asm.read(self.image, address, 3)
                    self.assertEqual((raw[0], int.from_bytes(raw[1:], "little")), (duration, held))
                    for left in range(duration, 0, -1):
                        p.run(0x13C261)
                        edge = held & ~prior
                        self.assertEqual((p.word(0xA8), p.word(0xAA), p.word(0xAC)), (held, prior, edge))
                        self.assertEqual((p.byte(BODY + 0x3C), p.byte(BODY + 0x3D)), (3 * (i + 1), left))
                        self.assertEqual(0x13C431 in p.trace, left == duration)
                        # Isolated consumer. Gameplay normally reads this on the following pass.
                        p.d = 0
                        p.run(0x00E49E)
                        self.assertEqual((p.word(0x0A0E), p.word(0x0A10), p.word(0x0A12)), (held, prior, edge))
                        prior = held
                        ticks += 1
                        p.d = BODY
                self.assertEqual(ticks, durations[stage])
                p.run(0x13C261)
                self.assertEqual(p.byte(BODY + 3), 16)
                self.assertNotIn(0x13C443, p.trace)
                callback = {5: 0x13C5E9, 6: 0x13C5F3, 7: 0x13C5DB}.get(stage, 0x13C5DA)
                self.assertLess(p.trace.index(callback), p.trace.index(0x13C425))
                self.assertEqual(p.byte(0x1FFF), {5: 0xC0, 6: 0x30}.get(stage, 0))
                self.assertEqual(tuple(p.byte(0x7EFFC0 + i) for i in range(6)), CUSTOM)
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, BODY, 6))


if __name__ == "__main__":
    unittest.main()
