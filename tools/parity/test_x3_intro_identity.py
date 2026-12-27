"""X3 USA intro actor $62, fixed record $0CC8 and character handoff.

Run with --complete to include the longer scene starting at the placement.
The usual tests exercise the handoff and the loader in shorter controls.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_placements as placements
from native_probe import Probe
from test_x3_bank01_pickups import foreground
from test_x3_bank03_successors import FIXED, drain, geometry, setup_jobs
from test_x3_boot_tail import Retired
from test_x3_maoh_exit import MaohText


PLAYER = 0x09D8
ACTOR = 0x0D18


class TaskCalls:
    """Enforce real JSR/JSL return words and nesting separately for each stack."""

    def __init__(self, cpu):
        self.cpu = cpu
        self.frames = {0x10: [], 0x60: []}
        self.resumes = []

    def current(self):
        task = self.cpu.byte(0xA0)
        if task not in self.frames:
            raise ValueError(f"Unexpected running slot {task:02X}")
        return self.frames[task]

    def __bool__(self):
        return any(self.frames.values())

    def append(self, frame):
        cpu = self.cpu
        _, sp = frame
        task = cpu.byte(0xA0)
        base = cpu.word(0x36 + task)
        if not base - 64 <= sp < base:
            raise ValueError("Call outside the task stack")
        self.current().append((frame, cpu.pc))

    def pop(self):
        cpu = self.cpu
        if not self.current():
            raise ValueError("Return without a call in the running task")
        frame, expected = self.current().pop()
        name, sp = frame
        low = (cpu.word(sp + 1) + 1) & 65535
        bank = cpu.byte(sp + 3) if name == "RTL" else cpu.pc >> 16
        if sp != cpu.s or bank << 16 | low != expected:
            raise ValueError("Invalid return in the running task")
        if cpu.trace[-1] == 0x008159:
            self.resumes.append((cpu.byte(0xA0), expected))
        return frame


class LoaderGrants(MaohText):
    """Supply the high bit on designated $8189 reads, idle otherwise.

    Number the resource reader's BITs starting at one. Grants to the scheduler
    remain independent of that status. A yield runs the real save and resume
    code with the resource reader and the loader on separate stacks.
    """

    def __init__(self, owner, between, interrupt_at=()):
        super().__init__(owner, 4096, between)
        self.isolated = 0x10
        self.interrupt_at = frozenset(interrupt_at)
        self.polls = 0
        self.pauses = []

    def _call_stack(self):
        self.calls = TaskCalls(self)
        return self.calls

    def byte(self, addr):
        if self.pc == 0x00818C and addr & 65535 == 0x09CE:
            self.polls += 1
            if self.polls in self.interrupt_at:
                self.pauses.append((self.polls, self.admissions, self.byte(0xA0), self.byte(0x98),
                                    self.word(0xFB), self.s))
                return 0x80
            return 0
        return super().byte(addr)


class TaskStop(Retired):
    """Check saved P before PLY and PLX, then compare S, X and Y at RTS."""

    def __init__(self, task):
        super().__init__(task)
        self.saved = {}

    def __contains__(self, pc):
        p = self.task
        if pc in (0x008162, 0x00818F):
            slot = p.byte(0xA0)
            if slot in self.saved:
                raise ValueError("Task yielded twice without resuming")
            self.saved[slot] = (p.p, p.s, p.x, p.y)
        elif pc == 0x008157:
            if p.p != self.saved[p.byte(0xA0)][0]:
                raise ValueError("Task resumed with a different status")
        elif pc == 0x008159:
            if (p.s, p.x, p.y) != self.saved.pop(p.byte(0xA0))[1:]:
                raise ValueError("Task restored the wrong stack or indexes")
        return super().__contains__(pc)


def run_job(p, slot, between, pauses=()):
    job = (LoaderGrants(p, between, pauses) if slot == 16 else
           MaohText(p, 0 if slot == 48 else 4096, between))
    job.isolated = slot
    boundary = TaskStop(job) if slot == 16 else Retired(job)
    job.run(0x0080FB, stop=boundary, limit=320000)
    if job.s != p.word(0x36 + slot) or job.pc != 0x00811B:
        raise ValueError("Unexpected task exit")
    if slot == 16 and (job.calls or boundary.saved):
        raise ValueError("Outstanding return in a retired task")
    return job



# One private no-input BSNESv115+ NTSC run. Poll indexes count $00:8187
# during the resource job. The payload and emulated state are not required.
PAUSES = (80, 170, 264, 362, 449, 539, 626, 720, 815, 910, 1005, 1102, 1197, 1290, 1382, 1479, 1567)
REMAINING = (6130, 5727, 5352, 5000, 4599, 4169, 3718, 3347, 3029, 2631, 2256, 1911, 1566, 1149, 767, 422, 10)


def at_intro(image):
    """Admit stage 00 placement #37 then seed approach X, camera and HP."""
    p = foreground(image, 0, 0)
    setup_jobs(p)
    p.run(0x00DD75, limit=50000)
    e = placements.decode_directory(image, placements.DIRECTORIES["X3"])[0][2][37]
    for a, v in ((0x1E5D, 4128), (0x1E7A, 4127), (0x1E60, 1536), (0x1E7C, 1536)):
        p.put(a, v, 2)
    p.run(0x00DE3A, limit=5000)
    if ((e.kind, e.selector, e.x, e.y) != (3, 98, 4400, 1696) or
            (*geometry(p, ACTOR), p.word(ACTOR + 10)) != (4400, 1696, 98)):
        raise ValueError("Expected the stage 00 actor")
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 4288, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1536, 2)
    for a, value in ((0x09DD, 4352), (0x09E0, 1711), (0x09FA, 4352), (0x09FC, 1711),
                     (0x09D6, 0x8A95), (0x09F8, 0xB404), (0x0A37, 0xFA80), (0x7EFFC0, 0x8040)):
        p.put(a, value, 2)
    for a, value in ((0x1F18, 2), (0x1F22, 8), (0x1FD2, 16), (0x09FF, 16), (0x09D8, 1),
                     (0x09D9, 2), (0x09F6, 64), (0x0A03, 4), (0x7EFFC2, 0x20)):
        p.put(a, value)
    p.d = PLAYER
    p.run(0x04A63C)
    p.a = 0x50
    p.run(0x04B8F4)
    p.d = 0
    return p


