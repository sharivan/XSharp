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
        // This fixture starts in the opening room. A forced contact against
        // Penguin in his distant room must not deliver cross-map pulses.
        var distant = engine.Entities.Create<X3SaberWeapon>(new
        {
            PlayerOwner = player, Wave = true, InitialDirection = Direction.RIGHT, Origin = player.Origin
        }).Target;
        distant.Spawn();
        Tick();
        Require(!X3WeaponArea.Contains(penguin.Origin, engine.Camera),
            $"Expected distant Penguin, got {penguin.Origin} with camera at {engine.Camera.LeftTop}.");
        distant.Hit(penguin);
        Require(penguin.Health == 24, "Distant receiver did not accept the initial scripted contact.");
        for (int i = 0; i < 14; i++)
        {
            Tick();
            Require(distant.Alive && !distant.Visible, $"Beam wait changed at update {i + 1}.");
        }
        Tick();
        Require((distant.MarkedToRemove || !distant.Alive) && penguin.Health == 24,
            "The beam kept following an unsubmitted boss.");
        Tick();

        foreach(bool right in new[]{false,true})
        {
            // Exercise both directions with a live receiver inside the viewport.
            penguin.Origin = player.Origin + (80, 0);
            penguin.Velocity = Vector.NULL_VECTOR;
            penguin.State = ChillPenguinState.IDLE;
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
            for (int tick = 1; wave.Alive && tick <= 90; tick++)
            {
                Tick();
                Require(wave.Visible == (tick is >= 15 and <= 73), $"Wrong attached visibility at {tick}.");
                if (tick is >= 15 and <= 73)
                {
                    var facing = tick is >= 28 and < 43 or >= 58 ? player.Direction.Oposite() : player.Direction;
                    Require(wave.Direction == facing && wave.UpsideDown == (tick >= 43),
                        $"Wrong attached orientation at {tick}.");
                }
                int expected = tick < 28 ? 24 : tick < 43 ? 20 : tick < 58 ? 16 : 12;
                Require(penguin.Health == expected,
                    $"Saber update {tick} expected {expected} HP, got {penguin.Health} at {penguin.Origin}, camera {engine.Camera.LeftTop}.");
            }
            Require(penguin.Health==12,"Attached saber did not finish its three4-HP boss pulses.");
            Require(!wave.Alive,"Attached saber did not retire.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new{saberContact=true,distantRetired=true,facings=2,directBossDamage=16,
            waveInitialDamage=8,attachedPulses=3,attachedDamage=4,totalWaveDamage=20,muted=true,noRom=engine.ROMPath==null}));
        return 0;
    }
}
