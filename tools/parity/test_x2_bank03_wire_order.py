"""X2 USA Wire Sponge hook and link clocks through the regular scheduler."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank03_wire import (
    BODY, COUNT, HOOK, LINK, SIGNAL, clear_queues, combat, guard_link_samples,
)
from native_placements import DIRECTORIES, decode_directory
from test_x2_bank01_pickups import foreground


def scheduled_visit(p, t, extra=None):
    """Run every CPU instruction from the weapon selection to the end of small effects."""
    clear_queues(p)
    p.d = 0
    p.put(0x09CC, t & 255)
    hooks = {0x849D: lambda c: None, 0x8457: lambda c: None}
    if extra:
        hooks.update(extra)
    p.run(0xCEAB, stop={0xCF3C}, hooks=hooks, limit=20000)
    if [pc for pc in p.trace if pc in (0xD15A, 0xD1C1, 0xD008)] != [0xD15A, 0xD1C1, 0xD008]:
        raise ValueError("Expected all three unrestricted scans in scheduler order")
    return p.trace


def _guard_row(p):
    return dict(hook=p.word(HOOK + 5) if p.byte(HOOK) else None,
                extension=p.byte(COUNT), signal=p.byte(SIGNAL),
                links=tuple(p.word(a + 5) if p.byte(a) else None for a in range(LINK, LINK + 320, 32)),
                body=p.word(BODY + 2), returning=p.trace.count(0x03EE60))


def scheduled_guard_link_samples(image, player_x=150):
    """Count the cast marker on combat visit 144 as zero. Same inputs as guard_link_samples."""
    p = combat(image, player_x)
    p.put(0x1E59, 4)  # Hold the camera via the native $00:DE40 return.
    rows = {}
    for t in range(1, 187):
        trace = scheduled_visit(p, t)
        if p.word(0x09DD) != player_x:
            raise ValueError("Unexpected camera clamp")
        if 0x03EE3D in trace or 0x03EE4F in trace:
            raise ValueError("Unexpected ordinal wait path")
        if t >= 144:
            rows[t - 144] = _guard_row(p)
    return rows



def _room(image, stage, index, left, top):
    p = foreground(image, stage)
    event = decode_directory(image, DIRECTORIES["X2"])[stage][2][index]
    if (event.kind, event.selector, event.parameter) != (3, 0x23, 0):
        raise ValueError("Unexpected Wire Sponge placement")
    p.put(BODY, 1)
    p.put(BODY + 10, event.selector)
    for addr, value in ((BODY + 5, event.x), (BODY + 8, event.y), (0x1E5D, left),
                        (0x1E60, top), (0x09DD, left), (0x09E0, top)):
        p.put(addr, value, 2)
    p.put(0x1F39, 1)
    p.put(0x1E59, 4)  # Keep the same camera for both visit orders.
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank03WireOrder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_red_addition_ends_before_contact_boost(self):
        p = combat(self.image)
        p.put(0x1E59, 4)
        p.put(BODY + 2, 10)
        p.put(0x7FCD94, 1)
        for t in range(1, 450):
            scheduled_visit(p, t)
            self.assertEqual(p.byte(0xCA), 0x10 if 241 <= t < 259 else 0, t)
            self.assertEqual(p.byte(BODY + 17) & 14, 0, t)
        self.assertEqual((p.byte(BODY + 38), p.word(0x7FCD95)), (7, 600))

    def test_guard_marker_sets_links_before_the_main_hook_moves(self):
        old = guard_link_samples(self.image)
        rows = scheduled_guard_link_samples(self.image)
        self.assertEqual(set(rows), set(range(43)))
        self.assertEqual(rows[0], dict(hook=208, extension=10, signal=0, links=(182,) * 10,
                                       body=0x0606, returning=0))
        for n in range(1, 41):
            self.assertEqual(rows[n], old[n - 1], n)
        self.assertEqual((rows[20]["hook"], rows[20]["signal"]), (41, 0))
        self.assertEqual((rows[21]["hook"], rows[21]["signal"]), (41, 1))
        self.assertEqual(rows[21]["links"], tuple(182 - 14 * i for i in range(10)))
        self.assertEqual(rows[22]["links"], tuple(189 - 14 * i for i in range(10)))
        self.assertEqual((rows[22]["extension"], rows[22]["returning"]), (1, 10))
        self.assertEqual(rows[41], dict(hook=174, extension=10, signal=2, links=(None,) * 10,
                                        body=0, returning=1))
        self.assertEqual(rows[42], dict(hook=None, extension=11, signal=2, links=(None,) * 10,
                                        body=6, returning=0))

    def test_raised_hand_precedes_the_ceiling_hook_and_links(self):
        p = _room(self.image, 2, 107, 6144, 0)
        for t in range(309):
            if t == 1:
                p.put(0x40, 0)
            if t == 271:
                p.put(0x09DD, 6294, 2)
                p.put(0x09D6, 14, 2)  # Select the ceiling attack after landing.
            scheduled_visit(p, t)
            if t >= 302:
                self.assertEqual([(p.byte(slot + 11), p.byte(slot + 18)) for slot in (BODY, HOOK, LINK)],
                                 [(0, 4), (4, 6), (4, 8)])

    def test_entry_snap_and_guard_owner_release_in_both_placed_rooms(self):
        for stage, index, left, top, x, y, land, count, release, reverse in (
            (2, 107, 6144, 0, 6352, 166, 83, 254, 270, 21),
            (12, 19, 768, 1024, 960, 1174, 75, 255, 262, 18),
        ):
            p = _room(self.image, stage, index, left, top)
            for t in range(release + 1):
                if t == 1:
                    p.put(0x40, 0)  # Supply the first completed loader poll.
                tr = scheduled_visit(p, t)
                self.assertEqual((p.word(0x1E5D), p.word(0x1E60), p.word(0x09DD)), (left, top, left))
                self.assertEqual(0x03D9D5 in tr, t == land + 23)
                if t == 1:
                    self.assertEqual((p.byte(HOOK), p.byte(HOOK + 1), p.byte(COUNT)), (1, 0, 11))
                if t in (2, 67, 68):
                    self.assertEqual(p.byte(HOOK + 1), 2 if t < 68 else 4)
                if t == 2:
                    self.assertEqual([p.byte(slot + 18) for slot in (BODY, HOOK, LINK)], [4, 6, 8])
                if t == land:
                    self.assertEqual((p.word(BODY + 8), p.byte(COUNT), p.byte(SIGNAL)), (y, count, 1))
                if t == land + 23:
                    self.assertEqual(p.byte(HOOK + 18), 2)
                    self.assertLess(tr.index(0x03D9D5), tr.index(0x049C01))
                    self.assertEqual((p.byte(HOOK + 58), p.word(HOOK + 8), p.byte(BODY + 3)), (20, y, 8))
                if t == land + 24:
                    self.assertEqual(p.byte(HOOK + 58), 19)
                if t == land + 43:
                    self.assertEqual((p.byte(HOOK + 1), p.byte(HOOK + 58)), (8, 60))
                if t == land + 103:
                    self.assertEqual(p.byte(HOOK), 0)
                self.assertEqual(p.byte(BODY + 1) == 2, t == release)
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.byte(COUNT)), (x, y, count))
            p.put(0x09DD, x - 58, 2)
            p.put(0x09D6, 11, 2)
            choose = 2 * reverse - 1
            for k in range(1, 144 + choose + 2):
                tr = scheduled_visit(p, release + k)
                self.assertEqual((p.word(0x1E5D), p.word(0x1E60), p.word(0x09DD)), (left, top, x - 58))
                n = k - 144
                if k in (2, 3):
                    self.assertEqual((p.byte(HOOK), p.byte(HOOK + 1)), (1, 0 if k == 2 else 2))
                if k in (121, 122):
                    self.assertEqual((p.byte(BODY + 3), p.byte(HOOK + 2)), (4, 0 if k == 121 else 2))
                if n < 0:
                    continue
                row = _guard_row(p)
                if n in (0, 1):
                    self.assertEqual([p.byte(slot + 18) for slot in (BODY, HOOK, LINK)], [4, 2 if n == 0 else 0, 8])
                self.assertEqual(row["signal"], 0 if n < reverse else 1 if n < choose else 2)
                if n == 0:
                    self.assertEqual((row["hook"], row["links"], row["extension"]), (x, (x - 26,) * 10, 10))
                if n == 1:
                    self.assertEqual((row["hook"], p.word(HOOK + 8)), (x - 34, y - 7))
                if n == reverse:
                    self.assertIn(0x03D7FD, tr)
                    self.assertEqual(0x08CB5C in tr, stage == 12)
                    self.assertEqual(row["hook"], x - 34 - 7 * (reverse - 2))
                    self.assertEqual(row["links"][-1], x - 26 - 7 * (reverse - 3))
                if n == reverse + 1:
                    self.assertEqual(row["returning"], 10)
                    self.assertEqual(row["links"][-1], x - 26 - 7 * (reverse - 4))
                if n == choose:
                    self.assertLess(tr.index(0x03D85A), tr.index(0x04A258))
                    self.assertLess(tr.index(0x04A258), tr.index(0x03EDB2))
                    self.assertEqual((row["hook"], row["body"], row["links"]), (x - 34, 0, (None,) * 10))
                    self.assertEqual(p.word(LINK + 9 * 32 + 5), x - 12)
                if n == choose + 1:
                    self.assertLess(tr.index(0x03D70E), tr.index(0xD1C1))
                    self.assertEqual((row["hook"], row["extension"]), (None, 11 if stage == 2 else 10))


if __name__ == "__main__":
    unittest.main()
