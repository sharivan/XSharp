"""P04. Attribute all X3 $0B player sparks to their specific callers."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word
from native_x3_catfish_scheduler import replay_tasks
from native_x3_frost_post import catfish
from test_x3_movement_sparks import ACTIONS, PLAYER, SLOTS, issue


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
# Per-subtype admissions, occupied samples and earlier dust reservations.
TOTALS = {
    BEGIN: ((0, 11, 0, 0), (0, 140, 0, 0), 2),
    CLIMB: ((0, 5, 1, 4), (0, 60, 6, 40), 3),
    HEART: ((0, 2, 2, 0), (0, 30, 21, 0), 0),
    NEONS: ((0, 2, 1, 8), (0, 22, 13, 80), 0),
    FROST: ((2, 37, 2, 0), (34, 454, 26, 0), 7),
    TORNADO: ((1, 9, 0, 0), (17, 96, 0, 0), 0),
}
UP = {CLIMB: (819, 877), NEONS: (365, 423, 521, 579)}
ZERO = {FROST: (3187, 3565), TORNADO: (1427,)}


def request(previous, row):
    # In these runs each qualifying dispatch remains in its action.
    # $04:86E6 consumes the new marker. The three dash paths consume
    # the marker from before the player animation step.
    action = row[0x09DA]
    if action != previous[0x09DA] or action not in ACTIONS:
        return None
    sub = ACTIONS.index(action)
    marker = row[0x09E7] & 1 if sub == 0 else previous[0x09E7] & 0x40
    if marker:
        return sub
    return None


def allocate(p, previous, row, active, sub):
    p.d = PLAYER
    for j in range(0x09C2, 0x09CB):
        p.put(j, previous[j])
    for j in (0x09DD, 0x09E0, 0x1F40):
        p.put(j, word(previous, j), 2)
    for j in (0x09E9, 0x0A48, 0x0A86, 0x0A4D, 0x0A8E, 0x0A7A, 0x0A41, 0x1FD1):
        p.put(j, previous[j])
    p.put(0x09CC, row[0x09CC])
    p.put(0x09E7, row[0x09E7] if sub == 0 else previous[0x09E7])
    for slot in SLOTS:
        if slot not in active:
            for j in range(32):
                p.put(slot + j, previous[slot + j])
    dust = False
    if sub == 1:
        p.run(0x04B42F)
        dust = 0x04B45A in p.trace
    free = next(s for s in SLOTS if not p.word(s))
    issue(p, sub)
    return free, dust


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class Sparks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_all_four_subtypes_until_retirement(self):
        held = restricted = retained = 0
        for name, expected in TOTALS.items():
            scene = load_scene(ROOT, name)
            p = Probe(self.image, db=6)
            p._ram.update(catfish(self.image))
            previous = scene.sample(0)
            active = {}
            births, occupied = [0] * 4, [0] * 4
            earlier = 0
            self.assertFalse(any(previous[s] and previous[s + 10] == 11 for s in SLOTS))
            for t in range(1, len(scene)):
                row = scene.sample(t)
                advanced = row[0x09CC] != previous[0x09CC]
                if advanced and (sub := request(previous, row)) is not None:
                    slot, dust = allocate(p, previous, row, active, sub)
                    earlier += dust
                    self.assertEqual((p.word(slot), p.word(slot + 10)), (1, 11 + 256 * sub))
                    active[slot] = (sub, t)
                    births[sub] += 1
                    retained += bool(p.byte(slot + 4) or p.byte(slot + 7))
                for j in (0x09DD, 0x09E0, 0x1E5D, 0x1E60):
                    p.put(j, word(row, j), 2)
                p.put(0x09DA, row[0x09DA])
                for slot, (sub, born) in list(active.items()):
                    if advanced:
                        p.d = slot
                        for j in range(0xE8, 0xEE):
                            p.put(j, 0)
                        if row[0x1F29]:
                            p.run(0x80DB34, stop=(0x80DB4F,))
                        else:
                            p.run(0x80DB13, stop=(0x80DB1E,))
                        self.assertIn(0x01F5BC, p.trace)
                    actual = bytes(p.byte(slot + j) for j in range(32))
                    if actual != row[slot:slot + 32]:
                        self.fail(f"{name} t{t} effect differs at ${slot:04X}")
                    if p.byte(slot):
                        occupied[sub] += 1
                        self.assertEqual(p.byte(slot + 14), 0 if t == born and sub != 3 else 129)
                        held += not advanced
                        restricted += bool(row[0x1F29])
                    else:
                        self.assertIn(0x01F61F, p.trace)
                        del active[slot]
                self.assertEqual(set(active), {s for s in SLOTS if row[s] and row[s + 10] == 11})
                previous = row
            self.assertFalse(active)
            self.assertEqual((tuple(births), tuple(occupied), earlier), expected)
        self.assertEqual((held, restricted, retained), (2, 3, 84))

    def test_real_callers_and_paired_upward_requests(self):
        cases = {BEGIN: (481, 1028), **ZERO, **UP}
        for name, frames in cases.items():
            scene = load_scene(ROOT, name)
            for first in frames:
                last = first + (name in UP)
                # Neons 423 needs the earlier task writes in the worker window.
                start = 388 if name == NEONS and first == 423 else first
                for t, p in replay_tasks(self.image, scene, start, last, vectors(name)):
                    if t < first:
                        continue
                    if name == BEGIN:
                        caller = 0x048AAE
                        self.assertLess(p.trace.index(0x04B45A), p.trace.index(caller))
                    elif name in ZERO:
                        caller = 0x0486F4
                        self.assertEqual(p.byte(0x09DA), 0x0E)
                    else:
                        caller = 0x048C6D
                        self.assertEqual(p.trace.count(0x01F623), t - first + 1)
                        self.assertEqual(p.byte(0x09E7), 0x44 if t == first else 5)
                    order = [caller, 0x04B497, 0x04B4A4, 0x01F5D9, 0x01F5DE]
                    positions = [p.trace.index(pc) for pc in order]
                    self.assertEqual(positions, sorted(positions))
