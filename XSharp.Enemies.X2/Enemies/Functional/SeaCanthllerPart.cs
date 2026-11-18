using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>A body piece allocated by native object 29 from the linked type 2A controller.</summary>
internal sealed class SeaCanthllerPart : Enemy
{
    // $06:CC5A and the linked contact box records.
    private readonly record struct PartData(int Health, int Start, int Broken, int X, int Y, int HalfWidth, int HalfHeight);
    private static readonly PartData[] Pieces =
    [
        new(12, 0, 1, -45, -2, 11, 15),
        new(40, 2, 3, -24, 11, 7, 19),
        new(30, 4, 5, 1, -12, 16, 18),
        new(24, 6, 7, 26, -17, 8, 8),
        new(120, 8, 9, 32, -1, 15, 16),
        new(30, 10, -1, -8, 16, 15, 11),
        new(12, 14, -1, -46, 5, 15, 15),
        new(72, 13, -1, 11, 15, 16, 19)
    ];

    private readonly NativeSpriteAnimation animation = new();
    internal EntityReference<SeaCanthller> Body { get; set; } = null!;
    internal int Part { get; set; }
    private bool broken;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = SeaCanthller.Data.Key;
        PaletteName = SeaCanthller.Data.Key;
        DefaultDirection = Direction.RIGHT;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = Pieces[Part].Health;
        ContactDamage = 3;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        SpawnFacedToPlayer = false;
        SetAnimation(Pieces[Part].Start);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Body.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        // $03:9487 copies the two integer coordinates from the parent slot.
        Origin = body.PixelOrigin;
        var art = SeaCanthller.Data.Art.OriginalAnimation;
        animation.Advance(art.Table & 0xFF0000, art.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
    }

    protected override bool OnBreak()
    {
        if (broken) return false;
        broken = true;
        Body.Target?.LosePart();
        OnExplode();
        int selector = Pieces[Part].Broken;
        if (selector < 0) Kill();
        else
        {
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            SetAnimation(selector);
        }
        return false;
    }

    protected override Box GetHitbox()
    {
        var piece = Pieces[Part];
        return new(0, 0, piece.X - piece.HalfWidth, piece.Y - piece.HalfHeight, piece.HalfWidth * 2, piece.HalfHeight * 2);
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    private void SetAnimation(int selector)
    {
        var art = SeaCanthller.Data.Art.OriginalAnimation;
        animation.Set(art.Table, selector, art.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }
}
