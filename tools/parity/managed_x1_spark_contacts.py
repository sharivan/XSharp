"""B167. Electric Spark command and receiver controls against a pinned local XSharp build."""
from pathlib import Path
from hashlib import sha256
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes

REVISION = "b278f85d130287be3f85d863e2b8356148211937"
SPARK = "65a1c1ade0093b379454d25737c6bdc5e10920afb43b4cb3c2a808c115ccc8c9"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X1MoleBorerReviewTests.cs",
    "XSharp.Enemies.X1/Enemies/Functional/MoleBorer.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs",
    "XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X1SpecialWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X1ElectricSparkWeapon.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Players/X1ShotgunIceControl.cs",
    "XSharp/Engine/Players/X1ElectricSparkControl.cs",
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
    yield SPARK.upper()
    for index, (c, count) in enumerate(cases):
        yield " ".join(map(str, (index,c.dx,c.dy,int(c.charged),count,*c.targets)))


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
    throw new InvalidDataException("Unrecognized Electric Spark program");
stream.Seek(0,SeekOrigin.Begin);
var art=new X1ElectricSparkProgram(stream);
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var resolve=typeof(Enemy).GetMethod("ResolveOriginalWeapons",instance);
var timer=typeof(Mole).GetField("recovery",instance);
var field=typeof(X1ElectricSparkWeapon).GetField("control",instance);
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
    foreach(int dx in c.Skip(5))
    {
        var actor=(Mole)Invoke("Spawn",typeof(Mole));
        actor.Origin=(128+dx,172);
        actor.UseOriginalTerrainPatches=false;
        if(actor.OwnsWeaponCollisionPass)throw new InvalidDataException("Unexpected automatic receiver pass");
        enemies.Add(actor);
    }
    engine.Player.Origin=(128+c[1],172+c[2]);
    var muzzle=X1ShotgunIceControl.Muzzle(engine.Player.Origin,0,right);
    // Mirror the order in X1ElectricSparkWeapon.Advance and X1SpecialWeapon.OnSpawn.
    var shots=new X1ElectricSparkWeapon[8];
    var states=new X1ElectricSparkControl[8];
    var births=new int[8];
    int Mask(Func<X1ElectricSparkWeapon,bool> test)=>Enumerable.Range(0,8)
        .Sum(i=>states[i].Routine!=0&&test(shots[i])?1<<i:0);
    byte Material(Vector at)=>(byte)(at.Y.Floor()>=192 ? 0x34 : 0);
    void Start(Vector origin,bool child,int t,Vector speed=default)
    {
        int i=Array.FindIndex(states,s=>s.Routine==0);
        if(i<0)throw new InvalidDataException("Unexpected slot pressure");
        bool facing=right!=(charged&&child);
        shots[i]=new X1ElectricSparkWeapon{Alive=true,PlayerOwner=engine.Player,Charged=charged,
            Subtype=(byte)(child?1:0), Direction=facing?Direction.RIGHT:Direction.LEFT,
            DefaultDirection=Direction.LEFT,ReflectionSoundGame=OriginalGame.X1};
        states[i].Begin(origin,facing,charged,child,speed);
        births[i]=t;
    }
    Start(muzzle,false,0);
    for(int t=0;t<c[4];t++)
    {
        for(int i=0;i<8;i++)
        {
            if(states[i].Routine==0)continue;
            if(births[i]!=t)states[i].Step(art,new X1ShotgunIceControl.View(0,156),Material);
            var s=states[i];
            var shot=shots[i];
            for(int n=0;n<s.Children;n++)Start(s.Origin,true,t,n==0?s.FragmentVelocity:-s.FragmentVelocity);
            field.SetValue(shot,s);
            shot.Alive=s.Routine!=0;
            shot.Origin=s.Origin;
            shot.Damage=s.CanDamage?shot.BaseDamage:0;
            shot.Visible=s.Visible;
            if(shot.Alive)Console.WriteLine($"SPARK {c[0]} {t} {i} {shot.Subtype} {s.Origin.X.Floor()} {s.Origin.Y.Floor()} {s.Phase} {s.Routine} {(s.Visible?1:0)} {s.Animation.Flags} {(s.Origin.X.RawValue>>8)&255} {(s.Origin.Y.RawValue>>8)&255}");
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
            // OnHit and Reflect update the private controller. Reuse those results.
            for(int i=0;i<8;i++)if(states[i].Routine!=0)
                states[i]=(X1ElectricSparkControl)field.GetValue(shots[i]);
            int reflected=Mask(s=>((X1ElectricSparkControl)field.GetValue(s)).Routine==4);
            Console.WriteLine($"STATE {c[0]} {t} {j} {enemy.PixelOrigin.X.Floor()} {enemy.PixelOrigin.Y.Floor()} {enemy.Health.Floor()} {timer.GetValue(enemy)} {live} {can} {body} {drill} {(scanned?1:0)} {final} {closed} {reflected}");
        }
    }
}
"""


def commands(build, bank, cases):
    return run_control(build, PROGRAM, inputs(build, bank, cases), moq=True, x1_enemies=True)
