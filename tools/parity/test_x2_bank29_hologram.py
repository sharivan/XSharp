"""X2 USA capsule world, portrait, small window and suspended text worker."""

from collections import deque
from dataclasses import dataclass
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_dialogue_programs as dialogue
from native_probe import Probe


BODY = 0x0D18
WORLD = BODY + 64
PORTRAIT = WORLD + 64
WINDOW = 0x1838
MESSAGES = {1: 13, 6: 12, 7: 11, 8: 14, 11: 25}


def text_states(image, selector, start_visit, start_held_from):
    """Capture the two status bytes at real suspension sites, never the message data."""
    profile = dialogue.PROFILES["X2"]
    p = dialogue.Reader(image, profile, selector, "start")
    p.put(profile.buttons, 0x1000 if start_visit >= start_held_from else 0, 2)
    p.put(0x09CC, start_visit & 255)
    p.run(profile.register)
    p.put(0xA0, 0x30)
    states = deque()

    def suspend(c, counted=False):
        count = (c.a & 255 or 256) if counted else 1
        states.extend([(2, c.byte(0x1F50), c.byte(0x1F51))] * count)
        resume = start_visit + len(states)
        c.put(profile.buttons, 0x1000 if resume >= start_held_from else 0, 2)
        c.put(0x09CC, resume & 255)
        c.put(0xA5, 0)

    p.run(profile.task, stop={profile.end},
          hooks={profile.suspend: suspend, profile.suspend + 12: lambda c: suspend(c, True)}, limit=350000)
    if p.pc != profile.end or (p.byte(0x60), p.byte(0x1F50), p.byte(0x1F51)) != (0, 0, 1):
        raise ValueError("Text did not clear the task and visibility signals")
    states.append((0, 0, 1))
    return states


def prepare(image, stage):
    """Allocate the world child from a controlled capsule and isolate the parent."""
    p = Probe(image, d=BODY, db=6)
    p.put(BODY, 1)
    p.put(BODY + 5, 128, 2)
    p.put(BODY + 8, 102, 2)
    p.put(0x1FAD, stage)
    p.run(0x2997BF)
    if (p.word(WORLD), p.word(WORLD + 10), p.word(WORLD + 5), p.word(WORLD + 8)) != (1, 0x5C, 128, 112):
        raise ValueError("Unexpected hologram allocation")
    # Reserve the capsule's slot for word-based searches but skip its own actor scan.
    p.put(BODY, 0x0100, 2)
    p.put(0x1818, 0x0100, 2)  # Reserve the first small slot the same way.
    p.put(0x7F8112, 0x0600, 2)  # Controlled tile base for transfer accounting.
    return p


@dataclass(frozen=True)
class Visit:
    t: int
    actor: tuple
    small: tuple
    blink: tuple
    speech: tuple
    window: tuple
    upload: int
    after: tuple


def capsule_visits(image, stage, *, early_drain=False, start_held_from=1):
    """One actor scan, then the small slots, then one text visit if registered.

    The separate task's status timeline is replayed after the small scan.
    Its resource gate accepts $00..$3F. Queue consumption between visits
    is explicit. The control clears the resource count before the request visit's small scan.
    """
    p = prepare(image, stage)
    states = deque()
    for t in range(1, 1601):
        p.d = 0
        for a in (0xA4, 0xA5, 0x1F38, 0x09D3):
            p.put(a, 0)
        p.put(0x09CC, t & 255)
        before = (p.byte(WORLD + 0x35), p.byte(WORLD + 0x34))
        old = (p.byte(0x60), p.byte(0x1F51), p.byte(WORLD + 0x36))
        p.run(0xCEE4, stop={0xCF2F}, limit=16000)
        actor = tuple(p.trace)
        upload = p.byte(0x1F38)
        if 0x29B485 in actor:
            counts = [v for bus, v in p.writes if bus & 65535 == 0x1F38]
            if counts != [8, 16] or p.byte(0xA4) != 16:
                raise ValueError("Unexpected handoff from pose upload to window")
            if p.byte(WINDOW + 6) != MESSAGES[stage]:
                raise ValueError("Unexpected stage message")
            if early_drain:
                p.put(0x1F38, 0)
        blink = (*before, p.byte(WORLD + 0x35), p.byte(WORLD + 0x34))
        speech = (*old, p.byte(WORLD + 0x36), p.byte(WORLD + 0x13), p.byte(PORTRAIT + 0x36))
        p.run(0xCF2F, stop={0xCF3C}, limit=26000)
        small = tuple(p.trace)
        window = tuple(p.byte(WINDOW + k) for k in (1, 2, 0x1A, 0x1B))
        if 0xEA07 in small:
            if p.byte(0x60) != 1 or p.byte(0x1F38) >= 64 or states:
                raise ValueError("Unexpected text startup precondition")
            states = text_states(image, p.byte(WINDOW + 6), t, start_held_from)
        if states:
            for a, value in zip((0x60, 0x1F50, 0x1F51), states.popleft()):
                p.put(a, value)
        after = tuple(p.byte(a) for a in (0x60, 0x1F50, 0x1F51, 0x1F3F))
        yield Visit(t, actor, small, blink, speech, window, upload, after)
        if not p.byte(WORLD):
            if states or p.byte(WINDOW) or p.byte(PORTRAIT):
                raise ValueError("Unfinished window or portrait at retirement")
            return
    raise ValueError("Unfinished hologram")