def intro_passes(p, pauses=()):
    """Visit $00:D957 once before and between scheduler grants.

    Tick zero is the first actor pass. Assume readiness when the scheduler
    scans, bit 7 held for text, released for the two subsequent jobs. Only the
    supplied BIT boundaries interrupt the resource reader. The stage actor
    following the release is stopped at its command tail before port I/O.
    """
    t = -1
    initial_logic = p.byte(0x09CC)
    jobs, transitions, events, writes, heights = [], [], [], [], []
    statuses, kinematics = [], []
    reader = None
    previous = None
    watched = (0x03AAE9, 0x03AB59, 0x03AB8D, 0x03ABBB, 0x03ABDA, 0x03ABF2,
               0x03AC26, 0x03AC2D, 0x3FE4A1, 0x03AC57, 0x03AC7C, 0x04B900,
               0x03ACB6, 0x03ACCE, 0x03ACDC, 0x03ACF5, 0x08B972)
    first = set()

    def advance():
        nonlocal t, previous
        t += 1
        if t > 1900:
            raise ValueError("Expected intro release")
        drain(p, initial_logic + t)
        stop = (0x0084BC,) if p.byte(FIXED + 2) == 0x20 else ()
        p.run(0x00D957, stop=stop, limit=22000)
        state = p.byte(ACTOR + 2), p.word(FIXED), p.byte(FIXED + 2), p.word(0x09DA)
        seen = set(p.trace)
        if state != previous:
            transitions.append((t, *state, *geometry(p, PLAYER), *geometry(p, FIXED), p.byte(0x09DF)))
            previous = state
        for pc in watched:
            if pc in seen and pc not in first:
                events.append((t, pc))
                first.add(pc)
        if 0x03AC57 in seen:
            writes.extend((addr & 65535, v) for addr, v in p.writes if (addr & 65535) in
                          (0x1FFF, 0x09DA, 0x09DB, 0x1FD2, 0x09FF, 0x1F22, 0x0A7B))
        if p.byte(0x1FFF) & 2:
            kinematics.append((t, p.byte(0x09DC), p.byte(0x09DF), p.word(0x09F2),
                               p.word(0x09F4), p.byte(0x09F6)))
            heights.append((t, *geometry(p, PLAYER), p.byte(0x09DF), p.word(0x09DA),
                            p.byte(0x0A03), p.byte(0x40), p.byte(0x50), p.byte(0x1F18)))
        if p.pc == 0x0084BC and (not {0x03ACF5, 0x08B972} <= seen or
                                p.trace.index(0x03ACF5) >= p.trace.index(0x08B972)):
            raise ValueError("Expected the command after the fixed slot release")

    def after_tasks():
        if p.byte(0x1FFF) & 2:
            statuses.append((t, p.byte(0x40), p.byte(0x50)))

    def next_grant():
        after_tasks()
        advance()

    while True:
        advance()
        if p.byte(0x1FFF) & 2 and not p.byte(FIXED):
            after_tasks()
            break
        for slot in (0x10, 0x20, 0x30):
            if p.byte(0x30 + slot):
                start = t
                target = p.word(0x32 + slot)
                q = run_job(p, slot, next_grant, pauses)
                if slot == 0x10:
                    reader = loader_record(q)
                jobs.append((start, t, slot, target, q.admissions))
        after_tasks()
    return dict(transitions=transitions, events=events, jobs=jobs, writes=writes,
                heights=heights, reader=reader, statuses=statuses, kinematics=kinematics)


