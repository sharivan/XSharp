"""X3 USA Hell Crusher projectile capacity, distinct from the link effect pool.

Use the two loaded stage 07 layers with the same controlled idle expiry as the
drill-links test. Run the projectile, enemy and effect sweeps in that order.
An occupied word with zero status reserves a slot without executing a fake ID.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x3_hell_crusher import effect_vacancies, load_room


BODY, ARM, TRACKS = 0x0D18, 0x0D58, 0x0D98
SIGNAL, SIDE, TOP = 0x7FCD91, 0x7FCDC0, 0x7FCDC2
SLOTS = range(0x1318, 0x1518, 64)


def ready_room(image):
    p = load_room(image)
    for _ in range(167):
        p.run(0x00DCC0, limit=8000)
    p.put(0x0D51, 1)
    p.put(0x1E89, 0)
    effect_vacancies(p, 40)
    for a in SLOTS:
        p.put(a, 0x0100, 2)
    return p


def projectile_pass(p, tick):
    p.put(0x09CB, tick)
    p.put(0x09CC, tick)
    p.put(0x09D3, 0)
    p.run(0x00DC59, limit=4500)


def actor_passes(p, tick):
    p.run(0x00DCC0, limit=8000)
    visits = p.trace.count(0x3CA8E1)
    if visits > 1:
        raise AssertionError("Multiple launch requests on a single sweep")
    success = 0x3CA8E9 in p.trace
    wait = 0x3CA312 in p.trace or 0x3CA47A in p.trace
    p.run(0x00DB07, limit=9000)
    return dict(visit=tick, attempts=visits, created=success, waiting=wait, signal=p.byte(SIGNAL),
                side=p.word(SIDE), top=p.word(TOP), last=p.word(SLOTS[-1]),
                body=state(p, BODY), arm=state(p, ARM), tracks=p.byte(TRACKS + 3))


def state(p, a):
    """Return action, step, idle counter, marker, pose timer, image, cursor and subpixel X,Y."""
    return (p.byte(a + 3), p.byte(a + 53), p.byte(a + 57), p.byte(a + 15), p.byte(a + 19),
            p.byte(a + 23) & 127, p.word(a + 20),
            p.word(a + 5) * 256 + p.byte(a + 4), p.word(a + 8) * 256 + p.byte(a + 7))


def drill_capacity(image, inspect=None):
    """Map (failed launch visit, unlock visit or zero) to post-sweep states.

    Visits begin at idle expiry. The raised-arm case leaves one slot available
    for the earlier vertical launch. The optional inspect callback receives a
    disposable snapshot just before the enemy pass on the failed request.
    """
    ready = ready_room(image)
    results = {}
    for launch, player_y in ((20, 1415), (34, 1350), (136, 1350)):
        p = deepcopy(ready)
        p.put(0x09E0, player_y, 2)
        if launch == 136:
            p.put(SLOTS[0], 0, 2)
        prefix = []
        for tick in range(1, launch + 1):
            projectile_pass(p, tick)
            if tick == launch and inspect is not None:
                inspect(deepcopy(p), launch)
            prefix.append(actor_passes(p, tick))
        # In the raised-arm case, continue until the next idle. The original
        # vertical slot is released by its own controller during this sequence.
        for unlock in ((0,) if launch == 136 else (0, launch + 1)):
            branch = deepcopy(p)
            rows = prefix.copy()
            for tick in range(launch + 1, 617 if launch == 136 else 641):
                if tick == unlock:
                    branch.put(SLOTS[-1], 0, 2)
                projectile_pass(branch, tick)
                rows.append(actor_passes(branch, tick))
            results[launch, unlock] = rows
    return results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3DrillCapacityTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def check_launch(self, p, launch):
        vertical = int(launch == 34)
        actor = BODY if vertical else ARM
        resume = 0x3CA301 if vertical else 0x3CA468
        for pc, status, x, ix in ((0x3CA8E7, 0x21, 0x1518, 16), (resume, 0x31, 0x18, 8)):
            q = deepcopy(p)
            q.run(0x00DCC0, stop=(pc,), limit=8000)
            self.assertEqual((q.pc, q.d, q.db, q.m, q.ix, q.a, q.x, q.y, q.p),
                             (pc, actor, 6, 8, ix, 0x1501, x, vertical, status))
            self.assertEqual((q.trace.count(0x02D8E3), q.byte(actor + 15)), (8, 1))
            self.assertEqual(0x3CA937 in q.trace, pc == resume)
            self.assertNotIn(0x3CA8E9, q.trace)
            # The earlier body pass refreshes the existing vertical palette on 136.
            writes = [(a, v) for a, v in q.writes if 0x1318 <= (a & 65535) < 0x1518 or SIDE <= a <= TOP + 1]
            self.assertEqual(writes, [(0x061329, 0x29)] if launch == 136 else [])
        # Free the very last slot on the request itself as a positive control.
        p.put(SLOTS[-1], 0, 2)
        p.run(0x00DCC0, limit=8000)
        self.assertEqual(p.trace.count(0x02D8E3), 8)
        self.assertIn(0x3CA8E9, p.trace)
        self.assertEqual((p.word(TOP if vertical else SIDE), p.word(0x14D8), p.word(0x14E2),
                          p.word(0x1516), p.byte(0x1500)), (0x14D8, 1, 0x2F + vertical * 512, BODY, 3))
        self.assertEqual((p.word(0x14DD), p.word(0x14E0)),
                         {20: (4222, 1435), 34: (4220, 1374), 136: (4222, 1372)}[launch])

    def test_full_projectile_bank_no_retry_and_raised_arm_exception(self):
        groups = drill_capacity(self.image, self.check_launch)
        self.assertEqual(set(groups), {(20, 0), (20, 21), (34, 0), (34, 35), (136, 0)})
        for (launch, unlock), rows in groups.items():
            vertical = launch == 34
            raised = launch == 136
            with self.subTest(launch=launch, unlock=unlock):
                self.assertEqual(len(rows), 616 if raised else 640)
                self.assertEqual([(r["visit"], r["created"]) for r in rows if r["attempts"]],
                                 ([(34, True)] if raised else []) + [(launch, False)])
                self.assertEqual([r["visit"] for r in rows if r["last"] == 0],
                                 list(range(unlock, 641)) if unlock else [])
                owner = "body" if vertical else "arm"
                self.assertEqual([r[owner][3:7] for r in rows[launch - 2:launch + 1]],
                                 [(1, 1, 9, 0xAF05), (128, 3, 9, 0xAF08), (128, 254, 10, 0xAF0D)]
                                 if vertical else
                                 [(1, 1, 15, 0xAF45), (128, 5, 15, 0xAF48), (128, 254, 16, 0xAF4D)])
                for r in rows[launch:]:
                    t = r["visit"]
                    self.assertEqual((r["side"], r["top"]), (0, 0x1318 if raised and t < 583 else 0))
                    self.assertEqual(r[owner][:4], (8 if vertical else 2, 2, 0, 128))
                    self.assertEqual(r[owner][4:7], (254, 10, 0xAF0D) if vertical else
                                     (255 - (t - launch) % 255, 16, 0xAF4D))
                    self.assertEqual(r["waiting"], t >= launch + 2)
                    if raised:
                        self.assertEqual(r["arm"][7:], (4237 * 256, 1361 * 256))
                        self.assertEqual(r["signal"], 3 if t < 459 else 5 if t < 583 else 4)
                    else:
                        self.assertEqual(r["signal"], 0 if vertical else 1)
                        self.assertEqual(r["body"][:3], (8, 2, 0) if vertical else (6, 0, 0))
                        self.assertEqual(r["body"][7:], (4239 * 256 + 64, 1424 * 256))
                        self.assertEqual(r["arm"][7:], (4237 * 256, 1424 * 256))
                        self.assertEqual(r["tracks"], 0)
        for launch in (20, 34):
            for blocked, freed in zip(groups[launch, 0], groups[launch, launch + 1], strict=True):
                self.assertEqual(blocked, {**freed, "last": 0x0100})
        raised = groups[136, 0]
        self.assertEqual([(r["visit"], *r["body"][:2]) for j, r in enumerate(raised)
                          if j == 0 or r["body"][:2] != raised[j - 1]["body"][:2]],
                         [(1, 8, 0), (35, 8, 2), (63, 8, 4), (117, 8, 6), (460, 8, 8),
                          (514, 8, 10), (583, 8, 12), (616, 0, 0)])
        self.assertEqual((raised[135]["body"][7:], raised[135]["arm"][7:]),
                         ((4239 * 256 + 64, 1360 * 256 + 224), (4237 * 256, 1361 * 256)))

    def test_drill_marker_rows_have_one_visit_and_wait_rows_loop_to_themselves(self):
        p = Probe(self.image, db=6)
        index = 0x3F8000 + 3 * 0xB5
        base = p.word(index) | (p.byte(index + 2) << 16)
        self.assertEqual(base, 0x3FAEC6)
        for launch, offset, marker, delay, image in ((1, 24, 0x3FAF05, 3, 9), (6, 9, 0x3FAF45, 5, 15)):
            first = base + p.word(base + 2 * launch)
            wait = base + p.word(base + 2 * (launch + 1))
            self.assertEqual((first + offset, wait), (marker, marker + 8))
            self.assertEqual([(p.byte(a), p.byte(a + 1), p.byte(a + 2)) for a in (marker, marker + 3, wait)],
                             [(1, 1, image), (delay, 128, image), (255, 128, image + 1)])
            self.assertEqual((marker + 6 + p.word(marker + 6)) & 65535, first & 65535)
            self.assertEqual((wait + 3 + p.word(wait + 3)) & 65535, wait & 65535)

    def test_failed_request_preserves_both_links_with_active_or_reserved_slots(self):
        for axis in (0, 1):
            for word in (1, 0x0100, 0x241):
                p = Probe(self.image, db=6, d=BODY if axis else ARM, y=axis, p=N | V | Z)
                for slot in SLOTS:
                    p.put(slot, word, 2)
                p.put(SIDE, 0x1358, 2)
                p.put(TOP, 0x1318, 2)
                p.put(SIGNAL, 5)
                p.run(0x3CA8E1)
                self.assertEqual((p.a, p.x, p.y, p.p & (N | V | Z | C), p.m, p.ix),
                                 (0x1501, 0x18, axis, C, 8, 8))
                self.assertEqual((p.word(SIDE), p.word(TOP), p.byte(SIGNAL)), (0x1358, 0x1318, 5))
                self.assertEqual((p.trace.count(0x02D8E3), p.trace[-2:]), (8, [0x3CA937, 0x3CA939]))
                self.assertFalse(any((a & 65535) >= 0x0200 for a, _ in p.writes))


if __name__ == "__main__":
    unittest.main()
