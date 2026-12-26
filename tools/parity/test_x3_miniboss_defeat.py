"""X3 USA. Three contact and retirement paths for the stage 8 and 11 rooms.

The supplied hit is the time origin. One visit means one enemy sweep. For the
$5B alternate-character path the sweeps after the hit come from $00:9C4D
through the full $00:D957 call, including the RNG, player and collision. The
two control cases visit the enemy and effect pools and consume pending player
requests only. All three replay the independently measured palette statuses.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import X
from test_x3_bank01_pickups import foreground
from test_x3_banks3c_3f import PALETTE_PHASES
from test_x3_boss_defeat import BODY, player_visit
from test_x3_vile_defeat import admit, next_visit, overlap


HELPER = 0x1818
FIXED = 0x0CC8
SEGMENTS = tuple(range(BODY + 64, BODY + 6 * 64, 64))
ROOMS = {0x27: (8, 49, 2768, 880, 768), 0x5B: (11, 40, 2752, 1920, 1792)}


def scene(image, actor, alternate=False):
    stage, index, x, y, top = ROOMS[actor]
    marker = placements.decode_directory(image, placements.DIRECTORIES["X3"])[stage][2][index]
    if (marker.kind, marker.selector, marker.parameter, marker.x, marker.y) != (3, actor, 0, x, y):
        raise ValueError("Incorrect room target")
    p = foreground(image, stage, stage)
    p.s = p.word(0x068067)
    for slot in (0x10, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 2560, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, top, 2)
    for a, v in ((BODY, 1), (BODY + 10, actor), (BODY + 5, x), (BODY + 8, y), (0xC1, 0x1313),
                 (0x09D6, 0x0D37), (0x09D8, 0x0201), (0x09DD, 2610), (0x09E0, top + 159),
                 (0x09F8, 0xB404), (0x0A37, 0xFA80)):
        p.put(a, v, 2)
    for a, v in ((0x09FF, 16), (0x1FB2, 0x11), (0xD2, 4), (0x0A03, 4), (0x09F6, 64),
                 (0x1F18, 6), (0x0A8E, 2 if alternate else 0), (0x0A95, 14)):
        p.put(a, v)
    return p


def effect_pass(p):
    p.d = 0
    p.run(0x00DA16, stop=(0x00DA23,), limit=30000)


def before_hit(image, actor, alternate=False):
    """Run the setup, fixed-camera arrival and ordinary room updates.

    The stage-8 strike is one pass after 138, when all five segments have
    allocated. In stage 11 the strike follows the entry into mode two.
    """
    p = scene(image, actor, alternate)
    t = 0
    jobs = []
    births = []
    active = None

    def visit():
        nonlocal t, active
        t += 1
        next_visit(p, t)
        if 0x3996D4 in p.trace:
            births.append(t)
        if active is None and p.word(BODY) == 0x0201:
            active = t
        effect_pass(p)

    while t < (138 if actor == 0x27 else 75):
        visit()
        if p.byte(0x40):
            jobs.append((t, *admit(p, visit)))
    return p, active, jobs, births


def high_pointers(p):
    """Observe each packed image in write order. The device index stays zero."""
    q = deepcopy(p)
    q.d = 0
    q.p &= ~X
    q.put(0x6620, 0)
    q.run(0x038EF9)
    pointers = []
    for addr, byte in q.writes:
        if addr == 0x066227:
            pointers.append(byte)
        elif addr == 0x066228:
            pointers[-1] = (pointers[-1] & 255) | byte << 8
        elif addr == 0x066229:
            pointers[-1] |= byte << 16
    if q.trace.count(0x038F70) != len(pointers):
        raise AssertionError("Unexpected number of packed records")
    return pointers


def palette(p, elapsed):
    """Publish one measured phase before the current pass."""
    phase = dict(PALETTE_PHASES).get(elapsed)
    if phase is not None:
        p.put(0x58, phase)
        if phase == 255:
            p.put(0x50, 0)


def observed_contact(p, hp=1):
    overlap(p, BODY, 0, hp=hp)
    p.put(0x10D8, 0, 2)
    return [pc for pc in p.trace if pc in (0x04CB74, 0x04CF5C, 0x02D636, 0x04B94A, 0x399541)]


def stock(p, *, flags=None):
    """Isolate the ordinary maximum-charge increment from a post-event state."""
    q = deepcopy(p)
    if flags is not None:
        q.put(0x1FB2, flags)
    q.d = 0x09D8
    for off, value in ((0x33, 0), (0x57, 199), (0xB7, 0)):
        q.put(q.d + off, value)
    q.run(0x04ACF8)
    return tuple(q.byte(q.d + off) for off in (0x57, 0x58, 0x8E, 0x8F, 0xB7, 0x82))


def rescue(p):
    """Continue a lethal stage-11 hit with +$B6=2 until the fixed slot exits.

    The input task receives mapped held $80. Begin at the global RNG call
    after the input mapper. The scene-admission service after $D957 is not
    run. Both conditions isolate the room in the original foreground. Each
    Probe.run discards the previous instruction list. Keep milestone values,
    never the raw traces or graphics.
    """
    t = 0
    result = dict(actors=[], fixed=[], player=[], orders=[], window=[], jobs=[], marks=[],
                  latch=[], arrival=[], health=[], stock=[], guard=[], bursts=[], moving=[], linked=[],
                  retained=[], handoff=[], end=None, last=0)
    tracked = (0x04DC97, 0x03B23B, 0x03B29E, 0x3FE1E5, 0x3FE21B, 0x3FE23D,
               0x3FE25F, 0x3FE28B, 0x01FB20, 0x089671, 0x03B2B9, 0x03B32B,
               0x03B1FD, 0x03A9D6, 0x03A9FA, 0x03B33D)
    fields = {"actors": BODY + 59, "fixed": FIXED + 2, "player": 0x09DA,
              "health": 0x09FF, "stock": 0x1FB2, "guard": 0x0A8E}
    previous = {}
    post = None

    def visit():
        nonlocal t, post
        t += 1
        if post is not None:
            palette(p, t - post)
        p.d = 0
        if p.word(0xA4) or p.word(0xA6):
            p.run(0x7E2239, stop=(0x7E22CC,), limit=10000)
        for a in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0x09D3, 0x1F38):
            p.put(a, 0)
        p.put(0x09CB, t)
        p.put(0x09CC, t - 1)
        p.run(0x009C4D, stop=(0x009C54,), limit=28000)
        if p.pc != 0x009C54 or p.byte(0x1F36):
            raise AssertionError("Wrong sweep end or unexpected stage-clear signal")
        seen = set(p.trace)
        if 0x3FE21B in seen:
            post = t
        if 0x3FE38F in seen:
            result["bursts"].append(t)
        if 0x3FE303 in seen:
            result["moving"].append(t)
        if 0x01FB18 in seen:
            result["linked"].append(t)
        if 0x03B2B2 in seen:
            result["retained"].append((t, p.byte(FIXED + 60), p.word(FIXED + 30), p.byte(BODY + 52)))
        if 0x03B2F1 in seen or 0x03B32B in seen or 0x03B33D in seen:
            result["orders"].append((t, [pc for pc in p.trace if pc in (
                0x03B2F1, 0x03B309, 0x03B32B, 0x03B331, 0x03B344, 0x03B34F, 0x03B36F,
                0x048000, 0x0491ED, 0x04B58A)]))
        if 0x04DC97 in seen:
            result["handoff"].append((t, p.word(BODY + 5), p.word(BODY + 8), p.byte(BODY + 43),
                                      p.word(FIXED), p.byte(FIXED + 10), p.word(0x09D6)))
        for key, addr in fields.items():
            value = p.word(addr) if key == "player" else p.byte(addr)
            if previous.get(key) != value:
                result[key].append((t, value))
                previous[key] = value
        for pc in tracked:
            if pc in seen:
                result["marks"].append((t, pc))
        for pc in (0x02FB10, 0x02FB21, 0x02FB52, 0x02FB9D):
            if pc in seen:
                result["window"].append((t, pc))
        if any(p.word(0x0800 + 2 * i) == BODY for i in range(p.byte(0xEC))):
            result["last"] = t
        if 0x03B2F1 in seen or (p.byte(FIXED + 2) == 6 and p.byte(0x0A03) & 4):
            if len(result["arrival"]) < 2:
                result["arrival"].append((t, p.word(0x09DD), p.word(0x09E0), p.word(0x09DA), p.byte(0x0A03)))
        if t in (967, 1027, 1087, 1813):
            result["latch"].append((t, p.word(BODY), p.byte(BODY + 52), p.byte(0x1F27), p.byte(0x1F5F)))
        if t > 2000:
            raise AssertionError("Unfinished Zero intervention")

    while p.byte(BODY) or p.byte(FIXED):
        visit()
        if p.byte(0x40) or p.byte(0x60):
            start = t
            result["jobs"].append((start, *admit(p, visit), t))
    result["end"] = (t, p.word(0x09DA), p.byte(0x1F36), p.byte(0x1F45),
                     p.byte(0x1F4F), p.byte(0x0A54), p.byte(0x0A95))
    return result


def room_end(p, actor):
    """Run just the ordinary room owner, effects and pending player requests."""
    result = dict(body=[], controls=[], events=[], last=None, bursts=[], moving=[], second=[],
                  linked=[], segments=[], smoke=[], reservations=[], commands=[], freeze=[], flags=[])
    for t in range(1, 751):
        palette(p, t - 93)
        request = next_visit(p, t)
        if request:
            result["controls"].append((t, *request))
        if t == 1:
            result["second"] = high_pointers(p)
        if p.byte(0xEB if actor == 0x27 else 0xEC):
            result["body"].append(t)
        for pc in (0x3FE1E5, 0x3FE21B, 0x3FE23D, 0x3FE25F, 0x3FE28B,
                   0x089662, 0x089671, 0x39950C, 0x399523, 0x399579):
            if pc in p.trace:
                result["events"].append((t, pc, p.trace.count(pc)))
        if 0x3FE303 in p.trace:
            result["moving"].append((t, 0x3FE30E in p.trace))
        if 0x3FE38F in p.trace:
            result["bursts"].append(t)
        if actor == 0x27:
            if 0x39954C in p.trace:
                result["segments"].append((t, p.trace.count(0x39954C)))
            if 0x39956A in p.trace:
                tail = p.trace[p.trace.index(0x39956A):]
                result["smoke"].append((t, tail.count(0x39956A)))
                if 0x04D751 in tail:
                    result["reservations"].append((t, tail.count(0x04D751), tail.count(0x04D6B9)))
                if 0x04D705 in tail:
                    result["commands"].append((t, tail.count(0x04D705)))
            if t in (31, 32, 91, 92, 99, 100, 581, 582):
                result["freeze"].append((t, p.byte(SEGMENTS[0] + 57), p.byte(BODY + 52), p.byte(0xEC)))
        elif p.byte(FIXED):
            raise AssertionError("Unexpected intervention for X")
        if p.byte(0x1F36):
            raise AssertionError("Unexpected stage-clear signal")
        if not p.byte(BODY):
            result["last"] = t
            result["final"] = (p.byte(0x1F5F), p.byte(0x0A7B), p.word(0x0440))
            result["drop"] = (p.word(0x1518), p.word(0x1522), p.word(0x151D), p.word(0x1520), p.word(0x09D6))
            result["drop_path"] = [pc for pc in p.trace if pc in (0x04D5E5, 0x04D61A, 0x04D631)]
            break
        effect_pass(p)
        if actor == 0x5B:
            if 0x01FB18 in p.trace:
                raise AssertionError("Ordinary defeat must not advance the pursuit-only link")
            if 0x01FB20 in p.trace:
                result["linked"].append(t)
            if t in (581, 582, 673, 674):
                result["flags"].append((t, p.word(HELPER), p.byte(BODY + 52),
                                        0x01FB1C in p.trace, 0x01FB10 in p.trace))
    if not result["last"]:
        raise AssertionError("Room did not release the primary slot")
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3MinibossDefeatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def check_damage(self, p, hp, flash, receiver):
        surviving = deepcopy(p)
        observed_contact(surviving, hp + 1)
        self.assertEqual((surviving.word(BODY), surviving.byte(BODY + 39), surviving.byte(BODY + 55),
                          surviving.byte(BODY + 40)), (0x0201, 0x81, flash, receiver))
        lethal = deepcopy(p)
        observed_contact(lethal, hp)
        self.assertEqual((lethal.word(BODY), lethal.byte(BODY + 39)), (0x0401, 0x80))

    def check_ordinary(self, p, actor):
        result = room_end(p, actor)
        self.assertEqual(result["body"], list(range(1, 582)))
        self.assertEqual(result["moving"], [(t, True) for t in range(96, 337, 4)])
        self.assertEqual(result["bursts"], [*range(94, 158, 16), *range(158, 256, 14),
                                            *range(256, 340, 12), *range(340, 581, 10)])
        expected = [(32, 0x3FE1E5, 1), (93, 0x3FE21B, 1), (582, 0x3FE23D, 1)]
        if actor == 0x27:
            expected.append((582, 0x399579, 5))
        expected += [(614, 0x3FE25F, 1), (674, 0x3FE28B, 1)]
        expected += ([(674, 0x39950C, 1), (674, 0x399523, 1)] if actor == 0x27 else
                     [(734, 0x089662, 1), (734, 0x089671, 1)])
        self.assertEqual(result["events"], expected)
        controls = [(1, 0x9E, 0x041E)] if actor == 0x5B else []
        self.assertEqual(result["controls"], controls + [(33, 0x98, 0x18), (93, 0x9E, 0x041E)])
        self.assertEqual(result["last"], 674 if actor == 0x27 else 734)
        self.assertEqual(result["final"], (0, 128, 0x3DF2))
        self.assertEqual(player_visit(p), 0x0200)
        self.assertEqual(p.byte(0x1F36), 0)
        return result

    def test_worm_chain_uses_five_independent_delays_and_a_masked_effect_request(self):
        p, active, jobs, births = before_hit(self.image, 0x27)
        self.assertEqual((active, jobs, births), (69, [(61, 0xB1FC, 8, 3, 0)], [84, 97, 110, 123, 136]))
        self.assertEqual((p.byte(BODY + 39), p.byte(0x7FCFFC), p.byte(BODY + 40)), (64, 32, 0x21))
        self.assertEqual([(p.word(s + 5) - 2560, p.word(s + 8) - 768, p.byte(s + 59)) for s in SEGMENTS],
                         [(208, 53, 1), (214, 46, 2), (219, 37, 3), (222, 29, 4), (224, 19, 5)])
        self.check_damage(p, 3, 96, 0x21)
        self.assertEqual(observed_contact(p), [0x02D636, 0x04CB74, 0x04CF5C] +
                         [0x399541, 0x02D636] * 4 + [0x399541])
        self.assertEqual((p.byte(BODY + 39), p.byte(0x7FCFFC), p.byte(0x1F45), p.byte(0x1F4F)),
                         (128, 32, 127, 127))
        self.assertEqual([(p.byte(s + 2), p.byte(s + 57), p.word(s + 60)) for s in SEGMENTS],
                         [(8, 40, BODY)] * 5)
        self.assertEqual((p.byte(0xEB), p.byte(0xEC), p.word(0x07C0)), (1, 4, BODY))
        self.assertEqual([p.word(0x0800 + 2 * i) for i in range(4)], list(SEGMENTS[:4]))
        pointers = [0x0FBDC2, 0x0FBF1C, 0x0FBFE9, 0x0FBFE9, 0x0FBFE9]
        self.assertEqual(high_pointers(p), pointers)
        effect_pass(p)
        result = self.check_ordinary(p, 0x27)
        self.assertEqual(result["second"], pointers)
        self.assertEqual(result["freeze"], [(31, 9, 0, 4), (32, 9, 0, 4), (91, 9, 0, 4), (92, 8, 0, 4),
                                            (99, 1, 0, 4), (100, 1, 0, 4), (581, 1, 0, 4), (582, 1, 1, 0)])
        self.assertEqual(result["segments"], [(t, 5) for t in (*range(1, 32), *range(92, 583))])
        self.assertEqual(result["smoke"], [(t, 5) for t in range(100, 583)])
        self.assertEqual(result["commands"], [(t, 5) for t in range(112, 577, 16)])
        self.assertEqual(result["reservations"], [(t, 5, 5) for t in range(128, 577, 32)])
        self.assertEqual(result["drop_path"], [0x04D5E5, 0x04D61A, 0x04D631])
        self.assertEqual(result["drop"], (1, 0x0202, 2759, 829, 0x5105))
        self.assertFalse(any(p.word(s) for s in SEGMENTS))

    def test_stage_eleven_x_retires_helper_then_waits_sixty_without_a_fixed_owner(self):
        p, active, jobs, births = before_hit(self.image, 0x5B)
        self.assertEqual((active, jobs, births), (75, [], []))
        self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 40), p.word(0x09D6)), (32, 16, 0x275E))
        self.assertEqual((p.word(HELPER), p.byte(HELPER + 10), p.word(HELPER + 26)), (0x0201, 0x26, BODY))
        self.check_damage(p, 2, 60, 1)
        self.assertEqual(observed_contact(p), [0x04CB74, 0x04CF5C, 0x02D636, 0x04B94A])
        self.assertEqual(high_pointers(p), [0x118F9E])
        effect_pass(p)
        self.assertEqual(p.word(HELPER), 0x0401)
        result = self.check_ordinary(p, 0x5B)
        self.assertEqual(result["second"], [0x118F9E])
        self.assertEqual(result["linked"], [674])
        self.assertEqual(result["flags"], [(581, 0x0401, 0, True, False), (582, 0x0401, 1, False, True),
                                           (673, 0x0401, 1, False, True), (674, 0, 0xFF, False, False)])
        self.assertEqual(result["drop_path"], [])
        self.assertEqual((p.byte(0x1FB2), stock(p)), (0x11, (200, 10, 2, 2, 0, 4)))

    def test_zero_intervention_reads_retired_body_then_arrives_as_x_and_grants_the_saber(self):
        p, active, jobs, births = before_hit(self.image, 0x5B, alternate=True)
        self.assertEqual((active, jobs, births), (75, [], []))
        self.assertEqual((p.word(0x09D6), p.word(0x09DD), p.word(0x09E0), p.byte(0x0A8E)),
                         (0x275E, 2610, 1951, 2))
        self.assertEqual(observed_contact(p), [0x04CB74, 0x04CF5C, 0x02D636, 0x04B94A])
        self.assertEqual(high_pointers(p), [0x118F9E])
        effect_pass(p)
        self.assertIn(0x01FACF, p.trace)
        self.assertEqual((p.word(HELPER), p.word(HELPER + 26)), (0x0401, BODY))
        r = rescue(p)
        self.assertEqual(r["actors"], [(1, 8), (2, 10), (294, 2), (967, 4), (1027, 6)])
        self.assertEqual(r["linked"], list(range(1, 294)))
        self.assertEqual(r["handoff"], [(294, 2610, 1949, 4, 0x0EFF, 1, 0x71CA)])
        self.assertEqual(r["marks"], [(294, 0x04DC97), (295, 0x03B23B), (300, 0x03B29E),
                                      (325, 0x3FE1E5), (386, 0x3FE21B), (875, 0x3FE23D),
                                      (907, 0x3FE25F), (967, 0x3FE28B), (967, 0x01FB20),
                                      (1027, 0x089671), (1087, 0x03B2B9), (1117, 0x03B32B),
                                      (1785, 0x03B1FD), (1793, 0x03A9D6), (1812, 0x03A9FA),
                                      (1813, 0x03B33D)])
        self.assertEqual(r["bursts"], [*range(387, 451, 16), *range(451, 549, 14),
                                       *range(549, 633, 12), *range(633, 874, 10)])
        self.assertEqual(r["moving"], list(range(388, 633, 4)))
        self.assertEqual(r["last"], 874)
        self.assertEqual(r["retained"], [(t, 1087 - t, BODY, 255) for t in range(968, 1088)])
        self.assertEqual(r["latch"], [(967, 0x0401, 255, 0, 1), (1027, 0, 255, 0, 1),
                                      (1087, 0, 255, 1, 1), (1813, 0, 255, 0, 0)])
        self.assertEqual(r["fixed"], [(1, 0), (295, 2), (300, 4), (1087, 6), (1117, 8),
                                      (1784, 10), (1785, 12), (1793, 14), (1812, 16)])
        self.assertEqual(r["orders"], [(1087, [0x03B2F1, 0x03B309, 0x048000, 0x0491ED, 0x04B58A]),
                                       (1117, [0x03B32B, 0x03B331, 0x048000, 0x04B58A]),
                                       (1813, [0x03B344, 0x03B34F, 0x03B36F, 0x048000, 0x04B58A])])
        self.assertEqual(r["arrival"], [(1087, 2658, 1792, 0x0222, 0), (1107, 2658, 1951, 0x0222, 4)])
        self.assertEqual(r["player"], [(1, 0x041E), (326, 0x18), (386, 0x041E), (1087, 0x0222),
                                       (1108, 0x0422), (1116, 0), (1117, 0x041E), (1813, 0x0200)])
        self.assertEqual(r["window"], [(1208, 0x02FB10), (1734, 0x02FB21), (1783, 0x02FB52), (1784, 0x02FB9D)])
        self.assertEqual(r["jobs"], [(1208, 0xE624, 526, 6, 0x4D, 1733)])
        self.assertEqual(r["health"], [(1, 16), (294, 1), (1813, 14)])
        self.assertEqual(r["guard"], [(1, 2), (1087, 0)])
        self.assertEqual(r["stock"], [(1, 0x11), (1813, 0xD1)])
        self.assertEqual(r["end"], (1813, 0x0200, 0, 0, 0, 0, 14))
        self.assertEqual(stock(p), (200, 10, 2, 2, 0xD1, 8))
        self.assertEqual(stock(p, flags=0x51), (200, 10, 2, 2, 0, 4))
        self.assertEqual(stock(p, flags=0x91), (200, 10, 2, 2, 0x91, 8))

    def test_retired_owner_poll_uses_the_sign_and_does_not_revalidate_the_slot(self):
        p = scene(self.image, 0x5B, alternate=True)
        for a, v in ((FIXED, 0x0EFF), (FIXED + 2, 4), (FIXED + 10, 1), (FIXED + 30, BODY),
                     (FIXED + 60, 60), (FIXED + 19, 2), (BODY, 0)):
            p.put(a, v, 2)
        for header in (0, 0x0201):
            for marker in (0, 1, 127, 128, 255):
                with self.subTest(header=header, marker=marker):
                    q = deepcopy(p)
                    q.put(BODY, header, 2)
                    q.put(BODY + 10, 1)
                    q.put(BODY + 52, marker)
                    q.d = 0
                    q.run(0x00D976, stop=(0x00D983,), limit=1500)
                    self.assertIn(0x03B2AB, q.trace)
                    self.assertEqual((q.byte(FIXED + 60), q.byte(FIXED + 2), q.byte(0x1F27)),
                                     (59 if marker >= 128 else 60, 4, 0))
                    self.assertEqual((q.m, q.ix, q.db), (8, 8, 6))
        for x, target in ((2687, 2735), (2688, 2736), (2689, 2641)):
            with self.subTest(x=x):
                q = deepcopy(p)
                q.put(FIXED + 5, x, 2)
                q.put(FIXED + 60, 1)
                q.put(BODY + 52, 255)
                q.d = 0
                q.run(0x00D976, stop=(0x00D983,), limit=2500)
                self.assertEqual((q.word(0x09DD), q.word(0x09E0), q.byte(0x0A8E)), (target, 1792, 0))
                self.assertEqual((q.byte(0x0A7B), q.byte(FIXED + 2), q.byte(0x1F27)), (0xA2, 6, 1))

    def test_worm_main_and_chained_allocation_failures_consume_their_different_latches(self):
        p = scene(self.image, 0x27)
        p.d = BODY
        p.put(BODY + 52, 8, 2)
        p.put(BODY + 60, BODY, 2)
        for s in range(BODY + 64, 0x10D8, 64):
            p.put(s + 1, 1)
        p.run(0x3996B7)
        self.assertIn(0x3996D2, p.trace)
        self.assertNotIn(0x3996D4, p.trace)
        self.assertEqual(p.word(BODY + 62), 1)
        self.assertEqual([(i.m, i.x) for i in p.executed.values() if i.bus == 0x3996C7], [(8, 8)])
        p.put(0x1099, 0)
        p.run(0x3996B7)
        self.assertNotIn(0x3996CC, p.trace)
        self.assertEqual(p.word(0x1098), 0)
        # Re-arm in isolation. The last available slot receives both links.
        p.put(BODY + 62, 0, 2)
        p.run(0x3996B7)
        self.assertEqual((p.word(0x1098), p.word(0x10A2), p.word(0x10D4), p.word(0x10D6)),
                         (1, 0x0127, BODY, BODY))
        for ordinal in (3, 5):
            q = deepcopy(p)
            q.d = 0x1098
            q.put(q.d + 57, 13, 2)
            q.put(q.d + 59, ordinal)
            q.run(0x399654)
            self.assertEqual(0x3996CC in q.trace, ordinal == 3)
            self.assertNotIn(0x3996D4, q.trace)
            self.assertEqual(q.word(0x10D6), 0 if ordinal == 3 else BODY)
            self.assertEqual((q.m, q.ix), (8, 8))
            q.put(0x1059, 0)
            q.run(0x399654)
            self.assertNotIn(0x3996CC, q.trace)
            self.assertEqual(q.word(0x1058), 0)
