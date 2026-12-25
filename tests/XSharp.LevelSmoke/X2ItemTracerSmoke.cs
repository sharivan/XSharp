using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;
using Keys = XSharp.Engine.Keys;

internal static class X2ItemTracerSmoke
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
                if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel audio)
                    audio.Muted = true;
        }
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        int Cached(string field) => ((System.Collections.ICollection) typeof(BaseEngine).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        X2ItemTracerWeapon? Active() => engine.Entities.OfType<X2ItemTracerWeapon>().FirstOrDefault(w => w.Alive && !w.MarkedToRemove);
        Mute();
        engine.Player.Invincible = true;
        Require(engine.CurrentGame == OriginalGame.X2, "Load the imported Sponge stage2 for the Item Tracer smoke.");
        Require(engine.Entities.OfType<ItemTracerTarget>().Any(t => t.Alive && t.Origin == new XSharp.Math.Fixed.Geometry.Vector(32, 808)), "The imported Sponge target3B was lost.");
        Require(!engine.TrySelectWeapon(BaseEngine.ItemTracerWeaponId), "Item Tracer was unlocked without its helmet.");
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X2));
        Require(engine.TrySelectWeapon(BaseEngine.ItemTracerWeaponId), "X2 helmet did not unlock Item Tracer.");
        int energy = engine.GetWeaponEnergy(BaseEngine.ItemTracerWeaponId), sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        Tick(Keys.SHOT);
        Require(Active() != null, "Ordinary Shot input did not create the scanner.");
        for (int i = 0; i < 10; i++)
            Tick();
        Tick(Keys.SHOT);
        Tick();
        Require(engine.Entities.OfType<X2ItemTracerWeapon>().Count(w => w.Alive && !w.MarkedToRemove) == 1, "A second press bypassed the one-scanner limit.");
        for (int i = 0; i < 180 && Active()?.OriginalState.Phase != 2; i++)
            Tick();
        Require(Active()?.OriginalState.Phase == 2, "Scanner did not acquire the imported marker.");
        Require(Active()!.OriginalState.Target == new XSharp.Math.Fixed.Geometry.Vector(32, 808), "Scanner chose the wrong native target.");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        var expected = new List<XSharp.Gameplay.X2.X2ItemTracerControl.State>();
        for (int i = 0; i < 15; i++)
        {
            Tick();
            expected.Add(Active()!.OriginalState);
        }
        Require(!engine.AllowSimultaneousWeaponFamilies, "The single-weapon policy is required for this scenario.");
        Require(engine.TrySelectWeapon(null!) && Active() == null,
            "An explicit switch to the Buster must retire the previous cursor.");
        state.Position = 0;
        using (var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        Mute();
        foreach (var frame in expected)
        {
            Tick();
            Require(Active()!.OriginalState == frame, "Scanner state diverged after a full engine save state.");
        }
        var tracking = Active()!.OriginalState;
        engine.EquipArmor(ArmorParts.Helmet, null);
        Require(engine.SelectedSpecialWeapon == null && !engine.TrySelectWeapon(BaseEngine.ItemTracerWeaponId),
            "Losing the helmet must deselect and lock the tool immediately.");
        Require(Active()?.OriginalState == tracking, "Removing the helmet discarded the active scan.");
        int cues = 0;
        engine.NativeSoundRequested += request => { if (request.Game == OriginalGame.X2 && request.Command == 0x59) cues++; };
        bool locked = false, blinked = false;
        for (int i = 0; i < 400 && Active() != null; i++)
        {
            Tick();
            if (Active() is { } cursor)
            {
                locked |= cursor.OriginalState.Phase == 4;
                blinked |= cursor.OriginalState.Phase == 6 && !cursor.Visible;
            }
        }
        Require(locked, "The active scan failed to lock onto the acquired marker.");
        Require(cues == 7, $"Expected seven target beeps, got {cues}.");
        Require(blinked, "The locked scanner never entered its hidden blink interval.");
        Require(Active() == null, "The scanner did not retire after the blink interval.");
        Require(engine.GetWeaponEnergy(BaseEngine.ItemTracerWeaponId) == energy, "Item Tracer consumed energy.");
        Tick(Keys.SHOT);
        Require(Active() == null, "Removing the X2 helmet did not gate a new cast.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds"), "Item Tracer loaded an asset during gameplay.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            nativeX2ItemTracer = true,
            importedTarget = true,
            oneCursor = true,
            freeUse = true,
            targetLock = true,
            sevenBeeps = true,
            blink = true,
            retirement = true,
            fullStateContinuation = true,
            equipmentGate = true,
            explicitSwitchRetiresCursor = true,
            helmetRemovalPreservesScan = true,
            noLateAssets = true,
            noRom = engine.ROMPath == null,
            muted = true
        }));
        return 0;
    }
}
