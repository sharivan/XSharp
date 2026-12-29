"""P04. Compare the staged Giga Crush in the Moth movie against the compiled X2 controls."""

from copy import deepcopy
from hashlib import sha256
from pathlib import Path
import os
import unittest

from managed_clock_control import run_control
from native_probe import Probe
import native_x2_moth_slope as slope

# Set up both the stage's measured pre-attack shadow and the blank context
# constructed in Player.UpdateGigaCrush at 999a448e. Emit only control state.
PROGRAM = r"""
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

var movie = Bk2MovieFile.Read(Console.ReadLine()!);
byte[] samples = File.ReadAllBytes(Console.ReadLine()!);
string Clock(int length)
{
    using var stream = new MemoryStream(samples, writable: false);
    try
    {
        var clock = PairedMovieClock.Read(movie, stream, length);
        return $"{length} {clock.ScriptedInputs} " + string.Join(' ', Enumerable.Range(1,length).Where(clock.IsHeld));
    }
    catch (InvalidDataException e)
    {
        return e.Message;
    }
}
Console.WriteLine(Clock(823));
Console.WriteLine(Clock(movie.FrameCount));
// A single counterfactual byte in RAM isolates the first rejection.
samples[824*8192 + 0x182B] = samples[823*8192 + 0x182B];
Console.WriteLine(Clock(825));
Console.WriteLine(Clock(movie.FrameCount));

var control = new X2GigaCrushControl();
control.Begin(new Vector(FixedSingle.FromSubpixels(399403), FixedSingle.FromSubpixels(302991)), false);
X2GigaWindowControl Window(bool measured)
{
    var w = new X2GigaWindowControl();
    var shadow = new byte[13];
    shadow[0] = measured ? (byte)0x17 : (byte)0x13;
    if (measured) shadow[7] = 2;
    w.Initialize(shadow, 0, 0, new byte[65536], new byte[20], new byte[14]);
    return w;
}
var scene = Window(true);
var empty = Window(false);
for (int step = 1; control.Active && step <= 256; step++)
{
    foreach (var w in new[] { scene, empty })
        w.Step(control.Phase, control.Origin, 1408, 1024, control.Radius, control.Inner, control.Timer, true);
    control.Step(1408);
    var pos = control.Origin;
    var vel = control.Velocity;
    var r = scene.Registers;
    var ch = scene.Channels;
    Console.WriteLine(string.Join(' ', new int[] {
        step, control.Active ? 1 : 0, control.Phase, pos.X.RawValue >> 8, pos.Y.RawValue >> 8,
        vel.X.RawValue >> 8, -vel.Y.RawValue >> 8, control.Radius, control.Inner, control.Timer,
        control.Image, control.Flags, control.Remaining, control.Script, control.WorldFrozen ? 1 : 0,
        control.BlastRequested ? 1 : 0, control.AmbientPairRequested ? 1 : 0, control.Snapshot.CenterX ?? -1,
        scene.Active ? 1 : 0, r[0], r[1], r[4], r[5], r[7], r[8], r[9],
        scene.MainWindowMask, scene.ObjectWindowLogic, ch[0], ch[1], ch[7], ch[8],
        empty.Registers[0], empty.Registers[7] }));
}
"""

# The movie's visible player fields do not commit on these displays.
UNFINISHED = (737, 739, 824, 825, 827, 829, 831)
REPEATS = (737, 739, 824, 826, 828, 830, 832)
SHADOW = (0xC1, 0xC2, 0xC5, 0xC6, 0xC8, 0xC9, 0xCA, 0x1FA8, 0x1FAB, 0x8D1, 0x8D2, 0x8D8, 0x8D9)


