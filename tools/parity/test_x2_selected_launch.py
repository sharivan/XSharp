"""X2 USA player-side commands. Observe the request gate without playing audio."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank08_charge_switch import arm, PLAYER


SHOT = 0x10D8
SITES = ((0x08B6E7, 0x08B720), (0x08B79A, 0x08B7D3))


def admit(image, entry, selection, charged, *, energy=7168, full=False, suppress=False):
    p = arm(image, 0)
    p.put(PLAYER + 0x33, selection)
    p.put(PLAYER + 0x59, 4 if charged else 0)
    p.put(PLAYER + 0x67, 1)
    p.put(PLAYER + 0x3D, int(suppress))
    p.put(0x1FB8 + selection, 0xC000 | energy, 2)
    if full:
        for slot in range(SHOT, SHOT + 9 * 64, 64):
            p.put(slot, 2)
    calls = []

    def request(cpu):
        calls.append((cpu.a & 255, cpu.byte(0x1F1E), cpu.byte(SHOT), cpu.byte(PLAYER + 0x35)))

    p.run(entry, hooks={0x8549: request}, limit=5000)
    return p, calls, energy - (p.word(0x1FB8 + selection) & 0x3FFF)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the USA image")
class SelectedLaunch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_selection_command_follows_energy_but_precedes_actor_activation(self):
        for selection, actor, cues, costs in (
                (6, 9, (None, None), (256, 768)),
                (10, 11, (0x3B, 0x3C), (128, 512)),
                (12, 12, (None, 0x47), (128, 128)),
                (14, 13, (0x51, 0x54), (256, 768))):
            for entry, site in SITES:
                for charged, cue in enumerate(cues):
                    for suppress in (False, True):
                        with self.subTest(selection=selection, entry=entry, charged=charged, suppress=suppress):
                            p, calls, debit = admit(self.image, entry, selection, charged, suppress=suppress)
                            result = actor + charged * 9
                            self.assertIn(site, p.trace)
                            self.assertIn(0x08C4E9, p.trace)
                            self.assertEqual(calls, [] if cue is None else [(cue, result + 1, 0, 0)])
                            self.assertEqual((debit, p.byte(SHOT + 10)), (costs[charged], result))
                            self.assertEqual((p.byte(SHOT), p.byte(PLAYER + 0x35)), (1 - suppress,) * 2)

    def test_no_command_or_cost_if_the_chain_cannot_be_allocated_or_paid_for(self):
        for entry, site in SITES:
            for options in (dict(energy=255), dict(full=True)):
                for charged in (False, True):
                    p, calls, debit = admit(self.image, entry, 12, charged, **options)
                    self.assertNotIn(site, p.trace)
                    self.assertEqual((calls, debit, p.byte(PLAYER + 0x35)), ([], 0, 0))
