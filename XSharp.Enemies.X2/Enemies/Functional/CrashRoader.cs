using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>X2 Crash Roader. The wall kick and landing recovery are independent of player position.</summary>
public sealed class CrashRoader : ContentEnemy, INativeRecoilContact, IX2ObjectLayout
{
    // Native OBJ group $9B. Keep the original order including transparent margins.
    private static readonly X2ObjectPiece[] Pieces00 =
    [
        new(7, 0, 8), new(-1, 9, 8), new(-3, -14, 8), new(-13, -15, 8), new(-20, -5, 8), new(-20, 3, 8),
        new(-3, -8, 8), new(5, -8, 8), new(16, -16, 8), new(4, -14, 8), new(-3, 0, 8), new(13, -8, 8),
        new(-8, 4, 8), new(0, 4, 16), new(0, -11, 16), new(-12, -14, 16), new(-12, 2, 16), new(8, -16, 8),
        new(-11, 4, 8), new(-3, 12, 8), new(-11, 12, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces01 =
    [
        new(7, 1, 8), new(-8, 11, 8), new(3, 11, 8), new(-1, 5, 8), new(-12, -16, 8), new(-2, -15, 8),
        new(-3, -1, 8), new(-8, 3, 8), new(-20, -6, 8), new(-20, 2, 8), new(-3, -9, 8), new(5, -9, 8),
        new(15, -17, 8), new(4, -15, 8), new(13, -9, 8), new(0, 4, 16), new(-12, 1, 16), new(0, -11, 16),
        new(-12, -15, 16), new(7, -17, 8), new(-11, 4, 8), new(-3, 12, 8), new(-11, 12, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces02 =
    [
        new(-1, 8, 8), new(-2, -2, 8), new(-8, 4, 8), new(-5, -7, 8), new(-13, -7, 8), new(6, -10, 8),
        new(-2, -10, 8), new(7, 0, 8), new(0, -11, 16), new(0, 4, 16), new(-19, 0, 8), new(5, -17, 8),
        new(-11, -1, 16), new(14, -10, 8), new(-11, -19, 8), new(-2, -18, 8), new(-11, 4, 16), new(-19, -8, 8),
        new(-18, 4, 8), new(16, -20, 8), new(-7, 4, 8), new(-11, -17, 16), new(8, -20, 8), new(-3, 12, 8),
        new(-11, 12, 8)
    ];

    private static readonly X2ObjectPiece[] Pieces03 =
    [
        new(-4, -12, 8), new(-13, -12, 8), new(7, 0, 8), new(-1, 9, 8), new(-4, 1, 8), new(-8, 4, 8),
        new(0, 4, 16), new(-4, -7, 8), new(4, -7, 8), new(12, -7, 8), new(-12, 4, 16), new(-3, 12, 8),
        new(-1, 8, 8), new(-20, -3, 8), new(-20, 5, 8), new(16, -13, 8), new(4, -12, 8), new(0, -11, 16),
        new(-12, -12, 16), new(8, -13, 8), new(-11, 12, 8)
    ];
    System.ReadOnlySpan<X2ObjectPiece> IX2ObjectLayout.ObjectPieces => CurrentAnimation.CurrentFrame switch
    {
        0 => Pieces00,
        1 => Pieces01,
        2 => Pieces02,
        3 => Pieces03,
        _ => default
    };

    public static EnemyDefinition Data { get; } = new(typeof(CrashRoader),
        new(EnemyMotion.Charge, EnemyAttack.None, EnemyDefense.Normal, Health: 7, Damage: 2,
            Speed: 2.5, Gravity: 0.25, JumpSpeed: 4), nativeAnimation: true);
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.Resolve(X2CommonDamage.ClassOne, attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    OriginalGame INativeRecoilContact.RecoilGame => OriginalGame.X2;
    bool INativeRecoilContact.DefersPlayerRecoil => true;
    public override bool OwnsPlayerCollisionPass => Engine.Player?.MountedVehicle is RideChaser ||
        Engine.CurrentGame == OriginalGame.X2 && Engine.Player?.MountedVehicle == null;
    public override bool CanBeCrystallized => true; // $2A:DD47 selects row 1, $06:F411 = 01.
    public override int ControllerAge => Control?.Motion.Age ?? 0;
    public override byte? OriginalObjectPalette => DriveBank;
    protected override byte? OriginalObjectQueue => 4;
    protected override int? ObjectSubmissionIndex => X2ActorDispatcher.CameraEnemyAddress(this);

    // The same $9F resource occurs in three OBJ banks. Set 08 in
    // Ostrich uses the original $013C row, the others request $016E.
    private const string Outdoor = "X2 Crash Roader Outdoor";
    internal static byte? DriveBank => Engine.CurrentGame == OriginalGame.X2
        ? (Engine.CurrentStage, Engine.ObjectTile) switch
        {
            (7, 1 or 2 or 3 or 4 or 9) or (9, 5 or 6 or 7) => 5,
            (7, 8) => 7,
            (9, 3 or 4) => 4,
            _ => null
        }
        : null;
    internal static string DrivePalette =>
        DriveBank is 4 or 5 && Engine.GetPaletteByName(Outdoor) != null ? Outdoor : Data.Key;

    internal static void PrecacheDrivePalette()
    {
        const string path = "Objects/X2/CrashRoaderPalette.bin";
        if (Engine.AssetExistsForPrecache(path)) Engine.PrecacheObjectPalette(Outdoor, path);
    }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheX2ObjectLayout(Engine.GetSpriteSheetByName(Data.Key)?.GetFrameSequence("Original"),
            "Objects/X2/CrashRoaderLayout.bin");
        PrecacheDrivePalette();
        Engine.PrecacheEntityAssets<CrashRoaderControl>();
        Engine.PrecacheEntityAssets<CrashRoaderFragment>();
        Engine.PrecacheEntityAssets<CannonDriverAmbient>();
    }

    [NotSerializable] private CrashRoaderControl? control;
    private CrashRoaderControl? Control => control ??= Engine.Entities.OfType<CrashRoaderControl>()
        .FirstOrDefault(c => !c.MarkedToRemove && c.Body?.Target == this);

    private CrashRoaderMotion EnsureMotion()
    {
        if (Control is { } current)
            return current.Motion;
        control = Engine.Entities.Create<CrashRoaderControl>().Target;
        control.Initialize(this);
        control.Spawn();
        return control.Motion;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        control = null;
        base.OnSpawn();
        PaletteName = DrivePalette;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Sync(EnsureMotion());
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync(EnsureMotion());
    }

    protected override void UpdateController()
    {
        var motion = EnsureMotion();
        if (motion.Age != 0 && X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        bool driving = motion.Age != 0 && motion.Phase == CrashRoaderPhase.Drive;
        motion.Advance(point => Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE);
        if (motion.Phase == CrashRoaderPhase.Destroyed)
        {
            Break();
            return;
        }
        Sync(motion);
        if (driving && (motion.Phase == CrashRoaderPhase.Jump || (ILogicClockSource.GetTick(this) & 3) == 0))
            CrashRoaderSmoke.Request(PixelOrigin, Direction, motion.Phase == CrashRoaderPhase.Jump);
        // $2A:DD9E tests the new position, after the vehicle visit.
        if (motion.Age > 1 && Engine.Player?.MountedVehicle is RideChaser chaser)
            chaser.CheckBodyContact(this);
        else if (motion.Age > 1 && OwnsPlayerCollisionPass)
            CheckStagePlayerContact(Hitbox);
    }

    private void Sync(CrashRoaderMotion motion)
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }

    protected override void OnExplode()
    {
        base.OnExplode();
        CrashRoaderFragment.Emit(frame => CrashRoaderFragment.TrySpawn(Origin, Direction, frame));
    }

    // $06:DC13 has center (+2,+2). Entity mirrors the offset once.
    protected override Box GetHitbox() => new(-9, -12, 22, 28);
    protected override Box GetCollisionBox() => new(-14, -15, 28, 30);
    public override FixedSingle GetGravity() => FixedSingle.FromSubpixels(64);

    protected override void DoPhysics()
    {
        // Motion and all three terrain probes are owned by the source controller.
    }
}

/// <summary>Keep the existing placed body's serialized field layout intact.</summary>
internal sealed class CrashRoaderControl : Entity, IEntityUpdateOwner
{
    public Entity UpdateOwner => Body?.Target;
    internal EntityReference<CrashRoader> Body { get; private set; } = null!;
    internal CrashRoaderMotion Motion { get; private set; } = null!;

    internal void Initialize(CrashRoader body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Motion = new(body.Origin, body.Direction == Direction.RIGHT ? Direction.RIGHT : Direction.LEFT);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Body?.Target is not { Alive: true, MarkedToRemove: false })
            Kill();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
