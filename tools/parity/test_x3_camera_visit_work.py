"""Measure synthetic primary and secondary camera visits on the X3 USA program."""
import csv
import os
from pathlib import Path
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm

FIXTURE = Path(__file__).resolve().parents[2] / "XSharp.Tests/Fixtures/Armor/x3-camera-visits.csv"
# Named inputs for two 64-byte camera records. Positions and bounds are
# integer pixels. The synthetic map is blank. No level data is exported.
WORDS = {
    "x": 0x9DD, "y": 0x9E0, "lastX": 0x9FA, "lastY": 0x9FC,
    "screenX": 0x1E5D, "screenY": 0x1E60, "gain": 0x1E62, "speed": 0x1E64,
    "left": 0x1E66, "right": 0x1E68, "top": 0x1E6A, "bottom": 0x1E6C,
    "wantL": 0x1E6E, "wantR": 0x1E70, "wantT": 0x1E78, "wantB": 0x1E7E,
    "nearY": 0x1E80, "farY": 0x1E82, "nearX": 0x1E84, "farX": 0x1E86,
    "backX": 0x1E9D, "backY": 0x1EA0, "dx": 0x1EA2, "dy": 0x1EA4,
    "gx": 0x1EA6, "gy": 0x1EA8, "oldPage": 0x1EB4, "prevX": 0x1EBA, "prevY": 0x1EBC,
}
BYTES = {
    "fg": 0x1E58, "follow": 0x1E59, "bg": 0x1E98, "mode": 0x1E99,
    "page": 0x1E9A, "saved": 0x1E9B, "reuse": 0x1EAA, "busy": 0x1F3A,
    "shake": 0x1E88, "lengthX": 0x1E89, "lengthY": 0x1E8A, "rateX": 0x1E8E, "rateY": 0x1E8F,
    "timerX": 0x1E90, "timerY": 0x1E91, "addX": 0x1E92, "addY": 0x1E93,
    "signX": 0x1E94, "signY": 0x1E95,
}
INITIAL = dict(x=640, y=480, lastX=639, lastY=479, screenX=511, screenY=320,
               follow=2, gain=2, speed=8, right=768, bottom=320, wantR=768, wantB=320,
               nearY=96, farY=128, nearX=128, farX=128, mode=14, backX=255, backY=320)
OUTPUT = ("x screenX screenY backX backY left right top bottom follow mode page busy shake "
          "lengthX lengthY timerX timerY signX signY").split()
HEADER = ["settings", "cycles", "queue"] + OUTPUT


def programs():
    yield {}
    yield dict(fg=1)
    yield dict(bg=1)
    yield dict(fg=1, bg=1)
    yield dict(fg=1, bg=1, screenX=510, x=637, backX=251, y=404, screenY=312)
    for delta in (-48, -9, -8, -7, -1, 0, 1, 7, 8, 9, 48):
        yield dict(x=639+delta, y=448-delta, bottom=640, wantB=640)
    yield dict(x=638, nearX=124, farX=136)
    yield dict(x=634, y=399)
    yield dict(follow=0, speed=3, left=17, right=600, bottom=512)
    yield dict(follow=4, shake=1, lengthX=2, timerX=1, rateX=5)
    for position in (520, 521, 766, 767, 768):
        yield dict(x=position, screenX=512, left=512, right=512)
    yield dict(x=515, screenX=514, left=520, right=505, wantL=508, wantR=516)
    yield dict(y=590)
    yield dict(y=382, top=320, wantT=320)
    for target in (507, 510, 511, 512, 513, 514, 516, 520):
        yield dict(wantL=target, wantR=target, wantT=target-192, wantB=target-192)
    for dx, dy in ((-6, 8), (-1, 1), (0, 0), (1, -1), (5, -7)):
        yield dict(wantL=470, wantR=570, wantT=260, wantB=360,
                   x=657, y=502, lastX=657-dx, lastY=502-dy)
    for duration, timer, sign in ((1, 1, 0), (2, 1, 0), (2, 1, 128), (3, 2, 0), (0, 0, 128)):
        yield dict(shake=3, lengthX=duration, lengthY=duration, rateX=5, rateY=3,
                   timerX=timer, timerY=timer, addX=1, addY=2, signX=sign, signY=128-sign)
    for mode in (0, 2, 4, 6, 10, 12, 14, 16, 18, 20):
        yield dict(mode=mode, dx=-18, dy=15, gx=530, gy=314)
    for delta in (-275, -264, -263, -17, -16, -15, -1, 0, 1, 15, 16, 17, 263, 264, 275):
        yield dict(mode=4, dx=delta-257, dy=-delta)
    yield dict(mode=18, gx=255, gy=320)
    yield dict(mode=18, gx=255, gy=321)
    yield dict(mode=10, prevX=63, prevY=320, reuse=1)
    yield dict(mode=6, page=2, busy=6, saved=14, oldPage=304)
    yield dict(mode=6, page=2, busy=6, saved=14, oldPage=288)


def visit(p, pc):
    p.trace = PlayerTrace(p)
    p.run(pc, limit=12000)
    clocks = sum(cost(*op, after) for op, after in zip(p.trace.operations, p.trace[1:] + [p.pc]))
    # The second absolute-goal comparison has a zero branch displacement.
    # Its taken path costs six additional clocks despite the same next PC.
    if 0xE1D3 in p.trace and p.branch_results.get(0xE1D3) == 2:
        clocks += 6
    return clocks


def sample(image, changes):
    p = Probe(image, db=6, d=0x1098, s=0x136)
    for key, value in (INITIAL | changes).items():
        if key in WORDS:
            p.put(WORDS[key], value & 65535, 2)
        else:
            p.put(BYTES[key], value)
    clocks = visit(p, 0xDFC6) + visit(p, 0xE0C6)
    assert (p.s, p.db, p.d) == (0x136, 6, 0x1098)
    assert [p.word(a) for a in (0xB5, 0xB7, 0xB9, 0xBB)] == [p.word(WORDS[k]) for k in OUTPUT[1:5]]
    settings = " ".join(f"{name}={value}" for name, value in changes.items())
    return [settings, clocks, p.word(0xA6)] + [p.word(WORDS[k]) if k in WORDS else p.byte(BYTES[k]) for k in OUTPUT]


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class CameraVisitWork(unittest.TestCase):
    def test_both_planes_use_the_original_dispatch_and_strip_cost(self):
        source = asm.load_game("X3")
        with FIXTURE.open(encoding="ascii", newline="") as file:
            rows = list(csv.reader(file))
        self.assertEqual(HEADER, rows.pop(0))
        expected = [list(map(str, sample(source, changes))) for changes in programs()]
        self.assertEqual(expected, rows)


if __name__ == "__main__":
    unittest.main()
