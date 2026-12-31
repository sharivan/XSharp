"""X2 USA boss defeat, queue submission, palette and victory clocks."""

from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M, X, Probe
from native_placements import decode_directory, DIRECTORIES
from test_x2_bank01_pickups import foreground
from test_x2_bank01_buster import SHOT, visit
import test_x2_bank00_defeat as palette


BODY = 0x0D18
# Stage -> placement, active ID, group, queue class, damage row, contact shape and weapon call.
# The first event is the cocoon. Its adult successor is type three ID $4B.
BODIES = {
    1: (158, 0x4B, 0x50, 4, 0x16, 0xD5FD, 0x29890B),
    2: (107, 0x23, 0x3E, 4, 0x09, 0xC989, 0x049CE7),
    3: (155, 0x1E, 0x33, 4, 0x08, 0xC644, 0x07C30A),
    4: (103, 0x38, 0x58, 6, 0x0E, 0xD044, 0x04C0C6),
    5: (118, 0x34, 0x3F, 6, 0x06, 0xCEC8, 0x04ACB5),
    6: (125, 0x1D, 0x2E, 2, 0x07, 0xC61E, 0x07B630),
    7: (99, 0x35, 0x49, 4, 0x0D, 0xCF06, 0x08E9E9),
    8: (143, 0x3C, 0x61, 2, 0x0F, 0xD390, 0x03B806),
}
STATUS = ((0, 0), (62, 1), (154, 2), (246, 3), (368, 4), (488, 5), (520, 255))


def clear_queues(p):
    for i in (0xE7, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0xA4, 0x9D3, 0x1F69):
        p.put(i, 0)


@lru_cache(maxsize=8)
def stage_fixture(image, stage):
    event = decode_directory(image, DIRECTORIES["X2"])[stage][2][BODIES[stage][0]]
    return event, foreground(image, stage)


def receiver(image, stage, weapon=0, *, hp=1, dx=0, flags=None):
    """One real launch aimed at the center of a seeded vulnerable descriptor.

    Return immediately after the caller's contact tail. The body is facing left
    and has the event coordinates, with Flame Stag placed in flight at Y=560.
    The fixture starts at the weapon test, excluding the preceding AI and player
    contact. This does not require input movies or a model of the Cx4.
    """
    index, body, group, queue, damage, shape, site = BODIES[stage]
    event, base = stage_fixture(image, stage)
    if (event.index, event.kind, event.selector) != (index, 3, 0x3B if stage == 1 else body):
        raise ValueError("Wrong boss placement")
    x, y = event.x, 560 if stage == 4 else event.y
    ox, oy, _, _ = read(image, 0x060000 + shape, 4)
    ox, oy = (n - 256 if n >= 128 else n for n in (ox, oy))
    p = deepcopy(base)
    p.put(0x09DD, x + ox - 25 + dx, 2)
    p.put(0x09E0, y + oy + 6, 2)
    p.put(0x09E9, 64)
    p.put(0x0A0D, 1)
    p.put(0x0A0F, 64)
    p.put(0x1E5D, x - 128, 2)
    p.put(0x1E60, y - 96, 2)
    p.put(0x09D9, 2)
    p.put(0x09FF, 16)
    p.put(0x1FD1, 16)  # HUD HP cap for the isolated display-list scan.
    p.put(0x1F22, 2)
    p.put(0x0A03, 4)
    p.put(0x1E58, 1)
    p.put(0x1F44, 2)
    p.put(SHOT, 1)
    p.put(SHOT + 10, weapon)
    p.put(SHOT + 0x3C, 2)
    visit(p)
    if (p.word(SHOT + 5), p.word(SHOT + 8), p.byte(SHOT + 0x30)) != (x + ox + dx, y + oy, 0):
        raise ValueError("Unexpected post-launch position or contact gate")
    p.d = BODY
    p.p |= M | X
    clear_queues(p)
    p.put(BODY, 1)
    p.put(BODY + 10, body)
    p.run(0xDA22)
    if p.byte(BODY + 22) != group:
        raise ValueError("Unexpected animation group")
    for off, value in ((14, 1), (18, queue), (39, hp), (40, damage)):
        p.put(BODY + off, value)
    for off, value in ((5, x), (8, y), (32, shape), (56, 0x1818 if stage == 1 else 0),
                       (12, 0xD58 if stage == 5 else 0)):
        p.put(BODY + off, value, 2)
    for off, value in (flags or {}).items():
        p.put(BODY + off, value)
    if stage == 1:
        p.put(0x1818, 1)
        p.put(0x1822, 0x10)
    p.a = int(stage == 1)
    p.run(0x08C690)
    if stage == 1:
        p.p &= ~X  # $29:8DB9 leaves word indices before $29:890B.
    p.run(site, limit=7000)
    return p


