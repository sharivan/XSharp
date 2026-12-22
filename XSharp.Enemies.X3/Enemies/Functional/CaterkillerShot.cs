using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA projectile 05 ($04:ED8B..EEF4). Each charge tracks one body.</summary>
public sealed class CaterkillerShot : OriginalAnimatedEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => Caterkiller.Data;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 5;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    private bool retiring;
    public EntityReference<Caterkiller> Owner { get; set; }
    public bool Lower { get; set; }
    public int RemainingTicks { get; private set; }

    private enum Phase { Charge, Outbound, Pause, Return }
    private Phase phase;
    private int anchorX;

    [Precache]
    internal static void Precache()
    {
        // The body owns the sheet and the original animation sidecar.
    }

    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = Owner.Target.Direction;
        phase = Phase.Charge;
        anchorX = Origin.X.Floor();
        RemainingTicks = 0;
        Health = 32;
        ContactDamage = Owner.Target.ContactDamage == 2 ? 3 : 4;
        Invincible = true;
        HitResponse = HitResponse.ACCEPT;
        Velocity = Vector.NULL_VECTOR;
        SetOriginalAnimation(3);
    }

    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void ThinkOriginalControl()
    {
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        switch (phase)
        {
            case Phase.Charge:
                // $04:EEAA copies only the integer words from the owner.
                Origin = body.Origin.RoundToFloor() + (Origin - Origin.RoundToFloor());
                if ((OriginalAnimation.Flags & 0x80) != 0)
                    Release();
                break;
            case Phase.Outbound:
                Origin += Velocity;
                if (--RemainingTicks == 0)
                {
                    phase = Phase.Pause;
                    RemainingTicks = 48;
                }
                break;
            case Phase.Pause:
                if (--RemainingTicks == 0)
                {
                    Velocity = Vector.NULL_VECTOR - Velocity;
                    phase = Phase.Return;
                }
                break;
            case Phase.Return:
                Origin += Velocity;
                if (Direction == Direction.LEFT ? Origin.X.Floor() >= anchorX : Origin.X.Floor() < anchorX)
                {
                    X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                    return;
                }
                break;
        }
        AdvanceOriginalAnimation();
        // $02:D636 also retires shots outside the draw window after movement.
        if (KillOnOffscreen && !X3ProjectileSlots.InDrawWindow(Origin))
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
    }

    private void Release()
    {
        int horizontal = Direction == Direction.RIGHT ? 1 : -1;
        int vertical = Lower ? 1 : -1;
        // $04:EEC7..EED3 carries the unsigned X addition into the Y offset.
        int carry = ((ushort)Origin.X.Floor() + (ushort)(horizontal * 16)) >> 16;
        Origin += (horizontal * 16, vertical * 16 + carry);
        // $06:D19F selects entries 21, 27, 11, 5 in $06:E20E.
        Velocity = (FixedSingle.FromSubpixels(horizontal * 425), FixedSingle.FromSubpixels(vertical * 284));
        HitResponse = HitResponse.IGNORE;
        SetOriginalAnimation(4);
        phase = Phase.Outbound;
        RemainingTicks = 67;
    }

    protected override Box GetHitbox() => phase == Phase.Charge
        ? new(-23, -15, 30, 30) : new(-9, -9, 18, 18);

    protected override void DropItems() { }
}
