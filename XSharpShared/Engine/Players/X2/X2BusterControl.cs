using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

public readonly record struct X2BusterState(byte Id, byte Routine, byte State, byte Substate, byte PoseIndex,
    bool CanDamage, byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>X2 USA $01:85B6/8658/8AC7 buster update protocol, without devices or scene references.</summary>
[Serializable]
public sealed class X2BusterControl
{
    private NativeAnimation animation = new();
    private byte id, routine, state, substate, pose;
    private bool right, canDamage, initializedAnimation;
    private int x, y;
    private short vx;
    [XSharp.Serialization.NamedSnapshotOnly] private short retainedVy;
    [XSharp.Serialization.NamedSnapshotOnly] private byte pendingTransfer;

    /// <summary>Work added to $1F38 on this weapon visit, before body dispatch.</summary>
    [field: XSharp.Serialization.NotSerializable]
    public byte TransferUnits { get; private set; }

    public bool Alive
    {
        get; private set;
    }
    public bool CanDamage => Alive && canDamage;
    public bool DrawRequested { get; private set; }
    public Vector Origin => new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));
    public Vector Velocity => new(FixedSingle.FromRawValue(vx << 8),
        id == 3 ? FixedSingle.FromRawValue(-retainedVy << 8) :
        (id is 0 or 6) && !canDamage && routine == 2 ? ImpactPoint.Y : 0);
    public Vector ImpactPoint { get; private set;
    }
    public X2BusterState OriginalState => new(id, routine, state, substate, pose, CanDamage,
        initializedAnimation ? animation.Remaining : (byte) 0, initializedAnimation ? animation.Flags : (byte) 0,
        initializedAnimation ? animation.Frame : (byte) 0, initializedAnimation ? animation.Address : (ushort) 0);

    public void Initialize(byte weaponId, byte poseIndex, bool facingRight, Vector position) =>
        Initialize(weaponId, poseIndex, facingRight, position, null);

    public void Initialize(byte weaponId, byte poseIndex, bool facingRight, Vector position, Vector? retainedVelocity)
    {
        if (weaponId is not (0 or 1 or 3 or 6))
            throw new ArgumentOutOfRangeException(nameof(weaponId));
        if (poseIndex > 126 || (poseIndex & 1) != 0)
            throw new ArgumentOutOfRangeException(nameof(poseIndex));
        id = weaponId;
        pose = poseIndex;
        right = facingRight;
        x = position.X.RawValue >> 8;
        y = position.Y.RawValue >> 8;
        routine = 2;
        state = substate = 0;
        Alive = true;
        pendingTransfer = TransferUnits = 0;
        // $01:86A8 and $01:8AFD return before the first draw submission.
        DrawRequested = id is 0 or 6;
        canDamage = id != 3;
        // $01:8AD7 leaves +$1A/+$1C intact. Flight entry at $01:8B59
        // only replaces VX. The later $00:D9E3 motion is horizontal.
        if (id == 3 && retainedVelocity is Vector previous)
        {
            vx = unchecked((short)(previous.X.RawValue >> 8));
            retainedVy = unchecked((short)(-previous.Y.RawValue >> 8));
        }
        else
        {
            vx = (short) ((right ? 1 : -1) * (id == 0 ? 1024 : 1536));
            retainedVy = 0;
        }
        initializedAnimation = id != 3;
        if (id == 1) SetChargeAnimation(0);
        else if (initializedAnimation) animation.Set(8, 4);
    }
    public static Vector GunOrigin(Vector player, byte poseIndex, bool facingRight)
    {
        int dx = BusterAnimationData.GunOffsets[poseIndex], dy = BusterAnimationData.GunOffsets[poseIndex + 1];
        return new(player.X.Floor() + (facingRight ? dx : -dx), player.Y.Floor() + dy);
    }
    // The firing script still owns the image and the contact box on the
    // marker visit. The next dispatch installs the flight script.
    public bool Preparing => id is 1 or 3 && (routine == 2 || routine == 6 && CanDamage) &&
        (state == 0 || state == 2 && substate == 0);

    public Box Hitbox => right ? RightFacingHitbox : RightFacingHitbox.Mirror(Vector.NULL_VECTOR);

    // Entity.Hitbox mirrors this local box together with the sprite.
    public Box RightFacingHitbox
    {
        get
        {
            int dx = 0, dy = 0, halfX = 4, halfY = 4;
            if (id == 1)
            {
                // $01:865D publishes the preparation descriptor before switching
                // state. Receivers later in the same sweep still see $06:B5EA.
                int index = Preparing ? animation.Flags & 127 : 16;
                var data = BusterAnimationData.SemiHitboxes;
                dx = (sbyte) data[index];
                dy = (sbyte) data[index + 1];
                halfX = data[index + 2];
                halfY = data[index + 3];
            }
            else if (id == 3 && initializedAnimation)
            {
                int index = (animation.Flags & 15) * 4;
                var data = BusterAnimationData.ChargedHitboxes;
                dx = (sbyte) data[index];
                dy = (sbyte) data[index + 1];
                halfX = data[index + 2];
                halfY = data[index + 3];
            }
            return new Box((-dx, dy), (-halfX, -halfY), (halfX, halfY));
        }
    }
    /// <summary>$08:D865 uses inclusive integer hitbox edges after applying native offsets.</summary>
    public static bool Intersects(Box first, Box second)
    {
        first = first.RoundOriginToFloor();
        second = second.RoundOriginToFloor();
        return first.Left <= second.Right && first.Right >= second.Left && first.Top <= second.Bottom && first.Bottom >= second.Top;
    }
    /// <summary>$08:E191 places the contact at half the inclusive overlap, measured from the enemy's nearest edge.</summary>
    public static Vector ContactPoint(Box enemy, Box weapon, Vector weaponOrigin)
    {
        enemy = enemy.RoundOriginToFloor();
        weapon = weapon.RoundOriginToFloor();
        int Axis(int ownCenter, int ownHalf, int otherCenter, int otherHalf, int fallback)
        {
            int overlap = ownHalf + otherHalf - System.Math.Abs(ownCenter - otherCenter) + 1;
            if (otherHalf < overlap)
                return fallback;
            int halfOverlap = overlap >> 1;
            return ownCenter < otherCenter ? ownCenter + ownHalf - halfOverlap : ownCenter - ownHalf + halfOverlap;
        }
        return new Vector(Axis(enemy.Center.X.Floor(), enemy.Width.Floor() / 2, weapon.Center.X.Floor(), weapon.Width.Floor() / 2, weaponOrigin.X.Floor()),
            Axis(enemy.Center.Y.Floor(), enemy.Height.Floor() / 2, weapon.Center.Y.Floor(), weapon.Height.Floor() / 2, weaponOrigin.Y.Floor()));
    }
    public void Hit(bool lethal, Vector contact)
    {
        if (!CanDamage)
            return;
        routine = lethal ? (byte) 6 : (byte) 8;
        if (!lethal)
            state = substate = 0; // The native nonlethal hit path restarts the impact dispatcher.
        canDamage = false;
        ImpactPoint = contact;
    }

    /// <summary>$08:DB28..DB34 leaves +$30 clear on depletion. A weapon
    /// notification precedes the HP change, so resume only after the receiver
    /// actually reached zero. The following weapon visit still owns phase 6.</summary>
    public bool ConfirmDepletion()
    {
        if (!Alive || routine != 6 || canDamage)
            return false;
        canDamage = true;
        return true;
    }

    /// <summary>Reflection enters native routine4. Lemons bounce; semi/full
    /// charges use their stationary selector3 burst at the overlap contact.</summary>
    public bool Reflect()
    {
        return Reflect(Origin);
    }

    public bool Reflect(Vector contact)
    {
        if (!CanDamage)
            return false;
        canDamage = false;
        routine = 4;
        state = substate = 0;
        ImpactPoint = contact;
        return true;
    }
    public void Step(Vector player, int cameraX, int cameraY) => Step(player, cameraX, cameraY, null);

    public void Step(Vector player, int cameraX, int cameraY, int? muzzleOffsetX)
    {
        TransferUnits = pendingTransfer;
        pendingTransfer = 0;
        if (!Alive)
            return;
        DrawRequested = true;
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
                ImpactPoint = (0, -3);
                routine = 2;
                return;
            }
            short movingVx = unchecked((short) (vx + (id == 0 && canDamage ? (right ? 64 : -64) : 0)));
            Move(movingVx);
            if (!canDamage)
                y = Wrap(y + (ImpactPoint.Y.RawValue >> 8));
            vx = (short) System.Math.Clamp((int) movingVx, -1536, 1536);
            if (!InBounds(cameraX, cameraY))
            {
                Alive = false;
                return;
            }
            animation.Advance();
            return;
        }
        if (routine == 6)
        {
            routine = 2;
            canDamage = true;
        }
        if (routine == 4)
        {
            if (state == 0)
            {
                x = (ImpactPoint.X.Floor() << 8) | (x & 255);
                y = (ImpactPoint.Y.Floor() << 8) | (y & 255);
                state = 2;
                canDamage = false;
                SetChargeAnimation(3);
            }
            else if (animation.Marker)
            {
                routine = 8;
                state = 4;
            }
            else
                AdvanceChargeAnimation();
            return;
        }
        if (routine == 8)
        {
            if (state == 0)
            {
                x = (ImpactPoint.X.Floor() << 8) | (x & 255);
                y = (ImpactPoint.Y.Floor() << 8) | (y & 255);
                state = 2;
                canDamage = false;
                SetChargeAnimation(2);
            }
            else if (state == 2)
            {
                if (animation.Marker)
                    state = 4;
                // $01:8BA1 services the previous pose before animation.
                // A newly selected full-impact cell stays dirty until the next visit.
                AdvanceChargeAnimation(defer: id == 3);
            }
            else
                DrawRequested = Alive = false;
            return;
        }
        if (state == 0)
        {
            if (substate == 0)
            {
                substate = 1;
                canDamage = true;
                SetChargeAnimation(0);
            }
            if (animation.Marker)
            {
                state = 2;
                substate = 0;
            }
            AdvanceChargeAnimation();
            int gunX = muzzleOffsetX is int dx ? player.X.Floor() + dx : GunOrigin(player, pose, right).X.Floor();
            x = (gunX << 8) | (x & 255);
            // $01:86E3 calls $88ED for ID 01. ID 03 instead jumps from
            // $8B42 to $8C07, which writes +05 only. Both keep launch Y.
        }
        else
        {
            bool enteringFlight = substate == 0;
            if (enteringFlight)
            {
                substate = 1;
                canDamage = true;
                vx = (short) ((right ? 1 : -1) * (id == 1 ? 1536 : 2048));
                SetChargeAnimation(1);
            }
            // $01:8B09 skips motion on the first full-charge flight visit.
            // The common camera check below still runs on that visit.
            if (!enteringFlight || id != 3)
            {
                Move(vx);
                AdvanceChargeAnimation();
            }
        }
        if (!InBounds(cameraX, cameraY))
        {
            DrawRequested = false;
            routine = 8;
            state = 4;
            canDamage = false;
        }
    }

    // $08:C9B8..CA01 consumes a pending script entry even when it
    // repeats the image. Some poses use resident tiles and add no work.
    private byte TransferCost() => (id, animation.Frame) switch
    {
        (1, 0 or 7) => 16,
        (1, 4 or 5) => 14,
        (1, 6) or (3, 0 or 5) => 9,
        (3, 1) => 3,
        (3, 2) => 11,
        (3, 3 or 4 or 7) => 12,
        (3, 10) => 8,
        _ => 0
    };

    private void SetChargeAnimation(byte sequence)
    {
        animation.Set(id == 1 ? (byte)14 : (byte)158, sequence);
        initializedAnimation = true;
        TransferUnits = TransferCost();
    }

    private void AdvanceChargeAnimation(bool defer = false)
    {
        if (!animation.Advance()) return;
        if (defer) pendingTransfer = TransferCost();
        else TransferUnits = TransferCost();
    }

    private void Move(short speed)
    {
        x = Wrap(x + speed);
    }
    private bool InBounds(int cameraX, int cameraY)
    {
        return unchecked((ushort) ((x >> 8) - cameraX + 32)) < 320 && unchecked((ushort) ((y >> 8) - cameraY + 16)) < 256;
    }

    private static int Wrap(int value)
    {
        return (value << 8) >> 8;
    }
}
