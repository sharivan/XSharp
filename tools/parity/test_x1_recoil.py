"""X1 action $0E from the two phase words through the small-pool marker and exit."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_effect_tables import EffectProbe, FIRST, PLAYER, motion


class RecoilProbe(EffectProbe):
    def byte(self, addr):
        if self.trace and (0x86B9DB <= addr <= 0x86B9E0 or 0x86BAC2 <= addr < 0x86BACF):
            self.reads[self.trace[-1]].append(addr)
        return super().byte(addr)


def recoil_trace(image, armor=0, right=False, *, free=31, stage=0, contacts=None, limit=32):
    """Visit one enters action $0E/00. No terrain unless the caller sets contact flags.

    Positions are absolute subpixels. Positive velocity means right or down. Each
    record follows the player and ordinary small-effect passes, including their
    display-list requests. There is no input polling, physics of other actors, or
    external countdown of invincibility in between.
    """
    p = RecoilProbe(image, PLAYER, face=0x40 if right else 0, free=free)
    p.put(PLAYER + 2, 14)
    p.put(PLAYER + 0x16, 0x18 if armor & 1 else 0)
    p.put(PLAYER + 0x69, 0x40 if right else 0)
    p.put(0x1F99, armor)
    p.put(0x1F7A, stage)
    out = []
    for t in range(1, limit + 1):
        held, flags = (contacts or {}).get(t, (0, 0))
        p.put(PLAYER + 0x37, held)
        p.put(PLAYER + 0x5E, flags)
        p.d = PLAYER
        p.run(0x81829C, limit=2000)
        if 0x818651 not in p.trace or (p.m, p.ix, p.db, p.d) != (8, 8, 0x86, PLAYER):
            raise ValueError("Unexpected X1 recoil dispatch context")
        x, y, vx, up = motion(p, PLAYER)
        row = dict(visit=t, action=p.byte(PLAYER + 2), phase=p.byte(PLAYER + 3), x=x, y=y, vx=vx, vy=-up,
                   timer=p.byte(PLAYER + 0x6B), marker=p.byte(PLAYER + 15), cursor=p.word(PLAYER + 20),
                   group=p.byte(PLAYER + 22), priority=p.byte(PLAYER + 17), remaining=p.byte(PLAYER + 19),
                   requested=0x819C66 in p.trace, moved=0x828174 in p.trace)
        p.visit(t)
        row.update(activity=p.byte(FIRST), submitted=FIRST in p.queued(), pulseMarker=p.byte(FIRST + 15))
        out.append(row)
        if row["action"] != 14:
            break
    return out, p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class Recoil(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_body_bit_changes_initial_impulse_and_shortens_the_recoil_script(self):
        for armor in (0, 1, 2, 4, 5, 8, 15):
            body = bool(armor & 4)
            for right in (False, True):
                with self.subTest(armor=armor, right=right):
                    rows, p = recoil_trace(self.image, armor, right)
                    self.assertEqual(len(rows), 30 if body else 31)
                    self.assertEqual([r["visit"] for r in rows if r["requested"]], [5])
                    self.assertEqual([r["visit"] for r in rows if r["activity"]], list(range(5, 22)))
                    self.assertEqual([r["visit"] for r in rows if r["submitted"]], list(range(6, 22)))
                    self.assertEqual([r["visit"] for r in rows if r["pulseMarker"] & 128], [21])
                    self.assertEqual([r["visit"] for r in rows if r["moved"]], list(range(2, len(rows))))
                    self.assertEqual((rows[0]["group"], rows[0]["remaining"]), (0x18 if armor & 1 else 0, 4))
                    self.assertEqual((rows[4]["marker"], rows[-2]["marker"]), (1, 128))
                    self.assertEqual((rows[-1]["action"], rows[-1]["phase"], rows[-1]["timer"]), (8, 2, 60))
                    self.assertEqual(p.reads[0x819937], [0x86B9DB, 0x86B9DC])
                    self.assertEqual(p.reads[0x819944], [0x86B9DD, 0x86B9DE])
                    self.assertEqual(p.reads[0x81994B], [0x86B9DF])
                    vx, vy = -138 if right else 138, -256 if body else -512
                    x, y = 32768, 25600
                    for r in rows:
                        vy = min(vy, 1408)
                        if r["moved"]:
                            vy += 64
                            x += vx
                            y += vy
                        self.assertEqual((r["x"], r["y"], r["vx"], r["vy"]), (x, y, vx, vy))

    def test_no_retry_when_all_slots_are_blocked_on_the_marker_visit(self):
        rows, p = recoil_trace(self.image, free=0)
        self.assertEqual([r["visit"] for r in rows if r["requested"]], [5])
        self.assertFalse(any(r["activity"] or r["submitted"] for r in rows))
        self.assertFalse(p.reads[0x81F108])
        for stage in range(13):
            rows, p = recoil_trace(self.image, stage=stage, limit=2)
            self.assertEqual(p.reads[0x8186FE], [0x86BAC2 + stage])
            self.assertEqual(rows[1]["priority"], 0x32 if stage == 1 else 0x22)

    def test_simultaneous_wall_input_cancels_the_new_marker_before_emission(self):
        for held in (1, 2):
            for contact in (1, 2):
                rows, p = recoil_trace(self.image, contacts={5: (held, contact)}, limit=5)
                last = rows[-1]
                self.assertTrue(last["moved"])
                if held == contact:
                    self.assertEqual((last["action"], last["phase"], last["timer"]), (18, 0, 60))
                    self.assertFalse(last["marker"] or last["requested"] or last["activity"])
                else:
                    self.assertEqual((last["action"], last["phase"], last["timer"]), (14, 2, 0))
                    self.assertEqual((last["marker"], last["requested"], last["activity"]), (1, True, 129))

    def test_terminal_marker_routes_before_the_next_floor_response(self):
        for armor, t in [(0, 31), (4, 30)]:
            air, _ = recoil_trace(self.image, armor)
            landed, _ = recoil_trace(self.image, armor, contacts={t: (0, 4)})
            self.assertEqual(air[:-1], landed[:-1])
            self.assertEqual((landed[-1]["action"], landed[-1]["phase"], landed[-1]["timer"]), (0, 0, 60))
            for key in ("x", "y", "vx", "vy"):
                self.assertEqual(landed[-1][key], air[-1][key])
            # An earlier synthetic contact zeroes the speed before adding gravity.
            hit, _ = recoil_trace(self.image, armor, contacts={2: (0, 4)}, limit=2)
            self.assertEqual((hit[-1]["y"], hit[-1]["vy"]), (25664, 64))


if __name__ == "__main__":
    unittest.main()
