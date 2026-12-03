using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using Keys = XSharp.Engine.Keys;

internal static class PlayerTechniquesSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input)
    {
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
        for(int i=0;i<150;i++)Tick(Keys.NONE);
        Require(engine.Player.Landed,"Player did not return to ground after Hadouken.");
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
        Require(sounds==Cached("precachedSounds")&&sheets==Cached("spriteSheets"),"Technique loaded late assets.");
        Require(cues.Any(c=>c.Command==0xAF),"Hadouken voice was not requested.");
        Console.WriteLine(JsonSerializer.Serialize(new {playerTechniques=true,hadouken=true,shoryuken=true,saveContinuation=true,noLateAssets=true,muted=true,noRom=engine.ROMPath==null}));
        return 0;
    }
}
