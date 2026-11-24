using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed class PararoidS38 : ContentEnemy
{
    internal const string SoundContext = "Song-12";
    public static EnemyDefinition Data { get; } = new(typeof(PararoidS38),
        new(EnemyMotion.Leech, EnemyAttack.None, EnemyDefense.Normal, Health: 1, Damage: 1,
            Speed: 1.25, Range: 160, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3, Grab: true),
        nativeAnimation: true);
    private static readonly EnemyProfile AssembledProfile = Data.Profile with
    {
        Motion = EnemyMotion.Hop, Health = 36, Damage = 2, Gravity = 0.1875, Grab = false
    };

    public override EnemyDefinition Definition => Data;

    // A separate entity preserves the body layout for older save states.
    [NotSerializable] private PararoidS38Assembly? assembly;
    internal PararoidS38Assembly? Assembly => assembly ??= Engine.Entities.OfType<PararoidS38Assembly>()
        .FirstOrDefault(candidate => candidate.Body.Target == this && !candidate.MarkedToRemove);

    protected override EnemyProfile SelectProfile() => Assembly == null ? Data.Profile : AssembledProfile;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<PararoidS38Assembly>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, SoundContext);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Subtype != 0 || PixelOrigin != (2976, 352) ||
            Engine.CurrentLevelPackage is not { Game: OriginalGame.X2, Stage: 1 } package ||
            !package.Entries["level.json"].TryGetProperty("sourceSha1", out var revision) ||
            !string.Equals(revision.GetString(), Data.Art.RomSha1, StringComparison.OrdinalIgnoreCase))
            return;

        assembly = Engine.Entities.Create<PararoidS38Assembly>().Target;
        assembly.Initialize(this);
        assembly.Spawn();
        RefreshProfile();
        Health = AssembledProfile.Health;
        ContactDamage = AssembledProfile.Damage;
        Invincible = true;
        Visible = false;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override void UpdateController()
    {
        if (Assembly is not { } active || active.Opening.Phase == PararoidS38OpeningPhase.Handoff)
        {
            base.UpdateController();
            return;
        }

        var opening = active.Opening;
        byte cue = opening.Advance(Engine.Player?.PixelOrigin.X, Engine.Camera.Left, CollisionAt);
        if (opening.Phase == PararoidS38OpeningPhase.Waiting) return;

        Origin = opening.Origin;
        Velocity = opening.Velocity;
        Direction = Direction.RIGHT;
        Visible = true;
        SetCurrentAnimationByName("Original", opening.Animation.Frame);
        Animating = false;
        if (cue != 0)
            PlayNativeSound(cue, cue == 0x75 ? "Pararoid S-38 assembly pulse" : "Pararoid S-38 transformation burst",
                SoundContext);

        if (opening.Phase != PararoidS38OpeningPhase.Handoff) return;
        // The linked 14/00 actor remains a separate port. Resume functional
        // combat after the measured opening so the encounter can be cleared.
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = true;
        Invincible = false;
        Animating = true;
        SetCurrentAnimationByName("Idle", 0);
    }

    private CollisionData CollisionAt(Vector point) =>
        Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    protected override void DoPhysics()
    {
        if (Assembly is not { } active || active.Opening.Phase == PararoidS38OpeningPhase.Handoff)
            base.DoPhysics();
    }

    protected override void OnDeath()
    {
        Assembly?.Kill();
        assembly = null;
        base.OnDeath();
    }
}

internal sealed class PararoidS38Assembly : Entity
{
    internal EntityReference<PararoidS38> Body { get; private set; } = null!;
    internal PararoidS38Opening Opening { get; private set; } = null!;

    internal void Initialize(PararoidS38 body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Opening = new(body.Origin);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
