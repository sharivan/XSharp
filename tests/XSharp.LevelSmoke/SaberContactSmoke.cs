using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class SaberContactSmoke
{
    internal static int Run(BaseEngine engine)
    {
        void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
        void Tick(){BaseEngine.RunSingleFrame();}
        for(int i=0;i<8;i++)if(engine.GetSoundChannelByIndex(i)is NAudioSoundChannel sound)sound.Muted=true;
        engine.PlayerGodMode=true;
        var player=engine.Player;
        var penguin=(ChillPenguin)engine.Boss;
        penguin.Spawn(); Tick();
        penguin.State=ChillPenguinState.IDLE; penguin.Health=32; penguin.Invincible=false;
        foreach(bool right in new[]{false,true})
        {
            player.Direction=right?Direction.RIGHT:Direction.LEFT;
            var sword=engine.Entities.Create<X3SaberWeapon>(new{PlayerOwner=player,InitialDirection=player.Direction,Origin=player.Origin}).Target;
            sword.Spawn();Tick();
            Require(sword.Direction==player.Direction,"Saber lost its requested facing during spawn.");
            penguin.Health=32;penguin.Invincible=false;
            sword.Hit(penguin);
            Require(penguin.Health==16,"Direct saber contact did not remove16 HP from Penguin.");
            sword.Kill();Tick();
            penguin.Health=32;penguin.Invincible=false;
            var wave=engine.Entities.Create<X3SaberWeapon>(new{PlayerOwner=player,Wave=true,InitialDirection=player.Direction,Origin=player.Origin}).Target;
            wave.Spawn();Tick();
            Require(wave.Direction==player.Direction,"Saber wave lost its facing during spawn.");
            wave.Hit(penguin);
            Require(penguin.Health==24,"Saber wave did not apply8 HP initial boss damage.");
            for(int tick=0;wave.Alive&&tick<90;tick++)Tick();
            Require(penguin.Health==12,"Attached saber did not finish its three4-HP boss pulses.");
            Require(!wave.Alive,"Attached saber did not retire.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new{saberContact=true,facings=2,directBossDamage=16,
            waveInitialDamage=8,attachedPulses=3,attachedDamage=4,totalWaveDamage=20,muted=true,noRom=engine.ROMPath==null}));
        return 0;
    }
}
