"""B167. Homing Torpedo command and receiver controls against a pinned local XSharp build."""
from pathlib import Path
from hashlib import sha256
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes

REVISION = "b278f85d130287be3f85d863e2b8356148211937"
TORPEDO = "f3dfe8d049d5950c9f3114b332fe18557274432ced4a55514301ffa7a6fef372"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X1MoleBorerReviewTests.cs",
    "XSharp.Enemies.X1/Enemies/Functional/MoleBorer.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs",
    "XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/EntityReference.cs",
    "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/Entities/Enemies/X1Targeting.cs",
    "XSharp/Engine/NativeObjectArt.cs",
    "XSharp/Engine/NativeShotgunIce.cs",
    "XSharpShared/Engine/Enemies/Native/NativeAim32.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X1SpecialWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X1HomingTorpedoWeapon.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Players/X1ShotgunIceControl.cs",
    "XSharp/Engine/Players/X1HomingTorpedoControl.cs",
    "XSharp/Engine/Players/NativeSpecialWeaponArt.cs",
    "XSharp/Engine/Players/X1ShotgunIceData.g.cs",
    "XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs",
)


def inputs(build, bank, cases):
    yield from documents(build, SOURCES, revision=REVISION)
    for suffix in (".json", ".animations.json"):
        file = "XSharp.Enemies.X1/Assets/Enemies/MoleBorer"+suffix
        yield sha256(source_bytes(file, revision=REVISION)).hexdigest().upper()
    yield str(Path(bank).expanduser().resolve(strict=True))
    yield TORPEDO.upper()
    for index, (c, count, no_lock) in enumerate(cases):
        yield " ".join(map(str, (index,c.dx,c.dy,int(c.charged),count,int(no_lock),*c.targets)))


