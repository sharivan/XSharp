"""B167. Metadata-verified Pararoid components and Strike Chain in a local b278f85d build."""
from hashlib import sha256
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes


REVISION = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2PararoidS38SmokeTests.cs",
    *(f"XSharp.Enemies.X2/Enemies/Functional/PararoidS38{suffix}.cs" for suffix in
      ("", "Junk", "JunkMotion", "Limb", "Armor", "Components", "ComponentMotion")),
    "XSharp.Enemies.Common/ContentEnemy.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X2SpecialWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharpShared/Engine/Players/X2/NativeAnimation.cs",
    "XSharpShared/Engine/Players/X2/X2ArmBusterControl.cs",
    "XSharpShared/Engine/Players/X2/X2ArmBusterData.g.cs",
    "XSharpShared/Engine/Players/X2/X2StrikeChainData.g.cs",
)


def inputs(build, routes):
    yield from documents(build, SOURCES, revision=REVISION)
    for actor in ("PararoidS38", "PararoidS38Part", "PararoidS38CenterVisual"):
        for suffix in (".json", ".animations.json"):
            file = "XSharp.Enemies.X2/Assets/Enemies/"+actor+suffix
            yield sha256(source_bytes(file, revision=REVISION)).hexdigest().upper()
    for request, rows in routes:
        yield f"{request.launch} {int(request.charged)} {request.walk} {len(rows)}"
        for r in rows:
            yield " ".join(map(str, (*r.player, *(v for p in r.parts for v in (p.x, p.y)),
                                    r.previous, r.pose, r.launch_pose)))


