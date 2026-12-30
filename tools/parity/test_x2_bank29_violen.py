"""X2 USA Violen room entry, buster damage and the two defeat routes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_placements as placements
from native_probe import M, X
from test_x2_bank01_buster import SHOT
from test_x2_bank01_pickups import foreground
from test_x2_boss_victory import STATUS, clear_queues
from test_x2_water import launch


FIRST = 0x0D18
PLAYER = 0x09D8
EVENTS = {1: (116, 0x29D989, 0x36, 3968, 560), 9: (103, 0x29F807, 0x5A, 2768, 16)}


def room(image, stage, seen=True):
    """Use the two static layouts and the decoded event. Stop before the audio tail."""
    p = foreground(image, stage)
    p.d = FIRST
    index, address, actor, x, y = EVENTS[stage]
    e = placements.decode_directory(image, placements.DIRECTORIES["X2"])[stage][2][index]
    if (e.address, e.kind, e.selector, e.parameter, e.x, e.y) != (address, 3, actor, 0, x, y):
        raise ValueError("Wrong Violen or roaming Hunter event")
    launch(p, p.d, e)
    p.put(0x09D6, 0x634B, 2)
    p.put(0x09FF, 16)
    p.put(0x1FD1, 16)
    for a, value in zip((0x09DD, 0x09E0, 0x1E5D, 0x1E60),
                        (3920, 681, 3840, 512) if stage == 1 else (2624, 164, 2560, 0)):
        p.put(a, value, 2)
    if stage == 1:
        p.put(0x1FD8, 0x21 if seen else 1)
        p.run(0x04B793, stop={0xAD18})
        if (p.pc, p.byte(0x1F18)) != (0xAD18, 0x12):
            raise ValueError("Unexpected resource request")
        # Acknowledge the frozen room load with $0040 already clear.
        p.run(0xD211)
        p.d = p.word(FIRST + 0x38)
        if (p.d, p.word(p.d + 10)) != (FIRST + 64, 0x5A):
            raise ValueError("Missing roaming Violen body")
    p.run(0x29A295, stop={0x29A301})
    return p, p.d, p.word(p.d + 12)


def tick(p, t, *, small=True, music=None):
    """Run regular/restricted pool selection. The target stays still between commands."""
    clear_queues(p)
    p.put(0x09CB, t & 255)
    def request(c):
        if music is not None:
            music.append((t, c.a & 255))

    p.run(0xCE8C, stop={0xCF10}, hooks={0x089428: lambda c: None, 0x8457: request}, limit=24000)
    trace = list(p.trace)
    if small:
        p.run(0xCF2F, stop={0xCF3C}, limit=26000)
        trace.extend(p.trace)
    return trace


def center_buster(p, d, hp):
    """Place the player for a real first-slot launch on the next weapon pass."""
    p.put(d + 0x27, hp)
    p.put(0x09DD, p.word(d + 5) - 25, 2)
    p.put(0x09E0, p.word(d + 8) + 6, 2)
    for a, value in ((0x09E9, 64), (0x0A0D, 1), (0x0A0F, 64), (0x0A03, 4), (0x09D9, 2),
                     (SHOT, 1), (SHOT + 4, 128), (SHOT + 7, 64), (SHOT + 10, 0), (SHOT + 0x3C, 2)):
        p.put(a, value)


def defeat_visits(p, d, origin, end, grounded_at, acknowledge_at):
    """Count from the lethal actor scan (visit zero). Inject only task milestones already
    measured in test_x2_bank00_defeat. The caller supplies the first grounded visit
    and the visit on which the conversation's pending bit is cleared.
    """
    registered = None
    center_buster(p, d, 1)
    for t in range(end + 1):
        if registered is not None:
            age = t - registered - 1
            p.put(0x58, next(value for k, value in reversed(STATUS) if age >= k))
        if t:
            p.put(0x0A03, 4 if t >= grounded_at else 0)
            if t == acknowledge_at:
                p.put(0x1F3F, 0)
            if p.byte(0x0A7B) & 128:
                p.run(0x089428, limit=8000)
        trace = tick(p, origin + t)
        if 0x2AC016 in trace and registered is None:
            registered = t
        yield t, trace


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank29Violen(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_body_flail_and_links_keep_distinct_submission_queues(self):
        # +$11 selects a plane. +$12 resolves the overlaps on that plane,
        # including the seven links stacked across the body while at rest.
        for stage in (9, 1):
            p, body, weapon = room(self.image, stage)
            for visit in range(1, 71):
                tick(p, visit)
                links = [s for s in range(0x1818, 0x1D18, 32) if p.byte(s) and p.byte(s + 10) == 0x34]
                self.assertEqual(len(links), 7)
                self.assertEqual([p.byte(s + 0x12) for s in [body, weapon, *links]], [2, 4] + [6] * 7)
                self.assertEqual({p.byte(s + 0x11) & 0x30 for s in [body, weapon, *links]},
                                 {p.byte(body + 0x11) & 0x30})
                if visit in (7, 36, 70):
                    self.assertEqual(p.byte(body + 0x17) & 127, {7: 5, 36: 1, 70: 0}[visit])

    def test_overlay_and_music_at_entry_and_after_gauge_fill(self):
        for stage, entry in ((1, 0x1B), (9, 0x26)):
            p, _, _ = room(self.image, stage)
            banks, music = [], []
            p.run(0x29A301, stop={0x8457}, hooks={0x849D: lambda c: banks.append(c.a & 255)})
            self.assertEqual((banks, p.pc, p.a & 255), ([0x60], 0x8457, entry))
            if stage == 9:
                blocks = [t for t in range(1, 174) if 0x29A6B4 in tick(p, t, music=music)]
                self.assertEqual(blocks, [143])
                self.assertEqual(p.byte(0x29A6B3), 0x70)
                self.assertEqual(music, [(122, 0x1B)])

    def test_stage_nine_first_vulnerable_hit_and_grounded_handoff(self):
        p, d, w = room(self.image, 9)
        self.assertEqual((d, w, p.word(d + 5), p.word(d + 8)), (FIRST, FIRST + 64, 2768, 0))
        self.assertEqual((p.word(w + 10), p.word(w + 12)), (0x025A, d))
        pre = []
        for t in range(1, 173):
            trace = tick(p, t)
            state = (p.byte(d + 1), p.byte(d + 2), p.byte(d + 3))
            if not pre or state != pre[-1][1]:
                pre.append((t, state))
            if t in (30, 31):
                self.assertEqual((p.byte(d + 0x33), 0x08CD5E in trace), (0, t == 31))
            if t == 36:
                self.assertEqual((p.word(d + 8), p.byte(d + 0x2B) & 4), (165, 4))
            if t == 122:
                self.assertIn(0x29A3AA, trace)
                self.assertEqual(p.byte(d + 0x27), 0xA0)
            if t in (123, 172):
                self.assertEqual(p.byte(d + 0x28), 0)
            if t == 171:
                c = deepcopy(p)
                center_buster(c, d, 1)
                before = tick(c, 172)
                self.assertIn(0x08DA9B, before)
                self.assertEqual((c.byte(d + 0x27), c.byte(d + 1)), (1, 2))
                self.assertNotIn(0x29A3D0, before)
        self.assertEqual(pre, [(1, (0, 2, 0)), (36, (0, 4, 0)), (55, (0, 8, 0)), (56, (0, 10, 0)),
                               (122, (2, 16, 0)), (123, (2, 16, 2)), (143, (2, 16, 6))])
        milestones = {}
        names = {0x29A3D0: "death", 0x29A75A: "freeze", 0x29A86F: "ground", 0x29A87C: "message",
                 0x29A88E: "ack", 0x2ABFCB: "common", 0x2AC0AE: "release", 0x2AC016: "register",
                 0x15F9E3: "burst", 0x2AC0E3: "smoke", 0x2AC03F: "status5", 0x2AC05C: "statusFF",
                 0x2AC07F: "complete", 0x29A846: "victory"}
        for t, trace in defeat_visits(p, d, 173, 713, 65, 69):
            fades = [p.word(0x09A2 + i) for i in range(0, p.byte(0x09D3), 2) if p.byte(0x09A2 + i) == 0xF6]
            self.assertEqual(fades, [0x03F6] if t == 70 else [])
            for pc, name in names.items():
                if pc in trace:
                    milestones.setdefault(name, t)
            if t == 0:
                self.assertEqual((p.byte(d + 0x27), p.byte(d + 0x28), p.byte(0x1F1D)), (0x80, 31, 4))
                self.assertLess(trace.index(0x29A3BE), trace.index(0x29A3C8))
                self.assertNotIn(0x29A3F1, trace)
            if t in (1, 60, 61):
                self.assertEqual(p.byte(d + 0x33), 61 - t)
                self.assertEqual(tuple(p.byte(a) for a in (0x1F25, 0x1F26, 0x1F27)), (int(t < 61),) * 3)
            if t in (62, 63, 64, 65):
                self.assertEqual((p.byte(d + 1), p.byte(d + 2), p.byte(w + 1)), (10, 2 if t < 65 else 4, 6))
            if t in (65, 68):
                self.assertEqual(p.byte(0x1F3F), 0x81)
            if t == 712:
                self.assertEqual((p.byte(d + 0x33), p.byte(0x1F36)), (255, 0))
        self.assertEqual(milestones, dict(death=0, freeze=1, ground=62, message=65, ack=69, common=70,
                                          release=130, register=131, burst=132, smoke=135, status5=620,
                                          statusFF=652, complete=712, victory=713))
        self.assertEqual((p.byte(d), p.byte(0x1F36), p.byte(0x1FAE)), (0, 1, 1))
        p.d = 0
        p.run(0x9929)
        self.assertEqual((p.byte(0xD2), p.word(0xD6)), (8, 480))
        p.run(0x089428, limit=8000)
        self.assertEqual(p.byte(0x09DA), 0x1A)

    def test_roaming_defeat_returns_via_selector(self):
        p, d, w = room(self.image, 1)
        self.assertEqual((d, w, p.word(d + 5), p.word(d + 8)), (FIRST + 64, FIRST + 128, 4048, 512))
        for t in range(1, 123):
            tick(p, t)
        self.assertEqual((p.byte(d + 1), p.byte(d + 2), p.byte(d + 0x28), p.word(d + 8)), (2, 0, 14, 677))
        for t, trace in defeat_visits(p, d, 123, 107, 1, 65):
            self.assertNotIn(0x2ABFCB, trace)
            if t == 0:
                self.assertIn(0x29A3D0, trace)
            if t == 61:
                self.assertEqual((p.byte(0x1FD8), p.byte(d + 2), p.byte(0x1F3F)), (0xC1, 8, 0x81))
            if t in (65, 103):
                self.assertEqual((p.byte(d + 1), p.byte(d + 2)), (4, 10))
            if t == 104:
                self.assertEqual((p.byte(d + 1), p.byte(w), p.byte(0x1F1D)), (6, 0, 0))
            if t == 105:
                self.assertEqual((p.byte(d), p.byte(FIRST + 1)), (0, 8))
            if t == 106:
                self.assertEqual((p.byte(FIRST + 1), p.byte(FIRST + 2)), (4, 10))
            self.assertEqual((p.byte(0x1F36), p.byte(0x1FAE)), (0, 0))

    def test_first_meeting_message_wait_and_no_player_health(self):
        p, d, w = room(self.image, 1, seen=False)
        for t in range(1, 56):
            tick(p, t)
        self.assertEqual((p.byte(d + 2), p.byte(0x1FD8), p.byte(0x1F3F)), (6, 0x21, 0x81))
        tick(p, 56)
        self.assertEqual(p.byte(d + 2), 6)
        p.put(0x1F3F, 0)
        tick(p, 57)
        self.assertEqual(p.byte(d + 2), 8)
        # A nonnegative animation marker holds step eight for this visit.
        p.put(d + 0x0F, 0x7F)
        hold = tick(p, 58)
        self.assertIn(0x29A384, hold)
        self.assertNotIn(0x29A386, hold)
        self.assertEqual(p.byte(d + 2), 8)
        p.d = d
        p.put(0x09FF, 0x80)
        p.put(d + 1, 2)
        p.put(d + 2, 0, 2)
        before = p.word(0x9D6)
        for step in range(3):
            p.run(0xD211)
            self.assertEqual((p.byte(d + 2), p.byte(d + 3)), (14, int(step != 0)))
            self.assertEqual(p.word(0x9D6), before)
            self.assertEqual(0x29A66B in p.trace, bool(step))
            self.assertEqual(0x29A676 in p.trace, step == 2)

    def test_surviving_buster_contact_and_lethal_skip_at_both_edges(self):
        p, d, _ = room(self.image, 9)
        # Re-enter the action's last step with the row still disabled. The body
        # restores the vulnerable row before testing our real first-slot shot.
        for off, value in ((1, 2), (2, 16), (3, 6), (0x0E, 1), (0x2B, 4), (0x33, 1), (0x28, 0)):
            p.put(d + off, value)
        p.put(d + 8, 165, 2)
        center_buster(p, d, 1)
        p.run(0xCE8C, stop={0x29A3C8}, hooks={0x089428: lambda c: None}, limit=24000)
        self.assertEqual((p.d, p.byte(d + 0x28), p.word(SHOT + 0x20)), (d, 31, 0xB5DA))
        self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (2768, 165))
        for hp in (1, 2):
            for offset in (-20, -19, 0, 19, 20):
                with self.subTest(hp=hp, dx=offset):
                    c = deepcopy(p)
                    c.put(SHOT + 5, 2768 + offset, 2)
                    c.put(d + 0x27, hp)
                    # Simultaneous contact, introduced after the weapon pass.
                    c.put(0x09DD, 2768, 2)
                    c.put(0x09E0, 165, 2)
                    c.put(0x09F8, 0xA153, 2)
                    c.run(0x29A3C8, limit=1800)
                    hit = abs(offset) <= 19
                    fatal = hit and hp == 1
                    self.assertEqual((0x08DA9B in c.trace, 0x29A3D0 in c.trace, 0x08D963 in c.trace),
                                     (hit, fatal, not fatal))
                    self.assertEqual((c.byte(d + 1), c.byte(d + 0x27), c.byte(0x1F1D)),
                                     (4 if fatal else 2, 0x80 + hp - 1 if hit else hp, 4 if fatal else 0))
                    self.assertEqual((c.byte(d + 0x35), c.byte(d + 0x28)),
                                     (60, 5) if hit and not fatal else (0, 31))
                    self.assertEqual(c.byte(0x09FF), 16 if fatal else 0x8D)

    def test_roaming_weapon_recall_delays_dialogue(self):
        p, d, w = room(self.image, 1)
        p.put(d + 0x2B, 4)
        p.put(d + 0x38, 0xC0)
        p.run(0x29A7A2)
        self.assertEqual((p.byte(d + 2), p.byte(d + 0x38), p.byte(w + 2),
                          p.byte(w + 3), p.byte(w + 0x34)), (6, 0x80, 6, 0, 8))
        p.run(0x29A7F9)
        self.assertEqual((p.byte(d + 2), p.byte(0x1F3F)), (6, 0))
        p.put(d + 0x38, 0xC0)
        p.run(0x29A7F9)
        self.assertEqual((p.byte(d + 2), p.byte(0x1F3F)), (8, 0x81))

    def test_roaming_airborne_death_lands_before_dialogue(self):
        p, d, _ = room(self.image, 1)
        p.put(d + 8, 640, 2)
        p.run(0x29A7A2)
        self.assertEqual(p.byte(d + 2), 4)
        for i in range(1, 41):
            p.run(0x29A7E7)
            if p.byte(d + 2) == 8:
                break
            self.assertEqual(p.byte(0x1F3F), 0)
        self.assertGreater(i, 1)
        self.assertEqual((p.byte(d + 2), p.word(d + 8), p.byte(0x1F3F)), (8, 677, 0x81))
