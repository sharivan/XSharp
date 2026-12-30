"""P02/P04. Separate the early charge origin from the late armor origin."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word
from native_x3_catfish_scheduler import TaskProbe, Vector, replay_tasks
from native_x3_catfish_tasks import INTERRUPTS
from native_x3_catfish_workers import WORKERS
from native_x3_frost_schedule import FROST_VECTORS


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
PLAYER, ARMS, LEGS, EFFECT, END = 0x09D8, 0x0AE8, 0x0B28, 0x0B48, 0x0CC8
# Includes observation zero in the occupancy columns, but never as an update.
# Arm + leg rows, auxiliary rows, armor sweeps, family changes (including
# startup), allocations, releases, held charge samples, early origins.
TOTALS = {
    BEGIN: (2230, 22, 1108, 1, 1, 1, 0, 0),
    CLIMB: (2728, 283, 1355, 4, 1, 2, 0, 16),
    HEART: (964, 383, 481, 0, 1, 1, 0, 13),
    NEONS: (1404, 244, 701, 8, 2, 2, 0, 30),
    FROST: (11032, 1627, 5482, 0, 6, 6, 16, 10),
    TORNADO: (4072, 249, 2035, 0, 3, 3, 0, 1),
}
# Each tuple is an inclusive interval of transitions. The Heart Tank
# window starts two transitions before the outlier to enter from a wait.
WINDOWS = {
    BEGIN: (),
    CLIMB: ((88, 88), (282, 282), (294, 294), (308, 318), (346, 346), (388, 388)),
    HEART: ((63, 73), (305, 307), (368, 368)),
    NEONS: ((102, 110), (132, 135), (157, 162), (241, 241), (272, 272), (288, 288), (316, 323)),
    FROST: ((881, 881), (930, 930), (959, 959), (2732, 2732), (3361, 3361),
            (3694, 3694), (3705, 3705), (5132, 5132), (5143, 5143), (5221, 5221)),
    TORNADO: ((1702, 1702),),
}


def position(row, base):
    return word(row, base + 5), word(row, base + 8)


class Orders(TaskProbe):
    def __init__(self, image, prior):
        super().__init__(image, prior)
        self.stores = []

    def _write(self, addr, value, bits):
        super()._write(addr, value, bits)
        if (addr & 65535) in (0x09DD, 0x09E0, 0x0B50, 0x0AF0, 0x0B30):
            self.stores.append((self.trace[-1], self.d, (self.word(0x09DD), self.word(0x09E0))))


class Counts(unittest.TestCase):
    def test_occupied_rows_and_updates_are_different_counts(self):
        self.assertEqual(tuple(map(sum, zip(*TOTALS.values()))), (22430, 2808, 11162, 13, 14, 15, 16, 70))
        self.assertEqual(sum(b - a + 1 for windows in WINDOWS.values() for a, b in windows), 72)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class Followers(unittest.TestCase):
    def origins(self, image, scene, paths):
        """Derive early player positions by executing the surrounding task."""
        vectors = {t: Vector(v.pc, v.stack, v.a, v.x, v.y, 6, v.status)
                   for t, v in INTERRUPTS.get(scene.name, {}).items()}
        vectors.update(WORKERS.get(scene.name, {}))
        if scene.name == FROST:
            vectors.update(FROST_VECTORS)
        origins = {}
        for first, last in WINDOWS[scene.name]:
            for t, p in replay_tasks(image, scene, first, last, vectors, prepare=Orders):
                stores, p.stores = p.stores, []
                if scene.name == HEART and t in (305, 306):
                    continue
                start = next(i for i, (pc, _, _) in enumerate(stores) if pc == 0x01855E)
                first_store, *between, arms, legs = stores[start:]
                _, base, early = first_store
                self.assertEqual(base, EFFECT)
                final = position(scene.sample(t), PLAYER)
                self.assertNotEqual(early, final)
                self.assertEqual((arms, legs), ((0x01839D, ARMS, final), (0x01839D, LEGS, final)))
                paths[tuple(pc for pc, _, _ in between)] += 1
                if len(between) == 3:
                    # Nine visits include the integer transfer with no net displacement.
                    self.assertEqual(between[:2], [(0x04C08B, 0x0D18, early), (0x04C097, 0x0D18, early)])
                self.assertEqual(between[-1][2], final)
                origins[t] = early
        return origins

    def carry(self, image, scene, origins):
        """Carry both banks from t0. Later slot bytes are comparisons only."""
        p = Probe(image, db=6)
        previous = scene.sample(0)
        for address in range(ARMS, END):
            p.put(address, previous[address])
        for address in range(0x1EFA, 0x1EFE):
            p.put(address, previous[address])
        armor = active = sweeps = switches = births = releases = held = 0
        for t in range(len(scene)):
            row = scene.sample(t)
            if scene.name == FROST and t == 3:
                # The pause menu restores four saved visibility bytes while
                # the gameplay clock is still stationary.
                p.d = 0x1ED8
                p.run(0x00D0FE)
                self.assertEqual(p.byte(0x09E6), row[0x09E6])
            if row[0x09CC] != previous[0x09CC]:
                for address in (0x09E6, 0x09E9, 0x09EF, 0x09F1, 0x09FF, 0x0A0B, 0x0A2F,
                                0x0A30, 0x0A8E, 0x0A8F, 0x1FD1):
                    p.put(address, row[address])
                p.d = PLAYER
                if previous[0x0A30] == 2 and row[0x0A30] == 4 and not row[0x0A5F] & 1:
                    self.assertEqual(row[0x0A2F], 20)
                    p.run(0x04B691)
                    self.assertEqual((p.byte(EFFECT), p.byte(EFFECT + 10)), (255, 1))
                    births += 1
                if p.byte(EFFECT):
                    x, y = origins.get(t, position(row, PLAYER))
                    p.put(0x09DD, x, 2)
                    p.put(0x09E0, y, 2)
                    p.put(0x1E5D, word(row, 0x1E5D), 2)
                    p.put(0x1E60, word(row, 0x1E60), 2)
                    for address in range(0xE8, 0xEE):
                        p.put(address, 0)
                    p.run(0x00DC23 if row[0x1F25] else 0x00DC06, limit=3000)
                    self.assertEqual(p.trace.count(0x0184C1), 1)
                    releases += not p.byte(EFFECT)
                if row[PLAYER + 1]:
                    p.d = PLAYER
                    p.put(0x09DD, word(row, 0x09DD), 2)
                    p.put(0x09E0, word(row, 0x09E0), 2)
                    if not previous[PLAYER + 1]:
                        p.run(0x04B5BB)
                    if not previous[PLAYER + 1] or previous[0x09EE] != row[0x09EE]:
                        p.run(0x04A68A if row[0x09EE] == 0x33 else 0x04A63C)
                        self.assertEqual(p.byte(0x09EE), row[0x09EE])
                        switches += 1
                    p.run(0x00DA7F)
                    self.assertEqual((p.trace.count(0x018372), p.d, p.m, p.ix), (2, LEGS, 8, 8))
                    sweeps += 1
            elif t and p.byte(EFFECT):
                held += 1
            armor += bool(p.byte(ARMS)) + bool(p.byte(LEGS))
            active += bool(p.byte(EFFECT))
            actual = bytes(p.byte(a) for a in range(ARMS, END))
            if actual != row[ARMS:END]:
                offset = next(i for i, v in enumerate(actual) if v != row[ARMS + i])
                self.fail(f"{scene.name} t{t} first follower difference at ${ARMS + offset:04X}")
            previous = row
        return armor, active, sweeps, switches, births, releases, held, len(origins)

    def test_fixed_armor_and_charge_slots_through_all_six_movies(self):
        image = asm.load_game("X3")
        paths = Counter()
        for name, expected in TOTALS.items():
            with self.subTest(scene=name):
                scene = load_scene(ROOT, name)
                origins = self.origins(image, scene, paths)
                self.assertEqual(self.carry(image, scene, origins), expected)
        self.assertEqual(paths, {
            (0x04C32D,): 42, (0x04C61E,): 16, (0x04C48B,): 3,
            (0x04C08B, 0x04C097, 0x04C32D): 8,
            (0x04C08B, 0x04C097, 0x04C61E): 1,
        })