PROGRAM = r"""
#nullable disable
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
foreach(var name in new[]{"PararoidS38", "PararoidS38Part", "PararoidS38CenterVisual"})
foreach(var suffix in new[]{".json",".animations.json"})
{
    using var s=typeof(PararoidS38).Assembly.GetManifestResourceStream("XSharp.Enemies.X2.Assets.Enemies."+name+suffix);
    if(Convert.ToHexString(SHA256.HashData(s))!=Console.ReadLine())
        throw new InvalidDataException("Assembly input differs");
}
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var factory=suite.GetMethod("PreparePararoidPieces",instance);
var finish=suite.GetMethod("CompleteSpawns",instance);
var combat=typeof(PararoidS38).GetMethod("EnableCombat",instance);
var touch=typeof(X2StrikeChainWeapon).GetMethod("CheckTouching",instance);
var start=typeof(X2StrikeChainWeapon).GetMethod("OnStartTouch",instance);
var repeat=typeof(X2StrikeChainWeapon).GetMethod("OnTouching",instance);
var damage=typeof(PararoidS38Armor).GetMethod("GetWeaponDamage",instance);
int[] Values(string line)=>line.Split(' ').Select(int.Parse).ToArray();
while(Console.ReadLine() is string line)
{
    var request=Values(line);
    bool charged=request[1]==1;
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    var (chassis,components)=((PararoidS38Junk,PararoidS38Components))factory.Invoke(fixture,null);
    var body=chassis.Body.Target;
    var get=suite.GetMethod("Get",instance);
    T Field<T>(string key)=>(T)get.MakeGenericMethod(typeof(T)).Invoke(fixture,[key]);
    Field<Dictionary<string,PrecacheAction>>("precacheActions")[typeof(PararoidS38Armor).AssemblyQualifiedName]=
        new(typeof(PararoidS38Armor)){Called=true};
    suite.GetMethod("PrepareEnemyExplosion",instance).Invoke(fixture,null);
    var sounds=Field<Dictionary<string,int>>("precachedSoundsByName");
    sounds["Small Hit"]=sounds["Enemy Helmet Hit"]=0;
    body.Entrance=PararoidS38Entrance.Underground;
    body.Alive=true;
    body.Health=36;
    body.Direction=chassis.Motion.Facing;
    if(body.Direction!=Direction.LEFT)throw new InvalidDataException("Different initial chassis facing");
    combat.Invoke(body,null);
    finish.Invoke(fixture,null);
    typeof(ContentEnemy).GetMethod("RefreshProfile",instance).Invoke(body,null);
    var armor=body.Armor;
    var limbs=engine.Entities.OfType<PararoidS38Limb>().OrderBy(l=>l.Motion.Subtype).ToArray();
    Enemy[] slots=[body,limbs[0],armor,limbs[3]];
    string tag=$"{request[0]} {request[1]} {request[2]}";
    var world=new World();
    var hook=new X2StrikeChainWeapon { Alive=true, Charged=charged, Direction=Direction.RIGHT };
    var resolved=((FixedSingle)damage.Invoke(armor,[hook,hook.BaseDamage])).Floor();
    int Mask(Func<Enemy,bool> test)=>slots.Select((s,i)=>test(s)?1<<i:0).Sum();
    Console.WriteLine($"HEAD {tag} {resolved} {Mask(s=>s.ReflectShots)} {Mask(s=>s.CheckTouchingEntities)} {Mask(s=>s.Invincible)} {armor.Health.Floor()}");
    var touching=new HashSet<Enemy>();
    for(int i=0;i<request[3];i++)
    {
        var q=Values(Console.ReadLine());
        if(q.Length!=13)throw new InvalidDataException("Missing scanner origin");
        Vector P(int n)=>(q[n],q[n+1]);
        // TOP lags one attachment update. Advance both pieces and the armor,
        // then restore the body to its earlier scanner origin.
        if(i==0)components.Advance(P(4),Direction.LEFT,2);
        body.Origin=P(6);
        components.Advance(P(6),Direction.LEFT,2);
        armor.Advance();
        body.Origin=P(2);
        for(int k=0;k<slots.Length;k++)
            if(slots[k].PixelOrigin!=P(2+2*k))throw new InvalidDataException($"Part {tag} {i} {k}: {slots[k].PixelOrigin}");
        // No supplied weapon coordinates. Reconstruct the launch and all follow steps.
        Vector gun(byte pose)=>X2BusterControl.GunOrigin(Vector.NULL_VECTOR,pose,true);
        if(i==0)hook.Control.Begin(P(0)+gun((byte)q[12]),true,charged);
        world.Player=new(P(0),q[10],gun((byte)q[11]),true,!charged);
        world.ChargedLaunchGunX=(P(0)+gun((byte)q[12])).X.Floor();
        hook.Origin=hook.Control.Origin;
        int bounds=Mask(s=>hook.TouchingBox.IsOverlaping(s.Hitbox));
        int incoming=hook.PixelOrigin.X.Floor();
        int iy=hook.PixelOrigin.Y.Floor();
        if(!slots.All(s=>s.Alive && !s.MarkedToRemove))throw new InvalidDataException("Expected four receivers");
        hook.Damage=hook.Control.CanDamage ? hook.BaseDamage : 0;
        if(i==0)
        {
            foreach(var actor in slots)
            {
                var b=actor.Hitbox-actor.Origin;
                Console.WriteLine($"BOX {tag} {Array.IndexOf(slots,actor)} {b.Left.Floor()} {b.Top.Floor()} {b.Right.Floor()} {b.Bottom.Floor()} {(actor.DefaultDirection==actor.Direction?1:0)}");
            }
        }
        int unmirrored=Mask(s=>X2BusterControl.Intersects(hook.Hitbox,
            s.Direction==s.DefaultDirection ? s.Hitbox : s.Hitbox.Mirror(s.Origin)));
        int geometry=Mask(s=>X2BusterControl.Intersects(hook.Hitbox,s.Hitbox));
        int raw=Mask(s=>hook.CanHit(s));
        int answered=0;
        foreach(var actor in slots)
        {
            if(actor.CheckTouchingEntities && (bool)touch.Invoke(hook,[actor]))
            {
                (touching.Add(actor)?start:repeat).Invoke(hook,[actor]);
                answered|=1<<Array.IndexOf(slots,actor);
            }
            else touching.Remove(actor);
        }
        byte response=hook.Control.Snapshot.Routine;
        hook.Control.Step(world);
        Console.WriteLine($"CHECK {tag} {i} {geometry} {raw} {answered} {response} {armor.Health.Floor()} {hook.Control.Snapshot.Routine} {hook.Control.Snapshot.Phase} {hook.Control.EnergyDebit} {bounds} {incoming} {iy} {Mask(s=>s.CheckTouchingEntities)} {unmirrored}");
    }
}
sealed class World : IX2StrikeChainWorld
{
    public X2StrikeChainPlayer Player {get;set;}
    public int? ChargedLaunchGunX {get;set;}
    public X2StrikeChainContact Probe(Vector origin, Vector velocity)=>
        new(origin,0,0,origin.X.Floor(),origin.Y.Floor());
    public bool TryGrab(Vector origin)=>false;
    public void Carry(Vector origin)=>throw new InvalidDataException("Unexpected item");
    public void Release(){}
    public void PullPlayer(Vector origin)=>throw new InvalidDataException("Unexpected pull");
    public void StopPlayerFall()=>throw new InvalidDataException("Unexpected stop");
}
"""


def commands(build, routes):
    return run_control(build, PROGRAM, inputs(build, routes), moq=True, x2_gameplay=True, x2_enemies=True)
