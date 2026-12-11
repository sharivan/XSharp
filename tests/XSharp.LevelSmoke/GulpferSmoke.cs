using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Gulpfer=XSharp.Enemies.X1.Gulpfer;
using GulpferBubble=XSharp.Enemies.X1.GulpferBubble;
using Keys=XSharp.Engine.Keys;

internal static class GulpferSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input)
    {
        engine.Camera.FocusOn=null!;engine.NoCameraConstraints=true;
        foreach(var e in engine.Entities.OfType<Enemy>().ToArray()){e.SpawnOnNear=e.Respawnable=false;e.Kill();}
        foreach(var e in engine.Entities.OfType<XSharp.Enemies.X1.SeaAttackerSpawner>().ToArray()){e.SpawnOnNear=e.Respawnable=false;e.Kill();}
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int Sounds()=>((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        int prepared=Sounds();var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        var fish=Capture(false);var player=engine.Player;var heldHealth=player.Health;
        Require(player.IsCaptured && !player.Visible && !player.InputLocked && player.Static,"Swallowed player control/visibility flags differ.");
        using var saved=new MemoryStream();using(var writer=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(writer);
        string[] first=Observe(64);saved.Position=0;using(var reader=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(reader);
        string[] second=Observe(64);Require(first.SequenceEqual(second),"Gulpfer save/resume changed body/player/animation/RNG state.");
        fish=engine.Entities.OfType<Gulpfer>().Single(e=>e.Alive && !e.MarkedToRemove);player=engine.Player;
        for(int i=64;i<179;i++)Tick();Require(player.Health==heldHealth,"Periodic damage arrived before180 swallowed updates.");
        Tick();Require(player.Health==heldHealth-2 && player.IsCaptured && !player.TakingDamage,"Periodic damage must bypass ordinary invincibility without hurt pose.");
        var hp=fish.Health;input(Keys.SHOT);Tick(3);input(Keys.NONE);Tick(2);
        Require(fish.Health==hp-1,"A new swallowed normal buster request did not hit its captor exactly once: "+fish.Health);
        Require(!engine.Entities.OfType<Weapon>().Any(w=>w.Alive && !w.MarkedToRemove && w.Shooter==player),"Swallowed shot escaped into the map.");
        int presses=0;
        while(!fish.OriginalControl.Dying && presses++<6)
        {
            input(Keys.JUMP);Tick(3);input(Keys.NONE);Tick(2);
            for(int i=0;i<100 && fish.OriginalControl.Subphase==4 && !fish.OriginalControl.Dying;i++)Tick();
        }
        Require(fish.OriginalControl.Dying && presses==5,"Five jump struggles must finish the nine-HP captured body.");
        Require(!player.IsCaptured && player.Visible && !player.Static,"Struggle death stranded the player.");
        int Explosions()=>engine.Entities.Count(e=>e.GetType().FullName=="XSharp.Engine.Entities.Effects.ExplosionEffect");
        int explosions=Explosions();
        for(int i=0;i<150 && fish.Alive && !fish.MarkedToRemove;i++)Tick();
        Require((!fish.Alive || fish.MarkedToRemove) && Explosions()==explosions,"Own death must finish without a generic explosion: "+
            JsonSerializer.Serialize(new{fish.Alive,fish.MarkedToRemove,fish.OriginalControl.Phase,frame=fish.OriginalControl.Animation.Frame,before=explosions,after=Explosions()}));
        fish=Capture(true);player=engine.Player;
        var probe=new DamageProbe();typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe,true);probe.Hurt(fish,10);
        Require(fish.OriginalControl.Dying && fish.OriginalControl.Animation.Frame==1,"Weapon death must use native script7.");
        Require(!player.IsCaptured && player.Visible && !player.Static,"Weapon death did not release its suspended player.");
        for(int i=0;i<150 && fish.Alive && !fish.MarkedToRemove;i++)Tick();Require(!fish.Alive || fish.MarkedToRemove,"Weapon-death script never retired.");
        fish=Capture(false);player=engine.Player;
        var request=new NativeRequestProbe();request.Prepare(player);
        Require(fish.ReceiveCapturedWeapon(player,request) && fish.Health==6,"Harmless charged muzzle phase lost the request's native four-point damage.");
        fish.Kill();Tick();Require(!player.IsCaptured && player.Visible && !player.Static,"Forced captor removal stranded the player.");
        Require(cues.Count(c=>c.Command==0x23 && c.Source==typeof(Gulpfer).FullName)==2,"Each own death must request one explosion cue.");
        Require(Sounds()==prepared,"Gulpfer interaction loaded an unprepared sound.");
        Console.WriteLine(JsonSerializer.Serialize(new{gulpfer=true,bodyFrames=30,bubbleFrames=12,saveResumeFrames=64,
            periodicDamage=true,swallowedShot=true,harmlessMuzzleRequest=true,forcedRemoval=true,jumpStruggles=5,ownDeaths=2,preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));
        return 0;

        Gulpfer Capture(bool stopAtMouth)
        {
            var p=engine.Player;p.GodMode=false;p.NoClip=true;p.Invincible=true;p.Health=engine.HealthCapacity;
            p.Origin=(3720,560);engine.Camera.SetOrigin((3520,512),false);input(Keys.NONE);
            Gulpfer body=engine.Entities.Create<Gulpfer>(new{Origin=new Vector(3520,560),KillOnOffscreen=false});body.Spawn();
            for(int i=0;i<45 && body.OriginalControl.Phase!=4;i++)Tick();Require(body.OriginalControl.Phase==4,"Native initial drift never opened the mouth.");
            Require(engine.Entities.OfType<GulpferBubble>().Any(b=>b.Alive && b.SpriteSheetName=="GulpferBubble"),"Anchored bubble did not use its own prepared art.");
            p.NoClip=false;p.State=PlayerState.FALL;p.Origin=body.Origin+(16,0);p.Velocity=Vector.NULL_VECTOR;
            for(int i=0;i<12 && !p.IsCaptured;i++)Tick();Require(p.IsCaptured,"Mouth did not capture the nearby eligible player.");
            if(!stopAtMouth)
                for(int i=0;i<120 && !body.OriginalControl.Swallowed;i++)Tick();
            Require(stopAtMouth || body.OriginalControl.Swallowed,"Mouth animation did not enter swallowed control.");
            return body;
        }
        void Tick(int count=1){for(int i=0;i<count;i++)BaseEngine.RunSingleFrame();}
        string[] Observe(int count)
        {
            var rows=new List<string>();
            for(int i=0;i<count;i++)
            {
                Tick();var body=engine.Entities.OfType<Gulpfer>().Single(e=>e.Alive && !e.MarkedToRemove);var p=engine.Player;
                Require(p.IsCaptured && !p.Visible,"Save/resume observation lost its swallowed player.");
                rows.Add(JsonSerializer.Serialize(new{rng=engine.RNG.Value,x=body.Origin.X.RawValue,y=body.Origin.Y.RawValue,
                    vx=body.Velocity.X.RawValue,vy=body.Velocity.Y.RawValue,body.OriginalControl.Phase,
                    body.OriginalControl.Subphase,body.OriginalControl.Wait,body.OriginalControl.Animation.Remaining,
                    body.OriginalControl.Animation.ScriptAddress,bodyHp=body.Health.RawValue,frame=body.CurrentAnimation.CurrentFrame,
                    playerX=p.Origin.X.RawValue,playerY=p.Origin.Y.RawValue,playerVx=p.Velocity.X.RawValue,playerVy=p.Velocity.Y.RawValue,hp=p.Health.RawValue,p.CurrentStateID,
                    bubbles=engine.Entities.OfType<GulpferBubble>().Where(b=>b.Alive && !b.MarkedToRemove).OrderBy(b=>b.Index)
                        .Select(b=>new{b.Index,b.NativeSlot,x=b.Origin.X.RawValue,y=b.Origin.Y.RawValue,frame=b.CurrentAnimation.CurrentFrame}).ToArray()}));
            }
            return rows.ToArray();
        }
    }
    private sealed class DamageProbe:Sprite { }
    private sealed class NativeRequestProbe:Weapon,INativeWeaponAttack
    {
        public XSharp.Engine.Content.OriginalGame WeaponGame=>XSharp.Engine.Content.OriginalGame.X1;
        public byte NativeWeaponIndex=>3;
        public void Prepare(Player player){typeof(Entity).GetProperty(nameof(Alive))!.SetValue(this,true);Shooter=player;Damage=0;}
    }
    private static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
}
