using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string BubbleSplashWeaponId = "bubble_splash";
    internal const string BubbleSheet = "X2 Bubble Splash";
    internal const string BubbleResource = "Weapons/X2/BubbleSplash.bin";
    internal X2BubbleProgram BubbleProgram { get; private set; }

    private void PrepareNativeBubbleSplash()
    {
        const string profile = "Profiles/X2/bubble-splash.json";
        if (specialWeapons.ContainsKey(BubbleSplashWeaponId) || !AssetExistsForPrecache(profile) ||
            !AssetExistsForPrecache(BubbleResource)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            player => FireBubble(player, false), engine => engine.PrecacheEntityAssets<X2BubbleSplashWeapon>())
            { ChargedFire = player => FireBubble(player, true) });
    }

    internal void PrecacheBubbleArt()
    {
        using var stream = OpenAssetForPrecache(BubbleResource);
        var poses = ReadWeaponPoses(stream, 32);
        byte[] player = new byte[32];
        stream.ReadExactly(player);
        PrecachePalette("X2 Bubble Splash Player", BuildNativeWeaponPlayerPalette(player, OriginalGame.X2));
        BubbleProgram = new X2BubbleProgram(stream);
        UploadObjectGroup(CreateSpriteSheet(BubbleSheet, true, true), poses);
        PrecacheEntityAssets<SnesObjectPoolController>();
        PrecacheEntityAssets<X2WaterVaporEffect>();
    }

    internal bool BubbleShieldActive(Player player) =>
        ActivePlayerWeapons(player).OfType<X2BubbleSplashWeapon>().Any(b => b.Emitter);

    // $1F64 shares bits 1..7 across ordinary and orbiting bubbles.
    // Bursting bubbles retain their slot until their final disposal pass.
    private int BubbleSlot(Player player, bool charged)
    {
        int occupied = 0;
        foreach (var bubble in ActivePlayerWeapons(player).OfType<X2BubbleSplashWeapon>())
        {
            if (bubble.Emitter)
            {
                if (!charged) return 0;
                continue;
            }
            occupied |= 1 << bubble.Slot;
        }
        for (int i = 1; i <= 7; i++)
            if ((occupied & (1 << i)) == 0) return i;
        return 0;
    }

    private bool FireBubble(Player player, bool charged)
    {
        if (player == null || player.Dying || player.TeleportSequenceActive || player.NoClip || player.IsCaptured || player.MountedVehicle != null)
            return false;
        if (charged)
        {
            // $08:B6EA checks the seven-shot limit before allocating the emitter.
            int count = 0;
            foreach (var shot in ActivePlayerWeapons(player).OfType<X2BubbleSplashWeapon>())
                if (shot.Emitter || !shot.Charged && ++count >= 7) return false;
        }
        int slot = charged ? 0 : BubbleSlot(player, false);
        if ((!charged && slot == 0) || !SpawnBubble(player, charged, slot)) return false;
        PlayNativeSound(OriginalGame.X2, 0x3F, "Bubble Splash", typeof(X2BubbleSplashWeapon).FullName);
        return true;
    }

    internal bool ReplenishBubble(Player player)
    {
        int slot = BubbleSlot(player, true);
        if (slot == 0 || !SpawnBubble(player, true, slot)) return false;
        // $01:9FC5 charges each successful allocation at the full rate.
        // Zero is still valid. The next subtraction borrows and retires the emitter.
        int next = GetWeaponEnergy(BubbleSplashWeaponId) - 32;
        TrySetWeaponEnergy(BubbleSplashWeaponId, System.Math.Max(0, next));
        return next < 0;
    }

    private bool SpawnBubble(Player player, bool charged, int slot)
    {
        var pool = X2WeaponPool();
        if (pool is { Pool.HasFree: false } || !CanAllocateSpinPart(player)) return false;
        X2BubbleSplashWeapon shot = Entities.Create<X2BubbleSplashWeapon>(new
        {
            PlayerOwner = player, InitialDirection = player.X2ShotDirection, Charged = charged,
            Slot = slot, Origin = charged ? player.Origin.RoundToFloor() + (slot == 0 ? (0, 0) : (8, 16)) : player.SpecialWeaponGunOrigin,
            InventoryFamily = BubbleSplashWeaponId
        });
        if (shot == null) return false;
        if (charged && slot != 0) shot.Delay = RNG.NextValue() & 63;
        shot.SpawnInSlot(pool);
        return true;
    }
}