PROGRAM = r"""
#nullable disable
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Enemies.Common;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Mole = XSharp.Enemies.X1.MoleBorer;
""" + SYMBOL_CHECK + r"""
_ = hidden;
foreach(var suffix in new[]{".json",".animations.json"})
{
    using var s=typeof(Mole).Assembly.GetManifestResourceStream("XSharp.Enemies.X1.Assets.Enemies.MoleBorer"+suffix);
    if(Convert.ToHexString(SHA256.HashData(s))!=Console.ReadLine())
        throw new InvalidDataException("Mole Borer metadata mismatch");
}
using var stream=File.OpenRead(Console.ReadLine());
if(Convert.ToHexString(SHA256.HashData(stream))!=Console.ReadLine())
    throw new InvalidDataException("Unrecognized Homing Torpedo program");
stream.Seek(0,SeekOrigin.Begin);
var art=new X1HomingTorpedoProgram(stream);
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var resolve=typeof(Enemy).GetMethod("ResolveOriginalWeapons",instance);
var timer=typeof(Mole).GetField("recovery",instance);
var weapon=typeof(X1HomingTorpedoWeapon);
var field=weapon.GetField("control",instance);
var acquire=weapon.GetMethod("Acquire",instance);
var target=weapon.GetField("target",instance);
var impact=weapon.GetField("impact",instance);
var tracked=weapon.GetMethod("Tracked",BindingFlags.NonPublic|BindingFlags.Static);
while(Console.ReadLine() is string line)
{
    int[] c=line.Split(' ').Select(int.Parse).ToArray();
    bool right=c[1]<0, charged=c[3]==1;
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    object Invoke(string name,params object[] args)=>suite.GetMethod(name,instance).Invoke(fixture,args);
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    Invoke("Prepare",typeof(Mole));
    Invoke("Floor");
    Invoke("Target");
    Invoke("PrepareEnemyExplosion");
    var sounds=(Dictionary<string,int>)suite.GetMethod("Get",instance)
        .MakeGenericMethod(typeof(Dictionary<string,int>)).Invoke(fixture,["precachedSoundsByName"]);
    sounds["Small Hit"]=sounds["Enemy Helmet Hit"]=0;
    var enemies=new List<Mole>();
    foreach(int dx in c.Skip(6))
    {
        var actor=(Mole)Invoke("Spawn",typeof(Mole));
        actor.Origin=(128+dx,172);
        actor.UseOriginalTerrainPatches=false;
        if(actor.OwnsWeaponCollisionPass)throw new InvalidDataException("Unexpected automatic receiver pass");
        actor.CameraEventSlotAddress=(ushort)(0x0E68+64*enemies.Count);
        enemies.Add(actor);
    }
    engine.Player.Origin=(128+c[1],172+c[2]);
    var muzzle=X1ShotgunIceControl.Muzzle(engine.Player.Origin,0,right);
    engine.Camera.NoConstraints=true;
    engine.Camera.SetOrigin((128,284),false);
    if(engine.X1WeaponView!=new X1ShotgunIceControl.View(0,156))
        throw new InvalidDataException("Camera mismatch "+engine.X1WeaponView);
    foreach(var actor in enemies)
    {
        Invoke("StepMoleBorer",actor);
        if(actor.Spawning||!actor.Visible||actor.IgnoreShots||!actor.Alive||actor.Health!=60)
            throw new InvalidDataException("Mole admission "+actor.Spawning+" "+actor.Visible+" "+actor.IgnoreShots+" "+actor.Health);
    }
    // All five slots are initially free. Recreate Begin in ascending spread order.
    int[] spread=charged?[0,..X1HomingTorpedoControl.Spread.ToArray().Select(z=>(int)z)]:[0];
    var shots=new X1HomingTorpedoWeapon[spread.Length];
    var states=new X1HomingTorpedoControl[spread.Length];
    int Mask(Func<X1HomingTorpedoWeapon,bool> test)=>Enumerable.Range(0,spread.Length)
        .Sum(i=>shots[i].Alive&&test(shots[i])?1<<i:0);
    void Acquire(X1HomingTorpedoWeapon shot)
    {
        acquire.Invoke(shot,null);
        // Isolate target eligibility without changing the actor's collision state.
        if(c[5]!=0)target.SetValue(shot,null);
    }
    for(int i=0;i<spread.Length;i++)
    {
        shots[i]=new X1HomingTorpedoWeapon{Alive=true,PlayerOwner=engine.Player,Charged=charged,
            Subtype=unchecked((byte)spread[i]), Direction=right?Direction.RIGHT:Direction.LEFT,
            DefaultDirection=Direction.LEFT,ReflectionSoundGame=OriginalGame.X1};
        states[i].Begin(art,muzzle,right,charged,spread[i]);
        field.SetValue(shots[i],states[i]);
        Acquire(shots[i]);
    }
    for(int t=0;t<c[4];t++)
    {
        for(int i=0;i<spread.Length;i++)
        {
            var shot=shots[i];
            if(!shot.Alive)continue;
            if((bool)impact.GetValue(shot))
            {
                shot.Alive=false;
                continue;
            }
            bool locked=target.GetValue(shot)!=null;
            Enemy Current()=>((EntityReference<Enemy>)target.GetValue(shot))?.Target;
            if(states[i].Steering)
            {
                if(!locked)Acquire(shot);
                else if(!(bool)tracked.Invoke(null,[Current()]))target.SetValue(shot,null);
            }
            var actor=Current();
            states[i].Step(art,engine.X1WeaponView,locked,actor?.Origin);
            var s=states[i];
            field.SetValue(shot,s);
            shot.Alive=s.Alive;
            shot.Origin=s.Origin;
            shot.Damage=s.Alive?shot.BaseDamage:0;
            shot.Visible=s.Alive;
            if(s.Alive)Console.WriteLine($"TORPEDO {c[0]} {t} {i} {shot.Subtype} {s.Origin.X.Floor()} {s.Origin.Y.Floor()} {(s.Origin.X.RawValue>>8)&255} {(s.Origin.Y.RawValue>>8)&255} {s.Velocity.X.RawValue>>8} {s.Velocity.Y.RawValue>>8} {s.Heading} {s.Thrust} {s.Selector} {actor?.CameraEventSlotAddress??0}");
        }
        for(int j=0;j<enemies.Count;j++)
        {
            var enemy=enemies[j];
            Invoke("StepMoleBorer",enemy);
            int live=Mask(s=>s.Damage>0);
            int can=Mask(s=>s.CanHit(enemy));
            int body=Mask(s=>s.IntersectsHitbox(enemy.GetHitboxPart(0)));
            int drill=Mask(s=>s.IntersectsHitbox(enemy.GetHitboxPart(1)));
            int closed=Mask(s=>enemy.IntersectsInclusiveHitboxes(s));
            var ordered=shots.Where(s=>s is {Alive:true}).ToArray();
            bool scanned=(bool)resolve.Invoke(enemy,[ordered,false]);
            int final=Mask(s=>s.Damage>0);
            int impacts=Mask(s=>(bool)impact.GetValue(s));
            Console.WriteLine($"STATE {c[0]} {t} {j} {enemy.PixelOrigin.X.Floor()} {enemy.PixelOrigin.Y.Floor()} {enemy.Health.Floor()} {timer.GetValue(enemy)} {live} {can} {body} {drill} {(scanned?1:0)} {final} {closed} {impacts}");
        }
    }
}
"""


def commands(build, bank, cases):
    return run_control(build, PROGRAM, inputs(build, bank, cases), moq=True, x1_enemies=True)