def loader_record(q):
    return dict(entries=q.admissions, polls=q.polls, pauses=q.pauses, resumes=q.calls.resumes,
                counts=tuple(q.trace.count(pc) for pc in (0x00B762, 0x00B7DD, 0x00818F)),
                tail=tuple(q.word(a) for a in (0x98, 0xFB, 0xF9, 0xF5, 0x46, 0x96)))


def handoff_start(image, fraction=0xC2, *, patch=True):
    """Step $18 with the measured player and owner fields before the switch.

    Use the $03:AC67 values at frame 16242 in the no-input reference run.
    Earlier stage logic, the parent's active pass and other actors are absent.
    Camera limits, previous player coordinates and player pointer are fixtures.
    """
    p = foreground(image, 0, 0)
    setup_jobs(p)
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 4384, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1536, 2)
    for a, v in ((0x09DD, 4415), (0x09E0, 1711), (0x09FA, 4415), (0x09FC, 1711),
                 (0x09D6, 15525), (0x09F8, 0xB404), (0x0A37, 0xFA80), (0x09DA, 0x0866),
                 (0x09F2, 0x0178), (0x0A88, 4416), (FIXED, 0x0201), (FIXED + 2, 0x0018),
                 (FIXED + 5, 4673), (FIXED + 8, 1661), (0x1E7C, 1539)):
        p.put(a, v, 2)
    for a, v in ((0x1F45, 1), (0x1F4F, 2), (0x1F1D, 2), (0x1F18, 2), (0x1F22, 4),
                 (0x0A54, 1), (0x1FD2, 16), (0x09FF, 16), (FIXED + 10, 1), (0x09D8, 0),
                 (0x1F23, 4), (0x1FB2, 1), (0x1FB5, 1), (0x0A3D, 4), (0x0A3F, 3),
                 (0x09CB, 41), (0x09CC, 141),
                 (0x09D9, 2), (0x09DC, 5), (0x0A03, 4), (0x09DF, fraction)):
        p.put(a, v)
    if patch:
        # The subroutine under $3F:E4A1 writes the use-site patch for actor $20.
        # Supply its original constructor position without ticking that actor.
        p.d = ACTOR
        p.put(ACTOR + 5, 4464, 2)
        p.put(ACTOR + 8, 1542, 2)
        p.run(0x3FE5C8, limit=3000)
        p.d = 0
    return p


