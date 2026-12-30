"""P04. Separate the X2 capsule exit action from the first idle visit."""

from copy import deepcopy
from hashlib import sha256
import os
from pathlib import Path
import unittest
from zipfile import ZipFile

from managed_clock_control import run_control
import native_x2_moth_slope as slope
from native_probe import Probe
from test_x2_bank01_pickups import foreground
from test_x2_health_stance import PLAYER, visit


class Control(Probe):
    def _write(self, addr, value, bits):
        if self._address(addr) in (0x7E09DA, 0x7E09DB, 0x7E09EB, 0x7E09EF, 0x7E0A7B, 0x7E0D1B, 0x7E0D4B):
            self.changes.append((self.trace[-1], addr & 65535, value & ((1 << bits)-1)))
        super()._write(addr, value, bits)


PROGRAM = r"""
using XSharp.Engine;
using XSharp.Engine.Players;
using Acquisition = XSharp.Engine.Players.X2ArmorCapsuleAcquisitionControl;
using Body = XSharp.Engine.Players.X2ArmorCapsuleWorldControl;
using Wait = XSharp.Engine.Players.X2PlayerWaitControl;

static int Buttons(Keys keys) => keys switch {
    Keys.NONE => 0, Keys.LEFT => 0x200, Keys.UP | Keys.DOWN => 0xC00, Keys.SHOT => 0x4000,
    _ => throw new InvalidDataException("Unexpected stage-one scripted buttons") };
var body = new Body(1);
body.Restore(new(1, false, Body.Phase.Open, 1154, false, 2, 0, 8, null));
Wait? wait = null;
X2CapsulePlayerAnimation? pose = null;
int py = 297743;
short vy = 256;
int image = -1;
bool floor = false;
short terminal = checked((short)(PlayerPhysicsProfile.FromName("x2").MaximumFallSpeed.RawValue >> 8));
for (int i = 80; i <= 848; i++)
{
    // Exclude the interval while the Giga Crush player update suspends the body.
    if (i is >= 735 and < 848) continue;
    int timer = -1, action = -1, sub = -1;
    if (pose != null && !pose.Snapshot.Finished)
    {
        var move = pose.Advance();
        if (move.Draw) image = move.Image;
        action = move.Finished ? 0 : 0x38;
        sub = move.Finished ? 0 : 1;
        timer = pose.Snapshot.Remaining;
    }
    else if (wait?.Active == true)
    {
        var move = wait.Advance(new(floor, 0, vy, terminal));
        py += move.MotionY; vy = move.VelocityY;
        if (!floor && py >> 8 >= 1170)
        {
            py = (1169 << 8) | (py & 255);
            floor = true;
        }
        action = 0x1E; sub = move.GroundPose ? 4 : 2;
        image = move.Image; timer = wait.Snapshot.Remaining;
    }
    var step = body.Advance(new(InnerContact: i == 80), () => false, () => throw new InvalidOperationException());
    if ((step.Requests & Body.Request.CapturePlayer) != 0) wait = new();
    if (step.Acquisition?.Boundary == Acquisition.Boundary.RequestExitPose)
    {
        wait!.Cancel();
        pose = new();
    }
    var clock = body.Snapshot.Acquisition!.Value;
    Console.WriteLine($"{i} {(int)clock.Phase * 2} {clock.Remaining} {clock.WalkoutEntry*3} " +
        $"{clock.WalkoutRemaining} {Buttons(clock.Held)} {Buttons(step.Acquisition?.Pressed ?? Keys.NONE)} " +
        $"{action} {sub} {image} {timer} {py} {vy} {step.Acquisition?.Boundary}");
}
"""


