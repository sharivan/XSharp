"""X2 USA Slidame lethal overlap, item-first random draw, fragments and device teardown."""

from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from test_x2_slidame_exit import encounter, visit, raw
from test_x2_slidame_pressure import BODY, FIELDS, SIDES, SMALL, markers, point

SHOT = 0x10D8


def prefix(image, ticks):
    """State immediately before the field scan at each requested visit."""
    p = encounter(image, markers(image)[0])
    for t in range(max(ticks) + 1):
        if t in ticks:
            yield t, deepcopy(p)
        if t != max(ticks):
            visit(p, t + 51)


def signed(word):
    return word - 65536 if word & 0x8000 else word


def fragments(p):
    return [(s, point(p, s), signed(p.word(s + 26)), signed(p.word(s + 28))) for s in SMALL
            if p.byte(s) and p.byte(s + 10) == 0x2B]


def hit(p, t, seed, *, free=38, fields=16, archive=None, shift=0):
    """Replay the weapon scan. Use explicit post-drop seeding only for the archived fragment checks."""
    for a in (0xE9, 0xEA, 0x9D3, 0xA4, 0xA5, 0xA6, 0xA7, 0x1F38):
        p.put(a, 0)
    p.put(0x09CC, (t + 51) & 255)
    p.run(0x00CFA1, limit=20000)
    p.put(0x09D6, seed, 2)
    small = [s for s in SMALL if not p.word(s)]
    large = [s for s in FIELDS if not p.word(s)]
    for s in small[free:]:
        p.put(s, 1)
    for s in large[fields:]:
        p.put(s, 1)
    # Match the capture fixture's post-move overlap. A rising hit occurs at y=630, the rest at y=410.
    p.put(SHOT, 0x0201, 2)
    p.put(SHOT + 10, 1)
    p.put(SHOT + 5, 6528 + shift, 2)
    p.put(SHOT + 8, 630 if t == 22 else 410, 2)
    p.put(SHOT + 0x20, 0xA153, 2)
    p.put(BODY + 14, 0x81)
    p.run(0x00D1C1, limit=15000)
    actors = list(p.trace)
    drop_seed = p.word(0x09D6)
    loot = [(s, p.word(s + 10), point(p, s)) for s in large if p.byte(s) and p.byte(s + 10) == 2]
    subtypes = [p.byte(s + 11) & 0x7F for s in SMALL if p.byte(s) and p.byte(s + 10) == 0x2B]
    for s in small[free:]:
        p.put(s, 0)
    for s in large[fields:]:
        p.put(s, 0)
    if archive is not None:
        p.put(0x09D6, archive, 2)
    p.run(0x00D008, limit=20000)
    return actors, drop_seed, loot, subtypes


TRIALS = {
    "rise": (22, 27942, 38),
    "rise-step": (22, 27942, 38),
    "moving": (193, 8800, 38),
    "moving-step": (193, 8800, 38),
    "roll189": (22, 187, 38),
    "roll190": (22, 188, 38),
    "roll231": (22, 229, 38),
    "roll232": (22, 230, 38),
    "none": (22, 188, 0),
    "one": (22, 188, 1),
    "two": (22, 188, 2),
    "six": (22, 188, 6),
    "full": (22, 188, 38),
}


def samples(image):
    """Inputs are set before the weapon test. The step controls change only the managed schedule."""
    starts = dict(prefix(image, (22, 193)))
    samples = {}
    for key, (tick, seed, budget) in TRIALS.items():
        if key.endswith("-step"):
            samples[key] = samples[key.removesuffix("-step")]
            continue
        p = deepcopy(starts[tick])
        pcs, _, loot, kinds = hit(p, tick, seed, free=budget, fields=0 if key == "full" else 16)
        parts = fragments(p)
        visual = sum(p.byte(s) != 0 and p.byte(s + 10) == 2 for s in SMALL)
        if p.byte(BODY + 1) != 10 or 0x01AD8E not in pcs or any(pt != point(p, BODY) for _, pt, _, _ in parts):
            raise ValueError("Unexpected Slidame destruction or fragment origin")
        row = [tick, seed, budget, p.byte(BODY), int(0x01AE0A in pcs),
               p.byte(BODY + 39) & 0x7F, pcs.count(0x08E0F3), len(parts), len(loot), p.word(0x09D6), visual]
        for kind, (_, _, vx, up) in zip(kinds, parts, strict=True):
            row.extend((kind, vx, up))
        row.extend([0] * (3 * (5 - len(parts))))
        samples[key] = [row]
    return samples


