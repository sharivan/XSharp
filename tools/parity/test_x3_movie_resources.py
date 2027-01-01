"""P04. Live requests, idle queues and old scene traces."""
import os
import unittest

import annotated_routines as asm
import movie_scene_globals as scene
from native_x3_catfish_scenes import CLIMB, HEART, NEONS, load_scene, word
from native_x3_catfish_scheduler import TaskProbe


class X3MovieResources(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.ram[0x9D9] = 2
        self.ram[0xD2] = 4
        self.ram[0x1FAE] = 5
        self.ram[0x1F18:0x1F1C] = bytes([5, 0, 1, 3])
        self.player = dict(state=dict(alive=True))
        self.values = dict(logicCounter=0, taskCounter=0, inventory=None,
                           brightness=15, healthCapacity=0, chargeMapped=False, x3ResourceRequest=[5, 0, 1])
        self.other = dict(timing={}, level=dict(game='X3', stage=5), globals=self.values)

    def read(self):
        scene.validate(self.other, self.player, 0)
        return scene.measurements('x3', self.ram, dict(other=self.other, player=self.player))

    def test_the_request_survives_a_busy_loader(self):
        wanted = [5, 0, 1], [5, 0, 1]
        self.ram[0x41] = self.ram[0x51] = self.ram[0x91] = 1
        self.assertEqual(wanted, self.read()['x3IdleResourceKey'])
        for a in (0x40, 0x50, 0x90, 0xF4, 0xF5):
            self.ram[a] = 1
            observed = self.read()
            self.assertEqual(wanted, observed['x3ResourceRequest'])
            self.assertNotIn('x3IdleResourceKey', observed)
            self.ram[a] = 0
        self.values['x3ResourceRequest'] = [3, 0, 1]
        self.assertEqual(([5, 0, 1], [3, 0, 1]), self.read()['x3IdleResourceKey'])

    def test_stale_startup_and_foreign_stages_do_not_supply_requests(self):
        for address, value in ((0x9D9, 0), (0xD2, 2), (0xD3, 1), (0x1FAE, 4)):
            old, self.ram[address] = self.ram[address], value
            observed = self.read()
            self.assertNotIn('x3ResourceRequest', observed)
            self.assertNotIn('x3IdleResourceKey', observed)
            self.ram[address] = old
        self.player['state']['alive'] = False
        self.assertNotIn('x3ResourceRequest', self.read())

    def test_missing_and_invalid_request_exports(self):
        del self.values['x3ResourceRequest']
        self.assertIsNone(self.read()['x3ResourceRequest'][1])
        self.assertIsNone(self.read()['x3IdleResourceKey'][1])
        for bad in (False, [1], [1, 2, 3, 4], [False, 0, 1], [0, -1, 0], [0, 0, 256]):
            self.values['x3ResourceRequest'] = bad
            with self.assertRaises(ValueError):
                self.read()
        self.values['x3ResourceRequest'] = [5, 0, 1]
        for game in ('X1', 'X2'):
            self.other['level']['game'] = game
            self.values['taskCounter'] = None
            with self.assertRaises(ValueError):
                scene.validate(self.other, self.player, 0)


ROOT = os.environ.get('XSHARP_TEST_X3_CAPTURES')


@unittest.skipUnless(ROOT and os.environ.get('XSHARP_TEST_ROM_X3'), 'Requires US X3 and private captures')
class X3ResourcePosts(unittest.TestCase):
    def test_crossing_posts_only_after_writing_the_directional_selector(self):
        image = asm.load_game('X3')
        for name, n, entry, selector in ((HEART, 305, 0x39C023, 2), (NEONS, 433, 0x39C023, 2),
                                          (NEONS, 620, 0x39C02A, 3), (CLIMB, 528, 0x39C023, 4)):
            capture = load_scene(ROOT, name)
            for changed in (False, True):
                with self.subTest(name=name, n=n, changed=changed):
                    before = capture.sample(n - 1)
                    p = TaskProbe(image, before)
                    pc = p.admit(capture.pad(n), word(capture.sample(n), 0x02FD))
                    p.run(pc, stop=(entry,), limit=90000)
                    self.assertIn(p.byte(p.d + 10), (0x15, 0x18))
                    self.assertEqual(before[0x1F18], p.byte(0x1F18))
                    if changed:
                        p.put(p.d + 11, 0xAB)
                    expected = (10 if entry == 0x39C023 else 11) if changed else selector
                    p.run(entry, stop=(0x39C033,))
                    self.assertIn(0x39C030, p.trace)
                    self.assertEqual((expected, 0), (p.byte(0x1F18), p.byte(0x40)))
                    self.assertEqual(word(before, 0x1F19), p.word(0x1F19))
                    p.run(0x39C033, stop=(0x39C037,))
                    self.assertIn(0xB1DC, p.trace)
                    self.assertEqual((1, 0xB1FC, 0), (p.byte(0x40), p.word(0x42), p.byte(0x90)))
