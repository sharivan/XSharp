using System;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string HomingTorpedoWeaponId = "homing_torpedo";
    internal const string HomingTorpedoSheet = "X1 Homing Torpedo";
    internal const string TorpedoExhaustSheet = "X1 Torpedo Exhaust";
    internal X1HomingTorpedoProgram HomingTorpedoProgram { get; private set; }
    public const string ElectricSparkWeaponId = "electric_spark";
    internal const string ElectricSparkSheet = "X1 Electric Spark";
    internal X1ElectricSparkProgram ElectricSparkProgram { get; private set; }
    public const string StormTornadoWeaponId = "storm_tornado";
    internal const string StormTornadoSheet = "X1 Storm Tornado";
    internal NativeSpecialWeaponArt StormTornadoArt { get; private set; }
    public const string FireWaveWeaponId = "fire_wave";
    internal const string FireWaveSheet = "X1 Fire Wave";
    internal NativeSpecialWeaponArt FireWaveArt { get; private set; }

    private void PrepareX1SpecialWeapons()
    {
        RegisterX1Weapon<X1HomingTorpedoWeapon>(HomingTorpedoWeaponId, "HomingTorpedo", 2, 0x60, 2);
        RegisterX1Weapon<X1ElectricSparkWeapon>(ElectricSparkWeaponId, "ElectricSpark", 3, 0x68, 0x68);
        RegisterX1Weapon<X1StormTornadoWeapon>(StormTornadoWeaponId, "StormTornado", 1, 0x63, 2,
            (player, right, charged) => X1StormTornadoControl.Launch(player.Origin, right, charged));
        RegisterX1Weapon<X1FireWaveWeapon>(FireWaveWeaponId, "FireWave", 6, 0xFF, 0x61);
    }

    private void RegisterX1Weapon<T>(string id, string asset, int limit, byte ordinaryCue, byte chargedCue,
        Func<Player, bool, bool, Vector> launch = null)
        where T : X1SpecialWeapon, new()
    {
        string profile = $"Profiles/X1/{id.Replace('_', '-')}.json";
        if (specialWeapons.ContainsKey(id) || !AssetExistsForPrecache(profile) ||
            !AssetExistsForPrecache($"Weapons/X1/{asset}.bin")) return;
        bool Fire(Player player, bool charged)
        {
            if (player == null || player.Dying || player.NoClip || player.CaptureBlocksWeaponInput ||
                player.MountedVehicle != null) return false;
            var active = ActivePlayerWeapons(player).OfType<T>().ToArray();
            // $81:93AB compares total ownership. $81:94AD separately
            // prevents a second charged group while +$7D is nonzero.
            // The five torpedoes each consume an ordinary slot without
            // incrementing +$7D. Fire Wave also blocks ordinary requests.
            bool usesChargedGate = id != HomingTorpedoWeaponId && (charged || id == FireWaveWeaponId);
            if (active.Length >= limit || usesChargedGate && active.Any(w => w.Charged)) return false;
            var direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
            bool right = direction == Direction.RIGHT;
            var origin = launch?.Invoke(player, right, charged) ??
                X1ShotgunIceControl.Muzzle(player.Origin, player.X1ArmGunPose / 2, right);
            return SpawnX1Projectile<T>(player, id, origin, direction, charged, cue: charged ? chargedCue : ordinaryCue);
        }
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            player => Fire(player, false), engine => engine.PrecacheEntityAssets<T>())
            { ChargedFire = player => Fire(player, true) });
    }

    internal bool SpawnX1Projectile<T>(Player owner, string family, Vector origin, Direction direction,
        bool charged, byte subtype = 0, Vector velocity = default, byte cue = 0xFF) where T : X1SpecialWeapon, new()
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1228, 64, 8) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return false;
        T shot = Entities.Create<T>(new
        {
            PlayerOwner = owner, Origin = origin, InitialDirection = direction, Charged = charged,
            Subtype = subtype, InitialVelocity = velocity, InventoryFamily = family
        }).Target;
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot)) { shot.Kill(); return false; }
            shot.NativeSlot = slot;
        }
        if (cue != 0xFF) PlayNativeSound(OriginalGame.X1, cue, family, "Player");
        shot.Spawn();
        return true;
    }

    internal void PrecacheHomingTorpedo()
    {
        using var source = OpenAssetForPrecache("Weapons/X1/HomingTorpedo.bin");
        HomingTorpedoProgram = new(source);
        UploadWeaponArt(HomingTorpedoSheet, HomingTorpedoProgram.Art, OriginalGame.X1);
        UploadObjectGroup(CreateSpriteSheet(TorpedoExhaustSheet, true, true), HomingTorpedoProgram.Exhaust);
        PrecacheEntityAssets<Entities.Effects.X1TorpedoExhaust>();
    }

    internal void PrecacheElectricSpark()
    {
        using var source = OpenAssetForPrecache("Weapons/X1/ElectricSpark.bin");
        ElectricSparkProgram = new(source);
        UploadWeaponArt(ElectricSparkSheet, ElectricSparkProgram.Art, OriginalGame.X1);
    }

    internal void PrecacheStormTornado()
    {
        using var source = OpenAssetForPrecache("Weapons/X1/StormTornado.bin");
        StormTornadoArt = new(source, OriginalGame.X1, 10);
        UploadWeaponArt(StormTornadoSheet, StormTornadoArt, OriginalGame.X1);
    }

    internal bool FireWaveGroupActive(Player owner) =>
        ActivePlayerWeapons(owner).Any(shot => shot is X1FireWaveWeapon { Charged: true });

    internal void PrecacheFireWave()
    {
        using var source = OpenAssetForPrecache("Weapons/X1/FireWave.bin");
        FireWaveArt = new(source, OriginalGame.X1, 8);
        UploadWeaponArt(FireWaveSheet, FireWaveArt, OriginalGame.X1);
        PrecacheEntityAssets<Entities.Effects.X1DashDust>();
    }

    private void UploadWeaponArt(string sheet, NativeSpecialWeaponArt art, OriginalGame game)
    {
        PrecachePalette(sheet + " Player", BuildNativeWeaponPlayerPalette(art.PlayerPalette, game));
        UploadObjectGroup(CreateSpriteSheet(sheet, true, true), art.Poses);
        PrecacheEntityAssets<SnesObjectPoolController>();
    }
}
