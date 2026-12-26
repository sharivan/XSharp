"""X2 USA Serges opening, command order and projectile lifetimes in the stage 01 room."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_cx4_bridge import SynchronousMath, cpu
from native_cx4_polar import component, sine
from native_cx4_segments import data_rom, signed
import native_placements as placements
from native_probe import Probe
from test_x2_bank01_pickups import foreground
from test_x2_water import launch


ROAM = 0x0D18
BODY = ROAM + 0x40
PLATFORM = BODY + 0x40
SHIELD = PLATFORM + 0x40
SHOT = 0x1318
SLOTS = range(SHOT, 0x1518, 0x40)


class Sine:
    """Provide just the mathematical input of command $10 without a firmware dependency."""

    def __getitem__(self, i):
        if not 0x200 <= i < 0x280:
            raise ValueError(f"Unexpected sine index {i:03X}")
        return sine(i - 0x200)


def markers(p):
    # Three recognizable input blocks stand in for unknown page 07 output.
    for i in range(0x600):
        p.put(0x6000 + i, 1 + i // 0x200)


def prepare(image):
    """Choose a previously seen roaming Hunter. Explicit boundary after resource load."""
    p = foreground(image, 1)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0xC3, 0x81)
    event = placements.decode_directory(image, placements.DIRECTORIES["X2"])[1][2][116]
    if (event.address, event.kind, event.selector, event.parameter, event.x, event.y) != (
            0x29D989, 3, 0x36, 0, 3968, 560):
        raise AssertionError("Wrong stage 01 selector")
    p.d = ROAM
    launch(p, ROAM, event)
    p.put(0x1FD7, 0x21)
    p.put(0x09D6, 0x634B, 2)
    p.put(0x1E5D, 3840, 2)
    p.put(0x1E60, 512, 2)
    p.put(0x09DD, 4004, 2)
    p.put(0x09E0, 688, 2)
    p.run(0x04B793, stop={0xAD18})
    if (p.pc, p.byte(0x1F18), p.byte(ROAM + 2)) != (0xAD18, 0x11, 2):
        raise AssertionError("Wrong Hunter request")
    # Leave $0040 clear for the post-load dispatch. No attempt to emulate loading time.
    p.run(0xD211)
    if (p.word(ROAM + 0x38), p.byte(ROAM + 1), p.word(BODY + 10)) != (BODY, 8, 0x56):
        raise AssertionError("Wrong Hunter allocation")
    p.d = BODY
    p.run(0x299B04, stop={0x299B45})
    # Continue from the actor state just before the two sound services.
    markers(p)
    return p


def serges_visits(p, firmware=None):
    """Count from the first descent after setup. Hold player coordinates fixed.

    The split at CEEE keeps projectile page 02 execution distinct from the
    body's page 07 request. Neither the uploaded images nor page 07 run here.
    """
    math = SynchronousMath(p.image, Sine() if firmware is None else firmware)
    for t in range(1, 296):
        p.put(0xA4, 0)
        p.put(0x1F38, 0)
        with math.attach(p):
            p.run(0xCE8C, stop={0xCEEE}, hooks={0x089428: lambda c: None}, limit=4500)
        if p.pc != 0xCEEE:
            raise AssertionError(f"Unexpected actor pass at {p.pc:06X}")
        p.run(0xCEEE, stop={0xCEF1}, limit=4500)
        yield t, math.calls


def position(p, d):
    return p.word(d + 5), p.word(d + 8), p.byte(d + 4), p.byte(d + 7)


def velocity(p, d):
    return tuple(signed(p.word(d + i), 16) for i in (0x1A, 0x1C))


def platform_visit(image, dx=0, dy=-22, flags=0, owner_state=2):
    """One slot after admission. The incoming A153 player is stationary."""
    s = PLATFORM
    p = Probe(image, db=6, d=s)
    for a, v in ((0x1E5D, 3840), (0x1E60, 512), (0x09DD, 4048 + dx), (0x09E0, 683 + dy),
                 (0x09FA, 4048 + dx), (0x09FC, 683 + dy), (0x09F8, 0xA153), (s + 5, 4048),
                 (s + 8, 683), (s + 10, 0x0256), (s + 12, BODY), (s + 0x20, 0xD8CF),
                 (BODY + 5, 4051), (BODY + 8, 601)):
        p.put(a, v, 2)
    for a, v in ((s, 1), (s + 14, 1), (s + 1, 2), (s + 0x16, 0x7C), (s + 0x13, 200),
                 (s + 0x26, 1), (s + 0x27, 1), (BODY + 1, owner_state), (BODY + 0x37, flags), (0x09FF, 16)):
        p.put(a, v)
    p.run(0xD211)
    return p


def projection(p):
    ports = [(bus & 0xFFFF, value) for bus, value in p.writes
             if (bus >> 16) & 0x7F < 0x40 and 0x7F40 <= (bus & 65535) <= 0x7F97]
    args = [(a, value) for a, value in ports if a >= 0x7F80]
    if [a for a, _ in args] != [*range(0x7F80, 0x7F95), 0x7F96, 0x7F97, 0x7F95]:
        raise AssertionError("Incomplete or reordered projection arguments")
    if ports[-4:] != [(0x7F4D, 7), (0x7F4E, 0), (0x7F48, 1), (0x7F4F, 0)]:
        raise AssertionError("Unexpected page, cache or entry request")
    data = bytes(v for _, v in sorted(args))
    return tuple(int.from_bytes(data[i:i + 3], "little") for i in range(0, 24, 3))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank29Serges(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_stage_one_from_hunter_choice_to_landing(self):
        p = prepare(self.image)
        self.assertEqual(position(p, BODY), (4048, 512, 0, 0))
        self.assertEqual((p.word(BODY + 0x31), p.word(BODY + 0x20)), (0xA4C9, 0xD8C5))
        milestones, attempts, births, active, command = [], [], [], [], []
        for t, calls in serges_visits(p):
            state = (p.byte(BODY + 1), p.byte(BODY + 2))
            if not milestones or state != milestones[-1][1]:
                milestones.append((t, state))
            self.assertEqual(p.byte(0x9CC), t & 255)
            self.assertEqual(p.word(0x09D6), 0x634B if t < 199 else 0x2974)
            if t in (178, 198):
                self.assertEqual((p.byte(BODY + 0x33), p.byte(BODY + 0x27)),
                                 (20, 0xA0) if t == 178 else (0, 0x20))
            if p.byte(SHOT + 10) == 0x27 and p.byte(SHOT):
                active.append(t)
            if 0x29A18E in p.trace:
                attempts.append(t)
                if 0x29A19A in p.trace:
                    births.append(t)
                else:
                    self.assertTrue(all(p.byte(d) and p.byte(d + 10) == 0x26 for d in SLOTS))
            if len(calls) > len(command):
                (call,) = calls[len(command):]
                command.append(t)
                self.assertEqual((call.page, call.pc, call.args),
                                 (2, 0x10, ((-32 * ((t - 200) // 3) - 128) & 511, 1536)))
            if t >= 200:
                n = t - 199
                before = (-32 * ((n - 1) // 3)) & 511
                self.assertEqual(projection(p), (before, 24, 24, 48, 48, 4096, 4096, 4096 + 16 * ((n - 1) % 3)))
                self.assertEqual((p.byte(BODY + 0x33), p.byte(BODY + 0x3A), p.word(BODY + 0x3B)),
                                 (max(0, 30 - n), n % 3, (-32 * (n // 3)) & 511))
                self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (0, 0) if n % 3 else (48, 36))
            if t in (219, 220):
                self.assertEqual((p.byte(SHOT), p.byte(SHOT + 14)), (220 - t, 0))
                self.assertEqual(position(p, SHOT), (3804, 735, 0, 16))
            if t == 232:
                self.assertEqual(position(p, BODY), (4015, 559, 0, 88))
                self.assertEqual((p.word(SHOT), p.byte(SHOT + 10), p.word(SHOT + 0x35)), (1, 0x26, 160))
                self.assertEqual(position(p, SHOT), (4015, 559, 0, 16))
            if t == 233:
                self.assertEqual(position(p, SHOT), (4015, 559, 0, 16))
                self.assertEqual(velocity(p, SHOT), (-1411, -587))
                self.assertEqual(p.byte(SHOT + 14), 0x7C)
            if t == 234:
                self.assertEqual(position(p, SHOT), (4009, 561, 125, 91))
                self.assertEqual(p.byte(SHOT + 14), 0x81)
            if t == 235:
                self.assertEqual(position(p, SHOT), (4003, 563, 250, 166))
            if t in (294, 295):
                self.assertEqual((p.byte(BODY + 0x2B) & 4, p.word(BODY + 8)), (4, 655))
        self.assertEqual(milestones, [(1, (0, 2)), (57, (0, 4)), (87, (0, 8)), (112, (0, 10)),
                                      (178, (2, 12)), (198, (2, 0)), (199, (2, 10)), (295, (2, 0))])
        self.assertEqual(active, list(range(96, 220)))
        self.assertEqual(attempts, list(range(232, 281, 3)))
        self.assertEqual(births, attempts[:-1])
        self.assertEqual(command, [t + 1 for t in births])

    def test_reusing_intro_slot_with_opposite_camera_parity_changes_first_shot(self):
        p = prepare(self.image)
        p.put(0x09CC, 1)
        active = []
        for t, calls in serges_visits(p):
            if p.byte(SHOT + 10) == 0x27 and p.byte(SHOT):
                active.append(t)
            if t in (218, 219):
                self.assertEqual((p.byte(SHOT), p.byte(SHOT + 14)), (219 - t, 0))
                self.assertEqual(position(p, SHOT), (3806, 730, 0, 160))
            if t in (232, 233):
                self.assertEqual((p.byte(SHOT + 10), p.word(SHOT + 0x35), len(calls)), (0x26, 160, t - 232))
                self.assertEqual(position(p, SHOT), (4015, 559, 0, 160))
            if t == 234:
                self.assertEqual(velocity(p, SHOT), (-1411, -587))
                self.assertEqual(position(p, SHOT), (4009, 561, 125, 235))
            if t == 235:
                self.assertEqual(position(p, SHOT), (4003, 564, 250, 54))
                break
        self.assertEqual(active, list(range(96, 219)))

    def test_three_staging_blocks_and_publish_on_the_third(self):
        p = cpu("X2", self.image, BODY)
        p.put(BODY + 0x31, 0xA4C9, 2)
        p.put(BODY + 0x3B, 0x01E0, 2)
        markers(p)
        for phase in range(3):
            p.run(0x29A0DF, limit=1800)
            self.assertEqual(projection(p), (480, 24, 24, 48, 48, 4096, 4096, 4096 + 16 * phase))
            order = [pc for pc in p.trace if pc in (0x08CA5C, 0x7E2689, 0x29A0E3, 0x7E2680,
                                                     0x08E39B, 0x08E303, 0x29A173)]
            self.assertEqual(order, [0x08CA5C, 0x7E2689, 0x29A0E3, 0x7E2680, 0x08E39B]
                             + ([0x08E303, 0x29A173] if phase == 2 else []))
            start = 0x7FC040 + 512 * phase
            self.assertEqual([(a, v) for a, v in p.writes if 0x7FC040 <= a < 0x7FC640],
                             [(start + i, phase + 1) for i in range(512)])
            self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (48, 36) if phase == 2 else (0, 0))
            self.assertEqual((p.d, p.db, p.m, p.ix), (BODY, 6, 8, 8))
        for i in range(6):
            a = 0x500 + 8 * i
            self.assertEqual((p.byte(a), p.word(a + 1), p.word(a + 3), p.word(a + 5), p.byte(a + 7)),
                             (0x80, 0x7000 + 256 * i, 192, 0xC040 + 256 * i, 0x7F))
        self.assertEqual((p.byte(BODY + 0x3A), p.word(BODY + 0x3B)), (0, 448))

    def test_height_boundary_first_free_and_missed_attempt(self):
        for y, cadence, timer, busy in ((607, 0, 0, 0), (608, 0, 0, 7), (609, 0, 0, 0),
                                        (608, 0, 0, 8), (608, 1, 0, 0), (608, 0, 1, 0)):
            with self.subTest(y=y, cadence=cadence, timer=timer, busy=busy):
                p = cpu("X2", self.image, BODY)
                p.put(0x1E60, 512, 2)
                p.put(BODY + 5, 4015, 2)
                p.put(BODY + 8, y, 2)
                p.put(BODY + 0x33, timer)
                p.put(BODY + 0x34, 64)
                p.put(BODY + 0x3A, cadence)
                p.put(BODY + 0x3B, 160, 2)
                for i, d in enumerate(SLOTS):
                    p.put(d, int(i < busy))
                    p.put(d + 7, 0xAB)
                p.run(0x29A178)
                attempt = y <= 608 and cadence == 0 and timer == 0
                self.assertEqual(0x29A18E in p.trace, attempt)
                success = attempt and busy < 8
                self.assertEqual(0x00851E in p.trace, success)
                self.assertEqual(0x29A19A in p.trace, success)
                self.assertEqual(sum(bool(p.byte(z)) for z in SLOTS), busy + int(success))
                self.assertEqual(p.byte(BODY + 0x33), 0)
                if success:
                    z = SLOTS[busy]
                    self.assertEqual((p.word(z), p.byte(z + 10), p.byte(z + 7), p.byte(z + 0x34), p.word(z + 0x35)),
                                     (1, 0x26, 0xAB, 64, 160))

    def test_projectile_initialization_all_sixteen_angles_and_both_facings(self):
        sources = [Sine()]
        if os.environ.get("XSHARP_TEST_CX4"):
            sources.append(data_rom(os.environ["XSHARP_TEST_CX4"]))
        for source in sources:
            p = cpu("X2", self.image, SHOT)
            with SynchronousMath(self.image, source).attach(p) as math:
                for angle in range(0, 512, 32):
                    for facing in (0, 64):
                        p.put(SHOT, 1, 2)
                        p.put(SHOT + 10, 0x26)
                        p.put(SHOT + 0x34, facing)
                        p.put(SHOT + 0x35, angle, 2)
                        p.run(0x29A1BC)
                        call = math.calls[-1]
                        arg = (angle - 128) & 511
                        self.assertEqual((call.page, call.pc, call.args), (2, 0x10, (arg, 1536)))
                        self.assertEqual(velocity(p, SHOT),
                                         (component(angle, 1536) * (1 if facing else -1), -component(arg, 1536)))
                self.assertEqual(len(math.calls), 32)

    def test_wait_expires_into_mapped_input_edge_and_rearm(self):
        p = prepare(self.image)
        p.d = BODY
        p.put(BODY + 1, 2)
        p.put(BODY + 8, 655, 2)
        p.put(BODY + 0x27, 32)
        p.put(BODY + 0x16, 0x7C)

        def tick(previous, current):
            p.put(0x0A10, previous, 2)
            p.put(0x0A0E, current, 2)
            p.run(0xE55A)
            p.run(0xD211)
            return p.byte(BODY + 2), p.byte(BODY + 3), p.byte(BODY + 0x33)

        for timer, previous, current, after in ((0, 0, 0x4000, (12, 0, 255)), (2, 0, 0x4000, (12, 0, 1)),
                                               (1, 0, 0x8000, (0, 0, 0)), (1, 0x4000, 0x4000, (0, 0, 0)),
                                               (1, 0, 0x4000, (8, 0, 0))):
            p.put(BODY + 2, 12, 2)
            p.put(BODY + 0x33, timer)
            self.assertEqual(tick(previous, current), after)
        for rearm in (True, False):
            for i in range(61):
                # Releasing at i=59 and pressing again at i=60 can immediately select 8 again.
                previous = 0 if i == 60 and rearm else 0x4000
                current = 0 if i == 59 and rearm else 0x4000
                state = tick(previous, current)
                self.assertEqual(state, (8, 1, 60 - i) if i < 60 else (8 if rearm else 0, 0, 0))
                if not i:
                    self.assertEqual((p.word(BODY + 0x14), p.byte(BODY + 0x13)), (0xBF02, 32))
                    self.assertEqual(p.byte(BODY + 0x37) & 1, 1)
        self.assertEqual(p.word(0x09D6), 0x634B)

    def test_armed_body_and_companions_on_the_same_pressed_edge(self):
        p = prepare(self.image)
        self.assertEqual((p.word(PLATFORM + 0x0A), p.word(PLATFORM + 0x0C)), (0x0256, BODY))
        hits, pulses, submissions = [], [], []
        for t, _ in serges_visits(p):
            if t == 1:
                self.assertEqual((p.word(SHIELD + 10), p.word(SHIELD + 12), p.word(SHIELD + 0x3A)),
                                 (0x0456, PLATFORM, BODY))
                self.assertEqual((p.word(PLATFORM + 0x20), p.word(SHIELD + 0x20)), (0xD8CF, 0xD8DB))
            if t == 2:
                self.assertEqual((p.word(PLATFORM + 5), p.word(PLATFORM + 8)), (4048, 555))
            if t >= 198:
                value = max(0, 267 - t)
                self.assertEqual(p.byte(SHIELD + 0x33), value)
                self.assertEqual((p.word(SHIELD + 5), p.word(SHIELD + 8)),
                                 (p.word(PLATFORM + 5), p.word(PLATFORM + 8)))
                if 0x299FE5 in p.trace:
                    hits.append(t)
                    self.assertEqual(p.byte(BODY + 0x30), value)
                if 0x299FD8 in p.trace:
                    pulses.append(t)
                if 0x299FEF in p.trace:
                    submissions.append(t)
            if t in (198, 259, 260):
                self.assertEqual((p.byte(BODY + 2), p.word(0x9D6)),
                                 {198: (8, 0x634B), 259: (0, 0x634B), 260: (10, 0x2974)}[t])
            if t in (197, 198):
                p.put(0x0A10, 0 if t == 197 else 0x4000, 2)
                p.put(0x0A0E, 0x4000, 2)
                p.run(0xE55A)
            if t == 268:
                break
        self.assertEqual(hits, list(range(208, 268)))
        self.assertEqual(pulses, [219, 235, 251, 267])
        self.assertEqual(submissions, list(range(209, 268, 2)))

    def test_platform_lock_contact_reposition_and_sequence_priority(self):
        for flags, cursor in ((1, 0xBF81), (128, 0xBF86), (129, 0xBF86)):
            p = platform_visit(self.image, flags=flags)
            self.assertEqual((p.word(PLATFORM + 0x14), p.byte(PLATFORM + 0x2C)), (cursor, 0x81))
            self.assertEqual((p.word(0x09DD), p.word(0x09E0)), (4051, 661))
            self.assertEqual((p.word(PLATFORM + 5), p.word(PLATFORM + 8)), (4051, 683))
            order = [pc for pc in p.trace if pc in (0x08CC7F, 0x08D651, 0x08D752, 0x299F5B, 0x08CD2E)]
            self.assertEqual(order, [0x08CC7F, 0x08D651, 0x08D752, 0x08D752, 0x299F5B, 0x08CD2E])
        p = platform_visit(self.image, dy=-23)
        self.assertNotIn(0x08CD2E, p.trace)
        self.assertEqual((p.word(0x09DD), p.word(0x09E0)), (4048, 660))
        p = platform_visit(self.image, flags=64)
        self.assertEqual((p.word(PLATFORM + 5), p.word(PLATFORM + 8), p.byte(PLATFORM + 0x2C)), (4051, 629, 0))
        self.assertFalse(any(pc in p.trace for pc in (0x08CC7F, 0x08D651, 0x08D752, 0x08CD2E)))

    def test_two_end_boxes_after_horizontal_push(self):
        damaged = []
        for dx in range(-32, 33):
            p = platform_visit(self.image, dx, 0)
            self.assertEqual(p.word(PLATFORM + 0x20), 0xD8CF)
            boxes = [v for a, v in p.writes if (a & 65535) == PLATFORM + 0x20]
            self.assertEqual(boxes, [0xD3, 0xD7, 0xCF])
            if 0x08D963 in p.trace:
                damaged.append(dx)
                self.assertEqual((p.byte(0x09FF), p.byte(0x0A62)), (0x8F, 1))
            else:
                self.assertEqual((p.byte(0x09FF), p.byte(0x0A62)), (16, 0))
        self.assertEqual(damaged, [i for i in range(-30, 31) if abs(i) >= 2])

    def test_independent_owner_checks_on_retirement(self):
        p = platform_visit(self.image, owner_state=6)
        self.assertEqual((p.byte(PLATFORM), p.byte(PLATFORM + 1), p.ix), (1, 4, 16))
        p.run(0xD1C1)
        self.assertIn(0x299F7D, p.trace)
        self.assertEqual(p.byte(PLATFORM), 0)
        p = Probe(self.image, db=6, d=SHIELD)
        for a, value in ((SHIELD, 0x0201), (SHIELD + 10, 0x0456), (SHIELD + 12, PLATFORM),
                         (SHIELD + 0x3A, BODY), (PLATFORM + 5, 301), (PLATFORM + 8, 302)):
            p.put(a, value, 2)
        p.put(PLATFORM, 1)
        p.put(0x0A13, 64)
        p.run(0xD211)
        self.assertEqual((p.byte(SHIELD), p.word(SHIELD + 5), p.word(SHIELD + 8), p.byte(SHIELD + 0x33)),
                         (0, 301, 302, 70))
        self.assertIn(0x299FC4, p.trace)
