"""P04. Follow the US X3 drill socket and terrain query from each player image."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_replay import vectors
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from test_x3_catfish_managed_fang_release import ROOT, TORNADO, WEAPON, WINDOWS, load_scene


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3")
class DrillWall(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_material_branch_preserves_the_high_bit_and_mirrors_the_offset(self):
        for side in (0, 64):
            for material in (0, 0x32, 0x33, 0x3B, 0xB2, 0xB3, 0xFF):
                with self.subTest(side=side, material=material):
                    p = Probe(self.image, d=WEAPON, db=6)
                    p.put(WEAPON+17, side)
                    p.put(WEAPON+23, 0x8E)
                    p.put(WEAPON+59, 3)
                    # Only the material return is varied. An empty record
                    # at $0D18 cannot satisfy the secondary probe.
                    p.run(0x01BFC4, hooks={0x04BE4F: lambda cpu: setattr(cpu, "a", material)}, limit=3500)
                    contact = 0x33 <= material <= 0xB2
                    self.assertEqual((p.byte(WEAPON+41), p.byte(WEAPON+42)), (248 if side else 8, 240))
                    self.assertEqual((p.byte(WEAPON+23), p.byte(WEAPON+59)), (0x8E + contact, 3 + contact))
                    self.assertEqual(0x01BFFE in p.trace, not contact)

    @unittest.skipUnless(ROOT, "Requires private Tornado Fang inputs")
    def test_live_held_images_project_every_socket_and_contact(self):
        scene = load_scene(ROOT, TORNADO)
        visits = probes = debris = before_pushout = lookups = 0
        for start, end in WINDOWS:
            for n, p in replay_tasks(self.image, scene, start, end, vectors(TORNADO), prepare=DrillProbe):
                held = p.byte(WEAPON+1) == 2
                visits += held
                self.assertEqual(sum(pc == 0x01BEF5 for pc, *_ in p.events), int(held), n)
                for pc, page, x, y, pose, value, timer in p.events:
                    self.assertEqual(page, WEAPON, n)
                    if pc == 0x01BF62:
                        lookups += 1
                        # $01:BF62 runs before wall pushout. The ending
                        # position would project the wrong weapon socket.
                        before_pushout += (x, y) != (p.word(0x09DD), p.word(0x09E0))
                        self.assertEqual(pose, p.byte(0x09EF) & 127, n)
                        if n in (853, 854):
                            self.assertEqual((x, p.word(0x09DD)), (1626 if n == 853 else 1629, 1625))
                    elif pc == 0x01BEF5:
                        self.assertEqual((value, p.byte(0x0A28)), (16, 16), n)
                        if n in (784, 1820):
                            self.assertEqual(timer, 15, n)
                    elif pc == 0x01BFDC:
                        probes += 1
                        self.assertEqual(value, 0x3B, n)
                    else:
                        debris += 1
                p.events.clear()
        self.assertEqual((visits, lookups, before_pushout, probes, debris), (482, 484, 243, 206, 12))


class DrillTrace(list):
    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu

    def append(self, pc):
        p = self.cpu
        if pc in (0x01BF62, 0x01BFDC, 0x01BFF4, 0x01BEF5):
            p.events.append((pc, p.d, p.word(0x09DD), p.word(0x09E0),
                             p.byte(0x09EF) & 127, p.a & 255, p.byte(0x0A28)))
        super().append(pc)


class DrillProbe(TaskProbe):
    def __init__(self, *args):
        super().__init__(*args)
        self.events = []
        self.trace = DrillTrace(self)
