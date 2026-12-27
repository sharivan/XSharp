"""Execute the X3 rotor-loss allocator, both child selectors and the two-box comparison."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, X, Probe


BODY, PLAYER = 0x0D18, 0x09D8
SLOTS = (0x1318, 0x1358)
DESCRIPTORS = {"crab": 0xBDC3, "capsule": 0xC079, "spark": 0xD211}
PLAYER_BOX = 0xB404
ARC = {0x80: 0xD15F, 0x81: 0xD173}
SIDES = {"left": -40, "same": 0, "right": 40}


def bounds(image, pointer, flags):
    dx, dy, rx, ry = asm.read(image, 0x060000 + pointer, 4)
    dx = dx - 256 if dx & 128 else dx
    dy = dy - 256 if dy & 128 else dy
    return (-dx if flags & 64 else dx, -dy if flags & 128 else dy, rx, ry)


def point(image, block, ptr, flags, x, y):
    """Use a synthetic zero-radius second descriptor and a real first one."""
    p = Probe(image, db=6, d=block, x=PLAYER, ix=16)
    p.put(block+5, 256, 2)
    p.put(block+8, 256, 2)
    p.put(block+17, flags)
    p.put(block+32, ptr, 2)
    p.put(PLAYER+5, 256+x, 2)
    p.put(PLAYER+8, 256+y, 2)
    p.put(PLAYER+32, 0x340, 2)
    p.run(0x04CC5C)
    return p.p & C


def mirrors(image):
    data = {}
    for name, ptr in DESCRIPTORS.items():
        block = SLOTS[0] if name == "spark" else BODY
        rows = []
        for side in range(4):
            flags = side << 6
            x, y, rx, ry = bounds(image, ptr, flags)
            edges = [(-rx, 0), (-rx-1, 0), (rx, 0), (rx+1, 0),
                     (0, -ry), (0, -ry-1), (0, ry), (0, ry+1)]
            checks = [point(image, block, ptr, flags, x+i, y+j) for i, j in edges]
            rows.append([side, 1, x, y, rx, ry, *checks])
        data["mirror_"+name] = rows
    return data


def allocate(image, dx, blocked=0):
    p = Probe(image, db=6, d=BODY, ix=16)
    for i, value in ((0, 1), (1, 2), (2, 4), (14, 1), (17, 0x2B), (38, 2)):
        p.put(BODY+i, value)
    p.put(BODY+5, 256, 2)
    p.put(BODY+8, 256, 2)
    p.put(BODY+0x1C, 0x100, 2)
    p.put(PLAYER+5, 256+dx, 2)
    for n in range(blocked):
        p.put(0x1518-64*(n+1), 1)
    # Start after the rotor-loss decision. Stop after the independent
    # allocations and before the owner's new countdown, feedback and pose.
    p.run(0x079C54, stop=(0x079C6B,))
    return p


def arc(image, owner, slot):
    p = Probe(image, db=6, d=slot)
    for root in (BODY, slot):
        for i in range(64):
            p.put(root+i, owner.byte(root+i))
    # Keep the native pointer lookup and timer. Only pose installation
    # is external to the fixture. The owner remains fixed over the sample.
    pose = {0x04B967: lambda q: None}
    p.run(0x04EC1E, hooks=pose)
    variant = p.byte(slot+11)
    ptr = ARC[variant]
    if p.word(slot+32) != ptr or p.word(slot+62) != BODY:
        raise ValueError("Unexpected X3 arc or owner")
    px, py, prx, pry = bounds(image, PLAYER_BOX, 0)
    radius = bounds(image, ptr, 0)[2]
    limit = radius*2 + prx
    rows = []
    for t, delta in enumerate((0, 0, -limit-1, -limit, -radius, 0, radius, limit, limit+1)):
        # The test target is centered on the previous projection before
        # the active step. The vertical child offset stays constant.
        before = bounds(image, ptr, p.byte(slot+17))[1]
        p.put(PLAYER+5, p.word(slot+5)+delta-px, 2)
        p.put(PLAYER+8, p.word(slot+8)+before-py, 2)
        p.put(PLAYER+32, PLAYER_BOX, 2)
        damage = 0
        if t:
            p.p |= M | X
            p.x &= 255
            p.y &= 255
            p.run(0x04EC79, hooks=pose, stop=(0x04EC85,))
            # Hold the camera and parent gates open, without claiming
            # either a draw or a hit reaction. Supply previous submission.
            p.put(slot+14, int(t > 1))
            p.run(0x04CB31, stop=(0x04CB56, 0x04CB6F))
            if p.pc == 0x04CB56:
                damage = p.byte(slot+38)
            elif p.pc != 0x04CB6F:
                raise ValueError("Unexpected X3 player contact branch")
        flags = p.byte(slot+17)
        x, y, rx, ry = bounds(image, ptr, flags)
        checks = [point(image, slot, ptr, flags, i, y) for i in (-2*rx, -1, 0, 1, 2*rx, -2*rx-1, 2*rx+1)]
        rows.append([t, p.byte(BODY+17) >> 6 & 1, flags >> 6 & 1, flags >> 7, variant, x, y, rx, ry, *checks,
                     px, py, prx, pry, p.word(PLAYER+5)+px-p.word(slot+5), p.word(PLAYER+8)+py-p.word(slot+8),
                     damage])
    return rows


def arcs(image):
    data = {}
    for side, dx in SIDES.items():
        owner = allocate(image, dx)
        for slot in SLOTS:
            key = f"arc_{side}_{owner.byte(slot+11):02X}"
            data[key] = arc(image, owner, slot)
    return data



@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the pinned X3 image")
class X3MirrorContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_flip_each_signed_offset_at_both_inclusive_edges(self):
        records = mirrors(self.image)
        for name, x, y, rx, ry in (("crab", 0, 2, 23, 14), ("capsule", 0, 2, 12, 9), ("spark", 1, 1, 8, 8)):
            for side, row in enumerate(records["mirror_"+name]):
                self.assertEqual(row, [side, 1, -x if side & 1 else x, -y if side & 2 else y,
                                       rx, ry, *([1, 0]*4)])

    def test_rotor_loss_does_not_pair_the_two_allocations_atomically(self):
        for blocked, variants in ((6, [128, 129]), (7, [128, 0]), (8, [0, 0])):
            p = allocate(self.image, -40, blocked)
            self.assertEqual((p.trace.count(0x02D8DE), p.s, p.ix, p.m), (2, 0x1FF, 16, 8))
            self.assertEqual([p.byte(s+11) for s in SLOTS], variants)
            for slot, variant in zip(SLOTS, variants):
                if variant:
                    self.assertEqual((p.byte(slot+10), p.word(slot+62)), (4, BODY))
                else:
                    self.assertEqual((p.byte(slot), p.word(slot+62)), (1, 0))

    def test_tie_faces_the_same_way_as_a_player_on_the_right_before_reversal(self):
        for dx in (-1, 0, 1):
            p = allocate(self.image, dx)
            self.assertIn(0x02E13F, p.trace)
            self.assertEqual(p.byte(BODY+17), 0x6B if dx < 0 else 0x2B)
            self.assertEqual([p.byte(s+17) for s in SLOTS], [p.byte(BODY+17)^64, p.byte(BODY+17)])
            self.assertEqual(p.byte(BODY+38), 3)

    def test_each_active_arc_switches_once_and_keeps_its_center_through_the_new_pose(self):
        for dx in (-40, 40):
            p = allocate(self.image, dx)
            for slot in SLOTS:
                rows = arc(self.image, p, slot)
                odd = int(slot == SLOTS[1])
                self.assertNotEqual(rows[0][2], rows[1][2])
                self.assertEqual({tuple(r[1:9]) for r in rows[1:]}, {tuple(rows[1][1:9])})
                for r in rows:
                    rx, ry = (12, 12) if odd else (16, 6)
                    self.assertEqual(r[1:5], [int(dx < 0), int(dx < 0)^odd^int(not r[0]), odd, 128+odd])
                    self.assertEqual(r[5:9], [-rx if r[2] else rx, -12*odd, rx, ry])
                    self.assertEqual(r[9:16], ([1, 1, 1, 0, 0, 0, 0] if r[2] else [0, 0, 1, 1, 1, 0, 0]))

    def test_submission_gate_and_real_player_box_precede_the_damage_branch(self):
        for key, rows in arcs(self.image).items():
            self.assertEqual([r[0] for r in rows], list(range(9)), key)
            self.assertEqual({tuple(r[16:20]) for r in rows}, {(0, -1, 6, 14)})
            for r in rows:
                inside = abs(r[5]-r[20]) <= r[7]+6 and abs(r[6]-r[21]) <= r[8]+14
                self.assertEqual(r[-1], 3 if r[0] >= 2 and inside else 0, key)
            self.assertEqual(sum(r[-1] for r in rows), 9)
            self.assertEqual(rows[5][-1], 3)
            self.assertEqual([r[-1] for r in rows[:3]], [0]*3)
            self.assertEqual(rows[-1][-1], 0)


if __name__ == "__main__":
    unittest.main()
