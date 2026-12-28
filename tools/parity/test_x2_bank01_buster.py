"""X2 USA buster dispatch probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, Probe


SHOT = 0x10D8
RECEIVER = 0x0D18


def buster(image, weapon, right=True):
    """First ordinary weapon slot with pose 2. Visit zero initializes the weapon."""
    p = Probe(image, db=6)
    p.put(0x09DD, 100, 2)
    p.put(0x09E0, 100, 2)
    p.put(0x09E9, 0x40 if right else 0)
    p.put(0x0A0D, 1)
    p.put(SHOT, 1)
    p.put(SHOT + 4, 128)
    p.put(SHOT + 7, 64)
    p.put(SHOT + 10, weapon)
    p.put(SHOT + 0x3C, 2)
    return p


def visit(p, stop=()):
    # Start each partial scheduler visit with empty display and transfer queues.
    p.put(0xE9, 0)
    p.put(0xA4, 0)
    p.put(0x1F38, 0)
    p.run(0xCEAB, stop={0xCF10, *stop}, limit=4000)


def sample(p):
    return dict(alive=int(p.byte(SHOT) != 0), routine=p.byte(SHOT + 1), state=p.byte(SHOT + 2),
                substate=p.byte(SHOT + 3), x256=p.word(SHOT + 5) * 256 + p.byte(SHOT + 4),
                y256=p.word(SHOT + 8) * 256 + p.byte(SHOT + 7), flags=p.byte(SHOT + 15),
                remaining=p.byte(SHOT + 19), gate=p.byte(SHOT + 0x30), descriptor=p.word(SHOT + 0x20))


def semi_marker_samples(image):
    """Marker transition, including the oriented horizontal displacement and half extents."""
    p = buster(image, 1)
    rows = []
    for step in range(11):
        visit(p)
        if step >= 8:
            row = sample(p)
            dx, dy, w, h = read(image, 0x060000 + row["descriptor"], 4)
            dx = dx - 256 if dx >= 128 else dx
            row.update(step=step, dx=-dx if p.byte(SHOT + 17) & 64 else dx,
                       dy=dy - 256 if dy >= 128 else dy, halfX=w, halfY=h)
            rows.append(row)
    return rows


def full_launch_samples(image):
    """Compare two camera edges beginning at the first full-charge flight update."""
    rows = []
    for edge in (157, 158):
        p = buster(image, 3)
        for step in range(8):
            if step == 6:
                p.put(0x1E5D, edge, 2)
            visit(p)
            if step >= 5:
                rows.append(dict(sample(p), step=step, edge=edge, camera=p.word(0x1E5D)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank01Buster(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_865d_semi_marker_keeps_preparation_box_until_flight(self):
        rows = semi_marker_samples(self.image)
        self.assertEqual([(r["step"], r["state"], r["substate"], r["flags"], r["remaining"]) for r in rows],
                         [(8, 0, 1, 0x8C, 2), (9, 2, 0, 0x8C, 1), (10, 2, 1, 0, 1)])
        self.assertEqual([(r["descriptor"], r["dx"], r["dy"], r["halfX"], r["halfY"]) for r in rows],
                         [(0xB5EA, 6, 0, 19, 9)] * 2 + [(0xB5EE, 5, 0, 22, 12)])
        self.assertEqual([r["x256"] for r in rows], [32128, 32128, 33664])
        self.assertEqual([r["y256"] for r in rows], [24128] * 3)

    def test_8b09_full_launch_still_checks_camera(self):
        rows = full_launch_samples(self.image)
        for r in rows:
            self.assertEqual(r["camera"], 0 if r["step"] == 5 else r["edge"])
        self.assertEqual([(r["alive"], r["routine"], r["state"], r["substate"], r["gate"]) for r in rows],
                         [(1, 2, 2, 0, 0), (1, 2, 2, 1, 0), (1, 2, 2, 1, 0),
                          (1, 2, 2, 0, 0), (1, 8, 4, 1, 4), (0, 0, 0, 0, 4)])
        self.assertEqual([r["x256"] for r in rows], [32128, 32128, 34176, 32128, 32128, 32128])
        self.assertEqual([r["descriptor"] for r in rows], [0xB688, 0xB68C, 0xB68C] * 2)

    def test_865d_receiver_64_reads_the_newly_published_box_in_the_same_pass(self):
        for right in (True, False):
            for delta, y, hit in ((34, 94, 1), (35, 94, 0), (36, 94, 0), (37, 94, 0), (0, 112, 1), (0, 113, 0)):
                p = buster(self.image, 1, right)
                for _ in range(9):
                    visit(p)
                p.put(RECEIVER, 1)
                p.put(RECEIVER + 10, 0x64)
                p.put(RECEIVER + 5, 125 + delta if right else 75 - delta, 2)
                p.put(RECEIVER + 8, y, 2)
                visit(p, (0x08D7BF,))  # Before the scan consumes overlap carry.
                self.assertEqual((p.pc, p.d, p.x, p.p & C), (0x08D7BF, RECEIVER, SHOT, hit))
                self.assertEqual((p.word(RECEIVER + 0x20), p.word(SHOT + 0x20)), (0xDC0B, 0xB5EA))
                self.assertEqual((p.word(SHOT + 2), p.byte(SHOT + 0x30)), (2, 0))
                ordered = (0xD0A0, 0x018658, 0x0186F1, 0x01865D, 0xD1C1, 0x02D218, 0x08D79A, 0x08D865)
                self.assertEqual([pc for pc in p.trace if pc in ordered], list(ordered))

    def test_8623_normal_accelerates_before_stored_limit_and_reverses_without_moving(self):
        for right in (False, True):
            p = buster(self.image, 0, right)
            visit(p)
            x = 32128 if right else 19328
            sign = 1 if right else -1
            for step in range(1, 12):
                visit(p)
                speed = 1024 + 64 * min(9, step)
                x += sign * speed
                self.assertEqual(sample(p)["x256"], x)
                self.assertEqual(p.word(SHOT + 0x1A), (sign * min(1536, speed)) & 65535)
                self.assertEqual((p.byte(SHOT + 14), p.trace.count(0x08C673)), (0x81, 1))
            p.put(SHOT + 1, 4)
            visit(p)
            self.assertEqual((sample(p)["x256"], sample(p)["y256"]), (x, 24128))
            self.assertEqual((p.word(SHOT + 0x1A), p.word(SHOT + 0x1C), p.word(SHOT + 0x1E)),
                             ((-sign * 1536) & 65535, 768, 0))
            self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 0x30)), (2, 1))
            self.assertNotIn(0x08C673, p.trace)
            visit(p)
            self.assertEqual((sample(p)["x256"], sample(p)["y256"]), (x - sign * 1536, 23360))

    def test_8623_offscreen_skips_impact_but_either_contact_requests_it(self):
        for routine in (2, 6, 8):
            p = buster(self.image, 0)
            visit(p)
            p.put(SHOT + 1, routine)
            p.put(0x1E5D, 162, 2)  # A moving shot reaches integer X=129.
            p.put(SHOT + 0x33, 107, 2)
            p.put(SHOT + 0x35, 80, 2)
            visit(p)
            self.assertEqual((p.word(SHOT), p.byte(0xA0D)), (0, 0))
            self.assertNotIn(0x08C673, p.trace)
            self.assertEqual(0x08E167 in p.trace, routine != 2)
            self.assertEqual(p.byte(SHOT + 0x30), int(routine != 2))
            if routine == 2:
                self.assertEqual(p.word(0x1818), 0)
            else:
                self.assertEqual((p.word(0x1822), p.word(0x181D), p.word(0x1820), p.word(0x1832)),
                                 (0x109, 107, 80, SHOT))

    def test_pose_transfer_costs_including_the_late_full_impact_upload(self):
        # Empty the per-visit cursor, preserving the shot and pending pose.
        for weapon, launch, hit, reflect in (
            (1, [16, 16, 0, 0, 0, 0, 0, 0, 0, 0, 14, 14, 9, 0, 14, 14, 0],
             [16, 0, 0, 0, 0, 0, 16, 0, 16, 0, 0],
             [16, 0, 0, 0, 16, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]),
            (3, [0, 9, 3, 0, 3, 0, 12, 0, 12, 0, 11, 0, 12, 0, 12, 0, 11],
             [9, 0, 0, 0, 0, 9, 0, 9, 0],
             [12, 0, 0, 0, 12, 0, 0, 0, 8, 0, 0, 0, 0, 0, 0]),
        ):
            for routine, expected in ((2, launch), (8, hit), (4, reflect)):
                p = buster(self.image, weapon)
                if routine != 2:
                    for _ in range(3):
                        visit(p)
                    p.put(SHOT + 1, routine, 3)
                    p.put(SHOT + 0x33, 112, 2)
                    p.put(SHOT + 0x35, 93, 2)
                actual = []
                for _ in expected:
                    visit(p)
                    actual.append(p.byte(0x1F38))
                self.assertEqual(expected, actual, (weapon, routine))

    def test_865d_semi_cull_returns_through_the_upload_service_on_release(self):
        for weapon in (1, 3):
            p = buster(self.image, weapon)
            visit(p)
            p.put(0x1E5D, 158, 2)
            visit(p)
            self.assertEqual((p.word(SHOT + 1), p.byte(SHOT + 0x30), p.byte(SHOT + 14)), (0x408, 4, 0))
            self.assertEqual(p.trace.index(0x08C9B8) < p.trace.index(0xD859), weapon == 3)
            p.put(SHOT + 23, 0x80)  # Deliberately re-arm a pending update just before cleanup.
            visit(p)
            self.assertEqual((p.word(SHOT), p.byte(0xA0D), p.byte(0xA55)), (0, 0, 0))
            self.assertEqual(0x08C9B8 in p.trace, weapon == 1)
            self.assertEqual((p.byte(0xA4), p.byte(SHOT + 23)), (16, 0) if weapon == 1 else (0, 128))

    def test_8698_and_8b09_opposite_launch_widths_and_lethal_resume(self):
        for weapon, setup, speed in ((1, 10, 6), (3, 6, 8)):
            for right in (False, True):
                p = buster(self.image, weapon, right)
                x = 125 if right else 75
                sign = 1 if right else -1
                for step in range(setup + 2):
                    if step == 3:
                        p.put(SHOT + 1, 6)
                    visit(p)
                    self.assertEqual(p.byte(SHOT + 1), 2)
                    if step == 0:
                        self.assertEqual((p.byte(0xA55), p.byte(SHOT + 0x30)), (1, 0 if weapon == 1 else 2))
                        self.assertEqual((p.trace.count(0xD859), p.trace.count(0x08C9B8)),
                                         (1, 1) if weapon == 1 else (0, 0))
                    elif step == 3:
                        self.assertIn(0x0186A9 if weapon == 1 else 0x018AFE, p.trace)
                        self.assertEqual((p.byte(SHOT + 3), p.byte(SHOT + 0x30)), (1, 0))
                    if weapon == 3 and step:
                        width = 16 if step < setup else 8
                        widths = [(i.bus, i.m, i.x) for i in p.executed.values() if i.bus in (0x018B09, 0x018B0D, 0x018B11)]
                        self.assertEqual(widths, [(0x018B09, width, 8), (0x018B0D, width, 8), (0x018B11, 8, 8)])
                    if step >= setup:
                        self.assertEqual(p.word(SHOT + 0x1A), (sign * speed * 256) & 65535)
                    if step > setup or step == setup and weapon == 1:
                        x += sign * speed
                    self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (x, 94))

    def test_8714_and_8bb9_reflection_has_a_distinct_marker_exit(self):
        for weapon in (1, 3):
            for routine in (4, 8):
                p = buster(self.image, weapon)
                for _ in range(3):
                    visit(p)
                p.put(SHOT + 1, routine)
                p.put(SHOT + 2, 0, 2)
                p.put(SHOT + 0x33, 112, 2)
                p.put(SHOT + 0x35, 93, 2)
                last = 14 if routine == 4 else 10 if weapon == 1 else 8
                for i in range(last + 1):
                    visit(p)
                    self.assertEqual((p.byte(SHOT), p.byte(0xA0D), p.byte(0xA55)),
                                     (1, 1, 1) if i < last else (0, 0, 0))
                    self.assertEqual((sample(p)["x256"], sample(p)["y256"]), (112 * 256 + 128, 93 * 256 + 64))
                    if i == 0:
                        self.assertEqual((p.byte(SHOT + 2), p.byte(SHOT + 0x30)), (2, 1))
                        self.assertEqual(p.trace.count(0x08C690), 1)
                    if i == last - 2:
                        self.assertEqual(p.byte(SHOT + 15), 0x80)
                    if i == last - 1:
                        self.assertEqual(p.word(SHOT + 1), 0x408)
                        self.assertEqual((p.trace.count(0x08C673), p.byte(SHOT + 19)),
                                         (0, 2) if routine == 4 else (1, 1))
                    if 0 < i < last - 1:
                        order = [pc for pc in p.trace if pc in (0xD859, 0x08C673, 0x08C9B8)]
                        self.assertEqual(order, {
                            (1, 4): [0x08C673, 0xD859, 0x08C9B8], (3, 4): [0x08C673, 0x08C9B8, 0xD859],
                            (1, 8): [0xD859, 0x08C673, 0x08C9B8], (3, 8): [0xD859, 0x08C9B8, 0x08C673],
                        }[weapon, routine])

    def test_8b09_impact_dirties_the_next_pose_after_the_tile_pass(self):
        for weapon, dirty, queued in ((1, 0, 16), (3, 0x80, 0)):
            p = buster(self.image, weapon)
            visit(p)
            visit(p)
            p.put(SHOT + 1, 8, 3)
            p.put(SHOT + 0x33, 112, 2)
            p.put(SHOT + 0x35, 93, 2)
            for _ in range(7):
                visit(p)
            self.assertEqual((p.byte(SHOT + 23) & 0x80, p.byte(0xA4)), (dirty, queued))


if __name__ == "__main__":
    unittest.main()
