"""X3 USA recovery placements, static foreground support and scripted state changes."""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from native_probe import Probe


ITEM = 0x1518


def foreground(image, stage, row_index):
    """Use both foreground buffers checked against the native loader by native_layouts."""
    spec = layouts.GAMES["X3"]
    row = layouts.pointer_rows(image, spec)[row_index]
    layer = layouts.read_layer(layouts.Footprint(image), spec, row, False, descriptors=False)
    p = Probe(image, db=6)
    for index, value in enumerate(layer.layout.grid):
        y, x = divmod(index, layer.layout.width)
        p.put(0x7EE800 + y * 32 + x, value)
    for index, value in enumerate(layer.expanded()):
        p.put(spec.map_base + index, value)
    p.put(0x09C2, row[4], 3)
    p.put(0x09C5, row[3], 3)
    p.put(0x1FAE, stage)
    return p


def place(p, event):
    p.put(ITEM, 1)
    p.put(ITEM + 5, event.x, 2)
    p.put(ITEM + 8, event.y, 2)
    p.put(ITEM + 10, event.selector | (event.parameter << 8), 2)
    p.put(0x1E5D, event.x - 128, 2)
    p.put(0x1E60, event.y - 112, 2)
    return p


def visit(p):
    p.d = ITEM
    for a in (0xE8, 0xE9, 0xEA, 0xA4):
        p.put(a, 0)
    p.run(0x00DAF0, limit=4000)
    phase = p.byte(ITEM + 2)
    return dict(x=p.word(ITEM + 5) * 256 + p.byte(ITEM + 4),
                y=p.word(ITEM + 8) * 256 + p.byte(ITEM + 7),
                vx=(p.word(ITEM + 26) ^ 32768) - 32768, vy=32768 - (p.word(ITEM + 28) ^ 32768),
                phase=phase, step=p.byte(ITEM + 3), visible=int(bool(p.byte(ITEM + 14) & 128)),
                floor=int(bool(p.byte(ITEM + 43) & 4)), collected=int(phase == 6),
                remaining=p.byte(ITEM + 38), animated=int(0x04B94A in p.trace))


def pickup_traces(image, *, alternate=False):
    """One ordinary item dispatch per visit. Report X and Y in right/down positive subpixels.

    Keep two further visits after the first dispatch changing the action to four.
    A centered camera and original static foreground are supplied, with no player.
    Set alternate for just the two event stages with a weapon-dependent layout.
    """
    traces = []
    streams = placements.decode_directory(image, placements.DIRECTORIES["X3"])
    for stage, (_, _, events) in enumerate(streams[:15]):
        if alternate and stage not in (2, 3):
            continue
        row = layouts.VARIANTS[stage] if alternate else stage
        base = None
        for event in events:
            if event.kind != 0 or event.selector not in (1, 2):
                continue
            if base is None:
                base = foreground(image, stage, row)
            p = place(deepcopy(base), event)
            visits = []
            arrival = None
            for tick in range(1, 65):
                state = visit(p)
                visits.append(state)
                if state["phase"] == 4 and arrival is None:
                    arrival = tick
                if arrival is not None and tick == arrival + 2:
                    break
            else:
                raise AssertionError((stage, event.index, event.selector, event.x, event.y, visits[-1]))
            traces.append(dict(stage=stage, index=event.index, selector=event.selector, parameter=event.parameter,
                               x=event.x, y=event.y, visits=visits))
    return traces


def admit_column(p, event):
    """Move the camera right by one pixel over a column boundary. Keep camera Y fixed."""
    x, y = (event.x & ~31) - 256, event.y - 112
    for address, value in ((0x1E5D, x), (0x1E7A, x - 1), (0x1E60, y), (0x1E7C, y)):
        p.put(address, value, 2)
    p.run(0x00DE3A, limit=2500)
    if p.trace.count(0x00DED3) != 1 or 0x02D83F not in p.trace:
        raise ValueError("Expected a single column check and an item allocator")


