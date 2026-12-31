using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

public readonly record struct X3BusterState(byte Id, byte Routine, byte State, byte Substate,
    bool CanDamage, byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame,
    ushort AnimationScript, ushort HitboxAddress);

/// <summary>X3 USA $01:88D2/8974/8FA2 basic X buster. Coordinates and velocities use
/// native 16.8 / 8.8 units internally; no ROM, scene, rendering or audio is required.</summary>
[Serializable]
public sealed class X3BusterControl
{
    private byte id, routine, state, substate, animationSelector, remaining;
    private int x, y, entry;
    private short vx, vy;
    private ushort hitboxAddress = 0xB7FB;
    private bool right, canDamage, animationInitialized;
    [XSharp.Serialization.NamedSnapshotOnly] private bool zero;
    internal bool Zero => zero;
    private Vector impact;

    public bool Alive
    {
        get; private set;
    }
    public bool CanDamage => Alive && canDamage;
    // $01:8968/$8B5C call $04:D757 before cleanup on both hit exits.
    // A lethal hit may still be replaced by a later receiver in the same pass.
    public Vector? PendingLemonImpact => Alive && id is (0 or 6) && routine is (6 or 8) ? impact : null;
    // An out-of-range shot keeps its last flight script while its slot
    // awaits disposal. Impact and deflection scripts have their own last cell.
    public bool DrawRequested => Alive && animationInitialized &&
        !(routine == 8 && state == 4 && animationSelector < 2);
    public Vector Origin => new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));
    public Vector Velocity => new(FixedSingle.FromRawValue(vx << 8), FixedSingle.FromRawValue(-vy << 8));
    private byte Sheet => id switch
    {
        1 => zero ? (byte)0x4D : (byte)14,
        3 => zero ? (byte)0x4E : (byte)158,
        _ => 8
    };
    private X3BusterAnimationScript Script => X3BusterAnimationData.Get(Sheet, animationSelector);
    private X3BusterAnimationEntry Image => Script.Entries[entry];
    public X3BusterState OriginalState => new(id, routine, state, substate, CanDamage,
        remaining, animationInitialized ? Image.Flags : (byte) 0,
        animationInitialized ? Image.Frame : (byte) 0,
        animationInitialized ? (ushort) (Script.Address + entry * 3) : (ushort) 0, hitboxAddress);

    /// <param name="position">Gun position including the native slot's retained fractional bytes.</param>
    public void Initialize(byte weaponId, bool facingRight, Vector position) =>
        Initialize(weaponId, facingRight, position, null);

    internal void Initialize(byte weaponId, bool facingRight, Vector position, Vector? retainedVelocity, bool zero = false)
    {
        this.zero = zero;
        if (weaponId is not (0 or 1 or 3 or 6))
            throw new ArgumentOutOfRangeException(nameof(weaponId));
        id = weaponId;
        right = facingRight;
        Alive = true;
        routine = 2;
        state = substate = 0;
        x = position.X.RawValue >> 8;
        y = position.Y.RawValue >> 8;
        // $01:8FB2 and $01:901F anchor the full charge to the gun.
        // Neither writes +$1A/+$1C. Only $01:9054 replaces VX on launch.
        if (id == 3 && retainedVelocity is Vector previous)
        {
            vx = unchecked((short)(previous.X.RawValue >> 8));
            vy = unchecked((short)(-previous.Y.RawValue >> 8));
        }
        else
        {
            vx = (short) ((right ? 1 : -1) * (id == 0 ? 1024 : 1536));
            vy = 0;
        }
        canDamage = id != 3;
        animationInitialized = false;
        entry = remaining = 0;
        hitboxAddress = 0xB7FB;
        if (id != 3)
            SetAnimation(id is 0 or 6 ? (byte) 4 : (byte) 0);
    }

    /// <summary>$01:8BA0 indexes the active pilot's image. A zero entry rejects the muzzle.</summary>
    public static bool TryGunOrigin(Vector player, byte playerImage, bool facingRight, out Vector origin) =>
        TryGunOrigin(player, playerImage, facingRight, out origin, false);

    internal static bool TryGunOrigin(Vector player, byte playerImage, bool facingRight, out Vector origin, bool zero)
    {
        var images = zero ? X3BusterAnimationData.ZeroGunImages : X3BusterAnimationData.GunImages;
        var offsets = zero ? X3BusterAnimationData.ZeroGunOffsets : X3BusterAnimationData.GunOffsets;
        int image = playerImage & 127;
        int index = image < images.Length ? images[image] : 0;
        if (index == 0)
        {
            origin = default;
            return false;
        }
        int dy = (sbyte) offsets[index];
        int dx = (sbyte) offsets[index + 1];
        origin = new(player.X.Floor() + (facingRight ? -dx : dx), player.Y.Floor() + dy);
        return true;
    }

    public Box Hitbox => X3WeaponHitboxes.At(hitboxAddress, right);

    /// <summary>$04:CC5C uses inclusive integer edges for native weapon contact.</summary>
    public static bool Intersects(Box first, Box second)
    {
        first = first.RoundOriginToFloor();
        second = second.RoundOriginToFloor();
        return first.Left <= second.Right && first.Right >= second.Left && first.Top <= second.Bottom && first.Bottom >= second.Top;
    }

    /// <summary>$04:D781 positions the impact using half the inclusive overlap.</summary>
    public static Vector ContactPoint(Box enemy, Box weapon, Vector weaponOrigin) =>
        ContactPoint(enemy, weapon, weaponOrigin, null);

    internal static Vector ContactPoint(Box enemy, Box weapon, Vector weaponOrigin, int? flippedReceiverY)
    {
        enemy = enemy.RoundOriginToFloor();
        weapon = weapon.RoundOriginToFloor();
        int Axis(int center, int half, int otherCenter, int otherHalf, int fallback, int? flippedOrigin = null)
        {
            int overlap = half + otherHalf - System.Math.Abs(center - otherCenter) + 1;
            if (otherHalf < overlap)
                return fallback;
            // $04:CD32 flips the receiver offset for overlap and side.
            // $04:D82D/$D855 both use the original signed offset for the edge.
            int raw = flippedOrigin is int pivot ? 2 * pivot - center : center;
            return center < otherCenter ? raw + half - (overlap >> 1) : raw - half + (overlap >> 1);
        }
        return new(Axis(enemy.Center.X.Floor(), enemy.Width.Floor() / 2, weapon.Center.X.Floor(), weapon.Width.Floor() / 2, weaponOrigin.X.Floor()),
            Axis(enemy.Center.Y.Floor(), enemy.Height.Floor() / 2, weapon.Center.Y.Floor(), weapon.Height.Floor() / 2, weaponOrigin.Y.Floor(), flippedReceiverY));
    }

    public void Hit(bool lethal, Vector contact)
    {
        if (!CanDamage)
            return;
        routine = lethal ? (byte) 6 : (byte) 8;
        if (!lethal)
            state = substate = 0;
        // X3 $04:CF5C leaves shot +$30 clear on a kill. The next receiver
        // in the same collision pass can still accept the shot at $04:CB90.
        canDamage = lethal;
        impact = contact;
    }

    /// <summary>Charged reflection uses routine 4's expansion animation; normal shots reverse next update.</summary>
    public bool Reflect()
    {
        if (!CanDamage)
            return false;
        routine = 4;
        state = substate = 0;
        canDamage = false;
        impact = Origin;
        return true;
    }

    /// <summary>$01:C47F moves a consumed flying full shot outside the native viewport.</summary>
    public void DisplaceOutsideCamera(int cameraX)
    {
        x = ((cameraX + (right ? -128 : 384)) << 8) | (x & 255);
    }

    public void Step(Vector player, byte playerImage, int cameraX, int cameraY,Vector? gunOverride=null)
    {
        if (!Alive)
            return;
        if (id is 0 or 6)
        {
            if (routine is 6 or 8)
            {
                Alive = false;
                return;
            }
            if (routine == 4)
            {
                vx = unchecked((short) -vx);
                vy = 768;
                routine = 2;
                return;
            }
            short displacement = unchecked((short) (vx + (id == 0 && canDamage ? (right ? 64 : -64) : 0)));
            if (id == 6 && !canDamage)
                vy = unchecked((short) (vy - 64));
            x = Wrap(x + displacement);
            y = Wrap(y - vy);
            vx = (short) System.Math.Clamp((int) displacement, -1536, 1536);
            if (!InBounds(cameraX, cameraY))
            {
                Alive = false;
                return;
            }
            AdvanceAnimation();
            return;
        }
        if (routine == 6)
        {
            routine = 2;
            canDamage = true;
        }
        if (routine is 4 or 8)
        {
            if (state == 4)
            {
                Alive = false;
                return;
            }
            if (state == 0)
            {
                x = (impact.X.Floor() << 8) | (x & 255);
                y = (impact.Y.Floor() << 8) | (y & 255);
                state = 2;
                SetAnimation(routine == 4 ? (byte) 3 : (byte) 2);
            }
            else
            {
                if ((Image.Flags & 128) != 0)
                {
                    if (routine == 4)
                    {
                        routine = 8;
                        state = 4;
                        return;
                    }
                    state = 4;
                }
                AdvanceAnimation();
            }
            // X3 $01:9068 and $01:90B4 bypass the flight tail at $01:9018.
            // Impact and reflection advance their scripts without writing +20.
            return;
        }

        if (state == 0)
        {
            if (substate == 0)
            {
                substate = 1;
                canDamage = true;
                SetAnimation(0);
            }
            if ((Image.Flags & 128) != 0)
            {
                state = 2;
                substate = 0;
            }
            AdvanceAnimation();
            Vector gun = gunOverride.GetValueOrDefault();
            if (gunOverride.HasValue || TryGunOrigin(player, playerImage, right, out gun, zero))
            {
                x = (gun.X.Floor() << 8) | (x & 255);
                if (id == 3)
                    y = (gun.Y.Floor() << 8) | (y & 255);
                // $01:8A26 adds the signed gun offset every visit of
                // Zero's image $55. This is relative to the previous
                // shot position, including its original fraction.
                else if (zero && (playerImage & 127) == 0x55)
                {
                    int index = X3BusterAnimationData.ZeroGunImages[0x55];
                    y = Wrap(y + ((sbyte)X3BusterAnimationData.ZeroGunOffsets[index] << 8));
                }
            }
            if (id == 1)
                hitboxAddress = (ushort) (0xB7FF + (Image.Flags & 127));
        }
        else
        {
            bool initialized = substate == 0;
            if (initialized)
            {
                substate = 1;
                canDamage = true;
                vx = (short) ((right ? 1 : -1) * (id == 1 ? 1536 : 2048));
                SetAnimation(1);
                if (id == 1)
                    hitboxAddress = 0xB80F;
            }
            // Full-charge initialization returns before motion; semi-charge initialization falls through.
            if (!initialized || id == 1)
            {
                x = Wrap(x + vx);
                AdvanceAnimation();
            }
        }
        UpdateChargedHitbox();
        if (!InBounds(cameraX, cameraY))
        {
            routine = 8;
            state = 4;
            canDamage = false;
        }
    }

    private void UpdateChargedHitbox()
    {
        if (id == 3 && animationInitialized)
            hitboxAddress = (ushort) (0xB867 + (Image.Flags & 15) * 4);
    }
    private void SetAnimation(byte selector)
    {
        animationSelector = selector;
        entry = 0;
        animationInitialized = true;
        remaining = Image.Duration;
    }
    private void AdvanceAnimation()
    {
        remaining = unchecked((byte) (remaining - 1));
        if (remaining != 0)
            return;
        entry = (Image.Flags & 128) != 0 ? Script.Loop : entry + 1;
        remaining = Image.Duration;
    }
    private bool InBounds(int cameraX, int cameraY)
    {
        return unchecked((ushort) ((x >> 8) - cameraX + 32)) < 320 &&
        unchecked((ushort) ((y >> 8) - cameraY + 32)) < 288;
    }

    private static int Wrap(int value)
    {
        return (value << 8) >> 8;
    }
}
