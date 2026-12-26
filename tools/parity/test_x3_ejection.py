"""X3-CHIMERA-EJECT-7, from a fixed Ride Armor to the small-effect queues.

The synthetic room has camera (0, 0). Unrelated player and contact passes
are gated. Script bytes, queue pointers and velocities are CPU observations.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, Z, Probe


VEHICLE = 0x0CC8
SLOTS = tuple(range(0x1818, 0x1D18, 0x20))
GROUPS = (0x1E, 0x22, 0x3B, 0x3C)
CALLS = tuple(range(0x03A64F, 0x03A674, 6))
# Subpixels per update, positive Y down. These initial speeds precede gravity.
VELOCITIES = ((-384, -1280), (384, -1024), (256, -896), (-512, -1152),
              (384, -512), (128, -1152), (512, -1152))


def _prepare(image, *, model=0, orientation=0, occupied=True, action=2, seed=0x1234):
    p = Probe(image, db=6)
    p.put(0x7F8225, 0x6D)  # Variable inherited byte, not a constant of the model.
    p.put(0x1F24, 1)
    p.put(0x1F2B, 1)
    for offset, value in ((0, 1), (4, 0xAB), (5, 112), (7, 0xCD), (8, 80),
                          (0x33, orientation), (0x4B, model)):
        p.put(VEHICLE + offset, value)
    p.run(0x00DA3B)  # ID zero, including $03:941B table read and category selection.
    p.put(VEHICLE + 2, action)
    p.put(VEHICLE + 0x0B, 0x80 | (0x40 if occupied else 0))
    p.put(VEHICLE + 0x3E, 2)
    p.put(0x09D6, seed, 2)
    return p


def _signed(value, bits):
    sign = 1 << (bits - 1)
    return (value ^ sign) - sign


def _speed(p, slot):
    return _signed(p.word(slot + 0x1A), 16), -_signed(p.word(slot + 0x1C), 16)


def _position(p, slot):
    return tuple(_signed(p.word(slot + k + 1) * 256 + p.byte(slot + k), 24) for k in (4, 7))


def _queue(p, model):
    count, first = (0xEA, 0x0780) if model == 3 else (0xEB, 0x07C0)
    return tuple(p.word(first + 2 * k) for k in range(p.byte(count)))


def ejection_trace(image, *, model=0, scans=3):
    """Return age zero and the next scans, with screen coordinates in subpixels.

    Only age zero runs the entire gated object scheduler. Later ages isolate
    the real $00:DB07 pass, resetting its output count as a frame fixture.
    """
    p = _prepare(image, model=model)
    p.run(0x00D957, limit=6000)
    rows = []
    for age in range(scans + 1):
        if age:
            p.put(0xEA, 0, 2)
            p.run(0x00DB07, limit=4000)
        queue = _queue(p, model)
        children = []
        for slot in SLOTS[:7]:
            x, y = _position(p, slot)
            vx, vy = _speed(p, slot)
            children.append(dict(slot=slot, activity=p.byte(slot), id=p.byte(slot + 10),
                                 x=x, y=y, vx=vx, vy=vy, timer=p.byte(slot + 0x13),
                                 group=p.byte(slot + 0x16), image=p.byte(slot + 0x17),
                                 marker=p.byte(slot + 0x0F), script=p.word(slot + 0x14)))
        mask = sum(1 << i for i, slot in enumerate(SLOTS[:7]) if slot in queue)
        rows.append(dict(age=age, mask=mask, queue=queue, children=children))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3EjectionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_full_scheduler_orders_release_and_all_requests_before_first_effect_scan(self):
        for occupied, action, release in ((False, 0, None), (True, 2, 0x03A1E3),
                                          (True, 0x26, 0x03A1CA), (True, 0x28, 0x03A1CA)):
            p = _prepare(self.image, occupied=occupied, action=action)
            p.run(0x00D957, limit=6000)
            events = (0x0393ED, 0x03A4D0, 0x03A1E3, 0x03A1CA, 0x03A63D, 0x03A63F,
                      *CALLS, 0x00DB07, 0x00F67C, 0x02FD2B, 0x04B967)
            self.assertEqual([pc for pc in p.trace if pc in events],
                             [0x0393ED, 0x03A4D0] + ([release] if occupied else []) +
                             [0x03A63D, 0x03A63F, *CALLS, 0x00DB07] + [0x00F67C, 0x02FD2B, 0x04B967] * 7)
            self.assertEqual((p.byte(VEHICLE + 11), p.byte(VEHICLE + 16), p.byte(VEHICLE + 0x3E),
                              p.byte(VEHICLE + 0x4F), p.byte(0x09A2)), (0x84, 0 if occupied else 13, 4, 30, 0x29))
            self.assertEqual((p.word(0x09F4), p.byte(0x0A7B)),
                             (0x553, 0x86 if action == 2 else 0xE6) if occupied else (0, 0))
            self.assertEqual((p.pc, p.d, p.s, p.m, p.ix, p.db), (0x00DA3A, VEHICLE, 0x1FF, 8, 8, 6))
            self.assertNotIn(0x02D636, p.trace)
            self.assertEqual((p.trace.count(0x04BE35), p.word(0x09D6)), (14, 0x5C9B))

    def test_terminal_warning_uses_already_updated_chassis_position(self):
        p = _prepare(self.image)
        for offset, value in ((0x3E, 0), (0x32, 1), (0x47, 1), (0x2B, 4), (0x2C, 4)):
            p.put(VEHICLE + offset, value)
        p.run(0x00D957, limit=6000)
        self.assertLess(p.trace.index(0x03A4B7), p.trace.index(0x03A4D0))
        self.assertEqual((p.byte(VEHICLE + 0x47), p.byte(VEHICLE + 0x3E)), (0, 4))
        # Only this synthetic terrain and action fixture produces the one-pixel step.
        self.assertEqual((p.word(VEHICLE + 8), p.word(0x09E0)), (79, 79))
        for slot in SLOTS[:7]:
            self.assertEqual(_position(p, slot), (112 * 256, 79 * 256))

    def test_four_vehicle_groups_share_seven_pose_records_in_both_directions(self):
        for model, group in enumerate(GROUPS):
            directory = 0x3F8000 + 3 * group
            self.assertEqual(asm.read(self.image, directory, 3), bytes.fromhex("89 D5 3F"))
            for orientation in (0, 0x40):
                p = _prepare(self.image, model=model, orientation=orientation)
                p.run(0x00D957, limit=6000)
                self.assertEqual(p.byte(VEHICLE + 0x11), 0x29 | orientation)
                for index, slot in enumerate(SLOTS[:7]):
                    selector = 0x13 + index
                    self.assertEqual([value for addr, value in p.writes if addr & 0xFFFF == slot + 11],
                                     [selector, index % 2 * 32])
                    self.assertEqual((p.word(slot), p.byte(slot + 10), p.byte(slot + 0x11)), (0x0101, 0x2B, 0x29))
                    self.assertEqual((p.byte(slot + 0x12), p.byte(slot + 0x16), p.byte(slot + 0x18)),
                                     (2 if model == 3 else 4, group, 0x6D))
                    pointer = 0xD6FF + 5 * index
                    self.assertEqual(0xD589 + p.word(0x3FD589 + 2 * selector), pointer)
                    self.assertEqual((p.word(slot + 0x14), p.byte(slot + 0x13), p.byte(slot + 0x0F),
                                      p.byte(slot + 0x17)), (pointer, 255, 0x80, 0xAF + index))
                    self.assertEqual(p.byte(0x3F0000 + pointer + 2), 0x2F + index)
                    self.assertEqual((_speed(p, slot), p.word(slot + 0x1E)), (VELOCITIES[index], 48))
                p.run(0x00DB07, limit=5000)
                self.assertEqual(_queue(p, model), SLOTS[:7:2])

    def test_all_velocity_words_are_selected_and_expiring_markers_loop(self):
        speeds = (set(), set())
        for seed in (0x1234, 0x1235, 0x5555):
            p = _prepare(self.image, seed=seed)
            p.run(0x00D957, limit=6000)
            for slot in SLOTS[:7]:
                for axis, value in enumerate(_speed(p, slot)):
                    speeds[axis].add(value)
                p.put(slot + 0x13, 1)  # Advance expiry without claiming 255 on-screen visits.
                p.put(slot + 0x17, 0)
            p.run(0x00DB07, limit=5000)
            self.assertEqual(p.trace.count(0x04B963), 7)
            for j, slot in enumerate(SLOTS[:7]):
                self.assertEqual((p.word(slot + 0x14), p.byte(slot + 0x13), p.byte(slot + 0x0F),
                                  p.byte(slot + 0x17)), (0xD6FF + 5 * j, 255, 0x80, 0xAF + j))
        self.assertEqual(speeds[0], {-640, -512, -384, -256, 128, 256, 384, 512})
        self.assertEqual(speeds[1], set(range(-1408, -511, 128)))

    def test_sparse_holes_with_every_capacity_and_tail_failure_carry(self):
        for free in range(41):
            p = _prepare(self.image)
            holes = sorted((17 * k + 39) % 40 for k in range(free))
            selected = holes[:7]
            for i, slot in enumerate(SLOTS):
                if i not in holes:
                    p.put(slot + 1, 0xA5)  # High byte alone blocks allocation.
            p.put(VEHICLE + 0x11, 0x69)
            p.run(0x03A63D, limit=4500)
            count = min(7, free)
            self.assertEqual(p.trace.count(0x02D85E), sum(i + 1 for i in selected) + 40 * (7 - count))
            self.assertEqual((p.trace.count(0x02DA16), p.trace.count(0x02DA18)), (count, 7 - count))
            self.assertEqual((p.p & (C | N | Z), p.a & 255), (C, 1) if count < 7 else (0, 0x19))
            self.assertEqual((p.word(0x09D6), p.byte(0x09A2), p.m, p.ix), (0x1234, 0x29, 8, 8))
            for i, slot in enumerate(SLOTS):
                if i not in selected:
                    self.assertEqual(p.word(slot), 0 if i in holes else 0xA500)
                else:
                    self.assertEqual(p.word(slot + 10), 0x132B + 256 * selected.index(i))
                    self.assertEqual((p.word(slot), p.byte(slot + 0x11)), (1, 0x29))
            p.run(0x00DB07, limit=5000)
            self.assertEqual(p.trace.count(0x04BE35), count * 2)
            for j, i in enumerate(selected):
                self.assertEqual((_speed(p, SLOTS[i]), p.byte(SLOTS[i] + 11)), (VELOCITIES[j], i % 2 * 32))
            p.run(0x00DB07, limit=5000)
            self.assertEqual(_queue(p, 0), tuple(SLOTS[i] for i in selected if not i % 2))

    def test_pending_child_claims_low_byte_and_participates_in_later_rng_order(self):
        p = _prepare(self.image)
        # Put a valid pending child between the first two holes. It is busy even
        # though its setup latch is zero. Its draw pair precedes the second new one.
        older = SLOTS[1]
        p.put(older, 1)
        p.put(older + 10, 0x192B, 2)
        p.put(older + 0x11, 0x0429, 2)
        p.put(older + 0x16, 0x1E)
        for slot in SLOTS[3:]:
            p.put(slot + 1, 1)
        p.run(0x00D957, limit=6500)
        self.assertEqual((p.trace.count(0x02DA18), p.trace.count(0x04BE35)), (5, 6))
        self.assertEqual([p.byte(slot + 0x17) for slot in SLOTS[:3]], [0xAF, 0xB5, 0xB0])
        self.assertEqual(tuple(_speed(p, slot) for slot in SLOTS[:3]), VELOCITIES[:3])
        self.assertEqual([_position(p, slot) for slot in SLOTS[:3]], [(28672, 20480), (0, 0), (28672, 20480)])

    def test_restricted_pass_defers_first_draw_pair_and_preserves_selector(self):
        p = _prepare(self.image)
        p.put(0x1F29, 1)
        p.run(0x00D957, limit=6000)
        self.assertIn(0x00DB2C, p.trace)
        self.assertNotIn(0x02FD2B, p.trace)
        self.assertEqual((p.word(0x09D6), p.word(SLOTS[0]), p.word(SLOTS[0] + 10)), (0x1234, 1, 0x132B))
        p.run(0x00DB07, limit=5000)
        self.assertEqual((p.word(0x09D6), p.word(SLOTS[0]), p.word(SLOTS[0] + 10)), (0x5C9B, 0x0101, 0x002B))

    def test_reuse_keeps_fraction_bytes_and_the_local_vertical_limit(self):
        p = _prepare(self.image)
        slot = SLOTS[0]
        p.d = slot
        for offset, value in ((0, 1), (1, 1), (4, 0x9A), (7, 0x65), (12, 72), (14, 0x81)):
            p.put(slot + offset, value)
        p.run(0x02D928)
        p.d = VEHICLE
        p.put(0x0C, 0xBEEF, 2)
        p.run(0x03A4D0, limit=2500)
        self.assertEqual((p.word(0x0C), p.word(slot + 12), p.word(slot)), (0, 72, 1))
        p.run(0x00DB07, limit=5000)
        self.assertEqual(_position(p, slot), (0x709A, 0x5065))
        p.run(0x00DB07, limit=5000)
        # A synthetic low limit takes the unsigned clamp and logical shift at $02:FDBF.
        self.assertEqual((p.word(slot + 12), p.word(slot + 28)), (0, 0x7D80 - 48))
        self.assertEqual(_position(p, slot), (0x709A - 384, 0x4865 - (0x7D80 - 48)))

    def test_motion_masks_and_first_removal_for_all_seven_fragments(self):
        rows = ejection_trace(self.image, scans=82)
        self.assertEqual([row["mask"] for row in rows[:4]], [0, 0x55, 0x2A, 0x55])
        for j, (vx, vy) in enumerate(VELOCITIES):
            x, y = 112 * 256, 80 * 256
            removed = (82, 74, 70, 78, 60, 78, 78)[j]
            falling = False
            for row in rows:
                age = row["age"]
                child = row["children"][j]
                if age >= removed:
                    self.assertEqual(child["activity"], 0)
                    self.assertNotIn(child["slot"], row["queue"])
                    continue
                if age:
                    falling |= vy >= 0
                    vy += 48
                    x, y = x + vx, y + vy
                self.assertEqual((child["activity"], child["x"], child["y"], child["vx"], child["vy"]),
                                 (0x41 if falling else 1, x, y, vx, vy))
                self.assertEqual((child["marker"], child["image"], child["timer"]), (0x80, 0xAF + j, 255 - age))
                visible = -32 <= x // 256 < 288 and -32 <= y // 256 < 256
                self.assertEqual(child["slot"] in row["queue"], bool(age and (age + j) % 2 and visible))

    def test_distinct_camera_edges_and_queue_saturation(self):
        for axis, end in ((5, 256), (8, 224)):
            for coord in (-65, -64, -33, -32, end + 31, end + 32, end + 63, end + 64):
                p = _prepare(self.image)
                p.run(0x00D957, limit=6000)
                slot = SLOTS[0]
                p.d = slot
                p.put(slot + axis, coord & 0xFFFF, 2)
                p.put(slot + 0x1A, 0, 2)
                p.put(slot + 0x1C, 48, 2)
                p.run(0x02FD2B)
                self.assertEqual(bool(p.byte(slot)), -64 <= coord < end + 64)
                self.assertEqual(_queue(p, 0), (slot,) if -32 <= coord < end + 32 else ())
        p = _prepare(self.image)
        p.run(0x00D957, limit=6000)
        p.put(0xEB, 32)
        p.run(0x00DB07, limit=5000)
        self.assertEqual((_queue(p, 0), p.byte(SLOTS[0] + 14)), ((0,) * 32, 0x81))
        self.assertEqual(p.trace.count(0x02D636), 4)


if __name__ == "__main__":
    unittest.main()
