"""G03. Compare long X2 controller visits, blocked contacts and numeric response on ca446c28."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
import native_x2_solar_weapons as solar
from test_x2_croaker_hop import material

REVISION = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
FAMILIES = ("MagnetMine", "SonicSlicer", "SilkShot")
SOURCES = (
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X2ScriptedWeapon.cs",
    "XSharp/Engine/NativeX2SpecialWeapons.cs",
    "XSharp/Engine/Players/NativeSpecialWeaponArt.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
    *(f"XSharp/Engine/Players/X2{name}Control.cs" for name in FAMILIES),
    *(f"XSharp/Engine/Entities/Weapons/X2{name}Weapon.cs" for name in FAMILIES),
)

PROGRAM = r"""
#nullable disable
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Weapons;
using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

""" + SYMBOL_CHECK + r"""
_ = tests;
_ = hidden;
var receiver = new SoleSolar();
var resolve = receiver.GetType().GetMethod("GetWeaponDamage",instance);
var programs=Environment.GetEnvironmentVariable("XSHARP_TEST_X2_WEAPON_PROGRAMS")!;
var cells=Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
CollisionData Cell(int x, int y)
{
    int tx=x/16-34, ty=y/16-40;
    if (tx<0 || ty<0 || tx>=48 || ty>=40) throw new InvalidDataException($"Missing material at {x}/{y}");
    return (CollisionData)cells[ty*48+tx];
}

