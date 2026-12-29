using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Noninteractive native type-15/02 and /04 components, independently animated.</summary>
internal sealed class PararoidS38Part : Sprite
{
    protected override byte? OriginalObjectQueue => 4;
    protected override int? ObjectSubmissionIndex => PararoidS38Components.SubmissionIndex(Motion?.Subtype);
    internal static EnemyDefinition Data
    {
        get;
    } = new(typeof(PararoidS38Part),
        new(EnemyMotion.Stationary, Damage: 0), nativeAnimation: true);
    internal EntityReference<PararoidS38Components> Components { get; set; } = null!;
    internal PararoidS38ComponentMotion Motion { get; set; } = null!;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        Sync();
        Visible = PararoidS38.RequestsDraw(Origin);
    }

    internal void Sync()
    {
        Origin = Motion.Origin;
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Components?.Target is not { Alive: true, MarkedToRemove: false })
            Kill();
    }

    protected override void DoPhysics()
    {
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }
}
