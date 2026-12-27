using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Sound;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Body=XSharp.Enemies.X1.Hotarion;
using Trail=XSharp.Enemies.X1.HotarionTrail;
using Mask=XSharp.Enemies.X1.HotarionLightMask;
using Keys=XSharp.Engine.Keys;

internal static class HotarionSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input,Func<int[]> readPixels,Action<Action?> beforePresent)
    {
        engine.Camera.FocusOn=null!;engine.NoCameraConstraints=true;
        foreach(var e in engine.Entities.OfType<Enemy>().ToArray()){e.Respawnable=e.SpawnOnNear=false;e.Kill();}
        foreach(var e in engine.Entities.OfType<XSharp.Enemies.X1.SeaAttackerSpawner>().ToArray()){e.Respawnable=e.SpawnOnNear=false;e.Kill();}
        input(Keys.NONE);engine.Player.NoClip=true;engine.Player.GodMode=true;
        // Place X in the first powered corridor, below a rightward light strip.
        engine.Player.Origin=(1350,676);engine.Player.Velocity=Vector.NULL_VECTOR;
        engine.Camera.SetOrigin((1308,640),false);
        var area=engine.Entities.OfType<PowerPlantLight>().Single(m=>m.ActivationLeft==304);
        if(!area.Alive && !area.Spawning)area.Spawn();
        Tick();
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int Sounds()=>((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        int prepared=Sounds();var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        Body body=engine.Entities.Create<Body>(new{Origin=new Vector(1220,580),KillOnOffscreen=false});body.Spawn();
        for(int i=0;i<3;i++)Tick();
        Require(body.OriginalControl.LightingActive,"Native light did not reach its active phase.");
        Require(cues.Count(c=>c.Command==0x33)==1,"Light entry did not request common33 once.");
        Require(engine.Entities.OfType<Mask>().Count(e=>e.Alive && !e.MarkedToRemove)==1,"Missing shared scene mask.");
        var start=body.Origin;int flightDraws=0;
        engine.RNG.Advanced+=CountFlight;
        for(int i=0;i<9;i++)Tick();
        Require(body.Origin==start+(54,0) && body.Velocity==new Vector(6,0),"Native flight lost its six-pixel step.");
        engine.RNG.Advanced-=CountFlight;
        Require(flightDraws==9,"Flight/trails consumed RNG beyond the once-per-update engine step: "+flightDraws);
        Require(engine.Entities.OfType<Trail>().Any(t=>t.Alive && t.CurrentAnimation.CurrentFrame is >=3 and <=7),"Cosmetic native trail images were not used.");
        Require(!engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>().Any(e=>e.Alive || e.Spawning),"Firefly emitted a hostile generic projectile.");
        using var saved=new MemoryStream();using(var w=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(w);
        byte[] displayedLeft=[],displayedRight=[];
        int displayedSubtraction=0;
        string[] first=Observe(20);saved.Position=0;using(var r=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(r);
        string[] second=Observe(20);Require(first.SequenceEqual(second),"Body/window/trail/slot/RNG continuation changed across save/resume.");
        body=Live();int changedPixels=0,playerPixels=0,enemyPixels=0,hudPixels=0,windowPixels=0;
        CheckLightPixels();
        void CheckLightPixels()
        {
            // Toggle one subject at a time on the same logical update. This excludes
            // transparent sprite/HUD texels and eliminates motion as a source of changes.
            var marker=engine.Entities.OfType<PowerPlantLight>().Single(m=>m.Subtraction>0);
            var mask=engine.Entities.OfType<Mask>().Single(m=>m.Alive && !m.MarkedToRemove);
            var alive=typeof(Entity).GetProperty(nameof(Entity.Alive))!;
            var hud=engine.Entities.OfType<HUD>().Where(h=>h.Alive && h.Visible).ToArray();
            var present=typeof(BaseEngine).GetField("presentationOnly",hidden)!;
            int[] Sample()
            {
                int[]? pixels=null;
                beforePresent(()=>pixels=readPixels());
                Tick();
                return pixels??throw new InvalidOperationException("Missing frame readback.");
            }
            long frame=engine.FrameCounter;
            present.SetValue(engine,true);
            try
            {
                var shaded=Sample();
                Require(shaded.SequenceEqual(Sample()),"A redraw advanced the power plant lighting.");
                // Suppress the provider itself, independently of its implementation.
                // The old scene overlay stayed opaque even with the circuit disabled.
                alive.SetValue(mask,false);
                var unwindowed=Sample();
                marker.Enabled=false;
                var clear=Sample();
                engine.Player.Visible=false;
                var withoutPlayer=Sample();
                engine.Player.Visible=true;
                body.Visible=false;
                var withoutEnemy=Sample();
                body.Visible=true;
                foreach(var h in hud)h.Visible=false;
                var withoutHud=Sample();
                Require(engine.FrameCounter==frame,"Presentation changed the simulation.");
                int wrongInside=0,wrongOutside=0;
                int scale=(int)System.Math.Sqrt(clear.Length/(256*224));
                Require(scale>0 && clear.Length==256*224*scale*scale,"Unexpected stage dimensions.");
                for(int i=0;i<clear.Length;i++)
                {
                    int x=i%(256*scale)/scale,y=i/(256*scale)/scale;
                    bool inside=displayedLeft[y]<=x && x<=displayedRight[y];
                    if(clear[i]!=withoutPlayer[i])
                    {
                        Require(clear[i]==shaded[i],"Hotarion darkened an X pixel.");
                        if(!inside)playerPixels++;
                    }
                    else if(clear[i]!=withoutEnemy[i])
                    {
                        Require(clear[i]==shaded[i],"Hotarion darkened an enemy pixel.");
                        if(!inside)enemyPixels++;
                    }
                    else if(clear[i]!=withoutHud[i])
                    {
                        Require(clear[i]==shaded[i],"Hotarion darkened a HUD pixel.");
                        if(!inside)hudPixels++;
                    }
                    else if(inside)
                    {
                        if(clear[i]!=shaded[i])wrongInside++;
                        if(clear[i]!=unwindowed[i])windowPixels++;
                    }
                    else
                    {
                        if(unwindowed[i]!=shaded[i])wrongOutside++;
                        if(clear[i]!=shaded[i])changedPixels++;
                    }
                }
                Require(playerPixels>100,"No visible X pixels outside the light window.");
                Require(enemyPixels>100,"No visible enemy pixels outside the light window.");
                Require(hudPixels>100,"No visible HUD pixels outside the light window.");
                Require(windowPixels>100,"The light window covered no colored pixels.");
                Require(changedPixels>2000,"Power plant subtraction missed the tile planes.");
                Require(wrongInside==0 && wrongOutside==0,
                    $"Mismatched color-window pixels: {wrongInside} inside, {wrongOutside} outside.");

                // A black backdrop would hide a missing CGADSUB bit 5. Use a
                // controlled nonblack clear while retaining the same live window.
                marker.Enabled=true;
                alive.SetValue(mask,true);
                var backgroundColor=engine.BackgroundColor;
                var layers=new[]{"drawBackground","drawDownLayer","drawUpLayer","drawSprites"}
                    .Select(name=>typeof(BaseEngine).GetField(name,hidden)!)
                    .ToDictionary(field=>field,field=>(bool)field.GetValue(engine)!);
                try
                {
                    foreach(var field in layers.Keys)field.SetValue(engine,false);
                    const uint source=0xFFFFB563;
                    engine.BackgroundColor=XSharp.Graphics.Color.FromBgra(source);
                    int amount=displayedSubtraction;
                    int dark=(int)(SnesTileRenderer.SubtractFixedColor(source,amount,amount,amount)&0xffffff);
                    var backdrop=Sample();
                    for(int i=0;i<backdrop.Length;i++)
                    {
                        int x=i%(256*scale)/scale,y=i/(256*scale)/scale;
                        bool inside=displayedLeft[y]<=x && x<=displayedRight[y];
                        int expected=inside?(int)(source&0xffffff):dark;
                        if((backdrop[i]&0xffffff)!=expected)
                            throw new InvalidOperationException($"Backdrop at ({x},{y}): {backdrop[i]:X8}, expected RGB {expected:X6}.");
                    }
                }
                finally
                {
                    engine.BackgroundColor=backgroundColor;
                    foreach(var (field,value) in layers)field.SetValue(engine,value);
                }
            }
            finally
            {
                marker.Enabled=true;
                alive.SetValue(mask,true);
                engine.Player.Visible=true;
                body.Visible=true;
                foreach(var h in hud)h.Visible=true;
                present.SetValue(engine,false);
                beforePresent(null);
            }
        }
        body=Live();var probe=new BusterProbe();typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe,true);
        int draws=0;engine.RNG.Advanced+=(_,_)=>draws++;
        probe.Hurt(body,1);
        Require(body.Health==0 && body.OriginalControl.Closing,"One normal native buster did not select row1 lethal damage.");
        Require(draws==1 && cues.Count(c=>c.Command==0x23)==1,"Weapon death did not emit exactly one common explosion/drop draw.");
        int collapse=0;while(body.Alive && !body.MarkedToRemove && collapse<24){Tick();collapse++;}
        Require(collapse==18,"Light collapse did not retain its eighteen source updates: "+collapse);
        for(int i=0;i<3;i++)Tick();
        Require(!engine.Entities.OfType<Mask>().Any(e=>e.Alive && !e.MarkedToRemove),"Removed firefly left a stale scene mask.");
        Require(draws==1+collapse+3 && Sounds()==prepared,"Collapse drew extra drop RNG or loaded a late sound.");
        Console.WriteLine(JsonSerializer.Serialize(new{hotarion=true,bodyFrames=3,trailFrames=5,saveResumeFrames=20,collapseUpdates=collapse,
            flightRngDraws=flightDraws-9,deathRngDraws=draws-collapse-3,lightCues=cues.Count(c=>c.Command==0x33),explosionCues=cues.Count(c=>c.Command==0x23),
            changedPixels,playerPixels,enemyPixels,hudPixels,windowPixels,preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));return 0;

        void Tick()=>BaseEngine.RunSingleFrame();
        void CountFlight(ushort previous,ushort next)=>flightDraws++;
        Body Live()=>engine.Entities.OfType<Body>().Single(e=>e.Alive && !e.MarkedToRemove);
        string[] Observe(int count)
        {
            var rows=new List<string>();
            for(int i=0;i<count;i++)
            {
                // NMI transfers the previous simulation update's edge tables and fixed RGB.
                if(i==count-1)
                {
                    var submitted=Live().OriginalControl;
                    displayedLeft=submitted.Left.ToArray();
                    displayedRight=submitted.RightEdge.ToArray();
                    displayedSubtraction=engine.Entities.OfType<PowerPlantLight>().Single(m=>m.Subtraction>0).Subtraction;
                }
                Tick();var b=Live();var c=b.OriginalControl;
                rows.Add(JsonSerializer.Serialize(new{rng=engine.RNG.Value,x=b.Origin.X.RawValue,y=b.Origin.Y.RawValue,
                    vx=b.Velocity.X.RawValue,vy=b.Velocity.Y.RawValue,b.Visible,c.LightPhase,c.Closing,c.Animation.Frame,c.Animation.Remaining,
                    left=Convert.ToBase64String(c.Left),right=Convert.ToBase64String(c.RightEdge),
                    firstFree=engine.FindFreeX1SmallEffectSlot(engine.UseOriginalObjectSlots?31:Consts.MAX_ENTITIES),
                    trails=engine.Entities.OfType<Trail>().Where(t=>t.Alive && !t.MarkedToRemove).OrderBy(t=>t.NativeSlot)
                        .Select(t=>new{t.NativeSlot,x=t.Origin.X.RawValue,y=t.Origin.Y.RawValue,vx=t.Velocity.X.RawValue,vy=t.Velocity.Y.RawValue,
                            t.Visible,t.Facing,t.Direction,frame=t.CurrentAnimation.CurrentFrame}).ToArray()}));
            }
            return rows.ToArray();
        }
    }
    private sealed class BusterProbe:Sprite,INativeWeaponAttack
    {
        public OriginalGame WeaponGame=>OriginalGame.X1;
        public byte NativeWeaponIndex=>0;
    }
    private static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
}
