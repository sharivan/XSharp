using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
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
    private static readonly Vector[] ExplosionOffsets = // $06:CCF0
    [
        (46, 0), (10, 6), (7, -12), (-26, -12), (-42, -1), (15, 12), (50, 7), (-12, 20)
    ];

    private readonly NativeSpriteAnimation animation = new();
    internal EntityReference<SeaCanthller> Body { get; set; } = null!;
    internal int Part
    {
        get; set;
    }
    private bool broken;
    private bool preparingBubble;
    [XSharp.Serialization.NotSerializable]
    private SeaCanthllerSearchlight? searchlight;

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
        var encounter = body.ActiveEncounter;
        if (encounter != null && encounter.Route.LinkedParts != SeaCanthllerRoute.PartPhase.Active)
        {
            // $03:9132 leaves attack, damage and animation dispatch immediately.
            // $03:946B then follows the sinking body and draws only on odd ticks.
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            Visible = false;
            switch (encounter.Route.LinkedParts)
            {
                case SeaCanthllerRoute.PartPhase.Stop:
                    FindSearchlight()?.Stop();
                    break;
                case SeaCanthllerRoute.PartPhase.Follow:
                    Origin = body.PixelOrigin;
                    Visible = (X2EnemyFactories.EnsureDispatcher(Engine).CurrentLogicCounter & 1) != 0;
                    break;
                case SeaCanthllerRoute.PartPhase.Release:
                    Kill();
                    break;
            }
            return;
        }

        // $03:9487 copies the two integer coordinates from the parent slot.
        Origin = body.PixelOrigin;
        if (!broken && encounter != null)
            UpdateAttack(encounter);
        var art = SeaCanthller.Data.Art.OriginalAnimation;
        animation.Advance(art.Table & 0xFF0000, art.Read);
        ApplyPose();
    }

    private void UpdateAttack(SeaCanthllerEncounter encounter)
    {
        if (Part == 1)
        {
            var light = FindSearchlight();
            if (light == null && Engine.Entities.Count < Consts.MAX_ENTITIES)
            {
                light = Engine.Entities.Create<SeaCanthllerSearchlight>().Target;
                light.Part = Engine.Entities.GetReferenceTo(this);
                light.Spawn();
                searchlight = light;
            }
            light?.Advance(this, encounter);
        }
        if (Part == 2 && encounter.Route.Attack == 2)
            encounter.LaunchVolley(Origin); // $03:9384
        if (Part != 6)
            return;
        if (!preparingBubble)
        {
            if (encounter.Route.Attack != 4)
                return;
            preparingBubble = true;
            SetAnimation(11); // $03:9413
            return;
        }
        if ((animation.Flags & 128) != 0)
        {
            encounter.Route.Attack = 0;
            preparingBubble = false;
            SetAnimation(14);
            return;
        }
        if ((animation.Flags & 0x7F) != 0)
            encounter.LaunchBubble(Origin);
    }

    protected override bool OnBreak()
    {
        if (broken)
            return false;
        broken = true;
        FindSearchlight()?.Stop();
        Body.Target?.LosePart();
        X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin + ExplosionOffsets[Part]);
        int selector = Pieces[Part].Broken;
        if (selector < 0)
            Kill();
        else
        {
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            SetAnimation(selector);
        }
        return false;
    }

    protected override void OnDeath()
    {
        FindSearchlight()?.Stop();
        searchlight = null;
        base.OnDeath();
    }

    private SeaCanthllerSearchlight? FindSearchlight()
    {
        return Part == 1
        ? searchlight ??= Engine.Entities.OfType<SeaCanthllerSearchlight>()
            .FirstOrDefault(light => light.Part.Target == this && !light.MarkedToRemove)
        : null;
    }

    protected override Box GetHitbox()
    {
        var piece = Pieces[Part];
        return new(0, 0, piece.X - piece.HalfWidth, piece.Y - piece.HalfHeight, piece.HalfWidth * 2, piece.HalfHeight * 2);
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override void DoPhysics()
    {
    }

    private void SetAnimation(int selector)
    {
        var art = SeaCanthller.Data.Art.OriginalAnimation;
        animation.Set(art.Table, selector, art.Read);
        ApplyPose();
    }

    private void ApplyPose()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        // Native parts set the horizontal flip bit. The loaded frame
        // assembly faces left, while collision offsets use the right-facing body.
        CurrentAnimation.Mirrored = true;
        Animating = false;
    }
}
