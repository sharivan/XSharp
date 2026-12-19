using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Stage 05 moving blocks. Already installed blocks use solid sprites in place of map writes.</summary>
public sealed class Installer : ContentEnemy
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
        SyncBody();
    }

    protected override void UpdateController()
    {
        age++;
        bool breakable = motion.Breakable;
        var update = motion.Advance(Engine.Player?.Origin.X.Floor());
        if (motion.Phase == InstallerPhase.Retired)
        {
            Kill();
            return;
        }
        if (update.Impact && Engine.Camera is { } camera &&
            X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(), camera.Left.Floor(), camera.Top.Floor()))
            PlayNativeSound(0x33, "Installer block lock");
        if (update.Replaced && Engine.Entities.Count < Consts.MAX_ENTITIES - 8)
        {
            // $2A:CA4A places the previous block before relocating this actor.
            // A breakable receiver inherits the body's remaining health at $2A:CAF9.
            Installer block = Engine.Entities.Create<Installer>(new
            {
                Origin,
                Pattern = breakable ? InstallerPattern.InstalledBreakable : InstallerPattern.InstalledSolid
            });
            block.installedExit = motion.RetireAtX;
            block.inheritedHealth = Health;
            block.Spawn();
        }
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
