"""B52. Interleave the native Sigma actor passes with the OBJ 2 and flash workers."""

from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_defeat_ink import ROWS, changed_indices, ink_profile, pose_ids
from native_probe import Probe
from test_x3_boss_defeat import advance, player_visit
from test_x3_defeat_priority import BURST, SMOKE, submit
from test_x3_sigma_defeat import CAP, KAISER, contact, prepare_sigma
from test_x3_sigma_priority import rebuild


# The post visit is also the first admission of the later task slot.
FORMS = ((CAP, "CapSigma", 95, 8), (KAISER, "KaiserSigma", 154, 1))
WHITE = (162, 163, 172, 173, 182, 183)
WINDOW = range(154, 186)
BURSTS = (1, 17, 33, 49, 65, 79, 93, 107, 121, 135, 149, 163, 175)


class PaletteSlot(Probe):
    """Share WRAM, keeping slot $20's return checks across scheduler yields."""

    def __init__(self, actor):
        super().__init__(actor.image, db=6)
        self._ram = actor._ram
        self.frames = []

    def _call_stack(self):
        return self.frames

    def step(self):
        self.x = 0x20
        self.run(0x00810D, stop=(0x00811B,), limit=50000)


def row(p, address=0x0440):
    return tuple(p.word(address + 2 * i) for i in range(16))


def submissions(p):
    """Read only live $02/$05 and $09/$80 records in the three checked queues."""
    entries = []
    for queue in range(3):
        for j in range(p.byte(0xE8 + queue)):
            slot = p.word(0x0700 + 64 * queue + 2 * j)
            if 0x1818 <= slot < 0x1D18 and p.word(slot + 10) in (SMOKE, BURST):
                entries.append((p.word(slot + 10), p.byte(slot + 18), queue, p.byte(slot + 17),
                                p.byte(slot + 22), p.byte(slot + 23) & 127))
    if entries and submit(p) != [record[:4] for record in entries]:
        raise AssertionError("Effect order or attributes changed at the CPU submission boundary")
    return entries


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class SigmaDefeatColors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        p = Probe(cls.image, db=6)
        cls.normal, cls.active = (row(p, address) for address in ROWS["X3"])

    def test_two_lethal_hits_through_both_live_flash_groups(self):
        changed = changed_indices(self.image, "X3")
        self.assertEqual(changed, frozenset((2, 3, 4, 5, 6, 12)))
        self.assertEqual(self.normal[0], self.active[0])
        counts = {}
        for group in (8, 23):
            for pose in set(pose_ids(self.image, "X3", group)):
                profile = ink_profile(self.image, "X3", group, pose)
                self.assertNotIn(12, profile)
                if group == 23:
                    self.assertFalse(changed.intersection(profile))
                counts[group, pose] = (profile.total(), sum(profile[i] for i in changed))
        for i in range(2, 7):
            self.assertGreater(self.normal[i] & 31, self.normal[i] >> 10 & 31)
            self.assertLess(self.active[i] & 31, self.active[i] >> 10 & 31)
        for actor, name, post, flags in FORMS:
            with self.subTest(boss=name):
                self.check_visits(actor, post, flags, counts)

    def check_visits(self, actor, post, flags, counts):
        p = prepare_sigma(self.image, actor)
        self.assertEqual(rebuild(p), (2, 32, 34))
        # Slot $20 has its own boot directory stack. The actor fixture supplies
        # only the main stack and the entry used for the later dialogue.
        p.put(0x56, p.word(0x06806B), 2)
        for i, color in enumerate(self.normal):
            p.put(0x0440 + 2 * i, color, 2)
        p.put(0x0302, 0, 2)
        contact(p, int(actor == KAISER))
        self.assertIn(0x04CF5C, p.trace)
        worker = PaletteSlot(p)
        attribute = 0x34 if actor == KAISER else 0x24
        new, white, totals = [], [], Counter()
        for t in range(1, post + 186):
            age = t - post
            if p.byte(0x0A7B) & 128:
                player_visit(p)
            p.put(0x1F38, 0)
            advance(p, t)
            self.assertEqual(0x3FE2D3 in p.trace, age == -1, t)
            self.assertEqual(0x3FE21B in p.trace, age == 0, t)
            if age == -1:
                self.assertIn(0x01805B, p.trace)
                self.assertEqual(p.trace.count(0x0180A4), 16)
                self.assertEqual([a for a, _ in p.writes if 0x0440 <= (a & 65535) < 0x0460],
                                 list(range(0x060440, 0x060460)))
                self.assertEqual(p.word(0x50), 0)
            if age == 0:
                self.assertEqual((p.word(0x50), p.word(0x52)), (0x0101, 0x96F6))
            self.assertTrue(row(p) == (self.active if age >= -1 else self.normal), t)
            if age >= -1:
                self.assertEqual((p.byte(0x1F5D), p.byte(0x09E9)), (flags, 0x22))
            p.d = 0
            p.run(0x00DA16, stop=(0x00DA23,), limit=17000)
            if 0x01F320 in p.trace:
                self.assertIn(0x01F329 if actor == KAISER else 0x01F32D, p.trace)
                new.append(age)
            entries = submissions(p) if -1 <= age <= 2 or age in WINDOW else []
            if age >= 0:
                worker.step()
                if age == 0:
                    self.assertIn(0x0096F6, worker.trace)
                self.assertEqual(p.byte(0x58), 0 if age < 62 else 1 if age < 154 else 2)
                self.assertTrue(row(p) == self.active, t)
                if p.word(0x0302) == 0x7FFF:
                    white.append(age)
            if age in (-1, 0):
                self.assertEqual(entries, [])
            if age == 1:
                self.assertEqual([e[5] for e in entries if e[0] == BURST], [5])
                self.assertEqual(counts[8, 5], (208, 208))
            for effect, priority, queue, attr, group, pose in entries:
                if effect == BURST:
                    self.assertEqual((priority, queue, attr, group), (0, 1, attribute, 8))
                else:
                    self.assertEqual((priority, queue, attr, group), (255, 0, 0x24, 23))
            if age in WINDOW:
                self.assertEqual(p.word(0x0302), 0x7FFF if age in WHITE else 0x7FE0)
                key = "white" if age in WHITE else "cyan"
                for effect, _, _, _, group, pose in entries:
                    size, changed = counts[group, pose]
                    totals[key, effect, "records"] += 1
                    totals[key, effect, "opaque"] += size
                    totals[key, effect, "changed"] += changed
        self.assertEqual(tuple(new), BURSTS)
        self.assertEqual(tuple(white), (70, 71, 80, 81, 90, 91, *WHITE))
        for key, records, opaque, changed in (("cyan", 44, 19902, 8802), ("white", 9, 4056, 2032)):
            self.assertEqual((totals[key, BURST, "records"], totals[key, BURST, "opaque"],
                              totals[key, BURST, "changed"]), (records, opaque, changed))
            self.assertEqual(totals[key, SMOKE, "changed"], 0)
        self.assertEqual(sum(totals[key, SMOKE, "records"] for key in ("white", "cyan")), 256)
        self.assertEqual(sum(totals[key, SMOKE, "opaque"] for key in ("white", "cyan")), 15128)


if __name__ == "__main__":
    unittest.main()
