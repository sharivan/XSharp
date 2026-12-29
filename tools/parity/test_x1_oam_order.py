"""ENG-20261229-07. X1 selector, OAM and publication controls without a graphics device."""
from itertools import product
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_obj_order as common
import native_x1_oam_order as order
import native_x1_stage_composition as stages
from native_x1_road_pair import FIXED, WHEELS, SHELL, OTHER, UPPER, fixture, fresh, install, scan, silhouette


class PriorityTests(unittest.TestCase):
    def test_all_mode_09_opaque_background_combinations(self):
        for priority in range(4):
            entry = common.Entry(9, 2, 3, 0, priority << 4, 8)
            for bits in product((None, False, True), repeat=3):
                active = {i: val for i, val in enumerate(bits, 1) if val is not None}
                layers = {f"BG{k}{'H' if high else 'L'}" for k, high in active.items()}
                self.assertEqual(order.mode1_high_bg3(priority, layers),
                                 common.mode1_winner(9, entry, active))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Needs X1 USA 1.0")
class PackingTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = stages.asm.load_game("X1")

    def test_all_six_groups_and_middle_records(self):
        p = fresh(self.image, grounded=False)
        selectors = (6, 2, 10, 0x80, 0, 4, 8, 0xFF)
        slots = tuple(0xE68 + i * 64 for i in range(len(selectors)))
        # Keep geometry identical to distinguish the owner by CPU provenance.
        # The fixed records have only 32 bytes each.
        for d, selector in zip(slots + FIXED, selectors + (0,) * 4, strict=True):
            for k, value in enumerate(fixture()[WHEELS][:26]):
                p.put(d + k, value)
            p.put(d + 0x12, selector)
            p.put(d + 14, 0x81)
        order.submit(p, slots)
        packed = order.pack(p)
        a, b, c, d, e, f, g, h = slots
        self.assertEqual(packed.queues, ((c, d, h), (e,), (b,), (f,), (a,), (g,)))
        self.assertEqual(packed.consumed, (c, d, h, e, b, *FIXED, f, a, g))
        self.assertEqual((packed.prefix, packed.count, packed.capacity), (16, 124, False))
        self.assertEqual([part.piece for part in packed.accepted], list(range(9)) * 12)
        order.cross_check(p, packed)

    def test_capacity_and_last_partial_actor(self):
        p = fresh(self.image)
        install(p)
        order.submit(p, (WHEELS,) * 33)
        self.assertEqual((p.byte(0xEB), p.byte(WHEELS + 14)), (32, 0x81))
        packed = order.pack(p, full=True)
        self.assertEqual((packed.prefix, packed.count, packed.capacity), (16, 128, True))
        self.assertEqual(packed.consumed, (WHEELS,) * 13)
        self.assertEqual([row.piece for row in packed.accepted], list(range(9)) * 12 + list(range(4)))
        self.assertEqual(order.publish(p), (0, 4, None, 0x700, 544))

    def test_nmi_publication_has_a_separate_gate(self):
        p = fresh(self.image)
        install(p)
        scan(p)
        packed = order.pack(p)
        self.assertEqual(packed.consumed, (SHELL, WHEELS))
        for scheduler, irq in product((0, 255), repeat=2):
            self.assertEqual(order.display_request(p, scheduler, irq), not (scheduler or irq))
        self.assertEqual(order.publish(p), (0, 4, None, 0x700, 544))

    def test_shell_stays_packed_on_the_timeout_visit(self):
        p = fresh(self.image)
        install(p)
        for tick in range(1, 29):
            scan(p)
            self.assertEqual((p.word(WHEELS + 5), p.word(WHEELS + 8), p.byte(WHEELS + 7)),
                             (6979, 435, 240))
            self.assertEqual(p.byte(WHEELS + 39) & 127, 3 if tick < 28 else 0)
            self.assertEqual((p.byte(WHEELS + 1), p.byte(SHELL + 1)),
                             (6, 6) if tick < 28 else (8, 8))
            self.assertEqual(p.byte(SHELL + 0x17) & 127, 2 + ((tick - 1) // 2) % 2)
            packed = order.pack(p)
            self.assertEqual((packed.consumed, packed.count), ((SHELL, WHEELS), 35))
            order.cross_check(p, packed)
        self.assertTrue(order.display_request(p))

    def test_accepted_clipped_rejected_and_readmitted(self):
        p = fresh(self.image)
        install(p)
        previous = 0
        for left, pose, count, clipped in ((0, 2, 35, 0), (99, 2, 18, 17), (100, 3, 16, 0), (0, 3, 35, 0)):
            p.put(0x1E4D, 6912 + left, 2)
            scan(p)
            self.assertEqual(p.byte(SHELL + 0x17) & 127, pose)
            packed = order.pack(p)
            order.cross_check(p, packed)
            self.assertEqual(packed.previous, previous)
            self.assertEqual((packed.count, packed.clipped), (count, clipped))
            previous = packed.count
            self.assertEqual(packed.consumed, () if left == 100 else (SHELL, WHEELS))
            self.assertEqual([p.byte(d + 14) for d in (WHEELS, SHELL)], [0 if left == 100 else 0x81] * 2)
            self.assertTrue(all(p.byte(0x701 + 4 * i) == 224 for i in range(packed.count, 128)))
            self.assertTrue(order.display_request(p))


# Summary fields are the count of covered coordinates, cross-owner overlaps,
# different colors under the alternate order and the first differing point
# with native winner and alternate OAM indices, in raster order.
SINGLE = {
    (True, 3): (953, 130, 75, (41, 175), 22, 31),
    (True, 2): (939, 130, 75, (41, 175), 22, 31),
    (False, 3): (953, 130, 75, (92, 175), 22, 31),
    (False, 2): (939, 130, 75, (92, 175), 22, 31),
}
DUAL = {
    (True, 3): (1322, 676, 360, (67, 175), 16, 38),
    (True, 2): (1296, 674, 362, (68, 174), 16, 37),
    (False, 3): (1256, 650, 414, (55, 173), 18, 41),
    (False, 2): (1234, 644, 408, (56, 174), 18, 41),
}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Needs X1 USA 1.0")
class OpaqueOrderTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = stages.asm.load_game("X1")
        cls.resource = order.ObjResource(cls.image, 0, 7, 0x1D)
        cls.vram = cls.resource.vram()

    def test_original_column_claims_select_groups_independently_of_slot_order(self):
        import native_layouts as layouts
        from test_x1_bank81_effects import foreground
        from test_x1_stage_admission import _right

        events = stages.placements.decode_directory(self.image, stages.placements.DIRECTORIES["X1"])[0][2]
        low = 0x0E68
        for reverse in (False, True):
            p = foreground(self.image, 0)
            p.put(0x0B95, layouts.pointer_rows(self.image, layouts.GAMES["X1"])[0][3], 3)
            p.run(0x80DB70, limit=7000)
            p.run(0x80DB87, limit=30000)
            self.resource.seed(p)
            p.run(0x808A4F)
            p.put(0xBCF, 16)
            p.put(0xC32, 1)
            p.put(0x1F9A, 16)
            p.put(0x1F12, 4)
            p.put(0xBA6, 0x1234, 2)
            first, second = (WHEELS, low) if reverse else (low, WHEELS)
            for event, target in ((81, first), (82, second)):
                if reverse:
                    # Control only the two lower reservations, then free
                    # both for event 82. Neither has an enemy handler.
                    for slot in (low, low + 64):
                        p.put(slot, int(event == 81), 2)
                row = events[event]
                self.assertEqual((row.selector, row.x, row.y), (0x11, 5880 if event == 81 else 6000, 388))
                left = row.column * 32 - 256
                self.assertEqual(_right(p, events, left, 256, row.x - 128), [(event, target)])
                if reverse and event == 81:
                    # The allocator tests a word. Byte zero alone controls
                    # dispatch in the regular actor pass.
                    for slot in (low, low + 64):
                        p.put(slot, 0x100, 2)
                p.put(0xBB0, 288, 2)
                for age in range(3):
                    scan(p)
                    if age == 0:
                        self.assertIn(0x81D5F1, p.trace)
                        self.assertIn(0x81D60F if event == 81 else 0x81D60B, p.trace)
                        self.assertIn(0x81D6A3, p.trace)
                    self.assertEqual((p.word(target + 0x33), p.word(target + 64 + 0x33)),
                                     (target + 64, target))
                    self.assertEqual((p.byte(target + 0x12), p.byte(target + 64 + 0x12)),
                                     (6, 4) if event == 81 else (2, 0))
                    packed = order.pack(p)
                    expected = (first + 64, first)
                    if event == 82:
                        expected = (second + 64, second, *expected)
                    self.assertEqual(packed.consumed, expected)
                    self.assertEqual(packed.count, 22 if event == 81 else (58, 58, 54)[age])
                    if age == 0:
                        self.assertEqual([len(packed.parts(d)) for d in expected],
                                         [5, 1] if event == 81 else [6, 2, 25, 9])
                    order.cross_check(p, packed)
                    self.assertTrue(order.display_request(p))

    def compare(self, p, packed, back_to_front):
        memory = order.cross_check(p, packed)
        entries = common.unpack(memory)
        planes = self.resource.owners(p, packed)
        native, projected, overlap = {}, {}, set()
        for owner, plane in planes.items():
            self.assertEqual({point: color for point, (_, color) in plane.items()}, silhouette(p, owner))
            overlap.update(native.keys() & plane.keys())
            for point, sample in plane.items():
                native.setdefault(point, sample)
        self.assertCountEqual(planes, back_to_front)
        for owner in back_to_front:
            projected.update(planes[owner])
        for line in {point[1] for point in native}:
            load = common.row_budget(entries, line)
            self.assertEqual(load, order.line_load(p, line))
            self.assertLessEqual(load[0], 32)
            self.assertLessEqual(load[1], 34)
        changed = sorted((xy for xy in native if native[xy][1] != projected[xy][1]),
                         key=lambda xy: xy[::-1])
        if not changed:
            return len(native), len(overlap), 0
        point = changed[0]
        winner, color = native[point]
        other = projected[point][0]
        samples = common.samples(memory, self.vram, *point)
        self.assertEqual(samples[0][0].slot, winner.index)
        self.assertIn(other.index, [obj.slot for obj, _ in samples[1:]])
        word = p.word(0x300 + 2 * samples[0][1])
        self.assertEqual(tuple((word >> (5 * k)) & 31 for k in range(3)), color)
        return len(native), len(overlap), len(changed), point, winner.index, other.index

    def test_wheels_before_shell_in_the_scan_after_shell_in_oam(self):
        for right in (True, False):
            p = fresh(self.image, self.resource)
            self.assertEqual((p.word(0x86A604), p.byte(0x7F821D), p.byte(0x7F831D)), (0x1D1F, 0, 0x29))
            install(p, right=right)
            for tick, pose in enumerate((3, 2)):
                if tick:
                    scan(p)
                    self.assertLess(p.trace.index(0x81D5BC), p.trace.index(0x81DCD0))
                    self.assertLess(p.trace.index(0x81DCD0), p.trace.index(0x81DD09))
                else:
                    order.submit(p, (WHEELS, SHELL))
                packed = order.pack(p)
                self.assertEqual(packed.queues, ((), (), (), (SHELL,), (WHEELS,), ()))
                self.assertEqual(packed.consumed, (SHELL, WHEELS))
                self.assertEqual([p.byte(d + 0x17) & 127 for d in packed.consumed], [pose, 14])
                self.assertEqual([part.owner for part in packed.accepted], [SHELL] * 10 + [WHEELS] * 9)
                self.assertEqual({(part.priority, part.palette) for part in packed.accepted}, {(2, 4)})
                self.assertEqual(self.compare(p, packed, (SHELL, WHEELS)), SINGLE[right, pose])
                self.assertTrue(order.display_request(p))

    def test_tie_and_object_versus_map_priority_are_independent(self):
        for reverse in (False, True):
            p = fresh(self.image, self.resource)
            install(p)
            p.put(SHELL + 0x12, 6)
            p.put(WHEELS + 0x11, 0x49)  # OBJ0
            p.put(SHELL + 0x11, 0x79)   # OBJ3
            slots = (SHELL, WHEELS) if reverse else (WHEELS, SHELL)
            order.submit(p, slots)
            packed = order.pack(p)
            self.assertEqual(packed.queues[4], slots)
            self.assertEqual(packed.consumed, slots)
            memory = order.cross_check(p, packed)
            hits = common.samples(memory, self.vram, 41, 175)
            self.assertEqual(len(hits), 2)
            expected = (3, 0) if reverse else (0, 3)
            self.assertEqual(tuple(entry.priority for entry, _ in hits), expected)
            self.assertEqual(common.mode1_winner(9, hits[0][0], {1: False}), "OBJ3" if reverse else "BG1L")
            self.assertEqual(common.mode1_winner(9, hits[0][0], {3: True}), "BG3H")
            self.assertTrue(order.display_request(p))

    def test_two_pairs_identical_geometry_exchanged_selectors(self):
        ids = (WHEELS, SHELL, OTHER, UPPER)
        for right, front in product((True, False), repeat=2):
            p = fresh(self.image, self.resource)
            install(p, right=right, front=front)
            install(p, OTHER, right=not right, shift=16, front=not front)
            for tick, pose in enumerate((3, 2)):
                if tick:
                    scan(p)
                else:
                    order.submit(p, ids)
                packed = order.pack(p)
                expected = (SHELL, WHEELS, UPPER, OTHER) if front else ids[::-1]
                self.assertEqual(packed.consumed, expected)
                self.assertEqual(packed.count, 54)
                self.assertEqual({part.priority for part in packed.accepted}, {2})
                summary = DUAL[right, pose]
                self.assertEqual(self.compare(p, packed, ids), summary if front else (*summary[:2], 0))
                self.assertTrue(order.display_request(p))


if __name__ == "__main__":
    unittest.main()
