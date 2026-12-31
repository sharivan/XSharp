"""B306. Trace the compiled X1 arm factory, OnThink selection and weapon contact in a headless fixture."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes

BUILD = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
REVISION = "8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b"
SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Bosses.X1/Armadillo.cs",
    "XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs",
    "XSharp/Engine/PlayerX1ArmBuster.cs",
    "XSharp/Engine/Entities/PlayerArmFiring.cs",
    "XSharp/Engine/RNG.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/BusterWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X1ArmBusterWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X1ArmMuzzleWeapon.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharpShared/Engine/Players/X1/X1ArmBusterControl.cs",
    "XSharpShared/Engine/Players/X1/X1ArmMuzzleControl.cs",
    "XSharpShared/Engine/Players/X1/X1ArmBusterData.g.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharp/Engine/X1TransferTiming.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
    "XSharp.Bosses.X1/ArmadilloAtlas.cs",
    "XSharp.Bosses.X1/Controllers/ArmadilloArt.g.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
)
FIXTURE = r"""
#nullable disable
#if BASIC
using XSharp.Engine.Players;
#endif
using Moq;
using Moq.Protected;
using XSharp.Engine.Sound;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Bosses.X1;
using Phase = XSharp.Bosses.X1.ArmoredArmadilloState;
using XSharp.Math.Fixed.Geometry;

""" + SYMBOL_CHECK + r"""

