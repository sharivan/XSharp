using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA projectile 05 ($04:ED8B..EEF4). Each charge tracks one body.</summary>
public sealed class CaterkillerShot : OriginalAnimatedEnemy, INativeProjectileContact, IX3WeaponTarget
{
    public override EnemyDefinition Definition => Caterkiller.Data;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 5;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    // $04:EDA1 requests queue two for both charges. The projectile
    // pass visits their physical slots in ascending order.
    protected override byte? OriginalObjectQueue => Engine?.CurrentGame == OriginalGame.X3
        ? (byte)2 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => Engine?.CurrentGame == OriginalGame.X3
        ? X3SubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;
    private bool retiring, submitted;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    public override bool OwnsPlayerCollisionPass => true;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && phase == Phase.Charge && !retiring;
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
        retiring = submitted = false;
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
        bool returned = false;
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
                // $04:EE85 writes mode 04 and returns to the shared contact tail.
                returned = Direction == Direction.LEFT ? Origin.X.Floor() >= anchorX : Origin.X.Floor() < anchorX;
                break;
        }
        AdvanceOriginalAnimation();
        // $04:EDFD checks range before contacts, then $04:EE15 submits
        // the new position before checking the owner's mode.
        if (KillOnOffscreen && !X3ProjectileSlots.InDrawWindow(Origin, 64))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        if (submitted)
        {
            if (phase == Phase.Charge && OwnsWeaponCollisionPass) CheckFirstX3Weapon();
            X3EnemyContact.CheckPlayer(this, Hitbox);
        }
        submitted = X3ProjectileSlots.InDrawWindow(Origin);
        if (returned || !body.SupportsCharge || KillOnOffscreen && !submitted)
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            // $04:EE15 has already submitted the charge. Mode four
            // disables contacts now and releases the slot on its turn.
            if (retiring) Visible = submitted;
        }
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) => 0;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (retiring || phase != Phase.Charge || damage <= 0) return false;
        // Receiver 01 absorbs ordinary shots and reflects column 04.
        // No entry reduces the charge's HP. Flight skips this pass entirely.
        if (attacker is Weapon weapon)
        {
            if (weapon is INativeWeaponAttack
                { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: var column } &&
                column < X3EnemyDamageData.Receiver01.Length && X3EnemyDamageData.Receiver01[column] == 0x80)
            {
                weapon.ReflectionSoundGame = OriginalGame.X3;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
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