def events(visits):
    """Measure the first visit for each instruction and the draw counts."""
    markers = (0x29B485, 0x02E52C, 0x02E54B, 0x02E552, 0x02E62C, 0x29B571, 0x29B52E,
               0x29B545, 0x02E63D, 0x02E66E, 0x29B4AF, 0x29B4E8, 0x29B4FD, 0x29B509)
    start = {}
    world_draw = portrait_draw = 0
    for v in visits:
        for pc in markers:
            if pc in v.actor or pc in v.small:
                start.setdefault(pc, v.t)
        if v.after[:3] == (0, 0, 1):
            start.setdefault("finished", v.t)
        world_draw += int(0x29B423 in v.actor)
        portrait_draw += int(0x29B43B in v.actor)
        removed = v.t
    return [*(start[k] for k in markers), start["finished"], removed, world_draw, portrait_draw]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank29Hologram(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_world_transfer_reaches_first_window_gate_before_font(self):
        for stage in MESSAGES:
            with self.subTest(stage=stage):
                visits = capsule_visits(self.image, stage)
                for t in range(1, 42):
                    v = next(visits)
                    if t == 38:
                        self.assertLess(v.actor.index(0x29B485), v.actor.index(0x29B423))
                        self.assertLess(v.actor.index(0x29B423), v.actor.index(0x08C9B8))
                        self.assertEqual(v.actor.count(0x08CA01), 2)
                        self.assertEqual(v.upload, 16)
                        self.assertIn(0x02E524, v.small)
                        self.assertNotIn(0x02E52C, v.small)
                        self.assertEqual(v.window, (0, 0, 0, 0))
                    if t in (39, 40, 41):
                        self.assertEqual(v.upload, 0)
                        self.assertIn({39: 0x02E52C, 40: 0x02E54B, 41: 0x02E552}[t], v.small)
                self.assertEqual(v.window, (1, 0, 0, 0))

    def test_world_blink_does_not_block_transfers_or_the_portrait(self):
        recorded = list(capsule_visits(self.image, 1))
        self.assertEqual(events(recorded), [38, 39, 40, 41, 130, 132, 133, 216, 216, 265, 266, 267, 285,
                                            303, 215, 304, 227, 84])
        for v in recorded[1:-1]:
            old, count, hidden, remaining = v.blink
            self.assertEqual(bool(old), v.t % 4 == 1)
            self.assertEqual(0x29B423 in v.actor, not old)
            self.assertEqual((hidden, remaining), (old, count - 1) if count > 1 else (1 - old, 3 if old else 1))
            self.assertIn(0x29B437, v.actor)
            self.assertEqual(0x29B43B in v.actor, 133 <= v.t <= 216)
        for t in (169, 297):
            v = recorded[t - 1]
            self.assertEqual((v.blink, v.upload), ((1, 1, 0, 3), 16))
            self.assertNotIn(0x29B423, v.actor)
            self.assertIn(0x08CA01, v.actor)
        self.assertEqual(recorded[128].window, (1, 0, 88, 48))
        self.assertEqual(recorded[129].window, (1, 2, 88, 48))
        self.assertEqual(recorded[264].window, (1, 6, 39, 0))
        for t, current, old in ((138, 1, 0), (167, 0, 1), (168, 1, 0), (169, 0, 1)):
            v = recorded[t - 1]
            self.assertEqual(v.speech, (2, current, old, current, 7, current))
            self.assertIn(0x29B4CE if old else 0x29B4C6, v.actor)
            self.assertIn(0x29B55D if old else 0x29B555, v.actor)
        self.assertEqual(recorded[214].after, (0, 0, 1, 128))
        for v in recorded[215:265]:
            self.assertIn(0x29B4D8, v.actor)
            self.assertNotIn(0x29B4D4, v.actor)
            self.assertEqual(v.speech[:5], (0, 1, 1, 1, 7))
        self.assertEqual(recorded[264].after, (0, 0, 1, 0))
        self.assertIn(0x29B4AF, recorded[265].actor)

    def test_draining_the_request_visit_once_shifts_the_lifetime(self):
        self.assertEqual(events(capsule_visits(self.image, 1, early_drain=True)),
                         [38, 38, 39, 40, 129, 131, 132, 215, 215, 264, 265, 266, 284, 302, 214, 303, 226, 84])

    def test_idle_slot_latches_even_a_changed_mouth_before_window_release(self):
        p = prepare(self.image, 1)
        p.run(0xD1C1)
        p.d = WORLD
        p.put(WORLD + 2, 2)
        p.put(WORLD + 3, 1)
        p.put(WORLD + 0x36, 0)
        p.put(0x1F3F, 128)
        p.put(0x1F51, 1)
        p.put(0x60, 0)
        p.run(0x29B4AA)
        self.assertEqual(p.byte(WORLD + 0x36), 1)
        self.assertFalse({0x29B4BE, 0x08C690, 0x08C673} & set(p.trace))
        p.put(0x1F3F, 0)
        p.put(0x1F51, 0)
        p.run(0x29B4AA)
        self.assertEqual((p.word(WORLD + 2), p.byte(WORLD + 0x36)), (4, 1))
        self.assertNotIn(0x29B4D8, p.trace)

    def test_late_start_keeps_the_one_visit_offset_across_mouth_changes(self):
        for early in (False, True):
            delay = int(early)
            records = list(capsule_visits(self.image, 1, early_drain=early, start_held_from=221))
            expected = [38, 39, 40, 41, 130, 132, 133, 304, 304, 353, 354, 355, 373, 391, 303, 392, 293, 172]
            self.assertEqual(events(records),
                             [expected[0], *(v - delay for v in expected[1:-1]), expected[-1]])
            changes = [v.t for v, old in zip(records[1:], records) if v.after[2] != old.after[2]]
            self.assertEqual(changes, [t - delay for t in (225, 254, 255, 256, 262, 291, 292, 293, 302)])
            self.assertEqual([v.t for v in records if 0x29B4C2 in v.actor], [t + 1 for t in changes])