def reached_collision(image, *, full=False):
    """Synthetic prior collision. Count the specific fixed owner only."""
    p = Probe(image, db=6)
    setup_jobs(p)
    p.d = FIXED
    for a, value in ((0x1E5D, 4384), (0x1E60, 1536), (FIXED, 0x0201), (FIXED + 2, 4),
                     (FIXED + 5, 4415), (FIXED + 8, 1711), (FIXED + 30, ACTOR),
                     (FIXED + 63, 0x1818), (0x1818, 1), (0x181A, 0x011E)):
        p.put(a, value, 2)
    for a, value in ((ACTOR + 2, 12), (FIXED + 60, 120), (FIXED + 61, 1),
                     (FIXED + 62, 1), (FIXED + 67, 3), (0x1822, 16)):
        p.put(a, value)
    if full:
        for slot in range(0x1838, 0x1D18, 32):
            p.put(slot, 1)
    return p


def visit_fixed(p, stop=()):
    p.d = FIXED
    p._status(p.p | 0x30)
    p.run(0x03A822, stop=stop, limit=4000)


def posted_request(image):
    p = Probe(image, db=6)
    setup_jobs(p)
    p.d = FIXED
    p.put(0x1F18, 2)
    p.run(0x03ACB6)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class IdentityTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_reversed_returns_in_same_task_are_rejected_during_yield(self):
        class Inverted(TaskCalls):
            def pop(self):
                if self.cpu.trace[-1] == 0x008159:
                    # At the first loader resume the worker remains suspended.
                    # Swap the two loader frames, leaving the other stack intact.
                    stack = self.current()
                    stack[-2:] = reversed(stack[-2:])
                return super().pop()

        class Broken(LoaderGrants):
            def _call_stack(self):
                self.calls = Inverted(self)
                return self.calls

        p = posted_request(self.image)
        job = Broken(p, lambda: drain(p, 0), (1,))
        with self.assertRaisesRegex(ValueError, "Invalid return in the running task"):
            job.run(0x0080FB, stop=TaskStop(job), limit=2000)
        self.assertEqual((job.trace[-1], job.byte(0xA0)), (0x008159, 0x10))
        self.assertEqual(job.calls.frames[0x60][-1][1], 0x00B765)
        self.assertEqual(job.calls.frames[0x10][-1][1], 0x00B295)

    def test_uninterrupted_read_retires_after_three_loader_grants(self):
        p = posted_request(self.image)
        self.assertEqual((p.word(0x40), p.word(0x42), p.byte(0x1F18)), (0x0101, 0xB1FC, 15))
        q = run_job(p, 0x10, lambda: drain(p, 0))
        self.assertEqual(loader_record(q), dict(
            entries=3, polls=1567, pauses=[], resumes=[(0x10, 0x00B295)] * 2,
            counts=(392, 1175, 0), tail=(0x81, 0, 6496, 0, 0x017F, 0x02BF)))
        self.assertEqual((p.byte(0x40), p.byte(0x90), q.s), (0, 0, 0x017F))

    def test_post_collision_two_effects_script_wait_and_exit(self):
        p = reached_collision(self.image)
        # The first timer expires at 120. Hold the text window for five more
        # visits, then clear only its sign latch. Neither effect gets a pass.
        states = []
        old = None
        for tick in range(496):
            if tick == 125:
                p.put(0x1F3F, 0)
            visit_fixed(p)
            action = p.byte(FIXED + 2)
            if action != old:
                states.append((tick, action, p.byte(FIXED + 60), *geometry(p, FIXED)))
                old = action
            if tick <= 408:
                self.assertEqual(p.byte(0x181B), 1 ^ ((tick + 1) // 3 & 1))
            if tick == 119:
                self.assertIn(0x02FCB1, p.trace)
                self.assertEqual((p.byte(0x1F3F), p.byte(0x1842), p.byte(0x183E)), (128, 42, 49))
            elif 120 <= tick < 125:
                self.assertNotIn(0x02D859, p.trace)
            elif tick == 125:
                self.assertEqual((p.word(FIXED + 65), p.byte(0x1858)), (0x1858, 1))
                self.assertEqual((p.word(0x185A), p.word(0x1862), p.word(0x1864)), (0x1E1E, 0x1A10, 0x0D06))
                self.assertEqual((*geometry(p, 0x1858), p.word(0x1872), p.word(0x1874)), (4640, 1600, 0xFC00, 0xFF00))
            elif tick in (181, 182, 204):
                self.assertEqual((*geometry(p, 0x1858), p.word(0x1872)), {
                    181: (4416, 1656, 0xFC00), 182: (4412, 1657, 0), 204: (4412, 1679, 0)}[tick])
            elif tick == 264:
                self.assertEqual((p.byte(0x1F22), p.byte(FIXED + 61), p.byte(0x1863)), (4, 0, 128))
                self.assertEqual((p.word(FIXED + 26), p.word(FIXED + 28)), (768, 512))
            if tick in (385, 409, 410, 495):
                x, y = geometry(p, FIXED)
                self.assertEqual((geometry(p, 0x1818), geometry(p, 0x1858)), ((x, y), (x, y - 32)))
        self.assertEqual(states, [
            (0, 4, 119, 4415, 1711), (119, 6, 0, 4415, 1711), (125, 8, 0, 4415, 1711),
            (204, 10, 60, 4415, 1711), (264, 12, 120, 4415, 1711), (384, 14, 0, 4415, 1711),
            (409, 16, 0, 4415, 1661), (495, 18, 180, 4673, 1661)])
        self.assertEqual((p.byte(ACTOR + 2), p.byte(FIXED + 62), p.byte(FIXED + 14)), (14, 0, 0))
        self.assertEqual([v for a, v in p.writes if a & 65535 == ACTOR + 2], [13, 14])

    def test_second_effect_pool_exhaustion_leaves_stale_target(self):
        p = reached_collision(self.image, full=True)
        p.put(FIXED + 2, 6)
        p.put(FIXED + 65, 0x1918, 2)
        visit_fixed(p)
        self.assertEqual((p.byte(FIXED + 2), p.word(FIXED + 65)), (8, 0x1918))
        self.assertEqual(p.trace.count(0x02D85E), 40)
        self.assertNotIn(0x03AB52, p.trace)
        visit_fixed(p, stop=(0x03AB62,))
        self.assertEqual((p.d, p.pc, p.m, p.ix), (0x1918, 0x03AB62, 16, 8))
        self.assertNotIn(0x02D859, p.trace)

    def test_owner_handoff_before_the_player_pass_and_two_independent_gates(self):
        for mode in (0, 64):
            for flags in (0, 16):
                with self.subTest(mode=mode, flags=flags):
                    p = Probe(self.image, db=6)
                    setup_jobs(p)
                    for a, v in ((0x0CD3, mode), (0x0A7D, flags), (0x1FFF, 68), (0x09DF, 119),
                                 (0x09FF, 13), (0x1F1D, 1), (0x0A54, 1), (0x1F4F, 2),
                                 (0x1F22, 8), (0x0A03, 53), (FIXED + 2, 24)):
                        p.put(a, v)
                    p.put(FIXED, 0x0201, 2)
                    visit_fixed(p)
                    self.assertEqual((p.m, p.ix, p.d, p.byte(FIXED + 2)), (8, 8, FIXED, 2 if mode else 26))
                    self.assertEqual((p.byte(0x1FFF), p.byte(0x0A8E)), (70, 2))
                    self.assertEqual((p.word(0x09DA), *geometry(p, PLAYER), p.byte(0x09DF)), (4, 4464, 1504, 119))
                    self.assertEqual((p.word(0x09F8), p.byte(0x0A03), p.byte(0x0A7D)),
                                     (0xB40E, 49, 48 if flags else 0))
                    self.assertEqual([p.byte(a) for a in (0x1FD2, 0x09FF, 0x1F22, 0x09E6, 0x1F1D, 0x0A54, 0x1F4F)],
                                     [28, 28, 0, 1, 0, 0, 1])
                    self.assertEqual([v for a, v in p.writes if a & 65535 == 0x0A7B],
                                     ([] if mode else [128]) + ([] if flags else [158]))

    def test_loader_gate_then_sixty_ticks_and_floor_required(self):
        p = Probe(self.image, db=6)
        setup_jobs(p)
        p.put(FIXED, 0x0201, 2)
        p.put(FIXED + 2, 0x1C)
        p.put(FIXED + 60, 60)
        p.put(FIXED + 67, 6)
        for busy in (1, 2, 3, 128):
            p.put(0x40, busy)
            visit_fixed(p)
            self.assertEqual((p.byte(FIXED + 2), p.byte(FIXED + 60), p.byte(0x1F19)), (0x1C, 60, 0))
            self.assertNotIn(0x00B5A5, p.trace)
        p.put(0x40, 0)
        visit_fixed(p)
        self.assertEqual((p.byte(FIXED + 2), p.byte(0x1F19), p.word(0x52)), (0x1E, 1, 0xB5CC))
        for _ in range(60):
            visit_fixed(p)
        self.assertEqual((p.byte(FIXED + 2), p.byte(FIXED + 60)), (0x20, 0))
        p.put(0x1F45, 2)
        p.put(0x1F4F, 3)
        p.put(0x0A03, 0xFB)
        visit_fixed(p)
        self.assertNotIn(0x04D1EF, p.trace)
        self.assertEqual((p.byte(FIXED), p.byte(0x1F45), p.byte(0x1F4F)), (1, 2, 3))
        p.put(0x0A03, 0xFF)
        visit_fixed(p)
        self.assertIn(0x04D1EF, p.trace)
        self.assertEqual((p.byte(FIXED), p.byte(0x1F45), p.byte(0x1F4F)), (0, 1, 2))
        self.assertEqual((p.byte(0x1F18), p.byte(0x1F19), p.byte(0x50)), (6, 0, 1))

    def test_handoff_and_seventeen_resource_yields_in_the_actor_loop(self):
        p = handoff_start(self.image)
        self.assertEqual([p.byte(a) for a in (0x09D8, 0x09D9, 0x1F1D, 0x1F22, 0x1F23, 0x1F45, 0x1F4F)],
                         [0, 2, 2, 4, 4, 1, 2])
        self.assertEqual((geometry(p, FIXED), p.word(0x0A37)), ((4673, 1661), 0xFA80))
        result = intro_passes(p, PAUSES)
        self.assertEqual(result["jobs"], [(1, 20, 16, 0xB1FC, 20), (21, 28, 32, 0xB5CC, 8)])
        loader = result["reader"]
        self.assertEqual((loader["entries"], loader["polls"], loader["counts"]), (20, 1567, (392, 1175, 17)))
        self.assertEqual(loader["tail"], (0x81, 0, 6496, 0, 0x017F, 0x02BF))
        self.assertEqual(loader["pauses"], [
            (poll, i, 0x60, 0x81, remaining, 0x02BA)
            for i, (poll, remaining) in enumerate(zip(PAUSES, REMAINING), 1)])
        self.assertEqual(loader["resumes"][::2][:-1], [(0x10, 0x00B295)] * 17)
        self.assertEqual(loader["resumes"][-2:], [(0x10, 0x00B295)] * 2)
        self.assertEqual([pc for task, pc in loader["resumes"] if task == 0x60],
                         [0x00B765 if i in (4, 5, 12, 14, 15) else 0x00B7E0 for i in range(1, 18)])
        self.assertEqual(result["statuses"], [(t, 2 if 1 <= t < 20 else 0, 2 if 21 <= t < 28 else 0)
                                              for t in range(83)])
        self.assertEqual(result["writes"], [
            (0x1FFF, 2), (0x09DA, 4), (0x09DB, 0), (0x1FD2, 28), (0x09FF, 28),
            (0x1F22, 0), (0x0A7B, 128), (0x0A7B, 158), (0x09DA, 30), (0x09DB, 0),
            (0x0A7B, 0), (0x09DB, 2)])
        self.assertEqual(result["kinematics"][:3],
                         [(0, 5, 0xC2, 0, 0, 64), (1, 5, 2, 0, 0xFFC0, 64), (2, 5, 0x82, 0, 0xFF80, 64)])
        self.assertEqual([row[2] for row in result["heights"][:5]], [1520, 1521, 1521, 1522, 1523])
        self.assertEqual([row[2] for row in result["heights"] if row[0] in (19, 20, 21, 27, 28)],
                         [1568, 1573, 1578, 1612, 1618])
        self.assertEqual([row[0] for row in result["heights"] if row[5] & 4], list(range(42, 83)))
        self.assertEqual([(t, x, action, route) for t, x, y, f, action, cc, loader, job, route in result["heights"]],
                         [(t, 4464, 0x021E if t < 43 else 0x041E if t < 82 else 0x0200,
                           15 if 1 <= t < 82 else 2) for t in range(83)])
        self.assertEqual((p.word(0x09E0), p.byte(0x1FFF), p.byte(0x09FF)), (1703, 2, 28))
        self.assertEqual((p.byte(FIXED), p.byte(0x1F45), p.byte(0x1F4F), p.byte(0x1F19)), (0, 0, 0, 0))

    def test_intact_ceiling_is_not_the_same_entry(self):
        p = handoff_start(self.image, patch=False)
        for t in (0, 1):
            drain(p, t)
            p.run(0x00D957, limit=22000)
        self.assertEqual((*geometry(p, PLAYER), p.byte(0x0A03), p.byte(0x09DF)), (4464, 1527, 4, 2))


def complete_intro(image):
    """Long independent control with zero starting fraction and no $8189 interruptions."""
    p = at_intro(image)
    result = intro_passes(p)
    check = unittest.TestCase()
    check.assertEqual(result["jobs"], [(213, 279, 48, 0xE624, 67), (630, 905, 48, 0xE624, 276),
                                       (1667, 1669, 16, 0xB1FC, 3), (1670, 1677, 32, 0xB5CC, 8)])
    check.assertEqual([(t, pc) for t, pc in result["events"] if pc != 0x04B900], [
        (419, 0x03AAE9), (957, 0x03AB59), (1036, 0x03AB8D), (1096, 0x03ABBB),
        (1216, 0x03ABDA), (1241, 0x03ABF2), (1326, 0x03AC26), (1507, 0x03AC2D),
        (1597, 0x3FE4A1), (1666, 0x03AC57), (1666, 0x03AC7C), (1667, 0x03ACB6),
        (1670, 0x03ACCE), (1731, 0x03ACDC), (1731, 0x03ACF5), (1731, 0x08B972)])
    check.assertEqual([row for row in result["transitions"] if row[0] in (46, 398, 418, 1326, 1666, 1731)], [
        (46, 2, 0, 0, 0x0866, 4415, 1711, 0, 0, 0),
        (398, 10, 513, 0, 0x0866, 4415, 1711, 0, 0, 0),
        (418, 10, 513, 4, 0x0866, 4415, 1711, 4415, 1711, 0),
        (1326, 16, 513, 18, 0x0866, 4415, 1711, 4673, 1661, 0),
        (1666, 18, 513, 26, 0x021E, 4464, 1520, 4673, 1661, 0),
        (1731, 4, 512, 32, 0x0200, 4464, 1703, 4673, 1661, 64)])
    check.assertEqual((p.pc, p.byte(0x1FFF), p.byte(0x09FF), p.byte(0x1F18)), (0x0084BC, 2, 28, 2))
    return result


if __name__ == "__main__":
    if sys.argv[1:] == ["--complete"]:
        run = complete_intro(load_game("X3"))
        print(f"Verified {run['heights'][-1][0] + 1} actor visits and {len(run['jobs'])} jobs.")
    else:
        unittest.main()
