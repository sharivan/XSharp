"""Neon Tiger's guard against shots allocated by the live X3 player pass.

Use the stage 08 foreground and a fixed camera with both pairs of limits populated.
The separate idle-only controls supply states immediately before the nested JMP.
"""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, N, Z
from test_x3_dispatch_boundaries import BODY, admission
from test_x3_saber_motion import inputs


PLAYER, SHOT = 0x09D8, 0x10D8
OBSERVE = (0x04A50A, 0x01898B, 0x018FBE, 0x02DF87, 0x13DE4A, 0x13DEEE, 0x13DEF2, 0x13DEF7,
           0x13DF02, 0x13DF04, 0x13DF12, 0x13DF20, 0x13DF2F, 0x13DF34, 0x13DF3F, 0x13DF41,
           0x13DE4D, 0x04CBAA, 0x04CF0E, 0x04CF3D, 0x04CFEC, 0x13DE8D)


def _step(p, t, held):
    """The first admission visit uses logic clock zero. All displayed t values are zero based."""
    inputs(p, t+1, 0x4000 if held else 0)
    requests, cells = [], []
    read = p.byte

    def capture(address):
        value = read(address)
        if p.trace and p.trace[-1] == 0x04CF0E:
            if (p.d, p.x, p.m, p.ix, p.db) != (BODY, SHOT, 8, 16, 6) or address != 0x06E4A5+p.y:
                raise ValueError("Unknown weapon lookup")
            cells.append((address, value))
        return value

    p.byte = capture
    try:
        p.run(0x009C40, stop=(0x009C54,), limit=22500,
              hooks={0x0083D5: lambda q: requests.append((q.a & 255, q.y & 255))})
    finally:
        del p.byte
    if requests != ([(0x59, 0xF9)] if t == 0 else []) or p.pc != 0x009C54 or 0x13DCA0 not in p.trace:
        raise ValueError(f"Unexpected room pass on visit {t}")
    if len(cells) > 1 or (p.word(0x1E5D), p.word(0x1E60)) != (7424, 1280):
        raise ValueError("Unexpected camera or extra response")
    return cells[0] if cells else (0, 0)


@lru_cache(maxsize=1)
def _room(image):
    p = admission(image, load_map=True)
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 7424, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1280, 2)
    # The marker, foreground and initial player record come from admission().
    # Place X on his floor, eight pixels below the taller boss's landing origin.
    for a, v in ((0x09F6, 64), (0x0A41, 64), (0x0A3F, 3), (0x0A03, 4), (0x1FD2, 16),
                 (0x09DB, 2), (0x7EFFC2, 0x20)):
        p.put(a, v)
    for a, v in ((0x09E0, 1455), (0x09FA, 7552), (0x09FC, 1455), (0x7EFFC0, 0x8040)):
        p.put(a, v, 2)
    for t in range(195):
        _step(p, t, False)
        if (p.word(0x09DD), p.word(0x09E0)) != (7552, 1455):
            raise ValueError("Player moved during the introduction")
        if t in (0, 194) and p.byte(0x0A7B) != (0x9E if t == 0 else 0x80):
            raise ValueError("Unexpected player control request")
    if (p.word(BODY), p.word(BODY+2), p.word(BODY+5), p.word(BODY+8), p.byte(BODY+39),
            p.byte(BODY+40), p.byte(0x1F57), p.byte(0x0A55), p.word(SHOT)) != (
            0x0201, 0, 7632, 1447, 0xA0, 0x19, 0x19, 0, 0):
        raise ValueError("Unexpected first combat state")
    return p


def _visit(p, t, held):
    timer = p.byte(BODY+57)
    address, response = _step(p, t, held)
    return dict(t=t, held=int(held), playerX=p.word(PLAYER+5), playerY=p.word(PLAYER+8),
                playerMode=p.word(PLAYER+2), chargeWord=p.word(0x0A2F), chargedLive=p.byte(0x0A55),
                weapon=p.byte(SHOT+10), shotSlot=p.word(SHOT), shotX=p.word(SHOT+5),
                shotY=p.word(SHOT+8), shotBox=p.word(SHOT+32), bodyX=p.word(BODY+5),
                bodyY=p.word(BODY+8), action=p.byte(BODY+2), step=p.byte(BODY+3),
                previousTimer=timer, timer=p.byte(BODY+57), flash=p.byte(BODY+55),
                hp=p.byte(BODY+39) & 127, receiver=p.byte(BODY+40), saved=p.byte(0x1F57),
                address=address, response=response, sites=tuple(pc for pc in p.trace if pc in OBSERVE))


