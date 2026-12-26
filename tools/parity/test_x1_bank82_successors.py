"""X1 bank $82. Stage 00 road release and stage 01 linked head actions.

Count actor or slab visits. Active camera bounds are supplied explicitly.
The actor runs before the event sweep. Player integration, follower updates,
small-effect movement, queue delivery and interrupts remain outside the probe.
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
from native_probe import C, M, X, Probe
from test_x1_bank81_effects import ITEM, PLAYER, contact, foreground, setup, signed


HEAD = 0x0E68
SMALL = 0x1928
EVENT = 0x1D08


def select(cpu, slot):
    cpu.d = slot
    cpu.p |= M | X
    cpu.x &= 255
    cpu.y &= 255


def motion(cpu, slot):
    return (cpu.word(slot + 5) * 256 + cpu.byte(slot + 4),
            cpu.word(slot + 8) * 256 + cpu.byte(slot + 7),
            signed(cpu.word(slot + 26)), signed(cpu.word(slot + 28)))


def slab_visit(cpu):
    select(cpu, ITEM)
    # Never follow a BRK. With an ordinary empty page the overlap fails.
    cpu.run(0x80D344, limit=18000, stop=(0x82E99D,))


def slab_before_release(cpu, placement, occupied=0):
    p = setup(deepcopy(cpu), 9, placement.parameter, placement.x, placement.y)
    contact(p)
    p.put(PLAYER + 8, placement.y - 41, 2)
    p.put(0x0BD3, 4)
    for i in range(occupied):
        p.put(SMALL + i * 32, 1)
    for _ in range(31):
        slab_visit(p)
    return p


def event_origin(cpu, placement):
    p = deepcopy(cpu)
    p.put(EVENT, 1)
    p.put(EVENT + 10, 0x14)
    p.put(EVENT + 11, placement.parameter)
    for offset, value in ((5, placement.x), (8, placement.y)):
        p.put(EVENT + offset, value, 2)
        p.put(PLAYER + offset, value, 2)
    p.put(0x1E4D, placement.x - 128, 2)
    p.put(0x1E50, placement.y - 112, 2)
    for _ in range(2):
        p.run(0x80D3B1, limit=3000)
    return p


def head_visit(p, tick):
    p.put(0x0B9C, tick & 255)
    select(p, HEAD)
    p.run(0x80D546, limit=10000)
    if tick == 1:
        # Hold the camera origin fixed, with the requested bounds in effect.
        for source, dest in ((0x1E5E, 0x1E56), (0x1E60, 0x1E58),
                             (0x1E68, 0x1E5A), (0x1E6E, 0x1E5C)):
            p.put(dest, p.word(source), 2)


def action(p):
    return p.byte(HEAD + 2), p.byte(HEAD + 3), p.byte(HEAD + 0x36)


def isolated(image, subaction, substep, parameter=0, side=0):
    p = Probe(image, db=0x86, d=HEAD)
    for offset, value in ((0, 1), (1, 2), (2, subaction), (3, substep), (10, 35),
                          (11, parameter), (0x16, 48), (0x27, 72), (0x33, side)):
        p.put(HEAD + offset, value)
    p.put(HEAD + 5, 6400, 2)
    p.put(HEAD + 8, 640, 2)
    p.put(PLAYER + 5, 6400, 2)
    p.put(PLAYER + 8, 640, 2)
    return p


def action_visit(p):
    select(p, HEAD)
    p.run(0x82BE13, stop=(0x82BE18,))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class Bank82Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        streams = placements.decode_directory(cls.image, placements.DIRECTORIES["X1"])
        cls.slabs = [e for e in streams[0][2] if (e.kind, e.selector) == (0, 9) and e.parameter < 3]
        cls.rooms = {e.parameter: e for e in streams[1][2] if (e.kind, e.selector) == (2, 20)}
        cls.road = foreground(cls.image, 0)
        cls.road.put(0x0B95, layouts.pointer_rows(cls.image, layouts.GAMES["X1"])[0][3], 3)
        cls.water = foreground(cls.image, 1)

    def test_all_five_single_slabs_release_with_byte_indexes(self):
        self.assertEqual([e.parameter for e in self.slabs], [0, 0, 1, 2, 2])
        for event in self.slabs:
            p = slab_before_release(self.road, event)
            self.assertEqual((p.byte(ITEM + 1), p.byte(ITEM + 47)), (2, 1))
            slab_visit(p)
            self.assertEqual((p.pc, p.s), (0x80F38D, 0x1FF))
            self.assertEqual((p.m, p.ix, p.x), (8, 8, 0x28))
            self.assertLess(p.trace.index(0x848011), p.trace.index(0x82EA55))
            self.assertLess(p.trace.index(0x82EA55), p.trace.index(0x849C0E))
            self.assertEqual(len([a for a, _ in p.writes if 0x7E2000 <= a < 0x7EA600]), 32)
            self.assertIn(0x849C1C, p.trace)
            self.assertNotIn(0x82E998, p.trace)
            self.assertEqual((p.byte(ITEM + 1), p.byte(ITEM + 44), p.byte(0x0BD4)), (4, 0, 0))
            self.assertEqual(motion(p, ITEM), (event.x * 256, event.y * 256, 0, 0))
            slab_visit(p)
            self.assertEqual(motion(p, ITEM), (event.x * 256, event.y * 256 + 48, 0, -48))
            self.assertEqual((p.byte(ITEM + 44), p.byte(0x0BD4)), (1, 4))
            self.assertEqual(p.trace.count(0x849C0E), 2)

    def test_last_effect_slot_wraps_low_byte_and_pool_failure_selects_eight(self):
        observed = set()
        for occupied in range(32):
            p = slab_before_release(self.road, self.slabs[0], occupied)
            slab_visit(p)
            # Initial impact + eight fragments, then eight more at release.
            last_slot = SMALL + 32 * (occupied + 16) if occupied <= 14 else EVENT
            self.assertEqual((p.pc, p.m, p.ix, p.x), (0x80F38D, 8, 8, last_slot & 255))
            self.assertEqual(p.byte(p.x + 32), 0)
            self.assertEqual(p.word(PLAYER + 32), 0xA552)
            self.assertIn(0x849C1C, p.trace)
            self.assertFalse(p.p & C)
            observed.add(p.x)
        self.assertEqual(observed, set(range(8, 256, 32)))

    def test_synthetic_low_page_match_reaches_byte_mask_and_stops_before_brk(self):
        p = slab_before_release(self.road, self.slabs[0], occupied=6)
        # Artificial low WRAM record at $00E8 only. No register or branch
        # override. The byte-indexed helper will see $55 in both descriptors.
        p.put(0x0108, 0x55)
        p.put(0x00ED, p.word(ITEM + 5), 2)
        p.put(0x00F0, p.word(ITEM + 8), 2)
        slab_visit(p)
        self.assertEqual((p.x, p.ix, p.m), (0xE8, 8, 8))
        self.assertIn(0x849C1E, p.trace)
        self.assertTrue(p.p & C)
        self.assertEqual(p.trace[-3:], [0x82E996, 0x82E998, 0x82E99B])
        self.assertEqual((p.pc, p.a & 255, p.byte(ITEM + 44), p.byte(0x0BD4)), (0x82E99D, 4, 0, 0))
        self.assertEqual(asm.decode(self.image, p.pc, p.m, p.ix).mnemonic, "BRK")

    def test_parameter_zero_from_stage_one_both_submerged_events_and_reentry(self):
        p = event_origin(self.water, self.rooms[0])
        self.assertEqual((p.byte(HEAD), p.word(HEAD + 10), p.byte(EVENT)), (1, 35, 0))
        transitions, releases, requests, fragments = [], [], [], []
        last = None
        for tick in range(1, 546):
            head_visit(p, tick)
            if tick == 1:
                self.assertEqual([p.byte(HEAD + i * 64 + 10) for i in range(8)],
                                 [35, 36, 36, 36, 36, 36, 36, 37])
                self.assertEqual((p.word(0x1E56), p.word(0x1E58)), (6144, 6400))
                self.assertEqual(motion(p, HEAD), (6400 * 256, 736 * 256, 0, 0))
            current = action(p)
            if current[:2] != last:
                transitions.append((tick, *current))
                last = current[:2]
            if 0x82C35C in p.trace:
                releases.append((tick, p.byte(EVENT + 10), p.word(EVENT + 5), p.word(EVENT + 8)))
            if 0x82C387 in p.trace:
                requests.append(tick)
            if tick in (25, 26, 27, 28, 29, 225):
                self.assertEqual(motion(p, HEAD)[1], {26: 197632, 28: 196864}.get(tick, 197248))
            if tick == 226:
                self.assertEqual(motion(p, HEAD), (1638400, 197248, 354, 256))
            if tick == 278:
                self.assertLess(p.trace.index(0x82C35C), p.trace.index(0x82825D))
                self.assertEqual(motion(p, HEAD)[1], 183936)
            if 279 <= tick <= 338:
                self.assertEqual(motion(p, HEAD), (1638400, 183936, 354, 256))
            if tick == 458:
                self.assertEqual((motion(p, HEAD), p.byte(HEAD + 57)), ((1680880, 153216, 354, 256), 0))
            p.run(0x80D3B1, limit=3000)
            if 0x82FDE0 in p.trace:
                fragments.append(tick)
            if tick in (122, 398):
                self.assertEqual(p.byte(EVENT), 0)
        self.assertEqual(transitions, [
            (1, 6, 0, 0), (2, 6, 2, 0), (25, 6, 4, 200), (225, 8, 0, 0),
            (226, 8, 2, 0), (278, 8, 4, 60), (338, 8, 6, 120), (458, 4, 0, 0),
            (459, 4, 1, 8), (544, 6, 0, 3), (545, 6, 2, 3)])
        self.assertEqual(releases, [(2, 18, 6400, 752), (278, 18, 6400, 695), (545, 18, 6593, 682)])
        self.assertEqual(requests, list(range(16, 449, 16)))
        self.assertEqual(fragments, list(range(8, 121, 8)) + list(range(280, 393, 8)))
        self.assertEqual([p.byte(i + 10) for i in range(SMALL, EVENT - 32, 32)], [32] * 30)

    def test_parameter_one_horizontal_entrance_then_aim_and_turn(self):
        p = event_origin(self.water, self.rooms[1])
        self.assertEqual(p.word(HEAD + 10), 0x0123)
        transitions = []
        last = None
        for tick in range(1, 387):
            head_visit(p, tick)
            current = action(p)
            if current[:2] != last:
                transitions.append((tick, *current))
                last = current[:2]
            if tick == 3:
                self.assertEqual(motion(p, HEAD), (6176 * 256, 1184 * 256, -384, 0))
            if tick == 63:
                self.assertEqual(motion(p, HEAD)[0], 6086 * 256)
            if tick == 64:
                self.assertEqual(motion(p, HEAD)[2:], (-376, 74))
            if tick == 264:
                self.assertNotIn(0x82820A, p.trace)
                self.assertEqual(motion(p, HEAD), (1483192, 288378, -376, 74))
            if tick == 385:
                self.assertEqual((p.byte(HEAD + 51), p.byte(HEAD + 56)), (64, 15))
                self.assertNotIn(0x82820A, p.trace)
            self.assertNotIn(0x82C35C, p.trace)
        self.assertEqual(transitions, [
            (1, 0, 0, 0), (2, 0, 2, 0), (3, 0, 4, 60), (63, 2, 0, 0), (64, 2, 1, 200),
            (264, 4, 0, 0), (265, 4, 1, 8), (385, 2, 0, 8), (386, 2, 1, 200)])
        self.assertEqual(motion(p, HEAD), (1483408, 305524, 376, 74))

    def test_threshold_and_counter_expiration_both_move(self):
        for parameter, target in ((0, 768), (1, 1312)):
            for y in (target - 1, target):
                p = isolated(self.image, 6, 2, parameter)
                p.put(HEAD + 8, y, 2)
                p.put(HEAD + 28, 0xFE80, 2)
                p.run(0x82BE13, stop=(0x82BE18,))
                self.assertEqual(action(p), (6, 2, 0) if y < target else (6, 4, 200))
                self.assertEqual(motion(p, HEAD)[1], y * 256 + 384)
        for tick in (0, 1, 2, 16):
            p = isolated(self.image, 6, 4)
            p.put(HEAD + 54, 1)
            p.put(HEAD + 28, 0xFE80, 2)
            p.put(0x0B9C, tick)
            action_visit(p)
            self.assertEqual(action(p), (8, 0, 0))
            self.assertEqual(motion(p, HEAD)[1], 640 * 256 + (-384 if tick & 1 else 384))
            self.assertEqual(0x82C387 in p.trace, tick % 16 == 0)

    def test_center_tie_wins_right_even_after_negative_random_scratch(self):
        for seed, output, scratch in ((0x1234, 13930, 64), (86, 343, 192)):
            for camera in (6271, 6272, 6273):
                p = isolated(self.image, 8, 0)
                p.put(0x0BA6, seed, 2)
                p.put(0x1E56, 6144, 2)
                p.put(0x1E58, 6400, 2)
                p.put(0x1E4D, camera, 2)
                p.put(HEAD + 4, 201)
                action_visit(p)
                self.assertEqual([v for a, v in p.writes if a == 0x860000], [scratch, 0])
                self.assertEqual((p.word(0), p.word(0x0BA6)), (6400, output))
                self.assertEqual(motion(p, HEAD), ((camera + 128) * 256 + 201, 640 * 256,
                                                   354 if camera <= 6272 else -354, 256))
                self.assertEqual((p.byte(HEAD + 51), p.word(HEAD + 41)),
                                 (64 if camera <= 6272 else 0, 0xE000))

    def test_material_and_type_two_allocation_are_independent(self):
        for material, full in ((12, False), (13, False), (13, True), (14, False)):
            p = isolated(self.image, 8, 2)
            p.put(HEAD + 28, 256, 2)
            p.put(HEAD + 42, 224)
            p.put(0x0B92, 0x7F0000, 3)
            p.put(0x7F0000, material)
            if full:
                for slot in range(EVENT, 0x1E08, 16):
                    p.put(slot, 1)
            action_visit(p)
            self.assertEqual(action(p), (8, 4, 60) if material == 13 else (8, 2, 0))
            self.assertEqual(p.word(HEAD + 8), 639)
            self.assertEqual(p.byte(EVENT + 10), 18 if material == 13 and not full else 0)
            if material == 13 and not full:
                self.assertEqual(p.word(EVENT + 8), 616)

    def test_aim_uses_facing_bands_and_avoids_the_exact_horizontal_row(self):
        for side in (0, 64):
            rows = set()
            for heading in range(32):
                # The game's own 32-way vectors exercise all bearing octants.
                source = 0x86EE37 + 4 * heading
                dx = int.from_bytes(asm.read(self.image, source, 2), "little", signed=True) // 4
                dy = int.from_bytes(asm.read(self.image, source + 2, 2), "little", signed=True) // 4
                p = isolated(self.image, 2, 0, side=side)
                p.put(PLAYER + 5, 6400 + dx, 2)
                p.put(PLAYER + 8, 640 - dy, 2)
                stop = (0x82C0D2 if side else 0x82C112)
                p.run(0x82BE13, stop=(stop,))
                self.assertEqual(p.pc, stop)
                rows.add(p.x // 4)
                if heading in (8, 24):
                    expected = (9 if heading == 8 else 6) if side else (22 if heading == 8 else 23)
                    self.assertEqual(p.x, 4 * expected)
            self.assertEqual(rows, {6, 7, 9, 10} if side else {22, 23, 25, 26})
        for side, dx in ((0, -128), (64, 128)):
            for y in (639, 640, 641):
                p = isolated(self.image, 2, 0, side=side)
                p.put(PLAYER + 5, 6400 + dx, 2)
                p.put(PLAYER + 8, y, 2)
                action_visit(p)
                self.assertEqual(motion(p, HEAD)[2:], (376 if side else -376, 74 if y < 640 else -74))
                self.assertEqual(action(p), (2, 1, 200))

    def test_aim_bounds_and_vertical_reversal_use_pre_motion_centers(self):
        for side, offset in ((0, -96), (64, 96)):
            for center, valid in ((6143, False), (6144, True), (6655, True), (6656, False)):
                p = isolated(self.image, 2, 1, side=side)
                p.put(HEAD + 5, center - offset, 2)
                p.put(HEAD + 54, 2)
                p.put(0x1E56, 6144, 2)
                p.put(0x1E58, 6400, 2)
                action_visit(p)
                self.assertEqual(action(p), (2, 1, 1) if valid else (4, 0, 2))
                self.assertEqual(p.byte(HEAD + 62), int(not valid))
                self.assertEqual(0x82820A in p.trace, valid)
        for y, speed, expected in ((579, 74, -74), (580, 74, 74), (679, -74, -74),
                                   (680, -74, 74), (579, -74, -74), (680, 74, 74)):
            p = isolated(self.image, 2, 1, parameter=1)
            p.put(HEAD + 8, y, 2)
            p.put(HEAD + 28, speed, 2)
            p.put(HEAD + 54, 2)
            p.put(0x1E56, 6144, 2)
            p.put(0x1E58, 6400, 2)
            p.put(0x1E5A, 500, 2)
            p.put(0x1E5C, 600, 2)
            action_visit(p)
            self.assertEqual(motion(p, HEAD)[1], y * 256 - expected)

    def test_action_two_word_countdown_and_hit_pose_including_setup_decrement(self):
        p = isolated(self.image, 2, 1)
        p.put(HEAD + 54, 256, 2)
        p.put(HEAD + 39, 0x81)
        p.put(0x1E56, 6144, 2)
        p.put(0x1E58, 6400, 2)
        for tick in range(8):
            if tick:
                p.put(HEAD + 39, 1)
            action_visit(p)
            self.assertEqual(p.word(HEAD + 54), 255 - tick)
            self.assertEqual(p.byte(HEAD + 61), 7 - tick)
            self.assertEqual(0x82C079 in p.trace, tick == 0)
            self.assertEqual(0x82C08D in p.trace, tick == 7)
            self.assertEqual(p.word(HEAD + 20), 0xBB0B if tick < 7 else 0xBAEF)

    def test_all_four_turn_rows_first_vector_held_seven_times(self):
        # A setup visit selects the vector but does not take its first step.
        for start, side, target_y, final in (
            (0, 0, 641, (1638616, 184914)), (16, 0, 639, (1638616, 142830)),
            (32, 64, 641, (1638120, 184914)), (48, 64, 639, (1638120, 142830))
        ):
            p = isolated(self.image, 4, 0, side=side)
            p.put(PLAYER + 5, 6300 if side else 6500, 2)
            p.put(PLAYER + 8, target_y, 2)
            action_visit(p)
            self.assertNotIn(0x82820A, p.trace)
            self.assertEqual(p.byte(HEAD + 56), start)
            uses = []
            for visit in range(1, 121):
                action_visit(p)
                if 0x82820A in p.trace:
                    uses.append(p.byte(HEAD + 56))
                if visit < 120:
                    entry = visit // 8
                    index = {0: 23 - entry, 16: 25 + entry, 32: 9 + entry, 48: 7 - entry}[start] % 32
                    at = 0x86EE37 + 4 * index
                    vector = tuple(int.from_bytes(asm.read(self.image, at + j, 2), "little", signed=True) // 2
                                   for j in (0, 2))
                    self.assertEqual(motion(p, HEAD)[2:], vector)
            self.assertEqual(uses, [start + i // 8 for i in range(1, 120)])
            self.assertEqual((action(p), p.byte(HEAD + 51), p.byte(HEAD + 56)),
                             ((2, 0, 8), side ^ 64, start + 15))
            self.assertEqual(motion(p, HEAD)[:2], final)

    def test_same_side_skips_turn_unless_forced_and_hp_changes_second_threshold(self):
        p = isolated(self.image, 4, 0, side=64)
        action_visit(p)
        self.assertEqual(action(p), (2, 0, 0))
        for hp, y, row in ((35, 575, 32), (35, 576, 48), (36, 576, 32)):
            p = isolated(self.image, 4, 0, side=64)
            p.put(HEAD + 8, y, 2)
            p.put(HEAD + 39, hp)
            p.put(HEAD + 62, 1)
            action_visit(p)
            self.assertEqual((p.byte(HEAD + 56), p.byte(HEAD + 62)), (row, 0))
            self.assertEqual(action(p), (4, 1, 8))


if __name__ == "__main__":
    unittest.main()
