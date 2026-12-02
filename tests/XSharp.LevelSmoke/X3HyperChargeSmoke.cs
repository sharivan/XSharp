using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;
using Keys = XSharp.Engine.Keys;

internal static class X3HyperChargeSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.HyperChargeWeaponId;
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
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
        bool Active() => (bool) typeof(Player).GetProperty("HyperChargeActive", hidden)!.GetValue(engine.Player)!;
        string Runtime() => (string) typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", hidden)!.Invoke(engine, null)!;
        string[] Shots() => engine.Entities.OfType<BusterWeapon>().Where(w => w.Alive && !w.MarkedToRemove)
            .Select(w => $"{w.Index}:{w.GetType().Name}:{w.Origin}:{w.Velocity}").ToArray();
        int Cached(string name) => ((System.Collections.ICollection) typeof(BaseEngine).GetField(name, hidden)!.GetValue(engine)!).Count;
        Mute();
        int sounds = Cached("precachedSounds"), sheets = Cached("spriteSheets");
        foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Body })
            engine.EquipArmor(part, new(OriginalGame.X3));
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3, true));
        Require(engine.TrySelectWeapon(id) && engine.GetWeaponEnergy(id) == 0, "The arm chip did not unlock an empty Hyper resource.");
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        engine.Player.Invincible = false;
        engine.Player.KnockPlayerOnHurt = false;
        var health = engine.Player.Health;
        engine.Player.Hurt(engine.Player, 4);
        Require(engine.Player.Health == health - 2 && engine.GetWeaponEnergy(id) == 256, "Hyper did not absorb raw damage before body reduction.");
        engine.TrySetWeaponEnergy(id, 7104);
        engine.Player.Hurt(engine.Player, 1);
        Require(engine.GetWeaponEnergy(id) == 7168 && cues.Any(c => c.Game == OriginalGame.X3 && c.Command == 24), "The final absorption did not fill the bar/cue.");
        engine.Player.Invincible = true;
        Tick(Keys.NONE);
        Require(Active(), "Full resource did not activate Hyper.");
        Tick(Keys.SHOT);
        Require(engine.GetWeaponEnergy(id) == 7168, "Hyper charged energy before projectile emission.");
        for (int i = 0; i < 9; i++)
            Tick(Keys.NONE);
        Require(engine.Entities.OfType<X3ArmOrbWeapon>().Any() && engine.GetWeaponEnergy(id) == 6656, "Native first core or discounted emission cost is missing.");
        bool nativeMenuRestore = engine.PauseMenu?.SourceGame == OriginalGame.X3;
        if (nativeMenuRestore)
        {
            engine.PauseGame();
            for (int i = 0; i < 80; i++)
                Tick(Keys.NONE);
            engine.ContinueGame();
            for (int i = 0; i < 140 && engine.Paused; i++)
                Tick(Keys.NONE);
            Require(!engine.Paused && Active() && engine.GetWeaponEnergy(id) == 6656, "Native X3 menu failed to rearm a partially spent Hyper mode.");
        }
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        var mode = Runtime();
        var seed = engine.RNG.Value;
        void Continue()
        {
            Tick(Keys.SHOT);
            for (int i = 0; i < 42; i++)
                Tick(Keys.NONE);
        }
        Continue();
        var expected = Runtime();
        var nextSeed = engine.RNG.Value;
        var projectiles = Shots();
        Require(engine.GetWeaponEnergy(id) == 6144, "The buffered second shot did not pay its own emission cost.");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        Mute();
        Require(Runtime() == mode && engine.RNG.Value == seed, "Hyper mode/charge clocks failed to restore.");
        Continue();
        Require(Runtime() == expected && engine.RNG.Value == nextSeed && projectiles.SequenceEqual(Shots()), "Hyper continuation diverged after restore.");
        engine.TrySelectWeapon(null!);
        Require(!Active(), "Leaving Hyper did not clear its mode.");
        engine.TrySelectWeapon(id);
        Tick(Keys.NONE);
        Require(!Active(), "Partial resource restarted after switching.");
        engine.TrySetWeaponEnergy(id, 7168);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        Tick(Keys.SHOT);
        Require(!Active() && engine.GetWeaponEnergy(id) == 7168, "Removing the chip still admitted Hyper.");
        Require(sounds == Cached("precachedSounds") && sheets == Cached("spriteSheets"), "Hyper loaded late assets.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            hyperCharge = true,
            rawDamage = true,
            discountedDelayedCosts = true,
            bufferedSecond = true,
            savedModeAndProjectiles = true,
            rngContinuation = true,
            switchAndPartGates = true,
            nativeMenuRestore,
            noLateAssets = true,
            noRom = engine.ROMPath == null,
            muted = true
        }));
        return 0;
    }
}
