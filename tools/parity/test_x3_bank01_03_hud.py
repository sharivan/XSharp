"""X3 USA boss HUD, placed pickups and Kangaroo controller probes.

Device requests are checked solely as CPU bus writes. All actor records,
inventory, camera bounds, input words and contact sources are fixtures.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from native_probe import C, N, V, Z, Probe


def foreground(image, stage):
    """Use the original expansion routine and supply the companion collision pointers."""
    spec = layouts.GAMES["X3"]
    row = layouts.pointer_rows(image, spec)[stage]
    layer = layouts.read_layer(layouts.Footprint(image), spec, row, False, descriptors=False)
    p = layouts.run_layer(image, spec, layer, False)
    p.p |= 0x30
    p.x = p.y = 0
    p.put(0x09C2, row[4], 3)
    p.put(0x09C5, row[3], 3)
    p.put(0x1FAE, stage)
    return p


def mounted_kangaroo(image):
    """Supply an occupied idle state after the normal model initializer."""
    p = foreground(image, 7)
    for a, v in ((0x1E5D, 4096), (0x1E60, 1280), (0x1E66, 4096), (0x1E68, 4096),
                 (0x1E6C, 1280), (0x1F18, 9), (0x09D6, 0x8A95), (0x0CC8, 1),
                 (0x0CCD, 4224), (0x0CD0, 1440), (0x0A60, 1)):
        p.put(a, v, 2)
    p.put(0x0D13, 1)
    p.run(0x00DA3B)
    if (p.byte(0x0CDE), p.word(0x0CE8), p.byte(0x0CEF)) != (0x22, 0xB50D, 32):
        raise ValueError("Unexpected model, box or HP")
    for offset, value in ((2, 2), (0x0B, 0x40), (0x2B, 4), (0x30, 0), (0x33, 0x40)):
        p.put(0x0CC8 + offset, value)
    p.put(0x1F24, 1)  # Omit player logic. The supplied held word drives the vehicle.
    return p


def apply_contact(p):
    """An overlapping stationary source exercises the real box test and response."""
    p.d = 0x0D18
    for a, value in ((0, 1), (0x0E, 1), (0x26, 1), (0x27, 1)):
        p.put(p.d + a, value)
    for a, value in ((5, 4219), (8, 1440), (0x20, 0xB50D)):
        p.put(p.d + a, value, 2)
    p.run(0x04CB31)
    if (p.trace.index(0x04CC5C) >= p.trace.index(0x04CE8F) or
            (p.byte(0x0CEF), p.byte(0x0CF8), p.byte(0x0D14), p.byte(0x0D07)) != (31, 1, 32, 1)):
        raise ValueError("Expected one admitted point and a positive kick")


def release_visit(p, visit, log):
    """Exercise one controller and weapon sweep and record the relevant transitions."""
    p.put(0x0A0F, 0x40 if visit <= 66 else 0)
    p.put(0x09D3, 0)
    for a in range(0xE8, 0xEE):
        p.put(a, 0)
    # Ordinary fixed slot and weapon dispatches precede the enemy call.
    p.run(0x00D96E, stop=(0x00D9D5,), limit=6000)
    if (p.pc != 0x00D9D5 or p.byte(0x09CC) != visit or
            p.trace.index(0x00DA3B) >= p.trace.index(0x00DB9F)):
        raise ValueError("Unexpected pre-enemy boundary or slot order")
    if 0x039EE1 in p.trace and 0x039EE3 not in p.trace:
        if p.trace.index(0x039EE1) >= p.trace.index(0x039EFD):
            raise ValueError("Expected an inhibited visit followed by a script advance")
        log["inhibited"].append(visit)
    if 0x039EE9 in p.trace:
        log["launches"].append(visit)
        log["slots"].append((p.trace.count(0x01C763), p.word(0x10E2), p.word(0x1122), p.word(0x10F8)))
    if 0x02D933 in p.trace:
        log["cleared"].append((visit, p.word(0x10D8), p.word(0x1118)))
    if visit == 1:
        log["floor"] = (p.word(0x0CD0), p.byte(0x0CF3))
    if 73 <= visit <= 80:
        log["marker"].append(p.byte(0x0CD7))
        log["counter"].append(p.byte(0x0D17))
    mode = p.word(0x0CCA)
    if not log["modes"] or mode != log["modes"][-1][1]:
        log["modes"].append((visit, mode))


def kangaroo_turns(image):
    """First three (action, step, facing, fixed X) visits after a supplied movement edge."""
    actor = mounted_kangaroo(image)
    results = {}
    for facing in (0, 64):
        for horizontal in (1, 2, 3):
            for extra in (0, 64, 128):
                p = deepcopy(actor)
                p.put(0x0CFB, facing)
                key = facing, horizontal, extra
                results[key] = []
                for visit in range(1, 4):
                    p.put(0x0A0F, horizontal | extra)
                    p.put(0x0A13, (horizontal | extra) if visit == 1 else 0)
                    p.put(0x09D3, 0)
                    for a in range(0xE8, 0xEE):
                        p.put(a, 0)
                    p.run(0x00D96E, stop=(0x00D9D5,), limit=6000)
                    if visit == 1 and (0x03A39B if horizontal == 1 else 0x03A391) not in p.trace:
                        raise ValueError("Expected the direction probe before action selection")
                    results[key].append((p.byte(0x0CCA), p.byte(0x0CCB), p.byte(0x0CFB),
                                         p.word(0x0CCD) * 256 + p.byte(0x0CCC)))
    return results


def kangaroo_schedule(image, *, details=None):
    """Map contact visit (zero for the control) to first drill request, recovery and idle."""
    actor = mounted_kangaroo(image)
    shared = {key: [] for key in ("modes", "marker", "counter", "inhibited", "launches", "slots", "cleared")}
    for visit in range(1, 69):
        release_visit(actor, visit, shared)
    results = {}
    for hit_after in (0, 69, 70, 71, 72, 73, 74, 75):
        p, log = deepcopy(actor), deepcopy(shared)
        for visit in range(69, 139):
            release_visit(p, visit, log)
            if visit == hit_after:
                apply_contact(p)
        launches = log["launches"]
        milestones = {word: visit for visit, word in log["modes"]}
        results[hit_after] = (launches[0] if launches else None, milestones[0x061A], milestones[2])
        if details is not None:
            details[hit_after] = log
    return results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3HUDAndControllerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_drill_release_marker_crossed_during_actual_contact_response(self):
        details = {}
        observed = kangaroo_schedule(self.image, details=details)
        for hit_after, log in details.items():
            with self.subTest(hit_after=hit_after):
                shift = 5 if hit_after else 0
                launches = [] if 70 <= hit_after <= 74 else [75]
                self.assertEqual(observed[hit_after], (75 if launches else None, 115 + shift, 132 + shift))
                self.assertEqual(log["floor"], (1439, 4))
                self.assertEqual(log["inhibited"], list(range(hit_after + 1, hit_after + 1 + shift)))
                self.assertEqual(log["modes"], [(1, 0x102), (61, 0x1A), (62, 0x21A), (67, 0x41A),
                                                (115 + shift, 0x61A), (132 + shift, 2), (133 + shift, 0x102)])
                self.assertEqual(log["marker"][:3], [0x40, 0x20, 0xE0])
                if hit_after == 74:
                    self.assertEqual(log["counter"], [42, 41, 41, 41, 41, 41, 41, 40])
                self.assertEqual(log["launches"], launches)
                self.assertEqual(log["slots"], [(2, 0x22, 0x122, 0xBB0A)] if launches else [])
                self.assertEqual(log["cleared"], [(74, 0, 0)] + ([(117, 0x201, 0), (118, 0, 0)] if launches else []))

    def test_drill_partner_increment_wraps_a_retained_byte(self):
        for retained in (0, 1, 0xFE, 0xFF):
            p = self.probe()
            p.put(0x0CCD, 128, 2)
            p.put(0x0CD0, 96, 2)
            p.put(0x0CD9, 0x69)
            p.put(0x0CDA, 4)
            p.put(0x10D8, 1)
            p.put(0x10E2, 0x22)
            # Release does not clear subtype. Seed a synthetic chain of same-valued free records.
            for slot in range(0x1118, 0x1318, 64):
                p.d = slot
                p.put(slot + 0x0B, retained)
                p.run(0x02D933)
                self.assertEqual(p.byte(slot + 0x0B), retained)
            p.run(0x00DB9F, limit=5000)
            active = [(p.byte(a + 11), p.word(a + 5)) for a in range(0x10D8, 0x1318, 64) if p.byte(a)]
            self.assertEqual(active, [(0, 180)] * 9 if retained == 255 else [(0, 180), (retained + 1, 236)])
            self.assertEqual(p.trace.count(0x01C798), len(active) - 1)

    def test_drill_secondary_can_turn_into_another_primary_on_the_next_allocation(self):
        p = self.probe()
        p.put(0x0CCD, 128, 2)
        p.put(0x0CD0, 96, 2)
        p.put(0x0CD9, 0x69)
        p.put(0x0CDA, 4)
        p.put(0x1123, 0xFE)
        # Supply the first retained byte once. Every subsequent free slot is a real retirement.
        for variants in ((0, 255), (0, 0, 1), (0, 1)):
            p.a = 0x22
            p.d = 0x0CC8
            p.run(0x03A5D4)
            for visit in range(1, 45):
                p.run(0x00DB9F, limit=4000)
                expected = variants if visit <= 42 else variants[:-1] if visit == 43 else ()
                active = tuple(p.byte(a + 11) for a in range(0x10D8, 0x1318, 64) if p.byte(a))
                self.assertEqual(active, expected)
                if visit == 1:
                    for slot, variant in zip(range(0x10D8, 0x1318, 64), variants):
                        self.assertEqual((p.word(slot + 5), p.word(slot + 8)),
                                         (236, 102) if variant else (180, 101))
            self.assertEqual(p.byte(0x1123), variants[1])

    def test_drill_dash_priorities_and_last_step_before_releasing_the_charge(self):
        for recoil, flooded, support, command, held, action, step, movement, timer in (
            (0, 0, 4, 4, 1, 26, 8, 4, 2),
            (0, 0, 4, 4, 0, 26, 2, 4, 3),
            (0, 0, 4, 0, 0, 26, 10, 4, 48),
            (0, 0, 0, 0, 0, 24, 0, 0, 3),
            (2, 0, 0, 4, 0, 26, 8, 0, 3),
            (0, 4, 0, 4, 0, 26, 8, 0, 3),
            (0, 4, 0, 0, 0, 26, 10, 0, 48),
        ):
            p = self.probe(d=0x0CC8)
            for offset, value in ((2, 26), (3, 8), (0x0B, 0x40 | recoil), (0x16, 0x22),
                                  (0x2B, support), (0x33, 0x40), (0x37, held), (0x49, command),
                                  (0x4B, 1), (0x4C, flooded), (0x4F, 3)):
                p.put(p.d + offset, value)
            p.put(p.d + 26, 0x400, 2)
            p.put(0x09CC, 3)
            p.run(0x039E48)
            self.assertEqual((p.word(p.d + 2), p.word(p.d + 5), p.byte(p.d + 0x4F)),
                             (action + 256 * step, movement, timer))
            if step == 10:
                self.assertEqual((p.word(p.d + 0x1A), p.byte(0x0A53)), (0x600, 13))
                self.assertIn(0x03A7AB, p.trace)
                if movement:
                    self.assertEqual([v for a, v in p.writes if a == 0x060A53], [11, 13])

    def test_turn_right_preserves_the_old_facing_test_for_idle_decisions(self):
        x = 4224 * 256
        for (facing, horizontal, extra), visits in kangaroo_turns(self.image).items():
            with self.subTest(facing=facing, horizontal=horizontal, extra=extra):
                if horizontal != 1 or facing:
                    face, dx = (64, 304) if horizontal == 1 else (0, -304)
                    self.assertEqual(visits, [(4, 0, face, x), (4, 1, face, x + dx), (4, 1, face, x + 2 * dx)])
                elif not extra:
                    self.assertEqual(visits, [(2, 1, 64, x), (4, 0, 64, x), (4, 1, 64, x + 304)])
                else:
                    self.assertEqual(visits[0], (6 if extra == 64 else 8, 0, 64, x))

    def test_idle_walking_and_stationary_script_gates(self):
        for action, entry, selector in ((2, 0x039683, 0), (4, 0x0396E9, 1), (40, 0x03A134, 0)):
            for step in (0, 1):
                p = self.probe(d=0x0CC8)
                for offset, value in ((2, action), (3, step), (0x16, 0x22), (0x2B, 4),
                                      (0x33, 0x40), (0x4A, 0x77), (0x4B, 1), (0x4C, 4)):
                    p.put(p.d + offset, value)
                p.put(0x0A53, 0xAD)
                p.put(p.d + 0x34, 0xEE55, 2)
                p.run(0x0394E8, stop=(0x0394ED,))
                self.assertIn(entry, p.trace)
                self.assertEqual((p.byte(p.d + 3), p.byte(0x0A53)), (1, 0xAD if step else selector))
                self.assertEqual(p.word(p.d + 0x34), 0xEE55 if step or action == 40 else 0x130)
                self.assertEqual(p.byte(p.d + 0x4A), 0 if not step and action == 2 else 0x77)
                self.assertEqual(p.word(p.d + 0x14), 0 if step else 0xD5C7 if selector else 0xD5BF)
                self.assertEqual(0x04B94A in p.trace, action == 4)

    @staticmethod
    def boss_records(p):
        return [(a - 0x066040, v) for a, v in p.writes if 0x066040 <= a < 0x066090]

    def test_boss_meter_all_byte_values_and_repeated_initialization(self):
        for health in range(128):
            p = self.probe(ix=16, a=0xD386, p=V)
            p.put(0x1F1F, 0x0D18, 2)
            p.put(0x0D3F, health)
            p.run(0x0392BF)
            self.assertEqual([(a, v) for a, v in p.writes if 0x066203 <= a <= 0x066205],
                             [(a, 0xAA) for a in range(0x066203, 0x066206)])
            self.assertEqual([v for a, v in p.writes if a == 0x060D3F], [health | 128, health])
            initial = self.boss_records(p)
            self.assertEqual(initial[:34], list(enumerate((232, 224, 128, 52) * 8)) + [(1, 80), (2, 170)])
            self.assertEqual((p.byte(0x1F21), p.word(0xE4), p.byte(0xE6), p.a, p.y),
                             (0, 24, 6, 0x84, 0x0D18))
            end = 24 + 4 * max(0, (health - 25) // 8)
            self.assertEqual((p.x, p.m, p.ix, p.d, p.db), (end, 8, 16, 0, 6))
            self.assertEqual(initial[-4:], [(end - 3, 16), (end - 2, 130), (end + 1, 0), (end + 2, 132)])
            if health <= 32:
                filled = [(64 - 16 * i, 128) for i in range(health // 8)]
                if health % 8:
                    filled.append((80 - 2 * health, 128))
                other = [(64 - 2 * health - 16 * i, 130) for i in range((32 - health) // 8)]
                rows = filled + other + [(16, 130), (0, 132)]
                self.assertEqual(initial[34:], [(5 + 4 * i + j, v)
                                                 for i, pair in enumerate(rows) for j, v in enumerate(pair)])
            p.run(0x0392BF)
            self.assertEqual(self.boss_records(p), initial)
            p.put(0x1F21, 2)
            p.run(0x0392BF)
            self.assertEqual((p.x, p.a, self.boss_records(p)), (2, health, []))
            p.put(0x0D3F, health | 128)
            p.run(0x0392BF)
            self.assertEqual((p.byte(0x0D3F), self.boss_records(p)), (health, initial[34:]))

    def test_boss_owner_release_overrides_the_previous_reservation_for_one_last_pass(self):
        p = self.probe(ix=16, a=0xEFAA, p=C | N | V)
        p.run(0x0392BF)
        self.assertEqual((p.x, p.a, p.pc, p.writes, p.p & (C | V | N | Z)), (0, 0xEFAA, 0x0392BE, [], C | V | Z))
        p.put(0x1F1F, 0x0D00, 2)
        p.put(0x1F22, 4)
        p.put(0x1F23, 4)
        p.put(0x1F21, 6)
        hide = [(offset, 224) for offset in range(25, 0, -4)]
        for phase, after, owner, count, records in (
            (6, 8, 0x0D00, 24, hide), (8, 8, 0x0D00, 24, []),
            (4, 0, 0, 24, hide), (0, 0, 0, 16, []),
        ):
            p.put(0x1F21, phase)
            p.s = 0x1FF  # Start each partial pass with an independent return stack.
            p.run(0x038DA0, stop=(0x038DD7,))
            self.assertEqual((p.byte(0x1F21), p.word(0x1F1F), self.boss_records(p)), (after, owner, records))
            self.assertEqual((p.word(0xE4), p.byte(0xE6)), (count, count // 4))
            self.assertEqual([(a, v) for a, v in p.writes if 0x066625 <= a <= 0x066629],
                             [(0x066626, count), (0x066625, 0), (0x066627, 4 * count),
                              (0x066628, 0), (0x066629, count // 4)])

    def test_placed_life_and_sub_tank_motion_and_identity_masks(self):
        stages = placements.decode_directory(self.image, placements.DIRECTORIES["X3"])
        selected = {stage: [m for m in rows if m.kind == 0 and m.selector in (3, 4, 5)]
                    for stage, (_, _, rows) in enumerate(stages)}
        # Event index, ID, parameter, source X, source Y, first supported action,
        # final integer Y and fraction. The flags of the two stage 6 entries differ.
        expected = {
            2: [(61, 5, 0x10, 3952, 768, 13, 775, 8)],
            3: [(67, 4, 0x80, 4392, 1988, 11, 1992, 243)],
            5: [(110, 5, 0x20, 2944, 1912, 5, 1911, 220)],
            6: [(101, 4, 0x80, 5328, 2456, 7, 2456, 93), (102, 4, 0x80, 5312, 2456, 7, 2456, 93)],
            7: [(48, 5, 0x40, 2272, 1080, 5, 1079, 220)],
            8: [(29, 5, 0x80, 2256, 582, 8, 583, 112)],
            9: [(48, 4, 0x80, 2736, 1028, 11, 1032, 243)],
        }
        self.assertEqual({k for k, v in selected.items() if v}, set(expected))
        for stage, rows in expected.items():
            items = selected[stage]
            self.assertEqual([(m.index, m.selector, m.parameter, m.x, m.y) for m in items],
                             [r[:5] for r in rows])
            p = foreground(self.image, stage)
            p.put(0x1E5D, items[0].x - 128, 2)
            p.put(0x1E60, items[0].y - 112, 2)
            p.put(0x09E9, 0x93)
            p.put(0x7F828C, 0x26)
            p.put(0x7F838C, 0x83)
            for j, item in enumerate(items):
                base = 0x1518 + j * 48
                p.put(base, 1)
                p.put(base + 5, item.x, 2)
                p.put(base + 8, item.y, 2)
                p.put(base + 10, item.selector | item.parameter << 8, 2)
            for tick in range(1, 18):
                p.put(0x09CC, tick)
                p.put(0xE8, 0)
                p.run(0x00D9BE, stop=(0x00D9CB,), limit=4000)
                for j, row in enumerate(rows):
                    base = 0x1518 + j * 48
                    _, kind, _, x, _, settle, final_y, fraction = row
                    self.assertEqual((p.word(base), p.word(base + 5)), (0x0201, x))
                    if tick == 1:
                        self.assertEqual((p.byte(base + 17), p.byte(base + 22), p.byte(base + 24),
                                          p.word(base + 32), p.byte(base + 47)),
                                         (0x12, 0x11, 0, 0xD501, 0x12) if kind == 4
                                         else (0x15, 0x96, 0x26, 0xD50B, 0xFF))
                    if tick == 2:
                        self.assertEqual((p.word(base + 0x1C), p.word(base + 0x1E)), (0, 55))
                    self.assertEqual(p.byte(base + 2), 0 if tick < 3 else 2 if tick < settle else 4)
                    if tick >= settle:
                        self.assertEqual((p.word(base + 8), p.byte(base + 7), p.byte(base + 0x26)),
                                         (final_y, fraction, 240))
            if stage == 7:
                self.check_tank_acquisition(p, items[0])

    def check_tank_acquisition(self, p, item):
        # Supply a standing player at the marker and an unrelated equipment bit.
        for a, v in ((0x09DD, item.x), (0x09E0, item.y), (0x09F8, 0xB404)):
            p.put(a, v, 2)
        p.put(0x09FF, 16)
        p.put(0x1FD1, 1)
        for visit in range(1, 85):
            p.run(0x00D9BE, stop=(0x00D9CB,), limit=3000)
            self.assertEqual(0x00DAC2 in p.trace, 3 <= visit <= 83)
            self.assertEqual((p.byte(0x1F28), p.byte(0x1F4F)),
                             (int(2 <= visit <= 82), 6 if visit < 83 else 0))
            self.assertEqual((p.byte(0x1FB7), p.byte(0x1FD1)), (0, 1) if visit == 1 else (128, 0x41))
            if visit == 1:
                self.assertIn(0x04CC5C, p.trace)
                self.assertEqual(p.word(0x151A), 6)
            elif visit <= 82:
                self.assertEqual((p.byte(0x153F), p.word(0x1518)), (82 - visit, 0x281))
            else:
                self.assertEqual(p.word(0x1518), 0x401 if visit == 83 else 0)
        p.put(0x1518, 1)
        p.run(0x00D9BE, stop=(0x00D9CB,))
        self.assertIn(0x01DAE8, p.trace)
        self.assertEqual(p.word(0x1518), 0)

    def test_life_toss_and_sub_tank_suppression_gate_differ(self):
        for item, parameter, initial_up in ((3, 0, 0x02F5), (4, 0x80, 0), (5, 0x40, 0)):
            p = self.probe()
            p.put(0x1518, 1)
            p.put(0x1522, item | parameter << 8, 2)
            p.run(0x00DAA0)
            p.run(0x00DAA0)
            self.assertEqual((p.word(0x1534), p.word(0x1536)), (initial_up, 55))
        for item, parameter in ((4, 0x80), (5, 0x40)):
            for lock in (0, 1):
                p = self.probe(d=0x1518)
                for off, value in ((0, 1), (1, 2), (2, 4), (10, item), (11, parameter), (0x28, 1), (0x2B, 4)):
                    p.put(p.d + off, value)
                p.put(0x09FF, 16)
                p.put(0x09F8, 0xB404, 2)
                p.put(0x1538, 0xD4DF, 2)
                p.put(0x1F1D, lock)
                p.run(0x00DAA0)
                self.assertEqual(0x04CC5C in p.trace, item == 4 or not lock)
                self.assertEqual(p.byte(0x1FB4), int(item == 4))
                self.assertEqual(p.byte(0x151A), 6 if item == 5 and not lock else 4)


if __name__ == "__main__":
    unittest.main()
