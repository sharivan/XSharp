"""B167. Compare the stage weapon base damage and Mad Pecker's receiver policy."""
from hashlib import sha256
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
import managed_x1_torpedo_contacts as torpedo
import managed_x1_wave_contacts as wave
import managed_x1_storm_contacts as storm
import managed_x1_spark_contacts as spark


REVISION = "b278f85d130287be3f85d863e2b8356148211937"
BANKS = (("HomingTorpedo",torpedo.TORPEDO),("FireWave",wave.WAVE),
         ("StormTornado",storm.STORM),("ElectricSpark",spark.SPARK))
SOURCES = sorted({file for module in (torpedo,wave,storm,spark)
                  for file in module.SOURCES if "MoleBorer" not in file} | {
    "XSharp.Tests/X1MadPeckerReviewTests.cs",
    "XSharp.Enemies.X1/Enemies/Functional/MadPecker.cs",
    "XSharp.Enemies.X1/Enemies/Functional/MadPeckerControl.cs",
    "XSharp.Enemies.X1/Enemies/Functional/MadPeckerData.cs",
    "XSharpShared/Engine/Players/X1/X1EnemyDamageData.g.cs",
    "XSharp/Engine/Entities/Sprite.cs",
})


def inputs(build, banks, terrain, cases):
    yield from documents(build,SOURCES,revision=REVISION)
    path = "XSharp.Enemies.X1/Assets/Enemies/MadPecker.json"
    yield sha256(source_bytes(path,revision=REVISION)).hexdigest().upper()
    for name,digest in BANKS:
        yield str((Path(banks).expanduser()/(name+".bin")).resolve(strict=True))
        yield digest.upper()
    tiles = tuple(terrain)
    yield str(len(tiles))
    for tile in tiles:
        yield " ".join(map(str,tile))
    for i,(attack,count,standard,inclusive,sequence) in enumerate(cases):
        yield f"{i} {attack.dx} {attack.selection} {int(attack.charged)} {count} {int(standard)} {int(inclusive)} {attack.pose} {int(sequence)}"


