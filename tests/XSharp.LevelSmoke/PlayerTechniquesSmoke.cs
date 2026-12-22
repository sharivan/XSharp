using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Sound;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using Keys = XSharp.Engine.Keys;

internal static class PlayerTechniquesSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input, string? capturePath = null, Action<Action?>? beforePresent = null)
    {
        Console.Error.WriteLine("Technique smoke: gameplay initialized.");
        static void Require(bool condition,string message) {if(!condition)throw new InvalidOperationException(message);}
        void Tick(Keys keys) {input(keys);BaseEngine.RunSingleFrame();}
        int Cached(string name)=>((System.Collections.ICollection)typeof(BaseEngine).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(engine)!).Count;
        for(int i=0;i<8;i++)if(engine.GetSoundChannelByIndex(i)is NAudioSoundChannel sound)sound.Muted=true;
        engine.Player.Invincible=true;engine.Player.Health=engine.HealthCapacity=32;
        engine.PlayerHasHadouken=true;engine.PlayerHasShoryuken=true;
        Require(engine.Player.Landed,"Technique smoke requires a normal grounded spawn.");
        int sounds=Cached("precachedSounds"),sheets=Cached("spriteSheets");
        Require(engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1,0xAF,"Hadouken precache probe","PlayerTechniquesSmoke",channelIndex:1),"Hadouken voice is missing from the prepared audio bank.");
        engine.StopSound(1);
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        Tick(Keys.DOWN);Tick(Keys.DOWN|Keys.RIGHT);Tick(Keys.RIGHT);Tick(Keys.SHOT);
        var start=engine.Player.Origin;
        for(int i=2;i<=12;i++)Tick(Keys.NONE);
        Require(engine.Player.Origin==start,"Hadouken moved the player during preparation.");
        using var saved=new MemoryStream();
        using(var writer=new BinaryWriter(saved,System.Text.Encoding.UTF8,true))engine.Serialize(writer);
        for(int i=13;i<=18;i++)Tick(Keys.NONE);
        Require(engine.Entities.OfType<X1HadoukenWeapon>().Count(w=>w.Alive||w.Spawning)==1,"Hadouken did not emit once on update18.");
        var expected=(engine.Player.Origin,engine.Player.Velocity,engine.RNG.Value);
        saved.Position=0;using(var reader=new BinaryReader(saved,System.Text.Encoding.UTF8,true))engine.Deserialize(reader);
        for(int i=13;i<=18;i++)Tick(Keys.NONE);
        Require(expected==(engine.Player.Origin,engine.Player.Velocity,engine.RNG.Value),"Hadouken snapshot continuation diverged.");
        ValidateProjectile("right");
        for(int i=0;i<150;i++)Tick(Keys.NONE);
        // Establish the opposite facing before starting the relative-direction command.
        // The second Left edge in Down+Left would otherwise request a command dash.
        Tick(Keys.LEFT);
        Wait(XSharp.Engine.Players.CommandDashControl.Window);
        Require(engine.Player.Direction == Direction.LEFT && engine.Player.Landed,
            $"Left command requires grounded facing left, got {engine.Player.State}/{engine.Player.Direction}.");
        Tick(Keys.DOWN);Tick(Keys.DOWN|Keys.LEFT);Tick(Keys.LEFT);Tick(Keys.SHOT);
        for(int i=2;i<=18;i++)Tick(Keys.NONE);
        ValidateProjectile("left");
        for(int i=0;i<150;i++)Tick(Keys.NONE);

        Console.Error.WriteLine("Technique smoke: Hadouken/save continuation passed.");
        Require(engine.Player.Landed,"Player did not return to ground after Hadouken.");
        Tick(Keys.RIGHT);
        Wait(XSharp.Engine.Players.CommandDashControl.Window);
        Tick(Keys.RIGHT);Tick(Keys.DOWN);Tick(Keys.DOWN|Keys.RIGHT);Tick(Keys.SHOT);
        Require(engine.Player.Shoryukening,"The Shoryuken command did not start.");
        var ground=engine.Player.Origin;
        bool weapon=false,ascent=false;
        for(int i=0;i<180;i++)
        {
            Tick(Keys.NONE);
            weapon|=engine.Entities.OfType<X2ShoryukenWeapon>().Any(w=>w.Alive||w.Spawning);
            ascent|=engine.Player.Origin.Y<ground.Y-24;
            if(i>30&&!engine.Player.Shoryukening)break;
        }
        Require(weapon&&ascent&&!engine.Player.Shoryukening&&engine.Player.Landed,"Shoryuken launch/weapon/landing did not complete.");
        Console.Error.WriteLine("Technique smoke: Shoryuken passed.");
        engine.PlayerHasZSaber=true;
        engine.EquipArmor(ArmorParts.Arms,null);
        void Charge(int updates)
        {
            Tick(Keys.NONE);
            for(int i=0;i<updates;i++)Tick(Keys.SHOT);
            Tick(Keys.NONE);
        }
        void Wait(int updates) {for(int i=0;i<updates;i++)Tick(Keys.NONE);}
        Charge(81);Wait(180);
        Require(!engine.Entities.OfType<ChargingEffect>().Any(e=>e.Charger==engine.Player&&(e.Alive||e.Spawning)),"Stored saber incorrectly retained charge particles.");
        Tick(Keys.SHOT);
        Require(engine.Player.SaberSlashing,"Unarmored full-charge release did not store the saber.");
        Wait(9);
        Require(engine.Entities.OfType<X3SaberWeapon>().Any(w=>!w.Wave&&(w.Alive||w.Spawning)),"Saber melee did not spawn at its animation marker.");
        for(int i=0;i<4;i++)Tick(Keys.JUMP);
        Require(!engine.Player.Landed,"Saber ground action did not allow a jump.");
        using var saberSaved=new MemoryStream();
        using(var writer=new BinaryWriter(saberSaved,System.Text.Encoding.UTF8,true))engine.Serialize(writer);
        Wait(6);
        var saberExpected=(engine.Player.Origin,engine.Player.Velocity,engine.RNG.Value,
            Weapons:string.Join(";",engine.Entities.OfType<X3SaberWeapon>().Where(w=>w.Alive||w.Spawning).Select(w=>$"{w.Wave}:{w.Origin}:{w.Damage}")));
        saberSaved.Position=0;using(var reader=new BinaryReader(saberSaved,System.Text.Encoding.UTF8,true))engine.Deserialize(reader);
        Wait(6);
        Require(saberExpected==(engine.Player.Origin,engine.Player.Velocity,engine.RNG.Value,
            string.Join(";",engine.Entities.OfType<X3SaberWeapon>().Where(w=>w.Alive||w.Spawning).Select(w=>$"{w.Wave}:{w.Origin}:{w.Damage}"))),"Saber binary continuation diverged.");
        Wait(70);
        Require(!engine.Player.SaberSlashing&&engine.Player.Landed,"Air saber did not return control and land.");
        Console.Error.WriteLine("Technique smoke: unarmored/air Saber save continuation passed.");
        engine.EquipArmor(ArmorParts.Arms,new(OriginalGame.X3));
        Charge(201);Wait(70);Tick(Keys.SHOT);Wait(180);Tick(Keys.SHOT);
        Require(engine.Player.SaberSlashing,"Upgraded charge did not preserve saber after both arm shots.");
        bool wave=false;
        for(int i=0;i<70;i++)
        {
            Tick(Keys.NONE);
            wave|=engine.Entities.OfType<X3SaberWeapon>().Any(w=>w.Wave&&(w.Alive||w.Spawning)&&w.Damage==48);
        }
        Require(wave&&!engine.Player.SaberSlashing,"Upgraded saber did not emit its native-damage wave and complete.");
        Require(sounds==Cached("precachedSounds")&&sheets==Cached("spriteSheets"),"Technique loaded late assets.");
        Require(cues.Any(c=>c.Command==0xAF),"Hadouken voice was not requested.");
        Require(cues.Any(c=>c.Game==OriginalGame.X3&&c.Command==0x46),"Saber slash sound was not requested.");
        Console.WriteLine(JsonSerializer.Serialize(new {playerTechniques=true,hadouken=true,hadoukenRenderedDirections=2,shoryuken=true,zSaber=true,saberWave=true,saveContinuation=true,noLateAssets=true,muted=true,noRom=engine.ROMPath==null}));
        return 0;

        void ValidateProjectile(string direction)
        {
            for (int i = 0; i < 5; i++) Tick(Keys.NONE);
            var projectile = engine.Entities.OfType<X1HadoukenWeapon>().SingleOrDefault(w => w.Alive && !w.MarkedToRemove)
                ?? throw new InvalidOperationException($"Missing {direction} Hadouken at {engine.Player.Origin}, " +
                    $"state={engine.Player.State}, facing={engine.Player.Direction}, HP={engine.Player.Health}, owned={engine.PlayerHasHadouken}.");
            Require(projectile.Visible && projectile.CurrentAnimation is { Visible: true } &&
                projectile.SpriteSheetName == "Hadouken Projectile X1" && projectile.CurrentAnimationName == "Original",
                "The admitted Hadouken projectile has no active prepared presentation.");
            var sourceFrame = engine.GetSpriteSheetByName("Hadouken Projectile X1").GetFrame(projectile.CurrentAnimation!.CurrentFrame);
            Require(projectile.DrawBox.Width == sourceFrame.BoundingBox.Width && projectile.DrawBox.Height == sourceFrame.BoundingBox.Height,
                "Hadouken culling does not use the active native projectile frame.");
            if (capturePath != null)
            {
                string path = Path.Combine(Path.GetDirectoryName(capturePath)!,
                    Path.GetFileNameWithoutExtension(capturePath) + "-" + direction + ".png");
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                Require(beforePresent != null, "A screenshot must be captured before presentation.");
                beforePresent!(() =>
                {
                    using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface, path, SharpDX.Direct3D9.ImageFileFormat.Png);
                });
                try { Tick(Keys.NONE); } finally { beforePresent!(null); }
            }
        }
    }
}
