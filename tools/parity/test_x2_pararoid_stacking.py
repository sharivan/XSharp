"""B164/B165. Isolated rooms, mirrored actors, omission and inherited drawing state."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_x2_pararoid_stacking as stacking
from test_x2_pararoid_receivers import (
    AUX, BODY, CAP, CENTER, FIRST, INITIAL, JUNK, LIMB_A, LIMB_B, LOW, MOVING, PARTS, PLAYER,
    RISING, SECOND, START, TOP, _enemy_pass, approach, begin, fork, point, visit,
)

READY = {62: 2799, 118: 2566}
SELECTED = {
    62: {2197, 2198, 2270, 2343, 2416, 2438, 2474, 2475, 2476, 2477, 2534, 2535, 2536, 2537,
         2541, 2543, 2547, 2548, 2549, 2551, *range(2553, 2564)},
    118: {2197, 2198, 2211, 2218, 2224, 2387, 2388, 2389, 2390},
}
POSES = (0, 1, 3, 4, 10, 11, 12, 13, 19, 20, 21)
LATE = (*PARTS, BODY)


def sequence(image, marker):
    """Run all visits in order. Compare only the independent packets at the observation boundaries."""
    p = begin(image, marker)
    for n in range(START, READY[marker]+22):
        if n in SELECTED[marker] or n-READY[marker] in POSES or marker == 62 and 2475 <= n <= 2535:
            result = stacking.observe(p, n, approach(marker, n))
            packet = stacking.packet(p) if n in SELECTED[marker] or n-READY[marker] in POSES else None
            yield p, n, result, packet
        else:
            visit(p, n, approach(marker, n))


def slots(packet):
    return tuple(e.slot for e in packet)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class Stacking(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_falling_arm_reused_in_each_of_the_nine_child_slots(self):
        source = begin(self.image, 62)
        age, prior = stacking.retired_arm(source)
        self.assertEqual((age, prior[10:12], prior[55]), (28, (0x15, 6), 1))
        self.assertFalse(any(prior[:4]))
        # Reuse the complete retired record in each allocation position in turn.
        for slot in (*PARTS, AUX, CAP):
            p = stacking.reuse(source, prior, slot)
            for n in range(START, START+3):
                event = stacking.observe(p, n)
                self.assertEqual(event.tick, n-START+100)
                self.assertEqual(p.byte(slot+55), int(slot in (CENTER, AUX, CAP)))
                hidden = slot == CAP and n == 2198
                self.assertEqual(p.byte(slot+14), 1 if hidden else 129)
                self.assertEqual(slot in event.gates, not hidden)
                self.assertEqual(slot in (s.slot for s in event.stores), not hidden)
                if slot == CAP:
                    self.assertEqual((p.word(CAP+10), p.byte(CAP+18), p.byte(CAP+23)), (0x0C15, 2, 0xB2))
                    packet = stacking.packet(p)
                    expected = (() if n == START else (BODY,)) + (AUX,) + (() if hidden else (CAP,)) + PARTS
                    self.assertEqual(slots(packet), expected)
                    if hidden:
                        # A stale second word from 2197 no longer belongs to the one-entry list.
                        self.assertEqual((p.byte(0xEA), p.word(0x782)), (1, CAP))

    def _omission(self, source, n):
        # Vary the gate of just the earlier arm at fixed input and logic parity.
        for step in (1, 2):
            packets = []
            for blink in (0, 1):
                p = fork(source)
                p.put(LIMB_A+55, blink)
                event = stacking.observe(p, n+step, actors_only=True)
                packet = stacking.packet(p)
                hidden = bool(blink and event.tick & 1)
                self.assertEqual(LIMB_A in event.gates, not hidden)
                self.assertEqual(slots(packet), tuple(d for d in LATE if d != LIMB_A or not hidden))
                packets.append(packet)
            full, changed = packets
            self.assertEqual(slots(full), LATE)
            if not event.tick & 1:
                self.assertEqual(full, changed)
                continue
            arm = next(e for e in full if e.slot == LIMB_A)
            self.assertEqual(arm.stop-arm.first, 2)
            for before, after in zip((e for e in full if e != arm), changed, strict=True):
                skipped = int(before.ordinal > arm.ordinal)
                self.assertEqual((after.slot, after.mirror, after.pose, after.attempts),
                                 (before.slot, before.mirror, before.pose, before.attempts))
                self.assertEqual((after.ordinal, after.first, after.stop),
                                 (before.ordinal-skipped, before.first-2*skipped, before.stop-2*skipped))

        # Selector-only fork. The earlier arm joins the later list after the parasite.
        p = fork(source)
        p.put(LIMB_A+18, 6)
        event = stacking.observe(p, n+1, actors_only=True)
        self.assertEqual(tuple(s.slot for s in event.stores), (BODY, *PARTS))
        self.assertEqual(tuple(s.slot for s in event.stores if s.base == 0x800), (BODY, LIMB_A))
        self.assertEqual(slots(stacking.packet(p)), tuple(s for s in LATE if s != LIMB_A)+(LIMB_A,))

    def _turn(self, source, n, marker):
        for displacement in (-1, 0):
            p = fork(source)
            x = p.word(JUNK+5)
            p.put(PLAYER+5, x+displacement, 2)
            direction = 64 if displacement == 0 else 0
            for age in (1, 2):
                event = stacking.observe(p, n+age, actors_only=True)
                packet = stacking.packet(p)
                self.assertEqual(tuple(s.slot for s in event.stores), (BODY, *PARTS))
                self.assertEqual(slots(packet), LATE)
                self.assertEqual(tuple(e.mirror for e in packet),
                                 (direction,)*7 + (0 if age == 1 else direction,))
                self.assertEqual(tuple(e.stop-e.first for e in packet), (*stacking.packing.COUNTS, 2))
                self.assertEqual(p.word(JUNK+26), 0 if age == 1 else (140 if direction else 0xFF74))
            if marker == 118 and displacement == 0:
                self._return(p, x, n)

    def _return(self, p, x, n):
        # Hold one different X coordinate from the third actor pass onward.
        p.put(PLAYER+5, x-89, 2)
        for age in range(3, 281):
            if age < 278:
                _enemy_pass(p, n+age)
            else:
                event = stacking.observe(p, n+age, actors_only=True)
                self.assertEqual(tuple(s.slot for s in event.stores), (BODY, *PARTS))
                packet = stacking.packet(p)
                self.assertEqual(slots(packet), LATE)
                self.assertEqual(tuple(e.mirror for e in packet),
                                 (64 if age < 279 else 0,)*7 + (64 if age < 280 else 0,))
            self.assertEqual(p.byte(JUNK+17) & 64, 64 if age < 279 else 0, age)
        self.assertEqual((p.word(JUNK+2), point(p, JUNK)), (0x0606, (4059, 1865)))

    def _pose(self, p, age, result, packet):
        self.assertEqual(tuple(s.slot for s in result.stores), (BODY, *PARTS))
        self.assertEqual(tuple(s.selector for s in result.stores), (6,)+(4,)*7)
        self.assertEqual(slots(packet), LATE)
        expected = INITIAL
        if age == 11:
            expected = (0x80, 0x83, 0x89, 3, 0x86, 0x8C, 0x8F)
        elif age == 12:
            expected = (0x97, 0x9A, 0x89, 3, 0x9D, 0x8C, 0xA6)
        elif age >= 13:
            expected = MOVING if age < 20 else RISING
        body = 0xC9 if age < 12 else 0xCC if age < 21 else 0xCD
        self.assertEqual(tuple(e.pose for e in packet), (*expected, body))
        self.assertTrue(all(e.mirror == 0 for e in packet))
        self.assertEqual(tuple(p.word(d+32) for d in (LIMB_A, LIMB_B)), (0xC411, 0xC407))
        self.assertTrue(all(e.stop > e.first for e in packet))

    def _timer(self, source):
        # Run the same first post-contact pass twice. One different incoming clock toggles the gate.
        for n in (2476, 2477):
            p = fork(source)
            result = stacking.observe(p, n)
            self.assertEqual((result.tick, p.byte(BODY+44), point(p, BODY)), (n-2353, 59, (3017, 443)))
            self.assertEqual(BODY in result.gates, n == 2477)
            self.assertEqual(BODY in slots(stacking.packet(p)), n == 2477)

    def _first(self, p, n, result, packet):
        aux = tuple(d for d, end in ((AUX, 2555), (CAP, 2561)) if n <= end)
        visible = n > START and not (2475 <= n < 2535 and result.tick & 1)
        self.assertEqual(result.tick, (100+n-START) & 255)
        self.assertEqual(BODY in result.gates, visible)
        self.assertEqual(tuple(s.slot for s in result.stores), ((BODY,) if visible else ())+PARTS+aux)
        expected_retirement = {2555: (AUX,), 2561: (CAP,)}.get(n, ())
        self.assertEqual(result.retired, expected_retirement)
        for slot in expected_retirement:
            self.assertEqual((p.word(slot), p.byte(slot+14)), (0, 129))
        if 2475 <= n <= 2535:
            self.assertEqual((p.byte(BODY+44), p.byte(BODY+14), point(p, BODY)),
                             (2535-n, 129 if visible else 1, (3017, 443)))
            if n == 2475:
                self._timer(p)
        if packet is None:
            return
        early = (BODY,) if visible and n <= 2535 else ()
        late = (BODY,) if n >= 2536 else ()
        self.assertEqual(slots(packet), early+aux+PARTS+late)
        for e in packet:
            if e.slot in PARTS:
                self.assertEqual((e.mirror, e.attempts, e.stop-e.first),
                                 (0, stacking.packing.COUNTS[PARTS.index(e.slot)], e.attempts))
            if e.slot == BODY:
                self.assertEqual(e.mirror, 64 if n <= 2548 else 0)
                self.assertEqual(e.stop-e.first, e.attempts)
                self.assertEqual(e.attempts, 1 if n < 2270 else 8 if n < 2343 else 19 if n < 2416
                                 else 16 if n < 2536 else 2)
        self.assertEqual(tuple(p.byte(d+18) for d in PARTS), (4,)*7)
        if n >= 2536:
            self.assertEqual(p.byte(BODY+18), 6)
            self.assertEqual(p.byte(BODY+23), 0xC7 if n < 2541 else 0xC8 if n < 2548 else 0xC9)
            self.assertEqual(p.byte(AUX+23), 0x86 if n < 2541 else 0x87 if n < 2547 else 0x88)
            self.assertEqual(p.byte(CAP+23), 0xB2 if n < 2543 else 0xB3 if n < 2551 else 0xB4)

    def _second(self, p, n, result, packet):
        expected_retirement = {2218: (AUX,), 2224: (CAP,)}.get(n, ())
        self.assertEqual(result.retired, expected_retirement)
        if n < 2388:
            self.assertFalse(result.stores)
            self.assertFalse(packet)
            return
        threshold = {CENTER: 2388, LOW: 2388, TOP: 2389, FIRST: 2389, SECOND: 2389, BODY: 2389,
                     LIMB_A: 2390, LIMB_B: 2390}
        self.assertEqual(slots(packet), tuple(d for d in LATE if n >= threshold[d]))
        self.assertEqual(tuple(e.slot for e in packet if e.first == e.stop),
                         tuple(d for d in (LIMB_A, LIMB_B, LOW) if n >= threshold[d]))

    def _room(self, marker, rows):
        seen = []
        for p, n, result, packet in rows:
            seen.append(n)
            age = n-READY[marker]
            if age >= 0:
                self._pose(p, age, result, packet)
                if age == 0:
                    self._omission(p, n)
                    self._turn(p, n, marker)
            elif marker == 62:
                self._first(p, n, result, packet)
            else:
                self._second(p, n, result, packet)
        expected = SELECTED[marker] | {READY[marker]+age for age in POSES}
        if marker == 62:
            expected |= set(range(2475, 2536))
        self.assertEqual(seen, sorted(expected))

    def test_tube_gate_handoff_fallthrough_and_first_walk(self):
        self._room(62, sequence(self.image, 62))

    def test_second_admission_and_reverse_turn(self):
        self._room(118, sequence(self.image, 118))


if __name__ == "__main__":
    unittest.main()
