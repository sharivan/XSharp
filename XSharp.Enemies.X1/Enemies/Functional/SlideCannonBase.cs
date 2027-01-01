using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 $87:B216 platform. Its patrol continues independently of the destructible gun.</summary>
public sealed class SlideCannonBase : SlideCannonPart, IEntitySnapshotListener
{
    public static EnemyDefinition Data { get; } = new(typeof(SlideCannonBase),
        new(EnemyMotion.Slide, Defense: EnemyDefense.Armored, Health: 6, Damage: 0, Speed: 1, Solid: true),
        nativeAnimation: true)
    {
        PrepareTexture = texture => PrepareCannonTexture(texture, Data)
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public X1SlideCannonControl OriginalControl { get; private set; } = new();
    public override bool FacesRight { get; set; }

    private long initializedFrame;
    private int age;
    public override int ControllerAge => age;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        // $87:B2AB sets the shot-scan exclusion flag, tested at $84:9B4D.
        HitResponse = HitResponse.IGNORE;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        initializedFrame = Engine.FrameCounter;
        OriginalControl.Initialize(Origin, FacesRight, platform: true);
        Direction = FacesRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = OriginalControl.Velocity;
        ShowPlatform();
    }

    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        if (OriginalControl != null)
            return;
        OriginalControl = SlideCannon.RestoreIdleRecord(this, platform: true);
        FacesRight = OriginalControl.FacesRight;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        if (Alive)
        {
            Velocity = OriginalControl.Velocity;
            ShowPlatform();
        }
    }

    protected override void UpdateController()
    {
        age++;
        if (Engine.FrameCounter != initializedFrame)
            OriginalControl.Advance();

        // A dwell retains the stored horizontal speed without moving the rider.
        Velocity = OriginalControl.Origin - Origin;
        ShowPlatform();
        CheckMarker();
    }

    protected override void DoPhysics()
    {
        // Use the solid-sprite carry path once for the actual displacement.
        base.DoPhysics();
        Velocity = OriginalControl.Velocity;
    }

    private void ShowPlatform()
    {
        SetCurrentAnimationByName("Original", OriginalControl.Frame);
        Animating = false;
    }

    protected override Box GetHitbox() => new(-33, -9, 66, 18); // $86:D1BC
    protected override Box GetCollisionBox() => GetHitbox();
    public override FixedSingle GetGravity() => 0;
    protected override void DropItems() { }
}
