"""B167. Armor Soldier, its neutral vehicle and three ordinary weapon controllers."""
from hashlib import sha256
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from managed_x1_pecker_contacts import BANKS, REVISION
import managed_x1_wave_contacts as wave
import managed_x1_storm_contacts as storm
import managed_x1_spark_contacts as spark


SOURCES = sorted({name for module in (storm,spark,wave) for name in module.SOURCES
                  if "MoleBorer" not in name} | {
    "XSharp.Tests/ArmorSoldierIntegrationTests.cs",
    "XSharp.Enemies.X1/Enemies/Functional/ArmorSoldier.cs",
    "XSharp.Objects.Common/OriginalObjectDefinition.cs",
    "XSharp.Objects.Common/OriginalObjectAnimation.cs",
    "XSharp.Objects.X1/RideArmor.cs",
    "XSharp.Objects.X1/RideArmorControl.cs",
    "XSharp.Objects.X1/NativeRideArmorData.cs",
    "XSharpShared/Engine/Players/X1/X1EnemyDamageData.g.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Collision/SpriteCollider.cs",
})
METADATA = (
    "XSharp.Enemies.X1/Assets/Enemies/ArmorSoldier.json",
    "XSharp.Enemies.X1/Assets/Enemies/ArmorSoldier.animations.json",
    "XSharp.Objects.X1/Assets/Objects/RideArmor.json",
    "XSharp.Objects.X1/Assets/Objects/RideArmor.animations.json",
    "XSharp.Objects.X1/Assets/Objects/RideArmor.control.json",
    "XSharp.Objects.X1/Assets/Objects/RideArmorRider.json",
    "XSharp.Objects.X1/Assets/Objects/RideArmorRider.animations.json",
)


def inputs(build,banks,table,cases):
    yield from documents(build,SOURCES,revision=REVISION)
    yield str(len(METADATA))
    for path in METADATA:
        digest = sha256(source_bytes(path,revision=REVISION)).hexdigest().upper()
        yield f"{path.split('/')[0]} {path.replace('/','.')} {digest}"
    for name,digest in BANKS[1:]:
        yield str((Path(banks)/(name+".bin")).resolve(strict=True))
        yield digest.upper()
    yield str(len(table))
    for row in table:
        yield " ".join(map(str,row))
    for i,(age,case,visits,control) in enumerate(cases):
        yield f"{i} {case.dx} {case.selection} {int(case.charged)} {age} {visits} {control}"


