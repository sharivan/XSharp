"""Thunder Slimer handoff from the Spark Mandrill background controller."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_checkpoints as checkpoints
import test_x1_bomb_slot_order as actions
import test_x1_plant_pages as pages
import test_x1_stage_admission as stage
from native_probe import M, X
from test_x1_bee_capacity import Reads


A, P = pages.A, pages.P
STOP = actions.salvo.STOP
END = 300
COLUMNS = ("visit", "playerX", "cameraBefore", "cameraAfter", "topBefore", "topAfter",
           "bodyX", "bodyY", "bgX", "bgY", "bgVisible", "contactEnabled")
BOX = [(0x849C4E, 0x86C4CD), (0x849C59, 0x86C4CE),
       (0x849C80, 0x86C4CB), (0x849C80, 0x86C4CC)]
BOTH_AXES = BOX + [(0x849CCE, 0x86C4CC), (0x849CCE, 0x86C4CD)]


def _check(cond, msg):
    if not cond:
        raise ValueError(msg)


def _select(p, slot):
    p.d = slot
    p.p |= M | X
    p.x &= 255
    p.y &= 255


def pending(image):
    """Drive marker 40 to hold before admitting marker 41 in a second controlled column."""
    p, markers = pages.plant(image)
    for _, screen in pages.transition(p, markers):
        pass
    _check((len(screen.requests), p.byte(0x1E89), p.byte(0x1F27), p.word(0xB8), p.word(0xBA)) ==
           (136, 12, 0, 256, 1024), "Missing first controller's hold")
    _check(stage._right(p, markers, 2848, 768, 2976) == [(41, A)], "Wrong actor admission")
    _check((p.word(A), p.word(A+5), p.word(A+8), p.word(A+10), p.word(A+32)) ==
           (1, 3126, 929, 3, 0), "Wrong pending actor")
    # Use the limits of this corridor. This is a supplied transition
    # between markers. The shaft traversal and intervening triggers are omitted.
    records, _ = checkpoints.resolve(image, checkpoints.LAYOUTS["X1"])
    cp = next(r for r in records if r["stage"] == 6 and r["index"] == 1)
    _check(cp["limits"] == [2816, 5376, 768, 768], "Unexpected corridor limits")
    for i, value in enumerate(cp["limits"]):
        p.put(0x1E56+i*2, value, 2)
    _select(p, P)
    p.p &= ~M
    p.run(0x818208, stop=(0x818220,))
    _select(p, 0)
    p.run(0x80DDF1, stop=STOP, limit=12000)
    _check(p.pc == 0x80DE28 and p.s == 0x1FF, "Unexpected camera state")
    # Outage suppresses the independent spark emitter. Seed only this
    # controller input, without inferring a different layout from progress.
    p.put(0x1F90, 0x40)
    p.put(0xBA6, 0x1234, 2)
    actions._player(p, image, 2976, 945)
    return p


def _right(p):
    _check(actions._action(p, 0x100) not in STOP, "Unexpected player boundary")


def _tick(p, t):
    _select(p, 0)
    stage._clear_lists(p)
    p.put(0xB9C, t & 255)
    p.run(0x809A96, hooks={0x81812E: _right}, stop=(0x809AA0, *STOP), limit=75000)
    _check((p.pc, p.s, p.db) == (0x809AA0, 0x1FF, 0x86), f"Unexpected scheduler exit at {t}")


def _signed(v):
    return (v ^ 32768) - 32768


def slimer_trace(image, *, save=()):
    """Follow the controller, camera, queued anchor and post-camera background together."""
    p = pending(image)
    result, forks = [], {}
    facts = dict(stores=[], hits=[], moves=[], captures=[], writes=[], mapSteps=[], phases=[], late=[], exits=[])
    previous = None
    write = p._write

    def record(address, value, bits):
        pc = p.trace[-1]
        if address & 65535 == A+32:
            _check(p.d == A and bits == 16, "Contact store outside actor context")
            facts["stores"].append((t, pc, value, bits))
        if pc == 0x84B40E:
            facts["captures"].append((t, value, p.word(A+5), p.word(A+8),
                                      p.word(A+18), p.word(A+20), p.word(0x1E4D), p.word(0x1E50)))
        if pc in (0x80D56E, 0x80D57C):
            facts["writes"].append((t, pc, _signed(value), p.word(0x1F2E), p.word(0x1E4D),
                                    p.word(0x1E50), p.word(A+5), p.word(A+8)))
        write(address, value, bits)

    for t in range(1, END+1):
        cam, top, earlier = p.word(0x1E4D), p.word(0x1E50), p.word(A+5)
        p._write = record
        try:
            with Reads(p, 0x86C4CB, 0x86C4E3) as reads:
                _tick(p, t)
        finally:
            del p._write
        boxes = [(pc, a) for pc, a in reads if 0x849C0E <= pc < 0x849D07]
        tables = [(pc, a) for pc, a in reads if pc in (0x84AF04, 0x84B6F0)]
        if boxes:
            facts["hits"].append((t, boxes))
        if tables:
            facts["moves"].append((t, tables))
        phase = tuple(p.byte(A+i) for i in (1, 2, 3))
        if phase != previous:
            facts["phases"].append((t, phase))
            previous = phase
        if 0x848000 in p.trace:
            facts["mapSteps"].append((t, p.byte(A+22)))
        if 0x88EBFF in p.trace:
            facts["exits"].append(t)
        if 0x84B40E in p.trace:
            sites = (0x84B40E, 0x849B03, 0x80DDF1, 0x80D55D, 0x80D57F, 0x80DEF1)
            order = [p.trace.index(pc) for pc in sites]
            _check(order == sorted(order) and p.word(0x1F2E) == 0, "Unexpected anchor order")
            if p.word(A+5) != earlier:
                facts["late"].append((t, earlier, p.word(A+5), _signed(p.word(0xB8))))
        _check(p.word(P+8) == 943, f"Unexpected vertical player motion at {t}")
        result.append([t, p.word(P+5), cam, p.word(0x1E4D), top, p.word(0x1E50),
                       p.word(A+5), p.word(A+8),
                       _signed(p.word(0xB8)), _signed(p.word(0xBA)), int(bool(p.byte(0xC0) & 2)),
                       int(bool(p.byte(A+38)))])
        if t in save:
            forks[t] = deepcopy(p)
    return result, facts, forks


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SlimerAnchor(unittest.TestCase):
    def test_actor_store_and_anchor_after_background_transition(self):
        rows, facts, forks = slimer_trace(asm.load_game("X1"), save=(25, 26, 91, 139, 140, 163, 164, 288))
        self.assertEqual(facts["mapSteps"], [(1, 4), (9, 5), (17, 6), (140, 0), (148, 1), (156, 2)])
        self.assertEqual(facts["phases"], [
            (1, (0, 2, 0)), (25, (0, 4, 0)), (26, (2, 0, 0)),
            (91, (2, 0, 2)), (140, (2, 0, 4)), (164, (2, 6, 0)), (165, (2, 6, 4)),
            (197, (2, 6, 6)), (257, (2, 6, 8)), (287, (2, 6, 10)),
        ])
        self.assertEqual(facts["exits"], [91])
        self.assertEqual(rows[90][1:4], [3104, 2975, 2976])
        self.assertEqual(rows[138][2:4], [3070, 3072])
        self.assertEqual([r[0] for r in rows if r[5] != 768], [197, 198, 199, 204, 205, 206, 207])
        self.assertTrue(all(r[1] == 3104 for r in rows[90:164]))
        self.assertEqual([forks[t].word(0x1E56) for t in (91, 139, 140)], [2978, 3072, 3072])
        self.assertEqual([forks[91].word(i) for i in (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)],
                         [3072, 3072, 768, 768])
        self.assertIn(0x84B217, forks[91].trace)
        self.assertIn(0x84B253, forks[164].trace)
        self.assertEqual([forks[t].byte(A+48) for t in (26, 163, 164)], [2, 2, 0])
        self.assertEqual(forks[25].word(A+32), 0)
        self.assertEqual(facts["stores"], [(26, 0x84AEF3, 0xC4CB, 16)])
        self.assertEqual(facts["moves"], [(26, [(0x84AF04, i) for i in range(0x86C4D5, 0x86C4DC)])])
        self.assertEqual(facts["hits"], [(t, BOTH_AXES if 209 <= t <= 255 else BOX)
                                         for t in range(26, END+1)])
        self.assertEqual([rows[t-1][1] for t in (208, 209, 255, 256)], [3164, 3166, 3233, 3235])
        self.assertEqual(rows[24], [25, 3007, 2878, 2879, 768, 768, 3126, 929, 256, 1024, 1, 0])
        self.assertEqual(rows[25], [26, 3009, 2879, 2881, 768, 768, 3200, 832, -247, 1048, 1, 1])
        self.assertEqual(facts["late"][1:], [(t, t+2912, t+2913, 231-t) for t in range(288, END+1)])
        self.assertLess(forks[288].trace.index(0x84B136), forks[288].trace.index(0x84B40E))

        # The writer runs before the camera and the consumer runs after it.
        captures, writes = [], []
        for t, _, x0, x1, y0, y1, bx, by, sx, sy, visible, damage in rows:
            self.assertEqual((visible, damage), (1, int(t >= 26)))
            if t < 26:
                self.assertEqual((sx, sy), (256, 1024))
                continue
            self.assertEqual((sx, sy), (x1 + 72 - bx, y1 + 1112 - by))
            captures.append((t, A, bx, by, 72, 1112, x0, y0))
            writes.extend([(t, 0x80D56E, sx, A, x1, y1, bx, by), (t, 0x80D57C, sy, A, x1, y1, bx, by)])
        self.assertEqual(facts["captures"], captures)
        self.assertEqual(facts["writes"], writes)

        # Fork immediately before the first word store. Alter only the player
        # center to demonstrate an accepted contact using the unmodified box.
        p = deepcopy(forks[25])
        _select(p, A)
        p.put(P+5, 3200, 2)
        p.put(P+8, 832, 2)
        with Reads(p, 0x86C4CB, 0x86C4D5) as hits:
            p.run(0x80D546, stop=STOP, limit=35000)
        self.assertEqual(p.pc, 0x849D07)
        self.assertEqual((p.word(A+32), p.byte(A+38), p.byte(A+48)), (0xC4CB, 5, 2))
        self.assertEqual((p.word(0x1EAA), p.word(0x1EAC), p.word(0x1F2E)), (256, 1024, A))
        self.assertEqual([p.byte(0xAA1+i) for i in range(7)], [p.byte(0x86C4D5+i) for i in range(7)])
        pcs = (0x84AEF3, 0x84AF04, 0x849FE6, 0x84B40E, 0x8492BB, 0x849B03, 0x849B1F, 0x849C80, 0x849CCE)
        order = [p.trace.index(pc) for pc in pcs]
        self.assertEqual(order, sorted(order))
        self.assertEqual([(pc, a) for pc, a in hits if pc >= 0x849C0E], BOTH_AXES)
        self.assertEqual({a for pc, a in hits if pc < 0x849C0E}, set(range(0x86C4D0, 0x86C4D5)))

        # A streaming transition and a non-hold mode each independently block
        # publication. Neither blocks the body initialization or the box read.
        for address, value, branch in ((0x1F27, 6, 0x84B3F6), (0x1E89, 2, 0x84B3FD)):
            p = deepcopy(forks[25])
            _select(p, A)
            p.put(address, value)
            with Reads(p, 0x86C4CB, 0x86C4CF) as hits:
                p.run(0x80D546, stop=STOP, limit=35000)
            self.assertEqual((p.pc, p.word(A+32), p.word(0x1F2E)), (0x80F9DA, 0xC4CB, 0))
            self.assertIn(branch, p.trace)
            self.assertNotIn(0x84B40E, p.trace)
            self.assertEqual(hits, BOX)


if __name__ == "__main__":
    unittest.main()
