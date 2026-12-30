"""Probe the central tube from a normal X2 actor and an altered stage tile."""
from hashlib import sha256
import os
import unittest
from pathlib import Path
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from test_x2_pararoid_draw_managed import B2
from test_x2_moth_glass import STAGE
import linux_x2_pararoid_order as room


SOURCES = (
 "XSharpShared/Engine/Levels/PaletteAnimationData.cs",
 "XSharp/Engine/Entities/Logical/PaletteAnimation.cs",
 "XSharp/Engine/Entities/Entity.cs",
 "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X2EncounterTerrain.cs",
 "XSharp.Tests/X2CameraEnemyPoolTests.cs", "XSharp.Tests/X2PararoidS38SmokeTests.cs",
 "XSharp.Tests/NativeEventActivationTests.cs", "XSharp.Tests/LevelPackageTests.cs",
 "XSharp/Engine/World/Layout.cs", "XSharp/Engine/World/World.cs",
 "XSharp/Engine/IO/LevelPackage.cs", "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/BaseEngine.cs",
 "XSharp.Enemies.Common/EnemyDefinition.cs",
 "XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs",
 "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Opening.cs",
 "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs",
)
PROGRAM = r"""
using XSharp.Enemies.X2;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Logical;
using System.Text.Json;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using System.Security.Cryptography;
""" + SYMBOL_CHECK + r"""
var data = File.ReadAllBytes(Console.ReadLine()!);
if (Convert.ToHexString(SHA256.HashData(data))!=Console.ReadLine()) throw new InvalidDataException("Stage archive");
var fixture = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
foreach (bool limited in new[]{false, true})
// -3 retires the program at the crack, -2 omits it and -1 leaves it running.
// 0 through 7 substitute one custom map while the program is running.
foreach (int custom in Enumerable.Range(-3, 11))
{
    using var suite = (IDisposable)Activator.CreateInstance(fixture)!;
    var engine = (BaseEngine)fixture.GetField("engine", instance)!.GetValue(suite)!;
    object Call(string name, params object[] args) => fixture.GetMethod(name, instance)!.Invoke(suite, args)!;
    T Get<T>(string name) => (T)typeof(BaseEngine).GetField(name, instance)!.GetValue(engine)!;
    Call("PrepareX2CameraPool", limited);
    var def=(EnemyDefinition)Call("Prepare", typeof(PararoidS38));
    var package=LevelPackage.Read(new MemoryStream(data));
    Call("EncounterTerrain", package, new Box(2816,256,256,256));
    var trigger=package.Entries["events/native.json"][62];
    var origin=new Vector(trigger.GetProperty("x").GetInt32(),trigger.GetProperty("y").GetInt32());
    var actor=engine.Entities.Create<PararoidS38>(def.PlacementParameters(0,origin)).Target;
    Call("Target");
    engine.Player.Origin=(2890,432);
    engine.Camera.LeftTop=(2816,256);
    Call("Set","cameraConstraints",new List<Vector>());
    var actions=Get<Dictionary<string,PrecacheAction>>("precacheActions");
    foreach(var type in new[]{typeof(PararoidS38Arena), typeof(PararoidS38Assembly)})
        actions[type.AssemblyQualifiedName!]=new(type){ Called=true };
    actor.Spawn();
    engine.CompleteGameplaySpawns();
    var layout=engine.World.ForegroundLayout;
    var opening=actor.Assembly!.Opening;
    Vector Pos(int i)=>(2912+(i%4)*16,336+(i/4)*16);
    var intact=new[]{243,19,20,246,243,21,22,246};
    if(custom>=0) layout.SetMapLocal(Pos(custom),engine.ResolveLevelMap("ForegroundTilemap",257));
    int Snapshot(bool reverted = false)
    {
        int mask=0;
        for(int i=0;i<8;i++)
        {
            var current=layout.GetMapFrom(Pos(i));
            if(current==engine.ResolveLevelMap("ForegroundTilemap",0x17+i)) mask|=1<<i;
            else if(current!=engine.ResolveLevelMap("ForegroundTilemap",!reverted && i==custom?257:intact[i]))
                throw new InvalidDataException("Unexpected cell "+i);
        }
        foreach(var xy in new Vector[]{(2880,336),(2976,352)})
            if(layout.GetMapFrom(xy)!=engine.ResolveLevelMap("ForegroundTilemap",257))
                throw new InvalidDataException("Neighbor changed");
        return mask;
    }
    const string path="animations/palette-1E.json";
    var animation=package.Entries[path].Deserialize<PaletteAnimationData>()!;
    var info=package.Entries["entities/entities.json"].EnumerateArray().Select(x=>x.GetProperty("Properties"))
        .Single(obj=>obj.TryGetProperty("Program",out var prog)&&prog.GetString()==path);
    if(animation.FirstColor!=71||animation.Frames.Length!=2||
       !info.GetProperty("SpawnOnCameraColumn").GetBoolean()) throw new InvalidDataException(path);
    actions[typeof(PaletteAnimation).AssemblyQualifiedName!]=new(typeof(PaletteAnimation)){Called=true};
    PaletteAnimation? color=null;
    Console.WriteLine($"run {limited} {custom} {Snapshot()}");
    // n=2 is the first Assembling call. n=220 is the native +284 control.
    for(int n=1;n<=360;n++)
    {
        if(n==220 && custom!=-2)
        {
            color=engine.Entities.Create<PaletteAnimation>(new
            {
                Program=path, Origin=new Vector(2816,384), SpawnOnCameraColumn=true,
                ActivationBounds=new Box(2688,256,383,255), RequireLivingPlayer=false
            }).Target;
            color.Prepare(animation);
            color.CameraEventSlotAddress=0x1858;
            color.Spawn();
            engine.CompleteGameplaySpawns();
            color.RestoreClock(0,2,false);
        }
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        engine.CompleteGameplaySpawns();
        if(color!=null&&n<=237)
        {
            // Isolate a cancellation at the same point in the two actor passes.
            if(custom==-3 && n==220) color.Kill();
            color.AdvanceSequence();
            Console.WriteLine($"palette {n} {color.Alive} {color.MarkedToRemove} {color.AnimationFrame} {color.Remaining}");
        }
        Console.WriteLine($"step {n} {opening.Phase} {actor.PixelOrigin.X.Floor()} {actor.PixelOrigin.Y.Floor()} {actor.Visible} {Snapshot()}");
        if(opening.Phase==PararoidS38OpeningPhase.Handoff)break;
    }
    var changes=layout.CaptureMapChanges();
    layout.ResetMapChanges();
    int reverted=Snapshot(true);
    layout.RestoreMapChanges(changes);
    Console.WriteLine($"reset {reverted} {Snapshot()}");
}
"""


