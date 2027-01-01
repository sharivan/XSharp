"""P04. Teleport phases and movement restored after independent X3 pickups."""
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import BEGIN, FROST, HEART, SCENES, load_scene, word
from native_x3_catfish_scheduler import TaskProbe


ROOT = os.environ.get('XSHARP_TEST_X3_CAPTURES')
MOVIES = os.environ.get('XSHARP_TEST_MOVIES')
TRACES = {BEGIN: os.environ.get('XSHARP_TEST_X3_CATFISH_BEGIN_TRACE'),
          HEART: os.environ.get('XSHARP_TEST_X3_CATFISH_HEART_TRACE'),
          FROST: os.environ.get('XSHARP_TEST_X3_FROST_TRACE')}


@unittest.skipUnless(ROOT and os.environ.get('XSHARP_TEST_ROM_X3'), 'Requires US X3 and private captures')
class MotionCPU(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game('X3')

    def visit(self, scene, n, *, contact=None, saved=None):
        p = TaskProbe(self.image, scene.sample(n - 1))
        pc = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
        if contact is not None:
            p.run(pc, stop=(0x049216,), limit=70000)
            self.assertEqual(0x049216, p.pc)
            pc = p.pc
            p.put(0xA36, contact)
        if saved is not None:
            p.put(0xA42, saved)
        p.step(pc, vectors(scene.name).get(n + 1))
        if contact is None and saved is None:
            scene.check(p, n)
        return p

    def test_teleport_phase_switches_on_floor_contact(self):
        scene = load_scene(ROOT, BEGIN)
        for n, phase, site in ((240, 0, 0x048101), (241, 2, 0x0491EF), (261, 2, 0x049216),
                               (262, 4, 0x049224), (270, 0, 0x04A6F0)):
            p = self.visit(scene, n)
            self.assertIn(site, p.trace)
            self.assertEqual((0 if n == 270 else 0x22, phase), (p.byte(0x9DA), p.byte(0x9DB)))
        for n, contact, phase in ((261, 4, 4), (262, 0, 2)):
            p = self.visit(scene, n, contact=contact)
            self.assertEqual((0x22, phase), (p.byte(0x9DA), p.byte(0x9DB)))
            self.assertEqual(phase == 4, 0x049224 in p.trace)

    def test_the_saved_byte_is_posted_before_movement_resumes(self):
        for name, start, release, original in ((HEART, 114, 203, 8), (FROST, 349, 358, 20)):
            scene = load_scene(ROOT, name)
            for n, site, request in ((start, 0x04D10F, 0x98), (start + 1, 0x04B900, 0),
                                     (release, 0x04D138, original | 0x80), (release + 1, 0x04B900, 0)):
                p = self.visit(scene, n)
                self.assertIn(site, p.trace)
                self.assertEqual((original, request), (p.byte(0xA42), p.byte(0xA7B)))
            for saved in (4, 0x86, 8, 20):
                p = self.visit(scene, release, saved=saved)
                self.assertIn(0x04D138, p.trace)
                self.assertEqual((0x18, 0, saved, saved | 0x80),
                                 tuple(p.byte(a) for a in (0x9DA, 0x9DB, 0xA42, 0xA7B)))


@unittest.skipUnless(ROOT and MOVIES, 'Requires private X3 captures and movies')
class ObservedMovement(unittest.TestCase):
    def check_scene(self, name, active, raw, saved, *, observer=None):
        report = compare(Path(MOVIES) / (name + '.bk2'), Path(TRACES[name]), None, [Path(ROOT)],
                         observer=observer)
        total = report['comparedStates']
        self.assertEqual(SCENES[name], (total, report['sceneSha256'], report['movieSha256']))
        self.assertFalse(report['wholeSceneParity'])
        for key, equal in (('controllerFamily', active), ('rawStateFamily', raw),
                           ('x3SavedControllerFamily', saved)):
            counts = report['metrics'][key]
            self.assertEqual((equal, 0, total - equal),
                             tuple(counts[k] for k in ('equal', 'different', 'unavailable')), key)

    @unittest.skipUnless(TRACES[BEGIN], 'Requires a Catfish opening trace')
    def test_opening(self):
        self.check_scene(BEGIN, 1115, 1115, 0)

    @unittest.skipUnless(TRACES[HEART], 'Requires a Catfish Heart Tank trace')
    def test_heart(self):
        self.check_scene(HEART, 482, 363, 89)

    @unittest.skipUnless(TRACES[FROST], 'Requires a Frost Shield trace')
    def test_health(self):
        scene = load_scene(ROOT, FROST)
        checked = 0
        # The damaging contact, the impulse and the protected exit are
        # different dispatches. The second contact leaves the arm active.
        boundaries = {
            3182: ('GOING_UP', False, None), 3183: ('TAKING_DAMAGE', False, 0),
            3212: ('TAKING_DAMAGE', False, 26), 3213: ('STAND', False, None),
            3214: ('STAND', False, None), 3215: ('PRE_WALK', False, None),
            3560: ('FALL', True, None), 3561: ('TAKING_DAMAGE', True, 0),
            3590: ('TAKING_DAMAGE', True, 26), 3591: ('FALL', True, None),
            3608: ('PRE_WALK', False, None), 3609: ('PRE_DASH', False, None),
        }

        def player(frame, row):
            nonlocal checked
            self.assertEqual(checked, frame)
            ram = scene.sample(frame)
            x = row['player']
            # Expand native 16.8 positions and signed 8.8 speeds to the
            # engine's 16.16 units. Do not discard managed subpixels.
            position = [int.from_bytes(ram[a:a+3], 'little') << 8 for a in (0x09DC, 0x09DF)]
            vx, vy = (int.from_bytes(ram[a:a+2], 'little', signed=True) for a in (0x09F2, 0x09F4))
            self.assertEqual(position, x['position'], frame)
            self.assertEqual([vx << 8, -vy << 8], x['velocity'], frame)
            self.assertEqual(ram[0x09FF] << 16, x['health'], frame)
            self.assertEqual(ram[0x0A43], x['timers']['invincibility'], frame)
            if frame in boundaries:
                state = x['state']['player']
                recoil = state['x3Recoil']
                index = None if recoil is None else recoil['index']
                self.assertEqual(boundaries[frame], (state['controllerName'], state['shooting'], index), frame)
                if recoil is not None:
                    self.assertEqual((ram[0x09EF] & 127, ram[0x09EB]), (recoil['image'], recoil['ticks']), frame)
            checked += 1

        self.check_scene(FROST, 5516, 5422, 37, observer=player)
        self.assertEqual(len(scene), checked)
