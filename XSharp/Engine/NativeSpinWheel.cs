using System;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string SpinWheelWeaponId = "spin_wheel";
    internal const string SpinWheelSheet = "X2 Spin Wheel";
    private void PrepareNativeSpinWheel()
    {
        if (specialWeapons.ContainsKey(SpinWheelWeaponId) || !AssetExistsForPrecache("Weapons/X2/SpinWheelX2.json")) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset("Profiles/X2/spin-wheel.json"), new SpecialWeaponController(
            player => FireSpinWheel(player, false), engine => engine.PrecacheEntityAssets<X2SpinWheelWeapon>())
        {
            ChargedFire = player => FireSpinWheel(player, true)
        });
    }
    internal void PrecacheSpinWheelArt()
    {
        CapsuleAtlasPresentation.Precache(this, "SpinWheelX2", SpinWheelSheet, 0x46, 27, game: "X2", category: "Weapons");
        PrecacheEntityAssets<SnesObjectPoolController>();
        PrecacheNativeWeaponPlayerPalette("Weapons/X2/SpinWheelX2.json", "X2 Spin Wheel Player");
    }
    internal void PrecacheNativeWeaponPlayerPalette(string asset, string name, string role = "Player")
    {
        if (GetPaletteByName(name) != null) return;
        using var source = OpenAssetForPrecache(asset);
        using var json = JsonDocument.Parse(source);
        var row = json.RootElement.GetProperty("Source").GetProperty("Palettes").EnumerateArray().Single(p => p.GetProperty("Role").GetString() == role);
        byte[] raw = Convert.FromHexString(row.GetProperty("Hex").GetString());
        if(!System.Enum.TryParse<OriginalGame>(json.RootElement.GetProperty("Game").GetString(),out var game))
            throw new System.IO.InvalidDataException("Invalid native weapon palette game.");
        PrecachePalette(name,BuildNativeWeaponPlayerPalette(raw,game));
    }
    internal static Color[] BuildNativeWeaponPlayerPalette(byte[] raw,OriginalGame game)
    {
        if (raw?.Length != 32) throw new System.IO.InvalidDataException("Invalid native weapon player palette.");
        var colors = (Color[])XSharp.Engine.Entities.Player.PALETTE.Clone();
        for (int i = 1; i < 16; i++)
        {
            int v = raw[i * 2] | raw[i * 2 + 1] << 8;
            // The authored carrier is X1/X2 indexed. Only X3's native player
            // whites exchange slots1/13 (TechniqueArtExporter uses the same rule).
            int target = game==OriginalGame.X3 ? i switch { 1 => 13, 13 => 1, _ => i } : i;
            colors[target] = new((v & 31) * 8, (v >> 5 & 31) * 8, (v >> 10 & 31) * 8, 255);
        }
        return colors;
    }
    internal bool CanAllocateSpinPart(Player player) => Entities.Count < Consts.MAX_ENTITIES &&
        (!UseOriginalObjectSlots || Entities.OfType<Weapon>().Count(w => w.Shooter == player && !w.MarkedToRemove && (w.Alive || w.Spawning)) < 9);
    private bool FireSpinWheel(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null || !CanAllocateSpinPart(player) ||
            Entities.OfType<X2SpinWheelWeapon>().Any(w => w.Shooter == player && w.FragmentNumber == 0 && !w.MarkedToRemove && (w.Alive || w.Spawning))) return false;
        var slots = X2WeaponPool();
        if (slots is { Pool.HasFree: false } || Entities.Count >= Consts.MAX_ENTITIES) return false;
        var wheel = Entities.Create<X2SpinWheelWeapon>(new
        {
            PlayerOwner = player,
            Charged = charged,
            Origin = player.SpecialWeaponGunOrigin,
            InitialDirection = player.WallSliding ? player.Direction.Oposite() : player.Direction
        });
        wheel.Target.SpawnInSlot(slots);
        return true;
    }
    internal void EmitSpinFragments(X2SpinWheelWeapon parent)
    {
        if (Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = X2WeaponPool();
        foreach (byte number in XSharp.Gameplay.X2.X2ChargedSpinWheelControl.BurstOrder)
        {
            if (slots is { Pool.HasFree: false } || !CanAllocateSpinPart(parent.PlayerOwner)) break;
            var part = Entities.Create<X2SpinWheelWeapon>(new { PlayerOwner = parent.PlayerOwner, Charged = true, FragmentNumber = (int)number, Origin = parent.Origin });
            part.Target.SpawnInSlot(slots);
        }
    }
}