def sample(folder):
    folder = Path(folder).resolve(strict=True)
    stage = Path(os.environ.get("XSHARP_TEST_X2_MOTH_LEVEL", folder.parents[3]/STAGE))
    expected = sha256(source_bytes(STAGE, revision=B2)).hexdigest().upper()
    rows = (*documents(folder, SOURCES, revision=B2), str(stage.resolve(strict=True)), expected)
    return run_control(folder, PROGRAM, rows, x2_enemies=True)


@unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD") and os.getenv("XSHARP_TEST_PARAROID_DISPLAY"),
                     "Requires the b278f85d test build and the private first room")
class Glass(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        folder = Path(os.environ["XSHARP_TEST_PARAROID_DISPLAY"])/"normal"
        low, _, _, _ = room.receipt(folder, "normal")
        cls.native = [room.block(low, n) for n in range(65, 404)]
        cls.trials = {}
        for line in sample(os.environ["XSHARP_TEST_B2_BUILD"]):
            kind, *args = line.split()
            if kind == "run":
                policy, variant, initial = args
                key = (policy, int(variant))
                if initial != "0" or key in cls.trials:
                    raise ValueError("Unexpected initial maps or repeated run")
                cls.trials[key] = {"step": [], "palette": [], "reset": []}
            else:
                cls.trials[key][kind].append(args)

    def test_same_opening_for_each_loader_and_custom_replacement(self):
        self.assertEqual(set(self.trials), {(b, k) for b in ("False", "True") for k in range(-3, 8)})
        for (_, variant), data in self.trials.items():
            self.assertEqual(len(data["step"]), 339)
            missed, changes = [], []
            for n, (args, w) in enumerate(zip(data["step"], self.native, strict=True), 1):
                step, phase, x, y, visible, mask = args
                self.assertEqual(int(step), n)
                if n == 1 or phase != data["step"][n-2][1]:
                    changes.append((n, phase))
                self.assertEqual((int(x), int(y)), (room.u16(w, 0xD1D), room.u16(w, 0xD20)))
                self.assertEqual(int(mask), 255 if variant < 0 and n >= 220 else 0)
                self.assertEqual(visible, "False" if n == 1 else "True")
                if (visible == "True") != bool(w[0xD26] & 128):
                    missed.append(n+64)
            self.assertEqual(changes, [(1, "Waiting"), (2, "Assembling"), (220, "Rising"),
                                       (242, "Falling"), (279, "Settling"), (339, "Handoff")])
            self.assertEqual(missed, list(range(344, 403, 2)))
            self.assertEqual(data["reset"], [["0", "255" if variant < 0 else "0"]])

    def test_live_and_retired_palette_clocks(self):
        for (_, variant), data in self.trials.items():
            rows = data["palette"]
            if variant == -2:
                self.assertEqual(rows, [])
                continue
            self.assertEqual([int(r[0]) for r in rows], list(range(220, 238)))
            if variant == -3:
                self.assertEqual([(int(r[3]), int(r[4])) for r in rows], [(0, 2)]*18)
                self.assertTrue(all(r[1] == "False" or r[2] == "True" for r in rows))
            else:
                for n, (_, alive, removing, frame, remaining) in enumerate(rows):
                    self.assertEqual((alive, removing), ("True", "False"))
                    self.assertEqual((int(frame), int(remaining)), (((n+7)//8) % 2, 8-(n+7)%8))


if __name__ == "__main__":
    unittest.main()
