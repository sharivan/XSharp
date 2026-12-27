"""X1 post-exit mode, scheduler tasks and stage-zero checkpoint choice.

This is an independent control at $80:9C09. Entry, progression flags, clock,
queue draining and transfer completion are supplied. The foreground, light
and text tasks share WRAM and resume through their real scheduler entries.
The compact replay omits five companion updates tested in test_x1_scene_services.
Pass --complete to this file to execute their real bodies on all 7,316 visits.
Both runs check the same foreground, worker, phase and checkpoint timeline.
Only CPU controls are recorded, with no resource or dialogue contents.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_bank81_effects import foreground
from test_x1_sigma_window import LIMITS, NEXT, Work, _check, _clear
from test_x1_stage_admission import _omit, _wait

SCENE = 0x1E48


def _progress(image, *, mask=255, count=4):
    p = Work(image, 0)
    for i in range(8):
        p.put(0x1F88 + 2 * i, 64 if mask & (1 << i) else 0)
    for addr, value in ((0x1F7B, count), (0x1F7A, 12), (0x1F81, 1), (0xD2, 4), (0xD3, 10)):
        p.put(addr, value)
    return p


def final_scene(image, *, complete=False):
    """Count grants from zero, with $0B9B = t mod 256 and initial $0B9C = 0."""
    p = _progress(image)
    text, light = Work(image, 0x30, p), Work(image, 0x40, p)
    setup, calls, events = [], [], []
    hooks = {0x80B301: lambda q: setup.append((t, q.y)), 0x80D585: _omit,
             0x8087A2: lambda q: calls.append((t, q.trace[-1]))}
    scan = (0x80A1CA, 0x80A258, 0x80A2CD, 0x80A371, 0x80A441, 0x80A061)
    if not complete:
        hooks.update(dict.fromkeys(scan[:-1], _omit))
    previous = None
    displays = grants = 0
    for t in range(7500):
        _clear(p)
        p.put(0xB9B, t)
        pcs = p.grant(start=0x809C09 if t == 0 else None, stop=(0x809CA2,), hooks=hooks)
        if t == 0:
            _check({0x80A001, 0x809C13, 0x809C8F, 0x80A03E} <= pcs, "Missed the final branch")
        if 0x80A061 in pcs:
            displays += 1
            expected = scan if complete else scan[-1:]
            _check(tuple(pc for pc in p.trace if pc in scan) == expected, f"Companion order on {t}")
        if p.byte(0x60):
            grants += 1
            if p.byte(0x60) == 1:
                _check((p.word(0x62), p.byte(0x1F32), p.byte(0x1F34), p.byte(0x1F37)) ==
                       (0xE6C7, 0x60, 1, 1), "Unexpected worker controls")
            text.grant(hooks=hooks)
        if p.byte(0x70):
            if p.byte(0x70) == 1:
                _check(p.word(0x72) == 0x89C9, "Unexpected light task")
            light.grant(hooks=hooks)
        current = (p.byte(SCENE), p.byte(SCENE + 1), p.byte(0x60), p.byte(0x70), p.byte(0x1F7A), p.byte(0xD3))
        if current != previous:
            events.append((t, *current))
        previous = current
        if p.pc == 0x809CA2:
            _check(not p.frames and not text.frames and not light.frames, "Unreturned task frame")
            _check((p.s, p.d, p.db, p.m, p.ix) == (0x13F, 0, 0x86, 8, 8), "Foreground ABI")
            return p, events, setup, calls, displays, grants
    raise ValueError("Unfinished scene")


def _phase16(p):
    # Execute the dispatcher with the same mode, route, stage and work area.
    # A transfer command and screen preparation are call boundaries. The two
    # explicit waits in $80:991B still suspend and resume the main context.
    setup, entries = [], []
    hooks = {0x808A45: _omit, 0x80B301: lambda q: setup.append(q.y)}
    for t in range(3):
        pcs = p.grant(start=0x80953F if t == 0 else None, stop=(0x809975,), hooks=hooks)
        if t == 0:
            _check({0x80953F, 0x809589, 0x80991B} <= pcs, "Wrong mode")
        entries.append((p.pc, p.byte(0x1F81), p.word(0xD2)))
    _check(not p.frames and p.s == 0x13F, "Unbalanced setup")
    return entries, setup


def _preload(p):
    # The layout reader replaces the resource jobs. Do not overwrite any
    # route, checkpoint, mode or stage byte while materialising the map.
    fg = foreground(p.image, 0)
    for a, value in fg._ram.items():
        if a != 0x7E1F7A:
            _check(a >= 0x7E2000 or 0x7E0B92 <= a <= 0x7E0B94, "Unexpected room field")
            p.put(a, value)
    p.put(0x1F9A, 16)
    hooks = dict.fromkeys((0x808A45, 0x80BAD7, 0x80B301, 0x80B584, 0x80B58D), _omit)
    hooks[0x808100] = _wait
    samples = []
    for t in range(10):
        _clear(p)
        p.run(0x80953F, stop=(*LIMITS, 0x8087B0), hooks=hooks, limit=50000)
        _check(p.pc not in LIMITS and p.s == 0x13F and not p.frames, "Unexpected preload boundary")
        _check((p.byte(0x1F7A), p.byte(0x1F7F), p.byte(0x1F7B), p.byte(0x1F81)) == (0, 1, 4, 3),
               f"Changed route on {t}")
        samples.append((p.word(0x1E4D), p.word(0x1E50), p.word(0xBAD), p.word(0xBB0), p.pc))
    return samples


def _next_player(p):
    # Fresh grants under the same call-boundary assumption as test_x1_bank80_scenes.
    # Treat the previous terminal command as returned, without device output.
    rows = []
    for t in range(10, 13):
        _clear(p)
        p.run(0x80953F, stop=(*LIMITS, 0x8087B0), limit=50000)
        _check(p.pc == (0x808146, 0x809A69, 0x818246)[t - 10], f"Unexpected boundary at {t}")
        rows.append((p.word(0xD2), p.byte(0xD4), p.word(0xBAA), p.byte(0x1F81)))
    _check([pc for pc in p.trace if pc in (0x8181C9, 0x8181D2)] == [0x8181C9, 0x8181D2],
           "Ordinary and special action writes must occur in sequence")
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SigmaReturn(unittest.TestCase):
    complete = False

    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_each_clear_bit_and_exact_progress_four_are_required(self):
        for mask in [255, *(255 ^ (1 << i) for i in range(8))]:
            for count in (3, 4, 5):
                p = _progress(self.image, mask=mask, count=count)
                p.run(0x809C09, stop=(0x809C1D, 0x809C8F))
                self.assertEqual(p.byte(0), mask)
                self.assertEqual(p.pc, 0x809C12 if mask != 255 else 0x809C8F if count == 4 else 0x809C1D)

    def test_scene_waits_for_both_tasks_then_selects_stage_zero_checkpoint_three(self):
        p, events, setup, calls, displays, grants = final_scene(self.image, complete=self.complete)
        self.assertEqual(setup, [(0, 106), (1, 108), (2, 110), (3, 112)])
        self.assertEqual(calls, [(984, 0x80A193)])
        self.assertEqual(events, [
            (0, 1, 2, 0, 0, 12, 10), (4, 1, 2, 0, 2, 12, 10), (34, 1, 2, 0, 0, 12, 10),
            (724, 1, 4, 0, 0, 12, 10), (804, 1, 6, 0, 0, 12, 10),
            (924, 1, 8, 0, 0, 12, 10), (984, 1, 10, 0, 0, 12, 10),
            (1044, 1, 12, 2, 0, 12, 10), (7318, 1, 12, 0, 0, 12, 10),
            (7319, 0, 12, 0, 0, 12, 10), (7350, 0, 0, 0, 0, 12, 10),
            (7351, 0, 0, 0, 0, 0, 22)])
        self.assertEqual((displays, grants), (7316, 6275))
        self.assertEqual((p.byte(0x1F7F), p.word(0xD2), p.byte(0x1F81)), (1, 0x1602, 1))
        entries, setup = _phase16(p)
        self.assertEqual(entries, [(NEXT, 1, 0x1602), (NEXT, 1, 0x1602), (0x809975, 3, 4)])
        self.assertEqual(setup, [32, 4])
        samples = _preload(p)
        self.assertEqual(samples, [(7936, 512, 0, 0, 0x8099D6)] +
                         [(7936, 512 + 32 * i, 0, 0, 0x80DCF0) for i in range(1, 9)] +
                         [(7936, 768, 8208, 895, 0x8087B0)])
        self.assertEqual((p.word(0xD2), p.byte(0xD4), p.a & 255), (0x204, 0, 45))
        self.assertEqual(_next_player(p), [(0x204, 1, 0, 3), (0x404, 0, 0, 3), (0x404, 0, 0x44, 3)])

    def test_supplied_route_control_only_the_zero_case_keeps_checkpoint_zero(self):
        for value in (0, 1, 2, 128, 255):
            p = _progress(self.image)
            p.run(0x809C92)
            p.put(0x1F7F, value)
            entries, _ = _phase16(p)
            self.assertEqual(entries[-1][1], 3 if value else 0)


if __name__ == "__main__":
    if "--complete" in sys.argv:
        SigmaReturn.complete = True
        sys.argv.remove("--complete")
    unittest.main()
