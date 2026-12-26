"""X3 USA. Nightmare Police lethal hit, dialogue, destruction and retreat.

Time zero is an overlap on the first combat visit after the starting fill,
or a separately identified airborne visit. The weapon slot supplies the
column directly, with a common small box. Actor, terrain, scheduler and
request results are CPU observations. No asset or dialogue bytes are exported.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import Probe
from test_x3_bank01_pickups import foreground
from test_x3_banks3c_3f import PALETTE_PHASES
from test_x3_boss_defeat import BODY, advance, pack_first, player_visit
from test_x3_boot_tail import Retired
from test_x3_maoh_exit import MaohText


BIT, BYTE = 0x46, 0x47
ROOM = (5888, 1280)


def officer_retreats(image):
    """Return (actor, clock phase) -> rows from the result commit through retirement.

    i=0 is $05:A9B2 with $09CC low three bits equal to phase. Seed the
    positions reached on the stage-one terrain by the full tests. Each row
    is (signed room Y, step byte, amplitude word, outer selector, active).
    """
    traces = {}
    for actor, entry, x, y in ((BIT, 0x0792FF, 208, 151), (BYTE, 0x3CC86E, 192, 135)):
        for phase in range(8):
            p = Probe(image, db=6, d=BODY)
            for a, value in ((0x1E5D, ROOM[0]), (0x1E60, ROOM[1]), (BODY, 0x0401),
                             (BODY + 5, ROOM[0] + x), (BODY + 8, ROOM[1] + y)):
                p.put(a, value, 2)
            for a, value in ((BODY + 10, actor), (BODY + 18, 6), (BODY + 58, 6), (BODY + 61, 1),
                             (0x1FAE, 1), (0x1FB2, 1), (0x1F5F, 0x81)):
                p.put(a, value)
            rows = []
            for i in range(160):
                p.put(0x09CC, phase + i)
                p.put(0xEC, 0)
                p.run(entry, limit=3000)
                if i == 0 and 0x05A9B2 not in p.trace:
                    raise ValueError("Expected the retreat setup")
                rows.append((p.word(BODY + 8) - ROOM[1], p.byte(BODY + 57), p.word(BODY + 59),
                             p.byte(BODY + 58), p.byte(BODY)))
                if not p.byte(BODY):
                    break
            else:
                raise ValueError("Retreat did not release the slot")
            traces[actor, phase] = rows
    return traces


def ready(image, actor, *, observe=None):
    """Take the stage-one guaranteed count branch and supply the resource job as complete."""
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[1][2]
    marker, = [e for e in events if e.kind == 3 and e.selector == actor]
    cx, cy = ROOM
    if (marker.x, marker.y, marker.parameter) != (cx + 160, cy + 160, 0):
        raise ValueError("Unexpected room marker")
    p = foreground(image, 1, 1)
    for a, value in ((0x1E5D, cx), (0x1E60, cy), (BODY, 1), (BODY + 5, marker.x),
                     (BODY + 8, marker.y), (BODY + 10, actor), (0x09DD, cx + 64), (0x09E0, cy + 159),
                     (0x09F8, 0xB404), (0x09D8, 0x0201), (0x09FF, 16), (0xC1, 0x1313)):
        p.put(a, value, 2)
    p.put(0x1FB2, 5 if actor == BIT else 9)  # Suppress commands and select the repeat presentation.
    p.put(0xD2, 4)
    exclude = p.byte(0x06BC4D + 1)
    inventory = [i for i in range(0, 16, 2) if i + 1 != exclude]
    for offset in inventory[:4 if actor == BIT else 7]:
        p.put(0x1FBB + offset, 0x4020, 2)
    advance(p, 0)
    if (p.word(BODY), p.word(BODY + 2), p.byte(0x1FD9), p.byte(0x1F57)) != (
            1, 2, 1 if actor == BIT else 16, 26 if actor == BIT else 27):
        raise ValueError("Unexpected admission or damage row")
    p.put(BODY + 2, 4)
    for t in range(1, 301):
        p.put(0x1F38, 0)
        advance(p, t)
        if observe:
            observe(t, p)
        if p.byte(BODY + 1) == 2:
            if (t, p.byte(BODY + 39)) != (280 if actor == BIT else 273, 0xA0):
                raise ValueError("Unexpected fill completion")
            p.d = 0
            p.s = p.word(0x068067)
            p.put(0x66, p.word(0x06806D), 2)
            p.run(0x008016, stop=(0x008047,), limit=6000)
            return p
    raise ValueError("Body did not reach combat")


def contact(p, column, *, hp=1):
    """The shot carries a real column but shares one supplied pellet rectangle in every case."""
    for a, value in ((0x10D8, 0x0201), (0x10DD, p.word(BODY + 5)), (0x10E0, p.word(BODY + 8)),
                     (0x10F2, 0x0600), (0x10F8, 0xB7FB)):
        p.put(a, value, 2)
    p.put(BODY + 39, hp)
    p.put(0x0A7B, 0)
    p.put(0x10E2, column)
    p.put(0x10E9, 0x44)
    p.put(0x1F38, 0)
    advance(p, 0)


def officer_timeline(p, column):
    """Hit at t=0 and run through the dialogue, the selected worker and the final room signal.

    Supply an otherwise idle scheduler, the held mapped input $80 while printing,
    and the independently measured task-$20 status sequence after destruction.
    Only the window is run in the small pool. Later burst requests can exhaust it.
    """
    contact(p, column)
    if 0x04CF5C not in p.trace or p.byte(0x1F2F) != column or p.byte(BODY + 1) != 4:
        raise ValueError("Expected ordinary lethal hit with the supplied column")
    order = [pc for pc in p.trace if pc in (0x02D636, 0x04CB74, 0x04CF5C, 0x04B967, 0x04B94A, 0x04BCA2)]
    result = dict(order=order, attempts=[], moving=[], bursts=[], posted=[], anchors=[], images=[], controls=[],
                  decisions=[], windows=[], landings=[], submissions=[0], retreat=[])
    result["initial"] = (p.byte(BODY + 22), p.byte(BODY + 23) & 127, p.byte(BODY + 15),
                         p.byte(BODY + 19), p.byte(BODY + 61), pack_first(p))
    phases = dict(PALETTE_PHASES)
    t = 0

    def visit():
        nonlocal t
        t += 1
        if result["posted"]:
            age = t - result["posted"][0]
            if age in phases:
                p.put(0x58, phases[age])
        p.d = 0
        if p.word(0xA4):
            p.run(0x7E2239, stop=(0x7E22CC,), limit=5000)
        if p.byte(0x0A7B) & 128:
            result["controls"].append((t, p.byte(0x0A7B), player_visit(p)))
        p.put(0x1F38, 0)
        advance(p, t)
        if p.byte(0xEC):
            if p.byte(0xEC) != 1 or p.word(0x0800) != BODY:
                raise ValueError("Unexpected queue entry")
            result["submissions"].append(t)
        if 0x079334 in p.trace or 0x3CC894 in p.trace:
            result["anchors"].append((t, p.word(0x1F1F), p.byte(BODY + 57), p.byte(BODY + 23) & 127))
        if 0x0792E2 in p.trace:
            result["landings"].append((t, p.word(0x1F1F), p.word(BODY + 8) - ROOM[1],
                                       p.byte(BODY + 23) & 127, p.byte(BODY + 19)))
        if 0x02FCC8 in p.trace:
            result["attempts"].append((t, p.byte(0x181E)))
        if any(pc in p.trace for pc in (0x07939B, 0x3CC91E, 0x05A9B2)):
            result["decisions"].append((t, p.byte(0x1FD8)))
        if p.byte(BODY + 61) and p.byte(BODY + 58) in (8, 10):
            result["retreat"].append((p.word(BODY + 8) - ROOM[1], p.byte(BODY + 57), p.word(BODY + 59),
                                      p.byte(BODY + 58), p.byte(BODY)))
        if 0x3FE21B in p.trace:
            result["posted"].append(t)
        if 0x3FE303 in p.trace:
            result["moving"].append(t)
        if 0x3FE38F in p.trace:
            result["bursts"].append(t)
        for pc in (0x3FE1E5, 0x3FE23D, 0x3FE25F, 0x3FE28B):
            if pc in p.trace:
                result["images"].append((t, pc))
        if p.byte(0x1818) and p.byte(0x1822) == 0x2A:
            p.d = 0
            p.run(0x00DA16, stop=(0x00DA23,), limit=6000)
            for pc in (0x02FB10, 0x02FB21, 0x02FB52, 0x02FB9D):
                if pc in p.trace:
                    result["windows"].append((t, pc))

    while not p.byte(0x60) and t < 200:
        visit()
    if (p.word(0x60), p.word(0x62)) != (0x0101, 0xE624):
        raise ValueError("No active dialogue job")
    q = MaohText(p, 0, visit)
    q.run(0x0080FB, stop=Retired(q), limit=180000)
    result["text"] = (p.byte(0x1F46), q.admissions, q.trace.count(0x00E921), q.trace.count(0x00E78C), t)
    while p.byte(BODY) and t < 1200:
        visit()
    if p.byte(BODY):
        raise ValueError("Officer failed to retire")
    result["end"] = (t, p.byte(0x1F36), p.byte(0x1F5F) & 0x81, p.byte(0x1F2C), p.byte(0x0A7B))
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3OfficerDefeatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.start = {actor: ready(cls.image, actor) for actor in (BIT, BYTE)}

    def test_officer_arrivals_exercise_different_landing_services_and_the_same_old_zero_wait(self):
        for actor, landed, total, x, y in ((BIT, 64, 280, 208, 151), (BYTE, 57, 273, 192, 135)):
            visits = {}

            def sample(t, p):
                visits[t] = (p.byte(BODY + 3), p.trace.count(0x04B94A), 0x04B967 in p.trace,
                             p.byte(BODY + 19), p.byte(BODY + 57))

            p = ready(self.image, actor, observe=sample)
            self.assertEqual((len(visits), p.word(BODY + 5), p.word(BODY + 8)),
                             (total, ROOM[0] + x, ROOM[1] + y))
            self.assertEqual(visits[landed], (4, 2, False, 191, 30) if actor == BIT else (4, 1, True, 254, 30))
            self.assertEqual(visits[landed + 1], (6, 1, True, 254, 30))
            self.assertEqual(visits[landed + 31], (6, 1, False, 224, 0))
            self.assertEqual(visits[landed + 32], (10, 1, False, 223, 120))

    def test_weapon_result_preempts_same_visit_contact_and_equal_x_faces_right(self):
        for actor in (BIT, BYTE):
            for hp in (None, 1, 2):
                p = deepcopy(self.start[actor])
                p.put(0x09DD, p.word(BODY + 5), 2)
                p.put(0x09E0, p.word(BODY + 8), 2)
                p.put(BODY + 54, 0x7A)
                if hp is None:
                    p.put(BODY + 39, 2)
                    advance(p, 0)
                else:
                    contact(p, 0, hp=hp)
                self.assertEqual(0x04CB31 in p.trace, hp is None)
                self.assertEqual(p.byte(0x09FF), 0x8F if hp is None else 16)
                self.assertEqual(p.byte(0x0A7B), {None: 0x8E, 1: 0x9E, 2: 0}[hp])
                if actor == BYTE:
                    self.assertEqual(p.byte(BODY + 54), 1 if hp is None else 0x7A)
                if hp == 1:
                    advance(p, 1)
                    self.assertEqual((p.byte(BODY + 17) & 64, p.byte(0x0A41) & 64), (64, 0))
                if hp == 2:
                    self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 55)), (0x81, 60))

    def test_all_destructive_columns_through_the_hit_routine(self):
        for actor, classify, columns in ((BIT, 0x079187, {13, 22, 33, 9, 27, 15, 18}),
                                         (BYTE, 0x3CC6AB, {11, 20, 28, 14, 23})):
            p = Probe(self.image, db=6, d=BODY)
            for column in range(256):
                p.put(0x1F2F, column)
                p.run(classify)
                self.assertEqual(p.byte(BODY + 61), int(column not in columns))
            for column in sorted(columns):
                q = deepcopy(self.start[actor])
                contact(q, column)
                self.assertLess(q.trace.index(0x04CF03), q.trace.index(0x04CF5C))
                self.assertLess(q.trace.index(0x04CF5C), q.trace.index(classify))
                self.assertEqual((q.byte(0x1F2F), q.byte(BODY + 39), q.byte(BODY + 61)), (column, 128, 0))

    def check_post(self, r, post, result):
        self.assertEqual(r["decisions"], [(post - 62, result)])
        self.assertEqual(r["posted"], [post])
        self.assertEqual(r["controls"], [(1, 158, 0x041E), (post - 60, 152, 24), (post, 158, 0x041E)])
        self.assertEqual(r["images"], [(post - 61, 0x3FE1E5), (post + 489, 0x3FE23D),
                                       (post + 521, 0x3FE25F), (post + 581, 0x3FE28B)])
        self.assertEqual(r["submissions"], list(range(post + 489)))
        self.assertEqual(r["moving"], list(range((post + 4) & ~3, post + 247, 4)))
        self.assertEqual((len(r["bursts"]), r["bursts"][0], r["bursts"][-1]), (43, post + 1, post + 487))
        self.assertEqual(r["end"], (post + 611, 0, 0, 0, 128))
        self.assertFalse(r["retreat"])

    def test_destruction_posts_after_different_dialogue_lengths_and_waits_an_extra_thirty(self):
        for actor, column in ((BIT, 13), (BYTE, 11)):
            r = officer_timeline(deepcopy(self.start[actor]), column)
            if actor == BIT:
                self.assertEqual(r["order"], [0x04B967, 0x02D636, 0x04CB74, 0x04CF5C, 0x04B94A])
                self.assertEqual(r["initial"], (0x8A, 0, 0, 7, 0, 0x11B6E8))
                self.assertEqual(r["anchors"], [(1, 0, 29, 0)])
                self.assertEqual(r["attempts"], [(30, 58)])
                self.assertEqual(r["windows"], [(121, 0x02FB10), (266, 0x02FB21),
                                                (315, 0x02FB52), (316, 0x02FB9D)])
                self.assertEqual(r["text"], (58, 145, 105, 2, 265))
                self.check_post(r, 379, 3)
            else:
                self.assertEqual(r["order"], [0x04B967, 0x04CB74, 0x04CF5C, 0x04B967,
                                              0x02D636, 0x04B94A, 0x04BCA2])
                self.assertEqual(r["initial"], (0xAD, 0, 128, 254, 0, 0x129EA7))
                self.assertEqual(r["anchors"], [(1, 0, 30, 0)])
                self.assertEqual(r["attempts"], [(31, 55)])
                self.assertEqual(r["windows"], [(122, 0x02FB10), (314, 0x02FB21),
                                                (363, 0x02FB52), (364, 0x02FB9D)])
                self.assertEqual(r["text"], (55, 192, 148, 2, 313))
                self.check_post(r, 427, 12)

    def test_bit_airborne_hit_delays_the_first_decrement_and_excludes_column_eighteen(self):
        p = deepcopy(self.start[BIT])
        # Let the first throw, recovery and jump run. Leave spawned shots inactive
        # in their own pass. Use the same starting pose for the two shot columns.
        for t in range(56):
            p.put(0x1F38, 0)
            advance(p, t)
        self.assertEqual((p.byte(BODY + 47), p.word(BODY + 8) - ROOM[1], p.byte(BODY + 7)), (1, 104, 0))
        other = deepcopy(p)
        other.put(0x1F2F, 0xAA)
        contact(other, 18)
        self.assertIn(0x04CB9E, other.trace)
        self.assertEqual((other.byte(BODY + 1), other.byte(BODY + 39), other.byte(0x1F2F)), (2, 1, 0xAA))
        r = officer_timeline(p, 13)
        self.assertEqual(r["initial"], (0x8A, 1, 0, 6, 0, 0x11B715))
        self.assertEqual(r["landings"], [(21, BODY, 151, 1, 7)])
        self.assertEqual(r["anchors"], [(22, 0, 29, 0)])
        self.assertEqual(r["attempts"], [(51, 58)])
        self.assertEqual(r["text"], (58, 145, 105, 2, 286))
        self.check_post(r, 400, 3)

    def test_retreat_unsigned_threshold_equality_and_step_byte_wrap(self):
        for top, y, outcome in ((1280, 1231, 10), (1280, 1232, 8), (1280, 1233, 8),
                                (0, 0xFFCF, 8), (1, 0xFFD0, 10)):
            p = Probe(self.image, db=6, d=BODY)
            p.put(0x1E60, top, 2)
            p.put(BODY + 28, y + 1, 2)
            p.put(BODY + 57, 128)
            p.put(BODY + 58, 8)
            p.put(BODY + 59, 1, 2)
            p.put(0x09CC, 0)
            p.run(0x05A9CB)
            self.assertEqual((p.word(BODY + 8), p.byte(BODY + 57), p.byte(BODY + 58)), (y, 0, outcome))

    def test_exhaustion_commits_after_the_global_window_sign_clears_without_a_retry(self):
        for actor, column, request, wanted in ((BIT, 13, 30, 3), (BIT, 0, 30, 1),
                                                (BYTE, 11, 31, 12), (BYTE, 0, 31, 4)):
            p = deepcopy(self.start[actor])
            contact(p, column)
            for a in range(0x1818, 0x1D18, 32):
                p.put(a, 1)
            p.put(0x1F3F, 0x81)
            for t in range(1, request + 1):
                advance(p, t)
                self.assertEqual(0x02FCC8 in p.trace, t == request)
            self.assertNotIn(0x02FCCE, p.trace)
            self.assertEqual((p.byte(0x1F3F), p.byte(BODY + 58)), (128, 4))
            p.put(0x1818, 0, 2)
            advance(p, request + 1)
            self.assertEqual((p.byte(BODY + 58), p.byte(0x1FD8)), (4, 0))
            p.put(0x1F3F, 0)
            advance(p, request + 2)
            self.assertEqual((p.byte(BODY + 58), p.byte(0x1FD8)), (6, 0))
            advance(p, request + 3)
            self.assertEqual((p.byte(BODY + 58), p.byte(0x1FD8), p.word(0x1818)), (8, wanted, 0))

    def test_retreat_no_palette_task_and_all_eight_global_clock_phases(self):
        traces = officer_retreats(self.image)
        for actor in (BIT, BYTE):
            r = officer_timeline(deepcopy(self.start[actor]), 0)
            if actor == BIT:
                phase, at, outcome, retire = 0, 352, 1, 430
                self.assertEqual(r["text"], (57, 180, 142, 2, 300))
                self.assertEqual(r["windows"], [(121, 0x02FB10), (301, 0x02FB21),
                                                (350, 0x02FB52), (351, 0x02FB9D)])
            else:
                phase, at, outcome, retire = 3, 331, 4, 404
                self.assertEqual(r["text"], (54, 158, 120, 2, 279))
                self.assertEqual(r["windows"], [(122, 0x02FB10), (280, 0x02FB21),
                                                (329, 0x02FB52), (330, 0x02FB9D)])
            self.assertEqual(r["decisions"], [(at, outcome)])
            self.assertEqual(r["end"], (retire, 0, 0, 0, 128))
            self.assertEqual(r["retreat"], traces[actor, phase])
            self.assertFalse(r["posted"] or r["moving"] or r["bursts"] or r["images"])
            floor = 151 if actor == BIT else 135
            for phase in range(8):
                rows = traces[actor, phase]
                reached = (46 if actor == BIT else 44) - phase
                self.assertEqual(len(rows), reached + 33)
                self.assertEqual(rows[0], (floor, 1, 1, 8, 1))
                amplitude = 1
                for i in range(1, reached + 1):
                    step = 1 << ((i + phase) // 8)
                    if (i + phase) & 1:
                        amplitude += step
                        y = floor + amplitude
                    else:
                        y = floor - amplitude
                    self.assertEqual(rows[i], (y, step, amplitude, 10 if i == reached else 8, 1))
                self.assertLess(rows[reached][0], -48)
                self.assertEqual(rows[reached + 1:], [(rows[reached][0], left, amplitude, 10, int(left != 0))
                                                      for left in reversed(range(32))])


if __name__ == "__main__":
    unittest.main()
