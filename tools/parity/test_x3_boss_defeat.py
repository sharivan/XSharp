"""X3 USA. From post-action weapon scan to the first two victory visits.

The cases start at one HP with an overlapping normal pellet. They exercise the
boss slot, the ordinary and gated enemy walkers and the actual landing surface.
The palette task's published states come from the scheduler test. Each status
is supplied after the actor pass that posts or advances that task. This is a
CPU ordering fixture, not a count of PPU frames or a complete room simulation.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import X, Probe
from test_x3_bank01_pickups import foreground
from test_x3_banks3c_3f import PALETTE_PHASES


BODY = 0x0D18
# Stage, post-action JSL, operand storing the body descriptor, transfer table
# operand if present. Values below are ROM addresses of the immediates.
CASES = {
    0x52: (2, 0x03CA0D, 0x03C93F, 0x03C93A),
    0x53: (1, 0x399E03, 0x399D0F, None),
    0x54: (6, 0x03D1EF, 0x03D127, 0x03D122),
    0x55: (7, 0x3FE7A7, 0x3FE6D4, None),
    0x56: (8, 0x13DE4D, 0x13DD80, 0x13DD7B),
    0x57: (4, 0x13E64E, 0x13E571, 0x13E56C),
    0x58: (5, 0x13EBF9, 0x13EB31, 0x13EB2C),
    0x59: (3, 0x13F3F7, 0x13F31D, None)
}


def prepare(image, actor, *, height=0, hp=1, detached=False):
    stage, hit, box, transfer = CASES[actor]
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[stage][2]
    marker, = [e for e in events if e.kind == 3 and e.selector == actor]
    p = foreground(image, stage, stage) if actor == 0x53 else Probe(image, db=6)
    p.d = BODY
    p.put(BODY, 1)
    p.put(BODY + 10, actor)
    p.run(0x02E15C)
    x, y = marker.x, marker.y - height
    for a, value in ((BODY + 5, x), (BODY + 8, y), (BODY + 32, p.word(box)),
                     (BODY + 49, p.word(transfer) if transfer else 0),
                     (0x09D8, 0x0201), (0x09DD, x - 96), (0x09E0, marker.y),
                     (0x09F8, 0xB404), (0x10D8, 0x0201), (0x10DD, x), (0x10E0, y),
                     (0x10F2, 0x0600), (0x10F8, 0xB7FB), (0x1F1F, BODY),
                     (0x1E5D, x - 128), (0x1E60, marker.y - 112)):
        p.put(a, value, 2)
    for a, value in ((BODY + 14, 1), (BODY + 17, 0x29), (BODY + 18, 4 if actor == 0x56 else 6),
                     (BODY + 38, 3), (BODY + 39, hp), (BODY + 56, 0x29),
                     (BODY + 60, 0x80 if actor == 0x54 and not detached else 0), (0x09FF, 16), (0x10E9, 0x44),
                     (0x1FAE, stage), (0x1F57, p.byte(BODY + 40)), (0xD2, 4)):
        p.put(a, value)
    return p


def strike(p, actor):
    p.run(CASES[actor][1], limit=5000)


def advance(p, t):
    p.d = 0
    p.put(0x09CC, t)
    for addr in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
        p.put(addr, 0)
    p.run(0x00D9CB, stop=(0x00D9D8,), limit=6000)


def pack_first(p):
    """Run the real high-priority queue reader with the first CX4 record free."""
    p.d = 0
    p.p &= ~X
    p.put(0x6620, 0)
    p.run(0x038EF9)
    if p.trace.count(0x038F70) != 1:
        raise AssertionError("Expected a single queued body")
    p.p |= X
    writes = dict(p.writes)
    return sum(writes[0x066227 + i] << (8 * i) for i in range(3))


def player_visit(p, *, grounded=True):
    """Supply the floor bit and consume a control request via the normal player entry."""
    p.d = 0
    p.put(0x0A03, 4 if grounded else 0)
    p.run(0x048000, limit=5000)
    return p.word(0x09DA)


def defeat_timeline(image, actor, *, height=0, clock=0, grounded=True):
    """Return observable CPU landmarks, indexed from lethal weapon contact (visit zero).

    Center both records on the stage marker, minus height in pixels. Only
    Blast Hornet samples terrain. The camera is fixed and the other seven
    bodies remain at the supplied contact position. Clock is $09CC at contact.
    No ambient effects compete for the first requests. Later requests count
    allocator visits even after the pool fills. We execute a player's pass on
    pending control requests and the first two post-completion visits only.
    """
    p = prepare(image, actor, height=height)
    p.put(0x09CC, clock)
    strike(p, actor)
    if not all(pc in p.trace for pc in (0x04CF5C, 0x04B967, 0x02D636, 0x04B94A)):
        raise AssertionError("Missing lethal hit or first submission")
    if p.trace.index(0x04B967) > p.trace.index(0x02D636) or p.trace.index(0x02D636) > p.trace.index(0x04B94A):
        raise AssertionError("Incorrect order of animation selection, queue and script tick")
    selector = [v for addr, v in p.writes if addr == 0x06000E][-1]
    death = (selector, p.byte(BODY + 22), p.byte(BODY + 23) & 127, p.word(BODY + 20),
             p.byte(BODY + 15), p.byte(BODY + 19), pack_first(p))
    phases = dict(PALETTE_PHASES)
    result = dict(hit=0, image=death, submitted=0, bursts=[], moving=[], control=[], statuses=[])
    posted = None
    for t in range(1, 841):
        if posted and t - posted in phases:
            phase = phases[t - posted]
            # The actor sees the value produced on the preceding admission.
            p.put(0x58, phase)
            result["statuses"].append((t, phase))
        if p.byte(0x0A7B) & 128:
            pending = p.byte(0x0A7B)
            result["control"].append((t, pending, player_visit(p)))
        advance(p, t + clock)
        if t == 1:
            result["initial"] = (p.trace.count(0x02D636), p.byte(BODY + 57), p.word(0x1F1F))
        if 0x39A122 in p.trace:
            result["land"] = (t, p.word(BODY + 8), p.byte(BODY + 57), p.word(0x1F1F))
        if 0x3FE1E5 in p.trace:
            result["freeze"] = t
        if 0x3FE2BA in p.trace:
            result["release"] = t
        if 0x3FE21B in p.trace:
            posted = t
            if (p.word(0x50), p.word(0x52), p.byte(BODY + 54)) != (0x101, 0x96F6, 1):
                raise AssertionError("Unexpected slot $20 post")
            result["post"] = t
        if 0x02D636 in p.trace:
            result["last"] = t
        if 0x3FE303 in p.trace:
            result["moving"].append(t)
            if len(result["moving"]) == 1:
                if 0x3FE30E not in p.trace:
                    raise AssertionError("First moving allocation failed")
                result["smoke"] = t
        if 0x3FE38F in p.trace:
            mask = next(value for a, value in p.writes if a == 0x060004)
            result["bursts"].append((t, (mask + 1) // 2))
        if 0x3FE23D in p.trace:
            result["hide"] = t
        if 0x3FE25F in p.trace:
            result["restored"] = t
        if 0x3FE28B in p.trace:
            result["done"] = t
        if p.byte(0x1F36):
            if p.byte(0x1F36) != 1 or p.word(BODY):
                raise AssertionError("Unexpected normal completion")
            result["victory"] = t
            result["clear"] = [a & 65535 for a, v in p.writes if 0x1FBC <= a & 65535 <= 0x1FCA and v == 255]
            break
    else:
        raise AssertionError("Unfinished sequence")
    p.d = 0
    p.run(0x009C5D)
    result["stage"] = (p.byte(0xD2), p.word(0xD6))
    result["request"] = (t + 1, player_visit(p, grounded=grounded))
    if 0x0481E1 not in p.trace or 0x049CFD in p.trace:
        raise AssertionError("Missing first request or same-visit dispatch")
    result["dispatch"] = (t + 2, player_visit(p, grounded=grounded))
    if 0x049D12 not in p.trace:
        raise AssertionError("Missing first victory dispatch")
    return result


# Selector, animation group, image index, cursor, marker, timer after hit,
# and the request pointer actually assembled for the first CX4 record.
DEATH = {
    0x52: (13, 0x61, 16, 0xB577, 128, 254, 0x10A722),
    0x53: (8, 0x52, 25, 0xB14D, 0, 1, 0x0FEB49),
    0x54: (12, 0x68, 17, 0xB705, 128, 254, 0x10C67A),
    0x55: (10, 0x25, 25, 0xB9A9, 128, 254, 0x0EDC6B),
    0x56: (18, 0x79, 45, 0xBD92, 128, 254, 0x118546),
    0x57: (2, 0x92, 4, 0xB7B2, 0, 3, 0x11CC40),
    0x58: (16, 0xAE, 42, 0xBB3E, 128, 29, 0x12C260),
    0x59: (12, 0x5B, 20, 0xB3F3, 128, 254, 0x10873A)
}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3BossDefeatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_surviving_and_lethal_pellets_follow_the_same_receiver_rows(self):
        for actor, row in zip(CASES, (19, 18, 23, 24, 25, 21, 22, 20), strict=True):
            with self.subTest(actor=actor):
                p = prepare(self.image, actor, hp=2)
                self.assertEqual((p.byte(BODY + 40), p.word(0x10F8)), (row, 0xB7FB))
                q = deepcopy(p)
                strike(q, actor)
                self.assertEqual((q.word(BODY + 39), q.byte(BODY + 55), q.byte(BODY + 1), q.byte(0x10D9)),
                                 (0x0181, 60, 2, 8))
                self.assertNotIn(0x04CF5C, q.trace)
                p.put(BODY + 39, 1)
                # A lethal pellet never installs the surviving receiver's 60.
                # A stale byte can survive in the retired receiver's storage.
                for prior in (0, 19):
                    dead = deepcopy(p)
                    dead.put(BODY + 55, prior)
                    strike(dead, actor)
                    self.assertEqual(dead.byte(BODY + 39) & 127, 0)
                    self.assertEqual(dead.byte(BODY + 55), prior)
                site = CASES[actor][1]
                p.run(site, stop=(site + 4,), limit=1500)
                self.assertEqual((p.d, p.db, p.a & 255, p.p, p.m, p.ix), (BODY, 6, 255, 0xB1, 8, 8))
                self.assertEqual((p.word(0x1F30), p.byte(0x1F2F), p.byte(BODY + 39), p.byte(0x10D9)),
                                 (0x10D8, 0, 0x80, 6))
                self.assertLess(p.trace.index(0x04CF5C), p.trace.index(0x04CFA1))
                p.run(site + 4, limit=2000)
                self.assertEqual((p.word(BODY + 1), p.word(BODY + 2), p.byte(BODY + 58)), (4, 0, 0))
                self.assertEqual((p.byte(0xEB), p.byte(0xEC)), (1, 0) if actor == 0x56 else (0, 1))
                self.assertEqual(p.word(0x07C0 if actor == 0x56 else 0x0800), BODY)

    def test_all_eight_mavericks_from_contact_through_grounded_player_victory(self):
        for actor, clear in zip(CASES, (0x1FC8, 0x1FBE, 0x1FC2, 0x1FCA, 0x1FC4, 0x1FBC, 0x1FC0, 0x1FC6),
                                strict=True):
            with self.subTest(actor=actor):
                r = defeat_timeline(self.image, actor, height=89 if actor == 0x53 else 0)
                post = {0x52: 122, 0x53: 117, 0x59: 132}.get(actor, 123)
                self.assertEqual((r["hit"], r["submitted"], r["image"]), (0, 0, DEATH[actor]))
                self.assertEqual(r["initial"], {0x52: (2, 59, 0), 0x53: (1, 30, BODY),
                                                0x59: (2, 69, 0)}.get(actor, (1, 60, 0)))
                self.assertEqual(r.get("land"), (26, 2199, 29, 0) if actor == 0x53 else None)
                self.assertEqual((r["freeze"], r["release"], r["post"]), (post - 61, post - 1, post))
                self.assertEqual(r["control"], [(2, 0x9E, 0x041E), (post - 60, 0x98, 0x18), (post, 0x9E, 0x041E)])
                self.assertEqual(r["statuses"], [(post + t, phase) for t, phase in PALETTE_PHASES])
                first = (post + 4) & ~3
                self.assertEqual((r["smoke"], r["moving"]), (first, list(range(first, post + 247, 4))))
                expected = ([(t, 8) for t in range(1, 65, 16)] + [(t, 16) for t in range(65, 163, 14)] +
                            [(t, 24) for t in range(163, 247, 12)] + [(t, 32) for t in range(247, 488, 10)])
                self.assertEqual(r["bursts"], [(post + t, radius) for t, radius in expected])
                self.assertEqual((r["last"], r["hide"], r["restored"], r["done"]),
                                 (post + 488, post + 489, post + 521, post + 581))
                signal = post + (581 if actor == 0x53 else 582)
                self.assertEqual((r["victory"], r["clear"], r["stage"]), (signal, [clear], (8, 480)))
                self.assertEqual((r["request"], r["dispatch"]), ((signal + 1, 26), (signal + 2, 0x041A)))

    def test_shifted_clock_and_airborne_player_leave_the_post_and_completion_in_place(self):
        r = defeat_timeline(self.image, 0x52, clock=1, grounded=False)
        self.assertEqual((r["post"], r["smoke"], r["bursts"][0]), (122, 123, (123, 8)))
        self.assertEqual((r["victory"], r["request"], r["dispatch"]), (704, (705, 26), (706, 0x021A)))

    def test_detached_pincer_changes_the_submitted_death_image(self):
        p = prepare(self.image, 0x54, detached=True)
        strike(p, 0x54)
        self.assertIn(0x03D256, p.trace)
        self.assertNotIn(0x03D252, p.trace)
        self.assertEqual((p.word(BODY + 20), p.byte(BODY + 23), pack_first(p)), (0xB70A, 38, 0x10CC4B))

    def test_airborne_hornet_holds_the_full_timer_until_actual_floor_contact(self):
        base = prepare(self.image, 0x53)
        for height, land in ((9, 2), (32, 14), (41, 16), (57, 20), (73, 23), (89, 26), (96, 27)):
            p = deepcopy(base)
            p.put(BODY + 8, 2208 - height, 2)
            p.put(0x10E0, 2208 - height, 2)
            strike(p, 0x53)
            for t in range(1, land + 31):
                advance(p, t)
                self.assertEqual((p.word(0x1F1F), p.byte(BODY + 60), p.byte(BODY + 57)),
                                 (BODY, 0, 30) if t < land else (0, 1, max(land + 29 - t, 0)))
                self.assertEqual(0x04C0F7 in p.trace, 1 < t <= land)
                self.assertEqual(0x3FE1C9 in p.trace, t == land + 30)
                if t >= land:
                    self.assertEqual(p.word(BODY + 8), 2199)

    def test_two_first_requests_share_the_visit_and_enter_the_later_effect_pass(self):
        p = prepare(self.image, 0x56)
        strike(p, 0x56)
        for t in range(1, 125):
            advance(p, t)
            if t < 124:
                self.assertNotIn(0x3FE303, p.trace)
                self.assertNotIn(0x3FE38F, p.trace)
        self.assertLess(p.trace.index(0x3FE303), p.trace.index(0x3FE38F))
        self.assertEqual((p.word(0x1822), p.word(0x1842), p.byte(0x184E)), (0x8009, 0x0502, 8))
        p.run(0x00DB07, limit=4000)
        self.assertLess(p.trace.index(0x01F548), p.trace.index(0x01F31C))
        self.assertEqual((p.word(0x1818), p.word(0x1838)), (0x0101, 0x0101))
        self.assertEqual((p.word(0x1832), p.word(0x1834), p.byte(0x182F), p.byte(0x184F)),
                         (186, 512, 0x83, 0x85))

    def test_rematch_branch_after_completion_replaces_the_normal_player_signal(self):
        # Isolate the completed selector. Use the existing $1FB2 low-bit
        # command bypass. No rematch placements or earlier fight are asserted.
        for actor, mask in zip(CASES, (2, 1, 128, 64, 8, 4, 16, 32), strict=True):
            p = prepare(self.image, actor)
            strike(p, actor)
            p.put(0x1FAE, 12)
            p.put(0x1FB2, 1)
            p.put(BODY + 58, 4)
            advance(p, 1)
            self.assertIn(0x04D8E1, p.trace)
            self.assertEqual((p.word(BODY), p.byte(0x1F36), p.byte(0x1FDA), p.byte(0x1FB5)),
                             (0, 0x80, mask, 1))
            p.d = 0
            p.run(0x009C5D)
            self.assertEqual((p.byte(0xD2), p.word(0xD6)), (14, 0))
            self.assertNotEqual(player_visit(p) & 255, 26)
            self.assertNotIn(0x0481E1, p.trace)


if __name__ == "__main__":
    unittest.main()
