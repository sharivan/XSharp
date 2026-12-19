using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:8580..879E: rolling motion, finite walking timer and
/// script-driven blade deployment. Native weapon tables, debris and
/// collision service ordering remain adapters; this is not a complete native runtime.</summary>
public sealed class Blady : OriginalAnimatedEnemy
{
    // $07:859A overwrites the sprite-record health with 16.
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Blady),
        new(EnemyMotion.Patrol, Health: 16, Damage: 2, Speed: 1), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<BladyDust>();
    }

    private short vx, vy, desiredX;
    private ushort remaining;
    private bool deploying, deploymentRequested, deployed;
    private byte gravity;
    internal bool DustGrounded => gravity == 0;
    public BladyNativeState NativeState => new(vx, vy, remaining, deploying, deployed, OriginalAnimation.Frame);
    protected override void InitializeOriginalControl()
    {
        FaceToPlayer();
        vx = desiredX = (short) (Direction.GetHorizontalSignal() * 0x100);
        vy = 0;
        gravity = 0;
        remaining = 480;
        deploying = deploymentRequested = deployed = false;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(1);
        Velocity = (FixedSingle.FromSubpixels(vx), 0);
    }
    protected override void ThinkOriginalControl()
    {
        if (deploying)
        {
            if ((OriginalAnimation.Flags & 128) != 0)
            {
                deploying = false;
                deployed = true;
                deploymentRequested = false;
                desiredX = (short) (Direction.GetHorizontalSignal() * 0x200);
                vx = 0;
                Velocity = (0, Velocity.Y);
                BladyDust.Emit(this);
                SetOriginalAnimation(4);
            }
            else if ((OriginalAnimation.Flags & 32) != 0)
                Origin -= (0, 1); // $07:86A6: make room for the expanded contact shape.
        }
        else
        {
            if (vx != desiredX)
                vx += (short) (desiredX < 0 ? -0x20 : 0x20);
            vy = unchecked((short) (vy - gravity));
            MoveOriginal(vx, vy);
            if (--remaining == 0 || BlockedLeft || BlockedRight || BlockedUp)
            {
                Kill();
                return;
            }
            if (Landed)
            {
                vy = 0;
                gravity = 0;
            }
            else
                gravity = 0x40;
            // $07:8675..869D defers the weapon-triggered transformation until grounded.
            if (!deployed && deploymentRequested && Landed)
            {
                deploying = true;
                PlayNativeSound(0x44, "Blady blade deployment", deduplicate: false);
                SetOriginalAnimation(2);
            }
        }
        AdvanceOriginalAnimation();
    }
    private void RequestBladeDeployment()
    {
        if (!deployed)
            deploymentRequested = true;
    }
    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        // Native $36 caches the weapon index. The current engine identifies only
        // the uncharged buster (index 0) here; do not invent mappings for other weapons.
        if (attacker is BusterLemon)
            RequestBladeDeployment();
        base.OnTakeDamagePost(attacker, damage);
    }
    protected override Box GetHitbox()
    {
        return deployed ? new(-21, -22, 42, 44) : new(-13, -13, 26, 26);
    }

    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }
}

public readonly record struct BladyNativeState(short VelocityX, short VelocityY, ushort RemainingWalkTicks,
    bool Deploying, bool Deployed, byte Frame);