def body_visit(p, tick, *, registered=None, grounded=True, scheduler=False):
    """Consume pending commands before the boss. Supply the already measured task statuses.

    The game polls in slot 0. Slot $20 runs later that pass. No slot is
    cancelled here. The body-only path excludes unrelated actors and models
    continuous admission, with effect slots retained unless explicitly serviced.
    """
    p.d = 0
    p.p |= M | X
    p.put(0x09CB, tick)
    p.put(0x09CC, tick)
    if registered is not None:
        age = tick - registered - 1
        p.put(0x58, next(s for t, s in reversed(STATUS) if age >= t))
    if p.byte(0xA7B) & 128:
        p.run(0x089428, limit=8000)
    p.put(0x0A03, 4 if grounded else 0)
    p.put(0x0A04, 0)
    clear_queues(p)
    if scheduler:
        p.run(0xCEE4, stop={0xCEF1}, limit=8000)
    else:
        p.d = BODY
        p.run(0xD211, limit=8000)


def submission(p):
    """Follow the display list to the Cx4 command with constant-zero device reads.

    The first record address is reused for a duplicate submission. Read the
    last pointer and count all writes. No device output or pixels are inferred.
    """
    p.d = 0
    p.p |= M | X
    p.run(0xCE41, limit=1400)
    p.put(0x6620, 0)
    p.put(0x7F5E, 0)
    p.run(0xD25A, stop={0xD2AA}, limit=6500)
    if 0x7E2680 not in p.trace:
        raise ValueError("Missing Cx4 command")
    writes = {k & 65535: v for k, v in p.writes if 0x6220 <= (k & 65535) < 0x6230}
    if not writes:
        return None
    pointer = sum(writes[0x6227 + i] << (8 * i) for i in range(3))
    x, y = (writes[a] + 256 * writes[a + 1] for a in (0x6220, 0x6222))
    return p.trace.count(0xD42A), pointer, x, y


