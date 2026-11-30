using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X1;
using Keys = XSharp.Engine.Keys;

internal static class X1ArmMuzzleSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        void Require(bool condition, string message)
        {
            if (!condition)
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
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        Require(engine.Player.Landed, "X1 arm smoke needs a normally landed player.");
        int sounds = Cached("precachedSounds"), sheets = Cached("spriteSheets");
        for (int i = 0; i < 180; i++)
            Tick(Keys.SHOT);
        Tick(Keys.NONE);
        var muzzle = engine.Entities.OfType<X1ArmMuzzleWeapon>().Single(w => w.Alive);
        Require(muzzle.OriginalState.Entry == 1, "Muzzle initialization skipped the native first visible image.");
        Require(muzzle.Origin == engine.Player.Origin.RoundToFloor(), "Muzzle did not follow resolved integer player XY.");
        Require(engine.Entities.OfType<X1ArmBusterWeapon>().Any(w => w.Alive), "The wave root was not allocated beside weapon1D.");
        Tick(Keys.NONE);
        Tick(Keys.NONE);
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        (X1ArmMuzzleControl.State State, XSharp.Math.Fixed.Geometry.Box Hitbox)[] Continue()
        {
            var frames = new List<(X1ArmMuzzleControl.State, XSharp.Math.Fixed.Geometry.Box)>();
            for (int i = 0; i < 9; i++)
            {
                var active = engine.Entities.OfType<X1ArmMuzzleWeapon>().FirstOrDefault(w => w.Alive && !w.MarkedToRemove);
                if (active != null)
                    frames.Add((active.OriginalState, active.Hitbox));
                Tick(Keys.NONE);
            }
            return frames.ToArray();
        }
        var expected = Continue();
        Require(!engine.Entities.OfType<X1ArmMuzzleWeapon>().Any(w => w.Alive && !w.MarkedToRemove), "Terminal muzzle image did not retire.");
        state.Position = 0;
        using (var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        Mute();
        Require(expected.SequenceEqual(Continue()), "Muzzle state, lifetime or hitbox diverged after a full engine save state.");
        Require(expected.Length >= 6, "The save-state comparison did not cover the remaining muzzle phases.");
        bool WavesRemain() => engine.Entities.OfType<X1ArmBusterWeapon>().Any(w => w.Alive && !w.MarkedToRemove);
        for (int i = 0; i < 300 && (WavesRemain() || !engine.Player.Landed); i++)
            Tick(Keys.NONE);
        Require(!WavesRemain() && engine.Player.Landed, "Previous wave did not retire before the airborne test.");
        Tick(Keys.NONE);
        Tick(Keys.NONE);
        for (int i = 0; i < 180; i++)
            Tick(Keys.SHOT);
        for (int i = 0; i < 4; i++)
            Tick(Keys.JUMP | Keys.SHOT);
        Tick(Keys.JUMP);
        var airborne = engine.Entities.OfType<X1ArmBusterWeapon>().Single(w => w.Alive && w.Variant == 0);
        Require(airborne.PoseIndex is 2 or 4 or 6, "Airborne upgraded shot still used the standing gun pair.");
        Require(airborne.Origin == X1ArmBusterControl.GunOrigin(engine.Player.RequestedPhysicsOrigin, airborne.PoseIndex,
            airborne.Direction == XSharp.Engine.Direction.RIGHT), $"Airborne wave did not use the selected gun origin: wave={airborne.Origin}, player={engine.Player.Origin}, requested={engine.Player.RequestedPhysicsOrigin}, pose={airborne.PoseIndex}, state={airborne.OriginalState}.");
        Require(sounds == Cached("precachedSounds") && sheets == Cached("spriteSheets"), "X1 arm shot loaded an asset during gameplay.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            nativeX1Muzzle = true,
            integerFollow = true,
            rootAndMuzzle = true,
            fullStateContinuation = true,
            terminalRetirement = true,
            airborneGunOrigin = true,
            noLateAssets = true,
            noRom = engine.ROMPath == null,
            muted = true
        }));
        return 0;
    }
}
