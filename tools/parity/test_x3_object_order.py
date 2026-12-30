"""ENG-20261229-07. Distinguish queue, part order, physical priority and visible ink."""

from collections import Counter
from dataclasses import replace
import os
from pathlib import Path
import unittest

from linux_x3_object_order import LAST, STATES, measurements
from native_obj_order import Submission, ink, mode1_winner, row_budget, samples, unpack
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_object_order import NMI, check_queues, execute, match, read_events, repack, timeline


ROM = os.environ.get("XSHARP_TEST_ROM_X3")
CAPTURES = os.environ.get("XSHARP_TEST_X3_CAPTURES")
OBJECTS = os.environ.get("XSHARP_TEST_X3_OBJECTS")


@unittest.skipUnless(ROM, "Requires the original X3 USA image")
class Queues(unittest.TestCase):
    def test_all_six_selectors_direct_slots_and_omission(self):
        from annotated_routines import load_game
        image = load_game("X3")
        # Two ties in descending address order. The direct calls retain their
        # own order even though the fixture admits these four actors backwards.
        order = ((0x0D98, 6), (0x0D58, 6), (0x0D18, 12), (0x10D8, 8),
                 (0x1118, 4), (0x1158, 0), (0x1198, 2), (0x1318, 0x80),
                 (0x1358, 10), (0x09D8, "fixed"), (0x0AE8, "fixed"),
                 (0x0B28, "fixed"), (0x0B08, "fixed"))
        actors = tuple(Submission(p, q, 117, 115, 0x22, 0, 0, 0) for p, q in order)
        packed, placed = repack(image, actors, (3, 4))
        self.assertEqual([a.owner for a in packed],
                         [0x1318, 0x1358, 0x1158, 0x1198, 0x0B08, 0x0B28,
                          0x0AE8, 0x09D8, 0x1118, 0x0D98, 0x0D58, 0x10D8])
        self.assertEqual([p.entry.slot for p in placed], list(range(16, 112)))
        self.assertEqual([p.owner for p in placed[::8]], [a.owner for a in packed])


