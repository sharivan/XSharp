using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;

internal static class ArmorCapsuleAcquisitionSmoke
{
    internal static int Run(BaseEngine engine)
    {
        void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
        int Cached(string field) => ((System.Collections.ICollection) typeof(BaseEngine)
            .GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        for (int channel = 0; channel < 8; channel++)
            if (engine.GetSoundChannelByIndex(channel) is NAudioSoundChannel sound)
                sound.Muted = true;
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        engine.EquipArmor(ArmorLoadout.Empty);
        engine.TrySelectWeapon(null!); // The public API uses null to select the buster.
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            {
                Require(engine.TryAcquireArmorCapsule(game, slot), $"Failed {game}/{slot} acquisition.");
                Require(engine.PlayerArmorEquipment.Get(slot) == new ArmorPartEquipment(game), "Incorrect part family.");
                Require(!engine.TryAcquireArmorCapsule(game, slot), "Repeated part acquisition succeeded.");
                if (game == OriginalGame.X2 && slot == ArmorParts.Body)
                    Require(engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId) == 0x1C00, "Giga Crush was not filled.");
            }
        Require(engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms, true), "The native arm chip was not acquired.");
        Require(engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId) == 0x1C00, "Hyper Charge was not filled.");
        Require(!engine.TryAcquireX3ArmorCapsule(ArmorParts.Body, true), "A second native chip was accepted.");
        Require(engine.InspectX3ArmorCapsule(ArmorParts.Body, true) == ArmorCapsuleAdmission.AnotherChipInstalled,
            "The native refusal reason was lost.");
        Require(engine.SelectedSpecialWeapon == null, "Acquisition selected a weapon.");
        var expected = engine.PlayerArmorEquipment;
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        engine.EquipArmor(ArmorLoadout.Empty);
        engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 0);
        state.Position = 0;
        engine.Deserialize(new BinaryReader(state));
        Require(engine.PlayerArmorEquipment == expected, "The acquired equipment did not restore.");
        Require(engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId) == 0x1C00, "The acquired resource did not restore.");
        engine.EquipArmor(ArmorLoadout.Empty);
        engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 0);
        using var unequipped = new MemoryStream();
        using (var writer = new BinaryWriter(unequipped, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        engine.GameManager.Context.CollectedItems.Clear();
        unequipped.Position = 0;
        engine.Deserialize(new BinaryReader(unequipped));
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
                Require(engine.InspectArmorCapsule(game, slot) == ArmorCapsuleAdmission.AlreadyAcquired,
                    $"Unequipped ownership was lost for {game}/{slot}.");
        Require(engine.InspectX3ArmorCapsule(ArmorParts.Body, true) == ArmorCapsuleAdmission.AnotherChipInstalled,
            "Unequipping the arm chip allowed a second native chip.");
        Require(!engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms, true), "Unequipping allowed the collected chip again.");
        Require(engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId) == 0, "An unequipped duplicate refilled the resource.");
        Require(engine.PlayerArmorEquipment == ArmorLoadout.Empty, "An ownership query changed equipment.");
        Require(Cached("spriteSheets") == sheets && Cached("precachedSounds") == sounds, "Acquisition loaded late assets.");
        Require(engine.ROMPath == null, "Acquisition acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            armorCapsuleAcquisition = true,
            trilogyParts = true,
            x3ChipRefusal = true,
            nativeResourceFill = true,
            saveRestore = true,
            persistentOwnership = true,
            unequippedStateRestore = true,
            noLateAssets = true,
            noRom = true,
            muted = true
        }));
        return 0;
    }
}