_ = hidden;
var suite=tests.GetType("XSharp.Tests.LadderGapPhysicsTests",true);
while(Console.ReadLine() is string line)
{
    var c=line.Split(' ').Select(int.Parse).ToArray();
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    // Keep real actor and weapon methods. The test fixture provides an engine without a display.
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    typeof(BaseEngine).GetProperty("RNG").SetValue(engine,new RNG(1));
    T Get<T>(string name)=>(T)typeof(BaseEngine).GetField(name,instance).GetValue(engine);
    void Field(string name,object value)=>typeof(BaseEngine).GetField(name,instance).SetValue(engine,value);
    var actions=Get<Dictionary<string,PrecacheAction>>("precacheActions");
    foreach (var type in new[] { typeof(Armadillo),typeof(Boss),typeof(BossHealthHUD),typeof(Player),
                                 typeof(Weapon),
#if BASIC
                                 typeof(BusterLemon),typeof(BusterSemiCharged),typeof(BusterCharged),
                                 typeof(X1FullCharge),typeof(SnesObjectPoolController),typeof(ArmadilloShot)
#else
                                 typeof(X1ArmMuzzleWeapon),typeof(X1ArmBusterWeapon)
#endif
                                 })
        actions[type.AssemblyQualifiedName]=new PrecacheAction(type){Called=true};
    SpriteSheet Sheet(string name)
    {
        var sheets=Get<List<SpriteSheet>>("spriteSheets");
        var sheet=(SpriteSheet)Activator.CreateInstance(suite.GetNestedType("Sheet",BindingFlags.NonPublic));
        Get<Dictionary<string,int>>("spriteSheetsByName")[name]=sheets.Count;
        sheets.Add(sheet);
        return sheet;
    }
    Weapon.AddSequences(Sheet("X Weapons"));
    Sheet("X1 Native Arm Muzzle").AddFrameSquence("Muzzle").AddFrame(new Box(0,0,128,128),Box.EMPTY_BOX,1,true);
    Field("precachedSoundsByName",new Dictionary<string,int>{{"Small Hit",0},{"Enemy Helmet Hit",0},{"Big Hit",0}});
    var channel=new Mock<SoundChannel>(1f);
    channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
    Field("soundChannels",Enumerable.Repeat(channel.Object,8).ToList());
    Field("precachedSounds",new List<PrecachedSound>{new("Small Hit","fixture")});
    var bodySheet=Sheet(ArmadilloAtlas.Sheet);
    foreach(string name in new[]{"Body","Ball"}){
        var seq=bodySheet.AddFrameSquence(name);
        for(int i=0;i<128;i++)seq.AddFrame(new Box(0,0,32,32),Box.EMPTY_BOX,1,true);
    }
#if BASIC
    engine.PlayerProfile=PlayerProfile.X1Strict;
    engine.PlayerBuster=BusterProfile.X1Strict;
#endif
    Player player=engine.Entities.Create<Player>(new {Origin=new Vector(128+c[0],112),CheckTouchingEntities=false});
    player.Alive=true;
    player.Health=32;
    Field("player",engine.Entities.GetReferenceTo(player));
    engine.Camera.NoConstraints=true;
    engine.Camera.SetOrigin((256,256),false);
    if(engine.Camera.Left.Floor()!=0||engine.Camera.Top.Floor()!=0) throw new InvalidDataException("Camera");
    engine.UseOriginalObjectSlots=true;
    engine.UpdatePlayerPhysicsBeforeActors=true;
    engine.NativeSoundRequested+=_=>{};
    player.Direction=c[0]<0?Direction.RIGHT:Direction.LEFT;
    typeof(Sprite).GetMethod("PlaceWithoutCollision",instance).Invoke(player,[new Vector(128+c[0],112)]);
    Armadillo boss=engine.Entities.Create<Armadillo>().Target;
    boss.CreateResources();
    boss.Origin=(128,112);
    boss.Health=32;
    boss.Alive=true;
    var control=boss.Control;
    void Set(string name,object value)=>control.GetType().GetProperty(name,instance).SetValue(control,value);
    // Enter the chosen idle phase via the controller at the same boundary as the ROM.
#if BASIC
    bool volley = c[4] == 456;
#else
    bool volley = false;
#endif
    Set("State",volley ? Phase.VolleyStart : Phase.WaitStart);
    Set("Health",32);
    control.Step(new ArmoredArmadilloInput(128,112,128+c[0]));
    if(control.State!=(volley ? Phase.Volley : Phase.Wait)||(!volley&&control.Delay!=30)||!boss.AcceptShots)
        throw new InvalidDataException("Idle state setup");
    engine.RNG.UpdateSeed((ushort)c[1]);
    int draws=0;
    engine.RNG.Advanced+=(_,_)=>draws++;
    var damage=new List<string>();
"""

PROGRAM = FIXTURE + r"""
    var pending=typeof(Armadillo).GetField("pending",instance);
    boss.TakeDamageEvent+=(_,attacker,_)=>damage.Add(W((Weapon)attacker));
    if(!engine.FireX1ArmShot(player,0))throw new InvalidDataException("Factory");
    var claimed=(EntityReference<Weapon>[])typeof(Armadillo).GetField("claimed",instance).GetValue(boss);
    string W(Weapon shot)=>shot switch{null=>"-",X1ArmBusterWeapon s=>"W"+s.Variant,X1ArmMuzzleWeapon=>"M",_=>"?"};
    var started=new HashSet<int>();
    void Start(Weapon s)
    {
        if(!started.Add(s.Index)) return;
        s.CreateResources();
        s.NotifySpawn();
        s.PostSpawn();
        s.CheckTouchingEntities=false;
    }
    for(int t=0;t<=20;t++)
    {
        typeof(BaseEngine).GetProperty("FrameCounter",instance).SetValue(engine,(long)t);
        foreach(var s in engine.Entities.OfType<Weapon>().ToArray())
        {
            Start(s);
            if(!s.Alive||s.MarkedToRemove)continue;
            s.PreThink();
            s.DoFrame();
            // The only counterfactual omits the newborn muzzle's early PostThink.
            bool omit=c[2]==1&&t==0&&s is X1ArmMuzzleWeapon;
            if(s.Alive&&!s.MarkedToRemove&&!omit)s.PostThink();
        }
        var shots=engine.Entities.OfType<Weapon>().Where(s=>s.Alive&&!s.MarkedToRemove).ToArray();
        // Peek without mutation. The real OnThink selects and claims its own candidate.
        var candidate=control.State==Phase.Wait ? (Weapon)typeof(Armadillo).GetMethod("Threat",instance).Invoke(boss,null) : null;
        var first=shots.FirstOrDefault(s=>s.CanHit(boss));
        var detail=string.Join(",",shots.Select(s=>$"{W(s)}.{s.Index}.{s.Damage.Floor()}.{s.Hitbox.Center.X.Floor()-128}.{s.Origin.Y.Floor()-112}"));
        var before=pending.GetValue(boss);
        int hp=boss.Health.Floor(), start=draws;
        typeof(Armadillo).GetMethod("OnThink",instance).Invoke(boss,null);
        if(draws-start!=(candidate==null?0:1))throw new InvalidDataException("Guard draws");
        if(candidate!=null&&!claimed.Any(r=>r?.Target==candidate))throw new InvalidDataException("Missing claimed reference");
        if(first is X1ArmBusterWeapon wave&&wave.Damage!=0)throw new InvalidDataException("Unconsumed wave");
        Console.WriteLine($"{line} {t} {detail} {W(candidate)} {engine.RNG.Value&15} {W(first)} {before} "+
            $"{hp} {control.State} {control.Health} {control.GuardTicks} {boss.Health.Floor()} {string.Join(",",damage.DefaultIfEmpty("-"))}");
        if(first!=null)break;
        // Complete the two child spawns after the actor pass without a second update.
        foreach(var s in engine.Entities.OfType<Weapon>().ToArray())Start(s);
    }
}
"""


def verify_sources():
    """The later boss base adds a single X3-only property. All other checked files are identical."""
    for path in SOURCES:
        old = source_bytes(path, revision=BUILD)
        new = source_bytes(path, revision=REVISION)
        if path.endswith("/Boss.cs"):
            extra = b"    public virtual bool PausesX3PaletteCycles => false;\n"
            if new.count(extra) != 1:
                raise ValueError("Recheck the Boss base declaration")
            new = new.replace(extra, b"")
        if old != new:
            raise ValueError("Review source changes in " + path)


def commands(build, cases):
    verify_sources()
    directory = Path(build).expanduser().resolve(strict=True)
    rows = list(documents(directory, SOURCES, revision=BUILD))
    rows.extend(f"{dx} {seed} {omit}" for dx, seed, omit in cases)
    return run_control(directory, PROGRAM, rows, moq=True, x1_bosses=True)