def item_pass(p):
    for a in (0xE8, 0xE9, 0xEA, 0xA4):
        p.put(a, 0)
    p.run(0x00D9BE, stop=(0x00D9CB,), limit=5000)
    if p.pc != 0x00D9CB:
        raise ValueError("Expected the boundary after the item pass")


def paired_recoveries(image):
    """Two stage 3 pairs in ROM order. Visit one starts after fourteen player-free item passes.

    Supply a standing player at (4560, event.y), HP 8/16, selection offset 2 and
    its owned empty energy word $4000. Camera X is 4288, Y event.y minus 112.
    Return raw words and point values after each item pass. The lock byte is
    sampled at exit. lock_writes retains the temporary release on visit 34.
    Each slot tuple is (status, mode, action, step, remaining, budget).
    """
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[3][2]
    base = foreground(image, 3, 3)
    base.run(0x00DD75, limit=50000)
    base.trace.clear()
    base.writes.clear()
    result = []
    for first in (76, 79):
        p = deepcopy(base)
        pair = events[first:first + 2]
        admit_column(p, pair[0])
        slots = (ITEM, ITEM + 48)
        for address, event in zip(slots, pair):
            marker = 0xFA02 + 5 * event.index
            if ((p.byte(address + 10), p.word(address + 5), p.word(address + 8), p.word(address + 12)) !=
                    (event.selector, event.x, event.y, marker) or p.byte(0x7E0000 | marker) != 1):
                raise ValueError("Incorrect admission order or placement marker")
        for _ in range(14):
            item_pass(p)
        if any(p.word(a + 2) != 0x0104 for a in slots):
            raise ValueError("Expected two resting items")
        for address, value in ((0x09FF, 8), (0x1FD2, 16), (0x0A0B, 2)):
            p.put(address, value)
        for address, value in ((0x09DD, 4560), (0x09E0, pair[0].y), (0x09F8, 0xB404), (0x1FBB, 0x4000)):
            p.put(address, value, 2)
        visits = []
        for t in range(1, 69):
            item_pass(p)
            if t == 34 and not (p.trace.index(0x04D130) < p.trace.index(0x00DAAC) < p.trace.index(0x04D0E8)):
                raise ValueError("Expected cleanup, normal dispatch, then new hold in one pass")
            visits.append(dict(
                visit=t, hp_raw=p.byte(0x09FF), hp=p.byte(0x09FF) & 127,
                energy_raw=p.word(0x1FBB), energy=(p.word(0x1FBB) & 0x3FFF) // 256,
                lock=p.byte(0x1F28), latch=p.byte(0x1F4F),
                lock_writes=tuple(value for address, value in p.writes if address & 0xFFFF == 0x1F28),
                contact=1 if 0x01D53E in p.trace else 2 if 0x01D82D in p.trace else 0,
                alternate=int(0x00DAC2 in p.trace), resubmitted=int(0x00DAD9 in p.trace),
                slots=tuple(tuple(p.byte(a + off) for off in (0, 1, 2, 3, 38, 39)) for a in slots)))
        result.append(dict(stage=3, indices=tuple(event.index for event in pair),
                           selectors=tuple(event.selector for event in pair),
                           player_x=4560, player_y=pair[0].y, visits=visits))
    return result


