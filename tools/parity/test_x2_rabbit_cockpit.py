"""Controlled X2 USA sprite priority measurements for the Rabbit in B68."""
from dataclasses import replace
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_rabbit_cockpit as cockpit


def cockpit_mask(p, ready, equipment, vram, valid):
    parts, (ox, oy) = cockpit.packed(p, ready, equipment)
    pixels = cockpit.opaque_points(parts, vram, valid)
    mask = bytearray(48*32)
    for (x, y), hits in pixels.items():
        if hits[0][0].owner == cockpit.ARMOR:
            continue
        u = (x-ox if p.byte(cockpit.ARMOR+17) & 64 else ox-1-x) + 24
        v = y-oy+48
        cockpit.require(0 <= u < 48 and 0 <= v < 32, "Pilot outside cockpit")
        mask[v*48+u] = 2 if any(a.owner == cockpit.ARMOR for a, c in hits) else 1
    return p.byte(cockpit.X+23) & 127, mask


def punches(image, resources, ready, equipment, right, airborne):
    def controls(t):
        jump = 0x8000 if airborne and t >= 65 else 0
        shot = 0x4000 if t == (72 if airborne else 65) else 0
        return jump, jump if airborne and t == 65 else shot

    samples = (71, 73, 75, 78, 84, 87, 90) if airborne else (65, 66, 68, 71, 77, 80, 83)
    return list(cockpit.visits(image, resources, ready, equipment, right, samples=samples,
                               controls=controls, observe=cockpit_mask))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class RabbitCockpit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = cockpit.asm.load_game("X2")
        cls.rows = cockpit.study(cls.image)

    def test_complete_report_and_both_directions(self):
        self.assertEqual(len(self.rows), 140)
        self.assertEqual(cockpit.render(self.image, self.rows), cockpit.DEST.read_text(encoding="utf-8"))
        for right in (False, True):
            seq = [self.rows[15, right, t] for t in cockpit.SAMPLES]
            self.assertEqual([a.image for a in seq], [26, 25, 24, 0, 0, 0, 1, 2, 3, 4, 5, 6, 7, 8])
            self.assertEqual([a.head[0] for a in seq[:4]], [-9, -6, -3, 0] if right else [9, 6, 3, 0])
            self.assertEqual([a.head[1] for a in seq], [-28, -34, -38, -37, -37, -37,
                                                        -40, -39, -38, -39, -40, -39, -38, -39])
            self.assertEqual([a.visible for a in seq[6:]], [256, 244, 232, 244]*2)
            self.assertEqual([a.overlap for a in seq[6:]], [118, 114, 112, 114]*2)
            self.assertEqual([a.origin for a in seq[4:7]],
                             [(97, 124), (97, 124), (98, 124)] if right else
                             [(160, 124), (160, 124), (158, 124)])
            for t, item in zip(cockpit.SAMPLES, seq, strict=True):
                base = self.rows[0, right, t]
                self.assertEqual(item.head, (base.head[0], base.head[1]-1))
                self.assertEqual(item.owners[1], 0)

    def test_idle_pilot_ownership_and_physical_slots(self):
        for mask, pilot, hull_mask, dark, dark_mask in (
            (0, 241, 125, 0, 0), (1, 248, 132, 5, 4), (2, 241, 125, 9, 1),
            (3, 248, 132, 14, 5), (15, 256, 138, 18, 6),
        ):
            for right in (False, True):
                item = self.rows[mask, right, 62]
                self.assertEqual((item.visible, item.masked, item.brown, item.masked_brown),
                                 (pilot, hull_mask, dark, dark_mask))
                self.assertEqual(item.different, pilot-hull_mask)
        full = self.rows[15, True, 62]
        self.assertEqual(full.example, (-28, -5, 21, 56, 0x9F, 0xD1))
        self.assertEqual(full.owners, (46, 0, 52, 158))
        self.assertEqual(self.rows[0, True, 62].example, (-28, -5, 16, 51, 0x9F, 0xD1))

    def test_punch_pilot_and_hull_masks(self):
        # Shared with RabbitCockpitFollowsThePunchAndStopsDrawingThePilotOnExit.
        expected = ("6F3A8748F4F3714E6EF08A88AADFCAFFE73E28E5CDC152E4D26A24A04BC4D44A",
                    "24B44F6F4D00243740A5254C1F641EE98F8BECE72F040BADB0D87378565F7B08")
        resources = cockpit.chassis(self.image)
        ready = cockpit.game.cx.Ready(self.image)
        for airborne, digest in enumerate(expected):
            poses = [12, 16, 17, 18, 17, 16, 12] if airborne else [0, 9, 10, 11, 10, 9, 0]
            for right in (False, True):
                strip = sha256()
                for equipment in range(16):
                    rows = punches(self.image, resources, ready, equipment, right, airborne)
                    self.assertEqual([pose for _, (pose, _) in rows], poses)
                    for _, (_, mask) in rows:
                        strip.update(mask)
                self.assertEqual(strip.hexdigest().upper(), digest)

    def test_misordered_slots_or_missing_facing_fail_validation(self):
        key = (15, True, 62)
        bad = self.rows.copy()
        row = bad.pop(key)
        with self.assertRaisesRegex(ValueError, "Incomplete"):
            cockpit.verify(bad)
        y, x, first, second, color, back = row.example
        bad[key] = replace(row, example=(y, x, second, first, color, back))
        with self.assertRaisesRegex(ValueError, "Ownership"):
            cockpit.verify(bad)


if __name__ == "__main__":
    unittest.main()
