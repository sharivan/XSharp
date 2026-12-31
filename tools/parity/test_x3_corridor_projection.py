"""B434. Project the final intervention onto the engine control comparison."""
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_object_programs as objects
import test_x3_final_intervention as scene
from annotated_routines import load_game


def stage_objects(image):
    task, _ = objects.probe_set("X3", image, objects.catalogue("X3", image), 13, 4)
    return {a: v for a, v in task.writes if a in (0x7F82D7, 0x7F83D7, 0x7F82D9, 0x7F83D9)}


def project(p, tick):
    """The mouth controls the partner's speaking image outside the motion comparison."""
    s, f = scene.BODY, scene.FIXED
    action = p.byte(f + 2)
    image = (p.byte(f + 23) & 127) + (112 if p.byte(f + 22) == 0x4B else 0)
    return struct.pack("<HBBBHHHHBBB", tick, p.byte(s + 2), p.byte(s + 23) & 127, action,
                       *scene.geometry(p, s), *scene.geometry(p, f), p.byte(f + 4), p.byte(f + 7),
                       255 if action in (12, 38) else image)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CorridorProjection(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_both_histories_match_the_motion_projection_and_native_object_channels(self):
        fields = stage_objects(self.image)
        self.assertEqual(fields, {0x7F82D7: 0, 0x7F83D7: 0x29, 0x7F82D9: 0x50, 0x7F83D9: 0x2D})
        shared = hashlib.sha256()
        histories = {}
        blade = []
        visit = scene.actor_pass

        def dispatch(p, tick):
            if tick == 0:
                for address, value in fields.items():
                    p.put(address, value)
            visit(p, tick)
            if tick == 0 or p.pc == scene.END:
                return
            alternate = bool(p.byte(0x1FB2) & 64)
            if tick == 1344:
                histories[alternate] = shared.copy()
            digest = histories[alternate] if tick >= 1344 else shared
            digest.update(project(p, tick))
            if tick in (802, 803):
                reflection = p.word(scene.BODY + 56)
                self.assertEqual(reflection, 0x1818)
                for actor in (scene.BODY, reflection):
                    self.assertEqual((p.byte(actor + 17), p.byte(actor + 18)), (0x69, 2))
                self.assertEqual(p.byte(reflection + 3), tick & 1)
            if tick == 1406:
                self.assertEqual((p.byte(scene.FIXED + 17), p.byte(scene.FIXED + 18)),
                                 (0x6D, 4) if alternate else (0x6C, 0))
            if p.word(0x10E2) == 0x8202 and p.byte(0x10D9) == 2:
                self.assertFalse(alternate)
                self.assertEqual((p.byte(0x10E9), p.byte(0x10EA), p.byte(0x10EE)), (0x6E, 0, 0x50))
                blade.append((tick, p.byte(0x10EF)))

        with patch.object(scene, "actor_pass", dispatch):
            scene.check_complete(*scene.complete_scene(self.image))
        self.assertEqual(blade, list(enumerate([0]*2 + [1]*3 + [2]*3 + [3]*3 + [4]*7 + [5]*3 + [6]*3, 1450)))
        self.assertEqual(histories[False].hexdigest().upper(),
                         "090C05DB3D4509985D9E2984AA9D60615BF934588BB66809498DD8A6A3FFBF63")
        self.assertEqual(histories[True].hexdigest().upper(),
                         "9821C87B6B495E593FA1E14E36289C1A72F98013FF43439B7149FF4A84D67874")


if __name__ == "__main__":
    unittest.main()
