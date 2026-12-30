"""B52. Controlled X3 CPU submissions after lethal contact. No renderer required."""
import os
import unittest

import annotated_routines as asm
from test_x3_background_defeat import SCENES, prepare_body
from test_x3_banks3c_3f import PALETTE_PHASES
from test_x3_boss_defeat import CASES, advance, player_visit, prepare, strike
from test_x3_defeat_priority import BURST, SMOKE, submit
from test_x3_sigma_defeat import CAP, KAISER, contact, prepare_sigma


# Actor, first periodic burst and first moving smoke, relative to the lethal hit.
FIRST = ((0x52, 123, 124), (0x53, 94, 96), (0x54, 124, 124), (0x55, 124, 124),
         (0x56, 124, 124), (0x57, 124, 124), (0x58, 124, 124), (0x59, 133, 136),
         (0x5A, 94, 96), (0x4A, 94, 96), (0x5D, 95, 96), (0x50, 64, None),
         (0x42, 94, 96), (CAP, 96, 96), (KAISER, 155, 156))


def lethal(image, actor):
    if actor in (CAP, KAISER):
        p = prepare_sigma(image, actor)
        contact(p, int(actor == KAISER))
    elif actor in CASES:
        p = prepare(image, actor)
        strike(p, actor)
    elif actor in SCENES:
        p = prepare_body(image, actor)
        advance(p, 0)
    else:
        raise ValueError(f"Unreviewed actor {actor}")
    if 0x04CF5C not in p.trace:
        raise AssertionError("Expected a lethal scan")
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the private X3 USA image")
class DefeatSurvey(unittest.TestCase):
    def test_lower_player_plane_through_the_first_pair_and_full_kaiser_override(self):
        image = asm.load_game("X3")
        for actor, burst, smoke in FIRST:
            with self.subTest(actor=f"${actor:02X}"):
                self.check_body(lethal(image, actor), actor, burst, smoke)

    def check_body(self, p, actor, burst, smoke):
        phases = dict(PALETTE_PHASES)
        posted = None
        palette = []
        starts = {BURST: [], SMOKE: []}
        last = 673 if actor == KAISER else smoke or burst
        for t in range(1, last + 1):
            if posted and t - posted in phases:
                p.put(0x58, phases[t - posted])
            if p.byte(0x0A7B) & 128:
                player_visit(p)
            # A controlled priority separates forced and player-derived cases.
            # Only the bit under test is read from the actor-owned global.
            p.put(0x09E9, 0x20)
            p.put(0x1F38, 0)
            advance(p, t)
            if 0x3FE2BA in p.trace:
                self.assertIn(0x3FE2D3, p.trace)
                self.assertIn(0x01805B, p.trace)
                stores = [a & 65535 for a, _ in p.writes if 0x440 <= a & 65535 < 0x460]
                self.assertEqual(stores, list(range(0x440, 0x460)))
                palette.append(t)
            if 0x3FE21B in p.trace:
                posted = t
            forced = actor == KAISER and 2 <= t < 673
            self.assertEqual(bool(p.byte(0x1F5D) & 1), forced, t)
            p.d = 0
            p.run(0x00DA16, stop=(0x00DA23,), limit=13000)
            new_bursts = p.trace.count(0x01F320)
            new_smoke = p.trace.count(0x01F4E2)
            if new_bursts or new_smoke:
                self.assertEqual(p.trace.count(0x01F329 if forced else 0x01F32D), new_bursts)
                starts[BURST].extend([t] * new_bursts)
                starts[SMOKE].extend([t] * new_smoke)
                records = submit(p)
                for kind, queue, bucket, attr in records:
                    expected = (255, 0, 0x24) if kind == SMOKE else (0, 1, 0x34 if forced else 0x24)
                    self.assertEqual((queue, bucket, attr), expected, t)
                self.assertGreaterEqual(sum(row[0] == BURST for row in records), new_bursts)
                self.assertGreaterEqual(sum(row[0] == SMOKE for row in records), new_smoke)
        self.assertEqual((palette, posted), ([burst - 2], burst - 1))
        self.assertEqual(starts[BURST][0], burst)
        self.assertEqual(starts[SMOKE][:1], [smoke] if smoke else [])
        if actor == KAISER:
            self.assertEqual((len(starts[BURST]), len(starts[SMOKE])), (43, 62))


if __name__ == "__main__":
    unittest.main()
