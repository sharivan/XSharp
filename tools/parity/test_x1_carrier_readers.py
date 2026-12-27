"""X1 Bomb Been foreground scans, salvo order, slot reuse and terrain checks."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
import test_x1_stage_admission as stage_entry
from native_probe import C, M, X
from test_x1_bee_capacity import Reads


BODY = 0x0E68
CHILD = 0x1428
PLAYER = 0x0BA8
STOP = (*stage_entry.STOP, 0x808100, 0x8087A2, 0x8087B0, 0x80C43A, 0x849D07, 0x81816B)


def _require(ok, message):
    if not ok:
        raise ValueError(message)


def _signed(word):
    return (word ^ 32768) - 32768


def _slot(p, slot):
    p.d = slot
    p.p |= M | X
    p.x &= 255
    p.y &= 255


def _carrier(image, stage=0, index=57):
    rows = placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2]
    row = rows[index]
    _require((row.kind, row.selector, row.parameter) == (3, 25, 0), "Expected a Bomb Been placement")
    p = stage_entry.foreground(image, stage)
    p.run(0x80DB70, limit=7000)
    p.run(0x80DB87, limit=30000)
    # Admit the selected column in isolation. The supplied player stands 143
    # pixels below the camera top. Neither player motion nor a route is assumed.
    left = row.x // 32 * 32 - 256
    top = row.y & 0xFF00
    claims = stage_entry._right(p, rows, left, top, left + 128)
    _require(claims[0] == (index, BODY), "Unexpected carrier claim")
    p.put(0xBCF, 16)
    p.put(0xBC8, 0xA552, 2)
    p.put(0xBA6, 0x1234, 2)
    _slot(p, BODY)
    p.run(0x829F4B, stop=STOP, limit=2500)
    _require(0x829FA7 in p.trace and p.pc not in STOP and p.s == 0x1FF, "Unexpected carrier setup")
    return p


def _visit(p):
    stage_entry._clear_lists(p)
    _slot(p, 0)
    # Start before the projectile pass, stop after the ordinary event pass.
    # Keep the camera stationary. The command queue stays inside the probe.
    p.put(0x1F19, 1)
    p.put(0xB9C, (p.byte(0xB9C) + 1) & 255)
    p.run(0x80D24D, stop=(0x80D2AD, *STOP), limit=20000)
    _require(p.pc == 0x80D2AD and p.s == 0x1FF and p.trace.index(0x80D257) < p.trace.index(0x80D271),
             "Unexpected slot dispatch order")


def _row(p, age, ordinal, slot):
    if not slot:
        return [age, ordinal, 0, -1, 0, 0, 0, 0, 0]
    return [age, ordinal, slot if ordinal >= 0 else 0, p.byte(slot + 1),
            256*p.word(slot + 5) + p.byte(slot + 4), 256*p.word(slot + 8) + p.byte(slot + 7),
            _signed(p.word(slot + 26)), -_signed(p.word(slot + 28)), slot if ordinal >= 0 else 0]


def _window(layer):
    # Three support columns in an otherwise open interval. Each nonzero
    # cell is material $34 at its top and $3B in its lower rows.
    for x in range(3984, 4096, 16):
        for y in range(288, 608, 16):
            scene = layer.layout.grid[y // 256 * layer.layout.width + x // 256]
            cell = layer.map_words(scene)[y // 16 % 16 * 16 + x // 16 % 16]
            solid = (x == 3984 and 368 <= y <= 400) or (x >= 4064 and 368 <= y <= 496)
            want = (0x34 if y == 368 else 0x3B) if solid else 0
            _require(layer.materials[cell] == want, "Changed collision window")


def _layer(image, stage):
    spec = layouts.GAMES["X1"]
    source = layouts.pointer_rows(image, spec)[stage]
    return layouts.read_layer(layouts.Footprint(image), spec, source, False)


def _sample(p, rows, age, *, clear=False, observe=None):
    if age:
        _visit(p)
    shots = {}
    for slot in range(CHILD, 0x1628, 64):
        if not p.byte(slot):
            continue
        ordinal = p.byte(slot + 11) & 127
        _require(p.byte(slot + 10) == 11 and ordinal < 3 and ordinal not in shots,
                 "Unexpected projectile identity")
        shots[ordinal] = slot
    if clear and age == 187:
        _require(shots[2] == CHILD + 64 and p.byte(shots[2] + 1) == 0, "Expected pending reuse")
        p.put(shots[2] + 4, 0)
        p.put(shots[2] + 7, 0)
    if observe:
        observe(age, p, shots)
    rows.append(_row(p, age, -1, BODY))
    rows.extend(_row(p, age, i, shots.get(i)) for i in range(3))


def _prefix(image):
    _window(_layer(image, 0))
    p = _carrier(image)
    rows, seen = [], {}
    for age in range(182):
        if age in (116, 117, 140, 178):
            with Reads(p, 0x86C111, 0x86C129) as reads:
                _sample(p, rows, age)
            seen[age] = reads
        else:
            _sample(p, rows, age)
    return p, rows, seen


def _finish(initial, *, top=256, clear=False, observe=None):
    p, rows, seen = deepcopy(initial)
    p.put(0x1E50, top, 2)
    p.put(0x1E6C, top, 2)
    for age in range(182, 295):
        if age in (188, 198, 208, 254, 274, 284):
            with Reads(p, 0x86C111, 0x86C129) as reads:
                _sample(p, rows, age, clear=clear, observe=observe)
            seen[age] = reads
        else:
            _sample(p, rows, age, clear=clear, observe=observe)
    return rows, seen


def salvo_trace(image, *, top=256, clear=False):
    """Age zero ends at the carrier's initial dispatch at (4192,286).

    The camera stays at (3936,256) unless an artificial shift is selected for
    visit 182. The clear control resets only the third pending child's coordinate
    fractions at birth, after the two integer stores.
    """
    return _finish(_prefix(image), top=top, clear=clear)[0]


def _overlap(p, slot, dx, dy):
    saved = p.d, p.p, p.x, p.y, p.a, p.word(0xBAD), p.word(0xBB0)
    p.d, p.x, p.p = slot, PLAYER, M
    p.put(0xBAD, p.word(slot + 5) + dx, 2)
    p.put(0xBB0, p.word(slot + 8) + dy, 2)
    p.run(0x849C0E, stop=STOP, limit=3000)
    _require(p.pc not in STOP and p.d == slot and p.x == PLAYER, "Unexpected overlap exit")
    hit = bool(p.p & C)
    p.d, p.p, p.x, p.y, p.a, x, y = saved
    p.put(0xBAD, x, 2)
    p.put(0xBB0, y, 2)
    return hit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class CarrierReaders(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_type_19_all_ten_right_edge_claims_and_stage_specific_limits(self):
        for stage, indices, limits in ((0, (57, 60, 64, 67, 71, 72), (3968, 4832)),
                                       (8, (2, 5, 8, 10), (0, 1440))):
            for index in indices:
                p = _carrier(self.image, stage, index)
                self.assertEqual((p.word(BODY + 32), p.word(BODY + 26), p.byte(BODY + 58)),
                                 (0xCAFA, 0xFEC0, 0 if stage == 0 else 2))
                self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 56)), (2, 90))
                # Independent boundary controls on the stage selector established above.
                for x in (*limits, limits[0] + 1, limits[1] + 1):
                    q = deepcopy(p)
                    q.put(BODY + 5, x, 2)
                    q.put(BODY + 53, 8)
                    _slot(q, BODY)
                    with Reads(q, 0x86CAFE, 0x86CB06) as seen:
                        q.run(0x82A0B5)
                    start = 0x86CAFE + q.byte(BODY + 58)
                    expected = [start, start + 1]
                    if x <= limits[1]:
                        expected.extend((start + 4, start + 5))
                    self.assertEqual([at for _, at in seen], expected)
                    leave = not limits[0] < x <= limits[1]
                    self.assertEqual((q.byte(BODY + 1), _signed(q.word(BODY + 26)), q.word(BODY + 28)),
                                     (10, 0, 256) if leave else (2, -320, 0))
                    self.assertEqual((q.byte(BODY + 53), q.byte(BODY + 56)), (8, 90))

    def test_three_rectangle_stores_from_original_body_and_its_own_child(self):
        p = _carrier(self.image)
        self.assertEqual(p.word(BODY + 0x20), 0xCAFA)
        self.assertTrue(_overlap(p, BODY, 13, 26))
        self.assertFalse(_overlap(p, BODY, 14, 26))
        # Prime the real allocation path at the first salvo. The projectile
        # is still above an empty cell, unlike a normal planted bomb.
        for offset, value in ((1, 6), (2, 0), (0x35, 1), (0x39, 0x80)):
            p.put(BODY + offset, value)
        _slot(p, BODY)
        p.run(0x829F4B, stop=STOP)
        self.assertIn(0x82A043, p.trace)
        _slot(p, CHILD)
        p.run(0x828C4C, stop=STOP)
        self.assertEqual(p.word(CHILD + 0x20), 0xC111)
        self.assertTrue(_overlap(p, CHILD, -11, 23))
        self.assertFalse(_overlap(p, CHILD, -11, 24))
        p.put(CHILD + 1, 4)
        p.put(CHILD + 56, 40)
        _slot(p, CHILD)
        p.run(0x828C4C, stop=STOP)
        self.assertIn(0x828D8A, p.trace)
        self.assertEqual((p.byte(CHILD + 1), p.byte(CHILD + 56), p.word(CHILD + 32)), (8, 40, 0xC11B))
        self.assertTrue(_overlap(p, CHILD, 16, 25))
        self.assertFalse(_overlap(p, CHILD, 16, 26))

    def test_saturation_stops_the_salvo_without_recharging_or_reserving_a_child(self):
        for available in (0, 1, 2, 3):
            p = _carrier(self.image)
            p.put(BODY + 1, 6)
            p.put(BODY + 53, 1)
            p.put(BODY + 57, 0x80)
            for i in range(8 - available):
                p.put(CHILD + i*64, 1)
            requested = []
            for age in range(1, 75):
                stage_entry._clear_lists(p)
                _slot(p, BODY)
                p.run(0x829F4B, stop=STOP)
                if 0x828358 in p.trace:
                    requested.append(age)
                if p.byte(BODY + 1) == 8:
                    break
            self.assertEqual(requested, [1, 25, 73][:available+1])
            self.assertEqual((p.byte(BODY + 56), p.byte(BODY + 2)), (8, min(available, 2)))
            self.assertEqual([p.byte(CHILD + i*64 + 11) for i in range(8-available, 8)],
                             list(range(128, 128 + available)))

    def test_all_materials_referenced_by_both_foregrounds_are_already_six_bit(self):
        for stage, count, high in ((0, 605, 59), (8, 598, 61)):
            layer = _layer(self.image, stage)
            used = {v for block in layer.blocks.values() for v in block}
            self.assertEqual(used, set(layer.materials))
            self.assertEqual((len(used), max(layer.materials.values())), (count, high))
            self.assertTrue(all((v & 63) == v for v in layer.materials.values()))

    def test_salvo_reads_projectile_speed_terrain_offsets_and_both_fuse_paths(self):
        # Age zero is the event's first body dispatch. X and Y below are
        # signed in 1/256 pixels with screen right and down positive.
        initial = _prefix(self.image)
        cuts = {}

        def sample(age, p, slots):
            if age in (185, 187, 188):
                address = CHILD + 64
                cuts[age] = (slots.get(2), p.byte(address), p.byte(address + 4), p.byte(address + 7),
                             p.word(address + 26), p.word(address + 28))
                if age == 185:
                    self.assertIn(0x8283A3, p.trace)
                elif age == 187:
                    self.assertIn(0x82A043, p.trace)

        rows, seen = _finish(initial, observe=sample)
        for age, offset in ((116, 0), (140, 2), (188, 4)):
            self.assertEqual([addr for pc, addr in seen[age] if pc == 0x828C7D],
                             [0x86C11F + offset, 0x86C120 + offset])
        # The terrain reader uses +5..9 of $C111. Comparator reads of +0..3
        # are independently covered. No use of byte four is assumed.
        left = {(0x8492BB, 0x86C116), (0x8492CA, 0x86C118), (0x8492D5, 0x86C117),
                (0x8492E5, 0x86C119), (0x8492E9, 0x86C11A)}
        self.assertLessEqual(left, set(seen[117]))
        self.assertEqual(asm.read(self.image, 0x86C116, 5), bytes((0, 2, 4, 4, 3)))
        for reader, ages in ((0x828D0B, (178, 198, 208)), (0x828D4A, (254, 274, 284))):
            for index, age in enumerate(ages, 1):
                self.assertEqual([addr for pc, addr in seen[age] if pc == reader], [0x86C125 + index])
        for reads in seen.values():
            self.assertTrue({0x86C115, 0x86C125}.isdisjoint(addr for _, addr in reads))

        self.assertEqual(cuts[185], (None, 0, 128, 192, 0xFE80, 0xF4C0))
        self.assertEqual(cuts[187], (0x1468, 1, 128, 192, 0xFE80, 0xF4C0))
        self.assertEqual(cuts[188], (0x1468, 1, 128, 192, 0xFD00, 0))
        paths = (
            ((0, 2), (90, 4), (114, 6), (187, 8), (203, 2), (292, 10)),
            ((0, -1), (115, 0), (116, 2), (138, 4), (218, 8), (260, -1)),
            ((0, -1), (139, 0), (140, 2), (185, -1)),
            ((0, -1), (187, 0), (188, 2), (214, 6), (294, 8)),
        )
        for index, transitions in enumerate(paths):
            phases = [r[3] for r in rows[index::4]]
            self.assertEqual(tuple((age, phase) for age, phase in enumerate(phases)
                                   if age == 0 or phase != phases[age - 1]), transitions)
        self.assertEqual(rows[138*4+1][4:8], [4068*256, 361*256+64, -128, 1408])
        self.assertEqual(rows[187*4+3][4:8], [4079*256+128, 296*256+192, -384, 2880])
        self.assertEqual(rows[214*4+3][4:8], [4004*256+128, 384*256+128, -768, 1664])
        clean, _ = _finish(initial, clear=True)
        self.assertEqual(clean[214*4+3][4:8], [4004*256, 383*256+192, -768, 1664])
        self.assertEqual([r[:4] for r in clean], [r[:4] for r in rows])

    def test_second_child_exit_at_each_edge_of_the_same_visit_replacement_window(self):
        # Sensitivity controls. No natural camera input is claimed to set
        # these positions. The second bomb reaches y=566.25 and then y=578.
        initial = _prefix(self.image)
        for top, exit_age, address, fraction in ((278, 186, 0x1468, 0), (279, 187, 0x1468, 128),
                                                (290, 187, 0x1468, 128), (291, 188, 0x14A8, 0)):
            with self.subTest(top=top):
                def observe(age, p, slots):
                    if age == 187 and exit_age == 187:
                        self.assertLess(p.trace.index(0x8283A3), p.trace.index(0x82A043))
                        self.assertEqual(slots[2], 0x1468)
                        self.assertNotIn(1, slots)

                rows, _ = _finish(initial, top=top, observe=observe)
                self.assertEqual(next(r[0] for r in rows if r[0] >= 140 and r[1] == 1 and r[3] == -1),
                                 exit_age)
                self.assertEqual(rows[187*4+3][2:5], [address, 0, 4079*256+fraction])
                self.assertEqual(rows[214*4+3][2:5], [address, 6, 4004*256+fraction])
                if top == 291:
                    self.assertEqual([rows[t*4+2][5] for t in (186, 187)], [566*256+64, 578*256])


if __name__ == "__main__":
    unittest.main()
