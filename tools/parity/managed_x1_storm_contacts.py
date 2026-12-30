"""B167. Pinned X1 Storm Tornado controls and the actual Mole Borer receiver."""
from pathlib import Path
from hashlib import sha256
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes

REVISION = "b278f85d130287be3f85d863e2b8356148211937"
STORM = "f4c7da6c58600905ac57a33a50c0725c69978e0cfdf98b39475c4c59b9cfc481"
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
    "XSharp/Engine/Entities/Weapons/X1StormTornadoWeapon.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Players/X1ShotgunIceControl.cs",
    "XSharp/Engine/Players/X1StormTornadoControl.cs",
    "XSharp/Engine/Players/NativeSpecialWeaponArt.cs",
)


def inputs(build, bank, cases):
    yield from documents(build, SOURCES, revision=REVISION)
    for suffix in (".json", ".animations.json"):
        file = "XSharp.Enemies.X1/Assets/Enemies/MoleBorer"+suffix
        yield sha256(source_bytes(file, revision=REVISION)).hexdigest().upper()
    yield str(Path(bank).expanduser().resolve(strict=True))
    yield STORM.upper()
    for c in cases:
        yield " ".join(map(str, c))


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
    throw new InvalidDataException("Unrecognized Storm Tornado program");
stream.Seek(0,SeekOrigin.Begin);
var art=new NativeSpecialWeaponArt(stream,OriginalGame.X1,10);
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var resolve=typeof(Enemy).GetMethod("ResolveOriginalWeapons",instance);
var timer=typeof(Mole).GetField("recovery",instance);
var field=typeof(X1StormTornadoWeapon).GetField("control",instance);
while(Console.ReadLine() is string line)
{
    int[] c=line.Split(' ').Select(int.Parse).ToArray();
    bool right=c[0]<0, charged=c[2]==1;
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
    var targets=new List<Mole>();
    // 0 follows each trial. Separate branches isolate the inclusive edge
    // and the same-pass effect of a one-HP lead receiver.
    int probe=c[4];
    foreach(var shift in c.Skip(5))
    {
        var receiver=(Mole)Invoke("Spawn",typeof(Mole));
        receiver.Origin=(128+shift,172);
        receiver.UseOriginalTerrainPatches=false;
        if(receiver.OwnsWeaponCollisionPass)throw new InvalidDataException("Unexpected automatic receiver pass");
        targets.Add(receiver);
    }
    engine.Player.Origin=(128+c[0],172+c[1]);
    // Use a flat floor and the native integer offset from placement 5.
    var first=X1StormTornadoControl.Launch(engine.Player.Origin,right,charged);
    var shots=new X1StormTornadoWeapon[charged?2:1];
    var states=new X1StormTornadoControl[shots.Length];
    for(int i=0;i<shots.Length;i++)
    {
        shots[i]=new X1StormTornadoWeapon{Alive=true, PlayerOwner=engine.Player, Charged=charged,
            Subtype=(byte)(i*20), Direction=right?Direction.RIGHT:Direction.LEFT, DefaultDirection=Direction.LEFT,
            ReflectionSoundGame=OriginalGame.X1};
        states[i].Begin(first+(0,192*i),right,charged,i==1);
    }
    bool Check(Func<X1StormTornadoWeapon,bool> test,int i)=>states[i].Alive&&test(shots[i]);
    int Mask(Func<X1StormTornadoWeapon,bool> test)=>Enumerable.Range(0,shots.Length)
        .Sum(i=>Check(test,i)?1<<i:0);
    string tag=$"{c[0]} {c[1]} {c[2]}";
    for(int t=0;t<c[3];t++)
    {
        for(int i=0;i<shots.Length;i++)
        {
            // The initial sweep creates the active slot. Growth begins
            // on the following visit. Supply the same fields as Present.
            if(t>0)states[i].Step(art,new X1ShotgunIceControl.View(0,156),(byte)t);
            var s=states[i];
            var shot=shots[i];
            field.SetValue(shot,s);
            shot.Alive=s.Alive;
            shot.Origin=s.Origin;
            shot.Damage=s.CanDamage?shot.BaseDamage:0;
            shot.Visible=s.Visible;
        }
        for(int k=0;k<targets.Count;k++)
        {
            var enemy=targets[k];
            if(k==0)Invoke("StepMoleBorer",enemy);
            else
            {
                enemy.PreThink();
                enemy.DoFrame();
                enemy.PostThink();
            }
            if(probe==2 && t==16 && k==0)enemy.Health=1;
            if(enemy.UsesInclusiveWeaponContact)throw new InvalidDataException("Unexpected inclusive path");
            int live=Mask(s=>s.Damage>0);
            int inclusive=Mask(s=>enemy.IntersectsInclusiveHitboxes(s));
            int eligible=Mask(s=>s.CanHit(enemy));
            int body=Mask(s=>s.IntersectsHitbox(enemy.GetHitboxPart(0)));
            int drill=Mask(s=>s.IntersectsHitbox(enemy.GetHitboxPart(1)));
            // Run the production damage pass with an explicit slot order.
            bool scanned=(bool)resolve.Invoke(enemy,[shots,false]);
            int final=Mask(s=>s.Damage>0);
            if(probe==1 && t==c[3]-1)
            {
                int index=c[1]>0 ? 0 : 1;
                var shot=shots[index];
                int before=enemy.Health.Floor();
                shot.Hit(enemy);
                int forced=enemy.Health.Floor();
                shot.Origin+=(1,0);
                bool inside=shot.CanHit(enemy);
                shot.Hit(enemy);
                Console.WriteLine($"EDGE {tag} {t} {index} {inclusive} {eligible} {before} {forced} {(inside?1:0)} {enemy.Health.Floor()}");
            }
            if(probe==2 && t==16)
                Console.WriteLine($"LETHAL {k} {enemy.Health.Floor()} {enemy.BreakupTicks} {live} {final} {eligible}");
            if(probe==0)
                Console.WriteLine($"STATE {tag} {c[5]} {targets.Count} {t} {k} "+
                    $"{enemy.PixelOrigin.X.Floor()} {enemy.PixelOrigin.Y.Floor()} {enemy.Health.Floor()} "+
                    $"{timer.GetValue(enemy)} {live} {eligible} {body} {drill} {(scanned?1:0)} {final} "+
                    $"{Mask(s=>s.Visible)} {states[0].Origin.X.Floor()} {states[0].Origin.Y.Floor()} "+
                    $"{states[0].Shape} {inclusive}");
        }
        if(!states.Any(s=>s.Alive))break;
    }
}
"""


def commands(build, bank, cases):
    return run_control(build, PROGRAM, inputs(build, bank, cases), moq=True, x1_enemies=True)