def batch_rows(p, kinds):
    # $08:CB50 writes the high byte before $08:CB57 writes the low one, twice per fragment.
    updates = [(a & 0xFFFF, b) for a, b in p.writes if (a & 0xFFFF) in (0x09D6, 0x09D7)]
    if [a for a, _ in updates] != [0x09D7, 0x09D6] * (2 * len(kinds)):
        raise ValueError("Unexpected fragment draws")
    after = [updates[i][1] << 8 | updates[i + 1][1] for i in range(2, len(updates), 4)]
    return [[kind, *pt, vx, up, seed] for kind, (_, pt, vx, up), seed in zip(kinds, fragments(p), after, strict=True)]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameDefeat(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.receipt = json.loads((ROOT / "docs/enemies/native/slidame-encounter-source.json").read_text(encoding="utf-8"))

    def test_weapon_edges_damage_row_and_pool_boundaries(self):
        tick, state = next(prefix(self.image, (22,)))
        self.assertEqual(state.byte(BODY + 40), 3)
        table = 0x06F3A4
        self.assertEqual(state.byte(table + state.word(table + 2 * 3) + 1), 5)
        for shift, life, blocked, collision, lethal in (
                (-23, 1, 0, False, False), (-22, 1, 0, True, True), (22, 1, 0, True, True),
                (23, 1, 0, False, False), (0, 1, 1, False, False), (0, 5, 0, True, True),
                (0, 6, 0, True, False)):
            with self.subTest(shift=shift, life=life, blocked=blocked):
                p = deepcopy(state)
                p.put(BODY + 39, life)
                p.put(BODY + 0x30, blocked)
                actors, seed, loot, kinds = hit(p, tick, 188, shift=shift)
                self.assertEqual(0x08DA9B in actors, collision)
                self.assertEqual(0x01AD5E in actors, lethal)
                self.assertEqual(0x01AE0A in actors, not lethal)
                self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 39) & 0x7F), (10, 0) if lethal else (4, 1))
                self.assertEqual((seed, len(kinds), len(loot)), (702, 5, 1) if lethal else (188, 0, 0))

        for free in range(7):
            with self.subTest(free=free):
                p = deepcopy(state)
                actors, seed, loot, kinds = hit(p, tick, 188, free=free)
                self.assertEqual(actors.count(0x01B12B), 5)
                self.assertLess(actors.index(0x08E0F3), actors.index(0x01B12B))
                self.assertLess(max(i for i, pc in enumerate(actors) if pc == 0x01B12B), actors.index(0x01AD88))
                self.assertLess(actors.index(0x08DFFA), actors.index(0x08E03B))
                self.assertEqual(actors.count(0x08CB42), 1)
                self.assertEqual((seed, loot), (702, [(0x1518, 0x202, (6528, 630))]))
                self.assertEqual(kinds, [6, 6, 6, 7, 7][:max(0, free - 1)])
                self.assertEqual([p.trace[i - 1] for i, pc in enumerate(p.trace) if pc == 0x08CB42],
                                 [0x01F0C5, 0x01F0D2] * len(kinds))
                self.assertEqual(len(fragments(p)), len(kinds))
                self.assertEqual(p.byte(SMALL[2] + 10), 2 if free else 0)

        for seed, roll, result in ((187, 189, 0), (188, 190, 0x202), (229, 231, 0x202), (230, 232, 2)):
            with self.subTest(seed=seed):
                p = deepcopy(state)
                actors, draw, loot, _ = hit(p, tick, seed)
                self.assertEqual((draw & 255, p.word(FIELDS[0] + 10)), (roll, result))
                self.assertEqual((0x08E03B in actors, bool(loot)), (bool(result), bool(result)))
                q = deepcopy(state)
                actors, second, no_loot, _ = hit(q, tick, seed, fields=0)
                self.assertEqual((draw, no_loot, q.word(0x09D6)), (second, [], p.word(0x09D6)))
                self.assertEqual(0x00DA96 in actors, bool(result))

    def test_archived_fragment_boundaries_and_teardown(self):
        rising, moving = self.receipt["destructionObservation"]["scenarios"]
        for t, p in prefix(self.image, (22, 193, 298)):
            with self.subTest(hit=t):
                if t == 298:
                    self.check_near(p, t)
                    continue
                evidence = rising if t == 22 else moving
                self.assertEqual((51 + t) & 255, evidence["bodyHitLogicTick"])
                first = evidence["fragmentBatches"][0]
                # The archive supplies the seed at fragment initialization, after the item roll.
                actors, _, _, kinds = hit(p, t, 0, archive=first["seedBefore"])
                self.assertEqual(actors.count(0x08DFFA), 1)
                self.assertEqual(batch_rows(p, kinds), first["fragments"])
                self.assertEqual((p.word(BODY), p.byte(0x1F5E)), (0xA01, 1))
                if t == 22:
                    continue
                second = evidence["fragmentBatches"][1]
                frame = evidence["bodyHitFrame"]
                ticks = second["frame"] - frame
                commands = []
                for n in range(1, ticks + 1):
                    if n == ticks:
                        p.put(0x09D6, second["seedBefore"], 2)
                    calls, _ = visit(p, 51 + t + n)
                    commands.extend([frame + n] * calls.count(0x01E95D))
                    self.assertNotIn(0x08DFF5, calls)
                    self.assertEqual(calls.count(0x08E0F3), 2 if n == ticks else 0)
                a, b = evidence["common23"]["trailFrameRange"]
                self.assertEqual(commands, [n for n in range(a, b + 1) for _ in SIDES])
                self.assertEqual(batch_rows(p, [7, 7]), second["fragments"])

    def check_near(self, p, tick):
        near = self.receipt["damagedFieldObservation"]["near"]
        self.assertEqual((51 + tick) & 255, near["hitLogicTick"])
        actors, _, _, kinds = hit(p, tick, 0)
        self.assertEqual(kinds, [6, 6, 6])
        self.assertLess(actors.index(0x01AD8E), actors.index(0x01B194))
        frame = near["hitFrame"]
        burst, trails, updates = [], [], []
        for n in range(1, 13):
            pcs, maps = visit(p, 51 + tick + n)
            burst.extend([frame + n] * pcs.count(0x08E0F3))
            trails.extend([frame + n] * pcs.count(0x01E95D))
            if maps and frame + n > near["sideExplosionFrame"]:
                updates.extend([frame + n, x] for x in sorted({x for x, _, _ in maps}))
            if frame + n >= near["firstStationaryFrame"]:
                self.assertEqual([raw(p, s + 5) for s in FIELDS[:6]], near["finalFieldXRaw"])
        self.assertEqual(burst, [near["sideExplosionFrame"]] * 2)
        self.assertEqual(trails, [t for t in near["trailFrames"] for _ in SIDES])
        self.assertEqual(updates, near["postExplosionMapColumns"])
