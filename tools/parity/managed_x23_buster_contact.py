"""B180. Matched and mixed buster profiles against the same X2/X3 receivers."""

from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes


REVISION = "b278f85d130287be3f85d863e2b8356148211937"
BODIES = {
    2: {
        "MorphMoth": "State=Flight WeaponDamageRow=22",
        "WireSponge": "State=Choose",
        "BubbleCrab": "State=Battle",
        "FlameStag": "Mode=Decide WeaponDamageRow=14",
        "MagnaCentipede": "State=Idle",
        "CrystalSnail": "State=Idle",
        "OverdriveOstrich": "Mode=Decide",
        "WheelGator": "Current=Decide",
    },
    3: {
        "BlastHornet": "State=Rise Receiver=18",
        "BlizzardBuffalo": "State=Choosing Receiver=19",
        "GravityBeetle": "State=Ready Receiver=20",
        "ToxicSeahorse": "Mode=2 Receiver=21",
        "VoltCatfish": "Phase=IdleStart Receiver=22",
        "CrushCrawfish": "Mode=2 Receiver=23",
        "TunnelRhino": "State=ChargeStart Receiver=24",
        "NeonTiger": "Phase=Combat Receiver=25",
    },
}
COMMON = {2: "SoleSolar", 3: "Crablaster"}
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/BusterProfileTests.cs",
    "XSharp.Tests/PlayerArmFiringTests.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/PlayerProfiles.cs",
    "XSharp/Engine/PlayerBuster.cs",
    "XSharp/Engine/PlayerX2ArmBuster.cs",
    "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/Players/BusterProfile.cs",
    "XSharp/Engine/Players/X3BusterControl.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs",
    "XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
    "XSharp.Enemies.X3/Enemies/Functional/Crablaster.cs",
    "XSharp.Enemies.X3/X3EnemyDamage.cs",
    *(f"XSharp/Engine/Entities/Weapons/{name}.cs" for name in (
        "Weapon", "BusterWeapon", "BusterLemon", "BusterSemiCharged", "BusterCharged",
        "X2StoredBuster", "NativeX3Buster", "X3BusterWeapon")),
    *(f"XSharp.Bosses.X{game}/{path}.cs" for game, actors in BODIES.items() for actor in actors
      for path in (actor, f"Controllers/{actor}Control", f"Controllers/{actor}Contact")
      if path != "Controllers/OverdriveOstrichContact"),
)


def cases():
    for game, actors in BODIES.items():
        for name, fields in {**actors, COMMON[game]: ""}.items():
            for profile in range(6):
                for column in ((0, 1, 3, 6) if profile == game else (0, 1, 3)):
                    yield (game, column, profile, name), fields


def inputs(build):
    yield from documents(build, SOURCES, revision=REVISION)
    for game in (2, 3):
        level = f"XSharp.LevelSandbox/Assets/Levels/X{game}/00.xlevel"
        if (ROOT/level).read_bytes() != source_bytes(level, revision=REVISION):
            raise ValueError(f"Expected the pinned {level}")
        yield str(ROOT/level)
    for (game, column, profile, name), fields in cases():
        yield f"{game} {column} {profile} {name} {fields}".rstrip()


