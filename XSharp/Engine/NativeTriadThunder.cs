using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using static System.Math;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string TriadThunderWeaponId = "triad_thunder";
    internal const string TriadThunderSheet = "X3 Triad Thunder";

    private void PrepareNativeTriadThunder()
    {
        const string profile = "Profiles/X3/triad-thunder.json";
        if (specialWeapons.ContainsKey(TriadThunderWeaponId) || !AssetExistsForPrecache(profile)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireTriad(p, false), e => e.PrecacheEntityAssets<X3TriadThunderWeapon>())
            { ChargedFire = p => FireTriad(p, true) });
    }

    private bool FireTriad(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null)
            return false;
        // $04:A4F3 checks +3C for the charged selection only.
        if (charged && player.InUpdraft) return false;
        foreach (var part in ActivePlayerWeapons(player).OfType<X3TriadThunderWeapon>())
            if (!charged || part.Charged) return false;
        var pool = X3WeaponPool();
        if (Entities.Count + 3 > Consts.MAX_ENTITIES || (UseOriginalObjectSlots &&
            (ActivePlayerWeapons(player).Count() > 6 || pool?.Pool.FreeCount < 3))) return false;
        var leader = SpawnTriadPart(player, charged ? (byte)0x12 : (byte)9, 0, null);
        if (leader == null) return false;
        for (int i = 1; i <= 2; i++)
        {
            var child = SpawnTriadPart(player, charged ? (byte)0x0F : (byte)9, i, leader);
            if (!charged) leader.AttachSatellite(child);
        }
        if (charged) player.BeginTriadCast(leader);
        return true;
    }

    internal X3TriadThunderWeapon SpawnTriadPart(Player player, byte actor, int index,
        X3TriadThunderWeapon leader, bool flipped = false)
    {
        var pool = X3WeaponPool();
        if (!CanAllocateSpinPart(player) || pool is { Pool.HasFree: false }) return null;
        X3TriadThunderWeapon part = Entities.Create<X3TriadThunderWeapon>(new
        {
            PlayerOwner = player, Actor = actor, PartIndex = index, FlippedShot = flipped,
            Origin = player.Origin, InventoryFamily = TriadThunderWeaponId
        });
        if (leader != null) part.Leader = leader;
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(part, out var slot))
                throw new System.InvalidOperationException("Triad Thunder slot changed during allocation.");
            part.NativeSlot = slot;
        }
        part.Spawn();
        return part;
    }

    internal bool DebitTriadRepeat()
    {
        int energy = GetWeaponEnergy(TriadThunderWeaponId);
        if (energy <= 0) return false;
        GameManager.Context.WeaponEnergy[TriadThunderWeaponId] = Max(0, energy - GetNativeWeaponEnergyCost(OriginalGame.X3, 256));
        return true;
    }

    internal void ScatterTriadArc(X3TriadArc arc, int layer)
    {
        var table = X3TriadThunderData.Scatter;
        for (int i = X3TriadArc.ScatterStart(arc.Image); table[i] != 255; i += 3)
        {
            var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
            if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) break;
            X3TriadParticle particle = Entities.Create<X3TriadParticle>();
            if (pool != null)
            {
                if (!pool.TryAllocate(particle.Index, out var slot))
                    throw new System.InvalidOperationException("Triad particle allocation changed.");
                particle.NativeSlot = slot;
            }
            var fragment = X3TriadArc.Fragment(i, arc.Mirror, arc.Flip);
            particle.Selector = 9;
            particle.Origin = arc.Origin.RoundToFloor() + fragment.Offset;
            particle.LaunchVelocity = fragment.Velocity;
            particle.Layer = layer;
            particle.Spawn();
        }
    }

    internal void PrecacheTriadThunderArt()
    {
        PrecacheEntityAssets<X3TriadParticle>();
        if (GetSpriteSheetByName(TriadThunderSheet) != null) return;
        if (AssetExistsForPrecache("Weapons/X3/TriadThunderX3.json"))
            CapsuleAtlasPresentation.Precache(this, "TriadThunderX3", TriadThunderSheet, 11, 48, category: "Weapons");
        else
            CreateGeneratedSpriteSheet(TriadThunderSheet, 48, 192, TriadPixel);
    }

    private static int TriadPixel(int frame, int x, int y)
    {
        // Temporary lightning projection until a composed OAM atlas is available.
        double d;
        if (frame < 10 || frame >= 44)
        {
            int radius = frame switch { < 3 => 3 + frame, 9 => 3, >= 44 => 12, _ => 9 + frame % 3 };
            d = Abs(Sqrt(x * x + y * y) - radius * .7) - (radius * .3 - 2);
        }
        else
        {
            bool side = frame is >= 10 and < 16 or >= 31 and < 40;
            bool vertical = frame is >= 22 and < 31;
            int length = frame switch { < 22 => 16, < 31 => Min(80, (frame - 21) * 14), _ => Min(80, (frame - 30) * 14) };
            int t = side || vertical ? -y : x;
            if (t < (frame < 22 ? -length : 0) || t > length) return 0;
            int offset = side ? (frame < 16 ? -t / 2 : -t) : 0;
            d = Abs((vertical || side ? x : y) - offset - ((t * 13 + frame * 31) & 7) + 3);
        }
        return unchecked((int)(d < 1 ? 0xffffffffu : d < 2 ? 0xff9ffaffu : d < 3 ? 0xff4857dfu : 0u));
    }
}
