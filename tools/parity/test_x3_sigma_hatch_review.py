"""B420–B423, B425. Observe the original X3 scene, actor and audio dispatches.

No device or PCM output. The probe retains the entry registers for the music
request before the existing $1FB2 gate returns. Use the same independent
worker grants, pinned support and lethal contacts as the B195 control.
"""
import os
import unittest

import annotated_routines as asm
from test_x3_doppler_hatch import CAP_SLOT, D, HATCH, hatch_entry, scene_visit
from test_x3_sigma_defeat import sigma_timeline
from test_x3_sigma_opening import sigma_opening


class AudioDispatch(list):
    def __init__(self, probe):
        super().__init__()
        self.probe = probe
        self.events = []
        self.visit = 0
        self.scene = True

    def append(self, pc):
        if not self.scene and pc == 0x00D9CB:
            self.visit += 1
        if pc in (0x00856D, 0x0084BC, 0x01802B):
            command = self.probe.a & 255
            if pc != 0x01802B or command in (0x36, 0x37):
                parameter = self.probe.y & 255 if pc == 0x00856D else None
                self.events.append((self.visit, self[-1], pc, command, parameter))
        super().append(pc)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class SigmaHatchReview(unittest.TestCase):
    def test_screen_x102_reaches_one_pixel_inside_the_patch_then_recovers(self):
        p = hatch_entry(asm.load_game("X3"))
        p.put(D + 5, 1894, 2)
        p.put(D + 8, 2789, 2)
        walk = []
        for t in range(180):
            scene_visit(p, t)
            y = (p.word(D + 8), p.byte(D + 7))
            action, image = p.byte(D + 2), p.byte(D + 23)
            if 2 <= t <= 149:
                self.assertEqual((action, image), (0x18, 23), t)
            if 67 <= t <= 149:
                self.assertEqual(y, (2736, 0), t)
                self.assertEqual(p.byte(HATCH + 1), 8 if t < 149 else 10)
            if t >= 150:
                self.assertEqual(y, (2735, 0), t)
            if 150 <= t <= 152:
                self.assertEqual((action, image), [(0x1E, 27), (0x1E, 0), (0x66, 0)][t - 150])
            if 153 <= t <= 178:
                self.assertEqual(action, 0x66)
                walk.append(image)
        self.assertEqual(walk, [3, 3, 4, 4, 5, 5, 5, 6, 6, 6, 7, 7, 7, 8, 8,
                                9, 9, 10, 10, 10, 11, 11, 11, 12, 12, 12])
        self.assertEqual((p.word(D + 5), p.word(D + 2), p.byte(D + 23)), (1857, 0x0866, 0))

    def test_commands_from_contact_to_the_virus_message(self):
        p = hatch_entry(asm.load_game("X3"))
        trace = p.trace = AudioDispatch(p)
        for t in range(193):
            trace.visit = t
            scene_visit(p, t)
        self.assertEqual(trace.events, [
            (1, 0x01DD73, 0x00856D, 0xF6, 1),
            (1, 0x01DD79, 0x00856D, 0xF1, 1),
            (1, 0x01DD7F, 0x01802B, 0x36, None),
            (66, 0x01DE12, 0x01802B, 0x37, None),
            (148, 0x0593E0, 0x00856D, 0xF6, 1),
        ])

        trace.scene = False
        links = tuple(CAP_SLOT + n * 0x40 for n in (1, 2, 3))

        def phase(run):
            trace.events.clear()
            trace.visit = -1
            run(p, body=CAP_SLOT, links=links)
            return trace.events

        self.assertEqual(phase(sigma_opening), [(566, 0x059513, 0x0084BC, 0x2D, None)])
        self.assertEqual(phase(sigma_timeline), [
            (0, 0x05956B, 0x00856D, 0xF6, 1),
            (34, 0x3FE1ED, 0x00856D, 0xF6, 3),
        ])
        self.assertEqual(phase(sigma_opening), [(827, 0x059B48, 0x0084BC, 0x2E, None)])
        self.assertEqual(phase(sigma_timeline), [
            (0, 0x059B97, 0x00856D, 0xF6, 1),
            (1, 0x059DC2, 0x00856D, 0xF1, 2),
            (93, 0x3FE1ED, 0x00856D, 0xF6, 3),
            (673, 0x059E32, 0x0084BC, 0x1B, None),
        ])
