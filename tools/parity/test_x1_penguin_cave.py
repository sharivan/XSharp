import csv
import gzip
import hashlib
import json
from pathlib import Path
import unittest

from audit_x1_penguin_cave import verify_ledge, verify_timing_mode
from audit_x1_lifetimes import native_actors

ROOT = Path(__file__).resolve().parents[2]/'docs/parity/penguin-stage-cave'


class CaveReferenceTests(unittest.TestCase):
    def test_autonomous_graphics_cannot_be_replaced_by_assisted_holds(self):
        def report(timing, assisted, holds):
            return dict(transferTiming=timing, nativeCadenceAssistance=assisted, heldUpdates=holds,
                        timingAssistance=dict(enabled=assisted, heldUpdates=holds))

        scheduled = report(True, False, 0)
        assisted = report(False, True, 2)
        verify_timing_mode(scheduled, True)
        verify_timing_mode(assisted, False)
        for data in (assisted, report(False, False, 0), report(True, True, 2),
                     report(True, False, 2), dict(scheduled, timingAssistance=assisted['timingAssistance'])):
            with self.assertRaises(ValueError):
                verify_timing_mode(data, True)
        with self.assertRaises(ValueError):
            verify_timing_mode(scheduled, False)

    def test_capsule_is_allocated_before_the_floor_enters_view(self):
        scene = gzip.decompress((ROOT/'native/scene.bin.gz').read_bytes())
        for i, top, expected in [(1726, 658, []), (1727, 655, [False]), (1728, 652, [True])]:
            frame = scene[i*8192:(i+1)*8192]
            self.assertEqual(int.from_bytes(frame[0x1E50:0x1E52], 'little'), top)
            capsule = [(live, x, y) for _, kind, live, x, y in native_actors(frame)
                       if kind == 'ArmorCapsule']
            self.assertEqual(capsule, [(live, 2528, 624) for live in expected])

    def test_spiky_shell_and_exposed_wheel_are_hit_by_one_shot(self):
        scene = gzip.decompress((ROOT/'native/scene.bin.gz').read_bytes())
        def slot(i, address):
            start = i * 8192 + address
            return scene[start:start+64]

        self.assertEqual([slot(i, 0xEE8)[0] for i in (695, 696, 713, 714)], [0, 1, 1, 0])
        self.assertEqual([slot(i, 0xEE8)[0x27] for i in (711, 712, 713)], [2, 1, 0x80])
        for i in range(695, 735):
            shot = slot(i, 0x1228)
            self.assertEqual((shot[0], shot[10]), (1, 1))
            self.assertEqual(int.from_bytes(shot[7:10], 'little'), 1407 * 256)
            if i >= 705:
                self.assertEqual(int.from_bytes(shot[4:7], 'little'),
                                 (2347 + 6 * (i - 705)) * 256 + 192)
        self.assertFalse(slot(735, 0x1228)[0])

    def test_video_advances_twice_without_actor_updates(self):
        scene = gzip.decompress((ROOT/'native/scene.bin.gz').read_bytes())
        frames = [scene[i:i+8192] for i in range(0, len(scene), 8192)]
        held = [i for i in range(1, len(frames)) if frames[i][0xB9C] == frames[i-1][0xB9C]]
        self.assertEqual(held, [469, 472])
        for i in held:
            before, after = frames[i-1], frames[i]
            self.assertEqual(after[0xB9E], (before[0xB9E] + 1) & 255)
            self.assertEqual(after[0xE68:0x1D08], before[0xE68:0x1D08])

    def test_capture_continues_the_opening_and_classifies_live_slots(self):
        scene = gzip.decompress((ROOT/'native/scene.bin.gz').read_bytes())
        meta = json.loads((ROOT/'native/metadata.json').read_text())
        self.assertEqual(meta['scene_sha256'], hashlib.sha256(scene).hexdigest().upper())
        self.assertEqual(len(scene), 2839 * 8192)
        opening = gzip.decompress((ROOT.parent/'penguin-stage-begin/native/scene.bin.gz').read_bytes())
        self.assertEqual(scene[:8192], opening[-8192:])

        def actors(i, kind):
            return [(live, x, y) for _, name, live, x, y in native_actors(scene[i*8192:(i+1)*8192])
                    if name == kind]

        self.assertEqual([len(actors(i, 'BombBeenBomb')) for i in (0, 41, 42, 121, 122)], [2, 2, 1, 1, 0])
        self.assertEqual(actors(157, 'BattonBone'), [(False, 1637, 1104)])
        self.assertEqual(actors(158, 'BattonBone'), [(True, 1637, 1104)])
        self.assertFalse(actors(205, 'BattonBone'))
        self.assertFalse(actors(307, 'BigAmmoRecover'))
        self.assertFalse(actors(308, 'BigAmmoRecover')[0][0])
        self.assertTrue(actors(309, 'BigAmmoRecover')[0][0])
        self.assertEqual(actors(377, 'SmallHealthRecover'), [(False, 1890, 1352)])
        self.assertTrue(actors(378, 'SmallHealthRecover')[0][0])
        self.assertFalse(actors(407, 'SmallHealthRecover'))

    def test_cave_rejects_early_motion_and_missed_rng_draw(self):
        with gzip.open(ROOT/'comparison.csv.gz', 'rt', encoding='utf-8-sig') as stream:
            rows = list(csv.DictReader(stream))[833:]
        self.assertEqual(len(rows), 2839)
        verify_ledge(rows)
        for frame, field in [(272, 'dx'), (205, 'xsharp_rng'), (319, 'y_residue'),
                             (320, 'dy'), (333, 'xsharp_camera_y'), (468, 'dx')]:
            changed = rows.copy()
            changed[frame] = {**rows[frame], field: '-1'}
            with self.assertRaisesRegex(ValueError, f'Cave frame {frame}'):
                verify_ledge(changed)