while (Console.ReadLine() is string line)
{
    var info=line.Split(' ').Select(int.Parse).ToArray();
    int weapon=info[0], length=info[2];
    bool full=info[1]!=0;
    string family=weapon==14 ? "MagnetMine" : weapon==10 ? "SonicSlicer" : "SilkShot";
    X2ScriptedWeapon attacker=weapon switch
    {
        10 => new X2SonicSlicerWeapon(),
        6 => new X2SilkShotWeapon(),
        14 => new X2MagnetMineWeapon(),
        _ => throw new InvalidDataException()
    };
    attacker.Charged=full;
    foreach (var member in weapon!=6 ? new byte[] {0} : full ? new byte[] {8} : new byte[] {0,1})
    {
        attacker.Member=member;
        var amount=(FixedSingle)resolve.Invoke(receiver,[attacker,attacker.BaseDamage]);
        Console.WriteLine($"D {weapon} {(full?1:0)} {member} {attacker.NativeWeaponIndex} {attacker.BaseDamage.Floor()} {amount.Floor()}");
    }
    using var stream=File.OpenRead(Path.Combine(programs, family+".bin"));
    var art=new NativeSpecialWeaponArt(stream,OriginalGame.X2,(byte)weapon);
    // Ask the controller to respond only at recorded arrivals for which CanDamage is still true.
    var calls=new HashSet<(int,int)>();
    for(int i=3;i<info.Length;i+=2) calls.Add((info[i],info[i+1]));
    const int x=776,y=840;
    Vector at=new(968,894);
    Vector Zero=Vector.NULL_VECTOR;
    int Raw(FixedSingle f)=> f.RawValue>>8;
    void Row(int t, int slot, int routine,int phase,Vector position,Vector speed,bool valid,int extra,int last=0)
    {
      Console.WriteLine($"{weapon} {(full?1:0)} {t} {slot} {routine} {phase} {Raw(position.X)} {Raw(position.Y)} {Raw(speed.X)} {Raw(speed.Y)} {(valid?1:0)} {extra} {last}");
    }
    if(weapon==14){
      X2MagnetMineControl s = new();
      s.Begin(art,at,false,full,x,y);
      for(int t=0;t<length+5&&s.Alive;t++){
        if(t>0)s.Step(art,x,y,t+143,false,false,_=>false,Cell,_=>false);
        if(!s.Alive)break;
        Row(t,0,s.Routine,s.Phase,s.Origin,s.Velocity,s.CanDamage,s.ScanBlocked?1:0,s.Exploding?1:0);
        if (s.CanDamage && calls.Contains((t,0))) s.Contact();
      }
    }else if (weapon==10){
      X2SonicSlicerControl[] s=new X2SonicSlicerControl[5];
      s[0].Begin(art,at,false,full,0,x,y);
      for(int t=0;t<length+5;t++){
        for(int i=0;i<5;i++){
          ref var a=ref s[i];
          if(!a.Alive)continue;
          if(t>0)a.Step(art,x,y,Cell);
          if(!a.Alive)continue;
          Row(t,i,a.Routine,a.Phase,a.Origin,a.Velocity,a.CanDamage,a.ScanBlock,a.Split);
          if(a.CanDamage && calls.Contains((t,i)))
          {
            a.Contact();
            Console.WriteLine($"S {t} {i} {a.Routine} {a.Phase} {a.ScanBlock}");
          }
          if(i==0 && a.Split>0){
            for(int k=1;k<=a.Split;k++){
              ref var other=ref s[k];
              other.Begin(art,a.Origin,false,full,(byte)(1+a.Split-k),x,y);
              Row(t,k,other.Routine,other.Phase,other.Origin,other.Velocity,other.CanDamage,other.ScanBlock,other.Split);
              if(other.CanDamage && calls.Contains((t,k)))other.Contact();
            }
            break;
          }
        }
      }
    }else{
      var s=new X2SilkShotControl[9];
      // Charged members begin at X, then follow the muzzle. Split members use integer coordinates.
      if(!full)s[0].Begin(art,at,false,false,0,false,0,0,false,x,y,()=>0);
      else for(int k=1;k<=8;k++)s[k].Begin(art,new Vector(968,888),false,true,(byte)(9-k),true,0,0,false,x,y,()=>0);
      for(int t=0;t<length+5;t++){
        for(int i=0;i<9;i++){
          ref var a=ref s[i];
          if(!a.Alive)continue;
          if(t>0)a.Step(art,new(at,Zero,false,false),143+t,x,y,Cell,()=>0);
          if(!a.Alive)continue;
          Row(t,i,a.Routine,a.Phase,a.Origin,a.Velocity,a.CanDamage,a.Count,a.Debit?1:0);
          if(a.CanDamage && calls.Contains((t,i)))a.Contact();
          if(a.Split){
            for(int k=1;k<=4;k++){
              ref var other=ref s[k];
              other.Begin(art,a.Origin.RoundToFloor(),false,false,(byte)(5-k),false,0,0,false,x,y,()=>0);
              Row(t,k,other.Routine,other.Phase,other.Origin,other.Velocity,other.CanDamage,other.Count,0);
              if(other.CanDamage && calls.Contains((t,k)))other.Contact();
            }
            break;
          }
        }
      }
    }
}
"""


def inputs(build, image, cases):
    yield from documents(build, SOURCES, revision=REVISION)
    # The private material window is regenerated for this control and passed directly over stdin.
    p = solar.command(image)
    yield " ".join(str(material(p, x*16, y*16)) for y in range(40, 80) for x in range(34, 82))
    for (selector, full), rows in cases.items():
        data = [selector, int(full), len(rows)]
        for r in rows:
            for hit in r.impacts:
                data.extend((r.age, (hit.before.address-solar.WEAPON)//64))
        yield " ".join(map(str, data))


@unittest.skipUnless(all(os.getenv(k) for k in ("XSHARP_TEST_ROM_X2", "XSHARP_TEST_CA_BUILD",
                                              "XSHARP_TEST_X2_WEAPON_PROGRAMS")),
                     "Requires the approved X2 image, ca446c28 test build and private weapon programs")
class CompiledSolarWeapons(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        build = Path(os.environ["XSHARP_TEST_CA_BUILD"]).resolve(strict=True)
        cls.cases = {(s, c): solar.series(image, s, c) for s in solar.SELECTIONS for c in (False, True)}
        cls.managed, cls.amounts, cls.contacts = {}, [], []
        for line in run_control(build, PROGRAM, inputs(build, image, cls.cases), x2_gameplay=True, x2_enemies=True):
            fields = line.split()
            if fields[0] == "D":
                cls.amounts.append(tuple(map(int, fields[1:])))
            elif fields[0] == "S":
                cls.contacts.append(tuple(map(int, fields[1:])))
            else:
                key = tuple(map(int, fields[:4]))
                if key in cls.managed:
                    raise AssertionError(f"Duplicate managed visit {key}")
                cls.managed[key] = tuple(map(int, fields[4:]))

    def test_every_occupied_update_and_contact_gate(self):
        native, arrivals, terminal = {}, set(), set()
        for (selector, full), rows in self.cases.items():
            for row in rows:
                def key(addr):
                    return selector, int(full), row.age, (addr-solar.WEAPON)//64
                for slot in row.slots:
                    native[key(slot.address)] = slot
                arrivals.update(key(h.before.address) for h in row.impacts)
                terminal.update(key(addr) for addr, _ in row.terminal)
        self.assertEqual((len(native), len(arrivals), len(terminal)), (1666, 19, 18))
        self.assertEqual(native.keys(), self.managed.keys())
        phases, scan = [], []
        for key, slot in native.items():
            routine, phase, x, y, vx, vy, allowed, _, _ = self.managed[key]
            self.assertEqual((routine, x, y, vx, vy),
                             (slot.routine, slot.x256, slot.y256, slot.vx256, slot.vy256), key)
            if phase != slot.phase:
                phases.append((*key, slot.phase, phase))
            if bool(allowed) != (slot.inhibit == 0):
                scan.append(key)
        self.assertEqual(phases, [(10, 1, age, 3, 0, 4) for age in range(64, 82)]
                         + [(14, 0, age, 0, 2, 0) for age in range(26, 50)])
        self.assertEqual(set(scan)-terminal,
                         {(10, 1, age, 3) for age in (65, 67, 69, 73, *range(74, 81))})
        self.assertTrue(terminal.issubset(scan))
        self.assertEqual(set(scan) & arrivals, {(10, 1, age, 3) for age in (65, 67, 69, 73)})
        self.assertEqual(self.contacts, [(37, 1, 6, 2, 0), (39, 0, 6, 2, 0), (63, 3, 6, 4, 0)]
                         + [(age, 3, 8, 4, 0) for age in (64, 66, 68, 70, 72)])

    def test_numeric_sole_solar_receiver(self):
        # Selection, charge flag, member, native column, supplied base damage, resolved damage.
        self.assertEqual(self.amounts, [(10, 0, 0, 11, 4, 4), (10, 1, 0, 20, 1, 1),
                                        (6, 0, 0, 9, 2, 2), (6, 0, 1, 9, 1, 1), (6, 1, 8, 18, 1, 1),
                                        (14, 0, 0, 13, 1, 1), (14, 1, 0, 22, 1, 1)])
        actual = {h.before.weapon: h.damage for rows in self.cases.values() for row in rows
                  for h in row.impacts if h.target == solar.BODY}
        self.assertEqual(actual, {11: 4, 20: 1, 9: 15, 18: 30, 13: 5, 22: 5})


if __name__ == "__main__":
    unittest.main()
