"""B72. Continuous X3 primary camera, moving scanner and type-two slot work."""
import os
import unittest

import annotated_routines as asm
import native_camera_locks as locks
from native_probe import Probe
from native_x3_catfish_scenes import BEGIN, CLIMB, HEART, NEONS, FROST, TORNADO, SCENES, load_scene
from native_x3_frost_post import catfish
from test_x3_camera_follow import EFFECTIVE, HISTORY, PLAYER, PREVIOUS, REQUEST, SCROLL, words
from test_x3_camera_rectangles import SLOTS, scan, visit
from test_x3_catfish_camera import LATCHES, ROOT, camera_pass, read, samples, tick


# Lock visits, initializations, contacts, requested words, retirements, new type-two slots.
COUNTS = {
    BEGIN: (1574, 8, 542, 1084, 6, 8), CLIMB: (2792, 6, 371, 878, 9, 7),
    HEART: (1440, 2, 175, 339, 0, 3), NEONS: (2749, 14, 563, 1095, 13, 16),
    FROST: (0, 0, 0, 0, 0, 14), TORNADO: (629, 0, 0, 0, 3, 3),
}
# Player inside a decoded record before its slot becomes eligible.
EARLY = {
    BEGIN: [(640, 2)], CLIMB: [(381, 17)] + [(t, 20) for t in range(653, 679)],
    NEONS: [(255, 10)],
}


def initial(image, scene):
    p = Probe(image, db=6)
    p._ram.update(catfish(image))
    first = scene.sample(samples(scene).start - 1)
    p._ram.update({0x7E0000 + i: v for i, v in enumerate(first)})
    # Links of the type-two slots present on entry mark claimed WRAM rows.
    for a in SLOTS:
        if p.byte(a) and p.word(a + 12):
            p.put(0x7E0000 + p.word(a + 12), 1)
    return p


def capsule(p, t):
    """Only these two ranges write scene limits. Keep the real save across visits."""
    if t == 920:
        p.d = 0x0D58
        p.run(0x13C177, stop=(0x13C1B4,))
    if t == 1313:
        p.d = 0x0D98
        p.run(0x05C9E4, stop=(0x05CA02,))


def contacts(p, rectangles):
    x, y = words(p, PLAYER)
    possible = {i for i, r in enumerate(rectangles) if r.left <= x < r.right and r.top <= y < r.bottom}
    actual = []
    for a in SLOTS:
        status = p.byte(a)
        if (status & 128 if p.byte(0x1F2A) else status) and not p.byte(a + 10):
            selector = p.byte(a + 11)
            if selector in possible:
                actual.append(selector)
    return actual, sorted(possible.difference(actual))


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private X3 captures and ROM")
class CatfishLocks(unittest.TestCase):
    def test_resident_events_and_scanner_after_follow(self):
        image = asm.load_game("X3")
        tables, rows, records, writes = locks.decode(image, locks.LAYOUTS["X3"])
        rectangles = [records[ptr] for ptr in rows[tables[5]]]
        fields = (*SCROLL, *PREVIOUS, *EFFECTIVE, *REQUEST, *PLAYER, *HISTORY)
        checked = 0
        for name in SCENES:
            scene = load_scene(ROOT, name)
            p = initial(image, scene)
            totals, changes, early, wrong = [0] * 6, [], [], []
            for t in samples(scene):
                before, row = scene.sample(t - 1), scene.sample(t)
                key = name, t
                old = words(p, REQUEST)
                if tick(before, row):
                    if name == CLIMB:
                        capsule(p, t)
                    camera_pass(p, before, row)
                    p.put(0x1F2A, row[0x1F2A])
                    resident, extra = contacts(p, rectangles)
                    early.extend((t, n) for n in extra)
                    # Negative control. Apply all nearby records, bypassing slot residence.
                    predicted = list(words(p, REQUEST))
                    for n in resident + extra:
                        for k in rectangles[n].commands:
                            _, register, value, _ = writes[k]
                            predicted[REQUEST.index(register)] = value
                    visit(p)
                    self.assertEqual(p.trace.count(0x03DDCE), len(resident), key)
                    if tuple(predicted) != words(p, REQUEST):
                        wrong.append((t, tuple(predicted), words(p, REQUEST)))
                    for i, pc in enumerate((0x03DD76, 0x03DD89, 0x03DDCE, 0x03DDE9, 0x03DE3E)):
                        totals[i] += p.trace.count(pc)
                    scan(p)
                    totals[5] += p.trace.count(0x02D88D)
                if old != words(p, REQUEST):
                    changes.append(t)
                self.assertEqual(words(p, fields), read(row, fields), key)
                self.assertEqual(bytes(p.byte(a) for a in range(SLOTS.start, SLOTS.stop)),
                                 row[SLOTS.start:SLOTS.stop], key)
                checked += 1
            self.assertEqual(early, EARLY.get(name, []), name)
            self.assertEqual(wrong, [(640, (768, 1536, 2560, 2560),
                                      (256, 1536, 2560, 2560))] if name == BEGIN else [], name)
            self.assertEqual(tuple(changes), LATCHES[name], name)
            self.assertEqual(tuple(totals), COUNTS[name], name)
        self.assertEqual(checked, 11210)


if __name__ == "__main__":
    unittest.main()