@unittest.skipUnless(ROM and CAPTURES and OBJECTS, "Requires private X3 Catfish capture and OAM observer")
class CatfishObjectOrder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from annotated_routines import load_game
        cls.scene = load_scene(CAPTURES, FROST)
        cls.folder = Path(OBJECTS)
        cls.image = load_game("X3")
        cls.run_data = measurements(cls.folder, cls.scene)
        events = read_events(cls.folder)
        cls.nmi = tuple(e["frame"] for e in events if e["at"] == NMI)
        cls.commands, cls.uploads, cls.ports = timeline(events)
        cls.upload_at = {t: max(n for n in cls.uploads if n <= t) for t in STATES}
        cls.shown = {t: next(c for c in reversed(cls.commands) if c.returned < cls.upload_at[t]) for t in STATES}

    def data(self, t):
        return tuple((self.folder/f"{t}-{domain}.bin").read_bytes() for domain in ("OAM", "VRAM", "CGRAM"))

    def dot(self, t, x, y):
        from PIL import Image
        from linux_x2_water import rgb5
        with Image.open(self.folder/f"native-{t}.png") as img:
            return rgb5(img.convert("RGB").getpixel((x, y)))

    def test_actors_queues_and_uploads(self):
        self.assertEqual(self.nmi, tuple(range(1, LAST+1)))
        self.assertEqual(len(self.commands), 824)
        self.assertEqual(Counter(a.queue for c in self.commands for a in c.actors),
                         {0: 2754, 2: 285, 4: 463, 6: 930, "fixed": 2472})
        held = (734, 757, 762, 778, 781, 784, 788, 790, 792, 794, 796, 801, 805, 817)
        self.assertEqual(self.uploads, tuple(t for t in range(1, LAST+1) if t not in held))
        for previous, crossing, following, trigger in ((732, 734, 735, 733), (776, 778, 779, 778)):
            self.assertEqual((self.shown[crossing].start, self.upload_at[crossing]), (previous, crossing-1))
            after = self.shown[following]
            self.assertEqual((after.start, after.trigger, after.returned), (previous+1, trigger, crossing))
            self.assertEqual(self.data(crossing)[0], self.data(crossing-1)[0])
            self.assertNotEqual(self.data(crossing)[0], self.data(following)[0])
        for command in self.commands:
            check_queues(command, self.scene.sample(command.start))
        for t, command in self.shown.items():
            oam, _, _ = self.data(t)
            self.assertEqual(command.reserve, 16)
            self.assertTrue(match(self.image, command, oam), t)
            self.assertEqual([self.ports[self.upload_at[t]][p] for p in (0x2102, 0x2103)], [0, 0])
        for t in (266, 267, 276, 277, 282, 283, 293, 381, 395, 396,
                  715, 725, 734, 735, 777, 778, 779, 780, 839, 840, 844, 847):
            command = self.shown[t]
            self.assertEqual(execute(self.image, command), command.project(self.image), t)

    def test_competing_colors_and_backgrounds(self):
        from linux_probe_series import descriptor, lookup
        from linux_x2_emitter import point_owner
        t = 277
        oam, vram, colors = self.data(t)
        command = self.shown[t]
        placed = {p.entry.slot: p for p in command.project(self.image)}
        self.assertEqual((command.start, command.trigger, command.returned), (276, 276, 276))
        self.assertEqual([self.ports[t][a] for a in (0x2105, 0x212C, 0x212D, 0x2130, 0x2131)],
                         [9, 0x13, 0, 0, 0])
        for (x, y), expected in (
                ((242, 71), [(47, 0x1358, 6, 0, 0xD2, 0x123E), (50, 0x1398, 7, 1, 0xD1, 0x039C)]),
                ((245, 70), [(42, 0x0D98, 4, 3, 0xD6, 0x111C), (47, 0x1358, 6, 0, 0xD1, 0x039C)])):
            hits = samples(oam, vram, x, y)
            self.assertEqual(row_budget(unpack(oam), y), (8, 12))
            self.assertEqual([e.attr for e, _ in hits], [0x2B, 0x2B])
            self.assertEqual([(e.slot, placed[e.slot].owner, placed[e.slot].record,
                               placed[e.slot].part, i, word(colors, 2*i)) for e, i in hits], expected)
            first, index = hits[0]
            owner = point_owner(oam, vram, x, y)
            self.assertEqual((owner[0], owner[-1]), (first.slot, index))
            self.assertEqual(self.dot(t, x, y), expected[0][-1])
            # The two BG sources use one additional line. The OBJ row does not.
            state = self.scene.sample(command.start)
            layers = {}
            for layer, base in ((1, 0x1E5D), (2, 0x1E9D)):
                px = word(state, base)+x
                py = word(state, base+3)+y+1
                _, attr = descriptor(vram, layer, px, py)
                index = lookup(vram, attr, px, py)
                if index:
                    layers[layer] = bool(attr & 0x2000)
                    self.assertEqual(word(colors, index*2), 0x768C)
            self.assertEqual(layers, {2: False})
            self.assertEqual(mode1_winner(9, first, layers), "OBJ2")

    def test_first_display_overlap_and_next_encounter(self):
        # The first comparison is a tie between parts of a single record.
        # The next two are repeat encounters with fifteen more preceding OBJs.
        for t, x, y, expected in (
                (276, 245, 70, [(41, 0xD98, 4, 0x111C), (42, 0xD98, 5, 0x0C63), (45, 0xD98, 8, 0x4631),
                                (50, 0x1358, 0, 0x123E), (53, 0x1398, 1, 0x123E)]),
                (725, 242, 70, [(62, 0x1358, 0, 0x123E), (65, 0x1398, 1, 0x039C)]),
                (725, 245, 69, [(57, 0xD98, 3, 0x111C), (62, 0x1358, 0, 0x039C)])):
            oam, vram, colors = self.data(t)
            positions = {p.entry.slot: p for p in self.shown[t].project(self.image)}
            actual = [(e.slot, positions[e.slot].owner, positions[e.slot].part, word(colors, 2*i))
                      for e, i in samples(oam, vram, x, y)]
            self.assertEqual(actual, expected, (t, x, y))
            self.assertEqual(self.dot(t, x, y), expected[0][-1])

    def test_change_order_selector_attribute_mirror_or_omission_independently(self):
        command = self.shown[277]
        _, vram, _ = self.data(277)
        self.assertEqual([a.owner for a in command.actors], [0x10D8, 0x0B28, 0x0AE8, 0x09D8,
                                                           0x0D98, 0x1318, 0x1358, 0x1398, 0x0D58])
        self.assertEqual([a.queue for a in command.actors], [0, "fixed", "fixed", "fixed", 4, 6, 6, 6, 6])
        for case in ("base", "reverse", "raise", "mirror", "skip", "move"):
            actors = list(command.actors)
            if case == "reverse":
                actors[6], actors[7] = actors[7], actors[6]
            elif case == "raise":
                actors[7] = replace(actors[7], attr=0x3B)
            elif case == "mirror":
                actors = [replace(a, x=2*command.camera[0]+256-a.x, attr=a.attr ^ 64) for a in actors]
            elif case in ("skip", "move"):
                actors[6] = replace(actors[6], queue=12 if case == "skip" else 2)
            ordered, placed = repack(self.image, actors, command.camera)
            if case == "base":
                self.assertEqual(ordered, command.actors)
                self.assertEqual(placed, command.project(self.image))

            def at(x, y):
                px = 255-x if case == "mirror" else x
                return [(p.entry.slot, p.owner, i, p.entry.priority) for p in placed
                        if (i := ink(p.entry, vram, px, y))]

            left = (47, 0x1358, 0xD2, 2)
            right = (50, 0x1398, 0xD1, 2)
            self.assertEqual(at(242, 71), {
                "base": [left, right], "mirror": [left, right],
                "reverse": [(48, 0x1398, 0xD1, 2), (49, 0x1358, 0xD2, 2)],
                "raise": [left, (50, 0x1398, 0xD1, 3)],
                "skip": [(48, 0x1398, 0xD1, 2)],
                "move": [(25, 0x1358, 0xD2, 2), right],
            }[case], case)
            self.assertEqual(at(245, 70)[0][1], 0x1358 if case == "move" else 0x0D98, case)

    def coverage(self, t, *owners):
        from native_x3_object_order import coverage
        command = self.shown[t]
        state = self.scene.sample(command.start)
        return coverage(self.folder, t, command, self.image, state, self.ports[t], owners)

    def test_floor_priority_and_holes(self):
        for t in (260, 282, 291):
            self.assertEqual(self.coverage(t, 0x0D58)[0x0D58],
                             (133, {"OBJ2": (133, 159, 549), "BG1H": (153, 159, 101)}))
        self.assertEqual(self.coverage(292, 0x0D58)[0x0D58], (None, {}))
        oam, vram, colors = self.data(260)
        for y, source, visible in ((152, 0x56B5, 0x56B5), (153, 0x0C63, 0x2082),
                                   (154, 0x69C8, 0x673A), (155, 0x0C63, 0x2082), (156, 0x7278, 0x7278)):
            e, index = samples(oam, vram, 246, y)[0]
            self.assertEqual((e.slot, e.attr, word(colors, 2*index)), (40 if y == 152 else 38, 0x2D, source))
            self.assertEqual(self.dot(260, 246, y), visible)

    def test_first_row_of_each_part_and_last_visible_row(self):
        def stats(t):
            actors = (0x0D98, 0x1318, 0x1358, 0x1398)
            view = self.coverage(t, *actors)
            return tuple((a, first, *layers.get("OBJ2", (None, None, 0))[::2])
                         for a, (first, layers) in view.items() if first is not None)
        self.assertEqual(stats(266), ())
        self.assertEqual(stats(267), ((0xD98, 76, 76, 10), (0x1318, 61, 61, 16)))
        self.assertEqual(stats(268), ((0xD98, 73, 73, 21),))
        self.assertEqual(stats(276), ((0xD98, 60, 60, 232), (0x1318, 52, 52, 98),
                                     (0x1358, 69, 71, 1), (0x1398, 69, None, 0)))
        self.assertEqual(stats(277), ((0xD98, 60, 60, 193), (0x1318, 52, 52, 102),
                                     (0x1358, 69, 69, 8), (0x1398, 69, 69, 7)))
        self.assertEqual(stats(282)[-2:], ((0x1358, 64, 64, 49), (0x1398, 64, 64, 31)))
        self.assertEqual(len(stats(283)), 2)
        self.assertEqual(stats(385), ((0xD98, 73, 73, 5), (0x1318, 57, 57, 40), (0x1358, 71, 71, 38)))
        self.assertEqual(stats(386), ((0x1318, 57, 57, 22), (0x1358, 72, 72, 30)))
        self.assertEqual(stats(387), ((0x1358, 73, 73, 19),))
        self.assertEqual(stats(388), ())
        self.assertEqual(stats(395), ())

    def test_reused_addresses_change_from_arc_to_discharge_to_arc(self):
        def details(t):
            c = self.shown[t]
            return [(a.owner, kind, a.queue) for a, kind in zip(c.actors, c.kinds, strict=True)
                    if a.owner in (0x1358, 0x1398)]
        self.assertEqual(details(282), [(0x1358, 4, 6), (0x1398, 0x104, 6)])
        self.assertEqual(details(283), [])
        self.assertEqual(details(292), [])
        self.assertEqual(details(293), [(0x1358, 9, 4), (0x1398, 9, 4)])
        self.assertEqual(details(381), [(0x1358, 4, 6)])


if __name__ == "__main__":
    unittest.main()
