"""B180. Compare the X3 shot's local box to the retained slot during the boss scan."""
from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes


REVISION = "b278f85d130287be3f85d863e2b8356148211937"
LEVEL = "XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/BusterProfileTests.cs",
    "XSharp.Tests/PlayerArmFiringTests.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/PlayerWeapons.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/BusterWeapon.cs",
    "XSharp/Engine/Entities/Weapons/NativeX3Buster.cs",
    "XSharp/Engine/Entities/Weapons/X3BusterWeapon.cs",
    "XSharp/Engine/Players/X3BusterControl.cs",
    "XSharp/Engine/Players/X3BusterAnimationData.g.cs",
    "XSharp/Engine/Players/X3WeaponHitboxes.cs",
    "XSharp.Bosses.X3/NeonTiger.cs",
    "XSharp.Bosses.X3/Controllers/NeonTigerControl.cs",
    "XSharp.Bosses.X3/Controllers/NeonTigerContact.cs",
)


def inputs(build, probes):
    yield from documents(build, SOURCES, revision=REVISION)
    if (ROOT/LEVEL).read_bytes() != source_bytes(LEVEL, revision=REVISION):
        raise ValueError("X3 stage metadata mismatch")
    yield str(ROOT/LEVEL)
    for key in probes:
        yield " ".join(map(str, key))


def commands(build, probes):
    lines = run_control(build, PROGRAM, inputs(build, probes), moq=True)
    return [tuple(map(int, row.split())) for row in lines]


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
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var level=LevelPackage.Read(Console.ReadLine());
var assembly=Assembly.Load("XSharp.Bosses.X3");
var type=assembly.GetType("XSharp.Bosses.X3.NeonTiger",true);
var scan=typeof(Enemy).GetMethod("CheckFirstX3Weapon",instance);
while(Console.ReadLine() is string line)
{
    int[] c=line.Split(' ').Select(int.Parse).ToArray();
    int prior=c[0],dx=c[1],age=c[2],sign=c[3];
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    object Invoke(string name,params object[] args)=>suite.GetMethod(name,instance).Invoke(fixture,args);
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    engine.PlayerProfile=PlayerProfile.X3;
    engine.StageSize=(256,224);
    engine.Camera.NoConstraints=true;
    engine.Camera.SetOrigin((128,112),false);
    engine.UseOriginalObjectSlots=true;
    engine.UpdatePlayerWeaponsAfterPlayer=true;
    typeof(BaseEngine).GetField("customLevel",instance).SetValue(engine,new JsonLevelLoader(level));
    if(engine.CurrentGame!=OriginalGame.X3)throw new InvalidDataException();
    Invoke("PrepareBusterSheet");
    Invoke("PrepareEnemyExplosion");
    var owner=(Player)Invoke("Target");
    owner.Direction=sign>0?Direction.RIGHT:Direction.LEFT;
    typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin)).SetValue(owner,owner.Origin);
    var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",instance).GetValue(engine);
    foreach(var t in new[]{type,typeof(Boss),typeof(BossHealthHUD),typeof(SnesObjectPoolController)})
        actions[t.AssemblyQualifiedName]=new PrecacheAction(t){Called=true};
    var sounds=(Dictionary<string,int>)suite.GetMethod("Get",instance).MakeGenericMethod(typeof(Dictionary<string,int>)).Invoke(fixture,["precachedSoundsByName"]);
    sounds["Small Hit"]=sounds["Enemy Helmet Hit"]=sounds["Big Hit"]=0;
    var victim=(Boss)engine.Entities.Create(type,null).Target;
    var body=type.GetProperty("Control",instance).GetValue(victim);
    var bodyType=body.GetType();
    var phase=bodyType.GetProperty("Phase");
    phase.SetValue(body,Enum.Parse(phase.PropertyType,"Combat"));
    bodyType.GetProperty("Receiver").SetValue(body,25);
    bodyType.GetProperty("Health").SetValue(body,24);
    victim.Alive=true;
    victim.Visible=true;
    victim.HitResponse=HitResponse.ACCEPT;
    victim.Health=24;
    victim.Direction=Direction.LEFT;
    var pool=engine.X3WeaponPool().Pool;
    NativeX3Buster launch(int id)
    {
        var b=(NativeX3Buster)(id switch
        {
            0=>engine.ShootLemon(owner,(120,100),false),
            1=>engine.ShootSemiCharged(owner,(120,100)),
            _=>engine.ShootCharged(owner,(120,100))
        }).Target;
        Invoke("StartArmWeapon",b);
        if(!pool.TryGetOwnedSlot(b.Index,out var slot)||slot.Address!=0x10D8)
            throw new InvalidDataException("Unexpected slot");
        return b;
    }
    void step(NativeX3Buster b)
    {
        b.PreThink();
        b.DoFrame();
        b.PostThink();
    }
    // Service the real predecessor until retirement without player or boss updates.
    int duration=-1;
    if(prior>=0)
    {
        var old=launch(prior);
        while(old.Alive&&!old.MarkedToRemove&&duration<70)
        {
            step(old);
            duration++;
        }
        if(pool.FreeCount!=9)throw new InvalidDataException("Prior shot still active");
    }
    var shot=launch(1);
    for(int i=0;i<=age;i++)step(shot);
    victim.Origin=shot.PixelOrigin+new Vector(sign*dx,0);
    if(shot.WeaponId!=1||shot.Damage.Floor()!=5)throw new InvalidDataException("Inactive shot");
    int retained=pool.ReadRetainedWord(shot.Index,0x20);
    int gate=pool.ReadRetainedByte(shot.Index,0x30);
    int local=shot.OriginalState.HitboxAddress;
    bool can=shot.CanHit(victim);
    bool scanned=false;
    // Use the actor's controller callback and the actual nine-slot receiver scan.
    var input=Activator.CreateInstance(assembly.GetType("XSharp.Bosses.X3.NeonTigerInput",true));
    Func<(int,int)> resolve=()=>
    {
        scanned=(bool)scan.Invoke(victim,null);
        int column=Convert.ToInt32(type.GetField("column",instance).GetValue(victim));
        return (column,24-victim.Health.Floor());
    };
    input.GetType().GetProperty("ResolveHit").SetValue(input,resolve);
    bodyType.GetMethod("Advance").Invoke(body,[input]);
    int timer=Convert.ToInt32(bodyType.GetProperty("Invulnerability").GetValue(body));
    if(Convert.ToInt32(bodyType.GetProperty("Health").GetValue(body))!=victim.Health.Floor())
        throw new InvalidDataException("Divergent boss health");
    Console.WriteLine($"{prior} {dx} {age} {sign} {duration} {retained} {local} {gate} "+
        $"{(can?1:0)} {(scanned?1:0)} {victim.Health.Floor()} {timer} {shot.Damage.Floor()} "+
        $"{shot.PixelOrigin.X.Floor()} {shot.PixelOrigin.Y.Floor()}");
}
"""
