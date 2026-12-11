using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Body=XSharp.Enemies.X1.LiftCannon;
using Gun=XSharp.Enemies.X1.LiftCannonGun;
using Column=XSharp.Enemies.X1.LiftCannonColumn;
using Shot=XSharp.Enemies.X1.LiftCannonShot;
using Smoke=XSharp.Enemies.X1.LiftCannonSmoke;
using Keys=XSharp.Engine.Keys;

internal static class LiftCannonSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input)
    {
        engine.Camera.FocusOn=null!;engine.NoCameraConstraints=true;input(Keys.NONE);
        foreach(var e in engine.Entities.OfType<Enemy>().ToArray()){e.Respawnable=e.SpawnOnNear=false;e.Kill();}
        foreach(var e in engine.Entities.OfType<XSharp.Enemies.X1.SeaAttackerSpawner>().ToArray()){e.Respawnable=e.SpawnOnNear=false;e.Kill();}
        var player=engine.Player;player.GodMode=true;player.NoClip=true;
        Vector home=player.Origin+(96,-48);player.Origin=home+(0,-200);player.Velocity=Vector.NULL_VECTOR;
        // Camera.SetOrigin receives its center. Keep the natural landing floor
        // above the player's camera-relative abyss boundary during boarding.
        engine.Camera.SetOrigin(home+(0,-32),false);Tick();
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int Sounds()=>((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        int prepared=Sounds();var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        Require(engine.Content.TryCreate(OriginalGame.X1,0x59,engine,255,home,out var registered) && registered is Body,"Native event59 was not bound to its reviewed platform.");
        Body body=(Body)registered;body.SpawnOnNear=body.Respawnable=body.KillOnOffscreen=false;body.Spawn();
        for(int i=0;i<100 && !engine.Entities.OfType<Shot>().Any(s=>s.Alive || s.Spawning);i++)Tick();
        Require(engine.Entities.OfType<Gun>().Single(g=>g.Alive).Health==4,"Source gun did not have four HP.");
        Require(body.CurrentAnimation.CurrentFrame==8 && engine.Entities.OfType<Column>().Any(c=>c.Alive && c.CurrentAnimation.CurrentFrame==7),"Platform or column borrowed gun frames.");
        Require(engine.Entities.OfType<Shot>().Any(s=>s.Alive && s.CurrentAnimation.CurrentFrame==6),"Source firing did not use the copied bullet image6.");
        Require(engine.Entities.OfType<Smoke>().Any(s=>s.Alive && s.SpriteSheetName=="TombotDust"),"Stationary small09 did not use the prepared common smoke art.");
        using var saved=new MemoryStream();using(var w=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(w);
        string[] first=Observe(32);saved.Position=0;using(var r=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(r);
        Require(first.SequenceEqual(Observe(32)),"Coupled body/head/column/shot/smoke/slot/RNG save continuation diverged.");
        body=Live();player=engine.Player;
        var gun=engine.Entities.OfType<Gun>().Single(g=>g.Alive);var probe=new NormalBusterProbe();typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe,true);
        probe.Hurt(gun,1);Require(gun.Health==2,"Native normal shot did not remove two gun HP.");Tick();probe.Hurt(gun,1);
        Require(gun.MarkedToRemove && body.Alive,"Gun destruction incorrectly destroyed the whole elevator.");
        for(int i=0;i<150 && body.OriginalControl.Phase!=14;i++)Tick();
        Require(body.OriginalControl.Phase==14,"Released platform failed to land on the imported terrain: "+JsonSerializer.Serialize(new{x=body.Origin.X.RawValue,y=body.Origin.Y.RawValue,body.OriginalControl.Phase,body.OriginalControl.Contacts}));
        player.NoClip=false;player.State=PlayerState.STAND;player.Origin=body.Origin;
        player.Origin+=(0,body.Hitbox.Top-player.Hitbox.Bottom);player.Velocity=Vector.NULL_VECTOR;
        for(int i=0;i<115 && body.OriginalControl.Phase!=16;i++)Tick();
        Require(body.OriginalControl.Phase==16,"Ninety-update boarding hold did not restart upward travel: "+JsonSerializer.Serialize(new{body.OriginalControl.Phase,body.OriginalControl.RiderWait,by=body.Origin.Y.RawValue,px=player.Origin.X.RawValue,py=player.Origin.Y.RawValue,vy=player.Velocity.Y.RawValue,player.Alive,player.Dying,player.NoClip,player.GodMode,feet=player.Hitbox.Bottom.RawValue,top=body.Hitbox.Top.RawValue,left=body.Hitbox.Left.RawValue,right=body.Hitbox.Right.RawValue}));
        Vector relative=player.Origin-body.Origin;for(int i=0;i<12;i++)Tick();
        Require((player.Origin.Y-body.Origin.Y-relative.Y).Abs<=1,"X was not carried stably by the ascending platform.");
        var jumpY=player.Origin.Y;input(Keys.JUMP);for(int i=0;i<9;i++)Tick();input(Keys.NONE);
        Require(player.Origin.Y<jumpY-12 && player.Velocity.Y<0,"Jump from the ascending platform lost its upward impulse: "+JsonSerializer.Serialize(new{before=jumpY.RawValue,after=player.Origin.Y.RawValue,vy=player.Velocity.Y.RawValue,player.State,player.Landed,player.Alive,player.Dying}));
        body.Kill();for(int i=0;i<3;i++)Tick();
        Require(!engine.Entities.OfType<Gun>().Any(g=>g.Alive && !g.MarkedToRemove) && !engine.Entities.OfType<Column>().Any(c=>c.Alive && !c.MarkedToRemove),"Owner removal left orphaned parts.");
        Require(cues.Count(c=>c.Command==0x23 && c.Source==typeof(Gun).FullName)==1,"Gun destruction did not produce exactly one native explosion cue.");
        Require(cues.All(c=>c.Source!=typeof(Shot).FullName && c.Source!=typeof(Smoke).FullName),"Silent native projectile/smoke gained an invented cue.");
        Require(Sounds()==prepared,"Gameplay loaded unprepared audio.");
        Console.WriteLine(JsonSerializer.Serialize(new{liftCannon=true,sourceFactory=true,atlasFrames=15,gunHp=4,normalHits=2,saveResumeFrames=32,
            landed=true,boardingUpdates=90,stableCarry=true,jumpImpulse=true,ownerCleanup=true,preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));return 0;

        void Tick()=>BaseEngine.RunSingleFrame();
        Body Live()=>engine.Entities.OfType<Body>().Single(b=>b.Alive && !b.MarkedToRemove);
        string[] Observe(int count)
        {
            var rows=new List<string>();
            for(int i=0;i<count;i++)
            {
                Tick();var b=Live();var c=b.OriginalControl;
                rows.Add(JsonSerializer.Serialize(new{rng=engine.RNG.Value,x=b.Origin.X.RawValue,y=b.Origin.Y.RawValue,vy=b.Velocity.Y.RawValue,
                    c.Phase,c.HeadPhase,c.Upward,c.HeadAlive,c.SecondaryColumn,c.RiderWait,c.HeadAnimation.Frame,c.HeadAnimation.Flags,c.HeadAnimation.Remaining,c.HeadAnimation.ScriptAddress,
                    parts=engine.Entities.OfType<Sprite>().Where(e=>e is Gun or Column or Shot or Smoke && e.Alive && !e.MarkedToRemove).OrderBy(e=>e.Index)
                        .Select(e=>new{e.Index,type=e.GetType().Name,x=e.Origin.X.RawValue,y=e.Origin.Y.RawValue,vx=e.Velocity.X.RawValue,vy=e.Velocity.Y.RawValue,
                            frame=e.CurrentAnimation.CurrentFrame,e.Visible,slot=e is Shot shot?shot.NativeSlot.Address:e is Smoke smoke?smoke.NativeSlot:-1}).ToArray()}));
            }
            return rows.ToArray();
        }
    }
    private sealed class NormalBusterProbe:Sprite,INativeWeaponAttack
    {
        public OriginalGame WeaponGame=>OriginalGame.X1;
        public byte NativeWeaponIndex=>0;
    }
    private static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
}
