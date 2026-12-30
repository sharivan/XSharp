"""X2 USA Crystal Hunter and Strike Chain probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe


SHOT = 0x10D8
RECEIVER = 0x0D18


def projectile(image, weapon, right=True):
    p = Probe(image, d=SHOT, db=6)
    for address in (0x09DD, 0x09E0, 0x09FA):
        p.put(address, 100, 2)
    p.put(0x09E9, 0x40 if right else 0)
    p.put(0x0A0D, 1)
    p.put(0x0A0F, 0x40)
    p.put(0x1F44, 2)
    p.put(SHOT, 1)
    p.put(SHOT + 10, weapon)
    p.put(SHOT + 0x3C, 2)
    p.put(0x09C2, 0x7EB000, 3)  # Empty terrain. CB60 reads class zero.
    p.put(0x1FC4, 0xC400, 2)
    return p


def update(p, *, scheduler=False):
    p.put(0xE9, 0)
    p.put(0xEA, 0)
    p.put(0xA4, 0)
    p.put(0x1F38, 0)
    if scheduler:
        p.run(0xCEAB, stop={0xCF10}, limit=7000)
    else:
        p.d = SHOT
        p.run(0xD0F0, limit=4000)


def chain_samples(image):
    """Stationary ID $64 receiver at the ordinary and charged horizontal edges."""
    rows = []
    for charged, launch in ((0, 3), (1, 12)):
        for delta in (14, 15, 17, 18):
            p = projectile(image, 0x15 if charged else 0x0C)
            update(p)  # Initialization is visit zero and raises the late-dispatch flag.
            for step in range(1, launch + 2):
                if step == launch + 1:
                    p.put(RECEIVER, 1)
                    p.put(RECEIVER + 10, 0x64)
                    p.put(RECEIVER + 5, 125 + delta, 2)
                    p.put(RECEIVER + 8, 94, 2)
                update(p, scheduler=True)
                if step >= launch:
                    rows.append(dict(charged=charged, delta=delta, step=step, routine=p.byte(SHOT + 1),
                                     phase=p.byte(SHOT + 2), savedPhase=p.byte(SHOT + 0x3F),
                                     timer=p.byte(SHOT + 0x37), x=p.word(SHOT + 5), y=p.word(SHOT + 8),
                                     energy=p.word(0x1FC4) & 0x3FFF, reflected=int(0x08DB7D in p.trace),
                                     resumed=int(0x01A86C in p.trace), drop=int(0x08DFF5 in p.trace)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank01Special(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_9858_and_a6de_launch_and_reflect_with_real_receiver_64(self):
        rows = chain_samples(self.image)
        self.assertEqual(len(rows), 16)
        for row in rows:
            charged = row["charged"]
            first = row["step"] == (12 if charged else 3)
            hit = not first and row["delta"] <= (17 if charged else 14)
            self.assertEqual((row["reflected"], row["resumed"], row["drop"]), (hit, hit and charged, 0))
            self.assertEqual(row["energy"], 1024 - (16 if charged else 128) * hit)
            self.assertEqual(row["savedPhase"], 2 if charged else 0)
            self.assertEqual((row["routine"], row["phase"]), (10, 0) if hit and not charged else (2, 2))
            moved = not first and (charged or not hit)
            self.assertEqual((row["x"], row["y"]), (125 + (6 if charged else 4) * moved, 94))
            self.assertEqual(row["timer"], (18 if charged else 16) - moved)

    def test_a874_lethal_prefix_dispatches_item_row_seven(self):
        for hp in (1, 2):
            for seed in (0, 128):
                p = projectile(self.image, 0x15)
                for _ in range(13):
                    update(p)
                p.d = RECEIVER
                for offset, value in ((0x27, hp), (0x28, 3), (14, 1), (5, 125), (8, 94)):
                    p.put(RECEIVER + offset, value)
                p.put(RECEIVER + 0x20, 0xDC0B, 2)
                p.run(0x08D79A)  # Numeric row three, one point of damage.
                self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 2), p.byte(SHOT + 0x30)),
                                 (6, 2, 0) if hp == 1 else (8, 0, 1))
                p.put(0x09D6, seed, 2)
                update(p)
                self.assertEqual((p.trace.count(0x08DFF5), p.trace.count(0x08CB42)), (int(hp == 1),) * 2)
                self.assertNotIn(0x8549, p.trace)
                self.assertNotIn(0x851E, p.trace)
                self.assertEqual((p.byte(0x1518), p.word(0x1522)),
                                 (1, 0x101 if seed else 0x202) if hp == 1 else (0, 0))
                self.assertEqual((p.word(0x1FC4), p.word(SHOT + 1), p.word(SHOT + 5)), (0xC3F0, 0x202, 131))

    def test_988d_and_a70f_different_descriptors_but_shared_tiles_and_retained_fractions(self):
        for charged in (False, True):
            for right in (False, True):
                p = projectile(self.image, 0x15 if charged else 0x0C, right)
                p.put(SHOT + 4, 99)
                p.put(SHOT + 7, 155)
                p.put(SHOT + 0x3D, 0xFFFF, 2)
                update(p)
                desc = 0xBA17 if charged else 0xB790
                self.assertEqual((p.word(SHOT + 0x20), p.word(SHOT + 0x31)), (desc, 0xA068))
                self.assertEqual(read(self.image, 0x60000 + desc, 4), bytes([0, 0, 8, 8] if charged else [0, 0, 5, 5]))
                self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (125 if right else 75, 94))
                self.assertEqual((p.byte(SHOT + 4), p.byte(SHOT + 7), p.word(SHOT + 0x3D)), (99, 155, 0))
                self.assertEqual((p.word(0x7FB800), p.byte(0x1F35), p.byte(0xA55)), (94, 255, int(charged)))
                self.assertEqual((p.word(SHOT + 20), p.byte(SHOT + 19)), (0xEF40, 3) if charged else (0xEF0A, 1))
                self.assertEqual(p.word(SHOT + 26), (1 if right else -1) * (1536 if charged else 1024) & 65535)
                self.assertEqual((p.byte(0xA4), p.byte(0xE9), p.byte(0xEA)), (16, int(not charged), int(charged)))
                self.assertEqual(0x8549 in p.trace, not charged)

    def test_chain_defers_the_weapon_and_link_pools_while_the_wheel_stays_early(self):
        weapons = [0xD0A0, 0xD0F0, 0xD107]
        actors = [0xD15A, 0xCFA1, 0xD1C1, 0xCEF1]
        tail = [0xCF10, 0xD008, 0xD05E]
        passes = set(weapons + actors + tail)
        for command in (0x0C, 0x15, 0x0A, 0x13):
            chain = command in (0x0C, 0x15)
            p = projectile(self.image, command)
            # Omit camera motion but retain the small and type-2 passes.
            p.put(0x1F2B, 1)
            for visit in range(2):
                for field in (0xE9, 0xEA, 0xA4, 0x1F38):
                    p.put(field, 0)
                p.run(0xCEAB, stop={0xCF49}, limit=7000)
                self.assertEqual(p.byte(0x1F35), 255 if chain else 0)
                early = weapons if visit == 0 or not chain else []
                late = weapons if chain else []
                self.assertEqual([pc for pc in p.trace if pc in passes], early + actors + late + tail)

    def test_9858_and_a6de_late_scheduler_gate_can_admit_two_passes(self):
        for charged in (False, True):
            for gate in (0, 255):
                p = projectile(self.image, 0x15 if charged else 0x0C)
                p.put(0x1F35, gate)
                update(p, scheduler=True)
                visits = 1 if gate else 2
                self.assertEqual(p.trace.count(0xD0A0), visits)
                self.assertEqual(p.trace.count(0x01A6A4 if charged else 0x019816), visits)
                self.assertEqual((p.trace.count(0x08C673), p.byte(0x1F35)), (visits - 1, 255))
                self.assertEqual(p.word(SHOT + 20), (0xEF40 if charged else 0xEF0A if gate else 0xEF0D))
                self.assertEqual(p.byte(SHOT + 19), (3 if gate else 2) if charged else 1)
                update(p, scheduler=True)
                self.assertEqual(p.trace.count(0xD0A0), 1)

    def test_9827_and_a6b5_nonzero_parameter_energy_return(self):
        for armor in (0, 1, 4, 5, 255):
            for charged in (False, True):
                p = projectile(self.image, 0x15 if charged else 0x0C)
                p.put(SHOT + 11, 1)
                p.put(0x1FD0, armor)
                p.put(0x1FC4, 0x234, 2)
                update(p)
                self.assertEqual((p.word(SHOT), p.byte(0xA0D), p.byte(0xA55), p.byte(0x1F35)), (0, 0, 0, 0))
                self.assertEqual(p.word(0x1FC4), 0x2B4 if charged else 0xC274 if armor & 5 == 5 else 0xC2B4)
                self.assertNotIn(0x08C690, p.trace)

    def test_a874_debit_floor_armor_and_ordinary_return_control(self):
        for charged, raw in ((False, 128), (True, 16)):
            for armor in (0, 5):
                debit = raw >> int(armor == 5)
                for routine in (4, 6, 8):
                    for available in (debit - 1, debit, debit + 1):
                        p = projectile(self.image, 0x15 if charged else 0x0C)
                        update(p)
                        p.put(0x1FD0, armor)
                        p.put(0x1FC4, 0x8000 + available, 2)
                        p.put(SHOT + 1, routine)
                        update(p)
                        self.assertEqual(p.word(0x1FC4), 0xC000 + max(0, available - debit))
                        self.assertEqual(p.byte(SHOT + 1), 2 if charged or routine == 6 else 10)

    def test_8dbc_crystal_marker_velocity_reflection_and_gate(self):
        for right in (False, True):
            for upward in (False, True):
                p = projectile(self.image, 7, right)
                p.put(0x0A0F, 8 if upward else 0)
                update(p)
                vx = (1 if right else -1) * (768 if upward else 832)
                vy = 320 if upward else 0
                self.assertEqual((p.word(SHOT + 26), p.word(SHOT + 28), p.word(SHOT + 30)), (vx & 65535, vy, 16))
                self.assertEqual((p.word(SHOT + 32), p.word(SHOT + 49)), (0xB694, 0x9D28))
                self.assertEqual((p.byte(0xA82), p.byte(SHOT + 14)), (1, 0x81))
                p.put(SHOT + 1, 4)
                x, y = (125 if right else 75) * 256, 94 * 256
                for step in range(1, 32):
                    update(p)
                    x -= vx
                    vy -= 16
                    y -= vy
                    self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 0x30)), (2, max(0, 30 - step)))
                    self.assertEqual(p.word(SHOT + 5) * 256 + p.byte(SHOT + 4), x)
                    self.assertEqual(p.word(SHOT + 8) * 256 + p.byte(SHOT + 7), y)
                    self.assertEqual(p.trace.count(0x08C673), 1)
                    self.assertLess(p.trace.index(0x08C9B8), p.trace.index(0xD859))

    def test_8dbc_crystal_cap_occurs_after_motion_and_preserves_fraction(self):
        p = projectile(self.image, 7)
        update(p)
        p.put(SHOT + 28, 0xFB00, 2)
        update(p)
        self.assertEqual((p.word(SHOT + 8), p.byte(SHOT + 7), p.word(SHOT + 28)), (99, 16, 0xFBF0))
        update(p)
        self.assertEqual((p.word(SHOT + 8), p.byte(SHOT + 7), p.word(SHOT + 28)), (103, 48, 0xFBE0))
        p.put(0x1E5D, 200, 2)
        update(p)
        self.assertEqual((p.byte(SHOT), p.byte(SHOT + 14), p.byte(0xA82)), (1, 0, 1))
        update(p)
        self.assertEqual((p.byte(SHOT), p.byte(0xA0D), p.byte(0xA82)), (0, 0, 0))
        self.assertNotIn(0xD919, p.trace)


if __name__ == "__main__":
    unittest.main()
