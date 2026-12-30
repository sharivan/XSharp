"""B168. Compare isolated ca446c28 receiver calls and the real signed buster poses."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x2_quartz_contact import LIST, opening, single_response
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents

REVISION='ca446c283199bf107b5a92f8aff9a1259dec39bd'
SOURCES=(
 'XSharp.Tests/X2MagnaQuartzTests.cs',
 'XSharp.Tests/X2CrystalBlockTests.cs',
 'XSharp.Tests/X2EncounterTerrain.cs',
 'XSharp.Enemies.X2/Enemies/Functional/MagnaQuartz.cs',
 'XSharp.Enemies.X2/Enemies/Functional/QuartzSatellite.cs',
 'XSharp.Enemies.X2/Enemies/Functional/X2RoomEnemy.cs',
 'XSharp/Engine/Entities/Entity.cs',
 'XSharp/Engine/Entities/Weapons/Weapon.cs',
 'XSharpShared/Engine/Players/X2/X2BusterControl.cs',
 'XSharpShared/Math/Fixed/Geometry/Box.cs',
)

PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Enemies;
using XSharp.Enemies.X2;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var start = suite.GetMethod("StartQuartz",instance);
var step = suite.GetMethod("StepCrystalRoom",instance);
_ = hidden;
using var fixture=(IDisposable)Activator.CreateInstance(suite);
var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
var body=(MagnaQuartz)start.Invoke(fixture,[]);
var sat=engine.Entities.OfType<QuartzSatellite>().Single();
step.Invoke(fixture,[sat,2]);
Console.WriteLine($"origin {body.Origin.X.Floor()} {body.Origin.Y.Floor()} {sat.Origin.X.Floor()} {sat.Origin.Y.Floor()} {sat.Hitbox.Center.X.Floor()} {sat.Hitbox.Center.Y.Floor()} {sat.ReflectShots}");
for(int id=0;id<38;id++)
    Console.WriteLine($"table {id} {MagnaQuartz.UsesOuterArea(id)} {MagnaQuartz.Response(id,false)} {MagnaQuartz.Response(id,true)}");
foreach(byte kind in new byte[]{0,3,10,103})
foreach(bool right in new bool[]{false,true})
{
    bool moving=kind==103;
    byte id=moving ? (byte)3 : kind;
    Box local;
    if(id==10)local=new X2SpinWheelControl().Hitbox;
    else
    {
        var control=new X2BusterControl();
        control.Initialize(id,6,right,(2889,900));
        for(int i=0; i<(moving ? 6 : 1); i++) control.Step((2864,908),2816,784);
        local=control.Hitbox;
    }
    Console.WriteLine($"box {kind} {right} {local.Left.Floor()} {local.Top.Floor()} {local.Right.Floor()} {local.Bottom.Floor()}");
    int xmin=moving ? (right ? -25 : -43) : id==3 ? (right ? -26 : -20) : id==0 ? -14 : -33;
    int xmax=moving ? (right ? 43 : 25) : id==3 ? (right ? 20 : 26) : id==0 ? 14 : 33;
    int ymin=moving ? -34 : id==3 ? -25 : id==0 ? -20 : -49;
    int ymax=moving ? 26 : id==3 ? 17 : id==0 ? 12 : 49;
    var probe = new QuartzTest { Alive=true, Damage=1, NativeWeaponIndex=id, Local=local };
    foreach(var (dx,dy) in new[]{(xmin-1,0),(xmin,0),(xmin+1,0),(xmax-1,0),(xmax,0),(xmax+1,0),
                                (0,ymin-1),(0,ymin),(0,ymin+1),(0,ymax-1),(0,ymax),(0,ymax+1),(0,0)})
    {
        probe.Origin=body.PixelOrigin+(dx,dy);
        bool outer=X2BusterControl.Intersects(probe.Hitbox,body.Hitbox);
        bool inset=probe.IntersectsHitbox(body.PixelOrigin+new Box(-10,-16,20,24));
        Console.WriteLine($"edge {kind} {right} {dx} {dy} {outer} {inset}");
    }
}
var controlShot = new QuartzTest { Alive=true, Damage=1, NativeWeaponIndex=0, Local=new Box(-4,-4,8,8) };
foreach(var (dx,dy) in new[]{(-14,0),(14,0),(0,-20),(0,12),(-14,-8),(14,-8),(-13,-20),(13,12),(0,0),(0,0)})
{
    controlShot.Origin=body.PixelOrigin+(dx,dy);
    controlShot.Hit(body);
    Console.WriteLine($"hit {dx} {dy} {body.Health.Floor()} {body.HitTicks} {controlShot.Notified} {controlShot.Last}");
}
controlShot.Origin=sat.PixelOrigin;
controlShot.Hit(sat);
Console.WriteLine($"drone {sat.Health.Floor()} {controlShot.Reflected}");
sealed class QuartzTest : Weapon, INativeWeaponAttack
{
    public OriginalGame WeaponGame=>OriginalGame.X2;
    public byte NativeWeaponIndex {get;set;}
    public bool UsesOriginalWeaponDamage=>true;
    public Box Local;
    public int Notified, Last, Reflected;
    protected override Box GetHitbox()=>Local;
    protected override void OnHit(Enemy target,FixedSingle value){Notified++;Last=value.Floor();}
    public override void Reflect()=>Reflected++;
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_CA_BUILD"),
                     "Supply X2 USA, ca446c28 test assemblies and .NET 9")
class QuartzManaged(unittest.TestCase):
    def test_selector_compiled_bounds_and_receiver(self):
        p = opening(load_game("X2"))
        build = Path(os.environ["XSHARP_TEST_CA_BUILD"]).resolve(strict=True)
        result = run_control(build, PROGRAM, documents(build, SOURCES, revision=REVISION),
                             x2_gameplay=True, x2_enemies=True)
        rows = iter(result)
        self.assertEqual(next(rows), "origin 2992 908 2998 913 2997 913 True")
        for column in range(38):
            values = [single_response(p, column, blocked)[2] for blocked in (False, True)]
            self.assertEqual(next(rows), f"table {column} {column in LIST} {values[0]} {values[1]}")

        # 103 labels the later pose of weapon 3. It is not a weapon ID.
        for kind, offset, half_x, half_y in ((0, 0, 4, 4), (3, 3, 13, 9), (10, 0, 9, 9), (103, -9, 24, 18)):
            for right in (False, True):
                x = offset if right else -offset
                self.assertEqual(next(rows), f"box {kind} {right} {x-half_x} {-half_y} {x+half_x} {half_y}")
                differences = []
                for _ in range(13):
                    tag, code, side, dx, dy, outer, inner = next(rows).split()
                    self.assertEqual((tag, int(code), side), ("edge", kind, str(right)))
                    a, b = int(dx)+x, int(dy)
                    self.assertEqual(outer, str(abs(a) <= 24+half_x and abs(b) <= 40+half_y))
                    self.assertEqual(inner, str(abs(a) < 10+half_x and abs(b+4) < 12+half_y))
                    if kind != 10 and inner != str(abs(a) <= 10+half_x and abs(b+4) <= 12+half_y):
                        differences.append((a, b))
                self.assertEqual(differences, [] if kind == 10 else [
                    (-10-half_x, 0), (10+half_x, 0), (x, -16-half_y), (x, 8+half_y)])
        for x, y in ((-14, 0), (14, 0), (0, -20), (0, 12), (-14, -8), (14, -8), (-13, -20), (13, 12)):
            self.assertEqual(next(rows), f"hit {x} {y} 20 0 0 0")
        self.assertEqual(list(rows), ["hit 0 0 19 59 1 1", "hit 0 0 19 59 2 0", "drone 127 1"])


if __name__ == "__main__":
    unittest.main()
