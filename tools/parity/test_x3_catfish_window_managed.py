"""P04. When can the current capsule mask first contribute to the active scanlines?"""
from collections import Counter
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
from native_x3_catfish_scenes import CLIMB, load_scene, word

BUILD = os.getenv("XSHARP_TEST_X3_WALL_MANAGED")
ROOT = os.getenv("XSHARP_TEST_X3_CAPTURES")
SLOT = 0x1858
PHASES = {(0, 2): 1, (0, 4): 2, (1, 0): 3, (1, 2): 4, (1, 4): 5, (1, 6): 6, (0, 0): 7}
EMPTY = (0, 0, 0, 0)

PROGRAM = r"""
using Window = XSharp.Engine.Players.X3CapsuleDialogueWindowControl;
using Canvas = XSharp.Engine.Players.X3CapsuleDialogueCanvas;
string? line;
while ((line = Console.ReadLine()) != null)
{
    var control = new Window();
    var canvas = new Canvas(new byte[Canvas.TileCount * 16], new byte[32]);
    Window.Geometry? mask = null;
    var pixels = new uint[256 * 224];
    foreach (char value in line)
    {
        var update = control.Advance(new(TextRunning: value == '1'));
        if (update.Mask is { } next) mask = next;
        if (update.ClearMask) mask = null;
        canvas.RenderWindow(pixels, mask);
        int left = 256, right = -1, top = 224, bottom = -1, count = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i] == 0) continue;
            int x = i % 256, y = i / 256;
            left = Math.Min(x, left);
            right = Math.Max(x, right);
            top = Math.Min(y, top);
            bottom = Math.Max(y, bottom);
            count++;
        }
        if (count == 0) left = right = top = bottom = 0;
        else if ((right-left+1)*(bottom-top+1) != count) throw new InvalidDataException("Mask has a hole");
        var state = control.Snapshot;
        Console.WriteLine($"{(int)state.Phase} {state.HalfWidth} {state.HalfHeight} {left} {top} {right} {bottom}");
    }
}
"""


def channel(row, base):
    values = []
    for i in range(base, base+24, 2):
        count = row[i]
        if not count:
            return values
        if count > 127 or len(values)+count > 224:
            raise ValueError("Expected direct nonrepeat rows within the visible region")
        values.extend([row[i+1]]*count)
    raise ValueError("Unterminated list")


def active(previous, row):
    if not previous[0x8D1]:
        return EMPTY
    left = channel(row, word(previous, 0x8D4))
    right = channel(row, word(previous, 0x8DB))
    visible = [(y, l, r) for y, (l, r) in enumerate(zip(left, right, strict=True)) if l <= r]
    if not visible:
        return EMPTY
    y0, l, r = visible[0]
    y1 = visible[-1][0]
    if visible != [(y, l, r) for y in range(y0, y1+1)]:
        raise ValueError("Expected one rectangular opening")
    return l, y0, r, y1


@unittest.skipUnless(ROOT and BUILD, "Needs the climb scene and trusted managed test binaries")
class ManagedWindow(unittest.TestCase):
    def test_ordinary_controller_and_opaque_rectangle(self):
        scene = load_scene(ROOT, CLIMB)
        visits = range(965, 1276)
        rows = [scene.sample(i) for i in range(964, 1276)]
        streams = ["".join(str(int(bool(r[0x60]))) for r in subset) for subset in (rows[:-1], rows[1:])]
        outputs = iter(run_control(Path(BUILD), PROGRAM, streams))
        for variant in range(2):
            last = EMPTY
            counters = Counter()
            first = {}
            for t, a, b in zip(visits, rows[:-1], rows[1:], strict=True):
                phase, w, h, *bounds = map(int, next(outputs).split())
                expected = PHASES[tuple(b[SLOT+1:SLOT+3])]
                state = phase, w, h
                target = expected, b[SLOT+26], b[SLOT+27]
                native = active(a, b)
                mask = tuple(bounds)
                for field, actual, correct in (("state", state, target), ("now", mask, native), ("prior", last, native)):
                    if actual != correct:
                        counters[field] += 1
                        first.setdefault(field, (t, actual, correct))
                last = mask
            self.assertEqual(first["now"], (968, (127, 79, 129, 80), EMPTY))
            if variant == 0:
                self.assertEqual(counters, {"now": 136})
                self.assertEqual(set(first), {"now"})
            else:
                self.assertEqual(counters, {"state": 51, "now": 137, "prior": 48})
                self.assertEqual(first["state"], (1224, (5, 88, 48), (4, 88, 48)))
                self.assertEqual(first["prior"], (1226, (41, 33, 215, 126), (40, 32, 216, 127)))
        self.assertIsNone(next(outputs, None))


if __name__ == "__main__":
    unittest.main()