def defeat_samples(image, stage, weapon=0, *, player_ground_tick=0, limit=800):
    """Return a reproducible event map. The lethal weapon test is visit zero."""
    p = receiver(image, stage, weapon)
    events = {}
    names = {
        0x2ABFCB: "common", 0x2AC0AE: "release", 0x2AC016: "register", 0x15F9E3: "burst",
        0x2AC0E3: "smoke", 0x2AC03F: "status5", 0x2AC05C: "statusFF", 0x2AC07F: "complete",
        0x04A7BB: "settle", 0x04A7E2: "split", 0x04A867: "fragment", 0x04A8B8: "driftEnd",
        0x298D48: "mothFloor",
    }
    for t in range(1, limit + 1):
        body_visit(p, t, registered=events.get("register"), grounded=t >= player_ground_tick)
        for pc, name in names.items():
            if pc in p.trace:
                events.setdefault(name, t)
        if p.byte(0x1F36):
            events["victory"] = t
            break
    return events, p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2BossVictory(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_worker_restores_object_pool_and_loads_the_blue_effect_bank(self):
        p = self.probe(d=BODY)
        p.put(BODY, 128)
        for addr in range(0x1F25, 0x1F2D):
            p.put(addr, 127)
        p.run(0x2AC0AE)
        self.assertIn(0x018011, p.trace)
        self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2D)], [0]*7 + [127])
        self.assertEqual(p.byte(BODY), 1)
        self.assertEqual([p.word(0x0440 + 2*i) for i in range(16)],
                         [0x3DF2, 0x7FFF, 0x7FB3, 0x7B49, 0x7A8D, 0x7A27, 0x7C62, 0x5294,
                          0x7F45, 0x61E5, 0x5903, 0x031F, 0x051A, 0x6318, 0x4631, 0x0C63])

    def test_one_hp_enters_defeat_while_a_survivor_and_a_miss_do_not(self):
        for stage in BODIES:
            with self.subTest(stage=stage):
                for hp, dx, result in [(1, 78, 1), (24, 0, 0x97), (1, 0, 0x80)]:
                    p = receiver(self.image, stage, hp=hp, dx=dx)
                    killed = result == 0x80
                    self.assertEqual(0x08DA9B in p.trace, dx == 0)
                    self.assertEqual(0x08DB28 in p.trace, killed)
                    self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 1)),
                                     (result, (6 if stage == 5 else 4) if killed else 2))
                    if killed:
                        self.assertEqual([v for a, v in p.writes if a == BODY + 39], [1, 0, 128])
                        self.assertEqual((p.word(0x1F30), p.byte(SHOT + 1), p.word(BODY + 2)), (SHOT, 6, 0))
                        self.assertLess(p.trace.index(0x08DB28), p.trace.index(0x08DB36))
                        self.assertNotIn(0x2ABFCB, p.trace)

    def test_first_death_submission_reaches_the_device_list(self):
        # Count visits from the lethal collision. The hit can submit a previous pose first.
        expected = {
            1: (1, 0xF263, 0x0D, 0x0FFB33, 5248, 1808),
            2: (2, 0xEAC1, 0x28, 0x0FAE3C, 6272, 135),
            3: (0, 0xE196, 0x19, 0x0EECD7, 3968, 663),
            4: (1, 0xC2DD, 0x33, 0x109A2C, 3456, 560),
            5: (1, 0xDE92, 0x23, 0x0FC84D, 7616, 1466),
            6: (0, 0xCA2F, 0x0A, 0x0ECB8A, 5586, 512),
            7: (0, 0xCDD9, 0x31, 0x0FF0FB, 6184, 908),
            8: (0, 0xC108, 0x21, 0x10D067, 3968, 1384),
        }
        for stage, (first, script, frame, ptr, x, y) in expected.items():
            for shot in ((0, 11, 20) if stage == 2 else (0,)):
                p = receiver(self.image, stage, shot)
                for t in range(3):
                    if t:
                        body_visit(p, t, scheduler=True)
                        self.assertIn(0xD1E3 if t == 2 and stage > 2 else 0xD1C1, p.trace)
                    pose = p.word(BODY + 0x14), p.byte(BODY + 0x17) & 127
                    packet = submission(p)
                    self.assertEqual(p.byte(0x09FF), 16)
                    if t < first:
                        former = {2: (1, 0x0F9CA8, 6272, 135), 4: (1, 0x108BDD, 3456, 560)}
                        self.assertEqual(packet, former.get(stage) if not t else None)
                        self.assertEqual(pose == (script, frame), stage == 5 or (stage == 2 and t and shot != 11))
                    elif t == first:
                        self.assertEqual(pose, (script, frame))
                        self.assertEqual(packet, (1, ptr, x, y))
                    elif stage == 1:
                        self.assertEqual(packet, (2, ptr, x, y))  # Both $2A:C166 and $29:8CCB.
        for stage, off, value, script, pointer in [
            (3, 0x2F, 1, 0xE21A, 0x0EF04B),
            (6, 0x3A, 128, 0xCAFC, 0x0ED64E),
        ]:
            p = receiver(self.image, stage, flags={off: value})
            self.assertEqual(p.word(BODY + 0x14), script)
            self.assertEqual(submission(p)[1], pointer)

    def test_ordinary_clocks_and_the_two_distinct_player_visits(self):
        for stage, shot, setup, register, victory in [
            (1, 0, 2, 63, 644), (2, 0, 2, 63, 645), (2, 11, 2, 175, 757), (2, 20, 2, 63, 645),
            (3, 0, 1, 62, 644), (4, 0, 1, 89, 671), (5, 0, 1, 62, 644), (6, 0, 1, 62, 644),
            (7, 0, 1, 62, 644), (8, 0, 1, 62, 644),
        ]:
            with self.subTest(stage=stage, shot=shot):
                calls, p = defeat_samples(self.image, stage, shot)
                expected = dict(common=setup, release=setup + 60, register=register, burst=register + 1,
                                smoke=(register + 4) & ~3, status5=register + 489, statusFF=register + 521,
                                complete=register + 581, victory=victory)
                if stage == 1:
                    expected["mothFloor"] = 102
                if shot == 11:
                    expected.update(settle=78, split=108, fragment=114, driftEnd=174)
                self.assertEqual(calls, expected)
                self.assertEqual((p.byte(BODY), p.byte(0x1F36), p.byte(0xA7B)), (0, 1, 0))
                # Victory does not resubmit the last pose before the room takes over.
                self.assertIsNone(submission(deepcopy(p)))
                p.d = 0
                p.p |= M | X
                p.put(0xD1, 6)
                p.put(0xD2, 4)
                p.run(0x990B)
                self.assertEqual((p.byte(0xD2), p.word(0xD6), p.byte(0x1F24)), (8, 480, 0))
                for later in (1, 2):
                    p.d = 0
                    p.put(0x0A03, 4)
                    p.run(0x99E8, stop={0xCEA8}, limit=9000)
                    self.assertEqual((p.byte(0x9DA), p.byte(0x9DB), p.word(0xD6)),
                                     (26, 0 if later == 1 else 4, 480 - later))
                    self.assertEqual((0x0895DC in p.trace, 0x08B0C2 in p.trace), (later == 1, later == 2))

    def test_rematch_completion_chooses_reload_before_player_victory(self):
        for stage in BODIES:
            p = receiver(self.image, stage)
            # Isolate the final pre/post-poll decision. No rematch room traversal is assumed.
            p.put(0x1FAD, 12)
            clear_queues(p)
            p.put(BODY + 0x33, 255)
            if stage == 1:
                p.put(BODY + 0x3E, 6)
                p.put(BODY + 2, 4)
                p.put(BODY + 0x34, 1)
            if stage == 2:
                p.put(BODY + 0x3B, 2)
            if stage == 4:
                p.put(BODY + 0x3D, 2)
                p.put(BODY + 2, 4)
                p.put(BODY + 8, 663, 2)
            p.d = BODY
            p.p |= M | X
            commands = []
            p.run(0xD211, hooks={0x8457: lambda c: commands.append(c.a & 255)}, limit=8000)
            self.assertIn(0x08E2F1, p.trace)
            self.assertEqual(commands, [0x2C])
            self.assertIsNone(submission(deepcopy(p)))
            self.assertEqual((p.byte(BODY), p.byte(0x1F36), p.byte(0x1FB4), p.byte(0x1FD9)),
                             (0, 128, 1, 1 << (stage - 1)))
            p.d = 0
            p.run(0x990B)
            self.assertEqual(p.byte(0xD2), 14)

    def test_first_poll_separates_effect_kinds_and_triggers_their_draws(self):
        for clock in range(4):
            for free in (0, 1, 2):
                p = receiver(self.image, 6)
                # Enter the first registration with a controlled phase and pool pressure.
                p.put(BODY + 2, 2)
                for i in range(free, 40):
                    p.put(0x1818 + 32 * i, 0x0100, 2)
                body_visit(p, 61 + clock)
                self.assertEqual((p.word(0x50), p.word(0x52), p.byte(BODY + 53)), (0x101, 0x93A8, 1))
                body_visit(p, 62 + clock, registered=61 + clock)
                smoke = (62 + clock) % 4 == 0
                self.assertEqual(p.trace.count(0xDA97), 1 + int(smoke))
                self.assertEqual(p.trace.count(0x08CB42), 3 + 2 * int(smoke and free > 0))
                if smoke:
                    self.assertLess(p.trace.index(0x2AC0E3), p.trace.index(0x15F9E3))
                elif free:
                    self.assertNotIn(0x2AC0E3, p.trace)
                self.assertEqual((0x2AC0DC in p.trace, 0x15F9E3 in p.trace), (True, True))
                ids = [0x8009, 0x0502] if smoke else [0x0502]
                actual = [p.word(d + 10) for d in range(0x1818, 0x1D18, 32) if p.byte(d)]
                self.assertEqual(actual, ids[:free])
                p.run(0xD008, limit=5000)
                self.assertEqual(p.trace.count(0xD859), len(actual))
                for i, kind in enumerate(actual):
                    d = 0x1818 + 32 * i
                    self.assertEqual((p.word(d), p.byte(d + 14), p.word(d + 20)),
                                     (0x101, 0x81, 0xC69B if kind == 0x8009 else 0xA982))

    def test_stag_temporary_launch_vectors_are_zeroed_before_the_first_poll(self):
        for delta in (-1, 0, 1):
            p = receiver(self.image, 4)
            p.put(0x09DD, p.word(BODY + 5) + delta, 2)
            body_visit(p, 1)
            self.assertEqual(p.byte(BODY + 17) & 64, 64 if delta > 0 else 0)
            self.assertEqual([v for a, v in p.writes if BODY + 26 <= a <= BODY + 30],
                             [0, 255 if delta > 0 else 1, 33, 2, 0, 0, 0, 0, 0])
            p.put(BODY + 2, 2)
            p.put(BODY + 28, 0xF710, 2)
            p.put(0x0A03, 0)
            p.put(0x0A04, 4)
            p.d = BODY
            p.p |= M | X
            p.run(0x04C294)
            self.assertEqual(p.word(BODY + 28), 0xF800)
            self.assertLess(p.trace.index(0x08CD5E), p.trace.index(0x04C2AD))
            self.assertIn(0x04C2BB, p.trace)
            self.assertIn(0x04C2F6, p.trace)

    def test_stag_rematch_hurt_pose_ends_six_pixels_above_its_grounded_foot(self):
        from native_obj_order import Submission, address, ink, project
        from native_resource_streams import descriptor, probe

        # Start after a lethal hit on the shared $38 receiver. Install the
        # refight foreground, then follow the first fall near the left wall.
        room = foreground(self.image, 12)
        _, _, size = descriptor("X2", self.image, 0x5D)
        decoder, _ = probe("X2", self.image, 0x5D)
        vram = bytearray(65536)
        vram[0xC000:0xC000+size] = bytes(decoder.byte(0x7F0000+i) for i in range(size))
        for x, player, facing in ((1322, 1319, 0), (1328, 1329, 64)):
            p = receiver(self.image, 4)
            p._ram.update(room._ram)
            for loc, value in ((BODY+5, x), (BODY+8, 1344), (0x09DD, player), (0x09E0, 1455),
                               (0x1E5D, 1280), (0x1E60, 1280)):
                p.put(loc, value, 2)
            # Follow through status 2, when both green and blue saturate.
            for t in range(1, 245):
                body_visit(p, t, registered=89 if t > 89 else None)
                self.assertEqual((p.byte(BODY+17) & 64, bool(p.byte(BODY+43) & 4)), (facing, t >= 89))
                self.assertEqual(0x2AC016 in p.trace, t == 89)
                if t in (5, 6, 88, 89, 90, 244):
                    y = 1344 if t < 88 else 1438 if t == 88 else 1447
                    self.assertEqual(submission(deepcopy(p)), (1, 0x109A2C if t < 6 else 0x109A85, x, y))
            self.assertEqual((p.word(BODY+28), p.byte(0x58)), (0, 2))
            actor = Submission(BODY, 6, x, p.word(BODY+8), facing, 0x58, 52, 0)
            self.assertEqual(address("X2", self.image, actor), 0x109A85)
            cells = project("X2", self.image, [actor], (1280, 1280), 0)
            last = max(v for e in (cell.entry for cell in cells) for v in range(e.y, e.y+e.side)
                       if any(ink(e, vram, u, v) for u in range(e.x, e.x+e.side)))
            self.assertEqual((last, actor.y+24-1280), (185, 191))

    def test_flame_stag_waits_for_both_ground_bits_and_can_miss_the_status_five_window(self):
        p = receiver(self.image, 4)
        for t in range(1, 102):
            body_visit(p, t, grounded=t == 101)
            if t in (88, 89, 100, 101):
                self.assertEqual((bool(p.byte(BODY + 43) & 4), p.word(0x52)), (t >= 89, 0x93A8 if t == 101 else 0))
                self.assertEqual(0x04C2F6 in p.trace, t < 101)
        # Synthetic missed poll. The first load of $58 needs exact equality,
        # while the later gate tests the sign after $33 becomes positive.
        missed = deepcopy(p)
        missed.put(BODY + 53, 2)  # Isolate the poll, suppress the auxiliary lookup with a stale status.
        body_visit(missed, 622, registered=101)
        self.assertEqual((missed.byte(0x58), missed.byte(BODY + 3), missed.byte(BODY + 51)), (255, 2, 0))
        self.assertIn(0x2AC04B, missed.trace)
        self.assertNotIn(0x2AC055, missed.trace)
        body_visit(p, 590, registered=101)
        self.assertEqual((p.byte(0x58), p.byte(BODY + 3), p.byte(BODY + 51)), (5, 4, 1))
        body_visit(p, 622, registered=101)
        self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 52)), (4, 60))

    def test_crab_still_takes_a_lethal_hit_after_contact_depletes_the_player(self):
        # Controlled post-launch alignment. The raw negative HP is nonzero before $08:9428.
        for hp, after, command in ((16, 0x8D, 0x8E), (1, 0x80, 0x8C)):
            p = receiver(self.image, 3, dx=78)
            p.put(0x09F8, 0xA153, 2)
            p.put(0x09DD, p.word(BODY + 5), 2)
            p.put(0x09E0, p.word(BODY + 8), 2)
            p.put(0x09FF, hp)
            p.put(0x09E6, 1)
            p.put(BODY + 38, 3)
            p.put(SHOT + 5, p.word(SHOT + 5) - 78, 2)
            p.put(0x1EAA, 1)
            p.run(0x07C2EF, limit=5000)
            self.assertLess(p.trace.index(0x08D963), p.trace.index(0x07C2FF))
            self.assertLess(p.trace.index(0x07C2FF), p.trace.index(0x08DA9B))
            self.assertEqual((p.byte(0x09FF), p.byte(0x0A7B), p.byte(BODY + 56)), (after, command, 1))
            self.assertEqual((p.byte(BODY + 48), p.byte(BODY + 39)), (0, 128))
            self.assertEqual((p.byte(0x1EAA), p.byte(0x7FCD91)), (0, 255))
            p.put(BODY + 17, 0xEF)
            p.put(BODY + 58, 4)
            p.run(0x07CA3D, limit=4000)
            self.assertEqual(p.byte(BODY + 17), 0xE5)

    def test_crab_and_ostrich_exclude_hits_for_raw_zero_player_hp(self):
        for stage, site in ((3, 0x07C2EF), (7, 0x08E9DD)):
            for player_alive, cooldown in [(0, 0), (16, 0), (16, 1)]:
                p = receiver(self.image, stage, dx=78)
                p.put(0x09FF, player_alive)
                p.put(BODY + 0x39, cooldown)
                p.put(SHOT + 5, p.word(SHOT + 5) - 78, 2)
                p.run(site, limit=8000)
                self.assertEqual(0x08DA9B in p.trace, bool(player_alive))
                self.assertEqual(p.byte(BODY + 48), int(not player_alive))
                self.assertEqual(p.byte(BODY + 39), 1 if not player_alive else
                                 129 if stage == 3 and cooldown else 128)
                if stage == 3:
                    self.assertEqual(p.byte(BODY + 40), 5 if cooldown else 8)
        for action in (0, 2):
            p = receiver(self.image, 7, 7, hp=24, flags={2: action})
            self.assertEqual((p.byte(BODY + 39), p.word(BODY + 2), p.byte(BODY + 53)), (149, 2, 59))
            self.assertEqual(0x08EA17 in p.trace, action == 0)
        p = receiver(self.image, 7, 7, hp=3)
        self.assertEqual((p.byte(BODY + 1), p.word(BODY + 2), p.byte(BODY + 39)), (4, 0, 128))
        self.assertNotIn(0x08EA17, p.trace)

    def test_slot_twenty_first_wait_and_real_final_palette_publication(self):
        # Reuse the existing delay trace (range walks sampled at their first word).
        _, _, _, statuses = palette.X2Bank00Defeat.run_palette_task(self, 0)
        self.assertEqual(tuple(statuses), STATUS)
        p = receiver(self.image, 6)
        p.put(BODY + 2, 2)
        body_visit(p, 62)
        p.d = 0
        p.put(0x56, 0x2DF, 2)
        p.x = 0x20
        p.run(0x810A, stop={0x8118}, limit=4000)
        self.assertEqual((p.word(0x50), p.byte(0x58), p.word(0x54)), (0x0202, 0, 0x2DA))
        self.assertIn(0x93A8, p.trace)
        for state, stop in ((0x0102, 0x8118), (3, 0x8156)):
            p.x = 0x20
            p.run(0x810A, stop={0x8118, 0x8156})
            self.assertEqual((p.word(0x50), p.pc), (state, stop))
        self.assertEqual(p.word(p.s + 1) + 1, 0x93D3)
        # Status five is reached at elapsed 488. Exercise all 32 final waits
        # and both real ranges, including the zero-delta restoration at 520.
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)
        p.put(0x58, 4)
        p.put(0xA0, 32)
        p.put(0x7FA400, 0x1234, 2)
        p.put(0x7FA500, 0x7C00, 2)
        p.put(0x400, 0x4321, 2)
        snapshots = []

        def delay(c):
            snapshots.append((c.byte(0x58), c.word(0x5A), c.word(0x300), c.word(0x480), c.byte(0xA1)))
            c.put(0xA1, 0)

        p.run(0x949C, stop={0x8118}, hooks={0x815F: delay}, limit=340000)
        self.assertEqual([s[:2] for s in snapshots], [(5, i * 0x421) for i in reversed(range(32))])
        self.assertEqual(snapshots[-1], (5, 0, 0x1655, 0x7C21, 1))
        self.assertEqual((p.word(0x300), p.word(0x400), p.word(0x480)), (0x1234, 0x4321, 0x7C00))
        self.assertEqual((p.byte(0x58), p.byte(0xA1), p.byte(0x50)), (255, 1, 0))
        p.run(0x7E2043, stop={0x7E2158})
        self.assertIn(0x7E2093, p.trace)
        self.assertEqual(p.byte(0xA1), 0)


if __name__ == "__main__":
    unittest.main()