def commands(build):
    return run_control(build, PROGRAM, inputs(build), moq=True, x2_bosses=True)


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Sponge = XSharp.Bosses.X2.WireSpongeControl;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var levels=new[]{LevelPackage.Read(Console.ReadLine()),LevelPackage.Read(Console.ReadLine())};
var assemblies=new[]{Assembly.Load("XSharp.Bosses.X2"),Assembly.Load("XSharp.Bosses.X3")};
static void Set(object target,string field,string value)
{
    var pi=target.GetType().GetProperty(field,instance);
    if(pi==null||!pi.CanWrite)
    {
        var f=target.GetType().GetField(field.ToLowerInvariant(),instance);
        if(f==null)throw new InvalidDataException("Missing "+field);
        f.SetValue(target,Convert.ChangeType(value,f.FieldType));
        return;
    }
    var t=pi.PropertyType;
    pi.SetValue(target,t.IsEnum?Enum.Parse(t,value):Convert.ChangeType(value,t));
}
while(Console.ReadLine() is string line)
{
    string[] c=line.Split(' ');
    int game=int.Parse(c[0]), id=int.Parse(c[1]), profile=int.Parse(c[2]);
    bool ordinary=c[3] is "Crablaster" or "SoleSolar";
    var module=ordinary?Assembly.Load("XSharp.Enemies.X"+game):assemblies[game-2];
    var type=module.GetType(module.GetName().Name+"."+c[3],true);
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    object Invoke(string name,params object[] args)=>suite.GetMethod(name,instance).Invoke(fixture,args);
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    // Profiles 0..4 change only PlayerBuster. Profile 5 also changes PlayerProfile.
    engine.PlayerProfile=profile==5?PlayerProfile.X1Strict:game==2?PlayerProfile.X2:PlayerProfile.X3;
    engine.StageSize=(256,224);
    engine.UseOriginalObjectSlots=true;
    engine.UpdatePlayerWeaponsAfterPlayer=true;
    engine.Camera.SetOrigin((128,112),false);
    engine.PlayerBuster=profile switch {2=>BusterProfile.X2,3=>BusterProfile.X3,1=>BusterProfile.X1,4 or 5=>BusterProfile.X1Strict,_=>BusterProfile.Custom};
    typeof(BaseEngine).GetField("customLevel",instance).SetValue(engine,new JsonLevelLoader(levels[game-2]));
    if(engine.CurrentGame!=levels[game-2].Game)throw new InvalidDataException();
    Invoke("PrepareBusterSheet");
    Invoke("PrepareEnemyExplosion");
    var owner=(Player)Invoke("Target");
    typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin)).SetValue(owner,owner.Origin);
    var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",instance).GetValue(engine);
    foreach(var t in new[]{type,typeof(Boss),typeof(BossHealthHUD)})
        actions[t.AssemblyQualifiedName]=new PrecacheAction(t){Called=true};
    var sounds=(Dictionary<string,int>)suite.GetMethod("Get",instance).MakeGenericMethod(typeof(Dictionary<string,int>)).Invoke(fixture,["precachedSoundsByName"]);
    sounds["Small Hit"]=sounds["Enemy Helmet Hit"]=sounds["Big Hit"]=0;
    if(ordinary)Invoke("Prepare",type);
    var victim=ordinary?(Enemy)Invoke("Spawn",type):(Boss)engine.Entities.Create(type,null).Target;
    var body=ordinary?null:type.GetProperty("Control",instance).GetValue(victim);
    if(!ordinary)Set(body,"Health","24");
    foreach(string field in c.Skip(4))
    {
        var bits=field.Split('=');
        Set(body,bits[0],bits[1]);
    }
    victim.Alive=true;
    victim.Visible=true;
    victim.HitResponse=HitResponse.ACCEPT;
    victim.Health=24;
    victim.Origin=(128,100);
    Weapon shot=id switch
    {
        0 or 6=>engine.ShootLemon(owner,(128,100),id==6).Target,
        1=>engine.ShootSemiCharged(owner,(128,100)).Target,
        _=>engine.ShootCharged(owner,(128,100)).Target
    };
    Invoke("StartArmWeapon",shot);
    int age=0;
    for(;age<4&&(shot.Damage<=0||shot is NativeX3Buster {WeaponId:1,OriginalState.HitboxAddress:0xB7FB});age++)
    {
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin)).SetValue(owner,owner.Origin);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter)).SetValue(engine,engine.FrameCounter+1);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
    }
    // Supply centered contact. Host motion and the stage broad phase are outside this test.
    var native=(INativeWeaponAttack)shot;
    victim.Origin+=shot.Hitbox.Center-victim.Hitbox.Center;
    bool intersects=shot.CanHit(victim);
    if(!intersects||shot.Damage<=0||victim.Health.Floor()!=24)throw new InvalidDataException("No eligible hit: "+line);
    int before=shot.Damage.Floor();
    // Compare the direct helper and the real weapon path. Only Hit should debit health.
    int persistent=victim.ResolvePersistentWeaponDamage(shot,shot.Damage).Floor();
    if(victim.Health.Floor()!=24)throw new InvalidDataException("Unexpected mutation: "+line);
    int recovery=-1;
    // Consume the actual actor response in two independent recovery clocks.
    if(body is Sponge sponge)
    {
        var hit=type.GetField("pendingHit",instance);
        sponge.Advance(new Sponge.Input(150,NextRandom:()=>0,ResolveHit:()=>
        {
            shot.Hit(victim);
            var result=(Sponge.Hit?)hit.GetValue(victim);
            hit.SetValue(victim,null);
            return result;
        }));
        recovery=sponge.HitTime;
        if(sponge.Health!=victim.Health.Floor())throw new Exception("Divergent Sponge HP");
    }
    else if(type.Name=="NeonTiger")
    {
        var input=Activator.CreateInstance(module.GetType("XSharp.Bosses.X3.NeonTigerInput",true));
        Func<(int,int)> resolve=()=>
        {
            shot.Hit(victim);
            int column=Convert.ToInt32(type.GetField("column",instance).GetValue(victim));
            return (column,24-victim.Health.Floor());
        };
        input.GetType().GetProperty("ResolveHit").SetValue(input,resolve);
        body.GetType().GetMethod("Advance").Invoke(body,[input]);
        recovery=Convert.ToInt32(body.GetType().GetProperty("Invulnerability").GetValue(body));
        if(Convert.ToInt32(body.GetType().GetProperty("Health").GetValue(body))!=victim.Health.Floor())throw new Exception("Divergent Tiger HP");
    }
    else shot.Hit(victim);
    int hp=victim.Health.Floor();
    int after=shot.Damage.Floor();
    shot.Hit(victim);
    Console.WriteLine($"HIT {game} {id} {profile} {type.Name} {native.WeaponGame} {native.UsesOriginalWeaponDamage} {native.NativeWeaponIndex} {age} {before} {persistent} {hp} {after} {victim.Health.Floor()} {shot.GetType().Name} {intersects} {recovery}");
}
"""
