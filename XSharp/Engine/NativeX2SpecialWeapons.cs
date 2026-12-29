using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string SilkShotWeaponId = "silk_shot";
    internal const string SilkShotSheet = "X2 Silk Shot";
    internal NativeSpecialWeaponArt SilkShotArt { get; private set; }
    public const string SonicSlicerWeaponId = "sonic_slicer";
    internal const string SonicSlicerSheet = "X2 Sonic Slicer";
    internal NativeSpecialWeaponArt SonicSlicerArt { get; private set; }
    public const string MagnetMineWeaponId = "magnet_mine";
    internal const string MagnetMineSheet = "X2 Magnet Mine";
    internal NativeSpecialWeaponArt MagnetMineArt { get; private set; }

    private void PrepareX2SpecialWeapons()
    {
        RegisterX2Weapon<X2SilkShotWeapon>(SilkShotWeaponId, "SilkShot", 0xFF, 0xFF);
        RegisterX2Weapon<X2SonicSlicerWeapon>(SonicSlicerWeaponId, "SonicSlicer", 0x3B, 0x3C);
        RegisterX2Weapon<X2MagnetMineWeapon>(MagnetMineWeaponId, "MagnetMine", 0x51, 0x54);
    }

    private void RegisterX2Weapon<T>(string id, string asset, byte ordinaryCue, byte chargedCue)
        where T : X2ScriptedWeapon, new()
    {
        string profile = $"Profiles/X2/{id.Replace('_', '-')}.json";
        if (specialWeapons.ContainsKey(id) || !AssetExistsForPrecache(profile) ||
            !AssetExistsForPrecache($"Weapons/X2/{asset}.bin")) return;

        bool Fire(Player player, bool charged)
        {
            if (player == null || player.Dying || player.NoClip || player.CaptureBlocksWeaponInput ||
                player.MountedVehicle != null ||
                ActivePlayerWeapons(player).OfType<T>().Any(shot => shot.OwnsFireRequest)) return false;
            return SpawnX2Projectile<T>(player, id, player.SpecialWeaponGunOrigin, player.X2ShotDirection,
                charged, cue: charged ? chargedCue : ordinaryCue);
        }

        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            player => Fire(player, false), engine => engine.PrecacheEntityAssets<T>())
            { ChargedFire = player => Fire(player, true) });
    }

    internal bool SpawnX2Projectile<T>(Player owner, string family, Vector origin, Direction direction,
        bool charged, byte member = 0, byte cue = 0xFF) where T : X2ScriptedWeapon, new()
    {
        var pool = X2WeaponPool();
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return false;
        if (typeof(T) == typeof(X2SonicSlicerWeapon) && !charged &&
            ActivePlayerWeapons(owner).OfType<X2SonicSlicerWeapon>().Count(s => !s.Charged) >= 4)
            return false;
        var shot = Entities.Create<T>(new
        {
            PlayerOwner = owner, Origin = origin, InitialDirection = direction, Charged = charged,
            Member = member, InventoryFamily = family
        }).Target;
        if (cue != 0xFF) PlayNativeSound(OriginalGame.X2, cue, family, "Player");
        shot.SpawnInSlot(pool);
        return true;
    }

    internal void PrecacheSilkShot()
    {
        using var source = OpenAssetForPrecache("Weapons/X2/SilkShot.bin");
        SilkShotArt = new(source, OriginalGame.X2, 6);
        UploadWeaponArt(SilkShotSheet, SilkShotArt, OriginalGame.X2);
        PrecacheEntityAssets<Weapon>();
        // $12/01 and $07/01 are the shared recovery graphics. Reuse
        // the same textures as the drop created at the end of the pass.
        var sheet = GetSpriteSheetByName(SilkShotSheet).GetFrameSequence("Original");
        var items = GetSpriteSheetByName("X Weapons");
        sheet.Add(items.GetFrameSequence("BigHealthRecoverDropping")[0]);
        var ammo = items.GetFrameSequence("BigAmmoRecover");
        foreach (int index in new[] { 0, 2, 4, 6 }) sheet.Add(ammo[index]);
        PrecacheEntityAssets<X2SilkTrail>();
    }

    internal bool HasSilkShotGroup(Player player) =>
        ActivePlayerWeapons(player).OfType<X2SilkShotWeapon>().Any(s => s.Charged);

    // $08:C475 reserves as many slots as possible before sampling
    // held fire. Each member owns its later debit.
    internal bool TryFormSilkShot(Player player)
    {
        if (SelectedSpecialWeapon?.Id != SilkShotWeaponId || GetWeaponEnergy(SilkShotWeaponId) < 256 ||
            !CanEmitPlayerWeaponFamily(player, SilkShotWeaponId) || HasSilkShotGroup(player))
            return false;
        return SpawnSilkGroup(player, release: false);
    }

    internal bool SpawnSilkGroup(Player player, bool release)
    {
        bool emitted = false;
        for (byte member = 8; member != 0; member--)
        {
            if (!SpawnSilkMember(player, player.Origin, player.X2ShotDirection, member, true, release, 0))
                break;
            emitted = true;
        }
        return emitted;
    }

    internal bool SpawnSilkMember(Player owner, Vector at, Direction facing, byte member, bool charged,
        bool release, byte material)
    {
        var pool = X2WeaponPool();
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return false;
        var shot = Entities.Create<X2SilkShotWeapon>(new
        {
            PlayerOwner = owner, Origin = at.RoundToFloor(), InitialDirection = facing, Charged = charged,
            Member = member, InventoryFamily = SilkShotWeaponId, ImmediateRelease = release,
            InheritedMaterial = material
        }).Target;
        shot.SpawnInSlot(pool);
        return true;
    }

    internal void AdjustSilkShotEnergy(int basic)
    {
        int amount = GetNativeWeaponEnergyCost(OriginalGame.X2, System.Math.Abs(basic));
        int value = GetWeaponEnergy(SilkShotWeaponId) + (basic < 0 ? -amount : amount);
        TrySetWeaponEnergy(SilkShotWeaponId, System.Math.Clamp(value, 0, 0x1C00));
    }

    internal void PrecacheSonicSlicer()
    {
        using var source = OpenAssetForPrecache("Weapons/X2/SonicSlicer.bin");
        SonicSlicerArt = new(source, OriginalGame.X2, 10);
        UploadWeaponArt(SonicSlicerSheet, SonicSlicerArt, OriginalGame.X2);
        PrecacheEntityAssets<X2SlicerEffect>();
    }

    internal void PrecacheMagnetMine()
    {
        using var source = OpenAssetForPrecache("Weapons/X2/MagnetMine.bin");
        MagnetMineArt = new(source, OriginalGame.X2, 14);
        using var effects = OpenAssetForPrecache("Objects/X2/X2DefeatEffects.bin");
        var (burst, _, _) = ReadDefeatEffects(effects);
        PrecachePalette(MagnetMineSheet + " Player",
            BuildNativeWeaponPlayerPalette(MagnetMineArt.PlayerPalette, OriginalGame.X2));
        UploadObjectGroup(CreateSpriteSheet(MagnetMineSheet, true, true),
            new NativeObjectArt.Group("Original", [.. MagnetMineArt.Poses.Frames, .. burst.Frames]));
        PrecacheEntityAssets<SnesObjectPoolController>();
    }

    internal void CreditMagnetMineAbsorption()
    {
        // $08:E601 grants one point, independent of the incoming
        // projectile type. The damage conversion table is not used.
        if (CanUseNativeGigaCrush)
            TrySetWeaponEnergy(GigaCrushWeaponId, System.Math.Min(0x1C00, GetWeaponEnergy(GigaCrushWeaponId) + 256));
    }
}
