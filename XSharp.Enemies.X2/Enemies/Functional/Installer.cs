using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Stage 05 moving blocks and their detached shot receivers.</summary>
public sealed partial class Installer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Installer),
        new(EnemyMotion.Fly, Health: 20, Damage: 0, Speed: 2.5, Solid: true), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            Pattern = source switch
            {
                <= 9 => (InstallerPattern) source,
                0x80 => InstallerPattern.InstalledBreakable,
                _ => InstallerPattern.Inactive
            }
        }
    };

    public override EnemyDefinition Definition => Data;
    // $2A:B8E9, B8FC and B91C select upper OBJ row 4. Breakable
    // receivers replace the palette bits at $2A:C868 and $2A:C9D6.
    public override byte? OriginalObjectPalette => motion.Breakable ? (byte)5 : (byte)4;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public InstallerPattern Pattern { get; set; }

    private InstallerMotion motion = new();
    private int age;
    private int installedExit = int.MaxValue;
    private FixedSingle inheritedHealth;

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
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        age = 0;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        motion.Reset(Pattern, Origin, installedExit);
        if (inheritedHealth > 0)
            Health = inheritedHealth;
        usesTerrain = CanInstall();
        SyncBody();
        if (usesTerrain && motion.Phase == InstallerPhase.Waiting)
            WriteFootprint(PixelOrigin, false);
        if (usesTerrain && motion.Phase == InstallerPhase.Installed)
        {
            // The foreground provides the installed image and collision.
            Visible = false;
            CollisionData = CollisionData.NONE;
        }
    }

    protected override void UpdateController()
    {
        age++;
        bool breakable = motion.Breakable;
        bool locking = motion.Phase == InstallerPhase.Locking;
        if (Engine.Player?.Origin.X.Floor() >= motion.RetireAtX) contact = wall = Direction.NONE;
        else ResolveContact();
        var update = motion.Advance(Engine.Player?.Origin.X.Floor());
        if (motion.Phase == InstallerPhase.Retired)
        {
            Kill();
            return;
        }
        if (update.Impact && Engine.Camera is { } camera &&
            X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(), camera.Left.Floor(), camera.Top.Floor()))
            PlayNativeSound(0x33, "Installer block lock");
        bool last = usesTerrain && locking && motion.Phase == InstallerPhase.Installed;
        if (update.Replaced || last)
        {
            LeaveBlock(breakable);
            contact = wall = Direction.NONE;
            if (last)
            {
                Kill();
                return;
            }
            if (usesTerrain) WriteFootprint(motion.Origin.RoundToFloor(), false);
        }
        else ApplyDisplacement();
        SyncBody();
    }

    private void SyncBody()
    {
        PlaceWithoutCollision(motion.Origin);
        Velocity = motion.Velocity;
        HitResponse = motion.Breakable ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (motion.Phase == InstallerPhase.Inactive)
            return;
        KillOnOffscreen = motion.Phase == InstallerPhase.Installed && motion.RetireAtX == int.MaxValue;
        SetCurrentAnimationByName("Original", motion.Frame);
        Animating = false;
    }

    // $06:D164 contact extents and the 48-pixel block footprint.
    protected override Box GetHitbox() => new(-26, -26, 52, 52);
    protected override Box GetCollisionBox() => new(-24, -24, 48, 48);

    protected override void DoPhysics()
    {
        // Stored velocity persists through the pauses. Only the active route leg integrates it.
    }

    protected override void DropItems()
    {
        // $2A:CB1E allocates fragments, with no item roll.
    }
}
