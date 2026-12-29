"""B162. Test the public contact box against each X2 USA returning piece.

The b278f85d private test build excludes X3GravityWellLightTests.cs (CS0103).
"""
import os
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x2_moth_scraps import breaks, repair, source, trial
from test_x2_moth_scraps import BOXES, PIECES
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents

B2 = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2GarakutaRobotReviewTests.cs",
    "XSharp.Enemies.X2/Enemies/Functional/GarakutaRobot.cs",
    "XSharp.Enemies.X2/Enemies/Functional/GarakutaPiece.cs",
    "XSharp.Enemies.X2/Enemies/Functional/GarakutaPieceMotion.cs",
    "XSharp.Enemies.X2/X2EnemyDebris.cs",
    "XSharp.Enemies.X2/X2DebrisMotion.cs",
    "XSharp.Enemies.X2/X2ActorDispatcher.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
)

PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
using var fixture=(IDisposable)Activator.CreateInstance(suite);
var engine=(BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
suite.GetMethod("Prepare", instance).Invoke(fixture, [typeof(GarakutaRobot)]);
var body=(GarakutaRobot)suite.GetMethod("Spawn",instance).Invoke(fixture,[typeof(GarakutaRobot)]);
void Spawn(Sprite obj)
{
    obj.Spawn();
    obj.CreateResources();
    obj.NotifySpawn();
    obj.PostSpawn();
}
foreach (byte subtype in new byte[]{0,1,2,3})
{
    var loose=engine.Entities.Create<X2EnemyDebris>().Target;
    loose.Origin=body.Origin;
    loose.FragmentSubtype=(byte)(39+subtype);
    loose.InitializeNative(loose.FragmentSubtype);
    Spawn(loose);
    Console.WriteLine($"fx {subtype} {loose.CheckTouchingEntities} {loose.OriginalState.AnimationFrame} {loose.SpriteSheetName==body.SpriteSheetName}");
    foreach (bool right in new[]{false,true})
    {
        body.Direction=right?Direction.RIGHT:Direction.LEFT;
        var piece=engine.Entities.Create<GarakutaPiece>().Target;
        piece.Initialize(body,subtype,new SnesObjectSlot((ushort)(0x1318+64*subtype),0,0));
        Spawn(piece);
        piece.Origin=(100,100);
        var box=piece.Hitbox;
        int x=box.Center.X.Floor(),y=box.Center.Y.Floor(),w=box.Width.Floor()/2,h=box.Height.Floor()/2;
        var local=(Box)typeof(GarakutaPiece).GetMethod("GetHitbox",instance).Invoke(piece,[]);
        int localX=local.Center.X.Floor();
        if (piece.DefaultDirection!=Direction.RIGHT || Math.Abs(localX)!=Math.Abs(x-100))
            throw new InvalidDataException("Unexpected local direction");
        string hit="", shared="";
        bool intersects(int xx,int yy)=>piece.IntersectsHitbox(new Box(xx-6, yy-14, 12, 28));
        foreach (var (dx,dy) in new[]{(-w-6,0),(w+6,0),(0,-h-14),(0,h+14),
                                          (-w-5,0),(w+5,0),(0,-h-13),(0,h+13),
                                          (-w-7,0),(w+7,0),(0,-h-15),(0,h+15)})
        {
            hit+=intersects(x+dx, y+dy)?"1":"0";
            shared+=intersects(100+localX+dx, y+dy)?"1":"0";
        }
        shared+=intersects(100+localX,y)?"1":"0";
        shared+=intersects(100-localX,y)?"1":"0";
        Console.WriteLine($"piece {subtype} {right} {piece.Direction} {piece.CheckTouchingEntities} {piece.ContactDamage.Floor()} {piece.Motion.Animation.Frame} {piece.SpriteSheetName==body.SpriteSheetName} {x-100} {y-100} {w} {h} {localX} {hit} {shared}");
    }
}
"""


def contacts(base, index, right):
    layer, t, d, pos, _, _ = PIECES[index]
    dx, dy, w, h = BOXES[index]
    if right:
        dx = -dx
    attr = (base.byte(d+17) & 191) | (64 if right else 0)
    for ox, oy in ((-w-6, 0), (w+6, 0), (0, -h-14), (0, h+14),
                   (-w-5, 0), (w+5, 0), (0, -h-13), (0, h+13),
                   (-w-7, 0), (w+7, 0), (0, -h-15), (0, h+15), (0, 0), (-2*dx, 0)):
        x, y = pos[0]+dx+ox, pos[1]+dy+1+oy
        _, events = trial(base, t, (x, y), setup=((d+17, attr),), piece=d)
        hits = source(events)
        if hits and hits != [(d, pos, 16, 15)]:
            raise ValueError(f"Different contact at layer {layer}, visit {t}, ({x},{y})")
        yield "1" if hits else "0"


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_B2_BUILD"),
                     "Supply X2 USA and the b278f85d .NET 9 test assemblies")
class ManagedScraps(unittest.TestCase):
    def test_effects_and_linked_public_boxes_against_each_rom_anchor(self):
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"]).resolve(strict=True)
        rows = iter(run_control(build, PROGRAM, documents(build, SOURCES, revision=B2),
                                x2_enemies=True, x2_gameplay=True))
        base = breaks(load_game("X2"))
        saved = {1: repair(base[82], 82, 175, (175,))[0],
                 2: repair(base[93], 93, 171, (171,))[0]}
        for index, (layer, t, _, _, _, frame) in enumerate(PIECES):
            self.assertEqual(next(rows), f"fx {index} False {frame} True")
            for right in (False, True):
                dx, dy, w, h = BOXES[index]
                direction = "RIGHT" if right else "LEFT"
                local = -dx if right else dx
                prefix, hits = next(rows).rsplit(" ", 1)
                self.assertEqual(prefix, f"piece {index} {right} {direction} True 1 {frame} True "
                                 f"{-dx} {dy} {w} {h} {local} 000011110000")
                cpu = "".join(contacts(saved[layer][t], index, right))
                self.assertEqual(cpu, "1111111100001" + ("0" if index == 1 else "1"))
                expected = ("0000" + cpu[4:] if right else
                            "10001000100001" if index == 1 else "10001011100011")
                self.assertEqual(hits, expected)
        self.assertIsNone(next(rows, None))


if __name__ == "__main__":
    unittest.main()
