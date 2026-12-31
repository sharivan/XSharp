"""P04. Test X2 Sea Canthller's live gate control and its movie trace projection.

The private b278f85d build excludes X3GravityWellLightTests.cs (CS0103).
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from annotated_routines import ROOT
from managed_field_symbols import SYMBOL_CHECK, current_documents, documents, source_bytes

B2 = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Demos/MovieSceneTrace.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Player.X2ArmorFollowers.cs",
    "XSharp/Engine/Entities/Player.X2ScenePresentation.cs",
    "XSharp/Engine/Entities/PlayerX1AirPresentation.cs",
    "XSharp/Engine/Entities/PlayerX1GunPose.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/Players/X2PlayerWaitControl.cs",
    "XSharp/Engine/Players/X2PlayerWaitAdapter.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthller.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs",
    "XSharp.Tests/SeaCanthllerGateTests.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs",
)

PROGRAM = r"""
#nullable disable
using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var package=LevelPackage.Read(Console.ReadLine());
var type=tests.GetType("XSharp.Tests.LadderGapPhysicsTests",true);
var cell=typeof(Player).GetMethod("X2FollowerCell",instance);
var age=typeof(Player).GetField("x1FallGunAge",instance);
var state=typeof(MovieSceneTrace).GetMethod("PlayerControllerState",instance);
var constructor=typeof(MovieSceneTrace).GetConstructors(instance).Single();
foreach (bool scheduled in new[]{true,false})
{
    using var fixture=(IDisposable)Activator.CreateInstance(type);
    var pair=(ITuple)type.GetMethod("ApproachSeaCanthllerGate",instance).Invoke(fixture,null);
    var player=(Player)pair[0];
    var gate=pair[1];
    var tick=player.GetType().GetMethod("Tick",instance);
    var advance=gate.GetType().GetMethod("Advance",instance);
    var owner=gate.GetType().GetField("gateWait",instance);
    var engine=(BaseEngine)type.GetField("engine",instance).GetValue(fixture);
    var custom=typeof(BaseEngine).GetField("customLevel",instance);
    var before=custom.GetValue(engine);
    var metadata=new JsonLevelLoader(package);
    engine.PlayerProfile=PlayerProfile.X2;

    var trace=constructor.Invoke([engine,null,"",Stream.Null]);
    age.SetValue(player,byte.Parse(Console.ReadLine()));
    for(int n=238; n<=468; n++)
    {
        int[] input=Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
        var keys=input[0] switch {0 => Keys.NONE, 256 => Keys.RIGHT, _ => throw new InvalidDataException()};
        var wait=(X2PlayerWaitControl)owner.GetValue(gate);
        bool claimed=engine.GetPlayerControlSource(player)==gate;
        bool dispatch=!scheduled || input[1]!=0;
        if(n>238 && dispatch)tick.Invoke(player,[keys,true]);
        if(dispatch)advance.Invoke(gate,[313,false]);
        bool next=engine.GetPlayerControlSource(player)==gate;
        // Use the real stage identity on the trace reads. Physics stays in the
        // translated fixture and never starts the resource-backed splash effect.
        custom.SetValue(engine,metadata);
        if(engine.CurrentGame!=OriginalGame.X2 || package.Stage!=3)
            throw new InvalidOperationException("Wrong scene");
        var pose=((byte? Image,byte? Ticks))cell.Invoke(player,null);
        var row=state.Invoke(trace,[player]);
        object field(string k)=>row.GetType().GetProperty(k).GetValue(row);
        var air=(Player.X1AirPose?)field("air");
        if(field("x2Scene")!=null || player.X2ScenePresentation!=null)
            throw new InvalidOperationException("A scene projection is now present");
        if(air!=null && new[]{"armorImage","dashImage","landing","ladderRequest","groundRequest",
                "request","wall","stand"}.Any(k=>field(k)!=null))
            throw new InvalidOperationException("Trace precedence changed");
        int x=player.Origin.X.RawValue>>8;
        int y=(player.Origin.Y.RawValue>>8)+1024*256;
        int vx=player.Velocity.X.RawValue>>8;
        int vy=player.Velocity.Y.RawValue>>8;
        Console.WriteLine($"{n} {field("controllerName")} {x} {y} {vx} {vy} {claimed} {next} {wait?.Snapshot.Phase.ToString()??"-"} {wait?.Image??255} {wait?.Snapshot.Remaining??255} {field("x2Scene")==null} {air?.Image??255} {air?.Ticks??255} {pose.Image??255} {pose.Ticks??255} {player.X2TransferImage??255} {player.PhysicalKeys==Keys.RIGHT} {field("InputLocked")}");
        custom.SetValue(engine,before);
    }
}
"""

FIRST, LAST = 238, 468


def cases(folder):
    from linux_x2_sea_timing import receipt, block
    from native_x2_moth_slope import pads

    low, rows, _ = receipt(folder)
    memory = {n: block(low, n) for n in range(152, LAST+1)}
    keys = pads(folder/"recording.bk2", 6086)
    selected = [n for n, pc, *_ in rows if pc == 0xCEA4 and 153 <= n <= LAST]
    return memory, keys, selected


def compare(build, frames, keys, selected, *, current=False):
    inputs = list(current_documents(build, SOURCES) if current else documents(build, SOURCES, revision=B2))
    name = "XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel"
    if (ROOT/name).read_bytes() != source_bytes(name, revision=B2):
        raise ValueError("Recheck the X2 stage 03 package")
    inputs.append(str(ROOT/name))
    for _ in range(2):
        inputs.append(str(sum(n <= FIRST for n in selected)))
        inputs.extend(f"{keys[n-1]} {int(n in selected)}" for n in range(FIRST, LAST+1))
    return run_control(build, PROGRAM, inputs, x2_enemies=True)


def position(w):
    return [int.from_bytes(w[i:i+3], "little") for i in (0x09DC, 0x09DF)]


def motion(w):
    horizontal, vertical = [int.from_bytes(w[i:i+2], "little", signed=True) for i in (0x09F2, 0x09F4)]
    return [*position(w), horizontal, -vertical]


def pose(w):
    return [w[0x09EF] & 127, w[0x09EB]]


def verify(test, outputs, frames, keys, selected):
    effective = [n for n in selected if FIRST <= n <= LAST]
    test.assertEqual(len(effective), 226)
    test.assertEqual(selected[:86], list(range(153, 239)))
    test.assertEqual(frames[152][0x09DA:0x09DC], bytes((8, 0)))
    for n in selected[:86]:
        test.assertEqual(frames[n][0x09DA:0x09DC], bytes((8, 2)))
    test.assertEqual(pose(frames[FIRST]), [27, 2])
    test.assertEqual([t for t in range(FIRST, LAST+1) if keys[t-1]], list(range(248, 256)))
    for scheduled in (True, False):
        release = 467 if scheduled else 462
        grounded = 286 if scheduled else 281
        motion_divergence, owner_divergence = [], []
        for n in range(FIRST, LAST+1):
            row = next(outputs).split()
            tag = scheduled, n
            test.assertEqual(int(row[0]), n, tag)
            test.assertEqual(row[1], "FALL" if n < grounded else "STAND", tag)
            test.assertEqual(row[6:8], [str(FIRST < n <= release), str(n < release)], tag)
            test.assertEqual(row[17:], [str(keys[n-1] == 256), "False"], tag)
            mapped = n if scheduled else effective[min(n-FIRST, len(effective)-1)]
            observed = list(map(int, row[2:6]))
            test.assertEqual(observed, motion(frames[mapped]), tag)
            if observed != motion(frames[n]):
                motion_divergence.append(n)
            if FIRST < n <= release:
                test.assertEqual(row[8], "Air" if n < grounded else "Grounded", tag)
                owner = list(map(int, row[9:11]))
                test.assertEqual(owner, pose(frames[mapped]), tag)
                if owner != pose(frames[n]):
                    owner_divergence.append(n)
            else:
                test.assertEqual(row[8:11], ["-", "255", "255"], tag)
            test.assertEqual(row[11], "True", tag)  # No x2Scene in the trace.
            if n < grounded:
                test.assertEqual(list(map(int, row[12:17])), [27, 2, 27, 2, 27], tag)
            if not scheduled and n == 249:
                test.assertEqual((observed, motion(frames[n])),
                                 ([80364, 303700, 0, 330], [80364, 303370, 0, 297]))
            if not scheduled and n == 281:
                test.assertEqual((observed[1], pose(frames[n]), owner),
                                 (323469, [27, 4], [0, 80]))
        test.assertEqual(motion_divergence, [] if scheduled else list(range(249, 285))+list(range(463, 468)))
        test.assertEqual(owner_divergence, [] if scheduled else list(range(281, 463)))
    test.assertIsNone(next(outputs, None))


@unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD") and os.getenv("XSHARP_TEST_SEA_TIMING"),
                     "Set XSHARP_TEST_B2_BUILD and XSHARP_TEST_SEA_TIMING")
class SeaManagedWait(unittest.TestCase):
    def test_recorded_dispatch_and_every_display(self):
        data = cases(Path(os.environ["XSHARP_TEST_SEA_TIMING"]))
        outputs = compare(Path(os.environ["XSHARP_TEST_B2_BUILD"]), *data)
        verify(self, iter(outputs), *data)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SEA_ENGINE") and os.getenv("XSHARP_TEST_SEA_TIMING"),
                     "Set XSHARP_TEST_SEA_ENGINE and XSHARP_TEST_SEA_TIMING")
class SeaCurrentWait(unittest.TestCase):
    def test_live_wait_controller_and_unscheduled_control(self):
        data = cases(Path(os.environ["XSHARP_TEST_SEA_TIMING"]))
        outputs = compare(Path(os.environ["XSHARP_TEST_SEA_ENGINE"]), *data, current=True)
        verify(self, iter(outputs), *data)


if __name__ == "__main__":
    unittest.main()
