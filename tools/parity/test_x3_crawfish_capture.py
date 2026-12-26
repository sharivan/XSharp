"""X3 USA, Crush Crawfish's first dash against an uncharged Triad.

One supplied stage-6 combat entry, player on original terrain and a single
mapped firing edge. No substituted combat calls or injected contacts. The
ordinary $00:D957 scheduler runs the player, shots and boss in one pass.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from test_x3_bank01_pickups import foreground
from test_x3_doppler_defeat import BODY, actor_pass
from test_x3_player_actions import D, available, player


def combat(image, x, *, base=None, hp=32):
    if base is None:
        base = foreground(image, 6, 6)
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[6][2]
    event, = [e for e in events if e.kind == 3 and e.selector == 0x54 and e.parameter == 0]
    if (event.index, event.x, event.y) != (127, 6176, 1664):
        raise ValueError("Unexpected stage 6 Crawfish placement")
    p = player(image, x=x, y=1711, stage=6, base=base)
    for a in (0x1E5D, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 6144, 2)
    for a in (0x1E60, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1536, 2)
    for a, v in ((0x1F18, 6), (D + 43, 4), (D + 0x67, 1), (D + 0x33, 6)):
        p.put(a, v)
    p.put(0x1FBF, 0x5C00, 2)
    p.d = D
    p.run(0x04823F)
    # Supply the room-ready predicate for $03:D0D4. Run the ordinary
    # placement-relative positioning, then skip the fall up to the final
    # HP refill visit. Let $03:D1C1 initialize combat before assigning HP.
    for a, v in ((BODY, 1), (BODY + 10, event.selector), (BODY + 5, event.x), (BODY + 8, event.y)):
        p.put(a, v, 2)
    p.put(BODY + 2, 2)
    actor_pass(p, 1)
    if (p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 32)) != (6336, 1504, 0xEC65):
        raise ValueError("Unexpected entry position or collision descriptor")
    for a, v in ((BODY + 3, 8), (BODY + 57, 1), (BODY + 39, 0xA0), (BODY + 14, 1), (0x1F5F, 0)):
        p.put(a, v)
    p.put(BODY + 8, 1703, 2)
    actor_pass(p, 2)
    if (p.byte(BODY + 1), p.word(BODY + 2), p.byte(BODY + 57), p.byte(BODY + 40),
            p.byte(0x0A7B), p.byte(0x0A08), p.byte(0x0A07)) != (2, 0, 30, 0x17, 0, 0, 0):
        raise ValueError("Expected initial combat, no capture and no player lock")
    p.put(BODY + 39, hp)
    return p


def crawfish(image, x=6290, fire=3, *, final=13, base=None, hp=32, immunity=0):
    """Post-visit evidence. D+2 and D+$A3 are current and pending actions.

    Fire is the zero-based visit receiving both held and fresh Shot in
    player input bytes +$37/+$3B. A negative value supplies neutral input.
    Each visit releases previous transfer-list cursors. No NMI, other
    placements, room script or PPU. The owner row reports +$27 separately
    as a seven-bit count and the raw hit bit. Posts record nonzero writes
    to $0A7B in program order, without treating a post as an active state.
    A positive immunity count also seeds the prior +$30 inhibition bit.
    """
    p = combat(image, x, base=base, hp=hp)
    if immunity:
        p.put(0x0A43, immunity)
        p.put(0x0A08, 1)
    first = 0x10D8
    for tick in range(final + 1):
        available(p)
        p.put(0x09CB, tick)
        for a in (D + 55, D + 59):
            p.put(a, 64 if tick == fire else 0)
        p.run(0x00D957, limit=21000)
        if (p.word(0x1E5D), p.word(0x1E60), p.s) != (6144, 1536, 0x1FF):
            raise ValueError("Unexpected camera motion or stack drift")
        trace = tuple(p.trace)
        posts = [v for a, v in p.writes if a & 0xFFFF == 0x0A7B and v]
        if len(posts) > 2:
            raise ValueError("Unexpected third player request")
        hit = p.byte(BODY + 39)
        yield dict(tick=tick, x=p.word(D + 5), y=p.word(D + 8), hp=p.byte(D + 39) & 127,
                   action=p.byte(D + 2), phase=p.byte(D + 3), pending=p.byte(0x0A7B),
                   firstPost=posts[0] if posts else 0, override=posts[1] if len(posts) == 2 else 0,
                   lock=p.byte(D + 48), immunity=p.byte(0x0A43), bossX=p.word(BODY + 5), bossY=p.word(BODY + 8),
                   mode=p.byte(BODY + 1), state=p.byte(BODY + 2), step=p.byte(BODY + 3),
                   timer=p.byte(BODY + 57), health=hit & 127, cooldown=p.byte(BODY + 55),
                   grab=int(0x03D31A in trace), release=int(0x03D29D in trace),
                   hold=int(0x03D352 in trace), captured=int(p.byte(D + 2) == 0x16),
                   hitFlag=hit >> 7, column=p.byte(0x1F2F) if 0x04CEDC in trace else -1,
                   nodeX=p.word(first + 5), nodeY=p.word(first + 8), nodeStatus=p.byte(first + 48),
                   trace=trace)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class CrawfishCapture(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.base = foreground(cls.image, 6, 6)

    def rows(self, **options):
        return list(crawfish(self.image, base=self.base, **options))

    def test_post_before_damage_and_handoff_before_following_actor(self):
        rows = self.rows()
        self.assertEqual([r["bossX"] for r in rows], [6336] * 10 + [6333] + [6330] * 3)
        self.assertFalse(any(r["pending"] or r["hitFlag"] for r in rows[:11]))
        hit = rows[11]
        order = [0x048000, 0x04823F, 0x019A0B, 0x03D1E2, 0x03D30D, 0x03D31A,
                 0x04D034, 0x04D044, 0x03D1EF, 0x04CB74, 0x04CEDC, 0x03D211,
                 0x03D215, 0x03D277, 0x03D28C, 0x03D296, 0x03D29B, 0x03D2A1]
        self.assertEqual([a for a in hit["trace"] if a in order],
                         order[:3] + [0x019A0B] * 2 + order[3:])
        for a in (0x03D20B, 0x03D29D, 0x04D0C0):
            self.assertNotIn(a, hit["trace"])
        self.assertEqual((hit["action"], hit["phase"], hit["pending"], hit["lock"]), (0, 2, 0x96, 8))
        self.assertEqual((hit["nodeX"], hit["nodeY"], hit["column"], hit["health"]), (6290, 1671, 9, 29))
        self.assertEqual((hit["state"], hit["step"], hit["timer"], hit["cooldown"]), (10, 4, 60, 60))
        for r in rows[12:]:
            self.assertLess(r["trace"].index(0x049353), r["trace"].index(0x03D1E2))
            self.assertEqual((r["action"], r["phase"], r["pending"], r["hold"], r["hp"]),
                             (0x16, 1, 0, 0, 16))
            self.assertEqual((r["x"], r["y"], r["health"]), (6290, 1711, 29))

    def test_late_weakness_follows_a_contact_override(self):
        rows = self.rows(fire=4)
        r = rows[11]
        self.assertEqual((r["hp"], r["firstPost"], r["override"], r["pending"], r["lock"]),
                         (15, 0x96, 0x8E, 0x8E, 9))
        trace = r["trace"]
        self.assertLess(trace.index(0x04D044), trace.index(0x03D20B))
        self.assertLess(trace.index(0x03D20B), trace.index(0x04CD74))
        r = rows[12]
        self.assertEqual((r["action"], r["phase"], r["hold"], r["release"], r["column"], r["health"]),
                         (0x0E, 2, 1, 0, 9, 29))
        self.assertEqual((r["x"], r["y"], r["hp"]), (6284, 1695, 15))
        self.assertIn(0x03D296, r["trace"])
        self.assertNotIn(0x03D29D, r["trace"])

    def test_established_capture_releases_on_next_weakness(self):
        rows = self.rows(fire=4, immunity=13)
        self.assertEqual((rows[11]["immunity"], rows[11]["pending"], rows[11]["hp"]), (1, 0x96, 16))
        self.assertNotIn(0x03D20B, rows[11]["trace"])
        r = rows[12]
        self.assertEqual((r["action"], r["hold"], r["release"], r["pending"], r["lock"]),
                         (0x16, 1, 1, 0x88, 0))
        self.assertIn(0x04D0CF, r["trace"])
        self.assertEqual((rows[13]["action"], rows[13]["phase"]), (8, 2))

    def test_expiry_visit_preserves_the_earlier_inhibition_sample(self):
        preceding = self.rows(fire=4, immunity=11, final=11)[11]
        expired = self.rows(fire=4, immunity=12, final=11)[11]
        for r in (preceding, expired):
            self.assertEqual(r["immunity"], 0)
            self.assertIn(0x03D20B, r["trace"])
            self.assertIn(0x04CB46, r["trace"])
        self.assertEqual((preceding["pending"], preceding["hp"]), (0x8E, 15))
        self.assertIn(0x04CD74, preceding["trace"])
        self.assertEqual((expired["pending"], expired["hp"]), (0x96, 16))
        trace = expired["trace"]
        order = (0x04801B, 0x0481FC, 0x04D044, 0x03D20B, 0x04CB46, 0x04CB59)
        self.assertEqual([a for a in trace if a in order], list(order))
        self.assertNotIn(0x04CD74, trace)

    def test_depletion_skips_the_release_gate(self):
        rows = self.rows(hp=3)
        r = rows[11]
        self.assertIn(0x03D244, r["trace"])
        self.assertNotIn(0x03D296, r["trace"])
        self.assertEqual((r["mode"], r["health"], r["pending"]), (4, 0, 0x96))
        self.assertEqual((rows[12]["action"], rows[12]["pending"], rows[12]["lock"]), (0x16, 0x9E, 0))
        self.assertEqual((rows[13]["action"], rows[13]["phase"]), (0x1E, 2))


if __name__ == "__main__":
    unittest.main()