def committed(frame):
    def number(a, n=2):
        return int.from_bytes(frame[a:a+n], "little", signed=True)

    return [frame[0x9DB], number(0x9DC, 3), number(0x9DF, 3), number(0x9F2), number(0x9F4),
            frame[0xA26], frame[0xA71], frame[0xA63], frame[0x9EF] & 127, frame[0x9E7],
            frame[0x9EB], slope.word(frame, 0x9EC), frame[0x1F25]]


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR"), "Requires the X2 Moth capsule recording")
class GigaPhase(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        cls.record = slope.references()[slope.ROUTES[3]]
        cls.frames = slope.frames(root, cls.record)
        cls.folder = slope.directory(root, cls.record)

    def test_outputs_commit_on_the_continuation_of_an_earlier_player_update(self):
        f = self.frames
        self.assertEqual(committed(f[703])[1:5], [399403, 302991, 0, 0])
        self.assertEqual([(i, f[i][0x9DA], f[i][0x9DB], f[i][0x1F4F]) for i in (703, 704, 848, 939, 940)],
                         [(703, 0, 2, 1), (704, 0x58, 24, 2), (848, 0x58, 18, 1),
                          (939, 0x58, 22, 1), (940, 8, 0, 0)])
        self.assertEqual(tuple(i for i in range(704, 941) if f[i][0x9CB] == f[i-1][0x9CB]), REPEATS)
        for i in range(704, 941):
            self.assertEqual(slope.positions(f[i])[2:], [1408, 1024])
            self.assertEqual((f[i][0x1FAD], f[i][0x1EAA]), (1, 0))
            self.assertEqual(f[i][0x1F25], int(735 <= i < 848))
            self.assertEqual(f[i][0x8D1], f[i][0x1F25])
            self.assertEqual(f[i][0x8D8], int(814 <= i <= 832))
        self.assertEqual([a for a in range(0x9D0, 0x1E62) if f[823][a] != f[824][a]], [0x182B])
        self.assertEqual((f[823][0x182B], f[824][0x182B]), (2, 1))
        self.assertEqual([sum(f[i][a] != f[i-1][a] for a in range(0x9D0, 0x1E62)) for i in REPEATS],
                         [0, 0, 1, 41, 62, 69, 56])
        for i in UNFINISHED:
            self.assertEqual(committed(f[i]), committed(f[i-1]))
        self.assertEqual([(f[i][0x9DB], f[i][0xA26], f[i][0xA71], f[i][0x9EB])
                          for i in range(823, 833)], [
            (12, 54, 40, 2), (12, 54, 40, 2), (12, 54, 40, 2), (12, 76, 64, 1),
            (12, 76, 64, 1), (12, 98, 88, 1), (12, 98, 88, 1), (12, 120, 112, 3),
            (12, 120, 112, 3), (14, 127, 126, 2),
        ])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_restricted_stage_clock_runs_after_the_player(self):
        # Supply the measured visits, advance only the restricted type 1 scan.
        # The player is stationary and in range for the entire interval.
        f = self.frames
        p = Probe(slope.moth.asm.load_game("X2"), db=6)
        p._ram.update({0x7E0000+j: v for j, v in enumerate(f[735])})
        self.assertEqual((p.word(0x1818), p.word(0x1822)), (0x481, 0x2033))
        ticks = 0
        for i in range(736, 848):
            self.assertEqual((f[i][0x1F29], f[i][0x1F2C]), (1, 0))
            self.assertEqual(committed(f[i])[1:3], [397483, 299151])
            if i == 824:
                other = deepcopy(p)
                other.put(0x1F2C, 1)
                other.run(0xD02D)
                self.assertIn(0x01F1BB, other.trace)
                self.assertNotIn(0x08C933, other.trace)
                self.assertEqual(other.byte(0x182B), 2)
            if i not in (737, 739, 823, 825, 827, 829, 831):
                p.run(0xD02D)
                self.assertEqual((p.trace.count(0x08C933), p.db, p.m, p.ix), (1, 6, 8, 8))
                ticks += 1
                if i in (824, 826):
                    self.assertIn(0x01F1BB, p.trace)
                    self.assertEqual(0x08C942 in p.trace, i == 826)
                    self.assertEqual((p.byte(0x182B), p.word(0x182C)), (1, 0x812E) if i == 824 else (12, 0x8131))
            self.assertEqual(bytes(p.byte(a) for a in range(0x1818, 0x1838)), f[i][0x1818:0x1838], i)
        self.assertEqual(ticks, 105)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Requires XSharp 999a448e and .NET 9")
    def test_two_initial_contexts_and_three_clocks(self):
        f = self.frames
        movie = self.folder / "recording.bk2"
        self.assertEqual(sha256(movie.read_bytes()).hexdigest().upper(), self.record["movie_sha256"].upper())
        rows = run_control(os.environ["XSHARP_TEST_CLOCK_BUILD"], PROGRAM,
                           [str(movie.resolve()), str((self.folder / "scene-memory.bin").resolve())])
        self.assertEqual(rows[0], "823 743 737 739")
        self.assertIn("sample 824", rows[1])
        self.assertEqual(rows[2], "825 745 737 739 824")
        self.assertIn("sample 826", rows[3])
        rows = rows[4:]
        rows = [list(map(int, r.split())) for r in rows]
        self.assertEqual(len(rows), 230)
        self.assertTrue(all(r[1] for r in rows[:-1]))
        self.assertEqual(rows[-1][:3], [230, 0, 22])
        self.assertEqual([r[0] for r in rows if r[15]], [32])
        self.assertEqual([r[0] for r in rows if r[16]], [*range(118, 123), *range(124, 138)])
        self.assertEqual([r[0] for r in rows if r[17] == 144], list(range(123, 138)))
        mismatch, blank = [], []
        count = admitted = 0
        for i in range(704, 941):
            count += int(i not in UNFINISHED)
            admitted += int(i not in REPEATS)
            row = rows[count-1]
            self.assertEqual(row[0], count)
            if i < 940:
                self.assertEqual(row[2:15], committed(f[i]), i)
                if rows[admitted-1][2:15] != committed(f[i]):
                    mismatch.append(i)
            self.assertEqual(row[18], f[i][0x8D1])
            self.assertEqual(row[19:32], [f[i][k] for k in SHADOW], i)
            if row[32:] != [f[i][0xC1], f[i][0xC8]]:
                blank.append(i)
        self.assertEqual(count, admitted)
        self.assertEqual(mismatch, [825, 827, 829, 831])
        self.assertEqual(blank, [*range(704, 735), *range(848, 941)])
        self.assertEqual(rows[737-704][7], 94)
        self.assertEqual(f[737][0xA26], 110)


if __name__ == "__main__":
    unittest.main()
