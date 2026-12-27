"""X2 USA Croaker Hopper admission against the actual stage 02 weather queue."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank02_actors import place, point, foreground, placements
from test_x2_slidame_contact import fork, Watch


BODY, CHILD, DEVICE = 0x0D18, 0x0D58, 0x0D98
SHOT, SMALL = 0x10D8, 0x1818
SCENE, HEAD, TAIL = 0x1F53, 0x7FCDA0, 0x7FCDA1
CASES = {
    "entry": (0,), "buster": (19, 20, 223), "east": (104, 105), "crystal": (220, 221, 222, 223),
}
TARGETS = {
    "entry": (0, 432, 948), "buster": (1, 695, 854),
    "east": (2, 1416, 900), "crystal": (1, 695, 854),
}


def markers(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X2"])[2][2]
    return ([e for e in events if e.kind == 3 and e.selector == 23],
            next(e for e in events if e.kind == 1 and e.selector == 25),
            next(e for e in events if e.kind == 3 and e.selector == 32))


def stage(image):
    p = foreground(image, 2)
    p.run(0x00CE41, limit=1400)
    p.put(0x7F5E, 0)
    return p


def aim(p, x, y, target_x, target_y, seed=1):
    for address, value in ((0x09DD, target_x), (0x09E0, target_y), (0x1E5D, x - 128),
                           (0x1E60, y - 112), (0x09D6, seed)):
        p.put(address, value, 2)


def clear(p, tick):
    for address in (0xE9, 0xEA, 0x09D3, 0xA4, 0xA5, 0xA6, 0xA7, 0x1F38):
        p.put(address, 0)
    p.put(0x09CC, tick & 255)


def admit_weapon(p, crystal):
    """One prepared firing request. Leave ID, hand offset, damage and queue writes to the game."""
    p.d = 0x09D8
    for off, value in ((0x11, 64), (0x33, 2 if crystal else 0), (0x37, 64), (0x3B, 64),
                       (0x59, 0 if crystal else 2), (0x67, 1 if crystal else 3)):
        p.put(p.d + off, value)
    p.put(0x1FBA, 0xDC00, 2)
    p.run(0x0898CD, stop={0x0898DC}, limit=5000)
    if 0x08B737 not in p.trace:
        raise AssertionError("Missed weapon activation")


def advance(p, t, capture=False):
    """Player weapon through enemy scan, then the normal small-object scan. Skip other late pools."""
    clear(p, t)
    p.run(0x00CEAB, stop={0x00CF10}, limit=17000)
    early = p.trace[:]
    candidate = []
    if capture:
        p.trace = Watch(lambda pc: candidate.append((p.a & 255, p.x)) if pc == 0x07FF37 else None)
    p.run(0x00D008, limit=18000)
    if capture:
        p.trace = list(p.trace)
    return early + p.trace, candidate


def observe(prefix, event, tick):
    p = fork(prefix)
    place(p, BODY, event)
    rows, samples, pcs = [], [], []
    for t in range(tick, tick + 3):
        before = p.byte(SCENE)
        route, (candidate,) = advance(p, t, capture=True)
        alive = int(bool(p.byte(BODY)))
        linked = int(bool(p.byte(CHILD)))
        rows.append([t, *candidate, alive, p.byte(BODY + 2) if alive else -1, linked])
        samples.append((before, p.byte(SCENE)))
        pcs.append(route)
    return rows, samples, pcs


def weather_samples(image):
    events, controller, switch = markers(image)
    base = stage(image)
    rows, samples, routes, rooms = {}, {}, {}, {}
    for name, admissions in CASES.items():
        p = fork(base)
        index, tx, ty = TARGETS[name]
        event = events[index]
        aim(p, event.x, event.y, tx, ty)
        place(p, SMALL, controller)
        if index == 1:
            place(p, DEVICE, switch)
        changes, hit = [], None
        for tick in range(admissions[-1]+1):
            if tick in admissions:
                key = name, tick
                rows[key], samples[key], routes[key] = observe(p, event, tick)
            if tick == admissions[-1]:
                break
            if tick == 2 and index == 1:
                admit_weapon(p, name == "crystal")
                contact = []
                p.trace = Watch(lambda pc: contact.append((point(p, SHOT), p.word(SHOT + 32)))
                                if pc == 0x08DAC9 else None)
            before = p.byte(SCENE)
            trace, _ = advance(p, tick)
            if before != p.byte(SCENE):
                changes.append((tick, p.byte(SCENE)))
            if tick == 2 and index == 1:
                p.trace = list(p.trace)
                hit = (contact, p.byte(0x1F2F), p.byte(DEVICE + 39),
                       p.byte(DEVICE + 57), tuple(p.byte(0x7FCD90+i) for i in range(1+p.byte(TAIL))),
                       p.word(0x7FCDB0), trace)
        rooms[name] = changes, hit
    return rows, samples, routes, rooms


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerWeatherTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_weapons_switch_and_admission_on_both_sides_of_the_weather_write(self):
        events, small, switch = markers(self.image)
        self.assertEqual([(e.x, e.y) for e in events[:3]], [(432, 948), (656, 884), (1416, 900)])
        self.assertEqual([e.parameter for e in events], [1] * 12)
        self.assertEqual((small.x, small.y, switch.x, switch.y), (128, 944, 720, 848))
        rows, samples, routes, rooms = weather_samples(self.image)
        self.assertEqual(rooms["buster"][0], [(0, 1), (21, 0)])
        self.assertEqual(rooms["crystal"][0], [(0, 1), (21, 0), (138, 1), (222, 2)])
        for name, pointer, weapon, hp, mark, queue, timer in (
                ("buster", 0xB5DE, 1, 59, 0, (0, 2), 598),
                ("crystal", 0xB694, 7, 63, 60, (0, 2, 4, 10), 599)):
            with self.subTest(hit=name):
                *response, trace = rooms[name][1]
                self.assertEqual(response, [[((720, 846), pointer)], weapon, 128+hp, mark, queue, timer])
                pcs = [0x00D0F0, 0x00D1C1, 0x049928, 0x08DAC9, 0x04992C, 0x00D008]
                self.assertEqual([pc for pc in trace if pc in pcs], pcs)
                self.assertEqual(0x07FD27 in trace, name == "crystal")
        for name, starts, candidate, region, values, actions in (
                ("entry", (0,), 0, 3, ((0, 1, 1),), (10,)),
                ("buster", (19, 20, 223), 2, 6, ((1, 1, 1), (1, 1, 0), (0, 0, 0)), (10, 14, 14)),
                ("east", (104, 105), 8, 9, ((1, 1, 1), (1, 1, 3)), (10, 12)),
                ("crystal", (220, 221, 222, 223), 2, 6,
                 ((1, 1, 1), (1, 1, 2), (1, 2, 2), (2, 2, 2)), (10, 12, 12, -1))):
            for tick, expected, action in zip(starts, values, actions, strict=True):
                with self.subTest(name=name, admission=tick):
                    key = name, tick
                    self.assertEqual(tuple(before for before, _ in samples[key]), expected)
                    self.assertEqual([row[:3] for row in rows[key]], [[tick+i, candidate, region] for i in range(3)])
                    self.assertIn(0x07A65E, routes[key][0])
                    if action < 0:
                        self.assertIn(0x00DB4B, routes[key][0])
                        self.assertEqual([row[3:] for row in rows[key]], [[0, -1, 0]]*3)
                        self.assertNotIn(0x07A709, routes[key][1])
                    else:
                        self.assertEqual([row[3:] for row in rows[key]], [[1, 0, 0], [1, 2, 1], [1, action, 1]])
                        self.assertIn(0x07A709, routes[key][1])
                        self.assertIn(0x07A74B, routes[key][2])
        for key, step, writer in ((("entry", 0), 0, 0x07F71E), (("buster", 19), 2, 0x07F87E),
                                  (("east", 104), 2, 0x07FA83), (("crystal", 220), 2, 0x07FC1E),
                                  (("crystal", 222), 0, 0x07FC1E)):
            route = routes[key][step]
            self.assertLess(route.index(0x07A74B if step else 0x07A65E), route.index(writer))

    def test_full_enemy_pool_retries_and_the_lower_child_defers_its_command(self):
        events, _, _ = markers(self.image)
        base = stage(self.image)
        for owner, child in ((BODY, CHILD), (CHILD, BODY)):
            with self.subTest(owner=owner, child=child):
                p = fork(base)
                aim(p, 432, 948, 445, 948)
                place(p, owner, events[0])
                p.put(SCENE, 3)  # Separate pressure control after proving the value above.
                for slot in range(BODY, BODY + 15*64, 64):
                    if slot != owner:
                        p.put(slot, 0x0200, 2)  # Busy word with inactive low byte.
                for t in range(7):
                    if t == 3:
                        p.put(child, 0, 2)
                    clear(p, t)
                    p.run(0x00D1C1, limit=16000)
                    self.assertEqual(p.byte(owner+0x28), 2)
                    if t in (1, 2):
                        self.assertIn(0x07A715, p.trace)
                        self.assertEqual((p.byte(owner+2), p.word(owner+55)), (0, 0))
                    if t == 3:
                        self.assertEqual((p.word(owner+55), p.word(child+55)), (child, owner))
                        self.assertEqual(point(p, child), point(p, owner))
                        self.assertEqual((p.byte(child+10), p.byte(child+60)), (24, 255))
                        self.assertEqual(0x07ABE3 in p.trace, owner < child)
                        self.assertEqual(p.byte(child+1), 2 if owner < child else 0)
                    if t == 4:
                        self.assertEqual((p.byte(owner+2), p.byte(child+60), p.byte(child+1)), (12, 0, 2))
                        self.assertIn(0x07A7C4, p.trace)
                    if t == 5:
                        self.assertEqual((p.byte(child+59), p.byte(child+2)), (0, 4) if owner < child else (3, 0))
                    if t == 6:
                        self.assertEqual((p.byte(child+59), p.byte(child+2)), (0, 4))


if __name__ == "__main__":
    unittest.main()
