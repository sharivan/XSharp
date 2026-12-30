"""B167. Exercise the original actor, touch methods and test hook world at b278f85d."""
from hashlib import sha256
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes

REVISION = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2EncounterTerrain.cs",
    "XSharp.Tests/X2StrikeChainReceiverTests.cs",
    "XSharp.Tests/IntroRoadDropTests.cs",
    "XSharp.Tests/LevelReaderTests.cs",
    "XSharp.Enemies.X2/Enemies/Functional/JellySeeker.cs",
    "XSharp.Enemies.X2/Enemies/Functional/X2CommonDamage.cs",
    "XSharp.Enemies.Common/Native/JellySeekerControl.cs",
    "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/RNG.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X2SpecialWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs",
    "XSharpShared/Engine/Players/X2/X2StrikeChainTerrain.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
)


def inputs(build):
    yield from documents(build, SOURCES, revision=REVISION)
    for file in ("XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel",
                 "XSharp.Enemies.X2/Assets/Enemies/JellySeeker.json",
                 "XSharp.Enemies.X2/Assets/Enemies/JellySeeker.animations.json"):
        yield sha256(source_bytes(file, revision=REVISION)).hexdigest().upper()

PROGRAM = r"""
#nullable disable
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var imported=tests.GetType("XSharp.Tests.LevelReaderTests").GetMethod("ImportedResourceLevels",hidden|BindingFlags.Public);
var levels=(IEnumerable<object[]>)imported.Invoke(null,null);
var path=levels.Select(row=>(string)row[0]).Single(p=>p.EndsWith(Path.Combine("X2","03.xlevel")));
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)))!=Console.ReadLine())
    throw new InvalidDataException("Stage 03 differs");
foreach(var suffix in new[]{".json",".animations.json"})
{
    using var stream=typeof(JellySeeker).Assembly.GetManifestResourceStream("XSharp.Enemies.X2.Assets.Enemies.JellySeeker"+suffix);
    if(Convert.ToHexString(SHA256.HashData(stream))!=Console.ReadLine())
        throw new InvalidDataException("Jelly Seeker input differs");
}
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var factory=suite.GetMethod("PrepareChainTarget",instance);
var finish=suite.GetMethod("CompleteSpawns",instance);
var tick=suite.GetMethod("TickRecoveryActor",hidden);
var approach=suite.GetNestedType("HookApproach",BindingFlags.NonPublic);
void Tick(Entity actor)=>tick.Invoke(null,[actor]);
var canTouch=typeof(X2StrikeChainWeapon).GetMethod("CheckTouching",instance);
var initial=typeof(X2StrikeChainWeapon).GetMethod("OnStartTouch",instance);
var repeat=typeof(X2StrikeChainWeapon).GetMethod("OnTouching",instance);
foreach(int distance in new[]{0,12,16})
foreach(bool reverse in new[]{false,true})
foreach(bool right in new[]{true,false})
foreach(bool charged in new[]{false,true})
{
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    var (eventIndex,x,y,x2,y2)=reverse?(65,1342,1824,1188,1818):(62,1188,1818,1342,1824);
    int anchor = distance==0 ? 1265 : right ? 1188-distance : 1342+distance;
    int waiting = distance==0 ? 121 : 4;
    var first=(ContentEnemy)factory.Invoke(fixture,[typeof(JellySeeker),3,eventIndex,x,y,anchor-x,1828-y,1,true]);
    engine.Camera.SetOrigin((1264,1818),false);
    engine.RNG.UpdateSeed(1);
    var second=ContentEnemyRegistration.Create(engine,JellySeeker.Data,0,(x2,y2));
    second.Spawn();
    second.CreateResources();
    finish.Invoke(fixture,null);
    var player=engine.Player;
    var dir=right?Direction.RIGHT:Direction.LEFT;
    string tag=$"{distance} {(reverse?1:0)} {(right?1:0)} {(charged?1:0)}";
    string Position(ContentEnemy actor) => $"{actor.Origin.X.Floor()} {actor.Origin.Y.Floor()}";
    for(int n=2;n<=waiting;n++)
    {
        player.Origin=(anchor+(right?-2:2)*Math.Max(0,n-106),1828);
        Tick(first);
        Tick(second);
        Console.WriteLine($"PRE {tag} {n} {Position(first)} {Position(second)} {first.Health.Floor()} {second.Health.Floor()}");
    }
    player.Direction=dir;
    var hook = new X2StrikeChainWeapon { Alive=true, Charged=charged, Direction=dir };
    var world=(IX2StrikeChainWorld)Activator.CreateInstance(approach,instance,null,[hook,player,right],null);
    hook.Control.Begin(player.Origin+world.Player.GunOffset,right,charged);
    var touching=new HashSet<ContentEnemy>();
    for(int age=0;age<(distance==0?10:32);age++)
    {
        hook.Damage=hook.Control.CanDamage?hook.BaseDamage:0;
        hook.Origin=hook.Control.Origin;
        bool Qualifies(ContentEnemy actor) => actor.Alive && !actor.MarkedToRemove && (bool)canTouch.Invoke(hook,[actor]);
        string Contact(ContentEnemy actor)
        {
            if(actor.Alive && !actor.MarkedToRemove) Tick(actor);
            bool geometry=actor.HitboxPartCount==1 && X2BusterControl.Intersects(hook.Hitbox,actor.GetHitboxPart(0));
            bool test=Qualifies(actor);
            if(test) (touching.Add(actor)?initial:repeat).Invoke(hook,[actor]);
            else touching.Remove(actor);
            return $"{Position(actor)} {(geometry?1:0)} {(test?1:0)} {actor.Health.Floor()} {hook.Control.Snapshot.Routine}";
        }
        var one=Contact(first);
        var two=Contact(second);
        hook.Control.Step(world);
        Console.WriteLine($"STEP {tag} {age} {hook.Origin.X.Floor()} {hook.Origin.Y.Floor()} {one} {two} {hook.Control.Snapshot.Routine} {hook.Control.Snapshot.Phase} {hook.Control.EnergyDebit} {approach.GetProperty("Drops").GetValue(world)}");
    }
}
"""


def commands(build):
    return run_control(build, PROGRAM, inputs(build), moq=True, x2_gameplay=True, x2_enemies=True)
