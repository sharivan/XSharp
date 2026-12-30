using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The type 14/04 damage receiver and the parent destruction handshake.</summary>
internal sealed class PararoidS38Armor : Enemy
{
    internal EntityReference<PararoidS38> Body { get; private set; } = null!;
    internal bool Detached
    {
        get; private set;
    }
    private int detachmentRemaining;
    private long destroyedFrame;

    internal void Initialize(PararoidS38 body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
    }

    public override OriginalGame SoundGame => OriginalGame.X2;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.ClassThreeDamage(attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = XSharp.Engine.Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = PararoidS38.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 30; // $04:8A13.
        ContactDamage = 2;
        Visible = false; // The body currently presents the assembled chassis.
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Origin = Body.Target.Origin;
        Direction = Body.Target.Direction;
    }

    public override bool OwnsWeaponCollisionPass => Body?.Target?.Junk != null;

    // $06:C3C5 has center (-1,-13), half-width 14 and half-height 22.
    protected override Box GetHitbox()
    {
        return Health > 0 ? new(-15, -35, 28, 44) : Box.EMPTY_BOX;
    }

    protected override void DoPhysics()
    {
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $04:8A48..8A58 already sampled the moved chassis during the
        // component pass. The parasite can still be one visit behind.
        if (Body.Target.Junk != null)
            return;
        Origin = Body.Target.Origin;
        Direction = Body.Target.Direction;
    }

    protected override bool OnBreak()
    {
        if (detachmentRemaining != 0 || Detached)
            return false;
        // A positive value belongs to a legacy save already counting
        // down. New hits post a signal on the next chassis dispatch.
        detachmentRemaining = -1;
        destroyedFrame = Engine.FrameCounter;
        CheckTouchingEntities = false;
        ContactDamage = 0;
        // $04:8A68 calls the common explosion helper before queuing 24.
        OnExplode();
        Engine.PlayNativeSound(OriginalGame.X2, 0x24, "Pararoid armor destruction", typeof(PararoidS38).FullName);
        return false;
    }

    internal void Advance()
    {
        Origin = Body.Target.Origin;
        if (detachmentRemaining == 0 || Engine.FrameCounter == destroyedFrame)
            return;
        if (detachmentRemaining < 0 && Body.Target.Junk is { } chassis)
        {
            if (!chassis.Motion.Dismantling)
                chassis.Motion.RequestRelease();
            // $04:89BC posts the release. The parent runs $01:C918 on
            // its following update, ahead of the chassis and its children.
            if (!chassis.Motion.ReleaseBody) return;
        }
        else if (detachmentRemaining > 0 && --detachmentRemaining != 0)
            return;
        detachmentRemaining = 0;
        Detached = true;
        Body.Target.DetachArmor();
    }
}
