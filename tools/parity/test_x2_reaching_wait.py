"""P04. Isolate the X2 wait action at the Moth outer capsule contact."""
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
from native_x2_moth_slope import ROUTES, frames, references, word


PROGRAM = r"""
using XSharp.Engine;
using XSharp.Engine.Players;
using Wait = XSharp.Engine.Players.X2PlayerWaitControl;
using Body = XSharp.Engine.Players.X2ArmorCapsuleWorldControl;
var body = new Body(1);
Wait? wait = null;
int px = 0, py = 0;
bool floor = false;
short vx = 0, vy = 0;
short terminal = checked((short)(PlayerPhysicsProfile.FromName("x2").MaximumFallSpeed.RawValue >> 8));
bool Touches(int index, int delta = 0) => X3CapsuleCollisionControl.Intersect(
    (ushort)body.OriginX, (ushort)body.OriginY, X2CapsuleWorldData.Colliders[index],
    (ushort)((px >> 8) + delta), (ushort)(py >> 8), new(0, -1, 6, 14)).Touching;
for (int i = 407; i <= 846; i++)
{
    int step = -1, image = -1, ticks = -1;
    bool settled = true;
    if (wait == null)
    {
        int[] values = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
        px = values[0]; py = values[1]; vx = (short)values[2]; vy = (short)values[3];
        settled = values[4] == 1;
    }
    else
    {
        var move = wait.Advance(new(floor, vx, vy, terminal));
        px += move.MotionX; py += move.MotionY;
        vx = move.VelocityX; vy = move.VelocityY;
        if (!floor && py >> 8 >= 1184)
        {
            py = (1183 << 8) | (py & 255);
            floor = true;
        }
        step = wait.Snapshot.Phase == Wait.Phase.Air ? 2 : 4;
        image = move.Image; ticks = wait.Snapshot.Remaining;
    }
    bool outer = Touches(8), inner = Touches(9);
    var update = body.Advance(new(OuterContact: outer, InnerContact: inner, CameraSettled: settled));
    if ((update.Requests & Body.Request.EnterScene) != 0)
        wait = new();
    Console.WriteLine($"{i} {body.Snapshot.Phase} {body.Snapshot.Animation} {outer} {inner} " +
        $"{step} {image} {ticks} {px} {py} {vx} {vy} {floor} {Touches(8,1559-(px >> 8))} {Touches(8,1560-(px >> 8))}");
}
"""


def coordinates(data, addr):
    return word(data, addr)*256 + data[addr-1]


def velocity(data, addr):
    return int.from_bytes(data[addr:addr+2], "little", signed=True)


def inputs(window):
    for row in window[407:449]:
        settled = row[0x1E5D:0x1E5F] == row[0x1E7A:0x1E7C] and row[0x1E60:0x1E62] == row[0x1E7C:0x1E7E]
        yield " ".join(map(str, (coordinates(row, 0x09DD), coordinates(row, 0x09E0),
                                 velocity(row, 0x09F2), -velocity(row, 0x09F4), int(settled))))


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR"), "Requires the pinned X2 reaching recording")
class CapsuleWait(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.window = frames(Path(os.environ["XSHARP_TEST_SCENE_DIR"]), references()[ROUTES[2]])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_outer_contact_pends_wait_for_the_next_player_visit(self):
        from annotated_routines import load_game
        from native_probe import Probe

        image = load_game("X2")
        old, current = self.window[447:449]
        self.assertEqual((word(old, 0x09DD), word(current, 0x09DD)), (1558, 1562))
        self.assertEqual((word(old, 0x09E0), word(current, 0x09E0)), (1159, 1163))
        self.assertEqual((word(old, 0x0D1D), word(old, 0x0D20)), (1600, 1154))
        # Use the pre-contact slot, varying only the centers at the outer test.
        for x in (1558, 1559, 1560, 1561, 1562):
            for y in (1159, 1163):
                p = Probe(image, db=6, d=0x0D18)
                p._ram.update({0x7E0000+i: v for i, v in enumerate(old)})
                p.put(0x09DD, x, 2)
                p.put(0x09E0, y, 2)
                p.run(0x299419, limit=3000)
                accepted = x >= 1560
                self.assertEqual(0x08DCDD in p.trace, accepted)
                self.assertEqual(p.word(0x0D1A), 4 if accepted else 0x0102)
                self.assertEqual(p.word(0x09DA), 0x0208)
                self.assertEqual((p.byte(0x0A46), p.byte(0x0A7B)), (128, 0x9E) if accepted else (0, 0))
                p.d = 0x09D8
                p.run(0x089611, limit=4000)
                self.assertEqual(0x08A73E in p.trace, accepted)
                self.assertEqual(p.word(0x09DA), 0x021E if accepted else 0x0208)
                if accepted:
                    self.assertEqual((p.word(0x09DD), p.word(0x09E0)), (x, y))
                    self.assertEqual((p.word(0x09F2), p.word(0x09F4)), (0, 0))
                    self.assertEqual((p.byte(0x09EF) & 127, p.byte(0x09EB)), (27, 4))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Requires the local 999a448e build and .NET 9")
    def test_outer_actor_and_pure_wait_control_with_no_more_player_inputs_after_448(self):
        directory = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        rows = run_control(directory, PROGRAM, list(inputs(self.window)))
        self.assertEqual(len(rows), 440)
        phase = {
            "Idle": lambda a: (2, int(a >= 0)),
            "WaitForCamera": lambda _: (4, 0),
            "OpeningStart": lambda _: (4, 2),
            "Opening": lambda _: (4, 4),
            "Open": lambda a: (6, int(a != 1)),
        }
        for i, line in enumerate(rows, 407):
            row = line.split()
            r = self.window[i]
            self.assertEqual(int(row[0]), i)
            self.assertEqual(phase[row[1]](int(row[2])), tuple(r[0x0D1A:0x0D1C]), i)
            self.assertEqual(row[3:5], [str(i >= 448), "False"], i)
            if i in (447, 448):
                self.assertEqual(row[13:], ["False", "True"])
            if i <= 448:
                self.assertEqual(int(row[5]), -1)
                continue
            self.assertEqual((r[0x09DA], r[0x0A46]), (0x1E, 128 if i < 846 else 0), i)
            self.assertEqual(list(map(int, row[5:12])), [
                r[0x09DB], r[0x09EF] & 127, r[0x09EB], coordinates(r, 0x09DD), coordinates(r, 0x09E0),
                velocity(r, 0x09F2), -velocity(r, 0x09F4),
            ], i)
            self.assertEqual(row[12], str(bool(r[0x0A03] & 4)), i)
        self.assertEqual([self.window[i][0x0A7B] for i in (448, 449, 845, 846, 847)], [158, 0, 0, 128, 0])
        self.assertEqual(word(self.window[847], 0x09DA), 0x0200)


if __name__ == "__main__":
    unittest.main()
