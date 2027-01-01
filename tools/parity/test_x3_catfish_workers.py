"""P04. X3 Catfish staging grants, 32 worker interruptions and ten retirements."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scenes import CLIMB, HEART, NEONS, load_scene
from native_x3_catfish_scheduler import WAIT, TaskProbe, replay_tasks
from native_x3_frost_post import Trace
from native_x3_catfish_workers import WORKERS


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class GrantTrace(list):
    """Count the two yields and the worker exit, omitting the decompression itself."""

    def __init__(self, p):
        super().__init__()
        self.p = p
        self.loader = self.release = None

    def append(self, pc):
        super().append(pc)
        p = self.p
        if pc == 0x815A and p.byte(0xA0) == 0x60:
            if p.s != 0x2BF or p.byte(0x90) != 3 or p.byte(0xF5):
                raise AssertionError("Unexpected staging release")
            self.release = Trace(p)
        if self.release is not None:
            self.release.append(pc)
        if pc == 0x998C and p.byte(0x40):
            self.loader = Trace(p)
        if self.loader is None:
            return
        if pc in (0x8159, 0xB730) and p.byte(0xA0) == 0x60:
            visit = self.loader.start
            p.grant = (visit[0x8131], self.loader.elapsed, pc, p.s)
            if p.byte(0x9CE) or p.byte(0x90) != 3:
                raise AssertionError("The staging worker must follow the post clear")
            self.loader = None
        elif pc == WAIT:
            self.loader = None
        else:
            self.loader.append(pc)


class WorkerClock(TaskProbe):
    """Keep both stacks live through the actual NMI and player restart."""

    def admit(self, pad, pc):
        self.after_release = None
        if getattr(self.trace, "release", None) is None:
            return super().admit(pad, pc)
        self.trace = Trace(self)
        handler, transfers, resume = self.resume(pad, pc)
        if self.pc != 0x9987 or self.s != 0x13D or resume != (562 if pc == WAIT else 584):
            raise AssertionError("Unexpected player resume after an idle poll")
        self.after_release = (handler, len(transfers), sum(size for _, _, size in transfers), resume)
        return self.pc

    def step(self, pc, vector):
        self.grant = None
        self.trace = GrantTrace(self)
        super().step(pc, vector)
        release = self.trace.release
        if release is not None and (self.pc != WAIT or self.s != 0x2FF or self.byte(0x90) or self.byte(0x9CE) or
                                    release.start[0x80FB] != 276 or release.elapsed != 358):
            raise AssertionError("Unexpected scheduler wait after a worker")

    def continue_at(self, pad, vector, t):
        self.after_release = None
        task, logic = self.byte(0x9CB), self.byte(0x9CC)
        self.trace = Trace(self)
        pc = super().continue_at(pad, vector, t)
        handler, transfers = self.handler_work()
        self.run(pc, stop=(0x9987,), limit=20000)
        visit = self.trace.start
        # BIT sees the pending post. The saved player stack is restored
        # before the waiting loader. $09CC advances later inside the player.
        if (visit[0x8108] - visit[0x8189] != 472 or self.trace.elapsed - visit[0x8108] != 514 or
                self.s != 0x13D or self.word(0x94) != 0x2B5 or self.word(0x90) != 0x0102 or
                self.byte(0x30) != 3 or self.byte(0xA0) != 0 or self.byte(0x9CE) != 0xFF or
                self.byte(0x9CB) != (task + 1) & 255 or self.byte(0x9CC) != logic):
            raise AssertionError(f"Unexpected worker return at {t}")
        self.post = (handler, len(transfers), sum(size for _, _, size in transfers), self.trace.elapsed)
        self.trace = []
        return self.pc


class Measurements(unittest.TestCase):
    def test_worker_intervals_and_earlier_memory_samples(self):
        counts = {name: (len(rows), sum(v.sample_pc is not None for v in rows.values()))
                  for name, rows in WORKERS.items()}
        self.assertEqual(counts, {CLIMB: (6, 2), HEART: (11, 4), NEONS: (15, 6)})
        self.assertEqual(WORKERS[HEART][322].caller, 0xB764)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class WorkerIntervals(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def run_workers(self, name, spans):
        scene = load_scene(ROOT, name)
        vectors = WORKERS[name]
        covered, work, grants, releases = [], [], [], []
        for first, last, destination in spans:
            previous = scene.sample(first - 1)
            task, logic = previous[0x09CB], previous[0x09CC]
            for t, p in replay_tasks(self.image, scene, first, last, vectors, prepare=WorkerClock):
                if p.grant:
                    grants.append(p.grant)
                if p.after_release:
                    releases.append(p.after_release)
                if t in vectors:
                    work.append(p.post)
                self.assertEqual(((p.byte(0x09CB) - task) & 255, (p.byte(0x09CC) - logic) & 255), (1, 1))
                task, logic = p.byte(0x09CB), p.byte(0x09CC)
                if t + 1 in vectors:
                    covered.append(t + 1)
                    self.assertEqual((p.byte(0x40), p.byte(0x90), p.byte(0xA0), p.byte(0xF5)),
                                     (2, 3, 0x60, 1))
                    self.assertEqual((p.byte(0x09CE), p.word(0x7FD000)), (0, 0x2000))
                    v = vectors[t + 1]
                    self.assertEqual(p.pc, v.sample_pc or v.pc)
                else:
                    self.assertEqual(p.pc, WAIT)
                if name == HEART and t == 305:
                    self.assertEqual((p.pc, p.byte(0xFD)), (0x00B779, 0x80))
                if name == HEART and t == 321:
                    self.assertEqual((p.pc, p.s, p.word(p.s + 1), p.byte(0xFE)), (0x00818E, 0x2BA, 0xB764, 0))
                if name == NEONS and t == 441:
                    self.assertEqual((p.pc, p.s), (0x00B762, 0x2BC))
            self.assertEqual((p.word(0xF9), p.byte(0x40), p.byte(0x90), p.byte(0xF5)), (destination, 0, 0, 0))
        first, next_record = {CLIMB: (1, 2), HEART: (1, 2), NEONS: (2, 2)}[name]
        self.assertCountEqual(grants, [(3804, 4082, 0xB730, 0x2BF)] * first +
                              [(3450, 3728, 0xB730, 0x2BF)] * next_record +
                              [(2600, 2928, 0x8159, 0x2BA)] * len(vectors))
        self.assertEqual(len(releases), first + next_record)
        idle = {CLIMB: (22890, 4, 1728, 1730), HEART: (25348, 8, 3072, 1730),
                NEONS: (34410, 12, 4512, 2292)}
        self.assertEqual(tuple(map(sum, zip(*releases))), idle[name])
        self.assertEqual(covered, list(vectors))
        expected = {CLIMB: (64392, 33, 6976, 14098), HEART: (102922, 40, 12992, 24550),
                    NEONS: (153944, 73, 17024, 36394)}
        self.assertEqual(len(work), len(vectors))
        self.assertEqual(tuple(map(sum, zip(*work))), expected[name])

    def test_climb_loads_the_group_that_publishes_the_gravity_platform(self):
        self.run_workers(CLIMB, [(526, 541, 0x0A20)])

    def test_heart_tank_returns_to_set_two(self):
        self.run_workers(HEART, [(304, 327, 0x1200)])

    def test_neons_first_loads_two_then_three(self):
        self.run_workers(NEONS, [(388, 458, 0x1200), (617, 624, 0x0180)])

    def test_heart_tank_updates_the_meter_then_admits_a_wall_request(self):
        scene = load_scene(ROOT, HEART)
        for t, p in replay_tasks(self.image, scene, 177, 212, {}):
            if t == 195:
                self.assertEqual(p.trace.count(0x01EA26), 7)
                self.assertEqual(p.byte(0x09FF), 20)
            if t == 209:
                self.assertIn(0x04A78A, p.trace)
                self.assertEqual((p.word(0x09DA), p.byte(0x09FF)), (0x10, 22))


if __name__ == "__main__":
    unittest.main()
