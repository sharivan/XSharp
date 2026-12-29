using XSharp.Enemies.Common;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Pool $0C, $04:F7DB. A carried block always owns its 18 HP.</summary>
public sealed class CarryArmPayload : ContentEnemy, INativeProjectileContact
{
    public override bool IgnoresTriadThunderField => true;
    public override EnemyDefinition Definition => CarryArm.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => (int)FrameCounter;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0C;
    public override int ControllerPriority => CameraEventSlotAddress == 0 ? -100 :
        SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 6;
    protected override byte? OriginalObjectQueue => 4;
    protected override bool UsesX3CommonResistance => true;
    public EntityReference<CarryArm> Owner { get; set; } = null!;
    internal EntityReference<CarryArmTransport>? Transport { get; set; }
    public bool SecondBay { get; set; }
    public bool Released { get; private set; }

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        if (Engine.GetSpriteSheetByName(CarryArm.Deck) != null)
        {
            SpriteSheetName = CarryArm.Deck;
            PaletteName = null;
        }
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        Layer = 1;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Released = false;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        // +26/+27 are copied from the carrier, +28 is cleared at $04:F7F7.
        // Both branches of $04:F841 reach the contact scans at $04:F866.
        Health = 18;
        ContactDamage = 2;
        CheckTouchingEntities = true;
        HitResponse = HitResponse.ACCEPT;
        SetCurrentAnimationByName("Original", 2);
        Animating = false;
    }

    internal void FollowClaw(Vector claw)
    {
        // $07:A21C copies just the two integer words into the payload slot.
        if (!Released)
            Origin += (claw.X.Floor() - Origin.X.Floor(), claw.Y.Floor() + 42 - Origin.Y.Floor());
    }

    protected override void UpdateController()
    {
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        if (Released) return;
        if (Transport?.Target is not { Alive: true, MarkedToRemove: false } carrier)
            Kill();
        else if (carrier.Open)
        {
            Released = true;
            Transport = null;
        }
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-24, -24, 48, 48);
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void OnExplode()
    {
        base.OnExplode();
        CarryArmFragment.Emit(this);
    }

    protected override void DropItems() { }
}