def conveyor_cycles(image):
    """Repeat stage 4 event 27 over its original belt using the same vacant slot.

    Admit by a rightward 1471 to 1472 camera crossing with camera Y=822.
    Hold the camera there through each retirement. Supply the same crossing
    again without resetting the event table, foreground or slot contents.
    """
    event = placements.decode_directory(image, placements.DIRECTORIES["X3"])[4][2][27]
    p = foreground(image, 4, 4)
    p.run(0x00DD75, limit=50000)
    cycles = []
    for _ in range(2):
        admit_column(p, event)
        if (event.address, event.x, event.y, p.word(ITEM + 12)) != (0x3CDD58, 1736, 934, 0xFA89):
            raise ValueError("Unexpected source or WRAM link")
        rows = []
        for t in range(1, 170):
            row = visit(p)
            row.update(visit=t, marker=p.byte(0x7EFA89), status=p.byte(ITEM),
                       belt=int(0x04C938 in p.trace), rearmed=int(0x02D917 in p.trace))
            rows.append(row)
            if not p.byte(ITEM):
                break
        else:
            raise AssertionError("The belt drop did not retire")
        cycles.append(rows)
    return cycles


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Bank01Pickups(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_all_recovery_placements_and_weapon_dependent_foregrounds(self):
        normal = pickup_traces(self.image)
        self.assertEqual(Counter((r["selector"], r["parameter"]) for r in normal), {(1, 128): 9, (2, 128): 45})
        histogram = Counter()
        for r in normal:
            with self.subTest(stage=r["stage"], index=r["index"]):
                rows = r["visits"]
                x, y = r["x"] * 256, r["y"] * 256
                self.assertFalse(any(q["vx"] or q["collected"] for q in rows))
                # The stage 4 conveyor moves the origin independently of the X speed word.
                conveyor = (r["stage"], r["index"]) == (4, 27)
                self.assertEqual([q["x"] - x for q in rows],
                                 [0] * 8 + [-128, -256, -384, -512] if conveyor else [0] * len(rows))
                self.assertEqual([q["phase"] for q in rows[:3]], [0, 0, 2])
                self.assertEqual([q["visible"] for q in rows[:3]], [1, 0, 1])
                self.assertEqual([q["y"] for q in rows[:3]], [y, y, y + 55])
                self.assertFalse(any(q["vy"] for q in rows[:3]))
                self.assertEqual([q["phase"] for q in rows[-4:]], [2, 4, 4, 4])
                self.assertEqual([q["floor"] for q in rows[-4:]], [1] * 4)
                self.assertEqual([q["remaining"] for q in rows[-4:]], [255, 240, 240, 240])
                self.assertEqual([q["animated"] for q in rows[-4:]], [int(r["selector"] == 1)] * 2 + [1, 1])
                self.assertEqual(rows[-3]["step"], int(r["selector"] == 1))
                for q in rows[-3:]:
                    self.assertEqual((q["y"], q["vy"]), (rows[-3]["y"], (len(rows) - 5) * 55))
                histogram[len(rows) - 2, rows[-3]["y"] - y] += 1
        self.assertEqual(histogram, {(5, -1572): 2, (5, -548): 3, (8, 368): 33,
                                     (10, 827): 3, (11, 1523): 12, (14, 2405): 1})
        variants = pickup_traces(self.image, alternate=True)
        self.assertEqual(len(variants), 13)
        self.assertEqual(variants, [r for r in normal if r["stage"] in (2, 3)])

    def test_both_contact_orders_switch_slots_within_the_cleanup_pass(self):
        cases = paired_recoveries(self.image)
        self.assertEqual([(s["indices"], s["selectors"], s["player_y"]) for s in cases],
                         [((76, 77), (1, 2), 1732), ((79, 80), (2, 1), 2244)])
        for case in cases:
            first, second = case["selectors"]
            for row in case["visits"]:
                t = row["visit"]
                early, late = min((t - 1) // 4, 8), min(8, max(0, (t - 34) // 4))
                ammo, health = (early, late) if first == 1 else (late, early)
                self.assertEqual((row["hp"], row["energy"]), (8 + health, ammo))
                self.assertEqual(row["hp_raw"], 8 + health + (128 if health else 0))
                self.assertEqual(row["energy_raw"], 0xC000 + 256 * ammo if ammo else 0x4000)
                self.assertEqual(row["contact"], {1: first, 34: second}.get(t, 0))
                self.assertEqual(row["lock_writes"], {1: (1,), 34: (0, 1), 67: (0,)}.get(t, ()))
                self.assertEqual((row["lock"], row["latch"]), (1, 127) if t < 67 else (0, 0))
                self.assertEqual(row["alternate"], int(2 <= t <= 67))
                self.assertEqual(row["resubmitted"], int(t <= 33))
                slot_a, slot_b = row["slots"]
                if t == 34:
                    self.assertEqual((slot_a, slot_b), ((1, 4, 6, 4, 4, 0), (129, 2, 6, 2, 4, 8)))
                if t == 68:
                    self.assertEqual((slot_a[:4], slot_b[:4]), ((0, 0, 0, 0),) * 2)

    def test_stage_four_belt_rearm_and_second_use_of_the_same_slot(self):
        cycles = conveyor_cycles(self.image)
        self.assertEqual([len(rows) for rows in cycles], [148, 149])
        for cycle, rows in enumerate(cycles):
            self.assertEqual([q["marker"] for q in rows], [1] * (147 + cycle) + [0])
            self.assertEqual([q["visit"] for q in rows if q["belt"]], list(range(9, 102 + cycle)))
            self.assertFalse(any(q["vx"] for q in rows))
            self.assertEqual([q["vy"] for q in rows[:3]], [1280 if cycle else 0, 0, 0])
            self.assertEqual((rows[0]["x"] - 1736 * 256, rows[0]["y"] - 934 * 256), (128 * cycle, 50 * cycle))
            self.assertEqual((rows[8]["phase"], rows[8]["floor"], rows[8]["vy"]), (2, 1, 330))
            self.assertEqual((rows[9]["phase"], rows[9]["step"], rows[9]["vy"]), (4, 0, 385))
            airborne = rows[101 + cycle]
            self.assertEqual((airborne["phase"], airborne["step"], airborne["floor"], airborne["vy"]), (2, 1, 0, 0))
            self.assertEqual((airborne["x"] - 1736 * 256, airborne["y"] - 934 * 256), (-11904, 827 + cycle * 50))
            self.assertEqual([q["vy"] for q in rows[102 + cycle:126 + cycle]], [55 * n for n in range(1, 24)] + [1280])
            self.assertEqual((rows[-1]["rearmed"], rows[-1]["status"], rows[-1]["y"] - 934 * 256),
                             (1, 0, 45362 + cycle * 50))

    def test_placed_health_rising_ceiling_and_first_admitted_player_contact(self):
        event = placements.decode_directory(self.image, placements.DIRECTORIES["X3"])[0][2][24]
        base = place(foreground(self.image, 0, 0), event)
        for a, v in ((0x09DD, event.x), (0x09E0, event.y), (0x09F8, 0xB404)):
            base.put(a, v, 2)
        base.put(0x09FF, 8)
        base.put(0x1FD2, 16)
        for _ in range(2):
            visit(base)
            self.assertNotIn(0x04CC5C, base.trace)
        for ceiling in (0, 8):
            p = deepcopy(base)
            p.put(ITEM + 43, ceiling)
            apex = visit(p)
            self.assertNotIn(0x04CC5C, p.trace)
            self.assertEqual((apex["phase"], apex["y"] - event.y * 256, apex["vy"], apex["visible"]),
                             (2, 0, 0, 0) if ceiling else (2, 55, 0, 1))
            self.assertEqual(0x02D6F8 in p.trace, not ceiling)
        for other, inhibited, health, allowed in ((0, 0, 8, True), (1, 0, 8, True),
                                                   (0, 1, 8, False), (0, 0, 128, False)):
            p = deepcopy(base)
            visit(p)
            p.put(0x0A8E, other)
            p.put(0x1F1D, inhibited)
            p.put(0x09FF, health)
            state = visit(p)
            self.assertEqual((state["phase"], state["step"]), (6, 2) if allowed else (2, 1))
            self.assertEqual((0x04CC5C in p.trace, p.byte(0x1F28)), (allowed, int(allowed)))
            self.assertNotIn(0x01D699, p.trace)
        # Replace the event subtype after model-independent setup to exercise a live upward pass.
        p = deepcopy(base)
        p.put(ITEM + 11, 0)
        p.put(ITEM + 28, 757, 2)
        state = visit(p)
        self.assertEqual((state["phase"], state["step"], state["vy"]), (6, 2, -702))
        self.assertIn(0x01D773, p.trace)


if __name__ == "__main__":
    unittest.main()
