using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;
using Keys = XSharp.Engine.Keys;

internal static class CommandDashSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        void Require(bool value, string message)
        {
            if (!value)
                throw new InvalidOperationException(message);
        }
        void Mute()
        {
            for (int i = 0; i < 8; i++)
                if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel sound)
                    sound.Muted = true;
        }
        void Tick(Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        int Cached(string name) => ((System.Collections.ICollection) typeof(BaseEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        Mute();
        engine.Player.Invincible = true;
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        Require(engine.Player.Landed, "Command dash smoke requires a normally landed player.");
        int sounds = Cached("precachedSounds"), sheets = Cached("spriteSheets");
        Tick(Keys.RIGHT);
        Tick(Keys.NONE);
        using var save = new MemoryStream();
        using (var writer = new BinaryWriter(save, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        void Continue()
        {
            Tick(Keys.RIGHT);
            Require(engine.Player.Dashing, "Second Right did not start a command dash.");
            for (int i = 0; i < 3; i++)
                Tick(Keys.RIGHT);
        }
        Continue();
        var expected = (engine.Player.Origin, engine.Player.Velocity, engine.Player.State, engine.RNG.Value);
        save.Position = 0;
        using (var reader = new BinaryReader(save, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        Mute();
        Continue();
        Require(expected == (engine.Player.Origin, engine.Player.Velocity, engine.Player.State, engine.RNG.Value), "Command dash continuation diverged after state restore.");
        Tick(Keys.NONE);
        Require(!engine.Player.Dashing, "Releasing the command direction did not stop the ground dash.");
        for (int i = 0; i < 10; i++)
            Tick(Keys.NONE);
        for (int i = 0; i < 7; i++)
            Tick(Keys.JUMP);
        Tick(Keys.JUMP | Keys.UP);
        Tick(Keys.JUMP);
        Tick(Keys.JUMP | Keys.UP);
        Require(engine.Player.AirDashing, "Double Up did not start an airborne X3 dash.");
        var origin = engine.Player.Origin;
        Tick(Keys.JUMP | Keys.UP);
        Require(engine.Player.Origin.Y < origin.Y && engine.Player.Origin.X == origin.X, "Up command did not produce vertical-only motion.");
        Tick(Keys.JUMP);
        Require(engine.Player.RecoveringAirDash, "Releasing Up did not stop command-origin vertical dash.");
        Require(sounds == Cached("precachedSounds") && sheets == Cached("spriteSheets"), "Command dash loaded late assets.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            commandDash = true,
            ground = true,
            x3DoubleUp = true,
            release = true,
            saveBetweenTaps = true,
            positionVelocityAndRngContinuation = true,
            noLateAssets = true,
            noRom = engine.ROMPath == null,
            muted = true
        }));
        return 0;
    }
}