def q8(frame, addr):
    return slope.word(frame, addr)*256+frame[addr-1]


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR"), "Requires the pinned X2 capsule movie")
class CapsuleExit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        row = slope.references()[slope.ROUTES[3]]
        cls.memory = slope.frames(root, row)
        archive = slope.directory(root, row) / "recording.bk2"
        if sha256(archive.read_bytes()).hexdigest().upper() != row["movie_sha256"].upper():
            raise ValueError("Different capsule recording")
        with ZipFile(archive) as z:
            lines = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
        if lines[:2] != ["[Input]", slope.cx.nmi.KEY] or lines[-1] != "[/Input]" or len(lines) != row["inputs"]+3:
            raise ValueError("Different capsule input format")
        cls.pads = (None, *map(slope.cx.nmi.buttons, lines[2:-1]))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_three_cpu_intervals_with_no_later_state_injections(self):
        image = slope.moth.asm.load_game("X2")
        stage = foreground(image, 1)
        trace = {}
        # Start immediately before inner contact, exit request, or the end marker.
        for first, last in ((80, 91), (544, 547), (601, 608)):
            p = Control(image, db=6)
            p._ram.update(stage._ram)
            p._ram.update({0x7E0000+j: value for j, value in enumerate(self.memory[first-1])})
            for i in range(first, last+1):
                p.changes = []
                if i == 81:
                    # The body clears held after this player visit. Show the consequence
                    # of incorrectly feeding that final value into this visit instead.
                    wrong = deepcopy(p)
                    visit(wrong, 0)
                    self.assertEqual([wrong.byte(k) for k in (0x09DC, 0x09F2, 0x09F3, 0x0A2F)],
                                     [110, 0, 0, 3])
                if i in (80, 81):
                    self.assertEqual(self.pads[i], 0x4100)
                visit(p, 0x4100 if i in (80, 81) else 0)
                trace[i] = p.changes
                for start, count in ((PLAYER, 192), (0x0D18, 64)):
                    self.assertEqual(bytes(p.byte(a) for a in range(start, start+count)),
                                     self.memory[i][start:start+count], (i, start))
        self.assertEqual([self.memory[81][k] for k in (0x09DC, 0x09F2, 0x09F3, 0x0A2F)], [227, 117, 3, 4])
        self.assertEqual(slope.word(self.memory[81], 0xA8), 0)
        self.assertIn((0x08DCED, 0x0A7B, 0x9E), trace[81])
        self.assertEqual(self.memory[544][0x0A7B], 0xB8)
        self.assertIn((0x08C664, 0x09DA, 0x38), trace[545])
        self.assertEqual(trace[603], [
            (0x08B9BA, 0x09DA, 0), (0x08B9BC, 0x09DB, 0), (0x299634, 0x0D4B, 1),
        ])
        self.assertEqual(trace[604], [
            (0x0896A5, 0x09DB, 2), (0x08C6C7, 0x09EB, 80), (0x08C6D2, 0x09EF, 0),
            (0x08C6D6, 0x09EF, 128), (0x08C677, 0x09EB, 79), (0x08C9C1, 0x09EF, 0),
            (0x299634, 0x0D4B, 0), (0x29963D, 0x0D1B, 14),
        ])
        self.assertEqual(trace[605], [(0x08C677, 0x09EB, 78)])
        self.assertEqual([(r[0x09EF], r[0x09EB]) for r in self.memory[602:606]],
                         [(0xD0, 32), (0xD0, 32), (0, 79), (0, 78)])

    def test_scripted_input_and_giga_crush_are_distinct_from_an_invincibility_timer(self):
        frames = self.memory
        self.assertEqual([i for i, row in enumerate(frames) if row[0x1F63]], list(range(81, 848)))
        self.assertFalse(any(row[0x0A43] for row in frames))
        self.assertEqual([i for i in range(81, 848) if frames[i][0x09CB] == frames[i-1][0x09CB]],
                         [737, 739, 824, 826, 828, 830, 832])
        for i in range(735, 848):
            self.assertEqual(frames[i][0x09DA], 0x58)
            self.assertEqual(frames[i][0x0D53:0x0D57], bytes((21, 1, 0, 0)))
        self.assertEqual([(i, slope.word(frames[i], 0xA8), slope.word(frames[i], 0x0A0E))
                          for i in (621, 622, 685, 686, 702, 703)], [
                              (621, 512, 0), (622, 512, 512), (685, 3072, 0), (686, 0, 3072),
                              (702, 16384, 0), (703, 0, 16384),
                          ])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Requires XSharp 999a448e and .NET 9")
    def test_managed_body_wait_celebration_and_walkout_on_their_own_visits(self):
        directory = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        rows = run_control(directory, PROGRAM, [])
        self.assertEqual(len(rows), 656)
        markers = []
        for i, raw in zip((*range(80, 735), 848), rows, strict=True):
            fields = raw.split()
            f = self.memory[i]
            values = list(map(int, fields[:13]))
            self.assertEqual(values[:2], [i, f[0x0D1B]], i)
            if i >= 81:
                self.assertEqual(values[2], f[0x0D4B], i)
            if 82 <= i <= 603:
                self.assertEqual(values[7:13], [f[0x09DA], f[0x09DB], f[0x09EF] & 127, f[0x09EB],
                                                q8(f, 0x09E0), -int.from_bytes(f[0x09F4:0x09F6],
                                                                                "little", signed=True)], i)
                self.assertEqual(q8(f, 0x09DD), 409827)
            if i >= 604:
                self.assertEqual(values[3:7], [f[0x0D53], f[0x0D54], slope.word(f, 0x0D55),
                                               slope.word(f, 0xAC)], i)
            if fields[-1] in ("BeginAcquisition", "RequestExitPose", "BeginWalkout", "Complete"):
                markers.append((i, fields[-1]))
        self.assertEqual(markers, [(81, "BeginAcquisition"), (544, "RequestExitPose"),
                                   (604, "BeginWalkout"), (848, "Complete")])


if __name__ == "__main__":
    unittest.main()
