"""X3 action $50 and its second shot. The stage runs branch only on held input.

The occupancy controls add records on one visit. They do not claim that the
natural stage path generates nine simultaneous records.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_stage01_checkpoint import load_stage, ready
from test_x3_foreground_band import step


D = 0x09D8
SLOTS = range(0x10D8, 0x1318, 64)
SECOND = 0x049CA6


def _start(image):
    p = load_stage(image, 1)
    p.put(0x7EFFC0, 0x8040, 2)
    p.put(0x7EFFC2, 0x20)
    ready(p)
    p.run(0x008016, stop=(0x008047,), limit=7500)
    p.run(0x008590)
    p.run(0x0085C5)
    for t in range(40):
        step(p, t, 0)
    p.put(0x1FD1, 2)
    return p


def _snapshot(p, t, origin, raw):
    a = p.byte(D + 2)
    s = next((s for s in SLOTS if p.byte(s) and p.byte(s + 10) == 1), None)
    v = p.word(D + 28)
    x = p.word(D + 5)
    return dict(t=t - origin, visit=t, raw=raw, x=x * 256 + p.byte(D + 4),
                y=p.word(D + 8) * 256 + p.byte(D + 7), vy=65536 - v if v >= 32768 else -v,
                first=p.byte(D + 142), second=p.byte(D + 143),
                action=a, step=p.byte(D + 3), mode=a if a in (76, 80) else 0,
                flags=p.byte(D + 15), script=p.word(D + 20), remaining=p.byte(D + 19),
                commit=p.byte(D + 165), resume=p.byte(D + 144), lock=p.byte(D + 126),
                next=p.byte(D + 135), contact=p.byte(D + 43), prior=p.byte(D + 94),
                count=p.byte(D + 53), request=p.byte(D + 89), live=int(s is not None),
                emitted=int(SECOND in p.trace), slot=s or 0, pose=p.byte(s + 60) if s else 0,
                shotX=p.word(s + 5) if s else 0, shotY=p.word(s + 8) if s else 0,
                finish=int(0x049B0F in p.trace), land=int(0x049A30 in p.trace))


def secondary_runs(image):
    """Charge on the first stage 01 restart. Jump in the tunnel or just beyond it.

    A second stock of one remains when these inputs diverge. The returned
    snapshot is the unmodified low-ceiling state just before the fire visit.
    """
    base = _start(image)
    for t in range(40, 221):
        step(base, t, 0x4000 if t <= 180 else 0)
        if t == 180 and (base.byte(D + 87), base.byte(D + 88), base.word(D + 142)) != (140, 8, 257):
            raise ValueError("First 141 held inputs did not prepare both tiers")
        if t == 188 and [base.byte(s + 10) for s in SLOTS if base.byte(s)] != [29] * 4:
            raise ValueError("Expected the first $1D family")
    runs = {}
    before = None
    for room, origin, press in (("tunnel", 220, 5), ("open", 420, 13)):
        p = deepcopy(base)
        for t in range(221, origin + 1):
            step(p, t, 256 if t <= 410 else 0)
        if (p.word(D + 2), p.word(D + 8), p.word(D + 142)) != (512, 1439, 256):
            raise ValueError("Expected an idle X with one second stock")
        records = []
        for i in range(1, 47):
            t = origin + i
            raw = 0x8000 | (0x4000 if i == press else 0)
            step(p, t, raw)
            if t == 232:
                before = deepcopy(p)
            records.append(_snapshot(p, t, origin, raw))
        runs[room] = records
    return runs, before


def _capacity(before, vacancies, *, inactive=False):
    p = deepcopy(before)
    for s in SLOTS:
        if p.word(s) or s in vacancies:
            continue
        if inactive:
            # The scanner reads a word. The later walker reads the low byte.
            p.put(s + 1, 2)
        else:
            # Duplicate the last active $1D member for one controlled pass.
            for offset in range(64):
                p.put(s + offset, before.byte(0x1198 + offset))
            p.put(D + 53, p.byte(D + 53) + 1)
    step(p, 233, 0x8000)
    return p


def _widths(p, site):
    return {(i.m, i.x) for i in p.executed.values() if i.bus == site}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class SecondaryAirShot(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")


    def test_charge_to_second_marker_landing_or_air_exit_and_capacity_forks(self):
        runs, before = secondary_runs(self.image)
        for room, t, s, x, y in (("tunnel", 233, 0x11D8, 2904, 1430), ("open", 441, 0x10D8, 3178, 1382)):
            rows = {a["visit"]: a for a in runs[room]}
            self.assertEqual([i for i, r in rows.items() if r["emitted"]], [t])
            self.assertEqual((rows[t - 1]["flags"], rows[t - 1]["remaining"]), (67, 1))
            self.assertEqual((rows[t]["flags"], rows[t]["slot"], rows[t]["pose"],
                              rows[t]["shotX"], rows[t]["shotY"]), (4, s, 146, x, y))
            self.assertEqual((rows[t - 1]["second"], rows[t]["second"], rows[t]["commit"] & 8), (1, 0, 8))
            self.assertEqual((rows[t - 8]["action"], rows[t - 8]["step"]), (80, 2))
            self.assertEqual((rows[t]["action"], rows[t]["step"]), (80, 2))
            self.assertFalse(any(r["request"] for r in rows.values()))
        tunnel, opened = [{r["visit"]: r for r in group} for group in runs.values()]
        self.assertEqual((tunnel[224]["contact"], tunnel[225]["prior"]), (8, 8))
        self.assertEqual((tunnel[237]["contact"], tunnel[238]["prior"]), (4, 4))
        self.assertEqual((tunnel[238]["action"], tunnel[238]["step"], tunnel[238]["resume"]), (76, 0, 5))
        self.assertEqual((tunnel[239]["script"], tunnel[239]["remaining"], tunnel[239]["resume"]),
                         (0xCE02, 15, 0))
        self.assertEqual([t for t, r in tunnel.items() if r["land"]], [238])
        self.assertFalse(any(r["finish"] for r in tunnel.values()))
        self.assertEqual([t for t, r in opened.items() if r["finish"]], [455])
        self.assertEqual((opened[454]["flags"], opened[454]["action"], opened[455]["action"]), (134, 80, 8))
        self.assertEqual((opened[455]["next"], opened[455]["lock"] & 1), (4, 0))
        self.assertEqual([opened[i]["y"] for i in (454, 455, 456)], [358560, 358560, 359309])
        self.assertEqual([opened[i]["vy"] for i in (454, 455, 456)], [685, 685, 749])
        self.assertEqual(opened[465]["contact"], 4)
        self._capacity_checks(before)

    def _capacity_checks(self, before):
        self.assertEqual([s for s in SLOTS if not before.word(s)], list(SLOTS[4:]))
        for inactive in (False, True):
            for vacant in (False, True):
                p = _capacity(before, {SLOTS[-1]} if vacant else set(), inactive=inactive)
                self.assertEqual(_widths(p, 0x049AF8), {(8, 16)})
                self.assertEqual(p.trace.count(0x02D8C9), 9)
                self.assertEqual(p.trace.count(SECOND), int(vacant))
                for pc in (0x049B0B, 0x049B19, 0x049B28, 0x04B540, 0x048244, 0x04A604, 0x04B3C1):
                    self.assertEqual(_widths(p, pc), {(8, 8 if vacant else 16)})
                self.assertEqual(_widths(p, 0x04B3C3), {(8, 8)})
                self.assertEqual((p.word(D + 20), p.byte(D + 19), p.word(D + 8), p.byte(D + 7)),
                                 (0xCDC0, 1, 1433, 52))
                self.assertEqual(p.byte(D + 53), 4 + int(vacant) if inactive else 9)
                self.assertEqual((p.byte(D + 143), p.byte(D + 165) & 8, p.byte(0x1F1E), p.byte(0x1F44)),
                                 (0, 8, 2, 146) if vacant else (1, 0, 0, 96))
                if vacant:
                    self.assertEqual((p.byte(0x12E2), p.byte(0x1314)), (1, 146))
                elif inactive:
                    self._retry(p)

    def _retry(self, p):
        # Restore every synthetic marker immediately. Leave Jump held through t255.
        for s in SLOTS[4:]:
            self.assertEqual(p.word(s), 512)
            p.put(s + 1, 0)
        for t in range(234, 267):
            step(p, t, 0x8000 if t <= 255 else 0x4000 if t == 257 else 0)
            if t < 266:
                self.assertNotIn(SECOND, p.trace)
                self.assertEqual(p.byte(D + 143), 1)
            if t == 255:
                self.assertEqual(p.word(D + 2), 0)
            if t == 257:
                self.assertEqual(p.word(D + 2), 0x024C)
        self.assertIn(SECOND, p.trace)
        self.assertEqual((p.byte(D + 143), p.byte(0x1F1E)), (0, 2))

    def test_motion_and_terminal_paths_at_both_index_widths(self):
        for ix in (8, 16):
            for flags in (0, 128):
                for v, applied in ((0xFA7F, 0xFA80), (0xFA80, 0xFA80), (0xFA81, 0xFA81), (0x7A80, 0x7A80)):
                    p = Probe(self.image, db=6, d=D, ix=ix)
                    for off, value in ((5, 100), (8, 180), (15, flags), (19, 3), (28, v), (30, 64),
                                       (95, 0xFA80), (121, 65504), (126, 65), (135, 2)):
                        p.put(D + off, value, 2)
                    p.run(0x049B0B)
                    if flags:
                        self.assertNotIn(0x04B8FB, p.trace)
                        self.assertEqual((p.word(D + 2), p.byte(D + 47), p.byte(D + 126), p.byte(D + 135)),
                                         (8, 8, 64, 6))
                        self.assertEqual((p.word(D + 28), p.byte(D + 19), p.m, p.ix), (v, 3, 8, 8))
                        self.assertEqual((p.word(D + 5), p.word(D + 8)), (100, 180))
                    else:
                        self.assertEqual((p.db, p.d, p.m, p.ix), (6, D, 8, ix))
                        self.assertEqual(0x049B24 in p.trace, (0xFA80 - v) & 0x8000 == 0)
                        self.assertEqual((p.byte(D + 19), p.word(D + 28)), (2, applied - 64))
                        self.assertEqual((p.word(D + 5), p.byte(D + 4)), (99, 224))
                        self.assertEqual(p.word(D + 8) * 256 + p.byte(D + 7), (180 * 256 + 64 - applied) & 65535)

    def test_table_offset_four_is_an_immediate_return(self):
        # Isolated dispatch. The measured jump sequences use only offsets 0 and 2.
        p = Probe(self.image, db=6, d=D)
        p.put(D + 3, 4)
        p.run(0x0499F4)
        self.assertEqual(p.trace, [0x0499F4, 0x0499F6, 0x049B2E])
        self.assertEqual((p.x, p.m, p.ix), (4, 8, 8))


if __name__ == "__main__":
    unittest.main()
