using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 projectile 13, attached receiver at $08:C098.</summary>
public sealed class DeVouxShell : Enemy, INativeProjectileContact
{
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x13;
    public bool ExcludeFromShieldScan => true;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    private EntityReference<DeVoux> owner;

    internal static bool TryAttach(DeVoux body, out EntityReference<DeVouxShell> reference)
    {
        reference = null;
        if (!X3ProjectileSlots.TryCreate(body.Origin, out DeVouxShell shell)) return false;
        shell.owner = Engine.Entities.GetReferenceTo(body);
        shell.SpriteSheetName = shell.PaletteName = body.Definition.Key;
        reference = Engine.Entities.GetReferenceTo(shell);
        shell.Spawn();
        return true;
    }

    private int poseTicks, blink;
    private bool broken, retiring;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = Visible = broken = retiring = false;
        poseTicks = 0;
        blink = -1;
        Health = 9;
        DisableContact();
    }

    private void DisableContact()
    {
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-16, -16, 32, 32);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override bool OnBreak()
    {
        if (!broken && owner?.Target is { Alive: true, MarkedToRemove: false } body)
            body.ExposeCore();
        broken = true;
        DisableContact();
        return false;
    }

    protected override void OnDeath()
    {
        if (owner?.Target is { Alive: true, MarkedToRemove: false } body && body.State != DeVouxState.OnSpikes)
        {
            if (!broken) body.ExposeCore();
            body.StartRebuild();
        }
        base.OnDeath();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        if (broken || owner?.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            // $08:C1AC handles debris before the mode-four release at $08:C12D.
            DisableContact();
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        if (blink == 0)
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        if (blink > 0)
        {
            // $08:C1D5 runs independently of the core's longer spike timer.
            Visible = blink % (blink >= 32 ? 2 : blink >= 16 ? 4 : 8) == 0 && X3ProjectileSlots.InDrawWindow(Origin);
            blink--;
            return;
        }

        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (body.State == DeVouxState.OnSpikes)
        {
            DisableContact();
            blink = 32;
            return;
        }
        if (body.State is DeVouxState.Hanging or DeVouxState.Shaking) return;

        ContactDamage = 6;
        HitResponse = HitResponse.ACCEPT;
        // $3F:9EA9 alternates eight six-tick poses and two two-tick poses.
        poseTicks = (poseTicks + 1) % 52;
        SetCurrentAnimationByName("Original", poseTicks < 48 ? poseTicks / 6 % 2 : (poseTicks - 48) / 2);
        Animating = false;
    }
}
