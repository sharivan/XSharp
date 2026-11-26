using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Menus;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private static readonly string[] X2MenuWeaponIds = ["crystal_hunter", "bubble_splash", "silk_shot", "spin_wheel",
        "sonic_slicer", "strike_chain", "magnet_mine", "speed_burner", "giga_crush", "item_tracer"];
    private readonly Dictionary<int, string> nativeMenuWeaponBindings = new();
    private readonly X2PauseMenuController nativePauseController = new();
    private SnesMenuPackage nativePausePackage;
    private X2PauseMenuRaster nativePauseRaster;
    private ITexture nativePauseTexture;
    private X2PauseMenuView lastNativePauseView;
    private readonly uint[] nativePausePixels = new uint[256 * 224];
    private readonly int[] nativePauseRow = new int[256];

    /// <summary>Bind an authored weapon to an original menu slot before loading a level.
    /// X2 uses slots 1..10; slot zero is always the buster.</summary>
    public void BindNativePauseMenuWeapon(int slot, string weaponId)
    {
        RequireAssetPrecache(nameof(BindNativePauseMenuWeapon));
        if (slot is < 1 or > 10) throw new ArgumentOutOfRangeException(nameof(slot));
        ArgumentException.ThrowIfNullOrWhiteSpace(weaponId);
        if (nativeMenuWeaponBindings.Any(binding => binding.Key != slot && binding.Value == weaponId))
            throw new ArgumentException("The weapon is already bound to another menu slot.", nameof(weaponId));
        nativeMenuWeaponBindings[slot] = weaponId;
    }
    private string NativeMenuWeapon(int slot) => nativeMenuWeaponBindings.GetValueOrDefault(slot, X2MenuWeaponIds[slot - 1]);
    private void PrecacheNativePauseMenu()
    {
        if (PauseMenu?.SourceGame is not { } source) return;
        if (source != OriginalGame.X2)
            throw new NotSupportedException($"Native {source} menu runtime integration is still in progress. Use the custom menu until its native implementation is available.");
        if (Enumerable.Range(1, 10).Select(NativeMenuWeapon).Distinct(StringComparer.Ordinal).Count() != 10 ||
            nativeMenuWeaponBindings.Values.Any(id => !specialWeapons.ContainsKey(id)))
            throw new InvalidOperationException("Native menu bindings must identify distinct registered weapons.");
        if (nativePausePackage == null)
        {
            using var encoded = OpenAssetForPrecache("Menus/X2/equipment.xmenu");
            nativePausePackage = SnesMenuPackage.Load(encoded);
            nativePauseRaster = new(nativePausePackage);
        }
        nativePauseTexture ??= CreateEmptyTexture(256, 224, Format.A8R8G8B8);
        nativePauseRaster.Render(nativePausePixels, new X2PauseMenuView());
        UploadNativePausePixels();
        PrecacheNativeSoundContext(OriginalGame.X2);
        lastNativePauseView = null;
    }
    private void DisposeNativePauseMenuTexture()
    {
        DisposeResource(nativePauseTexture); nativePauseTexture = null; lastNativePauseView = null;
    }
    private void OpenNativePauseMenu()
    {
        if (PauseMenu?.SourceGame != OriginalGame.X2) return;
        int slot = 0;
        if (SelectedSpecialWeapon is { } selected)
            for (int index = 1; index <= 10; index++) if (NativeMenuWeapon(index) == selected.Id) { slot = index; break; }
        nativePauseController.Open(slot); lastNativePauseView = null;
    }
    private X2PauseMenuView GetNativePauseView()
    {
        int capacity = System.Math.Clamp(HealthCapacity.Floor(), 16, 32) & ~1;
        int armor = (PlayerArmorParts.HasFlag(ArmorParts.Helmet) ? 8 : 0) |
            (PlayerArmorParts.HasFlag(ArmorParts.Body) ? 2 : 0) | (PlayerArmorParts.HasFlag(ArmorParts.Arms) ? 4 : 0) |
            (PlayerArmorParts.HasFlag(ArmorParts.Legs) ? 1 : 0);
        int[] weapons = Enumerable.Repeat(-1, 10).ToArray();
        var unlocked = UnlockedSpecialWeapons.ToDictionary(weapon => weapon.Id, StringComparer.Ordinal);
        for (int slot = 1; slot <= 10; slot++)
            if (unlocked.TryGetValue(NativeMenuWeapon(slot), out var weapon))
                weapons[slot - 1] = GetWeaponEnergy(weapon.Id) * 28 / weapon.EnergyCapacity;
        int[] reserves = Enumerable.Repeat(-1, 4).ToArray();
        if (Campaign is { } campaign)
        {
            string[] ids = campaign.OrderedSubTanks().Take(4).ToArray();
            for (int index = 0; index < ids.Length; index++) reserves[index] = campaign.GetSubTankEnergy(ids[index]);
        }
        return new()
        {
            Health = System.Math.Clamp(Player.Health.Floor(), 0, capacity), HealthCapacity = capacity,
            Lives = System.Math.Clamp(Player.Lives, 0, 9), ArmorMask = armor, Cursor = nativePauseController.Cursor,
            PreviewWeapon = nativePauseController.Cursor <= 10 ? nativePauseController.Cursor : nativePauseController.Snapshot.ReturnWeapon,
            WeaponEnergy = weapons.ToImmutableArray(), TankEnergy = reserves.ToImmutableArray()
        };
    }
    private bool UpdateNativePauseMenu(Keys pressed)
    {
        if (PauseMenu?.SourceGame != OriginalGame.X2) return false;
        ushort mapped = (ushort)((pressed.HasFlag(Keys.START) ? 0x1000 : 0) | (pressed.HasFlag(Keys.SHOT) ? 0x4000 : 0) |
            (pressed.HasFlag(Keys.LEFT) ? 0x0200 : 0) | (pressed.HasFlag(Keys.RIGHT) ? 0x0100 : 0) |
            (pressed.HasFlag(Keys.UP) ? 0x0800 : 0) | (pressed.HasFlag(Keys.DOWN) ? 0x0400 : 0));
        // Stage exit policy is supplied by the game manager, not inferred from the stage's weapon ID.
        var result = nativePauseController.Update(mapped, GetNativePauseView(), GameManager?.CanExitLevel(this) == true);
        if (result.SoundCommand >= 0) PlayNativeSound(OriginalGame.X2, (byte)result.SoundCommand, "Pause menu", "Common");
        switch (result.Action)
        {
            case X2PauseMenuAction.Close:
                if (result.Slot >= 0) TrySelectWeapon(result.Slot == 0 ? null : NativeMenuWeapon(result.Slot));
                ContinueGame(); break;
            case X2PauseMenuAction.UseTank:
                var id = Campaign?.OrderedSubTanks().ElementAtOrDefault(result.Slot);
                if (id != null) TryUseSubTank(id); break;
            case X2PauseMenuAction.ExitStage:
                ContinueGame(); GameManager.ExitLevel(this); break;
        }
        return true;
    }
    private bool RenderNativePauseMenu()
    {
        if (PauseMenu?.SourceGame != OriginalGame.X2) return false;
        if (nativePauseTexture == null || nativePauseRaster == null) throw new InvalidOperationException("Native pause graphics were not precached.");
        var view = GetNativePauseView();
        bool changed = lastNativePauseView == null || view.Health != lastNativePauseView.Health || view.HealthCapacity != lastNativePauseView.HealthCapacity ||
            view.Lives != lastNativePauseView.Lives || view.ArmorMask != lastNativePauseView.ArmorMask || view.Cursor != lastNativePauseView.Cursor ||
            view.PreviewWeapon != lastNativePauseView.PreviewWeapon ||
            !view.WeaponEnergy.AsSpan().SequenceEqual(lastNativePauseView.WeaponEnergy.AsSpan()) || !view.TankEnergy.AsSpan().SequenceEqual(lastNativePauseView.TankEnergy.AsSpan());
        if (changed)
        {
            nativePauseRaster.Render(nativePausePixels, view);
            UploadNativePausePixels();
            lastNativePauseView = view;
        }
        DrawTexture(nativePauseTexture, linear: false);
        return true;
    }
    private void UploadNativePausePixels()
    {
        var rect = nativePauseTexture.LockRectangle();
        try
        {
            for (int y = 0; y < 224; y++)
            {
                for (int x = 0; x < 256; x++) nativePauseRow[x] = unchecked((int)nativePausePixels[y * 256 + x]);
                Marshal.Copy(nativePauseRow, 0, IntPtr.Add(rect.DataPointer, y * rect.Pitch), 256);
            }
        }
        finally { nativePauseTexture.UnlockRectangle(); }
    }
    private sealed record NativePauseSnapshot(int Version, string Name, ImmutableArray<Players.PauseMenuExtensionPage> Extensions,
        X2PauseMenuController.State Cursor, Dictionary<int, string> Bindings);
    private string CaptureNativePauseMenuSnapshot() => PauseMenu?.SourceGame != OriginalGame.X2 ? null :
        JsonSerializer.Serialize(new NativePauseSnapshot(1, PauseMenu.Name, PauseMenu.ExtensionPages,
            nativePauseController.Snapshot, new(nativeMenuWeaponBindings)));
    private void RestoreNativePauseMenuSnapshot(string json)
    {
        var state = JsonSerializer.Deserialize<NativePauseSnapshot>(json) ?? throw new InvalidDataException("Missing native pause state.");
        if (state.Version != 1 || state.Bindings == null) throw new InvalidDataException("Unsupported native pause state.");
        var profile = Players.PauseMenuProfile.X2 with { Name = state.Name, ExtensionPages = state.Extensions };
        profile.Validate();
        var cursor = new X2PauseMenuController(); cursor.Restore(state.Cursor);
        if (state.Bindings.Any(binding => binding.Key is < 1 or > 10 || string.IsNullOrWhiteSpace(binding.Value)) ||
            state.Bindings.Values.Distinct(StringComparer.Ordinal).Count() != state.Bindings.Count)
            throw new InvalidDataException("Invalid native menu weapon bindings.");
        PauseMenu = profile;
        nativeMenuWeaponBindings.Clear();
        foreach (var binding in state.Bindings) nativeMenuWeaponBindings.Add(binding.Key, binding.Value);
        nativePauseController.Restore(cursor.Snapshot); lastNativePauseView = null;
    }
}
