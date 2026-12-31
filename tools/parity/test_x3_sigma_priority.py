"""B52. Stage-13 priority from the player table to both Sigma effect pairs."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from test_x3_banks3c_3f import PALETTE_PHASES
from test_x3_boss_defeat import advance, player_visit
from test_x3_defeat_priority import BURST, SMOKE, submit
from test_x3_sigma_defeat import CAP, KAISER, contact, prepare_sigma


def rebuild(p):
    """Use the stage reader and the normal exit merge without relocating the late-fight player."""
    p.d = 0x09D8
    p._status(0x30)
    p.put(0x0A7A, 0x30)
    p.run(0x04815F, stop=(0x048170,))
    first = p.byte(0x09E9)
    p.run(0x0480B2, stop=(0x0480BC,))
    return first, p.byte(0x0A7A), p.byte(0x09E9)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class SigmaLayer(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_table_and_appearance_merge_without_a_forced_plane(self):
        for stage in range(15):
            for facing in (0, 64):
                p = Probe(self.image, db=6)
                p.put(0x1FAE, stage)
                p.put(0x0A41, facing)
                observed = []
                data = p._data

                def watch(name, mode, arg, pc):
                    if pc == 0x04816B:
                        observed.append((name, p._effective(mode, arg), p.x, p.m, p.ix, p.db, p.d))
                    return data(name, mode, arg, pc)

                p._data = watch
                self.assertEqual(rebuild(p), (2, 32, 34 | facing))
                self.assertEqual(observed, [("LDA", 0x06B3A2 + stage, stage, 8, 8, 6, 0x09D8)])
                self.assertEqual((p.d, p.m, p.ix, p.db), (0x09D8, 8, 8, 6))

    def test_live_player_priority_survives_both_holds_after_contact(self):
        for actor, first, last in ((CAP, 96, 96), (KAISER, 155, 156)):
            p = prepare_sigma(self.image, actor)
            self.assertEqual(rebuild(p), (2, 32, 34))
            contact(p, int(actor == KAISER))
            self.assertIn(0x04CF5C, p.trace)
            phases = dict(PALETTE_PHASES)
            posted = None
            requests = []
            new = []
            for t in range(1, last + 1):
                if posted and t - posted in phases:
                    p.put(0x58, phases[t - posted])
                if p.byte(0x0A7B) & 128:
                    requests.append(t)
                p.put(0x09CC, t)
                for addr in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
                    p.put(addr, 0)
                player_visit(p)
                self.assertEqual((p.byte(0x09E9), p.byte(0x0A7A)), (34, 32), t)
                self.assertEqual((p.word(0x09DD), p.word(0x09E0)), (1856, 2743), t)
                p.put(0x1F38, 0)
                advance(p, t)
                if 0x3FE21B in p.trace:
                    self.assertIsNone(posted)
                    posted = t
                self.assertEqual(bool(p.byte(0x1F5D) & 1), actor == KAISER and t >= 2, t)
                p.d = 0
                p.run(0x00DA16, stop=(0x00DA23,), limit=13000)
                burst, smoke = p.trace.count(0x01F320), p.trace.count(0x01F4E2)
                self.assertEqual((burst, smoke), (int(t == first), int(t == last)), t)
                if burst or smoke:
                    new.append(t)
                    self.assertEqual(0x01F329 in p.trace, bool(burst and actor == KAISER))
                    self.assertEqual(0x01F32D in p.trace, bool(burst and actor == CAP))
                    expected = [(SMOKE, 255, 0, 0x24)] if smoke else []
                    expected.append((BURST, 0, 1, 0x34 if actor == KAISER else 0x24))
                    self.assertEqual(submit(p), expected)
            self.assertEqual(requests, [1, first - 61, first - 1])
            self.assertEqual(posted, first - 1)
            self.assertEqual(new, sorted({first, last}))