PROGRAM = r"""
#nullable disable
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Soldier = XSharp.Enemies.X1.ArmorSoldier;
""" + SYMBOL_CHECK + r"""
_ = hidden;
int resources=int.Parse(Console.ReadLine());
for(int i=0;i<resources;i++)
{
    string[] r=Console.ReadLine().Split(' ');
    var assembly=Assembly.Load(r[0]);
    using var s=assembly.GetManifestResourceStream(r[1]);
    if(s==null||Convert.ToHexString(SHA256.HashData(s))!=r[2])
        throw new InvalidDataException("Metadata mismatch "+r[1]);
}
T Bank<T>(Func<Stream,T> open)
{
    using var s=File.OpenRead(Console.ReadLine());
    if(Convert.ToHexString(SHA256.HashData(s))!=Console.ReadLine())
        throw new InvalidDataException("Stage weapon bank mismatch");
    s.Seek(0,SeekOrigin.Begin);
    return open(s);
}
var wave=Bank(s=>new NativeSpecialWeaponArt(s,OriginalGame.X1,8));
var storm=Bank(s=>new NativeSpecialWeaponArt(s,OriginalGame.X1,10));
var spark=Bank(s=>new X1ElectricSparkProgram(s));
var tiles=new Dictionary<(int,int),byte>();
int cells=int.Parse(Console.ReadLine());
for(int k=0;k<cells;k++)
{
    var v=Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
    tiles.Add((v[0],v[1]),(byte)v[2]);
}
byte Material(Vector p)=>tiles[((p.X.Floor()+1920)>>4,(p.Y.Floor()+1152)>>4)];
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var resolve=typeof(Enemy).GetMethod("ResolveOriginalWeapons",instance);
var check=typeof(X1SpecialWeapon).GetMethod("CheckTouching",instance);
while(Console.ReadLine() is string line)
{
    int[] c=line.Split(' ').Select(int.Parse).ToArray();
    int id=c[0], dx=c[1], selection=c[2], age=c[4], count=c[5], mode=c[6];
    bool right=dx<0, charged=c[3]!=0, standard=(mode&1)!=0, inclusive=(mode&2)!=0, floor=(mode&4)!=0;
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    object Invoke(string name,params object[] args)=>suite.GetMethod(name,instance).Invoke(fixture,args);
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    Invoke("PrepareArmorContent");
    Invoke("Target");
    Invoke("PrepareEnemyExplosion");
    Mock.Get(engine).Protected().Setup<Scene>("CreateScene",ItExpr.IsAny<int>()).Returns<int>(n=>new Mock<Scene>(n).Object);
    foreach(var ((x,y),value) in tiles)
        if(value!=0)engine.World.ForegroundLayout.AddMap((16*x-1920,16*y-1152),(CollisionData)value);
    var sounds=(Dictionary<string,int>)suite.GetMethod("Get",instance)
        .MakeGenericMethod(typeof(Dictionary<string,int>)).Invoke(fixture,["precachedSoundsByName"]);
    sounds["Small Hit"]=sounds["Enemy Helmet Hit"]=0;
    engine.RNG.UpdateSeed(0x0D37);
    engine.Player.Origin=(240+dx,240);
    engine.Camera.NoConstraints=true;
    engine.Camera.SetOrigin((240,256),false);
    var view=engine.X1WeaponView;
    if(view!=new X1ShotgunIceControl.View(112,128))
        throw new InvalidDataException("Camera mismatch "+view);
    Soldier actor=engine.Entities.Create<Soldier>(new {Origin=new Vector(240,240),Subtype=(ushort)0});
    actor.Spawn();
    actor.CreateResources();
    actor.NotifySpawn();
    actor.PostSpawn();
    var vehicle=engine.Entities.OfType<Sprite>().Single(e=>e.GetType().Name=="RideArmor");
    if(actor.OwnsWeaponCollisionPass||actor.UsesInclusiveWeaponContact||actor.Armored||actor.Health!=3)
        throw new InvalidDataException("Unexpected Armor Soldier state");
    int Field(string name)=>Convert.ToInt32(typeof(Soldier).GetField(name,instance).GetValue(actor));
    var shots=new X1SpecialWeapon[8];
    var birth=new int[8];
    void Start(Vector origin,int variant,int frame)
    {
        int i=Array.FindIndex(shots,s=>s is not {Alive:true});
        if(i<0)throw new InvalidDataException("Unexpected pool pressure");
        bool facing=right!=(selection==12&&charged&&variant!=0);
        X1SpecialWeapon shot=selection switch
        {
            8=>new X1FireWaveWeapon(), 10=>new X1StormTornadoWeapon(), 12=>new X1ElectricSparkWeapon(),
            _=>throw new InvalidDataException("Unexpected selection")
        };
        shots[i]=shot;
        birth[i]=frame;
        shot.Alive=true;
        shot.PlayerOwner=engine.Player;
        shot.Charged=charged;
        shot.Subtype=unchecked((byte)variant);
        shot.DefaultDirection=Direction.LEFT;
        shot.Direction=facing?Direction.RIGHT:Direction.LEFT;
        shot.ReflectionSoundGame=OriginalGame.X1;
        shot.Origin=origin;
    }
    bool occupied=false;
    for(int t=0;t<age+count;t++)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter)).SetValue(engine,engine.FrameCounter+1);
        void Tick(Sprite unit){unit.PreThink();unit.DoFrame();unit.PostThink();}
        if(t==1)
        {
            vehicle.CreateResources();
            vehicle.NotifySpawn();
            vehicle.PostSpawn();
        }
        else if(t>1&&vehicle.Alive&&!vehicle.MarkedToRemove)Tick(vehicle);
        if(t==age)
        {
            var start=selection==10?X1StormTornadoControl.Launch(engine.Player.Origin,right,charged):
                X1ShotgunIceControl.Muzzle(engine.Player.Origin,0,right);
            Start(start,0,t);
        }
        for(int i=0;i<shots.Length;i++)
        {
            if(shots[i] is not {Alive:true} shot)continue;
            var field=shot.GetType().GetField("control",instance);
            bool init=birth[i]==t, child=shot.Subtype!=0;
            void Present(object control,Vector at,Vector velocity,bool alive,bool visible,bool eligible)
            {
                field.SetValue(shot,control);
                shot.Origin=at;
                shot.Velocity=velocity;
                shot.Alive=alive;
                shot.Visible=visible;
                shot.Damage=eligible?(standard?X1EnemyDamageData.Standard[shot.NativeWeaponIndex]:shot.BaseDamage):0;
            }
            void Add(Vector source,int variant)
            {
                int free=Array.FindIndex(shots,s=>s is not {Alive:true});
                if(free<=i)throw new InvalidDataException("Unexpected earlier child");
                Start(source,variant,t);
            }
            if(shot is X1FireWaveWeapon)
            {
                var s=(X1FireWaveControl)field.GetValue(shot);
                if(init)s.Begin(shot.Origin,right,charged,child,false,(byte)t,Material);
                else s.Step(wave,view,false,Material);
                if(s.Seed)Add(s.RequestOrigin,128);
                Present(s,s.Origin,s.Velocity,s.Alive,s.Visible,s.CanDamage);
            }
            else if(shot is X1StormTornadoWeapon)
            {
                var s=(X1StormTornadoControl)field.GetValue(shot);
                if(init)s.Begin(shot.Origin,right,false,false);
                else s.Step(storm,view,(byte)t);
                Present(s,s.Origin,s.Velocity,s.Alive,s.Visible,s.CanDamage);
            }
            else
            {
                var s=(X1ElectricSparkControl)field.GetValue(shot);
                if(init)s.Begin(shot.Origin,right!=(charged&&child),charged,child);
                else s.Step(spark,view,Material);
                if(s.Children!=0)
                {
                    if(!charged||s.Children!=1)throw new InvalidDataException("Unexpected material split");
                    Add(s.Origin,1);
                }
                Present(s,s.Origin,s.Velocity,s.Routine!=0,s.Visible,s.CanDamage);
            }
            if(shot.Alive)
                Console.WriteLine($"SHOT {id} {t} {i} {shot.Subtype} {shot.Origin.X.Floor()+1920} {shot.Origin.Y.Floor()+1152} {(shot.Origin.X.RawValue>>8)&255} {(shot.Origin.Y.RawValue>>8)&255} {shot.NativeWeaponIndex} {shot.BaseDamage.Floor()} {shot.Damage.Floor()} {(shot.Velocity.X.RawValue>>8)&65535}");
        }
        if(floor&&(t==1||actor.Armored&&!occupied))actor.AdjustOnTheFloor(16,sprite:false);
        occupied=actor.Armored;
        if(t>0)Tick(actor);
        int Mask(Func<X1SpecialWeapon,bool> test)=>Enumerable.Range(0,shots.Length)
            .Sum(i=>shots[i] is {Alive:true} s&&test(s)?1<<i:0);
        int live=Mask(s=>s.Damage>0), can=Mask(s=>s.CanHit(actor)), closed=Mask(s=>actor.IntersectsInclusiveHitboxes(s))&live;
        if(Mask(s=>(bool)check.Invoke(s,[actor]))!=can)
            throw new InvalidDataException("Touch predicate mismatch");
        int old=actor.Health.Floor();
        bool inv=actor.Invincible;
        int first=closed&-closed;
        if(inclusive&&first!=(can&-can))
        {
            if(first==0)throw new InvalidDataException("Lost closed candidate");
            shots[System.Numerics.BitOperations.TrailingZeroCount((uint)first)].Hit(actor);
        }
        else if(can!=0)resolve.Invoke(actor,[shots.Where(s=>s is {Alive:true}).ToArray(),false]);
        int post=Mask(s=>s.Damage>0);
        Console.WriteLine($"ACTOR {id} {t} {actor.PixelOrigin.X.Floor()+1920} {actor.PixelOrigin.Y.Floor()+1152} {(actor.Origin.X.RawValue>>8)&255} {(actor.Origin.Y.RawValue>>8)&255} {actor.NativeState} {old} {actor.Health.Floor()} {(actor.Armored?1:0)} {(actor.Landed?1:0)} {Field("timer")} {Field("recoil")} {Field("hurtTimer")} {(inv?1:0)} {live} {can} {closed} {post} {(vehicle.Alive&&!vehicle.MarkedToRemove?1:0)} {vehicle.PixelOrigin.X.Floor()+1920} {vehicle.PixelOrigin.Y.Floor()+1152}");
        if(actor.Health<=0||actor.MarkedToRemove||!actor.Alive)break;
    }
}
"""


def commands(build,banks,table,cases):
    return run_control(build,PROGRAM,inputs(build,banks,table,cases),x1_enemies=True,moq=True)