PROGRAM = r"""
#nullable disable
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Bird = XSharp.Enemies.X1.MadPecker;
using Child = XSharp.Enemies.X1.Creeper;
""" + SYMBOL_CHECK + r"""
using(var s=typeof(Bird).Assembly.GetManifestResourceStream("XSharp.Enemies.X1.Assets.Enemies.MadPecker.json"))
    if(Convert.ToHexString(SHA256.HashData(s))!=Console.ReadLine())
        throw new InvalidDataException("Mad Pecker metadata mismatch");
T Bank<T>(Func<Stream,T> open)
{
    using var s=File.OpenRead(Console.ReadLine());
    if(Convert.ToHexString(SHA256.HashData(s))!=Console.ReadLine())
        throw new InvalidDataException("Stage weapon bank mismatch");
    s.Seek(0,SeekOrigin.Begin);
    return open(s);
}
var torpedo=Bank(s=>new X1HomingTorpedoProgram(s));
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
byte Material(Vector p)=>tiles[((p.X.Floor()+3268)>>4,(p.Y.Floor()+529)>>4)];
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var resolve=typeof(Enemy).GetMethod("ResolveOriginalWeapons",instance);
var check=typeof(X1SpecialWeapon).GetMethod("CheckTouching",instance);
var touch=typeof(Weapon).GetMethod("OnStartTouch",instance);
var missile=typeof(X1HomingTorpedoWeapon);
var acquire=missile.GetMethod("Acquire",instance);
var tracked=missile.GetMethod("Tracked",hidden);
var target=missile.GetField("target",instance);
var impact=missile.GetField("impact",instance);
while(Console.ReadLine() is string line)
{
    int[] c=line.Split(' ').Select(int.Parse).ToArray();
    int id=c[0], dx=c[1], selection=c[2];
    bool right=dx<0, charged=c[3]!=0, standard=c[5]!=0, inclusive=c[6]!=0, sequence=c[8]!=0;
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    object Invoke(string name,params object[] args)=>suite.GetMethod(name,instance).Invoke(fixture,args);
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    Invoke("Prepare",typeof(Bird));
    Invoke("Prepare",typeof(Child));
    Invoke("Target");
    Invoke("PrepareEnemyExplosion");
    var sounds=(Dictionary<string,int>)suite.GetMethod("Get",instance)
        .MakeGenericMethod(typeof(Dictionary<string,int>)).Invoke(fixture,["precachedSoundsByName"]);
    sounds["Small Hit"]=sounds["Enemy Helmet Hit"]=0;
    engine.Player.Origin=(100+dx,100);
    engine.Camera.NoConstraints=true;
    engine.Camera.SetOrigin((128+(right?-133:92),111),false);
    var view=engine.X1WeaponView;
    if(view!=new X1ShotgunIceControl.View(right?-133:92,-17))
        throw new InvalidDataException("Camera mismatch "+view);
    var enemy=(Bird)Invoke("Spawn",typeof(Bird));
    enemy.CameraEventSlotAddress=0x0E68;
    if(enemy.Spawning||!enemy.Alive||enemy.Health!=6||enemy.OwnsWeaponCollisionPass||enemy.UsesInclusiveWeaponContact||
        enemy.PixelOrigin!=new Vector(100+(right?14:-14),100))
        throw new InvalidDataException("Mad Pecker initialization mismatch");
    var first=selection==10?X1StormTornadoControl.Launch(engine.Player.Origin,right,charged):
        X1ShotgunIceControl.Muzzle(engine.Player.Origin,c[7],right);
    var shots=new X1SpecialWeapon[8];
    var birth=new int[8];
    void Start(Vector origin,int variant)
    {
        int i=Array.FindIndex(shots,s=>s is not {Alive:true});
        if(i<0)throw new InvalidDataException("Unexpected pool pressure");
        bool facing=right!=(selection==12&&charged&&variant!=0);
        X1SpecialWeapon shot=selection switch
        {
            2=>new X1HomingTorpedoWeapon(), 8=>new X1FireWaveWeapon(),
            10=>new X1StormTornadoWeapon(), 12=>new X1ElectricSparkWeapon(),
            _=>throw new InvalidDataException("Unexpected selection")
        };
        shots[i]=shot;
        shot.Alive=true;
        shot.PlayerOwner=engine.Player;
        shot.Charged=charged;
        shot.Subtype=unchecked((byte)variant);
        shot.DefaultDirection=Direction.LEFT;
        shot.Direction=facing?Direction.RIGHT:Direction.LEFT;
        shot.ReflectionSoundGame=OriginalGame.X1;
        shot.Origin=origin;
    }
    Start(first,0);
    if(charged&&selection==2)
        foreach(sbyte variant in X1HomingTorpedoControl.Spread)Start(first,variant);
    if(charged&&selection==10)Start(first+(0,192),20);
    for(int t=0;t<c[4];t++)
    {
        for(int i=0;i<shots.Length;i++)
        {
            if(shots[i] is not {Alive:true} shot)continue;
            var field=shot.GetType().GetField("control",instance);
            bool init=birth[i]==t, child=shot.Subtype!=0;
            void Present(object control,Vector at,bool alive,bool visible,bool eligible)
            {
                field.SetValue(shot,control);
                shot.Origin=at;
                shot.Alive=alive;
                shot.Visible=visible;
                shot.Damage=eligible?(standard?X1EnemyDamageData.Standard[shot.NativeWeaponIndex]:shot.BaseDamage):0;
            }
            void Add(Vector source,int variant)
            {
                int free=Array.FindIndex(shots,s=>s is not {Alive:true});
                if(free<=i)throw new InvalidDataException("Unexpected earlier child");
                Start(source,variant);
                birth[free]=t;
            }
            if(shot is X1HomingTorpedoWeapon)
            {
                var s=(X1HomingTorpedoControl)field.GetValue(shot);
                if(init)
                {
                    s.Begin(torpedo,shot.Origin,right,charged,unchecked((sbyte)shot.Subtype));
                    field.SetValue(shot,s);
                    acquire.Invoke(shot,null);
                }
                if((bool)impact.GetValue(shot))throw new InvalidDataException("Torpedo window passed impact");
                bool locked=target.GetValue(shot)!=null;
                Enemy Current()=>((EntityReference<Enemy>)target.GetValue(shot))?.Target;
                if(s.Steering)
                {
                    if(!locked)acquire.Invoke(shot,null);
                    else if(!(bool)tracked.Invoke(null,[Current()]))target.SetValue(shot,null);
                }
                s.Step(torpedo,view,locked,Current()?.Origin);
                Present(s,s.Origin,s.Alive,s.Alive,s.Alive);
            }
            else if(shot is X1FireWaveWeapon)
            {
                var s=(X1FireWaveControl)field.GetValue(shot);
                if(init)s.Begin(shot.Origin,right,charged,child,false,(byte)(t+1),Material);
                else s.Step(wave,view,false,Material);
                if(s.Seed)Add(s.RequestOrigin,128);
                Present(s,s.Origin,s.Alive,s.Visible,s.CanDamage);
            }
            else if(shot is X1StormTornadoWeapon)
            {
                var s=(X1StormTornadoControl)field.GetValue(shot);
                if(init)s.Begin(shot.Origin,right,charged,child);
                else s.Step(storm,view,(byte)(t+1));
                Present(s,s.Origin,s.Alive,s.Visible,s.CanDamage);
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
                Present(s,s.Origin,s.Routine!=0,s.Visible,s.CanDamage);
            }
            if(shot.Alive)
            {
                int delivered=enemy.ResolvePersistentWeaponDamage(shot,shot.Damage).Floor();
                Console.WriteLine($"SHOT {id} {t} {i} {shot.Subtype} {shot.Origin.X.Floor()} {shot.Origin.Y.Floor()} {(shot.Origin.X.RawValue>>8)&255} {(shot.Origin.Y.RawValue>>8)&255} {shot.NativeWeaponIndex} {shot.BaseDamage.Floor()} {shot.Damage.Floor()} {delivered}");
            }
        }
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter)).SetValue(engine,engine.FrameCounter+1);
        enemy.PreThink();
        enemy.DoFrame();
        enemy.PostThink();
        int Mask(Func<X1SpecialWeapon,bool> test)=>Enumerable.Range(0,shots.Length)
            .Sum(i=>shots[i] is {Alive:true} s&&test(s)?1<<i:0);
        int live=Mask(s=>s.Damage>0), can=Mask(s=>s.CanHit(enemy)), closed=Mask(s=>enemy.IntersectsInclusiveHitboxes(s));
        var ordered=shots.Where(s=>s is {Alive:true}).ToArray();
        var bird=enemy.NativeState;
        engine.RNG.UpdateSeed(ushort.MaxValue); // Select no item after a lethal contact.
        if(Mask(s=>(bool)check.Invoke(s,[enemy]))!=can)
            throw new InvalidDataException("Touch and collision predicates differ");
        bool scanned=false;
        int extra=0;
        int firstClosed=(closed&live)&-(closed&live);
        int firstOpen=can&-can;
        if(sequence)
        {
            // Every torpedo is a new contact at its first overlap.
            if(selection!=2||!charged||inclusive)throw new InvalidDataException("Unexpected touch case");
            foreach(var s in ordered)
            {
                if(!enemy.Alive||enemy.MarkedToRemove)break;
                if(!(bool)check.Invoke(s,[enemy]))continue;
                touch.Invoke(s,[enemy]);
                scanned=true;
            }
        }
        else if(inclusive&&firstClosed!=firstOpen)
        {
            // Replace just the first candidate when the closed edge changes its identity.
            int index=Array.FindIndex(shots,s=>s is {Alive:true}&&s.Damage>0&&enemy.IntersectsInclusiveHitboxes(s));
            if(index<0||firstClosed!=(1<<index)||shots[index].MarkedToRemove||shots[index].Shooter!=engine.Player)
                throw new InvalidDataException("Unexpected inclusive candidate");
            shots[index].Hit(enemy);
            extra=firstClosed;
        }
        else scanned=(bool)resolve.Invoke(enemy,[ordered,false]);
        Console.WriteLine($"BIRD {id} {t} {enemy.PixelOrigin.X.Floor()} {enemy.PixelOrigin.Y.Floor()} {bird.Mode} {bird.Substate} {bird.Timer} {enemy.Health.Floor()} {live} {can} {closed} {(scanned?1:0)} {Mask(s=>s.Damage>0)} {extra}");
        if(enemy.Health<=0||!enemy.Alive||enemy.MarkedToRemove)break;
    }
}
"""


def commands(build,banks,terrain,cases):
    return run_control(build,PROGRAM,inputs(build,banks,terrain,cases),x1_enemies=True,moq=True)