def neon_guard_trace(image, press=195, release=254, through=314):
    """Return combat visits indexed by admission t, holding Y on [press, release)."""
    if not 195 <= press < release <= through <= 314:
        raise ValueError("Expected a bounded hold in the first two combat actions")
    p = deepcopy(_room(image))
    return {t: _visit(p, t, press <= t < release) for t in range(195, through+1)}


def _idle(image, *, step=2, timer=2, hp=32, x=7552, mode=0, selection=0, active=1, seed=0):
    p = Probe(image, db=6, d=BODY)
    row = 13 if step == 4 else 25
    for a, value in ((1, 2), (3, step), (17, 0x29), (22, 0x79), (39, hp), (40, row),
                     (57, timer), (59, 0xA3), (61, 0x5A)):
        p.put(BODY+a, value)
    for a, v in ((0x1F57, row), (0x09DA, mode), (0x0A0B, selection), (0x0A55, active)):
        p.put(a, v)
    p.put(BODY+5, 7632, 2)
    p.put(0x09DD, x, 2)
    p.put(0x09D6, seed, 2)
    p.run(0x13DED0)
    if (p.m, p.ix, p.d, p.db, p.s) != (8, 8, BODY, 6, 0x1FF):
        raise ValueError("Unbalanced idle action")
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the approved X3 USA image")
class NeonGuard(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_last_guard_visit_and_first_unguarded_release_in_the_same_room(self):
        p = deepcopy(_room(self.image))
        for t in range(195, 254):
            row = _visit(p, t, True)
            self.assertEqual((row["playerX"], row["playerY"], row["shotSlot"], row["chargedLive"]),
                             (7552, 1455, 0, 0))
            self.assertEqual((row["timer"], row["receiver"], row["step"]), (255-t, 25, 2))
            if t == 195:
                self.assertEqual((row["playerMode"], row["chargeWord"]), (0x0200, 0x0200))
            if t in (214, 215):
                fork = deepcopy(p)
                released = _visit(fork, t+1, False)
                self.assertEqual((released["chargedLive"], released["receiver"]), (0, 25) if t == 214 else (1, 13))
                self.assertEqual(released["chargeWord"], t-195)
        for release, end in ((254, 314), (255, 265)):
            with self.subTest(release=release):
                q = deepcopy(p)
                visits = {t: _visit(q, t, t < release) for t in range(254, end+1)}
                launched = visits[release]
                self.assertEqual((launched["chargedLive"], launched["weapon"], launched["shotSlot"],
                                  launched["shotX"], launched["shotY"], launched["shotBox"]),
                                 (1, 1, 0x0201, 7566, 1451, 0))
                self.assertEqual(launched["sites"][:4], (0x04A50A, 0x01898B, 0x13DE4A, 0x13DEEE))
                self.assertTrue(all((r["playerX"], r["playerY"]) == (7552, 1455) for r in visits.values()))
                hits = [r for r in visits.values() if r["address"]]
                self.assertEqual(len(hits), 1)
                hit = hits[0]
                if release == 254:
                    self.assertEqual((launched["previousTimer"], launched["step"], launched["timer"]), (2, 4, 60))
                    self.assertEqual(launched["sites"][4:9], (0x13DEF2, 0x13DEF7, 0x13DF02, 0x13DF04, 0x13DE4D))
                    self.assertEqual((hit["t"], hit["address"], hit["response"], hit["shotSlot"],
                                      hit["hp"], hit["bodyX"], hit["shotX"]),
                                     (266, 0x06E668, 128, 0x0401, 32, 7632, 7584))
                    self.assertIn(0x04CFEC, hit["sites"])
                    self.assertTrue(all(r["receiver"] == r["saved"] == 13 and r["timer"] == 314-t
                                        for t, r in visits.items() if t < 314))
                    self.assertEqual((visits[314]["timer"], visits[314]["action"], visits[314]["receiver"]),
                                     (0, 2, 25))
                else:
                    self.assertEqual((launched["previousTimer"], launched["timer"], launched["action"]), (1, 0, 2))
                    self.assertEqual(launched["sites"][4:10],
                                     (0x13DF12, 0x13DF20, 0x13DF34, 0x13DF3F, 0x13DF41, 0x13DE4D))
                    self.assertEqual((hit["t"], hit["address"], hit["response"], hit["shotSlot"],
                                      hit["hp"], hit["bodyX"], hit["bodyY"], hit["shotX"], hit["flash"]),
                                     (265, 0x06E856, 1, 0x0801, 31, 7620, 1441, 7572, 60))
                    self.assertIn(0x04CF3D, hit["sites"])

    def test_guard_replaces_a_flashing_pellet_row_and_survives_its_expiry(self):
        rows = neon_guard_trace(self.image, press=196, release=226, through=286)
        self.assertEqual((rows[196]["weapon"], rows[196]["shotSlot"]), (0, 0x0201))
        self.assertEqual([(t, r["address"], r["response"], r["flash"]) for t, r in rows.items() if r["address"]],
                         [(205, 0x06E855, 1, 60), (238, 0x06E668, 128, 27)])
        self.assertEqual([(t, rows[t]["receiver"], rows[t]["saved"], rows[t]["flash"]) for t in
                          (205, 225, 226, 265, 286)],
                         [(205, 1, 25, 60), (225, 1, 25, 40), (226, 13, 13, 39),
                          (265, 13, 13, 0), (286, 25, 25, 0)])
        self.assertIn(0x02DF87, rows[265]["sites"])
        self.assertEqual((rows[226]["shotBox"], rows[238]["shotBox"]), (0xB7FB, 0xB80F))
        self.assertEqual((rows[252]["chargedLive"], rows[253]["chargedLive"]), (1, 0))
        self.assertTrue(all(r["hp"] == 31 for t, r in rows.items() if t >= 205))

    def test_face_first_then_rearm_only_when_selected_and_active(self):
        for selection, live in ((0, 0), (2, 1), (0, 1), (0, 255)):
            for x in (7631, 7632, 7633):
                p = _idle(self.image, selection=selection, active=live, x=x)
                guard = selection == 0 and live != 0
                self.assertEqual(bool(p.byte(BODY+17) & 64), x >= 7632)
                self.assertEqual(0x13DEF7 in p.trace, not selection)
                self.assertEqual((p.byte(BODY+3), p.byte(BODY+57), p.byte(BODY+40), p.byte(0x1F57)),
                                 (4, 60, 13, 13) if guard else (2, 1, 25, 25))
                if guard:
                    self.assertEqual(p.word(BODY+20), 0xBD87)
        p = _idle(self.image, step=0)
        self.assertEqual((p.byte(BODY+3), p.byte(BODY+57), p.word(BODY+20)), (2, 60, 0xBC90))
        self.assertNotIn(0x13DEF2, p.trace)
        p = _idle(self.image, step=4, timer=60, x=8000)
        self.assertEqual((p.byte(BODY+17), p.byte(BODY+57)), (0x29, 59))
        self.assertNotIn(0x02E13F, p.trace)
        p = _idle(self.image, step=4, timer=0)
        self.assertTrue(p.p & N)
        self.assertEqual(p.byte(BODY+57), 255)

    def test_unavailable_player_preserves_guard_without_a_draw(self):
        p = _idle(self.image, step=4, timer=1, mode=0x74, seed=0x0103)
        self.assertTrue(p.p & Z)
        self.assertEqual((p.word(BODY+2), p.byte(BODY+40), p.byte(0x1F57), p.word(0x09D6)), (0, 13, 13, 0x0103))
        self.assertEqual((p.byte(BODY+59), p.byte(BODY+61)), (0xA3, 0x5A))
        self.assertNotIn(0x04BE35, p.trace)
        p.run(0x13DED0)
        self.assertEqual((p.byte(BODY+3), p.byte(BODY+57), p.byte(BODY+40), p.byte(0x1F57)), (2, 60, 13, 13))

    def test_expiration_precedes_guard_and_masks_health_before_the_choice(self):
        for hp in (9, 10, 137, 138):
            for key in range(4):
                low = (key+1) & 3
                p = _idle(self.image, step=2, timer=1, hp=hp, seed=0x0100+low)
                self.assertNotIn(0x13DEF2, p.trace)
                self.assertEqual((p.trace.count(0x04BE35), p.word(0x09D6), p.x), (1, 0x0303+low, key))
                small = hp & 127 < 10
                self.assertEqual((0x13DF2F in p.trace, 0x13DF34 in p.trace), (small, not small))
                expected = ((2, 10, 12, 12) if small else (2, 10, 4, 10))[key]
                self.assertEqual((p.word(BODY+2), p.byte(BODY+59), p.byte(BODY+61)), (expected, 0, 0))
                self.assertEqual((p.byte(BODY+40), p.byte(0x1F57)), (25, 25))


if __name__ == "__main__":
    unittest.main()
