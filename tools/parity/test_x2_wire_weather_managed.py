"""B90. Compare the automatic selector and transition against the observed Wire Sponge paths."""

import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
import native_x2_wire_seed as wire

PROGRAM = r"""
using XSharp.Gameplay.X2;

X2WeatherTransition? native = null, display = null;
int ahead = 0;
while (Console.ReadLine() is string line)
{
    int[] a = line.Split(' ').Select(int.Parse).ToArray();
    if (a[0] == 0)
    {
        byte[] ram = new byte[8192];
        const int d = 0x1878;
        ram[d] = 1;
        ram[d+1] = 2;
        ram[d+10] = 0x19;
        ram[0x9CC] = (byte)a[1];
        ram[0x9DA] = (byte)a[2];
        ram[0x1F53] = (byte)a[3];
        int[] cells = [2, 3, 11, 15, 16, 20, 21, 30, 31];
        for (int i = 0; i < cells.Length; i++) ram[d + cells[i]] = (byte)a[4+i];
        native = X2WeatherTransition.Restore(ram);
        display = X2WeatherTransition.Restore(ram);
        ahead = 0;
        continue;
    }
    if (native == null || display == null) throw new InvalidOperationException("Missing import.");
    int x = a[1], y = a[2];
    byte counter = (byte)a[3];
    bool advances = a[4] != 0;
    byte candidate = 255, region = 255;
    for (ushort draw = 0; draw < 4; draw++)
    {
        if (!X2WeatherSelection.TrySelect(x, y, () => draw, out byte c, out byte r) ||
            (draw > 0 && (candidate != c || region != r))) throw new InvalidOperationException("Different selection.");
        candidate = c;
        region = r;
    }
    if (advances) native.Advance(region, candidate, counter);
    else ahead++;
    display.Advance(region, candidate, unchecked((byte)(counter + ahead)));
    var timing = native.TimingControls;
    Console.WriteLine($"{region} {candidate} {native.AppliedWeather ?? 255} {native.Action} {native.Phase} " +
        $"{native.Transition} {native.Hold} {native.Toggle} {native.RowTimer} {timing?.Queue.Timer ?? 0} " +
        $"{display.AppliedWeather ?? 255} {display.Action} {display.Phase} {display.Transition} " +
        $"{display.Hold} {display.Toggle} {display.RowTimer}");
}
"""


def fields(memory):
    owner = wire.OWNER
    initial = memory[0]
    state = [0, initial[0x09CC], initial[0x09DA], initial[0x1F53]]
    state.extend(initial[owner+x] for x in (2, 3, 11, 15, 16, 20, 21, 30, 31))
    records = [" ".join(map(str, state))]
    expected = []
    timer = 0
    for i, (previous, low) in enumerate(zip(memory, memory[1:]), 1):
        active = low[0x09CB] != previous[0x09CB]
        x, y = wire.slope.positions(low)[:2]
        vec = [i, x, y, low[0x09CC], int(active)]
        records.append(" ".join(map(str, vec)))
        band = low[owner+16]
        if active:
            if band != previous[owner+16] or timer == 1:
                timer = 600
            elif timer:
                timer -= 1
        expected.append([band, 2 if band == 6 else 0, low[0x1F53], low[owner+2], low[owner+3],
                         low[owner+30], low[owner+31], low[owner+15], wire.slope.word(low, owner+20), timer])
    return records, expected


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_CLOCK_BUILD"),
                     "Requires the two X2 recordings and a .NET 9 X2 gameplay build")
class AutomaticWeather(unittest.TestCase):
    def test_observed_admissions_and_the_every_display_control(self):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        inputs, expected = [], {}
        for name in wire.LENGTH:
            memory = wire.slope.frames(root, wire.reference(name))
            records, expected[name] = fields(memory)
            inputs.extend(records)
        results = run_control(os.environ["XSHARP_TEST_CLOCK_BUILD"], PROGRAM, inputs, x2_gameplay=True)
        self.assertEqual(len(results), sum(wire.LENGTH.values()))
        outcomes = iter(results)
        for name, controls in expected.items():
            count, first, changes = [0]*7, [None]*7, []
            last = 1
            for i, row in enumerate(controls, 1):
                values = list(map(int, next(outcomes).split()))
                self.assertEqual(row, values[:10], (name, i))
                # Second pass advances once per display, using a synthetic
                # extra tick at each observed hold from that point forward.
                if values[10] != last:
                    changes.append(i)
                    last = values[10]
                for field, (a, b) in enumerate(zip(row[2:9], values[10:], strict=True)):
                    if a != b:
                        count[field] += 1
                        if first[field] is None:
                            first[field] = (i, a, b)
            if name == wire.BASIC:
                self.assertEqual(count, [10, 10, 17, 101, 146, 56, 4297])
                self.assertEqual(first, [(2007, 0, 1), (2006, 2, 0), (2006, 6, 0),
                                         (2129, 12, 11), (2007, 0, 19), (2007, 1, 0), (2262, 2, 3)])
                self.assertEqual(changes, [1891, 2007, 2127, 2263, 2389, 2603, 2715, 2847])
            else:
                self.assertEqual((count, changes), ([0]*7, []))


if __name__ == "__main__":
    unittest.main()
