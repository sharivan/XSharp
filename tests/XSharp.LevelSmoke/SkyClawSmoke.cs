using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Claw=XSharp.Enemies.X1.SkyClaw;
using Fragment=XSharp.Enemies.X1.SkyClawFragment;
using Blast=XSharp.Enemies.X1.SkyClawBlast;
using Keys=XSharp.Engine.Keys;

internal static class SkyClawSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input)
    {
        engine.Camera.FocusOn=null!;engine.NoCameraConstraints=true;
        foreach(var e in engine.Entities.OfType<Enemy>().ToArray()){e.SpawnOnNear=e.Respawnable=false;e.Kill();}
        foreach(var e in engine.Entities.OfType<XSharp.Enemies.X1.SeaAttackerSpawner>().ToArray()){e.SpawnOnNear=e.Respawnable=false;e.Kill();}
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int Sounds()=>((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        int prepared=Sounds();var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        Claw body=Capture();var player=engine.Player;
        Require(player.Visible && player.Static && player.TakingDamage,"Capture did not select the visible held pose.");
        using var saved=new MemoryStream();using(var w=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(w);
        string[] first=Observe(20);saved.Position=0;using(var r=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(r);
        string[] second=Observe(20);Require(first.SequenceEqual(second),"Capture/body/player/effect animation or RNG changed across save/resume.");
        body=Live();player=engine.Player;
        for(int i=0;i<15;i++){input(Keys.JUMP);Tick();input(Keys.NONE);Tick();}
        Require(body.OriginalControl.Subphase==8,"Fifteen new presses did not select the escape recovery.");
        for(int i=0;i<35 && player.IsCaptured;i++)Tick();
        Require(!player.IsCaptured && !player.Static && player.Visible && player.Velocity.X==0,"Escape did not release a visible non-sliding player.");
        body.Respawnable=body.SpawnOnNear=false;body.Kill();Tick();

        body=Capture();player=engine.Player;
        var probe=new DamageProbe();typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe,true);
        probe.Hurt(body,2);Require(body.OriginalControl.DeathPending && !body.MarkedToRemove,"Weapon death was not deferred.");Tick();
        Require(!player.IsCaptured && !player.Static,"Weapon death stranded its held player.");
        var fragments=engine.Entities.OfType<Fragment>().Where(e=>e.Alive && !e.MarkedToRemove).ToArray();
        Require(fragments.Length==8 && fragments.All(f=>f.CurrentAnimation.CurrentFrame is >=12 and <=14),"Death did not create the eight own-image fragments.");
        var sharedExplosion=engine.Entities.Single(e=>e is IX1SmallPoolEffect && e is not Fragment && !e.MarkedToRemove);
        int explosionSlot=((IX1SmallPoolEffect)sharedExplosion).NativeSlot;
        Require(fragments.Select(f=>f.NativeSlot).Order().SequenceEqual(Enumerable.Range(explosionSlot+1,8)),
            "Common explosion did not reserve its small slot before the eight fragments.");
        using var debrisSaved=new MemoryStream();using(var w=new BinaryWriter(debrisSaved,Encoding.UTF8,true))engine.Serialize(w);
        string[] debrisFirst=ObserveEffects(16);debrisSaved.Position=0;using(var r=new BinaryReader(debrisSaved,Encoding.UTF8,true))engine.Deserialize(r);
        string[] debrisSecond=ObserveEffects(16);Require(debrisFirst.SequenceEqual(debrisSecond),"Fragment positions/velocities/frames/facing/slots/RNG changed after save/resume.");
        foreach(var f in engine.Entities.OfType<Fragment>().ToArray())f.Kill();Tick();

        body=Capture();player=engine.Player;var hp=player.Health;
        for(int i=0;i<75 && body.Alive && !body.MarkedToRemove;i++)Tick();
        Require(!player.IsCaptured && !player.Static && player.Visible,"Timed destruction did not release its player.");
        for(int i=0;i<12;i++)Tick();
        Require(player.Health==hp-3,"The flagged native blast did not deal three HP: "+player.Health+" vs "+hp);
        Require(cues.Count(c=>c.Command==0x23 && (c.Source==typeof(Claw).FullName || c.Source==typeof(Blast).FullName))==2,"Weapon death and self-blast must each queue one cue23.");
        foreach(var f in engine.Entities.OfType<Fragment>().ToArray())f.Kill();
        foreach(var b in engine.Entities.OfType<Blast>().ToArray())b.Kill();Tick();
        body=Capture();player=engine.Player;player.GodMode=true;Tick();
        Require(!player.IsCaptured && !body.OriginalControl.Capturing,"GodMode did not abort capture in both owners.");
        body.Kill();player.GodMode=false;Tick();
        body=Capture();player=engine.Player;body.Kill();Tick();
        Require(!player.IsCaptured && !player.Static && player.Visible,"Forced removal stranded its player.");
        Require(Sounds()==prepared,"Gameplay loaded an unprepared sound.");
        Console.WriteLine(JsonSerializer.Serialize(new{skyClaw=true,bodyFrames=15,blastFrames=10,fragments=8,saveResumeFrames=20,fragmentSaveResumeFrames=16,
            escapePresses=15,blastDamage=3,explosionCues=2,smallSlotsAfterWeaponDeath=9,godModeRelease=true,forcedRelease=true,preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));
        return 0;

        void Tick()=>BaseEngine.RunSingleFrame();
        Claw Live()=>engine.Entities.OfType<Claw>().Single(e=>e.Alive && !e.MarkedToRemove);
        Claw Capture()
        {
            input(Keys.NONE);var p=engine.Player;p.GodMode=false;p.NoClip=true;p.Invincible=false;p.Health=engine.HealthCapacity;
            p.Origin=(3720,700);p.Velocity=Vector.NULL_VECTOR;engine.Camera.SetOrigin((3520,560),false);
            Claw c=engine.Entities.Create<Claw>(new{Origin=new Vector(3520,560),KillOnOffscreen=false,ConcurrentLimit=0});c.Spawn();
            for(int i=0;i<5 && c.OriginalControl.Subphase!=2;i++)Tick();
            p.NoClip=false;p.Invincible=false;p.State=PlayerState.FALL;p.Origin=c.Origin+(0,24);p.Velocity=Vector.NULL_VECTOR;
            for(int i=0;i<25 && !p.IsCaptured;i++)Tick();
            Require(p.IsCaptured,"Native dive did not capture its eligible player: "+JsonSerializer.Serialize(new{c.OriginalControl.Phase,c.OriginalControl.Subphase,cy=c.Origin.Y.RawValue,py=p.Origin.Y.RawValue,p.Invincible,p.TakingDamage}));
            for(int i=0;i<12 && c.OriginalControl.Subphase!=4;i++)Tick();
            Require(c.OriginalControl.Capturing && c.OriginalControl.Subphase==4,"Capture did not enter its carry phase.");return c;
        }
        string[] ObserveEffects(int count)
        {
            var rows=new List<string>();
            for(int i=0;i<count;i++)
            {
                Tick();rows.Add(JsonSerializer.Serialize(new{rng=engine.RNG.Value,
                    firstFree=engine.FindFreeX1SmallEffectSlot(engine.UseOriginalObjectSlots?31:Consts.MAX_ENTITIES),
                    slots=engine.Entities.Where(e=>e is IX1SmallPoolEffect && (e.Alive || e.Spawning) && !e.MarkedToRemove)
                        .Select(e=>new{e.Index,type=e.GetType().FullName,slot=((IX1SmallPoolEffect)e).NativeSlot}).OrderBy(e=>e.slot).ToArray(),
                    parts=engine.Entities.OfType<Fragment>().Where(f=>f.Alive && !f.MarkedToRemove)
                    .OrderBy(f=>f.NativeSlot).Select(f=>new{f.NativeSlot,f.Kind,f.Facing,f.Direction,x=f.Origin.X.RawValue,y=f.Origin.Y.RawValue,
                        vx=f.Velocity.X.RawValue,vy=f.Velocity.Y.RawValue,f.Visible,f.OriginalControl.Tick,frame=f.CurrentAnimation.CurrentFrame}).ToArray()}));
            }
            return rows.ToArray();
        }
        string[] Observe(int count)
        {
            var rows=new List<string>();
            for(int i=0;i<count;i++)
            {
                Tick();var b=Live();var p=engine.Player;var c=b.OriginalControl;
                rows.Add(JsonSerializer.Serialize(new{rng=engine.RNG.Value,x=b.Origin.X.RawValue,y=b.Origin.Y.RawValue,vx=b.Velocity.X.RawValue,vy=b.Velocity.Y.RawValue,
                    c.Phase,c.Subphase,c.Wait,c.StruggleRemaining,c.FlashWait,c.FlashPeriod,c.Horizontal,c.Upward,c.Animation.Frame,c.Animation.Flags,c.Animation.Remaining,c.Animation.ScriptAddress,
                    px=p.Origin.X.RawValue,py=p.Origin.Y.RawValue,pvx=p.Velocity.X.RawValue,pvy=p.Velocity.Y.RawValue,p.CurrentStateID,playerAnimation=p.CurrentAnimationName,pf=p.CurrentAnimation?.CurrentFrame??-1,hp=p.Health.RawValue,p.Visible,p.Static,p.IsCaptured}));
            }
            return rows.ToArray();
        }
    }
    private sealed class DamageProbe:Sprite { }
    private static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
}
